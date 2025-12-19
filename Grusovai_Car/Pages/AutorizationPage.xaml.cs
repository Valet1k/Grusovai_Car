using Grusovai_Car.Class;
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
    /// Логика взаимодействия для AutorizationPage.xaml
    /// </summary>
    public partial class AutorizationPage : Page
    {
        public AutorizationPage()
        {
            InitializeComponent();
        }

        private void Btn_Login_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(Txb_Login.Text) || string.IsNullOrEmpty(Psb_pass.Password))
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            var userObj = Class.DataBase.Entitis.User_.Where(x=> x.Login_User ==Txb_Login.Text || x.Password_User == Psb_pass.Password).FirstOrDefault();

            if(userObj == null)
            {
                MessageBox.Show("Такого пользователя не существует");
                Txb_Login.Clear();
                Psb_pass.Clear();
                return;
            }

            FrameApp.frmObj.Navigate(new Pages.GrusovikPage());
        }
    }
}
