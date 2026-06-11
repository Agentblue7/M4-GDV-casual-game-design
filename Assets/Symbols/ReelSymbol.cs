using UnityEngine;
using UnityEngine.UI;

public class ReelSymbol : MonoBehaviour
{
    public SymbolData symbolData;
    public Image image;

    private void Awake()
    {
        if (image == null)
            image = GetComponent<Image>();

        UpdateVisual();
    }

    public void SetSymbol(SymbolData newSymbol)
    {
        symbolData = newSymbol;
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        if (symbolData != null)
            image.sprite = symbolData.sprite;
    }
}