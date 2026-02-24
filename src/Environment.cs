using System;
using System.Collections.Generic;

namespace Search {

    public class Environment {

        //Width and height of the environment (columns & rows)
        private int _width;
        private int _height;
        public int Width => _width;
        public int Height => _height;

        private string _environmentArg;

        //----------------
        //Adjacency list implementation
        //Create a list that represents the connections each node has

        private List<List<Tile>> _adjacencyList = new List<List<Tile>>();
        public List<List<Tile>> AdjacencyList => _adjacencyList;

        private List<Tile> _tiles = new List<Tile>();
        public List<Tile> Tiles => _tiles;

        public void Interpret(string EnvironmentArg) {
            _environmentArg = EnvironmentArg;

            string[] Lines = EnvironmentArg.Split("\n");

            int i = 0;

            Tile NewTile;

            foreach (string Line in Lines) {

                //Get width & height
                if (i == 0) {
                    string[] WidthHeight = Line.Remove(Line.Length - 1).Remove(0, 1).Split(",");
                    _width = Int32.Parse(WidthHeight[1]);
                    _height = Int32.Parse(WidthHeight[0]);
                }

                //Initial state
                if (i == 1) {
                    string[] XY = Line.Remove(Line.Length - 1).Remove(0, 1).Split(",");

                    NewTile = new InitialPosition(Int32.Parse(XY[0]), Int32.Parse(XY[1]), 1, 1);
                    AddTile(NewTile);
                }

                //Goal state
                if (i == 2) {
                    string[] Goals = Line.Split(" | ");

                    foreach (string Goal in Goals) {
                        string[] XY = Goal.Remove(Goal.Length - 1).Remove(0, 1).Split(",");

                        NewTile = new Goal(Int32.Parse(XY[0]), Int32.Parse(XY[1]), 1, 1);

                        AddTile(NewTile);
                    }
                    
                }

                //Walls
                if (i > 2) {
                    string[] XYWidthHeight = Line.Remove(Line.Length - 1).Remove(0, 1).Split(",");

                    int x = Int32.Parse(XYWidthHeight[0]);
                    int y = Int32.Parse(XYWidthHeight[1]);
                    int width = Int32.Parse(XYWidthHeight[2]);
                    int height = Int32.Parse(XYWidthHeight[3]);

                    //break blocks of walls into their own separate tiles, e.g. a chunk of 3x3 becomes 9 tiles
                    
                    for (int chunkX = 0; chunkX < width; chunkX++) {
                        for (int chunkY = 0; chunkY < height; chunkY++) {
                            NewTile = new Wall(x + chunkX, y + chunkY, 1, 1);
                            AddTile(NewTile);
                        }
                    }
                }

                i++;
            }

            //fill in the rest of the space
            for (int x = 0; x < _width; x++) {
                for (int y = 0; y < _height; y++) {
                    if (GetTile(x, y) == null) {
                        NewTile = new Space(x, y, 1, 1);
                        AddTile(NewTile);
                    }
                    
                }
            }

            //Get connections of tiles and build adjacency list
            foreach (Tile t in _tiles) {
                Tile[] Connections = GetNeighbours(t);

                //The first entry of the adjacency list is the tile, the rest are it's connections
                List<Tile> AdjacencyListEntry = new List<Tile>();
                AdjacencyListEntry.Add(t);

                foreach (Tile Connection in Connections) {
                    AdjacencyListEntry.Add(Connection);
                }

                _adjacencyList.Add(AdjacencyListEntry);

            }
        }

        public void AddTile(Tile t) {
            _tiles.Add(t);
        }

        public Tile GetTile(int x, int y) {
            foreach (Tile t in _tiles) {
                if (t.X  == x && t.Y == y) {
                    return t;
                }
            }

            return null;
        }

        //Get a list of goals, used for greedy best & a*
        public List<Tile> GetGoals() {
            List<Tile> ReturnList = new List<Tile>();
            
            foreach (Tile t in Tiles) {
                if (t.GetType().ToString() == "ShapeDrawer.Goal") {
                    ReturnList.Add(t);
                }
            }

            return ReturnList;
        }

        //Get start node, used in all algorithms
        public Tile GetStart() {
            foreach (Tile t in Tiles) {
                if (t.GetType().ToString() == "ShapeDrawer.InitialPosition") {
                    return t;
                }
            }
            return null;
        }


        //Get the connections from the adjacency list
        public List<Tile> GetConnections(Tile t) {
            foreach (List<Tile> tl in AdjacencyList) {
                if (tl[0] == t) {
                    return tl;
                }
            }

            return null;
        }


        //Get the neighbours from the tile list
        private Tile[] GetNeighbours(Tile t) {
            Tile[] ReturnArr = new Tile[4];

            foreach (Tile t1 in _tiles) {
                //check tiles above
                if (t1.X == t.X && t1.Y == t.Y + 1) {
                    ReturnArr[0] = t1;
                }

                //check tiles to the left
                if (t1.X == t.X - 1 && t1.Y == t.Y) {
                    ReturnArr[1] = t1;
                }

                //check tiles below
                if (t1.X == t.X && t1.Y == t.Y - 1) {
                    ReturnArr[2] = t1;
                }

                //check tiles to the right
                if (t1.X == t.X + 1 && t1.Y == t.Y) {
                    ReturnArr[3] = t1;
                }
                
            }

            return ReturnArr;
        }
        

        public void Draw() {
            foreach (Tile t in _tiles) {
                t.Draw();
                t.OutLineText();
            }
        }

        public void Reset() {
            foreach (Tile t in _tiles) {
                t.Searched = false;
            }
        }

    }

}
