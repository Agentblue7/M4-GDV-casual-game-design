using UnityEngine;
using System.Collections;

public class SlotMachine : MonoBehaviour
{
    public Reel[] reels;

    private bool spinning;

    public void Spin()
    {
        if (spinning)
            return;

        StartCoroutine(SpinRoutine());
    }

    IEnumerator SpinRoutine()
    {
        spinning = true;

        yield return StartCoroutine(reels[0].Spin(1.5f));
        yield return StartCoroutine(reels[1].Spin(2.0f));
        yield return StartCoroutine(reels[2].Spin(2.5f));

        CheckWin();

        spinning = false;
    }

    void CheckWin()
    {
        Debug.Log("Checking Win...");
    }
}