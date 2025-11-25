namespace uMass_ST.Forms
{
    partial class FORM_MACHINE_STATE
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FORM_MACHINE_STATE));
            this.ImgLstArm = new System.Windows.Forms.ImageList(this.components);
            this.ImgLstLpm = new System.Windows.Forms.ImageList(this.components);
            this.lblArmDown = new System.Windows.Forms.Label();
            this.lblArmUp = new System.Windows.Forms.Label();
            this.lblLpmLeft = new System.Windows.Forms.Label();
            this.lblMeasurement = new System.Windows.Forms.Label();
            this.ImgLstMeasure = new System.Windows.Forms.ImageList(this.components);
            this.lblLpmRight = new System.Windows.Forms.Label();
            this.lblArmUpID = new System.Windows.Forms.Label();
            this.lblArmDownID = new System.Windows.Forms.Label();
            this.lblLpmRightID = new System.Windows.Forms.Label();
            this.lblLpmLeftID = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblO2Sensor = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // ImgLstArm
            // 
            this.ImgLstArm.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ImgLstArm.ImageStream")));
            this.ImgLstArm.TransparentColor = System.Drawing.Color.Transparent;
            this.ImgLstArm.Images.SetKeyName(0, "circle_gray.png");
            this.ImgLstArm.Images.SetKeyName(1, "circle_green.png");
            this.ImgLstArm.Images.SetKeyName(2, "circle_red.png");
            // 
            // ImgLstLpm
            // 
            this.ImgLstLpm.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ImgLstLpm.ImageStream")));
            this.ImgLstLpm.TransparentColor = System.Drawing.Color.Transparent;
            this.ImgLstLpm.Images.SetKeyName(0, "box_gray_new.png");
            this.ImgLstLpm.Images.SetKeyName(1, "box_green_new.png");
            this.ImgLstLpm.Images.SetKeyName(2, "box_red_new.png");
            // 
            // lblArmDown
            // 
            this.lblArmDown.BackColor = System.Drawing.Color.Transparent;
            this.lblArmDown.ImageIndex = 0;
            this.lblArmDown.ImageList = this.ImgLstArm;
            this.lblArmDown.Location = new System.Drawing.Point(235, 91);
            this.lblArmDown.Name = "lblArmDown";
            this.lblArmDown.Size = new System.Drawing.Size(64, 64);
            this.lblArmDown.TabIndex = 8;
            // 
            // lblArmUp
            // 
            this.lblArmUp.BackColor = System.Drawing.Color.Transparent;
            this.lblArmUp.ImageIndex = 0;
            this.lblArmUp.ImageList = this.ImgLstArm;
            this.lblArmUp.Location = new System.Drawing.Point(54, 91);
            this.lblArmUp.Name = "lblArmUp";
            this.lblArmUp.Size = new System.Drawing.Size(64, 64);
            this.lblArmUp.TabIndex = 7;
            // 
            // lblLpmLeft
            // 
            this.lblLpmLeft.BackColor = System.Drawing.Color.Transparent;
            this.lblLpmLeft.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblLpmLeft.ForeColor = System.Drawing.Color.Silver;
            this.lblLpmLeft.ImageIndex = 0;
            this.lblLpmLeft.ImageList = this.ImgLstLpm;
            this.lblLpmLeft.Location = new System.Drawing.Point(95, 193);
            this.lblLpmLeft.Name = "lblLpmLeft";
            this.lblLpmLeft.Size = new System.Drawing.Size(81, 77);
            this.lblLpmLeft.TabIndex = 6;
            this.lblLpmLeft.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMeasurement
            // 
            this.lblMeasurement.BackColor = System.Drawing.Color.Transparent;
            this.lblMeasurement.ImageIndex = 0;
            this.lblMeasurement.ImageList = this.ImgLstMeasure;
            this.lblMeasurement.Location = new System.Drawing.Point(85, 6);
            this.lblMeasurement.Name = "lblMeasurement";
            this.lblMeasurement.Size = new System.Drawing.Size(64, 64);
            this.lblMeasurement.TabIndex = 5;
            // 
            // ImgLstMeasure
            // 
            this.ImgLstMeasure.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ImgLstMeasure.ImageStream")));
            this.ImgLstMeasure.TransparentColor = System.Drawing.Color.Transparent;
            this.ImgLstMeasure.Images.SetKeyName(0, "box_gray.png");
            this.ImgLstMeasure.Images.SetKeyName(1, "box_green.png");
            this.ImgLstMeasure.Images.SetKeyName(2, "box_red.png");
            // 
            // lblLpmRight
            // 
            this.lblLpmRight.BackColor = System.Drawing.Color.Transparent;
            this.lblLpmRight.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblLpmRight.ForeColor = System.Drawing.Color.Silver;
            this.lblLpmRight.ImageIndex = 0;
            this.lblLpmRight.ImageList = this.ImgLstLpm;
            this.lblLpmRight.Location = new System.Drawing.Point(175, 193);
            this.lblLpmRight.Name = "lblLpmRight";
            this.lblLpmRight.Size = new System.Drawing.Size(81, 77);
            this.lblLpmRight.TabIndex = 4;
            this.lblLpmRight.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblArmUpID
            // 
            this.lblArmUpID.BackColor = System.Drawing.Color.DimGray;
            this.lblArmUpID.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblArmUpID.ForeColor = System.Drawing.Color.Black;
            this.lblArmUpID.ImageIndex = 0;
            this.lblArmUpID.Location = new System.Drawing.Point(34, 157);
            this.lblArmUpID.Name = "lblArmUpID";
            this.lblArmUpID.Size = new System.Drawing.Size(99, 16);
            this.lblArmUpID.TabIndex = 3;
            this.lblArmUpID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblArmDownID
            // 
            this.lblArmDownID.BackColor = System.Drawing.Color.DimGray;
            this.lblArmDownID.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblArmDownID.ForeColor = System.Drawing.Color.Black;
            this.lblArmDownID.ImageIndex = 0;
            this.lblArmDownID.Location = new System.Drawing.Point(214, 157);
            this.lblArmDownID.Name = "lblArmDownID";
            this.lblArmDownID.Size = new System.Drawing.Size(99, 16);
            this.lblArmDownID.TabIndex = 2;
            this.lblArmDownID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLpmRightID
            // 
            this.lblLpmRightID.BackColor = System.Drawing.Color.DimGray;
            this.lblLpmRightID.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblLpmRightID.ForeColor = System.Drawing.Color.Black;
            this.lblLpmRightID.ImageIndex = 0;
            this.lblLpmRightID.Location = new System.Drawing.Point(258, 211);
            this.lblLpmRightID.Name = "lblLpmRightID";
            this.lblLpmRightID.Size = new System.Drawing.Size(88, 16);
            this.lblLpmRightID.TabIndex = 1;
            this.lblLpmRightID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLpmLeftID
            // 
            this.lblLpmLeftID.BackColor = System.Drawing.Color.DimGray;
            this.lblLpmLeftID.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblLpmLeftID.ForeColor = System.Drawing.Color.Black;
            this.lblLpmLeftID.ImageIndex = 0;
            this.lblLpmLeftID.Location = new System.Drawing.Point(3, 211);
            this.lblLpmLeftID.Name = "lblLpmLeftID";
            this.lblLpmLeftID.Size = new System.Drawing.Size(88, 16);
            this.lblLpmLeftID.TabIndex = 0;
            this.lblLpmLeftID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.ImageIndex = 0;
            this.label1.Location = new System.Drawing.Point(214, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 16);
            this.label1.TabIndex = 9;
            this.label1.Text = "O2 SENSOR";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblO2Sensor
            // 
            this.lblO2Sensor.BackColor = System.Drawing.Color.DimGray;
            this.lblO2Sensor.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblO2Sensor.ForeColor = System.Drawing.Color.Black;
            this.lblO2Sensor.ImageIndex = 0;
            this.lblO2Sensor.Location = new System.Drawing.Point(214, 42);
            this.lblO2Sensor.Name = "lblO2Sensor";
            this.lblO2Sensor.Size = new System.Drawing.Size(88, 16);
            this.lblO2Sensor.TabIndex = 10;
            this.lblO2Sensor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FORM_MACHINE_STATE
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(37)))), ((int)(((byte)(52)))));
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(349, 271);
            this.Controls.Add(this.lblO2Sensor);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblLpmLeftID);
            this.Controls.Add(this.lblLpmRightID);
            this.Controls.Add(this.lblArmDownID);
            this.Controls.Add(this.lblArmUpID);
            this.Controls.Add(this.lblLpmRight);
            this.Controls.Add(this.lblMeasurement);
            this.Controls.Add(this.lblLpmLeft);
            this.Controls.Add(this.lblArmUp);
            this.Controls.Add(this.lblArmDown);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FORM_MACHINE_STATE";
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ImageList ImgLstArm;
        private System.Windows.Forms.ImageList ImgLstLpm;
        private System.Windows.Forms.Label lblArmDown;
        private System.Windows.Forms.Label lblArmUp;
        private System.Windows.Forms.Label lblLpmLeft;
        private System.Windows.Forms.Label lblMeasurement;
        private System.Windows.Forms.Label lblLpmRight;
        private System.Windows.Forms.Label lblArmUpID;
        private System.Windows.Forms.Label lblArmDownID;
        private System.Windows.Forms.Label lblLpmRightID;
        private System.Windows.Forms.Label lblLpmLeftID;
        private System.Windows.Forms.ImageList ImgLstMeasure;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblO2Sensor;
    }
}