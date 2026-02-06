using UnityEngine;

public class Color_builder : MonoBehaviour
{
    [SerializeField]
    GameObject[] cubes;

    void Start()
    {

        Random.seed = 1;
        int rand = Random.Range(0, cubes.Length);
        GameObject cube_choisie = cubes[rand];
        Instantiate(cube_choisie, new Vector3(0, 0, 0), Quaternion.identity);

        rand = Random.Range(0, cubes.Length);
        cube_choisie = cubes[rand];
        Instantiate(cube_choisie, new Vector3(2, 0, 0), Quaternion.identity);

        rand = Random.Range(0, cubes.Length);
        cube_choisie = cubes[rand];
        Instantiate(cube_choisie, new Vector3(4, 0, 0), Quaternion.identity);

        rand = Random.Range(0, cubes.Length);
        cube_choisie = cubes[rand];
        Instantiate(cube_choisie, new Vector3(6, 0, 0), Quaternion.identity);

       

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
