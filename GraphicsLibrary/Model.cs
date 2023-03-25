using System.Collections.Generic;

namespace GraphicsLibrary
{
    public class Model
    {
        private HashSet<Mesh> meshes = new HashSet<Mesh>();
        //todo maybe don't need this;
        private HashSet<Vertex> vertices = new HashSet<Vertex>();
        public static int colorIdx = 0;

        public void AddMesh(Mesh mesh)
        {
            meshes.Add(mesh);

            foreach (var v in mesh.basis)
            {
                //vertices.Add(v);
            }
        }

        public void Draw(bool normals = false, bool points = false)
        {
            colorIdx = 0;
            
            foreach (var mesh in meshes)
            {
                mesh.Draw(normals, points);
            }
        }

        public void EuclidShift(float n, float m, float k)
        {
            foreach (var mesh in meshes)
            {
                mesh.EuclidShift(n, m, k);
            }
        }

        public void EuclidRotate(float angleX, float angleY, float angleZ)
        {
            foreach (var mesh in meshes)
            {
                mesh.EuclidRotate(angleX, angleY, angleZ);
            }
        }

        public void UpdatePlanes(int k)
        {
            foreach (var mesh in meshes)
            {
                mesh.CreatePlanes(k);
            }
        }
    }
}