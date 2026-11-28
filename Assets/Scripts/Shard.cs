using UnityEngine;

public class Shard : MonoBehaviour
{
    private bool isCollected = false;

    private void OnTriggerEnter(Collider other)
    {
        if (isCollected)
            return;

        if (other.CompareTag("Player"))
        {
            isCollected = true;

            Debug.Log("Shard Collected!");

            if (ShardCounter.Instance != null)
            {
                ShardCounter.Instance.CollectShard(this);
            }

            Destroy(gameObject);
        }
    }
}