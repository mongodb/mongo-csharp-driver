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
using System.Runtime.InteropServices;

namespace MongoDB.Driver.Encryption
{
    /// <summary>
    /// The low-level interface to libmongocrypt.
    /// </summary>
    internal class Library
    {
#pragma warning disable CA1810
        static Library()
#pragma warning restore CA1810
        {
            s_mongocryptVersion = new Lazy<Delegates.mongocrypt_version>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_version>("mongocrypt_version"), true);

            s_mongocryptNew = new Lazy<Delegates.mongocrypt_new>(
                    () => s_loader.Value.GetFunction<Delegates.mongocrypt_new>(("mongocrypt_new")), true);
            s_mongocryptSetoptLogHandler = new Lazy<Delegates.mongocrypt_setopt_log_handler>(
                    () => s_loader.Value.GetFunction<Delegates.mongocrypt_setopt_log_handler>(
                        ("mongocrypt_setopt_log_handler")), true);

            s_mongocryptInit = new Lazy<Delegates.mongocrypt_init>(
                    () => s_loader.Value.GetFunction<Delegates.mongocrypt_init>(("mongocrypt_init")), true);
            s_mongocryptDestroy = new Lazy<Delegates.mongocrypt_destroy>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_destroy>(("mongocrypt_destroy")), true);
            s_mongocryptStatus = new Lazy<Delegates.mongocrypt_status>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_status>(("mongocrypt_status")), true);

            s_mongocryptSetoptKmsProviders = new Lazy<Delegates.mongocrypt_setopt_kms_providers>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_setopt_kms_providers>(
                    ("mongocrypt_setopt_kms_providers")), true);
            s_mongocryptCtxSetoptKeyEncryptionKey = new Lazy<Delegates.mongocrypt_ctx_setopt_key_encryption_key>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_ctx_setopt_key_encryption_key>(
                    ("mongocrypt_ctx_setopt_key_encryption_key")), true);

            s_mongocryptIsCryptoAvailable = new Lazy<Delegates.mongocrypt_is_crypto_available>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_is_crypto_available>("mongocrypt_is_crypto_available"), true);

            s_mongocryptSetoptAes256Ecb = new Lazy<Delegates.mongocrypt_setopt_aes_256_ecb>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_setopt_aes_256_ecb>(
                    ("mongocrypt_setopt_aes_256_ecb")), true);
            s_mongocryptSetoptBypassQueryAnalysis = new Lazy<Delegates.mongocrypt_setopt_bypass_query_analysis>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_setopt_bypass_query_analysis>(
                    ("mongocrypt_setopt_bypass_query_analysis")), true);
            s_mongocryptSetoptCryptoHooks = new Lazy<Delegates.mongocrypt_setopt_crypto_hooks>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_setopt_crypto_hooks>(
                    ("mongocrypt_setopt_crypto_hooks")), true);
            s_mongocryptSetoptCryptoHookSignRsaesPkcs1V15 = new Lazy<Delegates.mongocrypt_setopt_crypto_hook_sign_rsaes_pkcs1_v1_5>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_setopt_crypto_hook_sign_rsaes_pkcs1_v1_5>(
                    ("mongocrypt_setopt_crypto_hook_sign_rsaes_pkcs1_v1_5")), true);
            s_mongocryptSetoptEncryptedFieldConfigMap = new Lazy<Delegates.mongocrypt_setopt_encrypted_field_config_map>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_setopt_encrypted_field_config_map>(
                    ("mongocrypt_setopt_encrypted_field_config_map")), true);
            s_mongocryptSetoptSchemaMap = new Lazy<Delegates.mongocrypt_setopt_schema_map>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_setopt_schema_map>(
                    ("mongocrypt_setopt_schema_map")), true);
            s_mongocryptSetoptKeyExpiration = new Lazy<Delegates.mongocrypt_setopt_key_expiration>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_setopt_key_expiration>(
                    ("mongocrypt_setopt_key_expiration")), true);
            s_mongocryptSetoptEnableMultipleCollinfo = new Lazy<Delegates.mongocrypt_setopt_enable_multiple_collinfo>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_setopt_enable_multiple_collinfo>(
                    ("mongocrypt_setopt_enable_multiple_collinfo")), true);

            s_mongocryptSetoptAppendCryptSharedLibSearchPath = new Lazy<Delegates.mongocrypt_setopt_append_crypt_shared_lib_search_path>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_setopt_append_crypt_shared_lib_search_path>(("mongocrypt_setopt_append_crypt_shared_lib_search_path")), true);
            s_mongocryptSetoptSetCryptSharedLibPathOverride = new Lazy<Delegates.mongocrypt_setopt_set_crypt_shared_lib_path_override>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_setopt_set_crypt_shared_lib_path_override>(("mongocrypt_setopt_set_crypt_shared_lib_path_override")), true);
            s_mongocryptSetoptUseNeedKmsCredentialsState = new Lazy<Delegates.mongocrypt_setopt_use_need_kms_credentials_state>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_setopt_use_need_kms_credentials_state>(("mongocrypt_setopt_use_need_kms_credentials_state")), true);
            s_mongocryptCryptSharedLibVersionString = new Lazy<Delegates.mongocrypt_crypt_shared_lib_version_string>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_crypt_shared_lib_version_string>(("mongocrypt_crypt_shared_lib_version_string")), true);
            s_mongocryptCryptSharedLibVersion = new Lazy<Delegates.mongocrypt_crypt_shared_lib_version>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_crypt_shared_lib_version>(("mongocrypt_crypt_shared_lib_version")), true);

            s_mongocryptStatusNew = new Lazy<Delegates.mongocrypt_status_new>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_status_new>(("mongocrypt_status_new")), true);
            s_mongocryptStatusDestroy = new Lazy<Delegates.mongocrypt_status_destroy>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_status_destroy>(("mongocrypt_status_destroy")),
                true);

            s_mongocryptStatusType = new Lazy<Delegates.mongocrypt_status_type>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_status_type>(("mongocrypt_status_type")), true);
            s_mongocryptStatusCode = new Lazy<Delegates.mongocrypt_status_code>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_status_code>(("mongocrypt_status_code")), true);
            s_mongocryptStatusMessage = new Lazy<Delegates.mongocrypt_status_message>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_status_message>(("mongocrypt_status_message")),
                true);
            s_mongocryptStatusOk = new Lazy<Delegates.mongocrypt_status_ok>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_status_ok>(("mongocrypt_status_ok")), true);
            s_mongocryptStatusSet = new Lazy<Delegates.mongocrypt_status_set>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_status_set>(("mongocrypt_status_set")), true);

            s_mongocryptBinaryNew = new Lazy<Delegates.mongocrypt_binary_new>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_binary_new>(("mongocrypt_binary_new")), true);
            s_mongocryptBinaryDestroy = new Lazy<Delegates.mongocrypt_binary_destroy>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_binary_destroy>(("mongocrypt_binary_destroy")),
                true);
            s_mongocryptBinaryNewFromData = new Lazy<Delegates.mongocrypt_binary_new_from_data>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_binary_new_from_data>(
                    ("mongocrypt_binary_new_from_data")), true);
            s_mongocryptBinaryData = new Lazy<Delegates.mongocrypt_binary_data>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_binary_data>(("mongocrypt_binary_data")), true);
            s_mongocryptBinaryLen = new Lazy<Delegates.mongocrypt_binary_len>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_binary_len>(("mongocrypt_binary_len")), true);

            s_mongocryptCtxNew = new Lazy<Delegates.mongocrypt_ctx_new>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_ctx_new>(("mongocrypt_ctx_new")), true);
            s_mongocryptCtxSetoptKeyMaterial = new Lazy<Delegates.mongocrypt_ctx_setopt_key_material>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_ctx_setopt_key_material>(
                    ("mongocrypt_ctx_setopt_key_material")), true);
            s_mongocryptCtxSetoptMasterkeyAws = new Lazy<Delegates.mongocrypt_ctx_setopt_masterkey_aws>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_ctx_setopt_masterkey_aws>(
                    ("mongocrypt_ctx_setopt_masterkey_aws")), true);
            s_mongocryptCtxSetoptMasterkeyAwsEndpoint = new Lazy<Delegates.mongocrypt_ctx_setopt_masterkey_aws_endpoint>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_ctx_setopt_masterkey_aws_endpoint>(
                    ("mongocrypt_ctx_setopt_masterkey_aws_endpoint")), true);
            s_mongocryptCtxSetoptMasterkeyLocal = new Lazy<Delegates.mongocrypt_ctx_setopt_masterkey_local>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_ctx_setopt_masterkey_local>(
                    ("mongocrypt_ctx_setopt_masterkey_local")), true);
            s_mongocryptCtxSetoptKeyAltName = new Lazy<Delegates.mongocrypt_ctx_setopt_key_alt_name>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_ctx_setopt_key_alt_name>(
                    ("mongocrypt_ctx_setopt_key_alt_name")), true);
            s_mongocryptCtxSetoptKeyId = new Lazy<Delegates.mongocrypt_ctx_setopt_key_id>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_ctx_setopt_key_id>(
                    ("mongocrypt_ctx_setopt_key_id")), true);
            s_mongocryptCtxSetoptAlgorithm = new Lazy<Delegates.mongocrypt_ctx_setopt_algorithm>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_ctx_setopt_algorithm>(
                    ("mongocrypt_ctx_setopt_algorithm")), true);
            s_mongocryptCtxSetoptAlgorithmRange = new Lazy<Delegates.mongocrypt_ctx_setopt_algorithm_range>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_ctx_setopt_algorithm_range>(
                    ("mongocrypt_ctx_setopt_algorithm_range")), true);
            s_mongocryptCtxSetoptAlgorithmText = new Lazy<Delegates.mongocrypt_ctx_setopt_algorithm_text>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_ctx_setopt_algorithm_text>(
                    ("mongocrypt_ctx_setopt_algorithm_text")), true);
            s_mongocryptCtxSetoptContentionFactor = new Lazy<Delegates.mongocrypt_ctx_setopt_contention_factor>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_ctx_setopt_contention_factor>(
                    ("mongocrypt_ctx_setopt_contention_factor")), true);
            s_mongocryptCtxSetoptQueryType = new Lazy<Delegates.mongocrypt_ctx_setopt_query_type>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_ctx_setopt_query_type>(
                    ("mongocrypt_ctx_setopt_query_type")), true);
            s_mongocryptSetoptRetryKms = new Lazy<Delegates.mongocrypt_setopt_retry_kms>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_setopt_retry_kms>(
                    ("mongocrypt_setopt_retry_kms")), true);

            s_mongocryptCtxStatus = new Lazy<Delegates.mongocrypt_ctx_status>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_ctx_status>(("mongocrypt_ctx_status")), true);
            s_mongocryptCtxEncryptInit = new Lazy<Delegates.mongocrypt_ctx_encrypt_init>(
                () => s_loader.Value
                    .GetFunction<Delegates.mongocrypt_ctx_encrypt_init>(("mongocrypt_ctx_encrypt_init")), true);
            s_mongocryptCtxDecryptInit = new Lazy<Delegates.mongocrypt_ctx_decrypt_init>(
                () => s_loader.Value
                    .GetFunction<Delegates.mongocrypt_ctx_decrypt_init>(("mongocrypt_ctx_decrypt_init")), true);
            s_mongocryptCtxExplicitEncryptInit = new Lazy<Delegates.mongocrypt_ctx_explicit_encrypt_init>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_ctx_explicit_encrypt_init>(
                    ("mongocrypt_ctx_explicit_encrypt_init")), true);
            s_mongocryptCtxExplicitEncryptExpressionInit = new Lazy<Delegates.mongocrypt_ctx_explicit_encrypt_expression_init>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_ctx_explicit_encrypt_expression_init>(
                    ("mongocrypt_ctx_explicit_encrypt_expression_init")), true);
            s_mongocryptCtxExplicitDecryptInit = new Lazy<Delegates.mongocrypt_ctx_explicit_decrypt_init>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_ctx_explicit_decrypt_init>(
                    ("mongocrypt_ctx_explicit_decrypt_init")), true);
            s_mongocryptCtxDatakeyInit = new Lazy<Delegates.mongocrypt_ctx_datakey_init>(
                () => s_loader.Value
                    .GetFunction<Delegates.mongocrypt_ctx_datakey_init>(("mongocrypt_ctx_datakey_init")), true);
            s_mongocryptCtxProvideKmsProviders = new Lazy<Delegates.mongocrypt_ctx_provide_kms_providers>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_ctx_provide_kms_providers>(("mongocrypt_ctx_provide_kms_providers")), true);
            s_mongocryptCtxState = new Lazy<Delegates.mongocrypt_ctx_state>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_ctx_state>(("mongocrypt_ctx_state")), true);
            s_mongocryptCtxMongoOp = new Lazy<Delegates.mongocrypt_ctx_mongo_op>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_ctx_mongo_op>(("mongocrypt_ctx_mongo_op")), true);
            s_mongocryptCtxMongoFeed = new Lazy<Delegates.mongocrypt_ctx_mongo_feed>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_ctx_mongo_feed>(("mongocrypt_ctx_mongo_feed")),
                true);
            s_mongocryptCtxMongoDone = new Lazy<Delegates.mongocrypt_ctx_mongo_done>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_ctx_mongo_done>(("mongocrypt_ctx_mongo_done")),
                true);

            s_mongocryptCtxNextKmsCtx = new Lazy<Delegates.mongocrypt_ctx_next_kms_ctx>(
                () => s_loader.Value
                    .GetFunction<Delegates.mongocrypt_ctx_next_kms_ctx>(("mongocrypt_ctx_next_kms_ctx")), true);
            s_mongocryptCtxRewrapManyDatakeyInit = new Lazy<Delegates.mongocrypt_ctx_rewrap_many_datakey_init>(
                () => s_loader.Value
                    .GetFunction<Delegates.mongocrypt_ctx_rewrap_many_datakey_init>(("mongocrypt_ctx_rewrap_many_datakey_init")), true);
            s_mongocryptKmsCtxEndpoint = new Lazy<Delegates.mongocrypt_kms_ctx_endpoint>(
                () => s_loader.Value
                    .GetFunction<Delegates.mongocrypt_kms_ctx_endpoint>(("mongocrypt_kms_ctx_endpoint")), true);
            s_mongocryptKmsCtxMessage = new Lazy<Delegates.mongocrypt_kms_ctx_message>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_kms_ctx_message>(("mongocrypt_kms_ctx_message")),
                true);
            s_mongocryptKmsCtxBytesNeeded = new Lazy<Delegates.mongocrypt_kms_ctx_bytes_needed>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_kms_ctx_bytes_needed>(
                    ("mongocrypt_kms_ctx_bytes_needed")), true);
            s_mongocryptKmsCtxFeed = new Lazy<Delegates.mongocrypt_kms_ctx_feed>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_kms_ctx_feed>(("mongocrypt_kms_ctx_feed")), true);
            s_mongocryptKmsCtxStatus = new Lazy<Delegates.mongocrypt_kms_ctx_status>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_kms_ctx_status>(("mongocrypt_kms_ctx_status")),
                true);
            s_mongocryptCtxKmsDone = new Lazy<Delegates.mongocrypt_ctx_kms_done>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_ctx_kms_done>(("mongocrypt_ctx_kms_done")), true);

            s_mongocryptCtxFinalize = new Lazy<Delegates.mongocrypt_ctx_finalize>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_ctx_finalize>(("mongocrypt_ctx_finalize")), true);
            s_mongocryptCtxDestroy = new Lazy<Delegates.mongocrypt_ctx_destroy>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_ctx_destroy>(("mongocrypt_ctx_destroy")), true);
            s_mongocryptKmsCtxGetKmsProvider = new Lazy<Delegates.mongocrypt_kms_ctx_get_kms_provider>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_kms_ctx_get_kms_provider>(("mongocrypt_kms_ctx_get_kms_provider")), true);

            s_mongocryptKmsCtxUsleep = new Lazy<Delegates.mongocrypt_kms_ctx_usleep>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_kms_ctx_usleep>(("mongocrypt_kms_ctx_usleep")), true);
            s_mongocryptKmsCtxFail = new Lazy<Delegates.mongocrypt_kms_ctx_fail>(
                () => s_loader.Value.GetFunction<Delegates.mongocrypt_kms_ctx_fail>(("mongocrypt_kms_ctx_fail")), true);
        }

        /// <summary>
        /// Gets the version of libmongocrypt.
        /// </summary>
        /// <value>
        /// The version.
        /// </value>
        public static string Version
        {
            get
            {
                IntPtr p = mongocrypt_version(out _);
                return Marshal.PtrToStringAnsi(p);
            }
        }

        internal static Delegates.mongocrypt_version mongocrypt_version => s_mongocryptVersion.Value;

        internal static Delegates.mongocrypt_new mongocrypt_new => s_mongocryptNew.Value;
        internal static Delegates.mongocrypt_setopt_log_handler mongocrypt_setopt_log_handler => s_mongocryptSetoptLogHandler.Value;
        internal static Delegates.mongocrypt_setopt_kms_providers mongocrypt_setopt_kms_providers => s_mongocryptSetoptKmsProviders.Value;
        internal static Delegates.mongocrypt_ctx_setopt_key_encryption_key mongocrypt_ctx_setopt_key_encryption_key => s_mongocryptCtxSetoptKeyEncryptionKey.Value;

        internal static Delegates.mongocrypt_is_crypto_available mongocrypt_is_crypto_available => s_mongocryptIsCryptoAvailable.Value;

        internal static Delegates.mongocrypt_setopt_aes_256_ecb mongocrypt_setopt_aes_256_ecb => s_mongocryptSetoptAes256Ecb.Value;
        internal static Delegates.mongocrypt_setopt_bypass_query_analysis mongocrypt_setopt_bypass_query_analysis => s_mongocryptSetoptBypassQueryAnalysis.Value;
        internal static Delegates.mongocrypt_setopt_crypto_hooks mongocrypt_setopt_crypto_hooks => s_mongocryptSetoptCryptoHooks.Value;
        internal static Delegates.mongocrypt_setopt_crypto_hook_sign_rsaes_pkcs1_v1_5 mongocrypt_setopt_crypto_hook_sign_rsaes_pkcs1_v1_5 => s_mongocryptSetoptCryptoHookSignRsaesPkcs1V15.Value;
        internal static Delegates.mongocrypt_setopt_encrypted_field_config_map mongocrypt_setopt_encrypted_field_config_map => s_mongocryptSetoptEncryptedFieldConfigMap.Value;
        internal static Delegates.mongocrypt_setopt_schema_map mongocrypt_setopt_schema_map => s_mongocryptSetoptSchemaMap.Value;
        internal static Delegates.mongocrypt_setopt_key_expiration mongocrypt_setopt_key_expiration => s_mongocryptSetoptKeyExpiration.Value;
        internal static Delegates.mongocrypt_setopt_enable_multiple_collinfo mongocrypt_setopt_enable_multiple_collinfo => s_mongocryptSetoptEnableMultipleCollinfo.Value;

        internal static Delegates.mongocrypt_setopt_append_crypt_shared_lib_search_path mongocrypt_setopt_append_crypt_shared_lib_search_path => s_mongocryptSetoptAppendCryptSharedLibSearchPath.Value;
        internal static Delegates.mongocrypt_setopt_set_crypt_shared_lib_path_override mongocrypt_setopt_set_crypt_shared_lib_path_override => s_mongocryptSetoptSetCryptSharedLibPathOverride.Value;
        internal static Delegates.mongocrypt_setopt_use_need_kms_credentials_state mongocrypt_setopt_use_need_kms_credentials_state => s_mongocryptSetoptUseNeedKmsCredentialsState.Value;
        internal static Delegates.mongocrypt_crypt_shared_lib_version_string mongocrypt_crypt_shared_lib_version_string => s_mongocryptCryptSharedLibVersionString.Value;
        internal static Delegates.mongocrypt_crypt_shared_lib_version mongocrypt_crypt_shared_lib_version => s_mongocryptCryptSharedLibVersion.Value;

        internal static Delegates.mongocrypt_init mongocrypt_init => s_mongocryptInit.Value;
        internal static Delegates.mongocrypt_destroy mongocrypt_destroy => s_mongocryptDestroy.Value;
        internal static Delegates.mongocrypt_status mongocrypt_status => s_mongocryptStatus.Value;
        internal static Delegates.mongocrypt_status_new mongocrypt_status_new => s_mongocryptStatusNew.Value;
        internal static Delegates.mongocrypt_status_destroy mongocrypt_status_destroy => s_mongocryptStatusDestroy.Value;

        internal static Delegates.mongocrypt_status_type mongocrypt_status_type => s_mongocryptStatusType.Value;
        internal static Delegates.mongocrypt_status_code mongocrypt_status_code => s_mongocryptStatusCode.Value;
        internal static Delegates.mongocrypt_status_message mongocrypt_status_message => s_mongocryptStatusMessage.Value;
        internal static Delegates.mongocrypt_status_ok mongocrypt_status_ok => s_mongocryptStatusOk.Value;
        internal static Delegates.mongocrypt_status_set mongocrypt_status_set => s_mongocryptStatusSet.Value;

        internal static Delegates.mongocrypt_binary_new mongocrypt_binary_new => s_mongocryptBinaryNew.Value;
        internal static Delegates.mongocrypt_binary_destroy mongocrypt_binary_destroy => s_mongocryptBinaryDestroy.Value;
        internal static Delegates.mongocrypt_binary_new_from_data mongocrypt_binary_new_from_data => s_mongocryptBinaryNewFromData.Value;
        internal static Delegates.mongocrypt_binary_data mongocrypt_binary_data => s_mongocryptBinaryData.Value;
        internal static Delegates.mongocrypt_binary_len mongocrypt_binary_len => s_mongocryptBinaryLen.Value;

        internal static Delegates.mongocrypt_ctx_new mongocrypt_ctx_new => s_mongocryptCtxNew.Value;
        internal static Delegates.mongocrypt_ctx_setopt_key_material mongocrypt_ctx_setopt_key_material => s_mongocryptCtxSetoptKeyMaterial.Value;
        internal static Delegates.mongocrypt_ctx_setopt_masterkey_aws mongocrypt_ctx_setopt_masterkey_aws => s_mongocryptCtxSetoptMasterkeyAws.Value;
        internal static Delegates.mongocrypt_ctx_setopt_masterkey_aws_endpoint mongocrypt_ctx_setopt_masterkey_aws_endpoint => s_mongocryptCtxSetoptMasterkeyAwsEndpoint.Value;
        internal static Delegates.mongocrypt_ctx_status mongocrypt_ctx_status => s_mongocryptCtxStatus.Value;
        internal static Delegates.mongocrypt_ctx_encrypt_init mongocrypt_ctx_encrypt_init => s_mongocryptCtxEncryptInit.Value;
        internal static Delegates.mongocrypt_ctx_decrypt_init mongocrypt_ctx_decrypt_init => s_mongocryptCtxDecryptInit.Value;
        internal static Delegates.mongocrypt_ctx_explicit_encrypt_init mongocrypt_ctx_explicit_encrypt_init => s_mongocryptCtxExplicitEncryptInit.Value;
        internal static Delegates.mongocrypt_ctx_explicit_encrypt_expression_init mongocrypt_ctx_explicit_encrypt_expression_init => s_mongocryptCtxExplicitEncryptExpressionInit.Value;
        internal static Delegates.mongocrypt_ctx_explicit_decrypt_init mongocrypt_ctx_explicit_decrypt_init => s_mongocryptCtxExplicitDecryptInit.Value;
        internal static Delegates.mongocrypt_ctx_datakey_init mongocrypt_ctx_datakey_init => s_mongocryptCtxDatakeyInit.Value;
        internal static Delegates.mongocrypt_ctx_provide_kms_providers mongocrypt_ctx_provide_kms_providers => s_mongocryptCtxProvideKmsProviders.Value;
        internal static Delegates.mongocrypt_ctx_setopt_masterkey_local mongocrypt_ctx_setopt_masterkey_local => s_mongocryptCtxSetoptMasterkeyLocal.Value;
        internal static Delegates.mongocrypt_ctx_setopt_key_id mongocrypt_ctx_setopt_key_id => s_mongocryptCtxSetoptKeyId.Value;
        internal static Delegates.mongocrypt_ctx_setopt_key_alt_name mongocrypt_ctx_setopt_key_alt_name => s_mongocryptCtxSetoptKeyAltName.Value;
        internal static Delegates.mongocrypt_ctx_setopt_algorithm mongocrypt_ctx_setopt_algorithm => s_mongocryptCtxSetoptAlgorithm.Value;
        internal static Delegates.mongocrypt_ctx_setopt_algorithm_range mongocrypt_ctx_setopt_algorithm_range => s_mongocryptCtxSetoptAlgorithmRange.Value;
        internal static Delegates.mongocrypt_ctx_setopt_algorithm_text mongocrypt_ctx_setopt_algorithm_text => s_mongocryptCtxSetoptAlgorithmText.Value;
        internal static Delegates.mongocrypt_ctx_setopt_contention_factor mongocrypt_ctx_setopt_contention_factor => s_mongocryptCtxSetoptContentionFactor.Value;
        internal static Delegates.mongocrypt_ctx_setopt_query_type mongocrypt_ctx_setopt_query_type => s_mongocryptCtxSetoptQueryType.Value;
        internal static Delegates.mongocrypt_setopt_retry_kms mongocrypt_setopt_retry_kms => s_mongocryptSetoptRetryKms.Value;

        internal static Delegates.mongocrypt_ctx_state mongocrypt_ctx_state => s_mongocryptCtxState.Value;
        internal static Delegates.mongocrypt_ctx_mongo_op mongocrypt_ctx_mongo_op => s_mongocryptCtxMongoOp.Value;
        internal static Delegates.mongocrypt_ctx_mongo_feed mongocrypt_ctx_mongo_feed => s_mongocryptCtxMongoFeed.Value;
        internal static Delegates.mongocrypt_ctx_mongo_done mongocrypt_ctx_mongo_done => s_mongocryptCtxMongoDone.Value;

        internal static Delegates.mongocrypt_ctx_next_kms_ctx mongocrypt_ctx_next_kms_ctx => s_mongocryptCtxNextKmsCtx.Value;
        internal static Delegates.mongocrypt_ctx_rewrap_many_datakey_init mongocrypt_ctx_rewrap_many_datakey_init => s_mongocryptCtxRewrapManyDatakeyInit.Value;
        internal static Delegates.mongocrypt_kms_ctx_endpoint mongocrypt_kms_ctx_endpoint => s_mongocryptKmsCtxEndpoint.Value;
        internal static Delegates.mongocrypt_kms_ctx_message mongocrypt_kms_ctx_message => s_mongocryptKmsCtxMessage.Value;
        internal static Delegates.mongocrypt_kms_ctx_bytes_needed mongocrypt_kms_ctx_bytes_needed => s_mongocryptKmsCtxBytesNeeded.Value;
        internal static Delegates.mongocrypt_kms_ctx_feed mongocrypt_kms_ctx_feed => s_mongocryptKmsCtxFeed.Value;
        internal static Delegates.mongocrypt_kms_ctx_status mongocrypt_kms_ctx_status => s_mongocryptKmsCtxStatus.Value;
        internal static Delegates.mongocrypt_ctx_kms_done mongocrypt_ctx_kms_done => s_mongocryptCtxKmsDone.Value;
        internal static Delegates.mongocrypt_ctx_finalize mongocrypt_ctx_finalize => s_mongocryptCtxFinalize.Value;
        internal static Delegates.mongocrypt_ctx_destroy mongocrypt_ctx_destroy => s_mongocryptCtxDestroy.Value;
        internal static Delegates.mongocrypt_kms_ctx_get_kms_provider mongocrypt_kms_ctx_get_kms_provider => s_mongocryptKmsCtxGetKmsProvider.Value;

        internal static Delegates.mongocrypt_kms_ctx_usleep mongocrypt_kms_ctx_usleep => s_mongocryptKmsCtxUsleep.Value;
        internal static Delegates.mongocrypt_kms_ctx_fail mongocrypt_kms_ctx_fail => s_mongocryptKmsCtxFail.Value;

        private static readonly Lazy<LibraryLoader> s_loader = new Lazy<LibraryLoader>(
            () => new LibraryLoader(), true);
        private static readonly Lazy<Delegates.mongocrypt_version> s_mongocryptVersion;
        private static readonly Lazy<Delegates.mongocrypt_new> s_mongocryptNew;
        private static readonly Lazy<Delegates.mongocrypt_setopt_log_handler> s_mongocryptSetoptLogHandler;

        private static readonly Lazy<Delegates.mongocrypt_setopt_kms_providers> s_mongocryptSetoptKmsProviders;
        private static readonly Lazy<Delegates.mongocrypt_ctx_setopt_key_encryption_key> s_mongocryptCtxSetoptKeyEncryptionKey;

        private static readonly Lazy<Delegates.mongocrypt_is_crypto_available> s_mongocryptIsCryptoAvailable;

        private static readonly Lazy<Delegates.mongocrypt_setopt_aes_256_ecb> s_mongocryptSetoptAes256Ecb;
        private static readonly Lazy<Delegates.mongocrypt_setopt_bypass_query_analysis> s_mongocryptSetoptBypassQueryAnalysis;
        private static readonly Lazy<Delegates.mongocrypt_setopt_crypto_hooks> s_mongocryptSetoptCryptoHooks;
        private static readonly Lazy<Delegates.mongocrypt_setopt_crypto_hook_sign_rsaes_pkcs1_v1_5> s_mongocryptSetoptCryptoHookSignRsaesPkcs1V15;
        private static readonly Lazy<Delegates.mongocrypt_setopt_encrypted_field_config_map> s_mongocryptSetoptEncryptedFieldConfigMap;
        private static readonly Lazy<Delegates.mongocrypt_setopt_schema_map> s_mongocryptSetoptSchemaMap;
        private static readonly Lazy<Delegates.mongocrypt_setopt_enable_multiple_collinfo> s_mongocryptSetoptEnableMultipleCollinfo;
        private static readonly Lazy<Delegates.mongocrypt_setopt_key_expiration> s_mongocryptSetoptKeyExpiration;

        private static readonly Lazy<Delegates.mongocrypt_setopt_append_crypt_shared_lib_search_path> s_mongocryptSetoptAppendCryptSharedLibSearchPath;
        private static readonly Lazy<Delegates.mongocrypt_setopt_set_crypt_shared_lib_path_override> s_mongocryptSetoptSetCryptSharedLibPathOverride;
        private static readonly Lazy<Delegates.mongocrypt_setopt_use_need_kms_credentials_state> s_mongocryptSetoptUseNeedKmsCredentialsState;
        private static readonly Lazy<Delegates.mongocrypt_crypt_shared_lib_version_string> s_mongocryptCryptSharedLibVersionString;
        private static readonly Lazy<Delegates.mongocrypt_crypt_shared_lib_version> s_mongocryptCryptSharedLibVersion;

        private static readonly Lazy<Delegates.mongocrypt_init> s_mongocryptInit;
        private static readonly Lazy<Delegates.mongocrypt_destroy> s_mongocryptDestroy;

        private static readonly Lazy<Delegates.mongocrypt_status> s_mongocryptStatus;

        private static readonly Lazy<Delegates.mongocrypt_status_new> s_mongocryptStatusNew;
        private static readonly Lazy<Delegates.mongocrypt_status_destroy> s_mongocryptStatusDestroy;
        private static readonly Lazy<Delegates.mongocrypt_status_type> s_mongocryptStatusType;
        private static readonly Lazy<Delegates.mongocrypt_status_code> s_mongocryptStatusCode;
        private static readonly Lazy<Delegates.mongocrypt_status_message> s_mongocryptStatusMessage;
        private static readonly Lazy<Delegates.mongocrypt_status_ok> s_mongocryptStatusOk;
        private static readonly Lazy<Delegates.mongocrypt_status_set> s_mongocryptStatusSet;

        private static readonly Lazy<Delegates.mongocrypt_binary_new> s_mongocryptBinaryNew;
        private static readonly Lazy<Delegates.mongocrypt_binary_destroy> s_mongocryptBinaryDestroy;
        private static readonly Lazy<Delegates.mongocrypt_binary_new_from_data> s_mongocryptBinaryNewFromData;
        private static readonly Lazy<Delegates.mongocrypt_binary_data> s_mongocryptBinaryData;
        private static readonly Lazy<Delegates.mongocrypt_binary_len> s_mongocryptBinaryLen;

        private static readonly Lazy<Delegates.mongocrypt_ctx_new> s_mongocryptCtxNew;

        private static readonly Lazy<Delegates.mongocrypt_ctx_setopt_key_material> s_mongocryptCtxSetoptKeyMaterial;
        private static readonly Lazy<Delegates.mongocrypt_ctx_setopt_masterkey_aws> s_mongocryptCtxSetoptMasterkeyAws;
        private static readonly Lazy<Delegates.mongocrypt_ctx_setopt_masterkey_aws_endpoint> s_mongocryptCtxSetoptMasterkeyAwsEndpoint;

        private static readonly Lazy<Delegates.mongocrypt_ctx_status> s_mongocryptCtxStatus;
        private static readonly Lazy<Delegates.mongocrypt_ctx_encrypt_init> s_mongocryptCtxEncryptInit;
        private static readonly Lazy<Delegates.mongocrypt_ctx_decrypt_init> s_mongocryptCtxDecryptInit;

        private static readonly Lazy<Delegates.mongocrypt_ctx_explicit_encrypt_init> s_mongocryptCtxExplicitEncryptInit;
        private static readonly Lazy<Delegates.mongocrypt_ctx_explicit_encrypt_expression_init> s_mongocryptCtxExplicitEncryptExpressionInit;

        private static readonly Lazy<Delegates.mongocrypt_ctx_explicit_decrypt_init> s_mongocryptCtxExplicitDecryptInit;

        private static readonly Lazy<Delegates.mongocrypt_ctx_datakey_init> s_mongocryptCtxDatakeyInit;
        private static readonly Lazy<Delegates.mongocrypt_ctx_provide_kms_providers> s_mongocryptCtxProvideKmsProviders;

        private static readonly Lazy<Delegates.mongocrypt_ctx_setopt_masterkey_local> s_mongocryptCtxSetoptMasterkeyLocal;

        private static readonly Lazy<Delegates.mongocrypt_ctx_setopt_key_id> s_mongocryptCtxSetoptKeyId;
        private static readonly Lazy<Delegates.mongocrypt_ctx_setopt_key_alt_name> s_mongocryptCtxSetoptKeyAltName;
        private static readonly Lazy<Delegates.mongocrypt_ctx_setopt_algorithm> s_mongocryptCtxSetoptAlgorithm;
        private static readonly Lazy<Delegates.mongocrypt_ctx_setopt_algorithm_range> s_mongocryptCtxSetoptAlgorithmRange;
        private static readonly Lazy<Delegates.mongocrypt_ctx_setopt_algorithm_text> s_mongocryptCtxSetoptAlgorithmText;
        private static readonly Lazy<Delegates.mongocrypt_ctx_setopt_contention_factor> s_mongocryptCtxSetoptContentionFactor;
        private static readonly Lazy<Delegates.mongocrypt_ctx_setopt_query_type> s_mongocryptCtxSetoptQueryType;

        private static readonly Lazy<Delegates.mongocrypt_ctx_state> s_mongocryptCtxState;
        private static readonly Lazy<Delegates.mongocrypt_ctx_mongo_op> s_mongocryptCtxMongoOp;
        private static readonly Lazy<Delegates.mongocrypt_ctx_mongo_feed> s_mongocryptCtxMongoFeed;
        private static readonly Lazy<Delegates.mongocrypt_ctx_mongo_done> s_mongocryptCtxMongoDone;

        private static readonly Lazy<Delegates.mongocrypt_ctx_next_kms_ctx> s_mongocryptCtxNextKmsCtx;
        private static readonly Lazy<Delegates.mongocrypt_ctx_rewrap_many_datakey_init> s_mongocryptCtxRewrapManyDatakeyInit;
        private static readonly Lazy<Delegates.mongocrypt_kms_ctx_endpoint> s_mongocryptKmsCtxEndpoint;
        private static readonly Lazy<Delegates.mongocrypt_kms_ctx_message> s_mongocryptKmsCtxMessage;
        private static readonly Lazy<Delegates.mongocrypt_kms_ctx_bytes_needed> s_mongocryptKmsCtxBytesNeeded;
        private static readonly Lazy<Delegates.mongocrypt_kms_ctx_feed> s_mongocryptKmsCtxFeed;
        private static readonly Lazy<Delegates.mongocrypt_kms_ctx_status> s_mongocryptKmsCtxStatus;
        private static readonly Lazy<Delegates.mongocrypt_ctx_kms_done> s_mongocryptCtxKmsDone;
        private static readonly Lazy<Delegates.mongocrypt_ctx_finalize> s_mongocryptCtxFinalize;
        private static readonly Lazy<Delegates.mongocrypt_ctx_destroy> s_mongocryptCtxDestroy;
        private static readonly Lazy<Delegates.mongocrypt_kms_ctx_get_kms_provider> s_mongocryptKmsCtxGetKmsProvider;

        private static readonly Lazy<Delegates.mongocrypt_kms_ctx_usleep> s_mongocryptKmsCtxUsleep;
        private static readonly Lazy<Delegates.mongocrypt_kms_ctx_fail> s_mongocryptKmsCtxFail;
        private static readonly Lazy<Delegates.mongocrypt_setopt_retry_kms> s_mongocryptSetoptRetryKms;

        internal enum StatusType
        {
            MONGOCRYPT_STATUS_OK = 0,
            MONGOCRYPT_STATUS_ERROR_CLIENT,
            MONGOCRYPT_STATUS_ERROR_KMS
        }

        internal class Delegates
        {
            // NOTE: Bool is expected to be 4 bytes during marshalling so we need to overwite it
            // https://blogs.msdn.microsoft.com/jaredpar/2008/10/14/pinvoke-and-bool-or-should-i-say-bool/
            public delegate IntPtr mongocrypt_version(out uint length);

            public delegate MongoCryptSafeHandle mongocrypt_new();

            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_is_crypto_available();

            public delegate void LogCallback([MarshalAs(UnmanagedType.I4)] LogLevel level, IntPtr messasge,
                uint message_length, IntPtr context);

            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_setopt_log_handler(MongoCryptSafeHandle handle,
                [MarshalAs(UnmanagedType.FunctionPtr)] LogCallback log_fn, IntPtr log_ctx);

            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_setopt_kms_providers(
                MongoCryptSafeHandle handle, BinarySafeHandle kms_providers);

            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_ctx_setopt_key_encryption_key(
                ContextSafeHandle handle, BinarySafeHandle bin);

            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool HashCallback(
                IntPtr ctx,
                IntPtr @in,
                IntPtr @out,
                IntPtr status);

            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool CryptoHmacCallback(
                IntPtr ctx,
                IntPtr key,
                IntPtr @in,
                IntPtr @out,
                IntPtr status);

            /// <summary>
            /// typedef bool (*mongocrypt_crypto_fn) (
            ///     void *ctx,
            ///      mongocrypt_binary_t* key,
            ///      mongocrypt_binary_t *iv,
            ///      mongocrypt_binary_t*in,
            ///      mongocrypt_binary_t*out,
            ///      uint32_t* bytes_written,
            ///      mongocrypt_status_t *status);
            /// </summary>
            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool CryptoCallback(
                IntPtr ctx,
                IntPtr key,
                IntPtr iv,
                IntPtr @in,
                IntPtr @out,
                ref uint bytes_written,
                IntPtr status);

            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool RandomCallback(
                IntPtr ctx,
                IntPtr @out,
                uint count,
                IntPtr statusPtr);

            /// <summary>
            /// bool mongocrypt_setopt_aes_256_ecb(mongocrypt_t* crypt, mongocrypt_crypto_fn aes_256_ecb_encrypt, void* ctx);
            /// </summary>
            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_setopt_aes_256_ecb(
                MongoCryptSafeHandle handle,
                [MarshalAs(UnmanagedType.FunctionPtr)] CryptoCallback aes_256_ecb_encrypt,
                IntPtr ctx);

            /// <summary>
            /// void mongocrypt_setopt_bypass_query_analysis(mongocrypt_t* crypt);
            /// </summary>
            public delegate void mongocrypt_setopt_bypass_query_analysis(MongoCryptSafeHandle handle);
            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_setopt_crypto_hooks(
                MongoCryptSafeHandle handle,
                [MarshalAs(UnmanagedType.FunctionPtr)] CryptoCallback aes_256_cbc_encrypt,
                [MarshalAs(UnmanagedType.FunctionPtr)] CryptoCallback aes_256_cbc_decrypt,
                [MarshalAs(UnmanagedType.FunctionPtr)] RandomCallback random,
                [MarshalAs(UnmanagedType.FunctionPtr)] CryptoHmacCallback hmac_sha_512,
                [MarshalAs(UnmanagedType.FunctionPtr)] CryptoHmacCallback hmac_sha_256,
                [MarshalAs(UnmanagedType.FunctionPtr)] HashCallback mongocrypt_hash_fn,
                IntPtr ctx);
            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_setopt_crypto_hook_sign_rsaes_pkcs1_v1_5(
                MongoCryptSafeHandle handle,
                [MarshalAs(UnmanagedType.FunctionPtr)] CryptoHmacCallback sign_rsaes_pkcs1_v1_5,
                IntPtr sign_ctx);
            /// <summary>
            /// bool mongocrypt_setopt_encrypted_field_config_map(mongocrypt_t* crypt, mongocrypt_binary_t* efc_map)
            /// </summary>
            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_setopt_encrypted_field_config_map(MongoCryptSafeHandle handle, BinarySafeHandle efc_map);
            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_setopt_schema_map(MongoCryptSafeHandle handle, BinarySafeHandle schema);
            /// <summary>
            /// bool mongocrypt_setopt_enable_multiple_collinfo(mongocrypt_t *crypt);
            /// </summary>
            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_setopt_enable_multiple_collinfo(MongoCryptSafeHandle handle);
            /// <summary>
            /// void mongocrypt_setopt_append_crypt_shared_lib_search_path(mongocrypt_t* crypt, const char* path);
            /// </summary>
            public delegate void mongocrypt_setopt_append_crypt_shared_lib_search_path(MongoCryptSafeHandle handle, [MarshalAs(UnmanagedType.LPStr)] string path);
            /// <summary>
            /// void mongocrypt_setopt_set_crypt_shared_lib_path_override(mongocrypt_t* crypt, const char* path);
            /// </summary>
            public delegate void mongocrypt_setopt_set_crypt_shared_lib_path_override(MongoCryptSafeHandle handle, [MarshalAs(UnmanagedType.LPStr)] string path);
            /// <summary>
            /// void mongocrypt_setopt_use_need_kms_credentials_state(mongocrypt_t* crypt);
            /// </summary>
            /// <param name="handle"></param>
            public delegate void mongocrypt_setopt_use_need_kms_credentials_state(MongoCryptSafeHandle handle);
            /// <summary>
            /// const char * mongocrypt_crypt_shared_lib_version_string(const mongocrypt_t* crypt, uint32_t *len);
            /// </summary>
            public delegate IntPtr mongocrypt_crypt_shared_lib_version_string(MongoCryptSafeHandle handle, out uint length);
            /// <summary>
            /// uint64_t mongocrypt_crypt_shared_lib_version(const mongocrypt_t* crypt);
            /// </summary>
            public delegate ulong mongocrypt_crypt_shared_lib_version(MongoCryptSafeHandle handle);

            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_init(MongoCryptSafeHandle handle);

            public delegate void mongocrypt_destroy(IntPtr ptr);

            public delegate bool mongocrypt_status(MongoCryptSafeHandle handle, StatusSafeHandle ptr);

            public delegate StatusSafeHandle mongocrypt_status_new();

            public delegate void mongocrypt_status_destroy(IntPtr ptr);

            public delegate StatusType mongocrypt_status_type(StatusSafeHandle ptr);

            public delegate uint mongocrypt_status_code(StatusSafeHandle ptr);

            public delegate IntPtr mongocrypt_status_message(StatusSafeHandle ptr, out uint length);

            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_status_ok(StatusSafeHandle ptr);

            // currently it does nothing due to MONGOCRYPT-257
            public delegate void mongocrypt_status_set(StatusSafeHandle ptr, int type, uint code, IntPtr msg, int length);

            public delegate BinarySafeHandle mongocrypt_binary_new();

            public delegate void mongocrypt_binary_destroy(IntPtr ptr);

            public delegate BinarySafeHandle mongocrypt_binary_new_from_data(IntPtr ptr, uint len);

            public delegate IntPtr mongocrypt_binary_data(BinarySafeHandle handle);

            public delegate uint mongocrypt_binary_len(BinarySafeHandle handle);

            public delegate ContextSafeHandle mongocrypt_ctx_new(MongoCryptSafeHandle handle);
            /// <summary>
            /// bool mongocrypt_ctx_setopt_key_material(mongocrypt_ctx_t* ctx, mongocrypt_binary_t* key_material)
            /// </summary>
            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_ctx_setopt_key_material(ContextSafeHandle handle, BinarySafeHandle key_material);

            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_ctx_setopt_masterkey_aws(ContextSafeHandle handle, IntPtr region,
                int region_len, IntPtr cmk, int cmk_len);
            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_ctx_setopt_masterkey_aws_endpoint(
                ContextSafeHandle handle,
                IntPtr endpoint,
                int endpoint_len);
            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_ctx_status(ContextSafeHandle handle, StatusSafeHandle status);

            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_ctx_encrypt_init(ContextSafeHandle handle, IntPtr ns, int length,
                BinarySafeHandle binary);

            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_ctx_decrypt_init(ContextSafeHandle handle, BinarySafeHandle binary);

            /// <summary>
            /// bool mongocrypt_ctx_explicit_encrypt_init(mongocrypt_ctx_t* ctx, mongocrypt_binary_t* msg)
            /// </summary>
            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_ctx_explicit_encrypt_init(ContextSafeHandle handle, BinarySafeHandle binary);
            /// <summary>
            /// bool mongocrypt_ctx_explicit_encrypt_expression_init(mongocrypt_ctx_t* ctx, mongocrypt_binary_t* msg)
            /// </summary>
            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_ctx_explicit_encrypt_expression_init(ContextSafeHandle handle, BinarySafeHandle msg);

            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool
                mongocrypt_ctx_explicit_decrypt_init(ContextSafeHandle handle, BinarySafeHandle binary);

            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_ctx_datakey_init(ContextSafeHandle handle);

            /// <summary>
            /// bool mongocrypt_ctx_provide_kms_providers(mongocrypt_ctx_t* ctx, mongocrypt_binary_t* kms_providers_definition);
            /// </summary>
            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_ctx_provide_kms_providers(ContextSafeHandle handle, BinarySafeHandle kms_providers_definition);

            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_ctx_setopt_schema_map(ContextSafeHandle handle, BinarySafeHandle binary);

            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_ctx_setopt_masterkey_local(ContextSafeHandle handle);

            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_ctx_setopt_key_alt_name(ContextSafeHandle handle, BinarySafeHandle binary);

            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_ctx_setopt_key_id(ContextSafeHandle handle, BinarySafeHandle binary);

            /// <summary>
            /// bool mongocrypt_ctx_setopt_algorithm(mongocrypt_ctx_t* ctx, const char* algorithm, int len);
            /// </summary>
            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_ctx_setopt_algorithm(ContextSafeHandle handle, [MarshalAs(UnmanagedType.LPStr)] string algorithm, int length);

            /// <summary>
            /// bool mongocrypt_ctx_setopt_algorithm_range(mongocrypt_ctx_t* ctx, mongocrypt_binary_t* opts);
            /// </summary>
            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_ctx_setopt_algorithm_range(ContextSafeHandle handle, BinarySafeHandle opts);

            /// <summary>
            /// bool mongocrypt_ctx_setopt_algorithm_text(mongocrypt_ctx_t* ctx, mongocrypt_binary_t* opts);
            /// </summary>
            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_ctx_setopt_algorithm_text(ContextSafeHandle handle, BinarySafeHandle opts);

            /// <summary>
            /// bool mongocrypt_ctx_setopt_contention_factor(mongocrypt_ctx_t* ctx, int64_t contention_factor);
            /// </summary>
            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_ctx_setopt_contention_factor(ContextSafeHandle ctx, long contention_factor);

            /// <summary>
            /// bool mongocrypt_ctx_setopt_query_type(mongocrypt_ctx_t* ctx, const char* query_type, int len)
            /// </summary>
            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_ctx_setopt_query_type(ContextSafeHandle ctx, [MarshalAs(UnmanagedType.LPStr)] string query_type, int length);

            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_setopt_retry_kms(MongoCryptSafeHandle handle, bool enable);

            /// <summary>
            /// bool mongocrypt_setopt_key_expiration(mongocrypt_t *crypt, uint64_t cache_expiration_ms)
            /// </summary>
            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_setopt_key_expiration(MongoCryptSafeHandle handle, ulong cache_expiration_ms);

            public delegate CryptContext.StateCode mongocrypt_ctx_state(ContextSafeHandle handle);

            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_ctx_mongo_op(ContextSafeHandle handle, BinarySafeHandle bsonOp);

            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_ctx_mongo_feed(ContextSafeHandle handle, BinarySafeHandle reply);

            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_ctx_mongo_done(ContextSafeHandle handle);

            public delegate IntPtr mongocrypt_ctx_next_kms_ctx(ContextSafeHandle handle);

            /// <summary>
            /// bool mongocrypt_ctx_rewrap_many_datakey_init(mongocrypt_ctx_t* ctx, mongocrypt_binary_t* filter);
            /// </summary>
            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_ctx_rewrap_many_datakey_init(ContextSafeHandle handle, BinarySafeHandle filter);

            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_kms_ctx_endpoint(IntPtr handle, ref IntPtr endpoint);

            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_kms_ctx_message(IntPtr handle, BinarySafeHandle binary);

            public delegate uint mongocrypt_kms_ctx_bytes_needed(IntPtr handle);

            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_kms_ctx_feed(IntPtr handle, BinarySafeHandle binary);

            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_kms_ctx_status(IntPtr handle, StatusSafeHandle status);

            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_ctx_kms_done(ContextSafeHandle handle);

            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_ctx_finalize(ContextSafeHandle handle, BinarySafeHandle binary);

            public delegate void mongocrypt_ctx_destroy(IntPtr ptr);
            public delegate IntPtr mongocrypt_kms_ctx_get_kms_provider(IntPtr handle, out uint length);

            public delegate long mongocrypt_kms_ctx_usleep(IntPtr handle);

            [return: MarshalAs(UnmanagedType.I1)]
            public delegate bool mongocrypt_kms_ctx_fail(IntPtr handle);
        }
    }
}
