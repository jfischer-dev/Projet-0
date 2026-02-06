using UnityEngine;
using UnityEngine.AI;

public class Suivi_Cible : MonoBehaviour
{
    GameObject cible;

    NavMeshAgent agent;
    NavMeshPath terrain;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        cible = GameObject.Find("Cible");

    }

    void Update()
    {
        suivre_Cible();
    }

    void suivre_Cible()
    {
        if (cible == null)
        {            
            Debug.Log("Pas de target");
            cible = GameObject.FindWithTag("Target");
            return;
        }
        else
        {
            Debug.Log("Follow target");
            agent.SetDestination(cible.transform.position);
        }
    }
}
