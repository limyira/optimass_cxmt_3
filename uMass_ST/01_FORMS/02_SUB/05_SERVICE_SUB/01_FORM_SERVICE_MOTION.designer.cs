namespace uMass_ST.Forms
{
    partial class FORM_SERVICE_MOTION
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
            this.grpAxis1 = new Telerik.WinControls.UI.RadGroupBox();
            this.grpAxis2 = new Telerik.WinControls.UI.RadGroupBox();
            this.grpAxis3 = new Telerik.WinControls.UI.RadGroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.grpAxis1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpAxis2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpAxis3)).BeginInit();
            this.SuspendLayout();
            // 
            // grpAxis1
            // 
            this.grpAxis1.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.grpAxis1.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.grpAxis1.HeaderText = "AXIS - 1 : MLC - Z";
            this.grpAxis1.Location = new System.Drawing.Point(24, 17);
            this.grpAxis1.Name = "grpAxis1";
            // 
            // 
            // 
            this.grpAxis2.RootElement.Padding = new System.Windows.Forms.Padding(2, 18, 2, 2);
            this.grpAxis1.Size = new System.Drawing.Size(600, 840);
            this.grpAxis1.TabIndex = 2;
            this.grpAxis1.Text = "AXIS - 1 : MLC - Z";
            this.grpAxis1.ThemeName = "Breeze";
            // 
            // grpAxis2
            // 
            this.grpAxis2.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.grpAxis2.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.grpAxis2.HeaderText = "AXIS - 2 : CENTERING - X1";
            this.grpAxis2.Location = new System.Drawing.Point(654, 17);
            this.grpAxis2.Name = "grpAxis2";
            // 
            // 
            // 
            this.grpAxis1.RootElement.Padding = new System.Windows.Forms.Padding(2, 18, 2, 2);
            this.grpAxis2.Size = new System.Drawing.Size(600, 840);
            this.grpAxis2.TabIndex = 1;
            this.grpAxis2.Text = "AXIS - 2 : CENTERING - X1";
            this.grpAxis2.ThemeName = "Breeze";
            // 
            // grpAxis3
            // 
            this.grpAxis3.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.grpAxis3.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.grpAxis3.HeaderText = "AXIS - 3 : CENTERING - X2";
            this.grpAxis3.Location = new System.Drawing.Point(1284, 17);
            this.grpAxis3.Name = "grpAxis3";
            // 
            // 
            // 
            this.grpAxis3.RootElement.Padding = new System.Windows.Forms.Padding(2, 18, 2, 2);
            this.grpAxis3.Size = new System.Drawing.Size(600, 840);
            this.grpAxis3.TabIndex = 0;
            this.grpAxis3.Text = "AXIS - 3 : CENTERING - X2";
            this.grpAxis3.ThemeName = "Breeze";
            // 
            // FORM_SERVICE_MOTION
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(37)))), ((int)(((byte)(52)))));
            this.ClientSize = new System.Drawing.Size(1909, 874);
            this.Controls.Add(this.grpAxis3);
            this.Controls.Add(this.grpAxis2);
            this.Controls.Add(this.grpAxis1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FORM_SERVICE_MOTION";
            ((System.ComponentModel.ISupportInitialize)(this.grpAxis1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpAxis2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpAxis3)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private Telerik.WinControls.UI.RadGroupBox grpAxis1;
        private Telerik.WinControls.UI.RadGroupBox grpAxis2;
        private Telerik.WinControls.UI.RadGroupBox grpAxis3;
    }
}