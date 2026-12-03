using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    [Header("Titreme Şiddetleri (Süre, Şiddet)")]
    [SerializeField] private float _comboShakeDuration = 0.12f;
    [SerializeField] private float _comboShakeMagnitude = 0.08f;

    [SerializeField] private float _killShakeDuration = 0.1f;
    [SerializeField] private float _killShakeMagnitude = 0.06f;

    [SerializeField] private float _gameOverShakeDuration = 0.35f;
    [SerializeField] private float _gameOverShakeMagnitude = 0.25f;

    private Vector3 _originalPosition;
    private float _remainingDuration;
    private float _currentMagnitude;

    private void Awake()
    {
        Instance = this;
        _originalPosition = transform.localPosition;
    }

    private void OnEnable()
    {
        TriangleDrawController.OnTriangleCompleted += HandleTriangleCompleted;
        Enemy.OnEnemyKilled += HandleEnemyKilled;
        BaseController.OnGameOver += HandleGameOver;
    }

    private void OnDisable()
    {
        TriangleDrawController.OnTriangleCompleted -= HandleTriangleCompleted;
        Enemy.OnEnemyKilled -= HandleEnemyKilled;
        BaseController.OnGameOver -= HandleGameOver;
    }

    private void LateUpdate()
    {
        if (_remainingDuration > 0f)
        {
            _remainingDuration -= Time.unscaledDeltaTime;

            float offsetX = Random.Range(-1f, 1f) * _currentMagnitude;
            float offsetY = Random.Range(-1f, 1f) * _currentMagnitude;

            transform.localPosition = _originalPosition + new Vector3(offsetX, offsetY, 0f);

            if (_remainingDuration <= 0f)
            {
                transform.localPosition = _originalPosition;
                _currentMagnitude = 0f;
            }
        }
    }

    public static void Shake(float duration, float magnitude)
    {
        if (Instance == null) return;

        // Daha şiddetli bir titreme devam ediyorsa zayıf olanla ezme
        if (magnitude >= Instance._currentMagnitude || Instance._remainingDuration <= 0f)
        {
            Instance._remainingDuration = duration;
            Instance._currentMagnitude = magnitude;
        }
    }

    private void HandleTriangleCompleted(TriangleResult result, int comboCount)
    {
        if (comboCount >= 1)
            Shake(_comboShakeDuration, _comboShakeMagnitude);
    }

    private void HandleEnemyKilled(Enemy enemy, bool killedByPlayer)
    {
        if (killedByPlayer)
            Shake(_killShakeDuration, _killShakeMagnitude);
    }

    private void HandleGameOver()
    {
        Shake(_gameOverShakeDuration, _gameOverShakeMagnitude);
    }
}