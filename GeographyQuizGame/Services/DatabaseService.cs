using GeographyQuizGame.Model;
using Microsoft.Data.Sqlite;
using System.Data;
using System.Text.Json;

namespace GeographyQuizGame.Services
{
    public class DatabaseService
    {
        private readonly string connectionString;

        public DatabaseService()
        {
            string dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                       "GeographyQuizGame", "questions.db");

            Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

            connectionString = $"Data Source={dbPath}";
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            string createTableQuery = @"
                CREATE TABLE IF NOT EXISTS Questions (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    QuestionText TEXT NOT NULL,
                    QuestionType TEXT NOT NULL,
                    QuestionData TEXT NOT NULL,
                    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
                )";

            using var command = new SqliteCommand(createTableQuery, connection);
            command.ExecuteNonQuery();
        }

        public void SaveQuestion(Question question)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            string questionType = question.GetType().Name;
            string questionData = SerializeQuestionData(question);

            string insertQuery = @"
                INSERT INTO Questions (QuestionText, QuestionType, QuestionData)
                VALUES (@questionText, @questionType, @questionData)";

            using var command = new SqliteCommand(insertQuery, connection);
            command.Parameters.AddWithValue("@questionText", question.QuestionText);
            command.Parameters.AddWithValue("@questionType", questionType);
            command.Parameters.AddWithValue("@questionData", questionData);
            command.ExecuteNonQuery();
        }

        public List<Question> LoadAllQuestions()
        {
            var questions = new List<Question>();

            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            string selectQuery = "SELECT QuestionText, QuestionType, QuestionData FROM Questions ORDER BY Id";

            using var command = new SqliteCommand(selectQuery, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                string questionText = reader.GetString("QuestionText");
                string questionType = reader.GetString("QuestionType");
                string questionData = reader.GetString("QuestionData");

                Question? question = DeserializeQuestion(questionText, questionType, questionData);
                if (question != null)
                {
                    questions.Add(question);
                }
            }

            return questions;
        }

        public void UpdateQuestion(int index, Question question)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            // Get the ID of the question at the specified index
            string getIdQuery = "SELECT Id FROM Questions ORDER BY Id LIMIT 1 OFFSET @index";
            using var getIdCommand = new SqliteCommand(getIdQuery, connection);
            getIdCommand.Parameters.AddWithValue("@index", index);

            var idResult = getIdCommand.ExecuteScalar();
            if (idResult == null) return;

            long questionId = (long)idResult;

            string questionType = question.GetType().Name;
            string questionData = SerializeQuestionData(question);

            string updateQuery = @"
                UPDATE Questions 
                SET QuestionText = @questionText, 
                    QuestionType = @questionType, 
                    QuestionData = @questionData
                WHERE Id = @id";

            using var command = new SqliteCommand(updateQuery, connection);
            command.Parameters.AddWithValue("@questionText", question.QuestionText);
            command.Parameters.AddWithValue("@questionType", questionType);
            command.Parameters.AddWithValue("@questionData", questionData);
            command.Parameters.AddWithValue("@id", questionId);
            command.ExecuteNonQuery();
        }

        public void DeleteQuestion(int index)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            // Get the ID of the question at the specified index
            string getIdQuery = "SELECT Id FROM Questions ORDER BY Id LIMIT 1 OFFSET @index";
            using var getIdCommand = new SqliteCommand(getIdQuery, connection);
            getIdCommand.Parameters.AddWithValue("@index", index);

            var idResult = getIdCommand.ExecuteScalar();
            if (idResult == null) return;

            long questionId = (long)idResult;

            string deleteQuery = "DELETE FROM Questions WHERE Id = @id";
            using var command = new SqliteCommand(deleteQuery, connection);
            command.Parameters.AddWithValue("@id", questionId);
            command.ExecuteNonQuery();
        }

        public int GetQuestionCount()
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            string countQuery = "SELECT COUNT(*) FROM Questions";
            using var command = new SqliteCommand(countQuery, connection);
            return Convert.ToInt32(command.ExecuteScalar());
        }

        private static string SerializeQuestionData(Question question)
        {
            return question switch
            {
                MultipleChoiceQuestion mcq => JsonSerializer.Serialize(new
                {
                    mcq.Options,
                    mcq.CorrectAnswerIndex
                }),
                OpenEndedQuestion oeq => JsonSerializer.Serialize(new
                {
                    oeq.CorrectAnswer,
                    oeq.AlternativeAnswers
                }),
                TrueFalseQuestion tfq => JsonSerializer.Serialize(new
                {
                    tfq.CorrectAnswer
                }),
                _ => "{}"
            };
        }

        private static Question? DeserializeQuestion(string questionText, string questionType, string questionData)
        {
            try
            {
                return questionType switch
                {
                    "MultipleChoiceQuestion" => DeserializeMultipleChoice(questionText, questionData),
                    "OpenEndedQuestion" => DeserializeOpenEnded(questionText, questionData),
                    "TrueFalseQuestion" => DeserializeTrueFalse(questionText, questionData),
                    _ => null
                };
            }
            catch
            {
                return null;
            }
        }

        private static MultipleChoiceQuestion DeserializeMultipleChoice(string questionText, string questionData)
        {
            using var doc = JsonDocument.Parse(questionData);
            var root = doc.RootElement;

            var options = root.GetProperty("Options").EnumerateArray()
                            .Select(x => x.GetString()!)
                            .ToList();
            int correctAnswerIndex = root.GetProperty("CorrectAnswerIndex").GetInt32();

            return new MultipleChoiceQuestion(questionText, options, correctAnswerIndex);
        }

        private static OpenEndedQuestion DeserializeOpenEnded(string questionText, string questionData)
        {
            using var doc = JsonDocument.Parse(questionData);
            var root = doc.RootElement;

            string correctAnswer = root.GetProperty("CorrectAnswer").GetString()!;
            var alternativeAnswers = root.GetProperty("AlternativeAnswers").EnumerateArray()
                                      .Select(x => x.GetString()!)
                                      .ToList();

            return new OpenEndedQuestion(questionText, correctAnswer, alternativeAnswers);
        }

        private static TrueFalseQuestion DeserializeTrueFalse(string questionText, string questionData)
        {
            using var doc = JsonDocument.Parse(questionData);
            var root = doc.RootElement;

            bool correctAnswer = root.GetProperty("CorrectAnswer").GetBoolean();

            return new TrueFalseQuestion(questionText, correctAnswer);
        }
    }
}