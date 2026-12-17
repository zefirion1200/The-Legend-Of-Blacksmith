using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Showcase excerpt of visitor queue handling from ClientGenerator.
/// Depends on the project's Client component.
/// </summary>
public class NPCQueueManager : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject malePrefab;
    [SerializeField] private GameObject femalePrefab;
    [SerializeField] private Transform spawnPoint;

    [Header("Queue Settings")]
    [SerializeField] private int maxQueueSize = 5;
    [SerializeField] private float queueSpacing = 3f;
    [SerializeField] private List<Transform> orderPoints = new List<Transform>();

    private readonly List<Client> clientsInQueue = new List<Client>();

    public bool TryAddRandomClient()
    {
        if (clientsInQueue.Count >= maxQueueSize)
            return false;

        if (spawnPoint == null || (malePrefab == null && femalePrefab == null))
            return false;

        GameObject prefab = Random.value < 0.66f ? malePrefab : femalePrefab;

        if (prefab == null)
            prefab = malePrefab != null ? malePrefab : femalePrefab;

        GameObject instance = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);
        Client client = instance.GetComponent<Client>();

        if (client == null)
        {
            Destroy(instance);
            return false;
        }

        Transform targetPoint = GetRandomOrderPoint();

        if (targetPoint == null)
        {
            Destroy(instance);
            return false;
        }

        client.Initialize(targetPoint, GetComponent<ClientGenerator>());
        clientsInQueue.Add(client);
        UpdateQueuePositions();

        return true;
    }

    private Transform GetRandomOrderPoint()
    {
        if (orderPoints.Count == 0)
            return null;

        return orderPoints[Random.Range(0, orderPoints.Count)];
    }

    private void UpdateQueuePositions()
    {
        for (int i = 0; i < clientsInQueue.Count; i++)
        {
            if (clientsInQueue[i] != null)
                clientsInQueue[i].SetQueuePosition(i);
        }
    }

    public void ClientFinishedOrder(Client client)
    {
        if (!clientsInQueue.Contains(client))
            return;

        clientsInQueue.Remove(client);
        UpdateQueuePositions();
    }

    public Vector3 GetQueuePosition(int positionIndex)
    {
        if (orderPoints.Count == 0)
            return Vector3.zero;

        Transform basePoint = orderPoints[0];
        return basePoint.position + basePoint.forward * queueSpacing * positionIndex;
    }

    public bool IsClientFirstInQueue(Client client)
    {
        return clientsInQueue.Count > 0 && clientsInQueue[0] == client;
    }

    public void SetMaxQueueSize(int newSize)
    {
        maxQueueSize = Mathf.Max(1, newSize);
    }

    public void SetQueueSpacing(float spacing)
    {
        queueSpacing = Mathf.Max(1f, spacing);
        UpdateQueuePositions();
    }
}
