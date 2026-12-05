using System;
using TMPro;
using UnityEngine;

[Serializable]
public struct TriangleZone
{
    public Vector2 p1;
    public Vector2 p2;
    public Vector2 p3;

    public Vector2 GetRandomPoint()
    {
        float r1 = UnityEngine.Random.value;
        float r2 = UnityEngine.Random.value;

        if (r1 + r2 > 1f)
        {
            r1 = 1f - r1;
            r2 = 1f - r2;
        }

        return p1 + r1 * (p2 - p1) + r2 * (p3 - p1);
    }

    public void DrawGizmo()
    {
        Gizmos.DrawLine(p1, p2);
        Gizmos.DrawLine(p2, p3);
        Gizmos.DrawLine(p3, p1);
    }
}

public class FeedbackManager : MonoBehaviour
{
    public static FeedbackManager Instance { get; private set; }

    [Header("3 Renkli Oyun Paleti")]
    [SerializeField] private Color _color2_Primary = Color.white;
    [SerializeField] private Color _color3_Accent = new Color(1f, 0.85f, 0.2f, 1f);

    [Header("Prefab ve UI Referansları")]
    [SerializeField] private FloatingText _worldFloatingTextPrefab;
    [SerializeField] private TMP_Text _baseScoreText;

    [Header("Font Boyutları")]
    [SerializeField] private float _scorePopupFontSize = 3.2f;
    [SerializeField] private float _damageFontSize = 2.6f;
    [SerializeField] private float _comboFontSize = 10f;

    [Header("Sağ & Sol Kombo Çıkış Bölgeleri")]
    [SerializeField]
    private TriangleZone _leftComboZone = new TriangleZone
    {
        p1 = new Vector2(-4.2f, -3.5f),
        p2 = new Vector2(-1.5f, -3.5f),
        p3 = new Vector2(-4.2f, 2.0f)
    };

    [SerializeField]
    private TriangleZone _rightComboZone = new TriangleZone
    {
        p1 = new Vector2(4.2f, -3.5f),
        p2 = new Vector2(1.5f, -3.5f),
        p3 = new Vector2(4.2f, 2.0f)
    };

    private void Awake()
    {
        Instance = this;

        if (_baseScoreText != null)
        {
            _baseScoreText.color = _color2_Primary;
            _baseScoreText.text = "0";
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void OnEnable()
    {
        TriangleDrawController.OnTriangleCompleted += HandleTriangleFeedback;
        EnemyManager.OnEnemyDamaged += HandleDamageFeedback;
        EnemyManager.OnScoreUpdated += HandleScoreUpdated;
    }

    private void OnDisable()
    {
        TriangleDrawController.OnTriangleCompleted -= HandleTriangleFeedback;
        EnemyManager.OnEnemyDamaged -= HandleDamageFeedback;
        EnemyManager.OnScoreUpdated -= HandleScoreUpdated;
    }

    private void HandleTriangleFeedback(TriangleResult result, int comboCount)
    {
        if (_worldFloatingTextPrefab == null) return;

        // Kombo 2x ve üzeriyse sağ/sol üçgen boşlukta büyük fontla çıkar
        if (comboCount >= 2)
        {
            bool spawnRight = UnityEngine.Random.value > 0.5f;
            Vector2 comboPos = spawnRight
                ? _rightComboZone.GetRandomPoint()
                : _leftComboZone.GetRandomPoint();

            float randomTilt = UnityEngine.Random.Range(-15f, 15f);

            FloatingText comboPopup = Instantiate(_worldFloatingTextPrefab, comboPos, Quaternion.Euler(0f, 0f, randomTilt));
            comboPopup.Setup($"{comboCount}x", _color3_Accent, _comboFontSize, duration: 0.9f, floatSpeed: 0.5f, moveDirection: Vector2.up);
        }
    }

    private void HandleDamageFeedback(Vector2 enemyPos, float damage)
    {
        if (_worldFloatingTextPrefab == null) return;

        Vector2 offsetPos = enemyPos + new Vector2(UnityEngine.Random.Range(-0.2f, 0.2f), 0.2f);
        FloatingText dmgPopup = Instantiate(_worldFloatingTextPrefab, offsetPos, Quaternion.identity);
        dmgPopup.Setup($"-{Mathf.RoundToInt(damage)}", _color2_Primary, _damageFontSize, duration: 0.55f, floatSpeed: 1.3f, moveDirection: Vector2.up);
    }

    public static void SpawnScorePopup(Vector2 enemyPos, int points)
    {
        if (Instance == null || Instance._worldFloatingTextPrefab == null) return;

        float dirX = UnityEngine.Random.value > 0.5f ? 0.5f : -0.5f;
        Vector2 scoreDir = new Vector2(dirX, 1f);
        Vector2 offsetPos = enemyPos + new Vector2(0f, 0.35f);

        FloatingText scorePopup = Instantiate(Instance._worldFloatingTextPrefab, offsetPos, Quaternion.identity);
        scorePopup.Setup($"+{points}", Instance._color3_Accent, Instance._scorePopupFontSize, duration: 0.75f, floatSpeed: 1.15f, moveDirection: scoreDir);
    }

    private void HandleScoreUpdated(int newTotalScore)
    {
        if (_baseScoreText != null)
        {
            _baseScoreText.text = newTotalScore.ToString();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        _leftComboZone.DrawGizmo();
        _rightComboZone.DrawGizmo();
    }
}