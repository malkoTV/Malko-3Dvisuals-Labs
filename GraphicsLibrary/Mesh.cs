using System;
using System.Collections.Generic;
using System.Linq;
using OpenTK.Mathematics;

namespace GraphicsLibrary
{
    public class Mesh
    {
        private List<BezierPortion> portions = new List<BezierPortion>();

        private HashSet<Vertex> points;
        
        public Mesh(List<BezierPortion> portions)
        {
            
        }

        public Mesh(BezierPortion a)
        {
            portions.Add(a);
        }
        
        public Mesh(BezierPortion a, BezierPortion b)
        {
            portions.Add(a);
            portions.Add(b);
        }

        public void Draw(bool normals = false, bool points = false)
        {
            foreach (var portion in portions)
            {
                portion.Draw(normals, points);
            }
        }

        public void DrawNormals()
        {
            foreach (var portion in portions)
            {
                portion.DrawNormals();
            }
        }
        
        public void EuclidShift(float n, float m, float k)
        {
            foreach (var pt in points)
            {
                pt.EuclidShift(n, m, k);
            }
        }

        public void EuclidRotate(float angleX, float angleY, float angleZ)
        {
            foreach (var pt in points)
            {
                pt.EuclidRotate(angleX, angleY, angleZ);
                var rotated = (Vertex) pt.normal;
                rotated.EuclidRotate(angleX, angleY, angleZ);
                pt.normal = (Vector3) rotated;
            }
        }

        public void UpdatePlanes(int k)
        {
            foreach (var portion in portions)
            {
                portion.CreatePlanes(k);
            }
            
            // gluing together an array of portions
            for (var i = 0; i < portions.Count - 1; i++)
            {
                var portionA = portions[i];
                var portionB = portions[i + 1];

                int n = portionA.points.GetLength(0);
                int m = portionA.points.GetLength(1) - 1;

                for (int j = 0; j < n; j++)
                {
                    portionA.points[j, 0].Merge(
                        portionB.points[j, m]);
                    portionB.points[j, m] = portionA.points[j, 0];
                }
            }

            points = new HashSet<Vertex>();
            
            foreach (var portion in portions)
            {
                foreach (var v in portion.points)
                {
                    points.Add(v);
                }
                
                foreach (var v in portion.basis)
                {
                    points.Add(v);
                }
            }
        }
        
        public float[] GetVertices()
        {
            List<float> vertices = new List<float>();
            
            foreach (var portion in portions)
            {
                var vert = portion.GetVertices();
                vertices.AddRange(vert);
            }
            
            return vertices.ToArray();
        }

        public void AddTexture(Vector2 start, Vector2 end)
        {
            Vector2 section = (end - start) / portions.Count;

            for (int i = 0; i < portions.Count; i++)
            {
                var portion = portions[i];
                portion.AddTexture(start + (i * section), start + ((i + 1) * section));
            }
        }
        
        public float[] GetFraction(float fr = 0.5f)
        {
            List<float> vertices = new List<float>();

            float v = portions.Count * fr;
            
            var portion = portions.ElementAt(1);
            var points = portion.CalculatePoints(portion.planesCount, 1, v);
            
            //vertices.AddRange(BezierPortion.CreateVerticesTri(points));
            vertices.AddRange(BezierPortion.CreateVerticesTriTexture(points));
            
            return vertices.ToArray();
        }
    }
}