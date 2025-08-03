namespace GeographyQuizGame.Model
{
    public class OpenEndedQuestion(string questionText, string correctAnswer, List<string> alternativeAnswers) : Question(questionText)
    {
        public string CorrectAnswer { get; private set; } = correctAnswer;
        public List<string> AlternativeAnswers { get; private set; } = alternativeAnswers;

        public override bool IsCorrect(string userAnswer)
        {
            if (string.Equals(userAnswer, CorrectAnswer, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            return AlternativeAnswers.Any(alt => string.Equals(userAnswer, alt, StringComparison.OrdinalIgnoreCase));
        }

        public override string GetCorrectAnswer()
        {
            if (AlternativeAnswers.Count != 0)
            {
                return $"{CorrectAnswer} (or {string.Join(", ", AlternativeAnswers)})";
            }
            return CorrectAnswer;
        }
    }
}
