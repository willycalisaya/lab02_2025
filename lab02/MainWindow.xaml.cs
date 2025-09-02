using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace lab02
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void BtnOperaciones_Click(object sender, RoutedEventArgs e)
        {
            OperacionesWindow op = new OperacionesWindow();
            op.Show();
            this.Close(); // cierra el menú principal si quieres, o usa this.Hide();
        }
        private void BtnMantenimiento_Click(object sender, RoutedEventArgs e)
        {
            MantenimientoWindow mant = new MantenimientoWindow();
            mant.Show();
            this.Close(); // o this.Hide(); si no quieres cerrar el menú principal
        }
        private void BtnReportes_Click(object sender, RoutedEventArgs e)
        {
            ReportesWindow rep = new ReportesWindow();
            rep.Show();
            this.Close(); // o this.Hide(); si quieres mantener el menú principal abierto
        }

    }

}