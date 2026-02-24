using System;
using System.Collections.Generic;

namespace Search {

    public class IDDFS {

        public Environment _env;
        public Path FinalPath;
        private Tile _endTile;
        private bool _solution = false;

        public IDDFS(Environment env) {
            _env = env;
        }

        public void Search(Tile root) {
            for (int i = 0; i <= int.MaxValue; i++) {
                if (_solution == true) {
                    FinalPath = new Path(_env, _endTile, root);
                    FinalPath.FindPath();
                    FinalPath.Draw();
                    break;
                } else {
                    _env.Reset();
                    DLS(root, i);
                }
            }
        }

        public void DLS(Tile root, int depth) {

            List<Tile> Queue = new List<Tile>();

            root.Searched = true;
            Queue.Add(root);

            for (int i = depth; i > 0; i--) {
                if (Queue.Count > 0) {
                    Tile Parent = Queue[0];
                    Queue.RemoveAt(0);

                    foreach (Tile Neighbour in _env.GetConnections(Parent)) {
                        if (Neighbour != null && Neighbour.Searched == false && Neighbour.GetType().ToString() != "ShapeDrawer.Wall") {
                            Neighbour.Parent = Parent;

                            if (Neighbour.GetType().ToString() == "ShapeDrawer.Goal") {

                                _endTile = Neighbour;
                                _solution = true;

                                Queue.Clear();
                            }

                            Queue.Insert(0, Neighbour);

                            Neighbour.Searched = true;
                        }
                    }
                }
            }

        }

    }

}
