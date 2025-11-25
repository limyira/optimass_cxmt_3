namespace uMass_ST.Forms
{
    partial class FORM_GRAPH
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FORM_GRAPH));
            this.panel1 = new System.Windows.Forms.Panel();
            this.chkBalance = new System.Windows.Forms.CheckBox();
            this.chkPressure = new System.Windows.Forms.CheckBox();
            this.chkTemperature = new System.Windows.Forms.CheckBox();
            this.chkHumidity = new System.Windows.Forms.CheckBox();
            this.chkMass = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(12, 65);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1772, 847);
            this.panel1.TabIndex = 1;
            // 
            // chkBalance
            // 
            this.chkBalance.Checked = true;
            this.chkBalance.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkBalance.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold);
            this.chkBalance.ForeColor = System.Drawing.Color.LawnGreen;
            this.chkBalance.Location = new System.Drawing.Point(297, 6);
            this.chkBalance.Name = "chkBalance";
            this.chkBalance.Size = new System.Drawing.Size(263, 53);
            this.chkBalance.TabIndex = 3;
            this.chkBalance.Tag = "1";
            this.chkBalance.Text = "BALANCE LC ( g )";
            this.chkBalance.UseVisualStyleBackColor = true;
            this.chkBalance.CheckedChanged += new System.EventHandler(this.chk_CheckedChanged);
            // 
            // chkPressure
            // 
            this.chkPressure.Checked = true;
            this.chkPressure.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkPressure.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold);
            this.chkPressure.ForeColor = System.Drawing.Color.Yellow;
            this.chkPressure.Location = new System.Drawing.Point(677, 6);
            this.chkPressure.Name = "chkPressure";
            this.chkPressure.Size = new System.Drawing.Size(264, 53);
            this.chkPressure.TabIndex = 5;
            this.chkPressure.Tag = "2";
            this.chkPressure.Text = "PRESSURE ( hPa )";
            this.chkPressure.UseVisualStyleBackColor = true;
            this.chkPressure.CheckedChanged += new System.EventHandler(this.chk_CheckedChanged);
            // 
            // chkTemperature
            // 
            this.chkTemperature.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold);
            this.chkTemperature.ForeColor = System.Drawing.Color.Red;
            this.chkTemperature.Location = new System.Drawing.Point(1075, 6);
            this.chkTemperature.Name = "chkTemperature";
            this.chkTemperature.Size = new System.Drawing.Size(295, 53);
            this.chkTemperature.TabIndex = 4;
            this.chkTemperature.Tag = "3";
            this.chkTemperature.Text = "TEMPERATURE ( C )";
            this.chkTemperature.UseVisualStyleBackColor = true;
            this.chkTemperature.CheckedChanged += new System.EventHandler(this.chk_CheckedChanged);
            // 
            // chkHumidity
            // 
            this.chkHumidity.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold);
            this.chkHumidity.ForeColor = System.Drawing.Color.Pink;
            this.chkHumidity.Location = new System.Drawing.Point(1497, 6);
            this.chkHumidity.Name = "chkHumidity";
            this.chkHumidity.Size = new System.Drawing.Size(287, 53);
            this.chkHumidity.TabIndex = 2;
            this.chkHumidity.Tag = "4";
            this.chkHumidity.Text = "HUMIDITY ( %RH )";
            this.chkHumidity.UseVisualStyleBackColor = true;
            this.chkHumidity.CheckedChanged += new System.EventHandler(this.chk_CheckedChanged);
            // 
            // chkMass
            // 
            this.chkMass.Checked = true;
            this.chkMass.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkMass.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold);
            this.chkMass.ForeColor = System.Drawing.Color.RoyalBlue;
            this.chkMass.Location = new System.Drawing.Point(12, 6);
            this.chkMass.Name = "chkMass";
            this.chkMass.Size = new System.Drawing.Size(177, 53);
            this.chkMass.TabIndex = 0;
            this.chkMass.Tag = "0";
            this.chkMass.Text = "MASS ( g )";
            this.chkMass.UseVisualStyleBackColor = true;
            this.chkMass.CheckedChanged += new System.EventHandler(this.chk_CheckedChanged);
            // 
            // FORM_GRAPH
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(37)))), ((int)(((byte)(52)))));
            this.ClientSize = new System.Drawing.Size(1796, 924);
            this.Controls.Add(this.chkMass);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.chkHumidity);
            this.Controls.Add(this.chkBalance);
            this.Controls.Add(this.chkTemperature);
            this.Controls.Add(this.chkPressure);
            this.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FORM_GRAPH";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Graph";
            this.ThemeName = "Breeze";
            this.Load += new System.EventHandler(this.FORM_GRAPH_Load);
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.CheckBox chkBalance;
        private System.Windows.Forms.CheckBox chkPressure;
        private System.Windows.Forms.CheckBox chkTemperature;
        private System.Windows.Forms.CheckBox chkHumidity;
        private System.Windows.Forms.CheckBox chkMass;
    }
}