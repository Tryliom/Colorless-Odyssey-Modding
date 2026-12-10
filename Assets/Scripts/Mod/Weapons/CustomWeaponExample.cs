using UnityEngine;

namespace MyMod
{
	public class CustomWeaponExample : WeaponBehaviour
	{
		[SerializeField] private StatsData _statsGainForProjectileOnHit = new ();
		[SerializeField] private StatsData _statsGainForWeaponOnKill = new ();

		[SaveData] private int _kills;
    
		private void OnEnable()
		{
			Weapon.SetupDataTarget(this);
        
			RunData.GameEvents.OnProjectileHit.Add(OnProjectileHit);
			RunData.GameEvents.OnEnemyDeath.Add(OnEnemyDeath);
		}

		// Saved data is applied right after instantiation, so it is not available yet in Awake/OnEnable
		private void Start()
		{
			if (_kills > 0)
			{
				var stats = new StatsData(_statsGainForWeaponOnKill);

				stats.Multiply(_kills);

				Weapon.AdditionalStats.AddStats(stats);
			}
		}

		private void OnDisable()
		{
			RunData.GameEvents.OnProjectileHit.Remove(OnProjectileHit);
			RunData.GameEvents.OnEnemyDeath.Remove(OnEnemyDeath);
		}

		private void OnProjectileHit(Projectile projectile, Collider2D hit, bool isFullDamage)
		{
			if (Weapon.WeaponDropAnimator.IsActive()) return;
	    
			var enemyComponent = RunData.EntityManager.GetEnemyComponents(hit.gameObject);
        
			if (!enemyComponent || !enemyComponent.IsAnEnemy()) return;
			if (!Weapon.GetProjectilesCreatedFromWeapon().Contains(projectile)) return;
        
			// Apply stats gain to the projectile on hit
			projectile.GetAdditionalStats().AddStats(_statsGainForProjectileOnHit);
		}
    
		private void OnEnemyDeath(EnemyComponents enemy, Damage damage)
		{
			// Removed without being killed: no reward nor effect
			if (!enemy.CountsAsKill) return;
			if (!enemy.IsAnEnemy()) return;
			if (!damage.Origin.FromWeapon || damage.Origin.FromWeaponComponent != Weapon) return;

			Weapon.AdditionalStats.AddStats(_statsGainForWeaponOnKill);
			_kills++;
		}
	}
}