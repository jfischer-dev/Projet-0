using UnityEngine;

public class Ligne_cube: MonoBehaviour
{
    [SerializeField]
    GameObject ma_prefab;

    void Start()
    {
        for (int i = 0; i < 100; i++)
        {
            for(int j = 0; j <= 100; j++)
            {
                Instantiate(ma_prefab, new Vector3(i, 10, j), Quaternion.identity);
            }
        }
    }
}
