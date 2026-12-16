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
using System.Linq;
using MongoDB.Bson;
using MongoDB.Driver.Core.Misc;

namespace MongoDB.Driver.Encryption;

/// <summary>
/// Range options.
/// </summary>
/// <remarks>
/// The Range algorithm is experimental only. It is not intended for public use.
/// RangeOpts specifies index options for a Queryable Encryption field supporting "range" queries.
/// min, max, sparsity, and range must match the values set in the encryptedFields of the destination collection.
/// For double and decimal128, min/max/precision must all be set, or all be unset.
/// RangeOptions only applies when algorithm is "range".
/// </remarks>
public sealed class RangeOptions
{

    /// <summary>
    /// Initializes a new instance of the <see cref="RangeOptions"/> class.
    /// </summary>
    /// <param name="min">The min range.</param>
    /// <param name="max">The max range.</param>
    /// <param name="precision">The precision range.</param>
    /// <param name="sparsity">The sparsity.</param>
    /// <param name="trimFactor">The trim factor.</param>
    public RangeOptions(
        Optional<BsonValue> min = default,
        Optional<BsonValue> max = default,
        Optional<int?> precision = default,
        Optional<long?> sparsity = default,
        Optional<int?> trimFactor = default)
    {
        Min = min.WithDefault(null);
        Max = max.WithDefault(null);
        Precision = precision.WithDefault(null);
        Sparsity = sparsity.WithDefault(null);
        TrimFactor = trimFactor.WithDefault(null);
    }

    /// <summary>
    /// Minimum value.
    /// </summary>
    /// <remarks>Min is required if precision is set.</remarks>
    public BsonValue Min { get; }

    /// <summary>
    /// Maximum value.
    /// </summary>
    /// <remarks>Max is required if precision is set.</remarks>
    public BsonValue Max { get; }

    /// <summary>
    /// Gets the trim factor.
    /// </summary>
    public int? TrimFactor { get; }

    /// <summary>
    /// Gets the precision.
    /// </summary>
    /// <remarks>
    /// Precision may only be set for double or decimal128.
    /// </remarks>
    public int? Precision { get; }

    /// <summary>
    /// Gets the sparsity.
    /// </summary>
    public long? Sparsity { get; }
}

/// <summary>
/// Prefix options.
/// </summary>
/// <remarks>
/// PrefixOptions is used with StringOptions and provides further options to support "prefix" queries.
/// </remarks>
public sealed class PrefixOptions
{

    /// <summary>
    /// Initializes a new instance of the <see cref="PrefixOptions"/> class.
    /// </summary>
    /// <param name="strMaxQueryLength">The maximum allowed query length.</param>
    /// <param name="strMinQueryLength">The minimum allowed query length.</param>
    public PrefixOptions(int strMaxQueryLength, int strMinQueryLength)
    {
        Ensure.IsGreaterThanZero(strMaxQueryLength, nameof(strMaxQueryLength));
        Ensure.IsGreaterThanZero(strMinQueryLength, nameof(strMinQueryLength));
        Ensure.That(strMaxQueryLength >= strMinQueryLength,
            "strMaxQueryLength must be greater than or equal to strMinQueryLength");

        StrMaxQueryLength = strMaxQueryLength;
        StrMinQueryLength = strMinQueryLength;
    }

    /// <summary>
    /// Gets the maximum allowed query length.
    /// </summary>
    /// <remarks>
    /// Querying with a longer string will error.
    /// </remarks>
    public int StrMaxQueryLength { get; }

    /// <summary>
    /// Gets the minimum allowed query length.
    /// </summary>
    /// <remarks>
    /// Querying with a shorter string will error.
    /// </remarks>
    public int StrMinQueryLength { get; }
}

/// <summary>
/// Substring options.
/// </summary>
/// <remarks>
/// SubstringOptions is used with StringOptions and provides further options to support "substring" queries.
/// </remarks>
public sealed class SubstringOptions
{

    /// <summary>
    /// Initializes a new instance of the <see cref="SubstringOptions"/> class.
    /// </summary>
    /// <param name="strMaxLength">The maximum allowed length to insert.</param>
    /// <param name="strMaxQueryLength">The maximum allowed query length.</param>
    /// <param name="strMinQueryLength">The minimum allowed query length.</param>
    public SubstringOptions(int strMaxLength, int strMaxQueryLength, int strMinQueryLength)
    {
        Ensure.IsGreaterThanZero(strMaxLength, nameof(strMaxLength));
        Ensure.IsGreaterThanZero(strMaxQueryLength, nameof(strMaxQueryLength));
        Ensure.IsGreaterThanZero(strMinQueryLength, nameof(strMinQueryLength));

        Ensure.That(strMaxLength >= strMaxQueryLength,
            "strMaxLength must be greater than or equal to strMaxQueryLength");
        Ensure.That(strMaxQueryLength >= strMinQueryLength,
            "strMaxQueryLength must be greater than or equal to strMinQueryLength");

        StrMaxLength = strMaxLength;
        StrMaxQueryLength = strMaxQueryLength;
        StrMinQueryLength = strMinQueryLength;
    }

    /// <summary>
    /// Gets the maximum allowed length to insert.
    /// </summary>
    /// <remarks>
    /// Inserting longer strings will error.
    /// </remarks>
    public int StrMaxLength { get; }

    /// <summary>
    /// Gets the maximum allowed query length.
    /// </summary>
    /// <remarks>
    /// Querying with a longer string will error.
    /// </remarks>
    public int StrMaxQueryLength { get; }

    /// <summary>
    /// Gets the minimum allowed query length.
    /// </summary>
    /// <remarks>
    /// Querying with a shorter string will error.
    /// </remarks>
    public int StrMinQueryLength { get; }
}

/// <summary>
/// Suffix options.
/// </summary>
/// <remarks>
/// SuffixOptions is used with StringOptions and provides further options to support "suffix" queries.
/// </remarks>
public sealed class SuffixOptions
{

    /// <summary>
    /// Initializes a new instance of the <see cref="SuffixOptions"/> class.
    /// </summary>
    /// <param name="strMaxQueryLength">The maximum allowed query length.</param>
    /// <param name="strMinQueryLength">The minimum allowed query length.</param>
    public SuffixOptions(int strMaxQueryLength, int strMinQueryLength)
    {
        Ensure.IsGreaterThanZero(strMaxQueryLength, nameof(strMaxQueryLength));
        Ensure.IsGreaterThanZero(strMinQueryLength, nameof(strMinQueryLength));
        Ensure.That(strMaxQueryLength >= strMinQueryLength,
            "strMaxQueryLength must be greater than or equal to strMinQueryLength");

        StrMaxQueryLength = strMaxQueryLength;
        StrMinQueryLength = strMinQueryLength;
    }

    /// <summary>
    /// Gets the maximum allowed query length.
    /// </summary>
    /// <remarks>
    /// Querying with a longer string will error.
    /// </remarks>
    public int StrMaxQueryLength { get; }

    /// <summary>
    /// Gets the minimum allowed query length.
    /// </summary>
    /// <remarks>
    /// Querying with a shorter string will error.
    /// </remarks>
    public int StrMinQueryLength { get; }
}

/// <summary>
/// String options.
/// </summary>
/// <remarks>
/// StringOptions specifies options for a Queryable Encryption field that supports the "prefix", "substring", and "suffix" query types.
/// StringOptions only applies when the encryption algorithm is "String".
/// </remarks>
public sealed class StringOptions
{

    /// <summary>
    /// Initializes a new instance of the <see cref="StringOptions"/> class.
    /// </summary>
    /// <param name="caseSensitive">The indicator of whether string indexes for this field are case-sensitive.</param>
    /// <param name="diacriticSensitive">The indicator of whether string indexes for this field are diacritic sensitive.</param>
    /// <param name="prefixOptions">The prefix options.</param>
    /// <param name="substringOptions">The substring options.</param>
    /// <param name="suffixOptions">The suffix options.</param>
    public StringOptions(
        bool caseSensitive,
        bool diacriticSensitive,
        Optional<PrefixOptions> prefixOptions = default,
        Optional<SubstringOptions> substringOptions = default,
        Optional<SuffixOptions> suffixOptions = default)
    {
        CaseSensitive = caseSensitive;
        DiacriticSensitive = diacriticSensitive;
        PrefixOptions = prefixOptions.WithDefault(null);
        SubstringOptions = substringOptions.WithDefault(null);
        SuffixOptions = suffixOptions.WithDefault(null);
    }

    /// <summary>
    /// Gets whether string indexes for this field are case-sensitive.
    /// </summary>
    public bool CaseSensitive { get; }

    /// <summary>
    /// Gets whether string indexes for this field are diacritic sensitive.
    /// </summary>
    public bool DiacriticSensitive { get; }

    /// <summary>
    /// Gets the prefix options.
    /// </summary>
    public PrefixOptions PrefixOptions { get; }

    /// <summary>
    /// Gets the substring options.
    /// </summary>
    public SubstringOptions SubstringOptions { get; }

    /// <summary>
    /// Gets the suffix options.
    /// </summary>
    public SuffixOptions SuffixOptions { get; }
}

/// <summary>
/// Encryption options for explicit encryption.
/// </summary>
public class EncryptOptions
{
    #region static
    private static string ConvertEnumAlgorithmToString(EncryptionAlgorithm encryptionAlgorithm) =>
        encryptionAlgorithm switch
        {
            EncryptionAlgorithm.AEAD_AES_256_CBC_HMAC_SHA_512_Deterministic => "AEAD_AES_256_CBC_HMAC_SHA_512-Deterministic",
            EncryptionAlgorithm.AEAD_AES_256_CBC_HMAC_SHA_512_Random => "AEAD_AES_256_CBC_HMAC_SHA_512-Random",
            _ => encryptionAlgorithm.ToString(),
        };

    private static readonly string[] s_validStringQueryTypes = ["prefix", "substring", "suffix"];
    #endregion


    /// <summary>
    /// Initializes a new instance of the <see cref="EncryptOptions"/> class.
    /// </summary>
    /// <param name="algorithm">The encryption algorithm.</param>
    /// <param name="alternateKeyName">The alternate key name.</param>
    /// <param name="keyId">The key Id.</param>
    /// <param name="contentionFactor">The contention factor.</param>
    /// <param name="queryType">The query type.</param>
    /// <param name="rangeOptions">The range options.</param>
    public EncryptOptions(
        string algorithm,
        Optional<string> alternateKeyName = default,
        Optional<Guid?> keyId = default,
        Optional<long?> contentionFactor = default,
        Optional<string> queryType = default,
        Optional<RangeOptions> rangeOptions = default)
    {
        Ensure.IsNotNull(algorithm, nameof(algorithm));
        if (Enum.TryParse<EncryptionAlgorithm>(algorithm, out var @enum))
        {
            Algorithm = ConvertEnumAlgorithmToString(@enum);
        }
        else
        {
            Algorithm = algorithm;
        }

        AlternateKeyName = alternateKeyName.WithDefault(null);
        ContentionFactor = contentionFactor.WithDefault(null);
        KeyId = keyId.WithDefault(null);
        RangeOptions = rangeOptions.WithDefault(null);
        QueryType = queryType.WithDefault(null);
        EnsureThatOptionsAreValid();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="EncryptOptions"/> class.
    /// </summary>
    /// <param name="algorithm">The encryption algorithm.</param>
    /// <param name="stringOptions">The string options.</param>
    /// <param name="alternateKeyName">The alternate key name.</param>
    /// <param name="contentionFactor">The contention factor.</param>
    /// <param name="keyId">The key Id.</param>
    /// <param name="queryType">The query type.</param>
    public EncryptOptions(
        string algorithm,
        StringOptions stringOptions,
        Optional<string> alternateKeyName = default,
        Optional<long?> contentionFactor = default,
        Optional<Guid?> keyId = default,
        Optional<string> queryType = default)
    {
        Ensure.IsNotNull(algorithm, nameof(algorithm));
        Ensure.IsNotNull(stringOptions, nameof(stringOptions));
        if (Enum.TryParse<EncryptionAlgorithm>(algorithm, out var @enum))
        {
            Algorithm = ConvertEnumAlgorithmToString(@enum);
        }
        else
        {
            Algorithm = algorithm;
        }

        AlternateKeyName = alternateKeyName.WithDefault(null);
        ContentionFactor = contentionFactor.WithDefault(null);
        KeyId = keyId.WithDefault(null);
        StringOptions = stringOptions;
        QueryType = queryType.WithDefault(null);
        EnsureThatOptionsAreValid();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="EncryptOptions"/> class.
    /// </summary>
    /// <param name="algorithm">The encryption algorithm.</param>
    /// <param name="alternateKeyName">The alternate key name.</param>
    /// <param name="keyId">The key Id.</param>
    /// <param name="contentionFactor">The contention factor.</param>
    /// <param name="queryType">The query type.</param>
    /// <param name="rangeOptions">The range options.</param>
    public EncryptOptions(
        EncryptionAlgorithm algorithm,
        Optional<string> alternateKeyName = default,
        Optional<Guid?> keyId = default,
        Optional<long?> contentionFactor = default,
        Optional<string> queryType = default,
        Optional<RangeOptions> rangeOptions = default)
        : this(
              algorithm: ConvertEnumAlgorithmToString(algorithm),
              alternateKeyName,
              keyId,
              contentionFactor,
              queryType,
              rangeOptions)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="EncryptOptions"/> class.
    /// </summary>
    /// <param name="algorithm">The encryption algorithm.</param>
    /// <param name="stringOptions">The string options.</param>
    /// <param name="alternateKeyName">The alternate key name.</param>
    /// <param name="keyId">The key Id.</param>
    /// <param name="contentionFactor">The contention factor.</param>
    /// <param name="queryType">The query type.</param>
    public EncryptOptions(
        EncryptionAlgorithm algorithm,
        StringOptions stringOptions,
        Optional<string> alternateKeyName = default,
        Optional<Guid?> keyId = default,
        Optional<long?> contentionFactor = default,
        Optional<string> queryType = default)
        : this(
            algorithm: ConvertEnumAlgorithmToString(algorithm),
            stringOptions,
            alternateKeyName,
            contentionFactor,
            keyId,
            queryType)
    {
    }

    /// <summary>
    /// Gets the algorithm.
    /// </summary>
    /// <value>
    /// The algorithm.
    /// </value>
    public string Algorithm { get; }

    /// <summary>
    /// Gets the alternate key name.
    /// </summary>
    /// <value>
    /// The alternate key name.
    /// </value>
    public string AlternateKeyName { get; }

    /// <summary>
    /// Gets the contention factor.
    /// </summary>
    /// <value>
    /// The contention factor.
    /// </value>
    public long? ContentionFactor { get; }

    /// <summary>
    /// Gets the key identifier.
    /// </summary>
    /// <value>
    /// The key identifier.
    /// </value>
    public Guid? KeyId { get; }

    /// <summary>
    /// Gets the query type.
    /// </summary>
    /// <value>
    /// The query type.
    /// </value>
    /// <remarks>
    /// Currently, we only support "equality", "range", "prefix", "substring" or "suffix" queryTypes.
    /// </remarks>
    public string QueryType { get; }

    /// <summary>
    /// Gets the range options.
    /// </summary>
    /// <value>
    /// The range options.
    /// </value>
    /// <remarks>
    /// The Range algorithm is experimental only. It is not intended for public use.
    /// RangeOpts specifies index options for a Queryable Encryption field supporting "range" queries.
    /// RangeOptions only applies when algorithm is "range".
    /// </remarks>
    public RangeOptions RangeOptions { get; }

    /// <summary>
    /// Gets the string options.
    /// </summary>
    /// <remarks>
    /// StringOptions specifies options for a Queryable Encryption field that supports the "prefix", "substring", and "suffix" query types.
    /// StringOptions only applies when the encryption algorithm is "String".
    /// </remarks>
    public StringOptions StringOptions { get; }

    /// <summary>
    /// Returns a new EncryptOptions instance with some settings changed.
    /// </summary>
    /// <param name="algorithm">The encryption algorithm.</param>
    /// <param name="alternateKeyName">The alternate key name.</param>
    /// <param name="keyId">The keyId.</param>
    /// <param name="contentionFactor">The contention factor.</param>
    /// <param name="queryType">The query type.</param>
    /// <param name="rangeOptions">The range options.</param>
    /// <returns>A new EncryptOptions instance.</returns>
    public EncryptOptions With(
        Optional<string> algorithm = default,
        Optional<string> alternateKeyName = default,
        Optional<Guid?> keyId = default,
        Optional<long?> contentionFactor = default,
        Optional<string> queryType = default,
        Optional<RangeOptions> rangeOptions = default)
    {
        return new EncryptOptions(
            algorithm: algorithm.WithDefault(Algorithm),
            alternateKeyName: alternateKeyName.WithDefault(AlternateKeyName),
            keyId: keyId.WithDefault(KeyId),
            contentionFactor: contentionFactor.WithDefault(ContentionFactor),
            queryType: queryType.WithDefault(QueryType),
            rangeOptions: rangeOptions.WithDefault(RangeOptions));
    }

    /// <summary>
    /// Returns a new EncryptOptions instance with some settings changed.
    /// </summary>
    /// <param name="stringOptions">The string options.</param>
    /// <param name="algorithm">The encryption algorithm.</param>
    /// <param name="alternateKeyName">The alternate key name.</param>
    /// <param name="keyId">The keyId.</param>
    /// <param name="contentionFactor">The contention factor.</param>
    /// <param name="queryType">The query type.</param>
    /// <returns>A new EncryptOptions instance.</returns>
    public EncryptOptions With(
        StringOptions stringOptions,
        Optional<string> algorithm = default,
        Optional<string> alternateKeyName = default,
        Optional<Guid?> keyId = default,
        Optional<long?> contentionFactor = default,
        Optional<string> queryType = default)
    {
        return new EncryptOptions(
            algorithm: algorithm.WithDefault(Algorithm),
            alternateKeyName: alternateKeyName.WithDefault(AlternateKeyName),
            contentionFactor: contentionFactor.WithDefault(ContentionFactor),
            keyId: keyId.WithDefault(KeyId),
            queryType: queryType.WithDefault(QueryType),
            stringOptions: stringOptions);
    }

    private void EnsureThatOptionsAreValid()
    {
        Ensure.That(!(!KeyId.HasValue && AlternateKeyName == null), "Key Id and AlternateKeyName may not both be null.");
        Ensure.That(!(KeyId.HasValue && AlternateKeyName != null), "Key Id and AlternateKeyName may not both be set.");
        Ensure.That(!(ContentionFactor.HasValue && (Algorithm != EncryptionAlgorithm.Indexed.ToString() && Algorithm != EncryptionAlgorithm.Range.ToString() && Algorithm != EncryptionAlgorithm.String.ToString())), "ContentionFactor only applies for Indexed, Range, or String algorithm.");
        Ensure.That(!(QueryType != null && (Algorithm != EncryptionAlgorithm.Indexed.ToString() && Algorithm != EncryptionAlgorithm.Range.ToString() && Algorithm != EncryptionAlgorithm.String.ToString())), "QueryType only applies for Indexed, Range, or String algorithm.");
        Ensure.That(!(RangeOptions != null && Algorithm != EncryptionAlgorithm.Range.ToString()), "RangeOptions only applies for Range algorithm.");
        Ensure.That(!(StringOptions != null && Algorithm != EncryptionAlgorithm.String.ToString()), "StringOptions only applies for String algorithm.");

        if (Algorithm == EncryptionAlgorithm.String.ToString() && QueryType != null)
        {
            Ensure.That(
                s_validStringQueryTypes.Contains(QueryType),
                $"QueryType '{QueryType}' is not valid for String algorithm. Use: {string.Join(", ", s_validStringQueryTypes)}.");
        }

        if (StringOptions != null && QueryType != null)
        {
            Ensure.That(
                !(QueryType == "prefix" && StringOptions.PrefixOptions == null),
                "PrefixOptions must be set when queryType is 'prefix'");
            Ensure.That(
                !(QueryType == "substring" && StringOptions.SubstringOptions == null),
                "SubstringOptions must be set when queryType is 'substring'");
            Ensure.That(
                !(QueryType == "suffix" && StringOptions.SuffixOptions == null),
                "SuffixOptions must be set when queryType is 'suffix'");
        }
    }
}
