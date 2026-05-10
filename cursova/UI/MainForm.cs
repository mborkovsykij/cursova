using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using CliqueApp.Models;

namespace CliqueApp.UI
{
    /// <summary>
    /// UML: Головне вікно (Main Interface). 
    /// Координує роботу всіх модулів та обробляє вхідні дані користувача.
    /// </summary>
    public partial class MainForm : Form
    {
        private TextBox txtN, txtMatrix, txtOutput;
        private Button btnSetN, btnRandom, btnClear, btnSaveMatrix, btnSaveReport, btnLoad, btnBK, btnGreedy;
        private Label lblStatus;
        private GraphEditor editor;
        private bool _isSyncing = false;

        public MainForm()
        {
            SetupLayout();
            InitializeWorkspace(8);
        }

        private void SetupLayout()
        {
            this.Text = "Пошук клік | Борковський Михайло (КПІ)";
            this.Size = new Size(1100, 750);
            this.StartPosition = FormStartPosition.CenterScreen;

            Panel pnlControl = new Panel() { Dock = DockStyle.Right, Width = 320, BackColor = Color.FromArgb(245, 245, 245), Padding = new Padding(10) };
            this.Controls.Add(pnlControl);

            txtN = new TextBox() { Text = "8", Top = 30, Left = 10, Width = 50 };
            btnSetN = new Button() { Text = "Створити", Top = 28, Left = 70, Width = 220 };
            btnSetN.Click += (s, e) =>
            {
                if (!int.TryParse(txtN.Text, out int n) || n < 2 || n > 20)
                {
                    MessageBox.Show("Введіть число від 2 до 20!");
                    return;
                }
                InitializeWorkspace(n);
            };

            btnLoad = new Button() { Text = " Завантажити файл", Top = 65, Left = 10, Width = 280, Height = 30 };
            btnLoad.Click += (s, e) => LoadTxt();

            btnRandom = new Button() { Text = " Рандом", Top = 100, Left = 10, Width = 280, Height = 30 };
            btnRandom.Click += (s, e) => GenerateRandom();

            lblStatus = new Label() { Text = "Статус: ОК", Top = 135, Left = 10, Width = 280, ForeColor = Color.DarkBlue, Font = new Font("Segoe UI", 9, FontStyle.Bold) };

            txtMatrix = new TextBox() { Top = 160, Left = 10, Width = 280, Height = 200, Multiline = true, Font = new Font("Consolas", 8), ScrollBars = ScrollBars.Both, WordWrap = false };
            txtMatrix.TextChanged += (s, e) => SyncFromText();

            btnBK = new Button() { Text = "Алгоритм Брона-Кербоша", Top = 370, Left = 10, Width = 280, Height = 35 };
            btnBK.Click += (s, e) => RunAlgorithm(1);

            btnGreedy = new Button() { Text = "Жадібний алгоритм", Top = 410, Left = 10, Width = 280, Height = 35 };
            btnGreedy.Click += (s, e) => RunAlgorithm(2);

            txtOutput = new TextBox() { Top = 455, Left = 10, Width = 280, Height = 155, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, BackColor = Color.Black, ForeColor = Color.Lime, Font = new Font("Consolas", 9) };

            btnSaveMatrix = new Button() { Text = " Матриця", Top = 620, Left = 10, Width = 90, Height = 30 };
            btnSaveMatrix.Click += (s, e) => SaveMatrixToFile();

            btnSaveReport = new Button() { Text = " Звіт", Top = 620, Left = 105, Width = 90, Height = 30 };
            btnSaveReport.Click += (s, e) => SaveFullReport();

            btnClear = new Button() { Text = "закрити", Top = 620, Left = 200, Width = 90, Height = 30 };
            btnClear.Click += (s, e) =>
            {
                if (int.TryParse(txtN.Text, out int n))
                {
                    InitializeWorkspace(n);
                }
            };

            pnlControl.Controls.AddRange(new Control[] { new Label { Text = "Вершин (2-20):", Top = 10, Left = 10 }, txtN, btnSetN, btnLoad, btnRandom, lblStatus, txtMatrix, btnBK, btnGreedy, txtOutput, btnSaveMatrix, btnSaveReport, btnClear });
        }

        private void InitializeWorkspace(int n)
        {
            if (editor != null)
            {
                this.Controls.Remove(editor);
            }
            editor = new GraphEditor(n) { Dock = DockStyle.Fill };
            editor.OnMatrixChanged += UpdateTextMatrix;
            this.Controls.Add(editor);
            UpdateTextMatrix();
        }

        private void SyncFromText()
        {
            if (_isSyncing)
            {
                return;
            }
            _isSyncing = true;
            try
            {
                var lines = txtMatrix.Text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                int n = editor.Matrix.GetLength(0);
                if (lines.Length != n)
                {
                    HighlightError($"Має бути {n} рядків");
                    return;
                }

                int[,] temp = new int[n, n];
                for (int i = 0; i < n; i++)
                {
                    var vals = lines[i].Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                    if (vals.Length != n)
                    {
                        HighlightError($"Ряд {i}: треба {n} значень");
                        return;
                    }
                    for (int j = 0; j < n; j++)
                    {
                        if (!int.TryParse(vals[j], out int v) || (v != 0 && v != 1))
                        {
                            HighlightError("Тільки 0 або 1");
                            return;
                        }
                        if (i == j && v == 1)
                        {
                            HighlightError("Петлі заборонені");
                            return;
                        }
                        temp[i, j] = v;
                    }
                }
                for (int i = 0; i < n; i++)
                {
                    for (int j = i + 1; j < n; j++)
                    {
                        if (temp[i, j] != temp[j, i])
                        {
                            HighlightError("Не симетрично!");
                            return;
                        }
                    }
                }
                Array.Copy(temp, editor.Matrix, temp.Length);
                txtMatrix.BackColor = Color.White; lblStatus.Text = "Статус: ОК";
                editor.LastFoundClique.Clear(); editor.Invalidate();
            }
            catch
            {
                HighlightError("Помилка формату");
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void HighlightError(string m)
        {
            txtMatrix.BackColor = Color.MistyRose;
            lblStatus.Text = m;
        }

        private void UpdateTextMatrix()
        {
            if (_isSyncing)
            {
                return;
            }
            _isSyncing = true;
            int n = editor.Matrix.GetLength(0);
            txtMatrix.Text = string.Join(Environment.NewLine, Enumerable.Range(0, n).Select(i => string.Join(" ", Enumerable.Range(0, n).Select(j => editor.Matrix[i, j]))));
            txtMatrix.BackColor = Color.White;
            _isSyncing = false;
        }

        private void RunAlgorithm(int m)
        {
            if (txtMatrix.BackColor == Color.MistyRose)
            {
                MessageBox.Show("Виправте помилки в матриці!");
                return;
            }

            var solver = new CliqueSolver(editor.Matrix);
            Stopwatch sw = Stopwatch.StartNew();
            HashSet<int> res;

            if (m == 1)
            {
                solver.BronKerbosch(new HashSet<int>(), new HashSet<int>(Enumerable.Range(0, editor.Matrix.GetLength(0))), new HashSet<int>());
                res = solver.MaximalCliques.OrderByDescending(c => c.Count).FirstOrDefault() ?? new HashSet<int>();
            }
            else
            {
                res = new HashSet<int>(solver.GreedyClique());
            }
            sw.Stop();

            editor.LastFoundClique = res;
            editor.Invalidate();

            string method = (m == 1 ? "Б-К" : "Жад");
            txtOutput.AppendText($"{method}: [{string.Join(",", res.OrderBy(x => x))}]\r\n");

            if (res.Count <= 1)
            {
                txtOutput.AppendText(" ! Знайдено мінімальну кліку (окрему вершину).\r\n");
            }

            txtOutput.AppendText($" > Час: {sw.Elapsed.TotalMilliseconds:F4}ms\r\n");
            txtOutput.AppendText($" > Операцій: {solver.OperationsCount}\r\n\r\n");
        }

        private void LoadTxt()
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "Text Files|*.txt" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var lines = File.ReadAllLines(ofd.FileName)
                                    .Where(l => !string.IsNullOrWhiteSpace(l))
                                    .ToList();

                    if (lines.Count == 0)
                    {
                        throw new Exception("Файл порожній.");
                    }

                    var firstRow = lines[0].Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                    int n = firstRow.Length;

                    if (n < 2 || n > 20)
                    {
                        throw new Exception($"Некоректна кількість вершин: {n}. Дозволено від 2 до 20.");
                    }

                    if (lines.Count != n)
                    {
                        throw new Exception($"Матриця не квадратна! Виявлено рядків: {lines.Count}, а має бути: {n}.");
                    }

                    int[,] temp = new int[n, n];

                    for (int i = 0; i < n; i++)
                    {
                        var row = lines[i].Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

                        if (row.Length != n)
                        {
                            throw new Exception($"Помилка у рядку {i}: знайдено {row.Length} значень замість {n}.");
                        }

                        for (int j = 0; j < n; j++)
                        {
                            if (!int.TryParse(row[j], out int val) || (val != 0 && val != 1))
                            {
                                throw new Exception($"Недопустимий символ у рядку {i}, позиція {j}: '{row[j]}'. Дозволені лише 0 або 1.");
                            }

                            if (i == j && val == 1)
                            {
                                throw new Exception($"Помилка: Виявлено петлю у вершині {i} (1 на діагоналі).");
                            }

                            temp[i, j] = val;
                        }
                    }

                    for (int i = 0; i < n; i++)
                    {
                        for (int j = i + 1; j < n; j++)
                        {
                            if (temp[i, j] != temp[j, i])
                            {
                                throw new Exception($"Матриця не симетрична! Значення [{i},{j}] не дорівнює [{j},{i}].");
                            }
                        }
                    }

                    _isSyncing = true;
                    txtN.Text = n.ToString();
                    InitializeWorkspace(n);
                    Array.Copy(temp, editor.Matrix, temp.Length);
                    _isSyncing = false;

                    UpdateTextMatrix();
                    editor.Invalidate();
                    lblStatus.Text = "Файл успішно завантажено";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Помилка валідації файлу:\n\n{ex.Message}", "Помилка завантаження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    lblStatus.Text = "Помилка у файлі";
                }
            }
        }

        private void SaveMatrixToFile()
        {
            if (txtMatrix.BackColor == Color.MistyRose)
            {
                return;
            }
            SaveFileDialog sfd = new SaveFileDialog { Filter = "Text Files|*.txt" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(sfd.FileName, txtMatrix.Text);
            }
        }


        private void SaveFullReport()
        {
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Text Files|*.txt",
                Title = "Зберегти повний звіт для курсової"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                string report = "=== ТЕХНІЧНИЙ ЗВІТ: АНАЛІЗ ГРАФА ===\r\n\r\n";

                report += $"Кількість вершин у графі: {editor.Matrix.GetLength(0)}\r\n\r\n";

                report += "МАТРИЦЯ СУМІЖНОСТІ ГРАФА:\r\n";
                report += "---------------------------\r\n";
                report += txtMatrix.Text + "\r\n";
                report += "---------------------------\r\n\r\n";

                report += "РЕЗУЛЬТАТИ ОБЧИСЛЕНЬ ТА СКЛАДНІСТЬ:\r\n";
                report += txtOutput.Text;

                try
                {
                    File.WriteAllText(sfd.FileName, report);
                    lblStatus.Text = "Звіт успішно збережено";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Помилка при записі файлу: {ex.Message}");
                }
            }
        }
        private void GenerateRandom()
        {
            Random r = new Random(); int n = editor.Matrix.GetLength(0);
            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    editor.Matrix[i, j] = editor.Matrix[j, i] = (r.NextDouble() > 0.7 ? 1 : 0);
                }
                editor.Matrix[i, i] = 0;
            }
            UpdateTextMatrix(); editor.Invalidate();
        }
    }
}