using System;

public static class GameSounds
{
    public static event Action<SfxType> OnPlaySound;
    public static event Action<SfxType, float> OnPlayPitchedSound;
    public static event Action OnStopSfx;
    public static event Action<MusicType> OnPlayMusic;
    public static event Action<bool> OnStopMusic;
    public static event Action<float> OnSfxVolumeChanged;
    public static event Action<float> OnMusicVolumeChanged;

    public static event Action<SfxType, int> OnPlayComboSound;
    public static void Play(SfxType type) => OnPlaySound?.Invoke(type);
    public static void PlayPitched(SfxType type, float pitch) => OnPlayPitchedSound?.Invoke(type, pitch);
    public static void StopSfx() => OnStopSfx?.Invoke();
    public static void PlayMusic(MusicType type) => OnPlayMusic?.Invoke(type);
    public static void StopMusic(bool fade = true) => OnStopMusic?.Invoke(fade);
    public static void SetSfxVolume(float value) => OnSfxVolumeChanged?.Invoke(value);
    public static void SetMusicVolume(float value) => OnMusicVolumeChanged?.Invoke(value);
    public static void PlayCombo(SfxType type, int comboCount) => OnPlayComboSound?.Invoke(type, comboCount);

}

public enum SfxType
{
    TriangleValid,
    TrianglePerfect,
    TriangleInvalid,
    EnemyHit,
    EnemyDeath,
    GameOver,
    ButtonClick,
    Combo,
    COUNT
}

public enum MusicType
{
    Gameplay,
    COUNT
}