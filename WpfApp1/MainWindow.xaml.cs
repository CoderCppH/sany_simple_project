using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.IO;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Windows;
using WpfApp1.Config;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private readonly MainMenu _menuWindow;
        public MainWindow()
        {
            InitializeComponent();
            Core.FirstWindow = this;
            _menuWindow = new MainMenu();
            
        }
        private void WriteConfigLogin(Config.LoginConfig conf)
        {
            if(!File.Exists(Core._configName))
            {
                File.Create(Core._configName).Close();
                File.WriteAllText(Core._configName, JsonConvert.SerializeObject(conf));
               
            }
        }
        private LoginConfig? ReadConfigLogin() 
        {
            string jsonLoginConfig = File.ReadAllText(Core._configName);
            return JsonConvert.DeserializeObject<LoginConfig>(jsonLoginConfig);
        }
        private void ErrorMessage(string bodyText)
        {
            MessageBox.Show(
                bodyText, 
                "ERROR", 
                MessageBoxButton.OK, 
                MessageBoxImage.Error);
        }
        private void InforamtionMessage(string BodyText) 
        {
            MessageBox.Show(
                BodyText,
                "INFORMATION",
                MessageBoxButton.OK,
                MessageBoxImage.Information
                );
        }
        private bool ValueObjectIsTrueString(string text) 
        {
            return !(string.IsNullOrEmpty(text));
        }
        private void CheckInputString(string input, string name_input)
        {
            if (!ValueObjectIsTrueString(input))
            {
                ErrorMessage($"{name_input.ToUpper()} is Empty");
                throw new ArgumentNullException(name_input);
            }
        }
        private bool Login(string login, string password)
        {
            CheckInputString(login, nameof(login));
            CheckInputString(password, nameof(password));
            var list_person = Core.db.Persons
                    .AsNoTracking()
                    .ToList();

            var personDb = list_person.FirstOrDefault(p => p.Login == login);

            if(personDb is null)
            {
                InforamtionMessage("Person not found");
                return false;
            }

            if (login == personDb.Login)
            {
                if (password == personDb.Password)
                {
                    //login open new window
                    return true;
                }
                else 
                {
                    InforamtionMessage("password is not correct");
                }
            }
            else 
            {
                InforamtionMessage("login is not correct");
            }
            return false;
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string login = login_input.Text;
            string password = password_input.Password;

            if (Login(login, password)) 
            {

                //open main menu
                var configLogin = new Config.LoginConfig();
                configLogin.Login = login;
                configLogin.Password = password;
                WriteConfigLogin(configLogin);
                this.Hide();
                _menuWindow.ShowDialog();
            }


        }

        private void Grid_Loaded(object sender, RoutedEventArgs e)
        {
            if (File.Exists(Core._configName))
            {
                var config = ReadConfigLogin();
                if (config is not null)
                {
                    if (Login(config.Login, config.Password))
                    {
                        this.Hide();
                        _menuWindow.ShowDialog();
                    }
                }
            }
        }
    }
}