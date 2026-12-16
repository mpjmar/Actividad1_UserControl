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

        public static readonly DependencyProperty TextoProperty =
            DependencyProperty.Register("Texto", typeof(string), typeof(ColorLabel),
                new PropertyMetadata("Etiqueta"));

        public string Texto
        {
            get { return (string)GetValue(TextoProperty); }
            set { SetValue(TextoProperty, value); }
        }

        public static readonly DependencyProperty ColorDeFondoProperty =
            DependencyProperty.Register("ColorDeFondo", typeof(Brush), typeof(ColorLabel),
                new PropertyMetadata(Brushes.Transparent));

        public Brush ColorDeFondo
        {
            get { return (Brush)GetValue(ColorDeFondoProperty); }
            set { SetValue(ColorDeFondoProperty, value); }
        }
    }
}