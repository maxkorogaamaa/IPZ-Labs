using System;
using System.Diagnostics;
using UnityEngine;
using static System.Runtime.CompilerServices.RuntimeHelpers;

// 1. Спільний контракт зброї
public interface IWeapon
{
    string Name { get; }
    float Range { get; }
    string Effect { get; }
    void Attack();
}

// 2. Конкретні реалізації зброї з унікальною поведінкою
public class Sword : IWeapon
{
    public string Name => "Сталевий меч";
    public float Range => 1.5f;
    public string Effect => "Кровотеча (ближній розсікаючий удар)";

    public void Attack()
    {
        Debug.Log($"[{Name}] Рубаючий удар! Дальність: {Range} м | Ефект: {Effect}");
    }
}

public class Bow : IWeapon
{
    public string Name => "Довгий лук";
    public float Range => 25.0f;
    public string Effect => "Пробиття броні на відстані";

    public void Attack()
    {
        Debug.Log($"[{Name}] Постріл стрілою! Дальність: {Range} м | Ефект: {Effect}");
    }
}

public class MagicOrb : IWeapon
{
    public string Name => "Магічна куля";
    public float Range => 15.0f;
    public string Effect => "Вибух по площі та підпалення";

    public void Attack()
    {
        Debug.Log($"[{Name}] Випуск енергетичної сфери! Дальність: {Range} м | Ефект: {Effect}");
    }
}

// 3. Фабрика зброї (WeaponFactory)
public static class WeaponFactory
{
    public static IWeapon CreateWeapon(string weaponType)
    {
        switch (weaponType.ToLower())
        {
            case "sword":
                return new Sword();
            case "bow":
                return new Bow();
            case "orb":
            case "magicorb":
                return new MagicOrb();
            default:
                throw new ArgumentException($"Невідомий тип зброї: {weaponType}");
        }
    }
}

// 4. Вибір зброї клавішами 1, 2, 3 або через UI-методи та атака на Space
public class WeaponSelector : MonoBehaviour
{
    private IWeapon currentWeapon;

    private void Start()
    {
        EquipWeapon("sword");
        Debug.Log("Керування: [1] Меч, [2] Лук, [3] Магічна куля, [Space] Атакувати");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            EquipWeapon("sword");
        else if (Input.GetKeyDown(KeyCode.Alpha2))
            EquipWeapon("bow");
        else if (Input.GetKeyDown(KeyCode.Alpha3))
            EquipWeapon("orb");

        if (Input.GetKeyDown(KeyCode.Space) && currentWeapon != null)
            currentWeapon.Attack();
    }

    // Цей метод також можна прив'язати до UI-кнопок
    public void EquipWeapon(string type)
    {
        currentWeapon = WeaponFactory.CreateWeapon(type);
        Debug.Log($"Екіпіровано зброю: {currentWeapon.Name} (Дальність: {currentWeapon.Range} м, Ефект: {currentWeapon.Effect})");
    }
}