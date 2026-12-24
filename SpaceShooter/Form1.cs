using System;
using System.Drawing;
using System.Windows.Forms;
using SpaceShooter.Classes;

namespace SpaceShooter
{
    public partial class Form1 : Form
    {
        private readonly GameManager gameManager;

        private bool leftKeyPressed = false;
        private bool rightKeyPressed = false;

        public Form1()
        {
            InitializeComponent();

            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
            {
                return;
            }

            // Enable double buffering to eliminate screen flicker during gameplay
            this.DoubleBuffered = true;
            this.SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer,
                true);
            this.UpdateStyles();

            gameManager = new GameManager(this.ClientSize.Width, this.ClientSize.Height);
            ShowScreen(GameState.MainMenu);
        }

        /// <summary>
        /// Switches between Main Menu, Difficulty Selection, Score History, Gameplay, Victory, and Game Over.
        /// </summary>
        private void ShowScreen(GameState targetState)
        {
            gameManager.CurrentState = targetState;

            panelMainMenu.Visible = (targetState == GameState.MainMenu);
            panelDifficulty.Visible = (targetState == GameState.DifficultySelect);
            panelScoreHistory.Visible = (targetState == GameState.ScoreHistory);
            panelEndScreen.Visible = (targetState == GameState.Victory || targetState == GameState.GameOver);
            btnPause.Visible = (targetState == GameState.Playing || targetState == GameState.Paused);

            if (targetState == GameState.ScoreHistory)
            {
                gameManager.LoadScores();
                lblLastScore.Text = "Last Score: " + gameManager.LastScore;
                lblHighestScore.Text = "Highest Score: " + gameManager.HighestScore;
            }
            else if (targetState == GameState.Victory)
            {
                StopTimers();
                lblEndTitle.Text = "VICTORY!";
                lblEndTitle.ForeColor = Color.LimeGreen;
                lblEndSubtitle.Text = "All " + gameManager.TotalEnemiesForLevel + " enemies destroyed!";
                lblFinalScore.Text = "Final Score: " + gameManager.Score;
                lblEndHighestScore.Text = "Highest Score: " + gameManager.HighestScore;
            }
            else if (targetState == GameState.GameOver)
            {
                StopTimers();
                lblEndTitle.Text = "GAME OVER";
                lblEndTitle.ForeColor = Color.OrangeRed;
                lblEndSubtitle.Text = "All 3 lives were lost!";
                lblFinalScore.Text = "Final Score: " + gameManager.Score;
                lblEndHighestScore.Text = "Highest Score: " + gameManager.HighestScore;
            }
            else if (targetState == GameState.MainMenu)
            {
                StopTimers();
                gameManager.StopBackgroundMusic();
            }

            this.Invalidate();
        }

        private void StartDifficultyGame(DifficultyLevel difficulty)
        {
            leftKeyPressed = false;
            rightKeyPressed = false;

            int spawnIntervalMs = gameManager.StartNewGame(difficulty);
            spawnTimer.Interval = spawnIntervalMs;

            btnPause.Text = "Pause";
            ShowScreen(GameState.Playing);

            this.ActiveControl = null;
            this.Focus();

            gameTimer.Start();
            spawnTimer.Start();
        }

        private void StopTimers()
        {
            gameTimer.Stop();
            spawnTimer.Stop();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            if (gameManager == null)
            {
                return;
            }

            if (gameManager.CurrentState == GameState.Playing || gameManager.CurrentState == GameState.Paused)
            {
                gameManager.DrawGameplay(e.Graphics);
            }
            else
            {
                gameManager.DrawBackground(e.Graphics);
            }
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (gameManager.CurrentState != GameState.Playing)
            {
                return;
            }

            gameManager.UpdateGame();

            if (gameManager.CurrentState == GameState.Victory)
            {
                ShowScreen(GameState.Victory);
                return;
            }

            if (gameManager.CurrentState == GameState.GameOver)
            {
                ShowScreen(GameState.GameOver);
                return;
            }

            this.Invalidate();
        }

        private void SpawnTimer_Tick(object sender, EventArgs e)
        {
            if (gameManager.CurrentState == GameState.Playing)
            {
                gameManager.SpawnEnemy();
            }
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            // Keep arrow keys and Spacebar dedicated to ship movement and shooting during gameplay
            if (gameManager != null && gameManager.CurrentState == GameState.Playing)
            {
                if (keyData == Keys.Left || keyData == Keys.Right || keyData == Keys.Space)
                {
                    return false;
                }
            }

            return base.ProcessDialogKey(keyData);
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (gameManager.CurrentState != GameState.Playing)
            {
                return;
            }

            if (e.KeyCode == Keys.Left)
            {
                leftKeyPressed = true;
                gameManager.SetPlayerMovement(leftKeyPressed, rightKeyPressed);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Right)
            {
                rightKeyPressed = true;
                gameManager.SetPlayerMovement(leftKeyPressed, rightKeyPressed);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Space)
            {
                gameManager.SetShooting(true);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                leftKeyPressed = false;
                gameManager.SetPlayerMovement(leftKeyPressed, rightKeyPressed);
            }
            else if (e.KeyCode == Keys.Right)
            {
                rightKeyPressed = false;
                gameManager.SetPlayerMovement(leftKeyPressed, rightKeyPressed);
            }
            else if (e.KeyCode == Keys.Space)
            {
                gameManager.SetShooting(false);
            }
        }

        private void Form1_Deactivate(object sender, EventArgs e)
        {
            leftKeyPressed = false;
            rightKeyPressed = false;
            gameManager.ClearInputState();
        }

        private void BtnStartNewGame_Click(object sender, EventArgs e)
        {
            ShowScreen(GameState.DifficultySelect);
        }

        private void BtnScoreHistory_Click(object sender, EventArgs e)
        {
            ShowScreen(GameState.ScoreHistory);
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnEasy_Click(object sender, EventArgs e)
        {
            StartDifficultyGame(DifficultyLevel.Easy);
        }

        private void BtnMedium_Click(object sender, EventArgs e)
        {
            StartDifficultyGame(DifficultyLevel.Medium);
        }

        private void BtnHard_Click(object sender, EventArgs e)
        {
            StartDifficultyGame(DifficultyLevel.Hard);
        }

        private void BtnBackToMainMenu_Click(object sender, EventArgs e)
        {
            ShowScreen(GameState.MainMenu);
        }

        private void BtnPause_Click(object sender, EventArgs e)
        {
            if (gameManager.CurrentState == GameState.Playing)
            {
                StopTimers();
                leftKeyPressed = false;
                rightKeyPressed = false;
                gameManager.ClearInputState();
                gameManager.CurrentState = GameState.Paused;
                btnPause.Text = "Resume";
                this.Invalidate();
            }
            else if (gameManager.CurrentState == GameState.Paused)
            {
                gameManager.CurrentState = GameState.Playing;
                btnPause.Text = "Pause";
                gameTimer.Start();
                spawnTimer.Start();
                this.Invalidate();
            }

            // Return keyboard focus to the form so Spacebar shoots instead of clicking Pause again
            this.ActiveControl = null;
            this.Focus();
        }
    }
}
