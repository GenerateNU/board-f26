using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneFader : MonoBehaviour
{
    public static float FadeOutSeconds = 0.4f;
    public static float FadeInSeconds = 0.4f;

    private static SceneFader _instance;

    private CanvasGroup _group;
    private bool _busy;

    public static bool IsFading => _instance != null && _instance._busy;

    //load a fading black screen
    public static void LoadScene(string sceneName)
    {
        GetOrCreate().StartFade(sceneName);
    }

    private static SceneFader GetOrCreate()
    {
        if (_instance != null) return _instance;

        var go = new GameObject("SceneFader");
        DontDestroyOnLoad(go);
        _instance = go.AddComponent<SceneFader>();
        _instance.BuildOverlay();
        return _instance;
    }

    private void BuildOverlay()
    {
        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32000; // above every other UI, including the end screen
        gameObject.AddComponent<GraphicRaycaster>();

        _group = gameObject.AddComponent<CanvasGroup>();
        _group.alpha = 0f;
        _group.blocksRaycasts = false;

        var imageGo = new GameObject("Black");
        imageGo.transform.SetParent(transform, false);
        var image = imageGo.AddComponent<Image>();
        image.color = Color.black;

        var rect = image.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private void StartFade(string sceneName)
    {
        if (_busy)
        {
            Debug.Log($"SceneFader: already loading a scene, ignored request for {sceneName}.");
            return;
        }
        StartCoroutine(FadeAndLoad(sceneName));
    }

    private IEnumerator FadeAndLoad(string sceneName)
    {
        _busy = true;
        _group.blocksRaycasts = true; // no clicks/taps get through while fading

        yield return Fade(0f, 1f, FadeOutSeconds);

        AsyncOperation load = SceneManager.LoadSceneAsync(sceneName);
        if (load == null)
        {
            Debug.LogError($"SceneFader: couldn't load '{sceneName}'. Is it in Build Settings?");
        }
        else
        {
            while (!load.isDone) yield return null;
        }

        yield return null; // let the new scene run its first frame behind the black screen
        yield return Fade(1f, 0f, FadeInSeconds);

        _group.blocksRaycasts = false;
        _busy = false;
    }

    private IEnumerator Fade(float from, float to, float seconds)
    {
        if (seconds <= 0f)
        {
            _group.alpha = to;
            yield break;
        }

        for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
        {
            _group.alpha = Mathf.Lerp(from, to, t / seconds);
            yield return null;
        }
        _group.alpha = to;
    }
}