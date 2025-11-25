namespace uMass_ST.Forms
{
    partial class FORM_SERVICE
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
            this.btn_Gem = new Telerik.WinControls.UI.RadButton();
            this.radPageView = new Telerik.WinControls.UI.RadPageView();
            this.radPageViewPage_Motion = new Telerik.WinControls.UI.RadPageViewPage();
            this.panelMachine = new System.Windows.Forms.Panel();
            this.radPageViewPage_IO = new Telerik.WinControls.UI.RadPageViewPage();
            this.panelIO = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.btn_Gem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radPageView)).BeginInit();
            this.radPageView.SuspendLayout();
            this.radPageViewPage_Motion.SuspendLayout();
            this.radPageViewPage_IO.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_Gem
            // 
            this.btn_Gem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Gem.Location = new System.Drawing.Point(825, 137);
            this.btn_Gem.Name = "btn_Gem";
            this.btn_Gem.Size = new System.Drawing.Size(288, 61);
            this.btn_Gem.TabIndex = 0;
            this.btn_Gem.ThemeName = "Breeze";
            this.btn_Gem.Visible = false;
            // 
            // radPageView
            // 
            this.radPageView.Controls.Add(this.radPageViewPage_Motion);
            this.radPageView.Controls.Add(this.radPageViewPage_IO);
            this.radPageView.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radPageView.Location = new System.Drawing.Point(0, 0);
            this.radPageView.Name = "radPageView";
            this.radPageView.SelectedPage = this.radPageViewPage_Motion;
            this.radPageView.Size = new System.Drawing.Size(1919, 935);
            this.radPageView.TabIndex = 0;
            this.radPageView.Text = "radPageView1";
            this.radPageView.ThemeName = "VisualStudio2012Dark";
            this.radPageView.SelectedPageChanged += new System.EventHandler(this.radPageView_SelectedPageChanged);
            ((Telerik.WinControls.UI.RadPageViewStripElement)(this.radPageView.GetChildAt(0))).StripButtons = Telerik.WinControls.UI.StripViewButtons.Scroll;
            ((Telerik.WinControls.UI.RadPageViewStripElement)(this.radPageView.GetChildAt(0))).ItemFitMode = Telerik.WinControls.UI.StripViewItemFitMode.None;
            ((Telerik.WinControls.UI.RadPageViewStripElement)(this.radPageView.GetChildAt(0))).ItemSizeMode = Telerik.WinControls.UI.PageViewItemSizeMode.EqualWidth;
            ((Telerik.WinControls.UI.StripViewItemLayout)(this.radPageView.GetChildAt(0).GetChildAt(0).GetChildAt(0))).Visibility = Telerik.WinControls.ElementVisibility.Visible;
            ((Telerik.WinControls.UI.RadPageViewStripButtonElement)(this.radPageView.GetChildAt(0).GetChildAt(0).GetChildAt(1).GetChildAt(0))).UseDefaultDisabledPaint = true;
            ((Telerik.WinControls.UI.RadPageViewStripButtonElement)(this.radPageView.GetChildAt(0).GetChildAt(0).GetChildAt(1).GetChildAt(0))).Enabled = false;
            ((Telerik.WinControls.UI.RadPageViewStripButtonElement)(this.radPageView.GetChildAt(0).GetChildAt(0).GetChildAt(1).GetChildAt(0))).Visibility = Telerik.WinControls.ElementVisibility.Visible;
            ((Telerik.WinControls.UI.RadPageViewStripButtonElement)(this.radPageView.GetChildAt(0).GetChildAt(0).GetChildAt(1).GetChildAt(3))).Visibility = Telerik.WinControls.ElementVisibility.Collapsed;
            // 
            // radPageViewPage_Motion
            // 
            this.radPageViewPage_Motion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(37)))), ((int)(((byte)(52)))));
            this.radPageViewPage_Motion.Controls.Add(this.panelMachine);
            this.radPageViewPage_Motion.Location = new System.Drawing.Point(5, 53);
            this.radPageViewPage_Motion.Name = "radPageViewPage_Motion";
            this.radPageViewPage_Motion.Size = new System.Drawing.Size(1909, 877);
            this.radPageViewPage_Motion.Text = "MOTION";
            this.radPageViewPage_Motion.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelMachine
            // 
            this.panelMachine.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.panelMachine.Location = new System.Drawing.Point(0, 3);
            this.panelMachine.Name = "panelMachine";
            this.panelMachine.Size = new System.Drawing.Size(1909, 874);
            this.panelMachine.TabIndex = 0;
            // 
            // radPageViewPage_IO
            // 
            this.radPageViewPage_IO.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(37)))), ((int)(((byte)(52)))));
            this.radPageViewPage_IO.Controls.Add(this.panelIO);
            this.radPageViewPage_IO.Location = new System.Drawing.Point(5, 53);
            this.radPageViewPage_IO.Name = "radPageViewPage_IO";
            this.radPageViewPage_IO.Size = new System.Drawing.Size(1909, 877);
            this.radPageViewPage_IO.Text = "I/O";
            this.radPageViewPage_IO.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelIO
            // 
            this.panelIO.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.panelIO.Location = new System.Drawing.Point(0, 3);
            this.panelIO.Name = "panelIO";
            this.panelIO.Size = new System.Drawing.Size(1909, 874);
            this.panelIO.TabIndex = 0;
            // 
            // FORM_SERVICE
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(37)))), ((int)(((byte)(52)))));
            this.ClientSize = new System.Drawing.Size(1919, 935);
            this.Controls.Add(this.radPageView);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FORM_SERVICE";
            ((System.ComponentModel.ISupportInitialize)(this.btn_Gem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radPageView)).EndInit();
            this.radPageView.ResumeLayout(false);
            this.radPageViewPage_Motion.ResumeLayout(false);
            this.radPageViewPage_IO.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private Telerik.WinControls.UI.RadButton btn_Gem;
        private Telerik.WinControls.UI.RadPageView radPageView;
        private Telerik.WinControls.UI.RadPageViewPage radPageViewPage_Motion;
        private System.Windows.Forms.Panel panelMachine;
        private Telerik.WinControls.UI.RadPageViewPage radPageViewPage_IO;
        private System.Windows.Forms.Panel panelIO;
    }
}