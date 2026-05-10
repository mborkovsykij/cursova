using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CliqueApp.UI
{
    /// <summary>
    /// UML: Компонент представлення (View).
    /// Відповідає за візуалізацію графа та інтерактивну зміну матриці.
    /// </summary>
    public class GraphEditor : UserControl
    {
        public int[,] Matrix;
        private Point[] _nodePositions;
        private int _n;
        public HashSet<int> LastFoundClique = new HashSet<int>();
        public event Action OnMatrixChanged;

        public GraphEditor(int n)
        {
            _n = n;
            Matrix = new int[n, n];
            _nodePositions = new Point[n];
            this.DoubleBuffered = true;
            this.BackColor = Color.White;
            CalculateNodes();
        }

        private void CalculateNodes()
        {
            int radius = Math.Min(this.Width, this.Height) / 2 - 40;
            Point center = new Point(this.Width / 2, this.Height / 2);
            for (int i = 0; i < _n; i++)
            {
                double angle = 2 * Math.PI * i / _n;
                _nodePositions[i] = new Point(
                    center.X + (int)(radius * Math.Cos(angle)),
                    center.Y + (int)(radius * Math.Sin(angle))
                );
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            CalculateNodes();
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            for (int i = 0; i < _n; i++)
            {
                double dist = Math.Sqrt(Math.Pow(e.X - _nodePositions[i].X, 2) + Math.Pow(e.Y - _nodePositions[i].Y, 2));
                if (dist < 20)
                {
                    ShowNodeMenu(i, e.Location);
                    return;
                }
            }
        }

        private void ShowNodeMenu(int nodeIndex, Point loc)
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            for (int j = 0; j < _n; j++)
            {
                if (j == nodeIndex)
                {
                    continue;
                }

                int target = j;
                var item = new ToolStripMenuItem($"Зв'язок з {target}") { Checked = Matrix[nodeIndex, target] == 1 };
                item.Click += (s, ev) =>
                {
                    Matrix[nodeIndex, target] = Matrix[target, nodeIndex] = (Matrix[nodeIndex, target] == 1 ? 0 : 1);
                    LastFoundClique.Clear();
                    Invalidate();
                    if (OnMatrixChanged != null)
                    {
                        OnMatrixChanged.Invoke();
                    }
                };
                menu.Items.Add(item);
            }
            menu.Show(this, loc);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            for (int i = 0; i < _n; i++)
            {
                for (int j = i + 1; j < _n; j++)
                {
                    if (Matrix[i, j] == 1)
                    {
                        Pen p = (LastFoundClique.Contains(i) && LastFoundClique.Contains(j)) ? new Pen(Color.Red, 4) : new Pen(Color.Gray, 2);
                        g.DrawLine(p, _nodePositions[i], _nodePositions[j]);
                    }
                }
            }

            for (int i = 0; i < _n; i++)
            {
                Brush nodeBrush = LastFoundClique.Contains(i) ? Brushes.Red : Brushes.RoyalBlue;
                g.FillEllipse(nodeBrush, _nodePositions[i].X - 15, _nodePositions[i].Y - 15, 30, 30);
                g.DrawString(i.ToString(), new Font("Arial", 10, FontStyle.Bold), Brushes.White, _nodePositions[i].X - 8, _nodePositions[i].Y - 8);
            }
        }
    }
}