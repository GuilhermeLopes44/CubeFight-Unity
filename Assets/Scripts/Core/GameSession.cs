using UnityEngine;

namespace CubeFight.Core
{
  public static class GameSession
  {
    public static GameMode Mode { get; set; } = GameMode.Singleplayer;
    public static Color Player1Color { get; set; } = new Color(0.2f, 0.6f, 1f);
    public static Color Player2Color { get; set; } = new Color(1f, 0.3f, 0.3f);

    public static void LoadColorsFromPrefs()
    {
      if (PlayerPrefs.HasKey(GameConstants.PrefsP1Color))
        Player1Color = IntToColor(PlayerPrefs.GetInt(GameConstants.PrefsP1Color));
      if (PlayerPrefs.HasKey(GameConstants.PrefsP2Color))
        Player2Color = IntToColor(PlayerPrefs.GetInt(GameConstants.PrefsP2Color));
    }

    public static void SaveColorsToPrefs()
    {
      PlayerPrefs.SetInt(GameConstants.PrefsP1Color, ColorToInt(Player1Color));
      PlayerPrefs.SetInt(GameConstants.PrefsP2Color, ColorToInt(Player2Color));
      PlayerPrefs.Save();
    }

    public static int GetHighScore()
    {
      return PlayerPrefs.GetInt(GameConstants.PrefsHighScore, 0);
    }

    public static void TrySaveHighScore(int score)
    {
      if (score > GetHighScore())
      {
        PlayerPrefs.SetInt(GameConstants.PrefsHighScore, score);
        PlayerPrefs.Save();
      }
    }

    static int ColorToInt(Color c)
    {
      Color32 c32 = c;
      return (c32.r << 16) | (c32.g << 8) | c32.b;
    }

    static Color IntToColor(int value)
    {
      return new Color32(
        (byte)((value >> 16) & 0xFF),
        (byte)((value >> 8) & 0xFF),
        (byte)(value & 0xFF),
        255
      );
    }
  }
}
