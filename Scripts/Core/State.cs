using Godot;

namespace StateMachineLab.Core;


// Базовый контракт состояния. Конкретные состояния реализуют собственную логику входа, обновления и выхода.
public abstract class State
{
    protected readonly Enemy Enemy;
    protected readonly StateMachine Machine;

    protected State(Enemy enemy, StateMachine machine) // Создаёт состояние и сохраняет объекты, с которыми оно будет работать.
    {
        Enemy = enemy; // Противник, поведением которого управляет состояние.
        Machine = machine; // Машина, через которую состояние запрашивает переходы.
    }

    
    public virtual void Enter() { } // Вызывается один раз при входе в состояние. Здесь сбрасывают таймеры и задают начальные значения.
    public abstract void Process(double delta);
    public virtual void Exit() { } // Вызывается перед выходом из состояния.
}
