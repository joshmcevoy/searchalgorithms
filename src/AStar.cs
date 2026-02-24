using System;
using System.Collections.Generic;

namespace Search {

    public class AStar {

        private Environment _env;
        public Path FinalPath;
        private List<Tile> _goal;

        private List<Tile> Queue = new List<Tile>();

        private Dictionary<Tile, int> FValue = new Dictionary<Tile, int>();
        private Dictionary<Tile, int> HValue = new Dictionary<Tile, int>();
        private Dictionary<Tile, int> GValue = new Dictionary<Tile, int>();

        public AStar(Environment env) {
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

        //get the index of the tile with the lowest f value
        private int LowestF() {
            int LowestIndex = 0;

            foreach (Tile t in Queue) {
                if (FValue[t] < FValue[Queue[LowestIndex]]) {
                    LowestIndex = Queue.IndexOf(t);
                }
            }

            return LowestIndex;
        }

        public void Search(Tile root, List<Tile> goal) {
            _goal = goal;

            Tile EndTile = null;

            Queue.Add(root);
            
            FValue[root] = 0;
            GValue[root] = 0;

            while (Queue.Count > 0) {
                Tile Current = Queue[LowestF()];
                Queue.RemoveAt(LowestF());
                
                foreach (Tile Neighbour in _env.GetConnections(Current)) {
                    if (Neighbour != null && Neighbour.Searched == false && Neighbour.GetType().ToString() != "ShapeDrawer.Wall") {

                        Neighbour.Parent = Current;

                        if (IsGoal(Neighbour)) {
                            EndTile = Neighbour;
                            Queue.Clear();
                        } else {
                            GValue[Neighbour] = GValue[Current] + 1;
                            HValue[Neighbour] = Heuristic(Neighbour, _goal);
                            FValue[Neighbour] = GValue[Neighbour] + HValue[Neighbour];

                            Queue.Add(Neighbour);
                            Neighbour.Searched = true;
                        }

                    }
                }

            }

            FinalPath = new Path(_env, EndTile, root);
            FinalPath.FindPath();
            FinalPath.Draw();

        }

    }

}
