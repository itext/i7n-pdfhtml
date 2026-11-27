/*
This file is part of the iText (R) project.
Copyright (c) 1998-2026 Apryse Group NV
Authors: Apryse Software.

This program is offered under a commercial and under the AGPL license.
For commercial licensing, contact us at https://itextpdf.com/sales.  For AGPL licensing, see below.

AGPL licensing:
This program is free software: you can redistribute it and/or modify
it under the terms of the GNU Affero General Public License as published by
the Free Software Foundation, either version 3 of the License, or
(at your option) any later version.

This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU Affero General Public License for more details.

You should have received a copy of the GNU Affero General Public License
along with this program.  If not, see <https://www.gnu.org/licenses/>.
*/
using iText.Commons.Actions.Sequence;

namespace iText.Html2pdf.Attach.Impl {
    /// <summary>Handler for a general identifier.</summary>
    /// <remarks>
    /// Handler for a general identifier.
    /// <para />
    /// Only for internal usage.
    /// </remarks>
    public sealed class SequenceIdHandler {
        private SequenceId sequenceId;

        /// <summary>
        /// Instantiates a new
        /// <see cref="SequenceIdHandler"/>
        /// instance.
        /// </summary>
        public SequenceIdHandler() {
        }

        // do nothing
        /// <summary>Gets the stored general identifier.</summary>
        /// <remarks>
        /// Gets the stored general identifier.
        /// <para />
        /// Only for internal usage.
        /// </remarks>
        /// <returns>the stored general identifier</returns>
        public SequenceId GetSequenceId() {
            return sequenceId;
        }

//\cond DO_NOT_DOCUMENT
        internal void SetSequenceId(SequenceId sequenceId) {
            this.sequenceId = sequenceId;
        }
//\endcond
    }
}
