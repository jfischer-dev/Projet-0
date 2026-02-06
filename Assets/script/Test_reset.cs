using UnityEngine;

public class Test_reset : MonoBehaviour
{
    float seuilSol = 1.5f;
    Vector3 position_origin;

    void Start()
    {
        // on sauvegarde la position de départ de la bille
        position_origin = transform.position;
    }

    void Update()
    {
        Vector3 position = transform.position;
        float y = position.y;

        if (y <= seuilSol)
        {
            // remet la bille à son origine
            transform.position = position_origin;

            
        }
    }
}
