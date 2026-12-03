using System.Collections;
using UnityEngine;

public class BounceEffect : MonoBehaviour
{
    public float bounceHeight = 0.5f; // Height of the bounce
    public float bounceDuration = 0.5f; // Duration of the bounce
    public int bounceCount = 3; // Number of bounces

    public void StartBounce()
    {
        StartCoroutine(BounceHandler());
    }

    private IEnumerator BounceHandler()
    {
        Vector3 startPos = transform.position;
        float localBounceHeight = bounceHeight;
        float localBounceDuration = bounceDuration;

        for (int i = 0; i < bounceCount; i++)
        {
            yield return Bounce(startPos, localBounceHeight, localBounceDuration / 2f);
            // Reduce bounce height and duration for the next bounce
            localBounceHeight *= 0.5f; // Reduce height by half
            localBounceDuration *= 0.5f; // Reduce duration by half
        }

        // Ensure the object ends up at the original position
        transform.position = startPos;
    }

    private IEnumerator Bounce(Vector3 start, float height, float duration)
    {
        // Move up
        float elapsedTime = 0f;
        Vector3 peak = start + Vector3.up * height;
        while (elapsedTime < duration)
        {
            transform.position = Vector3.Lerp(start, peak, (elapsedTime / duration));
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        // Move down
        elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            transform.position = Vector3.Lerp(peak, start, (elapsedTime / duration));
            elapsedTime += Time.deltaTime;
            yield return null;
        }
    }
}
