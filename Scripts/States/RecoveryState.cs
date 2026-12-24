using StateMachineLab;
using StateMachineLab.Core;
namespace StateMachineLab.States;

public sealed class RecoveryState : State // Останавливается и восстанавливает здоровье, затем выбирает подходящее состояние.
{
    private double _elapsed;
    public RecoveryState(Enemy enemy, StateMachine machine) : base(enemy, machine) { } // Создаёт состояние восстановления.

    public override void Enter() // Сбрасывает длительность текущего восстановления.
    {
        _elapsed = 0;
    }

    public override void Process(double delta) // Восстанавливает здоровье и после заданного времени выбирает патруль, преследование или атаку.
    {
        _elapsed += delta;
        Enemy.StopMoving(delta);
        Enemy.RecoverHealth(delta);

        if (_elapsed < Enemy.RecoveryDuration || Enemy.Health < Enemy.RecoveryResumeHealth)
            return;

        if (Enemy.Target == null || Enemy.DistanceToTarget() > Enemy.DetectionRange * 1.5f)
            Machine.ChangeState(new PatrolState(Enemy, Machine));
        else if (Enemy.DistanceToTarget() <= Enemy.AttackRange)
            Machine.ChangeState(new AttackState(Enemy, Machine));
        else
            Machine.ChangeState(new ChaseState(Enemy, Machine));
    }
}
