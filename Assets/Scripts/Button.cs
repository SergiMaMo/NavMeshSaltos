using System.Collections;
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

public class Button : MonoBehaviour
{
    public GameObject Puente;
    public NavMeshSurface navMesh;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.GetComponent<Jugador>() != null)
        {
            Puente.SetActive(true);
            navMesh.BuildNavMesh();
        }

    }
}
