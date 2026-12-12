using FSCSharp;
using Raylib_cs;
using System.Numerics;

namespace BlastyBirdvLM
{
    public class BlastyBirdvLMGame : Game<BlastyBirdvLMGame>
    {
        #region Constructors
        public BlastyBirdvLMGame() : base("Blasty Bird Game vLM", 1150, 750, Color.SkyBlue)
        {
            var location = new Vector2(WindowWidth * 0.1f, WindowHeight / 2f);

            Bird = new Bird(location);
            GameObjects.Add(Bird);

            Ground = new Ground();
            GameObjects.Add(Ground);
        }
        #endregion

        #region Properties
        public Bird Bird { get; }
        public Ground Ground { get; }
        #endregion
    }
}
