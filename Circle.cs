using OBJECTBUFFER;
using SFML.Graphics;

namespace DEFAULTSHAPES{

    public class CircleObject : GameObject {
        
        public CircleObject() : base(){
            visual.myDraw = (RenderTarget window, RenderStates RS)=>{

                CircleShape circle = new(100);
                circle.FillColor = Color.Red;
                circle.Position = position;
                window.Draw(circle);
            };
            
            mono.FixedUpdate = ()=>{
                position.X+= 1.0f;
            };
            
        }

        


    }

}