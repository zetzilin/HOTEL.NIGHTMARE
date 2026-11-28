using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class ShardCounter : MonoBehaviour
{
    public static ShardCounter Instance;

    [Header("Shard Settings")]
    public int totalShards = 10;

    private int collectedShards = 0;

    private HashSet<int> collectedShardIds = new HashSet<int>();

    [Header("UI Settings")]
    public TMP_Text shardText;

    [Header("Door Settings")]
    public SlidingDoor slidingDoor;

    private bool doorUnlocked = false;

    public bool IsExitUnlocked => doorUnlocked;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        UpdateUI();
    }

    public void CollectShard(Shard shard)
    {
        if (shard == null)
            return;

        int shardID = shard.GetInstanceID();

        // Prevent duplicate collection
        if (!collectedShardIds.Add(shardID))
            return;

        collectedShards++;

        Debug.Log("Shards Collected: " + collectedShards);

        UpdateUI();

        if (collectedShards >= totalShards && !doorUnlocked)
        {
            doorUnlocked = true;

            Debug.Log("All Shards Collected! Door Unlocked!");

            if (shardText != null)
                shardText.text = "All Shards Collected!";

            if (slidingDoor != null)
            {
                slidingDoor.OpenDoor();
            }
            else
            {
                Debug.LogWarning("Sliding Door has not been assigned!");
            }
        }
    }

    private void UpdateUI()
    {
        if (shardText != null)
        {
            shardText.text = "Shards: " + collectedShards + " / " + totalShards;
        }
    }
}