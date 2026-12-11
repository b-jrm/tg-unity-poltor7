using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

namespace POLTOR7
{
    public class MainMenuController : MonoBehaviour
    {
        private const string SensitivityKey = "POLTOR7_Sensitivity";
        private const string DifficultyKey = "POLTOR7_Difficulty";

        [Header("Scene")]
        [SerializeField] private string firstLevelScene = "Level1_ElFondo";

        [Header("Audio Mixer")]
        [Tooltip("Assign the AudioMixer asset that exposes Master, Music, SFX and Voice.")]
        [SerializeField] private AudioMixer audioMixer;
        [SerializeField] private string masterParameter = "Master";
        [SerializeField] private string musicParameter = "Music";
        [SerializeField] private string sfxParameter = "SFX";
        [SerializeField] private string voiceParameter = "Voice";

        [Header("Options UI")]
        [SerializeField] private GameObject optionsPanel;
        [SerializeField] private Slider masterSlider;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private Slider voiceSlider;
        [SerializeField] private Slider sensitivitySlider;
        [SerializeField] private TMP_Dropdown difficultyDropdown;

        public float Sensitivity => PlayerPrefs.GetFloat(SensitivityKey, 1f);
        public int Difficulty => PlayerPrefs.GetInt(DifficultyKey, 1);

        private void Start()
        {
            LoadOptions();
        }

        public void ContinueGame()
        {
            // TODO: connect this action to your save/load system.
            SceneManager.LoadScene(firstLevelScene);
        }

        public void NewGame()
        {
            // TODO: reset saved progress here when the save system is connected.
            SceneManager.LoadScene(firstLevelScene);
        }

        public void OpenOptions()
        {
            if (optionsPanel != null) optionsPanel.SetActive(true);
        }

        public void CloseOptions()
        {
            SaveOptions();
            if (optionsPanel != null) optionsPanel.SetActive(false);
        }

        public void SetMasterVolume(float value) => SetMixerVolume(masterParameter, value);
        public void SetMusicVolume(float value) => SetMixerVolume(musicParameter, value);
        public void SetSfxVolume(float value) => SetMixerVolume(sfxParameter, value);
        public void SetVoiceVolume(float value) => SetMixerVolume(voiceParameter, value);

        public void SetSensitivity(float value)
        {
            PlayerPrefs.SetFloat(SensitivityKey, value);
            PlayerPrefs.Save();
        }

        public void SetDifficulty(int value)
        {
            PlayerPrefs.SetInt(DifficultyKey, value);
            PlayerPrefs.Save();
        }

        public void QuitGame()
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }

        private void LoadOptions()
        {
            SetSlider(masterSlider, GetMixerVolume(masterParameter, 1f));
            SetSlider(musicSlider, GetMixerVolume(musicParameter, 1f));
            SetSlider(sfxSlider, GetMixerVolume(sfxParameter, 1f));
            SetSlider(voiceSlider, GetMixerVolume(voiceParameter, 1f));

            if (sensitivitySlider != null)
            {
                sensitivitySlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(SensitivityKey, 1f));
                sensitivitySlider.onValueChanged.AddListener(SetSensitivity);
            }

            if (difficultyDropdown != null)
            {
                difficultyDropdown.SetValueWithoutNotify(Mathf.Clamp(PlayerPrefs.GetInt(DifficultyKey, 1), 0, 2));
                difficultyDropdown.onValueChanged.AddListener(SetDifficulty);
            }
        }

        private void SetSlider(Slider slider, float value)
        {
            if (slider == null) return;
            slider.SetValueWithoutNotify(value);
        }

        private float GetMixerVolume(string parameter, float fallback)
        {
            if (audioMixer != null && audioMixer.GetFloat(parameter, out float db))
                return Mathf.Clamp01(Mathf.Pow(10f, db / 20f));
            return fallback;
        }

        private void SetMixerVolume(string parameter, float value)
        {
            if (audioMixer == null) return;
            float db = value <= 0.0001f ? -80f : Mathf.Log10(value) * 20f;
            audioMixer.SetFloat(parameter, db);
        }

        private void SaveOptions()
        {
            if (sensitivitySlider != null)
                PlayerPrefs.SetFloat(SensitivityKey, sensitivitySlider.value);
            if (difficultyDropdown != null)
                PlayerPrefs.SetInt(DifficultyKey, difficultyDropdown.value);
            PlayerPrefs.Save();
        }
    }
}
