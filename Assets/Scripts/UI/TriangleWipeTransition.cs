using System;
using System.Collections;
using UnityEngine;

public class TriangleWipeTransition : MonoBehaviour
{
    [Header("Referanslar")]
    [SerializeField] private RectTransform _leftPanel;
    [SerializeField] private RectTransform _rightPanel;
    [SerializeField] private GameObject _solidCoverPanel; // Kapanınca 1px dikişi ve kenar çizgisini kapatır

    [Header("Animasyon Ayarları")]
    [SerializeField] private float _duration = 0.28f;
    [SerializeField] private float _overlapPadding = 4f; // Alt-piksel boşluk kalmaması için hafif içe basma

    private Coroutine _wipeCoroutine;

    private void Awake()
    {
        ResetPanels();
    }

    public void ResetPanels()
    {
        if (_leftPanel != null) _leftPanel.gameObject.SetActive(false);
        if (_rightPanel != null) _rightPanel.gameObject.SetActive(false);
        if (_solidCoverPanel != null) _solidCoverPanel.SetActive(false);
    }

    public void PlayCloseWipe(Action onCompleted = null)
    {
        if (_wipeCoroutine != null)
            StopCoroutine(_wipeCoroutine);

        _wipeCoroutine = StartCoroutine(CloseRoutine(onCompleted));
    }

    private IEnumerator CloseRoutine(Action onCompleted)
    {
        float width = ((RectTransform)transform).rect.width;

        Vector2 leftStart = new Vector2(-width, 0f);
        Vector2 rightStart = new Vector2(width, 0f);
        Vector2 leftEnd = new Vector2(_overlapPadding, 0f);
        Vector2 rightEnd = new Vector2(-_overlapPadding, 0f);

        _leftPanel.anchoredPosition = leftStart;
        _rightPanel.anchoredPosition = rightStart;
        _leftPanel.gameObject.SetActive(true);
        _rightPanel.gameObject.SetActive(true);

        if (_solidCoverPanel != null)
            _solidCoverPanel.SetActive(false);

        float elapsed = 0f;
        while (elapsed < _duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / _duration);

            // Hızlı başlayıp sert oturan Ease-Out (Cubic)
            float eased = 1f - Mathf.Pow(1f - t, 3f);

            _leftPanel.anchoredPosition = Vector2.Lerp(leftStart, leftEnd, eased);
            _rightPanel.anchoredPosition = Vector2.Lerp(rightStart, rightEnd, eased);

            yield return null;
        }

        _leftPanel.anchoredPosition = leftEnd;
        _rightPanel.anchoredPosition = rightEnd;

        if (_solidCoverPanel != null)
            _solidCoverPanel.SetActive(true);

        _leftPanel.gameObject.SetActive(false);
        _rightPanel.gameObject.SetActive(false);

        _wipeCoroutine = null;
        onCompleted?.Invoke();
    }
}