using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class EnemySpawner : MonoBehaviour
{
    // Complete each section marked TODO.

    [Header("Spawner Settings")]
    public GameObject enemyPrefab;
    public float spawnInterval = 2f;
    public float spawnPadding = 2f;

    private Camera mainCam;

    [Header("Animation")]
    public Animator animator;
    public bool playIdleAnimationOnStart = true;
    public string idleAnimationName = "Idle";

    [Header("Spawn Feedback")]
    public GameObject spawnParticlePrefab;
    public float spawnParticleLifetime = 2f;
    public AudioClip spawnSound;
    public AudioSource audioSource;

    [Header("Game Manager")]
    public GameManager gameManager;

    [Header("Debug")]
    public bool spawningEnabled = true;
    public bool enableDebugKeys = true;
    public bool showDebugLogs = true;

    public Key toggleSpawnKey = Key.P;
    public Key spawnOnceKey = Key.O;
    public Key destroyEnemiesKey = Key.I;

    [Header("Debug View")]
    public float spawnTimer = 0f;

    [Header("References")]
    public PlayerExperience playerExperience;
    public EnemyHealth enemyHealth;
    public EnemyDamageOnTouch enemyDamage;

    // This collection stores all enemies created by this spawner.
    public List<GameObject> spawnedEnemies = new List<GameObject>();

    private void Awake()
    {
        // TODO: Check if audioSource is null.
        // If it is, get the AudioSource component from this GameObject.
        if (audioSource == null) {
            audioSource = GetComponent<AudioSource>();
        }


        // TODO: Check if animator is null.
        // If it is, get the Animator component from this GameObject.
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }


        // TODO: Check if gameManager is null.
        // If it is, find the GameManager in the scene.
        if (gameManager == null)
        {
            gameManager = GetComponent<GameManager>();
        }

        mainCam = Camera.main;
        
        if(gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();
        }

    }

    private void Start()
    {
        // TODO: Call the function that plays the idle animation.
        PlayIdleAnimation();


        // TODO: If debug logs are enabled, print that the EnemySpawner has started.
        if (showDebugLogs)
        {
            Debug.Log("EnemySpawner: EnemySpawner has started");
        }


        // TODO: Check that gameManager is not null.
        // If it exists, call AddSpawner.
        if (gameManager != null )
        {
            gameManager.AddSpawner();
        }

    }

    private void Update()
    {
        // TODO: Call the function that handles the debug input.
        HandleDebugInput();


        // TODO: Check whether spawning is disabled.
        // If it is, stop this function.
        if (!spawningEnabled) {
            return;
        }


        // TODO: Check whether enemyPrefab is null.
        // If it is:
        // - Print a warning if debug logs are enabled.
        // - Stop this function.

        if (enemyPrefab == null) {
            {
                if (showDebugLogs)
                {
                    Debug.Log("EnemySpawner: Enemy Prefab is null");
                }
                return;
            } }


        // TODO: Add Time.deltaTime to spawnTimer.
        spawnTimer += Time.deltaTime;


        // TODO: Check whether spawnTimer is greater than or equal to spawnInterval.
        // If it is:
        // - Reset spawnTimer to 0.
        // - Call SpawnEnemy.
         if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            SpawnEnemy();
        }

    }

    private void PlayIdleAnimation()
    {
        // TODO: Check whether playIdleAnimationOnStart is false.
        // If it is, stop this function.
        if (!playIdleAnimationOnStart) 
        {
            return;
        }


        // TODO: Check whether animator is null.
        // If it is:
        // - Print a warning if debug logs are enabled.
        // - Stop this function.
        if (animator == null )
        {
            if (showDebugLogs)
            {
                Debug.Log("EnemySpawner: Animator is Null");
            }
            return;
        }


        // TODO: Check whether idleAnimationName is empty.
        // Hint: Use string.IsNullOrWhiteSpace().
        // If it is:
        // - Print a warning if debug logs are enabled.
        // - Stop this function.

        if (string.IsNullOrWhiteSpace(idleAnimationName))
        {
            if (showDebugLogs)
            {
                Debug.Log("EnemySpawner: idleAnimationName is empty");
            }
        }

        // TODO: Play the animation stored in idleAnimationName.
        animator.Play("Idle");


        // TODO: If debug logs are enabled, print the animation being played.
        if (showDebugLogs)
        {
            Debug.Log("EnemySpawner: animation being played is " + idleAnimationName);
        }

    }

    private void HandleDebugInput()
    {
        // TODO: Check whether debug keys are disabled.
        // If they are, stop this function.
        if (!enableDebugKeys)
        {
            return;
        }


        // TODO: Check whether Keyboard.current is null.
        // If it is, stop this function.
        if (Keyboard.current == null)
        {
            return;
        }


        // TODO: Check whether toggleSpawnKey was pressed.
        // If it was:
        // - Toggle spawningEnabled between true and false.
        // - Print the new value if debug logs are enabled.
        if (Keyboard.current.pKey.isPressed)
        {
            if (spawningEnabled)
            {
                spawningEnabled = false;
            }
            else
            {
                spawningEnabled = true;
            }
            if (showDebugLogs)
            {
                Debug.Log("EnemySpawner: spawningEnabled is now : " + spawningEnabled);
            }
        }


        // TODO: Check whether spawnOnceKey was pressed.
        // If it was:
        // - Call SpawnEnemy.
        // - Print a debug message if debug logs are enabled.
        if (Keyboard.current.oKey.isPressed)
        {
            SpawnEnemy();

            if (showDebugLogs)
            {
                Debug.Log("EnemySpawner: SpawnEnemy was called");
            }

        }
        // TODO: Check whether destroyEnemiesKey was pressed.
        // If it was, call DestroySpawnedEnemies.
        if (Keyboard.current.iKey.isPressed)
        {
            DestroySpawnedEnemies();
        }
    }

        

    public void StopSpawning()
    {
        // TODO: Set spawningEnabled to false.
        spawningEnabled = false;


        // TODO: If debug logs are enabled, print that spawning has stopped.
        if (showDebugLogs) 
        {
            Debug.Log("EnemySpawner: spawning has stopped");
        }


    }

    public void SpawnerDestroyed()
    {
        // TODO: Check that gameManager is not null.
        // If it exists, call RemoveSpawner.
        if (gameManager != null)
        {
            gameManager.RemoveSpawner();
        }

    }

    private void SpawnEnemy()
    {
        // TODO: Check whether enemyPrefab is null.
        // If it is:
        // - Print a warning if debug logs are enabled.
        // - Stop this function.
        if (enemyPrefab == null)
        { 
            if (showDebugLogs)
            {
                Debug.LogWarning("EnemySpawner: Cannot Spawn because enemyPrefab is null");
            }
            return;
        }


        // Generate a random position inside the spawn radius.
        //Vector2 randomOffset = Random.insideUnitCircle * spawnRadius;


        // TODO: Calculate the final spawn position using
        // this GameObject's position and randomOffset.
        Vector3 spawnPosition = GetOffScreenPosition();

        


        // TODO: Instantiate enemyPrefab at spawnPosition.
        // Store the newly created GameObject in enemyObject.
        GameObject enemyObject = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
    
        EnemyHealth spawnedHealth = enemyObject.GetComponentInChildren<EnemyHealth>();

        if (spawnedHealth == null)
        {
            Debug.LogError("FAILED: Could not find EnemyHealth on " + enemyObject.name + " or its children!");
        }
        else if (playerExperience == null)
        {
            Debug.LogError("FAILED: playerExperience is not assigned in the EnemySpawner Inspector!");
        }
        else
        {
            spawnedHealth.ScaleHealth(playerExperience.level);
            Debug.Log("SUCCESS: Enemy health scaled to " + spawnedHealth.maxHP);
        }


        if (enemyDamage != null)
        {
            enemyDamage.ScaleDamage(playerExperience.level);
        }


        Debug.Log("TEST 1: enemyObject = " + enemyObject.name);
        Debug.Log("TEST 2: has EnemyHealth = " + (enemyObject.GetComponentInChildren<EnemyHealth>() != null));
        Debug.Log("TEST 3: has playerExperience = " + (playerExperience != null));
        // TODO: Add enemyObject to the spawnedEnemies collection.
        spawnedEnemies.Add(enemyObject);


        // TODO: Call PlaySpawnFeedback and give it spawnPosition.

        PlaySpawnFeedback(spawnPosition);

        // TODO: If debug logs are enabled, print where the enemy spawned.
        if (showDebugLogs)
        {
            Debug.Log("EnemySpawner: Enemy spawned at the position " + spawnPosition);
        }

    }
    // to spawn the enemy off screen instead of at the spawner,
    private Vector3 GetOffScreenPosition()
    {
        if (mainCam == null)
        {
            mainCam = Camera.main;
        }
    
    //
    int edge = Random.Range(0, 4);
    Vector2 viewportPos = Vector2.zero;
    //compact version of an if statement with all the cases dependent on what Random.Range gives.
    switch (edge)
        {
            case 0: viewportPos = new Vector2(Random.value, 1f); break; // Top
            case 1: viewportPos = new Vector2(Random.value, 0f); break; // Bottom
            case 2: viewportPos = new Vector2(0f, Random.value); break; // Left
            case 3: viewportPos = new Vector2(1f, Random.value); break; // Right
        }

        Vector3 worldPos = mainCam.ViewportToWorldPoint(new Vector3(viewportPos.x, viewportPos.y, mainCam.nearClipPlane));
        worldPos.z = 0f; //changing the z component to 0 since its 2d and not needed

        Vector2 pushDir = ((Vector2)worldPos - (Vector2)mainCam.transform.position).normalized;
        return worldPos + (Vector3)(pushDir * spawnPadding);
    }   
    public void DestroySpawnedEnemies()
    {
        // Loop through every GameObject in the spawnedEnemies collection.
        for (int i = 0; i < spawnedEnemies.Count; i++)
        {
            // TODO: Check that the enemy at position i is not null.
            if (spawnedEnemies[i] != null)
            {
                // TODO: Destroy the enemy at position i.
                Destroy(spawnedEnemies[i]);
            }


            


        }

        // TODO: Clear the spawnedEnemies collection.

        spawnedEnemies.Clear();

        // TODO: If debug logs are enabled, print that all spawned enemies were destroyed.
        if(showDebugLogs)
        {
            Debug.Log("EnemySpawner: all spawned enemies destroyed");

        }

    }

    private void PlaySpawnFeedback(Vector3 spawnPosition)
    {
        // TODO: Check that spawnParticlePrefab is not null.
        if (spawnParticlePrefab != null)
        {
            // TODO: Instantiate spawnParticlePrefab at spawnPosition.
            // Store the newly created GameObject in particleObject.
            GameObject particleObject = Instantiate(spawnParticlePrefab, spawnPosition, Quaternion.identity);



            // TODO: Destroy particleObject after spawnParticleLifetime seconds.
            Destroy(particleObject, spawnParticleLifetime);

        }

        // TODO: Check that spawnSound and audioSource are not null.
        // If they exist, play spawnSound using the AudioSource.
        if (spawnSound != null && audioSource != null) 
        {
            audioSource.PlayOneShot(spawnSound);
        }


        // TODO: If debug logs are enabled, print that the spawn feedback played.
        if (showDebugLogs) 
        {
            Debug.Log("EnemySpawner: Spawn feedback played");
        }

    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, spawnPadding);
    }
}