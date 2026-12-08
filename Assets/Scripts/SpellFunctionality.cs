using System;
using UnityEngine;

public class SpellFunctionality : MonoBehaviour
{

    [SerializeField] private Transform rightHand;
    [SerializeField] private GameObject spellholder;
    [SerializeField] private Material bloodMaterial;
    [SerializeField] private int spellBloodCost = 10;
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

        if (spells == null || spells.Length == 0)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            selectedSpellIndex = (selectedSpellIndex + 1) % spells.Length;
        }
        
        if (Input.GetMouseButtonDown(0) && heldSpell == null)
        {
            CastSelectedSpell();
        }

        if (Input.GetMouseButtonDown(1) && heldSpell != null)
        {
            UseSpell(heldSpell);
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



