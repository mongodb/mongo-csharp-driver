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
using System.IO;

namespace MongoDB.Bson.IO;

/// <summary>
/// Represents a BSON writer to a BSON Stream.
/// </summary>
public class BsonBinaryWriter : BsonWriter
{
    private BsonBinaryWriterContext _context;
    private readonly Stack<BsonBinaryWriterContext> _contextStack = new(4);

    /// <summary>
    /// Initializes a new instance of the BsonBinaryWriter class.
    /// </summary>
    /// <param name="stream">A stream. The BsonBinaryWriter does not own the stream and will not Dispose it.</param>
    public BsonBinaryWriter(Stream stream)
        : this(stream, BsonBinaryWriterSettings.Defaults)
    {
    }

    /// <summary>
    /// Initializes a new instance of the BsonBinaryWriter class.
    /// </summary>
    /// <param name="stream">A stream. The BsonBinaryWriter does not own the stream and will not Dispose it.</param>
    /// <param name="settings">The BsonBinaryWriter settings.</param>
    public BsonBinaryWriter(Stream stream, BsonBinaryWriterSettings settings)
        : base(settings)
    {
        if (stream == null)
        {
            throw new ArgumentNullException(nameof(stream));
        }
        if (!stream.CanSeek)
        {
            throw new ArgumentException("The stream must be capable of seeking.", nameof(stream));
        }

        BaseStream = stream;
        BsonStream = (stream as BsonStream) ?? new BsonStreamAdapter(stream);

        _context = new(ContextType.TopLevel, 0);
        State = BsonWriterState.Initial;
    }

    /// <summary>
    /// Gets the base stream.
    /// </summary>
    /// <value>
    /// The base stream.
    /// </value>
    public Stream BaseStream { get; }

    /// <summary>
    /// Gets the BSON stream.
    /// </summary>
    /// <value>
    /// The BSON stream.
    /// </value>
    public BsonStream BsonStream { get; }

    /// <inheritdoc />
    public override long Position
    {
        get { return BaseStream.Position; }
    }

    /// <summary>
    /// Gets the settings of the writer.
    /// </summary>
    public new BsonBinaryWriterSettings Settings
    {
        get { return (BsonBinaryWriterSettings)base.Settings; }
    }

    /// <summary>
    /// Closes the writer. Also closes the base stream.
    /// </summary>
    public override void Close()
    {
        // Close can be called on Disposed objects
        if (State != BsonWriterState.Closed)
        {
            if (State == BsonWriterState.Done)
            {
                Flush();
            }
            _context = default;
            State = BsonWriterState.Closed;
        }
    }

    /// <summary>
    /// Flushes any pending data to the output destination.
    /// </summary>
    public override void Flush()
    {
        if (Disposed) { throw new ObjectDisposedException(nameof(BsonBinaryWriter)); }
        if (State == BsonWriterState.Closed)
        {
            throw new InvalidOperationException($"{nameof(Flush)} called on closed {nameof(BsonWriter)}.");
        }
        if (State != BsonWriterState.Done)
        {
            throw new InvalidOperationException($"{nameof(Flush)} called before {nameof(BsonBinaryWriter)} was finished writing to buffer.");
        }
        BsonStream.Flush();
    }

#pragma warning disable 618 // about obsolete BsonBinarySubType.OldBinary
    /// <summary>
    /// Writes BSON binary data to the writer.
    /// </summary>
    /// <param name="binaryData">The binary data.</param>
    public override void WriteBinaryData(BsonBinaryData binaryData)
    {
        if (Disposed) { throw new ObjectDisposedException(nameof(BsonBinaryWriter)); }
        if (State != BsonWriterState.Value)
        {
            ThrowInvalidState("WriteBinaryData", BsonWriterState.Value);
        }

        var bytes = binaryData.Bytes;
        var subType = binaryData.SubType;
        if (subType == BsonBinarySubType.OldBinary && Settings.FixOldBinarySubTypeOnOutput)
        {
            subType = BsonBinarySubType.Binary; // replace obsolete OldBinary with new Binary sub type
        }

        BsonStream.WriteBsonType(BsonType.Binary);
        WriteNameHelper();
        if (subType == BsonBinarySubType.OldBinary)
        {
            // sub type OldBinary has two sizes (for historical reasons)
            BsonStream.WriteInt32(bytes.Length + 4);
            BsonStream.WriteBinarySubType(subType);
            BsonStream.WriteInt32(bytes.Length);
        }
        else
        {
            BsonStream.WriteInt32(bytes.Length);
            BsonStream.WriteBinarySubType(subType);
        }
        BsonStream.WriteBytes(bytes, 0, bytes.Length);

        State = GetNextState();
    }
#pragma warning restore 618

    /// <summary>
    /// Writes a BSON Boolean to the writer.
    /// </summary>
    /// <param name="value">The Boolean value.</param>
    public override void WriteBoolean(bool value)
    {
        if (Disposed) { throw new ObjectDisposedException(nameof(BsonBinaryWriter)); }
        if (State != BsonWriterState.Value)
        {
            ThrowInvalidState("WriteBoolean", BsonWriterState.Value);
        }

        BsonStream.WriteBsonType(BsonType.Boolean);
        WriteNameHelper();
        BsonStream.WriteBoolean(value);

        State = GetNextState();
    }

    /// <summary>
    /// Writes BSON binary data to the writer.
    /// </summary>
    /// <param name="bytes">The bytes.</param>
    public override void WriteBytes(byte[] bytes)
    {
        if (Disposed) { throw new ObjectDisposedException(nameof(BsonBinaryWriter)); }
        if (State != BsonWriterState.Value)
        {
            ThrowInvalidState("WriteBytes", BsonWriterState.Value);
        }

        BsonStream.WriteBsonType(BsonType.Binary);
        WriteNameHelper();
        BsonStream.WriteInt32(bytes.Length);
        BsonStream.WriteBinarySubType(BsonBinarySubType.Binary);
        BsonStream.WriteBytes(bytes, 0, bytes.Length);

        State = GetNextState();
    }

    /// <summary>
    /// Writes a BSON DateTime to the writer.
    /// </summary>
    /// <param name="value">The number of milliseconds since the Unix epoch.</param>
    public override void WriteDateTime(long value)
    {
        if (Disposed) { throw new ObjectDisposedException(nameof(BsonBinaryWriter)); }
        if (State != BsonWriterState.Value)
        {
            ThrowInvalidState("WriteDateTime", BsonWriterState.Value);
        }

        BsonStream.WriteBsonType(BsonType.DateTime);
        WriteNameHelper();
        BsonStream.WriteInt64(value);

        State = GetNextState();
    }

    /// <inheritdoc />
    public override void WriteDecimal128(Decimal128 value)
    {
        if (Disposed) { throw new ObjectDisposedException(nameof(BsonBinaryWriter)); }
        if (State != BsonWriterState.Value)
        {
            ThrowInvalidState(nameof(WriteDecimal128), BsonWriterState.Value);
        }

        BsonStream.WriteBsonType(BsonType.Decimal128);
        WriteNameHelper();
        BsonStream.WriteDecimal128(value);

        State = GetNextState();
    }

    /// <summary>
    /// Writes a BSON Double to the writer.
    /// </summary>
    /// <param name="value">The Double value.</param>
    public override void WriteDouble(double value)
    {
        if (Disposed) { throw new ObjectDisposedException(nameof(BsonBinaryWriter)); }
        if (State != BsonWriterState.Value)
        {
            ThrowInvalidState("WriteDouble", BsonWriterState.Value);
        }

        BsonStream.WriteBsonType(BsonType.Double);
        WriteNameHelper();
        BsonStream.WriteDouble(value);

        State = GetNextState();
    }

    /// <summary>
    /// Writes the end of a BSON array to the writer.
    /// </summary>
    public override void WriteEndArray()
    {
        if (Disposed) { throw new ObjectDisposedException(nameof(BsonBinaryWriter)); }
        if (State != BsonWriterState.Value)
        {
            ThrowInvalidState("WriteEndArray", BsonWriterState.Value);
        }
        if (_context.ContextType != ContextType.Array)
        {
            ThrowInvalidContextType("WriteEndArray", _context.ContextType, ContextType.Array);
        }

        base.WriteEndArray();
        BsonStream.WriteByte(0);
        BackpatchSize(); // size of document

        PopContext();
        State = GetNextState();
    }

    /// <summary>
    /// Writes the end of a BSON document to the writer.
    /// </summary>
    public override void WriteEndDocument()
    {
        if (Disposed) { throw new ObjectDisposedException(nameof(BsonBinaryWriter)); }
        if (State != BsonWriterState.Name)
        {
            ThrowInvalidState("WriteEndDocument", BsonWriterState.Name);
        }
        if (_context.ContextType != ContextType.Document && _context.ContextType != ContextType.ScopeDocument)
        {
            ThrowInvalidContextType("WriteEndDocument", _context.ContextType, ContextType.Document, ContextType.ScopeDocument);
        }

        base.WriteEndDocument();
        BsonStream.WriteByte(0);
        BackpatchSize(); // size of document

        PopContext();
        if (_context.ContextType == ContextType.TopLevel)
        {
            State = BsonWriterState.Done;
        }
        else
        {
            if (_context.ContextType == ContextType.JavaScriptWithScope)
            {
                BackpatchSize(); // size of the JavaScript with scope value
                PopContext();
            }
            State = GetNextState();
        }
    }

    /// <summary>
    /// Writes a BSON Int32 to the writer.
    /// </summary>
    /// <param name="value">The Int32 value.</param>
    public override void WriteInt32(int value)
    {
        if (Disposed) { throw new ObjectDisposedException(nameof(BsonBinaryWriter)); }
        if (State != BsonWriterState.Value)
        {
            ThrowInvalidState("WriteInt32", BsonWriterState.Value);
        }

        BsonStream.WriteBsonType(BsonType.Int32);
        WriteNameHelper();
        BsonStream.WriteInt32(value);

        State = GetNextState();
    }

    /// <summary>
    /// Writes a BSON Int64 to the writer.
    /// </summary>
    /// <param name="value">The Int64 value.</param>
    public override void WriteInt64(long value)
    {
        if (Disposed) { throw new ObjectDisposedException(nameof(BsonBinaryWriter)); }
        if (State != BsonWriterState.Value)
        {
            ThrowInvalidState("WriteInt64", BsonWriterState.Value);
        }

        BsonStream.WriteBsonType(BsonType.Int64);
        WriteNameHelper();
        BsonStream.WriteInt64(value);

        State = GetNextState();
    }

    /// <summary>
    /// Writes a BSON JavaScript to the writer.
    /// </summary>
    /// <param name="code">The JavaScript code.</param>
    public override void WriteJavaScript(string code)
    {
        if (Disposed) { throw new ObjectDisposedException(nameof(BsonBinaryWriter)); }
        if (State != BsonWriterState.Value)
        {
            ThrowInvalidState("WriteJavaScript", BsonWriterState.Value);
        }

        BsonStream.WriteBsonType(BsonType.JavaScript);
        WriteNameHelper();
        BsonStream.WriteString(code, Settings.Encoding);

        State = GetNextState();
    }

    /// <summary>
    /// Writes a BSON JavaScript to the writer (call WriteStartDocument to start writing the scope).
    /// </summary>
    /// <param name="code">The JavaScript code.</param>
    public override void WriteJavaScriptWithScope(string code)
    {
        if (Disposed) { throw new ObjectDisposedException(nameof(BsonBinaryWriter)); }
        if (State != BsonWriterState.Value)
        {
            ThrowInvalidState("WriteJavaScriptWithScope", BsonWriterState.Value);
        }

        BsonStream.WriteBsonType(BsonType.JavaScriptWithScope);
        WriteNameHelper();

        PushContext(new(ContextType.JavaScriptWithScope, BsonStream.Position));
        BsonStream.WriteInt32(0); // reserve space for size of JavaScript with scope value
        BsonStream.WriteString(code, Settings.Encoding);

        State = BsonWriterState.ScopeDocument;
    }

    /// <summary>
    /// Writes a BSON MaxKey to the writer.
    /// </summary>
    public override void WriteMaxKey()
    {
        if (Disposed) { throw new ObjectDisposedException(nameof(BsonBinaryWriter)); }
        if (State != BsonWriterState.Value)
        {
            ThrowInvalidState("WriteMaxKey", BsonWriterState.Value);
        }

        BsonStream.WriteBsonType(BsonType.MaxKey);
        WriteNameHelper();

        State = GetNextState();
    }

    /// <summary>
    /// Writes a BSON MinKey to the writer.
    /// </summary>
    public override void WriteMinKey()
    {
        if (Disposed) { throw new ObjectDisposedException(nameof(BsonBinaryWriter)); }
        if (State != BsonWriterState.Value)
        {
            ThrowInvalidState("WriteMinKey", BsonWriterState.Value);
        }

        BsonStream.WriteBsonType(BsonType.MinKey);
        WriteNameHelper();

        State = GetNextState();
    }

    /// <summary>
    /// Writes a BSON null to the writer.
    /// </summary>
    public override void WriteNull()
    {
        if (Disposed) { throw new ObjectDisposedException(nameof(BsonBinaryWriter)); }
        if (State != BsonWriterState.Value)
        {
            ThrowInvalidState("WriteNull", BsonWriterState.Value);
        }

        BsonStream.WriteBsonType(BsonType.Null);
        WriteNameHelper();

        State = GetNextState();
    }

    /// <summary>
    /// Writes a BSON ObjectId to the writer.
    /// </summary>
    /// <param name="objectId">The ObjectId.</param>
    public override void WriteObjectId(ObjectId objectId)
    {
        if (Disposed) { throw new ObjectDisposedException(nameof(BsonBinaryWriter)); }
        if (State != BsonWriterState.Value)
        {
            ThrowInvalidState("WriteObjectId", BsonWriterState.Value);
        }

        BsonStream.WriteBsonType(BsonType.ObjectId);
        WriteNameHelper();
        BsonStream.WriteObjectId(objectId);

        State = GetNextState();
    }

    /// <summary>
    /// Writes a raw BSON array.
    /// </summary>
    /// <param name="slice">The byte buffer containing the raw BSON array.</param>
    public override void WriteRawBsonArray(IByteBuffer slice)
    {
        if (Disposed) { throw new ObjectDisposedException(nameof(BsonBinaryWriter)); }
        if (State != BsonWriterState.Value)
        {
            ThrowInvalidState("WriteRawBsonArray", BsonWriterState.Value);
        }
        var length = RawBsonSliceHelper.GetValidatedLength(slice, nameof(slice));

        BsonStream.WriteBsonType(BsonType.Array);
        WriteNameHelper();
        BsonStream.WriteSlice(slice, 0, length);

        State = GetNextState();
    }

    /// <summary>
    /// Writes a raw BSON document.
    /// </summary>
    /// <param name="slice">The byte buffer containing the raw BSON document.</param>
    public override void WriteRawBsonDocument(IByteBuffer slice)
    {
        if (Disposed) { throw new ObjectDisposedException(nameof(BsonBinaryWriter)); }
        if (State != BsonWriterState.Initial && State != BsonWriterState.Value && State != BsonWriterState.ScopeDocument && State != BsonWriterState.Done)
        {
            ThrowInvalidState("WriteRawBsonDocument", BsonWriterState.Initial, BsonWriterState.Value, BsonWriterState.ScopeDocument, BsonWriterState.Done);
        }
        var length = RawBsonSliceHelper.GetValidatedLength(slice, nameof(slice));

        if (State == BsonWriterState.Value)
        {
            BsonStream.WriteBsonType(BsonType.Document);
            WriteNameHelper();
        }
        BsonStream.WriteSlice(slice, 0, length);

        if (_context.ContextType == ContextType.TopLevel)
        {
            State = BsonWriterState.Done;
        }
        else
        {
            if (_context.ContextType == ContextType.JavaScriptWithScope)
            {
                BackpatchSize(); // size of the JavaScript with scope value
                PopContext();
            }
            State = GetNextState();
        }
    }

    /// <summary>
    /// Writes a BSON regular expression to the writer.
    /// </summary>
    /// <param name="regex">A BsonRegularExpression.</param>
    public override void WriteRegularExpression(BsonRegularExpression regex)
    {
        if (Disposed) { throw new ObjectDisposedException(nameof(BsonBinaryWriter)); }
        if (State != BsonWriterState.Value)
        {
            ThrowInvalidState("WriteRegularExpression", BsonWriterState.Value);
        }

        BsonStream.WriteBsonType(BsonType.RegularExpression);
        WriteNameHelper();
        BsonStream.WriteCString(regex.Pattern);
        BsonStream.WriteCString(regex.Options);

        State = GetNextState();
    }

    /// <summary>
    /// Writes the start of a BSON array to the writer.
    /// </summary>
    public override void WriteStartArray()
    {
        if (Disposed) { throw new ObjectDisposedException(nameof(BsonBinaryWriter)); }
        if (State != BsonWriterState.Value)
        {
            ThrowInvalidState("WriteStartArray", BsonWriterState.Value);
        }

        base.WriteStartArray();
        BsonStream.WriteBsonType(BsonType.Array);
        WriteNameHelper();

        PushContext(new(ContextType.Array, BsonStream.Position));
        BsonStream.WriteInt32(0); // reserve space for size

        State = BsonWriterState.Value;
    }

    /// <summary>
    /// Writes the start of a BSON document to the writer.
    /// </summary>
    public override void WriteStartDocument()
    {
        if (Disposed) { throw new ObjectDisposedException(nameof(BsonBinaryWriter)); }
        if (State != BsonWriterState.Initial && State != BsonWriterState.Value && State != BsonWriterState.ScopeDocument && State != BsonWriterState.Done)
        {
            ThrowInvalidState("WriteStartDocument", BsonWriterState.Initial, BsonWriterState.Value, BsonWriterState.ScopeDocument, BsonWriterState.Done);
        }

        base.WriteStartDocument();
        if (State == BsonWriterState.Value)
        {
            BsonStream.WriteBsonType(BsonType.Document);
            WriteNameHelper();
        }
        var contextType = (State == BsonWriterState.ScopeDocument) ? ContextType.ScopeDocument : ContextType.Document;
        PushContext(new(contextType, BsonStream.Position));
        BsonStream.WriteInt32(0); // reserve space for size

        State = BsonWriterState.Name;
    }

    /// <summary>
    /// Writes a BSON String to the writer.
    /// </summary>
    /// <param name="value">The String value.</param>
    public override void WriteString(string value)
    {
        if (Disposed) { throw new ObjectDisposedException(nameof(BsonBinaryWriter)); }
        if (State != BsonWriterState.Value)
        {
            ThrowInvalidState("WriteString", BsonWriterState.Value);
        }

        BsonStream.WriteBsonType(BsonType.String);
        WriteNameHelper();
        BsonStream.WriteString(value, Settings.Encoding);

        State = GetNextState();
    }

    /// <summary>
    /// Writes a BSON Symbol to the writer.
    /// </summary>
    /// <param name="value">The symbol.</param>
    public override void WriteSymbol(string value)
    {
        if (Disposed) { throw new ObjectDisposedException(nameof(BsonBinaryWriter)); }
        if (State != BsonWriterState.Value)
        {
            ThrowInvalidState("WriteSymbol", BsonWriterState.Value);
        }

        BsonStream.WriteBsonType(BsonType.Symbol);
        WriteNameHelper();
        BsonStream.WriteString(value, Settings.Encoding);

        State = GetNextState();
    }

    /// <summary>
    /// Writes a BSON timestamp to the writer.
    /// </summary>
    /// <param name="value">The combined timestamp/increment value.</param>
    public override void WriteTimestamp(long value)
    {
        if (Disposed) { throw new ObjectDisposedException(nameof(BsonBinaryWriter)); }
        if (State != BsonWriterState.Value)
        {
            ThrowInvalidState("WriteTimestamp", BsonWriterState.Value);
        }

        BsonStream.WriteBsonType(BsonType.Timestamp);
        WriteNameHelper();
        BsonStream.WriteInt64(value);

        State = GetNextState();
    }

    /// <summary>
    /// Writes a BSON undefined to the writer.
    /// </summary>
    public override void WriteUndefined()
    {
        if (Disposed) { throw new ObjectDisposedException(nameof(BsonBinaryWriter)); }
        if (State != BsonWriterState.Value)
        {
            ThrowInvalidState("WriteUndefined", BsonWriterState.Value);
        }

        BsonStream.WriteBsonType(BsonType.Undefined);
        WriteNameHelper();

        State = GetNextState();
    }

    /// <summary>
    /// Disposes of any resources used by the writer.
    /// </summary>
    /// <param name="disposing">True if called from Dispose.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            try
            {
                Close();
            }
            catch { /* ignore exceptions */ }
        }
        base.Dispose(disposing);
    }

    private void BackpatchSize()
    {
        var size = BsonStream.Position - _context.StartPosition;
        if (size > Settings.MaxDocumentSize)
        {
            var message = string.Format("Size {0} is larger than MaxDocumentSize {1}.", size, Settings.MaxDocumentSize);
            throw new FormatException(message);
        }

        var currentPosition = BsonStream.Position;
        BsonStream.Position = _context.StartPosition;
        BsonStream.WriteInt32((int)size);
        BsonStream.Position = currentPosition;
    }

    private BsonWriterState GetNextState()
    {
        if (_context.ContextType == ContextType.Array)
        {
            return BsonWriterState.Value;
        }
        else
        {
            return BsonWriterState.Name;
        }
    }

    private void PopContext()
    {
        _context = _contextStack.Pop();
    }

    private void PushContext(BsonBinaryWriterContext newContext)
    {
        _contextStack.Push(_context);
        _context = newContext;
    }

    private void WriteNameHelper()
    {
        if (_context.ContextType == ContextType.Array)
        {
            var index = _context.Index++;
            var nameBytes = ArrayElementNameAccelerator.Default.GetElementNameBytes(index);
            BsonStream.WriteCStringBytes(nameBytes);
        }
        else
        {
            BsonStream.WriteCString(Name);
        }
    }
}
