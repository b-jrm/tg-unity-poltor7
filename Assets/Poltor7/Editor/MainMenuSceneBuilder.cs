using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

namespace POLTOR7.EditorTools
{
    public static class MainMenuSceneBuilder
    {
        private const string OutputFolder = "Assets/Scenes";
        private const string OutputScene = OutputFolder + "/MainMenu.unity";

        [MenuItem("POLTOR7/Crear menu principal")]
        public static void Build()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
                AssetDatabase.CreateFolder("Assets", "Scenes");
            if (!AssetDatabase.IsValidFolder(OutputFolder))
                AssetDatabase.CreateFolder("Assets", "Scenes");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            var canvasGO = new GameObject("MainMenuCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGO.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGO.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            var background = CreateUIObject("Background", canvasGO.transform, typeof(Image));
            Stretch(background.GetComponent<RectTransform>());
            background.GetComponent<Image>().color = new Color(0.025f, 0.04f, 0.07f, 1f);

            var title = CreateText("Title", canvasGO.transform, "Scenes", 104, new Color(0.25f, 0.8f, 1f));
            SetAnchors(title.rectTransform, new Vector2(0.1f, 0.78f), new Vector2(0.9f, 0.94f));
            title.fontStyle = FontStyles.Bold;

            var subtitle = CreateText("Subtitle", canvasGO.transform, "UNA AVENTURA DE SUPERVIVENCIA", 25, new Color(0.72f, 0.82f, 0.9f));
            SetAnchors(subtitle.rectTransform, new Vector2(0.15f, 0.72f), new Vector2(0.85f, 0.79f));

            var controllerGO = new GameObject("MainMenuController");
            var controller = controllerGO.AddComponent<global::POLTOR7.MainMenuController>();

            var optionsPanel = CreateUIObject("OptionsPanel", canvasGO.transform, typeof(Image));
            SetAnchors(optionsPanel.GetComponent<RectTransform>(), new Vector2(0.25f, 0.12f), new Vector2(0.75f, 0.88f));
            optionsPanel.GetComponent<Image>().color = new Color(0.055f, 0.085f, 0.13f, 0.99f);
            optionsPanel.SetActive(false);

            CreateOptionsUI(optionsPanel.transform, controller);

            var continueButton = CreateButton("Continuar", canvasGO.transform, 0.60f);
            var newButton = CreateButton("Nueva partida", canvasGO.transform, 0.49f);
            var optionsButton = CreateButton("Opciones", canvasGO.transform, 0.38f);
            var quitButton = CreateButton("Salir", canvasGO.transform, 0.27f);

            continueButton.onClick.AddListener(controller.ContinueGame);
            newButton.onClick.AddListener(controller.NewGame);
            optionsButton.onClick.AddListener(controller.OpenOptions);
            quitButton.onClick.AddListener(controller.QuitGame);

            var so = new SerializedObject(controller);
            so.FindProperty("optionsPanel").objectReferenceValue = optionsPanel;
            so.ApplyModifiedPropertiesWithoutUndo();

            Selection.activeGameObject = canvasGO;
            EditorSceneManager.SaveScene(scene, OutputScene);
            AssetDatabase.Refresh();
            Debug.Log("POLTOR7: escena creada en " + OutputScene + ". Asigna el AudioMixer en MainMenuController.");
        }

        private static void CreateOptionsUI(Transform parent, global::POLTOR7.MainMenuController controller)
        {
            var heading = CreateText("OptionsTitle", parent, "OPCIONES", 42, Color.white);
            SetAnchors(heading.rectTransform, new Vector2(0.05f, 0.88f), new Vector2(0.95f, 0.98f));

            var master = CreateOptionSlider(parent, "Volumen general (Master)", 0.80f);
            var music = CreateOptionSlider(parent, "Música (Music)", 0.70f);
            var sfx = CreateOptionSlider(parent, "Efectos (SFX)", 0.60f);
            var voice = CreateOptionSlider(parent, "Voces (Voice)", 0.50f);
            var sensitivity = CreateOptionSlider(parent, "Sensibilidad", 0.37f, 0.1f, 5f, 1f);

            var difficultyLabel = CreateText("DifficultyLabel", parent, "Dificultad", 24, Color.white);
            SetAnchors(difficultyLabel.rectTransform, new Vector2(0.08f, 0.22f), new Vector2(0.40f, 0.30f));

            var dropdownGO = CreateUIObject("DifficultyDropdown", parent, typeof(Image), typeof(TMP_Dropdown));
            var dropdownRect = dropdownGO.GetComponent<RectTransform>();
            SetAnchors(dropdownRect, new Vector2(0.48f, 0.215f), new Vector2(0.90f, 0.30f));
            dropdownGO.GetComponent<Image>().color = new Color(0.12f, 0.20f, 0.29f);
            var dropdown = dropdownGO.GetComponent<TMP_Dropdown>();
            dropdown.options.Clear();
            dropdown.options.Add(new TMP_Dropdown.OptionData("Fácil"));
            dropdown.options.Add(new TMP_Dropdown.OptionData("Normal"));
            dropdown.options.Add(new TMP_Dropdown.OptionData("Difícil"));
            dropdown.value = 1;

            var close = CreateButton("Guardar y volver", parent, 0.10f, new Vector2(390, 65));
            close.onClick.AddListener(controller.CloseOptions);

            var so = new SerializedObject(controller);
            so.FindProperty("masterSlider").objectReferenceValue = master;
            so.FindProperty("musicSlider").objectReferenceValue = music;
            so.FindProperty("sfxSlider").objectReferenceValue = sfx;
            so.FindProperty("voiceSlider").objectReferenceValue = voice;
            so.FindProperty("sensitivitySlider").objectReferenceValue = sensitivity;
            so.FindProperty("difficultyDropdown").objectReferenceValue = dropdown;
            so.ApplyModifiedPropertiesWithoutUndo();

            master.onValueChanged.AddListener(controller.SetMasterVolume);
            music.onValueChanged.AddListener(controller.SetMusicVolume);
            sfx.onValueChanged.AddListener(controller.SetSfxVolume);
            voice.onValueChanged.AddListener(controller.SetVoiceVolume);
            sensitivity.onValueChanged.AddListener(controller.SetSensitivity);
            dropdown.onValueChanged.AddListener(controller.SetDifficulty);
        }

        private static Slider CreateOptionSlider(Transform parent, string label, float y, float min = 0f, float max = 1f, float initial = 1f)
        {
            var labelText = CreateText("Label_" + label, parent, label, 22, Color.white);
            SetAnchors(labelText.rectTransform, new Vector2(0.08f, y - 0.015f), new Vector2(0.43f, y + 0.065f));
            var go = CreateUIObject("Slider_" + label, parent, typeof(Slider));
            var rect = go.GetComponent<RectTransform>();
            SetAnchors(rect, new Vector2(0.48f, y), new Vector2(0.90f, y + 0.045f));

            var background = CreateUIObject("Background", go.transform, typeof(Image));
            Stretch(background.GetComponent<RectTransform>());
            background.GetComponent<Image>().color = new Color(0.12f, 0.17f, 0.23f);

            var fillArea = CreateUIObject("Fill Area", go.transform);
            var fillRect = fillArea.AddComponent<RectTransform>();
            fillRect.anchorMin = new Vector2(0, 0.25f);
            fillRect.anchorMax = new Vector2(1, 0.75f);
            fillRect.offsetMin = new Vector2(5, 0);
            fillRect.offsetMax = new Vector2(-5, 0);
            var fill = CreateUIObject("Fill", fillArea.transform, typeof(Image));
            Stretch(fill.GetComponent<RectTransform>());
            fill.GetComponent<Image>().color = new Color(0.12f, 0.68f, 0.9f);

            var handleArea = CreateUIObject("Handle Slide Area", go.transform);
            var handleAreaRect = handleArea.AddComponent<RectTransform>();
            Stretch(handleAreaRect);
            handleAreaRect.offsetMin = new Vector2(10, 0);
            handleAreaRect.offsetMax = new Vector2(-10, 0);
            var handle = CreateUIObject("Handle", handleArea.transform, typeof(Image));
            var handleRect = handle.GetComponent<RectTransform>();
            handleRect.sizeDelta = new Vector2(22, 30);
            handle.GetComponent<Image>().color = Color.white;

            var slider = go.GetComponent<Slider>();
            slider.fillRect = fill.GetComponent<RectTransform>();
            slider.handleRect = handleRect;
            slider.targetGraphic = handle.GetComponent<Image>();
            slider.minValue = min;
            slider.maxValue = max;
            slider.value = initial;
            return slider;
        }

        private static Button CreateButton(string label, Transform parent, float y, Vector2? customSize = null)
        {
            var go = CreateUIObject("Button_" + label.Replace(" ", ""), parent, typeof(Image), typeof(Button));
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, y);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = customSize ?? new Vector2(460, 76);
            var image = go.GetComponent<Image>();
            image.color = new Color(0.08f, 0.34f, 0.52f, 1f);
            var button = go.GetComponent<Button>();
            button.targetGraphic = image;
            var colors = button.colors;
            colors.normalColor = new Color(0.08f, 0.34f, 0.52f);
            colors.highlightedColor = new Color(0.12f, 0.52f, 0.72f);
            colors.pressedColor = new Color(0.04f, 0.22f, 0.35f);
            button.colors = colors;
            var text = CreateText("Label", go.transform, label, 28, Color.white);
            Stretch(text.rectTransform);
            text.fontStyle = FontStyles.Bold;
            return button;
        }

        private static TextMeshProUGUI CreateText(string name, Transform parent, string value, float size, Color color)
        {
            var go = CreateUIObject(name, parent, typeof(TextMeshProUGUI));
            var text = go.GetComponent<TextMeshProUGUI>();
            text.text = value;
            text.fontSize = size;
            text.alignment = TextAlignmentOptions.Center;
            text.color = color;
            return text;
        }

        private static GameObject CreateUIObject(string name, Transform parent, params System.Type[] components)
        {
            var go = new GameObject(name, components);
            go.transform.SetParent(parent, false);
            return go;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void SetAnchors(RectTransform rect, Vector2 min, Vector2 max)
        {
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
