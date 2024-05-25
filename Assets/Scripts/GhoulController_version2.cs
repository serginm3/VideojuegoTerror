using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.HID;

public class GhoulController_version2 : MonoBehaviour
{

    public Transform target;
    private NavMeshAgent agent;
    public string state = "patrol";
    private Animator anim;

    public float radius;
    [Range(0, 360)]
    public float angle;

    public GameObject player;

    public string targetLayerName;
    public LayerMask obstructionMask;

    public bool couldSeePlayer = false;
    public bool canSeePlayer = false;

    public Collider[] objectives;

    private int targetLayer;
    bool isDead = false;
    public AudioSource GhoulBreath;

    public void MakeSound()
    {
       //if (!isDead) //!isDead && GhoulBreath != null
        //{
            GhoulBreath.Play();
            Debug.Log("Breath in");

        //} 
       
       
    }

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        targetLayer = LayerMask.NameToLayer(targetLayerName);
        Debug.Log("check antes");
        StartCoroutine(FOVRoutine());
        Debug.Log("check despues");
        anim.SetBool("isWalking",true);
        MakeSound();
    }

    private IEnumerator FOVRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(0.2f);

        while (true)
        {
            yield return wait;
            FieldOfViewCheck();
        }
    }

    private void FieldOfViewCheck()
    {
        objectives = Physics.OverlapSphere(transform.position, radius, 1 << targetLayer);
        //Debug.Log(targetLayer);

        if (objectives.Length == 0)
        {
            canSeePlayer = false;
            return;
        }

        Transform target = objectives[0].transform;
        Vector3 directionToTarget = (target.position - transform.position - new Vector3(0.0f,3.0f,0.0f) + transform.forward*1f).normalized;

        Debug.DrawRay(transform.position + new Vector3(0.0f, 3.0f, 0.0f) - transform.forward * 1f, directionToTarget * 20, Color.yellow, 0.1f);

        if (Vector3.Angle(transform.forward, directionToTarget) >= angle / 2)
        {
            canSeePlayer = false;
            return;

        }
                
        float distanceToTarget = Vector3.Distance(transform.position, target.position);

        RaycastHit hit;
        if (!Physics.Raycast(transform.position + new Vector3(0.0f, 3.0f, 0.0f) - transform.forward * 1f, directionToTarget, out hit, radius))
        {
            
            canSeePlayer = false;
            return;
        }

        canSeePlayer = hit.transform.gameObject.layer == targetLayer;
        if (canSeePlayer)
        {
            //.Log("te veo");
        }

        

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
    void Update()
    {

        if (!isDead)
        {

            

            if (!canSeePlayer)
            {
                couldSeePlayer = false;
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
            else
            {
                /*if (!couldSeePlayer)
                {
                    if (!audio.isPlaying())
                    {
                        this.MakeSound();
                    }
                }
                couldSeePlayer = true;*/

                if (state != "stunned")
                {
                    
                    state = "Chasing";
                    FollowPlayer();
                }
            }
        }
        

        //Color color = new Color(0.0f, 0.0f, 1.0f);
        //Debug.DrawLine(transform.position + new Vector3(0.0f, 3.0f, 0.0f), target.position, color);

    }

    public IEnumerator StunnedTime()
    {
        yield return new WaitForSeconds(10.0f);
        state = "patrol";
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
    public void Dead()
    {
        isDead = true;
        GhoulBreath.Stop();
        this.GetComponentInChildren<SphereCollider>().enabled = false;
    }
}

