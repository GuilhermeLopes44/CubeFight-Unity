using CubeFight.Core;
using UnityEngine;

namespace CubeFight.Utilities
{
  [DefaultExecutionOrder(-100)]
  public class ArenaSetup : MonoBehaviour
  {
    public const float GroundY = -3.75f;

    [SerializeField] Vector2 arenaMin = new Vector2(-8f, -4.2f);
    [SerializeField] Vector2 arenaMax = new Vector2(8f, 4.5f);

    void Awake()
    {
      BuildArena();
    }

    public void BuildArena()
    {
      PlatformRegistry.Clear();
      CreateGround();
      CreatePlatforms();
      CreateWall("WallLeft", new Vector3(-8.6f, 0f, 0f), new Vector2(0.5f, 10f));
      CreateWall("WallRight", new Vector3(8.6f, 0f, 0f), new Vector2(0.5f, 10f));
      CreateWall("WallCeiling", new Vector3(0f, 4.8f, 0f), new Vector2(18f, 0.5f));
      PlaceSpawn("Player1Spawn", new Vector3(-4f, GroundY + 1f, 0f));
      PlaceSpawn("Player2Spawn", new Vector3(4f, GroundY + 1f, 0f));

      ArenaBounds bounds = FindObjectOfType<ArenaBounds>();
      if (bounds != null)
        bounds.Configure(arenaMin, arenaMax, GroundY + 0.5f);

      DisableOldFloorCollider();
    }

    void CreatePlatforms()
    {
      const float platformHeight = 0.45f;
      float groundTop = GroundY + 0.4f;
      float feetOnGround = groundTop + 0.05f;
      float step = GameConstants.PlatformJumpStep;

      float tier1Top = feetOnGround + step;
      float tier2Top = tier1Top + step;
      float tier3Top = tier2Top + step;

      CreatePlatform("Platform_LeftLow", PlatformCenter(-5.5f, tier1Top, platformHeight), new Vector2(3.2f, platformHeight));
      CreatePlatform("Platform_RightLow", PlatformCenter(5.5f, tier1Top, platformHeight), new Vector2(3.2f, platformHeight));
      CreatePlatform("Platform_Center", PlatformCenter(0f, tier2Top, platformHeight), new Vector2(3.8f, platformHeight));
      CreatePlatform("Platform_LeftHigh", PlatformCenter(-3.2f, tier3Top, platformHeight), new Vector2(2.6f, platformHeight));
      CreatePlatform("Platform_RightHigh", PlatformCenter(3.2f, tier3Top, platformHeight), new Vector2(2.6f, platformHeight));
    }

    static Vector3 PlatformCenter(float x, float topY, float height)
    {
      return new Vector3(x, topY - height * 0.5f, 0f);
    }

    void CreatePlatform(string platformName, Vector3 position, Vector2 size)
    {
      GameObject platform = GameObject.Find(platformName);
      if (platform == null)
        platform = new GameObject(platformName);

      platform.tag = "Platform";
      platform.transform.position = position;
      platform.transform.localScale = new Vector3(size.x, size.y, 1f);

      SpriteRenderer sr = platform.GetComponent<SpriteRenderer>();
      if (sr == null)
        sr = platform.AddComponent<SpriteRenderer>();
      sr.sprite = SpriteProvider.WhiteSquare;
      sr.color = new Color(0.42f, 0.5f, 0.62f, 1f);
      sr.sortingOrder = -4;

      if (platform.GetComponent<BoxCollider2D>() == null)
        platform.AddComponent<BoxCollider2D>();

      if (platform.GetComponent<OneWayPlatform>() == null)
        platform.AddComponent<OneWayPlatform>();

      PlatformRegistry.Register(position, size);
    }

    void CreateGround()
    {
      GameObject ground = GameObject.Find("Ground");
      if (ground == null)
        ground = new GameObject("Ground");

      ground.tag = "Ground";
      ground.transform.position = new Vector3(0f, GroundY, 0f);
      ground.transform.localScale = new Vector3(18f, 0.8f, 1f);

      SpriteRenderer sr = ground.GetComponent<SpriteRenderer>();
      if (sr == null)
        sr = ground.AddComponent<SpriteRenderer>();
      sr.sprite = SpriteProvider.WhiteSquare;
      sr.color = new Color(0.3f, 0.38f, 0.48f, 1f);
      sr.sortingOrder = -5;

      if (ground.GetComponent<BoxCollider2D>() == null)
        ground.AddComponent<BoxCollider2D>();
    }

    void CreateWall(string wallName, Vector3 position, Vector2 size)
    {
      GameObject wall = GameObject.Find(wallName);
      if (wall == null)
        wall = new GameObject(wallName);

      wall.tag = "Wall";
      wall.transform.position = position;
      wall.transform.localScale = new Vector3(size.x, size.y, 1f);

      if (wall.GetComponent<BoxCollider2D>() == null)
        wall.AddComponent<BoxCollider2D>();
    }

    void PlaceSpawn(string spawnName, Vector3 position)
    {
      GameObject spawn = GameObject.Find(spawnName);
      if (spawn != null)
        spawn.transform.position = position;
    }

    void DisableOldFloorCollider()
    {
      GameObject floor = GameObject.Find("Floor");
      if (floor == null)
        return;

      SpriteRenderer sr = floor.GetComponent<SpriteRenderer>();
      if (sr != null)
      {
        if (sr.sprite == null)
          sr.sprite = SpriteProvider.WhiteSquare;
        sr.color = new Color(0.15f, 0.18f, 0.28f, 1f);
        sr.sortingOrder = -10;
      }

      BoxCollider2D oldCol = floor.GetComponent<BoxCollider2D>();
      if (oldCol != null)
        Destroy(oldCol);
    }
  }
}
