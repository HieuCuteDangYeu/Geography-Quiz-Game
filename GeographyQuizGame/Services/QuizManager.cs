using GeographyQuizGame.Enums;
using GeographyQuizGame.Model;

namespace GeographyQuizGame.Services
{
    public class QuizManager
    {
        private readonly DatabaseService databaseService;
        private List<Question> questions = [];

        public QuizManager()
        {
            databaseService = new DatabaseService();
            LoadQuestionsFromDatabase();
        }

        private void LoadQuestionsFromDatabase()
        {
            try
            {
                questions = databaseService.LoadAllQuestions();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading questions: {ex.Message}");
                questions = [];
            }
        }

        public void AddQuestion(Question question)
        {
            try
            {
                databaseService.SaveQuestion(question);
                questions.Add(question);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to add question: {ex.Message}");
            }
        }

        public void EditQuestion(int index, Question question)
        {
            if (index < 0 || index >= questions.Count)
                throw new ArgumentOutOfRangeException(nameof(index), "Invalid question index");

            try
            {
                databaseService.UpdateQuestion(index, question);
                questions[index] = question;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to update question: {ex.Message}");
            }
        }

        public void DeleteQuestion(int index)
        {
            if (index < 0 || index >= questions.Count)
                throw new ArgumentOutOfRangeException(nameof(index), "Invalid question index");

            try
            {
                databaseService.DeleteQuestion(index);
                questions.RemoveAt(index);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to delete question: {ex.Message}");
            }
        }

        public List<Question> GetQuestions(QuestionSelectionMode selectionMode, int count, Type? questionType = null)
        {
            return selectionMode switch
            {
                QuestionSelectionMode.All => [.. questions.Take(count)],

                QuestionSelectionMode.Random => [.. questions.OrderBy(q => Guid.NewGuid()).Take(count)],

                QuestionSelectionMode.ByType when questionType != null =>
                    [.. questions.Where(q => q.GetType() == questionType).Take(count)],

                _ => []
            };
        }

        public Question? GetQuestion(int index)
        {
            if (index < 0 || index >= questions.Count)
                return null;
            return questions[index];
        }

        public List<Question> GetAllQuestions()
        {
            return [.. questions];
        }

        public int GetQuestionCount()
        {
            return questions.Count;
        }

        public void RefreshFromDatabase()
        {
            LoadQuestionsFromDatabase();
        }
    }
}