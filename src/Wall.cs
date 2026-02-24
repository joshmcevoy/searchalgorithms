using System;
using SplashKitSDK;

namespace Search {

    public class Wall: Tile {

        public Wall(int X, int Y, int Width, int Height): base (X, Y, Width, Height) {
        }

        public override void Draw() {
            SplashKit.FillRectangle(Color.Gray, X * 100, Y * 100, Width * 100, Height * 100);
        }

    }

}
