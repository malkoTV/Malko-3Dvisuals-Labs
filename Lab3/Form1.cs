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
        private static string projectDirectory;
        
        //cube example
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
        
        private float[] verticesCube =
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

        private int VBO;
        private int VAO;

        private Matrix4 projection;
        private Matrix4 lookat;
        private Vector3 eye = Vector3.One * 20;

        private Vector3 lightPos = new Vector3(7.0f, 0.0f, 7.0f);
        private Color4 modelColor;
        
        private Shader lightingShader;

        private Texture diffuseMap;
        private Texture specularMap;
        private Texture diffuseMap1;
        private Texture specularMap1;

        private Axes axes;
        private Model model;

        public Form1()
        {
            InitializeComponent();
            InitializeModels();
            FieldDefaults();
        }

        private void FieldDefaults()
        {
            projectDirectory = Directory.GetParent(Environment.CurrentDirectory)
                .Parent.Parent.FullName;
            
            lookat = Matrix4.LookAt(
                eye.X, eye.Y, eye.Z, 
                0, 0, 0, 
                0, 0, 1);
        }

        private void InitializeModels()
        {
            BezierPortion.Initialize();

            axes = new Axes();
            
            Vertex[,] verticesA = new Vertex[3, 3];

            verticesA[0, 0] = new Vertex(0.0f, 0.0f, 5.0f); // a00
            verticesA[0, 1] = new Vertex(0.0f, 4.0f, 5.0f); // a01
            verticesA[0, 2] = new Vertex(0.0f, 4.0f, 0.0f); // a02

            verticesA[1, 0] = new Vertex(3.5f, 0.0f, 7.0f); // a10
            verticesA[1, 1] = new Vertex(3.5f, 6.5f, 7.0f); // a11
            verticesA[1, 2] = new Vertex(3.5f, 5.0f, 0.0f); // a12

            verticesA[2, 0] = new Vertex(4.0f, 0.0f, 3.5f); // a20
            verticesA[2, 1] = new Vertex(4.0f, 2.5f, 3.5f); // a21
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
            
            model.EuclidRotate(0, 0, -90);
            
            vertices = model.GetVertices();
        }

        private void InitializeBindings()
        {
            VBO = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, VBO);
            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), 
                vertices, BufferUsageHint.StaticDraw);
            
            VAO = GL.GenVertexArray();
            GL.BindVertexArray(VAO);

            var positionLocation = lightingShader.GetAttribLocation("aPos");
            GL.EnableVertexAttribArray(positionLocation);
            GL.VertexAttribPointer(positionLocation, 3, VertexAttribPointerType.Float, 
                false, 8 * sizeof(float), 0);

            var normalLocation = lightingShader.GetAttribLocation("aNormal");
            GL.EnableVertexAttribArray(normalLocation);
            GL.VertexAttribPointer(normalLocation, 3, VertexAttribPointerType.Float, 
                false, 8 * sizeof(float), 3 * sizeof(float));

            var texCoordLocation = lightingShader.GetAttribLocation("aTexCoords");
            GL.EnableVertexAttribArray(texCoordLocation);
            GL.VertexAttribPointer(texCoordLocation, 2, VertexAttribPointerType.Float, 
                false, 8 * sizeof(float), 6 * sizeof(float));
        }

        private void LoadShaders()
        {
            string vertPath = projectDirectory + "/Shaders/shader.vert";
            string lightingFragPath = projectDirectory + "/Shaders/lighting.frag";
            lightingShader = new Shader(vertPath, lightingFragPath);

            diffuseMap = Texture.LoadFromFile(projectDirectory + "/Resources/Plain.jpg");
            specularMap = Texture.LoadFromFile(projectDirectory + "/Resources/Plain.jpg");

            diffuseMap1 = Texture.LoadFromFile(projectDirectory + "/Resources/container2.png");
            specularMap1 = Texture.LoadFromFile(projectDirectory + "/Resources/container2_specular.png");

            //diffuseMap1 = Texture.LoadFromFile(projectDirectory + "/Resources/wood.jpg");
            //specularMap1 = Texture.LoadFromFile(projectDirectory + "/Resources/Plain.jpg");
            
            lightingShader.SetMatrix4("view", lookat);
            lightingShader.SetMatrix4("projection", projection);
            lightingShader.SetVector3("viewPos", eye);

            lightingShader.SetInt("material.diffuse", 0);
            lightingShader.SetInt("material.specular", 1);
            lightingShader.SetVector3("material.specular", new Vector3(0.8f, 0.8f, 0.8f));
            lightingShader.SetFloat("material.shininess", 32.0f); 
            lightingShader.SetVector3("material.color", 
                new Vector3(modelColor.R, modelColor.G, modelColor.B));

            lightingShader.SetVector3("light.position", lightPos);
            lightingShader.SetVector3("light.color", new Vector3(1.0f, 1.0f, 1.0f));
            lightingShader.SetFloat("light.constant", 1.0f);
            lightingShader.SetFloat("light.linear", 0.09f);
            lightingShader.SetFloat("light.quadratic", 0.032f);
            lightingShader.SetVector3("light.ambient", new Vector3(0.9f));
            lightingShader.SetVector3("light.diffuse", new Vector3(0.9f));
            lightingShader.SetVector3("light.specular", new Vector3(0.9f));
            
            //create a model current center position (0, 0, 0)
            Vector3 pos = Vector3.Zero;
            Matrix4 modelM = Matrix4.CreateTranslation(pos);
            lightingShader.SetMatrix4("model", modelM);
        }
        
        private void Render()
        {
            glControl.MakeCurrent();

            GL.ClearColor(Color4.MidnightBlue);
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
            
            //added texture
            {
                vertices = model.GetFraction(0.3f);

                InitializeBindings();

                diffuseMap1.Use(TextureUnit.Texture0);
                specularMap1.Use(TextureUnit.Texture1);

                lightingShader.Use();

                // Draw the model - can actually cut the length with first
                GL.DrawArrays(PrimitiveType.Triangles, 0, vertices.Length / 8);
                //GL.DrawArrays(PrimitiveType.Quads, 0, vertices.Length / 8);
            }
            
            //drawing the main portion
            {
                vertices = model.GetVertices();

                InitializeBindings();

                diffuseMap.Use(TextureUnit.Texture0);
                specularMap.Use(TextureUnit.Texture1);

                lightingShader.Use();

                // Draw the model
                GL.DrawArrays(PrimitiveType.Triangles, 0, vertices.Length / 8);
                //GL.DrawArrays(PrimitiveType.Quads, 0, vertices.Length / 8);*/
            }

            axes.Draw();

            glControl.SwapBuffers();
        }

        private void AddTexture()
        {
            
        }

        #region GlControl Methods

        private void glControl_Load(object? sender, EventArgs e)
        {
            // Make sure that when the GLControl is resized or needs to be painted,
            // we update our projection matrix or re-render its contents, respectively.
            glControl.Resize += glControl_Resize;
            glControl.Paint += glControl_Paint;
            glControl.Leave += glControl_Leave;

            // Ensure that the viewport and projection matrix are set correctly initially.
            glControl_Resize(glControl, EventArgs.Empty);

            GL.Enable(EnableCap.DepthTest);
            
            LoadShaders();
            InitializeBindings();
        }

        private void glControl_Resize(object? sender, EventArgs e)
        {
            glControl.MakeCurrent();

            if (glControl.ClientSize.Height == 0)
                glControl.ClientSize = new System.Drawing.Size(glControl.ClientSize.Width, 1);

            GL.LoadIdentity();
            
            GL.Viewport(0, 0, glControl.ClientSize.Width, glControl.ClientSize.Height);

            float scale = 20.0f;
            float ratio = Math.Max(glControl.ClientSize.Width, 1) / (float)Math.Max(glControl.ClientSize.Height, 1);
            projection = Matrix4.CreateOrthographic(ratio * scale, 1.0f * scale, 0.1f, 1000.0f);
            
            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadMatrix(ref projection);
            
            glControl.SwapBuffers();
        }
        
        private void glControl_Paint(object sender, PaintEventArgs e)
        {
            Render();
        }
        
        private void glControl_Leave(object sender, EventArgs e)
        {
            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
            GL.DeleteBuffer(VBO);
            GL.DeleteProgram(lightingShader.Handle);
        }

        #endregion

        #region Buttons
        
        private void drawButton_Click(object sender, EventArgs e)
        {
            checkBox1.Checked = false;
            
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
            
            Render();
        }

        private void OnPlanesCountChanged(object? sender, EventArgs e)
        {
            model.UpdatePlanes((int) dP.Value);
            checkBox1.Checked = false;
            Render();
        }
        
        private void OnNormalsChanged(object? sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                Render();
                model.DrawNormals();
            }
            
            glControl.SwapBuffers();
        }
        
        #endregion
    }
}