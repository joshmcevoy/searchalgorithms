using System;
using SplashKitSDK;

namespace Search {

    public class Space: Tile {

        public Space(int X, int Y, int Width, int Height): base (X, Y, Width, Height) {

        }

        public override void Draw() {

            Color Color = Color.White;

            if (Searched && !ClickedStatus)
                Color = Color.BlanchedAlmond;

            if (ClickedStatus)
                Color = Color.LightSalmon;

            if (Path && !ClickedStatus)
                Color = Color.LightBlue;

            SplashKit.FillRectangle(Color, X * 100, Y * 100, Width * 100, Height * 100);
        }

    }

}
