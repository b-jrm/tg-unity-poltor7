using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Transición de escena con fundido a negro.
/// Se crea sola al iniciar el juego (no necesita estar en la escena).
/// Uso: SceneFader.Instance.FadeAndLoad("NombreEscena");
/// </summary>
public class SceneFader : MonoBehaviour
{
    private static SceneFader instance;

    public static SceneFader Instance
    {
        get
        {
            if (instance == null) Create();
            return instance;
        }
    }

    [SerializeField] private float fadeOutTime = 1.0f;
    [SerializeField] private float holdTime = 0.35f;   // pausa en negro entre escenas
    [SerializeField] private float fadeInTime = 1.0f;
    [SerializeField] private Color fadeColor = Color.black;

    private CanvasGroup group;
    private bool busy;

    public bool IsBusy => busy;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Create()
    {
        if (instance != null) return;

        var go = new GameObject("SceneFader");
        instance = go.AddComponent<SceneFader>();
        DontDestroyOnLoad(go);

        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999; // por encima de todo el HUD

        instance.group = go.AddComponent<CanvasGroup>();
        instance.group.alpha = 0f;
        instance.group.blocksRaycasts = false;
        instance.group.interactable = false;

        var imgGO = new GameObject("Fade", typeof(RectTransform), typeof(Image));
        imgGO.transform.SetParent(go.transform, false);
        var rt = (RectTransform)imgGO.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        var img = imgGO.GetComponent<Image>();
        img.color = instance.fadeColor;
        img.raycastTarget = false;
    }

    public void FadeAndLoad(string sceneName)
    {
        if (busy) return;

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"SceneFader: la escena '{sceneName}' no está en el Build Profile.");
            return;
        }

        Debug.Log($"SceneFader: iniciando fundido hacia '{sceneName}'.");
        StartCoroutine(Routine(sceneName));
    }

    private IEnumerator Routine(string sceneName)
    {
        busy = true;
        group.blocksRaycasts = true;

        yield return Fade(0f, 1f, fadeOutTime);

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        while (!op.isDone) yield return null;

        // Mantiene negro mientras la nueva escena termina de iniciar.
        yield return new WaitForSecondsRealtime(holdTime);

        yield return Fade(1f, 0f, fadeInTime);

        group.blocksRaycasts = false;
        busy = false;
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        float t = 0f;
        group.alpha = from;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            group.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(t / duration));
            yield return null;
        }
        group.alpha = to;
    }
}