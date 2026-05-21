using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CubeFight.Core
{
  public class SceneLoader : MonoBehaviour
  {
    public static SceneLoader Instance { get; private set; }

    [SerializeField] float fadeDuration = 0.4f;
    [SerializeField] CanvasGroup fadePanel;

    bool isLoading;

    void Awake()
    {
      if (Instance != null && Instance != this)
      {
        Destroy(gameObject);
        return;
      }
      Instance = this;
      if (Application.isPlaying)
        DontDestroyOnLoad(gameObject);
      if (fadePanel != null)
        fadePanel.alpha = 0f;
    }

    public void LoadScene(string sceneName)
    {
      if (!isLoading)
        StartCoroutine(LoadRoutine(sceneName));
    }

    IEnumerator LoadRoutine(string sceneName)
    {
      isLoading = true;
      yield return Fade(1f);
      SceneManager.LoadScene(sceneName);
      yield return null;
      yield return Fade(0f);
      isLoading = false;
    }

    IEnumerator Fade(float target)
    {
      if (fadePanel == null)
        yield break;

      float start = fadePanel.alpha;
      float t = 0f;
      while (t < fadeDuration)
      {
        t += Time.unscaledDeltaTime;
        fadePanel.alpha = Mathf.Lerp(start, target, t / fadeDuration);
        yield return null;
      }
      fadePanel.alpha = target;
    }
  }
}
