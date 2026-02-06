using UnityEngine;

public class Cusor_Cible : MonoBehaviour
{
    [SerializeField]
    GameObject prefab;

    void Update()
    {
        spwan_Target();
    }

    public void spwan_Target()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray rayon = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(rayon, out hit))
            {
                Debug.Log("La target a spawn");

                GameObject cible_instance = Instantiate(prefab, hit.point, Quaternion.identity);
                Destroy(cible_instance, 5f);
            }
        }
    }
}
