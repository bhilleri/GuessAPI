using HelloWorldApi.Models;
using HelloWorldApi.Sercices;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HelloWorldApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GuessController : ControllerBase
    {
        public GuessController(IGuessNumberService guessService)
        {
            this.GuessNumberService = guessService;
        }

        private IGuessNumberService GuessNumberService { get; }

        [HttpGet]
        [Route("{number}")]
        public GuessResult Get(int number)
        {
            return TryValue(number);
        }

        [HttpPost]
        public GuessResult Post([FromBody] GuessPostRequest postRequest)
        {
            return TryValue(postRequest.Guess);
        }

        [HttpGet]
        [Route("allStat")]
        public GameStat GetStat()
        {
            return this.GuessNumberService.GetStat();
        }

        GuessResult TryValue(int guess)
        {
            (GuessResultEnum result, int attempts) = this.GuessNumberService.MakeGuess(guess);
            return new GuessResult
            {
                Guess = guess,
                Result = result,
                Attempts = attempts
            };
        }
    }
}
