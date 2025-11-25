namespace uMass_ST.Forms
{
    partial class POPUP_MESSAGE_BOX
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
            this.mlblMsg = new System.Windows.Forms.Label();
            this.btn_Yes = new Telerik.WinControls.UI.RadButton();
            this.btn_No = new Telerik.WinControls.UI.RadButton();
            this.mTitlebar = new Telerik.WinControls.UI.RadTitleBar();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.btn_Yes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_No)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mTitlebar)).BeginInit();
            this.SuspendLayout();
            // 
            // mlblMsg
            // 
            this.mlblMsg.BackColor = System.Drawing.Color.Transparent;
            this.mlblMsg.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.mlblMsg.ForeColor = System.Drawing.Color.White;
            this.mlblMsg.Location = new System.Drawing.Point(12, 31);
            this.mlblMsg.Name = "mlblMsg";
            this.mlblMsg.Size = new System.Drawing.Size(776, 118);
            this.mlblMsg.TabIndex = 3;
            this.mlblMsg.Text = "Message";
            this.mlblMsg.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_Yes
            // 
            this.btn_Yes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Yes.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_Yes.ForeColor = System.Drawing.Color.White;
            this.btn_Yes.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btn_Yes.Location = new System.Drawing.Point(187, 152);
            this.btn_Yes.Name = "btn_Yes";
            this.btn_Yes.Size = new System.Drawing.Size(200, 56);
            this.btn_Yes.TabIndex = 2;
            this.btn_Yes.Text = "Yes";
            this.btn_Yes.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btn_Yes.TextWrap = true;
            this.btn_Yes.ThemeName = "Office2007Black";
            this.btn_Yes.Click += new System.EventHandler(this.mbtnYes_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btn_Yes.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btn_Yes.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btn_Yes.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btn_Yes.GetChildAt(0))).Text = "Yes";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btn_Yes.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btn_Yes.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btn_Yes.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btn_Yes.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btn_Yes.GetChildAt(0).GetChildAt(1).GetChildAt(1))).TextWrap = true;
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btn_Yes.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btn_Yes.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_No
            // 
            this.btn_No.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_No.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_No.ForeColor = System.Drawing.Color.White;
            this.btn_No.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btn_No.Location = new System.Drawing.Point(393, 152);
            this.btn_No.Name = "btn_No";
            this.btn_No.Size = new System.Drawing.Size(200, 56);
            this.btn_No.TabIndex = 1;
            this.btn_No.Text = "No";
            this.btn_No.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btn_No.TextWrap = true;
            this.btn_No.ThemeName = "Office2007Black";
            this.btn_No.Click += new System.EventHandler(this.mbtnNo_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btn_No.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btn_No.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btn_No.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btn_No.GetChildAt(0))).Text = "No";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btn_No.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btn_No.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btn_No.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btn_No.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btn_No.GetChildAt(0).GetChildAt(1).GetChildAt(1))).TextWrap = true;
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btn_No.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btn_No.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // mTitlebar
            // 
            this.mTitlebar.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.mTitlebar.ForeColor = System.Drawing.Color.White;
            this.mTitlebar.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.mTitlebar.Location = new System.Drawing.Point(0, 0);
            this.mTitlebar.Name = "mTitlebar";
            this.mTitlebar.Size = new System.Drawing.Size(800, 28);
            this.mTitlebar.TabIndex = 0;
            this.mTitlebar.TabStop = false;
            this.mTitlebar.Text = "Machine Name";
            this.mTitlebar.ThemeName = "Office2007Black";
            ((Telerik.WinControls.UI.RadTitleBarElement)(this.mTitlebar.GetChildAt(0))).Text = "Machine Name";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.mTitlebar.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.mTitlebar.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.mTitlebar.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.mTitlebar.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.mTitlebar.GetChildAt(0).GetChildAt(0))).SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
            ((Telerik.WinControls.UI.RadImageButtonElement)(this.mTitlebar.GetChildAt(0).GetChildAt(2).GetChildAt(2).GetChildAt(0))).Enabled = false;
            ((Telerik.WinControls.UI.RadImageButtonElement)(this.mTitlebar.GetChildAt(0).GetChildAt(2).GetChildAt(2).GetChildAt(0))).Visibility = Telerik.WinControls.ElementVisibility.Hidden;
            ((Telerik.WinControls.UI.RadImageButtonElement)(this.mTitlebar.GetChildAt(0).GetChildAt(2).GetChildAt(2).GetChildAt(1))).Enabled = false;
            ((Telerik.WinControls.UI.RadImageButtonElement)(this.mTitlebar.GetChildAt(0).GetChildAt(2).GetChildAt(2).GetChildAt(1))).Visibility = Telerik.WinControls.ElementVisibility.Hidden;
            ((Telerik.WinControls.UI.RadImageButtonElement)(this.mTitlebar.GetChildAt(0).GetChildAt(2).GetChildAt(2).GetChildAt(2))).Enabled = false;
            ((Telerik.WinControls.UI.RadImageButtonElement)(this.mTitlebar.GetChildAt(0).GetChildAt(2).GetChildAt(2).GetChildAt(2))).Visibility = Telerik.WinControls.ElementVisibility.Hidden;
            // 
            // timer1
            // 
            this.timer1.Interval = 500;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // POPUP_MESSAGE_BOX
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(37)))), ((int)(((byte)(52)))));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 220);
            this.Controls.Add(this.mTitlebar);
            this.Controls.Add(this.btn_No);
            this.Controls.Add(this.btn_Yes);
            this.Controls.Add(this.mlblMsg);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "POPUP_MESSAGE_BOX";
            this.Text = "Machine Name";
            this.TopMost = true;
            ((System.ComponentModel.ISupportInitialize)(this.btn_Yes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_No)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mTitlebar)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label mlblMsg;
        private Telerik.WinControls.UI.RadButton btn_Yes;
        private Telerik.WinControls.UI.RadButton btn_No;
        private Telerik.WinControls.UI.RadTitleBar mTitlebar;
        private System.Windows.Forms.Timer timer1;
    }
}