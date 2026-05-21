using CubeFight.Core;
using CubeFight.Utilities;
using UnityEngine;

namespace CubeFight.AI
{
  public static class PlatformClimbHelper
  {
    public static PlatformData? PickClimbTarget(
      float fromX,
      float fromY,
      float targetFeetY,
      bool targetAbove,
      bool onPlatform)
    {
      if (PlatformRegistry.All.Count == 0)
        return null;

      if (targetAbove || targetFeetY > fromY + 0.35f)
      {
        PlatformData? step = FindNextReachableStep(fromX, fromY, targetFeetY);
        if (step.HasValue)
          return step;
      }

      if (onPlatform && targetFeetY < fromY - 0.2f)
        return PlatformRegistry.FindHighestUnder(fromX, fromY + 0.1f);

      if (!onPlatform && targetFeetY > fromY + 0.5f)
        return FindNextReachableStep(fromX, fromY, targetFeetY);

      return null;
    }

    /// <summary>Proxima plataforma acima que cabe em um unico pulo.</summary>
    public static PlatformData? FindNextReachableStep(float fromX, float fromY, float targetFeetY)
    {
      PlatformData? best = null;
      float bestScore = float.MaxValue;
      float maxRise = GameConstants.MaxJumpHeight + 0.3f;

      foreach (PlatformData platform in PlatformRegistry.All)
      {
        float rise = platform.TopY - fromY;
        if (rise <= 0.1f)
          continue;

        if (rise > maxRise)
          continue;

        float xDist = Mathf.Abs(platform.Center.x - fromX);
        float heightToGoal = Mathf.Abs(platform.TopY - targetFeetY);

        // Prioriza degrau mais baixo alcancavel e alinhado em X.
        float score = rise * 2.2f + xDist * 1.4f + heightToGoal * 0.6f;

        if (score < bestScore)
        {
          bestScore = score;
          best = platform;
        }
      }

      return best;
    }

    public static bool ShouldJumpForPlatform(
      PlatformData platform,
      float fromX,
      float feetY,
      float reachX,
      float minRise = 0.18f)
    {
      float xDist = Mathf.Abs(platform.Center.x - fromX);
      if (xDist > reachX)
        return false;

      float rise = platform.TopY - feetY;
      if (rise < minRise)
        return false;

      return rise <= GameConstants.MaxJumpHeight + 0.3f;
    }

    public static float MoveTowardPlatform(PlatformData platform, float fromX, float speedMultiplier = 1f)
    {
      float toPlatformX = platform.Center.x - fromX;
      if (Mathf.Abs(toPlatformX) <= 0.25f)
        return 0f;

      return Mathf.Sign(toPlatformX) * speedMultiplier;
    }

    public static bool IsClimbing(PlatformData? goal, float feetY)
    {
      return goal.HasValue && goal.Value.TopY > feetY + 0.2f;
    }
  }
}
