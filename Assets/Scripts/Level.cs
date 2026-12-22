using UnityEngine;

/// <summary>
/// One level of the game: its time limit, spawn point, gate and camera limits.
/// The feathers are the Feather objects inside it.
/// </summary>
public class Level : MonoBehaviour
{
    [SerializeField] private float timeLimit = 90f;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Gate gate;
    [SerializeField] private float minX;
    [SerializeField] private float maxX = 40f;

    private int featherCount = -1;

    public float TimeLimit => timeLimit;
    public Transform SpawnPoint => spawnPoint;
    public Gate Gate => gate;
    public float MinX => minX;
    public float MaxX => maxX;

    public int FeatherCount
    {
        get
        {
            if (featherCount < 0) featherCount = GetComponentsInChildren<Feather>(true).Length;
            return featherCount;
        }
    }
}
