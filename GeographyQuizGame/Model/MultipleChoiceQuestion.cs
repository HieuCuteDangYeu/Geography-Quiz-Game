namespace GeographyQuizGame.Model
{
    public class MultipleChoiceQuestion(string questionText, List<string> options, int correctAnswerIndex) : Question(questionText)
    {
        public List<string> Options { get; private set; } = options;
        public int CorrectAnswerIndex { get; private set; } = correctAnswerIndex;

        public override bool IsCorrect(string userAnswer)
        {
            if (int.TryParse(userAnswer, out int selectedIndex))
            {
                return selectedIndex == CorrectAnswerIndex;
            }
            return false;
        }

        public override string GetCorrectAnswer()
        {
            return Options[CorrectAnswerIndex];
        }
    }
}
