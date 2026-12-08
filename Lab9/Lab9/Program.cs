using System;
using System.Collections.Generic;
using System.Text;

// 1. Власний Singleton для керування музикою та налаштуваннями гри
public class AudioSettingsManager
{
    private static AudioSettingsManager? instance;
    public static AudioSettingsManager Instance => instance ??= new AudioSettingsManager();

    public int MusicVolume { get; private set; } = 80;
    public bool IsMuted { get; private set; } = false;
    public string CurrentTrack { get; private set; } = "MainMenuTheme.ogg";

    private AudioSettingsManager() { }

    public void SetMusicVolume(int volume)
    {
        MusicVolume = Math.Clamp(volume, 0, 100);
        Console.WriteLine($"[AudioSettings] Гучність музики змінено на {MusicVolume}%");
    }

    public void ToggleMute()
    {
        IsMuted = !IsMuted;
        Console.WriteLine($"[AudioSettings] Режим без звуку (Mute): {IsMuted}");
    }

    public void PlayTrack(string trackName)
    {
        CurrentTrack = trackName;
        Console.WriteLine($"[AudioSettings] Відтворюється трек: {CurrentTrack} (гучність: {(IsMuted ? 0 : MusicVolume)}%)");
    }
}

// 2. Спрощений Observer для системи досягнень (AchievementSystem)
public interface IAchievementObserver
{
    void OnGameEvent(string eventType, int value);
}

public class AchievementSystem : IAchievementObserver
{
    private int coinsCollected = 0;
    private bool collectorUnlocked = false;

    public void OnGameEvent(string eventType, int value)
    {
        if (eventType == "CoinCollected")
        {
            coinsCollected += value;
            if (!collectorUnlocked && coinsCollected >= 10)
            {
                collectorUnlocked = true;
                Console.WriteLine($"[Achievement Unlocked!] \"Скарбошукач\" — зібрано {coinsCollected} монет!");
            }
        }
    }
}

public class GameEventDispatcher
{
    private readonly List<IAchievementObserver> observers = new List<IAchievementObserver>();

    public void AddObserver(IAchievementObserver observer) => observers.Add(observer);

    public void RaiseEvent(string eventType, int value)
    {
        foreach (var obs in observers)
            obs.OnGameEvent(eventType, value);
    }
}

class IndependentWork
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        // Тест власного Singleton
        AudioSettingsManager.Instance.PlayTrack("BossBattle.ogg");
        AudioSettingsManager.Instance.SetMusicVolume(45);
        AudioSettingsManager.Instance.ToggleMute();

        // Тест Observer для досягнень
        Console.WriteLine();
        GameEventDispatcher dispatcher = new GameEventDispatcher();
        AchievementSystem achievements = new AchievementSystem();
        dispatcher.AddObserver(achievements);

        dispatcher.RaiseEvent("CoinCollected", 4);
        dispatcher.RaiseEvent("CoinCollected", 6); // На 10-й монеті спрацює досягнення
    }
}