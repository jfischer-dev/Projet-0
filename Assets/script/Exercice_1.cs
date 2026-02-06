using UnityEngine;

public class Exercice_1 : MonoBehaviour
{
    //Je vais créer 3 variables : nom joueur type string, vie du joueur de type entier.
    //Et position du joueur de type Vector3

    //1) Declarer mes variables
    //La déclaration prend la forme Type nom_variabale;
    [SerializeField]
    string nom_joueur;
    int vie_joueur = 0;
    Vector3 position_joueur;
    //Initialisez nom_joueur et vie_joueur, et assignez a la position Joueur a la valeur
    //Vector3.zero en Update

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Ca commence");

        //Vérifier la vie du joueur, elle doit etre posistive.
        //1) La variable vie du joueur
        //2) Si cette variable est superieur à 0 tout va bien
        //3) Sinon meurt

        if (vie_joueur > 0)
        {
            //La condition est vrai
            Debug.Log("la vie est belle");

        }
        else
        {
            //La condition est fausse
            Debug.Log("la vie est moche");
        }
    }

    void Update()
    {
        Debug.Log("Position du joueur");
        position_joueur = Vector3.one;

        
    }
}
