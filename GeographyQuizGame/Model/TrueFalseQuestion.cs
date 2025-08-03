namespace GeographyQuizGame.Model
{
    public class TrueFalseQuestion(string questionText, bool correctAnswer) : Question(questionText)
    {
        public bool CorrectAnswer { get; private set; } = correctAnswer;

        public override bool IsCorrect(string userAnswer)
        {
            if (bool.TryParse(userAnswer, out bool parsedAnswer))
            {
                return parsedAnswer == CorrectAnswer;
            }
            return false;
        }

        public override string GetCorrectAnswer()
        {
            return CorrectAnswer.ToString();
        }
    }
}
