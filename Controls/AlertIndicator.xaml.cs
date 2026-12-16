using System.Windows;
using System.Windows.Controls;

namespace Actividad1_UserControl.Controls
{
    public partial class AlertIndicator : UserControl
    {
        public AlertIndicator()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty MensajePrincipalProperty =
            DependencyProperty.Register(
                nameof(MensajePrincipal), typeof(string), typeof(AlertIndicator),
                new PropertyMetadata(string.Empty));

        public string MensajePrincipal
        {
            get => (string)GetValue(MensajePrincipalProperty);
            set => SetValue(MensajePrincipalProperty, value);
        }

        public static readonly DependencyProperty AlertaActivaProperty =
            DependencyProperty.Register(
                nameof(AlertaActiva), typeof(bool), typeof(AlertIndicator),
                new PropertyMetadata(false));

        public bool AlertaActiva
        {
            get => (bool)GetValue(AlertaActivaProperty);
            set => SetValue(AlertaActivaProperty, value);
        }

        public static readonly DependencyProperty MensajeAdvertenciaProperty =
            DependencyProperty.Register(
                nameof(MensajeAdvertencia), typeof(string), typeof(AlertIndicator),
                new PropertyMetadata(string.Empty));

        public string MensajeAdvertencia
        {
            get => (string)GetValue(MensajeAdvertenciaProperty);
            set => SetValue(MensajeAdvertenciaProperty, value);
        }
    }
}