using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace BassTeam
{
    public enum FishingState { Idle, Casting, Waiting, Timing, Reeling, Caught, Escaping, Finished }

    /// <summary>Runs the fishing loop from cast to catch.</summary>
    public sealed class FishingGame : MonoBehaviour
    {
        private const float CastHeight = 46f;
        private const float FlyHeight = 70f;
        private const float BobSeconds = 0.5f;

        [Header("Data")]
        [SerializeField] private GameTuning tuning;
        [SerializeField] private Roster roster;

        [Header("Bass")]
        [SerializeField] private Flipbook bass;
        [SerializeField] private Texture2D idleBack;
        [SerializeField] private Texture2D fishBack;
        [SerializeField] private Texture2D holdFront;

        [Header("Tackle, positions in game pixels")]
        [SerializeField] private GameObject rod;
        [SerializeField] private FishingLine line;
        [SerializeField] private RectTransform bobber;
        [SerializeField] private Flipbook splash;
        [SerializeField] private RectTransform alert;
        [SerializeField] private Vector2 rodTip = new Vector2(382f, 185f);
        [SerializeField] private Vector2 bobberTarget = new Vector2(448f, 232f);

        [Header("Item")]
        [SerializeField] private Image item;
        [SerializeField] private Vector2 itemAboveHead = new Vector2(283f, 138f);

        [Header("UI")]
        [SerializeField] private TimingBarView barView;
        [SerializeField] private TextPanel prompt;
        [SerializeField] private TextPanel hint;
        [SerializeField] private TextPanel message;
        [SerializeField] private CatchPanel catchPanel;

        private ItemQueue queue;
        private int escapes;
        private bool keepFishing;
        private PersonData caughtPerson;
        private PressResult result;

        public FishingState State { get; private set; }
        public TimingBar Bar { get; private set; }
        public int CaughtCount => queue.CaughtCount;
        public PersonData[] People => roster.people;

        /// <summary>True while a panel is open, so Space does not cast behind it.</summary>
        public bool InputBlocked { get; set; }

        public bool CanOpenBook =>
            !InputBlocked && (State == FishingState.Idle || State == FishingState.Finished);

        /// <summary>The player wants to read the letter of the item that was just caught.</summary>
        public event Action<PersonData> ReadLetter;

        private static bool SpacePressed =>
            Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;

        private void Awake()
        {
            queue = new ItemQueue(roster.people.Length, Array.Empty<int>(), new System.Random());
            catchPanel.KeepFishing += () => keepFishing = true;
            catchPanel.ReadLetter += () => ReadLetter?.Invoke(caughtPerson);
        }

        private IEnumerator Start()
        {
            while (!queue.IsComplete)
            {
                yield return Idle();
                yield return Cast();
                yield return WaitForBite();
                yield return PlayBar();
                yield return result == PressResult.Hit ? Reel() : Escape();
            }

            ClearStage();
            State = FishingState.Finished;
            prompt.Show("You caught them all!");
        }

        public bool IsCaught(int person)
        {
            return queue.IsCaught(person);
        }

        private void ClearStage()
        {
            bass.SetSheet(idleBack);
            ShowTackle(false);
            alert.gameObject.SetActive(false);
            item.gameObject.SetActive(false);
            barView.Hide();
            prompt.Hide();
            hint.Hide();
            message.Hide();
            catchPanel.Hide();
        }

        private IEnumerator Idle()
        {
            ClearStage();
            State = FishingState.Idle;
            prompt.Show("PRESS SPACE TO\nCAST REEL");
            yield return null;
            while (InputBlocked || !SpacePressed)
            {
                yield return null;
            }

            prompt.Hide();
        }

        private IEnumerator Cast()
        {
            State = FishingState.Casting;
            bass.SetSheet(fishBack);
            ShowTackle(true);
            for (float elapsed = 0f; elapsed < tuning.castTime; elapsed += Time.deltaTime)
            {
                MoveBobber(Arc(rodTip, bobberTarget, CastHeight, elapsed / tuning.castTime));
                yield return null;
            }

            MoveBobber(bobberTarget);
            splash.Restart();
        }

        private IEnumerator WaitForBite()
        {
            State = FishingState.Waiting;
            queue.Draw();
            float wait = Random.Range(tuning.biteWaitMin, tuning.biteWaitMax);
            for (float elapsed = 0f; elapsed < wait; elapsed += Time.deltaTime)
            {
                Bob();
                yield return null;
            }
        }

        private IEnumerator PlayBar()
        {
            State = FishingState.Timing;
            BarSettings settings = Difficulty.For(tuning, queue.CaughtCount, queue.Total, escapes,
                Random.Range(-1f, 1f), Random.Range(-1f, 1f));
            Bar = new TimingBar(settings, Random.value, tuning);
            barView.Show(Bar);
            if (queue.CaughtCount == 0)
            {
                hint.Show("Press SPACE when the marker is in the green!");
            }

            while (true)
            {
                yield return null;
                Bob();

                // Judge what the player saw on the last frame, then move the marker.
                result = SpacePressed ? Bar.Press() : PressResult.Ignored;
                if (result == PressResult.Hit)
                {
                    break;
                }

                if (result == PressResult.Miss || result == PressResult.Lost)
                {
                    yield return barView.Shake(tuning.missShakeTime);
                    if (result == PressResult.Lost)
                    {
                        break;
                    }
                }

                Bar.Advance(Time.deltaTime);
                barView.Refresh();
            }

            hint.Hide();
        }

        private IEnumerator Reel()
        {
            State = FishingState.Reeling;
            caughtPerson = roster.people[queue.Current];
            yield return new WaitForSeconds(tuning.hitPause);
            alert.gameObject.SetActive(true);
            yield return new WaitForSeconds(tuning.alertTime);

            alert.gameObject.SetActive(false);
            barView.Hide();
            ShowTackle(false);
            splash.Restart();
            bass.SetSheet(holdFront);
            queue.Catch();
            escapes = 0;

            item.sprite = caughtPerson.itemSprite;
            item.gameObject.SetActive(true);
            Vector2 start = bobberTarget - item.rectTransform.sizeDelta * 0.5f;
            for (float elapsed = 0f; elapsed < tuning.itemFlyTime; elapsed += Time.deltaTime)
            {
                Vector2 position = Arc(start, itemAboveHead, FlyHeight, elapsed / tuning.itemFlyTime);
                PixelLayout.Place(item.rectTransform, position.x, position.y);
                yield return null;
            }

            PixelLayout.Place(item.rectTransform, itemAboveHead.x, itemAboveHead.y);
            State = FishingState.Caught;
            keepFishing = false;
            catchPanel.Show(caughtPerson.FullItemName, tuning.catchButtonDelay);
            while (!keepFishing)
            {
                yield return null;
            }
        }

        private IEnumerator Escape()
        {
            State = FishingState.Escaping;
            queue.Release();
            escapes++;
            barView.Hide();
            ShowTackle(false);
            splash.Restart();
            bass.SetSheet(idleBack);
            message.Show("It got away!");
            yield return new WaitForSeconds(tuning.escapeMessageTime);
        }

        private void ShowTackle(bool visible)
        {
            rod.SetActive(visible);
            line.gameObject.SetActive(visible);
            bobber.gameObject.SetActive(visible);
        }

        private void Bob()
        {
            bool down = Mathf.Repeat(Time.time, BobSeconds * 2f) >= BobSeconds;
            MoveBobber(bobberTarget + new Vector2(0f, down ? 1f : 0f));
        }

        /// <param name="center">Center of the bobber.</param>
        private void MoveBobber(Vector2 center)
        {
            Vector2 size = bobber.sizeDelta;
            PixelLayout.Place(bobber, center.x - size.x * 0.5f, center.y - size.y * 0.5f);
            line.SetPoints(rodTip, center - new Vector2(0f, size.y * 0.5f), 14f);
        }

        /// <summary>Point on a thrown curve. Y grows downwards, so height lifts the middle up.</summary>
        private static Vector2 Arc(Vector2 from, Vector2 to, float height, float t)
        {
            t = Mathf.Clamp01(t);
            Vector2 point = Vector2.Lerp(from, to, t);
            point.y -= height * 4f * t * (1f - t);
            return point;
        }
    }
}
