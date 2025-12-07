using HelloWorldApi.Models;

namespace HelloWorldApi.Sercices
{
    /// <summary>
    /// Defines the contract for a service that manages a number guessing game, including starting new games, making
    /// guesses, and retrieving game statistics.
    /// </summary>
    /// <remarks>Implementations of this interface should maintain the state of the current game session.
    /// Methods allow clients to interact with the game by submitting guesses, starting new games, and accessing
    /// statistics such as the number of attempts or game outcomes. Thread safety and persistence of game state depend
    /// on the specific implementation.</remarks>
    public interface IGuessNumberService
    {
        /// <summary>
        /// Retrieves the current game statistics.
        /// </summary>
        /// <returns>A <see cref="GameStat"/> object containing the latest statistics for the game.</returns>
        GameStat GetStat();
        /// <summary>
        /// Evaluates the specified guess and returns the result along with the total number of attempts made.
        /// </summary>
        /// <param name="guess">The number to be evaluated as a guess. Must be within the valid range defined by the game rules.</param>
        /// <returns>A tuple containing a value indicating the result of the guess and the current number of attempts. The result
        /// specifies whether the guess is correct, too high, or too low.</returns>
        (GuessResultEnum result, int attempts) MakeGuess(int guess);
        /// <summary>
        /// Initializes and begins a new game session, resetting all game state to its starting values.
        /// </summary>
        /// <remarks>Call this method to start a fresh game. Any progress or data from a previous session
        /// will be cleared. This method should be invoked before interacting with other game-related functionality to
        /// ensure consistent behavior.</remarks>
        void StartNewGame();
    }
}