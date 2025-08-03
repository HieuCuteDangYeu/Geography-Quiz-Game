using GeographyQuizGame.Model;

namespace GeographyQuizGame.Controls.PlayMode
{
    public partial class GameplayControl : UserControl
    {
        private Question? _currentQuestion;

        public delegate void AnswerSubmitEventHandler(object sender, string userAnswer);
        public event AnswerSubmitEventHandler? OnAnswerSubmitted;

        public GameplayControl()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            Name = "GameplayControl";
            Size = new Size(700, 500);
            ResumeLayout(false);
        }

        public void DisplayQuestion(Question question, int questionNumber, int totalQuestions)
        {
            _currentQuestion = question;
            Controls.Clear();
            BackColor = Color.White;

            #region Progress Header
            Panel headerPanel = new()
            {
                Location = new Point(30, 20),
                Size = new Size(640, 60),
                BackColor = Color.FromArgb(25, 118, 210)
            };
            Controls.Add(headerPanel);

            Label progressLabel = new()
            {
                Text = $"Question {questionNumber} of {totalQuestions}",
                Location = new Point(20, 10),
                Size = new Size(200, 20),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.White
            };
            headerPanel.Controls.Add(progressLabel);

            Panel progressBarBg = new()
            {
                Location = new Point(25, 40),
                Size = new Size(590, 8),
                BackColor = Color.FromArgb(200, 255, 255, 255)
            };
            headerPanel.Controls.Add(progressBarBg);

            int progressWidth = (int)(590 * (double)questionNumber / totalQuestions);

            Panel progressBarFill = new()
            {
                Location = new Point(0, 0),
                Size = new Size(progressWidth, 8),
                BackColor = Color.FromArgb(76, 175, 80)
            };
            progressBarBg.Controls.Add(progressBarFill);
            #endregion

            #region Question Card
            Panel questionCard = new()
            {
                Location = new Point(30, 100),
                Size = new Size(640, 115),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            Controls.Add(questionCard);

            string questionTypeIcon = question switch { MultipleChoiceQuestion => "🔘", OpenEndedQuestion => "✏️", TrueFalseQuestion => "✅", _ => "❓" };

            Label typeLabel = new()
            {
                Text = $"{questionTypeIcon} {question.GetType().Name.Replace("Question", "")}",
                Location = new Point(20, 15),
                Size = new Size(200, 20),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.Gray
            };
            questionCard.Controls.Add(typeLabel);

            Label questionLabel = new()
            {
                Text = question.QuestionText,
                Location = new Point(20, 40),
                Size = new Size(600, 0),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                MaximumSize = new Size(600, 0)
            };
            questionCard.Controls.Add(questionLabel);
            #endregion

            #region Answer Area
            Panel answerPanel = new()
            {
                Location = new Point(30, 220),
                Size = new Size(640, 200),
                Name = "gameAnswerPanel",
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            Controls.Add(answerPanel);

            if (question is MultipleChoiceQuestion mcq) ShowMultipleChoiceQuestion(answerPanel, mcq);
            else if (question is OpenEndedQuestion) ShowOpenEndedQuestion(answerPanel);
            else if (question is TrueFalseQuestion) ShowTrueFalseQuestion(answerPanel);
            #endregion

            #region Submit Button
            Panel buttonPanel = new()
            {
                Location = new Point(30, 440),
                Size = new Size(640, 50),
                BackColor = Color.Transparent
            };
            Controls.Add(buttonPanel);

            Button submitBtn = new()
            {
                Text = "📤 Submit Answer",
                Location = new Point(0, 10),
                Size = new Size(150, 35)
            };
            submitBtn.Click += SubmitAnswer_Click;
            ApplyButtonStyle(submitBtn, Color.FromArgb(76, 175, 80));
            buttonPanel.Controls.Add(submitBtn);
            #endregion
        }

        private void SubmitAnswer_Click(object? sender, EventArgs e)
        {
            string? userAnswer = GetUserAnswer();
            if (userAnswer == null)
            {
                MessageBox.Show("Please provide an answer.", "No Answer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            OnAnswerSubmitted?.Invoke(this, userAnswer);
        }

        private string? GetUserAnswer()
        {
            if (Controls.Find("gameAnswerPanel", true).FirstOrDefault() is not Panel answerPanel) return null;

            if (_currentQuestion is MultipleChoiceQuestion mcq)
            {
                for (int i = 0; i < mcq.Options.Count; i++)
                {
                    if (answerPanel.Controls.Find($"gameOption{i}", true).FirstOrDefault() is RadioButton { Checked: true })
                    {
                        return i.ToString();
                    }
                }
            }
            else if (_currentQuestion is OpenEndedQuestion)
            {
                if (answerPanel.Controls.Find("gameAnswerTextBox", true).FirstOrDefault() is TextBox answerTextBox)
                {
                    return string.IsNullOrWhiteSpace(answerTextBox.Text) ? null : answerTextBox.Text.Trim();
                }
            }
            else if (_currentQuestion is TrueFalseQuestion)
            {
                if (answerPanel.Controls.Find("gameTrueRadio", true).FirstOrDefault() is RadioButton { Checked: true }) return "true";
                if (answerPanel.Controls.Find("gameFalseRadio", true).FirstOrDefault() is RadioButton { Checked: true }) return "false";
            }
            return null;
        }

        #region Answer UI Helpers
        private static void ShowMultipleChoiceQuestion(Panel answerPanel, MultipleChoiceQuestion question)
        {
            for (int i = 0; i < question.Options.Count; i++)
            {
                RadioButton optionRadio = new()
                {
                    Text = $"{(char)('A' + i)}. {question.Options[i]}",
                    Font = new Font("Segoe UI", 10),
                    Location = new Point(20, 20 + i * 35),
                    Size = new Size(600, 25),
                    Name = $"gameOption{i}"
                };
                answerPanel.Controls.Add(optionRadio);
            }
        }

        private static void ShowOpenEndedQuestion(Panel answerPanel)
        {
            Label answerLabel = new()
            {
                Text = "Your Answer (1-4 words):",
                Location = new Point(20, 20),
                Size = new Size(200, 20)
            };
            answerPanel.Controls.Add(answerLabel);
            TextBox answerTextBox = new()
            {
                Location = new Point(20, 50),
                Size = new Size(400, 25),
                Name = "gameAnswerTextBox"
            };
            answerPanel.Controls.Add(answerTextBox);
        }

        private static void ShowTrueFalseQuestion(Panel answerPanel)
        {
            RadioButton trueRadio = new()
            {
                Text = "True",
                Location = new Point(20, 20),
                Size = new Size(100, 25),
                Name = "gameTrueRadio"
            };
            answerPanel.Controls.Add(trueRadio);
            RadioButton falseRadio = new()
            {
                Text = "False",
                Location = new Point(20, 50),
                Size = new Size(100, 25),
                Name = "gameFalseRadio"
            };
            answerPanel.Controls.Add(falseRadio);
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
        #endregion
    }
}