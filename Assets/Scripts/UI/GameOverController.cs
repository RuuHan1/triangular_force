using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverController : MonoBehaviour
{
    [Header("3 Renkli Oyun Paleti")]
    [SerializeField] private Color _color1_Background = new Color(0.10f, 0.10f, 0.14f, 1f);
    [SerializeField] private Color _color2_Primary = new Color(0.95f, 0.95f, 0.90f, 1f);
    [SerializeField] private Color _color3_Accent = new Color(0.90f, 0.30f, 0.35f, 1f);

    [Header("Panel ve Animasyon Bileşenleri")]
    [SerializeField] private CanvasGroup _panelCanvasGroup;
    [SerializeField] private RectTransform _panelRect;
    [SerializeField] private float _transitionDuration = 0.25f;

    [Header("Renklendirilecek UI Elemanları")]
    [SerializeField] private Image _panelBackgroundImage; // Renk 1
    [SerializeField] private TMP_Text _gameOverTitleText; // Renk 3 (Vurgu)
    [SerializeField] private Image _retryButtonImage;     // Renk 3
    [SerializeField] private TMP_Text _retryButtonText;   // Renk 2
    [SerializeField] private TMP_Text _finalScoreText;
    [Header("Oyun Bittiğinde Kapatılacak Sistemler")]
    [SerializeField] private TriangleDrawController _drawController;
    [SerializeField] private TriangleWipeTransition _wipeTransition;
    [SerializeField] private GameObject _gameOverContentPanel;
    [SerializeField] private float _delayBeforeWipe = 0.25f;

    private Coroutine _animCoroutine;
    private int _currentScore;
    private void Awake()
    {
        //HideInstant();
    }

    private void OnEnable()
    {
        BaseController.OnGameOver += HandleGameOver;
        EnemyManager.OnScoreUpdated += HandleScoreUpdated;
    }

    private void OnDisable()
    {
        BaseController.OnGameOver -= HandleGameOver;
        EnemyManager.OnScoreUpdated -= HandleScoreUpdated;
    }

    private void OnValidate()
    {
        ApplyThreeColorPalette();
    }

    public void ApplyThreeColorPalette()
    {
        return;
        if (_panelBackgroundImage != null)
        {
            Color bg = _color1_Background;
            bg.a = _panelBackgroundImage.color.a;
            _panelBackgroundImage.color = bg;
        }

        if (_gameOverTitleText != null)
            _gameOverTitleText.color = _color3_Accent;

        if (_finalScoreText != null)
            _finalScoreText.color = _color2_Primary;

        if (_retryButtonImage != null)
            _retryButtonImage.color = _color3_Accent;

        if (_retryButtonText != null)
            _retryButtonText.color = _color2_Primary;
    }
    private void HandleGameOver()
    {
        if (_drawController != null)
            _drawController.enabled = false;

        if (_finalScoreText != null)
            _finalScoreText.text = $"SCORE: {_currentScore}";

        Time.timeScale = 0f;

        if (_animCoroutine != null) StopCoroutine(_animCoroutine);
        _animCoroutine = StartCoroutine(GameOverSequence());
    }

    public void OnRetryButtonClicked()
    {
        // Sahne yeniden yüklenmeden önce zaman akışını normale döndür
        GameSounds.Play(SfxType.ButtonClick);
        Time.timeScale = 1f;

        StartMenuController.SkipMenuOnNextLoad = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void HideInstant()
    {
        if (_panelCanvasGroup == null) return;
        _panelCanvasGroup.alpha = 0f;
        _panelCanvasGroup.interactable = false;
        _panelCanvasGroup.blocksRaycasts = false;
        _panelCanvasGroup.gameObject.SetActive(false);
    }

    private IEnumerator ShowPanelRoutine()
    {
        if (_panelCanvasGroup == null || _panelRect == null)
        {
            Debug.LogError("GameOverController: Panel CanvasGroup veya Panel Rect referansı eksik!");
            yield break;
        }

        _panelCanvasGroup.gameObject.SetActive(true);
        _panelCanvasGroup.interactable = false;
        _panelCanvasGroup.blocksRaycasts = true;

        float startTime = Time.realtimeSinceStartup;
        Vector3 startScale = new Vector3(0.88f, 0.88f, 1f);
        Vector3 targetScale = Vector3.one;

        while (true)
        {
            float elapsed = Time.realtimeSinceStartup - startTime;
            float t = Mathf.Clamp01(elapsed / _transitionDuration);
            float smoothT = t * t * (3f - 2f * t);

            _panelCanvasGroup.alpha = Mathf.Lerp(0f, 1f, smoothT);
            _panelRect.localScale = Vector3.Lerp(startScale, targetScale, smoothT);

            if (t >= 1f) break;
            yield return null;
        }

        _panelCanvasGroup.alpha = 1f;
        _panelRect.localScale = targetScale;
        _panelCanvasGroup.interactable = true;
    }
    private void HandleScoreUpdated(int newScore)
    {
        _currentScore = newScore;
    }
    private IEnumerator GameOverSequence()
    {
        yield return new WaitForSecondsRealtime(_delayBeforeWipe);

        _wipeTransition.PlayCloseWipe(() =>
        {
            if (_gameOverContentPanel != null)
                _gameOverContentPanel.SetActive(true);
        });
    }
}