using CubeFight.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CubeFight.UI
{
  public class MainMenuUI : MonoBehaviour
  {
    const string GameTitle = "CubeFight";
    static readonly Color TitleColor = new Color(0.35f, 0.85f, 1f);
    static readonly Color TitleShadowColor = new Color(0.05f, 0.12f, 0.22f, 0.85f);
    static readonly Color SubtitleColor = new Color(0.75f, 0.82f, 0.9f);

    [SerializeField] GameObject mainPanel;
    [SerializeField] GameObject customizePanel;
    [SerializeField] Text titleText;
    [SerializeField] Text titleShadowText;
    [SerializeField] Text subtitleText;

    void Awake()
    {
      EnsureTitle();
      WireButtons();
    }

    void Start()
    {
      GameSession.LoadColorsFromPrefs();
      EnsureTitle();
      ShowMain();
    }

    void EnsureTitle()
    {
      Transform panel = mainPanel != null ? mainPanel.transform : transform;

      if (titleText == null)
        titleText = FindChildText(panel, "Title");

      if (titleShadowText == null)
        titleShadowText = FindChildText(panel, "TitleShadow");

      if (subtitleText == null)
        subtitleText = FindChildText(panel, "Subtitle");

      if (titleText == null)
        titleText = CreateMenuTitle(panel);

      ApplyTitleStyle(titleText, false);
      ApplyTitleStyle(titleShadowText, true);

      if (subtitleText != null)
      {
        subtitleText.text = "Arena de cubos";
        ApplySubtitleStyle(subtitleText);
      }

      if (titleShadowText != null && titleText != null)
        titleShadowText.transform.SetSiblingIndex(titleText.transform.GetSiblingIndex());
    }

    static Text FindChildText(Transform root, string childName)
    {
      if (root == null)
        return null;

      Transform child = root.Find(childName);
      if (child == null)
      {
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
        {
          if (t.name == childName)
          {
            child = t;
            break;
          }
        }
      }

      return child != null ? child.GetComponent<Text>() : null;
    }

    void ApplyTitleStyle(Text text, bool isShadow)
    {
      if (text == null)
        return;

      text.text = GameTitle;
      text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
      text.fontSize = 80;
      text.fontStyle = FontStyle.Bold;
      text.alignment = TextAnchor.MiddleCenter;
      text.horizontalOverflow = HorizontalWrapMode.Overflow;
      text.verticalOverflow = VerticalWrapMode.Overflow;
      text.color = isShadow ? TitleShadowColor : TitleColor;
      text.raycastTarget = false;

      RectTransform rt = text.GetComponent<RectTransform>();
      rt.anchorMin = new Vector2(0.5f, 1f);
      rt.anchorMax = new Vector2(0.5f, 1f);
      rt.pivot = new Vector2(0.5f, 1f);
      rt.sizeDelta = new Vector2(920f, 130f);
      rt.anchoredPosition = isShadow ? new Vector2(5f, -28f) : new Vector2(0f, -24f);
    }

    void ApplySubtitleStyle(Text text)
    {
      text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
      text.fontSize = 24;
      text.alignment = TextAnchor.MiddleCenter;
      text.horizontalOverflow = HorizontalWrapMode.Overflow;
      text.verticalOverflow = VerticalWrapMode.Overflow;
      text.color = SubtitleColor;
      text.raycastTarget = false;

      RectTransform rt = text.GetComponent<RectTransform>();
      rt.anchorMin = new Vector2(0.5f, 1f);
      rt.anchorMax = new Vector2(0.5f, 1f);
      rt.pivot = new Vector2(0.5f, 1f);
      rt.sizeDelta = new Vector2(600f, 50f);
      rt.anchoredPosition = new Vector2(0f, -155f);
    }

    Text CreateMenuTitle(Transform panel)
    {
      if (panel == null)
        return null;

      GameObject shadowGo = new GameObject("TitleShadow", typeof(RectTransform), typeof(Text));
      shadowGo.transform.SetParent(panel, false);
      titleShadowText = shadowGo.GetComponent<Text>();

      GameObject titleGo = new GameObject("Title", typeof(RectTransform), typeof(Text));
      titleGo.transform.SetParent(panel, false);
      Text title = titleGo.GetComponent<Text>();

      GameObject subGo = new GameObject("Subtitle", typeof(RectTransform), typeof(Text));
      subGo.transform.SetParent(panel, false);
      subtitleText = subGo.GetComponent<Text>();

      return title;
    }

    void WireButtons()
    {
      UIButtonWireHelper.Wire(transform, "BtnSingle", PlaySingleplayer);
      UIButtonWireHelper.Wire(transform, "BtnLocal", PlayLocalMultiplayer);
      UIButtonWireHelper.Wire(transform, "BtnSurvival", PlaySurvival);
      UIButtonWireHelper.Wire(transform, "BtnColors", ShowCustomize);
      UIButtonWireHelper.Wire(transform, "BtnQuit", QuitGame);

      ColorPickerUI picker = GetComponentInChildren<ColorPickerUI>(true);
      if (picker != null)
      {
        UIButtonWireHelper.Wire(transform, "BtnP1", picker.NextPlayer1Color);
        UIButtonWireHelper.Wire(transform, "BtnP2", picker.NextPlayer2Color);
        UIButtonWireHelper.Wire(transform, "BtnBack", () =>
        {
          picker.SaveAndBack();
          ShowMain();
        });
      }
    }

    public void ShowMain()
    {
      if (mainPanel != null) mainPanel.SetActive(true);
      if (customizePanel != null) customizePanel.SetActive(false);
      EnsureTitle();
    }

    public void ShowCustomize()
    {
      if (mainPanel != null) mainPanel.SetActive(false);
      if (customizePanel != null) customizePanel.SetActive(true);
    }

    public void PlaySingleplayer()
    {
      GameSession.Mode = GameMode.Singleplayer;
      LoadArena();
    }

    public void PlayLocalMultiplayer()
    {
      GameSession.Mode = GameMode.LocalMultiplayer;
      LoadArena();
    }

    public void PlaySurvival()
    {
      GameSession.Mode = GameMode.Survival;
      LoadArena();
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
      UnityEditor.EditorApplication.isPlaying = false;
#else
      Application.Quit();
#endif
    }

    void LoadArena()
    {
      if (SceneLoader.Instance != null)
        SceneLoader.Instance.LoadScene(SceneNames.GameArena);
      else
        UnityEngine.SceneManagement.SceneManager.LoadScene(SceneNames.GameArena);
    }
  }
}
