using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LoreGiver : MonoBehaviour
{ 
    public TextMeshProUGUI PlayerSpeech;
    public TextMeshProUGUI NPCSpeech; // Reference to the TextMeshPro object
    private int currentLineIndex = 0; // Index to keep track of the current line of dialogue
    private string[] ActiveLine; 
    private string[] FarmerLine =
    {
        "The kingdom is going bonkers, not to mention",
        "The king turing tryanical and losing it! Gotta get out of here",
        "Even this bridge is broken to prevent people from leaving or entering",
        "I barely managed to escape in time",
        "If you know what good for you, run far away from here!"
    };
    private string[] ScribeYap =
    {
        "Oh child I haven't seen you in years",
        "Things have gone astray since you left, Your father has spiraled to madness",
        "Once the kingdom went into isolation, there was no one to opppose based on his sheer power",
        "As hier to the throne, you are the only one that could defeat him",
        "How it pains me tell you such things, but your strenght as a child of Blood and Iron will prevail",
        "His majesty has been in his hidden chamber for months, I'll open it for you",
        "May we meet again, in more favorable times, may you be victorois for all our fates"
    };
    // Start is called once before the first there of Update after the MonoBehaviour is created
    void Start()
    {
        if (NPCSpeech != null)
        {
            NPCSpeech.gameObject.SetActive(false);
        }
        else
        {
            Debug.LogError("Assign NPCSpeech in the Inspector.", this);
        }

        if (SceneManager.GetActiveScene().name == "Castle")
        {
            if (PlayerSpeech != null)
            {
                PlayerSpeech.gameObject.SetActive(false);
            }

            return;
        }

        if (PlayerSpeech == null)
        {
            Debug.LogError("Assign PlayerSpeech in the Inspector.", this);
            return;
        }

        PlayerSpeech.gameObject.SetActive(true);
        PlayerSpeech.text = "It's finally time to come here, better find the bridge to get into the kingdom \n Press 'e' to continue";
    }

    // Update is called once per frame
    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.E))
        {
            return;
        }

        if (PlayerSpeech != null && PlayerSpeech.gameObject.activeSelf)
        {
            PlayerSpeech.gameObject.SetActive(false);
        }
        else if (NPCSpeech != null && NPCSpeech.gameObject.activeSelf)
        {
            StartDialogue(currentLineIndex);
            currentLineIndex++;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Lore-Dump"))
        {
            ActiveLine = FarmerLine;
        }
        else if (other.CompareTag("BossKey"))
        {
            ActiveLine = ScribeYap;
        }
        else
        {
            return;
        }

        currentLineIndex = 0;

        if (NPCSpeech == null)
        {
            Debug.LogError("Assign NPCSpeech in the Inspector to show dialogue.", this);
            return;
        }

        NPCSpeech.gameObject.SetActive(true);
    }

    void StartDialogue(int lineIndex)
    {
        if (NPCSpeech == null)
        {
            Debug.LogError("Assign NPCSpeech in the Inspector to show dialogue.", this);
            return;
        }

        if (ActiveLine == null)
        {
            Debug.LogWarning("No dialogue is selected.", this);
            NPCSpeech.gameObject.SetActive(false);
            return;
        }

        if (lineIndex < ActiveLine.Length)
        {
            NPCSpeech.text = ActiveLine[lineIndex];
        }
        else
        {
            NPCSpeech.gameObject.SetActive(false);

            if (ActiveLine == ScribeYap && SceneManager.GetActiveScene().name == "Castle")
            {
                
                GameObject[] crates = GameObject.FindGameObjectsWithTag("Crate");

                if (crates.Length == 0)
                {
                    Debug.LogWarning("No active objects tagged Crate were found.", this);
                }
                else
                {
                    foreach (GameObject crate in crates)
                    {
                        crate.SetActive(false);
                    }
}
            }

            ActiveLine = null;
            currentLineIndex = 0;
        }
    }
}
