namespace uMass_ST.Forms
{
    partial class FORM_MANUAL_MEASURE_STATE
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FORM_MANUAL_MEASURE_STATE));
            this.lblWbs1 = new System.Windows.Forms.Label();
            this.lblMsc = new System.Windows.Forms.Label();
            this.lblWbs2 = new System.Windows.Forms.Label();
            this.lblMlc = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblWbs1
            // 
            this.lblWbs1.BackColor = System.Drawing.Color.DimGray;
            this.lblWbs1.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblWbs1.ForeColor = System.Drawing.Color.Black;
            this.lblWbs1.ImageIndex = 0;
            this.lblWbs1.Location = new System.Drawing.Point(78, 23);
            this.lblWbs1.Name = "lblWbs1";
            this.lblWbs1.Size = new System.Drawing.Size(204, 20);
            this.lblWbs1.TabIndex = 3;
            this.lblWbs1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblWbs1.DoubleClick += new System.EventHandler(this.lblWbs1_DoubleClick);
            // 
            // lblMsc
            // 
            this.lblMsc.BackColor = System.Drawing.Color.DimGray;
            this.lblMsc.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblMsc.ForeColor = System.Drawing.Color.Black;
            this.lblMsc.ImageIndex = 0;
            this.lblMsc.Location = new System.Drawing.Point(78, 72);
            this.lblMsc.Name = "lblMsc";
            this.lblMsc.Size = new System.Drawing.Size(204, 20);
            this.lblMsc.TabIndex = 2;
            this.lblMsc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMsc.DoubleClick += new System.EventHandler(this.lblMsc_DoubleClick);
            // 
            // lblWbs2
            // 
            this.lblWbs2.BackColor = System.Drawing.Color.DimGray;
            this.lblWbs2.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblWbs2.ForeColor = System.Drawing.Color.Black;
            this.lblWbs2.ImageIndex = 0;
            this.lblWbs2.Location = new System.Drawing.Point(78, 121);
            this.lblWbs2.Name = "lblWbs2";
            this.lblWbs2.Size = new System.Drawing.Size(204, 20);
            this.lblWbs2.TabIndex = 1;
            this.lblWbs2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblWbs2.DoubleClick += new System.EventHandler(this.lblWbs2_DoubleClick);
            // 
            // lblMlc
            // 
            this.lblMlc.BackColor = System.Drawing.Color.DimGray;
            this.lblMlc.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblMlc.ForeColor = System.Drawing.Color.Black;
            this.lblMlc.ImageIndex = 0;
            this.lblMlc.Location = new System.Drawing.Point(78, 170);
            this.lblMlc.Name = "lblMlc";
            this.lblMlc.Size = new System.Drawing.Size(204, 20);
            this.lblMlc.TabIndex = 0;
            this.lblMlc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMlc.DoubleClick += new System.EventHandler(this.lblMlc_DoubleClick);
            // 
            // FORM_MANUAL_MEASURE_STATE
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(37)))), ((int)(((byte)(52)))));
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(358, 210);
            this.Controls.Add(this.lblMlc);
            this.Controls.Add(this.lblWbs2);
            this.Controls.Add(this.lblMsc);
            this.Controls.Add(this.lblWbs1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FORM_MANUAL_MEASURE_STATE";
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblWbs1;
        private System.Windows.Forms.Label lblMsc;
        private System.Windows.Forms.Label lblWbs2;
        private System.Windows.Forms.Label lblMlc;
    }
}