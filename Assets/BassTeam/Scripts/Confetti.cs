using UnityEngine;
using UnityEngine.UI;

namespace BassTeam
{
    /// <summary>Paper falling over the whole screen, 12 steps per second on the pixel grid.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class Confetti : MaskableGraphic
    {
        private const float StepSeconds = 1f / 12f;

        [SerializeField] private Color[] colors;
        [SerializeField] private int pieceCount = 260;
        [Tooltip("New pieces keep falling for this long.")]
        [SerializeField] private float rainSeconds = 5f;
        [Tooltip("Slowest and fastest piece, in pixels per step. There are 12 steps per second.")]
        [SerializeField] private Vector2Int fallSpeed = new Vector2Int(8, 14);

        private Piece[] pieces = new Piece[0];
        private float rainLeft;
        private float untilStep;
        private bool falling;

        private struct Piece
        {
            public Vector2Int Position;
            public int Speed;
            public int Age;
            public Color32 Tint;
        }

        public void Play()
        {
            rainLeft = rainSeconds;
            if (falling)
            {
                return; // Already raining, so just keep going.
            }

            untilStep = 0f;
            falling = true;
            pieces = new Piece[pieceCount];
            for (int i = 0; i < pieces.Length; i++)
            {
                pieces[i] = NewPiece(-Random.Range(0, PixelRoot.Height * 2 / 3));
            }

            SetVerticesDirty();
        }

        private void Update()
        {
            if (!falling)
            {
                return;
            }

            rainLeft -= Time.deltaTime;
            untilStep -= Time.deltaTime;
            if (untilStep <= 0f)
            {
                untilStep += StepSeconds;
                Step();
                SetVerticesDirty();
            }
        }

        private void Step()
        {
            falling = false;
            for (int i = 0; i < pieces.Length; i++)
            {
                Piece piece = pieces[i];
                piece.Age++;
                int sway = piece.Age / 4 % 2 == 0 ? 1 : -1;
                piece.Position += new Vector2Int(sway, piece.Speed);
                if (piece.Position.y > PixelRoot.Height && rainLeft > 0f)
                {
                    piece = NewPiece(-Random.Range(4, 40));
                }

                falling |= piece.Position.y <= PixelRoot.Height;
                pieces[i] = piece;
            }
        }

        private Piece NewPiece(int y)
        {
            return new Piece
            {
                Position = new Vector2Int(Random.Range(0, PixelRoot.Width), y),
                Speed = Random.Range(fallSpeed.x, fallSpeed.y + 1),
                Age = Random.Range(0, 8),
                Tint = colors[Random.Range(0, colors.Length)],
            };
        }

        protected override void OnPopulateMesh(VertexHelper helper)
        {
            helper.Clear();
            if (!falling)
            {
                return;
            }

            foreach (Piece piece in pieces)
            {
                // Alternating between a tall and a flat shape looks like turning paper.
                bool tall = piece.Age / 2 % 2 == 0;
                AddPiece(helper, piece, tall ? 4 : 6, tall ? 6 : 3);
            }
        }

        private static void AddPiece(VertexHelper helper, Piece piece, int width, int height)
        {
            int first = helper.currentVertCount;
            float x = piece.Position.x;
            float y = -piece.Position.y;
            helper.AddVert(new Vector3(x, y - height), piece.Tint, Vector2.zero);
            helper.AddVert(new Vector3(x, y), piece.Tint, Vector2.zero);
            helper.AddVert(new Vector3(x + width, y), piece.Tint, Vector2.zero);
            helper.AddVert(new Vector3(x + width, y - height), piece.Tint, Vector2.zero);
            helper.AddTriangle(first, first + 1, first + 2);
            helper.AddTriangle(first, first + 2, first + 3);
        }
    }
}
