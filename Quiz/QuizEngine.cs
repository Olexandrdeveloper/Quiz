using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Quiz
{
    internal static class QuizEngine
    {
        private const string ResultsFilePath = "results.json";
        public static List<QuizResult> Results { get; private set; } = new();

        static QuizEngine()
        {
            LoadResults();
        }

        public static void StartQuiz()
        {
            if (QuizManager.Quizzes.Count == 0)
            {
                ConsoleHelper.PrintWarning("Немає доступних вікторин для проходження.");
                ConsoleHelper.WaitForKey();
                return;
            }

            ConsoleHelper.PrintHeader("ВИБІР ВІКТОРИНИ");
            Console.WriteLine(" 1. Вибрати за категорією");
            Console.WriteLine(" 2. Показати всі вікторини");
            Console.WriteLine(" 0. Назад");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("\nВиберіть режим > ");
            Console.ResetColor();

            string choice = Console.ReadLine()?.Trim() ?? "";
            List<QuizItem> availableQuizzes = new();

            if (choice == "1")
            {
                var categories = QuizManager.Quizzes.Select(q => q.Category).Distinct().ToList();
                ConsoleHelper.PrintHeader("КАТЕГОРІЇ");
                for (int i = 0; i < categories.Count; i++)
                    Console.WriteLine($" {i + 1}. {categories[i]}");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("\nВиберіть категорію > ");
                Console.ResetColor();

                if (int.TryParse(Console.ReadLine(), out int catIdx) && catIdx > 0 && catIdx <= categories.Count)
                {
                    string selectedCat = categories[catIdx - 1];
                    availableQuizzes = QuizManager.Quizzes.Where(q => q.Category == selectedCat).ToList();
                }
                else return;
            }
            else if (choice == "2")
            {
                availableQuizzes = QuizManager.Quizzes;
            }
            else return;

            ConsoleHelper.PrintHeader("ДОСТУПНІ ВІКТОРИНИ");
            for (int i = 0; i < availableQuizzes.Count; i++)
                Console.WriteLine($" {i + 1}. [{availableQuizzes[i].Category}] {availableQuizzes[i].Title}");
            
            Console.WriteLine(" 0. Назад");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("\nВиберіть номер вікторини > ");
            Console.ResetColor();

            if (!int.TryParse(Console.ReadLine(), out int qIdx) || qIdx <= 0 || qIdx > availableQuizzes.Count)
                return;

            QuizItem selectedQuiz = availableQuizzes[qIdx - 1];
            RunTestProcess(selectedQuiz);
        }

        private static void RunTestProcess(QuizItem quiz)
        {
            int score = 0;

            for (int i = 0; i < quiz.Questions.Count; i++)
            {
                var q = quiz.Questions[i];
                ConsoleHelper.PrintHeader($"{quiz.Title} | Питання {i + 1} з {quiz.Questions.Count}");
                Console.WriteLine($"\n{q.Text}\n");

                for (int j = 0; j < q.Options.Count; j++)
                    Console.WriteLine($" {j + 1}. {q.Options[j]}");

                if (q.CorrectOptionIndexes.Count > 1)
                {
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("\n(Увага: у цьому питанні декілька правильних відповідей! Вводьте через пробіл)");
                    Console.ResetColor();
                }

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("\nВаша відповідь > ");
                Console.ResetColor();

                string input = Console.ReadLine()?.Trim() ?? "";

                List<int> userAnswers = input
                    .Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => int.TryParse(s, out int n) ? n : -1)
                    .Distinct()
                    .OrderBy(n => n)
                    .ToList();

                var correctAnswers = q.CorrectOptionIndexes.OrderBy(n => n).ToList();

                if (userAnswers.SequenceEqual(correctAnswers))
                    score++;
            }

            QuizResult result = new QuizResult
            {
                UserLogin = Auth.CurrentAccount?.Login ?? "Гість",
                QuizTitle = quiz.Title,
                Category = quiz.Category,
                Score = score,
                TotalQuestions = quiz.Questions.Count
            };

            Results.Add(result);
            SaveResults();

            ConsoleHelper.PrintHeader("ТЕСТ ЗАВЕРШЕНО!");
            Console.WriteLine($"Ваш результат: {score} з {quiz.Questions.Count} ({result.Percentage}%)");
            ConsoleHelper.WaitForKey();
        }

        public static void ShowUserHistory()
        {
            string currentLogin = Auth.CurrentAccount?.Login ?? "";
            var userResults = Results
                .Where(r => r.UserLogin == currentLogin)
                .OrderByDescending(r => r.Date)
                .ToList();

            ConsoleHelper.PrintHeader($"ІСТОРІЯ ТЕСТІВ [{currentLogin}]");

            if (userResults.Count == 0)
                ConsoleHelper.PrintWarning("Ви ще не проходили жодної вікторини.");
            else
            {
                foreach (var r in userResults)
                    Console.WriteLine($" [{r.Date:dd.MM.yyyy HH:mm}] {r.QuizTitle} ({r.Category}) — {r.Score}/{r.TotalQuestions} ({r.Percentage}%)");
            }
            ConsoleHelper.WaitForKey();
        }

        public static void ShowTop20()
        {
            ConsoleHelper.PrintHeader("ТАБЛИЦЯ ЛІДЕРІВ (ТОП-20)");

            if (Results.Count == 0)
            {
                ConsoleHelper.PrintWarning("Поки немає жодного проходження.");
                ConsoleHelper.WaitForKey();
                return;
            }

            var top20 = Results
                .OrderByDescending(r => r.Score)
                .ThenBy(r => r.Date)
                .Take(20)
                .ToList();

            Console.WriteLine(" №  | Користувач       | Вікторина             | Бали  | Відсоток");
            Console.WriteLine(new string('-', 65));

            for (int i = 0; i < top20.Count; i++)
            {
                var r = top20[i];
                Console.WriteLine($" {i + 1,-2} | {r.UserLogin,-16} | {Truncate(r.QuizTitle, 21),-21} | {r.Score,2}/12 | {r.Percentage}%");
            }

            ConsoleHelper.WaitForKey();
        }

        private static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength - 3) + "...";
        }

        private static void SaveResults()
        {
            try
            {
                string json = JsonSerializer.Serialize(Results, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(ResultsFilePath, json);
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError($"Помилка збереження результатів: {ex.Message}");
            }
        }

        private static void LoadResults()
        {
            try
            {
                if (File.Exists(ResultsFilePath))
                {
                    string json = File.ReadAllText(ResultsFilePath);
                    Results = JsonSerializer.Deserialize<List<QuizResult>>(json) ?? new List<QuizResult>();
                }
            }
            catch
            {
                Results = new List<QuizResult>();
            }
        }
    }
}