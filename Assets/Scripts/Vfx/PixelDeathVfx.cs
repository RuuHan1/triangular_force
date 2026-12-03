using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PixelDeathVfx : MonoBehaviour
{
    [Header("Palet")]
    [SerializeField] private ColorPalette _palette;
    [SerializeField] private Color _fallbackPrimary = Color.white;
    [SerializeField] private Color _fallbackAccent = new Color(1f, 0.85f, 0.2f, 1f);

    [Header("Parçacık Ayarları")]
    [SerializeField] private int _particleCount = 10;
    [SerializeField] private float _minSpeed = 2.5f;
    [SerializeField] private float _maxSpeed = 6.5f;
    [SerializeField] private float _duration = 0.28f;
    [SerializeField] private float _startScale = 0.14f;
    [SerializeField] private float _drag = 8f;
    [SerializeField] private int _sortingOrder = 15;
    [SerializeField] private string _sortingLayerName = "Vfx";
    private static Sprite _pixelSprite;

    private void Awake()
    {
        if (_pixelSprite == null)
        {
            Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            _pixelSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        }
    }

    private void OnEnable()
    {
        Enemy.OnEnemyKilled += HandleEnemyKilled;
    }

    private void OnDisable()
    {
        Enemy.OnEnemyKilled -= HandleEnemyKilled;
    }

    private void HandleEnemyKilled(Enemy enemy, bool killedByPlayer)
    {
        if (!killedByPlayer || enemy == null) return;
        SpawnBurst(enemy.transform.position);
    }

    public void SpawnBurst(Vector2 position)
    {
        Color primary = _palette != null ? _palette.color2_Primary : _fallbackPrimary;
        Color accent = _palette != null ? _palette.color3_Accent : _fallbackAccent;

        for (int i = 0; i < _particleCount; i++)
        {
            GameObject p = new GameObject("PixelChunk");
            p.transform.position = position;

            SpriteRenderer sr = p.AddComponent<SpriteRenderer>();
            sr.sprite = _pixelSprite;
            sr.sortingLayerName = _sortingLayerName;
            sr.sortingOrder = _sortingOrder;
            sr.color = (i % 3 == 0) ? accent : primary;

            float angle = Random.Range(0f, Mathf.PI * 2f);
            float speed = Random.Range(_minSpeed, _maxSpeed);
            Vector2 velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;
            float scale = _startScale * Random.Range(0.75f, 1.35f);

            StartCoroutine(AnimateChunk(p, sr, velocity, scale, accent));
        }
    }

    private IEnumerator AnimateChunk(GameObject chunk, SpriteRenderer sr, Vector2 velocity, float initialScale, Color flashColor)
    {
        Color finalColor = sr.color;
        sr.color = flashColor; // İlk karede vurgu rengiyle parlar

        float elapsed = 0f;
        while (elapsed < _duration)
        {
            if (chunk == null) yield break;

            float dt = Time.deltaTime;
            elapsed += dt;
            float t = elapsed / _duration;

            if (elapsed > 0.04f)
                sr.color = finalColor;

            velocity = Vector2.Lerp(velocity, Vector2.zero, _drag * dt);
            chunk.transform.position += (Vector3)(velocity * dt);

            float currentScale = Mathf.Lerp(initialScale, 0f, t * t);
            chunk.transform.localScale = new Vector3(currentScale, currentScale, 1f);

            yield return null;
        }

        if (chunk != null)
            Destroy(chunk);
    }
}