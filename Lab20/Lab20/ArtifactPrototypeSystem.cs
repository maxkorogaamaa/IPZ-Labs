using System;
using UnityEngine;

// 1. Прототипи «артефактів» у C# (меч, щит, зілля)
public abstract class ArtifactPrototype
{
    public string Title;
    public string ArtifactType;
    public int Power;

    protected ArtifactPrototype(string title, string artifactType, int power)
    {
        Title = title;
        ArtifactType = artifactType;
        Power = power;
    }

    public abstract ArtifactPrototype Clone();

    public override string ToString()
    {
        return $"[{ArtifactType}] {Title} (Power={Power})";
    }
}

public class SwordArtifact : ArtifactPrototype
{
    public SwordArtifact(string title = "Iron Sword", int power = 25) : base(title, "Sword", power) { }
    public override ArtifactPrototype Clone() => (ArtifactPrototype)MemberwiseClone();
}

public class ShieldArtifact : ArtifactPrototype
{
    public ShieldArtifact(string title = "Oak Shield", int power = 20) : base(title, "Shield", power) { }
    public override ArtifactPrototype Clone() => (ArtifactPrototype)MemberwiseClone();
}

public class PotionArtifact : ArtifactPrototype
{
    public PotionArtifact(string title = "Healing Potion", int power = 50) : base(title, "Potion", power) { }
    public override ArtifactPrototype Clone() => (ArtifactPrototype)MemberwiseClone();
}

// 2. ScriptableObject як прототип артефакту у Unity
[CreateAssetMenu(fileName = "ArtifactPrototype", menuName = "Prototypes/Artifact Prototype SO")]
public class ArtifactPrototypeSO : ScriptableObject
{
    public string artifactName = "Ancient Relic";
    public string category = "Artifact";
    public int basePower = 30;
    public Color tintColor = Color.white;

    // Клонування ScriptableObject у пам'яті під час виконання без зміни самого асету
    public ArtifactPrototypeSO CloneRuntimeInstance(string customName = null, int powerBonus = 0)
    {
        ArtifactPrototypeSO copy = Instantiate(this);
        copy.artifactName = string.IsNullOrEmpty(customName) ? $"{artifactName} (Clone)" : customName;
        copy.basePower += powerBonus;
        return copy;
    }
}

// 3. Демонстрація артефактів, ScriptableObject-клонування та порівняння Clone() vs Instantiate()
public class ArtifactPrototypeSystem : MonoBehaviour
{
    [Header("Опційно: перетягніть створений асет ArtifactPrototypeSO")]
    [SerializeField] private ArtifactPrototypeSO artifactTemplateSO;

    private void Start()
    {
        // Клонування артефактів через Clone()
        ArtifactPrototype swordProto = new SwordArtifact("Flameblade", 35);
        ArtifactPrototype shieldProto = new ShieldArtifact("Aegis Shield", 30);
        ArtifactPrototype potionProto = new PotionArtifact("Greater Elixir", 75);

        ArtifactPrototype swordClone = swordProto.Clone();
        swordClone.Title = "Flameblade +1";
        swordClone.Power += 10;

        ArtifactPrototype shieldClone = shieldProto.Clone();
        ArtifactPrototype potionClone = potionProto.Clone();

        Debug.Log("=== Клоновані артефакти (Clone()) ===");
        Debug.Log("Прототип меча: " + swordProto);
        Debug.Log("Клон меча:     " + swordClone);
        Debug.Log("Клон щита:     " + shieldClone);
        Debug.Log("Клон зілля:    " + potionClone);

        // Клонування ScriptableObject-прототипу
        ArtifactPrototypeSO soSource = artifactTemplateSO;
        bool createdRuntimeSO = false;

        if (soSource == null)
        {
            soSource = ScriptableObject.CreateInstance<ArtifactPrototypeSO>();
            soSource.artifactName = "Sunstone Amulet";
            soSource.category = "Amulet";
            soSource.basePower = 40;
            createdRuntimeSO = true;
        }

        ArtifactPrototypeSO clonedSO = soSource.CloneRuntimeInstance("Sunstone Amulet (Enhanced)", 15);
        Debug.Log($"\n=== ScriptableObject-прототип ===\nОригінал: {soSource.artifactName} (Power={soSource.basePower}) | Клон: {clonedSO.artifactName} (Power={clonedSO.basePower})");

        if (createdRuntimeSO && soSource != null)
        {
            Destroy(soSource);
        }

        CompareCloneVsInstantiate();
    }

    private void CompareCloneVsInstantiate()
    {
        Debug.Log("\n=== Порівняння Clone() (C#) vs Instantiate() (Unity) ===");
        Debug.Log("1. Clone() (MemberwiseClone / ICloneable): копіює чистий C#-об'єкт у пам'яті без залежності від сцени Unity; швидке, але виконує поверхневу копію (посилальні поля спільно вказують на ті самі об'єкти, якщо не реалізувати глибоке копіювання).");
        Debug.Log("2. Instantiate(): копіює GameObject (разом із усіма дочірніми об'єктами та компонентами) або ScriptableObject у середовищі Unity, запускаючи життєвий цикл компонентів (Awake/OnEnable/Start) та створюючи сутність на сцені/у пам'яті рушія.");
    }
}