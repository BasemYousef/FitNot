using UnityEngine;

// Animator parameter hashes; names must match the Animator controllers.
public static class AnimParams
{
    public static readonly int Move = Animator.StringToHash("Move");
    public static readonly int Dash = Animator.StringToHash("Dash");
    public static readonly int Die = Animator.StringToHash("die");
    public static readonly int Hit = Animator.StringToHash("Hit");
    public static readonly int Bomb = Animator.StringToHash("Bomb");
    public static readonly int Melee = Animator.StringToHash("Melee");
    public static readonly int Unarmed = Animator.StringToHash("unarmed");
    public static readonly int Ranged = Animator.StringToHash("Ranged");
    public static readonly int IsAttacking = Animator.StringToHash("isAttacking");
    public static readonly int IsOpen = Animator.StringToHash("isOpen");
}
