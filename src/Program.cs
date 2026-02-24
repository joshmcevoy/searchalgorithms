using System;
using System.IO;
using System.Text;
using SplashKitSDK;
using System.Collections.Generic;

namespace Search {

    public class Program {

        public static void Main(string[] args) {
            
            string Filename = args[0];
            string Method = args[1];
            string GUI = null;

            if (args.Length > 2) {
                GUI = args[2];
            }

            if (File.Exists(Filename)) {
                string FileContent = File.ReadAllText(Filename);

                Environment Env = new Environment();

                Env.Interpret(FileContent);
            
                DFS depthFirst = new DFS(Env);
                BFS breadthFirst = new BFS(Env);
                AStar aStar = new AStar(Env);
                GreedyFirst GreedyFirst = new GreedyFirst(Env);
                IDDFS IDDFS = new IDDFS(Env);
                BestFirst BestFirst = new BestFirst(Env);

                bool Pause = false;

                if (GUI != null && GUI == "-g") {
                

                    new Window("", Env.Width * 100, Env.Height * 100);

                    do {
                        SplashKit.ProcessEvents();
                        //limit to 30 frame per second
                        SplashKit.RefreshScreen(30);

                        Env.Draw();


                        //debug
                        if (SplashKit.MouseClicked(MouseButton.LeftButton)) {
                            //Mouse coordinates
                            float mouseClickX = SplashKit.MouseX();
                            float mouseClickY = SplashKit.MouseY();

                            foreach (Tile t in Env.Tiles) {
                                if (t.Clicked(mouseClickX, mouseClickY)) {
                                    t.ClickedStatus = true;
                                }
                            }
                        }

                        if (SplashKit.KeyDown(KeyCode.Num1Key)) {
                            Env.Tiles.Clear();
                            Env.Interpret(FileContent);
                            breadthFirst.Search(Env.GetStart());
                            breadthFirst.FinalPath.Interpret();
                        }

                        if (SplashKit.KeyDown(KeyCode.Num2Key)) {
                            Env.Tiles.Clear();
                            Env.Interpret(FileContent);
                            depthFirst.Search(Env.GetStart());
                        }

                        if (SplashKit.KeyDown(KeyCode.Num3Key)) {
                            Env.Tiles.Clear();
                            Env.Interpret(FileContent);
                            GreedyFirst.Search(Env.GetStart(), Env.GetGoals());
                        }

                        if (SplashKit.KeyDown(KeyCode.Num4Key)) {
                            Env.Tiles.Clear();
                            Env.Interpret(FileContent);
                            aStar.Search(Env.GetStart(), Env.GetGoals());
                        }

                        
                        if (SplashKit.KeyDown(KeyCode.Num5Key)) {
                            if (!Pause) {
                                Pause = true;
                                Env.Tiles.Clear();
                                Env.Interpret(FileContent);
                                IDDFS.Search(Env.GetStart());
                                
                            }
                        }

                        if (SplashKit.KeyDown(KeyCode.Num6Key)) {
                            Env.Tiles.Clear();
                            FileContent = File.ReadAllText(Filename);
                            Env.Interpret(FileContent);
                            BestFirst.Search(Env.GetStart(), Env.GetGoals());
                        }

                        if (SplashKit.KeyDown(KeyCode.RKey)) {
                            Env.Tiles.Clear();
                            FileContent = File.ReadAllText(Filename);
                            Env.Interpret(FileContent);
                        }

                    } while (!SplashKit.WindowCloseRequested(""));
                } else {
                    Console.WriteLine(Filename);
                    Console.WriteLine(Method);

                    int NodesSearched = 0;
                    switch (Method) {
                        case ("bfs"):
                            Env.Tiles.Clear();
                            Env.Interpret(FileContent);
                            breadthFirst.Search(Env.GetStart());
                            Console.WriteLine(breadthFirst.FinalPath.Interpret());
                            NodesSearched = breadthFirst.FinalPath.NumberOfNodes();
                            break;
                        case ("dfs"):
                            Env.Tiles.Clear();
                            Env.Interpret(FileContent);
                            depthFirst.Search(Env.GetStart());
                            Console.WriteLine(depthFirst.FinalPath.Interpret());
                            NodesSearched = depthFirst.FinalPath.NumberOfNodes();
                            break;
                        case ("astar"):
                            Env.Tiles.Clear();
                            Env.Interpret(FileContent);
                            aStar.Search(Env.GetStart(), Env.GetGoals());
                            Console.WriteLine(aStar.FinalPath.Interpret());
                            NodesSearched = aStar.FinalPath.NumberOfNodes();
                            break;
                        case ("greedyfirst"):
                            Env.Tiles.Clear();
                            Env.Interpret(FileContent);
                            GreedyFirst.Search(Env.GetStart(), Env.GetGoals());
                            Console.WriteLine(GreedyFirst.FinalPath.Interpret());
                            NodesSearched = GreedyFirst.FinalPath.NumberOfNodes();
                            break;
                        case ("iddfs"):
                            Env.Tiles.Clear();
                            Env.Interpret(FileContent);
                            IDDFS.Search(Env.GetStart());
                            Console.WriteLine(IDDFS.FinalPath.Interpret());
                            NodesSearched = IDDFS.FinalPath.NumberOfNodes();
                            break;
                        case ("bestfirst"):
                            Env.Tiles.Clear();
                            Env.Interpret(FileContent);
                            BestFirst.Search(Env.GetStart(), Env.GetGoals());
                            Console.WriteLine(BestFirst.FinalPath.Interpret());
                            NodesSearched = BestFirst.FinalPath.NumberOfNodes();
                            break;
                    }

                    Console.WriteLine(string.Format("\n{0} nodes searched", NodesSearched));
                }
            }
        }

    }

}