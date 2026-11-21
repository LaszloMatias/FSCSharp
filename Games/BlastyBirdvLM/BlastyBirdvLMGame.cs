using FSCSharp;
using Raylib_cs;
using System.Numerics;

namespace BlastyBirdvLM
{
    public class BlastyBirdvLMGame : Game<BlastyBirdvLMGame>
    {
        public BlastyBirdvLMGame() : base("Blasty Bird Game vLM", 1150, 750, Color.SkyBlue)
        {
            var location = new Vector2(WindowWidth * 0.1f, WindowHeight / 2f);
            var bird = new Bird(location);

            GameObjects.Add(bird);
        }
    }
}
