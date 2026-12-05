using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StartMenuController : MonoBehaviour
{
    public static bool SkipMenuOnNextLoad = false;
    [Header("3 Renkli Oyun Paleti (Tek Yerden Kontrol)")]
    [SerializeField] private Color _color1_Background = new Color(0.10f, 0.10f, 0.14f, 1f); // Koyu Ton
    [SerializeField] private Color _color2_Primary = new Color(0.95f, 0.95f, 0.90f, 1f); // Açık / Çizgi Tonu
    [SerializeField] private Color _color3_Accent = new Color(0.90f, 0.30f, 0.35f, 1f); // Vurgu Tonu

    [Header("Panel ve Animasyon Bileşenleri")]
    [SerializeField] private CanvasGroup _menuCanvasGroup;
    [SerializeField] private RectTransform _panelRect;
    [SerializeField] private float _transitionDuration = 0.25f;

    [Header("Renklendirilecek Menü Elemanları")]
    [SerializeField] private Image _panelBackgroundImage; // Renk 1 uygulanır
    [SerializeField] private Image _playButtonImage;      // Renk 3 uygulanır
    [SerializeField] private TMP_Text _playButtonText;    // Renk 2 uygulanır
    [SerializeField] private TMP_Text _titleText;         // Renk 2 uygulanır (Opsiyonel)

    [Header("Oyun Başlayınca Aktifleşecek Sistemler")]
    [SerializeField] private TriangleDrawController _drawController;
    [SerializeField] private WaveSpawner _waveSpawner;

    private Coroutine _animCoroutine;

    private void Awake()
    {
        ApplyThreeColorPalette();
    }

    private void Start()
    {
        if (SkipMenuOnNextLoad)
        {
            SkipMenuOnNextLoad = false;
            _menuCanvasGroup.gameObject.SetActive(false);
            SetGameplayActive(true);
            GameSounds.PlayMusic(MusicType.Gameplay);
            return;
        }

        SetGameplayActive(false);
        ShowMenuInstant();
    }


    // Inspector'da renkleri değiştirdiğin an sahnede önizlemek için
    private void OnValidate()
    {
        ApplyThreeColorPalette();
    }

    public void ApplyThreeColorPalette()
    {
        return;
        if (_panelBackgroundImage != null)
        {
            // Arka plan hafif yarı saydam kalsın istersen alfa değerini koru
            Color bg = _color1_Background;
            bg.a = _panelBackgroundImage.color.a;
            _panelBackgroundImage.color = bg;
        }

        if (_playButtonImage != null)
            _playButtonImage.color = _color3_Accent;

        if (_playButtonText != null)
            _playButtonText.color = _color2_Primary;

        if (_titleText != null)
            _titleText.color = _color2_Primary;
    }

    /// <summary>
    /// Play butonunun OnClick() olayına bağlanır.
    /// </summary>
    public void OnPlayButtonClicked()
    {
        GameSounds.Play(SfxType.ButtonClick);
        GameSounds.PlayMusic(MusicType.Gameplay);
        if (_animCoroutine != null) StopCoroutine(_animCoroutine);
        _animCoroutine = StartCoroutine(AnimateMenuRoutine(show: false));
    }

    /// <summary>
    /// Game Over sonrasında veya tekrar açmak istediğinde çağrılabilir.
    /// </summary>
    public void OpenMenu()
    {
        SetGameplayActive(false);
        if (_animCoroutine != null) StopCoroutine(_animCoroutine);
        _animCoroutine = StartCoroutine(AnimateMenuRoutine(show: true));
    }

    private void ShowMenuInstant()
    {
        _menuCanvasGroup.gameObject.SetActive(true);
        _menuCanvasGroup.alpha = 1f;
        _menuCanvasGroup.interactable = true;
        _menuCanvasGroup.blocksRaycasts = true;
        _panelRect.localScale = Vector3.one;
    }

    private IEnumerator AnimateMenuRoutine(bool show)
    {
        if (show)
        {
            _menuCanvasGroup.gameObject.SetActive(true);
        }

        _menuCanvasGroup.interactable = false;
        _menuCanvasGroup.blocksRaycasts = show;

        float startAlpha = _menuCanvasGroup.alpha;
        float targetAlpha = show ? 1f : 0f;

        Vector3 startScale = _panelRect.localScale;
        Vector3 targetScale = show ? Vector3.one : new Vector3(0.88f, 0.88f, 1f);

        float elapsed = 0f;
        while (elapsed < _transitionDuration)
        {
            // Time.timeScale 0 olsa bile animasyonun akması için unscaledDeltaTime kullanıyoruz
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / _transitionDuration);

            // Smoothstep eğrisi (yumuşak hızlanma ve yavaşlama)
            float smoothT = t * t * (3f - 2f * t);

            _menuCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, smoothT);
            _panelRect.localScale = Vector3.Lerp(startScale, targetScale, smoothT);

            yield return null;
        }

        _menuCanvasGroup.alpha = targetAlpha;
        _panelRect.localScale = targetScale;

        if (show)
        {
            _menuCanvasGroup.interactable = true;
        }
        else
        {
            _menuCanvasGroup.gameObject.SetActive(false);
            SetGameplayActive(true); // Panel tamamen kapandığı an oyunu başlat
        }
    }

    private void SetGameplayActive(bool isActive)
    {
        if (_drawController != null) _drawController.enabled = isActive;
        if (_waveSpawner != null) _waveSpawner.enabled = isActive;

        Time.timeScale = isActive ? 1f : 0f;
    }
}