using UnityEngine;
using UnityEngine.AI;

[DisallowMultipleComponent]
[RequireComponent(typeof(KillerAI))]
public sealed class KillerChaseAudio : MonoBehaviour
{
    [SerializeField] private AudioClip chaseLoop;
    [SerializeField, Range(0f, 1f)] private float volume = 0.65f;
    [SerializeField, Min(0.1f)] private float audibleDistance = 18f;

    private KillerAI killer;
    private NavMeshAgent agent;
    private AudioSource source;

    private void Awake()
    {
        killer = GetComponent<KillerAI>();
        agent = GetComponent<NavMeshAgent>();

        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = true;
        source.spatialBlend = 1f;
        source.dopplerLevel = 0f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = 1f;
    }

    private void LateUpdate()
    {
        bool shouldPlay = chaseLoop && Time.timeScale > 0f && killer.isActiveAndEnabled
            && killer.currentState == KillerAI.AIState.Chase
            && agent && agent.isActiveAndEnabled && agent.isOnNavMesh && !agent.isStopped;

        if (!shouldPlay)
        {
            if (source.isPlaying)
                source.Stop();
            return;
        }

        source.volume = volume;
        source.maxDistance = Mathf.Max(source.minDistance, audibleDistance);
        if (source.clip != chaseLoop)
            source.clip = chaseLoop;

        if (!source.isPlaying)
            source.Play();
    }

    private void OnDisable()
    {
        if (source)
            source.Stop();
    }
}
