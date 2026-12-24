using System.Drawing;
using System.Windows.Forms;

namespace SpaceShooter
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Timer gameTimer;
        private System.Windows.Forms.Timer spawnTimer;

        private Panel panelMainMenu;
        private Label lblTitle;
        private Label lblSubtitle;
        private Button btnStartNewGame;
        private Button btnScoreHistory;
        private Button btnExit;

        private Panel panelDifficulty;
        private Label lblDifficultyTitle;
        private Button btnEasy;
        private Button btnMedium;
        private Button btnHard;
        private Button btnDifficultyBack;

        private Panel panelScoreHistory;
        private Label lblHistoryTitle;
        private Label lblLastScore;
        private Label lblHighestScore;
        private Button btnHistoryBack;

        private Panel panelEndScreen;
        private Label lblEndTitle;
        private Label lblEndSubtitle;
        private Label lblFinalScore;
        private Label lblEndHighestScore;
        private Button btnBackToMainMenu;

        private Button btnPause;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            if (disposing && gameManager != null)
            {
                gameManager.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.spawnTimer = new System.Windows.Forms.Timer(this.components);

            this.panelMainMenu = new Panel();
            this.lblTitle = new Label();
            this.lblSubtitle = new Label();
            this.btnStartNewGame = new Button();
            this.btnScoreHistory = new Button();
            this.btnExit = new Button();

            this.panelDifficulty = new Panel();
            this.lblDifficultyTitle = new Label();
            this.btnEasy = new Button();
            this.btnMedium = new Button();
            this.btnHard = new Button();
            this.btnDifficultyBack = new Button();

            this.panelScoreHistory = new Panel();
            this.lblHistoryTitle = new Label();
            this.lblLastScore = new Label();
            this.lblHighestScore = new Label();
            this.btnHistoryBack = new Button();

            this.panelEndScreen = new Panel();
            this.lblEndTitle = new Label();
            this.lblEndSubtitle = new Label();
            this.lblFinalScore = new Label();
            this.lblEndHighestScore = new Label();
            this.btnBackToMainMenu = new Button();

            this.btnPause = new Button();

            this.panelMainMenu.SuspendLayout();
            this.panelDifficulty.SuspendLayout();
            this.panelScoreHistory.SuspendLayout();
            this.panelEndScreen.SuspendLayout();
            this.SuspendLayout();

            // Timers
            this.gameTimer.Interval = 20;
            this.gameTimer.Tick += new System.EventHandler(this.GameTimer_Tick);

            this.spawnTimer.Interval = 1600;
            this.spawnTimer.Tick += new System.EventHandler(this.SpawnTimer_Tick);

            // Form1
            this.ClientSize = new Size(900, 650);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Space Shooter";
            this.BackColor = Color.Black;
            this.KeyPreview = true;
            this.Paint += new PaintEventHandler(this.Form1_Paint);
            this.KeyDown += new KeyEventHandler(this.Form1_KeyDown);
            this.KeyUp += new KeyEventHandler(this.Form1_KeyUp);
            this.Deactivate += new System.EventHandler(this.Form1_Deactivate);

            // Main Menu Panel
            this.panelMainMenu.Size = new Size(440, 410);
            this.panelMainMenu.Location = new Point(230, 120);
            this.panelMainMenu.BackColor = Color.FromArgb(18, 24, 52);
            this.panelMainMenu.BorderStyle = BorderStyle.FixedSingle;

            this.lblTitle.Text = "SPACE SHOOTER";
            this.lblTitle.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.Gold;
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.lblTitle.Size = new Size(400, 56);
            this.lblTitle.Location = new Point(20, 30);

            this.lblSubtitle.Text = "Use Left / Right Arrows to Move  |  Space to Shoot";
            this.lblSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.lblSubtitle.ForeColor = Color.LightSkyBlue;
            this.lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            this.lblSubtitle.Size = new Size(400, 26);
            this.lblSubtitle.Location = new Point(20, 92);

            ConfigureMenuButton(this.btnStartNewGame, "Start New Game", new Point(95, 145), Color.FromArgb(30, 115, 220));
            this.btnStartNewGame.Click += new System.EventHandler(this.BtnStartNewGame_Click);

            ConfigureMenuButton(this.btnScoreHistory, "Score History", new Point(95, 215), Color.FromArgb(45, 70, 130));
            this.btnScoreHistory.Click += new System.EventHandler(this.BtnScoreHistory_Click);

            ConfigureMenuButton(this.btnExit, "Exit", new Point(95, 285), Color.FromArgb(150, 45, 55));
            this.btnExit.Click += new System.EventHandler(this.BtnExit_Click);

            this.panelMainMenu.Controls.Add(this.lblTitle);
            this.panelMainMenu.Controls.Add(this.lblSubtitle);
            this.panelMainMenu.Controls.Add(this.btnStartNewGame);
            this.panelMainMenu.Controls.Add(this.btnScoreHistory);
            this.panelMainMenu.Controls.Add(this.btnExit);

            // Difficulty Selection Panel
            this.panelDifficulty.Size = new Size(440, 420);
            this.panelDifficulty.Location = new Point(230, 115);
            this.panelDifficulty.BackColor = Color.FromArgb(18, 24, 52);
            this.panelDifficulty.BorderStyle = BorderStyle.FixedSingle;
            this.panelDifficulty.Visible = false;

            this.lblDifficultyTitle.Text = "SELECT DIFFICULTY";
            this.lblDifficultyTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.lblDifficultyTitle.ForeColor = Color.Gold;
            this.lblDifficultyTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.lblDifficultyTitle.Size = new Size(400, 46);
            this.lblDifficultyTitle.Location = new Point(20, 28);

            ConfigureMenuButton(this.btnEasy, "Easy  (10 Enemies - Slow)", new Point(95, 100), Color.FromArgb(34, 139, 87));
            this.btnEasy.Click += new System.EventHandler(this.BtnEasy_Click);

            ConfigureMenuButton(this.btnMedium, "Medium  (20 Enemies - Normal)", new Point(95, 170), Color.FromArgb(200, 125, 20));
            this.btnMedium.Click += new System.EventHandler(this.BtnMedium_Click);

            ConfigureMenuButton(this.btnHard, "Hard  (30 Enemies - Fast)", new Point(95, 240), Color.FromArgb(185, 45, 55));
            this.btnHard.Click += new System.EventHandler(this.BtnHard_Click);

            ConfigureMenuButton(this.btnDifficultyBack, "Back", new Point(95, 320), Color.FromArgb(55, 65, 95));
            this.btnDifficultyBack.Click += new System.EventHandler(this.BtnBackToMainMenu_Click);

            this.panelDifficulty.Controls.Add(this.lblDifficultyTitle);
            this.panelDifficulty.Controls.Add(this.btnEasy);
            this.panelDifficulty.Controls.Add(this.btnMedium);
            this.panelDifficulty.Controls.Add(this.btnHard);
            this.panelDifficulty.Controls.Add(this.btnDifficultyBack);

            // Score History Panel
            this.panelScoreHistory.Size = new Size(440, 340);
            this.panelScoreHistory.Location = new Point(230, 155);
            this.panelScoreHistory.BackColor = Color.FromArgb(18, 24, 52);
            this.panelScoreHistory.BorderStyle = BorderStyle.FixedSingle;
            this.panelScoreHistory.Visible = false;

            this.lblHistoryTitle.Text = "SCORE HISTORY";
            this.lblHistoryTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.lblHistoryTitle.ForeColor = Color.Gold;
            this.lblHistoryTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.lblHistoryTitle.Size = new Size(400, 46);
            this.lblHistoryTitle.Location = new Point(20, 30);

            this.lblLastScore.Text = "Last Score: 0";
            this.lblLastScore.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblLastScore.ForeColor = Color.White;
            this.lblLastScore.TextAlign = ContentAlignment.MiddleCenter;
            this.lblLastScore.Size = new Size(400, 36);
            this.lblLastScore.Location = new Point(20, 105);

            this.lblHighestScore.Text = "Highest Score: 0";
            this.lblHighestScore.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblHighestScore.ForeColor = Color.LightGreen;
            this.lblHighestScore.TextAlign = ContentAlignment.MiddleCenter;
            this.lblHighestScore.Size = new Size(400, 36);
            this.lblHighestScore.Location = new Point(20, 158);

            ConfigureMenuButton(this.btnHistoryBack, "Back to Main Menu", new Point(95, 240), Color.FromArgb(45, 90, 180));
            this.btnHistoryBack.Click += new System.EventHandler(this.BtnBackToMainMenu_Click);

            this.panelScoreHistory.Controls.Add(this.lblHistoryTitle);
            this.panelScoreHistory.Controls.Add(this.lblLastScore);
            this.panelScoreHistory.Controls.Add(this.lblHighestScore);
            this.panelScoreHistory.Controls.Add(this.btnHistoryBack);

            // Victory / Game Over Panel
            this.panelEndScreen.Size = new Size(460, 360);
            this.panelEndScreen.Location = new Point(220, 145);
            this.panelEndScreen.BackColor = Color.FromArgb(18, 24, 52);
            this.panelEndScreen.BorderStyle = BorderStyle.FixedSingle;
            this.panelEndScreen.Visible = false;

            this.lblEndTitle.Text = "GAME OVER";
            this.lblEndTitle.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            this.lblEndTitle.ForeColor = Color.OrangeRed;
            this.lblEndTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.lblEndTitle.Size = new Size(420, 52);
            this.lblEndTitle.Location = new Point(20, 28);

            this.lblEndSubtitle.Text = "Your ship was destroyed!";
            this.lblEndSubtitle.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            this.lblEndSubtitle.ForeColor = Color.LightSkyBlue;
            this.lblEndSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            this.lblEndSubtitle.Size = new Size(420, 30);
            this.lblEndSubtitle.Location = new Point(20, 86);

            this.lblFinalScore.Text = "Final Score: 0";
            this.lblFinalScore.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblFinalScore.ForeColor = Color.Gold;
            this.lblFinalScore.TextAlign = ContentAlignment.MiddleCenter;
            this.lblFinalScore.Size = new Size(420, 36);
            this.lblFinalScore.Location = new Point(20, 140);

            this.lblEndHighestScore.Text = "Highest Score: 0";
            this.lblEndHighestScore.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblEndHighestScore.ForeColor = Color.LightGreen;
            this.lblEndHighestScore.TextAlign = ContentAlignment.MiddleCenter;
            this.lblEndHighestScore.Size = new Size(420, 32);
            this.lblEndHighestScore.Location = new Point(20, 186);

            ConfigureMenuButton(this.btnBackToMainMenu, "Back to Main Menu", new Point(105, 260), Color.FromArgb(45, 90, 180));
            this.btnBackToMainMenu.Click += new System.EventHandler(this.BtnBackToMainMenu_Click);

            this.panelEndScreen.Controls.Add(this.lblEndTitle);
            this.panelEndScreen.Controls.Add(this.lblEndSubtitle);
            this.panelEndScreen.Controls.Add(this.lblFinalScore);
            this.panelEndScreen.Controls.Add(this.lblEndHighestScore);
            this.panelEndScreen.Controls.Add(this.btnBackToMainMenu);

            // Pause / Resume Button during gameplay
            this.btnPause.Text = "Pause";
            this.btnPause.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnPause.ForeColor = Color.White;
            this.btnPause.BackColor = Color.FromArgb(45, 85, 165);
            this.btnPause.FlatStyle = FlatStyle.Flat;
            this.btnPause.FlatAppearance.BorderColor = Color.LightSkyBlue;
            this.btnPause.Size = new Size(110, 34);
            this.btnPause.Location = new Point(772, 11);
            this.btnPause.TabStop = false;
            this.btnPause.Visible = false;
            this.btnPause.Click += new System.EventHandler(this.BtnPause_Click);

            this.Controls.Add(this.panelMainMenu);
            this.Controls.Add(this.panelDifficulty);
            this.Controls.Add(this.panelScoreHistory);
            this.Controls.Add(this.panelEndScreen);
            this.Controls.Add(this.btnPause);

            this.panelMainMenu.ResumeLayout(false);
            this.panelDifficulty.ResumeLayout(false);
            this.panelScoreHistory.ResumeLayout(false);
            this.panelEndScreen.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void ConfigureMenuButton(Button button, string text, Point location, Color backColor)
        {
            button.Text = text;
            button.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button.ForeColor = Color.White;
            button.BackColor = backColor;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = Color.LightSteelBlue;
            button.FlatAppearance.BorderSize = 1;
            button.Size = new Size(250, 48);
            button.Location = location;
            button.Cursor = Cursors.Hand;
        }
    }
}
