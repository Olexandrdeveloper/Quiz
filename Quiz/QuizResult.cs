using System;
using System.Collections.Generic;
using System.Text;

namespace Quiz
{
    internal class QuizResult
    {
        public string UserLogin { get; set; } = string.Empty;
        public string QuizTitle { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int Score { get; set; } 
        public int TotalQuestions { get; set; } = 12;
        public double Percentage => Math.Round((double)Score / TotalQuestions * 100, 1);
        public DateTime Date { get; set; } = DateTime.Now;
    }
}
