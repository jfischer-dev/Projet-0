using UnityEngine;

public class Triangle : MonoBehaviour
{

    [SerializeField] GameObject origine;
    [SerializeField] GameObject destination;
    [SerializeField] GameObject prefab_cube;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Vector3 milieu = (origine.transform.position + destination.transform.position) / 2f;

        for (int i = 0; i < 10000; i++)
        {
           

           

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
