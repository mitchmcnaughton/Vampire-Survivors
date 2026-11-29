using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class MeleeSlash : MonoBehaviour
{
    // Complete each section marked TODO.

    [Header("Attack Settings")]
    public float speed = 0f;
    public float lifetime = 0.25f;
    public int damage = 5;
    public bool destroyOnHit = false;

    [Header("Debug")]
    public bool showDebugLogs = true;

    [Header("Ultimate Settings")]
    public bool isUltimate = false;
    public int ultimateDamageMultiplier = 3;

    private void Awake()
    {
        // TODO: Get the Collider2D component from this GameObject.
        Collider2D col = GetComponent<Collider2D>();

        // TODO: Check that col is not null.
        // If it exists, set it to be a trigger.

        if (col != null)
        {
            col.isTrigger = true;
        }


    }

    private void Start()
    {
        // Remove the slash after its lifetime has passed.
        Destroy(gameObject, lifetime);
    }

    public void Initialize(int damageAmount)
    {
        // TODO: Set damage to the damageAmount passed into this function.
        //check if the slash is ultimateSlash
        damage = damageAmount;

        if (isUltimate)
        {
            damage *= ultimateDamageMultiplier;
            
        }

       
    }

    private void Update()
    {
        if (speed >0f)
        {
            transform.Translate(Vector2.right * speed * Time.deltaTime, Space.Self);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // TODO: Try to get the EnemyHealth component from the object that entered the trigger.
        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();

        // TODO: Check that enemy is not null.
        if (enemy != null)
        {
            // TODO: Call the enemy's TakeDamage function and give it this slash's damage amount.
            enemy.TakeDamage(damage);

            // TODO: If debug logs are enabled, print the enemy hit and damage dealt.

            if (showDebugLogs)
            {
                Debug.Log("Melee Slash hit " + other.name + "for" + damage);

            }

            if(destroyOnHit)
            {
                Destroy(gameObject);
            }

        }
    }
}