using System;
using SplashKitSDK;

namespace Search {

    public abstract class Tile {

        //xy
        private int _x;
        private int _y;

        public int X => _x;
        public int Y => _y;

        //width height
        private int _width;
        private int _height;

        public int Width => _width;
        public int Height => _height;

        //search status
        public bool Searched { get; set; }

        //highlight tile when clicked for debug
        public bool ClickedStatus { get; set; }

        //part of the final path?
        public bool Path { get; set; }

        //Parent for path drawing
        public Tile Parent { get; set; }

        public Tile(int X, int Y, int Width, int Height) {
            _x = X;
            _y = Y;

            _width = Width;
            _height = Height;

            Searched = false;
            ClickedStatus = false;
            Path = false;
            Parent = null;
        }

        public abstract void Draw();

        public void OutLineText() {
            SplashKit.DrawRectangle(Color.DarkGray, X * 100, Y * 100, Width * 100, Height * 100);
            SplashKit.DrawText(String.Format("{0}, {1}", X, Y), Color.RGBAColor(0, 0, 0, 0.4), "Arial", 5, (X * 100) + 10, (Y * 100) + 10);
        }

        public bool Clicked(float clickX, float clickY) {
            return (int)clickX >= (X * 100) && (int)clickX <= ((X * 100) + (Width * 100)) && (int)clickY >= (Y * 100) && (int)clickY <= ((Y * 100) + (Height * 100));
        }

    }

}
