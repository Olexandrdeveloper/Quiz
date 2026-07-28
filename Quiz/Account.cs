using System;
using System.Collections.Generic;
using System.Text;

namespace Quiz
{
    internal class Account
    {
        public string Login { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public DateOnly DateOfBirth { get; set; } = DateOnly.MinValue;
        public bool IsAdmin { get; set; } = false;

        public void PrintProfileInfo()
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("┌──────────────────────────────────────────────┐");
            Console.WriteLine($"│ Логін:          {Login,-28} │");
            Console.WriteLine($"│ Дата народження: {DateOfBirth.ToString("yyyy-MM-dd"),-27} │");
            Console.WriteLine($"│ Роль:           {(IsAdmin ? "Адміністратор" : "Користувач"),-28} │");
            Console.WriteLine("└──────────────────────────────────────────────┘");
            Console.ResetColor();
        }
    }
}
