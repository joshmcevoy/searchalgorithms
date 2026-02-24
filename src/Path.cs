using System;
using System.Collections.Generic;

namespace Search  {

    public class Path {

        private List<Tile> _path = new List<Tile>();
        private Environment _env;
        private Tile _endTile;
        private Tile _root;

        public Path(Environment env, Tile endTile, Tile root) {
            _env = env;
            _endTile = endTile;
            _root = root;
        }

        //To find the path we start at the final tile and look at parent, then the parent
        //of that tile etc. until we reach the beginning.
        public List<Tile> FindPath() {
            if (_endTile != null) { 
                foreach (Tile t in _env.Tiles) {
                    Tile CurrentTile = t;
                    //check that we are looking at the right tile
                    if (t.X == _endTile.X && t.Y == _endTile.Y) {
                        while (true) {
                            if (CurrentTile != _root && CurrentTile != null) {
                                _path.Add(CurrentTile);
                                CurrentTile = CurrentTile.Parent;
                                
                            } else {
                                break;
                            }
                        }
                    }
                }
            }
            return _path;
        }

        public void Draw() {
            foreach (Tile p in _path) {
                p.Path = true;
            }
        }

        public int NumberOfNodes() {
            int i = 0;

            foreach (Tile t in _env.Tiles) {
                if (t.Searched == true) {
                    i++;
                }
            }

            return i;
        }

        //Interpret the path list in the form left, right, down, etc.
        public String Interpret() {

            Tile LastTile = _path[0];
            
            String ReturnString = "";

            //first get the direction from the starting node

            Tile StartNode = _env.GetStart();
            Tile FirstPathNode = _path[_path.Count - 1];

            if (FirstPathNode.X == StartNode.X + 1 && FirstPathNode.Y == StartNode.Y) {
                ReturnString = ReturnString + "\nright";
            }

            if (FirstPathNode.X == StartNode.X && FirstPathNode.Y == StartNode.Y - 1) {
                ReturnString = ReturnString + "\nup";
            }

            if (FirstPathNode.X == StartNode.X && FirstPathNode.Y == StartNode.Y + 1) {
                ReturnString = ReturnString + "\ndown";
            }

            if (FirstPathNode.X == StartNode.X - 1 && FirstPathNode.Y == StartNode.Y) {
                ReturnString = ReturnString + "\nleft";
            }

            for (int i = _path.Count - 1; i >= 0; i--) {

                //right
                if (_path[i].X == LastTile.X + 1 && _path[i].Y == LastTile.Y) {
                    ReturnString = ReturnString + "\nright";
                }

                //up
                if (_path[i].X == LastTile.X && _path[i].Y == LastTile.Y - 1) {
                    ReturnString = ReturnString + "\nup";
                }

                //down
                if (_path[i].X == LastTile.X && _path[i].Y == LastTile.Y + 1) {
                    ReturnString = ReturnString + "\ndown";
                }

                //left
                if (_path[i].X == LastTile.X - 1 && _path[i].Y == LastTile.Y) {
                    ReturnString = ReturnString + "\nleft";
                }

                LastTile = _path[i];
            }

            return ReturnString;
        }

    }

}
