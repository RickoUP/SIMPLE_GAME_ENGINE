using System.Collections.Specialized;
using System.Security.Cryptography.X509Certificates;
using DALI;
using SFML.System;
using TURING;

namespace OBJECTBUFFER
{
    public class GameObject
    {
        public Mono mono;
        public Visual visual;
        public Vector2f position = new Vector2f(0, 0);
        public GameObject()
        {
            ObjectBuffer.Add(this);
            mono = new Mono(this);
            visual = new Visual(this);
        }
    }
    static public class ObjectBuffer
    {
        static public List<GameObject> objects = new();
        static public void Add(GameObject to_add)
        {
            objects.Add(to_add);
        }
    }

}
