using UnityEngine;
using UnityEngine.UI;


namespace Travellers_Rest_Cheat_Menu
{
  internal class UIMainMenu : UI
  {
    private GameObject SpawnItemMenu;

    override public void Init()
    {
      base.Init();
    }

    override public void Update()
    {
      CreateCanvasUI();
    }

    override public void Toggle()
    {
      isOpen = !isOpen;
      MainCanvasGO.SetActive(isOpen);
    }

    public void SetSpawnItemMenu(GameObject spawnItemMenu)
    {
      Cheats.Log("Setting Spawn Item Menu reference in Main Menu.");
      SpawnItemMenu = spawnItemMenu;
    }

    public override void CreateCanvasUI()
    {
      if (Panel != null) return;

      Panel = new GameObject("MainMenuPanel");
      Panel.transform.SetParent(MainCanvasGO.transform, false);
      var PanelRT = Panel.AddComponent<RectTransform>();
      PanelRT.anchorMin = Vector2.zero;
      PanelRT.anchorMax = Vector2.one;
      PanelRT.offsetMin = Vector2.zero;
      PanelRT.offsetMax = Vector2.zero;

      Cheats.Log("Creating Main Menu Panel.");
      (GameObject panel, GameObject innerPanel) = CreatePanel("MainPanel", new Vector2(300, (52 * 13) + 65));
      RectTransform rt = panel.GetComponent<RectTransform>();
      rt.pivot = new Vector2(1, 1);
      var layoutElement = panel.AddComponent<LayoutElement>();
      layoutElement.preferredWidth = 300;
      layoutElement.preferredHeight = 624;

      GameObject buttonStack = UIFactory.CreateVerticalStacker(innerPanel.transform, "ButtonStack", 2, true);

      CreateToggle(buttonStack.transform, "Enable collision", (isOn) =>
      {
        cheats.SetPlayerCollision(isOn);
      }, true);

      CreateToggle(buttonStack.transform, "Spawn Item Menu", (isOn) =>
      {
        if (SpawnItemMenu == null)
          return;
        Cheats.Log($"Setting Spawn Item Menu active: {isOn}");
        SpawnItemMenu.SetActive(isOn);
      });

      CreateButton(buttonStack.transform, "Vacuume All Items", () =>
      {
        Cheats.Log("Vaccuming all items");
        cheats.VacuumeAllItems();
      });

      CreateButton(buttonStack.transform, "Grow all plants", () =>
      {
        Cheats.Log("Growing all plants");
        cheats.GrowAllPlants();
      });

      CreateButton(buttonStack.transform, "Cut All Trees", () =>
      {
        Cheats.Log("Cutting all trees");
        cheats.CutAllTrees();
      });


      CreateButton(buttonStack.transform, "Harvest All Plants", () =>
      {
        Cheats.Log("Harvesting all plants");
        cheats.HarvestAllPlants();
      });

      CreateButton(buttonStack.transform, "Harvest All Rocks", () =>
      {
        Cheats.Log("Harvesting all rocks");
        cheats.HarvestAllRocks();
      });

      CreateButton(buttonStack.transform, "Max Reputation", () =>
      {
        Cheats.Log("Maxing reputation");
        cheats.MaxReputationMilestone();
      });

      CreateButton(buttonStack.transform, "Max Inventory Items", () =>
      {
        Cheats.Log("Maxing items in inventory");
        cheats.MaxInventory();
      });

      CreateInputField(buttonStack.transform, (input) =>
      {
        if (int.TryParse(input, out int amount))
        {
          Cheats.Log($"Adding {amount} gold");
          cheats.AddMoney(amount, 0, 0);
        }
        else
        {
          Cheats.Log($"Invalid input for gold amount: {input}");
        }
      }, "Add Gold", "Gold amount");

      CreateInputField(buttonStack.transform, (input) =>
      {
        if (int.TryParse(input, out int amount))
        {
          Cheats.Log($"Setting player fragments to {amount}");
          cheats.SetRecipeFragments(amount);
        }
        else
        {
          Cheats.Log($"Invalid input for recipe fragment amount: {input}");
        }
      }, "Set fragments", "Fragment amount");

      CreateInputField(buttonStack.transform, (input) =>
      {
        if (float.TryParse(input, out float amount))
        {
          Cheats.Log($"Setting player speed to {amount}");
          cheats.SetPlayerWalkSpeed(amount);
        }
        else
        {
          Cheats.Log($"Invalid input for walk speed amount: {input}");
        }
      }, "Set walk Speed", "2.5");

      CreateInputField(buttonStack.transform, (input) =>
      {
        if (float.TryParse(input, out float amount))
        {
          Cheats.Log($"Setting player run multiplier speed to {amount}");
          cheats.SetPlayerRunSpeed(amount);
        }
        else
        {
          Cheats.Log($"Invalid input for run speed amount: {input}");
        }
      }, "Set Run Speed", "1.6");
    }
  }
}
