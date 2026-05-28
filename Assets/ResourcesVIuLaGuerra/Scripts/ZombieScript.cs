using UnityEngine.Audio;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

public class ZombieScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Transform player;
    public float currentLife;
    public float speed;
    public float speedChasing = 1.25f;
    public float maxLife = 6;
    private bool isAttacking = false;
    private bool isDead = false;
    private bool isDying = false;
    private bool isInvincible = false;
    private int selectedMovement;
    public movementType movementTypeSelected;
    private NavMeshAgent agent;
    private Animator animator;
    private Coroutine currentMovementRoutine;
    private bool isChasing = false;
    private bool hasEnteredAttackAnim = false;
    private bool isHit = false;
    private bool hasEnteredHitAnim = false;
    private bool isPlayingChaseClip = false;
    private bool isPlayingWalkClip = false;
    public float activationRange = 15f;
    public float chaseRange = 6f;
    public ZombieScript[] grupoZombies;
    public float attackDistance = 2.5f;
    private float currentVelocity;

    [Header ("Audio")]
    private AudioSource audioSource;
    private AudioSource movementAudioSource;
    public AudioMixerGroup Pases;
    public AudioMixerGroup veusZombies;
    public AudioClip[] hitClips;
    public AudioClip attackClip;
    public AudioClip walkClip;
    public AudioClip runClip;
    public AudioClip[] chasingClips;
    public AudioClip[] walkingClips;
    public enum movementType { 
        statico, 
        randomMovement,
    }
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        currentLife = maxLife;
        selectedMovement = (int)movementTypeSelected;
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        movementAudioSource = gameObject.AddComponent<AudioSource>();
        movementAudioSource.outputAudioMixerGroup = Pases;
        movementAudioSource.loop = true;
        movementAudioSource.spatialBlend = 1f;
        agent.stoppingDistance = attackDistance;
        if (movementTypeSelected == movementType.randomMovement)
        {
            StartRandomRoutine();
        }

    }

    // Update is called once per frame
    void Update()
    {
        if (isDead) return;
        attack();
        HandleHit();
        
        currentVelocity = agent.velocity.magnitude;
        animator.SetFloat("Velocity", currentVelocity);
        if (movementTypeSelected == movementType.randomMovement && !isAttacking && !isChasing && currentMovementRoutine == null)
        {
            StartRandomRoutine();
        }
        CheckActivation();
        Chase();
        UpdateMovementAudio();
    }
    private void UpdateMovementAudio()
    {
        if (isAttacking || isHit || currentVelocity < 0.1f)
        {
            movementAudioSource.Stop();
            return;
        }

        AudioClip target = isChasing ? runClip : walkClip;
        if (target == null) return;

        if (movementAudioSource.clip != target)
        {
            movementAudioSource.clip = target;
            movementAudioSource.Play();
        }
        else if (!movementAudioSource.isPlaying)
        {
            movementAudioSource.Play();
        }

        if (isChasing && chasingClips.Length > 0 && !isPlayingChaseClip)
            StartCoroutine(PlayChaseClip());

        if (!isChasing && walkingClips.Length > 0 && !isPlayingWalkClip)
            StartCoroutine(PlayWalkClip());
    }

    private IEnumerator PlayChaseClip()
    {
        isPlayingChaseClip = true;
        AudioClip clip = chasingClips[Random.Range(0, chasingClips.Length)];
        audioSource.outputAudioMixerGroup = veusZombies;
        audioSource.pitch = Random.Range(0.9f, 1.1f);
        audioSource.PlayOneShot(clip);
        yield return new WaitForSeconds(clip.length);
        audioSource.outputAudioMixerGroup = null;
        isPlayingChaseClip = false;
    }

    private IEnumerator PlayWalkClip()
    {
        isPlayingWalkClip = true;
        AudioClip clip = walkingClips[Random.Range(0, walkingClips.Length)];
        audioSource.outputAudioMixerGroup = veusZombies;
        audioSource.pitch = Random.Range(0.9f, 1.1f);
        audioSource.PlayOneShot(clip);
        yield return new WaitForSeconds(clip.length);
        audioSource.outputAudioMixerGroup = null;
        isPlayingWalkClip = false;
    }
    private void HandleHit()
    {
        if (isHit)
        {
            agent.isStopped = true;

            if (animator.GetCurrentAnimatorStateInfo(0).IsName("Scene"))
                hasEnteredHitAnim = true;

            if (hasEnteredHitAnim && !animator.GetCurrentAnimatorStateInfo(0).IsName("Scene"))
            {
                isHit = false;
                hasEnteredHitAnim = false;
                animator.SetBool("isHit", false);
                if (!isAttacking)
                    agent.isStopped = false;
            }
        }
    }
    private void attack()
    {
        if (!isAttacking && isChasing && Vector3.Distance(transform.position, player.position) <= attackDistance)
        {
            isAttacking = true;
            hasEnteredAttackAnim = false;
            agent.isStopped = true;
            animator.SetBool("isAttacking", true);
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.PlayOneShot(attackClip);
        }

        if (isAttacking)
        {
            if (animator.GetCurrentAnimatorStateInfo(0).IsName("Z_Attack"))
                hasEnteredAttackAnim = true;

            if (hasEnteredAttackAnim && !animator.GetCurrentAnimatorStateInfo(0).IsName("Z_Attack"))
            {
                isAttacking = false;
                hasEnteredAttackAnim = false;
                agent.isStopped = false;
                animator.SetBool("isAttacking", false);
            }

            
        }
    }
    private void StartRandomRoutine()
    {
        StopCurrentRoutine();
        currentMovementRoutine = StartCoroutine(RandomMovement());
    }
    private void StopCurrentRoutine()
    {
        if (currentMovementRoutine != null)
        {
            StopCoroutine(currentMovementRoutine);
            currentMovementRoutine = null;
        }
    }
    private Vector3 GetRandomNavPos()
    {
        Vector3 randomDirection = Random.insideUnitSphere * Random.Range(10f, 30f); 
        randomDirection += transform.position; 
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomDirection, out hit, 10f, NavMesh.AllAreas))
        {
            return hit.position;   
        }
        return transform.position;
    }
    private IEnumerator RandomMovement()
    {
        
        while (true)
        {
            Vector3 randomPos = GetRandomNavPos();
            agent.SetDestination(randomPos);
            yield return WaitUntilDestination();
            yield return new WaitForSeconds(agent.stoppingDistance);
        }
    }
    private IEnumerator WaitUntilDestination()
    {
        while (agent.pathPending || agent.remainingDistance > 0.1f)
        {
            yield return null;
        }
        
    }
    private void CheckActivation()
    {
        if (movementTypeSelected == movementType.statico && !isDead)
        {
            float distance = Vector3.Distance(transform.position, player.position);
            if (distance <= activationRange)
            {
                activationRange = 100f;
                movementTypeSelected = movementType.randomMovement;
                StartRandomRoutine();
            }
        }
    }
    private void Chase()
    {
        if (!isDead && !isAttacking)
        {
            if (currentLife < maxLife)
            {
                chaseRange = 100f;
            }
            float distance = Vector3.Distance(transform.position, player.position);
            if (distance <= chaseRange)
            {
                chaseRange = 100f;
                agent.speed = speedChasing;
                if (!isChasing)
                {
                    isChasing = true;
                    foreach (ZombieScript z in grupoZombies)
                        if (z != null && !z.isDead) z.ForceChase();
                }
                StopCurrentRoutine();
                animator.SetBool("isChasing", isChasing);
                agent.SetDestination(player.position);
            }
            else
            {
                agent.speed = speed;
                isChasing = false;
                animator.SetBool("isChasing", isChasing);
            }
        }
    }
    public void ForceChase()
    {
        if (isDead || isChasing) return;
        isChasing = true;
        chaseRange = 100f;
        movementTypeSelected = movementType.randomMovement;
        StopCurrentRoutine();
        animator.SetBool("isChasing", isChasing);
        agent.speed = speedChasing;
        agent.SetDestination(player.position);
    }
    public void TryApplyDamageToPlayer()
    {
        if (isDead) return;
        Collider[] hits = Physics.OverlapSphere(transform.position, 2f);
        foreach (Collider hit in hits)
        {
            DamageReceiveScript dmg = hit.GetComponent<DamageReceiveScript>();
            if (dmg != null)
            {
                dmg.ReceiveDamage(25);
                break;
            }
        }
    }
   
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, chaseRange);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, activationRange);
    }
    public void TakeDamage(int damage)
    {
        if (isDead || isDying || isInvincible) return;
        playHitSound();
        currentLife -= damage;
        if (currentLife <= 0)
        {
            isDying = true;
            StartCoroutine(Die());
        }
        else
        {
            isInvincible = true;
            StartCoroutine(InvincibilityFrames());
            isHit = true;
        hasEnteredHitAnim = false;
        animator.SetBool("isHit", true);
        }
        
    }
    private IEnumerator InvincibilityFrames()
    {
        yield return new WaitForSeconds(0.45f);
        isInvincible = false;
    }
    private IEnumerator Die()
    {
        isAttacking = false;
        isChasing = false;
        isHit = false;
        isDead = true;
        StopCurrentRoutine();
        animator.SetBool("isAttacking", isAttacking);
        animator.SetBool("isChasing", isChasing);
        animator.SetBool("isDead", true);
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        GameManagerScript.instance.OnZombieDied();
        yield return new WaitForSeconds(4f);
        Destroy(gameObject);
    }
    private void playHitSound()
    {
        if (hitClips.Length == 0) return;
        AudioClip clip = hitClips[Random.Range(0, hitClips.Length)];
        audioSource.pitch = Random.Range(0.9f, 1.1f);
        audioSource.PlayOneShot(clip);
    }
}


