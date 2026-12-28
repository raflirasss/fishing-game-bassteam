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
        AssetDatabase.SaveAssets();
        return "Built " + ScenePath + " with " + roster.people.Length + " people, font line height "
            + font.faceInfo.lineHeight + ", glyphs " + font.characterTable.Count;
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

        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

        var canvasObject = new GameObject("Canvas", typeof(Canvas), typeof(GraphicRaycaster), typeof(PixelRoot));
        canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

        var root = new GameObject("Root 640x360", typeof(RectTransform), typeof(RectMask2D))
            .GetComponent<RectTransform>();
        root.SetParent(canvasObject.transform, false);
        root.anchorMin = root.anchorMax = root.pivot = Vector2.zero;
        root.sizeDelta = new Vector2(PixelRoot.Width, PixelRoot.Height);
        Set(canvasObject.GetComponent<PixelRoot>(), "root", root);

        // World, back to front.
        Picture("Background", root, 0, 0, "bg-bass.png");
        Picture("Bass Shadow", root, 283, 293, "Fishing/shadow.png");
        Flipbook splash = Sheet("Splash", root, 424, 202, "Fishing/splash.png", 48, 0.09f, false);

        FishingLine line = Element("Fishing Line", root, 0, 0, PixelRoot.Width, PixelRoot.Height)
            .gameObject.AddComponent<FishingLine>();
        line.color = Hex("#ededed");
        line.raycastTarget = false;

        Image rod = Picture("Rod", root, 337, 183, "Fishing/rod.png");
        Image bobber = Picture("Bobber", root, 442, 226, "Fishing/bobber.png");
        Flipbook bass = Sheet("Bass", root, 270, 200, "Bass/bass_idle_back.png", 100, 0.33f, true);
        Image alert = Picture("Alert", root, 440, 194, "Fishing/alert.png");
        Image item = Picture("Caught Item", root, 283, 138, "Items/Ben_item.png");

        // UI.
        TimingBarView bar = BuildBar(root);
        TextPanel prompt = BuildTextPanel("Cast Prompt", root, 36, 32);
        TextPanel hint = BuildTextPanel("First Time Hint", root, 60, 16);
        TextPanel message = BuildTextPanel("Message", root, 60, 32);
        CatchPanel catchPanel = BuildCatchPanel(root);
        IconButton("Settings Button", root, 600, 8, 32, "UI/icon_gear.png");
        IconButton("Book Button", root, 592, 312, 40, "UI/icon_book.png");

        var game = new GameObject("Fishing Game").AddComponent<FishingGame>();
        Set(game, "tuning", tuning);
        Set(game, "roster", roster);
        Set(game, "bass", bass);
        Set(game, "idleBack", Texture("Bass/bass_idle_back.png"));
        Set(game, "fishBack", Texture("Bass/bass_fish_back.png"));
        Set(game, "holdFront", Texture("Bass/bass_hold_front.png"));
        Set(game, "rod", rod.gameObject);
        Set(game, "line", line);
        Set(game, "bobber", bobber.rectTransform);
        Set(game, "splash", splash);
        Set(game, "alert", alert.rectTransform);
        Set(game, "item", item);
        Set(game, "barView", bar);
        Set(game, "prompt", prompt);
        Set(game, "hint", hint);
        Set(game, "message", message);
        Set(game, "catchPanel", catchPanel);

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
    }

    private static TimingBarView BuildBar(RectTransform root)
    {
        Image frame = Picture("Timing Bar", root, 170, 24, "UI/bar_frame.png", 300, 24);
        Image zone = Picture("Zone", frame.rectTransform, 100, 4, "UI/bar_zone.png", 76, 16);
        Image marker = Picture("Marker", frame.rectTransform, 1, -4, "UI/bar_marker.png");
        var view = frame.gameObject.AddComponent<TimingBarView>();
        Set(view, "zone", zone.rectTransform);
        Set(view, "marker", marker.rectTransform);
        return view;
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

    private static Button TextButton(string name, RectTransform parent, int x, int y, string text)
    {
        Button button = ButtonBox(name, parent, x, y, 120, 28);
        Label("Text", (RectTransform)button.transform, 0, 3, 120, 20, text, 16);
        return button;
    }

    private static void IconButton(string name, RectTransform parent, int x, int y, int size, string icon)
    {
        Button button = ButtonBox(name, parent, x, y, size, size);
        Texture2D texture = Texture(icon);
        Picture("Icon", (RectTransform)button.transform, (size - texture.width) / 2,
            (size - texture.height) / 2 - 1, icon);

        // Book and settings open in later stages.
        button.interactable = false;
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
