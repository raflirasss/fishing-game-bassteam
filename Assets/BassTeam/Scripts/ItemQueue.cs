using System;
using System.Collections.Generic;

namespace BassTeam
{
    /// <summary>Hands out items in random order. An item leaves the pool only when it is caught.</summary>
    public sealed class ItemQueue
    {
        private readonly List<int> remaining = new List<int>();
        private readonly Random random;

        public int Total { get; }
        public int CaughtCount => Total - remaining.Count;
        public bool IsComplete => remaining.Count == 0;

        /// <summary>Index of the item on the hook, or -1.</summary>
        public int Current { get; private set; } = -1;

        public ItemQueue(int total, IEnumerable<int> alreadyCaught, Random random)
        {
            Total = total;
            this.random = random;
            var caught = new HashSet<int>(alreadyCaught);
            for (int i = 0; i < total; i++)
            {
                if (!caught.Contains(i))
                {
                    remaining.Add(i);
                }
            }
        }

        public bool IsCaught(int item)
        {
            return !remaining.Contains(item);
        }

        public int Draw()
        {
            if (IsComplete)
            {
                throw new InvalidOperationException("Every item has been caught.");
            }

            Current = remaining[random.Next(remaining.Count)];
            return Current;
        }

        public void Catch()
        {
            remaining.Remove(Current);
            Current = -1;
        }

        /// <summary>The item got away and can be drawn again.</summary>
        public void Release()
        {
            Current = -1;
        }
    }
}
