using System.Collections.Generic;
using System.Linq;
using OpenTK.Mathematics;

namespace GraphicsLibrary
{
    public class Model
    {
        public Vector3 position = Vector3.Zero;
        public HashSet<Mesh> meshes = new HashSet<Mesh>();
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
                position += new Vector3(n, m, k);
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

        public void AddTexture(Vector2 start, Vector2 end)
        {
            Vector2 section = (end - start) / meshes.Count;

            for (int i = 0; i < meshes.Count; i++)
            {
                var portion = meshes.ElementAt(i);
                portion.AddTexture(start + (i * section), start + ((i + 1) * section));
            }
        }

        public float[] GetFraction(float fr = 0.5f)
        {
            List<float> vertices = new List<float>();
            
            foreach (var mesh in meshes)
            {
                var vert = mesh.GetFraction(fr);
                vertices.AddRange(vert);
            }
            
            return vertices.ToArray();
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