using UnityEngine;
using System.Collections;

public class SlotMachine : MonoBehaviour
{
    public Reel[] reels;

    public int credits = 100;
    public int bet = 5;

    private bool spinning;

    public void Spin()
    {
        if (spinning)
            return;

        if (credits < bet)
        {
            Debug.Log("Not enough credits!");
            return;
        }

        credits -= bet;

        StartCoroutine(SpinRoutine());
    }

    IEnumerator SpinRoutine()
    {
        spinning = true;

        StartCoroutine(reels[0].Spin(1.5f));
        StartCoroutine(reels[1].Spin(2.0f));
        StartCoroutine(reels[2].Spin(2.5f));

        yield return new WaitForSeconds(2.6f);

        CheckWin();

        spinning = false;
    }

    private void CheckWin()
    {
        SymbolData a = reels[0].CurrentSymbol.symbolData;
        SymbolData b = reels[1].CurrentSymbol.symbolData;
        SymbolData c = reels[2].CurrentSymbol.symbolData;

        Debug.Log(
            $"{a.symbolName} | {b.symbolName} | {c.symbolName}"
        );

        if (a == b && b == c)
        {
            credits += a.payout;

            Debug.Log(
                $"JACKPOT! Won {a.payout} credits"
            );
        }
        else if (a == b || b == c || a == c)
        {
            credits += bet * 2;

            Debug.Log(
                $"Small Win! Credits: {credits}"
            );
        }
        else
        {
            Debug.Log(
                $"No Win. Credits: {credits}"
            );
        }
    }
}