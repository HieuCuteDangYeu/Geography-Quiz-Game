using GeographyQuizGame.Model;

namespace GeographyQuizGame.Controls.PlayMode
{
    public partial class ResultsControl : UserControl
    {
        public event EventHandler? OnPlayAgain;
        public event EventHandler? OnViewAnswers;
        public event EventHandler? OnExit;

        public ResultsControl()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            Name = "ResultsControl";
            Size = new Size(700, 550);
            ResumeLayout(false);
        }

        public void Show(int score, int totalQuestions, double elapsedTime, List<Question> questions, List<string> userAnswers)
        {
            Controls.Clear();
            BackColor = Color.FromArgb(240, 248, 255);

            double percentage = totalQuestions > 0 ? (double)score / totalQuestions * 100 : 0;
            string trophy = percentage >= 90 ? "🏆" : percentage >= 70 ? "🥈" : percentage >= 50 ? "🥉" : "📚";
            string message = percentage >= 90 ? "Outstanding!" : percentage >= 70 ? "Well Done!" : percentage >= 50 ? "Good Job!" : "Keep Practicing!";

            #region Results Card
            Panel resultsCard = new()
            {
                Location = new Point(100, 50),
                Size = new Size(500, 400),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            Controls.Add(resultsCard);

            Label trophyLabel = new()
            {
                Text = trophy,
                Font = new Font("Segoe UI", 48),
                Location = new Point(0, 20),
                Size = new Size(500, 100),
                TextAlign = ContentAlignment.MiddleCenter
            };
            resultsCard.Controls.Add(trophyLabel);

            Label titleLabel = new()
            {
                Text = "🎉 Game Complete!",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 118, 210),
                Location = new Point(0, 130),
                Size = new Size(500, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };
            resultsCard.Controls.Add(titleLabel);

            Label messageLabel = new()
            {
                Text = message,
                Font = new Font("Segoe UI", 14, FontStyle.Italic),
                ForeColor = Color.Gray,
                Location = new Point(0, 170),
                Size = new Size(500, 35),
                TextAlign = ContentAlignment.MiddleCenter
            };
            resultsCard.Controls.Add(messageLabel);

            Panel scorePanel = new()
            {
                Location = new Point(50, 220),
                Size = new Size(400, 100),
                BackColor = Color.FromArgb(248, 249, 250),
                BorderStyle = BorderStyle.FixedSingle
            };
            resultsCard.Controls.Add(scorePanel);

            Label scoreLabel = new()
            {
                Text = $"📊 Your Score: {score} / {totalQuestions}",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 118, 210),
                Location = new Point(0, 5),
                Size = new Size(400, 50),
                TextAlign = ContentAlignment.MiddleCenter
            };
            scorePanel.Controls.Add(scoreLabel);

            Panel progressBar = new()
            {
                Location = new Point(50, 60),
                Size = new Size(300, 30),
                BackColor = Color.FromArgb(230, 230, 230),
                BorderStyle = BorderStyle.FixedSingle
            };
            scorePanel.Controls.Add(progressBar);

            Panel progressFill = new()
            {
                Location = new Point(0, 0),
                Size = new Size((int)(300 * percentage / 100), 30),
                BackColor = percentage >= 70 ? Color.FromArgb(76, 175, 80) : percentage >= 50 ? Color.FromArgb(255, 193, 7) : Color.FromArgb(244, 67, 54)
            };
            progressBar.Controls.Add(progressFill);

            Label percentageLabel = new()
            {
                Text = $"{percentage:F1}%",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(0, 5),
                Size = new Size(progressFill.Width, 20),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            progressFill.Controls.Add(percentageLabel);

            Label timeLabel = new()
            {
                Text = $"⏱️ Time: {elapsedTime:F2} minutes",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.Gray,
                Location = new Point(0, 330),
                Size = new Size(500, 35),
                TextAlign = ContentAlignment.MiddleCenter
            };
            resultsCard.Controls.Add(timeLabel);
            #endregion

            #region Button Panel
            Panel buttonPanel = new()
            {
                Location = new Point(70, 460),
                Size = new Size(600, 60),
                BackColor = Color.Transparent
            };
            Controls.Add(buttonPanel);

            Button playAgainBtn = new()
            {
                Text = "🎮 Play Again",
                Location = new Point(50, 10),
                Size = new Size(140, 40)
            };
            playAgainBtn.Click += (s, e) => OnPlayAgain?.Invoke(this, EventArgs.Empty);
            ApplyButtonStyle(playAgainBtn, Color.FromArgb(33, 150, 243));
            buttonPanel.Controls.Add(playAgainBtn);

            Button viewAnswersBtn = new()
            {
                Text = "📋 View Answers",
                Location = new Point(200, 10),
                Size = new Size(160, 40)
            };
            viewAnswersBtn.Click += (s, e) => ViewAnswersClick(questions, userAnswers);
            ApplyButtonStyle(viewAnswersBtn, Color.FromArgb(156, 39, 176));
            buttonPanel.Controls.Add(viewAnswersBtn);

            Button exitBtn = new()
            {
                Text = "📤 Exit",
                Location = new Point(370, 10),
                Size = new Size(140, 40)
            };
            exitBtn.Click += (s, e) => OnExit?.Invoke(this, EventArgs.Empty);
            ApplyButtonStyle(exitBtn, Color.FromArgb(211, 47, 47));
            buttonPanel.Controls.Add(exitBtn);
            #endregion
        }

        private static void ViewAnswersClick(List<Question> questions, List<string> userAnswers)
        {
            using Form answersForm = new()
            {
                Text = "Review Answers",
                Size = new Size(700, 500),
                StartPosition = FormStartPosition.CenterParent
            };
            TextBox reviewTextBox = new()
            {
                Multiline = true,
                Dock = DockStyle.Fill,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Consolas", 10),
                ReadOnly = true
            };

            System.Text.StringBuilder sb = new();
            for (int i = 0; i < questions.Count; i++)
            {
                var q = questions[i];
                string userAnswerText = GetUserAnswerText(q, userAnswers[i]);
                bool isCorrect = q.IsCorrect(userAnswers[i]);
                sb.AppendLine($"Question {i + 1}: {q.QuestionText}");
                sb.AppendLine($"  Your Answer: {userAnswerText} {(isCorrect ? " (Correct)" : " (Incorrect)")}");
                sb.AppendLine($"  Correct Answer: {q.GetCorrectAnswer()}");
                sb.AppendLine(new string('-', 50));
            }
            reviewTextBox.Text = sb.ToString();
            answersForm.Controls.Add(reviewTextBox);
            answersForm.ShowDialog();
        }

        private static string GetUserAnswerText(Question q, string userAnswer)
        {
            if (q is MultipleChoiceQuestion mcq && int.TryParse(userAnswer, out int index) && index < mcq.Options.Count)
            {
                return mcq.Options[index];
            }
            return userAnswer; // Works for OpenEnded and True/False
        }

        private static void ApplyButtonStyle(Button button, Color backgroundColor)
        {
            button.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            button.FlatStyle = FlatStyle.Flat;
            button.Cursor = Cursors.Hand;
            button.BackColor = backgroundColor;
            button.ForeColor = Color.White;
            button.FlatAppearance.BorderSize = 0;
        }
    }
}