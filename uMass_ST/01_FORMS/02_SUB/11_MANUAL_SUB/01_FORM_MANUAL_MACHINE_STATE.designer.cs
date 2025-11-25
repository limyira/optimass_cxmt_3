namespace uMass_ST.Forms
{
    partial class FORM_MANUAL_MACHINE_STATE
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FORM_MANUAL_MACHINE_STATE));
            this.ImgLstArm = new System.Windows.Forms.ImageList(this.components);
            this.ImgLstLpm = new System.Windows.Forms.ImageList(this.components);
            this.lblArmDown = new System.Windows.Forms.Label();
            this.lblArmUp = new System.Windows.Forms.Label();
            this.lblMeasurement = new System.Windows.Forms.Label();
            this.ImgLstMeasure = new System.Windows.Forms.ImageList(this.components);
            this.lblLpmRight = new System.Windows.Forms.Label();
            this.lblLpmLeft = new System.Windows.Forms.Label();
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
            this.lblArmDown.Location = new System.Drawing.Point(231, 143);
            this.lblArmDown.Name = "lblArmDown";
            this.lblArmDown.Size = new System.Drawing.Size(64, 64);
            // 
            // lblArmUp
            // 
            this.lblArmUp.BackColor = System.Drawing.Color.Transparent;
            this.lblArmUp.ImageIndex = 0;
            this.lblArmUp.ImageList = this.ImgLstArm;
            this.lblArmUp.Location = new System.Drawing.Point(61, 143);
            this.lblArmUp.Name = "lblArmUp";
            this.lblArmUp.Size = new System.Drawing.Size(64, 64);
            // 
            // lblMeasurement
            // 
            this.lblMeasurement.BackColor = System.Drawing.Color.Transparent;
            this.lblMeasurement.ImageIndex = 0;
            this.lblMeasurement.ImageList = this.ImgLstMeasure;
            this.lblMeasurement.Location = new System.Drawing.Point(89, 13);
            this.lblMeasurement.Name = "lblMeasurement";
            this.lblMeasurement.Size = new System.Drawing.Size(64, 64);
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
            this.lblLpmRight.Location = new System.Drawing.Point(180, 278);
            this.lblLpmRight.Name = "lblLpmRight";
            this.lblLpmRight.Size = new System.Drawing.Size(81, 77);
            this.lblLpmRight.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLpmLeft
            // 
            this.lblLpmLeft.BackColor = System.Drawing.Color.Transparent;
            this.lblLpmLeft.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblLpmLeft.ForeColor = System.Drawing.Color.Silver;
            this.lblLpmLeft.ImageIndex = 0;
            this.lblLpmLeft.ImageList = this.ImgLstLpm;
            this.lblLpmLeft.Location = new System.Drawing.Point(100, 278);
            this.lblLpmLeft.Name = "lblLpmLeft";
            this.lblLpmLeft.Size = new System.Drawing.Size(81, 77);
            this.lblLpmLeft.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FORM_MANUAL_MACHINE_STATE
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(37)))), ((int)(((byte)(52)))));
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(358, 377);
            this.Controls.Add(this.lblLpmRight);
            this.Controls.Add(this.lblMeasurement);
            this.Controls.Add(this.lblLpmLeft);
            this.Controls.Add(this.lblArmUp);
            this.Controls.Add(this.lblArmDown);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FORM_MANUAL_MACHINE_STATE";
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ImageList ImgLstArm;
        private System.Windows.Forms.ImageList ImgLstLpm;
        private System.Windows.Forms.Label lblArmDown;
        private System.Windows.Forms.Label lblArmUp;
        private System.Windows.Forms.Label lblMeasurement;
        private System.Windows.Forms.Label lblLpmRight;
        private System.Windows.Forms.ImageList ImgLstMeasure;
        private System.Windows.Forms.Label lblLpmLeft;
    }
}