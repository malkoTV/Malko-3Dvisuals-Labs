using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

namespace GraphicsLibrary
{
    public class BezierPortion
    {
        public static List<Color4> colors = new List<Color4>();

        private int rank = 3;
        public Vertex[,] basis;
        //public Dictionary<Vertex, List<Vector3>> normals = new Dictionary<Vertex, List<Vector3>>();
        //public Dictionary<Vertex, Vector3> normalsVertex = new Dictionary<Vertex, Vector3>();
        
        public int planesCount;
        public Vertex[,] points;

        public float[] vertices;

        public static void Initialize()
        {
            colors.Add(Color4.LightBlue);
            colors.Add(Color4.LightSkyBlue);
            colors.Add(Color4.LightYellow);
            colors.Add(Color4.Beige);
            colors.Add(Color4.LightGray);
            colors.Add(Color4.LightCyan);
        }

        public BezierPortion()
        {
            basis = new Vertex[rank, rank];
        }

        public BezierPortion(Vertex[,] basis)
        {
            this.basis = basis;
            rank = basis.GetLength(0);

            foreach (var v in basis)
            {
                v.meshes.Add(this);
            }
            
            CreatePlanes();
        }

        public void CreatePlanes(int k = 2)
        {
            if (k < 2)
            {
                points = new Vertex[0, 0];
                return;
            }
            
            planesCount = k;

            points = CalculatePoints(k);
            //CreateVerticesTri(k);
            //CreateVerticesQuad(k);
        }

        public Vertex[,] CalculatePoints(int k = 2, float uMax = 1f, float vMax = 1f)
        {
            int sizeN = (int)Math.Floor(uMax * k) + 1;
            int sizeM = (int)Math.Floor(vMax * k) + 1;
            
            //todo size has to be not equal. it can be a rectangle
            var points = new Vertex[sizeN, sizeM];

            float eps = 1f / k;
                
            int n = 0;
                
            for (float i = 0; i < uMax + eps && n < sizeN; i += eps)
            {
                int m = 0;
                for (float j = 0; j < vMax + eps && m < sizeM; j += eps)
                {
                    points[n, m] = BezierFormula(i, j);
                    //points[n, m] = BezierFormula(0, j);
                    m++;
                }
                n++;
            }

            if (uMax == 1 && vMax == 1f)
            {
                points[0, 0] = basis[0, 0];
                points[0, sizeM - 1] = basis[0, 2];
                points[sizeN - 1, 0] = basis[2, 0];
                points[sizeN - 1, sizeM - 1] = basis[2, 2];
            }

            CalculateNormals(points);

            return points;
        }

        public void AddTexture(Vector2 start, Vector2 end)
        {
            CreateVerticesTriTexture(points);
        }

        public static float[] CreateVerticesTri(Vertex[,] points)
        {
            int sizeN = points.GetLength(0) - 1;
            int sizeM = points.GetLength(1) - 1;
            var vertices = new float[sizeN * sizeM * 3 * 2 * 2 * 8];
            int idx = 0;

            List<float[]> textCoord = new List<float[]>();
            textCoord.Add(new []{0f, 0f}); //v0
            textCoord.Add(new []{0f, 1f}); //v1
            textCoord.Add(new []{1f, 1f}); //v2

            textCoord.Add(new []{0f, 0f}); //v0
            textCoord.Add(new []{1f, 1f}); //v2
            textCoord.Add(new []{1f, 0f}); //v3
            
            for (int i = 0; i < sizeN; i++)
            {
                for (int j = 0; j < sizeM; j++)
                {
                    Vertex v0 = points[i, j];
                    Vertex v1 = points[i, j + 1];
                    Vertex v2 = points[i + 1, j + 1];
                    Vertex v3 = points[i + 1, j];

                    if (v0 == null || v1 == null || v2 == null || v3 == null)
                    {
                        continue;
                    }

                    List<Vertex> quadPlane = new List<Vertex>();
                    
                    quadPlane.Add(v0);
                    quadPlane.Add(v1);
                    quadPlane.Add(v2);
                    
                    quadPlane.Add(v0);
                    quadPlane.Add(v2);
                    quadPlane.Add(v3);

                    for (var k = 0; k < quadPlane.Count; k++)
                    {
                        var pt = quadPlane[k];
                        //point position
                        vertices[idx] = pt.x;
                        vertices[idx + 1] = pt.y;
                        vertices[idx + 2] = pt.z;

                        //normal
                        //var normal = normalsVertex[pt];
                        var normal = pt.normal;
                        vertices[idx + 3] = normal.X;
                        vertices[idx + 4] = normal.Y;
                        vertices[idx + 5] = normal.Z;

                        vertices[idx + 6] = textCoord[k][0];
                        vertices[idx + 7] = textCoord[k][1];

                        idx += 8;
                    }
                }
            }

            return vertices;
            //Console.WriteLine("Size " + size + " Idx " + idx);
        }
        
        public static float[] CreateVerticesTriTexture(Vertex[,] points)
        {
            int sizeN = points.GetLength(0);
            int sizeM = points.GetLength(1);
            var vertices = new float[sizeN * sizeM * 3 * 2 * 2 * 8];
            int idx = 0;

            Vector2 start = Vector2.Zero;
            Vector2 end = Vector2.One;

            Vector2 section = end - start;
            section.X /= (sizeN - 1);
            section.Y /= (sizeM - 1);

            Vector2 current = new Vector2(start.X, start.Y);
            
            for (int i = 0; i < sizeN - 1; i++)
            {
                for (int j = 0; j < sizeM - 1; j++)
                {
                    Vertex v0 = points[i, j];
                    Vertex v1 = points[i, j + 1];
                    Vertex v2 = points[i + 1, j + 1];
                    Vertex v3 = points[i + 1, j];

                    List<Vertex> quadPlane = new List<Vertex>();
                    
                    quadPlane.Add(v0);
                    quadPlane.Add(v1);
                    quadPlane.Add(v2);
                    
                    quadPlane.Add(v0);
                    quadPlane.Add(v2);
                    quadPlane.Add(v3);

                    List<Vector2> textCoord = new List<Vector2>();
                    //Vector2 s = start + section * i * j;
                    //Vector2 e = start + section * (i + 1) * (j + 1); //the problem - h

                    var next = new Vector2(current.X, current.Y);
                    //next.X = current.X + section.X;
                    next = current + section;
                    
                    textCoord.Add(current); //v0
                    textCoord.Add(new Vector2(current.X, next.Y)); //v1
                    textCoord.Add(next); //v2

                    textCoord.Add(current); //v0
                    textCoord.Add(next); //v2
                    textCoord.Add(new Vector2(next.X, current.Y)); //v3
                    
                    if (v0 == null || v1 == null || v2 == null || v3 == null)
                    {
                        continue;
                    }

                    for (var k = 0; k < quadPlane.Count; k++)
                    {
                        var pt = quadPlane[k];
                        //point position
                        vertices[idx] = pt.x;
                        vertices[idx + 1] = pt.y;
                        vertices[idx + 2] = pt.z;

                        //normal
                        //var normal = normalsVertex[pt];
                        var normal = pt.normal;
                        vertices[idx + 3] = normal.X;
                        vertices[idx + 4] = normal.Y;
                        vertices[idx + 5] = normal.Z;

                        vertices[idx + 6] = textCoord[k].X;
                        vertices[idx + 7] = textCoord[k].Y;

                        idx += 8;

                        pt.textCoord = textCoord[k];
                    }

                    current.Y += section.Y;
                }

                current.X += section.X;
            }
            
            return vertices;
        }
        
        public void CreateVerticesQuad(int size)
        {
            vertices = new float[size * size * 3 * 2 * 2 * 8];
            int idx = 0;

            List<float[]> textCoord = new List<float[]>();
            textCoord.Add(new []{0f, 0f}); //v0
            textCoord.Add(new []{0f, 1f}); //v1
            textCoord.Add(new []{1f, 1f}); //v2
            textCoord.Add(new []{1f, 0f}); //v3
            
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    Vertex v0 = points[i, j];
                    Vertex v1 = points[i, j + 1];
                    Vertex v2 = points[i + 1, j + 1];
                    Vertex v3 = points[i + 1, j];

                    List<Vertex> quadPlane = new List<Vertex>();
                    
                    quadPlane.Add(v0);
                    quadPlane.Add(v1);
                    quadPlane.Add(v2);
                    quadPlane.Add(v3);

                    for (var k = 0; k < quadPlane.Count; k++)
                    {
                        var pt = quadPlane[k];
                        //point position
                        vertices[idx] = pt.x;
                        vertices[idx + 1] = pt.y;
                        vertices[idx + 2] = pt.z;

                        //normal
                        //var normal = normalsVertex[pt];
                        var normal = pt.normal;
                        vertices[idx + 3] = normal.X;
                        vertices[idx + 4] = normal.Y;
                        vertices[idx + 5] = normal.Z;

                        //todo fix texture
                        vertices[idx + 6] = textCoord[k][0];
                        vertices[idx + 7] = textCoord[k][1];

                        idx += 8;
                    }
                }
            }
            
            //Console.WriteLine("Size " + size + " Idx " + idx);
        }

        public float[] GetVertices()
        {
            vertices = CreateVerticesTri(points);
            //CreateVerticesTriTexture(points.GetLength(0) - 1, new Vector2(0.5f, 0.5f), Vector2.One);
            
            return vertices.ToArray();
        }
        
        private Vertex BezierFormula(float u, float v)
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
            
            return (Vertex)res;
        }
        
        private static void CalculateNormals(Vertex[,] points)
        {
            var normals = new Dictionary<Vertex, List<Vector3>>();
            var normalsVertex = new Dictionary<Vertex, Vector3>();
            
            foreach (var v in points)
            {
                if (v == null)
                {
                    continue;
                }
                
                normals.TryAdd(v, new List<Vector3>());
            }

            int n = points.GetLength(0);
            int m = points.GetLength(1);
            
            for (var i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < m - 1; j++)
                {
                    Vertex a = points[i, j];
                    Vertex b = points[i, j + 1];
                    Vertex c = points[i + 1, j + 1];
                    Vertex d = points[i + 1, j];

                    if (a == null || b == null || c == null || d == null)
                    {
                        continue;
                    }
                
                    var dir1 = Vector3.Cross((Vector3)(a - b), (Vector3)(c - b));
                    var norm1 = Vector3.Normalize(dir1);
                
                    var dir2 = Vector3.Cross((Vector3)(c - d), (Vector3)(a - d));
                    var norm2 = Vector3.Normalize(dir2);

                    var norm = (norm1 + norm2) / 2.0f;

                    List<Vertex> vs = new List<Vertex>();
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

            foreach (var pair in normals)
            {
                Vector3 sum = Vector3.Zero;
                
                foreach (var v in pair.Value)
                {
                    sum += v;
                }

                Vector3 avg = sum / pair.Value.Count;
                normalsVertex.Add(pair.Key, avg);
                
                pair.Key.AddNormal(avg);
            }
        }

        public void EuclidShift(float n, float m, float k)
        {
            foreach (var vertex in basis)
            {
                vertex.EuclidShift(n, m, k);
            }
        }

        public void EuclidRotate(float angleX, float angleY, float angleZ)
        {
            foreach (var vertex in basis)
            {
                vertex.EuclidRotate(angleX, angleY, angleZ);
            }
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
                    Vertex v0 = points[i, j];
                    Vertex v1 = points[i, j + 1];
                    Vertex v2 = points[i + 1, j + 1];
                    Vertex v3 = points[i + 1, j];
                    
                    //GL.Color4(colors[Model.colorIdx % colors.Count]);
                    //Model.colorIdx++;
                    GL.Color4(Color.IndianRed);

                    Vector3 avgNormal = (v0.normal + v1.normal)
                                  + (v2.normal + v3.normal)
                                  / 4f;

                    Matrix4 matrix4 = new Matrix4();
                    matrix4.Column0 = new Vector4(v0.x, v0.y, v0.z, v0.w);
                    matrix4.Column1 = new Vector4(v1.x, v1.y, v1.z, v1.w);
                    matrix4.Column2 = new Vector4(v2.x, v2.y, v2.z, v2.w);
                    matrix4.Column3 = new Vector4(v3.x, v3.y, v3.z, v3.w);
                    
                    GL.Normal3(avgNormal);
                    
                    GL.Vertex3(v0.x, v0.y, v0.z);
                    GL.Vertex3(v1.x, v1.y, v1.z);
                    GL.Vertex3(v2.x, v2.y, v2.z);
                    GL.Vertex3(v3.x, v3.y, v3.z);
                }
            }

            GL.End();
        }

        public void DrawNormals()
        {
            GL.Begin(PrimitiveType.Lines);
            GL.Color4(Color4.LightCoral);

            float length = 1f;

            foreach (var pair in points)
            {
                var v = pair;
                var n = pair.normal;
                
                //second point of our line representing the normal direction
                var v2x = v.x + n.X * length;
                var v2y = v.y + n.Y * length;
                var v2z = v.z + n.Z * length;
                
                GL.Vertex3(v.x, v.y, v.z);
                GL.Vertex3(v2x, v2y, v2z);
            }

            GL.End();
        }

        private void DrawPoints()
        {
            GL.Begin(PrimitiveType.Points);
            GL.Color4(Color4.Magenta);
            
            foreach (var pt in points)
            {
                GL.Vertex3(pt.x, pt.y, pt.z);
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

        public BezierPortion Copy()
        {
            Vertex[,] copyBasis = new Vertex[rank, rank];

            for (int i = 0; i < rank; i++)
            {
                for (int j = 0; j < rank; j++)
                {
                    copyBasis[i, j] = basis[i, j].Copy();
                }
            }
            
            return new BezierPortion(copyBasis);
        }
    }
}