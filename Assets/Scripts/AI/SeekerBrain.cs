using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

public class SeekerBrain : MonoBehaviour
{
    public GameObject model; //Used by states to change color
    
    public NavMeshAgent agent;
    
    private StateMachine stateMachine;

    private PatrolNode patrolNode;
    private PursueNode pursueNode;
    private AttackNode attackNode;

    public List<Transform> patrolPoints;

    private void Awake()
    {
        patrolPoints = GameObject.Find("Managers").GetComponent<ArenaManager>().patrolPoints;
        
        agent = GetComponent<NavMeshAgent>();
        
        stateMachine = new StateMachine();
        patrolNode = new PatrolNode(this);
        pursueNode = new PursueNode(this);
        attackNode = new AttackNode(this);

        stateMachine.ChangeState(patrolNode);
    }

    private void Update()
    {
        stateMachine.Update();
    }

    //We have multiple children objects with colliders to represent ranges/vision. They will call this function to handle our transitions between states
    public void ColliderEntered(string collider, Transform player)
    {
        switch (collider)
        {
            case "NearVision":
            case "FarVision":
                if (stateMachine.currentState is PatrolNode) //Only pursue if we're currently patrolling
                {
                    pursueNode.SetTarget(player);
                    stateMachine.ChangeState(pursueNode);
                }
                break;
            case "AttackRange":
                if (!(stateMachine.currentState is AttackNode)) //Don't start attacking if we're already attacking
                {
                    attackNode.SetTarget(player);
                    stateMachine.ChangeState(attackNode);
                }
                break;
        }
    }

    public void ColliderExited(string collider, Transform player)
    {
        switch (collider)
        {
            case "NearVision":
            case "FarVision":
                if (stateMachine.currentState is PursueNode) //Only go back to patrol if we're currently pursuing
                {
                    stateMachine.ChangeState(patrolNode);
                }
                break;
            //Once it starts attacking, it will never stop, so we never need to transition back to pursue
        }
    }

    public GameObject explosionEffect; //Placeholder 'explosion' sphere for this project
    public void Explode()
    {
        explosionEffect.SetActive(true);
    }
}
