using CubeFight.Enemies;
using CubeFight.Player;
using UnityEngine;

namespace CubeFight.Utilities
{
  /// <summary>Detecta quando um cubo esta em cima de outro (chao, plataforma ou fighter).</summary>
  public static class FighterGroundHelper
  {
    public static bool IsStandableFighter(Collider2D col, Transform self, float feetY, float topTolerance = 0.24f)
    {
      Transform otherRoot = GetFighterRoot(col);
      if (otherRoot == null || otherRoot == self)
        return false;

      if (otherRoot.IsChildOf(self) || self.IsChildOf(otherRoot))
        return false;

      return feetY >= col.bounds.max.y - topTolerance;
    }

    public static Transform GetFighterRoot(Collider2D col)
    {
      if (col == null)
        return null;

      if (col.attachedRigidbody != null)
      {
        Transform rbRoot = col.attachedRigidbody.transform;
        if (rbRoot.GetComponent<PlayerController>() != null ||
            rbRoot.GetComponent<EnemyController>() != null)
          return rbRoot;
      }

      PlayerController player = col.GetComponentInParent<PlayerController>();
      if (player != null)
        return player.transform;

      EnemyController enemy = col.GetComponentInParent<EnemyController>();
      if (enemy != null)
        return enemy.transform;

      return null;
    }
  }
}
