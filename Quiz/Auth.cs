using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace Quiz
{
    internal static class Auth
    {
        private const string FilePath = "accounts.json";
        private const byte EncryptionKey = 0x5A;
        private static List<Account> _accounts = new();

        public static Account? CurrentAccount { get; private set; } = null;

        static Auth()
        {
            LoadAccounts();

            if (_accounts.Count == 0)
            {
                _accounts.Add(new Account
                {
                    Login = "admin",
                    Password = EncryptPassword("admin123"),
                    DateOfBirth = new DateOnly(2000, 1, 1),
                    IsAdmin = true
                });
                SaveAccounts();
            }
        }

        public static void Register(bool isAdmin = false)
        {
            ConsoleHelper.PrintHeader(isAdmin ? "РЕЄСТРАЦІЯ АДМІНІСТРАТОРА" : "РЕЄСТРАЦІЯ КОРИСТУВАЧА");

            string login;
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("Введіть логін (0 - назад): ");
                Console.ResetColor();
                login = Console.ReadLine()?.Trim() ?? string.Empty;
                if (login == "0") return;

                if (string.IsNullOrWhiteSpace(login))
                {
                    ConsoleHelper.PrintWarning("Логін не може бути порожнім.");
                    continue;
                }

                if (!_accounts.Exists(a => a.Login.Equals(login, StringComparison.OrdinalIgnoreCase)))
                    break;

                ConsoleHelper.PrintError("Користувач з таким логіном вже існує!");
            }

            string password;
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("Введіть пароль (мін. 8 символів, 0 - назад): ");
                Console.ResetColor();
                password = ConsoleHelper.ReadPassword();
                if (password == "0") return;

                if (password.Length >= 8) break;

                ConsoleHelper.PrintError("Пароль занадто короткий! Має бути апринаймні 8 символів.");
            }

            DateOnly dateOfBirth;
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("Введіть дату народження (рррр-мм-дд, 0 - назад): ");
                Console.ResetColor();

                string input = Console.ReadLine()?.Trim() ?? "";
                if (input == "0") return;
                if (DateOnly.TryParse(input, out dateOfBirth))
                    break;

                ConsoleHelper.PrintError("Невірний формат дати. Приклад: 2005-04-12");
            }

            Account newAccount = new Account
            {
                Login = login,
                Password = EncryptPassword(password),
                DateOfBirth = dateOfBirth,
                IsAdmin = isAdmin
            };

            _accounts.Add(newAccount);
            SaveAccounts();

            ConsoleHelper.PrintSuccess("Реєстрація успішна! Ви авторизовані.");
            CurrentAccount = newAccount;
            ConsoleHelper.WaitForKey();
        }

        public static bool Login()
        {
            ConsoleHelper.PrintHeader("ВХІД У СИСТЕМУ");

            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Логін (0 - назад): ");
            Console.ResetColor();
            string login = Console.ReadLine()?.Trim() ?? string.Empty;
            if (login == "0") return false;

            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Пароль (0 - назад): ");
            Console.ResetColor();
            string password = ConsoleHelper.ReadPassword();
            if (password == "0") return false;

            Account? account = _accounts.Find(a =>
                a.Login.Equals(login, StringComparison.OrdinalIgnoreCase) &&
                DecryptPassword(a.Password) == password);

            if (account != null)
            {
                CurrentAccount = account;
                ConsoleHelper.PrintSuccess($"Вітаємо, {account.Login}!");
                ConsoleHelper.WaitForKey();
                return true;
            }

            ConsoleHelper.PrintError("Невірний логін або пароль.");
            ConsoleHelper.WaitForKey();
            return false;
        }

        public static void Logout()
        {
            CurrentAccount = null;
            ConsoleHelper.PrintWarning("Ви вийшли з акаунту.");
            ConsoleHelper.WaitForKey();
        }

        public static void ChangeSettings()
        {
            if (CurrentAccount == null) return;

            while (true)
            {
                ConsoleHelper.PrintHeader("НАЛАШТУВАННЯ ПРОФІЛЮ");
                CurrentAccount.PrintProfileInfo();

                Console.WriteLine("\n1. Змінити пароль");
                Console.WriteLine("2. Змінити дату народження");
                Console.WriteLine("0. Назад");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("\n> ");
                Console.ResetColor();

                string? choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        Console.Write("\nВведіть новий пароль (0 - скасувати): ");
                        string newPass = ConsoleHelper.ReadPassword();
                        if (newPass == "0") break;
                        if (newPass.Length >= 8)
                        {
                            CurrentAccount.Password = EncryptPassword(newPass);
                            SaveAccounts();
                            ConsoleHelper.PrintSuccess("Пароль успішно змінено!");
                        }
                        else
                        {
                            ConsoleHelper.PrintError("Пароль має містити від 8 символів.");
                        }
                        ConsoleHelper.WaitForKey();
                        break;

                    case "2":
                        Console.Write("\nВведіть нову дату народження (рррр-мм-дд): ");
                        if (DateOnly.TryParse(Console.ReadLine(), out DateOnly newDate))
                        {
                            CurrentAccount.DateOfBirth = newDate;
                            SaveAccounts();
                            ConsoleHelper.PrintSuccess("Дату народження оновлено!");
                        }
                        else
                        {
                            ConsoleHelper.PrintError("Невірний формат дати.");
                        }
                        ConsoleHelper.WaitForKey();
                        break;

                    case "0":
                        return;

                    default:
                        ConsoleHelper.PrintError("Невірний вибір.");
                        ConsoleHelper.WaitForKey();
                        break;
                }
            }
        }

        // ==================================
        // |        Робота з файлами        |
        // ==================================
        private static void SaveAccounts()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(_accounts, options);
                File.WriteAllText(FilePath, json);
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError($"Помилка збереження даних: {ex.Message}");
            }
        }

        private static void LoadAccounts()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    string json = File.ReadAllText(FilePath);
                    _accounts = JsonSerializer.Deserialize<List<Account>>(json) ?? new List<Account>();
                }
            }
            catch
            {
                _accounts = new List<Account>();
            }
        }

        private static string EncryptPassword(string password)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(password);
            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[i] ^= EncryptionKey;
            }
            return Convert.ToBase64String(bytes);
        }

        private static string DecryptPassword(string encryptedPassword)
        {
            try
            {
                byte[] bytes = Convert.FromBase64String(encryptedPassword);
                for (int i = 0; i < bytes.Length; i++)
                {
                    bytes[i] ^= EncryptionKey;
                }
                return Encoding.UTF8.GetString(bytes);
            }
            catch
            {
                return string.Empty;
            }
        }

    }
}
