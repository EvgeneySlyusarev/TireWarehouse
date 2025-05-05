using SQLite;
using System.Net.Mail;
using System.Text.RegularExpressions;
using TireWarehouse.ConectServis;
using TireWarehouse.DBTables;

namespace TireWarehouse.Pages
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class RegistrationPage : ContentPage
    {
        public RegistrationPage()
        {
            InitializeComponent();
        }

        private string _firstName = string.Empty;
        private string _secondName = string.Empty;
        private string _company = string.Empty;
        private string _phone = string.Empty;
        private string _email = string.Empty;
        private string _login = string.Empty;
        private string _password = string.Empty;
        private string _repeatPassword = string.Empty;

        private static async Task<bool> UserExistsAsync(string login)
        {
            try
            {
                string databasePath = DB_Conect.GetDatabasePath();
                return await Task.Run(() =>
                {
                    using var db = new SQLiteConnection(databasePath);
                    db.CreateTable<User>();
                    return db.Table<User>().Any(u => u.Login == login);
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in UserExistsAsync: {ex.Message}");
                return false;
            }
        }

        private async void Registration_Clicked(object sender, EventArgs e)
        {
            if (!ValidLogin())
            {
                HighlightEntryError(EntryLogin);
                await DisplayAlert("Error", "Login must be a valid email address", "OK");
                return;
            }

            if (!ValidPassword())
            {
                SetErrorState(EntryPassword, EntryRepeatPassword);
                await DisplayAlert("Error", "Please enter your password correctly (a-zA-Z0-9!@#$%^&*()_+])", "OK");
                return;
            }

            if (await UserExistsAsync(_login))
            {
                HighlightEntryError(EntryLogin);
                await DisplayAlert("Error", "A user with this login exists", "OK");
                return;
            }

            if (!IsEmailValid(EntryEmail.Text))
            {
                HighlightEntryError(EntryEmail);
                await DisplayAlert("Error", "Email address is not valid", "OK");
                return;
            }

            await Registration_ClickedAsync();
        }

        private async Task Registration_ClickedAsync()
        {
            if (ValidateUserData())
            {
                if (await UserExistsAsync(_login))
                {
                    SetErrorState(EntryLogin);
                    await DisplayAlert("Error!", "User with this login already exists.", "Ok");
                }
                else
                {
                    using var db = new SQLiteConnection(DB_Conect.GetDatabasePath());
                    db.CreateTable<User>();
                    string _companyId = GetOrCreateCompanyId(_company, db);
                    string hashedPassword = PasswordHasher.HashPassword(_password);
                    User newUser = new(_companyId, _firstName, _secondName, _company, _phone, _email, _login, hashedPassword);
                    db.Insert(newUser);

                    UserSessionService.SaveUserSession(newUser.UserId, newUser.CompanyId);

                    await DisplayAlert("Notification", "Data successfully saved to the database.", "OK");
                    await Navigation.PopModalAsync();
                }
            }
            else
            {
                SetErrorState(EntryPassword, EntryRepeatPassword);
                await DisplayAlert("Error!", "Please enter correct details!", "Ok");
            }
        }

        private string GetOrCreateCompanyId(string companyName, SQLiteConnection db)
        {
            // ѕытаемс€ найти компанию по названию
            var existingUser = db.Table<User>()
                                 .FirstOrDefault(u => u.Company == companyName);

            if (existingUser != null)
            {
                //  омпани€ уже есть Ч возвращаем еЄ CompanyId
                return existingUser.CompanyId;
            }

            // »наче Ч создаЄм новую
            return Guid.NewGuid().ToString();
        }


        private bool ValidLogin()
        {
            if (!string.IsNullOrWhiteSpace(EntryLogin?.Text))
            {
                bool isValidEmail = IsEmailValid(EntryLogin.Text);
                if (isValidEmail)
                {
                    _login = EntryLogin.Text.ToLower();
                    return true;
                }
            }
            return false;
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

        private bool ValidPassword()
        {
            if (!string.IsNullOrWhiteSpace(EntryPassword?.Text))
            {
                if (IsValidInput(EntryPassword.Text) && EntryPassword.Text.Length >= 6)
                {
                    _password = EntryPassword.Text;
                    return true;
                }
            }
            return false;
        }

        private bool ValidateUserData()
        {
            if (string.IsNullOrWhiteSpace(_firstName) ||
                string.IsNullOrWhiteSpace(_secondName) ||
                string.IsNullOrWhiteSpace(_company) ||
                string.IsNullOrWhiteSpace(_phone) ||
                string.IsNullOrWhiteSpace(_email) ||
                string.IsNullOrWhiteSpace(_login) ||
                string.IsNullOrWhiteSpace(_password) ||
                string.IsNullOrWhiteSpace(_repeatPassword))
            {
                return false;
            }

            if (!IsNameValid(_firstName) || !IsNameValid(_secondName))
                return false;

            if (!IsPhoneValid(_phone))
                return false;

            if (!IsEmailValid(_email))
                return false;

            if (_password != _repeatPassword)
                return false;

            if (!IsValidInput(_password))
                return false;

            return true;
        }

        private bool IsNameValid(string name)
        {
            string pattern = @"^[a-zA-Zа-€ј-яЄ®\s-]+$";
            return Regex.IsMatch(name, pattern);
        }

        private static bool IsValidInput(string input)
        {
            string pattern = "^[a-zA-Z0-9!@#$%^&*()_+.-]+$";
            return !string.IsNullOrEmpty(input) && Regex.IsMatch(input, pattern);
        }

        private void SetErrorState(params Entry[] entries)
        {
            foreach (var entry in entries)
            {
                entry.Text = string.Empty;
                entry.BackgroundColor = Colors.LightPink;
            }
        }

        private void EntryFirstName_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            _firstName = EntryFirstName.Text ?? string.Empty;
            EntryFirstName.BackgroundColor = Colors.White;
        }

        private void EntrySecondName_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            _secondName = EntrySecondName.Text ?? string.Empty;
            EntrySecondName.BackgroundColor = Colors.White;
        }

        private void EntryCompany_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            _company = EntryCompany.Text ?? string.Empty;
            EntryCompany.BackgroundColor = Colors.White;
        }

        private void EntryPhone_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            _phone = EntryPhone.Text ?? string.Empty;
            EntryPhone.BackgroundColor = Colors.White;
        }

        private void EntryEmail_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            _email = EntryEmail.Text ?? string.Empty;
            EntryEmail.BackgroundColor = Colors.White;
        }

        private void EntryLogin_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            _login = EntryLogin.Text ?? string.Empty;
            EntryLogin.BackgroundColor = Colors.White;
        }

        private void EntryPassword_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            _password = EntryPassword.Text ?? string.Empty;
            EntryPassword.BackgroundColor = Colors.White;
        }

        private void EntryRepeatPassword_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            _repeatPassword = EntryRepeatPassword.Text ?? string.Empty;
            EntryRepeatPassword.BackgroundColor = Colors.White;
        }

        private bool IsPhoneValid(string phone)
        {
            string pattern = @"^\+?[0-9]{7,15}$";
            return Regex.IsMatch(phone, pattern);
        }

        private static void HighlightEntryError(Entry entry)
        {
            entry.BackgroundColor = Colors.LightPink;
        }

        protected override bool OnBackButtonPressed()
        {
            return base.OnBackButtonPressed();
        }
    }
}
