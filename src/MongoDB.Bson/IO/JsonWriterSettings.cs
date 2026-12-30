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
using System.Text;

namespace MongoDB.Bson.IO;

/// <summary>
/// Represents settings for a JsonWriter.
/// </summary>
public class JsonWriterSettings : BsonWriterSettings
{
    /// <summary>
    /// Initializes a new instance of the JsonWriterSettings class.
    /// </summary>
    public JsonWriterSettings()
    {
    }

    /// <summary>
    /// Gets or sets the default JsonWriterSettings.
    /// </summary>
    public static JsonWriterSettings Defaults
    {
        get
        {
            if (field == null)
            {
                field = new JsonWriterSettings();
            }
            return field;
        }
        set;
    } = null;

    /// <summary>
    /// Gets or sets whether to indent the output.
    /// </summary>
    public bool Indent
    {
        get;
        set
        {
            if (IsFrozen) { throw new InvalidOperationException($"{nameof(JsonWriterSettings)} is frozen."); }
            field = value;
        }
    } = false;

    /// <summary>
    /// Gets or sets the indent characters.
    /// </summary>
    public string IndentChars
    {
        get;
        set
        {
            if (IsFrozen) { throw new InvalidOperationException($"{nameof(JsonWriterSettings)} is frozen."); }
            field = value;
        }
    } = "  ";

    /// <summary>
    /// Gets or sets the new line characters.
    /// </summary>
    public string NewLineChars
    {
        get;
        set
        {
            if (IsFrozen) { throw new InvalidOperationException($"{nameof(JsonWriterSettings)} is frozen."); }
            field = value;
        }
    } = "\r\n";

    /// <summary>
    /// Gets or sets the output mode.
    /// </summary>
    public JsonOutputMode OutputMode
    {
        get;
        set
        {
            if (IsFrozen) { throw new InvalidOperationException($"{nameof(JsonWriterSettings)} is frozen."); }
            field = value;
        }
    } = JsonOutputMode.RelaxedExtendedJson;

    /// <summary>
    /// Gets or sets the shell version (used with OutputMode Shell).
    /// </summary>
    public Version ShellVersion
    {
        get;
        set
        {
            if (IsFrozen) { throw new InvalidOperationException($"{nameof(JsonWriterSettings)} is frozen."); }
            field = value;
        }
    }

    /// <summary>
    /// Creates a clone of the settings.
    /// </summary>
    /// <returns>A clone of the settings.</returns>
    public new JsonWriterSettings Clone()
    {
        return (JsonWriterSettings)CloneImplementation();
    }

    /// <summary>
    /// Creates a clone of the settings.
    /// </summary>
    /// <returns>A clone of the settings.</returns>
    protected override BsonWriterSettings CloneImplementation()
    {
        var clone = new JsonWriterSettings
        {
            Indent = Indent,
            IndentChars = IndentChars,
            MaxSerializationDepth = MaxSerializationDepth,
            NewLineChars = NewLineChars,
            OutputMode = OutputMode,
            ShellVersion = ShellVersion
        };
        return clone;
    }
}
