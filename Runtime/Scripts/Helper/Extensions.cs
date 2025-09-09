using UnityEngine;

namespace kore
{
	/// <summary>
	/// Provides utility extension methods for common Vector3 operations.
	/// </summary>
	public static class Extensions
	{
		/// <summary>
		/// Returns a new Vector3 with the same X and Z components but with Y set to zero.
		/// Useful for horizontal plane calculations that should ignore vertical differences.
		/// </summary>
		/// <param name="v">The Vector3 to process</param>
		/// <returns>A new Vector3 with Y=0</returns>
		public static Vector3 VectorXZ(this Vector3 v)
		{
			return new Vector3(v.x, 0, v.z);
		}

		/// <summary>
		/// Calculates the magnitude of a vector projected onto the XZ plane.
		/// This gives the horizontal length of the vector, ignoring its height.
		/// </summary>
		/// <param name="v">The Vector3 to calculate the horizontal magnitude of</param>
		/// <returns>The magnitude of the vector when projected onto the XZ plane</returns>
		public static float MagnitudeXZ(this Vector3 v)
		{
			return new Vector3(v.x, 0, v.z).magnitude;
		}

		/// <summary>
		/// Calculates the horizontal distance between two Vector3 points,
		/// ignoring any difference in height (Y component).
		/// </summary>
		/// <param name="a">The first position</param>
		/// <param name="b">The second position</param>
		/// <returns>The distance between points a and b projected onto the XZ plane</returns>
		public static float DistanceXZ(this Vector3 a, Vector3 b)
		{
			Vector3 v = b - a;
			v.y = 0;
			return v.magnitude;
		}

		/// <summary>
		/// Clamps the magnitude of a Vector3 to be within the specified minimum and maximum range.
		/// If the vector's magnitude is less than min, it will be scaled to have magnitude min.
		/// If the vector's magnitude is greater than max, it will be scaled to have magnitude max.
		/// If the vector's magnitude is already within the range, it remains unchanged.
		/// </summary>
		/// <param name="v">The vector to clamp</param>
		/// <param name="min">The minimum allowed magnitude</param>
		/// <param name="max">The maximum allowed magnitude</param>
		/// <returns>A new Vector3 with magnitude clamped between min and max, preserving the original direction</returns>
		public static Vector3 Clamp(this Vector3 v, float min, float max)
		{
			// Ensure valid parameters
			min = Mathf.Max(0f, min);
			max = Mathf.Max(min, max);

			float distanceSqr = v.sqrMagnitude;

			// Handle zero vector - return as-is since we can't determine direction
			if (distanceSqr < Mathf.Epsilon)
			{
				return v;
			}

			if (distanceSqr < min * min)
			{
				v = v.normalized * min;
			}
			else if (distanceSqr > max * max)
			{
				v = v.normalized * max;
			}

			return v;
		}

		/// <summary>
		/// Returns a new vector with the same direction but with the specified magnitude.
		/// </summary>
		/// <param name="v">The vector to modify</param>
		/// <param name="magnitude">The desired magnitude</param>
		/// <returns>A new Vector3 with the specified magnitude in the same direction, or Vector3.zero if input is zero vector</returns>
		public static Vector3 WithMagnitude(this Vector3 v, float magnitude)
		{
			return v.normalized * magnitude;
		}

		/// <summary>
		/// Determines whether two Vector3 values are approximately equal within a specified threshold.
		/// Uses squared distance comparison for performance, avoiding expensive square root calculations.
		/// </summary>
		/// <param name="a">The first vector to compare</param>
		/// <param name="b">The second vector to compare</param>
		/// <param name="threshold">The maximum distance between vectors to consider them equal (default: 0.01)</param>
		/// <returns>True if the distance between the two vectors is less than the threshold; otherwise, false</returns>
		public static bool IsApproximately(this Vector3 a, Vector3 b, float threshold = 0.01f)
		{
			return (a - b).sqrMagnitude < threshold * threshold;
		}

		/// <summary>
		/// Snaps a Vector3 to the nearest grid positions based on the specified snap value.
		/// Each component is rounded to the nearest multiple of the snap value.
		/// </summary>
		/// <param name="v">The vector to snap to grid</param>
		/// <param name="snap">The grid size to snap to (e.g., 0.5 snaps to half-unit grid, 1.0 snaps to unit grid)</param>
		/// <returns>A new Vector3 with each component snapped to the nearest grid position, or the original vector if snap is 0</returns>
		/// <example>
		/// Vector3 pos = new Vector3(1.37f, 2.84f, 3.19f);
		/// Vector3 snapped = pos.Snap(0.25f); // Returns (1.25f, 2.75f, 3.25f)
		/// </example>
		public static Vector3 Snap(this Vector3 v, float snap)
		{
			if (snap == 0f) return v;

			v.x = Mathf.Round(v.x / snap) * snap;
			v.y = Mathf.Round(v.y / snap) * snap;
			v.z = Mathf.Round(v.z / snap) * snap;

			return v;
		}
	}
}