using System;
using System.Collections.Generic;

namespace EchoDive
{
    public enum DiveState { Exploring, Returned, OutOfOxygen }

    public sealed class Dive
    {
        private static readonly string[][] Maps =
        {
            new[] { "########", "#S.....#", "#.###..#", "#...#R.#", "########" },
            new[] { "##########", "#S.......#", "#.####.#.#", "#...#..#.#", "###.#.##.#", "#...#...R#", "##########" },
            new[] { "###########", "#S........#", "#.#######.#", "#....#....#", "#.##.#.##.#", "#.#...#R..#", "#.........#", "###########" }
        };
        private static readonly int[] Air = { 28, 32, 36 };
        private readonly string[] cave;
        private readonly HashSet<(int X, int Y)> revealed = new HashSet<(int, int)> { (1, 1) };
        public static int LevelCount => Maps.Length;
        public int Level { get; }
        public int Width => cave[0].Length;
        public int Height => cave.Length;
        public int X { get; private set; } = 1;
        public int Y { get; private set; } = 1;
        public int Oxygen { get; private set; }
        public int Score => State == DiveState.Returned ? 100 + Oxygen * 10 : 0;
        public bool HasSample { get; private set; }
        public DiveState State { get; private set; }

        public Dive(int level = 0)
        {
            if (level < 0 || level >= LevelCount) throw new ArgumentOutOfRangeException(nameof(level));
            Level = level;
            cave = Maps[level];
            Oxygen = Air[level];
        }

        public bool Swim(int dx, int dy)
        {
            if (State != DiveState.Exploring || dx < -1 || dx > 1 || dy < -1 || dy > 1 ||
                Math.Abs(dx) + Math.Abs(dy) != 1 || cave[Y + dy][X + dx] == '#') return false;
            X += dx;
            Y += dy;
            revealed.Add((X, Y));
            HasSample |= cave[Y][X] == 'R';
            Oxygen--;
            if (HasSample && cave[Y][X] == 'S') State = DiveState.Returned;
            else if (Oxygen == 0) State = DiveState.OutOfOxygen;
            return true;
        }

        public bool Ping()
        {
            if (State != DiveState.Exploring || Oxygen <= 2) return false;
            Oxygen -= 2;
            for (int y = Math.Max(0, Y - 2); y <= Math.Min(cave.Length - 1, Y + 2); y++)
            for (int x = Math.Max(0, X - 2); x <= Math.Min(cave[y].Length - 1, X + 2); x++)
                if (Math.Abs(x - X) + Math.Abs(y - Y) <= 2) revealed.Add((x, y));
            return true;
        }

        public char? Tile(int x, int y) => revealed.Contains((x, y)) ? cave[y][x] : (char?)null;
    }
}
