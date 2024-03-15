using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{

    public Transform target;
    private NavMeshAgent agent;
    public string state = "patrol";
    private Animator anim;
    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
    }
    void FollowPlayer()
    {

        agent.destination = target.position;
        

    }

    public void Stun()
    {
        agent.isStopped = true;
        state = "stunned";

        anim.SetTrigger("ouch");

        StartCoroutine(StunnedTime());
    }
    void OnTriggerEnter(Collider player)
    {
        if (state != "stunned")
        {
            if (player.tag == "Player")
            {
                state = "Chasing";

            }
        }
        
    }
    void OnTriggerStay(Collider player)
    {
        if (player.tag == "Player")
        {
            FollowPlayer();

        }
    }
    void OnTriggerExit(Collider player)
    {
        
    }
    void Update()
    {
        
        if (state != "stunned")
        {

            if (agent.remainingDistance <= agent.stoppingDistance) //done with path
            {
                Vector3 point;
                if (RandomPoint(transform.position, 10, out point)) //pass in our centre point and radius of area
                {
                    state = "patrol";
                    Debug.DrawRay(point, Vector3.up, Color.blue, 1.0f); //so you can see with gizmos
                    agent.SetDestination(point);
                }
            }
        }

    }

    public IEnumerator StunnedTime()
    {
        yield return new WaitForSeconds(2.0f);
        state = "patrol";
        agent.isStopped = false;
    }
    bool RandomPoint(Vector3 center, float range, out Vector3 result)
    {

        Vector3 randomPoint = center + Random.insideUnitSphere * range; //random point in a sphere 
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomPoint, out hit, 1.0f, NavMesh.AllAreas)) //documentation: https://docs.unity3d.com/ScriptReference/AI.NavMesh.SamplePosition.html
        {
            //the 1.0f is the max distance from the random point to a point on the navmesh, might want to increase if range is big
            //or add a for loop like in the documentation
            result = hit.position;
            return true;
        }

        result = Vector3.zero;
        return false;
    }

}

