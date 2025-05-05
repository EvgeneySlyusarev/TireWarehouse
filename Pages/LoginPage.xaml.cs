using SQLite;
using System.Net.Mail;
using System.Text.RegularExpressions;
using TireWarehouse.ConectServis;
using TireWarehouse.DBTables;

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
            using var db = new SQLiteConnection(DB_Conect.GetDatabasePath());

            // Приводим логин к нижнему регистру один раз
            var loweredLogin = _login.ToLower();

            // Получаем всех пользователей и фильтруем их в памяти (если нужна нечувствительность к регистру)
            var user = db.Table<User>().ToList()
                .FirstOrDefault(u => u.Login != null && u.Login.ToLower() == loweredLogin);

            if (user != null && !string.IsNullOrEmpty(user.Password) && PasswordHasher.VerifyPassword(_password, user.Password))
            {
                CurrentUser.Instance.Id = user.Id;
                CurrentUser.Instance.Name = user.Name ?? string.Empty;
                CurrentUser.Instance.LastName = user.LastName ?? string.Empty;
                CurrentUser.Instance.Login = user.Login ?? string.Empty;
                CurrentUser.Instance.Password = user.Password;
                CurrentUser.Instance.CompanyId = user.CompanyId;
                CurrentUser.Instance.Email = user.Email ?? string.Empty;

                return true;
            }

            return false;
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
                MailAddress mailAddress = new(email);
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
            // Проверка на пустые поля
            if (string.IsNullOrWhiteSpace(_login))
            {
                await DisplayAlert("Error", "Login cannot be empty", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(_password))
            {
                await DisplayAlert("Error", "Password cannot be empty", "OK");
                return;
            }

            // Проверка валидности логина и пароля
            if (!ValidLogin())
            {
                EnteryLogin.Text = null;
                await DisplayAlert("Error", "Login must be a valid email address", "OK");
                return;
            }

            if (!ValidPassword())
            {
                EnteryPassword.Text = null;
                await DisplayAlert("Error", "Password must meet the required criteria (a-zA-Z0-9!@#$%^&*()_+])", "OK");
                return;
            }

            // Проверка аутентификации пользователя
            if (!IsUserAuthenticated())
            {
                await DisplayAlert("Error", "The user does not exist or the username and password are incorrect.", "OK");
                return;
            }
        }

    }
}