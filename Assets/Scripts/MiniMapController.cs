
using UnityEngine;
using System.Collections.Generic;

public class MiniMapController : MonoBehaviour
{
    [Header("Player Settings")]
    public Transform player;

    [Header("Map Settings")]
    public RectTransform mapArea;
    public RectTransform playerIcon;
    public RectTransform shardIconPrefab;

    [Header("Shard Settings")]
    public Transform[] shardObjects;

    [Header("Detection Settings")]
    public float detectionRadius = 15f;
    public float edgePadding = 20f;

    private List<RectTransform> shardIcons =
        new List<RectTransform>();

    void Start()
    {
        // Keep the player icon at the center.
        if (playerIcon != null)
        {
            playerIcon.anchoredPosition = Vector2.zero;
            playerIcon.localRotation = Quaternion.identity;
        }

        // Create one map icon for each shard.
        foreach (Transform shard in shardObjects)
        {
            if (shard != null && shardIconPrefab != null)
            {
                RectTransform icon = Instantiate(
                    shardIconPrefab,
                    mapArea
                );

                icon.gameObject.SetActive(false);
                shardIcons.Add(icon);
            }
            else
            {
                shardIcons.Add(null);
            }
        }
    }

    void Update()
    {
        if (player == null || mapArea == null)
            return;

        UpdatePlayerIcon();
        UpdateShardIcons();
    }

    void UpdatePlayerIcon()
    {
        if (playerIcon == null)
            return;

        playerIcon.anchoredPosition = Vector2.zero;

        // The player arrow always points upward
        // because the map rotates relative to the player.
        playerIcon.localRotation = Quaternion.identity;
    }

    void UpdateShardIcons()
    {
        float mapRadius = Mathf.Min(
            mapArea.rect.width,
            mapArea.rect.height
        ) / 2f - edgePadding;

        for (int i = 0; i < shardObjects.Length; i++)
        {
            Transform shard = shardObjects[i];
            RectTransform icon = shardIcons[i];

            if (icon == null)
                continue;

            // Hide icons when the shard is collected
            // or removed from the scene.
            if (shard == null || !shard.gameObject.activeInHierarchy)
            {
                icon.gameObject.SetActive(false);
                continue;
            }

            Vector3 difference = shard.position - player.position;

            // Ignore player height and use horizontal rotation only.
            Quaternion inverseRotation = Quaternion.Euler(
                0f,
                -player.eulerAngles.y,
                0f
            );

            Vector3 localDirection =
                inverseRotation * difference;

            float distance = new Vector2(
                localDirection.x,
                localDirection.z
            ).magnitude;

            // Only display nearby shards.
            if (distance > detectionRadius)
            {
                icon.gameObject.SetActive(false);
                continue;
            }

            icon.gameObject.SetActive(true);

            Vector2 mapPosition = new Vector2(
                localDirection.x,
                localDirection.z
            ) / detectionRadius * mapRadius;

            icon.anchoredPosition = mapPosition;
        }
    }
}
