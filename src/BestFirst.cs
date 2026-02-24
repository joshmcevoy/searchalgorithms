using System;
using System.Collections.Generic;

namespace Search {

    public class BestFirst {

        public Environment _env;
        private List<Tile> _goal;
        public Path FinalPath;

        private List<Tile> Queue = new List<Tile>();

        public BestFirst(Environment env) {
            _env = env;
        }

        //the heuristic we will use is the Manhattan distance from a node to the goal
        private int Heuristic(Tile from, List<Tile> to) {

            //Loop over the goals to find the closest using the Manhattan distance
            int LowestDistance = Math.Abs(from.X - to[0].X) + Math.Abs(from.Y - to[0].Y);

            for (int i = 0; i < to.Count; i++) {
                int PotentialNewLowest = Math.Abs(from.X - to[i].X) + Math.Abs(from.Y - to[i].Y);

                if (PotentialNewLowest < LowestDistance) {
                    LowestDistance = PotentialNewLowest;
                }
            }

            return LowestDistance;
        }

        private bool IsGoal(Tile node) {

            foreach (Tile t in _goal) {
                if (node == t) {
                    return true;
                }
            }

            return false;
        }

        //.NET 5.1 doesn't support priority queues, so I had to instead create my own crude implementation.
        private void InsertIntoPQ(Tile insert) {
            bool Inserted = false;

            for (int i = 0; i < Queue.Count; i++) {
                if (Heuristic(insert, _goal) < Heuristic(Queue[i], _goal)) {
                    Queue.Insert(i, insert);
                    Inserted = true;
                    break;
                }
            }
            if (Inserted == false)
                Queue.Add(insert);
        }
        

        //GBFS is just AStar but instead of f = g + h, it's f = h
        public void Search(Tile root, List<Tile> goal) {
            _goal = goal;

            Tile EndTile = null;
            Queue.Add(root);

            while (Queue.Count > 0) {
                Tile Current = Queue[0];
                Queue.RemoveAt(0);

                foreach (Tile Neighbour in _env.GetConnections(Current)) {

                    //check the neighbouring node is not null, searched or a wall
                    if (Neighbour != null && Neighbour.Searched == false && Neighbour.GetType().ToString() != "ShapeDrawer.Wall") {

                        Neighbour.Parent = Current;

                        if (Neighbour.GetType().ToString() == "ShapeDrawer.Goal") {
                            EndTile = Neighbour;

                            Queue.Clear();
                            break;
                        }

                        InsertIntoPQ(Neighbour);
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