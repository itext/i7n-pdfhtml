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
using System;
using iText.Commons.Actions;
using iText.Commons.Actions.Sequence;
using iText.Html2pdf.Actions.Data;

namespace iText.Html2pdf.Actions.Events {
    /// <summary>Class represents functionality events registered in iText pdfHTML module.</summary>
    public sealed class PdfHtmlFunctionalityEvent : AbstractProductFunctionalityITextEvent {
        private const String DISPLAY_FLEX_FUNCTIONALITY_NAME = "CSS 'flex' style";

        private const String DISPLAY_GRID_FUNCTIONALITY_NAME = "CSS 'grid' style";

        private const String TAG_STYLE_FUNCTIONALITY_NAME = "HTML 'style' tag";

        private const String FUNCTIONALITIES_INFORMATION = "some HTML/CSS capabilities aren't available in markdown2pdf";

        private PdfHtmlFunctionalityEvent(SequenceId sequenceId, String functionalityName, String functionalityInfo
            )
            : base(sequenceId, PdfHtmlProductData.GetInstance(), functionalityName, functionalityInfo) {
        }

        /// <summary>Creates a CSS 'flex' style event which is associated with a general identifier.</summary>
        /// <param name="sequenceId">is an identifier associated with the event</param>
        /// <returns>the CSS 'flex' style event</returns>
        public static iText.Html2pdf.Actions.Events.PdfHtmlFunctionalityEvent CreateDisplayFlexFunctionalityEvent(
            SequenceId sequenceId) {
            return new iText.Html2pdf.Actions.Events.PdfHtmlFunctionalityEvent(sequenceId, DISPLAY_FLEX_FUNCTIONALITY_NAME
                , FUNCTIONALITIES_INFORMATION);
        }

        /// <summary>Creates a CSS 'grid' style event which is associated with a general identifier.</summary>
        /// <param name="sequenceId">is an identifier associated with the event</param>
        /// <returns>the CSS 'grid' style event</returns>
        public static iText.Html2pdf.Actions.Events.PdfHtmlFunctionalityEvent CreateDisplayGridFunctionalityEvent(
            SequenceId sequenceId) {
            return new iText.Html2pdf.Actions.Events.PdfHtmlFunctionalityEvent(sequenceId, DISPLAY_GRID_FUNCTIONALITY_NAME
                , FUNCTIONALITIES_INFORMATION);
        }

        /// <summary>Creates an HTML 'style' tag event which is associated with a general identifier.</summary>
        /// <param name="sequenceId">is an identifier associated with the event</param>
        /// <returns>the HTML 'style' tag event</returns>
        public static iText.Html2pdf.Actions.Events.PdfHtmlFunctionalityEvent CreateTagStyleFunctionalityEvent(SequenceId
             sequenceId) {
            return new iText.Html2pdf.Actions.Events.PdfHtmlFunctionalityEvent(sequenceId, TAG_STYLE_FUNCTIONALITY_NAME
                , FUNCTIONALITIES_INFORMATION);
        }
    }
}
