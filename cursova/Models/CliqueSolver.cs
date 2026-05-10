using System.Collections.Generic;
using System.Linq;

namespace CliqueApp.Models
{
    /// <summary>
    /// UML: Клас-контролер обчислень.
    /// Реалізує алгоритми пошуку максимальних клік та підрахунок операцій.
    /// </summary>
    public class CliqueSolver
    {
        private readonly int[,] _m;
        private readonly int _n;
        public List<HashSet<int>> MaximalCliques = new List<HashSet<int>>();
        public long OperationsCount { get; set; } = 0;

        public CliqueSolver(int[,] m)
        {
            _m = m;
            _n = m.GetLength(0);
        }

        /// <summary>
        /// Реалізація точного алгоритму Брона-Кербоша з опорним елементом (pivot).
        /// </summary>
        public void BronKerbosch(HashSet<int> r, HashSet<int> p, HashSet<int> x)
        {
            OperationsCount++;
            if (p.Count == 0 && x.Count == 0)
            {
                MaximalCliques.Add(new HashSet<int>(r));
                return;
            }

            int pivot = p.Concat(x).OrderByDescending(u => GetNeighbors(u).Intersect(p).Count()).FirstOrDefault();

            foreach (int v in p.Except(GetNeighbors(pivot)).ToList())
            {
                OperationsCount++;
                var nv = GetNeighbors(v);
                BronKerbosch(
                    new HashSet<int>(r) { v },
                    new HashSet<int>(p.Intersect(nv)),
                    new HashSet<int>(x.Intersect(nv))
                );
                p.Remove(v);
                x.Add(v);
            }
        }

        /// <summary>
        /// Реалізація наближеного жадібного алгоритму пошуку кліки.
        /// </summary>
        public List<int> GreedyClique()
        {
            var degs = Enumerable.Range(0, _n).OrderByDescending(v => GetNeighbors(v).Count);
            var clique = new List<int>();

            foreach (var v in degs)
            {
                OperationsCount++;
                if (clique.All(m =>
                {
                    OperationsCount++;
                    return _m[v, m] == 1;
                }))
                {
                    clique.Add(v);
                }
            }
            return clique;
        }

        private HashSet<int> GetNeighbors(int v)
        {
            var h = new HashSet<int>();
            for (int i = 0; i < _n; i++)
            {
                OperationsCount++;
                if (_m[v, i] == 1)
                {
                    h.Add(i);
                }
            }
            return h;
        }
    }
}