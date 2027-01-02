// SPDX-License-Identifier: Apache-2.0
// © 2024-2025 Depra <n.melnikov@depra.org>

using UnityEngine;
using UnityEngine.SceneManagement;

namespace Depra.Pooling
{
	public static class UnityPoolRoot
	{
		private static Transform _instance;
		private static bool _detached;

		public static Transform Instance
		{
			get
			{
				if (_instance != null)
				{
					if (_detached || _instance.gameObject.scene == SceneManager.GetActiveScene())
					{
						return _instance;
					}

					Destroy();
				}

				var gameObject = new GameObject("[Pooling]") { hideFlags = HideFlags.NotEditable };
				_instance = gameObject.transform;
				_detached = false;

				return _instance;
			}
		}

		public static void Detach()
		{
			if (_instance == null)
			{
				return;
			}

			UnityEngine.Object.DontDestroyOnLoad(_instance.gameObject);
			_detached = true;
		}

		public static void Attach(Scene scene)
		{
			if (_detached && _instance != null)
			{
				SceneManager.MoveGameObjectToScene(_instance.gameObject, scene);
			}

			_detached = false;
		}

		public static void Destroy()
		{
			if (_instance != null)
			{
				UnityEngine.Object.Destroy(_instance.gameObject);
				_instance = null;
			}
		}
	}
}