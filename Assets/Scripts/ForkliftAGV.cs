 /* Author: Chong Yu Xiang  
 * Filename: ForkliftAGV
 * Descriptions: Movement and animation for forklift
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ForkliftAGV : MonoBehaviour
{

    public List<Transform> AGV_Waypoints;

    private NavMeshAgent agent;

    public float turnDist;
    public float detectDist;
    public float leaveDist;

    public int currentWPIndex;

    public Animator turnL;
    public Animator turnR;
    public Animator frontWheels;
    public Animator backWheelL;
    public Animator backWheelR;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        Drive();
    }

    private void Drive()
    {
        if (AGV_Waypoints.Count == 0)
            return;

        float distanceToWP = Vector3.Distance(AGV_Waypoints[currentWPIndex].position, transform.position);

        if (distanceToWP <= turnDist)
        {
            currentWPIndex = (currentWPIndex + 1) % AGV_Waypoints.Count;
            backWheelL.SetInteger("direction", 2);
            backWheelR.SetInteger("direction", 2);
            StartCoroutine(straightenWheels());
        }

        agent.SetDestination(AGV_Waypoints[currentWPIndex].position);
    }

    private IEnumerator straightenWheels()
    {
        yield return new WaitForSeconds(0.8f);
        backWheelL.SetInteger("direction", 0);
        backWheelR.SetInteger("direction", 0);
    }
}
