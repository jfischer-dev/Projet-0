using UnityEngine;

public class compteur : MonoBehaviour
{
    int valeur_compteur;
   
    [SerializeField] 
    TMPro.TextMeshProUGUI compteur_txt;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        valeur_compteur = 0;
        Debug.Log("avant la boucle");
        for(int compteur = 1; compteur < 100; compteur++)
        {
            valeur_compteur++;
        }
        Debug.Log("après la boucle");
        compteur_txt.text = "" + valeur_compteur;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
