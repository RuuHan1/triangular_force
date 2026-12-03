using UnityEngine;

[CreateAssetMenu(fileName = "MainColorPalette", menuName = "Game/Color Palette")]
public class ColorPalette : ScriptableObject
{
    public enum Slot
    {
        Color1_Background,
        Color2_Primary,
        Color3_Accent
    }

    [Header("3 Renkli Oyun Paleti")]
    public Color color1_Background = new Color(0.08f, 0.08f, 0.1f, 1f);
    public Color color2_Primary = Color.white;
    public Color color3_Accent = new Color(1f, 0.85f, 0.2f, 1f);

    public Color GetColor(Slot slot)
    {
        return slot switch
        {
            Slot.Color1_Background => color1_Background,
            Slot.Color2_Primary => color2_Primary,
            Slot.Color3_Accent => color3_Accent,
            _ => color2_Primary
        };
    }
}