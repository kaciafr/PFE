namespace Goblfin.PnjSystem.Logic
{
    public enum AlertStates
    {
        Calm,
        Chasing,
        Searching
    }

    public static class AlertRules
    {
        public static AlertStates GlobalLevel(int chasing, int searching)
        {
            if (chasing > 0) return AlertStates.Chasing;
            if (searching > 0) return AlertStates.Searching;
            return AlertStates.Calm;
        }
    }
}
