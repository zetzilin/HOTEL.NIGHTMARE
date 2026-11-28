using System.Collections;
using UnityEngine;

public sealed class CaptureJumpscare : MonoBehaviour
{
    [SerializeField] private GameObject presentation;
    [SerializeField] private Camera faceCamera;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private AnimationClip cameraShake;
    [SerializeField] private Canvas[] gameplayCanvases;
    [SerializeField, Min(0f)] private float blackHoldSeconds = .18f;

    [Header("Jumpscare Audio")]
    [SerializeField] private AudioClip screamClip;
    [SerializeField, Range(0f, 1f)] private float screamVolume = .75f;

    private AudioSource screamSource;

    public IEnumerator Play()
    {
        if (!presentation || !faceCamera || !playerCamera || !cameraShake)
            yield break;

        foreach (Canvas canvas in gameplayCanvases)
        {
            if (canvas)
                canvas.enabled = false;
        }

        playerCamera.enabled = false;
        presentation.SetActive(true);
        PlayScream();
        double start = Time.realtimeSinceStartupAsDouble;
        float elapsed = 0f;
        while (elapsed < cameraShake.length)
        {
            cameraShake.SampleAnimation(faceCamera.gameObject, elapsed);
            yield return null;
            elapsed = (float)(Time.realtimeSinceStartupAsDouble - start);
        }

        if (screamSource)
            screamSource.Stop();

        faceCamera.cullingMask = 0;
        faceCamera.backgroundColor = Color.black;
        yield return new WaitForSecondsRealtime(blackHoldSeconds);
    }

    private void PlayScream()
    {
        if (!screamClip)
            return;

        if (!screamSource)
        {
            screamSource = presentation.AddComponent<AudioSource>();
            screamSource.playOnAwake = false;
            screamSource.spatialBlend = 0f;
            screamSource.ignoreListenerPause = true;
        }

        screamSource.PlayOneShot(screamClip, screamVolume);
    }
}
