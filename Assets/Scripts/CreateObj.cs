using UnityEngine;

public class CreateObj : MonoBehaviour
{



    public float distance = 10f;
    public float distanceChange = 1f;
    public float rotationAmount = 0f;
    public float rotationdelta = 0.0f;
    float posX = -1f;
    float posY = -1f;
    float posZ = -1f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // if (Input.GetMouseButtonDown(0))
        // {
        //     distance += distanceChange;
        //     posX = -1f;
        //     posY = -1f;
        //     posZ = -1f;
        //     Vector3 clickPosition = new Vector3(posX, posY, posZ);
        //     clickPosition = Camera.main.ScreenToWorldPoint((Input.mousePosition + new Vector3(0f, 0f, distance)));

        //     GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        //     cube.transform.position = clickPosition;
        //     rotationAmount += rotationdelta;
        //     cube.transform.Rotate(new Vector3(0f, 0f, rotationAmount));
        // }
        // if (Input.GetMouseButtonDown(1)){
        //     Vector3 clickPosition = -Vector3.one;
        //     Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        //     RaycastHit hit;
            
        //     if (Physics.Raycast(ray, out hit))
        //     {
               
        //         clickPosition = hit.point;
        //         GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        //         sphere.transform.position = clickPosition;
        //     }
        // }
    }
}
