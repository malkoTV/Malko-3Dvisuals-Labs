using System.Collections.Generic;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

namespace GraphicsLibrary
{
    public class CubeMesh : Mesh
    {
        public CubeMesh()
        {
            float xSize = 1f;
            float ySize = 1f;
            float zSize = 1f;

            basis = new Vertex[2, 4];
            
            basis[0, 0] = new Vertex(0, 0, 0);
            basis[0, 1] = new Vertex(0, ySize, 0);
            basis[0, 2] = new Vertex(xSize, ySize, 0);
            basis[0, 3] = new Vertex(xSize, 0, 0);
            
            basis[1, 0] = new Vertex(0, 0, zSize, Color4.Green);
            basis[1, 1] = new Vertex(0, ySize, zSize);
            basis[1, 2] = new Vertex(xSize, ySize, zSize);
            basis[1, 3] = new Vertex(xSize, 0, zSize);
            
            CreatePlanes(2);
        }
        
        public override void Draw(bool normals = false, bool points = false, Shader shader = null)
        {
            base.Draw(normals, points);
            /*
            GL.Begin(PrimitiveType.Quads);
            
            int j = 0;
            
            for (int i = 0; i < indices.Count; i++)
            {


                int index = indices[i];
                Vertex v = basis[index];
                GL.Vertex3(v.x, v.y, v.z);
            }
            
            GL.End();*/
        }
    }
}