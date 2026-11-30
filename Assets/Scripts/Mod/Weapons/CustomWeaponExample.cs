using UnityEngine;

namespace MyMod
{
	public class CustomWeaponExample : MonoBehaviour
	{
		[SerializeField] private StatsData _statsGainForProjectileOnHit = new ();
		[SerializeField] private StatsData _statsGainForWeaponOnKill = new ();
    
		private RunData RunData => RunData.Asset;
    
		private Weapon _weapon;

		[SaveData] private int _kills;
    
		private void OnEnable()
		{
			_weapon = GetComponent<Weapon>();
			_weapon.SetupDataTarget(this);
        
			RunData.GameEvents.OnProjectileHit.Add(OnProjectileHit);
			RunData.GameEvents.OnEnemyDeath.Add(OnEnemyDeath);
        
			if (_kills > 0)
			{
				var stats = new StatsData(_statsGainForWeaponOnKill);
	        
				stats.Multiply(_kills);
			
				_weapon.InsideWeaponStats.AddStats(stats);
			}
		}
    
		private void OnDisable()
		{
			RunData.GameEvents.OnProjectileHit.Remove(OnProjectileHit);
			RunData.GameEvents.OnEnemyDeath.Remove(OnEnemyDeath);
		}

		private void OnProjectileHit(Projectile projectile, Collider2D hit, bool isFullDamage)
		{
			if (_weapon.WeaponDropAnimator.IsActive()) return;
	    
			var enemyComponent = RunData.EntityManager.GetEnemyComponents(hit.gameObject);
        
			if (!enemyComponent || !enemyComponent.IsAnEnemy()) return;
			if (!_weapon.GetProjectilesCreatedFromWeapon().Contains(projectile)) return;
        
			// Apply stats gain to the projectile on hit
			projectile.GetAdditionalStats().AddStats(_statsGainForProjectileOnHit);
		}
    
		private void OnEnemyDeath(EnemyComponents enemy)
		{
			// Removed without being killed: no reward nor effect
			if (!enemy.CountsAsKill) return;
			if (!enemy.IsAnEnemy()) return;

			_weapon.InsideWeaponStats.AddStats(_statsGainForWeaponOnKill);
			_kills++;
		}
	}
}