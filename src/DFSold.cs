using System;
using System.Collections.Generic;

namespace Search {

    public class DFSold {

        private Environment _env;
        private Tile _start;

        private Tile _current;

        private int _x;
        private int _y;

        private List<Tile> _visits;
        public List<Tile> Visits => _visits;

        public DFSold(Environment env) {
            _env = env;

            //set initial position
            foreach (Tile t in env.Tiles) {
                if (t.GetType().ToString() == "ShapeDrawer.InitialPosition") {
                    _start = t;
                }
            }
        }
        
        public List<Tile> Search(Tile t) {
            /*
            List<Tile> ReturnList = new List<Tile>();
            List<Tile> NodesToVisit = new List<Tile>();

            //check if we're on the first node
            if (NodesToVisit.Count == 0 && start.Searched == false) {
                NodesToVisit.Add(start);
            }

            foreach (Tile NodeToVisit in NodesToVisit) {

                if (NodesToVisit.Count < 1) {
                    return ReturnList;
                }

                foreach (Tile Neighbour in _env.GetConnections(NodeToVisit)) {
                    NodesToVisit.Add(Neighbour);
                }

                NodesToVisit.Remove(NodeToVisit);

            }

            return ReturnList;
        */
            //first attempt (recursive). t is now called start
            
            List<Tile> ReturnList = new List<Tile>();

            if (t != null) {
                if (t.Searched == false && t.GetType().ToString() != "ShapeDrawer.Wall") {
                    t.Searched = true;

                    Console.WriteLine(string.Format("visiting {0}, {1}, which is {2}", t.X, t.Y, t.GetType().ToString()));

                    ReturnList.Add(t);

                    foreach (Tile Neighbour in _env.GetConnections(t)) {
                        if (t.GetType().ToString() == "ShapeDrawer.Goal") {
                            Console.WriteLine(string.Format("found it at {0}, {1}", t.X, t.Y));
                        }

                        Search(Neighbour);
                    }



                }
            }

            return ReturnList;
            
        }

        //takes in a list of visits and returns them in the form left, right, etc.
        public string Interpret(List<Tile> visits) {


            return "t";
        }

    }

}
