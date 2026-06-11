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

        StartCoroutine(reels[0].Spin(1.5f));
        StartCoroutine(reels[1].Spin(2.0f));
        StartCoroutine(reels[2].Spin(2.5f));

        yield return new WaitForSeconds(2.6f);

        Debug.Log("Finished spinning");

        spinning = false;
    }
}