using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.AI;

public class PatrolNode : Node
{
    public PatrolNode(SeekerBrain brain) : base(brain) { } //Passes our brain into the parent class Node, makes it easier for each state to access our SeekerBrain script

    private Coroutine patrolCoroutine;
    private Coroutine lookCoroutine;

    public override void OnEnter()
    {
        if (brain.model.TryGetComponent<SkinnedMeshRenderer>(out SkinnedMeshRenderer renderer)) renderer.material.color = Color.hotPink;

        brain.agent.isStopped = false;
        brain.agent.speed = 3.2f;

        patrolCoroutine = brain.StartCoroutine(PatrolCoroutine());
    }
    
    public override void OnExit()
    {
        if (patrolCoroutine != null) brain.StopCoroutine(patrolCoroutine);
        if (lookCoroutine != null) brain.StopCoroutine(lookCoroutine);
        LeanTween.cancel(brain.gameObject);
    }

    private IEnumerator PatrolCoroutine()
    {
        while (true) //We will loop this forever until a state transition breaks us out of it
        {
            Vector3 target = GetRandomPointOnNavMesh(brain.transform.position);

            brain.agent.isStopped = false;
            brain.agent.SetDestination(target);

            while (Vector3.Distance(brain.transform.position, target) > brain.agent.stoppingDistance) yield return null; //Wait until we arrive at our new target location

            brain.agent.isStopped = true;

            yield return new WaitForSeconds(0.4f);

            lookCoroutine = brain.StartCoroutine(LookAround()); //Start looking around
            yield return lookCoroutine;

            yield return new WaitForSeconds(0.4f);
        }
    }

    private Vector3 GetRandomPointOnNavMesh(Vector3 currentPosition)
    {
        List<Transform> patrolPoints = brain.patrolPoints;

        patrolPoints.Sort((a, b) => Vector3.Distance(a.position, currentPosition).CompareTo(Vector3.Distance(b.position, currentPosition))); //Sort all patrol points based on how close they are to us
        
        //Since patrol points is sorted, this will pick randomly between the 5 nearest points, so we don't randomly run across the entire arena. We ignore the nearest point because that will be the one we just arrived at when this starts looping
        return patrolPoints[Random.Range(1, 6)].position;
    }

    //This coroutine is using LeanTween to rotate our enemy left 45 degrees, then right, then back to the center
    private IEnumerator LookAround()
    {
        float lookAngle = 55;
        float timeToLook = 0.5f;

        Vector3 startingEulerAngles = brain.transform.eulerAngles;

        //Looks to the left
        LeanTween.rotateY(brain.gameObject, startingEulerAngles.y - lookAngle, timeToLook).setEaseInOutSine();
        yield return new WaitForSeconds(timeToLook);

        //Looks to the right
        LeanTween.rotateY(brain.gameObject, startingEulerAngles.y + lookAngle, timeToLook * 1.5f).setEaseInOutSine();
        yield return new WaitForSeconds(timeToLook * 1.5f);

        //Looks back to the starting angle
        LeanTween.rotateY(brain.gameObject, startingEulerAngles.y, timeToLook).setEaseInOutSine();
        yield return new WaitForSeconds(timeToLook);
    }

    public override void Update()
    {
        base.Update(); //Ended up not being needed due to coroutine use
    }
}
