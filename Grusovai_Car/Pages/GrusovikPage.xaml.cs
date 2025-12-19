using Grusovai_Car.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Grusovai_Car.Pages
{
    /// <summary>
    /// Логика взаимодействия для GrusovikPage.xaml
    /// </summary>
    public partial class GrusovikPage : Page
    {
        public GrusovikPage()
        {
            InitializeComponent();
            Grid_Grusov.ItemsSource = Class.DataBase.Entitis.User_.ToList();



        }

        private void Grid_Grusov_CurrentCellChanged(object sender, EventArgs e)
        {
            var grid = sender as DataGrid;
            if (grid == null)
                return;

            var user = grid.CurrentItem as User_;
            if (user != null)
            {
                Txb_Number.Text = user.Number_Car.Number_car1.ToString();
                Txb_Type.Text = user.Type_Car.Type_Car1.ToString();
                Txb_Voditel.Text = user.Surname_User;
                
            }

           
        }
    }
    }
