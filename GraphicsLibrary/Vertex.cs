using System;
using System.Collections.Generic;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

namespace GraphicsLibrary
{
    public class Vertex
    {
        private float[] coordinates = new float[4];
        public Color4 color;
        public Vector3 normal = Vector3.Zero;
        public Vector2 textCoord;
        public List<BezierPortion> meshes = new List<BezierPortion>();

        public float x
        {
            get => coordinates[0];
            set => coordinates[0] = value;
        }
        
        public float y 
        {
            get => coordinates[1];
            set => coordinates[1] = value;
        }
        
        public float z 
        {
            get => coordinates[2];
            set => coordinates[2] = value;
        }
        
        public float w
        {
            get => coordinates[3];
            set => coordinates[3] = value;
        }

        #region Constructors

        public Vertex()
        {
            x = 0;
            y = 0;
            z = 0;
            
            w = 1;

            color = Color4.White;
        }

        public Vertex(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;

            color = Color4.White;
        }

        public Vertex(float x, float y, float z, float w)
        {
            this.x = x;
            this.y = y;
            this.z = z;

            this.w = w;

            color = Color4.White;
        }

        public Vertex(float x, float y, float z, Color4 color)
        {
            this.x = x;
            this.y = y;
            this.z = z;

            this.color = color;
        }

        public Vertex(float x, float y, float z, float w, Color4 color)
        {
            this.x = x;
            this.y = y;
            this.z = z;

            this.w = w;

            this.color = color;
        }

        #endregion

        public void EuclidShift(float n, float m, float k)
        {
            x += n;
            y += m;
            z += k;
        }

        public void EuclidRotate(float angleX, float angleY, float angleZ)
        {
            angleX = (float)Math.PI * angleX / 180f;
            angleY = (float)Math.PI * angleY / 180f;
            angleZ = (float)Math.PI * angleZ / 180f;
            
            Matrix4 rotationX = Matrix4.CreateRotationX(angleX);
            Matrix4 rotationY = Matrix4.CreateRotationY(angleY);
            Matrix4 rotationZ = Matrix4.CreateRotationZ(angleZ);

            Matrix4 coords = new Matrix4(
                new Vector4(x, 0, 0, 0),
                new Vector4(y, 0, 0, 0),
                new Vector4(z, 0, 0, 0),
                new Vector4(w, 0, 0, 0)
            );

            coords = Matrix4.Mult(rotationX, coords);
            coords = Matrix4.Mult(rotationY, coords);
            coords = Matrix4.Mult(rotationZ, coords);

            x = coords.M11;
            y = coords.M21;
            z = coords.M31;
            w = coords.M41;
            
            NormalizeByW();
        }

        public void AddNormal(Vector3 norm)
        {
            normal += norm;
            normal.Normalize();
        }
        
        private void NormalizeByW()
        {
            x /= (w == 0 ? 1 : w);
            y /= (w == 0 ? 1 : w);
            z /= (w == 0 ? 1 : w);
            w = 1;
        }

        public void Merge(Vertex other)
        {
            AddNormal(other.normal);
        }

        public static explicit operator Vertex(Vector3 a)
        {
            Vertex b = new Vertex();

            b.x = a.X;
            b.y = a.Y;
            b.z = a.Z;

            return b;
        }
        
        public static Vertex operator -(Vertex a, Vertex b) => 
            new Vertex(a.x - b.x, a.y - b.y, a.z - b.z);
        public static explicit operator Vector3(Vertex a)
        {
            Vector3 b = new Vector3();

            b.X = a.x;
            b.Y = a.y;
            b.Z = a.z;

            return b;
        }

        public Vertex Copy()
        {
            return new Vertex(x, y, z, color);
        }
    }
}