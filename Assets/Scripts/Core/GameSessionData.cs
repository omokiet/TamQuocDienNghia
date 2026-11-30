namespace TamQuoc.Core
{
    public static class GameSessionData
    {
        public static string SelectedCharacter { get; set; } = "Samurai";
        public static int CurrentStage { get; set; } = 1;
        public static bool CarryOverStatsOnLoad { get; set; }
        public static int LastHp { get; set; } = 10;
        public static int LastMaxHp { get; set; } = 10;
        public static int LastCoins { get; set; }
        public static int LastScore { get; set; }
        public static int LastEnemiesKilled { get; set; }
        public static bool IsVictory { get; set; }
        public static string LastLevelScene { get; set; } = "main";
        public static string NextLevelScene { get; set; } = "main";
        public static string StartMenuScene { get; set; } = "StartMenu";
    }
}
