using UnityEngine;

namespace CubeFight.Utilities
{
  /// <summary>
  /// Permite atravessar a plataforma por baixo ao pular e ficar em cima ao cair.
  /// </summary>
  [RequireComponent(typeof(BoxCollider2D))]
  public class OneWayPlatform : MonoBehaviour
  {
    void Awake()
    {
      BoxCollider2D col = GetComponent<BoxCollider2D>();
      col.usedByEffector = true;

      PlatformEffector2D effector = GetComponent<PlatformEffector2D>();
      if (effector == null)
        effector = gameObject.AddComponent<PlatformEffector2D>();

      effector.useOneWay = true;
      effector.useOneWayGrouping = false;
      effector.surfaceArc = 179f;
    }
  }
}
