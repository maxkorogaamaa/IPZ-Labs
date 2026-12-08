using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// ======================================================
// 1. АДАПТЕР СТАРОГО Input.GetKey ДО НОВОГО ІНТЕРФЕЙСУ INPUT SYSTEM
// ======================================================
public interface IPlayerActionInput
{
    Vector2 ReadMove();
    bool JumpTriggered();
}

public class LegacyKeyToNewInputAdapter : IPlayerActionInput
{
    public Vector2 ReadMove()
    {
        float x = 0f;
        float y = 0f;
        if (Input.GetKey(KeyCode.A)) x -= 1f;
        if (Input.GetKey(KeyCode.D)) x += 1f;
        if (Input.GetKey(KeyCode.S)) y -= 1f;
        if (Input.GetKey(KeyCode.W)) y += 1f;
        return new Vector2(x, y).normalized;
    }

    public bool JumpTriggered()
    {
        return Input.GetKeyDown(KeyCode.Space);
    }
}

// Приклад обгортки над новою Input System (якщо увімкнений бекенд Input System)
public class NativeInputSystemAdapter : IPlayerActionInput
{
    public Vector2 ReadMove()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            float x = (Keyboard.current.dKey.isPressed ? 1f : 0f) - (Keyboard.current.aKey.isPressed ? 1f : 0f);
            float y = (Keyboard.current.wKey.isPressed ? 1f : 0f) - (Keyboard.current.sKey.isPressed ? 1f : 0f);
            return new Vector2(x, y).normalized;
        }
#endif
        return Vector2.zero;
    }

    public bool JumpTriggered()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
#else
        return false;
#endif
    }
}

// ======================================================
// 2. АДАПТЕР АУДІО ЧЕРЕЗ РІЗНІ API (UnityAudio та FMOD)
// ======================================================
public interface IAudioEngine
{
    void PlayEvent(string eventOrClipName, float volume);
}

// Імітація / обгортка вбудованого Unity Audio
public class UnityAudioApi
{
    public void PlayClipAtVolume(string clipName, float vol)
    {
        Debug.Log($"[UnityAudio API] Відтворення кліпу '{clipName}' із гучністю {vol:F2}");
    }
}

// Імітація / обгортка зовнішнього аудіо-рушія FMOD
public class FmodStudioApi
{
    public void TriggerEventInstance(string fmodEventPath, float parameterVolume)
    {
        Debug.Log($"[FMOD API] Запуск події '{fmodEventPath}' (Volume param = {parameterVolume:F2})");
    }
}

public class UnityAudioAdapter : IAudioEngine
{
    private readonly UnityAudioApi unityAudio = new UnityAudioApi();
    public void PlayEvent(string eventOrClipName, float volume)
    {
        unityAudio.PlayClipAtVolume(eventOrClipName, volume);
    }
}

public class FmodAudioAdapter : IAudioEngine
{
    private readonly FmodStudioApi fmodApi = new FmodStudioApi();
    public void PlayEvent(string eventOrClipName, float volume)
    {
        fmodApi.TriggerEventInstance("event:/SFX/" + eventOrClipName, volume);
    }
}

// Демонстраційний скрипт для перевірки обох адаптерів у Unity
public class AdapterIndependentWork : MonoBehaviour
{
    private IPlayerActionInput inputAdapter;
    private IAudioEngine audioEngine;

    private void Start()
    {
        inputAdapter = new LegacyKeyToNewInputAdapter();
        audioEngine = new FmodAudioAdapter(); // Можна замінити на new UnityAudioAdapter()

        Debug.Log("Самостійна робота активна: [WASD] рух через адаптер Input.GetKey, [Space] стрибок + звук через адаптер FMOD/UnityAudio.");
    }

    private void Update()
    {
        Vector2 move = inputAdapter.ReadMove();
        if (move.sqrMagnitude > 0.01f)
        {
            transform.Translate(new Vector3(move.x, 0f, move.y) * 4f * Time.deltaTime, Space.World);
        }

        if (inputAdapter.JumpTriggered())
        {
            Debug.Log("[Player] Стрибок виконано!");
            audioEngine.PlayEvent("PlayerJump", 0.85f);
        }
    }
}