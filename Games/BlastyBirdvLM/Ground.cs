using FSCSharp;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks.Dataflow;

namespace BlastyBirdvLM
{
    public class Ground : VisibleGameObject
    {
        #region Constructors
        public Ground()
        {
            GroundY = (int)MathF.Round(BlastyBirdvLMGame.Current.WindowHeight * 0.95f);
        }
        #endregion

        #region Overrides
        public override void Update(float delta)
        {

        }
        public override void Draw(float delta)
        {
            Raylib.DrawRectangle(0, GroundY, BlastyBirdvLMGame.Current.WindowWidth, (int)(BlastyBirdvLMGame.Current.WindowHeight * 0.2f), Color.DarkGreen);
        }
        #endregion

        #region Properties
        public int GroundY { get; }
        #endregion
    }
}
