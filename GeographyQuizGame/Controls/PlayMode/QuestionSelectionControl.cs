using GeographyQuizGame.Enums;
using GeographyQuizGame.Model;
using GeographyQuizGame.Services;

namespace GeographyQuizGame.Controls.PlayMode
{
    public partial class QuestionSelectionControl : UserControl
    {
        private readonly QuizManager _quizManager;
        private QuestionSelectionMode _selectionMode = QuestionSelectionMode.All;

        // Define a delegate and a public event. Form1 will subscribe to this.
        public delegate void StartGameEventHandler(object sender, List<Question> selectedQuestions);
        public event StartGameEventHandler? OnStartGame;

        // Event for when the user wants to go back to the main menu
        public event EventHandler? OnBackToMenu;

        public QuestionSelectionControl(QuizManager quizManager)
        {
            InitializeComponent();
            _quizManager = quizManager;
            SetupSelectionUI();
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            Name = "QuestionSelectionControl";
            Size = new Size(700, 500);
            ResumeLayout(false);
        }

        private void SetupSelectionUI()
        {
            BackColor = Color.White;

            Label headerLabel = new()
            {
                Text = "🎮 Select Questions to Play",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(50, 30),
                Size = new Size(600, 40),
                ForeColor = Color.FromArgb(25, 118, 210),
                TextAlign = ContentAlignment.MiddleCenter
            };
            Controls.Add(headerLabel);

            Panel modePanel = new()
            {
                Location = new Point(50, 90),
                Size = new Size(600, 120),
                BackColor = Color.FromArgb(248, 249, 250),
                BorderStyle = BorderStyle.FixedSingle
            };
            Controls.Add(modePanel);

            Label modeLabel = new()
            {
                Text = "Selection Mode:",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(15, 15),
                Size = new Size(150, 25)
            };
            modePanel.Controls.Add(modeLabel);

            RadioButton allQuestionsRadio = new()
            {
                Text = "🌍 All Questions",
                Location = new Point(20, 45),
                Size = new Size(170, 25),
                Name = "allQuestionsRadio",
                Checked = true,
                Font = new Font("Segoe UI", 10)
            };
            allQuestionsRadio.CheckedChanged += SelectionModeChanged;
            modePanel.Controls.Add(allQuestionsRadio);

            RadioButton randomRadio = new()
            {
                Text = "🎲 Random Questions",
                Location = new Point(20, 75),
                Size = new Size(210, 25),
                Name = "randomRadio",
                Font = new Font("Segoe UI", 10)
            };
            randomRadio.CheckedChanged += SelectionModeChanged;
            modePanel.Controls.Add(randomRadio);

            RadioButton byTypeRadio = new()
            {
                Text = "📂 By Question Type",
                Location = new Point(350, 45),
                Size = new Size(200, 25),
                Name = "byTypeRadio",
                Font = new Font("Segoe UI", 10)
            };
            byTypeRadio.CheckedChanged += SelectionModeChanged;
            modePanel.Controls.Add(byTypeRadio);

            Panel optionsPanel = new()
            {
                Location = new Point(50, 230),
                Size = new Size(600, 120),
                BorderStyle = BorderStyle.FixedSingle,
                Name = "optionsPanel"
            };
            Controls.Add(optionsPanel);

            Button startGameBtn = new()
            {
                Text = "🚀 Start Quiz",
                Location = new Point(360, 380),
                Size = new Size(150, 40)
            };
            ApplyButtonStyle(startGameBtn, Color.FromArgb(76, 175, 80));
            startGameBtn.Click += StartGameBtn_Click;
            Controls.Add(startGameBtn);

            Button backBtn = new()
            {
                Text = "🔙 Back to Menu",
                Location = new Point(160, 380),
                Size = new Size(180, 40)
            };
            ApplyButtonStyle(backBtn, Color.FromArgb(156, 39, 176));
            backBtn.Click += (s, e) => OnBackToMenu?.Invoke(this, EventArgs.Empty);
            Controls.Add(backBtn);
        }

        private void StartGameBtn_Click(object? sender, EventArgs e)
        {
            var selectedQuestions = GetSelectedQuestions();
            if (selectedQuestions.Count == 0)
            {
                MessageBox.Show("No questions available for the selected criteria!", "No Questions", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Raise the event, passing the data to Form1
            OnStartGame?.Invoke(this, selectedQuestions);
        }

        private List<Question> GetSelectedQuestions()
        {
            if (Controls.Find("optionsPanel", true).FirstOrDefault() is not Panel optionsPanel) return [];

            try
            {
                switch (_selectionMode)
                {
                    case QuestionSelectionMode.All:
                        return _quizManager.GetAllQuestions();
                    case QuestionSelectionMode.Random:
                        if (optionsPanel.Controls.Find("quantityNumeric", true).FirstOrDefault() is NumericUpDown quantityNumeric)
                        {
                            return _quizManager.GetQuestions(_selectionMode, (int)quantityNumeric.Value);
                        }
                        break;
                    case QuestionSelectionMode.ByType:
                        if (optionsPanel.Controls.Find("typeComboBox", true).FirstOrDefault() is ComboBox typeComboBox &&
                            optionsPanel.Controls.Find("typeQuantityNumeric", true).FirstOrDefault() is NumericUpDown typeQuantityNumeric)
                        {
                            Type selectedType = typeComboBox.SelectedIndex switch
                            {
                                0 => typeof(MultipleChoiceQuestion),
                                1 => typeof(OpenEndedQuestion),
                                2 => typeof(TrueFalseQuestion),
                                _ => throw new InvalidOperationException("Invalid type selected.")
                            };
                            return _quizManager.GetQuestions(QuestionSelectionMode.ByType, (int)typeQuantityNumeric.Value, selectedType);
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error getting questions: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return [];
        }

        private void SelectionModeChanged(object? sender, EventArgs e)
        {
            if (sender is not RadioButton radio || !radio.Checked) return;
            if (Controls.Find("optionsPanel", true).FirstOrDefault() is not Panel optionsPanel) return;
            optionsPanel.Controls.Clear();

            switch (radio.Name)
            {
                case "randomRadio": _selectionMode = QuestionSelectionMode.Random; SetupQuantitySelection(optionsPanel); break;
                case "byTypeRadio": _selectionMode = QuestionSelectionMode.ByType; SetupTypeSelection(optionsPanel); break;
            }
        }

        #region UI Setup Helpers
        private void SetupQuantitySelection(Panel optionsPanel)
        {
            int totalQuestions = _quizManager.GetQuestionCount();
            Label quantityLabel = new()
            {
                Text = "Number of Questions:",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(210, 25)
            };
            optionsPanel.Controls.Add(quantityLabel);
            NumericUpDown quantityNumeric = new()
            {
                Location = new Point(230, 18),
                Size = new Size(80, 25),
                Name = "quantityNumeric",
                Minimum = 1,
                Maximum = totalQuestions,
                Value = Math.Min(5, totalQuestions),
                Font = new Font("Segoe UI", 10)
            };
            optionsPanel.Controls.Add(quantityNumeric);
            Label maxLabel = new()
            {
                Text = $"(Max: {totalQuestions})",
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                Location = new Point(330, 20),
                Size = new Size(100, 25)
            };
            optionsPanel.Controls.Add(maxLabel);
        }

        private void SetupTypeSelection(Panel optionsPanel)
        {
            Label typeLabel = new()
            {
                Text = "Question Type:",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(150, 25)
            };
            optionsPanel.Controls.Add(typeLabel);
            ComboBox typeComboBox = new()
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(170, 18),
                Size = new Size(200, 25),
                Name = "typeComboBox",
                Font = new Font("Segoe UI", 10)
            };

            var allQuestions = _quizManager.GetAllQuestions();
            int mcCount = allQuestions.Count(q => q is MultipleChoiceQuestion);
            int oeCount = allQuestions.Count(q => q is OpenEndedQuestion);
            int tfCount = allQuestions.Count(q => q is TrueFalseQuestion);

            typeComboBox.Items.Add($"🔘 Multiple Choice ({mcCount})");
            typeComboBox.Items.Add($"✏️ Open Ended ({oeCount})");
            typeComboBox.Items.Add($"✅ True/False ({tfCount})");
            typeComboBox.SelectedIndex = 0;
            typeComboBox.SelectedIndexChanged += TypeSelectionChanged;
            optionsPanel.Controls.Add(typeComboBox);

            Label quantityLabel = new()
            {
                Text = "Quantity:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(380, 20),
                Size = new Size(100, 25)
            };
            optionsPanel.Controls.Add(quantityLabel);
            NumericUpDown typeQuantityNumeric = new()
            {
                Location = new Point(480, 18),
                Size = new Size(60, 25),
                Name = "typeQuantityNumeric",
                Minimum = 1,
                Maximum = mcCount,
                Value = Math.Min(3, mcCount),
                Font = new Font("Segoe UI", 10)
            };
            optionsPanel.Controls.Add(typeQuantityNumeric);
        }

        private void TypeSelectionChanged(object? sender, EventArgs e)
        {
            if (sender is not ComboBox comboBox) return;
            if (Controls.Find("optionsPanel", true).FirstOrDefault() is not Panel optionsPanel) return;
            if (optionsPanel.Controls.Find("typeQuantityNumeric", true).FirstOrDefault() is not NumericUpDown quantityNumeric) return;

            var allQuestions = _quizManager.GetAllQuestions();
            int maxCount = comboBox.SelectedIndex switch
            {
                0 => allQuestions.Count(q => q is MultipleChoiceQuestion),
                1 => allQuestions.Count(q => q is OpenEndedQuestion),
                2 => allQuestions.Count(q => q is TrueFalseQuestion),
                _ => 1
            };
            quantityNumeric.Maximum = maxCount > 0 ? maxCount : 1;
            quantityNumeric.Value = Math.Min(quantityNumeric.Value, quantityNumeric.Maximum);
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