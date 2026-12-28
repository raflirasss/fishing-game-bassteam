using UnityEngine;

namespace BassTeam
{
    /// <summary>Slot order of the book: nine on the left page, six on the right, three per row.</summary>
    public static class BookGrid
    {
        private const int Columns = 3;
        private const int LeftCount = 9;
        private const int LeftRows = LeftCount / Columns;

        /// <summary>Returns the slot reached with an arrow key, or the same slot at the edge of the book.</summary>
        /// <param name="right">1 for right, -1 for left.</param>
        /// <param name="down">1 for down, -1 for up.</param>
        public static int Move(int index, int right, int down, int count)
        {
            bool onLeft = index < LeftCount;
            int onPage = onLeft ? index : index - LeftCount;
            int row = onPage / Columns;
            int column = onPage % Columns + (onLeft ? 0 : Columns);

            column = Mathf.Clamp(column + right, 0, Columns * 2 - 1);
            bool toLeft = column < Columns;
            int rows = toLeft ? LeftRows : Mathf.CeilToInt((count - LeftCount) / (float)Columns);
            if (rows <= 0)
            {
                return index;
            }

            // The right page is shorter, so crossing over from the bottom row lands one row up.
            row = Mathf.Clamp(row + down, 0, rows - 1);
            int target = toLeft ? row * Columns + column : LeftCount + row * Columns + column - Columns;
            return target < count ? target : index;
        }
    }
}
