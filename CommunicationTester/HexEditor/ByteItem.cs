using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;

namespace HexEditor
{
    public class ByteItem : FrameworkElement
    {
        #region Properties
        private static readonly Typeface HexTypeface = new Typeface(new FontFamily("Cascadia Mono, Consolas"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);

        public Thickness Padding
        {
            get => (Thickness)GetValue(PaddingProperty);
            set => SetValue(PaddingProperty, value);
        }
        public static readonly DependencyProperty PaddingProperty = DependencyProperty.Register(
            nameof(Padding), typeof(Thickness), typeof(ByteItem),
                new FrameworkPropertyMetadata(new Thickness(), FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.AffectsMeasure));

        public byte Value
        {
            get => (byte)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }
        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
            nameof(Value), typeof(byte), typeof(ByteItem), new FrameworkPropertyMetadata(
                (byte)0, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.AffectsMeasure));

        public bool IsSelected
        {
            get => (bool)GetValue(IsSelectedProperty);
            set => SetValue(IsSelectedProperty, value);
        }
        public static readonly DependencyProperty IsSelectedProperty = DependencyProperty.Register(
            nameof(IsSelected), typeof(bool), typeof(ByteItem), new FrameworkPropertyMetadata(
                false, FrameworkPropertyMetadataOptions.None));

        public Brush? Background
        {
            get => (Brush?)GetValue(BackgroundProperty);
            set => SetValue(BackgroundProperty, value);
        }
        public static readonly DependencyProperty BackgroundProperty = DependencyProperty.Register(
            "Background", typeof(Brush), typeof(ByteItem), new FrameworkPropertyMetadata(
                null, FrameworkPropertyMetadataOptions.AffectsRender));

        public Brush Foreground
        {
            get => (Brush)GetValue(ForegroundProperty);
            set => SetValue(ForegroundProperty, value);
        }
        public static readonly DependencyProperty ForegroundProperty = DependencyProperty.Register(
            nameof(Foreground), typeof(Brush), typeof(ByteItem), new FrameworkPropertyMetadata(
                Brushes.Black, FrameworkPropertyMetadataOptions.AffectsRender));
        #endregion


        public ByteItem()
        {
            Focusable = true;
        }

        private FormattedText CreateFormattedText()
        {
            return new FormattedText(Value.ToString("X2"), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, HexTypeface, 13, Foreground, null, TextOptions.GetTextFormattingMode(this), VisualTreeHelper.GetDpi(this).PixelsPerDip);
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            FormattedText text = CreateFormattedText();
            return new Size(
                Math.Ceiling(text.Width) + Padding.Left + Padding.Right,
                Math.Ceiling(text.Height) + Padding.Top + Padding.Bottom);
        }

        protected override void OnRender(DrawingContext drawingContext)
        {
            if (Background != null)
            {
                drawingContext.DrawRectangle(Background, null, new Rect(0, 0, RenderSize.Width, RenderSize.Height));
            }

            drawingContext.DrawText(CreateFormattedText(), new Point(Padding.Left, Padding.Top));
        }
    }
}
