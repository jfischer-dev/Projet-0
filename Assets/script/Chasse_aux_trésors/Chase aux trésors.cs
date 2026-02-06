using UnityEngine;

public class Chaseauxtrésors : MonoBehaviour
{
    [SerializeField] GameObject coffre_1;
    [SerializeField] GameObject coffre_2;
    [SerializeField] GameObject coffre_3;
    [SerializeField] GameObject coffre_4;

    [SerializeField] GameObject joueur;

    [SerializeField] GameObject tresorPrefab;

    GameObject tresor;

    void Start()
    {
        Debug.Log("La partie commence");

        // On choisit un nombre aléatoire entre 1 et 4 inclus
        int pos = Random.Range(1, 5);

        Transform position_choisie = null;

        if (pos == 1)
        {
            position_choisie = coffre_1.transform;
        }
        if (pos == 2)
        {
            position_choisie = coffre_2.transform;
        }
        if (pos == 3)
        {
            position_choisie = coffre_3.transform;
        }
        if (pos == 4)
        {
            position_choisie = coffre_4.transform;
        }

        // On instancie le trésor à la position choisie
        tresor = Instantiate(tresorPrefab, position_choisie.position, Quaternion.identity);
    }

    void Update()
    {
        // Exemple : on vérifie si le joueur touche le trésor
        if (tresor != null && Vector3.Distance(joueur.transform.position, tresor.transform.position) < 4.5f)
        {
            Debug.Log("Le joueur a trouvé le trésor !");
            Destroy(tresor);
        }
    }
}
