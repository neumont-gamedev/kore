using UnityEngine;
using UnityEngine.Events;

namespace kore
{
	public class DestroyNotifier : MonoBehaviour
	{
		public UnityAction<GameObject> OnDestroyed;

		private void OnDestroy()
		{
			OnDestroyed?.Invoke(gameObject);
		}
	}
}
