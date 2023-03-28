using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using GraphicsLibrary;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

namespace Malko_3Dvisuals_Labs
{
    public partial class Form1 : Form
    {
        private Timer _timer = null!;
        private float _angle = 0.0f;

        private Axes axes;
        private Model model;
        private bool normals = false;

        public Form1()
        {
            InitializeComponent();
            Initialize();
        }

        private void Initialize()
        {
            BezierPortion.Initialize();

            axes = new Axes();

            Vertex[,] verticesA = new Vertex[3, 3];

            verticesA[0, 0] = new Vertex(0.0f, 0.0f, 5.0f); // a00
            verticesA[0, 1] = new Vertex(0.0f, 4.0f, 4.0f); // a01
            verticesA[0, 2] = new Vertex(0.0f, 4.0f, 0.0f); // a02

            verticesA[1, 0] = new Vertex(3.5f, 0.0f, 7.0f); // a10
            verticesA[1, 1] = new Vertex(3.5f, 6.5f, 6.5f); // a11
            verticesA[1, 2] = new Vertex(3.5f, 5.0f, 0.0f); // a12

            verticesA[2, 0] = new Vertex(4.0f, 0.0f, 3.5f); // a20
            verticesA[2, 1] = new Vertex(4.0f, 2.5f, 2.5f); // a21
            verticesA[2, 2] = new Vertex(4.0f, 2.5f, 0.0f); // a22

            BezierPortion meshA = new BezierPortion(verticesA);
            BezierPortion meshA1 = meshA.Copy();
            meshA1.Mirror(new Vector3(0, 1, 0));

            Vertex[,] verticesB = new Vertex[3, 3];

            verticesB[0, 0] = verticesA[2, 0].Copy(); // b00
            verticesB[0, 1] = verticesA[2, 1].Copy(); // b01
            verticesB[0, 2] = verticesA[2, 2].Copy(); // b02

            verticesB[1, 0] = new Vertex(10.5f, 0.0f, 2.0f);// b10
            verticesB[1, 1] = new Vertex(10.0f, 2.0f, 2.0f);// b11
            verticesB[1, 2] = new Vertex(10.0f, 1.5f, 0.0f);// b12

            verticesB[2, 0] = new Vertex(11.0f, 0.0f, 0.0f);// b20
            verticesB[2, 1] = new Vertex(11.0f, 0.01f, 0.01f);// b21
            verticesB[2, 2] = new Vertex(11.0f, 0.02f, 0.02f); // b22

            BezierPortion meshB = new BezierPortion(verticesB);
            BezierPortion meshB1 = meshB.Copy();
            meshB1.Mirror(new Vector3(0, 1, 0));

            model = new Model();
            model.AddPortion(meshA);
            model.AddPortion(meshA1);
            model.AddPortion(meshB);
            model.AddPortion(meshB1);
        }

        private void glControl_Load(object? sender, EventArgs e)
        {
            // Make sure that when the GLControl is resized or needs to be painted,
            // we update our projection matrix or re-render its contents, respectively.
            glControl.Resize += glControl_Resize;
            glControl.Paint += glControl_Paint;

            // Redraw the screen every 1/20 of a second.
            _timer = new Timer();
            _timer.Tick += (sender, e) =>
            {
                _angle += 0.5f;
                Render();
            };
            _timer.Interval = 50;   // 1000 ms per sec / 50 ms per frame = 20 FPS
            _timer.Start();

            // Ensure that the viewport and projection matrix are set correctly initially.
            glControl_Resize(glControl, EventArgs.Empty);
            
            Lighting();
        }

        private void glControl_Resize(object? sender, EventArgs e)
        {
            glControl.MakeCurrent();

            if (glControl.ClientSize.Height == 0)
                glControl.ClientSize = new System.Drawing.Size(glControl.ClientSize.Width, 1);

            GL.Viewport(0, 0, glControl.ClientSize.Width, glControl.ClientSize.Height);

            float ratio = Math.Max(glControl.ClientSize.Width, 1) / (float)Math.Max(glControl.ClientSize.Height, 1);

            float scale = 20.0f;
            Matrix4 projection = Matrix4.CreateOrthographic(ratio * scale, 1.0f * scale, 0.1f, 1000.0f);
            //Matrix4 projection = Matrix4.CreateOrthographicOffCenter(0.0f, aspect_ratio * 10, 0.0f, 10.0f, 0.1f, 10.0f);
            //Matrix4 projection = Matrix4.CreatePerspectiveFieldOfView(MathHelper.PiOver4, aspect_ratio, 1, 64);
            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadMatrix(ref projection);
        }
        
        private void glControl_Paint(object sender, PaintEventArgs e)
        {
            Render();
        }

        private void Lighting()
        {
            GL.Enable(EnableCap.Lighting);
            GL.Enable(EnableCap.ColorMaterial);
            
            GL.Light(LightName.Light0, LightParameter.Position, new []{20, 20, 30});
            GL.Light(LightName.Light0, LightParameter.Diffuse, new []{0.5f, 0.5f, 0.5f});
            GL.Light(LightName.Light0, LightParameter.Ambient, new []{0f, 0, 0.2f});
            
            GL.Enable(EnableCap.Light0);
        }
        
        private void Render()
        {
            glControl.MakeCurrent();

            GL.ClearColor(Color4.MidnightBlue);

            GL.Enable(EnableCap.DepthTest);
            GL.DepthFunc(DepthFunction.Less);
            
            Lighting();

            Matrix4 lookat = Matrix4.LookAt(5, 5, 5, 0, 0, 0, 0, 0, 1);
            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadMatrix(ref lookat);

            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
            
            axes.Draw();
            model.Draw(normals);

            glControl.SwapBuffers();
        }
        
        private void drawButton_Click(object sender, EventArgs e)
        {
            float n = (float) dX.Value;
            float m = (float) dY.Value;
            float k = (float) dZ.Value;

            float aX = (float) rX.Value;
            float aY = (float) rY.Value;
            float aZ = (float) rZ.Value;
            
            model.EuclidShift(n, m, k);
            model.EuclidRotate(aX, aY, aZ);

            dX.Value = 0;
            dY.Value = 0;
            dZ.Value = 0;
            
            rX.Value = 0;
            rY.Value = 0;
            rZ.Value = 0;
        }

        private void OnPlanesCountChanged(object? sender, EventArgs e)
        {
            model.UpdatePlanes((int) dP.Value);
        }
        
        private void OnNormalsChanged(object? sender, EventArgs e)
        {
            normals = checkBox1.Checked;
        }
    }
}