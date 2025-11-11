using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public TileManager tileManager;
    public BuildManager buildManager;
    public GolferManager golferManager;
    public EconomyManager economyManager;
    public ProgressionManager progressionManager;
    public TimeManager timeManager;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this; DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        tileManager.Initialize();
        economyManager.Initialize();
        progressionManager.Initialize();
        timeManager.Initialize();
        golferManager.Initialize();
    }

    private void Update()
    {
        timeManager.Tick(Time.deltaTime);
    }
}