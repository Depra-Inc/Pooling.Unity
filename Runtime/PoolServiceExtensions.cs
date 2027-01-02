// SPDX-License-Identifier: Apache-2.0
// © 2027 Depra <n.melnikov@depra.org>

namespace Depra.Pooling
{
	public static class PoolServiceExtensions
	{
		public static int DestroyTaken(this IPoolService self)
		{
			var destroyed = 0;
			foreach (var pool in self.Enumerate())
			{
				if (pool is IResettablePool resettable)
				{
					destroyed += resettable.DestroyTaken();
				}
			}

			return destroyed;
		}
	}
}
