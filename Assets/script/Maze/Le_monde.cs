using UnityEngine;

public class Le_monde : MonoBehaviour
{   /*
    GameObject[0,0] cases;
    float scale = 3.5f;
    [SerializeField] GameObject case_prefab;

    
    void Start()
    {
        cases = new GameObject[100,100];

        for (int i = 0; i < 1000; i++)
        {
            for (int j = 0; j < 1000; i++)
            {
                cases[i] = Instantiate(case_prefab, new Vector3(i * scale, 0, 0), Quaternion.identity);
                cases[i].transform.localScale = new Vector3(scale, scale, scale);
            }
        }
    }
    int index_de_la_case_courante = 0;*/

    /*
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.E))
        {
            for (int i = 0; i < 1000; i++)
            {
                cases[i].GetComponent<Case>().OuvrirTousLesMurs();
            }
        cases[index_de_la_case_courante,0].GetComponent<Case>().OuvrirMursEst();
        cases[index_de_la_case_courante+1].GetComponent<Case>().OuvrirMurstOuest();
        index_de_la_case_courante++;
    }*/
}
