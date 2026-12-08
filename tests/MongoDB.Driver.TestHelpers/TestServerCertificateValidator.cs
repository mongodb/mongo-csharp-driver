/* Copyright 2010-present MongoDB Inc.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using MongoDB.Driver.Encryption;

namespace MongoDB.Driver.TestHelpers;

/// <summary>
/// Validates the server certificate in tests by rebuilding the chain with the CA files listed in the CA_CERTIFICATE
/// environment variable as the only trusted roots (X509ChainTrustMode.CustomRootTrust). If CA_CERTIFICATE is not set,
/// no CA is trusted and a certificate that does not already validate against the OS trust store is rejected.
/// </summary>
public static class TestServerCertificateValidator
{
    private const string ServerAuthenticationOid = "1.3.6.1.5.5.7.3.1"; // id-kp-serverAuth

    private static readonly Lazy<X509Certificate2> __trustedCaCertificate =
        new Lazy<X509Certificate2>(LoadTrustedCaCertificate, isThreadSafe: true);

    public static bool IsConfigured => __trustedCaCertificate.Value != null;

    public static void ConfigureKmsTls(AutoEncryptionOptions options)
    {
        if (options != null)
        {
            ConfigureKmsTls(options.TlsOptions, options.KmsProviders.Keys);
        }
    }

    public static void ConfigureKmsTls(ClientEncryptionOptions options)
    {
        if (options != null)
        {
            ConfigureKmsTls(options.TlsOptions, options.KmsProviders.Keys);
        }
    }

    private static void ConfigureKmsTls(IReadOnlyDictionary<string, SslSettings> tlsOptions, IEnumerable<string> kmsProviders)
    {
        if (tlsOptions == null)
        {
            return;
        }

        if (tlsOptions is not IDictionary<string, SslSettings> mutableTlsOptions)
        {
            throw new NotSupportedException(
                $"Cannot configure KMS TLS: {tlsOptions.GetType().Name} is not a mutable dictionary. The driver may have started copying tlsOptions.");
        }

        foreach (var kmsProvider in kmsProviders)
        {
            if (!mutableTlsOptions.TryGetValue(kmsProvider, out var sslSettings))
            {
                sslSettings = new SslSettings();
                mutableTlsOptions.Add(kmsProvider, sslSettings);
            }

            sslSettings.ServerCertificateValidationCallback ??= Validate;
        }
    }

    /// <summary>
    /// Creates an HttpClient that trusts the test CA, for tests that call HTTPS mock servers directly
    /// (the OS trust store no longer contains the test CA).
    /// </summary>
    public static HttpClient CreateHttpClient()
    {
        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (request, certificate, chain, sslPolicyErrors) =>
                Validate(request, certificate, chain, sslPolicyErrors)
        };
        return new HttpClient(handler);
    }

    /// <summary>
    /// For tests that run their own validation callback and inspect the policy errors: removes
    /// RemoteCertificateChainErrors from the errors when the chain builds successfully with the test CA (CA_CERTIFICATE)
    /// as the trusted root, so that only the remaining problems (for example a host name mismatch) are reported.
    /// The chain errors are kept if the chain still has other problems (for example an expired certificate)
    /// or if no test CA is configured.
    /// </summary>
    public static SslPolicyErrors GetEffectivePolicyErrors(
        X509Certificate certificate,
        X509Chain chain,
        SslPolicyErrors sslPolicyErrors)
    {
        if ((sslPolicyErrors & SslPolicyErrors.RemoteCertificateChainErrors) == 0 ||
            certificate == null ||
            chain == null ||
            !IsConfigured)
        {
            return sslPolicyErrors;
        }

        // A certificate passed in by the caller is owned by the caller, so dispose only the copy created here.
        using var ownedCertificate = certificate is X509Certificate2 ? null : new X509Certificate2(certificate);
        var cert2 = ownedCertificate ?? (X509Certificate2)certificate;
        using var customChain = new X509Chain();
        customChain.ChainPolicy.ApplicationPolicy.Add(new Oid(ServerAuthenticationOid));
#if NET5_0_OR_GREATER // X509ChainTrustMode.CustomRootTrust is available since .NET 5
        customChain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck; // the test CA has no revocation endpoints
        customChain.ChainPolicy.TrustMode = X509ChainTrustMode.CustomRootTrust;
        customChain.ChainPolicy.CustomTrustStore.Add(__trustedCaCertificate.Value);
        var isChainTrusted = customChain.Build(cert2);
#else
        customChain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck; // the test CA has no revocation endpoints
        customChain.ChainPolicy.VerificationFlags = X509VerificationFlags.AllowUnknownCertificateAuthority;
        customChain.ChainPolicy.ExtraStore.Add(__trustedCaCertificate.Value);

        var isChainTrusted = customChain.Build(cert2);

        // AllowUnknownCertificateAuthority flag makes Build succeed for a chain ending at ANY untrusted root, not only
        // at the configured CA, so a certificate signed by an unrelated CA would be accepted. Verify explicitly that
        // the chain ends at the configured CA. This keeps net472 and netcoreapp3.1 as strict as the CustomRootTrust path on other targets.
        isChainTrusted = isChainTrusted &&
            customChain.ChainElements.Count > 0 &&
            customChain.ChainElements[customChain.ChainElements.Count - 1].Certificate.RawData
                .SequenceEqual(__trustedCaCertificate.Value.RawData) &&
            customChain.ChainStatus.All(status =>
                status.Status is X509ChainStatusFlags.NoError or X509ChainStatusFlags.UntrustedRoot);
#endif

        return isChainTrusted
            ? sslPolicyErrors & ~SslPolicyErrors.RemoteCertificateChainErrors
            : sslPolicyErrors;
    }

    public static bool Validate(
        object sender,
        X509Certificate certificate,
        X509Chain chain,
        SslPolicyErrors sslPolicyErrors) =>
        // Only chain errors can be compensated by the CA. A missing certificate or a host name mismatch still fails.
        GetEffectivePolicyErrors(certificate, chain, sslPolicyErrors) == SslPolicyErrors.None;

    private static X509Certificate2 LoadTrustedCaCertificate()
    {
        var certificatePath = Environment.GetEnvironmentVariable("CA_CERTIFICATE");
        if (string.IsNullOrEmpty(certificatePath))
        {
            return null;
        }

        return X509CertificateLoader.LoadCertificateFromFile(certificatePath);
    }
}
