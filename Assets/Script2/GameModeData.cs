public static class GameModeData
{
    public enum GameMode
    {
        TimeAttack,
        Endless
    }

    public static GameMode CurrentMode = GameMode.TimeAttack;
}