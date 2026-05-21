using CubeFight.Pickups;
using UnityEngine;

namespace CubeFight.Utilities
{
  public class ArenaBounds : MonoBehaviour
  {
    [SerializeField] Vector2 min = new Vector2(-8f, -4.2f);
    [SerializeField] Vector2 max = new Vector2(8f, 4.5f);
    [SerializeField] float minY = -3.2f;

    public void Configure(Vector2 newMin, Vector2 newMax, float minimumY)
    {
      min = newMin;
      max = newMax;
      minY = minimumY;
    }

    void LateUpdate()
    {
      foreach (Rigidbody2D rb in FindObjectsOfType<Rigidbody2D>())
      {
        if (rb.bodyType == RigidbodyType2D.Static)
          continue;

        if (rb.GetComponent<HealPickup>() != null || rb.GetComponentInParent<HealPickup>() != null)
          continue;

        Vector3 pos = rb.position;
        pos.x = Mathf.Clamp(pos.x, min.x, max.x);
        pos.y = Mathf.Clamp(pos.y, minY, max.y);
        rb.position = pos;
      }
    }

    void OnDrawGizmosSelected()
    {
      Vector3 center = new Vector3((min.x + max.x) * 0.5f, (min.y + max.y) * 0.5f, 0f);
      Vector3 size = new Vector3(max.x - min.x, max.y - min.y, 0.1f);
      Gizmos.color = Color.green;
      Gizmos.DrawWireCube(center, size);
    }
  }
}
