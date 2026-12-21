using UnityEngine;
using UnityEngine.SceneManagement;

public class Scene_CheckPointSystem : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Teleport"))
        {
            SceneManager.LoadScene("Castle");
        }
    }
}
