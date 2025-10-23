using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Travellers_Rest_Cheat_Menu
{
  internal class UISpawnItems : UI
  {

    override public void Init()
    {
    }

    override public void Update()
    {
      CreateCanvasUI();
    }

    override public void Toggle()
    {
    }

    public void SetPanelPosition(Vector2 anchoredPosition)
    {
    }

    override public void CreateCanvasUI()
    {
      Cheats.Log("Creating Spawn Items Panel.");

      const float panelButtonSize = 100;
      const float panelWidth = 1000f;
      const float panelHeight = 1000f;
      const int columns = 9;
      const int spacing = 10;

      var results = CreatePanel("MainPanel", new Vector2(panelWidth + spacing + 35, panelHeight));
      Panel = results.Item1;
      GameObject innerPanel = results.Item2;
      RectTransform rt = Panel.GetComponent<RectTransform>();
      rt.anchoredPosition = new Vector2(0, 0);
      rt.anchorMin = new Vector2(1, 1);
      rt.anchorMax = new Vector2(1, 1);
      rt.pivot = new Vector2(1, 1);

      (GameObject grid, ScrollRect scroll) = UIFactory.CreateScrollableGrid(
          innerPanel.transform,
          new Vector2(panelButtonSize, panelButtonSize),
          new Vector2(spacing, spacing),
          columns
      );

      int itemsInGrid = 0;

      Cheats.Log($"getting all items");

      Item[] allItems = cheats.GetItemList(); ;
      Cheats.Log($"found {allItems.Length} items");

      for (int i = 0; i < allItems.Length; i++)
      {
        Item item = allItems[i];

        FieldInfo idFieldInfo = typeof(Item).GetField("id", BindingFlags.NonPublic | BindingFlags.Instance);

        object idObj = idFieldInfo.GetValue(item);
        int id = (int)idObj;
        string itemName = LocalisationSystem.Get("Items/item_name_" + id);

        if (item.icon == null && item.sprite)
        {
          continue;
        }

        itemsInGrid += 1;
        var Button = UIFactory.CreateButton(grid.transform, $"{itemName}", UIFactory.FontAssest, () =>
            {
              Cheats.Log($"Spawning item: {item.name}");

              cheats.AddItem(id);
            });

        var image = Button.GetComponent<Image>();
        if (item.icon != null)
        {
          image.sprite = item.icon;
        }
        else if (item.sprite != null)
        {
          image.sprite = item.sprite;
        }
        var text = Button.transform.Find("TMP_Text").gameObject;
        var ButtonRT = text.GetComponent<RectTransform>();
        ButtonRT.anchoredPosition = new Vector2(.5f, 0);
        ButtonRT.anchorMin = new Vector2(0, 0);
        ButtonRT.anchorMax = new Vector2(1, 0);
        ButtonRT.pivot = new Vector2(0.5f, 0);
        ButtonRT.sizeDelta = new Vector2(0, 30);
        var textComponent = text.GetComponent<TextMeshProUGUI>();
        textComponent.enableWordWrapping = true;
        textComponent.enableAutoSizing = false;
        textComponent.fontSize = 18;
        textComponent.color = Color.white;

        textComponent.fontMaterial.SetColor("_OutlineColor", Color.black);
        textComponent.fontMaterial.SetFloat("_OutlineWidth", 0.5f);
        textComponent.fontMaterial.SetFloat("_FaceDilate", 0.2f);
      }


      int itemCount = allItems.Length;
      int rows = Mathf.CeilToInt(itemsInGrid / (float)columns);
      float height = rows * (panelButtonSize + spacing);
      RectTransform gridRT = grid.GetComponent<RectTransform>();
      gridRT.anchorMin = new Vector2(0, 1);
      gridRT.anchorMax = new Vector2(1, 1);
      gridRT.pivot = new Vector2(0, 1);
      gridRT.sizeDelta = new Vector2(panelWidth, height);

    }
  }
}
