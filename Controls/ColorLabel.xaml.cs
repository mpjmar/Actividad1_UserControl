using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Actividad1_UserControl.Controls
{

    public partial class ColorLabel : UserControl
    {
        public ColorLabel()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty TextProperty =
            DependencyProperty.Register("Texto", typeof(string), typeof(ColorLabel),
                new PropertyMetadata(string.Empty));

        public string Texto
        {
            get { return (string)GetValue(TextProperty); }
            set { SetValue(TextProperty, value); }
        }

        public static readonly DependencyProperty ColorDeFondoProperty =
            DependencyProperty.Register(
                nameof(ColorDeFondo),
                typeof(SolidColorBrush),
                typeof(ColorLabel),
                new PropertyMetadata(Brushes.Transparent));

                public SolidColorBrush ColorDeFondo
                {
                    get { return (SolidColorBrush)GetValue(ColorDeFondoProperty); }
                    set { SetValue(ColorDeFondoProperty, value); }
                }
            }
}