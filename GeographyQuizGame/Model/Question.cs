namespace GeographyQuizGame.Model
{
    public abstract class Question(string questionText)
    {
        public string QuestionText { get; protected set; } = questionText;

        public abstract bool IsCorrect(string userAnswer);
        public abstract string GetCorrectAnswer();
    }
}
