namespace Game.Minigames
{
    // An interface containing shared functionality accross minigames
    public interface IMinigame
    {
        // Starts game
        void StartGame();
        // Triggers minigame completion results if winning/passing criteria met
        void CompleteGame();
    }
}