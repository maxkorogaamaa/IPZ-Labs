using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using static System.Runtime.CompilerServices.RuntimeHelpers;

// 1. Бойові підсистеми
public class BattleAnimationSystem
{
    public void PlayBattleIntroAnim() => Debug.Log(" -> [Animation] Запуск анімації бойової стійки.");
    public void PlayAttackAnim() => Debug.Log(" -> [Animation] Програвання анімації удару.");
    public void PlayVictoryAnim() => Debug.Log(" -> [Animation] Перехід до анімації перемоги / спокою.");
}

public class BattleAudioSystem
{
    public void PlayBattleTheme() => Debug.Log(" -> [Audio] Вмикається динамічна музика бою.");
    public void PlayHitSound() => Debug.Log(" -> [Audio] Відтворюється звук влучання.");
    public void StopBattleTheme() => Debug.Log(" -> [Audio] Зупинка музики бою.");
}

public class DamageCalculationSystem
{
    private int totalDamageDealt = 0;

    public int CalculateAndApplyDamage(int baseDamage, int criticalMultiplier = 1)
    {
        int finalDamage = baseDamage * criticalMultiplier;
        totalDamageDealt += finalDamage;
        Debug.Log($" -> [Damage] Обчислено шкоду: {finalDamage} (сумарно завдано у бою: {totalDamageDealt}).");
        return finalDamage;
    }

    public void ResetCombatStats()
    {
        Debug.Log($" -> [Damage] Підсумок бою: завдано {totalDamageDealt} шкоди. Скидання лічильника бою.");
        totalDamageDealt = 0;
    }
}

public class BattleUISystem
{
    public void ShowBattleHUD() => Debug.Log(" -> [UI] Відображення бойового HUD (HP ворога, кнопки дій).");
    public void UpdateDamageCounter(int damage) => Debug.Log($" -> [UI] Оновлення індикатора шкоди на екрані: -{damage} HP.");
    public void HideBattleHUD() => Debug.Log(" -> [UI] Приховування бойового HUD та показ вікна результатів.");
}

// 2. BattleFacade
public class BattleFacade
{
    private readonly BattleAnimationSystem animationSystem = new BattleAnimationSystem();
    private readonly BattleAudioSystem audioSystem = new BattleAudioSystem();
    private readonly DamageCalculationSystem damageSystem = new DamageCalculationSystem();
    private readonly BattleUISystem uiSystem = new BattleUISystem();

    private readonly List<string> callOrderLog = new List<string>();
    private int stepCounter = 0;

    private void RecordStep(string subsystemAction)
    {
        stepCounter++;
        string entry = $"Крок #{stepCounter}: {subsystemAction}";
        callOrderLog.Add(entry);
        Debug.Log(entry);
    }

    public void StartBattle()
    {
        stepCounter = 0;
        callOrderLog.Clear();
        Debug.Log("================ START BATTLE (через BattleFacade) ================");

        RecordStep("BattleUISystem.ShowBattleHUD()");
        uiSystem.ShowBattleHUD();

        RecordStep("BattleAudioSystem.PlayBattleTheme()");
        audioSystem.PlayBattleTheme();

        RecordStep("BattleAnimationSystem.PlayBattleIntroAnim()");
        animationSystem.PlayBattleIntroAnim();

        RecordStep("DamageCalculationSystem.ResetCombatStats()");
        damageSystem.ResetCombatStats();
    }

    public void ExecuteAttack(int baseDamage, bool isCritical = false)
    {
        int mult = isCritical ? 2 : 1;
        Debug.Log($"--- Атака (crit={isCritical}) через BattleFacade ---");

        RecordStep("BattleAnimationSystem.PlayAttackAnim()");
        animationSystem.PlayAttackAnim();

        RecordStep("DamageCalculationSystem.CalculateAndApplyDamage()");
        int dealt = damageSystem.CalculateAndApplyDamage(baseDamage, mult);

        RecordStep("BattleAudioSystem.PlayHitSound()");
        audioSystem.PlayHitSound();

        RecordStep("BattleUISystem.UpdateDamageCounter()");
        uiSystem.UpdateDamageCounter(dealt);
    }

    public void EndBattle()
    {
        Debug.Log("================ END BATTLE (через BattleFacade) ================");

        RecordStep("BattleAnimationSystem.PlayVictoryAnim()");
        animationSystem.PlayVictoryAnim();

        RecordStep("BattleAudioSystem.StopBattleTheme()");
        audioSystem.StopBattleTheme();

        RecordStep("BattleUISystem.HideBattleHUD()");
        uiSystem.HideBattleHUD();

        PrintCallOrderSummary();
    }

    public void PrintCallOrderSummary()
    {
        Debug.Log("=== Зведений лог порядку викликів підсистем у поточному бою ===");
        foreach (string item in callOrderLog)
        {
            Debug.Log(item);
        }
    }
}

// 3. Контролер і демонстрація переваг фасаду над прямими викликами
public class BattleFacadeDemo : MonoBehaviour
{
    private readonly BattleFacade battleFacade = new BattleFacade();

    // Посилання на підсистеми, які довелося б тримати клієнту БЕЗ фасаду
    private readonly BattleAnimationSystem directAnim = new BattleAnimationSystem();
    private readonly BattleAudioSystem directAudio = new BattleAudioSystem();
    private readonly DamageCalculationSystem directDamage = new DamageCalculationSystem();
    private readonly BattleUISystem directUI = new BattleUISystem();

    private void Start()
    {
        Debug.Log("Керування боєм: [B] StartBattle, [A] Атака, [E] EndBattle, [C] Порівняння з прямими викликами.");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
            battleFacade.StartBattle();

        if (Input.GetKeyDown(KeyCode.A))
            battleFacade.ExecuteAttack(20, isCritical: Random.value > 0.5f);

        if (Input.GetKeyDown(KeyCode.E))
            battleFacade.EndBattle();

        if (Input.GetKeyDown(KeyCode.C))
            DemonstrateDirectCallsVsFacade();
    }

    private void DemonstrateDirectCallsVsFacade()
    {
        Debug.Log("\n[Порівняння] Без фасаду клієнт змушений сам знати про всі 4 підсистеми і викликати їх вручну:");
        directUI.ShowBattleHUD();
        directAudio.PlayBattleTheme();
        directAnim.PlayBattleIntroAnim();
        directDamage.ResetCombatStats();

        Debug.Log("[Порівняння] З BattleFacade клієнт викликає лише один метод battleFacade.StartBattle(), а фасад координує порядок дій і логування.");
        battleFacade.StartBattle();
    }
}