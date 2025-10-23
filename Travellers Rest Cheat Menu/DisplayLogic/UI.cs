using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Travellers_Rest_Cheat_Menu
{
  internal class UI
  {

    static public GameObject MainCanvasGO;
    static public Canvas canvas;
    static public Cheats cheats;
    public bool isOpen = false;
    public GameObject Panel;

    private bool initialized = false;

    virtual public void Init()
    {
    }

    virtual public void Update()
    {
      CreateMainCanvasUI();
    }

    virtual public void Toggle()
    {
      isOpen = !isOpen;
      MainCanvasGO.SetActive(isOpen);
    }
    virtual public void CreateCanvasUI()
    {

    }

    public void SetParent(GameObject parentGO)
    {
      if (Panel != null && parentGO != null)
      {
        Panel.transform.SetParent(parentGO.transform, false);
      }
    }

    private void CreateMainCanvasUI()
    {
      if (MainCanvasGO == null)
      {
        Cheats.Log("Canvas was destroyed — reinjecting...");
        MainCanvasGO = new GameObject("CheatMenuCanvas");
        MainCanvasGO.SetActive(isOpen);
        MainCanvasGO.layer = LayerMask.NameToLayer("UI");
        var canvasRT = MainCanvasGO.AddComponent<RectTransform>();
        canvasRT.anchorMin = Vector2.zero;
        canvasRT.anchorMax = Vector2.one;
        canvasRT.offsetMin = Vector2.zero;
        canvasRT.offsetMax = Vector2.zero;
        cheats = MainCanvasGO.AddComponent<Cheats>();

        GameObject layeoutGO = new GameObject("LayoutGroup");
        layeoutGO.transform.SetParent(MainCanvasGO.transform, false);
        var layout = layeoutGO.AddComponent<HorizontalLayoutGroup>();
        layout.reverseArrangement = true;
        layout.childForceExpandHeight = false;
        layout.childForceExpandWidth = false;
        layout.childControlHeight = false;
        layout.childControlWidth = false;
        layout.childAlignment = TextAnchor.UpperRight;
        layout.spacing = 10;

        var layoutRT = layeoutGO.GetComponent<RectTransform>();
        layoutRT.SetParent(MainCanvasGO.transform, false);
        layeoutGO.layer = LayerMask.NameToLayer("UI");
        layoutRT.anchorMin = new Vector2(1, 1);
        layoutRT.anchorMax = new Vector2(1, 1);
        layoutRT.pivot = new Vector2(1, 1);
        layoutRT.anchoredPosition = new Vector2(-10, -10);

        var fitter = layeoutGO.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

      }

      if (canvas == null)
      {
        canvas = MainCanvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;

        CanvasScaler scaler = MainCanvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f; // Adjust as needed

        MainCanvasGO.AddComponent<GraphicRaycaster>();

        if (EventSystem.current == null)
        {
          GameObject es = new GameObject("EventSystem");
          es.AddComponent<EventSystem>();
          es.AddComponent<StandaloneInputModule>();
        }
        // canvas.worldCamera = cheats.GetMainCamera();
      }

      if (!initialized)
      {
        // Get all the sprites
        UIFactory.Init();
        initialized = true;
      }
    }

    // (GameObject panel, GameObject innerPanel) = UIFactory.CreatePanel(Panel.transform, "MainPanel", new Vector2(300, 700));
    virtual public (GameObject, GameObject) CreatePanel(string panelName, Vector2 size)
    {
      var LayoutGroup = MainCanvasGO.transform.Find("LayoutGroup");
      if (LayoutGroup == null)
      {
        Cheats.Log("LayoutGroup not found in MainCanvasGO", BepInEx.Logging.LogLevel.Error);
        return (null, null);
      }
      var LayoutGroupGO = LayoutGroup.gameObject;
      if (LayoutGroupGO == null)
      {
        Cheats.Log("LayoutGroupGO is null", BepInEx.Logging.LogLevel.Error);
        return (null, null);
      }

      (GameObject panel, GameObject innerPanel) = UIFactory.CreatePanel(LayoutGroupGO.transform, panelName, size);
      return (panel, innerPanel);
    }


    virtual public void CreateButton(Transform parent, string buttonText, System.Action action)
    {
      GameObject panel = UIFactory.CreateOptionPanel(parent, "ButtonPanel", UIFactory.OptionPanelLayout.Horizontal);
      GameObject buttonGO = UIFactory.CreateButton(panel.transform, buttonText, UIFactory.FontAssest, () =>
      {
        action();
      });
    }

    virtual public void CreateInputField(Transform parent, System.Action<string> action, string ButtonString = "Set", string inputPlaceholder = "Enter amount")
    {
      GameObject panel = UIFactory.CreateOptionPanel(parent, "InputPanel", UIFactory.OptionPanelLayout.Horizontal);
      GameObject inputFieldGO = UIFactory.CreateInputBox(panel.transform, inputPlaceholder);
      LayoutElement inputFieldLE = inputFieldGO.GetComponent<LayoutElement>() ?? inputFieldGO.AddComponent<LayoutElement>();
      inputFieldLE.flexibleWidth = 1f;
      GameObject submitButton = UIFactory.CreateButton(panel.transform, ButtonString, UIFactory.FontAssest, () =>
      {
        TMP_InputField inputField = inputFieldGO.GetComponent<TMP_InputField>();
        if (inputField != null)
        {
          action(inputField.text);
        }
      });
      LayoutElement buttonLE = submitButton.GetComponent<LayoutElement>() ?? submitButton.AddComponent<LayoutElement>();
      buttonLE.flexibleWidth = 1f;
      TextMeshProUGUI buttonTextComp = submitButton.GetComponentInChildren<TextMeshProUGUI>();
      RectTransform buttonRT = buttonTextComp.GetComponent<RectTransform>();
      buttonRT.offsetMin = new Vector2(20, 5);
      buttonRT.offsetMax = new Vector2(-20, -5);
    }

    virtual public void CreateToggle(Transform parent, string toggleText, System.Action<bool> action, bool defaultState = false)
    {
      GameObject panel = UIFactory.CreateOptionPanel(parent, "TogglePanel", UIFactory.OptionPanelLayout.Horizontal);
      GameObject toggleGO = UIFactory.CreateToggle(panel.transform, toggleText, Resources.GetBuiltinResource<Font>("Arial.ttf"), (isOn) =>
      {
        action(isOn);
      });
      Toggle toggleComp = toggleGO.GetComponent<Toggle>();
      toggleComp.isOn = defaultState;
    }

    virtual public bool IsPointerOverButton(Button TargetButton, Canvas TargetCanvas)
    {
      PointerEventData pointerData = new PointerEventData(EventSystem.current)
      {
        position = UnityEngine.Input.mousePosition
      };
      var raycaster = TargetCanvas.GetComponent<GraphicRaycaster>();
      var results = new List<RaycastResult>();
      raycaster.Raycast(pointerData, results);

      TargetButton.transform.Find("Selected").gameObject.SetActive(
          results.Any(result => result.gameObject == TargetButton.gameObject)
      );
      return results.Any(result => result.gameObject == TargetButton.gameObject);
    }
  }
}
