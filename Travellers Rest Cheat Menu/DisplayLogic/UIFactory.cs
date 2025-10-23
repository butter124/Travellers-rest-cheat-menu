using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
namespace Travellers_Rest_Cheat_Menu
{

  public static class UIFactory
  {
    private static Sprite PanelSprite;
    private static Sprite InnerPanelSprite;
    private static Sprite OptionPanelSprite;
    private static Sprite ButtonSprite;
    private static Texture2D AtlasTexture;
    private static Sprite ToggleOn;
    private static Sprite ToggleOff;
    public static TMP_FontAsset FontAssest;
    private static Sprite SelectedSprite;
    private static Sprite InputFieldSprite;
    private static Sprite HandleSprite;
    private static Sprite ScrollbarSprite;


    public static void Init()
    {
      AtlasTexture = Resources.FindObjectsOfTypeAll<Texture2D>()
          .FirstOrDefault(tex => tex.name == "UI_Atlas");

      if (AtlasTexture == null) return;

      PanelSprite = Sprite.Create(
          AtlasTexture,
          new Rect(672, 1016, 32, 32), // subrect
          new Vector2(16.0f, 16.0f), // pivot
          48, // pixels per unit
          0, // extrude
          SpriteMeshType.FullRect, // mesh type
          new Vector4(7, 10, 7, 8) // border for 9-slice
      );
      InnerPanelSprite = Sprite.Create(
          AtlasTexture,
          new Rect(671, 935, 34, 34), // subrect
          new Vector2(17.0f, 17.0f), // pivot
          48, // pixels per unit
          0, // extrude
          SpriteMeshType.FullRect, // mesh type
          new Vector4(14, 14, 14, 15) // border for 9-slice
      );
      OptionPanelSprite = Sprite.Create(
          AtlasTexture,
          new Rect(712, 840, 32, 32), // subrect
          new Vector2(16.0f, 16.0f), // pivot
          48, // pixels per unit
          0, // extrude
          SpriteMeshType.FullRect, // mesh type
          new Vector4(10, 11, 10, 11) // border for 9-slice
      );
      ButtonSprite = Sprite.Create(
          AtlasTexture,
          new Rect(128, 1521, 37, 31), // the main sprite rect from atlas
          new Vector2(18.5f / 37f, 15.5f / 31f), // normalized pivot
          48,
          0,
          SpriteMeshType.FullRect,
          new Vector4(11, 15, 11, 14)
      );
      ToggleOn = Sprite.Create(
          AtlasTexture,
          new Rect(849, 793, 30, 16), // subrect
          new Vector2(15, 8), // pivot
          48, // pixels per unit
          0, // extrude
          SpriteMeshType.FullRect, // mesh type
          new Vector4(0, 0, 0, 0) // border for 9-slice
      );
      ToggleOff = Sprite.Create(
          AtlasTexture,
          new Rect(849, 776, 30, 16), // subrect
          new Vector2(15, 8), // pivot
          48, // pixels per unit
          0, // extrude
          SpriteMeshType.FullRect, // mesh type
          new Vector4(0, 0, 0, 0) // border for 9-slice
      );
      SelectedSprite = Sprite.Create(
          AtlasTexture,
          new Rect(672, 816, 32, 32), // subrect
          new Vector2(16.0f, 16.0f), // pivot
          48, // pixels per unit
          0, // extrude
          SpriteMeshType.FullRect, // mesh type
          new Vector4(15, 15, 15, 15) // border for 9-slice
      );
      InputFieldSprite = Sprite.Create(
          AtlasTexture,
          new Rect(912, 859, 32, 13), // subrect
          new Vector2(16.0f, 16.0f), // pivot
          48, // pixels per unit
          0, // extrude
          SpriteMeshType.FullRect, // mesh type
          new Vector4(3, 3, 3, 3) // border for 9-slice
      );
      HandleSprite = Sprite.Create(
          AtlasTexture,
          new Rect(656, 888, 8, 40), // subrect
          new Vector2(4.0f, 20.0f), // pivot
          48, // pixels per unit
          0, // extrude
          SpriteMeshType.FullRect, // mesh type
          new Vector4(2, 20, 2, 19) // border for 9-slice
      );
      ScrollbarSprite = Sprite.Create(
          AtlasTexture,
          new Rect(658, 848, 8, 32), // subrect
          new Vector2(4.0f, 16.0f), // pivot
          48, // pixels per unit
          0, // extrude
          SpriteMeshType.FullRect, // mesh type
          new Vector4(0, 2, 0, 2) // border for 9-slice
      );


      FontAssest = Resources.FindObjectsOfTypeAll<TMP_FontAsset>()
        .FirstOrDefault(f => f.name == "Saira Condensed SemiBold Static");

    }

    public static (GameObject, GameObject) CreatePanel(Transform parent, string name, Vector2 size)
    {
      GameObject panelGO = new GameObject(name);
      panelGO.transform.SetParent(parent, false);

      RectTransform rt = panelGO.AddComponent<RectTransform>();
      rt.sizeDelta = size;

      Image img = panelGO.AddComponent<Image>();
      img.color = new Color(1, 1, 1, 1); ;

      img.sprite = PanelSprite;
      img.type = Image.Type.Sliced;

      // inner pannel
      GameObject innerPanelGO = new GameObject("InnerPanel");
      innerPanelGO.transform.SetParent(panelGO.transform, false);
      RectTransform innerRT = innerPanelGO.AddComponent<RectTransform>();
      innerRT.anchorMin = Vector2.zero;
      innerRT.anchorMax = Vector2.one;
      innerRT.offsetMin = new Vector2(20, 25);
      innerRT.offsetMax = new Vector2(-20, -20);

      Image innerImg = innerPanelGO.AddComponent<Image>();
      innerImg.color = new Color(1, 1, 1, 1);
      innerImg.sprite = InnerPanelSprite;
      innerImg.type = Image.Type.Sliced;

      return (panelGO, innerPanelGO);
    }

    public enum OptionPanelLayout
    {
      Vertical,
      Horizontal
    }

    public static GameObject CreateOptionPanel(Transform parent, string name, OptionPanelLayout layout = OptionPanelLayout.Vertical)
    {
      GameObject panelGO = new GameObject(name);
      panelGO.transform.SetParent(parent, false);

      RectTransform rt = panelGO.AddComponent<RectTransform>();
      rt.pivot = new Vector2(0.5f, 0.5f);
      rt.anchorMin = Vector2.zero;
      rt.anchorMax = Vector2.one;
      rt.anchoredPosition = Vector2.zero;
      rt.sizeDelta = new Vector2(0, 0);

      Image img = panelGO.AddComponent<Image>();
      img.sprite = OptionPanelSprite;
      img.type = Image.Type.Sliced;
      img.color = Color.white;


      LayoutElement layoutElement = panelGO.AddComponent<LayoutElement>();
      layoutElement.minHeight = 50;
      layoutElement.minWidth = 50;
      layoutElement.preferredHeight = 50;
      layoutElement.preferredWidth = 90;
      layoutElement.flexibleHeight = 0;

      if (layout == OptionPanelLayout.Vertical)
      {
        VerticalLayoutGroup vertLayout = panelGO.AddComponent<VerticalLayoutGroup>();
        vertLayout.padding = new RectOffset(10, 10, 10, 10);
        vertLayout.childControlHeight = true;
        vertLayout.childControlWidth = true;
      }
      else
      {
        HorizontalLayoutGroup horiLayout = panelGO.AddComponent<HorizontalLayoutGroup>();
        horiLayout.padding = new RectOffset(10, 10, 10, 10);
        horiLayout.childControlHeight = true;
        horiLayout.childControlWidth = true;
      }

      return panelGO;
    }


    public static (GameObject grid, ScrollRect scroll) CreateScrollableGrid(
        Transform parent,
        Vector2 cellSize,
        Vector2 spacing,
        int columns
    )
    {
      // Scroll View
      GameObject scrollGO = new GameObject("ScrollView", typeof(RectTransform), typeof(ScrollRect));
      scrollGO.transform.SetParent(parent, false);
      RectTransform scrollRT = scrollGO.GetComponent<RectTransform>();
      scrollRT.anchorMin = new Vector2(0, 0);
      scrollRT.anchorMax = new Vector2(1, 1);
      scrollRT.pivot = new Vector2(0.5f, 0.5f);
      scrollRT.anchoredPosition = Vector2.zero;
      scrollRT.offsetMin = Vector2.zero;
      scrollRT.offsetMax = Vector2.zero;

      // Viewport
      GameObject viewportGO = new GameObject("Viewport", typeof(RectTransform), typeof(Mask), typeof(Image));
      viewportGO.transform.SetParent(scrollGO.transform, false);
      RectTransform viewportRT = viewportGO.GetComponent<RectTransform>();
      viewportRT.anchorMin = new Vector2(0, 0);
      viewportRT.anchorMax = new Vector2(1, 1);
      viewportRT.pivot = new Vector2(0.5f, 0.5f);
      viewportRT.anchoredPosition = Vector2.zero;
      viewportRT.offsetMin = Vector2.zero;
      viewportRT.offsetMax = Vector2.zero;
      viewportGO.GetComponent<Image>().color = new Color(1, 1, 1, 1);
      viewportGO.GetComponent<Mask>().showMaskGraphic = false;

      // Content (Grid)
      GameObject contentGO = new GameObject("GridContent", typeof(RectTransform), typeof(GridLayoutGroup));
      contentGO.transform.SetParent(viewportGO.transform, false);
      RectTransform contentRT = contentGO.GetComponent<RectTransform>();
      contentRT.anchorMin = new Vector2(0, 1);
      contentRT.anchorMax = new Vector2(0, 1);
      contentRT.pivot = new Vector2(0, 1);
      contentRT.anchoredPosition = Vector2.zero;
      contentRT.sizeDelta = Vector2.zero; // will be set after injection

      GridLayoutGroup grid = contentGO.GetComponent<GridLayoutGroup>();
      grid.cellSize = cellSize;
      grid.spacing = spacing;
      grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
      grid.constraintCount = columns;
      grid.childAlignment = TextAnchor.UpperLeft;

      // ScrollRect setup
      ScrollRect scroll = scrollGO.GetComponent<ScrollRect>();
      scroll.content = contentRT;
      scroll.viewport = viewportRT;
      scroll.horizontal = false;
      scroll.vertical = true;
      scroll.movementType = ScrollRect.MovementType.Clamped;
      scroll.scrollSensitivity = 50f;

      // Scroll bar
      GameObject scrollbarGO = new GameObject("Scrollbar", typeof(RectTransform), typeof(Scrollbar), typeof(Image));
      var scrollbarRT = scrollbarGO.GetComponent<RectTransform>();
      scrollbarRT.SetParent(scrollGO.transform, false);
      scrollbarRT.anchorMin = new Vector2(1, 0);
      scrollbarRT.anchorMax = new Vector2(1, 1);
      scrollbarRT.pivot = new Vector2(0.5f, 0.5f);
      scrollbarRT.anchoredPosition = new Vector2(-10, 0);
      //scrollbarRT.sizeDelta = new Vector2(20, 0);
      // Width is fixed via offsetMin.x
      scrollbarRT.offsetMin = new Vector2(-20, 10);  // 20px wide, 10px bottom padding
      scrollbarRT.offsetMax = new Vector2(0, -10);   // 0px from right edge, 10px top padding

      Image scrollbarImage = scrollbarGO.GetComponent<Image>();
      scrollbarImage.sprite = ScrollbarSprite;
      // scrollbarImage.color = new Color(1, 1, 1, 0.5f);
      Scrollbar scrollbar = scrollbarGO.GetComponent<Scrollbar>();
      scrollbar.direction = Scrollbar.Direction.BottomToTop;
      scrollbar.targetGraphic = scrollbarImage;

      // Scrollbar handle
      GameObject handleGO = new GameObject("Handle", typeof(RectTransform), typeof(Image));
      handleGO.transform.SetParent(scrollbarGO.transform, false);
      RectTransform handleRT = handleGO.GetComponent<RectTransform>();
      handleRT.anchorMin = new Vector2(0, 0);
      handleRT.anchorMax = new Vector2(1, 1);
      handleRT.pivot = new Vector2(0.5f, 0.5f);
      handleRT.anchoredPosition = Vector2.zero;
      handleRT.sizeDelta = Vector2.zero;
      Image handleImage = handleGO.GetComponent<Image>();
      handleImage.sprite = HandleSprite;
      // handleImage.color = new Color(1, 1, 1, 1);
      scrollbar.handleRect = handleRT;
      scroll.verticalScrollbar = scrollbar;

      scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
      scroll.verticalScrollbarSpacing = -5;

      return (contentGO, scroll);
    }


    public static GameObject CreateVerticalStacker(Transform parent, string name, int spacing = 10, bool expandWidth = true)
    {
      GameObject stackGO = new GameObject(name);
      stackGO.transform.SetParent(parent, false);

      RectTransform rt = stackGO.AddComponent<RectTransform>();
      rt.pivot = new Vector2(0.5f, 0.5f);
      rt.anchorMin = Vector2.zero;
      rt.anchorMax = Vector2.one;
      rt.anchoredPosition = Vector2.zero;
      rt.sizeDelta = new Vector2(0, 0);
      rt.offsetMin = new Vector2(10, 10);
      rt.offsetMax = new Vector2(-10, -10);

      VerticalLayoutGroup layout = stackGO.AddComponent<VerticalLayoutGroup>();
      layout.spacing = spacing;
      layout.childAlignment = TextAnchor.UpperCenter;
      layout.childControlWidth = true;
      layout.childControlHeight = true;
      layout.childForceExpandWidth = expandWidth;
      layout.childForceExpandHeight = false;

      return stackGO;
    }

    public static GameObject CreateHorizontalStacker(Transform parent, string name, int spacing = 10, bool expandWidth = true)
    {
      GameObject stackGO = new GameObject(name);
      stackGO.transform.SetParent(parent, false);

      RectTransform rt = stackGO.AddComponent<RectTransform>();
      rt.pivot = new Vector2(0.5f, 0.5f);
      rt.anchorMin = Vector2.zero;
      rt.anchorMax = Vector2.one;
      rt.anchoredPosition = Vector2.zero;
      rt.sizeDelta = new Vector2(0, 0);
      rt.offsetMin = new Vector2(10, 10);
      rt.offsetMax = new Vector2(-10, -10);

      HorizontalLayoutGroup layout = stackGO.AddComponent<HorizontalLayoutGroup>();
      layout.spacing = spacing;
      layout.childAlignment = TextAnchor.UpperCenter;
      layout.childControlWidth = true;
      layout.childControlHeight = true;
      layout.childForceExpandWidth = expandWidth;
      layout.childForceExpandHeight = false;

      return stackGO;
    }


    public static GameObject CreateButton(Transform parent, string label, TMP_FontAsset font, UnityEngine.Events.UnityAction onClick)
    {
      GameObject buttonGO = new GameObject("Button");
      buttonGO.transform.SetParent(parent, false);

      Button button = buttonGO.AddComponent<Button>();
      Image img = buttonGO.AddComponent<Image>();

      img.sprite = ButtonSprite;
      img.type = Image.Type.Sliced;

      GameObject text = CreateTextMeshPro(buttonGO.transform, label);

      button.onClick.AddListener(onClick);

      RectTransform rt = buttonGO.GetComponent<RectTransform>();
      rt.anchorMin = new Vector2(0, 0);
      rt.anchorMax = new Vector2(1, 1);
      rt.pivot = new Vector2(.5f, .5f);

      LayoutElement layout = buttonGO.AddComponent<LayoutElement>();
      layout.minHeight = 0;
      layout.minWidth = 0;
      layout.preferredHeight = -1;
      layout.flexibleHeight = 0;

      GameObject selectedGO = CreateSelected(buttonGO.transform);
      selectedGO.SetActive(false);

      return buttonGO;
    }


    public static GameObject CreateToggle(Transform parent, string label, Font font, UnityAction<bool> onClick)
    {
      GameObject toggleGO = new GameObject("Toggle");
      toggleGO.transform.SetParent(parent, false);

      // Root RectTransform
      RectTransform rt = toggleGO.AddComponent<RectTransform>();
      rt.anchorMin = new Vector2(0, 0);
      rt.anchorMax = new Vector2(1, 1);
      rt.sizeDelta = new Vector2(0, 0);
      rt.anchoredPosition = Vector2.zero;

      Toggle toggle = toggleGO.AddComponent<Toggle>();
      toggle.isOn = false;

      // Knob (acts as the sliding graphic)
      GameObject knobGO = new GameObject("Knob");
      knobGO.transform.SetParent(toggleGO.transform, false);
      Image knobImage = knobGO.AddComponent<Image>();
      knobImage.sprite = toggle.isOn ? ToggleOn : ToggleOff; // assign your knob sprite
      RectTransform knobRT = knobGO.GetComponent<RectTransform>();
      knobRT.anchorMin = new Vector2(1, .5f);
      knobRT.anchorMax = new Vector2(1, .5f);
      knobRT.sizeDelta = new Vector2(60, 30);
      knobRT.pivot = new Vector2(1, 0.5f);
      knobRT.anchoredPosition = new Vector2(-10, 0);
      // knobRT.offsetMin = new Vector2(-30, -8);
      // knobRT.offsetMax = new Vector2(-5, 8);

      toggle.graphic = null;
      toggle.targetGraphic = knobImage;

      // Label
      GameObject labelGO = CreateTextMeshPro(toggleGO.transform, label, 16, Color.black);

      RectTransform labelRT = labelGO.GetComponent<RectTransform>();
      labelRT.anchorMin = new Vector2(0, 0);
      labelRT.anchorMax = new Vector2(.5f, 1);
      labelRT.offsetMin = new Vector2(0, 0);
      labelRT.offsetMax = new Vector2(0, 0);
      labelRT.sizeDelta = new Vector2(0, 0);

      // Auto sizer
      LayoutElement layout = toggleGO.AddComponent<LayoutElement>();
      layout.preferredWidth = 60;
      layout.preferredHeight = 30;
      layout.minHeight = 30;
      layout.minWidth = 60;

      toggle.onValueChanged.AddListener(isOn =>
      {
        knobImage.sprite = isOn ? ToggleOn : ToggleOff;
      });
      // Callback
      toggle.onValueChanged.AddListener(onClick);

      return toggleGO;
    }


    public static GameObject CreateTextMeshPro(
        Transform parent,
        string content,
        int fontSize = 16,
        Color? color = null,
        Color? outlineColor = null,
        TextAlignmentOptions alignment = TextAlignmentOptions.Center)
    {
      var go = new GameObject("TMP_Text");
      go.transform.SetParent(parent, false);

      var text = go.AddComponent<TextMeshProUGUI>();
      text.text = content;
      text.font = FontAssest;
      text.fontSize = fontSize;
      text.alignment = alignment;
      text.color = color ?? new Color(0.8157f, 0.8745f, 0.8863f, 1f);
      text.enableWordWrapping = false;
      text.enableAutoSizing = true;
      text.fontSizeMin = 8;
      text.fontSizeMax = 24;
      text.enableKerning = true;
      text.isOrthographic = true;

      // Optional: Outline setup
      //text.fontMaterial = new Material(FontAssest.material);
      text.fontMaterial.SetColor("_OutlineColor", outlineColor ?? Color.black);
      text.fontMaterial.SetFloat("_OutlineWidth", 0.2f);

      // Cheats.Log($"Created TMP Text: {content}");
      RectTransform rt = go.GetComponent<RectTransform>();
      rt.anchorMin = Vector2.zero;
      rt.anchorMax = Vector2.one;
      rt.offsetMin = Vector2.zero;
      rt.offsetMax = Vector2.zero;
      rt.sizeDelta = Vector2.zero;
      rt.anchoredPosition = Vector2.zero;
      rt.pivot = new Vector2(0.5f, 0.5f);
      rt.sizeDelta = new Vector2(0, 0);

      return go;
    }

    public static GameObject CreateSelected(Transform parent)
    {
      GameObject selectedGO = new GameObject("Selected");
      selectedGO.transform.SetParent(parent, false);

      Image img = selectedGO.AddComponent<Image>();
      img.sprite = SelectedSprite;
      img.type = Image.Type.Sliced;
      img.color = new Color(1, 1, 1, 1);

      RectTransform rt = selectedGO.GetComponent<RectTransform>();
      rt.anchorMin = Vector2.zero;
      rt.anchorMax = Vector2.one;
      rt.offsetMin = new Vector2(0, -2);
      rt.offsetMax = new Vector2(0, 3);
      rt.sizeDelta = new Vector2(0, 5);

      return selectedGO;
    }

    public static Text CreateText(Transform parent, string content, Font font, int fontSize, Color color, TextAnchor alignment)
    {
      GameObject textGO = new GameObject("Text");
      textGO.transform.SetParent(parent, false);

      Text text = textGO.AddComponent<Text>();
      text.text = content;
      text.font = font;
      text.fontSize = fontSize;
      text.color = color;
      text.alignment = alignment;

      RectTransform rt = textGO.GetComponent<RectTransform>();
      rt.anchorMin = Vector2.zero;
      rt.anchorMax = Vector2.one;
      rt.offsetMin = Vector2.zero;
      rt.offsetMax = Vector2.zero;

      return text;
    }

    public static GameObject CreateDropdown(Transform parent, string name, List<string> options)
    {
      // Root dropdown GameObject
      GameObject dropdownGO = new GameObject(name);
      dropdownGO.transform.SetParent(parent, false);
      var dropdownRT = dropdownGO.AddComponent<RectTransform>();
      dropdownRT.sizeDelta = new Vector2(160, 30);

      var image = dropdownGO.AddComponent<Image>();
      image.color = Color.white;

      var dropdown = dropdownGO.AddComponent<Dropdown>();
      dropdown.targetGraphic = image;

      // Label
      GameObject labelGO = new GameObject("Label");
      labelGO.transform.SetParent(dropdownGO.transform, false);
      var label = labelGO.AddComponent<Text>();
      label.text = options.Count > 0 ? options[0] : "Select";
      label.alignment = TextAnchor.MiddleLeft;
      label.color = Color.black;
      label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
      dropdown.captionText = label;

      // Arrow
      GameObject arrowGO = new GameObject("Arrow");
      arrowGO.transform.SetParent(dropdownGO.transform, false);
      var arrow = arrowGO.AddComponent<Text>();
      arrow.text = "▼";
      arrow.alignment = TextAnchor.MiddleRight;
      arrow.color = Color.black;
      arrow.font = Resources.GetBuiltinResource<Font>("Arial.ttf");

      // Template
      GameObject templateGO = new GameObject("Template");
      templateGO.transform.SetParent(dropdownGO.transform, false);
      templateGO.SetActive(false);
      var templateRT = templateGO.AddComponent<RectTransform>();
      templateRT.anchorMin = new Vector2(0, 0);
      templateRT.anchorMax = new Vector2(1, 0);
      templateRT.pivot = new Vector2(0.5f, 1);
      templateRT.sizeDelta = new Vector2(160, 150);

      var templateImage = templateGO.AddComponent<Image>();
      templateImage.color = new Color(0.9f, 0.9f, 0.9f);

      // Scroll View
      GameObject viewportGO = new GameObject("Viewport");
      viewportGO.transform.SetParent(templateGO.transform, false);
      var viewportRT = viewportGO.AddComponent<RectTransform>();
      viewportRT.anchorMin = Vector2.zero;
      viewportRT.anchorMax = Vector2.one;
      viewportRT.sizeDelta = Vector2.zero;

      var mask = viewportGO.AddComponent<Mask>();
      mask.showMaskGraphic = false;
      var viewportImage = viewportGO.AddComponent<Image>();
      viewportImage.color = Color.clear;

      // Content
      GameObject contentGO = new GameObject("Content");
      contentGO.transform.SetParent(viewportGO.transform, false);
      var contentRT = contentGO.AddComponent<RectTransform>();
      contentRT.anchorMin = new Vector2(0, 1);
      contentRT.anchorMax = new Vector2(1, 1);
      contentRT.pivot = new Vector2(0.5f, 1);
      contentRT.sizeDelta = new Vector2(160, 30 * options.Count);

      // Option Item (Toggle)
      GameObject itemGO = new GameObject("Item");
      itemGO.transform.SetParent(contentGO.transform, false);
      var toggle = itemGO.AddComponent<Toggle>();
      var itemImage = itemGO.AddComponent<Image>();
      itemImage.color = Color.white;

      GameObject itemLabelGO = new GameObject("Item Label");
      itemLabelGO.transform.SetParent(itemGO.transform, false);
      var itemLabel = itemLabelGO.AddComponent<Text>();
      itemLabel.text = "Option";
      itemLabel.alignment = TextAnchor.MiddleLeft;
      itemLabel.color = Color.black;
      itemLabel.font = Resources.GetBuiltinResource<Font>("Arial.ttf");

      toggle.targetGraphic = itemImage;
      toggle.graphic = itemLabel;
      dropdown.itemText = itemLabel;
      dropdown.itemImage = itemImage;

      // Assign hierarchy
      dropdown.template = templateRT;
      dropdown.options = new List<Dropdown.OptionData>();
      foreach (var option in options)
      {
        dropdown.options.Add(new Dropdown.OptionData(option));
      }

      return dropdownGO;
    }
    public static GameObject CreateInputBox(Transform parent, string placeholderText)
    {
      // Background / root
      GameObject inputFieldGO = new GameObject("InputField");
      inputFieldGO.layer = LayerMask.NameToLayer("UI");
      inputFieldGO.transform.SetParent(parent, false);
      var inputFieldRT = inputFieldGO.AddComponent<RectTransform>();
      inputFieldRT.sizeDelta = new Vector2(160, 30);

      var image = inputFieldGO.AddComponent<Image>();
      image.sprite = InputFieldSprite;
      image.type = Image.Type.Sliced;
      image.color = Color.white;
      image.raycastTarget = true;

      // TMP InputField
      var inputField = inputFieldGO.AddComponent<TMP_InputField>();
      inputField.enabled = false;
      inputField.interactable = true;
      inputField.customCaretColor = true;
      inputField.caretColor = Color.white;
      inputField.selectionColor = new Color(0.6588f, 0.8078f, 1f, 0.7529f);
      inputField.text = "";
      inputField.lineType = TMP_InputField.LineType.SingleLine;
      inputField.caretWidth = 2;
      inputField.caretBlinkRate = 1f;

      // Viewport: add RectTransform first, then mask
      var viewportGO = new GameObject("Viewport");
      viewportGO.layer = LayerMask.NameToLayer("UI");
      viewportGO.transform.SetParent(inputFieldGO.transform, false);
      var viewportRT = viewportGO.AddComponent<RectTransform>(); // create RectTransform explicitly
      viewportRT.anchorMin = Vector2.zero;
      viewportRT.anchorMax = Vector2.one;
      viewportRT.offsetMin = Vector2.zero;
      viewportRT.offsetMax = Vector2.zero;
      viewportGO.AddComponent<RectMask2D>(); // add mask after RT
      inputField.textViewport = viewportRT;

      // Text
      var textGO = new GameObject("Text");
      textGO.layer = LayerMask.NameToLayer("UI");
      textGO.transform.SetParent(viewportRT, false);
      textGO.AddComponent<CanvasRenderer>();
      var text = textGO.AddComponent<TextMeshProUGUI>();
      var textRT = text.GetComponent<RectTransform>();
      textRT.anchorMin = Vector2.zero;
      textRT.anchorMax = Vector2.one;
      textRT.offsetMin = new Vector2(10, 6);
      textRT.offsetMax = new Vector2(-10, -6);
      text.fontSize = 16;
      text.color = Color.black;
      text.alignment = TextAlignmentOptions.Left;
      text.text = "";
      text.enableAutoSizing = false;
      text.raycastTarget = false;

      // Placeholder
      var placeholderGO = new GameObject("Placeholder");
      placeholderGO.layer = LayerMask.NameToLayer("UI");
      placeholderGO.transform.SetParent(viewportRT, false);
      placeholderGO.AddComponent<CanvasRenderer>();
      var placeholder = placeholderGO.AddComponent<TextMeshProUGUI>();
      var placeholderRT = placeholder.GetComponent<RectTransform>();
      placeholderRT.anchorMin = Vector2.zero;
      placeholderRT.anchorMax = Vector2.one;
      placeholderRT.offsetMin = new Vector2(10, 6);
      placeholderRT.offsetMax = new Vector2(-10, -6);
      placeholder.fontSize = 16;
      placeholder.color = new Color(0.5f, 0.5f, 0.5f, 0.75f);
      placeholder.alignment = TextAlignmentOptions.Left;
      placeholder.text = placeholderText;
      placeholder.raycastTarget = false;
      placeholder.enableAutoSizing = false;

      // Fonts / assignments (safe)
      var safeFont = TMP_Settings.defaultFontAsset;
      if (safeFont != null)
      {
        text.font = safeFont;
        placeholder.font = safeFont;
      }

      inputField.textComponent = text;
      inputField.placeholder = placeholder;
      inputField.fontAsset = FontAssest;

      // Ensure EventSystem exists
      if (UnityEngine.EventSystems.EventSystem.current == null)
      {
        var es = new GameObject("EventSystem");
        es.AddComponent<UnityEngine.EventSystems.EventSystem>();
        es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
      }

      // Activate to spawn caret
      // inputField.gameObject.SetActive(true);
      // inputField.ActivateInputField();
      // inputField.Select();

      inputField.enabled = true;
      return inputFieldGO;
    }
  }
}
