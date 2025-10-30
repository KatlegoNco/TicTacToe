// -----------------------------
// File: Program.cs
// -----------------------------
using System;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace TicTacToePro
{
    public partial class MainForm : Form
    {
        private readonly Button[] cells = new Button[9];
        private char[] board = new char[9]; // 'X', 'O', or '\0'
        private bool xTurn = true;
        private bool singlePlayer = true;
        private bool darkMode = true;
        private int[] winLine = null; // three indices of winning line
        private Timer animTimer;
        private int animPulse = 0;

        public MainForm()
        {
            InitializeComponent();
            InitGame();
        }

        private void InitializeComponent()
        {
            this.Text = "TicTacToe Pro";
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.ClientSize = new Size(520, 420);
            this.BackColor = Color.Black;

            // Title label
            var lblTitle = new Label
            {
                Text = "TicTacToe Pro",
                Font = new Font("Segoe UI Semibold", 18, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Size = new Size(520, 40),
                Location = new Point(12, 8),
                ForeColor = Color.White
            };
            this.Controls.Add(lblTitle);

            // Mode toggle
            var btnMode = new Button
            {
                Text = "Dark Mode",
                Size = new Size(110, 30),
                Location = new Point(380, 10),
                FlatStyle = FlatStyle.Flat
            };
            btnMode.Click += (s, e) => ToggleTheme(btnMode);
            this.Controls.Add(btnMode);

            // Player mode
            var chkSingle = new CheckBox
            {
                Text = "Single Player",
                Checked = true,
                ForeColor = Color.White,
                Location = new Point(380, 48),
                AutoSize = true
            };
            chkSingle.CheckedChanged += (s, e) => { singlePlayer = chkSingle.Checked; ResetBoard(); };
            this.Controls.Add(chkSingle);

            // New game button
            var btnNew = new Button
            {
                Text = "New Game",
                Size = new Size(110, 34),
                Location = new Point(380, 78),
                FlatStyle = FlatStyle.Flat
            };
            btnNew.Click += (s, e) => ResetBoard(true);
            this.Controls.Add(btnNew);

            // Info label
            var lblInfo = new Label
            {
                Name = "lblInfo",
                Text = "X's turn",
                ForeColor = Color.White,
                Location = new Point(12, 360),
                Size = new Size(360, 40),
                Font = new Font("Segoe UI", 12, FontStyle.Regular)
            };
            this.Controls.Add(lblInfo);

            // Create 3x3 grid of buttons
            var boardPanel = new Panel
            {
                Location = new Point(60, 60),
                Size = new Size(300, 300),
                BackColor = Color.Transparent
            };

            int size = 98; // cell size
            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    int idx = r * 3 + c;
                    var b = new Button
                    {
                        Tag = idx,
                        FlatStyle = FlatStyle.Flat,
                        Location = new Point(c * size, r * size),
                        Size = new Size(size - 2, size - 2),
                        Font = new Font("Segoe UI", 36, FontStyle.Bold),
                        BackColor = Color.FromArgb(30, 30, 30),
                        ForeColor = Color.White
                    };
                    b.FlatAppearance.BorderSize = 0;
                    b.Click += Cell_Click;
                    cells[idx] = b;
                    boardPanel.Controls.Add(b);
                }
            }

            this.Controls.Add(boardPanel);

            // Animator timer
            animTimer = new Timer { Interval = 120 };
            animTimer.Tick += AnimTimer_Tick;

            ApplyTheme();
        }

        private void InitGame()
        {
            ResetBoard(false);
        }

        private void ToggleTheme(Button btnMode)
        {
            darkMode = !darkMode;
            btnMode.Text = darkMode ? "Dark Mode" : "Light Mode";
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            if (darkMode)
            {
                this.BackColor = Color.Black;
                foreach (var b in cells)
                {
                    if (b != null)
                    {
                        b.BackColor = Color.FromArgb(30, 30, 30);
                        b.ForeColor = Color.White;
                    }
                }
                var lbl = this.Controls.Find("lblInfo", false).FirstOrDefault();
                if (lbl is Label L) L.ForeColor = Color.White;
            }
            else
            {
                this.BackColor = Color.FromArgb(245, 245, 245);
                foreach (var b in cells)
                {
                    if (b != null)
                    {
                        b.BackColor = Color.White;
                        b.ForeColor = Color.Black;
                    }
                }
                var lbl = this.Controls.Find("lblInfo", false).FirstOrDefault();
                if (lbl is Label L) L.ForeColor = Color.Black;
            }
            Invalidate();
        }

        private void ResetBoard(bool keepTheme = true)
        {
            for (int i = 0; i < 9; i++)
            {
                board[i] = '\0';
                cells[i].Text = "";
                cells[i].Enabled = true;
                cells[i].ForeColor = Color.White;
            }
            xTurn = true;
            winLine = null;
            animTimer.Stop();
            animPulse = 0;
            UpdateInfo("X's turn");
            if (!keepTheme) ApplyTheme();
        }

        private void UpdateInfo(string text)
        {
            var lbl = this.Controls.Find("lblInfo", false).FirstOrDefault();
            if (lbl is Label L) L.Text = text;
        }

        private void Cell_Click(object sender, EventArgs e)
        {
            if (winLine != null) return; // game over

            var b = sender as Button;
            int idx = (int)b.Tag;
            if (board[idx] != '\0') return;

            MakeMove(idx, xTurn ? 'X' : 'O');

            if (CheckForWin(out int[] line))
            {
                OnWin(line);
                return;
            }

            if (board.All(ch => ch != '\0'))
            {
                UpdateInfo("Draw!");
                return;
            }

            xTurn = !xTurn;
            UpdateInfo(xTurn ? "X's turn" : "O's turn");

            if (singlePlayer && !xTurn)
            {
                // simple AI move with minimax
                var aiMove = GetBestMove();
                MakeMove(aiMove, 'O');

                if (CheckForWin(out int[] line2))
                {
                    OnWin(line2);
                    return;
                }

                if (board.All(ch => ch != '\0'))
                {
                    UpdateInfo("Draw!");
                    return;
                }

                xTurn = true;
                UpdateInfo("X's turn");
            }
        }

        private void MakeMove(int idx, char player)
        {
            board[idx] = player;
            cells[idx].Text = player.ToString();
            cells[idx].ForeColor = player == 'X' ? Color.FromArgb(220, 40, 40) : Color.FromArgb(50, 130, 220);
            cells[idx].Enabled = false;
        }

        private bool CheckForWin(out int[] line)
        {
            int[][] wins = new int[][] {
                new[] {0,1,2}, new[] {3,4,5}, new[] {6,7,8},
                new[] {0,3,6}, new[] {1,4,7}, new[] {2,5,8},
                new[] {0,4,8}, new[] {2,4,6}
            };

            foreach (var w in wins)
            {
                if (board[w[0]] != '\0' && board[w[0]] == board[w[1]] && board[w[1]] == board[w[2]])
                {
                    line = w;
                    return true;
                }
            }
            line = null;
            return false;
        }

        private void OnWin(int[] line)
        {
            winLine = line;
            var winner = board[line[0]];
            UpdateInfo($"{winner} wins!");
            // start animation
            animPulse = 0;
            animTimer.Start();
            // disable all other buttons
            for (int i = 0; i < 9; i++) if (!winLine.Contains(i)) cells[i].Enabled = false;
        }

        private void AnimTimer_Tick(object sender, EventArgs e)
        {
            animPulse++;
            // pulse the winning buttons
            foreach (int i in winLine)
            {
                int pulse = (animPulse % 6);
                int alpha = 180 + pulse * 10; // vary brightness
                alpha = Math.Min(255, alpha);
                var baseColor = board[i] == 'X' ? Color.FromArgb(220, 40, 40) : Color.FromArgb(50, 130, 220);
                cells[i].BackColor = Color.FromArgb(alpha, baseColor.R, baseColor.G, baseColor.B);
                cells[i].ForeColor = Color.White;
            }

            // lightly dim the rest
            for (int i = 0; i < 9; i++) if (winLine != null && !winLine.Contains(i))
                {
                    cells[i].BackColor = darkMode ? Color.FromArgb(20, 20, 20) : Color.FromArgb(230, 230, 230);
                    cells[i].ForeColor = Color.FromArgb(120, 120, 120);
                }

            // After a few pulses, stop and draw a line overlay
            if (animPulse > 14)
            {
                animTimer.Stop();
                // draw an overlay (handled by OnPaint)
                this.Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (winLine != null && animPulse > 0)
            {
                // find center points of winning buttons
                var p0 = cells[winLine[0]].Parent.PointToScreen(cells[winLine[0]].Location);
                var p1 = cells[winLine[2]].Parent.PointToScreen(cells[winLine[2]].Location);

                var origin = this.PointToClient(p0);
                var dest = this.PointToClient(p1);

                // center offsets
                origin.Offset(cells[winLine[0]].Width / 2 + cells[winLine[0]].Parent.Location.X, cells[winLine[0]].Height / 2 + cells[winLine[0]].Parent.Location.Y);
                dest.Offset(cells[winLine[2]].Width / 2 + cells[winLine[2]].Parent.Location.X, cells[winLine[2]].Height / 2 + cells[winLine[2]].Parent.Location.Y);

                using (var pen = new Pen(Color.Gold, 6))
                {
                    pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                    pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    e.Graphics.DrawLine(pen, origin, dest);
                }
            }
        }

        // Simple minimax for AI (O)
        private int GetBestMove()
        {
            int bestScore = int.MinValue;
            int bestMove = -1;
            for (int i = 0; i < 9; i++)
            {
                if (board[i] == '\0')
                {
                    board[i] = 'O';
                    int score = Minimax(board, false);
                    board[i] = '\0';
                    if (score > bestScore) { bestScore = score; bestMove = i; }
                }
            }
            // fallback random
            if (bestMove == -1) bestMove = Array.FindIndex(board, ch => ch == '\0');
            return bestMove;
        }

        private int Minimax(char[] state, bool isMaximizing)
        {
            if (IsWinner(state, 'O')) return 10;
            if (IsWinner(state, 'X')) return -10;
            if (state.All(ch => ch != '\0')) return 0;

            if (isMaximizing)
            {
                int best = int.MinValue;
                for (int i = 0; i < 9; i++)
                {
                    if (state[i] == '\0')
                    {
                        state[i] = 'O';
                        int val = Minimax(state, false);
                        state[i] = '\0';
                        best = Math.Max(best, val);
                    }
                }
                return best;
            }
            else
            {
                int best = int.MaxValue;
                for (int i = 0; i < 9; i++)
                {
                    if (state[i] == '\0')
                    {
                        state[i] = 'X';
                        int val = Minimax(state, true);
                        state[i] = '\0';
                        best = Math.Min(best, val);
                    }
                }
                return best;
            }
        }

        private bool IsWinner(char[] s, char p)
        {
            int[][] wins = new int[][] {
                new[] {0,1,2}, new[] {3,4,5}, new[] {6,7,8},
                new[] {0,3,6}, new[] {1,4,7}, new[] {2,5,8},
                new[] {0,4,8}, new[] {2,4,6}
            };
            return wins.Any(w => s[w[0]] == p && s[w[1]] == p && s[w[2]] == p);
        }
    }
}

