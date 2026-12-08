using UnityEngine;

public class AxeBehavior : MonoBehaviour
{
    [SerializeField] private int damage = 20;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

     private void OnTriggerEnter(Collider other)
    {    
        //Get current enemny health 
        EnemyHealth health = other.GetComponentInParent<EnemyHealth>();

        if (health != null)
        {   
            //If the enemy has health, apply damage to it, if gets 0 then it get destroyed 
            health.TakeDamage(damage);
        }
    }
}
