using CubeFight.Combat;
using CubeFight.Core;
using CubeFight.Managers;
using UnityEngine;

namespace CubeFight.Player
{
    public class PlayerAttack : MonoBehaviour
    {
        [Header("Attack Settings")]
        [SerializeField] private Transform attackPoint;
        [SerializeField] private LayerMask hitLayers = ~0;

        [Header("Effects")]
        [SerializeField] private GameObject hitEffect;

        private float cooldownTimer;

        public bool TryAttack()
        {
            if (!MatchManager.CanPlay)
                return false;

            if (cooldownTimer > 0f)
                return false;

            cooldownTimer = GameConstants.AttackCooldown;

            PerformHit();

            return true;
        }

        void Update()
        {
            if (cooldownTimer > 0f)
                cooldownTimer -= Time.deltaTime;
        }

        void PerformHit()
        {
            Vector2 center = GetAttackPosition();

            Collider2D[] hits = Physics2D.OverlapCircleAll(
                center,
                GameConstants.AttackRange,
                hitLayers
            );

            foreach (Collider2D col in hits)
            {
                if (col == null)
                    continue;

                if (col.gameObject == gameObject)
                    continue;

                IDamageable damageable =
                    col.GetComponent<IDamageable>();

                if (damageable == null)
                    continue;

                if (!damageable.IsAlive)
                    continue;

                damageable.TakeDamage(
                    GameConstants.AttackDamage,
                    gameObject
                );

                SpawnHitEffect(col.transform.position);
            }
        }

        Vector2 GetAttackPosition()
        {
            if (attackPoint != null)
                return attackPoint.position;

            Vector2 dir = transform.right;

            return (Vector2)transform.position + dir * 0.7f;
        }

        void SpawnHitEffect(Vector3 pos)
        {
            if (hitEffect == null)
                return;

            GameObject fx = Instantiate(
                hitEffect,
                pos,
                Quaternion.identity
            );

            Destroy(fx, 1f);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;

            Gizmos.DrawWireSphere(
                GetAttackPosition(),
                GameConstants.AttackRange
            );
        }
    }
}