using Godot;
using StateMachineLab;
using StateMachineLab.Core;

namespace StateMachineLab.States;


public sealed class PatrolState : State // Патрулирует вокруг исходной точки и ищет игрока в радиусе обнаружения.
{
    private Vector3 _patrolCenter;
    private double _directionTimer;
    private Vector3 _direction = Vector3.Forward;

    public PatrolState(Enemy enemy, StateMachine machine) : base(enemy, machine) { } // Создаёт состояние патрулирования с доступом к противнику и машине состояний.

    public override void Enter() // Запоминает центр патрулирования и сбрасывает таймер смены направления.
    {
        _patrolCenter = Enemy.GlobalPosition;
        _directionTimer = 0;
    }

    public override void Process(double delta) // Проверяет обнаружение игрока, обновляет случайное направление и двигает противника.
    {
        if (Enemy.Target != null && Enemy.DistanceToTarget() <= Enemy.DetectionRange)
        {
            Machine.ChangeState(new ChaseState(Enemy, Machine));
            return;
        }

        _directionTimer -= delta;
        if (_directionTimer <= 0)
        {
            float angle = (float)GD.RandRange(0.0, Mathf.Tau);
            _direction = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle));
            _directionTimer = 2.0;
        }

        Vector3 fromCenter = Enemy.GlobalPosition - _patrolCenter;
        fromCenter.Y = 0;
        if (fromCenter.Length() > 4.0f)
            _direction = -fromCenter.Normalized();

        Enemy.MoveInDirection(_direction, Enemy.PatrolSpeed, delta);
    }
}
