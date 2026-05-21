#if UNITY_EDITOR
using CubeFight.Combat;
using CubeFight.Core;
using CubeFight.Enemies;
using CubeFight.Managers;
using CubeFight.Pickups;
using CubeFight.Player;
using CubeFight.UI;
using CubeFight.Utilities;
using System.Reflection;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CubeFight.Editor
{
  public static class CubeFightProjectWizard
  {
    const string PrefabFolder = "Assets/Prefabs";
    const string PlayerPrefabPath = PrefabFolder + "/PlayerCube.prefab";
    const string EnemyPrefabPath = PrefabFolder + "/EnemyCube.prefab";

    [MenuItem("CubeFight/0 - CONFIGURAR TUDO AUTOMATICAMENTE")]
    public static void RunFullSetup()
    {
      Debug.Log("[CubeFight] Setup automatico iniciado...");
      EnsureProjectTags();
      EnsureScenesExist();
      CreatePrefabs();
      SetupMainMenu();
      SaveScene("Assets/Scenes/MainMenu.unity");
      SetupGameArena();
      SaveScene("Assets/Scenes/GameArena.unity");
      CubeFightSceneSetup.AddScenesToBuild();
      CubeFightSpriteFix.FixAllSprites();
      CubeFightGameplayFix.FixGameplaySilent();
      AssetDatabase.SaveAssets();
      AssetDatabase.Refresh();
      Debug.Log("[CubeFight] Setup automatico CONCLUIDO! Abra MainMenu e aperte Play.");
    }

    [MenuItem("CubeFight/1 - Gerar Prefabs (Jogador e Inimigo)")]
    static void CreatePrefabs()
    {
      EnsureFolder(PrefabFolder);
      CreatePlayerPrefab();
      CreateEnemyPrefab();
      AssetDatabase.SaveAssets();
      AssetDatabase.Refresh();
      Debug.Log("Prefabs criados em Assets/Prefabs/");
    }

    [MenuItem("CubeFight/2 - Configurar Cena GameArena")]
    static void SetupGameArena()
    {
      if (!AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath))
      {
        Debug.LogError("Execute primeiro: CubeFight > 1 - Gerar Prefabs");
        return;
      }

      OpenScene("Assets/Scenes/GameArena.unity");
      ClearSceneExceptCamera();

      GameObject playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
      GameObject enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(EnemyPrefabPath);

      CreateArenaFloor();
      Transform p1 = CreateEmpty("Player1Spawn", new Vector3(-4f, 0f, 0f));
      Transform p2 = CreateEmpty("Player2Spawn", new Vector3(4f, 0f, 0f));

      Transform[] enemySpawns =
      {
        CreateEmpty("EnemySpawn1", new Vector3(-7f, 3f, 0f)),
        CreateEmpty("EnemySpawn2", new Vector3(7f, 3f, 0f)),
        CreateEmpty("EnemySpawn3", new Vector3(-7f, -3f, 0f)),
        CreateEmpty("EnemySpawn4", new Vector3(7f, -3f, 0f))
      };

      GameObject managers = new GameObject("--- MANAGERS ---");
      GameObject gmObj = new GameObject("GameManager");
      gmObj.transform.SetParent(managers.transform);
      GameManager gm = gmObj.AddComponent<GameManager>();
      gmObj.AddComponent<ScoreManager>();
      gmObj.AddComponent<PauseManager>();

      GameObject matchObj = new GameObject("MatchManager");
      matchObj.transform.SetParent(managers.transform);
      matchObj.AddComponent<MatchManager>();

      GameObject waveObj = new GameObject("WaveSpawner");
      waveObj.transform.SetParent(managers.transform);
      WaveSpawner wave = waveObj.AddComponent<WaveSpawner>();

      SerializedObject waveSo = new SerializedObject(wave);
      waveSo.FindProperty("enemyPrefab").objectReferenceValue = enemyPrefab;
      waveSo.FindProperty("spawnPoints").arraySize = 4;
      for (int i = 0; i < 4; i++)
        waveSo.FindProperty("spawnPoints").GetArrayElementAtIndex(i).objectReferenceValue = enemySpawns[i];
      waveSo.ApplyModifiedProperties();

      new GameObject("ArenaBounds").AddComponent<ArenaBounds>();
      gmObj.AddComponent<ArenaSetup>();
      new GameObject("HealPickupSpawner").AddComponent<HealPickupSpawner>();

      GameObject canvas = CreateGameCanvas();
      GameHUD hud = canvas.GetComponentInChildren<GameHUD>();
      CountdownUI countdown = canvas.GetComponentInChildren<CountdownUI>();
      PauseMenuUI pause = canvas.GetComponentInChildren<PauseMenuUI>();
      ResultScreenUI result = canvas.GetComponentInChildren<ResultScreenUI>();

      PauseManager pauseMgr = gmObj.GetComponent<PauseManager>();
      SerializedObject pauseSo = new SerializedObject(pauseMgr);
      pauseSo.FindProperty("pauseMenu").objectReferenceValue = pause;
      pauseSo.ApplyModifiedProperties();

      SerializedObject gmSo = new SerializedObject(gm);
      gmSo.FindProperty("playerPrefab").objectReferenceValue = playerPrefab;
      gmSo.FindProperty("player1Spawn").objectReferenceValue = p1;
      gmSo.FindProperty("player2Spawn").objectReferenceValue = p2;
      gmSo.FindProperty("waveSpawner").objectReferenceValue = wave;
      gmSo.FindProperty("hud").objectReferenceValue = hud;
      gmSo.FindProperty("resultScreen").objectReferenceValue = result;
      gmSo.ApplyModifiedProperties();

      SetupCamera();
      EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
      Debug.Log("GameArena configurada! Salve a cena (Ctrl+S).");
    }

    [MenuItem("CubeFight/3 - Configurar Cena MainMenu")]
    static void SetupMainMenu()
    {
      OpenScene("Assets/Scenes/MainMenu.unity");
      ClearSceneExceptCamera();

      CreateSceneLoader();
      GameObject canvas = CreateMenuCanvas();
      SetupCamera();

      EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
      Debug.Log("MainMenu configurada! Salve a cena (Ctrl+S).");
    }

    [MenuItem("CubeFight/4 - Adicionar cenas ao Build")]
    static void AddBuildScenes()
    {
      CubeFightSceneSetup.AddScenesToBuild();
    }

    static void CreatePlayerPrefab()
    {
      GameObject root = CreateCubeRoot("PlayerCube", Color.white);
      root.AddComponent<PlayerController>();
      root.AddComponent<PlayerHealth>();
      root.AddComponent<PlayerShooter>();
      root.AddComponent<PlayerVisual>();
      root.AddComponent<PlayerIdentity>();
      root.AddComponent<FighterSetup>(); // adicionado em runtime se ausente

      Rigidbody2D rb = root.GetComponent<Rigidbody2D>();
      rb.gravityScale = 2.5f;

      CreateEmpty("GroundCheck", new Vector3(0f, -0.55f, 0f)).SetParent(root.transform);
      CreateEmpty("FirePoint", new Vector3(0.55f, 0.1f, 0f)).SetParent(root.transform);

      SavePrefab(root, PlayerPrefabPath);
      Object.DestroyImmediate(root);
    }

    static void CreateEnemyPrefab()
    {
      GameObject root = CreateCubeRoot("EnemyCube", new Color(1f, 0.3f, 0.3f));
      root.AddComponent<EnemyHealth>();
      root.AddComponent<EnemyController>();
      root.AddComponent<EnemyAI>();
      root.AddComponent<EnemyVisual>();

      Transform groundCheck = CreateEmpty("GroundCheck", new Vector3(0f, -0.55f, 0f));
      groundCheck.SetParent(root.transform);

      EnemyController ctrl = root.GetComponent<EnemyController>();
      SerializedObject so = new SerializedObject(ctrl);
      so.FindProperty("groundCheck").objectReferenceValue = groundCheck;
      so.ApplyModifiedProperties();

      SavePrefab(root, EnemyPrefabPath);
      Object.DestroyImmediate(root);
    }

    static GameObject CreateCubeRoot(string name, Color color)
    {
      GameObject go = new GameObject(name);
      SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
      sr.sprite = CreateWhiteSprite();
      sr.color = color;

      BoxCollider2D col = go.AddComponent<BoxCollider2D>();
      col.size = Vector2.one;

      Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
      rb.gravityScale = 0f;
      rb.constraints = RigidbodyConstraints2D.FreezeRotation;
      rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

      go.transform.localScale = new Vector3(1f, 1f, 1f);
      return go;
    }

    static Sprite CreateWhiteSprite()
    {
      return CubeFightSpriteFix.GetOrCreateSpriteAsset();
    }

    static void CreateArenaFloor()
    {
      GameObject floor = new GameObject("Floor");
      SpriteRenderer sr = floor.AddComponent<SpriteRenderer>();
      sr.sprite = CreateWhiteSprite();
      sr.color = new Color(0.15f, 0.15f, 0.2f);
      sr.sortingOrder = -10;
      floor.transform.localScale = new Vector3(18f, 10f, 1f);
      floor.AddComponent<BoxCollider2D>();
    }

    static GameObject CreateGameCanvas()
    {
      EnsureEventSystem();
      GameObject canvasObj = new GameObject("Canvas");
      Canvas canvas = canvasObj.AddComponent<Canvas>();
      canvas.renderMode = RenderMode.ScreenSpaceOverlay;
      canvasObj.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
      canvasObj.AddComponent<GraphicRaycaster>();

      GameObject hud = CreatePanel(canvasObj.transform, "HUD", fullStretch: true);
      hud.AddComponent<GameHUD>();
      CreateText(hud.transform, "ScoreText", "Score: 0", new Vector2(16, -16), TextAnchor.UpperLeft);
      CreateText(hud.transform, "P1Health", "P1 Vida: 100/100", new Vector2(16, -56), TextAnchor.UpperLeft);
      CreateText(hud.transform, "WaveText", "Onda: 0", new Vector2(-16, -56), TextAnchor.UpperRight);
      GameObject p2Panel = CreatePanel(hud.transform, "P2HealthPanel", fullStretch: false);
      RectTransform p2Rect = p2Panel.GetComponent<RectTransform>();
      p2Rect.anchorMin = p2Rect.anchorMax = new Vector2(1, 1);
      p2Rect.pivot = new Vector2(1, 1);
      p2Rect.anchoredPosition = new Vector2(-16, -16);
      p2Rect.sizeDelta = new Vector2(340, 40);
      CreateText(p2Panel.transform, "P2Health", "P2 Vida: 100/100", Vector2.zero, TextAnchor.UpperRight);

      GameHUD hudComp = hud.GetComponent<GameHUD>();
      SerializedObject hudSo = new SerializedObject(hudComp);
      hudSo.FindProperty("scoreText").objectReferenceValue = hud.transform.Find("ScoreText").GetComponent<Text>();
      hudSo.FindProperty("waveText").objectReferenceValue = hud.transform.Find("WaveText").GetComponent<Text>();
      hudSo.FindProperty("p1HealthText").objectReferenceValue = hud.transform.Find("P1Health").GetComponent<Text>();
      hudSo.FindProperty("p2HealthText").objectReferenceValue = p2Panel.transform.Find("P2Health").GetComponent<Text>();
      hudSo.FindProperty("p2HealthPanel").objectReferenceValue = p2Panel;
      hudSo.ApplyModifiedProperties();

      GameObject countdownPanel = CreatePanel(canvasObj.transform, "CountdownPanel", fullStretch: true);
      Image bg = countdownPanel.AddComponent<Image>();
      bg.color = new Color(0, 0, 0, 0.4f);
      Text cdText = CreateText(countdownPanel.transform, "CountdownText", "4", Vector2.zero, TextAnchor.MiddleCenter);
      cdText.fontSize = 72;
      CountdownUI cd = countdownPanel.AddComponent<CountdownUI>();
      SerializedObject cdSo = new SerializedObject(cd);
      cdSo.FindProperty("countdownText").objectReferenceValue = cdText;
      cdSo.FindProperty("panel").objectReferenceValue = countdownPanel;
      cdSo.ApplyModifiedProperties();

      GameObject pausePanel = CreatePanel(canvasObj.transform, "PausePanel", fullStretch: true);
      pausePanel.SetActive(false);
      pausePanel.AddComponent<Image>().color = new Color(0, 0, 0, 0.7f);
      PauseMenuUI pauseUi = pausePanel.AddComponent<PauseMenuUI>();
      CreateButton(pausePanel.transform, "BtnResume", "Continuar", new Vector2(0, 40), pauseUi, "OnResumeClicked");
      CreateButton(pausePanel.transform, "BtnMenu", "Menu Principal", new Vector2(0, -40), pauseUi, "OnMainMenuClicked");
      SerializedObject pauseUiSo = new SerializedObject(pauseUi);
      pauseUiSo.FindProperty("panel").objectReferenceValue = pausePanel;
      pauseUiSo.ApplyModifiedProperties();

      GameObject victory = CreateResultPanel(canvasObj.transform, "VictoryPanel", "VITORIA!");
      GameObject defeat = CreateResultPanel(canvasObj.transform, "DefeatPanel", "DERROTA!");
      victory.SetActive(false);
      defeat.SetActive(false);
      ResultScreenUI result = canvasObj.AddComponent<ResultScreenUI>();
      SerializedObject resSo = new SerializedObject(result);
      resSo.FindProperty("victoryPanel").objectReferenceValue = victory;
      resSo.FindProperty("defeatPanel").objectReferenceValue = defeat;
      resSo.FindProperty("titleText").objectReferenceValue = victory.transform.Find("Title").GetComponent<Text>();
      resSo.FindProperty("scoreText").objectReferenceValue = victory.transform.Find("Score").GetComponent<Text>();
      resSo.FindProperty("extraText").objectReferenceValue = victory.transform.Find("Extra").GetComponent<Text>();
      resSo.FindProperty("defeatTitleText").objectReferenceValue = defeat.transform.Find("Title").GetComponent<Text>();
      resSo.FindProperty("defeatScoreText").objectReferenceValue = defeat.transform.Find("Score").GetComponent<Text>();
      resSo.FindProperty("defeatExtraText").objectReferenceValue = defeat.transform.Find("Extra").GetComponent<Text>();
      resSo.ApplyModifiedProperties();

      CreateButton(victory.transform, "BtnRestart", "Jogar de novo", new Vector2(0, -80), result, "OnRestartClicked");
      CreateButton(victory.transform, "BtnMenu", "Menu", new Vector2(0, -140), result, "OnMenuClicked");
      CreateButton(defeat.transform, "BtnRestart2", "Jogar de novo", new Vector2(0, -80), result, "OnRestartClicked");
      CreateButton(defeat.transform, "BtnMenu2", "Menu", new Vector2(0, -140), result, "OnMenuClicked");

      return canvasObj;
    }

    static GameObject CreateResultPanel(Transform parent, string name, string title)
    {
      GameObject panel = CreatePanel(parent, name, true);
      panel.AddComponent<Image>().color = new Color(0, 0, 0, 0.85f);
      CreateText(panel.transform, "Title", title, new Vector2(0, 80), TextAnchor.MiddleCenter).fontSize = 48;
      CreateText(panel.transform, "Score", "Score: 0", new Vector2(0, 20), TextAnchor.MiddleCenter);
      CreateText(panel.transform, "Extra", "", new Vector2(0, -20), TextAnchor.MiddleCenter);
      return panel;
    }

    static GameObject CreateMenuCanvas()
    {
      EnsureEventSystem();
      GameObject canvasObj = new GameObject("Canvas");
      canvasObj.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
      canvasObj.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
      canvasObj.AddComponent<GraphicRaycaster>();

      MainMenuUI menu = canvasObj.AddComponent<MainMenuUI>();

      GameObject main = CreatePanel(canvasObj.transform, "MainPanel", true);
      Text titleShadow = CreateMenuTitleText(main.transform, "TitleShadow", "CubeFight", new Vector2(5f, -28f), true);
      Text title = CreateMenuTitleText(main.transform, "Title", "CubeFight", new Vector2(0f, -24f), false);
      Text subtitle = CreateMenuTitleText(main.transform, "Subtitle", "Arena de cubos", new Vector2(0f, -155f), false, 24);
      subtitle.color = new Color(0.75f, 0.82f, 0.9f);
      subtitle.fontStyle = FontStyle.Normal;
      CreateButton(main.transform, "BtnSingle", "Singleplayer vs IA", new Vector2(0, 40), menu, "PlaySingleplayer");
      CreateButton(main.transform, "BtnLocal", "2 Jogadores (Local)", new Vector2(0, -20), menu, "PlayLocalMultiplayer");
      CreateButton(main.transform, "BtnSurvival", "Sobrevivencia", new Vector2(0, -80), menu, "PlaySurvival");
      CreateButton(main.transform, "BtnColors", "Personalizar Cores", new Vector2(0, -140), menu, "ShowCustomize");
      CreateButton(main.transform, "BtnQuit", "Sair", new Vector2(0, -200), menu, "QuitGame");

      GameObject custom = CreatePanel(canvasObj.transform, "CustomizePanel", true);
      custom.SetActive(false);
      ColorPickerUI picker = custom.AddComponent<ColorPickerUI>();
      Image p1Img = CreateColorPreview(custom.transform, "P1Preview", new Vector2(-80, 40));
      Image p2Img = CreateColorPreview(custom.transform, "P2Preview", new Vector2(80, 40));
      Text high = CreateText(custom.transform, "HighScore", "Recorde: 0", new Vector2(0, -40), TextAnchor.MiddleCenter);
      CreateButton(custom.transform, "BtnP1", "Cor Jogador 1", new Vector2(0, 100), picker, "NextPlayer1Color");
      CreateButton(custom.transform, "BtnP2", "Cor Jogador 2", new Vector2(0, 40), picker, "NextPlayer2Color");
      Button backBtn = CreateButton(custom.transform, "BtnBack", "Salvar e Voltar", new Vector2(0, -120), null, null);
      BindPersistent(backBtn, picker, nameof(ColorPickerUI.SaveAndBack));
      BindPersistent(backBtn, menu, nameof(MainMenuUI.ShowMain));

      SerializedObject pickerSo = new SerializedObject(picker);
      pickerSo.FindProperty("player1Preview").objectReferenceValue = p1Img;
      pickerSo.FindProperty("player2Preview").objectReferenceValue = p2Img;
      pickerSo.FindProperty("highScoreText").objectReferenceValue = high;
      pickerSo.ApplyModifiedProperties();

      SerializedObject menuSo = new SerializedObject(menu);
      menuSo.FindProperty("mainPanel").objectReferenceValue = main;
      menuSo.FindProperty("customizePanel").objectReferenceValue = custom;
      menuSo.FindProperty("titleText").objectReferenceValue = title;
      menuSo.FindProperty("titleShadowText").objectReferenceValue = titleShadow;
      menuSo.FindProperty("subtitleText").objectReferenceValue = subtitle;
      menuSo.ApplyModifiedProperties();

      return canvasObj;
    }

    static Image CreateColorPreview(Transform parent, string name, Vector2 pos)
    {
      GameObject go = new GameObject(name);
      go.transform.SetParent(parent, false);
      RectTransform rt = go.AddComponent<RectTransform>();
      rt.sizeDelta = new Vector2(60, 60);
      rt.anchoredPosition = pos;
      Image img = go.AddComponent<Image>();
      img.color = Color.blue;
      return img;
    }

    static void CreateSceneLoader()
    {
      if (Object.FindObjectOfType<SceneLoader>() != null) return;

      GameObject loader = new GameObject("SceneLoader");
      SceneLoader sl = loader.AddComponent<SceneLoader>();

      GameObject fadeCanvas = new GameObject("FadeCanvas");
      fadeCanvas.transform.SetParent(loader.transform);
      Canvas c = fadeCanvas.AddComponent<Canvas>();
      c.renderMode = RenderMode.ScreenSpaceOverlay;
      c.sortingOrder = 999;
      fadeCanvas.AddComponent<CanvasScaler>();
      fadeCanvas.AddComponent<GraphicRaycaster>();

      GameObject imgObj = new GameObject("FadeImage");
      imgObj.transform.SetParent(fadeCanvas.transform, false);
      RectTransform rt = imgObj.AddComponent<RectTransform>();
      rt.anchorMin = Vector2.zero;
      rt.anchorMax = Vector2.one;
      rt.offsetMin = rt.offsetMax = Vector2.zero;
      imgObj.AddComponent<Image>().color = Color.black;
      CanvasGroup cg = imgObj.AddComponent<CanvasGroup>();
      cg.alpha = 0f;
      cg.blocksRaycasts = false;

      SerializedObject so = new SerializedObject(sl);
      so.FindProperty("fadePanel").objectReferenceValue = cg;
      so.ApplyModifiedProperties();
    }

    static GameObject CreatePanel(Transform parent, string name, bool fullStretch)
    {
      GameObject go = new GameObject(name);
      go.transform.SetParent(parent, false);
      RectTransform rt = go.AddComponent<RectTransform>();
      if (fullStretch)
      {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
      }
      else
      {
        rt.sizeDelta = new Vector2(300, 200);
      }
      return go;
    }

    static Text CreateMenuTitleText(
      Transform parent,
      string name,
      string content,
      Vector2 pos,
      bool isShadow,
      int fontSize = 80)
    {
      GameObject go = new GameObject(name);
      go.transform.SetParent(parent, false);
      RectTransform rt = go.AddComponent<RectTransform>();
      rt.anchorMin = new Vector2(0.5f, 1f);
      rt.anchorMax = new Vector2(0.5f, 1f);
      rt.pivot = new Vector2(0.5f, 1f);
      rt.sizeDelta = name == "Subtitle" ? new Vector2(600f, 50f) : new Vector2(920f, 130f);
      rt.anchoredPosition = pos;

      Text t = go.AddComponent<Text>();
      t.text = content;
      t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
      t.fontSize = fontSize;
      t.fontStyle = name == "Subtitle" ? FontStyle.Normal : FontStyle.Bold;
      t.color = isShadow
        ? new Color(0.05f, 0.12f, 0.22f, 0.85f)
        : new Color(0.35f, 0.85f, 1f);
      t.alignment = TextAnchor.MiddleCenter;
      t.horizontalOverflow = HorizontalWrapMode.Overflow;
      t.verticalOverflow = VerticalWrapMode.Overflow;
      t.raycastTarget = false;
      return t;
    }

    static Text CreateText(Transform parent, string name, string content, Vector2 pos, TextAnchor anchor)
    {
      GameObject go = new GameObject(name);
      go.transform.SetParent(parent, false);
      RectTransform rt = go.AddComponent<RectTransform>();
      rt.sizeDelta = new Vector2(340, 40);
      rt.anchoredPosition = pos;

      if (anchor == TextAnchor.UpperRight)
      {
        rt.anchorMin = rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(1f, 1f);
      }
      else
      {
        rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);
      }

      Text t = go.AddComponent<Text>();
      t.text = content;
      t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
      t.fontSize = 24;
      t.color = Color.white;
      t.alignment = anchor;
      return t;
    }

    static Button CreateButton(Transform parent, string name, string label, Vector2 pos, Object target, string method)
    {
      GameObject go = new GameObject(name);
      go.transform.SetParent(parent, false);
      RectTransform rt = go.AddComponent<RectTransform>();
      rt.sizeDelta = new Vector2(280, 45);
      rt.anchoredPosition = pos;
      Image img = go.AddComponent<Image>();
      img.color = new Color(0.25f, 0.45f, 0.85f);
      Button btn = go.AddComponent<Button>();

      GameObject txt = new GameObject("Text");
      txt.transform.SetParent(go.transform, false);
      RectTransform trt = txt.AddComponent<RectTransform>();
      trt.anchorMin = Vector2.zero;
      trt.anchorMax = Vector2.one;
      trt.offsetMin = trt.offsetMax = Vector2.zero;
      Text t = txt.AddComponent<Text>();
      t.text = label;
      t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
      t.fontSize = 20;
      t.color = Color.white;
      t.alignment = TextAnchor.MiddleCenter;

      if (target != null && !string.IsNullOrEmpty(method))
        BindPersistent(btn, target, method);

      return btn;
    }

    static void BindPersistent(Button button, Object target, string methodName)
    {
      MethodInfo method = target.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
      if (method == null)
      {
        Debug.LogWarning("[CubeFight] Metodo nao encontrado: " + methodName);
        return;
      }

      UnityAction action = (UnityAction)System.Delegate.CreateDelegate(typeof(UnityAction), target, method);
      UnityEventTools.AddPersistentListener(button.onClick, action);
      EditorUtility.SetDirty(button);
    }

    static void SetupCamera()
    {
      Camera cam = Camera.main;
      if (cam == null)
      {
        GameObject camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        cam = camObj.AddComponent<Camera>();
      }
      cam.orthographic = true;
      cam.orthographicSize = 6f;
      cam.backgroundColor = new Color(0.08f, 0.08f, 0.12f);
      cam.transform.position = new Vector3(0, 0, -10);
    }

    static void EnsureEventSystem()
    {
      if (Object.FindObjectOfType<EventSystem>() == null)
      {
        GameObject es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<StandaloneInputModule>();
      }
    }

    static Transform CreateEmpty(string name, Vector3 pos)
    {
      GameObject go = new GameObject(name);
      go.transform.position = pos;
      return go.transform;
    }

    static void EnsureScenesExist()
    {
      EnsureFolder("Assets/Scenes");
      SaveSceneIfMissing("Assets/Scenes/MainMenu.unity");
      SaveSceneIfMissing("Assets/Scenes/GameArena.unity");
    }

    static void SaveSceneIfMissing(string path)
    {
      if (System.IO.File.Exists(path)) return;
      var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
      EditorSceneManager.SaveScene(scene, path);
    }

    static void SaveScene(string path)
    {
      EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), path);
    }

    static void OpenScene(string path)
    {
      if (!System.IO.File.Exists(path))
        SaveSceneIfMissing(path);
      EditorSceneManager.OpenScene(path);
    }

    static void ClearSceneExceptCamera()
    {
      var toDestroy = new System.Collections.Generic.List<GameObject>();
      foreach (GameObject go in Object.FindObjectsOfType<GameObject>())
      {
        if (go.transform.parent == null && go.GetComponent<Camera>() == null
            && go.name != "Main Camera" && go.name != "Directional Light")
          toDestroy.Add(go);
      }
      foreach (GameObject go in toDestroy)
        Object.DestroyImmediate(go);
    }

    static void SavePrefab(GameObject root, string path)
    {
      PrefabUtility.SaveAsPrefabAsset(root, path);
    }

    static void EnsureFolder(string path)
    {
      if (AssetDatabase.IsValidFolder(path)) return;
      string parent = "Assets";
      string child = path.StartsWith("Assets/") ? path.Substring(7) : path;
      foreach (string part in child.Split('/'))
      {
        string current = parent + "/" + part;
        if (!AssetDatabase.IsValidFolder(current))
          AssetDatabase.CreateFolder(parent, part);
        parent = current;
      }
    }

    static void EnsureProjectTags()
    {
      string[] required = { "Ground", "Wall", "Platform" };
      Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
      if (assets == null || assets.Length == 0) return;

      SerializedObject tagManager = new SerializedObject(assets[0]);
      SerializedProperty tags = tagManager.FindProperty("tags");

      foreach (string tag in required)
      {
        if (ProjectTagExists(tags, tag)) continue;

        tags.InsertArrayElementAtIndex(tags.arraySize);
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
      }

      tagManager.ApplyModifiedProperties();
    }

    static bool ProjectTagExists(SerializedProperty tags, string tag)
    {
      for (int i = 0; i < tags.arraySize; i++)
      {
        if (tags.GetArrayElementAtIndex(i).stringValue == tag)
          return true;
      }
      return false;
    }
  }
}
#endif
