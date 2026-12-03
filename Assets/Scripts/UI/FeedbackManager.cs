using TMPro;
using UnityEngine;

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
    [SerializeField] private Vector2 _leftComboMin = new Vector2(-4.5f, -2.5f);
    [SerializeField] private Vector2 _leftComboMax = new Vector2(-2.2f, 2.5f);
    [SerializeField] private Vector2 _rightComboMin = new Vector2(2.2f, -2.5f);
    [SerializeField] private Vector2 _rightComboMax = new Vector2(4.5f, 2.5f);

    private void Awake()
    {
       
        if (_baseScoreText != null)
        {
            _baseScoreText.color = _color2_Primary;
            _baseScoreText.text = "0";
        }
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

        // Kombo 2x ve üzeriyse sağ/sol boşlukta büyük fontla çıkar
        if (comboCount >= 2)
        {
            bool spawnRight = Random.value > 0.5f;
            Vector2 min = spawnRight ? _rightComboMin : _leftComboMin;
            Vector2 max = spawnRight ? _rightComboMax : _leftComboMax;

            Vector2 comboPos = new Vector2(Random.Range(min.x, max.x), Random.Range(min.y, max.y));
            float randomTilt = Random.Range(-15f, 15f);

            FloatingText comboPopup = Instantiate(_worldFloatingTextPrefab, comboPos, Quaternion.Euler(0f, 0f, randomTilt));
            comboPopup.Setup($"{comboCount}x", _color3_Accent, _comboFontSize, duration: 0.9f, floatSpeed: 0.5f, moveDirection: Vector2.up);
        }
    }

    private void HandleDamageFeedback(Vector2 enemyPos, float damage)
    {
        if (_worldFloatingTextPrefab == null) return;

        Vector2 offsetPos = enemyPos + new Vector2(Random.Range(-0.2f, 0.2f), 0.2f);
        FloatingText dmgPopup = Instantiate(_worldFloatingTextPrefab, offsetPos, Quaternion.identity);
        dmgPopup.Setup($"-{Mathf.RoundToInt(damage)}", _color2_Primary, _damageFontSize, duration: 0.55f, floatSpeed: 1.3f, moveDirection: Vector2.up);
    }

    public static void SpawnScorePopup(Vector2 enemyPos, int points)
    {
        if (Instance == null || Instance._worldFloatingTextPrefab == null) return;

        float dirX = Random.value > 0.5f ? 0.5f : -0.5f;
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
        DrawRectGizmo(_leftComboMin, _leftComboMax);
        DrawRectGizmo(_rightComboMin, _rightComboMax);
    }

    private void DrawRectGizmo(Vector2 min, Vector2 max)
    {
        Vector3 center = (min + max) * 0.5f;
        Vector3 size = new Vector3(Mathf.Abs(max.x - min.x), Mathf.Abs(max.y - min.y), 0f);
        Gizmos.DrawWireCube(center, size);
    }
}