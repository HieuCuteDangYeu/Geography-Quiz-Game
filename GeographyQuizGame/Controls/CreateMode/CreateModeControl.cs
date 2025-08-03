using System.Data;
using GeographyQuizGame.Model;
using GeographyQuizGame.Services;

namespace GeographyQuizGame.Controls.CreateMode
{
    public partial class CreateModeControl : UserControl
    {
        private readonly QuizManager _quizManager;
        private int _selectedQuestionIndex = -1;

        public CreateModeControl(QuizManager quizManager)
        {
            InitializeComponent();
            _quizManager = quizManager;

            // Load the UI and the initial list of questions
            SetupCreateModeUI();
            UpdateQuestionsList();
        }

        private void InitializeComponent()
        {
            // This can be left empty if you are adding controls dynamically
            // Or you can use the designer to pre-populate some elements
            SuspendLayout();
            Name = "CreateModeControl";
            Size = new Size(700, 600); // Set a default size
            ResumeLayout(false);
        }

        private void SetupCreateModeUI()
        {
            BackColor = Color.White;

            Label headerLabel = new()
            {
                Text = "📝 Create New Questions",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                Location = new Point(30, 20),
                Size = new Size(400, 40),
                ForeColor = Color.FromArgb(25, 118, 210),
                BackColor = Color.Transparent
            };
            Controls.Add(headerLabel);

            Panel typeSection = new()
            {
                Location = new Point(30, 70),
                Size = new Size(640, 50),
                BackColor = Color.FromArgb(248, 249, 250)
            };
            Controls.Add(typeSection);

            Label typeLabel = new()
            {
                Text = "Question Type:",
                Location = new Point(15, 15),
                Size = new Size(140, 25),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            typeSection.Controls.Add(typeLabel);

            ComboBox typeComboBox = new()
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(155, 12),
                Size = new Size(200, 25),
                Name = "typeComboBox",
                Font = new Font("Segoe UI", 10)
            };
            typeComboBox.Items.AddRange(["🔘 Multiple Choice", "✏️ Open Ended", "✅ True/False"]);
            typeComboBox.SelectedIndex = 0;
            typeComboBox.SelectedIndexChanged += TypeComboBoxSelectedIndexChanged;
            typeSection.Controls.Add(typeComboBox);

            Panel questionSection = new()
            {
                Location = new Point(30, 135),
                Size = new Size(640, 70),
                BackColor = Color.FromArgb(248, 249, 250)
            };
            Controls.Add(questionSection);

            Label questionLabel = new() { Text = "Question:", Location = new Point(15, 5), Size = new Size(100, 20), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            questionSection.Controls.Add(questionLabel);

            TextBox questionTextBox = new()
            {
                Location = new Point(15, 30),
                Size = new Size(610, 25),
                Name = "questionTextBox",
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };
            questionSection.Controls.Add(questionTextBox);

            Panel answerPanel = new()
            {
                Location = new Point(30, 210),
                Size = new Size(640, 175),
                Name = "answerPanel",
                BackColor = Color.FromArgb(248, 249, 250)
            };
            Controls.Add(answerPanel);

            Panel buttonPanel = new()
            {
                Location = new Point(30, 390),
                Size = new Size(640, 50),
                BackColor = Color.Transparent,
                Name = "buttonPanel"
            };
            Controls.Add(buttonPanel);

            Button addEditBtn = new()
            {
                Text = "➕ Add Question",
                Location = new Point(0, 10),
                Size = new Size(185, 35),
                Name = "addEditBtn"
            };
            ApplyButtonStyle(addEditBtn, Color.FromArgb(76, 175, 80));
            addEditBtn.Click += AddEditBtnClick;
            buttonPanel.Controls.Add(addEditBtn);

            Button deleteBtn = new()
            {
                Text = "🗑️ Delete Question",
                Location = new Point(195, 10),
                Size = new Size(175, 35)
            };
            ApplyButtonStyle(deleteBtn, Color.FromArgb(244, 67, 54));
            deleteBtn.Click += DeleteBtnClick;
            buttonPanel.Controls.Add(deleteBtn);

            ListBox questionsListBox = new()
            {
                Location = new Point(30, 450),
                Size = new Size(640, 140), // Adjust height as needed
                Name = "questionsListBox",
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                SelectionMode = SelectionMode.One
            };
            questionsListBox.SelectedIndexChanged += QuestionsListBoxSelectedIndexChanged;
            Controls.Add(questionsListBox);

            SetupAnswerPanel(0);
        }

        private void TypeComboBoxSelectedIndexChanged(object? sender, EventArgs e)
        {
            if (sender is ComboBox comboBox)
            {
                SetupAnswerPanel(comboBox.SelectedIndex);
            }
        }

        private void SetupAnswerPanel(int questionType)
        {
            if (Controls.Find("answerPanel", true).FirstOrDefault() is not Panel answerPanel) return;
            answerPanel.Controls.Clear();

            switch (questionType)
            {
                case 0: SetupMultipleChoiceAnswers(answerPanel); break;
                case 1: SetupOpenEndedAnswers(answerPanel); break;
                case 2: SetupTrueFalseAnswers(answerPanel); break;
            }
        }

        private void AddEditBtnClick(object? sender, EventArgs e)
        {
            if (_selectedQuestionIndex != -1)
            {
                EditBtnClick(sender, e);
            }
            else
            {
                AddBtnClick(sender, e);
            }
        }

        private void AddBtnClick(object? sender, EventArgs e)
        {
            try
            {
                Question? question = CreateQuestionFromForm();
                if (question != null)
                {
                    _quizManager.AddQuestion(question);
                    UpdateQuestionsList();
                    ClearForm();
                    MessageBox.Show("Question added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding question: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EditBtnClick(object? sender, EventArgs e)
        {
            if (_selectedQuestionIndex == -1)
            {
                MessageBox.Show("Please select a question to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Question? question = CreateQuestionFromForm();
                if (question != null)
                {
                    _quizManager.EditQuestion(_selectedQuestionIndex, question);
                    UpdateQuestionsList();
                    ClearForm();
                    MessageBox.Show("Question updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error editing question: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteBtnClick(object? sender, EventArgs e)
        {
            if (_selectedQuestionIndex == -1)
            {
                MessageBox.Show("Please select a question to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this question?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _quizManager.DeleteQuestion(_selectedQuestionIndex);
                UpdateQuestionsList();
                ClearForm();
            }
        }

        private void QuestionsListBoxSelectedIndexChanged(object? sender, EventArgs e)
        {
            if (sender is not ListBox listbox) return;

            _selectedQuestionIndex = listbox.SelectedIndex;
            UpdateAddEditButton();

            if (_selectedQuestionIndex != -1)
            {
                LoadQuestionToForm(_selectedQuestionIndex);
            }
            else
            {
                ClearForm();
            }
        }

        private void ClearForm()
        {
            if (Controls.Find("questionTextBox", true).FirstOrDefault() is TextBox questionTextBox) questionTextBox.Clear();
            if (Controls.Find("typeComboBox", true).FirstOrDefault() is ComboBox typeComboBox)
            {
                typeComboBox.SelectedIndex = 0;
                SetupAnswerPanel(typeComboBox.SelectedIndex);
            }
            if (Controls.Find("questionsListBox", true).FirstOrDefault() is ListBox listbox) listbox.ClearSelected();

            _selectedQuestionIndex = -1;
            UpdateAddEditButton();
        }

        private void UpdateQuestionsList()
        {
            if (Controls.Find("questionsListBox", true).FirstOrDefault() is not ListBox questionsListBox) return;

            questionsListBox.Items.Clear();
            List<Question> questions = _quizManager.GetAllQuestions();

            for (int i = 0; i < questions.Count; i++)
            {
                string questionType = questions[i].GetType().Name.Replace("Question", "");
                questionsListBox.Items.Add($"{i + 1}. [{questionType}] {questions[i].QuestionText}");
            }
        }

        private void UpdateAddEditButton()
        {
            if (Controls.Find("addEditBtn", true).FirstOrDefault() is not Button addEditBtn) return;
            if (Controls.Find("buttonPanel", true).FirstOrDefault() is not Panel buttonPanel) return;

            // Remove existing return button to avoid duplicates
            var existingReturnBtn = buttonPanel.Controls.Find("returnBtn", false).FirstOrDefault();
            if (existingReturnBtn != null)
            {
                buttonPanel.Controls.Remove(existingReturnBtn);
            }

            if (_selectedQuestionIndex != -1)
            {
                addEditBtn.Text = "✏️ Update Question";
                ApplyButtonStyle(addEditBtn, Color.FromArgb(255, 193, 7));

                Button returnBtn = new()
                {
                    Text = "🔙 Cancel Edit",
                    Location = new Point(380, 10),
                    Size = new Size(140, 35),
                    Name = "returnBtn"
                };
                ApplyButtonStyle(returnBtn, Color.FromArgb(33, 150, 243));
                returnBtn.Click += (s, e) => ClearForm();
                buttonPanel.Controls.Add(returnBtn);
            }
            else
            {
                addEditBtn.Text = "➕ Add Question";
                ApplyButtonStyle(addEditBtn, Color.FromArgb(76, 175, 80));
            }
        }

        #region Form Data Creation/Loading
        private Question? CreateQuestionFromForm()
        {
            if (Controls.Find("typeComboBox", true)[0] is not ComboBox typeComboBox) return null;
            if (Controls.Find("questionTextBox", true)[0] is not TextBox questionTextBox) return null;

            if (string.IsNullOrWhiteSpace(questionTextBox.Text))
            {
                MessageBox.Show("Please enter a question.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            string questionText = questionTextBox.Text.Trim();

            return typeComboBox.SelectedIndex switch
            {
                0 => CreateMultipleChoiceQuestion(questionText),
                1 => CreateOpenEndedQuestion(questionText),
                2 => CreateTrueFalseQuestion(questionText),
                _ => null
            };
        }

        private MultipleChoiceQuestion? CreateMultipleChoiceQuestion(string questionText)
        {
            if (Controls.Find("answerPanel", true)[0] is not Panel answerPanel) return null;
            List<string> options = [];
            int correctAnswerIndex = -1;

            for (int i = 1; i <= 4; i++)
            {
                if (answerPanel.Controls.Find($"option{i}TextBox", true)[0] is not TextBox optionTextBox) return null;
                if (answerPanel.Controls.Find($"correct{i}Radio", true)[0] is not RadioButton correctRadio) return null;
                if (string.IsNullOrWhiteSpace(optionTextBox.Text))
                {
                    MessageBox.Show($"Please enter text for option {i}.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
                options.Add(optionTextBox.Text.Trim());
                if (correctRadio.Checked) correctAnswerIndex = i - 1;
            }

            if (correctAnswerIndex == -1)
            {
                MessageBox.Show("Please select the correct answer.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            return new MultipleChoiceQuestion(questionText, options, correctAnswerIndex);
        }

        private OpenEndedQuestion? CreateOpenEndedQuestion(string questionText)
        {
            if (Controls.Find("answerPanel", true)[0] is not Panel answerPanel) return null;
            if (answerPanel.Controls.Find("correctAnswerTextBox", true)[0] is not TextBox correctAnswerTextBox) return null;
            if (answerPanel.Controls.Find("alternativeAnswersTextBox", true)[0] is not TextBox altAnswersTextBox) return null;

            if (string.IsNullOrWhiteSpace(correctAnswerTextBox.Text))
            {
                MessageBox.Show("Please enter the correct answer.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            string correctAnswer = correctAnswerTextBox.Text.Trim();
            List<string> altAnswers = !string.IsNullOrWhiteSpace(altAnswersTextBox.Text)
                ? [.. altAnswersTextBox.Text.Split(',').Select(a => a.Trim()).Where(a => !string.IsNullOrWhiteSpace(a))]
                : [];

            return new OpenEndedQuestion(questionText, correctAnswer, altAnswers);
        }

        private TrueFalseQuestion? CreateTrueFalseQuestion(string questionText)
        {
            if (Controls.Find("answerPanel", true)[0] is not Panel answerPanel) return null;
            if (answerPanel.Controls.Find("trueRadio", true)[0] is not RadioButton trueRadio) return null;

            return new TrueFalseQuestion(questionText, trueRadio.Checked);
        }

        private void LoadQuestionToForm(int index)
        {
            Question? question = _quizManager.GetQuestion(index);
            if (question == null) return;
            if (Controls.Find("typeComboBox", true)[0] is not ComboBox typeComboBox) return;
            if (Controls.Find("questionTextBox", true)[0] is not TextBox questionTextBox) return;

            questionTextBox.Text = question.QuestionText;

            if (question is MultipleChoiceQuestion mcq)
            {
                typeComboBox.SelectedIndex = 0;
                SetupAnswerPanel(0);
                LoadMultipleChoiceToForm(mcq);
            }
            else if (question is OpenEndedQuestion oeq)
            {
                typeComboBox.SelectedIndex = 1;
                SetupAnswerPanel(1);
                LoadOpenEndedToForm(oeq);
            }
            else if (question is TrueFalseQuestion tfq)
            {
                typeComboBox.SelectedIndex = 2;
                SetupAnswerPanel(2);
                LoadTrueFalseToForm(tfq);
            }
        }

        private void LoadMultipleChoiceToForm(MultipleChoiceQuestion question)
        {
            if (Controls.Find("answerPanel", true).FirstOrDefault() is not Panel answerPanel) return;

            for (int i = 0; i < 4; i++)
            {
                if (answerPanel.Controls.Find($"option{i + 1}TextBox", true).FirstOrDefault() is TextBox optionTextBox &&
                    answerPanel.Controls.Find($"correct{i + 1}Radio", true).FirstOrDefault() is RadioButton correctRadio)
                {
                    optionTextBox.Text = i < question.Options.Count ? question.Options[i] : "";
                    correctRadio.Checked = (i == question.CorrectAnswerIndex);
                }
            }
        }

        private void LoadOpenEndedToForm(OpenEndedQuestion question)
        {
            if (Controls.Find("answerPanel", true).FirstOrDefault() is not Panel answerPanel) return;
            if (answerPanel.Controls.Find("correctAnswerTextBox", true).FirstOrDefault() is TextBox correctAnswerTextBox)
                correctAnswerTextBox.Text = question.CorrectAnswer;
            if (answerPanel.Controls.Find("alternativeAnswersTextBox", true).FirstOrDefault() is TextBox altAnswersTextBox)
                altAnswersTextBox.Text = string.Join(", ", question.AlternativeAnswers);
        }

        private void LoadTrueFalseToForm(TrueFalseQuestion question)
        {
            if (Controls.Find("answerPanel", true).FirstOrDefault() is not Panel answerPanel) return;
            if (answerPanel.Controls.Find("trueRadio", true).FirstOrDefault() is RadioButton trueRadio)
                trueRadio.Checked = question.CorrectAnswer;
            if (answerPanel.Controls.Find("falseRadio", true).FirstOrDefault() is RadioButton falseRadio)
                falseRadio.Checked = !question.CorrectAnswer;
        }
        #endregion

        #region UI Helpers (Copied from original Form1)
        private static void ApplyButtonStyle(Button button, Color backgroundColor)
        {
            button.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            button.FlatStyle = FlatStyle.Flat;
            button.Cursor = Cursors.Hand;
            button.BackColor = backgroundColor;
            button.ForeColor = Color.White;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(Math.Max(0, backgroundColor.R - 20),
                                                                       Math.Max(0, backgroundColor.G - 20),
                                                                       Math.Max(0, backgroundColor.B - 20));
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(Math.Max(0, backgroundColor.R - 40),
                                                                       Math.Max(0, backgroundColor.G - 40),
                                                                       Math.Max(0, backgroundColor.B - 40));
        }

        private static void SetupMultipleChoiceAnswers(Panel answerPanel)
        {
            Label headerLabel = new() { Text = "Answer Options:", Location = new Point(15, 10), Size = new Size(150, 25), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            answerPanel.Controls.Add(headerLabel);

            for (int i = 0; i < 4; i++)
            {
                Panel optionPanel = new() { Location = new Point(15, 40 + i * 32), Size = new Size(610, 25), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White };
                answerPanel.Controls.Add(optionPanel);

                Label optionLabel = new() { Text = $"{(char)('A' + i)}:", Location = new Point(5, 3), Size = new Size(20, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(25, 118, 210) };
                optionPanel.Controls.Add(optionLabel);

                TextBox optionTextBox = new() { Location = new Point(25, 1), Size = new Size(450, 23), Name = $"option{i + 1}TextBox", Font = new Font("Segoe UI", 9), BorderStyle = BorderStyle.None };
                optionPanel.Controls.Add(optionTextBox);

                RadioButton correctRadio = new() { Text = "✓ Correct", Location = new Point(510, 1), Size = new Size(120, 23), Name = $"correct{i + 1}Radio", Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(76, 175, 80) };
                optionPanel.Controls.Add(correctRadio);
            }
        }

        private static void SetupOpenEndedAnswers(Panel answerPanel)
        {
            Label headerLabel = new() { Text = "Answer Details:", Location = new Point(15, 10), Size = new Size(150, 25), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            answerPanel.Controls.Add(headerLabel);

            Panel answerGroup = new() { Location = new Point(15, 45), Size = new Size(610, 35), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White };
            answerPanel.Controls.Add(answerGroup);

            Label answerLabel = new() { Text = "Correct Answer:", Location = new Point(10, 8), Size = new Size(125, 25), Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(25, 118, 210) };
            answerGroup.Controls.Add(answerLabel);

            TextBox answerTextBox = new() { Location = new Point(135, 5), Size = new Size(470, 25), Name = "correctAnswerTextBox", Font = new Font("Segoe UI", 9), BorderStyle = BorderStyle.None };
            answerGroup.Controls.Add(answerTextBox);

            Panel altGroup = new() { Location = new Point(15, 90), Size = new Size(610, 60), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White };
            answerPanel.Controls.Add(altGroup);

            Label altLabel = new() { Text = "Alternative Answers (comma-separated):", Location = new Point(10, 8), Size = new Size(300, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(25, 118, 210) };
            altGroup.Controls.Add(altLabel);

            TextBox altTextBox = new() { Location = new Point(10, 30), Size = new Size(590, 25), Name = "alternativeAnswersTextBox", Font = new Font("Segoe UI", 9), BorderStyle = BorderStyle.None, PlaceholderText = "e.g. UK, Great Britain" };
            altGroup.Controls.Add(altTextBox);
        }

        private static void SetupTrueFalseAnswers(Panel answerPanel)
        {
            Label headerLabel = new() { Text = "Select Correct Answer:", Location = new Point(15, 10), Size = new Size(200, 20), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            answerPanel.Controls.Add(headerLabel);

            Panel answerGroup = new() { Location = new Point(15, 40), Size = new Size(610, 40), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White };
            answerPanel.Controls.Add(answerGroup);

            RadioButton trueRadio = new() { Text = "✅ True", Location = new Point(30, 5), Size = new Size(100, 30), Name = "trueRadio", Checked = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(76, 175, 80) };
            answerGroup.Controls.Add(trueRadio);

            RadioButton falseRadio = new() { Text = "❌ False", Location = new Point(180, 5), Size = new Size(100, 30), Name = "falseRadio", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(244, 67, 54) };
            answerGroup.Controls.Add(falseRadio);
        }
        #endregion
    }
}