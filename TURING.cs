
using OBJECTBUFFER;

namespace TURING {
    public class Mono {
        private GameObject gameObject;
        public Mono(GameObject gameObject_){
            gameObject = gameObject_;
        }

        virtual public void Start(){

        }
        public delegate void UpdateDelegate();
        public UpdateDelegate Update;

        public delegate void FixedUpdateDelegate();
        public FixedUpdateDelegate FixedUpdate;
    }

    static public class Turing{
        static public void Start(){
            foreach(GameObject gameObject in ObjectBuffer.objects){
                gameObject.mono.Start();
            }
        }
        static public void Update(){
            foreach(GameObject gameObject in ObjectBuffer.objects){
                gameObject.mono.Update?.Invoke();
            }
        }
        static public void FixedUpdate(){
            foreach(GameObject gameObject in ObjectBuffer.objects){
                gameObject.mono.FixedUpdate?.Invoke();
            }
        }
    }
}