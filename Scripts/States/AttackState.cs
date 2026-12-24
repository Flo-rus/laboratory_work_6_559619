using StateMachineLab;
using StateMachineLab.Core;

namespace StateMachineLab.States;

// Наносит периодический урон игроку, пока тот остаётся в радиусе атаки.
public sealed class AttackState : State
{
    private double _attackTimer;

    public AttackState(Enemy enemy, StateMachine machine) : base(enemy, machine) { } // Создаёт состояние атаки.

    public override void Enter() // Обнуляет таймер, чтобы первая атака могла произойти сразу.
    {
        _attackTimer = 0;
    }

    public override void Process(double delta) // Проверяет необходимость отступления или преследования, иначе отсчитывает время до удара.
    {
        if (Enemy.Health <= Enemy.RetreatHealthThreshold)
        {
            Machine.ChangeState(new RetreatState(Enemy, Machine));
            return;
        }

        if (Enemy.Target == null || Enemy.DistanceToTarget() > Enemy.AttackRange * 1.25f)
        {
            Machine.ChangeState(new ChaseState(Enemy, Machine));
            return;
        }

        Enemy.StopMoving(delta);
        _attackTimer -= delta;
        if (_attackTimer <= 0)
        {
            Enemy.AttackTarget();
            _attackTimer = Enemy.AttackCooldown;
        }
    }
}
