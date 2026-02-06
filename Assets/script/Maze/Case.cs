using UnityEngine;

public class Case : MonoBehaviour
{
    [SerializeField]
    GameObject[] murs;

    void Start()
    {
        
    }

    void Update()
    {
        
    }
    public void OuvrirTousLesMurs()
    {
        for (int i = 0; i < murs.Length; i++)
        {
            murs[i].GetComponent<Mur>().ouvrir();
        }
    }
    public void OuvrirMursEst()
    {
       
    }

    public void OuvrirMurstOuest()
    {

    }

}
