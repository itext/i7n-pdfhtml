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
using iText.Commons.Utils;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Layout.Renderer;

namespace iText.Html2pdf.Attach.Impl.Layout {
    /// <summary>
    /// A
    /// <see cref="Span"/>
    /// is an inline container element that can hold
    /// <see cref="iText.Layout.Element.Text"/>
    /// , other
    /// <see cref="Span"/>
    /// s,
    /// and
    /// <see cref="iText.Layout.Element.ILeafElement"/>
    /// children.
    /// </summary>
    /// <remarks>
    /// A
    /// <see cref="Span"/>
    /// is an inline container element that can hold
    /// <see cref="iText.Layout.Element.Text"/>
    /// , other
    /// <see cref="Span"/>
    /// s,
    /// and
    /// <see cref="iText.Layout.Element.ILeafElement"/>
    /// children.
    /// <para />
    /// Unlike
    /// <see cref="iText.Layout.Element.Text"/>
    /// ,
    /// <c>Span</c>
    /// is not a leaf element. It is flattened
    /// into its leaf descendants before they reach the layout tree.
    /// </remarks>
    public class Span : AbstractElement<iText.Html2pdf.Attach.Impl.Layout.Span> {
        private static readonly ICollection<int> SIDE_SPECIFIC_BOX_MODEL_PROPERTIES = new HashSet<int>(JavaUtil.ArraysAsList
            <int>(Property.MARGIN_LEFT, Property.MARGIN_RIGHT, Property.PADDING_LEFT, Property.PADDING_RIGHT, Property
            .PADDING_TOP, Property.PADDING_BOTTOM, Property.BORDER_LEFT, Property.BORDER_RIGHT, Property.BORDER_TOP_LEFT_RADIUS
            , Property.BORDER_TOP_RIGHT_RADIUS, Property.BORDER_BOTTOM_LEFT_RADIUS, Property.BORDER_BOTTOM_RIGHT_RADIUS
            ));

        private static readonly ICollection<int> POSITION_PROPERTIES = new HashSet<int>(JavaUtil.ArraysAsList<int>
            (Property.POSITION, Property.TOP, Property.BOTTOM, Property.LEFT, Property.RIGHT, Property.FLOAT, Property
            .CLEAR));

        private static readonly ICollection<int> OUTER_OVERWRITE_PROPERTIES = new HashSet<int>(JavaUtil.ArraysAsList
            <int>(Property.PADDING_TOP, Property.PADDING_BOTTOM));

        /// <summary>
        /// Creates an empty
        /// <see cref="Span"/>.
        /// </summary>
        public Span() {
        }

        // Default constructor
        /// <summary>A span has no renderer.</summary>
        /// <remarks>A span has no renderer. It is flattened into its leaf elements before layout.</remarks>
        protected override IRenderer MakeNewRenderer() {
            throw new NotSupportedException("Span has no renderer; it is flattened into its leaf elements.");
        }

        /// <summary>
        /// Adds a
        /// <see cref="iText.Layout.Element.Text"/>
        /// child to this span.
        /// </summary>
        /// <param name="text">the text element to add</param>
        /// <returns>
        /// this
        /// <see cref="Span"/>
        /// element
        /// </returns>
        public virtual iText.Html2pdf.Attach.Impl.Layout.Span Add(Text text) {
            childElements.Add(text);
            return this;
        }

        /// <summary>
        /// Adds an
        /// <see cref="iText.Layout.Element.ILeafElement"/>
        /// child to this span.
        /// </summary>
        /// <param name="element">the leaf element to add</param>
        /// <returns>
        /// this
        /// <see cref="Span"/>
        /// element
        /// </returns>
        public virtual iText.Html2pdf.Attach.Impl.Layout.Span Add(ILeafElement element) {
            childElements.Add(element);
            return this;
        }

        /// <summary>
        /// Adds a nested
        /// <see cref="Span"/>
        /// child to this span.
        /// </summary>
        /// <param name="span">the child span to add</param>
        /// <returns>
        /// this
        /// <see cref="Span"/>
        /// element
        /// </returns>
        public virtual iText.Html2pdf.Attach.Impl.Layout.Span Add(iText.Html2pdf.Attach.Impl.Layout.Span span) {
            childElements.Add(span);
            return this;
        }

        /// <summary>
        /// Adds an
        /// <see cref="iText.Layout.Element.IBlockElement"/>
        /// child to this span.
        /// </summary>
        /// <param name="element">the block element to add</param>
        /// <returns>
        /// this
        /// <see cref="Span"/>
        /// element
        /// </returns>
        public virtual iText.Html2pdf.Attach.Impl.Layout.Span Add(IBlockElement element) {
            childElements.Add(element);
            return this;
        }

        /// <summary>
        /// Replaces a child element in
        /// <see cref="iText.Layout.Element.AbstractElement{T}.childElements"/>
        /// , searching nested spans as well.
        /// </summary>
        /// <param name="old">the child to replace</param>
        /// <param name="replacement">the element to replace with</param>
        /// <returns>
        /// 
        /// <see langword="true"/>
        /// if
        /// <paramref name="old"/>
        /// was found and replaced;
        /// <see langword="false"/>
        /// otherwise
        /// </returns>
        public virtual bool ReplaceChild(IElement old, IElement replacement) {
            int idx = childElements.IndexOf(old);
            if (idx >= 0) {
                childElements[idx] = replacement;
                return true;
            }
            foreach (IElement child in childElements) {
                if (child is iText.Html2pdf.Attach.Impl.Layout.Span && ((iText.Html2pdf.Attach.Impl.Layout.Span)child).ReplaceChild
                    (old, replacement)) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>Resolves this span's own properties to all leaf elements.</summary>
        public virtual void Resolve() {
            InsertEmptyPlaceholders();
            IList<IElement> leaves = new List<IElement>();
            bool hasText = CollectLeafElements(childElements, leaves);
            if (leaves.IsEmpty()) {
                return;
            }
            // Build the cascade property maps
            IDictionary<int, Object> cascadeProps = new LinkedDictionary<int, Object>();
            // These also apply to inline blocks
            IDictionary<int, Object> notInheritedCascadeProps = new LinkedDictionary<int, Object>();
            IDictionary<int, Object> backgroundProps = new LinkedDictionary<int, Object>();
            IDictionary<int, Object> positionProps = new LinkedDictionary<int, Object>();
            foreach (KeyValuePair<int, Object> entry in properties) {
                int key = entry.Key;
                if (SIDE_SPECIFIC_BOX_MODEL_PROPERTIES.Contains(key)) {
                    continue;
                }
                if (POSITION_PROPERTIES.Contains(key)) {
                    positionProps.Put(key, entry.Value);
                }
                else {
                    if (key == Property.BACKGROUND || key == Property.BACKGROUND_IMAGE) {
                        backgroundProps.Put(key, entry.Value);
                    }
                    else {
                        cascadeProps.Put(key, entry.Value);
                        if (!Property.IsPropertyInherited(key)) {
                            notInheritedCascadeProps.Put(key, entry.Value);
                        }
                    }
                }
            }
            FloatPropertyValue? isFloat = this.GetProperty<FloatPropertyValue?>(Property.FLOAT);
            bool thisSpanIsFloating = isFloat != null && !FloatPropertyValue.NONE.Equals(isFloat);
            // Apply properties to leaves
            foreach (IElement leaf in leaves) {
                // Apply position/float/etc. to all leaves that don't already carry a POSITION
                // value from an inner span. If an inner span declared its own position:relative
                // (with its own top/bottom/left/right), those offsets take priority and the outer
                // span's offsets must not mix in — leaving the axis unspecified by the inner span
                // would let the outer's value reach the inner leaf for that axis (e.g. outer has
                // top:10px and inner has bottom:20px → outer's top must not reach the inner leaf).
                // Leaves with no POSITION set inherit the outer span's position normally.
                if (!leaf.HasProperty(Property.POSITION)) {
                    ApplyIfAbsent(leaf, positionProps);
                }
                // 1. Other blocks manage all their own styles.
                // 2. Inline blocks get the span's decorations, but not the inherited ones,
                // since they manage their own inherited styles.
                // 3. Decorations of a span with text stay with its text. Its inline box is text sized,
                // so it must not paint over an inline block's whole box.
                // Only a span without text passes them to its inline blocks.
                bool inlineBlock = IsInlineBlock(leaf);
                if (!(leaf is ILeafElement) && (!inlineBlock || hasText)) {
                    continue;
                }
                ApplyIfAbsent(leaf, inlineBlock ? notInheritedCascadeProps : cascadeProps);
                // Apply background to leaves, respecting inline vs block/float outer-span semantics:
                //   - If this span is itself floating, it creates a block-level box whose background
                //     covers all content, including contained inner floats → apply to all leaves.
                //   - If this span is inline, its background only paints its own inline boxes and
                //     must not reach floated children → skip leaves that are themselves floating.
                if (thisSpanIsFloating) {
                    ApplyIfAbsent(leaf, backgroundProps);
                }
                else {
                    FloatPropertyValue? leafFloat = leaf.GetProperty<FloatPropertyValue?>(Property.FLOAT);
                    bool leafIsFloating = leafFloat != null && !FloatPropertyValue.NONE.Equals(leafFloat);
                    if (!leafIsFloating) {
                        ApplyIfAbsent(leaf, backgroundProps);
                    }
                }
                // OUTER_OVERWRITE_PROPERTIES (padding top/bottom): apply outer's value only when
                // the leaf has no padding set, or when the existing value is exactly 0pt.
                foreach (int prop in OUTER_OVERWRITE_PROPERTIES) {
                    UnitValue outerValue = this.GetOwnProperty<UnitValue>(prop);
                    if (outerValue == null) {
                        continue;
                    }
                    UnitValue existingValue = leaf.GetProperty<UnitValue>(prop);
                    bool leafHasNoPadding = existingValue == null || (existingValue.IsPointValue() && existingValue.GetValue()
                         == 0f);
                    if (leafHasNoPadding) {
                        leaf.SetProperty(prop, outerValue);
                    }
                }
            }
            // The side properties go to the first and last inline element (text or inline block).
            // Skip trailing line break Text nodes when choosing the
            // last leaf, so PADDING_RIGHT / BORDER_RIGHT land on the last real content leaf
            // rather than on a line break element that renders on the next line.
            // The first leaf is NOT adjusted: when a span begins with <br> the left padding
            // and border belong on that line break element, not on the next content
            // element.
            IElement first = null;
            IElement last = null;
            foreach (IElement leaf in leaves) {
                if (IsInlineContent(leaf)) {
                    if (first == null) {
                        first = leaf;
                    }
                    if (!IsLineBreakText(leaf)) {
                        last = leaf;
                    }
                }
            }
            if (first == null) {
                return;
            }
            if (last == null) {
                last = first;
            }
            // Additive left/right margin and padding on first and last leaves
            AccumulateUnitValue(first, Property.MARGIN_LEFT);
            AccumulateUnitValue(last, Property.MARGIN_RIGHT);
            AccumulateUnitValue(first, Property.PADDING_LEFT);
            AccumulateUnitValue(last, Property.PADDING_RIGHT);
            // Apply side borders on first and last leaves.
            ApplyOwnIfAbsent(first, Property.BORDER_LEFT);
            ApplyOwnIfAbsent(first, Property.BORDER_TOP_LEFT_RADIUS);
            ApplyOwnIfAbsent(first, Property.BORDER_BOTTOM_LEFT_RADIUS);
            ApplyOwnIfAbsent(last, Property.BORDER_RIGHT);
            ApplyOwnIfAbsent(last, Property.BORDER_TOP_RIGHT_RADIUS);
            ApplyOwnIfAbsent(last, Property.BORDER_BOTTOM_RIGHT_RADIUS);
        }

        /// <summary>Returns a flat ordered list of all direct and nested element children including blocks.</summary>
        /// <returns>all contained elements, flattened</returns>
        public virtual IList<IPropertyContainer> GetElements() {
            IList<IPropertyContainer> result = new List<IPropertyContainer>();
            foreach (IElement child in childElements) {
                if (child is iText.Html2pdf.Attach.Impl.Layout.Span) {
                    result.AddAll(((iText.Html2pdf.Attach.Impl.Layout.Span)child).GetElements());
                }
                else {
                    result.Add(child);
                }
            }
            FloatPropertyValue? floatVal = this.GetOwnProperty<FloatPropertyValue?>(Property.FLOAT);
            if (FloatPropertyValue.RIGHT.Equals(floatVal)) {
                JavaCollectionsUtil.Reverse(result);
            }
            return result;
        }

        /// <summary>
        /// Inserts placeholder
        /// <see cref="iText.Layout.Element.Text"/>
        /// nodes at the start and/or end of this span's child list.
        /// </summary>
        private void InsertEmptyPlaceholders() {
            bool firstIsSpan = !childElements.IsEmpty() && childElements[0] is iText.Html2pdf.Attach.Impl.Layout.Span;
            int lastNonBreakIdx = GetLastNonBreak(childElements);
            bool lastNonBreakIsSpan = lastNonBreakIdx >= 0 && childElements[lastNonBreakIdx] is iText.Html2pdf.Attach.Impl.Layout.Span;
            // A placeholder is needed when the outer span has a side-specific box-model property
            // that would land wrongly on the inner span's first/last leaf:
            bool placeholderInBeginning = (firstIsSpan && HasNonZeroPadding(Property.PADDING_LEFT)) || (firstIsSpan &&
                 BorderConflict(Property.BORDER_LEFT, (iText.Html2pdf.Attach.Impl.Layout.Span)childElements[0]));
            bool placeholderInEnd = lastNonBreakIsSpan && (HasNonZeroPadding(Property.PADDING_RIGHT) || BorderConflict
                (Property.BORDER_RIGHT, (iText.Html2pdf.Attach.Impl.Layout.Span)childElements[lastNonBreakIdx]));
            // Empty Text elements would take the wrong width and make an inherited border radius look wrong,
            // so no placeholder is created when the outer span has a border radius. It's a compromise.
            bool outerHasLeftBorderRadius = this.GetOwnProperty<BorderRadius>(Property.BORDER_TOP_LEFT_RADIUS) != null
                 || this.GetOwnProperty<BorderRadius>(Property.BORDER_TOP_RIGHT_RADIUS) != null;
            bool outerHasRightBorderRadius = this.GetOwnProperty<BorderRadius>(Property.BORDER_BOTTOM_LEFT_RADIUS) != 
                null || this.GetOwnProperty<BorderRadius>(Property.BORDER_BOTTOM_RIGHT_RADIUS) != null;
            if (firstIsSpan && placeholderInBeginning && !outerHasLeftBorderRadius) {
                childElements.Add(0, new Text(""));
            }
            if (lastNonBreakIsSpan && placeholderInEnd && !outerHasRightBorderRadius) {
                InsertRightPlaceholderInto(childElements, new Text(""));
            }
        }

        private bool HasNonZeroPadding(int property) {
            UnitValue val = this.GetOwnProperty<UnitValue>(property);
            return val != null && val.GetValue() != 0f;
        }

        private bool BorderConflict(int borderProp, iText.Html2pdf.Attach.Impl.Layout.Span childSpan) {
            return this.GetOwnProperty<Object>(borderProp) != null && childSpan.GetOwnProperty<Object>(borderProp) != 
                null;
        }

        private static void ApplyIfAbsent(IPropertyContainer target, IDictionary<int, Object> props) {
            foreach (KeyValuePair<int, Object> entry in props) {
                if (!target.HasProperty(entry.Key)) {
                    target.SetProperty(entry.Key, entry.Value);
                }
            }
        }

        private void AccumulateUnitValue(IPropertyContainer target, int property) {
            UnitValue contribution = this.GetOwnProperty<UnitValue>(property);
            if (contribution == null || contribution.IsPercentValue()) {
                // Percent values cannot be safely summed; keep existing.
                return;
            }
            UnitValue existing = target.GetProperty<UnitValue>(property);
            if (existing != null && existing.IsPercentValue()) {
                // Percent values cannot be safely summed; keep existing.
                return;
            }
            float @base = existing != null ? existing.GetValue() : 0f;
            target.SetProperty(property, UnitValue.CreatePointValue(@base + contribution.GetValue()));
        }

        private void ApplyOwnIfAbsent(IPropertyContainer target, int property) {
            if (!target.HasProperty(property)) {
                Object value = this.GetOwnProperty<Object>(property);
                if (value != null) {
                    target.SetProperty(property, value);
                }
            }
        }

        private static void InsertRightPlaceholderInto(IList<IElement> children, Text placeholder) {
            int lastNonBreak = GetLastNonBreak(children);
            // If that element is a Span, recurse into it
            // so the placeholder ends up on the correct line in the renderer output.
            if (lastNonBreak >= 0 && children[lastNonBreak] is iText.Html2pdf.Attach.Impl.Layout.Span) {
                iText.Html2pdf.Attach.Impl.Layout.Span lastSpan = (iText.Html2pdf.Attach.Impl.Layout.Span)children[lastNonBreak
                    ];
                InsertRightPlaceholderInto(lastSpan.childElements, placeholder);
            }
            else {
                children.Add(lastNonBreak + 1, placeholder);
            }
        }

        private static int GetLastNonBreak(IList<IElement> children) {
            int lastNonBreak = children.Count - 1;
            while (lastNonBreak >= 0 && IsLineBreakText(children[lastNonBreak])) {
                lastNonBreak--;
            }
            return lastNonBreak;
        }

        private static bool IsLineBreakText(IElement element) {
            if (!(element is Text)) {
                return false;
            }
            String text = ((Text)element).GetText();
            if (text == null || String.IsNullOrEmpty(text)) {
                return false;
            }
            for (int i = 0; i < text.Length; i++) {
                char c = text[i];
                if (c != '\n' && c != '\r') {
                    return false;
                }
            }
            return true;
        }

        private static bool IsInlineContent(IElement element) {
            return !(element is IBlockElement) || IsInlineBlock(element);
        }

        private static bool IsInlineBlock(IElement element) {
            return element is IBlockElement && true.Equals(element.GetProperty<bool?>(Html2PdfProperty.INLINE_BLOCK));
        }

        private static bool CollectLeafElements(IList<IElement> children, IList<IElement> result) {
            bool hasText = false;
            foreach (IElement child in children) {
                if (child is iText.Html2pdf.Attach.Impl.Layout.Span) {
                    hasText |= CollectLeafElements(((iText.Html2pdf.Attach.Impl.Layout.Span)child).childElements, result);
                }
                else {
                    if (child is ILeafElement || child is IBlockElement) {
                        result.Add(child);
                        hasText |= child is ILeafElement;
                    }
                }
            }
            return hasText;
        }
    }
}
