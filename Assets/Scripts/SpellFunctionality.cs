using System;
using UnityEngine;

public class SpellFunctionality : MonoBehaviour
{

    [SerializeField] private Transform rightHand;
    [SerializeField] private GameObject spellholder;
    [SerializeField] private Material bloodMaterial;
    [SerializeField] private int spellBloodCost = 10;
    [SerializeField] private float punchRange = 2f;
    [SerializeField] private int punchDamage = 5;
    private BarsFunctionality Bloodbar;
    [SerializeField, Min(0.01f)] private float scaleMultiplier = 2f;
    private GameObject heldSpell; //holds the spell that is currently in the hand
    private Quaternion handRestRotation;
    private GameObject[] spells; //Array hold all objects with Spells array
    private int selectedSpellIndex;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Bloodbar = FindObjectOfType<BarsFunctionality>();
        spells = GameObject.FindGameObjectsWithTag("Spell");
        Array.Sort(spells, (left, right) => //give some order to spells to not be random
            string.CompareOrdinal(left.name, right.name));
        for (int i = 0; i < spells.Length; i++)
        {
            spells[i].SetActive(false); //disable all spells at the start
        }
        spells[0].SetActive(true); //enable the first spell in the array
        if (rightHand != null)
        {
            handRestRotation = rightHand.localRotation;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C)) //C key to dispel the spell
        {
            DispelSpell();
        }

        if (Input.GetMouseButtonDown(1))
        {
            if (heldSpell != null)
            {
                UseSpell(heldSpell);
            }
            else
            {
                Punch();
            }
        }

        if (spells == null || spells.Length == 0)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            spells[selectedSpellIndex].SetActive(false); //disable the current spell
            selectedSpellIndex = (selectedSpellIndex + 1) % spells.Length;
            spells[selectedSpellIndex].SetActive(true); //enable the next spell in the array
        }
        
        if (Input.GetMouseButtonDown(0) && heldSpell == null)
        {
            CastSelectedSpell();
        }

    }

    private void Punch()
    {
        if (Camera.main == null)
        {
            Debug.LogWarning("No MainCamera found; cannot punch.");
            return;
        }

        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, punchRange))
        {
            EnemyHealth enemy = hit.collider.GetComponentInParent<EnemyHealth>();

            if (enemy != null && enemy.CompareTag("Animal"))
            {
                enemy.TakeDamage(punchDamage);
            }
        }
    }

      void CastSelectedSpell()
    {
       
          if (!Bloodbar.TrySpendBlood(spellBloodCost))
        {
            Debug.LogWarning("Not enough blood to cast the spell.");
            return;
        }   

        if (heldSpell != null){ //Prevents having mutiple spells in hand
            Destroy(heldSpell);
        }
        

        GameObject spell = Instantiate( //makes a copy of the obj on the left on right hand
            spells[selectedSpellIndex],
            rightHand,
            false);
          
            foreach (Renderer spellRenderer in spell.GetComponentsInChildren<Renderer>())
                {
                    spellRenderer.sharedMaterial = bloodMaterial;   //give made weapons the red shine 
                }
         //Set the heldSpell, and changes hand positon 
         heldSpell = spell;
        //basicallly have th eobect be where the empty spell holder is and insherit the same postion and roation minus size
        spell.transform.localPosition = Vector3.zero;
        spell.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);  // to keep the weapons striaght up
        MarkSpellBehavior markSpell = spell.GetComponent<MarkSpellBehavior>();
        spell.transform.localScale = markSpell != null
            ? Vector3.one * markSpell.HeldScale
            : spells[selectedSpellIndex].transform.localScale * scaleMultiplier;

        Vector3 handAngles = rightHand.localEulerAngles;
        handAngles.z = 270f;
        rightHand.localEulerAngles = handAngles;

    }
  
  void DispelSpell(){
    if (heldSpell == null)
    {
        return;
    }
    //Removes the spell from hand and goes back to z 0 rotation 
    Destroy(heldSpell);
    heldSpell = null;
    rightHand.localRotation = handRestRotation;
  }

  void UseSpell(GameObject spell)
  {   
    //check each spell 
    MarkSpellBehavior markSpell = spell.GetComponent<MarkSpellBehavior>();
    if (markSpell != null)
    {
        //Find the bat in the scene and launch the mark spell
        BatMovement bat = FindObjectOfType<BatMovement>();
        if (markSpell.Launch(rightHand, Camera.main, bat))
        {
            heldSpell = null;
            rightHand.localRotation = handRestRotation;
        }
        return;
    }

    PlatformBehavior platform = spell.GetComponentInChildren<PlatformBehavior>();
    if (platform != null)
    {
        platform.CreatePlatform(Camera.main);
        return;
    }

    //If the spell is the axe then it will call the swing function from the axe behavior script
    AxeBehavior axe = spell.GetComponentInChildren<AxeBehavior>();
    if (axe != null)
    {
        axe.Swing();
    }
    else
    {
        Debug.LogWarning($"No use behavior is set up for {spell.name}.", spell);
    }
  }


}



