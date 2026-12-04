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
using System.Collections.Generic;
using iText.Commons.Internal.Runtime;
using iText.Html2pdf.Attach;
using iText.Html2pdf.Attach.Impl.Layout;
using iText.Html2pdf.Attach.Impl.Tags;
using iText.Html2pdf.Css;
using iText.Html2pdf.Css.Apply;
using iText.Html2pdf.Css.Apply.Util;
using iText.Layout;
using iText.StyledXmlParser.Node;

namespace iText.Html2pdf.Css.Apply.Impl {
    /// <summary>
    /// <see cref="iText.Html2pdf.Css.Apply.ICssApplier"/>
    /// implementation for Span elements.
    /// </summary>
    public class SpanTagCssApplier : ICssApplier {
        public virtual void Apply(ProcessorContext context, IStylesContainer stylesContainer, ITagWorker tagWorker
            ) {
            SpanTagWorker spanTagWorker = (SpanTagWorker)tagWorker;
            Span span = spanTagWorker.GetSpan();
            IDictionary<String, String> cssStyles = stylesContainer.GetStyles();
            bool isDisplayContents = CssConstants.CONTENTS.Equals(cssStyles.Get(CssConstants.DISPLAY));
            ApplyChildElementStyles(span, cssStyles, context, stylesContainer);
            VerticalAlignmentApplierUtil.ApplyVerticalAlignmentForInlines(cssStyles, context, stylesContainer, spanTagWorker
                .GetAllElements());
            // display:contents generates no box - skip all visual box properties.
            if (!isDisplayContents) {
                BackgroundApplierUtil.ApplyBackground(cssStyles, context, span);
                OutlineApplierUtil.ApplyOutlines(cssStyles, context, span);
                ApplyMarginsPaddingsBordersStyles(span, cssStyles, context);
            }
            // Cascade all applied properties to leaf descendants.
            span.Resolve();
        }

        /// <summary>Applies the text related styles to the element.</summary>
        /// <param name="element">the element to apply the styles to</param>
        /// <param name="css">the CSS mapping</param>
        /// <param name="context">the processor context</param>
        /// <param name="stylesContainer">the styles container</param>
        protected internal virtual void ApplyChildElementStyles(IPropertyContainer element, IDictionary<String, String
            > css, ProcessorContext context, IStylesContainer stylesContainer) {
            FontStyleApplierUtil.ApplyFontStyles(css, context, stylesContainer, element);
            HyphenationApplierUtil.ApplyHyphenation(css, context, stylesContainer, element);
            PositionApplierUtil.ApplyPosition(css, context, element);
            FloatApplierUtil.ApplyFloating(css, context, element);
            OpacityApplierUtil.ApplyOpacity(css, context, element);
        }

        /// <summary>Applies margins, paddings and borders to the element.</summary>
        /// <remarks>
        /// Applies margins, paddings and borders to the element. These are not applied when
        /// <c>display: contents</c>
        /// is set.
        /// </remarks>
        /// <param name="element">the element to apply the styles to</param>
        /// <param name="css">the CSS mapping</param>
        /// <param name="context">the processor context</param>
        protected internal virtual void ApplyMarginsPaddingsBordersStyles(IPropertyContainer element, IDictionary<
            String, String> css, ProcessorContext context) {
            MarginApplierUtil.ApplyMargins(css, context, element);
            PaddingApplierUtil.ApplyPaddings(css, context, element);
            BorderStyleApplierUtil.ApplyBorders(css, context, element);
        }
    }
}
