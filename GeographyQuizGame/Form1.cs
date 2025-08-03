using GeographyQuizGame.Controls.CreateMode;
using GeographyQuizGame.Controls.PlayMode;
using GeographyQuizGame.Model;
using GeographyQuizGame.Services;

namespace GeographyQuizGame
{
    public partial class Form1 : Form
    {
        // Core services and state
        private readonly QuizManager _quizManager;
        private readonly GameTimer _gameTimer;
        private List<Question> _selectedQuestions = [];
        private readonly List<string> _userAnswers = [];
        private int _currentQuestionIndex;
        private int _score;

        // User Controls for each mode/screen
        private readonly CreateModeControl _createModeControl;
        private readonly QuestionSelectionControl _selectionControl;
        private readonly GameplayControl _gameplayControl;
        private readonly ResultsControl _resultsControl;

        private Panel? _contentPanel;

        public Form1()
        {
            InitializeComponent(); // Basic form setup from original file
            SetupMainUI();       // Setup title, buttons, and content panel

            // Initialize services
            _quizManager = new QuizManager();
            _gameTimer = new GameTimer();

            // Instantiate controls once, passing dependencies
            _createModeControl = new CreateModeControl(_quizManager);
            _selectionControl = new QuestionSelectionControl(_quizManager);
            _gameplayControl = new GameplayControl();
            _resultsControl = new ResultsControl();

            // Subscribe to events from the controls
            _selectionControl.OnStartGame += OnGameStart;
            _selectionControl.OnBackToMenu += (s, e) => ShowControl(_createModeControl);
            _gameplayControl.OnAnswerSubmitted += OnAnswerProcessed;
            _resultsControl.OnPlayAgain += (s, e) => ShowControl(_selectionControl);
            _resultsControl.OnExit += (s, e) => Application.Exit();

            // Show the initial control
            ShowControl(_createModeControl);
        }

        #region Main UI Setup
        private void InitializeComponent()
        {
            SuspendLayout();
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 850);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "COMP1551 - Geography Quiz Game";
            ResumeLayout(false);
        }

        private void SetupMainUI()
        {
            Panel mainPanel = new()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(240, 248, 255)
            };
            Controls.Add(mainPanel);

            Label titleLabel = new()
            {
                Text = "🌍 Geography Quiz Game",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                Location = new Point(0, 30),
                Size = new Size(800, 55),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(25, 118, 210)
            };
            mainPanel.Controls.Add(titleLabel);

            Label subtitleLabel = new()
            {
                Text = "Test your knowledge of world geography",
                Font = new Font("Segoe UI", 12, FontStyle.Italic),
                Location = new Point(0, 80),
                Size = new Size(800, 30),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.Gray
            };
            mainPanel.Controls.Add(subtitleLabel);

            Panel modePanel = new()
            {
                Location = new Point(100, 120),
                Size = new Size(600, 80)
            };
            mainPanel.Controls.Add(modePanel);

            Button createModeBtn = new()
            {
                Text = "🎯 Create Game Mode",
                Location = new Point(110, 20),
                Size = new Size(210, 40)
            };
            createModeBtn.Click += (s, e) => ShowControl(_createModeControl);
            ApplyButtonStyle(createModeBtn, Color.FromArgb(76, 175, 80));
            modePanel.Controls.Add(createModeBtn);

            Button playModeBtn = new()
            {
                Text = "🎮 Play Mode",
                Location = new Point(340, 20),
                Size = new Size(150, 40)
            };
            playModeBtn.Click += PlayModeBtn_Click;
            ApplyButtonStyle(playModeBtn, Color.FromArgb(33, 150, 243));
            modePanel.Controls.Add(playModeBtn);

            _contentPanel = new()
            {
                Location = new Point(50, 220),
                Size = new Size(700, 600),
                Name = "contentPanel"
            };
            mainPanel.Controls.Add(_contentPanel);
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

        #region Control and Game Flow Management
        private void ShowControl(Control control)
        {
            if (_contentPanel == null) return;
            _contentPanel.Controls.Clear();
            control.Dock = DockStyle.Fill;
            _contentPanel.Controls.Add(control);
        }

        private void PlayModeBtn_Click(object? sender, EventArgs e)
        {
            if (_quizManager.GetQuestionCount() == 0)
            {
                MessageBox.Show("Please create some questions first!", "No Questions", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ShowControl(_createModeControl);
                return;
            }
            ShowControl(_selectionControl);
        }

        private void OnGameStart(object sender, List<Question> questions)
        {
            _selectedQuestions = questions;
            _score = 0;
            _currentQuestionIndex = 0;
            _userAnswers.Clear();
            _gameTimer.StartTimer();

            ShowControl(_gameplayControl);
            _gameplayControl.DisplayQuestion(_selectedQuestions[0], 1, _selectedQuestions.Count);
        }

        private void OnAnswerProcessed(object sender, string userAnswer)
        {
            _userAnswers.Add(userAnswer);
            if (_selectedQuestions[_currentQuestionIndex].IsCorrect(userAnswer))
            {
                _score++;
            }
            _currentQuestionIndex++;

            if (_currentQuestionIndex < _selectedQuestions.Count)
            {
                _gameplayControl.DisplayQuestion(_selectedQuestions[_currentQuestionIndex], _currentQuestionIndex + 1, _selectedQuestions.Count);
            }
            else
            {
                _gameTimer.StopTimer();
                ShowControl(_resultsControl);
                _resultsControl.Show(_score, _selectedQuestions.Count, _gameTimer.GetElapsedTimeInMinutes(), _selectedQuestions, _userAnswers);
            }
        }
        #endregion
    }
}