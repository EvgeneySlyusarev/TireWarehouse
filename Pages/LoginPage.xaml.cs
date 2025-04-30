using SQLite;
using System.Net.Mail;
using System.Text.RegularExpressions;
using TireWarehouse.ConectServis;
using TireWarehouse.ConectServis.DBTables;

namespace TireWarehouse.Pages
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class LoginPage : ContentPage
    {
        private string _login = string.Empty;
        private string _password = string.Empty;
        
        public LoginPage()
        {
            InitializeComponent();
            BindingContext = this;
        }

        private void ButtonLogin_Clicked(object sender, EventArgs e)
        {
            OnBackButtonPressedEventHandler();
            var currentApp = Application.Current;

            if (IsValidLoginAndPassword())
            {
                if (currentApp is not null and App)
                {
                    ((App)currentApp).NavigateToMainPage();
                }
            }
            else
            {
                _ = DisplayAlert("Error", "Invalid login or password. Please check your credentials.", "OK");
            }
        }
        
        private bool ValidLogin()
        {
            if (!string.IsNullOrEmpty(EnteryLogin.Text))
            {
                bool isValidEmail = IsEmailValid(EnteryLogin.Text);
                if (isValidEmail)
                {
                    _login = EnteryLogin.Text.ToLower();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
        private bool ValidPassword()
        {
            if (!string.IsNullOrEmpty(EnteryPassword.Text))
            {
                if (IsValidInput(EnteryPassword.Text))
                {
                    _password = EnteryPassword.Text;
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
        private bool IsValidLoginAndPassword()
        {
            return ValidLogin() && ValidPassword() && IsUserAuthenticated();
        }
        private bool IsUserAuthenticated()
        {
            using (SQLiteConnection sQLiteConnectDBTires = new SQLiteConnection(DB_Conect.GetDatabasePath()))
            {
                TableQuery<User> filteredUser = from item in sQLiteConnectDBTires.Table<User>()
                                                where item.Login == _login && item.Password == _password
                                                select item;

                if (filteredUser.Any())
                {
                    User user = filteredUser.First();
                    CurrentUser.Instance.Id = user.Id;
                    CurrentUser.Instance.Name = user.Name;
                    CurrentUser.Instance.LastName = user.LastName;
                    CurrentUser.Instance.Login = user.Login;
                    CurrentUser.Instance.Password = user.Password;

                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        private static bool IsValidInput(string input)
        {
            if (input == null)
            {
                return false;
            }
            string pattern = "^[a-zA-Z0-9!@#$%^&*()_+]+$";
            return Regex.IsMatch(input, pattern);
        }
        private static bool IsEmailValid(string email)
        {
            try
            {
                MailAddress mailAddress = new MailAddress(email);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private void EnteryLogin_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (EnteryLogin != null)
            {
                _login = EnteryLogin.Text;
            }
        }
        private void EnteryPassword_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (EnteryPassword != null)
            {
                _password = EnteryPassword.Text;
            }
        }


        private async void RegistrationLabel_TappedAsync()
        {
            RegistrationPage registrationPage = new RegistrationPage();
            await Navigation.PushModalAsync(registrationPage);
        }
        private void RegistrationLabel_Tapped(object sender, EventArgs e)
        {
            RegistrationLabel_TappedAsync();
        }

        protected override bool OnBackButtonPressed()
        {
            OnBackButtonPressedEventHandler();
            return base.OnBackButtonPressed();
        }
        private async void OnBackButtonPressedEventHandler()
        {
            if (!ValidLogin())
            {
                EnteryLogin.Text = null;
                await DisplayAlert("Error", "Login must be a valid email address", "OK");
                return;
            }
            if (!ValidPassword())
            {
                EnteryPassword.Text = null;
                await DisplayAlert("Error", "Please enter your password correctly (a-zA-Z0-9!@#$%^&*()_+])", "OK");
                return;
            }
            if (!IsUserAuthenticated())
            {
                await DisplayAlert("Error", "The user does not exist or the username and password are incorrect.", "OK");
                return;
            }
        }
    }    
}