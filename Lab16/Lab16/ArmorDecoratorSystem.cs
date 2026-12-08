using System.Diagnostics;
using UnityEngine;
using static System.Runtime.CompilerServices.RuntimeHelpers;

// 1. Компонент броні
public interface IArmor
{
    string GetDescription();
    int GetDefense();
    void ApplyArmorEffects();
}

// 2. Базова броня
public class BasicArmor : IArmor
{
    public string GetDescription() => "Basic Armor";
    public int GetDefense() => 10;

    public void ApplyArmorEffects()
    {
        Debug.Log($"[{GetDescription()}] Захист: {GetDefense()}. Базова фіксація характеристик броні.");
    }
}

// 3. Базовий декоратор броні
public abstract class ArmorDecorator : IArmor
{
    protected readonly IArmor wrappedArmor;

    protected ArmorDecorator(IArmor armor)
    {
        wrappedArmor = armor;
    }

    public virtual string GetDescription() => wrappedArmor.GetDescription();
    public virtual int GetDefense() => wrappedArmor.GetDefense();

    public virtual void ApplyArmorEffects()
    {
        wrappedArmor?.ApplyArmorEffects();
    }
}

// 4. Декоратор: магічний щит
public class MagicShieldDecorator : ArmorDecorator
{
    private readonly int shieldBonus;

    public MagicShieldDecorator(IArmor armor, int shieldBonus = 25) : base(armor)
    {
        this.shieldBonus = shieldBonus;
    }

    public override string GetDescription() => base.GetDescription() + " + Magic Shield";
    public override int GetDefense() => base.GetDefense() + shieldBonus;

    public override void ApplyArmorEffects()
    {
        base.ApplyArmorEffects();
        Debug.Log($"[Magic Shield] Активний магічний щит (+{shieldBonus} захисту, поглинає частину магічної шкоди).");
    }
}

// 5. Декоратор: відновлення HP
public class HealthRegenDecorator : ArmorDecorator
{
    private readonly int regenPerTick;

    public HealthRegenDecorator(IArmor armor, int regenPerTick = 5) : base(armor)
    {
        this.regenPerTick = regenPerTick;
    }

    public override string GetDescription() => base.GetDescription() + " + HP Regen";

    public override void ApplyArmorEffects()
    {
        base.ApplyArmorEffects();
        Debug.Log($"[HP Regen] Відновлення здоров'я: +{regenPerTick} HP.");
    }
}

// 6. Контролер з комбінацією декораторів та перемиканням декоратора кнопкою UI
public class ArmorDecoratorSystem : MonoBehaviour
{
    private bool isShieldDecoratorEnabled = true;
    private bool isRegenDecoratorEnabled = true;

    private void Start()
    {
        // Демонстрація комбінації обох декораторів на старті
        RebuildAndEvaluateArmor();
        Debug.Log("Натисніть UI-кнопку (або клавішу [G]), щоб увімкнути/вимкнути декоратор Magic Shield.");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            ToggleMagicShieldDecorator();
        }
    }

    // Прив'язується до UI Button -> On Click ()
    public void ToggleMagicShieldDecorator()
    {
        isShieldDecoratorEnabled = !isShieldDecoratorEnabled;
        Debug.Log($"\n>>> Декоратор Magic Shield тепер: {(isShieldDecoratorEnabled ? "УВІМКНЕНИЙ" : "ВИМКНЕНИЙ")} <<<");
        RebuildAndEvaluateArmor();
    }

    public void ToggleHealthRegenDecorator()
    {
        isRegenDecoratorEnabled = !isRegenDecoratorEnabled;
        Debug.Log($"\n>>> Декоратор HP Regen тепер: {(isRegenDecoratorEnabled ? "УВІМКНЕНИЙ" : "ВИМКНЕНИЙ")} <<<");
        RebuildAndEvaluateArmor();
    }

    private void RebuildAndEvaluateArmor()
    {
        // Динамічно збираємо ланцюжок обгорток залежно від активних декораторів
        IArmor currentArmor = new BasicArmor();

        if (isShieldDecoratorEnabled)
            currentArmor = new MagicShieldDecorator(currentArmor, 25);

        if (isRegenDecoratorEnabled)
            currentArmor = new HealthRegenDecorator(currentArmor, 5);

        Debug.Log($"Поточна конфігурація: {currentArmor.GetDescription()} | Загальний захист: {currentArmor.GetDefense()}");
        currentArmor.ApplyArmorEffects();
    }
}