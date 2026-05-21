using System.Collections.Generic;
using CubeFight.Core;
using UnityEngine;

namespace CubeFight.Utilities
{
  public struct PlatformData
  {
    public Vector2 Center;
    public Vector2 Size;
    public float TopY => Center.y + Size.y * 0.5f;
    public float LeftX => Center.x - Size.x * 0.5f;
    public float RightX => Center.x + Size.x * 0.5f;

    public bool ContainsX(float x)
    {
      return x >= LeftX && x <= RightX;
    }
  }

  public static class PlatformRegistry
  {
    static readonly List<PlatformData> platforms = new List<PlatformData>();

    public static IReadOnlyList<PlatformData> All => platforms;

    public static void Clear() => platforms.Clear();

    public static void Register(Vector2 center, Vector2 size)
    {
      platforms.Add(new PlatformData { Center = center, Size = size });
    }

    public static PlatformData? FindBestToReach(float fromX, float fromY, float targetY)
    {
      PlatformData? best = null;
      float bestScore = float.MaxValue;
      float maxRise = GameConstants.MaxJumpHeight + 0.35f;

      foreach (PlatformData platform in platforms)
      {
        float rise = platform.TopY - fromY;
        if (rise <= 0.1f)
          continue;

        if (platform.TopY > targetY + 1.5f)
          continue;

        if (rise > maxRise)
          continue;

        float heightCost = Mathf.Abs(platform.TopY - targetY);
        float xCost = Mathf.Abs(platform.Center.x - fromX);
        float score = rise * 1.8f + heightCost * 1.2f + xCost;

        if (score < bestScore)
        {
          bestScore = score;
          best = platform;
        }
      }

      return best;
    }

    public static PlatformData? FindHighestUnder(float x, float maxY)
    {
      PlatformData? best = null;
      float bestTop = float.MinValue;

      foreach (PlatformData platform in platforms)
      {
        if (!platform.ContainsX(x))
          continue;

        if (platform.TopY > maxY)
          continue;

        if (platform.TopY > bestTop)
        {
          bestTop = platform.TopY;
          best = platform;
        }
      }

      return best;
    }

    public static bool IsOnPlatform(float x, float feetY, float tolerance = 0.35f)
    {
      foreach (PlatformData platform in platforms)
      {
        if (!platform.ContainsX(x))
          continue;

        if (Mathf.Abs(feetY - platform.TopY) <= tolerance)
          return true;
      }

      return false;
    }
  }
}
