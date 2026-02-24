using System;
using System.Collections.Generic;
using SplashKitSDK;

namespace Search {

    public class BFS {

        public Environment _env;
        public Path FinalPath;

        public BFS(Environment env) {
            _env = env;
        }

        //search implemented as per the pseudocode in https://www.hackerearth.com/practice/algorithms/graphs/breadth-first-search/tutorial/
        public void Search(Tile root) {
            List<Tile> Queue = new List<Tile>();

            Tile EndTile = null;

            root.Searched = true;
            Queue.Add(root);

            while (Queue.Count > 0) {
                
                Tile Parent = Queue[0];
                Queue.RemoveAt(0);

                foreach (Tile Neighbour in _env.GetConnections(Parent)) {

                    //check the neighbouring node is not null, searched or a wall
                    if (Neighbour != null && Neighbour.Searched == false && Neighbour.GetType().ToString() != "ShapeDrawer.Wall") {

                        Neighbour.Parent = Parent;

                        if (Neighbour.GetType().ToString() == "ShapeDrawer.Goal") {
                            EndTile = Neighbour;

                            Queue.Clear();
                            break;
                        }

                        Queue.Add(Neighbour);
                        Neighbour.Searched = true;

                    }

                }

            }

            FinalPath = new Path(_env, EndTile, root);
            FinalPath.FindPath();
            FinalPath.Draw();

        }

    }

}
