using System;
using System.Collections.Generic;
using System.Text;

namespace Quiz
{
    internal class Question
    {
        public string Text { get; set; } = string.Empty;
        public List<string> Options { get; set; } = new();
        public List<int> CorrectOptionIndexes { get; set; } = new();
    }
}
