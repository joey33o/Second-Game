using UnityEngine;

public class ShieldBehavior : MonoBehaviour

{    
    int shieldBlocks;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        shieldBlocks = 3;
    }

    public bool Block()
    {
        if(shieldBlocks <= 0)
        {
            return false;
        }
        shieldBlocks--;
        Debug.Log($"Shield blocked an attack. Blocks remaining: {shieldBlocks}");
        if (shieldBlocks == 0)
        {
            Debug.Log("Shield is broken!");
            Destroy(gameObject);
        }
        return true;
    }
}
