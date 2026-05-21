using UnityEngine;

namespace CubeFight.Combat
{
  public interface IDamageable
  {
    void TakeDamage(int amount, GameObject source);
    bool IsAlive { get; }
  }
}
