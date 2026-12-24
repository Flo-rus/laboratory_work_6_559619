using Godot;
using StateMachineLab.Core;
using StateMachineLab.States;

namespace StateMachineLab;

// Содержит параметры и общие операции движения/атаки, но не принимает решения о выборе состояния.

public partial class Enemy : CharacterBody3D
{
    [ExportGroup("Обнаружение и движение")]
    [Export] public float DetectionRange { get; set; } = 10.0f;
    [Export] public float PatrolSpeed { get; set; } = 1.8f;
    [Export] public float ChaseSpeed { get; set; } = 3.8f;
    [Export] public float RetreatSpeed { get; set; } = 4.2f;
    [Export] public float AttackRange { get; set; } = 1.8f;
    [Export] public float RetreatDistance { get; set; } = 7.0f;

    [ExportGroup("Здоровье и бой")]
    [Export] public float MaxHealth { get; set; } = 100.0f;
    [Export] public float RetreatHealthThreshold { get; set; } = 35.0f;
    [Export] public float RecoveryResumeHealth { get; set; } = 70.0f;
    [Export] public float AttackDamage { get; set; } = 12.0f;
    [Export] public float AttackCooldown { get; set; } = 1.2f;
    [Export] public float RecoveryDuration { get; set; } = 3.0f;

    public float Health { get; private set; }
    public PlayerController? Target { get; private set; }
    public StateMachine Machine { get; private set; } = null!;

    // Задает здоровье, находит игрока и запускает ИИ с состояния патрулирования.
    public override void _Ready()
    {
        AddToGroup("enemy");
        Health = MaxHealth;
        Target = GetTree().GetFirstNodeInGroup("player") as PlayerController;
        Machine = GetNode<StateMachine>("StateMachine");
        Machine.Initialize(new PatrolState(this, Machine));
    }

    //Каждый кадр передаёт управление активному состоянию через StateMachine.
    public override void _PhysicsProcess(double delta)
    {
        Machine.UpdateState(delta);
    }

    //Возвращает расстояние до игрока; если цель не найдена, возвращает бесконечность.
    public float DistanceToTarget()
    {
        return Target == null ? float.PositiveInfinity : GlobalPosition.DistanceTo(Target.GlobalPosition);
    }

    //Возвращает направление от противника к игроку.
    public Vector3 DirectionToTarget()
    {
        if (Target == null)
            return Vector3.Zero;

        Vector3 direction = Target.GlobalPosition - GlobalPosition;
        direction.Y = 0;
        return direction.Normalized();
    }

    // Перемещает противника по горизонтальному направлению с указанной скоростью.
    public void MoveInDirection(Vector3 direction, float speed, double delta)
    {
        Vector3 horizontal = direction;
        horizontal.Y = 0;
        horizontal = horizontal.Normalized();

        Velocity = new Vector3(horizontal.X * speed, 0, horizontal.Z * speed);
        MoveAndSlide();
    }

    // Полностью останавливает противника.
    public void StopMoving(double delta)
    {
        Velocity = Vector3.Zero;
        MoveAndSlide();
    }

    //Уменьшает здоровье противника, но оставляет минимум 1 HP, чтобы демонстрация ИИ продолжалась.
    public void ApplyDamage(float amount)
    {
        Health = Mathf.Max(1.0f, Health - amount);
    }

    //Постепенно восстанавливает здоровье, не превышая максимум.
    
    public void RecoverHealth(double delta)
    {
        Health = Mathf.Min(MaxHealth, Health + 18.0f * (float)delta);
    }

    //Наносит игроку урон, если цель существует и всё ещё находится в пределах атаки.
    public void AttackTarget()
    {
        if (Target != null && DistanceToTarget() <= AttackRange + 0.25f)
            Target.ApplyDamage(AttackDamage);
    }
}
