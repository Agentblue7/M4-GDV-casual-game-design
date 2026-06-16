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

    public ReelSymbol CurrentSymbol { get; private set; }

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

        SnapToGrid();

        CurrentSymbol = GetCenterSymbol();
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
                highestY = y;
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

    private void SnapToGrid()
    {
        foreach (ReelSymbol symbol in symbols)
        {
            RectTransform rect =
                symbol.GetComponent<RectTransform>();

            float snappedY =
                Mathf.Round(rect.anchoredPosition.y / symbolHeight)
                * symbolHeight;

            rect.anchoredPosition =
                new Vector2(
                    rect.anchoredPosition.x,
                    snappedY
                );
        }
    }

    private ReelSymbol GetCenterSymbol()
    {
        ReelSymbol closest = null;
        float closestDistance = float.MaxValue;

        foreach (ReelSymbol symbol in symbols)
        {
            float distance =
                Mathf.Abs(
                    symbol.GetComponent<RectTransform>()
                          .anchoredPosition.y
                );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = symbol;
            }
        }

        return closest;
    }
}