// GameManager.cs (+ ayni dosyada GameEvents sinifi)
// Nereye atanir: Hiyerarside bosa duran "GameManager" GameObject'i. Tek ornek.
// 5 sayfa toplaninca cikis kapisini acar; oyuncu kapiya ulasinca kazanir.
// Canavar yakalarsa (ya da sure dolarsa) oyuncu kaybeder. Sure sayaci tutar.

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Tum scriptler arasi haberlesme. Inspector baglantisi gerekmez:
// PagePickup / MonsterAI "Raise..." cagirir, GameManager dinler.
public static class GameEvents
{
    public static event Action PageCollected;
    public static event Action MonsterCaught;
    public static event Action DoorOpened;
    public static event Action GameWon;
    public static event Action GameLost;

    // Sahne yeniden yuklenince eski abonelikler temzilenir
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetEvents()
    {
        PageCollected = null;
        MonsterCaught = null;
        DoorOpened = null;
        GameWon = null;
        GameLost = null;
    }

    public static void RaisePageCollected() { if (PageCollected != null) PageCollected(); }
    public static void RaiseMonsterCaught() { if (MonsterCaught != null) MonsterCaught(); }
    public static void RaiseDoorOpened() { if (DoorOpened != null) DoorOpened(); }
    public static void RaiseGameWon() { if (GameWon != null) GameWon(); }
    public static void RaiseGameLost() { if (GameLost != null) GameLost(); }
}

public class GameManager : MonoBehaviour
{
    public enum GameState { NotStarted, Playing, Won, Lost }

    [Header("Sayfalar")]
    public int totalPages = 5;

    [Header("Sure")]
    public bool autoStart = true;
    public float timeLimit = 0f; // 0 = sinirsiz. Verilirse sure dolunca kaybedilir

    [Header("Cikis Kapisi")]
    public Transform doorPivot;       // Kapinin donus noktasi (menteşe kenarinda bos obje)
    public float doorOpenAngle = 100f;
    public float doorOpenDuration = 1.5f;
    public Collider doorCollider;     // Kapi acilinca devre disi kalir
    public Transform exitPoint;       // Kapinin otesindeki bos obje; oyuncu buraya gelince kazanir
    public float exitTriggerDistance = 2f;

    [Header("Referanslar (opsiyonel)")]
    public PlayerController player;
    public MonsterAI monster;
    public Text collectedText;        // "Sayfalar: 0 / 5"
    public Text timerText;            // "00:00"
    public Text messageText;          // "Kapi acildi!" gibi sonuclar
    public GameObject endPanel;       // Oyun bitince gosterilecek panel

    [Header("Olaylar")]
    public UnityEvent OnDoorOpened;
    public UnityEvent OnGameWon;
    public UnityEvent OnGameLost;

    public static GameManager Instance { get; private set; }

    private GameState state;
    private int collectedPages;
    private float elapsedTime;
    private bool doorOpened;

    public GameState State { get { return state; } }
    public int CollectedPages { get { return collectedPages; } }
    public float ElapsedTime { get { return elapsedTime; } }
    public bool DoorOpened { get { return doorOpened; } }
    public bool IsGameOver { get { return state == GameState.Won || state == GameState.Lost; } }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void OnEnable()
    {
        GameEvents.PageCollected += HandlePageCollected;
        GameEvents.MonsterCaught += HandleMonsterCaught;
    }

    void OnDisable()
    {
        GameEvents.PageCollected -= HandlePageCollected;
        GameEvents.MonsterCaught -= HandleMonsterCaught;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    void Start()
    {
        if (player == null)
            player = FindObjectOfType<PlayerController>();
        if (monster == null)
            monster = FindObjectOfType<MonsterAI>();

        state = GameState.NotStarted;
        UpdateHud();

        if (autoStart)
            StartGame();
    }

    void Update()
    {
        if (state != GameState.Playing)
            return;

        elapsedTime += Time.deltaTime;

        if (timeLimit > 0f && elapsedTime >= timeLimit)
            LoseGame("Sure doldu!");

        UpdateHud();
        CheckExit();
    }

    public void StartGame()
    {
        if (state == GameState.Playing)
            return;

        state = GameState.Playing;
        elapsedTime = 0f;

        if (endPanel != null)
            endPanel.SetActive(false);
        if (player != null)
            player.SetControlsEnabled(true);

        UpdateHud();
    }

    // Sahneyi bastan yukler (sayfalar ve sure sifirlanir)
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void HandlePageCollected()
    {
        if (IsGameOver)
            return; // Oyun bittikten sonra sayac degismez

        collectedPages = Mathf.Min(collectedPages + 1, totalPages);
        UpdateHud();

        if (collectedPages >= totalPages)
            OpenDoor();
    }

    void HandleMonsterCaught()
    {
        if (IsGameOver)
            return;

        LoseGame("Canavar seni yakaladi!");
    }

    public void OpenDoor()
    {
        if (doorOpened)
            return;

        doorOpened = true;

        if (doorCollider != null)
            doorCollider.enabled = false;

        if (doorPivot != null)
            StartCoroutine(OpenDoorRoutine());

        if (OnDoorOpened != null) OnDoorOpened.Invoke();
        GameEvents.RaiseDoorOpened();

        SetMessage("Kapi acildi! Cikisa kos!");
    }

    IEnumerator OpenDoorRoutine()
    {
        Quaternion startRotation = doorPivot.rotation;
        Quaternion endRotation = startRotation * Quaternion.Euler(0f, doorOpenAngle, 0f);
        float timer = 0f;

        while (timer < doorOpenDuration)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / doorOpenDuration);
            t = t * t * (3f - 2f * t); // yumusak basla/bitir
            doorPivot.rotation = Quaternion.Slerp(startRotation, endRotation, t);
            yield return null;
        }
        doorPivot.rotation = endRotation;
    }

    void CheckExit()
    {
        if (!doorOpened || exitPoint == null || player == null)
            return;

        if (Vector3.Distance(player.transform.position, exitPoint.position) <= exitTriggerDistance)
            WinGame();
    }

    // Mesafe yerine tetikleyici bolge kullanmak istersen bir UnityEvent'ten bunu cagir
    public void WinGame()
    {
        if (state != GameState.Playing)
            return;

        state = GameState.Won;
        EndGameCommon("Kazandin! Suren: " + FormatTime(elapsedTime));

        if (OnGameWon != null) OnGameWon.Invoke();
        GameEvents.RaiseGameWon();
    }

    public void LoseGame(string reason)
    {
        if (state != GameState.Playing)
            return;

        state = GameState.Lost;
        EndGameCommon(reason);

        if (OnGameLost != null) OnGameLost.Invoke();
        GameEvents.RaiseGameLost();
    }

    void EndGameCommon(string message)
    {
        if (player != null)
            player.SetControlsEnabled(false); // Fareyi acar, kontroller durur

        if (monster != null)
            monster.StopMonster();

        if (endPanel != null)
            endPanel.SetActive(true);

        SetMessage(message);
        UpdateHud();
    }

    void UpdateHud()
    {
        if (collectedText != null)
            collectedText.text = "Sayfalar: " + collectedPages + " / " + totalPages;
        if (timerText != null)
            timerText.text = FormatTime(elapsedTime);
    }

    void SetMessage(string message)
    {
        if (messageText != null)
            messageText.text = message;
    }

    public static string FormatTime(float seconds)
    {
        int minutes = Mathf.FloorToInt(seconds / 60f);
        int secs = Mathf.FloorToInt(seconds % 60f);
        return string.Format("{0:00}:{1:00}", minutes, secs);
    }
}
