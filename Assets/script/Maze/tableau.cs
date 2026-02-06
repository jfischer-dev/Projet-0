using UnityEngine;

public class tableau : MonoBehaviour
{
    [SerializeField]
    GameObject[] points;

    GameObject destination;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //points = new GameObject[3];
        int aleatoire = Random.Range(0, points.Length);
        destination = points[aleatoire];
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
