using Godot;
using System;

public partial class character : CharacterBody2D
{
  public const float Speed = 400.0f;
  public const float JumpVelocity = -800.0f;

  // Get the gravity from the project settings to be synced with RigidBody nodes.
  public float gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();

  private AnimatedSprite2D characterSprite;

  public override void _Ready()
  {
    characterSprite = GetNode<AnimatedSprite2D>("Sprite2D");
    base._Ready();
  }

  public override void _PhysicsProcess(double delta)
  {
    Vector2 velocity = Velocity;
    bool floored = IsOnFloor();

    if (!floored)
    {
      characterSprite.Animation = "jumping";
    }
    else if ((velocity.X > 1 || velocity.X < -1))
    {
      characterSprite.Animation = "running";
    }
    else 
    {
      characterSprite.Animation = "idle";
    }

    // Add the gravity.
    if (!floored)
      velocity.Y += gravity * (float)delta;

    // Handle Jump.
    if (Input.IsActionJustPressed("jump") && IsOnFloor())
      velocity.Y = JumpVelocity;

    // Get the input direction and handle the movement/deceleration.
    Vector2 direction = Input.GetVector("left", "right", "up", "down");
    if (direction != Vector2.Zero)
    {
      velocity.X = direction.X * Speed;
    }
    else
    {
      velocity.X = Mathf.MoveToward(Velocity.X, 0, 40);
    }

    Velocity = velocity;
    MoveAndSlide();



    if ((characterSprite.FlipH && velocity.X > 0) || (!characterSprite.FlipH && velocity.X < 0))
      characterSprite.FlipH = !characterSprite.FlipH;
  }
}
