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

namespace MongoDB.Driver.Encryption;

/// <summary>
/// A LibMongoCrypt Status
/// </summary>
/// <seealso cref="System.IDisposable" />
internal class Status : IDisposable
{
    public Status()
    {
        Handle = Library.mongocrypt_status_new();
    }

    public Status(StatusSafeHandle handle)
    {
        Handle = handle;
    }

    public void Check(IStatus status)
    {
        status.Check(this);
        ThrowExceptionIfNeeded();
    }

    public void SetStatus(uint code, string msg)
    {
        var stringPointer = Marshal.StringToHGlobalAnsi(msg);
        try
        {
            Library.mongocrypt_status_set(Handle, (int)Library.StatusType.MONGOCRYPT_STATUS_ERROR_CLIENT, code, stringPointer, -1);
        }
        finally
        {
            Marshal.FreeHGlobal(stringPointer);
        }
    }

    #region IDisposable
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        // Adapted from: https://docs.microsoft.com/en-us/dotnet/api/system.runtime.interopservices.safehandle?view=netcore-3.0
        if (Handle != null && !Handle.IsInvalid)
        {
            // Free the handle
            Handle.Dispose();
        }
    }
    #endregion

    internal StatusSafeHandle Handle { get; }

    internal void ThrowExceptionIfNeeded()
    {
        if (!Library.mongocrypt_status_ok(Handle))
        {
            var statusType = Library.mongocrypt_status_type(Handle);
            var statusCode = Library.mongocrypt_status_code(Handle);

            uint length;
            IntPtr msgPtr = Library.mongocrypt_status_message(Handle, out length);
            var message = Marshal.PtrToStringAnsi(msgPtr);

            throw new CryptException(statusType, statusCode, message);
        }
    }
}
