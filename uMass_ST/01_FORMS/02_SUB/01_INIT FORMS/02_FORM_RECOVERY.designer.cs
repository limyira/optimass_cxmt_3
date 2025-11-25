namespace uMass_ST.Forms
{
    partial class FORM_RECOVERY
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FORM_RECOVERY));
            this.btnCancel = new Telerik.WinControls.UI.RadButton();
            this.btnRecovery = new Telerik.WinControls.UI.RadButton();
            this.lblMessage = new System.Windows.Forms.Label();
            this.grpChamberStatus = new Telerik.WinControls.UI.RadGroupBox();
            this.pnlStateMeasure = new System.Windows.Forms.Panel();
            this.lblMlc = new System.Windows.Forms.Label();
            this.lblWbs1 = new System.Windows.Forms.Label();
            this.lblWbs2 = new System.Windows.Forms.Label();
            this.lblMsc = new System.Windows.Forms.Label();
            this.grpStatus = new Telerik.WinControls.UI.RadGroupBox();
            this.pnlStateWnd = new System.Windows.Forms.Panel();
            this.lblArmDownID = new System.Windows.Forms.Label();
            this.lblArmDown = new System.Windows.Forms.Label();
            this.ImgLstArm = new System.Windows.Forms.ImageList(this.components);
            this.lblArmUpID = new System.Windows.Forms.Label();
            this.lblArmUp = new System.Windows.Forms.Label();
            this._tmrMonitor = new System.Windows.Forms.Timer(this.components);
            this.label101 = new System.Windows.Forms.Label();
            this.cmbArmSpeed = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRecovery)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpChamberStatus)).BeginInit();
            this.grpChamberStatus.SuspendLayout();
            this.pnlStateMeasure.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpStatus)).BeginInit();
            this.grpStatus.SuspendLayout();
            this.pnlStateWnd.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Image = ((System.Drawing.Image)(resources.GetObject("btnCancel.Image")));
            this.btnCancel.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCancel.Location = new System.Drawing.Point(202, 555);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(178, 36);
            this.btnCancel.TabIndex = 0;
            this.btnCancel.Text = "CANCEL";
            this.btnCancel.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCancel.ThemeName = "Breeze";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnCancel.GetChildAt(0))).Image = ((System.Drawing.Image)(resources.GetObject("resource.Image")));
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnCancel.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnCancel.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnCancel.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnCancel.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnCancel.GetChildAt(0))).Text = "CANCEL";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnCancel.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(94)))), ((int)(((byte)(153)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnCancel.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(124)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnCancel.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(85)))), ((int)(((byte)(138)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnCancel.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(113)))), ((int)(((byte)(180)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnCancel.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(196)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnCancel.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnRecovery
            // 
            this.btnRecovery.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRecovery.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnRecovery.ForeColor = System.Drawing.Color.White;
            this.btnRecovery.Image = ((System.Drawing.Image)(resources.GetObject("btnRecovery.Image")));
            this.btnRecovery.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnRecovery.Location = new System.Drawing.Point(12, 555);
            this.btnRecovery.Name = "btnRecovery";
            this.btnRecovery.Size = new System.Drawing.Size(176, 36);
            this.btnRecovery.TabIndex = 2;
            this.btnRecovery.Text = "RECOVERY";
            this.btnRecovery.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRecovery.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRecovery.ThemeName = "Breeze";
            this.btnRecovery.Click += new System.EventHandler(this.btnRecovery_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnRecovery.GetChildAt(0))).Image = ((System.Drawing.Image)(resources.GetObject("resource.Image1")));
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnRecovery.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnRecovery.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnRecovery.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnRecovery.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnRecovery.GetChildAt(0))).Text = "RECOVERY";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnRecovery.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(94)))), ((int)(((byte)(153)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnRecovery.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(124)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnRecovery.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(85)))), ((int)(((byte)(138)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnRecovery.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(113)))), ((int)(((byte)(180)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnRecovery.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(196)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnRecovery.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMessage
            // 
            this.lblMessage.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblMessage.ForeColor = System.Drawing.Color.White;
            this.lblMessage.Location = new System.Drawing.Point(12, 513);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(368, 39);
            this.lblMessage.TabIndex = 4;
            this.lblMessage.Text = "Please press Recovery button.";
            this.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpChamberStatus
            // 
            this.grpChamberStatus.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.grpChamberStatus.Controls.Add(this.pnlStateMeasure);
            this.grpChamberStatus.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpChamberStatus.HeaderText = "CHAMBER STATUS";
            this.grpChamberStatus.Location = new System.Drawing.Point(12, 12);
            this.grpChamberStatus.Name = "grpChamberStatus";
            // 
            // 
            // 
            this.grpChamberStatus.RootElement.AccessibleDescription = null;
            this.grpChamberStatus.RootElement.AccessibleName = null;
            this.grpChamberStatus.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.grpChamberStatus.RootElement.AngleTransform = 0F;
            this.grpChamberStatus.RootElement.FlipText = false;
            this.grpChamberStatus.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.grpChamberStatus.RootElement.Padding = new System.Windows.Forms.Padding(2, 18, 2, 2);
            this.grpChamberStatus.RootElement.Text = null;
            this.grpChamberStatus.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.grpChamberStatus.Size = new System.Drawing.Size(368, 243);
            this.grpChamberStatus.TabIndex = 5;
            this.grpChamberStatus.Text = "CHAMBER STATUS";
            this.grpChamberStatus.ThemeName = "Breeze";
            // 
            // pnlStateMeasure
            // 
            this.pnlStateMeasure.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(37)))), ((int)(((byte)(52)))));
            this.pnlStateMeasure.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnlStateMeasure.BackgroundImage")));
            this.pnlStateMeasure.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pnlStateMeasure.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlStateMeasure.Controls.Add(this.lblMlc);
            this.pnlStateMeasure.Controls.Add(this.lblWbs1);
            this.pnlStateMeasure.Controls.Add(this.lblWbs2);
            this.pnlStateMeasure.Controls.Add(this.lblMsc);
            this.pnlStateMeasure.Location = new System.Drawing.Point(5, 28);
            this.pnlStateMeasure.Name = "pnlStateMeasure";
            this.pnlStateMeasure.Size = new System.Drawing.Size(358, 210);
            this.pnlStateMeasure.TabIndex = 0;
            // 
            // lblMlc
            // 
            this.lblMlc.BackColor = System.Drawing.Color.DimGray;
            this.lblMlc.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblMlc.ForeColor = System.Drawing.Color.Black;
            this.lblMlc.ImageIndex = 0;
            this.lblMlc.Location = new System.Drawing.Point(78, 170);
            this.lblMlc.Name = "lblMlc";
            this.lblMlc.Size = new System.Drawing.Size(204, 20);
            this.lblMlc.TabIndex = 4;
            this.lblMlc.Tag = "MLC";
            this.lblMlc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMlc.DoubleClick += new System.EventHandler(this.lblModule_DoubleClick);
            // 
            // lblWbs1
            // 
            this.lblWbs1.BackColor = System.Drawing.Color.DimGray;
            this.lblWbs1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblWbs1.ForeColor = System.Drawing.Color.Black;
            this.lblWbs1.ImageIndex = 0;
            this.lblWbs1.Location = new System.Drawing.Point(78, 23);
            this.lblWbs1.Name = "lblWbs1";
            this.lblWbs1.Size = new System.Drawing.Size(204, 20);
            this.lblWbs1.TabIndex = 7;
            this.lblWbs1.Tag = "WBS1";
            this.lblWbs1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblWbs1.DoubleClick += new System.EventHandler(this.lblModule_DoubleClick);
            // 
            // lblWbs2
            // 
            this.lblWbs2.BackColor = System.Drawing.Color.DimGray;
            this.lblWbs2.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblWbs2.ForeColor = System.Drawing.Color.Black;
            this.lblWbs2.ImageIndex = 0;
            this.lblWbs2.Location = new System.Drawing.Point(78, 121);
            this.lblWbs2.Name = "lblWbs2";
            this.lblWbs2.Size = new System.Drawing.Size(204, 20);
            this.lblWbs2.TabIndex = 5;
            this.lblWbs2.Tag = "WBS2";
            this.lblWbs2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblWbs2.DoubleClick += new System.EventHandler(this.lblModule_DoubleClick);
            // 
            // lblMsc
            // 
            this.lblMsc.BackColor = System.Drawing.Color.DimGray;
            this.lblMsc.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblMsc.ForeColor = System.Drawing.Color.Black;
            this.lblMsc.ImageIndex = 0;
            this.lblMsc.Location = new System.Drawing.Point(78, 72);
            this.lblMsc.Name = "lblMsc";
            this.lblMsc.Size = new System.Drawing.Size(204, 20);
            this.lblMsc.TabIndex = 6;
            this.lblMsc.Tag = "MSC";
            this.lblMsc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMsc.DoubleClick += new System.EventHandler(this.lblModule_DoubleClick);
            // 
            // grpStatus
            // 
            this.grpStatus.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.grpStatus.Controls.Add(this.label101);
            this.grpStatus.Controls.Add(this.cmbArmSpeed);
            this.grpStatus.Controls.Add(this.pnlStateWnd);
            this.grpStatus.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpStatus.HeaderText = "MACHINE STATUS";
            this.grpStatus.Location = new System.Drawing.Point(17, 261);
            this.grpStatus.Name = "grpStatus";
            // 
            // 
            // 
            this.grpStatus.RootElement.AccessibleDescription = null;
            this.grpStatus.RootElement.AccessibleName = null;
            this.grpStatus.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.grpStatus.RootElement.AngleTransform = 0F;
            this.grpStatus.RootElement.FlipText = false;
            this.grpStatus.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.grpStatus.RootElement.Padding = new System.Windows.Forms.Padding(2, 18, 2, 2);
            this.grpStatus.RootElement.Text = null;
            this.grpStatus.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.grpStatus.Size = new System.Drawing.Size(359, 249);
            this.grpStatus.TabIndex = 63;
            this.grpStatus.Text = "MACHINE STATUS";
            this.grpStatus.ThemeName = "Breeze";
            // 
            // pnlStateWnd
            // 
            this.pnlStateWnd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(37)))), ((int)(((byte)(52)))));
            this.pnlStateWnd.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnlStateWnd.BackgroundImage")));
            this.pnlStateWnd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pnlStateWnd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlStateWnd.Controls.Add(this.lblArmDownID);
            this.pnlStateWnd.Controls.Add(this.lblArmDown);
            this.pnlStateWnd.Controls.Add(this.lblArmUpID);
            this.pnlStateWnd.Controls.Add(this.lblArmUp);
            this.pnlStateWnd.Location = new System.Drawing.Point(5, 68);
            this.pnlStateWnd.Name = "pnlStateWnd";
            this.pnlStateWnd.Size = new System.Drawing.Size(349, 175);
            this.pnlStateWnd.TabIndex = 43;
            // 
            // lblArmDownID
            // 
            this.lblArmDownID.BackColor = System.Drawing.Color.DimGray;
            this.lblArmDownID.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblArmDownID.ForeColor = System.Drawing.Color.Black;
            this.lblArmDownID.ImageIndex = 0;
            this.lblArmDownID.Location = new System.Drawing.Point(214, 116);
            this.lblArmDownID.Name = "lblArmDownID";
            this.lblArmDownID.Size = new System.Drawing.Size(99, 16);
            this.lblArmDownID.TabIndex = 64;
            this.lblArmDownID.Tag = "ARM DOWN";
            this.lblArmDownID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblArmDownID.DoubleClick += new System.EventHandler(this.lblModule_DoubleClick);
            // 
            // lblArmDown
            // 
            this.lblArmDown.BackColor = System.Drawing.Color.Transparent;
            this.lblArmDown.ImageIndex = 0;
            this.lblArmDown.ImageList = this.ImgLstArm;
            this.lblArmDown.Location = new System.Drawing.Point(235, 50);
            this.lblArmDown.Name = "lblArmDown";
            this.lblArmDown.Size = new System.Drawing.Size(64, 64);
            this.lblArmDown.TabIndex = 67;
            this.lblArmDown.Tag = "ARM DOWN";
            this.lblArmDown.DoubleClick += new System.EventHandler(this.lblModule_DoubleClick);
            // 
            // ImgLstArm
            // 
            this.ImgLstArm.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ImgLstArm.ImageStream")));
            this.ImgLstArm.TransparentColor = System.Drawing.Color.Transparent;
            this.ImgLstArm.Images.SetKeyName(0, "circle_gray.png");
            this.ImgLstArm.Images.SetKeyName(1, "circle_green.png");
            this.ImgLstArm.Images.SetKeyName(2, "circle_red.png");
            // 
            // lblArmUpID
            // 
            this.lblArmUpID.BackColor = System.Drawing.Color.DimGray;
            this.lblArmUpID.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblArmUpID.ForeColor = System.Drawing.Color.Black;
            this.lblArmUpID.ImageIndex = 0;
            this.lblArmUpID.Location = new System.Drawing.Point(34, 116);
            this.lblArmUpID.Name = "lblArmUpID";
            this.lblArmUpID.Size = new System.Drawing.Size(99, 16);
            this.lblArmUpID.TabIndex = 65;
            this.lblArmUpID.Tag = "ARM UP";
            this.lblArmUpID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblArmUpID.DoubleClick += new System.EventHandler(this.lblModule_DoubleClick);
            // 
            // lblArmUp
            // 
            this.lblArmUp.BackColor = System.Drawing.Color.Transparent;
            this.lblArmUp.ImageIndex = 0;
            this.lblArmUp.ImageList = this.ImgLstArm;
            this.lblArmUp.Location = new System.Drawing.Point(54, 50);
            this.lblArmUp.Name = "lblArmUp";
            this.lblArmUp.Size = new System.Drawing.Size(64, 64);
            this.lblArmUp.TabIndex = 66;
            this.lblArmUp.Tag = "ARM UP";
            this.lblArmUp.DoubleClick += new System.EventHandler(this.lblModule_DoubleClick);
            // 
            // label101
            // 
            this.label101.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label101.ForeColor = System.Drawing.Color.White;
            this.label101.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label101.Location = new System.Drawing.Point(39, 27);
            this.label101.Name = "label101";
            this.label101.Size = new System.Drawing.Size(180, 29);
            this.label101.TabIndex = 51;
            this.label101.Text = "Robot Move Speed :";
            this.label101.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbArmSpeed
            // 
            this.cmbArmSpeed.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cmbArmSpeed.FormattingEnabled = true;
            this.cmbArmSpeed.Location = new System.Drawing.Point(225, 27);
            this.cmbArmSpeed.Name = "cmbArmSpeed";
            this.cmbArmSpeed.Size = new System.Drawing.Size(86, 29);
            this.cmbArmSpeed.TabIndex = 50;
            this.cmbArmSpeed.SelectedIndexChanged += new System.EventHandler(this.cmbArmSpeed_SelectedIndexChanged);
            // 
            // FORM_RECOVERY
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(37)))), ((int)(((byte)(52)))));
            this.ClientSize = new System.Drawing.Size(392, 601);
            this.Controls.Add(this.grpStatus);
            this.Controls.Add(this.grpChamberStatus);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnRecovery);
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FORM_RECOVERY";
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRecovery)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpChamberStatus)).EndInit();
            this.grpChamberStatus.ResumeLayout(false);
            this.pnlStateMeasure.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpStatus)).EndInit();
            this.grpStatus.ResumeLayout(false);
            this.pnlStateWnd.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private Telerik.WinControls.UI.RadButton btnCancel;
        private Telerik.WinControls.UI.RadButton btnRecovery;
        private System.Windows.Forms.Label lblMessage;
        private Telerik.WinControls.UI.RadGroupBox grpChamberStatus;
        private System.Windows.Forms.Panel pnlStateMeasure;
        private System.Windows.Forms.Label lblMlc;
        private System.Windows.Forms.Label lblWbs1;
        private System.Windows.Forms.Label lblWbs2;
        private System.Windows.Forms.Label lblMsc;
        private Telerik.WinControls.UI.RadGroupBox grpStatus;
        private System.Windows.Forms.Panel pnlStateWnd;
        private System.Windows.Forms.ImageList ImgLstArm;
        private System.Windows.Forms.Label lblArmDownID;
        private System.Windows.Forms.Label lblArmDown;
        private System.Windows.Forms.Label lblArmUpID;
        private System.Windows.Forms.Label lblArmUp;
        private System.Windows.Forms.Timer _tmrMonitor;
        private System.Windows.Forms.Label label101;
        private System.Windows.Forms.ComboBox cmbArmSpeed;
    }
}