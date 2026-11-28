using UnityEngine;

[RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
public class HotelExitTrigger : MonoBehaviour
{
    [SerializeField] private ShardCounter shardCounter;
    [SerializeField] private GameOverUI results;

    private bool completed;

    private void OnTriggerEnter(Collider other)
    {
        if (completed || shardCounter == null || !shardCounter.IsExitUnlocked || results == null)
            return;

        if (!other.CompareTag("Player") || !other.TryGetComponent(out PlayerController player))
            return;

        completed = true;
        player.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        results.ShowWin();
    }
}
