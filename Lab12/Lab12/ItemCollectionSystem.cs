using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using static System.Runtime.CompilerServices.RuntimeHelpers;

public class ItemCollectionSystem : MonoBehaviour
{
    // Власна подія при підборі предмета: (назва предмета, кількість)
    public static event Action<string, int> OnItemCollected;

    private readonly string[] sampleItems = { "Health Potion", "Gold Coin", "Iron Key", "Mana Crystal" };
    private int itemIndex = 0;

    private int totalItemsCollected = 0;
    private readonly List<string> eventLog = new List<string>();

    private void OnEnable()
    {
        OnItemCollected += HandleUINotification;
        OnItemCollected += HandleSoundEffect;
        OnItemCollected += HandleStatistics;
        OnItemCollected += WriteEventToLog;
    }

    private void OnDisable()
    {
        OnItemCollected -= HandleUINotification;
        OnItemCollected -= HandleSoundEffect;
        OnItemCollected -= HandleStatistics;
        OnItemCollected -= WriteEventToLog;
    }

    private void Start()
    {
        Debug.Log("Натисніть [E], щоб підібрати предмет, або [L], щоб вивести повний лог подій у Console.");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            string item = sampleItems[itemIndex % sampleItems.Length];
            itemIndex++;
            CollectItem(item, 1);
        }

        if (Input.GetKeyDown(KeyCode.L))
        {
            PrintFullEventLog();
        }
    }

    public void CollectItem(string itemName, int quantity)
    {
        OnItemCollected?.Invoke(itemName, quantity);
    }

    // Підписник 1: UI
    private void HandleUINotification(string itemName, int quantity)
    {
        Debug.Log($"[UI] Підібрано предмет: {itemName} (x{quantity})");
    }

    // Підписник 2: Звук
    private void HandleSoundEffect(string itemName, int quantity)
    {
        Debug.Log($"[Audio] Програється звук підбору предмета \"{itemName}\".");
    }

    // Підписник 3: Статистика
    private void HandleStatistics(string itemName, int quantity)
    {
        totalItemsCollected += quantity;
        Debug.Log($"[Stats] Усього зібрано предметів: {totalItemsCollected}");
    }

    // Журнал усіх подій
    private void WriteEventToLog(string itemName, int quantity)
    {
        string entry = $"[{DateTime.Now:HH:mm:ss}] OnItemCollected: {itemName} (x{quantity}), Total={totalItemsCollected}";
        eventLog.Add(entry);
    }

    public void PrintFullEventLog()
    {
        Debug.Log("=== ЖУРНАЛ УСІХ ПОДІЙ (OnItemCollected) ===");
        if (eventLog.Count == 0)
        {
            Debug.Log("Подій ще не було.");
            return;
        }

        foreach (string logEntry in eventLog)
        {
            Debug.Log(logEntry);
        }
    }
}