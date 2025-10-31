using EmployeeTasks.Data;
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

namespace EmployeeTasks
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

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if(string.IsNullOrEmpty(txt_name.Text)||string.IsNullOrEmpty(txt_pass.Password))
            {
                MessageBox.Show("Please Enter All Data");
                return;
            }
            using (var db=new MyDbcontext())
            {
                var check = db.Users.FirstOrDefault(t => t.UserName==txt_name.Text&&t.Password==txt_pass.Password);
                if(check ==null)
                {
                    MessageBox.Show("User Not Found");
                    return;
                }
                if(check.Role=="Admin")
                {
                    AdminWindow adminWindow=new AdminWindow();
                    adminWindow.Show();
                    this.Close();
                }
            }
        }
    }
}