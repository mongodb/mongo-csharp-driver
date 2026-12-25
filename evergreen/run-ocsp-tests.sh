#!/usr/bin/env bash

set -o errexit  # Exit the script with error if any of the commands fail

# Runs the OCSP tests: installs the OCSP CA into the OS trust store, then delegates to run-tests.sh.
# The OCSP tests rely on the OS trust store (no test certificate validation callback is used),
# so that the real platform chain building and revocation checking is exercised.
#
# Environment variables used as input:
#   OCSP_TLS_SHOULD_SUCCEED   Required. Values are true/false
#   OCSP_ALGORITHM            Required. Values are rsa/ecdsa
#   DRIVERS_TOOLS             Base path of the drivers-evergreen-tools project
#   OS                        Operating system. Only Windows is supported by the OCSP tests
#   AUTH, TOPOLOGY, MONGODB_URI, FRAMEWORK   Passed through to run-tests.sh

: "${OCSP_TLS_SHOULD_SUCCEED:?OCSP_TLS_SHOULD_SUCCEED must be set to true/false}"
: "${OCSP_ALGORITHM:?OCSP_ALGORITHM must be set to rsa/ecdsa}"

if [[ ! "$OS" =~ Windows|windows ]]; then
  echo "The OCSP tests are supported on Windows only. OS: ${OS}"
  exit 1
fi

# Make the test CAs trusted by the OS
for ca_file in "${DRIVERS_TOOLS}/.evergreen/x509gen/ca.pem" "${DRIVERS_TOOLS}/.evergreen/ocsp/${OCSP_ALGORITHM}/ca.pem"; do
  echo "CA.pem certificate ${ca_file}"
  certutil.exe -addstore "Root" "${ca_file}"
done

certutil.exe -urlcache localhost delete # clear the OS-level cache of all entries with the URL "localhost"

export SSL="ssl"
export TLS_CHECK_REVOCATION="true"
export TEST_CATEGORY="OCSP"
export CA_CERTIFICATE=""

. ./evergreen/run-tests.sh
