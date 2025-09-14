using SFML.Graphics;
using OBJECTBUFFER;

namespace DALI{

    public class Visual : Drawable{
        private GameObject gameObject;
        public Visual(GameObject gameObject_){
            gameObject = gameObject_;
        }
        public DrawDelegate myDraw = (RenderTarget RT, RenderStates RS) => {};
        
        public delegate void DrawDelegate(RenderTarget renderTarget, RenderStates renderStates);
        
        virtual public void Draw(RenderTarget renderTarget, RenderStates renderStates){
            myDraw(renderTarget, renderStates);
        }
    }

    static public class Dali{
        static public void Draw(RenderWindow window_){
            foreach(GameObject object_ in ObjectBuffer.objects){
                window_.Draw(object_.visual);
            }
        }
    }
}