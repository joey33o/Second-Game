using UnityEngine;
using MagicPigGames;
using UnityEngine.SceneManagement;


public class BarsFunctionality : MonoBehaviour
{

public ProgressBar healthBar;
public ProgressBar bloodBar;
int health = 100;
int blood = 0;

public bool HasBloodForDoubleJump => blood >= 25;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bloodBar.SetProgress(0f);
    }
    // Update is called once per frame
    void Update()
    {
        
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
    bloodBar.SetProgress(blood / 100f);
    return true;
}
void OnTriggerEnter(Collider other){ // 
            if(other.gameObject.CompareTag("Weapon")){ //when weapon touches player lose health and update health bar
                health = Mathf.Max(0, health - 20); //prevent it from going negative
                healthBar.SetProgress(health /100f);
                if (health==0){
                    Destroy(gameObject); //destroy player when health is 0
                    SceneManager.LoadScene(SceneManager.GetActiveScene().name); //reload scene when player dies
                }
            }
            if(other.gameObject.CompareTag("Blood")){ //when in contact with blood increase blood bar
                blood = Mathf.Min(100, blood + 20);
                bloodBar.SetProgress(blood/100f);
                Destroy(other.gameObject); //destroy blood when touched
            }


            
        }

}
