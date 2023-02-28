using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

namespace GraphicsLibrary
{
    public class Mesh
    {
        public static List<Color4> colors = new List<Color4>();

        private int rank = 3;
        public Vertex[,] basis;
        public Dictionary<Vector3, List<Vector3>> normals = new Dictionary<Vector3, List<Vector3>>();
        
        private int planesCount;
        public Vector3[,] points;

        public static void Initialize()
        {
            colors.Add(Color4.LightBlue);
            colors.Add(Color4.LightSkyBlue);
            colors.Add(Color4.LightYellow);
            colors.Add(Color4.Beige);
            colors.Add(Color4.LightGray);
            colors.Add(Color4.LightCyan);
        }

        public Mesh()
        {
            basis = new Vertex[rank, rank];
        }

        public Mesh(Vertex[,] basis)
        {
            this.basis = basis;
            rank = basis.GetLength(0);
            
            CreatePlanes();
        }

        public void CreatePlanes(int k = 2)
        {
            if (k < 2)
            {
                points = new Vector3[0, 0];
                return;
            }
            
            planesCount = k;

            int size = k + 1;
            points = new Vector3[size, size];

            float eps = 1f / k;
                
            int n = 0;
                
            for (float i = 0; i < 1f + eps && n < size; i += eps)
            {
                int m = 0;
                for (float j = 0; j < 1f + eps && m < size; j += eps)
                {
                    points[n, m] = BezierFormula(i, j);
                    m++;
                }
                n++;
            }
            
            CalculateNormals();
        }

        private Vector3 BezierFormula(float u, float v)
        {
            Matrix3 basisX = new Matrix3(
                new Vector3(basis[0,0].x, basis[0,1].x, basis[0,2].x),
                new Vector3(basis[1,0].x, basis[1,1].x, basis[1,2].x),
                new Vector3(basis[2,0].x, basis[2,1].x, basis[2,2].x)
            );
            
            Matrix3 basisY = new Matrix3(
                new Vector3(basis[0,0].y, basis[0,1].y, basis[0,2].y),
                new Vector3(basis[1,0].y, basis[1,1].y, basis[1,2].y),
                new Vector3(basis[2,0].y, basis[2,1].y, basis[2,2].y)
            );
            
            Matrix3 basisZ = new Matrix3(
                new Vector3(basis[0,0].z, basis[0,1].z, basis[0,2].z),
                new Vector3(basis[1,0].z, basis[1,1].z, basis[1,2].z),
                new Vector3(basis[2,0].z, basis[2,1].z, basis[2,2].z)
            );

            Matrix3 first = new Matrix3(
                new Vector3((float) Math.Pow(1f - u, 2f),
                    2f * u * (1f - u), 
                    (float) Math.Pow(u, 2f)),
                Vector3.Zero, 
                Vector3.Zero
                );
            
            Matrix3 second = new Matrix3(
                new Vector3((float) Math.Pow(1f - v, 2f), 0, 0),
                new Vector3(2f * (1f - v) * v, 0, 0),
                new Vector3((float) Math.Pow(v, 2f), 0, 0)
                );

            basisX = first * basisX;
            basisY = first * basisY;
            basisZ = first * basisZ;

            basisX = basisX * second;
            basisY = basisY * second;
            basisZ = basisZ * second;

            Vector3 res = new Vector3();
            res.X = basisX.M11;
            res.Y = basisY.M11;
            res.Z = basisZ.M11;
            
            return res;
        }
        
        private void CalculateNormals()
        {
            normals.Clear();
            
            foreach (var v in points)
            {
                normals.TryAdd(v, new List<Vector3>());
            }

            int n = points.GetLength(0);
            int m = points.GetLength(1);
            
            for (var i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < m - 1; j++)
                {
                    Vector3 a = points[i, j];
                    Vector3 b = points[i, j + 1];
                    Vector3 c = points[i + 1, j + 1];
                    Vector3 d = points[i + 1, j];
                
                    var dir1 = Vector3.Cross((Vector3)(a - b), (Vector3)(c - b));
                    var norm1 = Vector3.Normalize(dir1);
                
                    var dir2 = Vector3.Cross((Vector3)(c - d), (Vector3)(a - d));
                    //var dir2 = Vector3.Cross((Vector3)(d - a), (Vector3)(c - a));
                    var norm2 = Vector3.Normalize(dir2);

                    var norm = (norm1 + norm2) / 2.0f;

                    List<Vector3> vs = new List<Vector3>();
                    vs.Add(a);
                    vs.Add(b);
                    vs.Add(c);
                    vs.Add(d);

                    foreach (var v in vs)
                    {
                        normals[v].Add(norm);
                    }
                }
            }
        }

        public void EuclidShift(float n, float m, float k)
        {
            foreach (var vertex in basis)
            {
                vertex.EuclidShift(n, m, k);
            }
            
            CreatePlanes(planesCount);
        }

        public void EuclidRotate(float angleX, float angleY, float angleZ)
        {
            foreach (var vertex in basis)
            {
                vertex.EuclidRotate(angleX, angleY, angleZ);
            }
            
            CreatePlanes(planesCount);
        }
        
        public virtual void Draw(bool normals = false, bool points = false)
        {
            //DrawSolid();
            if(normals) DrawNormals();
            if (points)
            {
                DrawPoints();
            }
            else
            {
                DrawPlanes();
            }
        }

        protected void DrawPlanes()
        {
            GL.Begin(PrimitiveType.Quads);

            int n = points.GetLength(0);
            int m = points.GetLength(1);

            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < m - 1; j++)
                {
                    Vector3 v0 = points[i, j];
                    Vector3 v1 = points[i, j + 1];
                    Vector3 v2 = points[i + 1, j + 1];
                    Vector3 v3 = points[i + 1, j];
                    
                    GL.Color4(colors[Model.colorIdx % colors.Count]);
                    Model.colorIdx++;
                    
                    GL.Vertex3(v0.X, v0.Y, v0.Z);
                    GL.Vertex3(v1.X, v1.Y, v1.Z);
                    GL.Vertex3(v2.X, v2.Y, v2.Z);
                    GL.Vertex3(v3.X, v3.Y, v3.Z);
                }
            }

            GL.End();
        }

        protected void DrawNormals()
        {
            GL.Begin(PrimitiveType.Lines);
            GL.Color4(Color4.LightCoral);

            float length = 1f;

            foreach (var pair in normals)
            {
                var v = pair.Key;

                foreach (var n in normals[v])
                {
                    //second point of our line representing the normal direction
                    var v2x = v.X + n.X * length;
                    var v2y = v.Y + n.Y * length;
                    var v2z = v.Z + n.Z * length;
                
                    GL.Vertex3(v.X, v.Y, v.Z);
                    GL.Vertex3(v2x, v2y, v2z);
                }
            }

            GL.End();
        }

        private void DrawPoints()
        {
            GL.Begin(PrimitiveType.Points);
            GL.Color4(Color4.Magenta);
            
            foreach (var pt in points)
            {
                GL.Vertex3(pt.X, pt.Y, pt.Z);
            }

            GL.End();
        }

        public void Mirror(Vector3 axes)
        {
            int n = rank;
            int m = rank;

            Vertex[,] nBasis = new Vertex[n, m];
            
            if(Math.Abs(axes.X - 1) < 0.01) { }
            else if (Math.Abs(axes.Y - 1) < 0.01)
            {
                //for y axis
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < m; j++)
                    {
                        nBasis[i, j] = basis[i, m - j - 1];
                        nBasis[i, j].y = -nBasis[i, j].y;
                    }
                }
            }
            else if(Math.Abs(axes.Z - 1) < 0.01) { }

            basis = nBasis;
            
            CreatePlanes(planesCount);
        }

        public Mesh Copy()
        {
            Vertex[,] copyBasis = new Vertex[rank, rank];

            for (int i = 0; i < rank; i++)
            {
                for (int j = 0; j < rank; j++)
                {
                    copyBasis[i, j] = basis[i, j].Copy();
                }
            }
            
            return new Mesh(copyBasis);
        }
    }
}