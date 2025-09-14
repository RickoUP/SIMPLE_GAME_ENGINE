using SFML.Graphics;
using SFML.Window;

using DALI;
using TURING;
using DEFAULTSHAPES;

namespace SFMLMenuExample
{
    class Program
    {
        static public RenderWindow window = new RenderWindow(new VideoMode(800, 800), "ENGINE");
        static void Main(string[] args)

        {

            CircleObject circleObject = new();
           
            Turing.Start();
            VIEW();

        }
        static public void VIEW(){

            Task TuringTask = new Task(TuringUpdate);
            TuringTask.Start();

            window.SetFramerateLimit(60);
            window.Closed += (obj, e) => { window.Close(); };
            window.KeyPressed +=
                (sender, e) =>
                {
                    RenderWindow window_ = (RenderWindow)sender;
                    if (e.Code == Keyboard.Key.Escape)
                    {
                        window_?.Close();
                    }
                };
            while (window.IsOpen)
            {
                window.Clear(Color.Black);
                Turing.FixedUpdate();
                Dali.Draw(window);
                window.Display();
            }
        }

        static public void TuringUpdate(){
            while (true)
            {
                window.DispatchEvents();
                Turing.Update();
            }
        }

    }
}

