using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private Obstacle obstaclePrefab;
    [SerializeField] private Transform topAnchor;
    [SerializeField] private Transform bottomAnchor;

    [Header("Timing")]
    [SerializeField] private float startInterval = 1.2f;
    [SerializeField] private float minInterval = 0.4f;
    [SerializeField] private float firstSpawnDelay = 1.0f;

    [Header("Speed")]
    [SerializeField] private float startSpeed = 4f;
    [SerializeField] private float maxSpeed = 10f;

    [Header("Difficulty")]
    [SerializeField] private int scoreToMaxDifficulty = 50;

    [Header("Spawn area")]
    [SerializeField] private float spawnPadding = 1.5f;

    private IGameService gameService;
    private Camera cam;
    private float timer;
    private int currentScore;
    private bool active;

    public void Initialize(IGameService service)
    {
        gameService = service;
        cam = Camera.main;

        gameService.OnScoreChanged += HandleScoreChanged;
        gameService.OnGameOver += HandleGameOver;

        timer = firstSpawnDelay;
        active = true;
    }

    private void OnDestroy()
    {
        if (gameService == null) return;
        gameService.OnScoreChanged -= HandleScoreChanged;
        gameService.OnGameOver -= HandleGameOver;
    }

    private void Update()
    {
        if (!active || gameService == null) return;
        if (gameService.StateMachine.CurrentStateType != GameStateType.Playing) return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            Spawn();
            timer = CurrentInterval();
        }
    }

    private void Spawn()
    {
        bool top = Random.value < 0.5f;
        Transform anchor = top ? topAnchor : bottomAnchor;
        BallColor color = Random.value < 0.5f ? BallColor.Red : BallColor.Blue;

        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;
        float x = Random.Range(-halfW * 0.8f, halfW * 0.8f);
        float y = top ? halfH + spawnPadding : -halfH - spawnPadding;

        var obs = Instantiate(obstaclePrefab, new Vector3(x, y, 0f), Quaternion.identity);
        obs.Setup(color, anchor.position, CurrentSpeed(), OnObstacleResolved);
    }

    private void OnObstacleResolved(bool correct)
    {
        if (correct)
            gameService.AddScore(1);
        else
            gameService.GameOver();
    }

    private void HandleScoreChanged(int score) => currentScore = score;
    private void HandleGameOver(int _, int __) => active = false;

    private float Difficulty01() =>
        scoreToMaxDifficulty <= 0 ? 1f : Mathf.Clamp01((float)currentScore / scoreToMaxDifficulty);

    private float CurrentInterval() => Mathf.Lerp(startInterval, minInterval, Difficulty01());
    private float CurrentSpeed() => Mathf.Lerp(startSpeed, maxSpeed, Difficulty01());
}
