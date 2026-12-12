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
            var bottomOfTheBirdY = Location.Y + Body.Size.Y / 2;
            if(!IsInGameOverMode && bottomOfTheBirdY > BlastyBirdvLMGame.Current.Ground.GroundY)
            { 
                IsInGameOverMode = true;
                BlastyBirdvLMGame.Current.PlaySound("Resources/deathsound.mp3");
                Body.StopAnimation();
                throw new GameOverException ("You crashed and lose!", 0.5f);
                var spriteTexture = Raylib.LoadTexture("Resources/deadBird.png");
                DeadBird = new Sprite(spriteTexture);
            }

            YVelocity += 15;

            if (Game.KeyboardManager.IsKeyPressed(KeyboardKey.Space))
            {
                YVelocity = -300;
                BlastyBirdvLMGame.Current.PlaySound("Resources/swoosh.wav");
            }

            Location = Location.Move(Go.Down, YVelocity * delta);

        }
        #endregion

        #region Properties
        public Vector2 Location { get; set; }
        public AnimatedTilesSprite Body { get; set; }
        public float YVelocity { get; set; }
        public bool IsInGameOverMode { get; set; }
        public Sprite DeadBird { get; set; }
        #endregion
    }
}
