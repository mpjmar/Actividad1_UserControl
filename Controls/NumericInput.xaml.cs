using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Actividad1_UserControl.Controls
{
    public partial class NumericInput : UserControl
    {
        public NumericInput()
        {
            InitializeComponent();
            DataObject.AddPastingHandler(textBox, TextBox_Pasting);
        }

        public static readonly DependencyProperty ValorProperty =
            DependencyProperty.Register(
                nameof(Valor),
                typeof(string),
                typeof(NumericInput),
                new FrameworkPropertyMetadata(
                    string.Empty,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public string Valor
        {
            get => (string)GetValue(ValorProperty);
            set => SetValue(ValorProperty, value);
        }

        public static readonly DependencyProperty MaxLengthProperty =
            DependencyProperty.Register(
                nameof(MaxLength),
                typeof(int),
                typeof(NumericInput),
                new PropertyMetadata(0));

        public int MaxLength
        {
            get => (int)GetValue(MaxLengthProperty);
            set => SetValue(MaxLengthProperty, value);
        }

        private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = e.Text.Any(c => c < '0' || c > '9');
        }

        private void TextBox_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            var text = e.DataObject.GetData(DataFormats.Text) as string;

            if (text is null || text.Any(c => c < '0' || c > '9'))
                e.CancelCommand();
        }
    }
}
