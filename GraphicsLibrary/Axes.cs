using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

namespace GraphicsLibrary
{
    public class Axes
    {
        public Vertex[] X = new Vertex[2];
        public Vertex[] Y = new Vertex[2];
        public Vertex[] Z = new Vertex[2];

        private int l = 15;

        public Axes()
        {
            X[0] = new Vertex(-l, 0, 0);
            X[1] = new Vertex(l, 0, 0);
            
            Y[0] = new Vertex(0, -l, 0);
            Y[1] = new Vertex(0, l, 0);
            
            Z[0] = new Vertex(0, 0, -l);
            Z[1] = new Vertex(0, 0, l);
        }
        
        public void Draw()
        {
            GL.Begin(PrimitiveType.Lines);
            
            GL.Color4(Color4.Red);
            foreach (var v in X)
            {
                GL.Vertex3(v.x, v.y, v.z);
            }
            
            GL.Color4(Color4.Green);
            foreach (var v in Y)
            {
                GL.Vertex3(v.x, v.y, v.z);
            }
            
            GL.Color4(Color4.Blue);
            foreach (var v in Z)
            {
                GL.Vertex3(v.x, v.y, v.z);
            }

            GL.End();
        }
    }
}