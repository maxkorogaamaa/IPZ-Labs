using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro; // Якщо використовуєте Legacy UI Text, замініть на using UnityEngine.UI;

// --- Команда малювання лінії на Canvas ---
public class DrawLineCommand : ICommand
{
    private readonly RectTransform canvasRect;
    private readonly Vector2 startPos;
    private readonly Vector2 endPos;
    private readonly Color lineColor;
    private GameObject createdLine;

    public string CommandName => $"DrawLine ({startPos.x:F0},{startPos.y:F0}) -> ({endPos.x:F0},{endPos.y:F0})";

    public DrawLineCommand(RectTransform canvasRect, Vector2 startPos, Vector2 endPos, Color lineColor)
    {
        this.canvasRect = canvasRect;
        this.startPos = startPos;
        this.endPos = endPos;
        this.lineColor = lineColor;
    }

    public void Execute()
    {
        if (createdLine == null)
        {
            createdLine = new GameObject("DrawnLine");
            createdLine.transform.SetParent(canvasRect, false);

            Image img = createdLine.AddComponent<Image>();
            img.color = lineColor;

            Vector2 diff = endPos - startPos;
            float distance = diff.magnitude;
            float angle = Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg;

            RectTransform rt = createdLine.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(distance, 4f);
            rt.anchoredPosition = (startPos + endPos) * 0.5f;
            rt.localRotation = Quaternion.Euler(0f, 0f, angle);
        }
        else
        {
            createdLine.SetActive(true);
        }
    }

    public void Undo()
    {
        if (createdLine != null)
        {
            createdLine.SetActive(false);
        }
    }
}

// --- Команда видалення та відновлення об'єкта ---
public class DeleteCommand : ICommand
{
    private readonly GameObject targetObject;

    public string CommandName => $"Delete ({(targetObject != null ? targetObject.name : "null")})";

    public DeleteCommand(GameObject targetObject)
    {
        this.targetObject = targetObject;
    }

    public void Execute()
    {
        if (targetObject != null)
        {
            targetObject.SetActive(false);
        }
    }

    public void Undo()
    {
        if (targetObject != null)
        {
            targetObject.SetActive(true);
        }
    }
}

// --- Менеджер для малювання ліній, видалення об'єкта та меню «Історія дій» ---
public class IndependentCommandManager : MonoBehaviour
{
    [Header("Малювання на Canvas")]
    [SerializeField] private RectTransform drawingCanvas;
    [SerializeField] private Color lineColor = Color.yellow;

    [Header("Об'єкт для тестування DeleteCommand")]
    [SerializeField] private GameObject objectToDelete;

    [Header("Меню «Історія дій» (опційно)")]
    [SerializeField] private GameObject historyMenuPanel;
    [SerializeField] private TMP_Text historyListText; // Для Legacy Text: public Text historyListText;

    private readonly CommandInvoker invoker = new CommandInvoker();
    private bool isDrawing = false;
    private Vector2 dragStart;

    private void Start()
    {
        if (historyMenuPanel != null)
            historyMenuPanel.SetActive(false);

        RefreshHistoryUI();
        Debug.Log("ЛКМ по Canvas — провести лінію | [X] Видалити об'єкт | [Z] Undo | [Y] Redo | [M] Меню «Історія дій»");
    }

    private void Update()
    {
        if (drawingCanvas != null)
        {
            if (Input.GetMouseButtonDown(0) && RectTransformUtility.ScreenPointToLocalPointInRectangle(drawingCanvas, Input.mousePosition, null, out Vector2 localStart))
            {
                isDrawing = true;
                dragStart = localStart;
            }
            else if (Input.GetMouseButtonUp(0) && isDrawing)
            {
                isDrawing = false;
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(drawingCanvas, Input.mousePosition, null, out Vector2 localEnd))
                {
                    if ((localEnd - dragStart).magnitude > 5f)
                    {
                        invoker.ExecuteCommand(new DrawLineCommand(drawingCanvas, dragStart, localEnd, lineColor));
                        RefreshHistoryUI();
                    }
                }
            }
        }

        if (Input.GetKeyDown(KeyCode.X) && objectToDelete != null && objectToDelete.activeSelf)
        {
            invoker.ExecuteCommand(new DeleteCommand(objectToDelete));
            RefreshHistoryUI();
        }

        if (Input.GetKeyDown(KeyCode.Z))
        {
            invoker.UndoLast();
            RefreshHistoryUI();
        }

        if (Input.GetKeyDown(KeyCode.Y))
        {
            invoker.RedoLast();
            RefreshHistoryUI();
        }

        if (Input.GetKeyDown(KeyCode.M))
        {
            ToggleHistoryMenu();
        }
    }

    public void ToggleHistoryMenu()
    {
        if (historyMenuPanel != null)
        {
            bool nextState = !historyMenuPanel.activeSelf;
            historyMenuPanel.SetActive(nextState);
        }
        RefreshHistoryUI();
        invoker.PrintHistory();
    }

    private void RefreshHistoryUI()
    {
        if (historyListText != null)
        {
            historyListText.text = $"Історія дій ({invoker.HistoryCount}):\nНатисніть [M] або перегляньте Console.";
        }
    }
}