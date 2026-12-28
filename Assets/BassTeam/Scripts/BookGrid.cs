using UnityEngine;

namespace BassTeam
{
    /// <summary>Finds the next slot for the arrow keys from where the slots are, so they can be moved freely.</summary>
    public static class BookGrid
    {
        /// <summary>A slot in the same row or column wins over a closer one that is further aside.</summary>
        private const float SidewaysCost = 3f;

        /// <summary>Returns the slot reached with an arrow key, or the same slot when there is none.</summary>
        /// <param name="centers">Center of every slot, y grows downwards.</param>
        /// <param name="right">1 for right, -1 for left.</param>
        /// <param name="down">1 for down, -1 for up.</param>
        public static int Move(Vector2[] centers, int index, int right, int down)
        {
            int best = index;
            float bestCost = float.MaxValue;
            for (int i = 0; i < centers.Length; i++)
            {
                Vector2 way = centers[i] - centers[index];
                float ahead = right != 0 ? way.x * right : way.y * down;
                float aside = Mathf.Abs(right != 0 ? way.y : way.x);
                float cost = ahead + aside * SidewaysCost;
                if (ahead > 0f && aside <= ahead && cost < bestCost)
                {
                    best = i;
                    bestCost = cost;
                }
            }

            return best;
        }
    }
}
