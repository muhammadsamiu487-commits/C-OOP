using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Media;
using System.Windows.Forms;
using SpaceShooter.Interfaces;

namespace SpaceShooter.Classes
{
    public enum DifficultyLevel
    {
        Easy,
        Medium,
        Hard
    }

    public enum GameState
    {
        MainMenu,
        DifficultySelect,
        ScoreHistory,
        Playing,
        Paused,
        Victory,
        GameOver
    }

    /// <summary>
    /// Simple visual explosion burst shown when an enemy is destroyed.
    /// </summary>
    public class ExplosionEffect
    {
        public int CenterX { get; }
        public int CenterY { get; }
        public int FramesRemaining { get; private set; }
        public int TotalFrames { get; }

        public bool IsFinished
        {
            get { return FramesRemaining <= 0; }
        }

        public ExplosionEffect(int centerX, int centerY, int totalFrames = 12)
        {
            CenterX = centerX;
            CenterY = centerY;
            TotalFrames = totalFrames;
            FramesRemaining = totalFrames;
        }

        public void Update()
        {
            if (FramesRemaining > 0)
            {
                FramesRemaining--;
            }
        }

        public void Draw(Graphics graphics)
        {
            if (IsFinished)
            {
                return;
            }

            int progress = TotalFrames - FramesRemaining;
            int outerRadius = 10 + progress * 3;
            int innerRadius = 5 + progress * 2;
            int alpha = Math.Max(40, 255 * FramesRemaining / TotalFrames);

            using (Brush outerBrush = new SolidBrush(Color.FromArgb(alpha, 255, 110, 20)))
            using (Brush innerBrush = new SolidBrush(Color.FromArgb(alpha, 255, 230, 80)))
            {
                graphics.FillEllipse(outerBrush, CenterX - outerRadius, CenterY - outerRadius, outerRadius * 2, outerRadius * 2);
                graphics.FillEllipse(innerBrush, CenterX - innerRadius, CenterY - innerRadius, innerRadius * 2, innerRadius * 2);
            }
        }
    }

    /// <summary>
    /// Coordinates gameplay state, object updates, collisions, scoring, file storage, and sounds.
    /// </summary>
    public class GameManager : IDisposable
    {
        public const int HudHeight = 56;
        private const int PointsPerEnemy = 10;
        private const int PlayerFireCooldownTicks = 12; // ~240 ms at 20 ms timer interval

        private readonly Random random = new Random();
        private readonly List<Enemy> enemies = new List<Enemy>();
        private readonly List<Bullet> bullets = new List<Bullet>();
        private readonly List<ExplosionEffect> explosions = new List<ExplosionEffect>();

        private int clientWidth;
        private int clientHeight;

        private GameState currentState = GameState.MainMenu;
        private DifficultyLevel selectedDifficulty = DifficultyLevel.Easy;
        private int totalEnemiesForLevel = 10;
        private int enemiesSpawned = 0;
        private int enemiesDestroyed = 0;
        private int score = 0;
        private int lastScore = 0;
        private int highestScore = 0;

        private Player playerShip;
        private bool isShootingHeld = false;
        private int playerFireCooldown = 0;

        // Loaded game images (disposed when GameManager is disposed)
        private Image backgroundImage;
        private Image playerImage;
        private Image enemyImage;
        private Image playerBulletImage;
        private Image enemyFireballImage;

        // Optional sound players for WAV sound effects
        private SoundPlayer shootSound;
        private SoundPlayer explosionSound;
        private SoundPlayer damageSound;
        private SoundPlayer bgmSound;

        private readonly string scoresFilePath;

        public GameState CurrentState
        {
            get { return currentState; }
            set { currentState = value; }
        }

        public DifficultyLevel SelectedDifficulty
        {
            get { return selectedDifficulty; }
        }

        public int Score
        {
            get { return score; }
        }

        public int LastScore
        {
            get { return lastScore; }
        }

        public int HighestScore
        {
            get { return highestScore; }
        }

        public int TotalEnemiesForLevel
        {
            get { return totalEnemiesForLevel; }
        }

        public int EnemiesDestroyed
        {
            get { return enemiesDestroyed; }
        }

        public int EnemiesRemaining
        {
            get { return Math.Max(0, totalEnemiesForLevel - enemiesDestroyed); }
        }

        public int PlayerLives
        {
            get { return playerShip != null ? playerShip.Lives : 0; }
        }

        public Image BackgroundImage
        {
            get { return backgroundImage; }
        }

        public GameManager(int clientWidth, int clientHeight)
        {
            this.clientWidth = clientWidth;
            this.clientHeight = clientHeight;
            this.scoresFilePath = Path.Combine(Application.StartupPath, "Scores.txt");

            LoadImages();
            LoadSounds();
            LoadScores();
        }

        public void UpdateScreenSize(int width, int height)
        {
            clientWidth = width;
            clientHeight = height;

            if (playerShip != null)
            {
                playerShip.UpdateScreenWidth(width);
            }

            foreach (Enemy enemy in enemies)
            {
                enemy.UpdateScreenBounds(width, height);
            }

            foreach (Bullet bullet in bullets)
            {
                bullet.UpdateScreenHeight(height);
            }
        }

        /// <summary>
        /// Loads the five required PNG images without modifying the original files.
        /// </summary>
        private void LoadImages()
        {
            backgroundImage = LoadImageFile("Space_Shooter_Backgroud.png", cropPadding: false);
            playerImage = LoadImageFile("player_spaceship_image.png", cropPadding: true);
            enemyImage = LoadImageFile("enemy_spaceship_image.png", cropPadding: true);
            playerBulletImage = LoadImageFile("player_space_ship_bullet.png", cropPadding: true);
            enemyFireballImage = LoadImageFile("fireball_of_enemy_plane.png", cropPadding: true);
        }

        private Image LoadImageFile(string fileName, bool cropPadding)
        {
            string fullPath = FindAssetPath(fileName);
            if (string.IsNullOrEmpty(fullPath))
            {
                throw new FileNotFoundException("Required game image was not found: " + fileName);
            }

            using (Bitmap loaded = new Bitmap(fullPath))
            {
                if (!cropPadding)
                {
                    return new Bitmap(loaded);
                }

                return CropTransparentPadding(loaded);
            }
        }

        private string FindAssetPath(string fileName)
        {
            string startupCandidate = Path.Combine(Application.StartupPath, fileName);
            if (File.Exists(startupCandidate))
            {
                return startupCandidate;
            }

            // Fallback to project root if running directly from bin\Debug\...
            DirectoryInfo dir = new DirectoryInfo(Application.StartupPath);
            for (int i = 0; i < 4 && dir != null; i++)
            {
                string candidate = Path.Combine(dir.FullName, fileName);
                if (File.Exists(candidate))
                {
                    return candidate;
                }
                dir = dir.Parent;
            }

            return null;
        }

        /// <summary>
        /// Trims empty transparent margins in memory so sprite hitboxes match visible artwork.
        /// Original image files on disk are never modified.
        /// </summary>
        private Bitmap CropTransparentPadding(Bitmap source)
        {
            int minX = source.Width;
            int minY = source.Height;
            int maxX = 0;
            int maxY = 0;

            for (int y = 0; y < source.Height; y += 2)
            {
                for (int x = 0; x < source.Width; x += 2)
                {
                    if (source.GetPixel(x, y).A > 20)
                    {
                        if (x < minX) minX = x;
                        if (y < minY) minY = y;
                        if (x > maxX) maxX = x;
                        if (y > maxY) maxY = y;
                    }
                }
            }

            if (maxX <= minX || maxY <= minY)
            {
                return new Bitmap(source);
            }

            int cropWidth = Math.Min(source.Width - minX, maxX - minX + 2);
            int cropHeight = Math.Min(source.Height - minY, maxY - minY + 2);
            Rectangle cropArea = new Rectangle(minX, minY, cropWidth, cropHeight);
            return source.Clone(cropArea, source.PixelFormat);
        }

        /// <summary>
        /// Loads optional WAV sound effects from the Sounds folder using SoundPlayer.
        /// If a WAV file is not present, the game continues silently without crashing.
        /// </summary>
        private void LoadSounds()
        {
            shootSound = TryCreateSoundPlayer("shoot.wav");
            explosionSound = TryCreateSoundPlayer("explosion.wav");
            damageSound = TryCreateSoundPlayer("damage.wav");
            bgmSound = TryCreateSoundPlayer("bgm.wav");
        }

        private SoundPlayer TryCreateSoundPlayer(string wavFileName)
        {
            try
            {
                string soundPath = Path.Combine(Application.StartupPath, "Sounds", wavFileName);
                if (File.Exists(soundPath))
                {
                    SoundPlayer player = new SoundPlayer(soundPath);
                    player.Load();
                    return player;
                }
            }
            catch
            {
                // Ignore invalid audio files so gameplay is never interrupted
            }

            return null;
        }

        private void PlaySound(SoundPlayer player)
        {
            if (player == null)
            {
                return;
            }

            try
            {
                player.Play();
            }
            catch
            {
                // Ignore audio playback errors
            }
        }

        public void StartBackgroundMusicIfAvailable()
        {
            if (bgmSound == null)
            {
                return;
            }

            try
            {
                bgmSound.PlayLooping();
            }
            catch
            {
                // Ignore audio playback errors
            }
        }

        public void StopBackgroundMusic()
        {
            if (bgmSound == null)
            {
                return;
            }

            try
            {
                bgmSound.Stop();
            }
            catch
            {
                // Ignore audio playback errors
            }
        }

        /// <summary>
        /// Starts a brand-new game session for the chosen difficulty level.
        /// </summary>
        public int StartNewGame(DifficultyLevel difficulty)
        {
            selectedDifficulty = difficulty;
            score = 0;
            enemiesSpawned = 0;
            enemiesDestroyed = 0;
            playerFireCooldown = 0;
            isShootingHeld = false;

            enemies.Clear();
            bullets.Clear();
            explosions.Clear();

            int spawnIntervalMs;
            switch (difficulty)
            {
                case DifficultyLevel.Easy:
                    totalEnemiesForLevel = 10;
                    spawnIntervalMs = 1600;
                    break;
                case DifficultyLevel.Medium:
                    totalEnemiesForLevel = 20;
                    spawnIntervalMs = 1100;
                    break;
                case DifficultyLevel.Hard:
                    totalEnemiesForLevel = 30;
                    spawnIntervalMs = 700;
                    break;
                default:
                    totalEnemiesForLevel = 10;
                    spawnIntervalMs = 1600;
                    break;
            }

            int playerWidth = 56;
            int playerHeight = 86;
            int startX = (clientWidth - playerWidth) / 2;
            int startY = clientHeight - playerHeight - 18;
            playerShip = new Player(startX, startY, playerWidth, playerHeight, 8, clientWidth, playerImage);

            currentState = GameState.Playing;

            // Spawn the first enemy immediately so gameplay starts right away
            SpawnEnemy();
            StartBackgroundMusicIfAvailable();

            return spawnIntervalMs;
        }

        public void SetPlayerMovement(bool leftPressed, bool rightPressed)
        {
            if (playerShip == null)
            {
                return;
            }

            playerShip.MoveLeft = leftPressed;
            playerShip.MoveRight = rightPressed;
        }

        public void SetShooting(bool shooting)
        {
            isShootingHeld = shooting;
        }

        public void ClearInputState()
        {
            isShootingHeld = false;
            if (playerShip != null)
            {
                playerShip.MoveLeft = false;
                playerShip.MoveRight = false;
            }
        }

        /// <summary>
        /// Spawns a single enemy at a random horizontal position along the top of the screen
        /// until the difficulty's total enemy count is reached.
        /// </summary>
        public void SpawnEnemy()
        {
            if (currentState != GameState.Playing)
            {
                return;
            }

            if (enemiesSpawned >= totalEnemiesForLevel)
            {
                return;
            }

            int enemyWidth = 84;
            int enemyHeight = 34;
            int maxX = Math.Max(15, clientWidth - enemyWidth - 15);
            int spawnX = random.Next(15, maxX + 1);
            int spawnY = HudHeight + 10;

            int enemySpeed;
            switch (selectedDifficulty)
            {
                case DifficultyLevel.Easy:
                    enemySpeed = 2;
                    break;
                case DifficultyLevel.Medium:
                    enemySpeed = 3;
                    break;
                case DifficultyLevel.Hard:
                    enemySpeed = 4;
                    break;
                default:
                    enemySpeed = 2;
                    break;
            }

            Enemy enemy = new Enemy(
                spawnX,
                spawnY,
                enemyWidth,
                enemyHeight,
                enemySpeed,
                clientWidth,
                clientHeight,
                spawnY,
                enemyImage,
                random);

            enemies.Add(enemy);
            enemiesSpawned++;
        }

        /// <summary>
        /// Advances one frame of gameplay: movement, shooting, enemy firing, collisions, and win/loss checks.
        /// </summary>
        public void UpdateGame()
        {
            if (currentState != GameState.Playing || playerShip == null)
            {
                return;
            }

            // Handle player shooting cooldown and continuous fire while Spacebar is held
            if (playerFireCooldown > 0)
            {
                playerFireCooldown--;
            }

            if (isShootingHeld && playerFireCooldown == 0)
            {
                FirePlayerBullet();
                playerFireCooldown = PlayerFireCooldownTicks;
            }

            // Update all active GameObjects polymorphically
            List<GameObject> activeObjects = new List<GameObject>();
            activeObjects.Add(playerShip);
            activeObjects.AddRange(enemies);
            activeObjects.AddRange(bullets);

            foreach (GameObject gameObject in activeObjects)
            {
                gameObject.Update();
            }

            // Let enemies fire fireballs downward
            int fireballSpeed = selectedDifficulty == DifficultyLevel.Hard ? 7 :
                                selectedDifficulty == DifficultyLevel.Medium ? 6 : 5;

            foreach (Enemy enemy in enemies)
            {
                if (enemy.TryFire())
                {
                    int fireballWidth = 22;
                    int fireballHeight = 34;
                    int fireballX = enemy.X + (enemy.Width - fireballWidth) / 2;
                    int fireballY = enemy.Y + enemy.Height;

                    Bullet fireball = new Bullet(
                        fireballX,
                        fireballY,
                        fireballWidth,
                        fireballHeight,
                        fireballSpeed,
                        clientHeight,
                        BulletOwner.Enemy,
                        enemyFireballImage);

                    bullets.Add(fireball);
                }
            }

            HandleCollisions();

            // Update explosions
            foreach (ExplosionEffect explosion in explosions)
            {
                explosion.Update();
            }

            // Clean up inactive objects
            enemies.RemoveAll(e => !e.IsActive);
            bullets.RemoveAll(b => !b.IsActive);
            explosions.RemoveAll(ex => ex.IsFinished);

            // Check end-of-game conditions
            if (!playerShip.IsAlive)
            {
                EndGame(GameState.GameOver);
            }
            else if (enemiesDestroyed >= totalEnemiesForLevel && enemiesSpawned >= totalEnemiesForLevel)
            {
                EndGame(GameState.Victory);
            }
        }

        private void FirePlayerBullet()
        {
            int bulletWidth = 14;
            int bulletHeight = 36;
            int bulletX = playerShip.X + (playerShip.Width - bulletWidth) / 2;
            int bulletY = playerShip.Y - bulletHeight + 6;

            Bullet bullet = new Bullet(
                bulletX,
                bulletY,
                bulletWidth,
                bulletHeight,
                12,
                clientHeight,
                BulletOwner.Player,
                playerBulletImage);

            bullets.Add(bullet);
            PlaySound(shootSound);
        }

        private void HandleCollisions()
        {
            // 1. Player bullet vs Enemy fireball:
            // Cancel both projectiles without destroying any enemy or adding score.
            foreach (Bullet playerBullet in bullets)
            {
                if (!playerBullet.IsActive || playerBullet.Owner != BulletOwner.Player)
                {
                    continue;
                }

                foreach (Bullet enemyFireball in bullets)
                {
                    if (!enemyFireball.IsActive || enemyFireball.Owner != BulletOwner.Enemy)
                    {
                        continue;
                    }

                    if (playerBullet.Bounds.IntersectsWith(enemyFireball.Bounds))
                    {
                        playerBullet.IsActive = false;
                        enemyFireball.IsActive = false;
                        break;
                    }
                }
            }

            // 2. Player bullet vs Enemy
            foreach (Bullet playerBullet in bullets)
            {
                if (!playerBullet.IsActive || playerBullet.Owner != BulletOwner.Player)
                {
                    continue;
                }

                foreach (Enemy enemy in enemies)
                {
                    if (!enemy.IsActive)
                    {
                        continue;
                    }

                    if (playerBullet.Bounds.IntersectsWith(enemy.Bounds))
                    {
                        playerBullet.IsActive = false;

                        // Damage enemy through IDamageable interface
                        IDamageable target = enemy;
                        target.TakeDamage(1);

                        if (!target.IsAlive)
                        {
                            score += PointsPerEnemy;
                            enemiesDestroyed++;

                            int centerX = enemy.X + enemy.Width / 2;
                            int centerY = enemy.Y + enemy.Height / 2;
                            explosions.Add(new ExplosionEffect(centerX, centerY));
                            PlaySound(explosionSound);
                        }

                        break;
                    }
                }
            }

            // 3. Enemy fireball vs Player
            Rectangle playerHitbox = playerShip.Bounds;
            playerHitbox.Inflate(-6, -8);

            foreach (Bullet enemyFireball in bullets)
            {
                if (!enemyFireball.IsActive || enemyFireball.Owner != BulletOwner.Enemy)
                {
                    continue;
                }

                if (enemyFireball.Bounds.IntersectsWith(playerHitbox))
                {
                    // Remove fireball immediately so the same collision cannot reduce life again
                    enemyFireball.IsActive = false;

                    IDamageable damageablePlayer = playerShip;
                    damageablePlayer.TakeDamage(1);
                    PlaySound(damageSound);

                    if (!damageablePlayer.IsAlive)
                    {
                        break;
                    }
                }
            }
        }

        private void EndGame(GameState resultState)
        {
            currentState = resultState;
            ClearInputState();
            StopBackgroundMusic();
            SaveFinalScore(score);
        }

        /// <summary>
        /// Draws the space background, HUD, active game objects, and explosions.
        /// </summary>
        public void DrawGameplay(Graphics graphics)
        {
            DrawBackground(graphics);

            if (currentState != GameState.Playing && currentState != GameState.Paused)
            {
                return;
            }

            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Draw all active GameObjects polymorphically
            List<GameObject> drawableObjects = new List<GameObject>();
            foreach (Bullet bullet in bullets)
            {
                drawableObjects.Add(bullet);
            }
            foreach (Enemy enemy in enemies)
            {
                drawableObjects.Add(enemy);
            }
            if (playerShip != null)
            {
                drawableObjects.Add(playerShip);
            }

            foreach (GameObject obj in drawableObjects)
            {
                obj.Draw(graphics);
            }

            foreach (ExplosionEffect explosion in explosions)
            {
                explosion.Draw(graphics);
            }

            DrawHud(graphics);

            if (currentState == GameState.Paused)
            {
                DrawPausedOverlay(graphics);
            }
        }

        public void DrawBackground(Graphics graphics)
        {
            if (backgroundImage != null)
            {
                graphics.DrawImage(backgroundImage, 0, 0, clientWidth, clientHeight);
            }
            else
            {
                graphics.Clear(Color.Black);
            }
        }

        private void DrawHud(Graphics graphics)
        {
            using (Brush hudBrush = new SolidBrush(Color.FromArgb(180, 10, 15, 35)))
            using (Pen borderPen = new Pen(Color.FromArgb(120, 90, 150, 255), 1))
            {
                graphics.FillRectangle(hudBrush, 0, 0, clientWidth, HudHeight);
                graphics.DrawLine(borderPen, 0, HudHeight, clientWidth, HudHeight);
            }

            // Draw 3 life hearts on the top-left
            int lives = PlayerLives;
            for (int i = 0; i < Player.MaxLives; i++)
            {
                int heartX = 18 + i * 34;
                int heartY = 16;
                DrawHeart(graphics, heartX, heartY, 24, filled: i < lives);
            }

            // Draw score and remaining enemies
            using (Font hudFont = new Font("Segoe UI", 13, FontStyle.Bold))
            using (Brush textBrush = new SolidBrush(Color.White))
            using (Brush accentBrush = new SolidBrush(Color.Gold))
            {
                graphics.DrawString("Score: " + score, hudFont, accentBrush, 145, 16);
                graphics.DrawString(
                    "Enemies Destroyed: " + enemiesDestroyed + " / " + totalEnemiesForLevel,
                    hudFont,
                    textBrush,
                    290,
                    16);
            }
        }

        private void DrawHeart(Graphics graphics, int x, int y, int size, bool filled)
        {
            int half = size / 2;
            int quarter = size / 4;

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(x, y, half, half, 180, 180);
                path.AddArc(x + half, y, half, half, 180, 180);
                path.AddLine(x + size, y + quarter, x + half, y + size);
                path.AddLine(x + half, y + size, x, y + quarter);
                path.CloseFigure();

                if (filled)
                {
                    using (Brush fillBrush = new SolidBrush(Color.Crimson))
                    {
                        graphics.FillPath(fillBrush, path);
                    }
                }
                else
                {
                    using (Brush emptyBrush = new SolidBrush(Color.FromArgb(80, 90, 90, 100)))
                    {
                        graphics.FillPath(emptyBrush, path);
                    }
                }

                using (Pen outlinePen = new Pen(Color.White, 1.5f))
                {
                    graphics.DrawPath(outlinePen, path);
                }
            }
        }

        private void DrawPausedOverlay(Graphics graphics)
        {
            using (Brush dimBrush = new SolidBrush(Color.FromArgb(140, 0, 0, 0)))
            {
                graphics.FillRectangle(dimBrush, 0, HudHeight, clientWidth, clientHeight - HudHeight);
            }

            using (Font pauseFont = new Font("Segoe UI", 36, FontStyle.Bold))
            using (Font subFont = new Font("Segoe UI", 14, FontStyle.Regular))
            using (Brush whiteBrush = new SolidBrush(Color.White))
            using (StringFormat centerFormat = new StringFormat { Alignment = StringAlignment.Center })
            {
                graphics.DrawString("PAUSED", pauseFont, whiteBrush, clientWidth / 2f, clientHeight / 2f - 45, centerFormat);
                graphics.DrawString("Click Resume to continue playing", subFont, whiteBrush, clientWidth / 2f, clientHeight / 2f + 20, centerFormat);
            }
        }

        /// <summary>
        /// Reads Last Score and Highest Score safely from Scores.txt.
        /// Handles missing, empty, or invalid file content without crashing.
        /// </summary>
        public void LoadScores()
        {
            lastScore = 0;
            highestScore = 0;

            try
            {
                if (!File.Exists(scoresFilePath))
                {
                    return;
                }

                string[] lines = File.ReadAllLines(scoresFilePath);
                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    string[] parts = line.Split('=');
                    if (parts.Length != 2)
                    {
                        continue;
                    }

                    string key = parts[0].Trim();
                    int parsedValue;
                    if (!int.TryParse(parts[1].Trim(), out parsedValue) || parsedValue < 0)
                    {
                        continue;
                    }

                    if (key == "LastScore")
                    {
                        lastScore = parsedValue;
                    }
                    else if (key == "HighestScore")
                    {
                        highestScore = parsedValue;
                    }
                }
            }
            catch
            {
                lastScore = 0;
                highestScore = 0;
            }
        }

        /// <summary>
        /// Saves Last Score and updates Highest Score if the new score is higher.
        /// </summary>
        public void SaveFinalScore(int finalScore)
        {
            LoadScores();

            lastScore = finalScore >= 0 ? finalScore : 0;
            if (lastScore > highestScore)
            {
                highestScore = lastScore;
            }

            try
            {
                string[] lines = new string[]
                {
                    "LastScore=" + lastScore,
                    "HighestScore=" + highestScore
                };
                File.WriteAllLines(scoresFilePath, lines);
            }
            catch
            {
                // Ignore disk write errors safely
            }
        }

        public void Dispose()
        {
            if (backgroundImage != null) backgroundImage.Dispose();
            if (playerImage != null) playerImage.Dispose();
            if (enemyImage != null) enemyImage.Dispose();
            if (playerBulletImage != null) playerBulletImage.Dispose();
            if (enemyFireballImage != null) enemyFireballImage.Dispose();

            if (shootSound != null) shootSound.Dispose();
            if (explosionSound != null) explosionSound.Dispose();
            if (damageSound != null) damageSound.Dispose();
            if (bgmSound != null) bgmSound.Dispose();
        }
    }
}
