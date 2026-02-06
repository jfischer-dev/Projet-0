using System.Collections.Generic;
using UnityEngine;

public class Dico : MonoBehaviour
{
    Dictionary<string, string> dico = new Dictionary<string, string>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dico.Add("sac", "gucci");
        dico.Add("chaussure", "nike tn");
        dico.Add("vetement", "lacoste");

        Debug.Log("J'ai " + dico.Count + "mots dans mon dictionnaire");
        Debug.Log("Definition de sac = " + dico["sac"]);

        foreach (string key in dico.Keys)
        {
            Debug.Log("" + key);
        }
        foreach (string valeur in dico.Values)
        {
            Debug.Log("" + valeur);
        }
        foreach (KeyValuePair<string, string> cleValeur in dico)
        {
            Debug.Log("clé=" + cleValeur.Key + "valuer=" + cleValeur.Value);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}