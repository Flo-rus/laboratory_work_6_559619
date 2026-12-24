using Godot;
using StateMachineLab;
using StateMachineLab.Core;
namespace StateMachineLab.States;

public sealed class RetreatState : State // Отходит от игрока, пока не будет достигнута безопасная дистанция.
{
    public RetreatState(Enemy enemy, StateMachine machine) : base(enemy, machine) { } // Создаёт состояние отступления.

    public override void Process(double delta) // Проверяет безопасную дистанцию и при её достижении запускает восстановление.
    {
        if (Enemy.Target == null || Enemy.DistanceToTarget() >= Enemy.RetreatDistance)
        {
            Machine.ChangeState(new RecoveryState(Enemy, Machine));
            return;
        }

        Vector3 away = -Enemy.DirectionToTarget();
        if (away == Vector3.Zero)
            away = Vector3.Back;

        Enemy.MoveInDirection(away, Enemy.RetreatSpeed, delta);
    }
}
