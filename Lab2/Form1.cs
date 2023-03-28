using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using GraphicsLibrary;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using TextureUnit = OpenTK.Graphics.OpenGL4.TextureUnit;

namespace Malko_3Dvisuals_Labs
{
    public partial class Form1 : Form
    {
        private float[] vertices =
        {
            // Positions          Normals              Texture coords
            -0.5f, -0.5f, -0.5f,  0.0f,  0.0f, -1.0f,  0.0f, 0.0f,
             0.5f, -0.5f, -0.5f,  0.0f,  0.0f, -1.0f,  1.0f, 0.0f,
             0.5f,  0.5f, -0.5f,  0.0f,  0.0f, -1.0f,  1.0f, 1.0f,
             0.5f,  0.5f, -0.5f,  0.0f,  0.0f, -1.0f,  1.0f, 1.0f,
            -0.5f,  0.5f, -0.5f,  0.0f,  0.0f, -1.0f,  0.0f, 1.0f,
            -0.5f, -0.5f, -0.5f,  0.0f,  0.0f, -1.0f,  0.0f, 0.0f,

            -0.5f, -0.5f,  0.5f,  0.0f,  0.0f,  1.0f,  0.0f, 0.0f,
             0.5f, -0.5f,  0.5f,  0.0f,  0.0f,  1.0f,  1.0f, 0.0f,
             0.5f,  0.5f,  0.5f,  0.0f,  0.0f,  1.0f,  1.0f, 1.0f,
             0.5f,  0.5f,  0.5f,  0.0f,  0.0f,  1.0f,  1.0f, 1.0f,
            -0.5f,  0.5f,  0.5f,  0.0f,  0.0f,  1.0f,  0.0f, 1.0f,
            -0.5f, -0.5f,  0.5f,  0.0f,  0.0f,  1.0f,  0.0f, 0.0f,

            -0.5f,  0.5f,  0.5f, -1.0f,  0.0f,  0.0f,  1.0f, 0.0f,
            -0.5f,  0.5f, -0.5f, -1.0f,  0.0f,  0.0f,  1.0f, 1.0f,
            -0.5f, -0.5f, -0.5f, -1.0f,  0.0f,  0.0f,  0.0f, 1.0f,
            -0.5f, -0.5f, -0.5f, -1.0f,  0.0f,  0.0f,  0.0f, 1.0f,
            -0.5f, -0.5f,  0.5f, -1.0f,  0.0f,  0.0f,  0.0f, 0.0f,
            -0.5f,  0.5f,  0.5f, -1.0f,  0.0f,  0.0f,  1.0f, 0.0f,

             0.5f,  0.5f,  0.5f,  1.0f,  0.0f,  0.0f,  1.0f, 0.0f,
             0.5f,  0.5f, -0.5f,  1.0f,  0.0f,  0.0f,  1.0f, 1.0f,
             0.5f, -0.5f, -0.5f,  1.0f,  0.0f,  0.0f,  0.0f, 1.0f,
             0.5f, -0.5f, -0.5f,  1.0f,  0.0f,  0.0f,  0.0f, 1.0f,
             0.5f, -0.5f,  0.5f,  1.0f,  0.0f,  0.0f,  0.0f, 0.0f,
             0.5f,  0.5f,  0.5f,  1.0f,  0.0f,  0.0f,  1.0f, 0.0f,

            -0.5f, -0.5f, -0.5f,  0.0f, -1.0f,  0.0f,  0.0f, 1.0f,
             0.5f, -0.5f, -0.5f,  0.0f, -1.0f,  0.0f,  1.0f, 1.0f,
             0.5f, -0.5f,  0.5f,  0.0f, -1.0f,  0.0f,  1.0f, 0.0f,
             0.5f, -0.5f,  0.5f,  0.0f, -1.0f,  0.0f,  1.0f, 0.0f,
            -0.5f, -0.5f,  0.5f,  0.0f, -1.0f,  0.0f,  0.0f, 0.0f,
            -0.5f, -0.5f, -0.5f,  0.0f, -1.0f,  0.0f,  0.0f, 1.0f,

            -0.5f,  0.5f, -0.5f,  0.0f,  1.0f,  0.0f,  0.0f, 1.0f,
             0.5f,  0.5f, -0.5f,  0.0f,  1.0f,  0.0f,  1.0f, 1.0f,
             0.5f,  0.5f,  0.5f,  0.0f,  1.0f,  0.0f,  1.0f, 0.0f,
             0.5f,  0.5f,  0.5f,  0.0f,  1.0f,  0.0f,  1.0f, 0.0f,
            -0.5f,  0.5f,  0.5f,  0.0f,  1.0f,  0.0f,  0.0f, 0.0f,
            -0.5f,  0.5f, -0.5f,  0.0f,  1.0f,  0.0f,  0.0f, 1.0f
        };

        // We draw multiple different cubes and it helps to store all
        // their positions in an array for later when we want to draw them
        private readonly Vector3[] cubePositions =
        {
            new Vector3(0.0f, 0.0f, 0.0f)
        };

        private Vector3 _lightPos = new Vector3(7.0f, 0.0f, 7.0f);
        private Color4 modelColor;

        private int _vertexBufferObject;
        private int _vaoModel;
        
        private int _vaoLamp;

        private Shader _lampShader;
        private Shader _lightingShader;

        private Texture _diffuseMap;
        private Texture _specularMap;

        //private Camera _camera;
        private Matrix4 projection;
        private Matrix4 lookat;
        private Vector3 eye;

        private Axes axes;
        private Model model;
        //private Mesh mesh;

        public Form1()
        {
            InitializeComponent();
            InitializeModels();
        }

        private void InitializeModels()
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
            verticesA[2, 1] = new Vertex(4.0f, 2.5f, 3.0f); // a21
            verticesA[2, 2] = new Vertex(4.0f, 2.5f, 0.0f); // a22

            BezierPortion a = new BezierPortion(verticesA);

            Vertex[,] verticesA1 = new Vertex[3, 3];
            
            verticesA1[0, 0] = new Vertex(0.0f, -4.0f, 0.0f); // a02
            verticesA1[0, 1] = new Vertex(0.0f, -4.0f, 4.0f); // a01
            verticesA1[0, 2] = verticesA[0, 0]; // a00

            verticesA1[1, 0] = new Vertex(3.5f, -5.0f, 0.0f); // a12
            verticesA1[1, 1] = new Vertex(3.5f, -6.5f, 6.5f); // a11
            verticesA1[1, 2] = verticesA[1, 0]; // a10

            verticesA1[2, 0] = new Vertex(4.0f, -2.5f, 0.0f); // a22
            verticesA1[2, 1] = new Vertex(4.0f, -2.5f, 3.0f); // a21
            verticesA1[2, 2] = verticesA[2, 0]; // a20

            BezierPortion a1 = new BezierPortion(verticesA1);
            
            Mesh meshA = new Mesh(a, a1);
            
            Vertex[,] verticesB = new Vertex[3, 3];

            verticesB[0, 0] = verticesA[2, 0].Copy(); // b00
            verticesB[0, 1] = verticesA[2, 1].Copy(); // b01
            verticesB[0, 2] = verticesA[2, 2].Copy(); // b02

            verticesB[1, 0] = new Vertex(10.0f, 0.0f, 2.0f);// b10
            verticesB[1, 1] = new Vertex(10.0f, 2.0f, 2.0f);// b11
            verticesB[1, 2] = new Vertex(10.0f, 1.5f, 0.0f);// b12

            verticesB[2, 0] = new Vertex(11.0f, 0.0f, 0.0f);// b20
            verticesB[2, 1] = new Vertex(11.0f, 0.01f, 0.01f);// b21
            verticesB[2, 2] = new Vertex(11.0f, 0.02f, 0.02f); // b22

            BezierPortion b = new BezierPortion(verticesB);
            
            Vertex[,] verticesB1 = new Vertex[3, 3];

            verticesB1[0, 0] = verticesA1[2, 0].Copy(); // b00
            verticesB1[0, 1] = verticesA1[2, 1].Copy(); // b01
            verticesB1[0, 2] = verticesA1[2, 2].Copy(); // b02

            verticesB1[1, 0] = new Vertex(10.0f, -1.5f, 0.0f);// b12
            verticesB1[1, 1] = new Vertex(10.0f, -2.0f, 2.0f);// b11
            verticesB1[1, 2] = new Vertex(10.0f, 0.0f, 2.0f); // b10

            verticesB1[2, 0] = new Vertex(11.0f, -0.02f, 0.02f); // b22
            verticesB1[2, 1] = new Vertex(11.0f, -0.01f, 0.01f);// b21
            verticesB1[2, 2] = new Vertex(11.0f, 0.0f, 0.0f); // b20
            
            BezierPortion b1 = new BezierPortion(verticesB1);

            //Mesh meshB = new Mesh(b);
            Mesh meshB = new Mesh(b, b1);

            model = new Model();
            model.AddMesh(meshA);
            model.AddMesh(meshB);
            
            model.UpdatePlanes(2);
            modelColor = Color4.LightBlue;
            
            vertices = model.GetVertices();
        }

        private void glControl_Load(object? sender, EventArgs e)
        {
            // Make sure that when the GLControl is resized or needs to be painted,
            // we update our projection matrix or re-render its contents, respectively.
            glControl.Resize += glControl_Resize;
            glControl.Paint += glControl_Paint;
            glControl.Leave += glControl_Leave;

            // Ensure that the viewport and projection matrix are set correctly initially.
            glControl_Resize(glControl, EventArgs.Empty);

            GL.ClearColor(0.2f, 0.3f, 0.3f, 1.0f);

            GL.Enable(EnableCap.DepthTest);
            GL.Enable(EnableCap.AutoNormal);
            //GL.ShadeModel(ShadingModel.Smooth);

            _vertexBufferObject = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, _vertexBufferObject);
            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), 
                vertices, BufferUsageHint.StaticDraw);
            
            string projectDirectory = Directory.GetParent(Environment.CurrentDirectory)
                .Parent.Parent.FullName;
            string vertPath = projectDirectory + "/Shaders/shader.vert";
            string lightingFragPath = projectDirectory + "/Shaders/lighting.frag";
            string fragPath = projectDirectory + "/Shaders/shader.frag";
            _lightingShader = new Shader(vertPath, lightingFragPath);
            _lampShader = new Shader(vertPath, fragPath);
            
            {
                _vaoModel = GL.GenVertexArray();
                GL.BindVertexArray(_vaoModel);

                var positionLocation = _lightingShader.GetAttribLocation("aPos");
                GL.EnableVertexAttribArray(positionLocation);
                GL.VertexAttribPointer(positionLocation, 3, VertexAttribPointerType.Float, 
                    false, 8 * sizeof(float), 0);

                var normalLocation = _lightingShader.GetAttribLocation("aNormal");
                GL.EnableVertexAttribArray(normalLocation);
                GL.VertexAttribPointer(normalLocation, 3, VertexAttribPointerType.Float, 
                    false, 8 * sizeof(float), 3 * sizeof(float));

                var texCoordLocation = _lightingShader.GetAttribLocation("aTexCoords");
                GL.EnableVertexAttribArray(texCoordLocation);
                GL.VertexAttribPointer(texCoordLocation, 2, VertexAttribPointerType.Float, 
                    false, 8 * sizeof(float), 6 * sizeof(float));
            }

            {
                _vaoLamp = GL.GenVertexArray();
                GL.BindVertexArray(_vaoLamp);

                var positionLocation = _lampShader.GetAttribLocation("aPos");
                GL.EnableVertexAttribArray(positionLocation);
                GL.VertexAttribPointer(positionLocation, 3, VertexAttribPointerType.Float, 
                    false, 8 * sizeof(float), 0);
            }

            _diffuseMap = Texture.LoadFromFile(projectDirectory + "/Resources/Plain.jpg");
            _specularMap = Texture.LoadFromFile(projectDirectory + "/Resources/Plain.jpg");
            //_diffuseMap = Texture.LoadFromFile(projectDirectory + "/Resources/container2.png");
            //_specularMap = Texture.LoadFromFile(projectDirectory + "/Resources/container2_specular.png");

            eye = Vector3.One * 5;
            lookat = Matrix4.LookAt(eye.X, eye.Y, eye.Z, 0, 0, 0, 0, 0, 1);

            //_camera = new Camera(Vector3.UnitZ * 3, Size.Width / (float)Size.Height);
        }

        private void glControl_Resize(object? sender, EventArgs e)
        {
            glControl.MakeCurrent();

            if (glControl.ClientSize.Height == 0)
                glControl.ClientSize = new System.Drawing.Size(glControl.ClientSize.Width, 1);

            GL.LoadIdentity();
            
            GL.Viewport(0, 0, glControl.ClientSize.Width, glControl.ClientSize.Height);

            float ratio = Math.Max(glControl.ClientSize.Width, 1) / (float)Math.Max(glControl.ClientSize.Height, 1);

            float scale = 20.0f;
            projection = Matrix4.CreateOrthographic(ratio * scale, 1.0f * scale, 0.1f, 1000.0f);
            //Matrix4 projection = Matrix4.CreateOrthographicOffCenter(0.0f, aspect_ratio * 10, 0.0f, 10.0f, 0.1f, 10.0f);
            //Matrix4 projection = Matrix4.CreatePerspectiveFieldOfView(MathHelper.PiOver4, aspect_ratio, 1, 64);
            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadMatrix(ref projection);
            
            //_camera.AspectRatio = Size.Width / (float)Size.Height;
            
            glControl.SwapBuffers();
            glControl.Invalidate();
        }
        
        private void glControl_Paint(object sender, PaintEventArgs e)
        {
            Render();
        }
        private void glControl_Leave(object sender, EventArgs e)
        {
            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
            GL.DeleteBuffer(_vertexBufferObject);
            GL.DeleteProgram(_lightingShader.Handle);
            GL.DeleteProgram(_lampShader.Handle);
        }
        
        private void Render()
        {
            glControl.MakeCurrent();

            GL.ClearColor(Color4.MidnightBlue);

            GL.Enable(EnableCap.DepthTest);
            GL.DepthFunc(DepthFunction.Less);
            GL.Enable(EnableCap.ColorMaterial);

            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadMatrix(ref lookat);

            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
            
            GL.BindVertexArray(_vaoModel);
            _diffuseMap.Use(TextureUnit.Texture0);
            _specularMap.Use(TextureUnit.Texture1);
            
            _lightingShader.Use();

            //_lightingShader.SetMatrix4("view", _camera.GetViewMatrix());
            //_lightingShader.SetMatrix4("projection", _camera.GetProjectionMatrix());
            _lightingShader.SetMatrix4("view", lookat);
            _lightingShader.SetMatrix4("projection", projection);

            //_lightingShader.SetVector3("viewPos", Vector3.One);
            _lightingShader.SetVector3("viewPos", eye);
            //_lightingShader.SetVector3("viewPos", _camera.Position);

            _lightingShader.SetInt("material.diffuse", 0);
            _lightingShader.SetInt("material.specular", 1);
            _lightingShader.SetVector3("material.specular", new Vector3(0.8f, 0.8f, 0.8f));
            _lightingShader.SetFloat("material.shininess", 32.0f); 
            _lightingShader.SetVector3("material.color", 
                new Vector3(modelColor.R, modelColor.G, modelColor.B));

            _lightingShader.SetVector3("light.position", _lightPos);
            _lightingShader.SetVector3("light.color", new Vector3(1.0f, 1.0f, 1.0f));
            _lightingShader.SetFloat("light.constant", 1.0f);
            _lightingShader.SetFloat("light.linear", 0.09f);
            _lightingShader.SetFloat("light.quadratic", 0.032f);
            _lightingShader.SetVector3("light.ambient", new Vector3(0.7f));
            _lightingShader.SetVector3("light.diffuse", new Vector3(0.8f));
            _lightingShader.SetVector3("light.specular", new Vector3(0.5f));
            
            float angle = -20.0f;
            var lightAxis = new Vector3(1f, 0f, 0f);
            
            // We want to draw all the cubes at their respective positions
            for (int i = 0; i < cubePositions.Length; i += 8)
            {
                // First we create a model from an identity matrix
                // Then we translate said matrix by the cube position
                //Vector3 pos = new Vector3(vertices[i], vertices[i + 1], vertices[i + 2]);
                Vector3 pos = cubePositions[i];
                Matrix4 model = Matrix4.CreateTranslation(pos);
                // We then calculate the angle and rotate the model around an axis
                //model = model * Matrix4.CreateFromAxisAngle(lightAxis, angle);
                // Remember to set the model at last so it can be used by opentk
                _lightingShader.SetMatrix4("model", model);
            }

            // At last we draw all our cubes
            GL.DrawArrays(PrimitiveType.Triangles, 0, vertices.Length / 8);
            //GL.DrawArrays(PrimitiveType.Quads, 0, vertices.Length / 8);
            
            //todo this is how to draw another object
            //GL.BindVertexArray(_vaoLamp);
            
            //GL.DrawArrays(PrimitiveType.Triangles, 0, 36);
            //GL.DrawArrays(PrimitiveType.Quads, 0, 36);
            
            axes.Draw();

            glControl.SwapBuffers();
            //glControl.Invalidate();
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
            
            vertices = model.GetVertices(); 

            glControl_Load(null, EventArgs.Empty);
            
            Render();
        }

        private void OnPlanesCountChanged(object? sender, EventArgs e)
        {
            model.UpdatePlanes((int) dP.Value);
            vertices = model.GetVertices(); 

            glControl_Load(null, EventArgs.Empty);
            
            Render();
        }
        
        private void OnNormalsChanged(object? sender, EventArgs e)
        {
            var normals = checkBox1.Checked;
            model.Draw(normals, false);
            glControl.SwapBuffers();
        }
    }
}