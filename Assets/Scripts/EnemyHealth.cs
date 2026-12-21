using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private GameObject bloodPrefab;
    private int currentHealth;

    public float HealthPercent => maxHealth > 0
        ? (float)currentHealth / maxHealth
        : 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (CompareTag("Animal"))
    {
        maxHealth = 20;
    }
        currentHealth = maxHealth;
         
    }

    // Update is called once per frame
    void Update()
    {
       
    }

 public void TakeDamage(int damage)
    {
        if (damage <= 0 || currentHealth <= 0)
        {
            return;
        }

        currentHealth = Mathf.Max(0, currentHealth - damage);
        Debug.Log($"{name} took {damage} damage. Health: {currentHealth}/{maxHealth}");

        if (currentHealth == 0)
        {
            GameObject door = GameObject.FindWithTag("Door-1");
            if (door != null)
            {
                door.SetActive(false);
            }
            
            if(CompareTag("Animal"))
            {
             Instantiate(bloodPrefab, transform.position, Quaternion.identity);
            }
            Destroy(gameObject);
        }
    }

}
