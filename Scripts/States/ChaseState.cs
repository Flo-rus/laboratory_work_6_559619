using StateMachineLab;
using StateMachineLab.Core;

namespace StateMachineLab.States;


public sealed class ChaseState : State // Сближается с игроком, пока тот находится в зоне преследования.
{
    
    public ChaseState(Enemy enemy, StateMachine machine) : base(enemy, machine) { } // Создаёт состояние преследования.

    public override void Process(double delta) // Проверяет здоровье и дистанцию, затем переключает состояние либо двигается к цели.
    {
        if (Enemy.Health <= Enemy.RetreatHealthThreshold)
        {
            Machine.ChangeState(new RetreatState(Enemy, Machine));
            return;
        }

        if (Enemy.Target == null || Enemy.DistanceToTarget() > Enemy.DetectionRange * 1.5f)
        {
            Machine.ChangeState(new PatrolState(Enemy, Machine));
            return;
        }

        if (Enemy.DistanceToTarget() <= Enemy.AttackRange)
        {
            Machine.ChangeState(new AttackState(Enemy, Machine));
            return;
        }

        Enemy.MoveInDirection(Enemy.DirectionToTarget(), Enemy.ChaseSpeed, delta);
    }
}
