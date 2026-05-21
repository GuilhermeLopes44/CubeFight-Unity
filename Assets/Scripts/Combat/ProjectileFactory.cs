using CubeFight.Core;
using UnityEngine;

namespace CubeFight.Combat
{
  public static class ProjectileFactory
  {
    static GameObject template;

    public static GameObject Spawn(Vector3 position, Vector2 direction, GameObject owner)
    {
      GameObject ball = Object.Instantiate(GetTemplate(), position, Quaternion.identity);
      ball.SetActive(true);

      Projectile projectile = ball.GetComponent<Projectile>();
      if (projectile != null)
        projectile.Launch(direction, owner);

      return ball;
    }

    static GameObject GetTemplate()
    {
      if (template != null)
        return template;

      GameObject fromResources = Resources.Load<GameObject>("ProjectileBall");
      if (fromResources != null && fromResources.GetComponent<Projectile>() != null)
      {
        template = fromResources;
        return template;
      }

      template = new GameObject("ProjectileBall_Template");
      template.SetActive(false);
      Object.DontDestroyOnLoad(template);

      SpriteRenderer sr = template.AddComponent<SpriteRenderer>();
      sr.sprite = SpriteProvider.WhiteSquare;
      sr.color = Color.yellow;
      template.transform.localScale = new Vector3(0.35f, 0.35f, 1f);

      CircleCollider2D col = template.AddComponent<CircleCollider2D>();
      col.isTrigger = true;
      col.radius = 0.2f;

      Rigidbody2D rb = template.AddComponent<Rigidbody2D>();
      rb.bodyType = RigidbodyType2D.Kinematic;
      rb.simulated = true;

      template.AddComponent<Projectile>();
      return template;
    }
  }
}
