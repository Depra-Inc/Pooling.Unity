// SPDX-License-Identifier: Apache-2.0
// © 2024-2025 Depra <n.melnikov@depra.org>

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using static Depra.Pooling.Module;

namespace Depra.Pooling
{
	[CreateAssetMenu(menuName = MENU_PATH + "Configuration", fileName = nameof(PoolServiceConfiguration), order = DEFAULT_ORDER)]
	public sealed class PoolServiceConfiguration : ScriptableObject
	{
		[SerializeField] private PrefabPoolBank[] _banks;

		public void Configure(PoolService service)
		{
			foreach (var bank in _banks)
			{
				foreach (var (prefab, settings) in bank.Entries)
				{
					var pool = GetOrCreatePool(service, prefab, settings);
					pool?.WarmUp(Shortage(pool, settings));
				}
			}
		}

		public Task ConfigureAsync(PoolService service, CancellationToken cancellationToken = default)
		{
			var tasks = new List<Task>();
			foreach (var bank in _banks)
			{
				foreach (var (prefab, settings) in bank.Entries)
				{
					var pool = GetOrCreatePool(service, prefab, settings);
					if (pool != null)
					{
						tasks.Add(pool.WarmUpAsync(Shortage(pool, settings), cancellationToken));
					}
				}
			}

			return Task.WhenAll(tasks);
		}

		private static UnityObjectPool<PooledGameObject> GetOrCreatePool(PoolService service, PooledGameObject prefab,
			PoolSettings settings)
		{
			var key = prefab.GetInstanceID();
			if (service.IsRegistered(key))
			{
				return ((IPoolService) service).Pool<PooledGameObject>(key) as UnityObjectPool<PooledGameObject>;
			}

			var pool = new UnityObjectPool<PooledGameObject>(prefab, settings);
			service.Register(key, pool);
			return pool;
		}

		private static int Shortage(UnityObjectPool<PooledGameObject> pool, PoolSettings settings) =>
			Math.Max(0, Math.Min(settings.WarmupCapacity, settings.MaxCapacity) - pool.CountAll);
	}
}
