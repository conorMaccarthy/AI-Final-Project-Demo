using UnityEngine;
using System.Collections;

public class AttackNode : Node
{
    public AttackNode(SeekerBrain brain) : base(brain) { } //Passes our brain into the parent class Node, makes it easier for each state to access our SeekerBrain script

    private Transform target;

    private float delayBeforeAttack = 0.4f;
    private float jumpSpeed = 30;
    private float jumpAcceleration = 150;

    public void SetTarget(Transform newTarget) //Called by the brain when the player enters attack range
    {
        target = newTarget;
    }

    public override void OnEnter()
    {
        if (target != null)
        {
            if (brain.model.TryGetComponent<SkinnedMeshRenderer>(out SkinnedMeshRenderer renderer)) renderer.material.color = Color.red;
            brain.agent.isStopped = true;
            brain.StartCoroutine(AttackCoroutine()); //Coroutines need to be called on MonoBehaviors, so we need to call it on the Brain
        }
    }

    public override void OnExit()
    {
        base.OnExit(); //The attack state will never be exited, if we've entered the state then we're already committed to attacking and exploding
    }

    private IEnumerator AttackCoroutine() //Using a coroutine because it makes timers/delays easier
    {
        brain.transform.LookAt(target);
        brain.agent.SetDestination(target.position);

        yield return new WaitForSeconds(delayBeforeAttack);

        brain.agent.speed = jumpSpeed;
        brain.agent.acceleration = jumpAcceleration;
        brain.agent.isStopped = false;

        while (brain.agent.remainingDistance > brain.agent.stoppingDistance) yield return null; //Wait until we reach our attack target

        brain.agent.isStopped = true;
        Explode();
    }

    private void Explode()
    {
        brain.Explode();
        Object.Destroy(brain.gameObject, 0.2f);
    }

    public override void Update()
    {
        base.Update(); //Ended up not being needed due to coroutine use
    }
}
