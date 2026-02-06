using UnityEngine;

public class Etat_spin: MonoBehaviour
{
    private void Awake()
    {
        Debug.Log("Je suis reveillé)");

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Je commence ma journée)");

    }

    private void OnDestroy()
    {
        Debug.Log("Je me sucuide)");

    }

    // Update is called once per frame
    void Update()
    {
        gameObject.transform.Rotate(Vector3.up);
        Debug.Log("Je tourne en boucle)");

    }
}
