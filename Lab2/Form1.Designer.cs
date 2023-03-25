using System.Windows.Forms;
using OpenTK.WinForms;

namespace Malko_3Dvisuals_Labs
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            glControl = new GLControl();
            this.drawButton = new System.Windows.Forms.Button();
            this.el4 = new System.Windows.Forms.Label();
            this.dZ = new System.Windows.Forms.NumericUpDown();
            this.el3 = new System.Windows.Forms.Label();
            this.el2 = new System.Windows.Forms.Label();
            this.eldp = new System.Windows.Forms.Label();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.dY = new System.Windows.Forms.NumericUpDown();
            this.dX = new System.Windows.Forms.NumericUpDown();
            this.dP = new System.Windows.Forms.NumericUpDown();
            this.el11 = new System.Windows.Forms.Label();
            this.rZ = new System.Windows.Forms.NumericUpDown();
            this.el10 = new System.Windows.Forms.Label();
            this.rY = new System.Windows.Forms.NumericUpDown();
            this.el9 = new System.Windows.Forms.Label();
            this.rX = new System.Windows.Forms.NumericUpDown();
            this.el8 = new System.Windows.Forms.Label();
            this.el1 = new System.Windows.Forms.Label();
            this.euclidPanel = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize) (this.dZ)).BeginInit();
            ((System.ComponentModel.ISupportInitialize) (this.dY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize) (this.dX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize) (this.dP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize) (this.rZ)).BeginInit();
            ((System.ComponentModel.ISupportInitialize) (this.rY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize) (this.rX)).BeginInit();
            this.euclidPanel.SuspendLayout();
            SuspendLayout();
            // 
            // glControl
            // 
            glControl.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            glControl.API = OpenTK.Windowing.Common.ContextAPI.OpenGL;
            glControl.APIVersion = new System.Version(3, 3, 0, 0);
            glControl.Flags = OpenTK.Windowing.Common.ContextFlags.Default;
            glControl.IsEventDriven = true;
            glControl.Location = new System.Drawing.Point(14, 14);
            glControl.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            glControl.Name = "glControl";
            glControl.Profile = OpenTK.Windowing.Common.ContextProfile.Compatability;
            glControl.Size = new System.Drawing.Size(1100, 670);
            glControl.TabIndex = 2;
            glControl.Text = "glControl1";
            glControl.Load += glControl_Load;
            // 
            // drawButton
            // 
            this.drawButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte) (204)));
            this.drawButton.Location = new System.Drawing.Point(1130, 625);
            this.drawButton.Name = "drawButton";
            this.drawButton.Size = new System.Drawing.Size(250, 60);
            this.drawButton.TabIndex = 45;
            this.drawButton.Text = "Draw";
            this.drawButton.UseVisualStyleBackColor = true;
            this.drawButton.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
            this.drawButton.Click += new System.EventHandler(this.drawButton_Click);
            // 
            // dP
            // 
            this.dP.Location = new System.Drawing.Point(1130, 15);
            this.dP.Minimum = new decimal(new int[] {100, 0, 0, -2147483648});
            this.dP.Name = "dP";
            this.dP.Size = new System.Drawing.Size(60, 21);
            this.dP.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
            this.dP.TabIndex = 66;
            this.dP.Minimum = 2;
            this.dP.Maximum = 100;
            this.dP.ValueChanged += new System.EventHandler(this.OnPlanesCountChanged);
            // 
            // el20
            // 
            this.eldp.Location = new System.Drawing.Point(1200, 15);
            this.eldp.Name = "eldp";
            this.eldp.Size = new System.Drawing.Size(62, 22);
            this.eldp.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
            this.eldp.TabIndex = 68;
            this.eldp.Text = "Planes";
            this.eldp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // checkBox1
            // 
            this.checkBox1.Location = new System.Drawing.Point(1300, 15);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(104, 24);
            this.checkBox1.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
            this.checkBox1.TabIndex = 62;
            this.checkBox1.Text = "normals";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.OnNormalsChanged);
            // 
            // euclidPanel
            // 
            this.euclidPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.euclidPanel.Controls.Add(this.el4);
            this.euclidPanel.Controls.Add(this.dZ);
            this.euclidPanel.Controls.Add(this.el3);
            this.euclidPanel.Controls.Add(this.el2);
            this.euclidPanel.Controls.Add(this.dY);
            this.euclidPanel.Controls.Add(this.dX);
            this.euclidPanel.Controls.Add(this.el11);
            this.euclidPanel.Controls.Add(this.rZ);
            this.euclidPanel.Controls.Add(this.el10);
            this.euclidPanel.Controls.Add(this.rY);
            this.euclidPanel.Controls.Add(this.el9);
            this.euclidPanel.Controls.Add(this.rX);
            this.euclidPanel.Controls.Add(this.el8);
            this.euclidPanel.Controls.Add(this.el1);
            this.euclidPanel.Location = new System.Drawing.Point(1130, 50);
            this.euclidPanel.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
            this.euclidPanel.Name = "euclidPanel";
            this.euclidPanel.Size = new System.Drawing.Size(250, 200);
            this.euclidPanel.TabIndex = 61;
            // 
            // el4
            // 
            this.el4.Location = new System.Drawing.Point(153, 41);
            this.el4.Name = "el4";
            this.el4.Size = new System.Drawing.Size(62, 22);
            this.el4.TabIndex = 71;
            this.el4.Text = "dZ";
            this.el4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dZ
            // 
            this.dZ.Location = new System.Drawing.Point(153, 66);
            this.dZ.Minimum = new decimal(new int[] {100, 0, 0, -2147483648});
            this.dZ.Name = "dZ";
            this.dZ.Size = new System.Drawing.Size(62, 21);
            this.dZ.TabIndex = 70;
            // 
            // el3
            // 
            this.el3.Location = new System.Drawing.Point(85, 41);
            this.el3.Name = "el3";
            this.el3.Size = new System.Drawing.Size(62, 22);
            this.el3.TabIndex = 69;
            this.el3.Text = "dY";
            this.el3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // el2
            // 
            this.el2.Location = new System.Drawing.Point(17, 41);
            this.el2.Name = "el2";
            this.el2.Size = new System.Drawing.Size(62, 22);
            this.el2.TabIndex = 68;
            this.el2.Text = "dX";
            this.el2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dY
            // 
            this.dY.Location = new System.Drawing.Point(85, 66);
            this.dY.Minimum = new decimal(new int[] {100, 0, 0, -2147483648});
            this.dY.Name = "dY";
            this.dY.Size = new System.Drawing.Size(62, 21);
            this.dY.TabIndex = 67;
            // 
            // dX
            // 
            this.dX.Location = new System.Drawing.Point(17, 66);
            this.dX.Minimum = new decimal(new int[] {100, 0, 0, -2147483648});
            this.dX.Name = "dX";
            this.dX.Size = new System.Drawing.Size(62, 21);
            this.dX.TabIndex = 66;
            // 
            // el11
            // 
            this.el11.Location = new System.Drawing.Point(156, 136);
            this.el11.Name = "el11";
            this.el11.Size = new System.Drawing.Size(62, 22);
            this.el11.TabIndex = 64;
            this.el11.Text = "Z axis";
            this.el11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // rZ
            // 
            this.rZ.Location = new System.Drawing.Point(156, 161);
            this.rZ.Maximum = new decimal(new int[] {360, 0, 0, 0});
            this.rZ.Minimum = new decimal(new int[] {360, 0, 0, -2147483648});
            this.rZ.Name = "rZ";
            this.rZ.Size = new System.Drawing.Size(62, 21);
            this.rZ.TabIndex = 63;
            // 
            // el10
            // 
            this.el10.Location = new System.Drawing.Point(88, 136);
            this.el10.Name = "el10";
            this.el10.Size = new System.Drawing.Size(62, 22);
            this.el10.TabIndex = 62;
            this.el10.Text = "Y axis";
            this.el10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // rY
            // 
            this.rY.Location = new System.Drawing.Point(88, 161);
            this.rY.Maximum = new decimal(new int[] {360, 0, 0, 0});
            this.rY.Minimum = new decimal(new int[] {360, 0, 0, -2147483648});
            this.rY.Name = "rY";
            this.rY.Size = new System.Drawing.Size(62, 21);
            this.rY.TabIndex = 61;
            // 
            // el9
            // 
            this.el9.Location = new System.Drawing.Point(20, 136);
            this.el9.Name = "el9";
            this.el9.Size = new System.Drawing.Size(62, 22);
            this.el9.TabIndex = 60;
            this.el9.Text = "X axis";
            this.el9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // rX
            // 
            this.rX.Location = new System.Drawing.Point(20, 161);
            this.rX.Maximum = new decimal(new int[] {360, 0, 0, 0});
            this.rX.Minimum = new decimal(new int[] {360, 0, 0, -2147483648});
            this.rX.Name = "rX";
            this.rX.Size = new System.Drawing.Size(62, 21);
            this.rX.TabIndex = 59;
            // 
            // el8
            // 
            this.el8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte) (204)));
            this.el8.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.el8.Location = new System.Drawing.Point(17, 100);
            this.el8.Name = "el8";
            this.el8.Size = new System.Drawing.Size(201, 30);
            this.el8.TabIndex = 58;
            this.el8.Text = "Rotation";
            this.el8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // el1
            // 
            this.el1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte) (204)));
            this.el1.Location = new System.Drawing.Point(17, 11);
            this.el1.Name = "el1";
            this.el1.Size = new System.Drawing.Size(201, 30);
            this.el1.TabIndex = 41;
            this.el1.Text = "Shift";
            this.el1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1400, 700);
            Controls.Add(glControl);
            this.Controls.Add(this.drawButton);
            this.Controls.Add(this.euclidPanel);
            this.Controls.Add(this.eldp);
            this.Controls.Add(this.dP);
            this.Controls.Add(this.checkBox1);
            Name = "Form1";
            Text = "Lab3";
            
            ((System.ComponentModel.ISupportInitialize) (this.dZ)).EndInit();
            ((System.ComponentModel.ISupportInitialize) (this.dY)).EndInit();
            ((System.ComponentModel.ISupportInitialize) (this.dX)).EndInit();
            ((System.ComponentModel.ISupportInitialize) (this.dP)).EndInit();
            ((System.ComponentModel.ISupportInitialize) (this.rZ)).EndInit();
            ((System.ComponentModel.ISupportInitialize) (this.rY)).EndInit();
            ((System.ComponentModel.ISupportInitialize) (this.rX)).EndInit();
            this.euclidPanel.ResumeLayout(false);
            
            ResumeLayout(false);
        }

        #endregion

        private GLControl glControl;
        private System.Windows.Forms.Button drawButton;
        
        private System.Windows.Forms.Panel euclidPanel;
        
        private System.Windows.Forms.CheckBox checkBox1;
        
        private System.Windows.Forms.NumericUpDown dX;
        private System.Windows.Forms.NumericUpDown dP;
        private System.Windows.Forms.NumericUpDown dY;
        private System.Windows.Forms.NumericUpDown dZ;
        private System.Windows.Forms.NumericUpDown rX;
        private System.Windows.Forms.NumericUpDown rY;
        private System.Windows.Forms.NumericUpDown rZ;
        private System.Windows.Forms.Label el11;
        private System.Windows.Forms.Label el2;
        private System.Windows.Forms.Label eldp;
        private System.Windows.Forms.Label el1;
        private System.Windows.Forms.Label el8;
        private System.Windows.Forms.Label el4;
        private System.Windows.Forms.Label el3;
        private System.Windows.Forms.Label el9;
        private System.Windows.Forms.Label el10;
        
        
    }
}