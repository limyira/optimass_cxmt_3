namespace uMass_ST.Forms
{
    partial class FORM_INIT_MACHINE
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
            Telerik.WinControls.UI.RadListDataItem radListDataItem1 = new Telerik.WinControls.UI.RadListDataItem();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FORM_INIT_MACHINE));
            this._tmrMonitor = new System.Windows.Forms.Timer(this.components);
            this.lstBxJigRunMsg = new Telerik.WinControls.UI.RadListControl();
            this.pnlMcImg = new System.Windows.Forms.Panel();
            this.radLabel5 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel2 = new Telerik.WinControls.UI.RadLabel();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.lblMessage = new System.Windows.Forms.Label();
            this.btnCancel = new Telerik.WinControls.UI.RadButton();
            this.btnShortcuts = new Telerik.WinControls.UI.RadButton();
            this.btnStart = new Telerik.WinControls.UI.RadButton();
            this.btnRecovery = new Telerik.WinControls.UI.RadButton();
            ((System.ComponentModel.ISupportInitialize)(this.lstBxJigRunMsg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnShortcuts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnStart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRecovery)).BeginInit();
            this.SuspendLayout();
            // 
            // lstBxJigRunMsg
            // 
            this.lstBxJigRunMsg.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lstBxJigRunMsg.ForeColor = System.Drawing.Color.White;
            radListDataItem1.ForeColor = System.Drawing.Color.Silver;
            radListDataItem1.Text = "ListItem 1";
            radListDataItem1.TextWrap = true;
            this.lstBxJigRunMsg.Items.Add(radListDataItem1);
            this.lstBxJigRunMsg.Location = new System.Drawing.Point(12, 181);
            this.lstBxJigRunMsg.Name = "lstBxJigRunMsg";
            this.lstBxJigRunMsg.Size = new System.Drawing.Size(346, 312);
            this.lstBxJigRunMsg.TabIndex = 4;
            this.lstBxJigRunMsg.Text = "radListControl1";
            this.lstBxJigRunMsg.ThemeName = "Office2007Black";
            ((Telerik.WinControls.UI.RadListElement)(this.lstBxJigRunMsg.GetChildAt(0))).BorderColor = System.Drawing.Color.Silver;
            ((Telerik.WinControls.UI.RadListElement)(this.lstBxJigRunMsg.GetChildAt(0))).BorderInnerColor = System.Drawing.Color.Silver;
            ((Telerik.WinControls.UI.RadListElement)(this.lstBxJigRunMsg.GetChildAt(0))).ForeColor = System.Drawing.Color.White;
            ((Telerik.WinControls.UI.RadListElement)(this.lstBxJigRunMsg.GetChildAt(0))).BackColor = System.Drawing.Color.Black;
            // 
            // pnlMcImg
            // 
            this.pnlMcImg.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnlMcImg.BackgroundImage")));
            this.pnlMcImg.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlMcImg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMcImg.Location = new System.Drawing.Point(364, 12);
            this.pnlMcImg.Name = "pnlMcImg";
            this.pnlMcImg.Size = new System.Drawing.Size(424, 481);
            this.pnlMcImg.TabIndex = 5;
            // 
            // radLabel5
            // 
            this.radLabel5.AutoSize = false;
            this.radLabel5.BackColor = System.Drawing.Color.Transparent;
            this.radLabel5.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.radLabel5.ForeColor = System.Drawing.Color.White;
            this.radLabel5.Location = new System.Drawing.Point(19, 104);
            this.radLabel5.Name = "radLabel5";
            this.radLabel5.Size = new System.Drawing.Size(339, 55);
            this.radLabel5.TabIndex = 6;
            this.radLabel5.Text = resources.GetString("radLabel5.Text");
            this.radLabel5.DoubleClick += new System.EventHandler(this.radLabel5_DoubleClick);
            ((Telerik.WinControls.UI.RadLabelElement)(this.radLabel5.GetChildAt(0))).Text = resources.GetString("resource.Text");
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.radLabel5.GetChildAt(0).GetChildAt(2).GetChildAt(1))).TextAlignment = System.Drawing.ContentAlignment.TopLeft;
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.radLabel5.GetChildAt(0).GetChildAt(2).GetChildAt(1))).Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            // 
            // radLabel2
            // 
            this.radLabel2.BackColor = System.Drawing.Color.Transparent;
            this.radLabel2.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radLabel2.ForeColor = System.Drawing.Color.White;
            this.radLabel2.Location = new System.Drawing.Point(19, 68);
            this.radLabel2.Name = "radLabel2";
            this.radLabel2.Size = new System.Drawing.Size(134, 30);
            this.radLabel2.TabIndex = 7;
            this.radLabel2.Text = "<html>Ultimate 2023</html>";
            // 
            // lblAppTitle
            // 
            this.lblAppTitle.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblAppTitle.ForeColor = System.Drawing.Color.White;
            this.lblAppTitle.Location = new System.Drawing.Point(12, 9);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Size = new System.Drawing.Size(339, 56);
            this.lblAppTitle.TabIndex = 8;
            this.lblAppTitle.Text = "uMass_ST";
            this.lblAppTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblAppTitle.DoubleClick += new System.EventHandler(this.lblAppTitle_DoubleClick);
            // 
            // lblMessage
            // 
            this.lblMessage.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblMessage.ForeColor = System.Drawing.Color.White;
            this.lblMessage.Location = new System.Drawing.Point(12, 497);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(776, 52);
            this.lblMessage.TabIndex = 3;
            this.lblMessage.Text = "Please press start button  for initialization.";
            this.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnCancel
            // 
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Image = ((System.Drawing.Image)(resources.GetObject("btnCancel.Image")));
            this.btnCancel.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCancel.Location = new System.Drawing.Point(597, 552);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(191, 36);
            this.btnCancel.TabIndex = 0;
            this.btnCancel.Text = "CLOSE";
            this.btnCancel.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCancel.ThemeName = "Breeze";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnCancel.GetChildAt(0))).Image = ((System.Drawing.Image)(resources.GetObject("resource.Image")));
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnCancel.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnCancel.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnCancel.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnCancel.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnCancel.GetChildAt(0))).Text = "CLOSE";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnCancel.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(94)))), ((int)(((byte)(153)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnCancel.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(124)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnCancel.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(85)))), ((int)(((byte)(138)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnCancel.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(113)))), ((int)(((byte)(180)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnCancel.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(196)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnCancel.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnShortcuts
            // 
            this.btnShortcuts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShortcuts.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnShortcuts.ForeColor = System.Drawing.Color.White;
            this.btnShortcuts.Image = ((System.Drawing.Image)(resources.GetObject("btnShortcuts.Image")));
            this.btnShortcuts.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnShortcuts.Location = new System.Drawing.Point(402, 552);
            this.btnShortcuts.Name = "btnShortcuts";
            this.btnShortcuts.Size = new System.Drawing.Size(189, 36);
            this.btnShortcuts.TabIndex = 1;
            this.btnShortcuts.Text = "SHORTCUT";
            this.btnShortcuts.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnShortcuts.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnShortcuts.ThemeName = "Breeze";
            this.btnShortcuts.Click += new System.EventHandler(this.btnShortcuts_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnShortcuts.GetChildAt(0))).Image = ((System.Drawing.Image)(resources.GetObject("resource.Image1")));
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnShortcuts.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnShortcuts.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnShortcuts.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnShortcuts.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnShortcuts.GetChildAt(0))).Text = "SHORTCUT";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnShortcuts.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(94)))), ((int)(((byte)(153)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnShortcuts.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(124)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnShortcuts.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(85)))), ((int)(((byte)(138)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnShortcuts.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(113)))), ((int)(((byte)(180)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnShortcuts.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(196)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnShortcuts.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnStart
            // 
            this.btnStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStart.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.Image = ((System.Drawing.Image)(resources.GetObject("btnStart.Image")));
            this.btnStart.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnStart.Location = new System.Drawing.Point(12, 552);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(189, 36);
            this.btnStart.TabIndex = 2;
            this.btnStart.Text = "START";
            this.btnStart.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStart.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnStart.ThemeName = "Breeze";
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnStart.GetChildAt(0))).Image = ((System.Drawing.Image)(resources.GetObject("resource.Image2")));
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnStart.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnStart.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnStart.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnStart.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnStart.GetChildAt(0))).Text = "START";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnStart.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(94)))), ((int)(((byte)(153)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnStart.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(124)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnStart.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(85)))), ((int)(((byte)(138)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnStart.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(113)))), ((int)(((byte)(180)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnStart.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(196)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnStart.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnRecovery
            // 
            this.btnRecovery.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRecovery.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnRecovery.ForeColor = System.Drawing.Color.White;
            this.btnRecovery.Image = ((System.Drawing.Image)(resources.GetObject("btnRecovery.Image")));
            this.btnRecovery.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnRecovery.Location = new System.Drawing.Point(207, 552);
            this.btnRecovery.Name = "btnRecovery";
            this.btnRecovery.Size = new System.Drawing.Size(189, 36);
            this.btnRecovery.TabIndex = 3;
            this.btnRecovery.Text = "RECOVERY";
            this.btnRecovery.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRecovery.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRecovery.ThemeName = "Breeze";
            this.btnRecovery.Click += new System.EventHandler(this.btnRecovery_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnRecovery.GetChildAt(0))).Image = ((System.Drawing.Image)(resources.GetObject("resource.Image3")));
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
            // FORM_INIT_MACHINE
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(37)))), ((int)(((byte)(52)))));
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.btnRecovery);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnShortcuts);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.lstBxJigRunMsg);
            this.Controls.Add(this.pnlMcImg);
            this.Controls.Add(this.radLabel5);
            this.Controls.Add(this.radLabel2);
            this.Controls.Add(this.lblAppTitle);
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FORM_INIT_MACHINE";
            this.Load += new System.EventHandler(this.FORM_INIT_MACHINE_Load);
            ((System.ComponentModel.ISupportInitialize)(this.lstBxJigRunMsg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnShortcuts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnStart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRecovery)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Timer _tmrMonitor;
        private Telerik.WinControls.UI.RadListControl lstBxJigRunMsg;
        private System.Windows.Forms.Panel pnlMcImg;
        private Telerik.WinControls.UI.RadLabel radLabel5;
        private Telerik.WinControls.UI.RadLabel radLabel2;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.Label lblMessage;
        private Telerik.WinControls.UI.RadButton btnCancel;
        private Telerik.WinControls.UI.RadButton btnShortcuts;
        private Telerik.WinControls.UI.RadButton btnStart;
        private Telerik.WinControls.UI.RadButton btnRecovery;
    }
}