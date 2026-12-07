using System;
using UnityEngine;

public class SpellFunctionality : MonoBehaviour
{

    [SerializeField] private Transform rightHand;
    [SerializeField] private GameObject spellholder;
    [SerializeField] private Material bloodMaterial;
    [SerializeField, Min(0.01f)] private float scaleMultiplier = 2f;
    private GameObject heldSpell; //holds the spell that is currently in the hand
    private Quaternion handRestRotation;
    private GameObject[] spells; //Array hold all objects with Spells array
    private int selectedSpellIndex;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spells = GameObject.FindGameObjectsWithTag("Spell");
        Array.Sort(spells, (left, right) => //give some order to spells to not be random
            string.CompareOrdinal(left.name, right.name));

        if (rightHand != null) // gets the resting position of hand 
        {
            Vector3 angles = rightHand.localEulerAngles;
            handRestRotation = Quaternion.Euler(angles.x, angles.y, 0f);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            selectedSpellIndex = (selectedSpellIndex + 1) % spells.Length;
        }

        if (Input.GetMouseButtonDown(0))
        {
            CastSelectedSpell();
        }

        if (Input.GetKeyDown(KeyCode.C)) //C key to dispel the spell
        {
            DispelSpell();
        }

        if (spells == null || spells.Length == 0)
        {
            return;
}
    }

      void CastSelectedSpell()
    {
        if (heldSpell != null){ //Prevents having mutiple spells in hand
            Destroy(heldSpell);
        }

        GameObject spell = Instantiate( //makes a copy of the obj on the left on right hand
            spells[selectedSpellIndex],
            rightHand,
            false);
          
            foreach (Renderer spellRenderer in spell.GetComponentsInChildren<Renderer>())
                {
                    spellRenderer.sharedMaterial = bloodMaterial;   //give made weaposn the red shine 
                }
         //Set the heldSpell, and changes hand positon 
         heldSpell = spell;
        Vector3 angles = rightHand.localEulerAngles;
        rightHand.localRotation = Quaternion.Euler(angles.x, angles.y, 270f);
        //basicallly have th eobect be where the empty spell holder is and insherit the same postion and roation minus size
        spell.transform.localPosition = Vector3.zero;
        // spell.transform.localRotation = Quaternion.identity;
        spell.transform.localScale =
            spells[selectedSpellIndex].transform.localScale * scaleMultiplier;


    }
  
  void DispelSpell(){
    if (heldSpell == null)
    {
        return;
    }

    Destroy(heldSpell);
    heldSpell = null;

    if (rightHand != null)
    {
        rightHand.localRotation = handRestRotation;
    }
  }




}



