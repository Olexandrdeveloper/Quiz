using System;
using System.Collections.Generic;
using System.Text;

namespace Quiz
{
    internal static class Menu
    {
        public static void Start()
        {
            Console.Title = "Quiz App 2026";
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                if (Auth.CurrentAccount == null)
                {
                    RegistrationMenu();
                }
                else if (Auth.CurrentAccount.IsAdmin)
                {
                    AdminMenu();
                }
                else
                {
                    UserMenu();
                }
            }
        }

        public static void RegistrationMenu()
        {
            ConsoleHelper.PrintHeader("ГОЛОВНЕ МЕНЮ");
            Console.WriteLine(" 1. Увійти");
            Console.WriteLine(" 2. Зареєструватися");
            Console.WriteLine(" 0. Вийти з програми");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("\nВиберіть дію > ");
            Console.ResetColor();

            byte.TryParse(Console.ReadLine(), out byte choice);

            Action action = choice switch
            {
                1 => () => Auth.Login(),
                2 => () => Auth.Register(isAdmin: false),
                0 => () => Environment.Exit(0),
                _ => () =>
                {
                    ConsoleHelper.PrintError("Невірний вибір. Спробуйте ще раз.");
                    ConsoleHelper.WaitForKey();
                }
            };

            action();
        }

        public static void UserMenu()
        {
            ConsoleHelper.PrintHeader($"МЕНЮ КОРИСТУВАЧА [{Auth.CurrentAccount?.Login}]");
            Console.WriteLine(" 1. Пройти тест");
            Console.WriteLine(" 2. Переглянути минулі результати");
            Console.WriteLine(" 3. Переглянути Топ-20");
            Console.WriteLine(" 4. Налаштування профілю");
            Console.WriteLine(" 5. Вийти з акаунту");
            Console.WriteLine(" 0. Закрити програму");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("\nВиберіть дію > ");
            Console.ResetColor();

            byte.TryParse(Console.ReadLine(), out byte choice);

            Action action = choice switch
            {
                1 => () => QuizEngine.StartQuiz(),
                2 => () => QuizEngine.ShowUserHistory(),
                3 => () => QuizEngine.ShowTop20(),
                4 => () => Auth.ChangeSettings(),
                5 => () => Auth.Logout(),
                0 => () => Environment.Exit(0),
                _ => () =>
                {
                    ConsoleHelper.PrintError("Невірний вибір.");
                    ConsoleHelper.WaitForKey();
                }
            };

            action();
        }

        public static void AdminMenu()
        {
            ConsoleHelper.PrintHeader($"МЕНЮ АДМІНІСТРАТОРА [{Auth.CurrentAccount?.Login}]");
            Console.WriteLine(" 1. Створити нову вікторину");
            Console.WriteLine(" 2. Редагувати існуючу вікторину");
            Console.WriteLine(" 3. Видалити вікторину");
            Console.WriteLine(" 4. Налаштування профілю");
            Console.WriteLine(" 5. Додати нового адміна");
            Console.WriteLine(" 6. Вийти з акаунту");
            Console.WriteLine(" 0. Закрити програму");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("\nВиберіть дію > ");
            Console.ResetColor();

            byte.TryParse(Console.ReadLine(), out byte choice);

            Action action = choice switch
            {
                1 => () => QuizManager.CreateQuiz(),
                2 => () => QuizManager.EditQuiz(),
                3 => () => QuizManager.DeleteQuiz(),
                4 => () => Auth.ChangeSettings(),
                5 => () => Auth.Register(isAdmin: true),
                6 => () => Auth.Logout(),
                0 => () => Environment.Exit(0),
                _ => () =>
                {
                    ConsoleHelper.PrintError("Невірний вибір.");
                    ConsoleHelper.WaitForKey();
                }
            };

            action();
        }
    }
}
