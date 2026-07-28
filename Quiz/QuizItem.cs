using System;
using System.Collections.Generic;
using System.Text;

namespace Quiz
{
    internal class QuizItem
    {
        public string Id { get; set; } = System.Guid.NewGuid().ToString();
        public string Title { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public List<Question> Questions { get; set; } = new();
    }
}
