using BepInEx.Logging;
using HarmonyLib;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Travellers_Rest_Cheat_Menu
{
  internal class Cheats : MonoBehaviour
  {
    private static CommonReferences commonReferences;
    public static PlayerController PlayerControllerObj
    {
      get => PlayerController.GetPlayer(1);
    }

    public static PlayerInventory PlayerInventoryObj
    {
      get => PlayerInventory.GetPlayer(1);
    }

    private static ItemDatabaseAccessor ItemDatabaseAccessorObj
    {
      get => ItemDatabaseAccessor.GetInstance();
    }

    static internal ManualLogSource mls = BepInEx.Logging.Logger.CreateLogSource(modGuid);

    private const string modGuid = "TravellersRestCheatMenu";

    private List<(string name, int id)> items = new List<(string, int)>();

    public void Init()
    {
    }

    public static void Log(string msg, LogLevel level = LogLevel.Info)
    {
      mls?.Log(level, msg);
    }

    public Camera GetMainCamera()
    {
      if (commonReferences == null)
      {
        commonReferences = GameObject.FindObjectOfType<CommonReferences>();
        if (commonReferences == null)
        {
          Log("CommonReferences is null.", LogLevel.Error);
          return null;
        }
      }
      return commonReferences.GetMainCamera(0);
    }

    /// <summary>
    /// Adds an item to the specified player's inventory.
    /// If the inventory is null, it defaults to player 1's inventory.
    /// </summary>
    public bool AddItem(int item)
    {

      PlayerInventoryObj.AddItem(item);
      //inventory.AddItem(item);
      return true;
    }

    /// <summary>
    /// Dumps all items from the item database into the 'items' list.
    /// </summary>
    public void DumpItems()
    {
      if (ItemDatabaseAccessorObj == null)
      {
        Log("ItemDatabaseAccessor is null.", LogLevel.Error);
        return;
      }

      FieldInfo privateField = typeof(ItemDatabaseAccessor).GetField("itemDatabaseSO",
          BindingFlags.NonPublic | BindingFlags.Instance);

      if (privateField == null)
      {
        Log("Could not find 'itemDatabaseSO' field.", LogLevel.Error);
        return;
      }

      var itemDb = privateField.GetValue(ItemDatabaseAccessorObj) as ItemDatabase;
      if (itemDb == null)
      {
        Log("itemDatabaseSO is null or not of type ItemDatabase.", LogLevel.Error);
        return;
      }

      if (itemDb.items == null)
      {
        Log("itemDb.items is null.");
        return;
      }

      FieldInfo idFieldInfo = typeof(Item).GetField("id", BindingFlags.NonPublic | BindingFlags.Instance);
      if (idFieldInfo == null)
      {
        Log("Could not find 'id' field on Item.", LogLevel.Error);
        return;
      }

      foreach (var item in itemDb.items)
      {
        if (item == null)
        {
          Log("Encountered null item in itemDb.items.", LogLevel.Warning);
          continue;
        }

        object idObj = idFieldInfo.GetValue(item);
        if (idObj == null)
        {
          Log("Item 'id' field is null.", LogLevel.Warning);
          continue;
        }

        int id = (int)idObj;

        string itemName = LocalisationSystem.Get("Items/item_name_" + id);
        string itemDescription = LocalisationSystem.Get("Items/item_description_" + id);

        items.Add((itemName, id));
      }
    }

    /// <summary>
    /// Adds money to the player's balance.
    /// </summary>
    public bool AddMoney(int gold, int silver, int copper)
    {
      if (PlayerControllerObj == null)
      {
        Log("Cannot add money: PlayerController is null");
        return false;
      }

      MoneyCalc balance = Traverse.Create(Money.GetInstance()).Field("balance").GetValue<MoneyCalc>();
      if (balance == null)
      {
        Log("Cannot add money: balance is null");
        return false;
      }

      balance.Gold += gold;
      balance.Silver += silver;
      balance.Copper += copper;
      return true;
    }

    /// <summary>
    /// Cuts down all trees in the game.
    /// </summary>
    public void CutAllTrees()
    {
      if (PlayerControllerObj == null)
      {
        Log("Cannot cut trees: PlayerController is null");
        return;
      }

      StartCoroutine(CutAllTreesSequence());
    }

    /// <summary>
    /// Coroutine to cut down all trees with a delay to prevent performance issues.
    /// </summary>
    IEnumerator CutAllTreesSequence()
    {
      const float waitTime = 0.1f;

      Tree[] trees = GameObject.FindObjectsOfType<Tree>();
      for (int i = 0; i < trees.Length; i++)
      {
        Tree tree = trees[i];
        for (int j = 0; j < 6; j++)
        {
          tree.CutTree(1, true, true);
        }
        if (i % 20 == 0)
          yield return new WaitForSeconds(waitTime);
      }
    }

    /// <summary>
    /// Picks up all dropped items in the game.
    /// </summary>
    public void VacuumeAllItems()
    {
      if (PlayerControllerObj == null)
      {
        Log("Cannot vaccume items: PlayerController is null");
        return;
      }

      DroppedItem[] items = GameObject.FindObjectsOfType<DroppedItem>();
      foreach (var item in items)
      {
        item.PickUpDroppedItem(1);
      }
    }

    /// <summary>
    /// Harvests all plants in the game.
    /// </summary>
    public void HarvestAllPlants()
    {
      if (PlayerControllerObj == null)
      {
        Log("Cannot harvest plants: PlayerController is null");
        return;
      }

      StartCoroutine(HarvestSequence());
    }

    /// <summary>
    /// Coroutine to harvest all plants with a delay to prevent performance issues.
    /// </summary>
    private IEnumerator HarvestSequence()
    {
      const float waitTime = 0.01f;
      Log("Getting tavern map");
      GameObject tavernMap = GameObject.Find("TavernMap");
      if (tavernMap == null)
      {
        Log("TavernMap not found", LogLevel.Error);
        yield break;
      }

      Log("Getting outside");
      GameObject outSide = tavernMap.transform.Find("Outside").gameObject;
      if (outSide == null)
      {
        Log("Outside not found under TavernMap", LogLevel.Error);
        yield break;
      }

      GameObject forestGenerator = outSide.transform.Find("ForestGenerators").gameObject;
      if (forestGenerator == null)
      {
        Log("ForestGenerator not found under Outside", LogLevel.Error);
        yield break;
      }

      Log("Getting herb generator 1");
      GameObject herbGenerator1 = forestGenerator.transform.Find("HerbGenerator1").gameObject;
      if (herbGenerator1 == null)
      {
        Log("HerbGenerator1 not found under Outside", LogLevel.Error);
        yield break;
      }
      yield return BatchHarvestPlants(herbGenerator1, waitTime);

      Log("Getting herb generator 3");
      GameObject herbGenerator3 = forestGenerator.transform.Find("HerbGenerator3").gameObject;
      if (herbGenerator3 == null)
      {
        Log("HerbGenerator3 not found under Outside", LogLevel.Error);
        yield break;
      }
      yield return BatchHarvestPlants(herbGenerator3, waitTime);

      Harvestable[] otherPlants = Resources.FindObjectsOfTypeAll<Harvestable>();
      foreach (var plant in otherPlants)
      {
        if (plant.isHarvestable)
        {
          try
          {
            plant.Harvest(1);
          }
          catch (System.Exception)
          {
            // Log($"Error harvesting plant: {e.Message}", LogLevel.Error);
          }
          yield return new WaitForSeconds(waitTime);
        }
      }

    }

    /// <summary>
    /// Coroutine to batch harvest plants under a parent GameObject.
    /// </summary>
    IEnumerator BatchHarvestPlants(GameObject parent, float waitTime = 0.01f)
    {
      List<GameObject> children = new List<GameObject>();
      foreach (Transform child in parent.transform)
        children.Add(child.gameObject);
      int size = parent.transform.childCount;
      for (int i = 0; i < size; i++)
      {
        GameObject child = children[i];
        Harvestable plant = child.GetComponent<Harvestable>();
        if (plant != null && plant.isHarvestable)
        {
          try
          {
            plant.Harvest(1);
          }
          catch (System.Exception e)
          {
            Log($"Error harvesting plant batch: {e.Message}", LogLevel.Error);
          }
          if (i % 50 == 0)
            yield return new WaitForSeconds(waitTime);
        }
      }
    }

    /// <summary>
    /// Harvests all rocks in the game.
    /// </summary>
    public void HarvestAllRocks()
    {
      if (PlayerControllerObj == null)
      {
        Log("Cannot harvest rocks: PlayerController is null");
        return;
      }

      Rock[] rocks = GameObject.FindObjectsOfType<Rock>();
      foreach (var rock in rocks)
      {
        rock.Chop(1, 10, true);
      }
    }

    /// <summary>
    /// Sets the player's walk speed.
    /// </summary>
    public void SetPlayerWalkSpeed(float speed)
    {
      if (PlayerControllerObj != null)
        PlayerControllerObj.speed = speed;
      else
        Log("PlayerController is null, cannot set walk speed", LogLevel.Error);
    }

    /// <summary>
    /// Sets the player's run speed.
    /// </summary>
    public void SetPlayerRunSpeed(float speed)
    {
      if (PlayerControllerObj != null)
        PlayerControllerObj.sprintMultiplier = speed;
      else
        Log("PlayerController is null, cannot set run speed", LogLevel.Error);
    }

    /// <summary>
    /// Enables or disables player collision.
    /// </summary>
    public void SetPlayerCollision(bool enabled)
    {
      if (PlayerControllerObj != null)
      {
        CapsuleCollider2D collider = PlayerControllerObj.GetComponent<CapsuleCollider2D>();
        if (collider != null)
        {
          collider.enabled = enabled;
        }
        else
        {
          Log("PlayerController collider is null, cannot set collision", LogLevel.Error);
        }
      }
      else
      {
        Log("PlayerController is null, cannot set collision", LogLevel.Error);
      }
    }

    /// <summary>
    /// Sets the number of recipe fragments the player has.
    /// </summary>
    public void SetRecipeFragments(int amount)
    {
      if (PlayerInventoryObj != null)
      {
        RecipesManager.recipeFragments = amount;
      }
      else
      {
        Log("PlayerInventory is null, cannot set recipe fragments", LogLevel.Error);
      }
    }

    /// <summary>
    /// Sets the player's tavern reputation to the maximum milestone.
    /// </summary>
    public void MaxReputationMilestone()
    {
      if (PlayerControllerObj != null)
      {

        TavernReputation.AddReputationPoints(90000000);
      }
      else
      {
        Log("PlayerController is null, cannot set reputation milestone", LogLevel.Error);
      }
    }

    /// <summary>
    /// Grows all plants in the game to their mature state.
    /// </summary>
    public void GrowAllPlants()
    {
      if (PlayerControllerObj == null)
      {
        Log("Cannot grow plants: PlayerController is null");
        return;
      }
      Growable[] plants = GameObject.FindObjectsOfType<Growable>();
      foreach (var plant in plants)
      {

        // some plants get stuck in an infinite growing loop, so limit to 20 growth attempts
        for (int i = 0; i < 20; i++)
        {
          plant.GrowPlant();
          if (plant.grown) break;
        }
      }

      GameObject ForestGenerators = GameObject.Find("TavernMap/Outside/ForestGenerators");

      if (ForestGenerators == null)
      {
        Log("ForestGenerators not found", LogLevel.Error);
        return;
      }

      GameObject TreeGenerator0 = ForestGenerators.transform.Find("TreeGenerator0").gameObject;
      if (TreeGenerator0 == null)
      {
        Log("TreeGenerator0 not found", LogLevel.Error);
        return;
      }
      foreach (Transform child in TreeGenerator0.transform)
      {
        if (child.TryGetComponent<Tree>(out Tree tree))
        {
          tree.SetCurrentAge(3);
        }
      }


      GameObject TreeGenerator2 = ForestGenerators.transform.Find("TreeGenerator2").gameObject;

      if (TreeGenerator2 == null)
      {
        Log("TreeGenerator1 not found", LogLevel.Error);
        return;
      }

      foreach (Transform child in TreeGenerator2.transform)
      {
        if (child.TryGetComponent<Tree>(out Tree tree))
        {
          tree.SetCurrentAge(3);
        }
      }
    }

    /// <summary>
    /// Retrieves the full list of items from the item database.
    /// </summary>
    public Item[] GetItemList()
    {

      Dictionary<int, Item> itemDict = new Dictionary<int, Item>();

      FieldInfo privateField = typeof(ItemDatabaseAccessor).GetField("itemDatabaseSO",
          BindingFlags.NonPublic | BindingFlags.Instance);

      if (privateField == null)
      {
        Log("Could not find 'itemDatabaseSO' field.", LogLevel.Error);
        return new Item[0];
      }

      var itemDb = privateField.GetValue(ItemDatabaseAccessorObj) as ItemDatabase;
      if (itemDb == null)
      {
        Log("itemDatabaseSO is null or not of type ItemDatabase.", LogLevel.Error);
        return new Item[0];
      }

      if (itemDb.items == null)
      {
        Log("itemDb.items is null.");
        return new Item[0];
      }

      return itemDb.items;
    }

    /// <summary>
    /// Maximizes the stack size of all items in the player's inventory.
    /// </summary>
    public void MaxInventory()
    {
      if (PlayerInventoryObj != null)
      {
        // "GameplayUI/MainUI/MainPanelUI/MainPanelUI/MainInventoryUI/ContentMainInventory/Slots";
        GameObject slotsGO = GameObject.Find("GameplayUI/MainUI/MainPanelUI/MainPanelUI/MainInventoryUI/ContentMainInventory/Slots");
        if (slotsGO != null)
        {
          foreach (Transform slot in slotsGO.transform)
          {
            SlotUI inventorySlot = slot.GetComponent<SlotUI>();
            if (inventorySlot == null)
            {
              Log("SlotUI component missing on slot", LogLevel.Warning);
              continue;
            }

            Slot slotData = Traverse.Create(inventorySlot).Field("slot").GetValue<Slot>();
            if (slotData == null)
            {
              Log("Slot data is null", LogLevel.Warning);
              continue;
            }

            if (slotData.itemInstance == null)
            {
              Log("ItemInstance is null", LogLevel.Warning);
              continue;
            }

            Item item = Traverse.Create(slotData.itemInstance).Field("item").GetValue<Item>();
            if (item == null)
            {
              // Ignore empty slots
              // Log("Item is null", LogLevel.Warning);
              continue;
            }

            slotData.Stack = item.amountStack;
          }
        }
        else
        {
          Log("Slots GameObject not found", LogLevel.Error);
        }
      }
    }
  }
}
