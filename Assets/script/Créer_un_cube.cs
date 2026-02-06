using UnityEngine;

public class Créer_un_cube : MonoBehaviour
{

    GameObject mon_cube;
    [SerializeField] GameObject ma_prefab;

    Vector3 position_origine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Instantiate (ma_prefab, new Vector3(0,0,0), Quaternion.identity);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void CreerMonCube()
    {
        Vector3 ma_position = gameObject.transform.position;
        Quaternion ma_rotation = Quaternion.identity;

        Instantiate(ma_prefab, ma_position, ma_rotation);
    }
}
