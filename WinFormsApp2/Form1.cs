using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        private readonly string connectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=ParkingGameDB;Integrated Security=True;Trust Server Certificate=True";

        private int carAngle;
        private int currentLevelId;
        private const int TotalLevels = 15;
        private readonly HashSet<int> completedLevels = new();
        private double carX, carY;
        private const int CarWidth = 60;
        private const int CarLength = 110;

        private int parkingX, parkingY, parkingWidth, parkingLength, parkingAngle;

        private readonly HashSet<Keys> pressedKeys = new();
        private readonly System.Windows.Forms.Timer gameTimer = new();

        private readonly List<(int X, int Y, int Width, int Length, int Angle)> obstacles = new();
        private bool levelLoaded;

        public Form1()
        {
            InitializeComponent();

            //Load += Form1_Load;
            pnlGame.Paint += pnlGame_Paint;

            KeyPreview = true;
            KeyDown += Form1_KeyDown;
            KeyUp += Form1_KeyUp;
            Deactivate += (sender, e) => pressedKeys.Clear();

            gameTimer.Interval = 20;
            gameTimer.Tick += GameTimer_Tick;
            Disposed += (sender, e) => gameTimer.Dispose();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            for (int levelId = 1; levelId <= TotalLevels; levelId++)
            {
                Button button = new Button();
                button.Text = $"{levelId}-р шат";
                button.Width = 100;
                button.Height = 65;
                button.Margin = new Padding(8);
                button.Tag = levelId;
                button.Click += LevelButton_Click;

                flpLevels.Controls.Add(button);
            }

            btnHome.Click += (s, args) => ShowMenu();
            btnNext.Click += (s, args) => StartLevel(currentLevelId + 1);

            ShowMenu();
        }

        private void StartLevel(int levelId)
        {
            gameTimer.Stop();
            pressedKeys.Clear();
            levelLoaded = false;

            try
            {
                LoadLevel(levelId);
            }
            catch (Exception ex)
            {
                ShowMenu();
                MessageBox.Show(this, "Шат ачаалж чадсангүй.\n" + ex.Message);
                return;
            }

            currentLevelId = levelId;
            levelLoaded = true;

            pnlMenu.Visible = false;
            pnlResult.Visible = false;
            pnlGame.Visible = true;
            pnlGame.BringToFront();

            ActiveControl = null;
            Text = $"Машин байрлуулах тоглоом — {levelId}-р шат";

            pnlGame.Invalidate();
            gameTimer.Start();
        }

        private void LoadLevel(int levelId)
        {
            using var connection = new SqlConnection(connectionString);
            connection.Open();

            string levelSql = @"
        SELECT StartX, StartY, StartAngle,
               ParkingX, ParkingY, ParkingWidth, ParkingLength, ParkingAngle
        FROM dbo.Levels
        WHERE LevelId = @id";

            using (var command = new SqlCommand(levelSql, connection))
            {
                command.Parameters.Add("@id", System.Data.SqlDbType.Int).Value = levelId;
                using var reader = command.ExecuteReader();

                if (!reader.Read())
                    throw new InvalidOperationException($"{levelId}-р шат олдсонгүй.");

                carX = (int)reader["StartX"];
                carY = (int)reader["StartY"];
                carAngle = (int)reader["StartAngle"];
                parkingX = (int)reader["ParkingX"];
                parkingY = (int)reader["ParkingY"];
                parkingWidth = (int)reader["ParkingWidth"];
                parkingLength = (int)reader["ParkingLength"];
                parkingAngle = (int)reader["ParkingAngle"];
            }

            string obstacleSql = @"
        SELECT CenterX, CenterY, Width, Length, Angle
        FROM dbo.Obstacles
        WHERE LevelId = @id AND ObstacleType = N'Car'";

            using (var command = new SqlCommand(obstacleSql, connection))
            {
                command.Parameters.Add("@id", System.Data.SqlDbType.Int).Value = levelId;
                using var reader = command.ExecuteReader();

                obstacles.Clear();

                while (reader.Read())
                {
                    obstacles.Add((
                        (int)reader["CenterX"],
                        (int)reader["CenterY"],
                        (int)reader["Width"],
                        (int)reader["Length"],
                        (int)reader["Angle"]
                    ));
                }
            }
        }

        private void pnlGame_Paint(object? sender, PaintEventArgs e)
        {
            if (!levelLoaded) return;

            Graphics g = e.Graphics;

            // Зогсоолын хүрээг төв цэгийг нь тойруулж эргүүлнэ.
            var savedState = g.Save();
            g.TranslateTransform(parkingX, parkingY);
            g.RotateTransform(parkingAngle);

            using (var pen = new Pen(Color.LightGreen, 4))
            {
                g.DrawRectangle(pen, -parkingWidth / 2, -parkingLength / 2,
                                parkingWidth, parkingLength);
            }

            g.Restore(savedState);

            foreach (var obstacle in obstacles)
            {
                DrawCar(g, obstacle.X, obstacle.Y, obstacle.Width,
                        obstacle.Length, obstacle.Angle, Brushes.Silver);
            }

            DrawCar(g, (int)Math.Round(carX), (int)Math.Round(carY),
                CarWidth, CarLength, carAngle, Brushes.DodgerBlue);
        }

        private void DrawCar(Graphics g, int x, int y, int width, int length,
                             int angle, Brush bodyColor)
        {
            var savedState = g.Save();
            g.TranslateTransform(x, y);
            g.RotateTransform(angle);

            // 0° үед машины хамар дээш харна.
            g.FillRectangle(bodyColor, -width / 2, -length / 2, width, length);

            // Урд шилээр машины хамар аль талдаа байгааг ялгана.
            g.FillRectangle(Brushes.LightCyan, -width / 2 + 6, -length / 2 + 12,
                            width - 12, length / 5);

            g.Restore(savedState);
        }

        private PointF[] GetCorners(double x, double y, int width, int length, int angle)
        {
            float halfWidth = width / 2f;
            float halfLength = length / 2f;

            PointF[] corners =
            {
                new PointF(-halfWidth, -halfLength),
                new PointF( halfWidth, -halfLength),
                new PointF( halfWidth,  halfLength),
                new PointF(-halfWidth,  halfLength)
            };

            using var transform = new System.Drawing.Drawing2D.Matrix();
            transform.Translate((float)x, (float)y);
            transform.Rotate(angle);
            transform.TransformPoints(corners);

            return corners;
        }

        private bool CanMoveTo(double nextX, double nextY, int nextAngle)
        {
            PointF[] car = GetCorners(Math.Round(nextX), Math.Round(nextY),
                                      CarWidth, CarLength, nextAngle);

            // Нэг булан нь ч талбайгаас гарвал хөдөлгөөнийг хориглоно.
            foreach (PointF corner in car)
            {
                if (corner.X < 0 || corner.X > pnlGame.ClientSize.Width ||
                    corner.Y < 0 || corner.Y > pnlGame.ClientSize.Height)
                {
                    return false;
                }
            }

            using var carPath = new System.Drawing.Drawing2D.GraphicsPath();
            carPath.AddPolygon(car);

            using var identity = new System.Drawing.Drawing2D.Matrix();

            foreach (var obstacle in obstacles)
            {
                PointF[] other = GetCorners(obstacle.X, obstacle.Y,
                                            obstacle.Width, obstacle.Length, obstacle.Angle);

                using var obstaclePath = new System.Drawing.Drawing2D.GraphicsPath();
                obstaclePath.AddPolygon(other);

                using var overlap = new Region(carPath);
                overlap.Intersect(obstaclePath);

                if (overlap.GetRegionScans(identity).Length > 0)
                    return false;
            }

            return true;
        }

        private bool IsParkedCorrectly()
        {
            // Машины хамар зогсоолын чиглэлээс хэдэн градус зөрснийг олно.
            int angleDifference = Math.Abs((carAngle - parkingAngle) % 360);
            angleDifference = Math.Min(angleDifference, 360 - angleDifference);

            if (angleDifference > 10)
                return false;

            PointF[] corners = GetCorners(
                Math.Round(carX), Math.Round(carY),
                CarWidth, CarLength, carAngle);

            // Зогсоолын төвийг (0, 0) болгож, эргэлтийг нь буцаана.
            using var transform = new System.Drawing.Drawing2D.Matrix();
            transform.Translate(parkingX, parkingY);
            transform.Rotate(parkingAngle);
            transform.Invert();
            transform.TransformPoints(corners);

            float halfWidth = parkingWidth / 2f;
            float halfLength = parkingLength / 2f;

            foreach (PointF corner in corners)
            {
                if (Math.Abs(corner.X) > halfWidth ||
                    Math.Abs(corner.Y) > halfLength)
                {
                    return false;
                }
            }

            return true;
        }
        protected override bool IsInputKey(Keys keyData)
        {
            Keys key = keyData & Keys.KeyCode;

            if (key == Keys.Up || key == Keys.Down ||
                key == Keys.Left || key == Keys.Right)
                return true;

            return base.IsInputKey(keyData);
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            pressedKeys.Add(e.KeyCode);
        }

        private void Form1_KeyUp(object? sender, KeyEventArgs e)
        {
            pressedKeys.Remove(e.KeyCode);

            if (e.KeyCode == Keys.R && levelLoaded && gameTimer.Enabled)
            {
                StartLevel(currentLevelId);
            }
        }
        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            int direction = 0;
            if (pressedKeys.Contains(Keys.Up)) direction += 1;
            if (pressedKeys.Contains(Keys.Down)) direction -= 1;

            if (direction == 0)
            {
                bool movementKeyHeld = pressedKeys.Contains(Keys.Up) ||
                                       pressedKeys.Contains(Keys.Down);

                if (!movementKeyHeld && IsParkedCorrectly())
                {
                    ShowLevelResult();
                }

                return;
            }

            int steering = 0;
            if (pressedKeys.Contains(Keys.Right)) steering += 1;
            if (pressedKeys.Contains(Keys.Left)) steering -= 1;

            int nextAngle = (carAngle + steering * direction * 3 + 360) % 360;

            double radians = nextAngle * Math.PI / 180;
            double distance = direction * 3.0;

            double nextX = carX + Math.Sin(radians) * distance;
            double nextY = carY - Math.Cos(radians) * distance;

            if (!CanMoveTo(nextX, nextY, nextAngle))
                return;

            carX = nextX;
            carY = nextY;
            carAngle = nextAngle;

            pnlGame.Invalidate();
        }

        private void lblResult_Click(object sender, EventArgs e)
        {

        }

        private void LevelButton_Click(object? sender, EventArgs e)
        {
            if (sender is Button button && button.Tag is int levelId)
            {
                StartLevel(levelId);
            }
        }

        private void ShowMenu()
        {
            gameTimer.Stop();
            pressedKeys.Clear();
            levelLoaded = false;

            pnlGame.Visible = false;
            pnlResult.Visible = false;

            foreach (Control control in flpLevels.Controls)
            {
                if (control is Button button &&
                    button.Tag is int levelId &&
                    completedLevels.Contains(levelId))
                {
                    button.UseVisualStyleBackColor = false;
                    button.BackColor = Color.LightGreen;
                    button.ForeColor = Color.Black;
                    button.Text = $"✓ {levelId}-р шат";
                }
            }
            pnlMenu.Visible = true;
            pnlMenu.BringToFront();

            Text = "Машин байрлуулах тоглоом — Шат сонгох";
        }
        private void ShowLevelResult()
        {
            completedLevels.Add(currentLevelId);
            gameTimer.Stop();
            pressedKeys.Clear();
            levelLoaded = false;

            lblResult.Text = $"{currentLevelId}-р шатыг амжилттай дуусгалаа!";
            btnNext.Visible = currentLevelId < TotalLevels;

            pnlGame.Visible = false;
            pnlResult.Visible = true;
            pnlResult.BringToFront();

            btnHome.Focus();
        }

        private void lblMenuTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
