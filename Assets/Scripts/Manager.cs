using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class Manager : MonoBehaviour
{
    public static Manager Instance;

    private Terrain terrain;   
    public  Player player;
    public GameObject objective; 
    public GameObject pickup;
    public TextMeshProUGUI engineStartText;
    public TextMeshProUGUI objectiveText;
    public TextMeshProUGUI objectiveTimer;
    public float gameTime = 25f;
    private float testTimer;
    private float endDistance = 10f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        terrain = FindAnyObjectByType<Terrain>();
        player = FindAnyObjectByType<Player>();

        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        HandleGameWin(objective.transform.position, player.transform.position);
        HandleGameLoss();
        HandleGameTimer();
        HandleGameStart();
        HandleObjective();
    }

    void SpawnPickup(float length_max, float width_max, float length_min, float width_min)
    {
        float randomX = Random.Range(width_max, width_min);
        float randomZ = Random.Range(length_max, length_min);

        Vector3 spawnPosition = new Vector3(randomX, 0, randomZ);

        Instantiate(pickup, spawnPosition, Quaternion.identity);
    }

    void HandleGameWin(Vector3 objective_position, Vector3 player_position)
    {
        float distanceToObjective = Vector3.Distance(objective_position, player_position);

        if (distanceToObjective < endDistance)
        {
            gameTime = 25f;
            Debug.Log("WINNER");
        }
    }

    void HandleGameLoss()
    {
        if (gameTime < 0)
        {
            gameTime = 25f;
            Debug.Log("LOSER");
        }
    }

    void HandleGameTimer()
    {
        gameTime -= Time.deltaTime;
        DisplayText(ref objectiveTimer, $"Time left: {gameTime}", -49f, 479f, player.isRiding);
    }

    void HandleGameStart()
    {
        DisplayText(ref engineStartText, "Press [E] to start the engine", 366f, -428f, player.canStartEngine);
    }

    void HandleObjective()
    {
        DisplayText(ref objectiveText, "Reach the bunker before you run out of time", 515f, -425f, player.isRiding);

    }

    void DisplayText(ref TextMeshProUGUI tmp, String text, float x_pos, float y_pos, bool conditionMet)
    {
        if (conditionMet)
        {
            tmp.text = text;
            tmp.rectTransform.anchoredPosition = new Vector2(x_pos, y_pos);
            tmp.enabled = true;
        }
        else
        {
            tmp.enabled = false;
        }
    }

    void DisplayText(ref TextMeshProUGUI tmp, String text, float x_pos, float y_pos)
    {
        tmp.text = text;
        tmp.rectTransform.anchoredPosition = new Vector2(x_pos, y_pos);
    }
}
