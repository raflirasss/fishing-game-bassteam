// Creates the font asset, tuning, people and the Main scene.
// unity command script run --file tools/unity/BuildMainScene.cs --entry BuildMainScene.Main
//
// Existing data assets are kept, so tuning done in the Inspector survives.
// The scene itself is rebuilt from scratch.
using System;
using System.Linq;
using BassTeam;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

public static class BuildMainScene
{
    private const string Folder = "Assets/BassTeam/";
    private const string FontPath = Folder + "Fonts/Jersey10-px16.asset";
    private const string ScenePath = Folder + "Scenes/Main.unity";

    private static readonly Color Ink = Hex("#110703");
    private static readonly string[] Names =
    {
        "Ben", "Saff", "Jay", "Tee", "Dev", "Ricardo", "Brooke", "Rhylee", "Matt", "Brent",
        "Brendan", "Bella", "Britt", "George", "Jason",
    };

    private static TMP_FontAsset font;

    public static string Main()
    {
        if (EditorSceneManager.GetActiveScene().isDirty)
        {
            return "Stopped: the open scene has unsaved changes.";
        }

        // A new scene unloads assets nobody uses yet, so it has to exist before the assets are loaded.
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        font = LoadOrCreateFont();

        // Vertex colors lose precision in dark tones, so the ink color lives in the material.
        font.material.SetColor("_Color", Ink);
        EditorUtility.SetDirty(font.material);
        GameTuning tuning = LoadOrCreate<GameTuning>(Folder + "Data/GameTuning.asset", null);
        Roster roster = LoadOrCreateRoster();
        BuildScene(scene, tuning, roster);
        ApplyPlayerSettings();
        AssetDatabase.SaveAssets();
        return "Built " + ScenePath + " with " + roster.people.Length + " people, font line height "
            + font.faceInfo.lineHeight + ", glyphs " + font.characterTable.Count;
    }

    /// <summary>Company and product name decide the folder where progress is saved.</summary>
    private static void ApplyPlayerSettings()
    {
        PlayerSettings.companyName = "Bass Team";
        PlayerSettings.productName = "Bass Team";
        PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
        PlayerSettings.resizableWindow = true;
    }

    private static T LoadOrCreate<T>(string path, Action<T> setup) where T : ScriptableObject
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset != null)
        {
            return asset;
        }

        asset = ScriptableObject.CreateInstance<T>();
        setup?.Invoke(asset);
        AssetDatabase.CreateAsset(asset, path);
        return asset;
    }

    private static Roster LoadOrCreateRoster()
    {
        if (!AssetDatabase.IsValidFolder(Folder + "Data/People"))
        {
            AssetDatabase.CreateFolder("Assets/BassTeam/Data", "People");
        }

        PersonData[] people = Names.Select(name => LoadOrCreate<PersonData>(
            Folder + "Data/People/" + name + ".asset", person =>
            {
                person.personName = name;
                person.itemName = name == "Jay" ? "Kitchen Knife" : "DUMMY Item";
                person.itemSprite = Art("Items/" + name + "_item.png");
                person.isDummy = true;
            })).ToArray();

        Roster roster = LoadOrCreate<Roster>(Folder + "Data/Roster.asset", null);
        roster.people = people;
        EditorUtility.SetDirty(roster);
        return roster;
    }

    private static TMP_FontAsset LoadOrCreateFont()
    {
        var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        if (existing != null)
        {
            return existing;
        }

        var source = AssetDatabase.LoadAssetAtPath<Font>(Folder + "Fonts/Jersey10-px16.ttf");
        TMP_FontAsset asset = TMP_FontAsset.CreateFontAsset(source, 16, 2, GlyphRenderMode.RASTER, 512, 256,
            AtlasPopulationMode.Dynamic, false);
        asset.name = "Jersey10-px16";

        // Latin letters, punctuation and currency, so names and letters with accents work too.
        var characters = Enumerable.Range(0x20, 0x250 - 0x20).Concat(Enumerable.Range(0x2010, 0x30))
            .Concat(new[] { 0x20AC, 0x2122, 0x2212 }).Select(code => (uint)code).ToArray();
        asset.TryAddCharacters(characters);
        asset.atlasTexture.filterMode = FilterMode.Point;
        asset.atlasTexture.name = "Jersey10-px16 Atlas";
        asset.material.name = "Jersey10-px16 Material";

        AssetDatabase.CreateAsset(asset, FontPath);
        AssetDatabase.AddObjectToAsset(asset.atlasTexture, asset);
        AssetDatabase.AddObjectToAsset(asset.material, asset);
        asset.atlasPopulationMode = AtlasPopulationMode.Static;
        EditorUtility.SetDirty(asset);
        AssetDatabase.SaveAssets();
        return asset;
    }

    private static void BuildScene(UnityEngine.SceneManagement.Scene scene, GameTuning tuning, Roster roster)
    {
        var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>();
        camera.tag = "MainCamera";
        camera.orthographic = true;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Color.black;
        camera.cullingMask = 0;
        camera.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();

        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

        var canvasObject = new GameObject("Canvas", typeof(Canvas), typeof(GraphicRaycaster), typeof(PixelRoot));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        // TextMeshPro would switch these on later and leave the scene marked as changed.
        canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1
            | AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent;

        var root = new GameObject("Root 640x360", typeof(RectTransform), typeof(RectMask2D))
            .GetComponent<RectTransform>();
        root.SetParent(canvasObject.transform, false);
        root.anchorMin = root.anchorMax = root.pivot = Vector2.zero;
        root.sizeDelta = new Vector2(PixelRoot.Width, PixelRoot.Height);
        Set(canvasObject.GetComponent<PixelRoot>(), "root", root);

        // World, back to front.
        Picture("Background", root, 0, 0, "bg-bass.png");
        Picture("Bass Shadow", root, 283, 293, "Fishing/shadow.png");
        RectTransform waterEffects = Element("Water Effects", root, 0, 0, PixelRoot.Width, PixelRoot.Height);
        BuildSparkles(waterEffects);
        Flipbook ripple = Sheet("Ripple", waterEffects, 412, 226, "Vfx/ripple.png", 72, 0.09f, false);
        Flipbook splash = Sheet("Splash", waterEffects, 424, 202, "Fishing/splash.png", 48, 0.09f, false);
        Flipbook smallSplash = Sheet("Small Splash", waterEffects, 428, 214, "Vfx/splash_small.png", 40, 0.09f, false);
        Flipbook bigSplash = Sheet("Big Splash", waterEffects, 396, 158, "Vfx/splash_big.png", 104, 0.09f, false);

        FishingLine line = Element("Fishing Line", root, 0, 0, PixelRoot.Width, PixelRoot.Height)
            .gameObject.AddComponent<FishingLine>();
        line.color = Hex("#ededed");
        line.raycastTarget = false;

        Image rod = Picture("Rod", root, 337, 183, "Fishing/rod.png");
        Image bobber = Picture("Bobber", root, 442, 226, "Fishing/bobber.png");
        RectTransform itemEffects = Element("Item Effects", root, 0, 0, PixelRoot.Width, PixelRoot.Height);
        Flipbook burst = Sheet("Burst", itemEffects, 231, 86, "Vfx/burst.png", 168, 0.09f, false);
        Flipbook shine = Sheet("Shine", itemEffects, 261, 116, "Vfx/shine.png", 108, 0.1f, true);
        Flipbook bass = Sheet("Bass", root, 270, 200, "Bass/bass_idle_back.png", 100, 0.33f, true);
        Image alert = Picture("Alert", root, 440, 194, "Fishing/alert.png");
        Image item = Picture("Caught Item", root, 283, 138, "Items/Ben_item.png");
        Confetti confetti = BuildConfetti(root);

        // UI.
        TimingBarView bar = BuildBar(root);
        TextPanel prompt = BuildTextPanel("Cast Prompt", root, 36, 32);
        TextPanel hint = BuildTextPanel("First Time Hint", root, 60, 16);
        TextPanel message = BuildTextPanel("Message", root, 60, 32);
        CatchPanel catchPanel = BuildCatchPanel(root);
        EndingPanel ending = BuildEnding(root);
        Button bookButton = IconButton("Book Button", root, 592, 312, 40, "UI/icon_book.png");
        BookPanel book = BuildBook(root);
        LetterPanel letter = BuildLetter(root);

        // The gear stays above the panels, as in the storyboard.
        var save = new GameObject("Save System").AddComponent<SaveSystem>();
        var sounds = new GameObject("Game Audio").AddComponent<GameAudio>();
        SettingsPanel settings = BuildSettings(root, save, sounds);
        Button settingsButton = IconButton("Settings Button", root, 600, 8, 32, "UI/icon_gear.png");
        SetUpAudio(sounds, save, letter.GetComponentInChildren<AudioSource>(true), root);

        var effects = new GameObject("Fishing Effects").AddComponent<FishingEffects>();
        Set(effects, "splash", splash);
        Set(effects, "smallSplash", smallSplash);
        Set(effects, "bigSplash", bigSplash);
        Set(effects, "ripple", ripple);
        Set(effects, "burst", burst);
        Set(effects, "shine", shine);
        Set(effects, "confetti", confetti);
        Set(effects, "alert", alert.rectTransform);

        var game = new GameObject("Fishing Game").AddComponent<FishingGame>();
        Set(game, "tuning", tuning);
        Set(game, "roster", roster);
        Set(game, "save", save);
        Set(game, "effects", effects);
        Set(game, "sounds", sounds);
        Set(game, "ending", ending);
        Set(game, "bass", bass);
        Set(game, "idleBack", Texture("Bass/bass_idle_back.png"));
        Set(game, "fishBack", Texture("Bass/bass_fish_back.png"));
        Set(game, "holdFront", Texture("Bass/bass_hold_front.png"));
        Set(game, "idleFront", Texture("Bass/bass_idle_front.png"));
        Set(game, "rod", rod.gameObject);
        Set(game, "line", line);
        Set(game, "bobber", bobber.rectTransform);
        Set(game, "item", item);
        Set(game, "barView", bar);
        Set(game, "prompt", prompt);
        Set(game, "hint", hint);
        Set(game, "message", message);
        Set(game, "catchPanel", catchPanel);

        var menus = new GameObject("Game Menus").AddComponent<GameMenus>();
        Set(menus, "game", game);
        Set(menus, "book", book);
        Set(menus, "letter", letter);
        Set(menus, "bookButton", bookButton);
        Set(menus, "save", save);
        Set(menus, "sounds", sounds);
        Set(menus, "settings", settings);
        Set(menus, "settingsButton", settingsButton);
        Set(menus, "ending", ending);
        SetArray(menus, "effects", new UnityEngine.Object[]
        {
            waterEffects.gameObject, itemEffects.gameObject, confetti.gameObject,
        });

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
    }

    private static TimingBarView BuildBar(RectTransform root)
    {
        Image frame = Picture("Timing Bar", root, 170, 24, "UI/bar_frame.png", 300, 24);
        Image zone = Picture("Zone", frame.rectTransform, 100, 4, "UI/bar_zone.png", 76, 16);
        Image flash = Picture("Zone Flash", frame.rectTransform, 100, 4, "UI/bar_zone_flash.png", 76, 16);
        Image marker = Picture("Marker", frame.rectTransform, 1, -4, "UI/bar_marker.png");
        var view = frame.gameObject.AddComponent<TimingBarView>();
        Set(view, "zone", zone.rectTransform);
        Set(view, "flash", flash.rectTransform);
        Set(view, "marker", marker.rectTransform);
        return view;
    }

    private static void BuildSparkles(RectTransform parent)
    {
        var sparkles = new Flipbook[8];
        for (int i = 0; i < sparkles.Length; i++)
        {
            sparkles[i] = Sheet("Sparkle " + (i + 1), parent, 0, 0, "Vfx/sparkle.png", 11, 0.11f, false);
        }

        SetArray(parent.gameObject.AddComponent<WaterSparkles>(), "sparkles", sparkles);
    }

    private static Confetti BuildConfetti(RectTransform root)
    {
        var confetti = Element("Confetti", root, 0, 0, PixelRoot.Width, PixelRoot.Height)
            .gameObject.AddComponent<Confetti>();
        confetti.raycastTarget = false;
        var data = new SerializedObject(confetti);
        SerializedProperty colors = data.FindProperty("colors");
        string[] palette = { "#9f4641", "#55a84e", "#ededed", "#e8d2ab", "#677a9d", "#b5dc84", "#f3d3b9" };
        colors.arraySize = palette.Length;
        for (int i = 0; i < palette.Length; i++)
        {
            colors.GetArrayElementAtIndex(i).colorValue = Hex(palette[i]);
        }

        data.ApplyModifiedPropertiesWithoutUndo();
        return confetti;
    }

    private static EndingPanel BuildEnding(RectTransform root)
    {
        Image panel = Picture("Ending Panel", root, 120, 28, "UI/panel.png", 400, 128);
        Label("Title", panel.rectTransform, 0, 10, 400, 40, "You caught them all!", 32);
        Label("Farewell", panel.rectTransform, 0, 52, 400, 20, "Farewell, Bass. From all of us.", 16);
        var view = panel.gameObject.AddComponent<EndingPanel>();
        Set(view, "openBookButton", TextButton("Open Book Button", panel.rectTransform, 72, 86, "Open book"));
        Set(view, "quitButton", TextButton("Quit Button", panel.rectTransform, 208, 86, "Quit"));
        return view;
    }

    private static SettingsPanel BuildSettings(RectTransform root, SaveSystem save, GameAudio sounds)
    {
        RectTransform overlay = BuildOverlay("Settings Panel", root, out Button back);
        RectTransform panel = Picture("Panel", overlay, 160, 34, "UI/panel.png", 320, 256).rectTransform;
        Label("Title", panel, 0, 8, 320, 40, "Settings", 32);
        PixelSlider music = BuildSlider("Music Slider", panel, 60, "Music");
        PixelSlider sound = BuildSlider("Sound Slider", panel, 90, "Sound effects");
        PixelSlider voice = BuildSlider("Voice Slider", panel, 120, "Voice notes");
        Button fullscreen = TextButton("Fullscreen Button", panel, 24, 160, "Fullscreen: On", 272);
        Button reset = TextButton("Reset Button", panel, 24, 200, "Reset progress", 132);
        Button quit = TextButton("Quit Button", panel, 164, 200, "Quit", 132);

        RectTransform question = Element("Reset Question", overlay, 0, 0, PixelRoot.Width, PixelRoot.Height);
        question.gameObject.AddComponent<Image>().color = new Color(Ink.r, Ink.g, Ink.b, 0.6f);
        RectTransform box = Picture("Panel", question, 140, 116, "UI/panel.png", 360, 128).rectTransform;
        Label("Title", box, 0, 10, 360, 40, "Start over?", 32);
        Label("Text", box, 0, 52, 360, 20, "Every item goes back into the water.", 16);
        Button confirm = TextButton("Confirm Button", box, 46, 86, "Yes, start over", 128);
        Button cancel = TextButton("Cancel Button", box, 186, 86, "Cancel", 128);

        var view = overlay.gameObject.AddComponent<SettingsPanel>();
        Set(view, "save", save);
        Set(view, "sounds", sounds);
        Set(view, "musicSlider", music);
        Set(view, "soundSlider", sound);
        Set(view, "voiceSlider", voice);
        Set(view, "fullscreenButton", fullscreen);
        Set(view, "fullscreenLabel", fullscreen.GetComponentInChildren<TMP_Text>());
        Set(view, "resetButton", reset);
        Set(view, "quitButton", quit);
        Set(view, "backButton", back);
        Set(view, "confirmation", question.gameObject);
        Set(view, "confirmButton", confirm);
        Set(view, "cancelButton", cancel);
        return view;
    }

    private static PixelSlider BuildSlider(string name, RectTransform panel, int y, string text)
    {
        Label(name + " Label", panel, 24, y, 110, 20, text, 16).alignment = TextAlignmentOptions.TopLeft;

        // Invisible area that is easy to hit with the mouse.
        RectTransform area = Element(name, panel, 136, y - 2, 160, 24);
        area.gameObject.AddComponent<Image>().color = Color.clear;
        Picture("Track", area, 0, 8, "UI/slider_track.png", 160, 8);
        Image fill = Picture("Fill", area, 1, 9, "UI/slider_fill.png", 80, 6);
        Image handle = Picture("Handle", area, 74, 4, "UI/slider_handle.png");
        var slider = area.gameObject.AddComponent<PixelSlider>();
        Set(slider, "fill", fill.rectTransform);
        Set(slider, "handle", handle.rectTransform);
        return slider;
    }

    private static void SetUpAudio(GameAudio sounds, SaveSystem save, AudioSource voice, RectTransform buttons)
    {
        AudioClip[] clips = Enum.GetNames(typeof(Sound)).Select(name => Clip(ToFileName(name))).ToArray();
        SetArray(sounds, "sounds", clips);
        Set(sounds, "save", save);
        Set(sounds, "music", Speaker(sounds, null));
        Set(sounds, "water", Speaker(sounds, Clip("water_loop")));
        Set(sounds, "effects", Speaker(sounds, null));
        Set(sounds, "voice", voice);
        Set(sounds, "buttons", buttons);
    }

    private static AudioSource Speaker(GameAudio owner, AudioClip clip)
    {
        var source = owner.gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = true;
        source.clip = clip;
        return source;
    }

    private static AudioClip Clip(string file)
    {
        var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Folder + "Audio/Sfx/" + file + ".wav");
        return clip != null ? clip : throw new ArgumentException("Missing sound: " + file);
    }

    /// <summary>BarAppear becomes bar_appear.</summary>
    private static string ToFileName(string name)
    {
        return string.Concat(name.Select((c, i) => i > 0 && char.IsUpper(c) ? "_" + c : c.ToString())).ToLowerInvariant();
    }

    private static TextPanel BuildTextPanel(string name, RectTransform root, int top, int size)
    {
        Image box = Picture(name, root, 200, top, "UI/panel.png", 240, 40);
        TMP_Text label = Label("Text", box.rectTransform, 0, 8, 240, 24, name, size);
        var panel = box.gameObject.AddComponent<TextPanel>();
        Set(panel, "label", label);
        SetInt(panel, "top", top);
        return panel;
    }

    private static CatchPanel BuildCatchPanel(RectTransform root)
    {
        RectTransform panel = Element("Catch Panel", root, 0, 0, PixelRoot.Width, PixelRoot.Height);
        Image banner = Picture("Banner", panel, 160, 56, "UI/panel.png", 320, 74);
        Stretch(Label("You've Got", banner.rectTransform, 0, 6, 0, 20, "You've got", 16));
        TMP_Text itemLabel = Label("Item Name", banner.rectTransform, 0, 24, 0, 40, "Jay's Kitchen Knife", 32);
        Stretch(itemLabel);

        var view = panel.gameObject.AddComponent<CatchPanel>();
        Set(view, "banner", banner.rectTransform);
        Set(view, "itemLabel", itemLabel);
        Set(view, "readLetterButton", TextButton("Read Letter Button", panel, 192, 318, "Read letter"));
        Set(view, "keepFishingButton", TextButton("Keep Fishing Button", panel, 328, 318, "Keep fishing"));
        return view;
    }

    /// <summary>A dark layer over the scene that also blocks clicks, with a back button in the corner.</summary>
    private static RectTransform BuildOverlay(string name, RectTransform root, out Button back)
    {
        RectTransform overlay = Element(name, root, 0, 0, PixelRoot.Width, PixelRoot.Height);
        var shade = overlay.gameObject.AddComponent<Image>();
        shade.color = new Color(Ink.r, Ink.g, Ink.b, 0.6f);
        back = IconButton("Back Button", overlay, 8, 8, 32, "UI/icon_back.png");
        return overlay;
    }

    private static BookPanel BuildBook(RectTransform root)
    {
        RectTransform overlay = BuildOverlay("Book Panel", root, out Button back);
        Picture("Book", overlay, 32, 18, "UI/book_open.png");
        back.transform.SetAsLastSibling();

        var slots = new BookSlot[Names.Length];
        for (int i = 0; i < slots.Length; i++)
        {
            bool left = i < 9;
            int onPage = left ? i : i - 9;
            slots[i] = BuildSlot(overlay, "Slot " + (i + 1), (left ? 48 : 342) + onPage % 3 * 88, 28 + onPage / 3 * 94);
        }

        TMP_Text counter = Label("Counter", overlay, 342, 224, 248, 40, "7/15", 32);
        TMP_Text selectedName = Label("Selected Name", overlay, 342, 268, 248, 60, "Jay's Kitchen Knife", 16);
        selectedName.textWrappingMode = TextWrappingModes.Normal;

        var book = overlay.gameObject.AddComponent<BookPanel>();
        SetArray(book, "slots", slots);
        Set(book, "counter", counter);
        Set(book, "selectedName", selectedName);
        Set(book, "backButton", back);
        return book;
    }

    private static BookSlot BuildSlot(RectTransform parent, string name, int x, int y)
    {
        Image frame = Picture(name, parent, x, y, "UI/slot.png", 72, 72);
        frame.raycastTarget = true;
        Image item = Picture("Item", frame.rectTransform, 4, 4, "Items/Ben_item.png");
        TMP_Text question = Label("Question Mark", frame.rectTransform, 0, 16, 72, 40, "?", 32);
        question.alpha = 0.5f;
        TMP_Text owner = Label("Name", frame.rectTransform, -8, 72, 88, 20, "Name", 16);

        var slot = frame.gameObject.AddComponent<BookSlot>();
        Set(slot, "frame", frame);
        Set(slot, "item", item);
        Set(slot, "questionMark", question.gameObject);
        Set(slot, "ownerName", owner);
        Set(slot, "normalFrame", Art("UI/slot.png"));
        Set(slot, "selectedFrame", Art("UI/slot_selected.png"));
        return slot;
    }

    private static LetterPanel BuildLetter(RectTransform root)
    {
        RectTransform overlay = BuildOverlay("Letter Panel", root, out Button back);
        Image paper = Picture("Paper", overlay, 120, 14, "UI/paper.png", 400, 332);
        paper.raycastTarget = true;

        // The mask fades its outermost pixels, so it is 2 px wider than the text on both sides.
        RectTransform viewport = Element("Viewport", paper.rectTransform, 14, 12, 372, 264);
        viewport.gameObject.AddComponent<RectMask2D>();
        RectTransform content = Element("Content", viewport, 2, 0, 368, 264);
        TMP_Text title = LetterText("Title", content, 32);
        TMP_Text beside = LetterText("Text Beside Photo", content, 16);
        TMP_Text below = LetterText("Text Below Photo", content, 16);

        RectTransform photoFrame = Element("Photo Frame", content, 251, 1, 118, 118);
        var border = photoFrame.gameObject.AddComponent<Image>();
        border.color = Ink;
        border.raycastTarget = false;
        var photo = Element("Photo", photoFrame, 1, 1, 116, 116).gameObject.AddComponent<RawImage>();
        photo.raycastTarget = false;

        Image track = Picture("Scroll Track", paper.rectTransform, 389, 12, "UI/scroll_track.png", 8, 264);
        Image handle = Picture("Scroll Handle", track.rectTransform, 0, 0, "UI/scroll_handle.png", 8, 60);
        var scroll = paper.gameObject.AddComponent<PixelScroll>();
        Set(scroll, "viewport", viewport);
        Set(scroll, "content", content);
        Set(scroll, "track", track.rectTransform);
        Set(scroll, "handle", handle.rectTransform);

        var view = overlay.gameObject.AddComponent<LetterPanel>();
        Set(view, "viewport", viewport);
        Set(view, "content", content);
        Set(view, "scroll", scroll);
        Set(view, "title", title);
        Set(view, "textBeside", beside);
        Set(view, "textBelow", below);
        Set(view, "photoFrame", photoFrame);
        Set(view, "photo", photo);
        Set(view, "voiceNote", BuildVoiceNote(paper.rectTransform));
        Set(view, "backButton", back);
        return view;
    }

    private static VoiceNote BuildVoiceNote(RectTransform paper)
    {
        RectTransform bar = Element("Voice Note", paper, 16, 284, 368, 32);
        Button button = ButtonBox("Play Button", bar, 0, 0, 32, 32);
        Image icon = Picture("Icon", (RectTransform)button.transform, 8, 7, "UI/icon_play.png");
        Image box = Picture("Waveform Box", bar, 36, 0, "UI/slider_track.png", 332, 32);
        var waveform = Element("Waveform", box.rectTransform, 7, 4, 318, 24).gameObject.AddComponent<Waveform>();
        waveform.color = Hex("#81a5bf");
        waveform.raycastTarget = false;
        SetColor(waveform, "playedColor", Hex("#b5dc84"));

        var source = bar.gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        var voice = bar.gameObject.AddComponent<VoiceNote>();
        Set(voice, "source", source);
        Set(voice, "button", button);
        Set(voice, "icon", icon);
        Set(voice, "playIcon", Art("UI/icon_play.png"));
        Set(voice, "pauseIcon", Art("UI/icon_pause.png"));
        Set(voice, "waveform", waveform);
        return voice;
    }

    /// <summary>Wrapped text that shows exactly what people wrote, without markup or escape codes.</summary>
    private static TMP_Text LetterText(string name, RectTransform parent, int size)
    {
        TMP_Text label = Label(name, parent, 0, 0, 368, 0, name, size);
        label.alignment = TextAlignmentOptions.TopLeft;
        label.textWrappingMode = TextWrappingModes.Normal;
        label.richText = false;
        label.parseCtrlCharacters = false;
        return label;
    }

    private static Button TextButton(string name, RectTransform parent, int x, int y, string text, int width = 120)
    {
        Button button = ButtonBox(name, parent, x, y, width, 28);
        Label("Text", (RectTransform)button.transform, 0, 3, width, 20, text, 16);
        return button;
    }

    private static Button IconButton(string name, RectTransform parent, int x, int y, int size, string icon)
    {
        Button button = ButtonBox(name, parent, x, y, size, size);
        Texture2D texture = Texture(icon);
        Picture("Icon", (RectTransform)button.transform, (size - texture.width) / 2,
            (size - texture.height) / 2 - 1, icon);
        return button;
    }

    private static Button ButtonBox(string name, RectTransform parent, int x, int y, int width, int height)
    {
        Image box = Picture(name, parent, x, y, "UI/button_normal.png", width, height);
        box.raycastTarget = true;
        var button = box.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.SpriteSwap;
        button.spriteState = new SpriteState
        {
            highlightedSprite = Art("UI/button_hover.png"),
            pressedSprite = Art("UI/button_pressed.png"),
        };

        // Without navigation a button never takes keyboard focus, so Space cannot press it.
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        return button;
    }

    private static TMP_Text Label(string name, RectTransform parent, int x, int y, int width, int height,
        string text, int size)
    {
        var label = Element(name, parent, x, y, width, height).gameObject.AddComponent<TextMeshProUGUI>();
        label.font = font;
        label.textStyle = TMP_Style.NormalStyle;
        label.fontSize = size;
        label.text = text;
        label.color = Color.white;
        label.alignment = TextAlignmentOptions.Top;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.raycastTarget = false;
        label.gameObject.AddComponent<PixelText>();
        return label;
    }

    /// <summary>Makes a label follow the width of its parent.</summary>
    private static void Stretch(TMP_Text label)
    {
        RectTransform rect = label.rectTransform;
        rect.anchorMax = new Vector2(1f, 1f);
        rect.sizeDelta = new Vector2(0f, rect.sizeDelta.y);
    }

    private static Image Picture(string name, RectTransform parent, int x, int y, string art,
        int width = 0, int height = 0)
    {
        Sprite sprite = Art(art);
        int w = width > 0 ? width : (int)sprite.rect.width;
        int h = height > 0 ? height : (int)sprite.rect.height;
        var image = Element(name, parent, x, y, w, h).gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.type = sprite.border == Vector4.zero ? Image.Type.Simple : Image.Type.Sliced;
        image.raycastTarget = false;
        return image;
    }

    private static Flipbook Sheet(string name, RectTransform parent, int x, int y, string art, int frameWidth,
        float seconds, bool loop)
    {
        Texture2D texture = Texture(art);
        var image = Element(name, parent, x, y, frameWidth, texture.height).gameObject.AddComponent<RawImage>();
        image.texture = texture;
        image.raycastTarget = false;
        image.uvRect = new Rect(0f, 0f, frameWidth / (float)texture.width, 1f);
        var book = image.gameObject.AddComponent<Flipbook>();
        var data = new SerializedObject(book);
        data.FindProperty("frameWidth").intValue = frameWidth;
        data.FindProperty("frameSeconds").floatValue = seconds;
        data.FindProperty("loop").boolValue = loop;
        data.ApplyModifiedPropertiesWithoutUndo();
        return book;
    }

    /// <summary>Position and size in game pixels from the top left of the parent.</summary>
    private static RectTransform Element(string name, RectTransform parent, int x, int y, int width, int height)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(x, -y);
        rect.sizeDelta = new Vector2(width, height);
        return rect;
    }

    private static Sprite Art(string file)
    {
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Folder + "Art/" + file);
        return sprite != null ? sprite : throw new ArgumentException("Missing art: " + file);
    }

    private static Texture2D Texture(string file)
    {
        return AssetDatabase.LoadAssetAtPath<Texture2D>(Folder + "Art/" + file);
    }

    private static void Set(UnityEngine.Object target, string field, UnityEngine.Object value)
    {
        if (value == null)
        {
            throw new ArgumentNullException(field, "Nothing to assign on " + target.name);
        }

        var data = new SerializedObject(target);
        data.FindProperty(field).objectReferenceValue = value;
        data.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetArray(UnityEngine.Object target, string field, UnityEngine.Object[] values)
    {
        var data = new SerializedObject(target);
        SerializedProperty list = data.FindProperty(field);
        list.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++)
        {
            list.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }

        data.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetColor(UnityEngine.Object target, string field, Color value)
    {
        var data = new SerializedObject(target);
        data.FindProperty(field).colorValue = value;
        data.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetInt(UnityEngine.Object target, string field, int value)
    {
        var data = new SerializedObject(target);
        data.FindProperty(field).intValue = value;
        data.ApplyModifiedPropertiesWithoutUndo();
    }

    private static Color Hex(string html)
    {
        ColorUtility.TryParseHtmlString(html, out Color color);
        return color;
    }
}
