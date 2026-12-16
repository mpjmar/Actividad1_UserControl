using System.Windows;

namespace Actividad1_UserControl
{
    public partial class MainWindow : Window
    {
        public string PrecioPremium { get; set; } = "€99.99";
        public string Cantidad { get; set; } = "5";
        public string Stock { get; set; } = "120";
        public string CodigoPostal { get; set; } = string.Empty;
        public string PINUsuario { get; set; } = string.Empty;

        public double Latitud { get; set; } = 36.7406537;
        public double Longitud { get; set; } = -4.5548782;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
        }
    }
}