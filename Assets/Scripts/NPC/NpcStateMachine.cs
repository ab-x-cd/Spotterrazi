using System.Collections;
using FlashAndFriends.Camera;
using UnityEngine;
using UnityEngine.AI;

namespace FlashAndFriends.NPC
{
    /// <summary>
    /// Drives NPC behaviour: random wander on the NavMesh → wait → wander.
    /// Reacts to PhotoCamera.OnPhotoTaken based on the assigned NpcRoutineSO.
    /// No Points of Interest required — works standalone with a NavMeshAgent.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class NpcStateMachine : MonoBehaviour
    {
        // ── Serialised fields ────────────────────────────────────────────────

        [Header("Routine")]
        [SerializeField] private NpcRoutineSO routine;

        [Header("Wander Settings")]
        [SerializeField] private float wanderRadius = 15f;
        [SerializeField] private float minWaitTime  = 2f;
        [SerializeField] private float maxWaitTime  = 5f;

        [Header("References")]
        [SerializeField] private Transform playerTransform;

        // ── Animator parameter hashes (avoid per-frame string lookup) ────────

        private static readonly int HashSpeed     = Animator.StringToHash("Speed");
        private static readonly int HashReact     = Animator.StringToHash("React");
        private static readonly int HashIsShy     = Animator.StringToHash("IsShy");
        private static readonly int HashIsFleeing = Animator.StringToHash("IsFleeing");

        // ── State ────────────────────────────────────────────────────────────

        private enum State { Wandering, Waiting, Reacting }

        private NavMeshAgent _agent;
        private Animator     _animator;
        private State        _state;
        private Vector3      _wanderCenter;
        private Coroutine    _activeRoutine;

        // ── Lifecycle ────────────────────────────────────────────────────────

        private void Awake()
        {
            _agent    = GetComponent<NavMeshAgent>();
            _animator = GetComponent<Animator>();

            if (playerTransform == null)
            {
                GameObject player = GameObject.FindWithTag("Player");
                if (player != null) playerTransform = player.transform;
            }
        }

        private void Start()
        {
            _wanderCenter = transform.position;
            TransitionTo(State.Wandering);
        }

        private void Update()
        {
            // Drive Animator directly from agent velocity — smooth, no manual bool needed.
            if (_animator != null)
                _animator.SetFloat(HashSpeed, _agent.velocity.magnitude);
        }

        private void OnEnable()
        {
            if (Application.isPlaying)
                PhotoCamera.OnPhotoTaken += HandlePhotoTaken;
        }

        private void OnDisable()
        {
            if (Application.isPlaying)
                PhotoCamera.OnPhotoTaken -= HandlePhotoTaken;
        }

        // ── State machine ────────────────────────────────────────────────────

        private void TransitionTo(State next)
        {
            if (_activeRoutine != null) StopCoroutine(_activeRoutine);
            _state = next;
            _activeRoutine = next switch
            {
                State.Wandering => StartCoroutine(WanderCoroutine()),
                State.Waiting   => StartCoroutine(WaitCoroutine()),
                State.Reacting  => StartCoroutine(ReactCoroutine()),
                _               => null
            };
        }

        // ── Coroutines ───────────────────────────────────────────────────────

        private IEnumerator WanderCoroutine()
        {
            Vector3 destination = GetRandomNavMeshPoint();
            _agent.isStopped = false;
            _agent.SetDestination(destination);

            const float Timeout = 20f;
            float elapsed = 0f;

            while (elapsed < Timeout)
            {
                elapsed += Time.deltaTime;
                if (!_agent.pathPending && _agent.remainingDistance <= _agent.stoppingDistance)
                    break;
                yield return null;
            }

            TransitionTo(State.Waiting);
        }

        private IEnumerator WaitCoroutine()
        {
            _agent.isStopped = true;
            yield return new WaitForSeconds(Random.Range(minWaitTime, maxWaitTime));
            _agent.isStopped = false;
            TransitionTo(State.Wandering);
        }

        private IEnumerator ReactCoroutine()
        {
            _agent.isStopped = true;

            NpcReactionType reaction = routine != null ? routine.ReactionType : NpcReactionType.Pose;
            float           duration = routine != null ? routine.ReactionDuration : 3f;

            if (_animator != null)
                _animator.SetTrigger(HashReact);

            switch (reaction)
            {
                case NpcReactionType.Pose:
                    // Stay still — idle/pose animation plays via the React trigger.
                    break;

                case NpcReactionType.Shy:
                    if (_animator != null) _animator.SetBool(HashIsShy, true);
                    TurnAwayFrom(playerTransform);
                    break;

                case NpcReactionType.Flee:
                    if (_animator != null) _animator.SetBool(HashIsFleeing, true);
                    _agent.isStopped = false;
                    if (playerTransform != null)
                    {
                        Vector3 fleeDir = (transform.position - playerTransform.position).normalized;
                        _agent.SetDestination(transform.position + fleeDir * 10f);
                    }
                    break;

                case NpcReactionType.Ignore:
                    _agent.isStopped = false;
                    TransitionTo(State.Wandering);
                    yield break;
            }

            yield return new WaitForSeconds(duration);

            if (_animator != null)
            {
                _animator.SetBool(HashIsShy,     false);
                _animator.SetBool(HashIsFleeing, false);
            }

            _agent.isStopped = false;
            TransitionTo(State.Wandering);
        }

        // ── Photo event handler ──────────────────────────────────────────────

        /// <summary>Reacts when a photo is taken targeting this NPC.</summary>
        private void HandlePhotoTaken(FlashAndFriends.Photo.PhotoShotData shot)
        {
            if (shot.Target != gameObject) return;
            if (_state == State.Reacting)  return;
            TransitionTo(State.Reacting);
        }

        // ── Helpers ──────────────────────────────────────────────────────────

        private Vector3 GetRandomNavMeshPoint()
        {
            const int MaxAttempts = 10;
            for (int i = 0; i < MaxAttempts; i++)
            {
                Vector2 rand2D    = Random.insideUnitCircle * wanderRadius;
                Vector3 candidate = _wanderCenter + new Vector3(rand2D.x, 0f, rand2D.y);

                if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, wanderRadius * 0.5f, NavMesh.AllAreas))
                    return hit.position;
            }
            return _wanderCenter;
        }

        private void TurnAwayFrom(Transform target)
        {
            if (target == null) return;
            Vector3 dir = (transform.position - target.position).normalized;
            dir.y = 0f;
            if (dir != Vector3.zero)
                transform.rotation = Quaternion.LookRotation(dir);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0f, 0.8f, 1f, 0.3f);
            Vector3 center = Application.isPlaying ? _wanderCenter : transform.position;
            Gizmos.DrawWireSphere(center, wanderRadius);
        }
    }
}
