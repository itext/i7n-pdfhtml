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
using iText.Html2pdf;

namespace iText.Html2pdf.Css.Resolve {
    [NUnit.Framework.Category("IntegrationTest")]
    public class PredefinedCssHandlerTest : ExtendedHtmlConversionITextTest {
        private static readonly String SOURCE_FOLDER = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/html2pdf/css/resolve/PredefinedCssHandlerTest/";

        private static readonly String DESTINATION_FOLDER = NUnit.Framework.TestContext.CurrentContext.TestDirectory
             + "/test/itext/html2pdf/css/resolve/PredefinedCssHandlerTest/";

        [NUnit.Framework.OneTimeSetUp]
        public static void BeforeClass() {
            CreateOrClearDestinationFolder(DESTINATION_FOLDER);
        }

        [NUnit.Framework.Test]
        public virtual void PredefinedNotOverrideExistedStylesTest() {
            ConverterProperties converterProperties = new ConverterProperties();
            PredefinedCssHandler predefinedCssHandler = new PredefinedCssHandler("" + "div {\n" + "    border: dotted 3px red;\n"
                 + "}" + "span {\n" + "    color:pink;" + "}");
            converterProperties.RegisterDependency(typeof(PredefinedCssHandler), () => predefinedCssHandler);
            ConvertToPdfAndCompare("simpleBorder", SOURCE_FOLDER, DESTINATION_FOLDER, false, converterProperties);
        }

        [NUnit.Framework.Test]
        public virtual void PredefinedStylesTest() {
            ConverterProperties converterProperties = new ConverterProperties();
            PredefinedCssHandler predefinedCssHandler = new PredefinedCssHandler("" + "div {\n" + "    border: dotted 3px red;\n"
                 + "}" + "span {\n" + "    border: double 3px blue;\n" + "}");
            converterProperties.RegisterDependency(typeof(PredefinedCssHandler), () => predefinedCssHandler);
            ConvertToPdfAndCompare("noBorder", SOURCE_FOLDER, DESTINATION_FOLDER, false, converterProperties);
        }
    }
}
