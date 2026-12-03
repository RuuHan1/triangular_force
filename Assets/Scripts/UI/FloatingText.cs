using System.Collections;
using TMPro;
using UnityEngine;

public class FloatingText : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;
    [SerializeField] private float _floatSpeed = 1.2f;
    [SerializeField] private float _duration = 0.75f;

    private Vector3 _moveDirection = Vector3.up;

    public void Setup(string message, Color color, float fontSize = 3.5f, float duration = 0.75f, float floatSpeed = 1.2f, Vector2? moveDirection = null)
    {
        if (_text == null) _text = GetComponent<TMP_Text>();

        _text.text = message;
        _text.color = color;
        _text.fontSize = fontSize;
        _duration = duration;
        _floatSpeed = floatSpeed;
        _moveDirection = moveDirection.HasValue ? ((Vector3)moveDirection.Value).normalized : Vector3.up;

        StartCoroutine(AnimateRoutine());
    }

    private IEnumerator AnimateRoutine()
    {
        float elapsed = 0f;
        Color startColor = _text.color;
        Vector3 startScale = transform.localScale * 0.7f;
        Vector3 peakScale = transform.localScale * 1.15f;
        Vector3 normalScale = transform.localScale;

        while (elapsed < _duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / _duration);

            transform.position += _moveDirection * (_floatSpeed * Time.deltaTime);

            if (t < 0.2f)
                transform.localScale = Vector3.Lerp(startScale, peakScale, t / 0.2f);
            else
                transform.localScale = Vector3.Lerp(peakScale, normalScale, (t - 0.2f) / 0.8f);

            if (t > 0.5f)
            {
                float alpha = Mathf.Lerp(startColor.a, 0f, (t - 0.5f) / 0.5f);
                _text.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            }

            yield return null;
        }

        Destroy(gameObject);
    }
}