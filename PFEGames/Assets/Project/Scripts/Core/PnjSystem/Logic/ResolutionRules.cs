namespace Goblfin.PnjSystem.Logic
{
    public static class ResolutionRules
    {
        public static bool InRange(float distanceSquared, float range)
            => range >= 0f && distanceSquared <= range * range;

        public static float HumidityAmount(float unitsPerSecond, float deltaTime)
            => unitsPerSecond * deltaTime;
    }
}
