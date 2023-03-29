using System;
using System.Collections.Generic;
using OpenTK.Mathematics;

namespace GraphicsLibrary
{
    public class FractionalRationalCurve
    {
        private Vector3 A;
        private Vector3 B;
        private Vector3 C;
        private Vector3 D;
        
        private float wA;
        private float wB;
        private float wC;
        private float wD;

        public FractionalRationalCurve(Vector3 a, Vector3 b, Vector3 c, Vector3 d,
            float wa, float wb, float wc, float wd)
        {
            A = a;
            B = b;
            C = c;
            D = d;

            wA = wa;
            wB = wb;
            wC = wc;
            wD = wd;
        }
        
        public Vector3 Formula(float u)
        {
            float I_u = 1 - u;
            float I_u2 = (float)Math.Pow(I_u, 2);
            float I_u3 = (float)Math.Pow(I_u, 3);
            float u2 = (float)Math.Pow(u, 2);
            float u3 = (float)Math.Pow(u, 3);
            
            return (A * wA * I_u3 + 3 * B * wB * u * I_u2 + 3 * C * wC * u2 * I_u + D * wD * u3)/
                    (wA * I_u3 + 3 * wB * u * I_u2 + 3 * wC * u2 * I_u + wD * u3);
        }

        public Vector3[] CreateCurve(float eps)
        {
            List<Vector3> points = new List<Vector3>();
            
            for (float u = 0f; u < 1 + eps; u += eps)
            {
                points.Add(Formula(u));
            }

            return points.ToArray();
        }
    }
}