using CubeFight.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CubeFight.UI
{
  public class ColorPickerUI : MonoBehaviour
  {
    [SerializeField] Image player1Preview;
    [SerializeField] Image player2Preview;
    [SerializeField] Text highScoreText;

    static readonly Color[] Palette =
    {
      new Color(0.2f, 0.6f, 1f),
      new Color(1f, 0.3f, 0.3f),
      new Color(0.3f, 1f, 0.4f),
      new Color(1f, 0.85f, 0.2f),
      new Color(0.8f, 0.3f, 1f),
      new Color(1f, 0.5f, 0.1f),
      new Color(0.2f, 0.9f, 0.9f),
      new Color(0.9f, 0.9f, 0.9f)
    };

    int p1Index;
    int p2Index;

    void OnEnable()
    {
      GameSession.LoadColorsFromPrefs();
      p1Index = FindClosestIndex(GameSession.Player1Color);
      p2Index = FindClosestIndex(GameSession.Player2Color);
      Refresh();
    }

    public void NextPlayer1Color()
    {
      p1Index = (p1Index + 1) % Palette.Length;
      GameSession.Player1Color = Palette[p1Index];
      Refresh();
    }

    public void NextPlayer2Color()
    {
      p2Index = (p2Index + 1) % Palette.Length;
      GameSession.Player2Color = Palette[p2Index];
      Refresh();
    }

    public void SaveAndBack()
    {
      GameSession.SaveColorsToPrefs();
    }

    void Refresh()
    {
      if (player1Preview != null) player1Preview.color = GameSession.Player1Color;
      if (player2Preview != null) player2Preview.color = GameSession.Player2Color;
      if (highScoreText != null)
        highScoreText.text = "Recorde: " + GameSession.GetHighScore();
    }

    int FindClosestIndex(Color c)
    {
      int best = 0;
      float bestDist = float.MaxValue;
      for (int i = 0; i < Palette.Length; i++)
      {
        float d = Vector3.Distance(new Vector3(c.r, c.g, c.b), new Vector3(Palette[i].r, Palette[i].g, Palette[i].b));
        if (d < bestDist)
        {
          bestDist = d;
          best = i;
        }
      }
      return best;
    }
  }
}
