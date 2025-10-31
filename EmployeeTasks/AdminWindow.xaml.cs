using EmployeeTasks.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace EmployeeTasks
{
    /// <summary>
    /// Interaction logic for AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();
            LoadData();
        }
        public void LoadData()
        {
            using (var db = new MyDbcontext())
            {
                cmb_ProName.ItemsSource=db.Projects.ToList();
                cmb_ProName.DisplayMemberPath="ProjectName";
                cmb_ProName.SelectedValuePath="ProjectID";
                List<string> status = new List<string> { "Pending", "Inprogress", "Compeleted" };
                cmb_staus.ItemsSource=status;
            }

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (cmb_ProName.SelectedItem==null)
            {
                MessageBox.Show("Please Select Progect");
                return;
            }
            using (var db = new MyDbcontext())
            {
                var selectproject = db.EmployeeProject.Include(P => P.Projects).Include(U => U.Users).Where(t => t.ProjectID==(int)cmb_ProName.SelectedValue&&t.Users.Role=="Employee").ToList();
                var showdata = selectproject.
                    Select(t => new
                    {
                        _ID=t.EmployeeProjectID,
                        _ProjectName=t.Projects.ProjectName,
                        _EmployeName=t.Users.UserName,
                        _EmployeeRole=t.RoleInProject,
                        _EmployeeSalary=t.Salary,
                        _Status=t.Status,
                        _AssignedDate=t.AssignedDate,    
                   }).ToList();
                data_grid.ItemsSource = showdata;   
            }
        }

        private void data_grid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(data_grid.SelectedItem==null)
            {
                return;
            }
            dynamic selectd= data_grid.SelectedItem;
            txt_name.Text=selectd._EmployeName;
            txt_role.Text=selectd._EmployeeRole;
            txt_salary.Text=selectd._EmployeeSalary.ToString();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if(string.IsNullOrEmpty(txt_name.Text)||string.IsNullOrEmpty(txt_role.Text)||string.IsNullOrEmpty(txt_salary.Text)||cmb_staus.SelectedItem==null)
            {
                MessageBox.Show("Please Enter All Data To Update!");
                return;
            }
            using (var db=new MyDbcontext())
            {
                var selectc = db.Projects.FirstOrDefault(p => p.ProjectID==(int)cmb_ProName.SelectedValue);
                var select = db.EmployeeProject.Include(r=>r.Users).FirstOrDefault(t => t.Projects.ProjectID==selectc.ProjectID&&t.Users.UserName==txt_name.Text);
                select.Salary=int.Parse(txt_salary.Text);
                select.Users.UserName=txt_name.Text;
                select.Status=cmb_staus.Text;
                select.RoleInProject=txt_role.Text;
                db.SaveChanges();
                MessageBox.Show("Upaded Success❤️");
                return;
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txt_name.Text)||string.IsNullOrEmpty(txt_role.Text)||string.IsNullOrEmpty(txt_salary.Text)||cmb_staus.SelectedItem==null)
            {
                MessageBox.Show("Plaesa Compelet Data");
                return;
            }
            using (var db=new MyDbcontext())
            {
                int selectdproID = (int)cmb_ProName.SelectedValue;
                var selectedproject = db.Projects.FirstOrDefault(t => t.ProjectID==selectdproID);
                var Deleted = db.EmployeeProject.Include(t => t.Users).FirstOrDefault(t => t.Projects.ProjectID==selectdproID&&t.Users.UserName==txt_name.Text);
                db.EmployeeProject.Remove(Deleted);
                db.SaveChanges();
                MessageBox.Show("Employee Deleted Yet");
                return;
            }         

        }
    }
}
