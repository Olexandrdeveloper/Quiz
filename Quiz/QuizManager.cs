using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Quiz
{
    internal static class QuizManager
    {
        private const string FilePath = "quizzes.json";
        public static List<QuizItem> Quizzes { get; private set; } = new();

        static QuizManager()
        {
            LoadQuizzes();
        }

        public static void CreateQuiz()
        {
            ConsoleHelper.PrintHeader("СТВОРЕННЯ НОВОЇ ВІКТОРИНИ");

            Console.Write("Введіть назву вікторини (0 - назад): ");
            string title = Console.ReadLine()?.Trim() ?? "";
            if (title == "0" || string.IsNullOrWhiteSpace(title)) return;

            Console.Write("Введіть категорію (напр. Історія, Географія) (0 - назад): ");
            string category = Console.ReadLine()?.Trim() ?? "";
            if (category == "0" || string.IsNullOrWhiteSpace(category)) return;

            QuizItem newQuiz = new QuizItem
            {
                Title = title,
                Category = category
            };

            AddQuestionsToQuiz(newQuiz);

            if (newQuiz.Questions.Count < 12)
            {
                ConsoleHelper.PrintError("Вікторину не збережено, оскільки вона має містити строго 12 питань!");
                ConsoleHelper.WaitForKey();
                return;
            }

            Quizzes.Add(newQuiz);
            SaveQuizzes();
            ConsoleHelper.PrintSuccess("Вікторину з 12 питань успішно збережено в базу!");
            ConsoleHelper.WaitForKey();
        }

        private static void AddQuestionsToQuiz(QuizItem quiz)
        {
            while (quiz.Questions.Count < 12)
            {
                ConsoleHelper.PrintHeader($"ДОДАВАННЯ ПИТАНЬ (Питання {quiz.Questions.Count + 1} з 12)");
                Console.WriteLine(" 1. Ввести питання");
                Console.WriteLine(" 0. Скасувати створення всієї вікторини");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("\nВиберіть дію > ");
                Console.ResetColor();

                string choice = Console.ReadLine()?.Trim() ?? "";

                if (choice == "0")
                {
                    quiz.Questions.Clear();
                    return;
                }

                if (choice == "1")
                {
                    Question? q = CreateQuestion();
                    if (q != null)
                    {
                        quiz.Questions.Add(q);
                        ConsoleHelper.PrintSuccess($"Питання {quiz.Questions.Count}/12 успішно додано!");
                        ConsoleHelper.WaitForKey();
                    }
                    else
                    {
                        ConsoleHelper.PrintWarning("Введення питання скасовано.");
                        ConsoleHelper.WaitForKey();
                    }
                }
            }
        }

        private static Question? CreateQuestion()
        {
            ConsoleHelper.PrintHeader("НОВЕ ПИТАННЯ");

            Console.Write("Текст питання (0 - скасувати): ");
            string text = Console.ReadLine()?.Trim() ?? "";
            if (text == "0" || string.IsNullOrWhiteSpace(text)) return null;

            List<string> options = new();
            Console.WriteLine("\nВведіть варіанти відповідей (мінімум 2, введіть '0' коли закінчите):");

            int optIndex = 1;
            while (true)
            {
                Console.Write($"Варіант {optIndex}: ");
                string opt = Console.ReadLine()?.Trim() ?? "";
                if (opt == "0")
                {
                    if (options.Count < 2)
                    {
                        ConsoleHelper.PrintError("Потрібно вказати хоча б 2 варіанти!");
                        continue;
                    }
                    break;
                }
                if (!string.IsNullOrWhiteSpace(opt))
                {
                    options.Add(opt);
                    optIndex++;
                }
            }

            Console.WriteLine("\nВкажіть номери правильних відповідей через пробіл або кому (наприклад: 1 3):");
            Console.Write("Правильні варіанти: ");
            string correctInput = Console.ReadLine()?.Trim() ?? "";

            List<int> correctIndexes = correctInput
                .Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => int.TryParse(s, out int n) ? n : -1)
                .Where(n => n >= 1 && n <= options.Count)
                .Distinct()
                .ToList();

            if (correctIndexes.Count == 0)
            {
                ConsoleHelper.PrintError("Не вибрано жодної правильної відповіді! Питання скасовано.");
                ConsoleHelper.WaitForKey();
                return null;
            }

            return new Question
            {
                Text = text,
                Options = options,
                CorrectOptionIndexes = correctIndexes
            };
        }

        public static void DeleteQuiz()
        {
            ConsoleHelper.PrintHeader("ВИДАЛЕННЯ ВІКТОРИНИ");
            if (Quizzes.Count == 0)
            {
                ConsoleHelper.PrintWarning("Немає доступних вікторин.");
                ConsoleHelper.WaitForKey();
                return;
            }

            for (int i = 0; i < Quizzes.Count; i++)
            {
                Console.WriteLine($" {i + 1}. [{Quizzes[i].Category}] {Quizzes[i].Title} ({Quizzes[i].Questions.Count} питань)");
            }
            Console.WriteLine(" 0. Назад");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("\nВиберіть номер вікторини для видалення > ");
            Console.ResetColor();

            if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= Quizzes.Count)
            {
                var removed = Quizzes[idx - 1];
                Quizzes.RemoveAt(idx - 1);
                SaveQuizzes();
                ConsoleHelper.PrintSuccess($"Вікторину '{removed.Title}' видалено!");
            }
            ConsoleHelper.WaitForKey();
        }

        public static void EditQuiz()
        {
            ConsoleHelper.PrintHeader("РЕДАГУВАННЯ ВІКТОРИНИ");
            if (Quizzes.Count == 0)
            {
                ConsoleHelper.PrintWarning("Немає доступних вікторин для редагування.");
                ConsoleHelper.WaitForKey();
                return;
            }

            for (int i = 0; i < Quizzes.Count; i++)
                Console.WriteLine($" {i + 1}. [{Quizzes[i].Category}] {Quizzes[i].Title} ({Quizzes[i].Questions.Count} питань)");

            Console.WriteLine(" 0. Назад");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("\nВиберіть номер вікторини > ");
            Console.ResetColor();

            if (!int.TryParse(Console.ReadLine(), out int idx) || idx <= 0 || idx > Quizzes.Count)
                return;

            QuizItem quiz = Quizzes[idx - 1];

            while (true)
            {
                ConsoleHelper.PrintHeader($"РЕДАГУВАННЯ: {quiz.Title}");
                Console.WriteLine($" Категорія: {quiz.Category}");
                Console.WriteLine($" Кількість питань: {quiz.Questions.Count}\n");
                Console.WriteLine(" 1. Змінити назву та категорію");
                Console.WriteLine(" 2. Переглянути / Редагувати питання");
                Console.WriteLine(" 0. Зберегти та повернутися");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("\nВиберіть дію > ");
                Console.ResetColor();

                string choice = Console.ReadLine()?.Trim() ?? "";

                switch (choice)
                {
                    case "1":
                        Console.Write($"\nНова назва (Enter - залишити '{quiz.Title}'): ");
                        string newTitle = Console.ReadLine()?.Trim() ?? "";
                        if (!string.IsNullOrWhiteSpace(newTitle)) quiz.Title = newTitle;

                        Console.Write($"Нова категорія (Enter - залишити '{quiz.Category}'): ");
                        string newCat = Console.ReadLine()?.Trim() ?? "";
                        if (!string.IsNullOrWhiteSpace(newCat)) quiz.Category = newCat;

                        SaveQuizzes();
                        ConsoleHelper.PrintSuccess("Основну інформацію оновлено!");
                        ConsoleHelper.WaitForKey();
                        break;

                    case "2":
                        EditQuizQuestions(quiz);
                        break;

                    case "0":
                        SaveQuizzes();
                        return;
                }
            }
        }

        private static void EditQuizQuestions(QuizItem quiz)
        {
            if (quiz.Questions.Count == 0)
            {
                ConsoleHelper.PrintWarning("У цій вікторині немає питань.");
                ConsoleHelper.WaitForKey();
                return;
            }

            ConsoleHelper.PrintHeader($"ПИТАННЯ ВІКТОРИНИ: {quiz.Title}");
            for (int i = 0; i < quiz.Questions.Count; i++)
                Console.WriteLine($" {i + 1}. {quiz.Questions[i].Text}");

            Console.WriteLine(" 0. Назад");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("\nВиберіть номер питання для зміни > ");
            Console.ResetColor();

            if (!int.TryParse(Console.ReadLine(), out int qIdx) || qIdx <= 0 || qIdx > quiz.Questions.Count)
                return;

            Question? updated = CreateQuestion();
            if (updated != null)
            {
                quiz.Questions[qIdx - 1] = updated;
                SaveQuizzes();
                ConsoleHelper.PrintSuccess("Питання успішно оновлено!");
                ConsoleHelper.WaitForKey();
            }
        }


        private static void SaveQuizzes()
        {
            try
            {
                string json = JsonSerializer.Serialize(Quizzes, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(FilePath, json);
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError($"Помилка збереження вікторин: {ex.Message}");
            }
        }

        private static void LoadQuizzes()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    string json = File.ReadAllText(FilePath);
                    Quizzes = JsonSerializer.Deserialize<List<QuizItem>>(json) ?? new List<QuizItem>();
                }
            }
            catch
            {
                Quizzes = new List<QuizItem>();
            }
        }
    }
}
