using UnityEngine;
using UnityEngine.UI;

public class InkBarUI : MonoBehaviour
{
    [Header("UI Bileşenleri")]
    [SerializeField] private Image _fillImage;          // Doluluk oranı değişecek olan bar görseli
    [SerializeField] private GameObject _barContainer;  // Sadece çizim yaparken göstermek isterseniz ana obje (Opsiyonel)

    [Header("Renk ve Görünüm Ayarları")]
    [SerializeField] private Color _normalColor = new Color(0.2f, 0.85f, 1f, 1f);
    [SerializeField] private Color _lowInkColor = new Color(1f, 0.25f, 0.25f, 1f);
    [SerializeField] private float _lowInkThreshold = 0.25f; // %25'in altına inince kırmızıya döner
    [SerializeField] private bool _hideWhenFull = false;     // Çizim yapılmıyorken barı gizle

    private void OnEnable()
    {
        TriangleDrawController.OnInkUpdated += UpdateInkBar;
    }

    private void OnDisable()
    {
        TriangleDrawController.OnInkUpdated -= UpdateInkBar;
    }

    private void Start()
    {
        UpdateInkBar(1f);
    }

    private void UpdateInkBar(float remainingRatio)
    {
        if (_fillImage == null) return;

        _fillImage.fillAmount = remainingRatio;

        // Kalan mürekkep eşik değerin altındaysa uyarı rengine geç
        _fillImage.color = remainingRatio <= _lowInkThreshold
            ? _lowInkColor
            : _normalColor;

        // İsteğe bağlı: Sadece çizim esnasında barı görünür kıl
        if (_hideWhenFull && _barContainer != null)
        {
            bool shouldShow = remainingRatio < 0.999f;
            if (_barContainer.activeSelf != shouldShow)
            {
                _barContainer.SetActive(shouldShow);
            }
        }
    }
}