namespace GuessAPI.Wrappers
{
    public class RandomWrapper : IRandomWrapper
    {
        Random randomGenerator;
        public RandomWrapper()
        {
            randomGenerator = new Random();
        }

        public int Next(int minValue, int maxValue)
        {
            return randomGenerator.Next(minValue, maxValue);
        }
    }
}
