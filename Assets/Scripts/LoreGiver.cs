using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class LoreGiver : MonoBehaviour
{ 
    public TextMeshProUGUI PlayerSpeech;
    public TextMeshProUGUI NPCSpeech; // Reference to the TextMeshPro object
    private int currentLineIndex = 0; // Index to keep track of the current line of dialogue
    private string[] LoreLines =
    {
        "The kingdom is going bonkers, not to mention",
        "The king turing tryanical and losing it! Gotta get out of here",
        "Even this bridge is broken to prevent people from leaving or entering",
        "I barely managed to escape in time",
        "If you know what good for you, run far away from here!"
    };
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        NPCSpeech.gameObject.SetActive(false); // Hide the NPC speech text at the start
        PlayerSpeech.text = "It's finally time to come here, better find the bridge to get into the kingdom \n Press 'e' to continue";
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E)){
            if(PlayerSpeech.gameObject.activeSelf)
            {
                PlayerSpeech.gameObject.SetActive(false);
            }
            else if(NPCSpeech.gameObject.activeSelf)
            {
                
                StartDialogue(currentLineIndex);
                currentLineIndex++;
            }
             
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Lore-Dump"))
        {
            NPCSpeech.gameObject.SetActive(true); // Show the NPC speech text when the player enters the trigger
        }
    }

    void StartDialogue(int currentLineIndex)
    {
        // Display the first line of dialogue
        if (currentLineIndex < LoreLines.Length)
        {
            NPCSpeech.text = LoreLines[currentLineIndex];
        }
        else
        {
            // If all lines have been displayed, hide the NPC speech text
            NPCSpeech.gameObject.SetActive(false);
        }
        
    }
}
