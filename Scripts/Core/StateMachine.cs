using Godot;

namespace StateMachineLab.Core;

// Контекст машины состояний: хранит единственное текущее состояние и выполняет запрошенные состояниями переходы.
public partial class StateMachine : Node
{
    
    public State? CurrentState { get; private set; } // Состояние, которое сейчас выполняется.
    
    public void Initialize(State initialState) // Назначает начальное состояние и вызывает его Enter. Повторная инициализация игнорируется.
    {
        if (CurrentState != null)
            return;

        CurrentState = initialState;
        CurrentState.Enter();
    }

    
    public void ChangeState(State nextState) // Вызывается состоянием для переключения поведения.
    {
        if (CurrentState == nextState) { return; }
        CurrentState?.Exit();
        CurrentState = nextState;
        CurrentState.Enter();
    }

    // Передаёт текущему состоянию время кадра, чтобы оно выполнило свою логику.
    public void UpdateState(double delta)
    {
        CurrentState?.Process(delta);
    }
}
