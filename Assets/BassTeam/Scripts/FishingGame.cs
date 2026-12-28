using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
        [Header("Data")]
        [SerializeField] private GameTuning tuning;
        [SerializeField] private Roster roster;
        [SerializeField] private SaveSystem save;

        [Header("Bass")]
        [SerializeField] private Flipbook bass;
        [SerializeField] private Texture2D idleBack;
        [SerializeField] private Texture2D fishBack;
        [SerializeField] private Texture2D holdFront;
        [SerializeField] private Texture2D idleFront;

        [Header("Tackle. Move bobber and rod tip in the scene to change where the line goes")]
        [SerializeField] private GameObject rod;
        [SerializeField] private FishingLine line;
        [SerializeField] private RectTransform bobber;
        [Tooltip("Empty object at the end of the rod.")]
        [SerializeField] private RectTransform rodTip;

        [Header("Item. Its place in the scene is where Bass holds it up")]
        [SerializeField] private Image item;

        [Header("Effects")]
        [SerializeField] private FishingEffects effects;
        [SerializeField] private GameAudio sounds;

        [Header("UI. The texts are typed into the labels in the scene")]
        [SerializeField] private TimingBarView barView;
        [SerializeField] private TextPanel prompt;
        [SerializeField] private TextPanel hint;
        [SerializeField] private TextPanel message;
        [SerializeField] private CatchPanel catchPanel;
        [SerializeField] private EndingPanel ending;

        private ItemQueue queue;
        private int escapes;
        private bool keepFishing;
        private PersonData caughtPerson;
        private PressResult result;
        private Vector2 lineStart;
        private Vector2 bobberHome;
        private Vector2 itemHome;

        public FishingState State { get; private set; }
        public TimingBar Bar { get; private set; }
        public int CaughtCount => queue.CaughtCount;
        public PersonData[] People => roster.people;

        /// <summary>True while a panel is open, so Space does not cast behind it.</summary>
        public bool InputBlocked { get; set; }

        /// <summary>Nothing is on the hook, so book and settings may open.</summary>
        public bool IsResting => State == FishingState.Idle || State == FishingState.Finished;

        /// <summary>The player wants to read the letter of the item that was just caught.</summary>
        public event Action<PersonData> ReadLetter;

        private static bool SpacePressed =>
            Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;

        private void Awake()
        {
            // Saved by name, so the order of the roster may change later.
            IEnumerable<int> caught = Enumerable.Range(0, roster.people.Length)
                .Where(i => save.Data.caught.Contains(roster.people[i].personName));
            queue = new ItemQueue(roster.people.Length, caught, new System.Random());
            lineStart = PixelLayout.CenterIn(line.transform.parent, rodTip);
            bobberHome = PixelLayout.Center(bobber);
            itemHome = PixelLayout.TopLeft(item.rectTransform);
            effects.PlaceWaterSpot(bobberHome);
            catchPanel.KeepFishing += () => keepFishing = true;
            catchPanel.ReadLetter += () => ReadLetter?.Invoke(caughtPerson);
        }

        private IEnumerator Start()
        {
            bool alreadyFinished = queue.IsComplete;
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
            bass.SetSheet(idleFront);
            ending.Show();
            if (!alreadyFinished)
            {
                effects.Celebrate();
                sounds.Play(Sound.Finale);
            }
        }

        public bool IsCaught(int person)
        {
            return queue.IsCaught(person);
        }

        private void ClearStage()
        {
            bass.SetSheet(idleBack);
            ShowTackle(false);
            effects.HideAlert();
            effects.HideShine();
            item.gameObject.SetActive(false);
            barView.Hide();
            prompt.Hide();
            hint.Hide();
            message.Hide();
            catchPanel.Hide();
            ending.Hide();
        }

        private IEnumerator Idle()
        {
            ClearStage();
            State = FishingState.Idle;
            prompt.Show();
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
            sounds.Play(Sound.Cast);
            bass.SetSheet(fishBack);
            ShowTackle(true);
            for (float elapsed = 0f; elapsed < tuning.castTime; elapsed += Time.deltaTime)
            {
                MoveBobber(Arc(lineStart, bobberHome, tuning.castHeight, elapsed / tuning.castTime));
                yield return null;
            }

            MoveBobber(bobberHome);
            effects.Land();
            sounds.Play(Sound.Splash);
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
            sounds.Play(Sound.BarAppear);
            if (queue.CaughtCount == 0)
            {
                hint.Show();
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
                    sounds.Play(Sound.Miss);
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
            queue.Catch();
            escapes = 0;
            save.Data.caught.Add(caughtPerson.personName);
            save.Write();

            sounds.Play(Sound.Hit);
            barView.Flash();
            yield return new WaitForSeconds(tuning.hitPause);
            effects.ShowAlert();
            sounds.Play(Sound.Reel);
            for (float elapsed = 0f; elapsed < tuning.alertTime; elapsed += Time.deltaTime)
            {
                MoveBobber(bobberHome + new Vector2(0f, effects.Tug(elapsed)));
                yield return null;
            }

            effects.HideAlert();
            barView.Hide();
            ShowTackle(false);
            effects.LeaveWater();
            sounds.Play(Sound.Splash);
            bass.SetSheet(holdFront);

            item.sprite = caughtPerson.itemSprite;
            item.gameObject.SetActive(true);
            Vector2 start = bobberHome - item.rectTransform.rect.size * 0.5f;
            for (float elapsed = 0f; elapsed < tuning.itemFlyTime; elapsed += Time.deltaTime)
            {
                Vector2 position = Arc(start, itemHome, tuning.itemFlyHeight, elapsed / tuning.itemFlyTime);
                PixelLayout.Place(item.rectTransform, position.x, position.y);
                effects.Follow(item.rectTransform);
                yield return null;
            }

            PixelLayout.Place(item.rectTransform, itemHome.x, itemHome.y);
            effects.Follow(item.rectTransform);
            sounds.Play(Sound.Catch);
            yield return effects.Arrive(item.rectTransform, itemHome, queue.IsComplete);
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
            effects.Escape();
            sounds.Play(Sound.Lost);
            bass.SetSheet(idleBack);
            message.Show();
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
            bool down = Mathf.Repeat(Time.time, tuning.bobSeconds * 2f) >= tuning.bobSeconds;
            MoveBobber(bobberHome + new Vector2(0f, down ? 1f : 0f));
        }

        /// <param name="center">Center of the bobber.</param>
        private void MoveBobber(Vector2 center)
        {
            Vector2 size = bobber.rect.size;
            PixelLayout.Place(bobber, center.x - size.x * 0.5f, center.y - size.y * 0.5f);
            line.SetPoints(lineStart, center - new Vector2(0f, size.y * 0.5f), tuning.lineSag);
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
