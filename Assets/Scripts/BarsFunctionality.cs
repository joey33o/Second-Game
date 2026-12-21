using UnityEngine;
using MagicPigGames;
using UnityEngine.SceneManagement;


public class BarsFunctionality : MonoBehaviour
{

public ProgressBar healthBar;
public ProgressBar bloodBar;
//to check its on the right hand to prevent spell from breaking
[SerializeField] private Transform rightHand;
[SerializeField, Min(0f)] private float conversionRate = 10f;
//So stats are carried over from scene til their death
private static float health = 100f;
private static float blood = 0f;

public bool HasBloodForDoubleJump => blood >= 25;
public bool HasShieldInRightHand => FindShieldInRightHand() != null;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateBars();
    }
    // Update is called once per frame
    void Update()
    {
        float amount = conversionRate * Time.deltaTime;

        if (Input.GetKey(KeyCode.R))
        {
            TransferHealthToBlood(amount);
        }
        else if (Input.GetKey(KeyCode.T))
        {
            TransferBloodToHealth(amount);
        }
    }

    private void TransferHealthToBlood(float requestedAmount)
    {
        float healthAvailable = Mathf.Max(0f, health - 1f);
        float amount = Mathf.Min(requestedAmount, Mathf.Min(healthAvailable, 100f - blood));

        health -= amount;
        blood += amount;
        UpdateBars();
    }

    private void TransferBloodToHealth(float requestedAmount)
    {
        float amount = Mathf.Min(requestedAmount, Mathf.Min(blood, 100f - health));

        blood -= amount;
        health += amount;
        UpdateBars();
    }

    private void UpdateBars()
    {
        healthBar.SetProgress(health / 100f);
        bloodBar.SetProgress(blood / 100f);
    }
//to use when spell is being cast 
public bool TrySpendBlood(int cost)
{
    if (blood < cost)
    {
        Debug.LogWarning("Not enough blood to cast the spell.");
        return false;
    }

    blood -= cost;
    UpdateBars();
    return true;
}
void OnTriggerEnter(Collider other){ // 
            if(other.gameObject.CompareTag("Weapon")){ //when weapon touches player lose health and update health bar
                //looks for object with the shieldbehvior compenent attacth aka shield
                ShieldBehavior shieldInHand = FindShieldInRightHand();
                if (shieldInHand != null && shieldInHand.Block())
                {
                    Debug.Log("Attack blocked by shield!");
                    return; // Attack was blocked, exit the method
                }
                health = Mathf.Max(0, health - 20); //prevent it from going negative
                UpdateBars();
                if (health==0){
                    health = 100f;
                    blood = 0f;
                    Destroy(gameObject); //destroy player when health is 0
                    SceneManager.LoadScene(SceneManager.GetActiveScene().name); //reload scene when player dies
                }
            }
            if(other.gameObject.CompareTag("Blood")){ //when in contact with blood increase blood bar
                blood = Mathf.Min(100, blood + 20);
                UpdateBars();
                Destroy(other.gameObject); //destroy blood when touched
            }


            
        }

//Checks its in the right hands, prevent spell template from breaking too
private ShieldBehavior FindShieldInRightHand()
{
    if (rightHand == null)
        return null;

    foreach (ShieldBehavior candidate in GetComponentsInChildren<ShieldBehavior>())
    {
        if (candidate.transform == rightHand ||
            candidate.transform.IsChildOf(rightHand))
        {
            return candidate;
        }
    }

    return null;
}
}
