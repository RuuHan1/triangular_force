using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class PaletteBinding : MonoBehaviour
{
    [SerializeField] private ColorPalette _palette;
    [SerializeField] private ColorPalette.Slot _colorSlot = ColorPalette.Slot.Color2_Primary;
    [SerializeField] private bool _preserveAlpha = true;

    private void Awake()
    {
        ApplyColor();
    }

    private void OnValidate()
    {
        ApplyColor();
    }

    public void ApplyColor()
    {
        return;
        if (_palette == null) return;

        Color targetColor = _palette.GetColor(_colorSlot);

        if (TryGetComponent(out Camera cam))
        {
            cam.backgroundColor = targetColor;
        }

        if (TryGetComponent(out SpriteRenderer spriteRenderer))
        {
            if (_preserveAlpha) targetColor.a = spriteRenderer.color.a;
            spriteRenderer.color = targetColor;
        }

        // UI Image ve TextMeshProUGUI (TMP_Text) ortak taban sınıfı
        if (TryGetComponent(out Graphic uiGraphic))
        {
            if (_preserveAlpha) targetColor.a = uiGraphic.color.a;
            uiGraphic.color = targetColor;
        }

        if (TryGetComponent(out LineRenderer lineRenderer))
        {
            if (_preserveAlpha) targetColor.a = lineRenderer.startColor.a;
            lineRenderer.startColor = targetColor;
            lineRenderer.endColor = targetColor;
        }
    }
}