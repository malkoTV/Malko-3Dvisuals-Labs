using System.Collections.Generic;

namespace GraphicsLibrary
{
    public class Model
    {
        private HashSet<Mesh> meshes = new HashSet<Mesh>();
        public static int colorIdx = 0;

        public void AddMesh(Mesh mesh)
        {
            meshes.Add(mesh);
        }   
        
        public void AddPortion(BezierPortion portion)
        {
            meshes.Add(new Mesh(portion));
        }

        public void Draw(bool normals = false, bool points = false)
        {
            colorIdx = 0;
            
            foreach (var mesh in meshes)
            {
                mesh.Draw(normals, points);
            }
        }
        
        public void DrawNormals()
        {
            foreach (var mesh in meshes)
            {
                mesh.DrawNormals();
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
            List<float> vert = new List<float>();
            
            foreach (var mesh in meshes)
            {
                mesh.UpdatePlanes(k);
            }
            
        }

        public float[] GetVertices()
        {
            List<float> vertices = new List<float>();
            
            foreach (var mesh in meshes)
            {
                var vert = mesh.GetVertices();
                vertices.AddRange(vert);
            }
            
            return vertices.ToArray();
        }
    }
}