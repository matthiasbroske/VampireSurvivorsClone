using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Vampire
{
    public class DaggerAbility : StabAbility
    {
        [Header("Dagger Stats")]
        [SerializeField] protected UpgradeableBleedDamage bleedDamage;
        [SerializeField] protected UpgradeableBleedRate bleedRate;
        [SerializeField] protected UpgradeableBleedDuration bleedDuration;

        protected override void DamageMonster(Monster monster, float damage, Vector2 knockback)
        {
            base.DamageMonster(monster, damage, knockback);
            Coroutine monsterBleed = StartCoroutine(BleedMonster(monster));
            // Player death destroys this ability while stabbed monsters may die later; a stale
            // listener calling StopCoroutine on the destroyed behaviour throws inside Monster.Killed,
            // aborting the coroutine before the monster despawns. The bleed coroutine dies with this
            // object anyway, so skipping the stop is safe.
            monster.OnKilled.AddListener( delegate { if (this != null) StopMonsterBleed(monsterBleed); } );
        }

        protected IEnumerator BleedMonster(Monster monster)
        {
            float bleedDelay = 1/bleedRate.Value;
            int bleedCount = Mathf.RoundToInt(bleedDuration.Value * bleedRate.Value);
            for (int i = 0; i < bleedCount; i++)
            {
                yield return new WaitForSeconds(bleedDelay);
                monster.TakeDamage(bleedDamage.Value);
                playerCharacter.OnDealDamage.Invoke(bleedDamage.Value);
                if (monster.HP <= 0)
                    break;
            }
        }

        protected void StopMonsterBleed(Coroutine monsterBleed)
        {
            StopCoroutine(monsterBleed);
        }
    }
}
