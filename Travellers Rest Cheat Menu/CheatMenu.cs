using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

namespace Travellers_Rest_Cheat_Menu
{
  [BepInPlugin(modGuid, modName, modVersion)]
  public class CheatMenu : BaseUnityPlugin
  {
    // bepinex vars
    private const string modGuid = "TravellersRestCheatMenu";
    private const string modName = "Travellers Rest Cheat Menu";
    private const string modVersion = "1.0";

    private readonly Harmony harmony = new Harmony(modGuid);

    UI MainUI;
    UIMainMenu MainMenu;
    UISpawnItems SpawnItemsMenu;
    int LastCheck = 0;
    int CheckInterval = 50;
    private ConfigEntry<KeyCode> ToggleUIKey;
    GameObject updaterGO;

    GameManager GM;
    Button[] buttons;

    void Awake()
    {

      ToggleUIKey = Config.Bind("Keybinds", "ToggleCheatMenu", KeyCode.F2, "Toggle cheat menu");
      // DontDestroyOnLoad(ui.);
      MainUI = new UI();
      MainUI.Init();
      MainMenu = new UIMainMenu();
      MainMenu.Init();
      SpawnItemsMenu = new UISpawnItems();
      SpawnItemsMenu.Init();

      MainMenu.SetSpawnItemMenu(SpawnItemsMenu.Panel);

      SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static IEnumerator DelayedAction(float delay, System.Action action)
    {
      yield return new WaitForSeconds(delay);
      action();
    }

    void Update()
    {
    }

    void CreateGUI()
    {
      if (GM == null && Time.frameCount - LastCheck > CheckInterval)
      {
        LastCheck = Time.frameCount;
        GM = FindObjectOfType<GameManager>();
      }
      if (GM == null) return;

      bool isInGame = Traverse.Create(GM).Field("worldLoaded").GetValue<bool>();
      if (UI.MainCanvasGO == null && isInGame)
      {
        MainUI.Update();
        MainMenu.Update();
        SpawnItemsMenu.Update();
        SpawnItemsMenu.Panel.SetActive(false);
        MainMenu.SetSpawnItemMenu(SpawnItemsMenu.Panel);


        buttons = UI.MainCanvasGO.gameObject.GetComponentsInChildren<Button>(true);
      }
    }


    void OnGUI()
    {
    }

    void ToggleCheatMenu()
    {
      if (MainUI != null)
      {
        MainUI.Toggle();
      }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
      CreateInputListener();
    }

    private void CreateInputListener()
    {
      if (updaterGO == null)
      {
        updaterGO = new GameObject("ShowTrendingUpdater");
        DontDestroyOnLoad(updaterGO);
        var runner = updaterGO.AddComponent<KeyBindings>();
        runner.action = UpdatePlugin;
      }
    }

    void UpdatePlugin()
    {
      if (Input.GetKeyDown(ToggleUIKey.Value))
      {
        Cheats.Log("Toggled Cheat menu");
        ToggleCheatMenu();
      }

      CreateGUI();
      if (UI.MainCanvasGO == null || UI.MainCanvasGO == null) return;

      UpdateButtonSelection(UI.MainCanvasGO.gameObject.GetComponent<Canvas>(), buttons);
    }


    public void UpdateButtonSelection(Canvas canvas, Button[] buttons)
    {
      var pointerData = new PointerEventData(EventSystem.current)
      {
        position = UnityEngine.Input.mousePosition
      };

      var raycaster = canvas.GetComponent<GraphicRaycaster>();
      var results = new List<RaycastResult>();
      raycaster.Raycast(pointerData, results);

      var hitObjects = new HashSet<GameObject>(results.Select(r => r.gameObject));

      foreach (var button in buttons)
      {
        var selectedGO = button.transform.Find("Selected")?.gameObject;
        if (selectedGO != null)
        {
          selectedGO.SetActive(hitObjects.Contains(button.gameObject));
        }
      }
    }

    class KeyBindings : MonoBehaviour
    {
      public Action action;
      void Update()
      {
        action();
      }
    }
  }
}
