using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Düşman İstatistikleri")]
    [SerializeField] private float _maxHealth = 50f;
    [SerializeField] private float _moveSpeed = 1.5f;
    [SerializeField] private int _scoreValue = 10;
    [Header("Hit Flash")]
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private Color _flashColor = Color.white; // 3 renk paletindeki açık/vurgu rengi
    [SerializeField] private float _flashDuration = 0.08f;
    private Color _originalColor;
    private Coroutine _flashCoroutine;
    public static event Action<Enemy> OnEnemySpawned;
    public static event Action<Enemy, bool> OnEnemyKilled; // bool: oyuncu tarafından mı öldürüldü?

    private Transform _targetBase;
    private float _currentHealth;
    private float _reachThreshold = 0.25f;
    public float OverkillDamage { get; private set; }
    public void Initialize(Transform baseTarget, float healthMultiplier = 1f, float speedMultiplier = 1f)
    {
        _targetBase = baseTarget;
        _currentHealth = _maxHealth * healthMultiplier;
        _moveSpeed *= speedMultiplier;

        OnEnemySpawned?.Invoke(this);
    }
    private void Awake()
    {
        if (_spriteRenderer == null)
            _spriteRenderer = GetComponent<SpriteRenderer>();

        if (_spriteRenderer != null)
            _originalColor = _spriteRenderer.color;
    }

    private void Update()
    {
        if (_targetBase == null) return;

        // Ters üçgenin alt sivri ucundaki üsse doğru doğrudan ilerle
        Vector2 currentPos = transform.position;
        Vector2 targetPos = _targetBase.position;

        transform.position = Vector2.MoveTowards(currentPos, targetPos, _moveSpeed * Time.deltaTime);

        // Üsse ulaştı mı kontrol et (Physics/Collider yüküne gerek kalmadan mesafe kontrolü)
        if (Vector2.Distance(transform.position, targetPos) <= _reachThreshold)
        {
            ReachBase();
        }
    }

    public void TakeDamage(float damage)
    {
        _currentHealth -= damage;

        if (_currentHealth <= 0f)
        {
            OverkillDamage = Mathf.Abs(_currentHealth);
            GameSounds.Play(SfxType.EnemyDeath); // <-- Ölüm sesi
            Die(killedByPlayer: true);
        }
        else
        {
            GameSounds.Play(SfxType.EnemyHit);   // <-- Hasar aldı ama ölmedi
            TriggerHitFlash();
        }
    }

    private void TriggerHitFlash()
    {
        if (_spriteRenderer == null) return;

        if (_flashCoroutine != null)
            StopCoroutine(_flashCoroutine);

        _flashCoroutine = StartCoroutine(HitFlashRoutine());
    }

    private System.Collections.IEnumerator HitFlashRoutine()
    {
        _spriteRenderer.color = _flashColor;
        yield return new WaitForSeconds(_flashDuration);
        _spriteRenderer.color = _originalColor;
        _flashCoroutine = null;
    }
    private void ReachBase()
    {
        BaseController baseCtrl = _targetBase.GetComponent<BaseController>();
        if (baseCtrl != null)
        {
            baseCtrl.OnBaseHit();
        }
        Die(killedByPlayer: false);
    }

    private void Die(bool killedByPlayer)
    {
        OnEnemyKilled?.Invoke(this, killedByPlayer);
        Destroy(gameObject);
    }

    public int ScoreValue => _scoreValue;
}