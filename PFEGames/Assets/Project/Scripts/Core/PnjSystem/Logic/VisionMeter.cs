using System;

namespace Goblfin.PnjSystem.Logic
{
	public class VisionMeter
	{
		public float Value { get; private set; }

		private float increaseSpeed;
		private float decreaseSpeed;

		public VisionMeter(float increaseSpeed, float decreaseSpeed)
		{
			this.increaseSpeed = increaseSpeed;
			this.decreaseSpeed = decreaseSpeed;
		}

		public void IncreaseFromDetection(float distanceFactor, float angleFactor, float deltaTime)
		{
			float speed = increaseSpeed * distanceFactor * angleFactor;
			Value = Math.Clamp(Value + speed * deltaTime, 0f, 1f);
		}

		public void Decrease(float deltaTime) => Value = Math.Clamp(Value - (decreaseSpeed * deltaTime), 0f, 1f);
		public void Reset() => Value = 0f;
		public void Contact() => Value = 1;
		
	}
}