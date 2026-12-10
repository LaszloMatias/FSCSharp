using FSCSharp;
using Raylib_cs;
using System.Numerics;

namespace BlastyBirdvLM
{
    public class Bird : VisibleGameObject
    {
        #region Constructors
        public Bird(Vector2 location)
        {
            Location = location;

            var tilesTexture = Raylib.LoadTexture("Resources/BirdTiles.png");

            var frames = new List<Vector2>();
            for (var y = 105; y <= 285; y += 180)
            {
                for (var x = 105; x <= 495; x += 195)
                {
                    frames.Add(new Vector2(x, y));
                }
            }
            var size = new Vector2(160, 155);

            Body = new AnimatedTilesSprite(tilesTexture, frames.ToArray(), size, 0.125f, 0.5f);
            Body.StartAnimation(true);


        }
        #endregion

        #region Overrides
        public override void Draw(float delta)
        {
            //Body.DrawAllTiles();
            Body.DrawAnimation(Location, delta);
        }

        public override void Update(float delta)
        {
            YVelocity += 15;

            if (Game.KeyboardManager.IsKeyPressed(KeyboardKey.Space))
            {
                YVelocity = -300;
            }

            //Location = Location.Move(Go.Down, YVelocity * delta);

        }
        #endregion

        #region Properties
        public Vector2 Location { get; set; }
        public AnimatedTilesSprite Body { get; set; }
        public float YVelocity { get; set; }
        #endregion
    }
}
