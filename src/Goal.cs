using System;
using SplashKitSDK;

namespace Search {

    public class Goal: Tile {

        public Goal(int X, int Y, int Width, int Height): base (X, Y, Width, Height) {

        }

        public override void Draw() {
            SplashKit.FillRectangle(Color.Green, X * 100, Y * 100, Width * 100, Height * 100);
        }

    }

}
