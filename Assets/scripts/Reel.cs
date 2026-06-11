using UnityEngine;
using System.Collections;

public class Reel : MonoBehaviour
{
    [Header("Spin Settings")]
    public float spinSpeed = 1000f;

    [Header("Available Symbols")]
    public SymbolData[] availableSymbols;

    [Header("Layout")]
    public float symbolHeight = 120f;
    public float bottomLimit = -450f;

    private ReelSymbol[] symbols;
    private bool spinning;

    private void Start()
    {
        symbols = GetComponentsInChildren<ReelSymbol>();

        PopulateReel();
    }

    private void Update()
    {
        if (!spinning)
            return;

        foreach (ReelSymbol symbol in symbols)
        {
            RectTransform rect =
                symbol.GetComponent<RectTransform>();

            rect.anchoredPosition +=
                Vector2.down * spinSpeed * Time.deltaTime;

            if (rect.anchoredPosition.y < bottomLimit)
            {
                MoveToTop(symbol);
            }
        }
    }

    public IEnumerator Spin(float duration)
    {
        spinning = true;

        yield return new WaitForSeconds(duration);

        spinning = false;
    }

    private void PopulateReel()
    {
        foreach (ReelSymbol symbol in symbols)
        {
            int randomIndex =
                Random.Range(0, availableSymbols.Length);

            symbol.SetSymbol(
                availableSymbols[randomIndex]
            );
        }
    }

    private void MoveToTop(ReelSymbol symbol)
    {
        float highestY = float.MinValue;

        foreach (ReelSymbol s in symbols)
        {
            float y =
                s.GetComponent<RectTransform>()
                 .anchoredPosition.y;

            if (y > highestY)
            {
                highestY = y;
            }
        }

        RectTransform rect =
            symbol.GetComponent<RectTransform>();

        rect.anchoredPosition =
            new Vector2(
                rect.anchoredPosition.x,
                highestY + symbolHeight
            );

        int randomIndex =
            Random.Range(0, availableSymbols.Length);

        symbol.SetSymbol(
            availableSymbols[randomIndex]
        );
    }
}