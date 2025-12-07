using GuessAPI.Wrappers;
using HelloWorldApi.Models;

namespace HelloWorldApi.Sercices
{
    public class GuessNumberService : IGuessNumberService
    {
        private int secretNumber;
        private IRandomWrapper random;
        private int attempts;

        public const int max = 99;
        public const int min = 0;

        int userTryHight = max;
        int userTryLow = min;

        public GuessNumberService(IRandomWrapper randomGenerator)
        {
            random = randomGenerator;
            StartNewGame();
        }

        public void StartNewGame()
        {
            secretNumber = random.Next(min, max + 1); // Secret number between 0 and 99
            attempts = 0;
            userTryHight = max;
            userTryLow = min;
        }

        /// <summary>
        /// Retrieves the current game statistics, including allowed value ranges, user guesses, and attempt count.
        /// </summary>
        /// <returns>A <see cref="GameStat"/> object containing the maximum and minimum allowed values, the user's highest and
        /// lowest guesses, and the total number of attempts.</returns>
        public GameStat GetStat()
        {
            return new GameStat
            {
                MaxAllowed = max,
                MinAllowed = min,
                UserTryHigh = userTryHight,
                UserTryLow = userTryLow,
                NumberOfAttempts = attempts
            };
        }

        /// <summary>
        /// Evaluates the specified guess against the secret number and returns the result along with the current number
        /// of attempts.
        /// </summary>
        /// <remarks>If the guess is correct, a new game is started automatically after returning the
        /// result. The method tracks the lowest and highest guesses made by the user within the allowed
        /// range.</remarks>
        /// <param name="guess">The number to compare with the secret number. Must be within the allowed range; otherwise, the result will
        /// indicate if the guess is too high or too low for the allowed bounds.</param>
        /// <returns>A tuple containing a value from <see cref="GuessResultEnum"/> that indicates the outcome of the guess, and
        /// an integer representing the total number of attempts made so far.</returns>
        public (GuessResultEnum result, int attempts) MakeGuess(int guess)
        {
            if (guess > max)
            {
                return (GuessResultEnum.HigherThanAllowed, this.attempts);
            }
            else if (guess < min)
            {
                return (GuessResultEnum.LowerThanAllowed, this.attempts);
            }

            attempts++;

            if (guess == secretNumber)
            {
                // equals => win
                (GuessResultEnum result, int attempts) result = (GuessResultEnum.Correct, this.attempts);
                // Start a new game automatically after a correct guess
                this.StartNewGame();
                return result;
            }
            else if (guess < secretNumber)
            {
                // less than => too low   
                userTryLow = Math.Max(userTryLow, guess);
                return (GuessResultEnum.TooLow, this.attempts);
            }
            else
            {
                // greater than => too high
                userTryHight = Math.Min(userTryHight, guess);
                return (GuessResultEnum.TooHigh, this.attempts);
            }
        }
    }
}
