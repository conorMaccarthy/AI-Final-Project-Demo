using UnityEngine;

public class StateMachine
{
    public Node currentState;

    public void ChangeState(Node newState)
    {
        if (currentState != null) currentState.OnExit();

        currentState = newState;

        if (currentState != null) currentState.OnEnter();
    }

    public void Update()
    {
        currentState?.Update();
    }
}
