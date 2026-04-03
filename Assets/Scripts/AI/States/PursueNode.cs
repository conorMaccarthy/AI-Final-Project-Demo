using UnityEngine;

public class PursueNode : Node
{
    public PursueNode(SeekerBrain brain) : base(brain) { } //Passes our brain into the parent class Node, makes it easier for each state to access our SeekerBrain script

    private Transform target;
    public void SetTarget(Transform newTarget) //Called by the brain when the player enters vision
    {
        target = newTarget;
    }

    public override void OnEnter()
    {
        if (target != null)
        {
            if (brain.model.TryGetComponent<SkinnedMeshRenderer>(out SkinnedMeshRenderer renderer)) renderer.material.color = Color.orange;
            brain.agent.SetDestination(target.position);
            brain.agent.isStopped = false;
            brain.agent.speed = 4.2f;
        }
    }

    public override void OnExit()
    {
        target = null;
        brain.agent.ResetPath();
    }

    public override void Update()
    {
        if (target != null) brain.agent.SetDestination(target.position); //Constantly track player position and move towards them
    }
}
