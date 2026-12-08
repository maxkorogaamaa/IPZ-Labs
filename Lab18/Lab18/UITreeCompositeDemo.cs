using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using static System.Runtime.CompilerServices.RuntimeHelpers;

// Спільний компонент UI-дерева
public interface IUIComponent
{
    string ElementName { get; }
    void Show();
    void Hide();
}

// Листки UI: кнопка, текст
public class UIButtonLeaf : IUIComponent
{
    private readonly GameObject uiObject;

    public string ElementName { get; }

    public UIButtonLeaf(string name, GameObject uiObject = null)
    {
        ElementName = name;
        this.uiObject = uiObject;
    }

    public void Show()
    {
        if (uiObject != null) uiObject.SetActive(true);
        Debug.Log($"[UI Button] Показано кнопку '{ElementName}'");
    }

    public void Hide()
    {
        if (uiObject != null) uiObject.SetActive(false);
        Debug.Log($"[UI Button] Приховано кнопку '{ElementName}'");
    }
}

public class UITextLeaf : IUIComponent
{
    private readonly GameObject uiObject;

    public string ElementName { get; }

    public UITextLeaf(string name, GameObject uiObject = null)
    {
        ElementName = name;
        this.uiObject = uiObject;
    }

    public void Show()
    {
        if (uiObject != null) uiObject.SetActive(true);
        Debug.Log($"[UI Text] Показано текст '{ElementName}'");
    }

    public void Hide()
    {
        if (uiObject != null) uiObject.SetActive(false);
        Debug.Log($"[UI Text] Приховано текст '{ElementName}'");
    }
}

// Контейнер UI: панель / група елементів (може містити вкладені панелі та листки)
public class UIPanelComposite : IUIComponent
{
    private readonly GameObject panelObject;
    private readonly List<IUIComponent> children = new List<IUIComponent>();

    public string ElementName { get; }

    public UIPanelComposite(string name, GameObject panelObject = null)
    {
        ElementName = name;
        this.panelObject = panelObject;
    }

    public void AddChild(IUIComponent child)
    {
        if (child != null && !children.Contains(child))
            children.Add(child);
    }

    public void RemoveChild(IUIComponent child)
    {
        children.Remove(child);
    }

    public void Show()
    {
        if (panelObject != null) panelObject.SetActive(true);
        Debug.Log($"[UI Panel: {ElementName}] Показ панелі та її дочірніх елементів:");
        foreach (IUIComponent child in children)
        {
            child.Show();
        }
    }

    public void Hide()
    {
        Debug.Log($"[UI Panel: {ElementName}] Приховування гілки:");
        foreach (IUIComponent child in children)
        {
            child.Hide();
        }
        if (panelObject != null) panelObject.SetActive(false);
    }
}

public class UITreeCompositeDemo : MonoBehaviour
{
    [Header("Опційні посилання на UI GameObject у сцені")]
    [SerializeField] private GameObject rootMenuPanelObj;
    [SerializeField] private GameObject playButtonObj;
    [SerializeField] private GameObject titleTextObj;
    [SerializeField] private GameObject settingsBranchObj;
    [SerializeField] private GameObject audioButtonObj;
    [SerializeField] private GameObject volumeTextObj;

    private IUIComponent rootUITree;
    private IUIComponent settingsBranch;
    private bool isSettingsHidden = false;

    private void Awake()
    {
        UIPanelComposite rootPanel = new UIPanelComposite("MainMenuPanel", rootMenuPanelObj);
        rootPanel.AddChild(new UIButtonLeaf("PlayButton", playButtonObj));
        rootPanel.AddChild(new UITextLeaf("TitleText", titleTextObj));

        // Окрема гілка (підпанель налаштувань), яку можна приховувати незалежно
        UIPanelComposite settingsPanel = new UIPanelComposite("SettingsSubPanel", settingsBranchObj);
        settingsPanel.AddChild(new UIButtonLeaf("AudioToggleButton", audioButtonObj));
        settingsPanel.AddChild(new UITextLeaf("VolumeLabel", volumeTextObj));

        rootPanel.AddChild(settingsPanel);

        rootUITree = rootPanel;
        settingsBranch = settingsPanel;
    }

    private void Start()
    {
        Debug.Log("UI Composite готовий. Клавіші: [S] Показати все дерево (Show), [H] Приховати/показати гілку налаштувань.");
        rootUITree.Show();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            Debug.Log("\n--- Виклик Show() для всього UI-дерева ---");
            rootUITree.Show();
            isSettingsHidden = false;
        }

        if (Input.GetKeyDown(KeyCode.H))
        {
            isSettingsHidden = !isSettingsHidden;
            Debug.Log(isSettingsHidden ? "\n--- Приховуємо гілку SettingsSubPanel ---" : "\n--- Показуємо гілку SettingsSubPanel ---");
            if (isSettingsHidden)
                settingsBranch.Hide();
            else
                settingsBranch.Show();
        }
    }
}