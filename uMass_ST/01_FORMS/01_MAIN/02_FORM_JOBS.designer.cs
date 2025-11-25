namespace uMass_ST.Forms
{
    partial class FORM_JOBS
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
            this._tmrMonitor = new System.Windows.Forms.Timer(this.components);
            this._tmrWork = new System.Windows.Forms.Timer(this.components);
            this.grdData = new Telerik.WinControls.UI.MasterGridViewTemplate();
            this.grdResult = new Telerik.WinControls.UI.MasterGridViewTemplate();
            this.grdVwWfrMapLeft = new Telerik.WinControls.UI.MasterGridViewTemplate();
            this.grdVwWfrMapRight = new Telerik.WinControls.UI.MasterGridViewTemplate();
            this.lb_CurrSysMsglb = new System.Windows.Forms.Label();
            this.radPageView = new Telerik.WinControls.UI.RadPageView();
            this.radPageViewPage_Main = new Telerik.WinControls.UI.RadPageViewPage();
            this.panelMain = new System.Windows.Forms.Panel();
            this.radPageViewPage_Measurement = new Telerik.WinControls.UI.RadPageViewPage();
            this.panelMeasure = new System.Windows.Forms.Panel();
            this.radPageViewPage_System = new Telerik.WinControls.UI.RadPageViewPage();
            this.panelSystem = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.grdData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdResult)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdVwWfrMapLeft)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdVwWfrMapRight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radPageView)).BeginInit();
            this.radPageView.SuspendLayout();
            this.radPageViewPage_Main.SuspendLayout();
            this.radPageViewPage_Measurement.SuspendLayout();
            this.radPageViewPage_System.SuspendLayout();
            this.SuspendLayout();
            // 
            // _tmrMonitor
            // 
            this._tmrMonitor.Tick += new System.EventHandler(this.TimerMonitor_Tick);
            // 
            // _tmrWork
            // 
            this._tmrWork.Tick += new System.EventHandler(this.TimerWork_Tick);
            // 
            // lb_CurrSysMsglb
            // 
            this.lb_CurrSysMsglb.BackColor = System.Drawing.Color.Black;
            this.lb_CurrSysMsglb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lb_CurrSysMsglb.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_CurrSysMsglb.ForeColor = System.Drawing.Color.Gold;
            this.lb_CurrSysMsglb.Location = new System.Drawing.Point(0, 0);
            this.lb_CurrSysMsglb.Name = "lb_CurrSysMsglb";
            this.lb_CurrSysMsglb.Size = new System.Drawing.Size(1919, 39);
            this.lb_CurrSysMsglb.TabIndex = 0;
            this.lb_CurrSysMsglb.Text = " Run-time message";
            this.lb_CurrSysMsglb.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // radPageView
            // 
            this.radPageView.Controls.Add(this.radPageViewPage_Main);
            this.radPageView.Controls.Add(this.radPageViewPage_Measurement);
            this.radPageView.Controls.Add(this.radPageViewPage_System);
            this.radPageView.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radPageView.Location = new System.Drawing.Point(0, 39);
            this.radPageView.Name = "radPageView";
            this.radPageView.SelectedPage = this.radPageViewPage_Measurement;
            this.radPageView.Size = new System.Drawing.Size(1919, 896);
            this.radPageView.TabIndex = 1;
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
            // radPageViewPage_Main
            // 
            this.radPageViewPage_Main.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(37)))), ((int)(((byte)(52)))));
            this.radPageViewPage_Main.Controls.Add(this.panelMain);
            this.radPageViewPage_Main.Location = new System.Drawing.Point(5, 53);
            this.radPageViewPage_Main.Name = "radPageViewPage_Main";
            this.radPageViewPage_Main.Size = new System.Drawing.Size(1909, 838);
            this.radPageViewPage_Main.Text = "MAIN";
            this.radPageViewPage_Main.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.panelMain.Location = new System.Drawing.Point(0, 3);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1909, 835);
            this.panelMain.TabIndex = 0;
            // 
            // radPageViewPage_Measurement
            // 
            this.radPageViewPage_Measurement.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(37)))), ((int)(((byte)(52)))));
            this.radPageViewPage_Measurement.Controls.Add(this.panelMeasure);
            this.radPageViewPage_Measurement.Location = new System.Drawing.Point(5, 53);
            this.radPageViewPage_Measurement.Name = "radPageViewPage_Measurement";
            this.radPageViewPage_Measurement.Size = new System.Drawing.Size(1909, 838);
            this.radPageViewPage_Measurement.Text = "MEASUREMENT";
            this.radPageViewPage_Measurement.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelMeasure
            // 
            this.panelMeasure.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.panelMeasure.Location = new System.Drawing.Point(0, 3);
            this.panelMeasure.Name = "panelMeasure";
            this.panelMeasure.Size = new System.Drawing.Size(1909, 835);
            this.panelMeasure.TabIndex = 0;
            // 
            // radPageViewPage_System
            // 
            this.radPageViewPage_System.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(37)))), ((int)(((byte)(52)))));
            this.radPageViewPage_System.Controls.Add(this.panelSystem);
            this.radPageViewPage_System.Location = new System.Drawing.Point(5, 53);
            this.radPageViewPage_System.Name = "radPageViewPage_System";
            this.radPageViewPage_System.Size = new System.Drawing.Size(1909, 838);
            this.radPageViewPage_System.Text = "SYSTEM";
            this.radPageViewPage_System.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelSystem
            // 
            this.panelSystem.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.panelSystem.Location = new System.Drawing.Point(0, 3);
            this.panelSystem.Name = "panelSystem";
            this.panelSystem.Size = new System.Drawing.Size(1909, 835);
            this.panelSystem.TabIndex = 0;
            // 
            // FORM_JOBS
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(37)))), ((int)(((byte)(52)))));
            this.ClientSize = new System.Drawing.Size(1919, 935);
            this.Controls.Add(this.lb_CurrSysMsglb);
            this.Controls.Add(this.radPageView);
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FORM_JOBS";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FORM_JOBS_FormClosing);
            this.Load += new System.EventHandler(this.FORM_JOBS_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdResult)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdVwWfrMapLeft)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdVwWfrMapRight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radPageView)).EndInit();
            this.radPageView.ResumeLayout(false);
            this.radPageViewPage_Main.ResumeLayout(false);
            this.radPageViewPage_Measurement.ResumeLayout(false);
            this.radPageViewPage_System.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Timer _tmrMonitor;
        private System.Windows.Forms.Timer _tmrWork;
        private Telerik.WinControls.UI.MasterGridViewTemplate grdData;
        private Telerik.WinControls.UI.MasterGridViewTemplate grdResult;
        private Telerik.WinControls.UI.MasterGridViewTemplate grdVwWfrMapLeft;
        private Telerik.WinControls.UI.MasterGridViewTemplate grdVwWfrMapRight;
        private System.Windows.Forms.Label lb_CurrSysMsglb;
        private Telerik.WinControls.UI.RadPageView radPageView;
        private Telerik.WinControls.UI.RadPageViewPage radPageViewPage_Main;
        private System.Windows.Forms.Panel panelMain;
        private Telerik.WinControls.UI.RadPageViewPage radPageViewPage_Measurement;
        private System.Windows.Forms.Panel panelMeasure;
        private Telerik.WinControls.UI.RadPageViewPage radPageViewPage_System;
        private System.Windows.Forms.Panel panelSystem;
    }
}