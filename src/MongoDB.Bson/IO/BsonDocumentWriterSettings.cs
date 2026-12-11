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

namespace MongoDB.Bson.IO
{
    /// <summary>
    /// Represents settings for a BsonDocumentWriter.
    /// </summary>
    public class BsonDocumentWriterSettings : BsonWriterSettings
    {
        private static BsonDocumentWriterSettings s_defaults = null; // delay creation to pick up the latest default values

        /// <summary>
        /// Initializes a new instance of the BsonDocumentWriterSettings class.
        /// </summary>
        public BsonDocumentWriterSettings()
        {
        }

        /// <summary>
        /// Gets or sets the default BsonDocumentWriter settings.
        /// </summary>
        public static BsonDocumentWriterSettings Defaults
        {
            get
            {
                if (s_defaults == null)
                {
                    s_defaults = new BsonDocumentWriterSettings();
                }
                return s_defaults;
            }
            set { s_defaults = value; }
        }

        /// <summary>
        /// Creates a clone of the settings.
        /// </summary>
        /// <returns>A clone of the settings.</returns>
        public new BsonDocumentWriterSettings Clone()
        {
            return (BsonDocumentWriterSettings)CloneImplementation();
        }

        /// <summary>
        /// Creates a clone of the settings.
        /// </summary>
        /// <returns>A clone of the settings.</returns>
        protected override BsonWriterSettings CloneImplementation()
        {
            var clone = new BsonDocumentWriterSettings
            {
                MaxSerializationDepth = MaxSerializationDepth
            };
            return clone;
        }
    }
}
