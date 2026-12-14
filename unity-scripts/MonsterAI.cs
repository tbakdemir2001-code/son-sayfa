// MonsterAI.cs
// Nereye atanir: Monster GameObject'i (NavMeshAgent + Collider).
// Oyuncuyu gorme/duyma mesafesinden yakalarsa jumpscare olayini atar (GameEvents).
// NavMesh yoksa useSimpleMovement acilir, dogrudan oyuncuya yurur (duvarlardan gecer).

using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Collider))]
public class MonsterAI : MonoBehaviour
{
    public enum State { Patrol, Chase }

    [Header("Hedef")]
    public Transform player;                    // Bos ise "Player" etiketli obje bulunur
    public PlayerController playerController;   // Bos ise oyuncudan alinir

    [Header("Hareket")]
    public NavMeshAgent agent;
    public bool useSimpleMovement = false;

    [Header("Devriye")]
    public Transform[] waypoints;
    public float patrolSpeed = 1.8f;
    public float arriveDistance = 1.2f;

    [Header("Kovalamaca")]
    public float chaseSpeed = 4.3f; // Kosan oyuncudan (6) biraz yavas, yuruyenden (3.5) hizli
    public float catchDistance = 1.4f;
    public float memoryDuration = 4f; // Oyuncu kaybolursa bu kadar suru son bilinen noktaya gider

    [Header("Gorme")]
    public float sightDistance = 15f;
    public float sightAngle = 100f; // Toplam gorus acisi (derece)
    public bool requireLineOfSight = true;
    public LayerMask obstacleMask = ~0; // Sadece duvar katmani secilirse daha saglikli olur

    [Header("Duyma")]
    public float hearWalkDistance = 6f;
    public float hearRunDistance = 12f;

    [Header("Olaylar")]
    public UnityEvent OnCaught;       // Jumpscare: GameManager bunu dinleyip kaybetmeyi aciklar
    public UnityEvent OnStartedChase;
    public UnityEvent OnLostPlayer;

    private State currentState;
    private int waypointIndex;
    private Vector3 lastKnownPosition;
    private float timeSinceSeen;
    private float currentSpeed;
    private bool hasCaught;
    private bool isStopped;

    public State CurrentState { get { return currentState; } }
    public bool HasCaught { get { return hasCaught; } }

    void Awake()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();
        if (agent != null)
            agent.updateRotation = false; // Donusu biz yonetecegiz (FaceTowards)
        currentSpeed = patrolSpeed;
    }

    void Start()
    {
        if (player == null)
        {
            GameObject found = GameObject.FindWithTag("Player");
            if (found != null)
                player = found.transform;
        }

        if (playerController == null && player != null)
            playerController = player.GetComponent<PlayerController>();

        SetSpeed(patrolSpeed);
        currentState = State.Patrol;
        lastKnownPosition = transform.position;
    }

    void Update()
    {
        if (isStopped || hasCaught || player == null)
            return;

        bool canSee = CanSeePlayer();
        bool canHear = CanHearPlayer();

        if (canSee || canHear)
        {
            if (currentState != State.Chase)
            {
                currentState = State.Chase;
                SetSpeed(chaseSpeed);
                if (OnStartedChase != null) OnStartedChase.Invoke();
            }
            lastKnownPosition = player.position;
            timeSinceSeen = 0f;
        }
        else if (currentState == State.Chase)
        {
            timeSinceSeen += Time.deltaTime;
            if (timeSinceSeen > memoryDuration)
            {
                currentState = State.Patrol;
                SetSpeed(patrolSpeed);
                if (OnLostPlayer != null) OnLostPlayer.Invoke();
            }
        }

        if (currentState == State.Chase)
            Chase();
        else
            Patrol();

        CheckCatch();
    }

    void Patrol()
    {
        if (waypoints == null || waypoints.Length == 0)
        {
            // Nokta yoksa oldugu yerde yavasca etrafina bakar
            transform.Rotate(Vector3.up * 20f * Time.deltaTime, Space.World);
            return;
        }

        Transform target = waypoints[waypointIndex];
        if (Vector3.Distance(transform.position, target.position) <= arriveDistance)
            waypointIndex = (waypointIndex + 1) % waypoints.Length;

        MoveTowards(target.position);
    }

    void Chase()
    {
        // Goruyorsa/duyuyorsa lastKnownPosition her kare guncellenir
        MoveTowards(lastKnownPosition);
    }

    void MoveTowards(Vector3 target)
    {
        FaceTowards(target);

        if (useSimpleMovement || agent == null || !agent.isOnNavMesh)
        {
            Vector3 toTarget = target - transform.position;
            toTarget.y = 0f;
            float distance = toTarget.magnitude;
            if (distance > 0.01f)
                transform.position += toTarget.normalized * currentSpeed * Time.deltaTime;
        }
        else if (!agent.isStopped)
        {
            agent.SetDestination(target);
        }
    }

    void FaceTowards(Vector3 target)
    {
        Vector3 toTarget = target - transform.position;
        toTarget.y = 0f;
        if (toTarget.sqrMagnitude < 0.01f)
            return;

        Quaternion look = Quaternion.LookRotation(toTarget.normalized);
        transform.rotation = Quaternion.Slerp(transform.rotation, look, Time.deltaTime * 6f);
    }

    bool CanSeePlayer()
    {
        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        float distance = toPlayer.magnitude;

        if (distance > sightDistance)
            return false;

        // Cok yakin degilse gorus acisinin icinde olmali
        if (distance > 2f && distance > 0.01f)
        {
            float angle = Vector3.Angle(transform.forward, toPlayer.normalized);
            if (angle > sightAngle * 0.5f)
                return false;
        }

        if (!requireLineOfSight)
            return true;

        // Arada duvar var mi? (Kendi ve oyuncunun collider'i haric ilk carpan engeldir)
        Vector3 eye = transform.position + Vector3.up * 1.4f;
        Vector3 targetPoint = player.position + Vector3.up * 1.2f;
        Vector3 direction = targetPoint - eye;
        float rayDistance = direction.magnitude;
        if (rayDistance < 0.01f)
            return true;

        RaycastHit[] hits = Physics.RaycastAll(eye, direction.normalized, rayDistance,
            obstacleMask, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < hits.Length; i++)
        {
            Transform hitTransform = hits[i].transform;
            if (hitTransform == transform || hitTransform.IsChildOf(transform))
                continue;
            if (hitTransform == player || hitTransform.IsChildOf(player))
                continue;
            return false; // Once bir engel cikti: gorunmuyor
        }
        return true;
    }

    bool CanHearPlayer()
    {
        if (playerController == null || !playerController.IsMoving)
            return false;

        float distance = Vector3.Distance(transform.position, player.position);
        float hearRange = playerController.IsSprinting ? hearRunDistance : hearWalkDistance;
        return distance <= hearRange;
    }

    void CheckCatch()
    {
        if (hasCaught)
            return;

        if (currentState == State.Chase &&
            Vector3.Distance(transform.position, player.position) <= catchDistance)
        {
            CatchPlayer();
        }
    }

    public void CatchPlayer()
    {
        if (hasCaught)
            return;

        hasCaught = true;
        isStopped = true;

        if (agent != null)
            agent.isStopped = true; // NavMeshAgent.velocity salt-okunur oldugu icin durdurma yeterli

        // Jumpscare: ani donus kameraya bakar, olay GameManager'a gider
        if (player != null)
        {
            Vector3 toPlayer = player.position - transform.position;
            toPlayer.y = 0f;
            if (toPlayer.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.LookRotation(toPlayer.normalized);
        }

        if (OnCaught != null) OnCaught.Invoke();
        GameEvents.RaiseMonsterCaught();
    }

    // GameManager oyun bitince cagirir
    public void StopMonster()
    {
        isStopped = true;
        if (agent != null)
            agent.isStopped = true;
    }

    void SetSpeed(float speed)
    {
        currentSpeed = speed;
        if (agent != null)
            agent.speed = speed;
    }
}
