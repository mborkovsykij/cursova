using System;

namespace CliqueApp.Models
{
    /// <summary>
    /// UML: Клас, що представляє модель неорієнтованого графа.
    /// Зберігає структуру даних у вигляді матриці суміжності.
    /// </summary>
    public class GraphModel
    {
        public int[,] Matrix { get; set; }
        public int Size { get; private set; }

        public GraphModel(int n)
        {
            Size = n;
            Matrix = new int[n, n];
        }
    }
}