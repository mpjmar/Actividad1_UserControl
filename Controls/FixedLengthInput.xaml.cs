using System.Windows;
using System.Windows.Controls;

namespace Actividad1_UserControl.Controls
{
    public partial class FixedLengthInput : UserControl
    {
        public FixedLengthInput()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty ValorProperty =
            DependencyProperty.Register(
                nameof(Valor),
                typeof(string),
                typeof(FixedLengthInput),
                new FrameworkPropertyMetadata(
                    string.Empty,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public string Valor
        {
            get => (string)GetValue(ValorProperty);
            set => SetValue(ValorProperty, value);
        }

        public static readonly DependencyProperty LongitudMaximaProperty =
            DependencyProperty.Register(
                nameof(LongitudMaxima),
                typeof(int),
                typeof(FixedLengthInput),
                new PropertyMetadata(0));

        public int LongitudMaxima
        {
            get => (int)GetValue(LongitudMaximaProperty);
            set => SetValue(LongitudMaximaProperty, value);
        }

        public static readonly DependencyProperty PlaceholderProperty =
            DependencyProperty.Register(
                nameof(Placeholder),
                typeof(string),
                typeof(FixedLengthInput),
                new PropertyMetadata(string.Empty));

        public string Placeholder
        {
            get => (string)GetValue(PlaceholderProperty);
            set => SetValue(PlaceholderProperty, value);
        }
    }
}