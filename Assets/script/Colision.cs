using UnityEngine;

public class Colision : MonoBehaviour
{
    [SerializeField]
    GameObject maBille;   // La bille pr�sente dans la sc�ne (d�sactiv�e au d�part)

    [SerializeField]
    GameObject ma_prefab; // Le prefab pour cr�er de nouvelles billes

    float seuil_sol = 1.5f;
    Vector3 position_origine;

    void Start()
    {
        position_origine = gameObject.transform.position;

        // On cache la bille au d�part
        MeshRenderer mon_renderer = maBille.GetComponent<MeshRenderer>();
        mon_renderer.enabled = false;

        Rigidbody rb = maBille.GetComponent<Rigidbody>();
        rb.isKinematic = true;
    }

    void Update()
    {
        // Exemple : si on appuie sur la touche espace ? afficher la bille
        if (Input.GetKeyDown(KeyCode.Space))
        {
            AfficheMaBille();
        }

        // Exemple : si on appuie sur la touche C ? cr�er une nouvelle bille
        if (Input.GetKeyDown(KeyCode.C))
        {
            CreerUneBille();
        }
    }

    void testToucheSol()
    {
        Vector3 position = gameObject.transform.position;
        float y = position.y;
        // si la position en y de ma bille est inferieure ou �gale au seuil
        if (y <= seuil_sol)
        {
            transform.position = position_origine;
        }
    }

    void AfficheMaBille()
    {
        // On r�active l'affichage
        MeshRenderer mon_renderer = maBille.GetComponent<MeshRenderer>();
        mon_renderer.enabled = true;

        // On r�active la physique
        Rigidbody rb = maBille.GetComponent<Rigidbody>();
        rb.isKinematic = false;

        // On replace la bille � sa position d'origine
        maBille.transform.position = position_origine;
        rb.linearVelocity = Vector3.zero;
    }

    void CreerUneBille()
    {
        Vector3 ma_position = gameObject.transform.position;
        Quaternion ma_rotation = Quaternion.identity;

        Instantiate(ma_prefab, ma_position, ma_rotation);
    }
}
