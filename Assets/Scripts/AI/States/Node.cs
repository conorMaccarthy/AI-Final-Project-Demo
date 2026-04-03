using UnityEngine;

public abstract class Node
{
    protected SeekerBrain brain;

    public Node(SeekerBrain brain)
    {
        this.brain = brain;
    }

    public virtual void OnEnter() { }
    public virtual void OnExit() { }
    public virtual void Update() { }
}
