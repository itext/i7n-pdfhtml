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

namespace iText.Html2pdf.Css.Resolve {
    /// <summary>
    /// Holds a predefined CSS string that is put first into final stylesheet,
    /// so all further CSS overrides the ones defined in the
    /// <see cref="PredefinedCssHandler"/>.
    /// </summary>
    public sealed class PredefinedCssHandler {
        private readonly String predefinedCss;

        /// <summary>Creates a new handler that holds the given predefined CSS.</summary>
        /// <param name="predefinedCss">the predefined CSS content, as a string</param>
        public PredefinedCssHandler(String predefinedCss) {
            this.predefinedCss = predefinedCss;
        }

        /// <summary>Returns the predefined CSS content held by this handler.</summary>
        /// <returns>the predefined CSS string</returns>
        public String GetPredefinedCss() {
            return predefinedCss;
        }
    }
}
