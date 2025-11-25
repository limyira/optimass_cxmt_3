namespace uMass_ST.Forms
{
    partial class FORM_MANUAL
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FORM_MANUAL));
            this.grpLpmLeft = new Telerik.WinControls.UI.RadGroupBox();
            this.btnLpmLeftMoveZPos = new Telerik.WinControls.UI.RadButton();
            this.btnLpmLeftDocking = new Telerik.WinControls.UI.RadButton();
            this.btnLpmLeftDoorOpen = new Telerik.WinControls.UI.RadButton();
            this.btnLpmLeftClamp = new Telerik.WinControls.UI.RadButton();
            this.txtRFIDLeft = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.gridViewLpmLeftMapData = new Telerik.WinControls.UI.RadGridView();
            this.btnLpmLeftLoadCassette = new Telerik.WinControls.UI.RadButton();
            this.btnLpmLeftInitialize = new Telerik.WinControls.UI.RadButton();
            this.grpLpmRight = new Telerik.WinControls.UI.RadGroupBox();
            this.btnLpmRightMoveZPos = new Telerik.WinControls.UI.RadButton();
            this.btnLpmRightDocking = new Telerik.WinControls.UI.RadButton();
            this.btnLpmRightDoorOpen = new Telerik.WinControls.UI.RadButton();
            this.btnLpmRightClamp = new Telerik.WinControls.UI.RadButton();
            this.txtRFIDRight = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.gridViewLpmRightMapData = new Telerik.WinControls.UI.RadGridView();
            this.btnLpmRightLoadCassette = new Telerik.WinControls.UI.RadButton();
            this.btnLpmRightInitialize = new Telerik.WinControls.UI.RadButton();
            this.grpMlcStatus = new Telerik.WinControls.UI.RadGroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.lblStatusMlcInWafer = new System.Windows.Forms.Label();
            this.ImgLstState = new System.Windows.Forms.ImageList(this.components);
            this.label65 = new System.Windows.Forms.Label();
            this.lblStatusMlcDown = new System.Windows.Forms.Label();
            this.label68 = new System.Windows.Forms.Label();
            this.lblStatusMlcUp = new System.Windows.Forms.Label();
            this.grpArm = new Telerik.WinControls.UI.RadGroupBox();
            this.rdoArmDown = new Telerik.WinControls.UI.RadRadioButton();
            this.rdoArmUp = new Telerik.WinControls.UI.RadRadioButton();
            this.btnAwcCalibration = new Telerik.WinControls.UI.RadButton();
            this.btnArmVccOff = new Telerik.WinControls.UI.RadButton();
            this.btnArmPutWafer = new Telerik.WinControls.UI.RadButton();
            this.btnArmGetWafer = new Telerik.WinControls.UI.RadButton();
            this.btnArmMove = new Telerik.WinControls.UI.RadButton();
            this.btnArmVccOn = new Telerik.WinControls.UI.RadButton();
            this.numUDArmDestSlotID = new System.Windows.Forms.NumericUpDown();
            this.cmbArmLocationDest = new System.Windows.Forms.ComboBox();
            this.numUDArmSrcSlotID = new System.Windows.Forms.NumericUpDown();
            this.btnArmMoveReady = new Telerik.WinControls.UI.RadButton();
            this.btnArmInitialize = new Telerik.WinControls.UI.RadButton();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbArmLocationSrc = new System.Windows.Forms.ComboBox();
            this.btnInitializeAll = new Telerik.WinControls.UI.RadButton();
            this.panel_MainWindows = new System.Windows.Forms.Panel();
            this.btnClearError = new Telerik.WinControls.UI.RadButton();
            this.btnDoorLock = new Telerik.WinControls.UI.RadButton();
            this.btnEstop = new Telerik.WinControls.UI.RadButton();
            this.lblRobotWaferStatus = new System.Windows.Forms.Label();
            this.btnClearWaferPos = new Telerik.WinControls.UI.RadButton();
            this.btnRobotSetSpeed = new Telerik.WinControls.UI.RadButton();
            this.grpWbs1Chamber = new Telerik.WinControls.UI.RadGroupBox();
            this.btnWbs1VccOff = new Telerik.WinControls.UI.RadButton();
            this.btnWbs1VccOn = new Telerik.WinControls.UI.RadButton();
            this.grpWbs2Chamber = new Telerik.WinControls.UI.RadGroupBox();
            this.btnWbs2VccOff = new Telerik.WinControls.UI.RadButton();
            this.btnWbs2VccOn = new Telerik.WinControls.UI.RadButton();
            this.grpMlcChamber = new Telerik.WinControls.UI.RadGroupBox();
            this.btnMlcCenteringClose = new Telerik.WinControls.UI.RadButton();
            this.btnMlcCenteringOpen = new Telerik.WinControls.UI.RadButton();
            this.btnMlcCalibration = new Telerik.WinControls.UI.RadButton();
            this.btnMlcZeroSet = new Telerik.WinControls.UI.RadButton();
            this.btnMlcCapClose = new Telerik.WinControls.UI.RadButton();
            this.btnMlcCapOpen = new Telerik.WinControls.UI.RadButton();
            this.grpWbs2Status = new Telerik.WinControls.UI.RadGroupBox();
            this.label52 = new System.Windows.Forms.Label();
            this.lblStatusWbs2InWafer = new System.Windows.Forms.Label();
            this.label56 = new System.Windows.Forms.Label();
            this.lblStatusWbs2Vacuum = new System.Windows.Forms.Label();
            this.grpRobot = new Telerik.WinControls.UI.RadGroupBox();
            this.cmbArmSpeed = new System.Windows.Forms.ComboBox();
            this.label101 = new System.Windows.Forms.Label();
            this.grpWbs1Status = new Telerik.WinControls.UI.RadGroupBox();
            this.label12 = new System.Windows.Forms.Label();
            this.lblStatusWbs1InWafer = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.lblStatusWbs1Vacuum = new System.Windows.Forms.Label();
            this.grpMscStatus = new Telerik.WinControls.UI.RadGroupBox();
            this.label22 = new System.Windows.Forms.Label();
            this.lblStatusMscInWafer = new System.Windows.Forms.Label();
            this.grpChamberStatus = new Telerik.WinControls.UI.RadGroupBox();
            this.pnlStateMeasure = new System.Windows.Forms.Panel();
            this.grpStatus = new Telerik.WinControls.UI.RadGroupBox();
            this.pnlStateWnd = new System.Windows.Forms.Panel();
            this.ImgLstFoup = new System.Windows.Forms.ImageList(this.components);
            this.radGroupBox1 = new Telerik.WinControls.UI.RadGroupBox();
            this.label31 = new System.Windows.Forms.Label();
            this.label32 = new System.Windows.Forms.Label();
            this.lblPressure = new System.Windows.Forms.Label();
            this.lblTemperature = new System.Windows.Forms.Label();
            this.label34 = new System.Windows.Forms.Label();
            this.lblHumidity = new System.Windows.Forms.Label();
            this.digitBalance = new uMass_ST.Libraries.SevenSegmentArray();
            this.label10 = new System.Windows.Forms.Label();
            this._tmrMonitor = new System.Windows.Forms.Timer(this.components);
            this.grpLpmN2Left = new Telerik.WinControls.UI.RadGroupBox();
            this.rdoN2LeftRear = new Telerik.WinControls.UI.RadRadioButton();
            this.rdoN2LeftFront = new Telerik.WinControls.UI.RadRadioButton();
            this.rdoN2LeftAll = new Telerik.WinControls.UI.RadRadioButton();
            this.btnLpmN2LeftValve = new Telerik.WinControls.UI.RadButton();
            this.btnLpmN2LeftNozzle = new Telerik.WinControls.UI.RadButton();
            this.grpLpmN2Right = new Telerik.WinControls.UI.RadGroupBox();
            this.rdoN2RightRear = new Telerik.WinControls.UI.RadRadioButton();
            this.rdoN2RightFront = new Telerik.WinControls.UI.RadRadioButton();
            this.rdoN2RightAll = new Telerik.WinControls.UI.RadRadioButton();
            this.btnLpmN2RightValve = new Telerik.WinControls.UI.RadButton();
            this.btnLpmN2RightNozzle = new Telerik.WinControls.UI.RadButton();
            this.grpLpmN2Purge = new Telerik.WinControls.UI.RadGroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.numN2Rear = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.numN2Front = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.grpLpmLeft)).BeginInit();
            this.grpLpmLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmLeftMoveZPos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmLeftDocking)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmLeftDoorOpen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmLeftClamp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewLpmLeftMapData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewLpmLeftMapData.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmLeftLoadCassette)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmLeftInitialize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpLpmRight)).BeginInit();
            this.grpLpmRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmRightMoveZPos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmRightDocking)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmRightDoorOpen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmRightClamp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewLpmRightMapData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewLpmRightMapData.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmRightLoadCassette)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmRightInitialize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpMlcStatus)).BeginInit();
            this.grpMlcStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpArm)).BeginInit();
            this.grpArm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rdoArmDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rdoArmUp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnAwcCalibration)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnArmVccOff)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnArmPutWafer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnArmGetWafer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnArmMove)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnArmVccOn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUDArmDestSlotID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUDArmSrcSlotID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnArmMoveReady)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnArmInitialize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnInitializeAll)).BeginInit();
            this.panel_MainWindows.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClearError)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnDoorLock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnEstop)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClearWaferPos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRobotSetSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpWbs1Chamber)).BeginInit();
            this.grpWbs1Chamber.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnWbs1VccOff)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnWbs1VccOn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpWbs2Chamber)).BeginInit();
            this.grpWbs2Chamber.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnWbs2VccOff)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnWbs2VccOn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpMlcChamber)).BeginInit();
            this.grpMlcChamber.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnMlcCenteringClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnMlcCenteringOpen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnMlcCalibration)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnMlcZeroSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnMlcCapClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnMlcCapOpen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpWbs2Status)).BeginInit();
            this.grpWbs2Status.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpRobot)).BeginInit();
            this.grpRobot.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpWbs1Status)).BeginInit();
            this.grpWbs1Status.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpMscStatus)).BeginInit();
            this.grpMscStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpChamberStatus)).BeginInit();
            this.grpChamberStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpStatus)).BeginInit();
            this.grpStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox1)).BeginInit();
            this.radGroupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpLpmN2Left)).BeginInit();
            this.grpLpmN2Left.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rdoN2LeftRear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rdoN2LeftFront)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rdoN2LeftAll)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmN2LeftValve)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmN2LeftNozzle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpLpmN2Right)).BeginInit();
            this.grpLpmN2Right.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rdoN2RightRear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rdoN2RightFront)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rdoN2RightAll)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmN2RightValve)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmN2RightNozzle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpLpmN2Purge)).BeginInit();
            this.grpLpmN2Purge.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numN2Rear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numN2Front)).BeginInit();
            this.SuspendLayout();
            // 
            // grpLpmLeft
            // 
            this.grpLpmLeft.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.grpLpmLeft.Controls.Add(this.btnLpmLeftMoveZPos);
            this.grpLpmLeft.Controls.Add(this.btnLpmLeftDocking);
            this.grpLpmLeft.Controls.Add(this.btnLpmLeftDoorOpen);
            this.grpLpmLeft.Controls.Add(this.btnLpmLeftClamp);
            this.grpLpmLeft.Controls.Add(this.txtRFIDLeft);
            this.grpLpmLeft.Controls.Add(this.label1);
            this.grpLpmLeft.Controls.Add(this.gridViewLpmLeftMapData);
            this.grpLpmLeft.Controls.Add(this.btnLpmLeftLoadCassette);
            this.grpLpmLeft.Controls.Add(this.btnLpmLeftInitialize);
            this.grpLpmLeft.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpLpmLeft.HeaderText = "LOADPORT - LEFT";
            this.grpLpmLeft.Location = new System.Drawing.Point(386, 91);
            this.grpLpmLeft.Name = "grpLpmLeft";
            // 
            // 
            // 
            this.grpLpmLeft.RootElement.AccessibleDescription = null;
            this.grpLpmLeft.RootElement.AccessibleName = null;
            this.grpLpmLeft.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.grpLpmLeft.RootElement.AngleTransform = 0F;
            this.grpLpmLeft.RootElement.FlipText = false;
            this.grpLpmLeft.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.grpLpmLeft.RootElement.Padding = new System.Windows.Forms.Padding(2, 18, 2, 2);
            this.grpLpmLeft.RootElement.Text = null;
            this.grpLpmLeft.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.grpLpmLeft.Size = new System.Drawing.Size(400, 832);
            this.grpLpmLeft.TabIndex = 14;
            this.grpLpmLeft.Text = "LOADPORT - LEFT";
            this.grpLpmLeft.ThemeName = "Breeze";
            // 
            // btnLpmLeftMoveZPos
            // 
            this.btnLpmLeftMoveZPos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLpmLeftMoveZPos.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnLpmLeftMoveZPos.ForeColor = System.Drawing.Color.White;
            this.btnLpmLeftMoveZPos.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLpmLeftMoveZPos.Location = new System.Drawing.Point(203, 138);
            this.btnLpmLeftMoveZPos.Name = "btnLpmLeftMoveZPos";
            // 
            // 
            // 
            this.btnLpmLeftMoveZPos.RootElement.AccessibleDescription = null;
            this.btnLpmLeftMoveZPos.RootElement.AccessibleName = null;
            this.btnLpmLeftMoveZPos.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnLpmLeftMoveZPos.RootElement.AngleTransform = 0F;
            this.btnLpmLeftMoveZPos.RootElement.FlipText = false;
            this.btnLpmLeftMoveZPos.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnLpmLeftMoveZPos.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnLpmLeftMoveZPos.RootElement.Text = null;
            this.btnLpmLeftMoveZPos.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnLpmLeftMoveZPos.Size = new System.Drawing.Size(192, 49);
            this.btnLpmLeftMoveZPos.TabIndex = 0;
            this.btnLpmLeftMoveZPos.Tag = "LEFT";
            this.btnLpmLeftMoveZPos.Text = "MOVE LOAD POS";
            this.btnLpmLeftMoveZPos.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLpmLeftMoveZPos.ThemeName = "Breeze";
            this.btnLpmLeftMoveZPos.Click += new System.EventHandler(this.btnLpmMoveZPos_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftMoveZPos.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftMoveZPos.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftMoveZPos.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftMoveZPos.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftMoveZPos.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftMoveZPos.GetChildAt(0))).Text = "MOVE LOAD POS";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmLeftMoveZPos.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmLeftMoveZPos.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmLeftMoveZPos.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmLeftMoveZPos.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmLeftMoveZPos.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmLeftMoveZPos.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnLpmLeftDocking
            // 
            this.btnLpmLeftDocking.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLpmLeftDocking.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnLpmLeftDocking.ForeColor = System.Drawing.Color.White;
            this.btnLpmLeftDocking.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLpmLeftDocking.Location = new System.Drawing.Point(203, 83);
            this.btnLpmLeftDocking.Name = "btnLpmLeftDocking";
            // 
            // 
            // 
            this.btnLpmLeftDocking.RootElement.AccessibleDescription = null;
            this.btnLpmLeftDocking.RootElement.AccessibleName = null;
            this.btnLpmLeftDocking.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnLpmLeftDocking.RootElement.AngleTransform = 0F;
            this.btnLpmLeftDocking.RootElement.FlipText = false;
            this.btnLpmLeftDocking.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnLpmLeftDocking.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnLpmLeftDocking.RootElement.Text = null;
            this.btnLpmLeftDocking.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnLpmLeftDocking.Size = new System.Drawing.Size(192, 49);
            this.btnLpmLeftDocking.TabIndex = 1;
            this.btnLpmLeftDocking.Tag = "LEFT";
            this.btnLpmLeftDocking.Text = "DOCKING";
            this.btnLpmLeftDocking.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLpmLeftDocking.ThemeName = "Breeze";
            this.btnLpmLeftDocking.Click += new System.EventHandler(this.btnLpmDocking_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftDocking.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftDocking.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftDocking.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftDocking.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftDocking.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftDocking.GetChildAt(0))).Text = "DOCKING";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmLeftDocking.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmLeftDocking.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmLeftDocking.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmLeftDocking.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmLeftDocking.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmLeftDocking.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnLpmLeftDoorOpen
            // 
            this.btnLpmLeftDoorOpen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLpmLeftDoorOpen.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnLpmLeftDoorOpen.ForeColor = System.Drawing.Color.White;
            this.btnLpmLeftDoorOpen.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLpmLeftDoorOpen.Location = new System.Drawing.Point(5, 138);
            this.btnLpmLeftDoorOpen.Name = "btnLpmLeftDoorOpen";
            // 
            // 
            // 
            this.btnLpmLeftDoorOpen.RootElement.AccessibleDescription = null;
            this.btnLpmLeftDoorOpen.RootElement.AccessibleName = null;
            this.btnLpmLeftDoorOpen.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnLpmLeftDoorOpen.RootElement.AngleTransform = 0F;
            this.btnLpmLeftDoorOpen.RootElement.FlipText = false;
            this.btnLpmLeftDoorOpen.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnLpmLeftDoorOpen.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnLpmLeftDoorOpen.RootElement.Text = null;
            this.btnLpmLeftDoorOpen.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnLpmLeftDoorOpen.Size = new System.Drawing.Size(192, 49);
            this.btnLpmLeftDoorOpen.TabIndex = 2;
            this.btnLpmLeftDoorOpen.Tag = "LEFT";
            this.btnLpmLeftDoorOpen.Text = "DOOR OPEN";
            this.btnLpmLeftDoorOpen.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLpmLeftDoorOpen.ThemeName = "Breeze";
            this.btnLpmLeftDoorOpen.Click += new System.EventHandler(this.btnLpmDoorOpen_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftDoorOpen.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftDoorOpen.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftDoorOpen.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftDoorOpen.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftDoorOpen.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftDoorOpen.GetChildAt(0))).Text = "DOOR OPEN";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmLeftDoorOpen.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmLeftDoorOpen.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmLeftDoorOpen.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmLeftDoorOpen.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmLeftDoorOpen.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmLeftDoorOpen.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnLpmLeftClamp
            // 
            this.btnLpmLeftClamp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLpmLeftClamp.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnLpmLeftClamp.ForeColor = System.Drawing.Color.White;
            this.btnLpmLeftClamp.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLpmLeftClamp.Location = new System.Drawing.Point(5, 83);
            this.btnLpmLeftClamp.Name = "btnLpmLeftClamp";
            // 
            // 
            // 
            this.btnLpmLeftClamp.RootElement.AccessibleDescription = null;
            this.btnLpmLeftClamp.RootElement.AccessibleName = null;
            this.btnLpmLeftClamp.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnLpmLeftClamp.RootElement.AngleTransform = 0F;
            this.btnLpmLeftClamp.RootElement.FlipText = false;
            this.btnLpmLeftClamp.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnLpmLeftClamp.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnLpmLeftClamp.RootElement.Text = null;
            this.btnLpmLeftClamp.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnLpmLeftClamp.Size = new System.Drawing.Size(192, 49);
            this.btnLpmLeftClamp.TabIndex = 3;
            this.btnLpmLeftClamp.Tag = "LEFT";
            this.btnLpmLeftClamp.Text = "CLAMP";
            this.btnLpmLeftClamp.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLpmLeftClamp.ThemeName = "Breeze";
            this.btnLpmLeftClamp.Click += new System.EventHandler(this.btnLpmClamp_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftClamp.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftClamp.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftClamp.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftClamp.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftClamp.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftClamp.GetChildAt(0))).Text = "CLAMP";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmLeftClamp.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmLeftClamp.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmLeftClamp.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmLeftClamp.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmLeftClamp.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmLeftClamp.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtRFIDLeft
            // 
            this.txtRFIDLeft.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtRFIDLeft.Location = new System.Drawing.Point(71, 791);
            this.txtRFIDLeft.Name = "txtRFIDLeft";
            this.txtRFIDLeft.Size = new System.Drawing.Size(324, 29);
            this.txtRFIDLeft.TabIndex = 4;
            this.txtRFIDLeft.Text = "FOUPID";
            this.txtRFIDLeft.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(5, 786);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 35);
            this.label1.TabIndex = 5;
            this.label1.Text = "RFID";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // gridViewLpmLeftMapData
            // 
            this.gridViewLpmLeftMapData.Font = new System.Drawing.Font("맑은 고딕", 11.25F);
            this.gridViewLpmLeftMapData.Location = new System.Drawing.Point(5, 193);
            this.gridViewLpmLeftMapData.Name = "gridViewLpmLeftMapData";
            this.gridViewLpmLeftMapData.Padding = new System.Windows.Forms.Padding(0, 0, 0, 1);
            // 
            // 
            // 
            this.gridViewLpmLeftMapData.RootElement.Padding = new System.Windows.Forms.Padding(0, 0, 0, 1);
            this.gridViewLpmLeftMapData.Size = new System.Drawing.Size(390, 582);
            this.gridViewLpmLeftMapData.TabIndex = 6;
            this.gridViewLpmLeftMapData.Text = "radGridView1";
            this.gridViewLpmLeftMapData.ThemeName = "Office2007Black";
            this.gridViewLpmLeftMapData.CellClick += new Telerik.WinControls.UI.GridViewCellEventHandler(this.gridViewLpmLeftMapData_CellClick);
            // 
            // btnLpmLeftLoadCassette
            // 
            this.btnLpmLeftLoadCassette.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLpmLeftLoadCassette.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnLpmLeftLoadCassette.ForeColor = System.Drawing.Color.White;
            this.btnLpmLeftLoadCassette.Image = ((System.Drawing.Image)(resources.GetObject("btnLpmLeftLoadCassette.Image")));
            this.btnLpmLeftLoadCassette.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLpmLeftLoadCassette.Location = new System.Drawing.Point(203, 28);
            this.btnLpmLeftLoadCassette.Name = "btnLpmLeftLoadCassette";
            // 
            // 
            // 
            this.btnLpmLeftLoadCassette.RootElement.AccessibleDescription = null;
            this.btnLpmLeftLoadCassette.RootElement.AccessibleName = null;
            this.btnLpmLeftLoadCassette.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnLpmLeftLoadCassette.RootElement.AngleTransform = 0F;
            this.btnLpmLeftLoadCassette.RootElement.FlipText = false;
            this.btnLpmLeftLoadCassette.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnLpmLeftLoadCassette.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnLpmLeftLoadCassette.RootElement.Text = null;
            this.btnLpmLeftLoadCassette.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnLpmLeftLoadCassette.Size = new System.Drawing.Size(192, 49);
            this.btnLpmLeftLoadCassette.TabIndex = 7;
            this.btnLpmLeftLoadCassette.Tag = "LEFT";
            this.btnLpmLeftLoadCassette.Text = "LOAD FOUP";
            this.btnLpmLeftLoadCassette.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLpmLeftLoadCassette.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLpmLeftLoadCassette.ThemeName = "Breeze";
            this.btnLpmLeftLoadCassette.Click += new System.EventHandler(this.btn_LoadCassette_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftLoadCassette.GetChildAt(0))).Image = ((System.Drawing.Image)(resources.GetObject("resource.Image")));
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftLoadCassette.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftLoadCassette.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftLoadCassette.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftLoadCassette.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftLoadCassette.GetChildAt(0))).Text = "LOAD FOUP";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmLeftLoadCassette.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmLeftLoadCassette.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmLeftLoadCassette.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmLeftLoadCassette.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmLeftLoadCassette.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmLeftLoadCassette.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnLpmLeftInitialize
            // 
            this.btnLpmLeftInitialize.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLpmLeftInitialize.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnLpmLeftInitialize.ForeColor = System.Drawing.Color.White;
            this.btnLpmLeftInitialize.Image = ((System.Drawing.Image)(resources.GetObject("btnLpmLeftInitialize.Image")));
            this.btnLpmLeftInitialize.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLpmLeftInitialize.Location = new System.Drawing.Point(5, 28);
            this.btnLpmLeftInitialize.Name = "btnLpmLeftInitialize";
            // 
            // 
            // 
            this.btnLpmLeftInitialize.RootElement.AccessibleDescription = null;
            this.btnLpmLeftInitialize.RootElement.AccessibleName = null;
            this.btnLpmLeftInitialize.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnLpmLeftInitialize.RootElement.AngleTransform = 0F;
            this.btnLpmLeftInitialize.RootElement.FlipText = false;
            this.btnLpmLeftInitialize.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnLpmLeftInitialize.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnLpmLeftInitialize.RootElement.Text = null;
            this.btnLpmLeftInitialize.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnLpmLeftInitialize.Size = new System.Drawing.Size(192, 49);
            this.btnLpmLeftInitialize.TabIndex = 8;
            this.btnLpmLeftInitialize.Tag = "LEFT";
            this.btnLpmLeftInitialize.Text = "RESET && INITIALIZE";
            this.btnLpmLeftInitialize.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLpmLeftInitialize.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLpmLeftInitialize.ThemeName = "Breeze";
            this.btnLpmLeftInitialize.Click += new System.EventHandler(this.btnInit_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftInitialize.GetChildAt(0))).Image = ((System.Drawing.Image)(resources.GetObject("resource.Image1")));
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftInitialize.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftInitialize.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftInitialize.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftInitialize.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmLeftInitialize.GetChildAt(0))).Text = "RESET && INITIALIZE";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmLeftInitialize.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmLeftInitialize.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmLeftInitialize.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmLeftInitialize.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmLeftInitialize.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmLeftInitialize.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpLpmRight
            // 
            this.grpLpmRight.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.grpLpmRight.Controls.Add(this.btnLpmRightMoveZPos);
            this.grpLpmRight.Controls.Add(this.btnLpmRightDocking);
            this.grpLpmRight.Controls.Add(this.btnLpmRightDoorOpen);
            this.grpLpmRight.Controls.Add(this.btnLpmRightClamp);
            this.grpLpmRight.Controls.Add(this.txtRFIDRight);
            this.grpLpmRight.Controls.Add(this.label2);
            this.grpLpmRight.Controls.Add(this.gridViewLpmRightMapData);
            this.grpLpmRight.Controls.Add(this.btnLpmRightLoadCassette);
            this.grpLpmRight.Controls.Add(this.btnLpmRightInitialize);
            this.grpLpmRight.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpLpmRight.HeaderText = "LOADPORT - RIGHT";
            this.grpLpmRight.Location = new System.Drawing.Point(792, 91);
            this.grpLpmRight.Name = "grpLpmRight";
            // 
            // 
            // 
            this.grpLpmRight.RootElement.AccessibleDescription = null;
            this.grpLpmRight.RootElement.AccessibleName = null;
            this.grpLpmRight.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.grpLpmRight.RootElement.AngleTransform = 0F;
            this.grpLpmRight.RootElement.FlipText = false;
            this.grpLpmRight.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.grpLpmRight.RootElement.Padding = new System.Windows.Forms.Padding(2, 18, 2, 2);
            this.grpLpmRight.RootElement.Text = null;
            this.grpLpmRight.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.grpLpmRight.Size = new System.Drawing.Size(400, 832);
            this.grpLpmRight.TabIndex = 13;
            this.grpLpmRight.Text = "LOADPORT - RIGHT";
            this.grpLpmRight.ThemeName = "Breeze";
            // 
            // btnLpmRightMoveZPos
            // 
            this.btnLpmRightMoveZPos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLpmRightMoveZPos.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnLpmRightMoveZPos.ForeColor = System.Drawing.Color.White;
            this.btnLpmRightMoveZPos.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLpmRightMoveZPos.Location = new System.Drawing.Point(203, 138);
            this.btnLpmRightMoveZPos.Name = "btnLpmRightMoveZPos";
            // 
            // 
            // 
            this.btnLpmRightMoveZPos.RootElement.AccessibleDescription = null;
            this.btnLpmRightMoveZPos.RootElement.AccessibleName = null;
            this.btnLpmRightMoveZPos.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnLpmRightMoveZPos.RootElement.AngleTransform = 0F;
            this.btnLpmRightMoveZPos.RootElement.FlipText = false;
            this.btnLpmRightMoveZPos.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnLpmRightMoveZPos.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnLpmRightMoveZPos.RootElement.Text = null;
            this.btnLpmRightMoveZPos.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnLpmRightMoveZPos.Size = new System.Drawing.Size(192, 49);
            this.btnLpmRightMoveZPos.TabIndex = 0;
            this.btnLpmRightMoveZPos.Tag = "RIGHT";
            this.btnLpmRightMoveZPos.Text = "MOVE LOAD POS";
            this.btnLpmRightMoveZPos.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLpmRightMoveZPos.ThemeName = "Breeze";
            this.btnLpmRightMoveZPos.Click += new System.EventHandler(this.btnLpmMoveZPos_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightMoveZPos.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightMoveZPos.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightMoveZPos.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightMoveZPos.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightMoveZPos.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightMoveZPos.GetChildAt(0))).Text = "MOVE LOAD POS";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmRightMoveZPos.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmRightMoveZPos.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmRightMoveZPos.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmRightMoveZPos.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmRightMoveZPos.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmRightMoveZPos.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnLpmRightDocking
            // 
            this.btnLpmRightDocking.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLpmRightDocking.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnLpmRightDocking.ForeColor = System.Drawing.Color.White;
            this.btnLpmRightDocking.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLpmRightDocking.Location = new System.Drawing.Point(203, 83);
            this.btnLpmRightDocking.Name = "btnLpmRightDocking";
            // 
            // 
            // 
            this.btnLpmRightDocking.RootElement.AccessibleDescription = null;
            this.btnLpmRightDocking.RootElement.AccessibleName = null;
            this.btnLpmRightDocking.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnLpmRightDocking.RootElement.AngleTransform = 0F;
            this.btnLpmRightDocking.RootElement.FlipText = false;
            this.btnLpmRightDocking.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnLpmRightDocking.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnLpmRightDocking.RootElement.Text = null;
            this.btnLpmRightDocking.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnLpmRightDocking.Size = new System.Drawing.Size(192, 49);
            this.btnLpmRightDocking.TabIndex = 1;
            this.btnLpmRightDocking.Tag = "RIGHT";
            this.btnLpmRightDocking.Text = "DOCKING";
            this.btnLpmRightDocking.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLpmRightDocking.ThemeName = "Breeze";
            this.btnLpmRightDocking.Click += new System.EventHandler(this.btnLpmDocking_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightDocking.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightDocking.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightDocking.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightDocking.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightDocking.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightDocking.GetChildAt(0))).Text = "DOCKING";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmRightDocking.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmRightDocking.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmRightDocking.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmRightDocking.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmRightDocking.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmRightDocking.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnLpmRightDoorOpen
            // 
            this.btnLpmRightDoorOpen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLpmRightDoorOpen.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnLpmRightDoorOpen.ForeColor = System.Drawing.Color.White;
            this.btnLpmRightDoorOpen.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLpmRightDoorOpen.Location = new System.Drawing.Point(5, 138);
            this.btnLpmRightDoorOpen.Name = "btnLpmRightDoorOpen";
            // 
            // 
            // 
            this.btnLpmRightDoorOpen.RootElement.AccessibleDescription = null;
            this.btnLpmRightDoorOpen.RootElement.AccessibleName = null;
            this.btnLpmRightDoorOpen.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnLpmRightDoorOpen.RootElement.AngleTransform = 0F;
            this.btnLpmRightDoorOpen.RootElement.FlipText = false;
            this.btnLpmRightDoorOpen.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnLpmRightDoorOpen.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnLpmRightDoorOpen.RootElement.Text = null;
            this.btnLpmRightDoorOpen.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnLpmRightDoorOpen.Size = new System.Drawing.Size(192, 49);
            this.btnLpmRightDoorOpen.TabIndex = 2;
            this.btnLpmRightDoorOpen.Tag = "RIGHT";
            this.btnLpmRightDoorOpen.Text = "DOOR OPEN";
            this.btnLpmRightDoorOpen.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLpmRightDoorOpen.ThemeName = "Breeze";
            this.btnLpmRightDoorOpen.Click += new System.EventHandler(this.btnLpmDoorOpen_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightDoorOpen.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightDoorOpen.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightDoorOpen.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightDoorOpen.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightDoorOpen.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightDoorOpen.GetChildAt(0))).Text = "DOOR OPEN";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmRightDoorOpen.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmRightDoorOpen.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmRightDoorOpen.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmRightDoorOpen.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmRightDoorOpen.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmRightDoorOpen.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnLpmRightClamp
            // 
            this.btnLpmRightClamp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLpmRightClamp.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnLpmRightClamp.ForeColor = System.Drawing.Color.White;
            this.btnLpmRightClamp.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLpmRightClamp.Location = new System.Drawing.Point(5, 83);
            this.btnLpmRightClamp.Name = "btnLpmRightClamp";
            // 
            // 
            // 
            this.btnLpmRightClamp.RootElement.AccessibleDescription = null;
            this.btnLpmRightClamp.RootElement.AccessibleName = null;
            this.btnLpmRightClamp.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnLpmRightClamp.RootElement.AngleTransform = 0F;
            this.btnLpmRightClamp.RootElement.FlipText = false;
            this.btnLpmRightClamp.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnLpmRightClamp.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnLpmRightClamp.RootElement.Text = null;
            this.btnLpmRightClamp.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnLpmRightClamp.Size = new System.Drawing.Size(192, 49);
            this.btnLpmRightClamp.TabIndex = 3;
            this.btnLpmRightClamp.Tag = "RIGHT";
            this.btnLpmRightClamp.Text = "CLAMP";
            this.btnLpmRightClamp.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLpmRightClamp.ThemeName = "Breeze";
            this.btnLpmRightClamp.Click += new System.EventHandler(this.btnLpmClamp_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightClamp.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightClamp.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightClamp.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightClamp.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightClamp.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightClamp.GetChildAt(0))).Text = "CLAMP";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmRightClamp.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmRightClamp.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmRightClamp.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmRightClamp.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmRightClamp.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmRightClamp.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtRFIDRight
            // 
            this.txtRFIDRight.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtRFIDRight.Location = new System.Drawing.Point(71, 791);
            this.txtRFIDRight.Name = "txtRFIDRight";
            this.txtRFIDRight.Size = new System.Drawing.Size(324, 29);
            this.txtRFIDRight.TabIndex = 4;
            this.txtRFIDRight.Text = "FOUPID";
            this.txtRFIDRight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(5, 786);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 35);
            this.label2.TabIndex = 5;
            this.label2.Text = "RFID";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // gridViewLpmRightMapData
            // 
            this.gridViewLpmRightMapData.Font = new System.Drawing.Font("맑은 고딕", 11.25F);
            this.gridViewLpmRightMapData.Location = new System.Drawing.Point(5, 193);
            this.gridViewLpmRightMapData.Name = "gridViewLpmRightMapData";
            this.gridViewLpmRightMapData.Padding = new System.Windows.Forms.Padding(0, 0, 0, 1);
            // 
            // 
            // 
            this.gridViewLpmRightMapData.RootElement.Padding = new System.Windows.Forms.Padding(0, 0, 0, 1);
            this.gridViewLpmRightMapData.Size = new System.Drawing.Size(390, 582);
            this.gridViewLpmRightMapData.TabIndex = 6;
            this.gridViewLpmRightMapData.Text = "radGridView1";
            this.gridViewLpmRightMapData.ThemeName = "Office2007Black";
            this.gridViewLpmRightMapData.CellClick += new Telerik.WinControls.UI.GridViewCellEventHandler(this.gridViewLpmRightMapData_CellClick);
            // 
            // btnLpmRightLoadCassette
            // 
            this.btnLpmRightLoadCassette.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLpmRightLoadCassette.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnLpmRightLoadCassette.ForeColor = System.Drawing.Color.White;
            this.btnLpmRightLoadCassette.Image = ((System.Drawing.Image)(resources.GetObject("btnLpmRightLoadCassette.Image")));
            this.btnLpmRightLoadCassette.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLpmRightLoadCassette.Location = new System.Drawing.Point(203, 28);
            this.btnLpmRightLoadCassette.Name = "btnLpmRightLoadCassette";
            // 
            // 
            // 
            this.btnLpmRightLoadCassette.RootElement.AccessibleDescription = null;
            this.btnLpmRightLoadCassette.RootElement.AccessibleName = null;
            this.btnLpmRightLoadCassette.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnLpmRightLoadCassette.RootElement.AngleTransform = 0F;
            this.btnLpmRightLoadCassette.RootElement.FlipText = false;
            this.btnLpmRightLoadCassette.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnLpmRightLoadCassette.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnLpmRightLoadCassette.RootElement.Text = null;
            this.btnLpmRightLoadCassette.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnLpmRightLoadCassette.Size = new System.Drawing.Size(192, 49);
            this.btnLpmRightLoadCassette.TabIndex = 7;
            this.btnLpmRightLoadCassette.Tag = "RIGHT";
            this.btnLpmRightLoadCassette.Text = "LOAD FOUP";
            this.btnLpmRightLoadCassette.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLpmRightLoadCassette.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLpmRightLoadCassette.ThemeName = "Breeze";
            this.btnLpmRightLoadCassette.Click += new System.EventHandler(this.btn_LoadCassette_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightLoadCassette.GetChildAt(0))).Image = ((System.Drawing.Image)(resources.GetObject("resource.Image2")));
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightLoadCassette.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightLoadCassette.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightLoadCassette.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightLoadCassette.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightLoadCassette.GetChildAt(0))).Text = "LOAD FOUP";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmRightLoadCassette.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmRightLoadCassette.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmRightLoadCassette.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmRightLoadCassette.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmRightLoadCassette.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmRightLoadCassette.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnLpmRightInitialize
            // 
            this.btnLpmRightInitialize.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLpmRightInitialize.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnLpmRightInitialize.ForeColor = System.Drawing.Color.White;
            this.btnLpmRightInitialize.Image = ((System.Drawing.Image)(resources.GetObject("btnLpmRightInitialize.Image")));
            this.btnLpmRightInitialize.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLpmRightInitialize.Location = new System.Drawing.Point(5, 28);
            this.btnLpmRightInitialize.Name = "btnLpmRightInitialize";
            // 
            // 
            // 
            this.btnLpmRightInitialize.RootElement.AccessibleDescription = null;
            this.btnLpmRightInitialize.RootElement.AccessibleName = null;
            this.btnLpmRightInitialize.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnLpmRightInitialize.RootElement.AngleTransform = 0F;
            this.btnLpmRightInitialize.RootElement.FlipText = false;
            this.btnLpmRightInitialize.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnLpmRightInitialize.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnLpmRightInitialize.RootElement.Text = null;
            this.btnLpmRightInitialize.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnLpmRightInitialize.Size = new System.Drawing.Size(192, 49);
            this.btnLpmRightInitialize.TabIndex = 8;
            this.btnLpmRightInitialize.Tag = "RIGHT";
            this.btnLpmRightInitialize.Text = "RESET && INITIALIZE";
            this.btnLpmRightInitialize.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLpmRightInitialize.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLpmRightInitialize.ThemeName = "Breeze";
            this.btnLpmRightInitialize.Click += new System.EventHandler(this.btnInit_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightInitialize.GetChildAt(0))).Image = ((System.Drawing.Image)(resources.GetObject("resource.Image3")));
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightInitialize.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightInitialize.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightInitialize.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightInitialize.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmRightInitialize.GetChildAt(0))).Text = "RESET && INITIALIZE";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmRightInitialize.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmRightInitialize.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmRightInitialize.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmRightInitialize.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmRightInitialize.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmRightInitialize.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpMlcStatus
            // 
            this.grpMlcStatus.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.grpMlcStatus.Controls.Add(this.label4);
            this.grpMlcStatus.Controls.Add(this.lblStatusMlcInWafer);
            this.grpMlcStatus.Controls.Add(this.label65);
            this.grpMlcStatus.Controls.Add(this.lblStatusMlcDown);
            this.grpMlcStatus.Controls.Add(this.label68);
            this.grpMlcStatus.Controls.Add(this.lblStatusMlcUp);
            this.grpMlcStatus.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpMlcStatus.HeaderText = "MLC CHAMBER STATUS";
            this.grpMlcStatus.Location = new System.Drawing.Point(1198, 809);
            this.grpMlcStatus.Name = "grpMlcStatus";
            // 
            // 
            // 
            this.grpMlcStatus.RootElement.Padding = new System.Windows.Forms.Padding(2, 18, 2, 2);
            this.grpMlcStatus.Size = new System.Drawing.Size(282, 114);
            this.grpMlcStatus.TabIndex = 5;
            this.grpMlcStatus.Text = "MLC CHAMBER STATUS";
            this.grpMlcStatus.ThemeName = "Breeze";
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(96)))), ((int)(((byte)(146)))));
            this.label4.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label4.Location = new System.Drawing.Point(5, 29);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(93, 40);
            this.label4.TabIndex = 0;
            this.label4.Text = "IN WAFER";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStatusMlcInWafer
            // 
            this.lblStatusMlcInWafer.Font = new System.Drawing.Font("굴림", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblStatusMlcInWafer.ImageIndex = 0;
            this.lblStatusMlcInWafer.ImageList = this.ImgLstState;
            this.lblStatusMlcInWafer.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblStatusMlcInWafer.Location = new System.Drawing.Point(104, 29);
            this.lblStatusMlcInWafer.Name = "lblStatusMlcInWafer";
            this.lblStatusMlcInWafer.Size = new System.Drawing.Size(34, 40);
            this.lblStatusMlcInWafer.TabIndex = 1;
            // 
            // ImgLstState
            // 
            this.ImgLstState.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ImgLstState.ImageStream")));
            this.ImgLstState.TransparentColor = System.Drawing.Color.Transparent;
            this.ImgLstState.Images.SetKeyName(0, "01_GRAY_34.png");
            this.ImgLstState.Images.SetKeyName(1, "01_GREEN_34.png");
            this.ImgLstState.Images.SetKeyName(2, "01_RED_34.png");
            // 
            // label65
            // 
            this.label65.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(96)))), ((int)(((byte)(146)))));
            this.label65.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.label65.ForeColor = System.Drawing.Color.White;
            this.label65.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label65.Location = new System.Drawing.Point(144, 69);
            this.label65.Name = "label65";
            this.label65.Size = new System.Drawing.Size(93, 40);
            this.label65.TabIndex = 2;
            this.label65.Text = "CAP DOWN";
            this.label65.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStatusMlcDown
            // 
            this.lblStatusMlcDown.Font = new System.Drawing.Font("굴림", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblStatusMlcDown.ImageIndex = 0;
            this.lblStatusMlcDown.ImageList = this.ImgLstState;
            this.lblStatusMlcDown.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblStatusMlcDown.Location = new System.Drawing.Point(243, 69);
            this.lblStatusMlcDown.Name = "lblStatusMlcDown";
            this.lblStatusMlcDown.Size = new System.Drawing.Size(34, 40);
            this.lblStatusMlcDown.TabIndex = 3;
            // 
            // label68
            // 
            this.label68.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(96)))), ((int)(((byte)(146)))));
            this.label68.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.label68.ForeColor = System.Drawing.Color.White;
            this.label68.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label68.Location = new System.Drawing.Point(144, 29);
            this.label68.Name = "label68";
            this.label68.Size = new System.Drawing.Size(93, 40);
            this.label68.TabIndex = 4;
            this.label68.Text = "CAP UP";
            this.label68.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStatusMlcUp
            // 
            this.lblStatusMlcUp.Font = new System.Drawing.Font("굴림", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblStatusMlcUp.ImageIndex = 0;
            this.lblStatusMlcUp.ImageList = this.ImgLstState;
            this.lblStatusMlcUp.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblStatusMlcUp.Location = new System.Drawing.Point(243, 29);
            this.lblStatusMlcUp.Name = "lblStatusMlcUp";
            this.lblStatusMlcUp.Size = new System.Drawing.Size(34, 40);
            this.lblStatusMlcUp.TabIndex = 7;
            // 
            // grpArm
            // 
            this.grpArm.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.grpArm.Controls.Add(this.rdoArmDown);
            this.grpArm.Controls.Add(this.rdoArmUp);
            this.grpArm.Controls.Add(this.btnAwcCalibration);
            this.grpArm.Controls.Add(this.btnArmVccOff);
            this.grpArm.Controls.Add(this.btnArmPutWafer);
            this.grpArm.Controls.Add(this.btnArmGetWafer);
            this.grpArm.Controls.Add(this.btnArmMove);
            this.grpArm.Controls.Add(this.btnArmVccOn);
            this.grpArm.Controls.Add(this.numUDArmDestSlotID);
            this.grpArm.Controls.Add(this.cmbArmLocationDest);
            this.grpArm.Controls.Add(this.numUDArmSrcSlotID);
            this.grpArm.Controls.Add(this.btnArmMoveReady);
            this.grpArm.Controls.Add(this.btnArmInitialize);
            this.grpArm.Controls.Add(this.label3);
            this.grpArm.Controls.Add(this.cmbArmLocationSrc);
            this.grpArm.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpArm.HeaderText = "ARM";
            this.grpArm.Location = new System.Drawing.Point(1486, 91);
            this.grpArm.Name = "grpArm";
            // 
            // 
            // 
            this.grpArm.RootElement.AccessibleDescription = null;
            this.grpArm.RootElement.AccessibleName = null;
            this.grpArm.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.grpArm.RootElement.AngleTransform = 0F;
            this.grpArm.RootElement.FlipText = false;
            this.grpArm.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.grpArm.RootElement.Padding = new System.Windows.Forms.Padding(2, 18, 2, 2);
            this.grpArm.RootElement.Text = null;
            this.grpArm.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.grpArm.Size = new System.Drawing.Size(421, 395);
            this.grpArm.TabIndex = 12;
            this.grpArm.Text = "ARM";
            this.grpArm.ThemeName = "Breeze";
            // 
            // rdoArmDown
            // 
            this.rdoArmDown.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.rdoArmDown.ForeColor = System.Drawing.Color.White;
            this.rdoArmDown.Location = new System.Drawing.Point(288, 21);
            this.rdoArmDown.Name = "rdoArmDown";
            // 
            // 
            // 
            this.rdoArmDown.RootElement.AccessibleDescription = null;
            this.rdoArmDown.RootElement.AccessibleName = null;
            this.rdoArmDown.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.rdoArmDown.RootElement.AngleTransform = 0F;
            this.rdoArmDown.RootElement.FlipText = false;
            this.rdoArmDown.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.rdoArmDown.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.rdoArmDown.RootElement.Text = null;
            this.rdoArmDown.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.rdoArmDown.Size = new System.Drawing.Size(121, 25);
            this.rdoArmDown.TabIndex = 17;
            this.rdoArmDown.Text = "ARM DOWN";
            this.rdoArmDown.ToggleStateChanged += new Telerik.WinControls.UI.StateChangedEventHandler(this.rdoArm_ToggleStateChanged);
            // 
            // rdoArmUp
            // 
            this.rdoArmUp.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.rdoArmUp.ForeColor = System.Drawing.Color.White;
            this.rdoArmUp.Location = new System.Drawing.Point(190, 21);
            this.rdoArmUp.Name = "rdoArmUp";
            // 
            // 
            // 
            this.rdoArmUp.RootElement.AccessibleDescription = null;
            this.rdoArmUp.RootElement.AccessibleName = null;
            this.rdoArmUp.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.rdoArmUp.RootElement.AngleTransform = 0F;
            this.rdoArmUp.RootElement.FlipText = false;
            this.rdoArmUp.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.rdoArmUp.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.rdoArmUp.RootElement.Text = null;
            this.rdoArmUp.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.rdoArmUp.Size = new System.Drawing.Size(88, 25);
            this.rdoArmUp.TabIndex = 18;
            this.rdoArmUp.TabStop = true;
            this.rdoArmUp.Text = "ARM UP";
            this.rdoArmUp.ToggleState = Telerik.WinControls.Enumerations.ToggleState.On;
            this.rdoArmUp.ToggleStateChanged += new Telerik.WinControls.UI.StateChangedEventHandler(this.rdoArm_ToggleStateChanged);
            // 
            // btnAwcCalibration
            // 
            this.btnAwcCalibration.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAwcCalibration.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnAwcCalibration.ForeColor = System.Drawing.Color.White;
            this.btnAwcCalibration.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAwcCalibration.Location = new System.Drawing.Point(213, 325);
            this.btnAwcCalibration.Name = "btnAwcCalibration";
            // 
            // 
            // 
            this.btnAwcCalibration.RootElement.AccessibleDescription = null;
            this.btnAwcCalibration.RootElement.AccessibleName = null;
            this.btnAwcCalibration.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnAwcCalibration.RootElement.AngleTransform = 0F;
            this.btnAwcCalibration.RootElement.FlipText = false;
            this.btnAwcCalibration.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnAwcCalibration.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnAwcCalibration.RootElement.Text = null;
            this.btnAwcCalibration.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnAwcCalibration.Size = new System.Drawing.Size(202, 54);
            this.btnAwcCalibration.TabIndex = 5;
            this.btnAwcCalibration.Text = "AWC CALIBRATION";
            this.btnAwcCalibration.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAwcCalibration.ThemeName = "Breeze";
            this.btnAwcCalibration.Click += new System.EventHandler(this.BtnAwcCalibration_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnAwcCalibration.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnAwcCalibration.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnAwcCalibration.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnAwcCalibration.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnAwcCalibration.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnAwcCalibration.GetChildAt(0))).Text = "AWC CALIBRATION";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnAwcCalibration.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnAwcCalibration.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnAwcCalibration.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnAwcCalibration.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnAwcCalibration.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnAwcCalibration.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnArmVccOff
            // 
            this.btnArmVccOff.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnArmVccOff.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnArmVccOff.ForeColor = System.Drawing.Color.White;
            this.btnArmVccOff.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnArmVccOff.Location = new System.Drawing.Point(213, 193);
            this.btnArmVccOff.Name = "btnArmVccOff";
            // 
            // 
            // 
            this.btnArmVccOff.RootElement.AccessibleDescription = null;
            this.btnArmVccOff.RootElement.AccessibleName = null;
            this.btnArmVccOff.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnArmVccOff.RootElement.AngleTransform = 0F;
            this.btnArmVccOff.RootElement.FlipText = false;
            this.btnArmVccOff.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnArmVccOff.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnArmVccOff.RootElement.Text = null;
            this.btnArmVccOff.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnArmVccOff.Size = new System.Drawing.Size(202, 54);
            this.btnArmVccOff.TabIndex = 6;
            this.btnArmVccOff.Text = "ARM VACUUM OFF";
            this.btnArmVccOff.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnArmVccOff.ThemeName = "Breeze";
            this.btnArmVccOff.Click += new System.EventHandler(this.btnArmVccOff_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmVccOff.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmVccOff.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmVccOff.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmVccOff.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmVccOff.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmVccOff.GetChildAt(0))).Text = "ARM VACUUM OFF";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnArmVccOff.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnArmVccOff.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnArmVccOff.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnArmVccOff.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnArmVccOff.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnArmVccOff.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnArmPutWafer
            // 
            this.btnArmPutWafer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnArmPutWafer.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnArmPutWafer.ForeColor = System.Drawing.Color.White;
            this.btnArmPutWafer.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnArmPutWafer.Location = new System.Drawing.Point(213, 259);
            this.btnArmPutWafer.Name = "btnArmPutWafer";
            // 
            // 
            // 
            this.btnArmPutWafer.RootElement.AccessibleDescription = null;
            this.btnArmPutWafer.RootElement.AccessibleName = null;
            this.btnArmPutWafer.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnArmPutWafer.RootElement.AngleTransform = 0F;
            this.btnArmPutWafer.RootElement.FlipText = false;
            this.btnArmPutWafer.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnArmPutWafer.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnArmPutWafer.RootElement.Text = null;
            this.btnArmPutWafer.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnArmPutWafer.Size = new System.Drawing.Size(202, 54);
            this.btnArmPutWafer.TabIndex = 2;
            this.btnArmPutWafer.Text = "PUT WAFER";
            this.btnArmPutWafer.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnArmPutWafer.ThemeName = "Breeze";
            this.btnArmPutWafer.Click += new System.EventHandler(this.BtnArmPutWafer_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmPutWafer.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmPutWafer.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmPutWafer.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmPutWafer.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmPutWafer.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmPutWafer.GetChildAt(0))).Text = "PUT WAFER";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnArmPutWafer.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnArmPutWafer.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnArmPutWafer.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnArmPutWafer.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnArmPutWafer.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnArmPutWafer.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnArmGetWafer
            // 
            this.btnArmGetWafer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnArmGetWafer.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnArmGetWafer.ForeColor = System.Drawing.Color.White;
            this.btnArmGetWafer.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnArmGetWafer.Location = new System.Drawing.Point(5, 259);
            this.btnArmGetWafer.Name = "btnArmGetWafer";
            // 
            // 
            // 
            this.btnArmGetWafer.RootElement.AccessibleDescription = null;
            this.btnArmGetWafer.RootElement.AccessibleName = null;
            this.btnArmGetWafer.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnArmGetWafer.RootElement.AngleTransform = 0F;
            this.btnArmGetWafer.RootElement.FlipText = false;
            this.btnArmGetWafer.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnArmGetWafer.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnArmGetWafer.RootElement.Text = null;
            this.btnArmGetWafer.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnArmGetWafer.Size = new System.Drawing.Size(202, 54);
            this.btnArmGetWafer.TabIndex = 3;
            this.btnArmGetWafer.Text = "GET WAFER";
            this.btnArmGetWafer.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnArmGetWafer.ThemeName = "Breeze";
            this.btnArmGetWafer.Click += new System.EventHandler(this.btnArmGetWafer_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmGetWafer.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmGetWafer.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmGetWafer.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmGetWafer.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmGetWafer.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmGetWafer.GetChildAt(0))).Text = "GET WAFER";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnArmGetWafer.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnArmGetWafer.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnArmGetWafer.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnArmGetWafer.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnArmGetWafer.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnArmGetWafer.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnArmMove
            // 
            this.btnArmMove.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnArmMove.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnArmMove.ForeColor = System.Drawing.Color.White;
            this.btnArmMove.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnArmMove.Location = new System.Drawing.Point(5, 325);
            this.btnArmMove.Name = "btnArmMove";
            // 
            // 
            // 
            this.btnArmMove.RootElement.AccessibleDescription = null;
            this.btnArmMove.RootElement.AccessibleName = null;
            this.btnArmMove.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnArmMove.RootElement.AngleTransform = 0F;
            this.btnArmMove.RootElement.FlipText = false;
            this.btnArmMove.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnArmMove.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnArmMove.RootElement.Text = null;
            this.btnArmMove.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnArmMove.Size = new System.Drawing.Size(202, 54);
            this.btnArmMove.TabIndex = 4;
            this.btnArmMove.Text = "MOVE WAFER";
            this.btnArmMove.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnArmMove.ThemeName = "Breeze";
            this.btnArmMove.Click += new System.EventHandler(this.btnArmMove_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmMove.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmMove.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmMove.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmMove.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmMove.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmMove.GetChildAt(0))).Text = "MOVE WAFER";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnArmMove.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnArmMove.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnArmMove.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnArmMove.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnArmMove.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnArmMove.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnArmVccOn
            // 
            this.btnArmVccOn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnArmVccOn.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnArmVccOn.ForeColor = System.Drawing.Color.White;
            this.btnArmVccOn.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnArmVccOn.Location = new System.Drawing.Point(5, 193);
            this.btnArmVccOn.Name = "btnArmVccOn";
            // 
            // 
            // 
            this.btnArmVccOn.RootElement.AccessibleDescription = null;
            this.btnArmVccOn.RootElement.AccessibleName = null;
            this.btnArmVccOn.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnArmVccOn.RootElement.AngleTransform = 0F;
            this.btnArmVccOn.RootElement.FlipText = false;
            this.btnArmVccOn.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnArmVccOn.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnArmVccOn.RootElement.Text = null;
            this.btnArmVccOn.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnArmVccOn.Size = new System.Drawing.Size(202, 54);
            this.btnArmVccOn.TabIndex = 5;
            this.btnArmVccOn.Text = "ARM VACUUM ON";
            this.btnArmVccOn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnArmVccOn.ThemeName = "Breeze";
            this.btnArmVccOn.Click += new System.EventHandler(this.btnArmVccOn_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmVccOn.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmVccOn.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmVccOn.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmVccOn.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmVccOn.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmVccOn.GetChildAt(0))).Text = "ARM VACUUM ON";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnArmVccOn.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnArmVccOn.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnArmVccOn.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnArmVccOn.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnArmVccOn.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnArmVccOn.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // numUDArmDestSlotID
            // 
            this.numUDArmDestSlotID.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.numUDArmDestSlotID.Location = new System.Drawing.Point(368, 152);
            this.numUDArmDestSlotID.Maximum = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.numUDArmDestSlotID.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numUDArmDestSlotID.Name = "numUDArmDestSlotID";
            this.numUDArmDestSlotID.Size = new System.Drawing.Size(47, 29);
            this.numUDArmDestSlotID.TabIndex = 6;
            this.numUDArmDestSlotID.Tag = "ARM";
            this.numUDArmDestSlotID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numUDArmDestSlotID.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numUDArmDestSlotID.ValueChanged += new System.EventHandler(this.numUDArmDestSlotID_ValueChanged);
            // 
            // cmbArmLocationDest
            // 
            this.cmbArmLocationDest.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cmbArmLocationDest.FormattingEnabled = true;
            this.cmbArmLocationDest.Location = new System.Drawing.Point(190, 151);
            this.cmbArmLocationDest.Name = "cmbArmLocationDest";
            this.cmbArmLocationDest.Size = new System.Drawing.Size(172, 29);
            this.cmbArmLocationDest.TabIndex = 7;
            this.cmbArmLocationDest.SelectedIndexChanged += new System.EventHandler(this.cmbArmLocation_SelectedIndexChanged);
            // 
            // numUDArmSrcSlotID
            // 
            this.numUDArmSrcSlotID.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.numUDArmSrcSlotID.Location = new System.Drawing.Point(368, 75);
            this.numUDArmSrcSlotID.Maximum = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.numUDArmSrcSlotID.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numUDArmSrcSlotID.Name = "numUDArmSrcSlotID";
            this.numUDArmSrcSlotID.Size = new System.Drawing.Size(47, 29);
            this.numUDArmSrcSlotID.TabIndex = 8;
            this.numUDArmSrcSlotID.Tag = "ARM";
            this.numUDArmSrcSlotID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numUDArmSrcSlotID.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numUDArmSrcSlotID.ValueChanged += new System.EventHandler(this.numUDArmSrcSlotID_ValueChanged);
            // 
            // btnArmMoveReady
            // 
            this.btnArmMoveReady.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnArmMoveReady.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnArmMoveReady.ForeColor = System.Drawing.Color.White;
            this.btnArmMoveReady.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnArmMoveReady.Location = new System.Drawing.Point(5, 118);
            this.btnArmMoveReady.Name = "btnArmMoveReady";
            // 
            // 
            // 
            this.btnArmMoveReady.RootElement.AccessibleDescription = null;
            this.btnArmMoveReady.RootElement.AccessibleName = null;
            this.btnArmMoveReady.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnArmMoveReady.RootElement.AngleTransform = 0F;
            this.btnArmMoveReady.RootElement.FlipText = false;
            this.btnArmMoveReady.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnArmMoveReady.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnArmMoveReady.RootElement.Text = null;
            this.btnArmMoveReady.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnArmMoveReady.Size = new System.Drawing.Size(179, 62);
            this.btnArmMoveReady.TabIndex = 9;
            this.btnArmMoveReady.Text = "MOVE TO READY POS";
            this.btnArmMoveReady.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnArmMoveReady.ThemeName = "Breeze";
            this.btnArmMoveReady.Click += new System.EventHandler(this.btnArmMoveReady_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmMoveReady.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmMoveReady.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmMoveReady.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmMoveReady.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmMoveReady.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmMoveReady.GetChildAt(0))).Text = "MOVE TO READY POS";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnArmMoveReady.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnArmMoveReady.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnArmMoveReady.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnArmMoveReady.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnArmMoveReady.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnArmMoveReady.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnArmInitialize
            // 
            this.btnArmInitialize.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnArmInitialize.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnArmInitialize.ForeColor = System.Drawing.Color.White;
            this.btnArmInitialize.Image = ((System.Drawing.Image)(resources.GetObject("btnArmInitialize.Image")));
            this.btnArmInitialize.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnArmInitialize.Location = new System.Drawing.Point(5, 41);
            this.btnArmInitialize.Name = "btnArmInitialize";
            // 
            // 
            // 
            this.btnArmInitialize.RootElement.AccessibleDescription = null;
            this.btnArmInitialize.RootElement.AccessibleName = null;
            this.btnArmInitialize.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnArmInitialize.RootElement.AngleTransform = 0F;
            this.btnArmInitialize.RootElement.FlipText = false;
            this.btnArmInitialize.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnArmInitialize.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnArmInitialize.RootElement.Text = null;
            this.btnArmInitialize.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnArmInitialize.Size = new System.Drawing.Size(179, 62);
            this.btnArmInitialize.TabIndex = 10;
            this.btnArmInitialize.Tag = "ARM";
            this.btnArmInitialize.Text = "RESET && INITIALIZE";
            this.btnArmInitialize.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnArmInitialize.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnArmInitialize.ThemeName = "Breeze";
            this.btnArmInitialize.Click += new System.EventHandler(this.btnInit_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmInitialize.GetChildAt(0))).Image = ((System.Drawing.Image)(resources.GetObject("resource.Image4")));
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmInitialize.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmInitialize.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmInitialize.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmInitialize.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnArmInitialize.GetChildAt(0))).Text = "RESET && INITIALIZE";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnArmInitialize.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnArmInitialize.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnArmInitialize.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnArmInitialize.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnArmInitialize.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnArmInitialize.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label3.Location = new System.Drawing.Point(267, 111);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(36, 28);
            this.label3.TabIndex = 11;
            this.label3.Text = "To";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbArmLocationSrc
            // 
            this.cmbArmLocationSrc.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cmbArmLocationSrc.FormattingEnabled = true;
            this.cmbArmLocationSrc.Location = new System.Drawing.Point(190, 74);
            this.cmbArmLocationSrc.Name = "cmbArmLocationSrc";
            this.cmbArmLocationSrc.Size = new System.Drawing.Size(172, 29);
            this.cmbArmLocationSrc.TabIndex = 12;
            this.cmbArmLocationSrc.SelectedIndexChanged += new System.EventHandler(this.cmbArmLocation_SelectedIndexChanged);
            // 
            // btnInitializeAll
            // 
            this.btnInitializeAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInitializeAll.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnInitializeAll.ForeColor = System.Drawing.Color.White;
            this.btnInitializeAll.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnInitializeAll.Location = new System.Drawing.Point(1236, 11);
            this.btnInitializeAll.Name = "btnInitializeAll";
            // 
            // 
            // 
            this.btnInitializeAll.RootElement.AccessibleDescription = null;
            this.btnInitializeAll.RootElement.AccessibleName = null;
            this.btnInitializeAll.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnInitializeAll.RootElement.AngleTransform = 0F;
            this.btnInitializeAll.RootElement.FlipText = false;
            this.btnInitializeAll.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnInitializeAll.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnInitializeAll.RootElement.Text = null;
            this.btnInitializeAll.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnInitializeAll.Size = new System.Drawing.Size(163, 62);
            this.btnInitializeAll.TabIndex = 5;
            this.btnInitializeAll.Text = "INITIALIZE ALL";
            this.btnInitializeAll.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnInitializeAll.ThemeName = "Breeze";
            this.btnInitializeAll.Click += new System.EventHandler(this.btnInitializeAll_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnInitializeAll.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnInitializeAll.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnInitializeAll.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnInitializeAll.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnInitializeAll.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnInitializeAll.GetChildAt(0))).Text = "INITIALIZE ALL";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnInitializeAll.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnInitializeAll.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnInitializeAll.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnInitializeAll.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnInitializeAll.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnInitializeAll.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel_MainWindows
            // 
            this.panel_MainWindows.BackColor = System.Drawing.Color.Black;
            this.panel_MainWindows.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel_MainWindows.Controls.Add(this.btnClearError);
            this.panel_MainWindows.Controls.Add(this.btnDoorLock);
            this.panel_MainWindows.Controls.Add(this.btnEstop);
            this.panel_MainWindows.Controls.Add(this.lblRobotWaferStatus);
            this.panel_MainWindows.Controls.Add(this.btnClearWaferPos);
            this.panel_MainWindows.Controls.Add(this.btnInitializeAll);
            this.panel_MainWindows.Location = new System.Drawing.Point(0, 0);
            this.panel_MainWindows.Name = "panel_MainWindows";
            this.panel_MainWindows.Size = new System.Drawing.Size(1917, 85);
            this.panel_MainWindows.TabIndex = 11;
            // 
            // btnClearError
            // 
            this.btnClearError.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearError.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnClearError.ForeColor = System.Drawing.Color.White;
            this.btnClearError.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClearError.Location = new System.Drawing.Point(1574, 11);
            this.btnClearError.Name = "btnClearError";
            // 
            // 
            // 
            this.btnClearError.RootElement.AccessibleDescription = null;
            this.btnClearError.RootElement.AccessibleName = null;
            this.btnClearError.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnClearError.RootElement.AngleTransform = 0F;
            this.btnClearError.RootElement.FlipText = false;
            this.btnClearError.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnClearError.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnClearError.RootElement.Text = null;
            this.btnClearError.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnClearError.Size = new System.Drawing.Size(163, 62);
            this.btnClearError.TabIndex = 5;
            this.btnClearError.Text = "CLEAR ERROR";
            this.btnClearError.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClearError.ThemeName = "Breeze";
            this.btnClearError.Click += new System.EventHandler(this.btnClearError_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnClearError.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnClearError.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnClearError.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnClearError.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnClearError.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnClearError.GetChildAt(0))).Text = "CLEAR ERROR";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnClearError.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnClearError.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnClearError.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnClearError.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnClearError.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnClearError.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnDoorLock
            // 
            this.btnDoorLock.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDoorLock.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnDoorLock.ForeColor = System.Drawing.Color.White;
            this.btnDoorLock.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnDoorLock.Location = new System.Drawing.Point(1067, 11);
            this.btnDoorLock.Name = "btnDoorLock";
            // 
            // 
            // 
            this.btnDoorLock.RootElement.AccessibleDescription = null;
            this.btnDoorLock.RootElement.AccessibleName = null;
            this.btnDoorLock.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnDoorLock.RootElement.AngleTransform = 0F;
            this.btnDoorLock.RootElement.FlipText = false;
            this.btnDoorLock.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnDoorLock.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnDoorLock.RootElement.Text = null;
            this.btnDoorLock.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnDoorLock.Size = new System.Drawing.Size(163, 62);
            this.btnDoorLock.TabIndex = 0;
            this.btnDoorLock.Text = "DOOR LOCK OPEN";
            this.btnDoorLock.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDoorLock.ThemeName = "Breeze";
            this.btnDoorLock.Click += new System.EventHandler(this.btnDoorLock_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnDoorLock.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnDoorLock.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnDoorLock.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnDoorLock.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnDoorLock.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnDoorLock.GetChildAt(0))).Text = "DOOR LOCK OPEN";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnDoorLock.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnDoorLock.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnDoorLock.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnDoorLock.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnDoorLock.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnDoorLock.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnEstop
            // 
            this.btnEstop.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEstop.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnEstop.ForeColor = System.Drawing.Color.White;
            this.btnEstop.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnEstop.Location = new System.Drawing.Point(1743, 11);
            this.btnEstop.Name = "btnEstop";
            this.btnEstop.Size = new System.Drawing.Size(163, 62);
            this.btnEstop.TabIndex = 2;
            this.btnEstop.Text = "ESTOP";
            this.btnEstop.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnEstop.ThemeName = "Breeze";
            this.btnEstop.Click += new System.EventHandler(this.btnEstop_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnEstop.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnEstop.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnEstop.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnEstop.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnEstop.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnEstop.GetChildAt(0))).Text = "ESTOP";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnEstop.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnEstop.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnEstop.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnEstop.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnEstop.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnEstop.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblRobotWaferStatus
            // 
            this.lblRobotWaferStatus.BackColor = System.Drawing.Color.Black;
            this.lblRobotWaferStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblRobotWaferStatus.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblRobotWaferStatus.ForeColor = System.Drawing.Color.Gold;
            this.lblRobotWaferStatus.Location = new System.Drawing.Point(11, 11);
            this.lblRobotWaferStatus.Name = "lblRobotWaferStatus";
            this.lblRobotWaferStatus.Size = new System.Drawing.Size(1050, 62);
            this.lblRobotWaferStatus.TabIndex = 3;
            this.lblRobotWaferStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnClearWaferPos
            // 
            this.btnClearWaferPos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearWaferPos.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnClearWaferPos.ForeColor = System.Drawing.Color.White;
            this.btnClearWaferPos.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClearWaferPos.Location = new System.Drawing.Point(1405, 11);
            this.btnClearWaferPos.Name = "btnClearWaferPos";
            // 
            // 
            // 
            this.btnClearWaferPos.RootElement.AccessibleDescription = null;
            this.btnClearWaferPos.RootElement.AccessibleName = null;
            this.btnClearWaferPos.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnClearWaferPos.RootElement.AngleTransform = 0F;
            this.btnClearWaferPos.RootElement.FlipText = false;
            this.btnClearWaferPos.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnClearWaferPos.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnClearWaferPos.RootElement.Text = null;
            this.btnClearWaferPos.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnClearWaferPos.Size = new System.Drawing.Size(163, 62);
            this.btnClearWaferPos.TabIndex = 4;
            this.btnClearWaferPos.Text = "CLEAR WAFER POS";
            this.btnClearWaferPos.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClearWaferPos.ThemeName = "Breeze";
            this.btnClearWaferPos.Click += new System.EventHandler(this.btnClearWaferPos_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnClearWaferPos.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnClearWaferPos.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnClearWaferPos.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnClearWaferPos.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnClearWaferPos.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnClearWaferPos.GetChildAt(0))).Text = "CLEAR WAFER POS";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnClearWaferPos.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnClearWaferPos.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnClearWaferPos.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnClearWaferPos.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnClearWaferPos.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnClearWaferPos.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnRobotSetSpeed
            // 
            this.btnRobotSetSpeed.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRobotSetSpeed.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnRobotSetSpeed.ForeColor = System.Drawing.Color.White;
            this.btnRobotSetSpeed.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnRobotSetSpeed.Location = new System.Drawing.Point(5, 63);
            this.btnRobotSetSpeed.Name = "btnRobotSetSpeed";
            // 
            // 
            // 
            this.btnRobotSetSpeed.RootElement.AccessibleDescription = null;
            this.btnRobotSetSpeed.RootElement.AccessibleName = null;
            this.btnRobotSetSpeed.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnRobotSetSpeed.RootElement.AngleTransform = 0F;
            this.btnRobotSetSpeed.RootElement.FlipText = false;
            this.btnRobotSetSpeed.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnRobotSetSpeed.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnRobotSetSpeed.RootElement.Text = null;
            this.btnRobotSetSpeed.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnRobotSetSpeed.Size = new System.Drawing.Size(272, 51);
            this.btnRobotSetSpeed.TabIndex = 1;
            this.btnRobotSetSpeed.Text = "ROBOT SET SPEED";
            this.btnRobotSetSpeed.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRobotSetSpeed.ThemeName = "Breeze";
            this.btnRobotSetSpeed.Click += new System.EventHandler(this.btnRobotSetSpeed_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnRobotSetSpeed.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnRobotSetSpeed.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnRobotSetSpeed.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnRobotSetSpeed.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnRobotSetSpeed.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnRobotSetSpeed.GetChildAt(0))).Text = "ROBOT SET SPEED";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnRobotSetSpeed.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnRobotSetSpeed.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnRobotSetSpeed.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnRobotSetSpeed.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnRobotSetSpeed.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnRobotSetSpeed.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpWbs1Chamber
            // 
            this.grpWbs1Chamber.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.grpWbs1Chamber.Controls.Add(this.btnWbs1VccOff);
            this.grpWbs1Chamber.Controls.Add(this.btnWbs1VccOn);
            this.grpWbs1Chamber.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpWbs1Chamber.HeaderText = "WBS1 CHAMBER";
            this.grpWbs1Chamber.Location = new System.Drawing.Point(1486, 492);
            this.grpWbs1Chamber.Name = "grpWbs1Chamber";
            // 
            // 
            // 
            this.grpWbs1Chamber.RootElement.AccessibleDescription = null;
            this.grpWbs1Chamber.RootElement.AccessibleName = null;
            this.grpWbs1Chamber.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.grpWbs1Chamber.RootElement.AngleTransform = 0F;
            this.grpWbs1Chamber.RootElement.FlipText = false;
            this.grpWbs1Chamber.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.grpWbs1Chamber.RootElement.Padding = new System.Windows.Forms.Padding(2, 18, 2, 2);
            this.grpWbs1Chamber.RootElement.Text = null;
            this.grpWbs1Chamber.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.grpWbs1Chamber.Size = new System.Drawing.Size(421, 95);
            this.grpWbs1Chamber.TabIndex = 10;
            this.grpWbs1Chamber.Text = "WBS1 CHAMBER";
            this.grpWbs1Chamber.ThemeName = "Breeze";
            // 
            // btnWbs1VccOff
            // 
            this.btnWbs1VccOff.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnWbs1VccOff.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnWbs1VccOff.ForeColor = System.Drawing.Color.White;
            this.btnWbs1VccOff.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnWbs1VccOff.Location = new System.Drawing.Point(213, 33);
            this.btnWbs1VccOff.Name = "btnWbs1VccOff";
            // 
            // 
            // 
            this.btnWbs1VccOff.RootElement.AccessibleDescription = null;
            this.btnWbs1VccOff.RootElement.AccessibleName = null;
            this.btnWbs1VccOff.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnWbs1VccOff.RootElement.AngleTransform = 0F;
            this.btnWbs1VccOff.RootElement.FlipText = false;
            this.btnWbs1VccOff.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnWbs1VccOff.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnWbs1VccOff.RootElement.Text = null;
            this.btnWbs1VccOff.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnWbs1VccOff.Size = new System.Drawing.Size(202, 54);
            this.btnWbs1VccOff.TabIndex = 2;
            this.btnWbs1VccOff.Text = "VACUUM OFF";
            this.btnWbs1VccOff.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnWbs1VccOff.ThemeName = "Breeze";
            this.btnWbs1VccOff.Click += new System.EventHandler(this.btnWbs1VccOff_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnWbs1VccOff.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnWbs1VccOff.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnWbs1VccOff.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnWbs1VccOff.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnWbs1VccOff.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnWbs1VccOff.GetChildAt(0))).Text = "VACUUM OFF";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnWbs1VccOff.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnWbs1VccOff.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnWbs1VccOff.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnWbs1VccOff.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnWbs1VccOff.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnWbs1VccOff.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnWbs1VccOn
            // 
            this.btnWbs1VccOn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnWbs1VccOn.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnWbs1VccOn.ForeColor = System.Drawing.Color.White;
            this.btnWbs1VccOn.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnWbs1VccOn.Location = new System.Drawing.Point(5, 33);
            this.btnWbs1VccOn.Name = "btnWbs1VccOn";
            // 
            // 
            // 
            this.btnWbs1VccOn.RootElement.AccessibleDescription = null;
            this.btnWbs1VccOn.RootElement.AccessibleName = null;
            this.btnWbs1VccOn.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnWbs1VccOn.RootElement.AngleTransform = 0F;
            this.btnWbs1VccOn.RootElement.FlipText = false;
            this.btnWbs1VccOn.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnWbs1VccOn.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnWbs1VccOn.RootElement.Text = null;
            this.btnWbs1VccOn.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnWbs1VccOn.Size = new System.Drawing.Size(202, 54);
            this.btnWbs1VccOn.TabIndex = 3;
            this.btnWbs1VccOn.Text = "VACUUM ON";
            this.btnWbs1VccOn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnWbs1VccOn.ThemeName = "Breeze";
            this.btnWbs1VccOn.Click += new System.EventHandler(this.btnWbs1VccOn_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnWbs1VccOn.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnWbs1VccOn.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnWbs1VccOn.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnWbs1VccOn.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnWbs1VccOn.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnWbs1VccOn.GetChildAt(0))).Text = "VACUUM ON";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnWbs1VccOn.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnWbs1VccOn.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnWbs1VccOn.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnWbs1VccOn.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnWbs1VccOn.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnWbs1VccOn.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpWbs2Chamber
            // 
            this.grpWbs2Chamber.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.grpWbs2Chamber.Controls.Add(this.btnWbs2VccOff);
            this.grpWbs2Chamber.Controls.Add(this.btnWbs2VccOn);
            this.grpWbs2Chamber.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpWbs2Chamber.HeaderText = "WBS2 CHAMBER";
            this.grpWbs2Chamber.Location = new System.Drawing.Point(1486, 593);
            this.grpWbs2Chamber.Name = "grpWbs2Chamber";
            // 
            // 
            // 
            this.grpWbs2Chamber.RootElement.AccessibleDescription = null;
            this.grpWbs2Chamber.RootElement.AccessibleName = null;
            this.grpWbs2Chamber.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.grpWbs2Chamber.RootElement.AngleTransform = 0F;
            this.grpWbs2Chamber.RootElement.FlipText = false;
            this.grpWbs2Chamber.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.grpWbs2Chamber.RootElement.Padding = new System.Windows.Forms.Padding(2, 18, 2, 2);
            this.grpWbs2Chamber.RootElement.Text = null;
            this.grpWbs2Chamber.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.grpWbs2Chamber.Size = new System.Drawing.Size(421, 95);
            this.grpWbs2Chamber.TabIndex = 9;
            this.grpWbs2Chamber.Text = "WBS2 CHAMBER";
            this.grpWbs2Chamber.ThemeName = "Breeze";
            // 
            // btnWbs2VccOff
            // 
            this.btnWbs2VccOff.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnWbs2VccOff.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnWbs2VccOff.ForeColor = System.Drawing.Color.White;
            this.btnWbs2VccOff.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnWbs2VccOff.Location = new System.Drawing.Point(213, 33);
            this.btnWbs2VccOff.Name = "btnWbs2VccOff";
            // 
            // 
            // 
            this.btnWbs2VccOff.RootElement.AccessibleDescription = null;
            this.btnWbs2VccOff.RootElement.AccessibleName = null;
            this.btnWbs2VccOff.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnWbs2VccOff.RootElement.AngleTransform = 0F;
            this.btnWbs2VccOff.RootElement.FlipText = false;
            this.btnWbs2VccOff.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnWbs2VccOff.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnWbs2VccOff.RootElement.Text = null;
            this.btnWbs2VccOff.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnWbs2VccOff.Size = new System.Drawing.Size(202, 54);
            this.btnWbs2VccOff.TabIndex = 2;
            this.btnWbs2VccOff.Text = "VACUUM OFF";
            this.btnWbs2VccOff.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnWbs2VccOff.ThemeName = "Breeze";
            this.btnWbs2VccOff.Click += new System.EventHandler(this.btnWbs2VccOff_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnWbs2VccOff.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnWbs2VccOff.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnWbs2VccOff.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnWbs2VccOff.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnWbs2VccOff.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnWbs2VccOff.GetChildAt(0))).Text = "VACUUM OFF";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnWbs2VccOff.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnWbs2VccOff.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnWbs2VccOff.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnWbs2VccOff.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnWbs2VccOff.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnWbs2VccOff.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnWbs2VccOn
            // 
            this.btnWbs2VccOn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnWbs2VccOn.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnWbs2VccOn.ForeColor = System.Drawing.Color.White;
            this.btnWbs2VccOn.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnWbs2VccOn.Location = new System.Drawing.Point(5, 33);
            this.btnWbs2VccOn.Name = "btnWbs2VccOn";
            // 
            // 
            // 
            this.btnWbs2VccOn.RootElement.AccessibleDescription = null;
            this.btnWbs2VccOn.RootElement.AccessibleName = null;
            this.btnWbs2VccOn.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnWbs2VccOn.RootElement.AngleTransform = 0F;
            this.btnWbs2VccOn.RootElement.FlipText = false;
            this.btnWbs2VccOn.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnWbs2VccOn.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnWbs2VccOn.RootElement.Text = null;
            this.btnWbs2VccOn.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnWbs2VccOn.Size = new System.Drawing.Size(202, 54);
            this.btnWbs2VccOn.TabIndex = 3;
            this.btnWbs2VccOn.Text = "VACUUM ON";
            this.btnWbs2VccOn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnWbs2VccOn.ThemeName = "Breeze";
            this.btnWbs2VccOn.Click += new System.EventHandler(this.btnWbs2VccOn_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnWbs2VccOn.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnWbs2VccOn.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnWbs2VccOn.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnWbs2VccOn.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnWbs2VccOn.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnWbs2VccOn.GetChildAt(0))).Text = "VACUUM ON";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnWbs2VccOn.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnWbs2VccOn.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnWbs2VccOn.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnWbs2VccOn.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnWbs2VccOn.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnWbs2VccOn.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpMlcChamber
            // 
            this.grpMlcChamber.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.grpMlcChamber.Controls.Add(this.btnMlcCenteringClose);
            this.grpMlcChamber.Controls.Add(this.btnMlcCenteringOpen);
            this.grpMlcChamber.Controls.Add(this.btnMlcCalibration);
            this.grpMlcChamber.Controls.Add(this.btnMlcZeroSet);
            this.grpMlcChamber.Controls.Add(this.btnMlcCapClose);
            this.grpMlcChamber.Controls.Add(this.btnMlcCapOpen);
            this.grpMlcChamber.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpMlcChamber.HeaderText = "MLC CHAMBER";
            this.grpMlcChamber.Location = new System.Drawing.Point(1486, 699);
            this.grpMlcChamber.Name = "grpMlcChamber";
            // 
            // 
            // 
            this.grpMlcChamber.RootElement.AccessibleDescription = null;
            this.grpMlcChamber.RootElement.AccessibleName = null;
            this.grpMlcChamber.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.grpMlcChamber.RootElement.AngleTransform = 0F;
            this.grpMlcChamber.RootElement.FlipText = false;
            this.grpMlcChamber.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.grpMlcChamber.RootElement.Padding = new System.Windows.Forms.Padding(2, 18, 2, 2);
            this.grpMlcChamber.RootElement.Text = null;
            this.grpMlcChamber.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.grpMlcChamber.Size = new System.Drawing.Size(421, 224);
            this.grpMlcChamber.TabIndex = 8;
            this.grpMlcChamber.Text = "MLC CHAMBER";
            this.grpMlcChamber.ThemeName = "Breeze";
            // 
            // btnMlcCenteringClose
            // 
            this.btnMlcCenteringClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMlcCenteringClose.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnMlcCenteringClose.ForeColor = System.Drawing.Color.White;
            this.btnMlcCenteringClose.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnMlcCenteringClose.Location = new System.Drawing.Point(213, 93);
            this.btnMlcCenteringClose.Name = "btnMlcCenteringClose";
            // 
            // 
            // 
            this.btnMlcCenteringClose.RootElement.AccessibleDescription = null;
            this.btnMlcCenteringClose.RootElement.AccessibleName = null;
            this.btnMlcCenteringClose.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnMlcCenteringClose.RootElement.AngleTransform = 0F;
            this.btnMlcCenteringClose.RootElement.FlipText = false;
            this.btnMlcCenteringClose.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnMlcCenteringClose.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnMlcCenteringClose.RootElement.Text = null;
            this.btnMlcCenteringClose.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnMlcCenteringClose.Size = new System.Drawing.Size(202, 54);
            this.btnMlcCenteringClose.TabIndex = 9;
            this.btnMlcCenteringClose.Text = "CENTERING CLOSE";
            this.btnMlcCenteringClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnMlcCenteringClose.ThemeName = "Breeze";
            this.btnMlcCenteringClose.Click += new System.EventHandler(this.btnMlcCenteringClose_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCenteringClose.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCenteringClose.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCenteringClose.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCenteringClose.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCenteringClose.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCenteringClose.GetChildAt(0))).Text = "CENTERING CLOSE";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnMlcCenteringClose.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnMlcCenteringClose.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnMlcCenteringClose.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnMlcCenteringClose.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnMlcCenteringClose.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnMlcCenteringClose.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnMlcCenteringOpen
            // 
            this.btnMlcCenteringOpen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMlcCenteringOpen.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnMlcCenteringOpen.ForeColor = System.Drawing.Color.White;
            this.btnMlcCenteringOpen.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnMlcCenteringOpen.Location = new System.Drawing.Point(5, 93);
            this.btnMlcCenteringOpen.Name = "btnMlcCenteringOpen";
            // 
            // 
            // 
            this.btnMlcCenteringOpen.RootElement.AccessibleDescription = null;
            this.btnMlcCenteringOpen.RootElement.AccessibleName = null;
            this.btnMlcCenteringOpen.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnMlcCenteringOpen.RootElement.AngleTransform = 0F;
            this.btnMlcCenteringOpen.RootElement.FlipText = false;
            this.btnMlcCenteringOpen.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnMlcCenteringOpen.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnMlcCenteringOpen.RootElement.Text = null;
            this.btnMlcCenteringOpen.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnMlcCenteringOpen.Size = new System.Drawing.Size(202, 54);
            this.btnMlcCenteringOpen.TabIndex = 10;
            this.btnMlcCenteringOpen.Text = "CENTERING OPEN";
            this.btnMlcCenteringOpen.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnMlcCenteringOpen.ThemeName = "Breeze";
            this.btnMlcCenteringOpen.Click += new System.EventHandler(this.btnMlcCenteringOpen_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCenteringOpen.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCenteringOpen.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCenteringOpen.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCenteringOpen.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCenteringOpen.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCenteringOpen.GetChildAt(0))).Text = "CENTERING OPEN";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnMlcCenteringOpen.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnMlcCenteringOpen.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnMlcCenteringOpen.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnMlcCenteringOpen.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnMlcCenteringOpen.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnMlcCenteringOpen.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnMlcCalibration
            // 
            this.btnMlcCalibration.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMlcCalibration.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnMlcCalibration.ForeColor = System.Drawing.Color.White;
            this.btnMlcCalibration.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnMlcCalibration.Location = new System.Drawing.Point(213, 153);
            this.btnMlcCalibration.Name = "btnMlcCalibration";
            // 
            // 
            // 
            this.btnMlcCalibration.RootElement.AccessibleDescription = null;
            this.btnMlcCalibration.RootElement.AccessibleName = null;
            this.btnMlcCalibration.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnMlcCalibration.RootElement.AngleTransform = 0F;
            this.btnMlcCalibration.RootElement.FlipText = false;
            this.btnMlcCalibration.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnMlcCalibration.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnMlcCalibration.RootElement.Text = null;
            this.btnMlcCalibration.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnMlcCalibration.Size = new System.Drawing.Size(202, 54);
            this.btnMlcCalibration.TabIndex = 1;
            this.btnMlcCalibration.Text = "CALIBRATION";
            this.btnMlcCalibration.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnMlcCalibration.ThemeName = "Breeze";
            this.btnMlcCalibration.Click += new System.EventHandler(this.BtnMlcCalibration_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCalibration.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCalibration.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCalibration.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCalibration.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCalibration.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCalibration.GetChildAt(0))).Text = "CALIBRATION";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnMlcCalibration.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnMlcCalibration.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnMlcCalibration.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnMlcCalibration.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnMlcCalibration.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnMlcCalibration.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnMlcZeroSet
            // 
            this.btnMlcZeroSet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMlcZeroSet.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnMlcZeroSet.ForeColor = System.Drawing.Color.White;
            this.btnMlcZeroSet.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnMlcZeroSet.Location = new System.Drawing.Point(5, 153);
            this.btnMlcZeroSet.Name = "btnMlcZeroSet";
            // 
            // 
            // 
            this.btnMlcZeroSet.RootElement.AccessibleDescription = null;
            this.btnMlcZeroSet.RootElement.AccessibleName = null;
            this.btnMlcZeroSet.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnMlcZeroSet.RootElement.AngleTransform = 0F;
            this.btnMlcZeroSet.RootElement.FlipText = false;
            this.btnMlcZeroSet.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnMlcZeroSet.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnMlcZeroSet.RootElement.Text = null;
            this.btnMlcZeroSet.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnMlcZeroSet.Size = new System.Drawing.Size(202, 54);
            this.btnMlcZeroSet.TabIndex = 2;
            this.btnMlcZeroSet.Text = "ZERO SET";
            this.btnMlcZeroSet.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnMlcZeroSet.ThemeName = "Breeze";
            this.btnMlcZeroSet.Click += new System.EventHandler(this.btnMlcZeroSet_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcZeroSet.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcZeroSet.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcZeroSet.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcZeroSet.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcZeroSet.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcZeroSet.GetChildAt(0))).Text = "ZERO SET";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnMlcZeroSet.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnMlcZeroSet.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnMlcZeroSet.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnMlcZeroSet.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnMlcZeroSet.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnMlcZeroSet.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnMlcCapClose
            // 
            this.btnMlcCapClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMlcCapClose.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnMlcCapClose.ForeColor = System.Drawing.Color.White;
            this.btnMlcCapClose.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnMlcCapClose.Location = new System.Drawing.Point(213, 33);
            this.btnMlcCapClose.Name = "btnMlcCapClose";
            // 
            // 
            // 
            this.btnMlcCapClose.RootElement.AccessibleDescription = null;
            this.btnMlcCapClose.RootElement.AccessibleName = null;
            this.btnMlcCapClose.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnMlcCapClose.RootElement.AngleTransform = 0F;
            this.btnMlcCapClose.RootElement.FlipText = false;
            this.btnMlcCapClose.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnMlcCapClose.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnMlcCapClose.RootElement.Text = null;
            this.btnMlcCapClose.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnMlcCapClose.Size = new System.Drawing.Size(202, 54);
            this.btnMlcCapClose.TabIndex = 7;
            this.btnMlcCapClose.Text = "CAP CLOSE";
            this.btnMlcCapClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnMlcCapClose.ThemeName = "Breeze";
            this.btnMlcCapClose.Click += new System.EventHandler(this.btnMlcCapClose_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCapClose.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCapClose.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCapClose.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCapClose.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCapClose.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCapClose.GetChildAt(0))).Text = "CAP CLOSE";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnMlcCapClose.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnMlcCapClose.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnMlcCapClose.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnMlcCapClose.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnMlcCapClose.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnMlcCapClose.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnMlcCapOpen
            // 
            this.btnMlcCapOpen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMlcCapOpen.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnMlcCapOpen.ForeColor = System.Drawing.Color.White;
            this.btnMlcCapOpen.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnMlcCapOpen.Location = new System.Drawing.Point(5, 33);
            this.btnMlcCapOpen.Name = "btnMlcCapOpen";
            // 
            // 
            // 
            this.btnMlcCapOpen.RootElement.AccessibleDescription = null;
            this.btnMlcCapOpen.RootElement.AccessibleName = null;
            this.btnMlcCapOpen.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnMlcCapOpen.RootElement.AngleTransform = 0F;
            this.btnMlcCapOpen.RootElement.FlipText = false;
            this.btnMlcCapOpen.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnMlcCapOpen.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnMlcCapOpen.RootElement.Text = null;
            this.btnMlcCapOpen.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnMlcCapOpen.Size = new System.Drawing.Size(202, 54);
            this.btnMlcCapOpen.TabIndex = 8;
            this.btnMlcCapOpen.Text = "CAP OPEN";
            this.btnMlcCapOpen.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnMlcCapOpen.ThemeName = "Breeze";
            this.btnMlcCapOpen.Click += new System.EventHandler(this.btnMlcCapOpen_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCapOpen.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCapOpen.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCapOpen.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCapOpen.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCapOpen.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnMlcCapOpen.GetChildAt(0))).Text = "CAP OPEN";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnMlcCapOpen.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnMlcCapOpen.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnMlcCapOpen.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnMlcCapOpen.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnMlcCapOpen.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnMlcCapOpen.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpWbs2Status
            // 
            this.grpWbs2Status.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.grpWbs2Status.Controls.Add(this.label52);
            this.grpWbs2Status.Controls.Add(this.lblStatusWbs2InWafer);
            this.grpWbs2Status.Controls.Add(this.label56);
            this.grpWbs2Status.Controls.Add(this.lblStatusWbs2Vacuum);
            this.grpWbs2Status.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpWbs2Status.HeaderText = "WBS2 CHAMBER STATUS";
            this.grpWbs2Status.Location = new System.Drawing.Point(1198, 729);
            this.grpWbs2Status.Name = "grpWbs2Status";
            // 
            // 
            // 
            this.grpWbs2Status.RootElement.Padding = new System.Windows.Forms.Padding(2, 18, 2, 2);
            this.grpWbs2Status.Size = new System.Drawing.Size(282, 74);
            this.grpWbs2Status.TabIndex = 6;
            this.grpWbs2Status.Text = "WBS2 CHAMBER STATUS";
            this.grpWbs2Status.ThemeName = "Breeze";
            // 
            // label52
            // 
            this.label52.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(96)))), ((int)(((byte)(146)))));
            this.label52.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.label52.ForeColor = System.Drawing.Color.White;
            this.label52.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label52.Location = new System.Drawing.Point(5, 29);
            this.label52.Name = "label52";
            this.label52.Size = new System.Drawing.Size(93, 40);
            this.label52.TabIndex = 6;
            this.label52.Text = "IN WAFER";
            this.label52.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStatusWbs2InWafer
            // 
            this.lblStatusWbs2InWafer.Font = new System.Drawing.Font("굴림", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblStatusWbs2InWafer.ImageIndex = 0;
            this.lblStatusWbs2InWafer.ImageList = this.ImgLstState;
            this.lblStatusWbs2InWafer.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblStatusWbs2InWafer.Location = new System.Drawing.Point(104, 29);
            this.lblStatusWbs2InWafer.Name = "lblStatusWbs2InWafer";
            this.lblStatusWbs2InWafer.Size = new System.Drawing.Size(34, 40);
            this.lblStatusWbs2InWafer.TabIndex = 7;
            // 
            // label56
            // 
            this.label56.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(96)))), ((int)(((byte)(146)))));
            this.label56.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.label56.ForeColor = System.Drawing.Color.White;
            this.label56.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label56.Location = new System.Drawing.Point(144, 29);
            this.label56.Name = "label56";
            this.label56.Size = new System.Drawing.Size(93, 40);
            this.label56.TabIndex = 10;
            this.label56.Text = "CHUCK VACUUM";
            this.label56.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStatusWbs2Vacuum
            // 
            this.lblStatusWbs2Vacuum.Font = new System.Drawing.Font("굴림", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblStatusWbs2Vacuum.ImageIndex = 0;
            this.lblStatusWbs2Vacuum.ImageList = this.ImgLstState;
            this.lblStatusWbs2Vacuum.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblStatusWbs2Vacuum.Location = new System.Drawing.Point(243, 29);
            this.lblStatusWbs2Vacuum.Name = "lblStatusWbs2Vacuum";
            this.lblStatusWbs2Vacuum.Size = new System.Drawing.Size(34, 40);
            this.lblStatusWbs2Vacuum.TabIndex = 12;
            // 
            // grpRobot
            // 
            this.grpRobot.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.grpRobot.Controls.Add(this.cmbArmSpeed);
            this.grpRobot.Controls.Add(this.btnRobotSetSpeed);
            this.grpRobot.Controls.Add(this.label101);
            this.grpRobot.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpRobot.HeaderText = "ROBOT SETTING";
            this.grpRobot.Location = new System.Drawing.Point(1198, 440);
            this.grpRobot.Name = "grpRobot";
            // 
            // 
            // 
            this.grpRobot.RootElement.AccessibleDescription = null;
            this.grpRobot.RootElement.AccessibleName = null;
            this.grpRobot.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.grpRobot.RootElement.AngleTransform = 0F;
            this.grpRobot.RootElement.FlipText = false;
            this.grpRobot.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.grpRobot.RootElement.Padding = new System.Windows.Forms.Padding(2, 18, 2, 2);
            this.grpRobot.RootElement.Text = null;
            this.grpRobot.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.grpRobot.Size = new System.Drawing.Size(282, 122);
            this.grpRobot.TabIndex = 7;
            this.grpRobot.Text = "ROBOT SETTING";
            this.grpRobot.ThemeName = "Breeze";
            // 
            // cmbArmSpeed
            // 
            this.cmbArmSpeed.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cmbArmSpeed.FormattingEnabled = true;
            this.cmbArmSpeed.Location = new System.Drawing.Point(191, 29);
            this.cmbArmSpeed.Name = "cmbArmSpeed";
            this.cmbArmSpeed.Size = new System.Drawing.Size(86, 29);
            this.cmbArmSpeed.TabIndex = 14;
            // 
            // label101
            // 
            this.label101.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label101.ForeColor = System.Drawing.Color.White;
            this.label101.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label101.Location = new System.Drawing.Point(5, 28);
            this.label101.Name = "label101";
            this.label101.Size = new System.Drawing.Size(180, 29);
            this.label101.TabIndex = 7;
            this.label101.Text = "Move Speed :";
            this.label101.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grpWbs1Status
            // 
            this.grpWbs1Status.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.grpWbs1Status.Controls.Add(this.label12);
            this.grpWbs1Status.Controls.Add(this.lblStatusWbs1InWafer);
            this.grpWbs1Status.Controls.Add(this.label19);
            this.grpWbs1Status.Controls.Add(this.lblStatusWbs1Vacuum);
            this.grpWbs1Status.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpWbs1Status.HeaderText = "WBS1 CHAMBER STATUS";
            this.grpWbs1Status.Location = new System.Drawing.Point(1198, 568);
            this.grpWbs1Status.Name = "grpWbs1Status";
            // 
            // 
            // 
            this.grpWbs1Status.RootElement.Padding = new System.Windows.Forms.Padding(2, 18, 2, 2);
            this.grpWbs1Status.Size = new System.Drawing.Size(282, 75);
            this.grpWbs1Status.TabIndex = 3;
            this.grpWbs1Status.Text = "WBS1 CHAMBER STATUS";
            this.grpWbs1Status.ThemeName = "Breeze";
            // 
            // label12
            // 
            this.label12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(96)))), ((int)(((byte)(146)))));
            this.label12.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.label12.ForeColor = System.Drawing.Color.White;
            this.label12.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label12.Location = new System.Drawing.Point(5, 29);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(93, 40);
            this.label12.TabIndex = 6;
            this.label12.Text = "IN WAFER";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStatusWbs1InWafer
            // 
            this.lblStatusWbs1InWafer.Font = new System.Drawing.Font("굴림", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblStatusWbs1InWafer.ImageIndex = 0;
            this.lblStatusWbs1InWafer.ImageList = this.ImgLstState;
            this.lblStatusWbs1InWafer.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblStatusWbs1InWafer.Location = new System.Drawing.Point(104, 29);
            this.lblStatusWbs1InWafer.Name = "lblStatusWbs1InWafer";
            this.lblStatusWbs1InWafer.Size = new System.Drawing.Size(34, 40);
            this.lblStatusWbs1InWafer.TabIndex = 7;
            // 
            // label19
            // 
            this.label19.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(96)))), ((int)(((byte)(146)))));
            this.label19.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.label19.ForeColor = System.Drawing.Color.White;
            this.label19.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label19.Location = new System.Drawing.Point(144, 29);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(93, 40);
            this.label19.TabIndex = 10;
            this.label19.Text = "CHUCK VACUUM";
            this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStatusWbs1Vacuum
            // 
            this.lblStatusWbs1Vacuum.Font = new System.Drawing.Font("굴림", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblStatusWbs1Vacuum.ImageIndex = 0;
            this.lblStatusWbs1Vacuum.ImageList = this.ImgLstState;
            this.lblStatusWbs1Vacuum.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblStatusWbs1Vacuum.Location = new System.Drawing.Point(243, 29);
            this.lblStatusWbs1Vacuum.Name = "lblStatusWbs1Vacuum";
            this.lblStatusWbs1Vacuum.Size = new System.Drawing.Size(34, 40);
            this.lblStatusWbs1Vacuum.TabIndex = 12;
            // 
            // grpMscStatus
            // 
            this.grpMscStatus.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.grpMscStatus.Controls.Add(this.label22);
            this.grpMscStatus.Controls.Add(this.lblStatusMscInWafer);
            this.grpMscStatus.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpMscStatus.HeaderText = "MSC CHAMBER STATUS";
            this.grpMscStatus.Location = new System.Drawing.Point(1198, 649);
            this.grpMscStatus.Name = "grpMscStatus";
            // 
            // 
            // 
            this.grpMscStatus.RootElement.AccessibleDescription = null;
            this.grpMscStatus.RootElement.AccessibleName = null;
            this.grpMscStatus.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.grpMscStatus.RootElement.AngleTransform = 0F;
            this.grpMscStatus.RootElement.FlipText = false;
            this.grpMscStatus.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.grpMscStatus.RootElement.Padding = new System.Windows.Forms.Padding(2, 18, 2, 2);
            this.grpMscStatus.RootElement.Text = null;
            this.grpMscStatus.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.grpMscStatus.Size = new System.Drawing.Size(282, 74);
            this.grpMscStatus.TabIndex = 4;
            this.grpMscStatus.Text = "MSC CHAMBER STATUS";
            this.grpMscStatus.ThemeName = "Breeze";
            // 
            // label22
            // 
            this.label22.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(96)))), ((int)(((byte)(146)))));
            this.label22.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.label22.ForeColor = System.Drawing.Color.White;
            this.label22.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label22.Location = new System.Drawing.Point(5, 29);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(93, 40);
            this.label22.TabIndex = 0;
            this.label22.Text = "IN WAFER";
            this.label22.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStatusMscInWafer
            // 
            this.lblStatusMscInWafer.Font = new System.Drawing.Font("굴림", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblStatusMscInWafer.ImageIndex = 0;
            this.lblStatusMscInWafer.ImageList = this.ImgLstState;
            this.lblStatusMscInWafer.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblStatusMscInWafer.Location = new System.Drawing.Point(104, 29);
            this.lblStatusMscInWafer.Name = "lblStatusMscInWafer";
            this.lblStatusMscInWafer.Size = new System.Drawing.Size(34, 40);
            this.lblStatusMscInWafer.TabIndex = 1;
            // 
            // grpChamberStatus
            // 
            this.grpChamberStatus.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.grpChamberStatus.Controls.Add(this.pnlStateMeasure);
            this.grpChamberStatus.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpChamberStatus.HeaderText = "CHAMBER STATUS";
            this.grpChamberStatus.Location = new System.Drawing.Point(12, 508);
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
            this.grpChamberStatus.TabIndex = 1;
            this.grpChamberStatus.Text = "CHAMBER STATUS";
            this.grpChamberStatus.ThemeName = "Breeze";
            // 
            // pnlStateMeasure
            // 
            this.pnlStateMeasure.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(37)))), ((int)(((byte)(52)))));
            this.pnlStateMeasure.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pnlStateMeasure.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlStateMeasure.Location = new System.Drawing.Point(5, 28);
            this.pnlStateMeasure.Name = "pnlStateMeasure";
            this.pnlStateMeasure.Size = new System.Drawing.Size(358, 210);
            this.pnlStateMeasure.TabIndex = 0;
            // 
            // grpStatus
            // 
            this.grpStatus.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.grpStatus.Controls.Add(this.pnlStateWnd);
            this.grpStatus.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpStatus.HeaderText = "MACHINE STATUS";
            this.grpStatus.Location = new System.Drawing.Point(12, 91);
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
            this.grpStatus.Size = new System.Drawing.Size(368, 411);
            this.grpStatus.TabIndex = 2;
            this.grpStatus.Text = "MACHINE STATUS";
            this.grpStatus.ThemeName = "Breeze";
            // 
            // pnlStateWnd
            // 
            this.pnlStateWnd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(37)))), ((int)(((byte)(52)))));
            this.pnlStateWnd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pnlStateWnd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlStateWnd.Location = new System.Drawing.Point(5, 28);
            this.pnlStateWnd.Name = "pnlStateWnd";
            this.pnlStateWnd.Size = new System.Drawing.Size(358, 377);
            this.pnlStateWnd.TabIndex = 0;
            // 
            // ImgLstFoup
            // 
            this.ImgLstFoup.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ImgLstFoup.ImageStream")));
            this.ImgLstFoup.TransparentColor = System.Drawing.Color.Transparent;
            this.ImgLstFoup.Images.SetKeyName(0, "icon_07.png");
            this.ImgLstFoup.Images.SetKeyName(1, "icon_08.png");
            // 
            // radGroupBox1
            // 
            this.radGroupBox1.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.radGroupBox1.Controls.Add(this.label31);
            this.radGroupBox1.Controls.Add(this.label32);
            this.radGroupBox1.Controls.Add(this.lblPressure);
            this.radGroupBox1.Controls.Add(this.lblTemperature);
            this.radGroupBox1.Controls.Add(this.label34);
            this.radGroupBox1.Controls.Add(this.lblHumidity);
            this.radGroupBox1.Controls.Add(this.digitBalance);
            this.radGroupBox1.Controls.Add(this.label10);
            this.radGroupBox1.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.radGroupBox1.HeaderText = "MLC CHAMBER STATUS";
            this.radGroupBox1.Location = new System.Drawing.Point(12, 757);
            this.radGroupBox1.Name = "radGroupBox1";
            // 
            // 
            // 
            this.radGroupBox1.RootElement.AccessibleDescription = null;
            this.radGroupBox1.RootElement.AccessibleName = null;
            this.radGroupBox1.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.radGroupBox1.RootElement.AngleTransform = 0F;
            this.radGroupBox1.RootElement.FlipText = false;
            this.radGroupBox1.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.radGroupBox1.RootElement.Padding = new System.Windows.Forms.Padding(2, 18, 2, 2);
            this.radGroupBox1.RootElement.Text = null;
            this.radGroupBox1.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.radGroupBox1.Size = new System.Drawing.Size(368, 166);
            this.radGroupBox1.TabIndex = 0;
            this.radGroupBox1.Text = "MLC CHAMBER STATUS";
            this.radGroupBox1.ThemeName = "Breeze";
            // 
            // label31
            // 
            this.label31.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(37)))), ((int)(((byte)(52)))));
            this.label31.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.label31.ForeColor = System.Drawing.Color.White;
            this.label31.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label31.Location = new System.Drawing.Point(131, 29);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(107, 33);
            this.label31.TabIndex = 0;
            this.label31.Text = "TEMP\' (℃)";
            this.label31.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label32
            // 
            this.label32.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(37)))), ((int)(((byte)(52)))));
            this.label32.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.label32.ForeColor = System.Drawing.Color.White;
            this.label32.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label32.Location = new System.Drawing.Point(18, 29);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(107, 33);
            this.label32.TabIndex = 1;
            this.label32.Text = "PRESS\' (hPa)";
            this.label32.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPressure
            // 
            this.lblPressure.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(37)))), ((int)(((byte)(52)))));
            this.lblPressure.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPressure.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.lblPressure.ForeColor = System.Drawing.Color.LawnGreen;
            this.lblPressure.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblPressure.Location = new System.Drawing.Point(17, 62);
            this.lblPressure.Name = "lblPressure";
            this.lblPressure.Size = new System.Drawing.Size(107, 33);
            this.lblPressure.TabIndex = 2;
            this.lblPressure.Text = "0";
            this.lblPressure.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTemperature
            // 
            this.lblTemperature.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(37)))), ((int)(((byte)(52)))));
            this.lblTemperature.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTemperature.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.lblTemperature.ForeColor = System.Drawing.Color.LawnGreen;
            this.lblTemperature.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblTemperature.Location = new System.Drawing.Point(130, 62);
            this.lblTemperature.Name = "lblTemperature";
            this.lblTemperature.Size = new System.Drawing.Size(107, 33);
            this.lblTemperature.TabIndex = 3;
            this.lblTemperature.Text = "0";
            this.lblTemperature.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label34
            // 
            this.label34.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(37)))), ((int)(((byte)(52)))));
            this.label34.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.label34.ForeColor = System.Drawing.Color.White;
            this.label34.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label34.Location = new System.Drawing.Point(244, 29);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(107, 33);
            this.label34.TabIndex = 4;
            this.label34.Text = "HUMIDI\' (%RH)";
            this.label34.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHumidity
            // 
            this.lblHumidity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(37)))), ((int)(((byte)(52)))));
            this.lblHumidity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblHumidity.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.lblHumidity.ForeColor = System.Drawing.Color.LawnGreen;
            this.lblHumidity.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblHumidity.Location = new System.Drawing.Point(243, 62);
            this.lblHumidity.Name = "lblHumidity";
            this.lblHumidity.Size = new System.Drawing.Size(107, 33);
            this.lblHumidity.TabIndex = 5;
            this.lblHumidity.Text = "0";
            this.lblHumidity.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // digitBalance
            // 
            this.digitBalance.ArrayCount = 9;
            this.digitBalance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.digitBalance.ColorBackground = System.Drawing.Color.DarkGray;
            this.digitBalance.ColorDark = System.Drawing.Color.DimGray;
            this.digitBalance.ColorLight = System.Drawing.Color.Red;
            this.digitBalance.DecimalShow = true;
            this.digitBalance.ElementPadding = new System.Windows.Forms.Padding(4);
            this.digitBalance.ElementWidth = 10;
            this.digitBalance.Font = new System.Drawing.Font("맑은 고딕", 5F);
            this.digitBalance.ItalicFactor = 0F;
            this.digitBalance.Location = new System.Drawing.Point(168, 101);
            this.digitBalance.Margin = new System.Windows.Forms.Padding(2);
            this.digitBalance.Name = "digitBalance";
            this.digitBalance.Size = new System.Drawing.Size(190, 58);
            this.digitBalance.TabIndex = 6;
            this.digitBalance.TabStop = false;
            this.digitBalance.Value = null;
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(37)))), ((int)(((byte)(52)))));
            this.label10.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.White;
            this.label10.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label10.Location = new System.Drawing.Point(8, 101);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(155, 58);
            this.label10.TabIndex = 7;
            this.label10.Text = "BALANCE LC ( g )";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _tmrMonitor
            // 
            this._tmrMonitor.Tick += new System.EventHandler(this._tmrMonitor_Tick);
            // 
            // grpLpmN2Left
            // 
            this.grpLpmN2Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.grpLpmN2Left.Controls.Add(this.rdoN2LeftRear);
            this.grpLpmN2Left.Controls.Add(this.rdoN2LeftFront);
            this.grpLpmN2Left.Controls.Add(this.rdoN2LeftAll);
            this.grpLpmN2Left.Controls.Add(this.btnLpmN2LeftValve);
            this.grpLpmN2Left.Controls.Add(this.btnLpmN2LeftNozzle);
            this.grpLpmN2Left.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpLpmN2Left.HeaderText = "LOADPORT - N2 - LEFT";
            this.grpLpmN2Left.Location = new System.Drawing.Point(1198, 91);
            this.grpLpmN2Left.Name = "grpLpmN2Left";
            // 
            // 
            // 
            this.grpLpmN2Left.RootElement.Padding = new System.Windows.Forms.Padding(2, 18, 2, 2);
            this.grpLpmN2Left.Size = new System.Drawing.Size(282, 112);
            this.grpLpmN2Left.TabIndex = 15;
            this.grpLpmN2Left.Text = "LOADPORT - N2 - LEFT";
            this.grpLpmN2Left.ThemeName = "Breeze";
            // 
            // rdoN2LeftRear
            // 
            this.rdoN2LeftRear.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.rdoN2LeftRear.ForeColor = System.Drawing.Color.White;
            this.rdoN2LeftRear.Location = new System.Drawing.Point(152, 28);
            this.rdoN2LeftRear.Name = "rdoN2LeftRear";
            // 
            // 
            // 
            this.rdoN2LeftRear.RootElement.AccessibleDescription = null;
            this.rdoN2LeftRear.RootElement.AccessibleName = null;
            this.rdoN2LeftRear.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.rdoN2LeftRear.RootElement.AngleTransform = 0F;
            this.rdoN2LeftRear.RootElement.FlipText = false;
            this.rdoN2LeftRear.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.rdoN2LeftRear.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.rdoN2LeftRear.RootElement.Text = null;
            this.rdoN2LeftRear.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.rdoN2LeftRear.Size = new System.Drawing.Size(64, 25);
            this.rdoN2LeftRear.TabIndex = 20;
            this.rdoN2LeftRear.Text = "REAR";
            // 
            // rdoN2LeftFront
            // 
            this.rdoN2LeftFront.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.rdoN2LeftFront.ForeColor = System.Drawing.Color.White;
            this.rdoN2LeftFront.Location = new System.Drawing.Point(66, 28);
            this.rdoN2LeftFront.Name = "rdoN2LeftFront";
            // 
            // 
            // 
            this.rdoN2LeftFront.RootElement.AccessibleDescription = null;
            this.rdoN2LeftFront.RootElement.AccessibleName = null;
            this.rdoN2LeftFront.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.rdoN2LeftFront.RootElement.AngleTransform = 0F;
            this.rdoN2LeftFront.RootElement.FlipText = false;
            this.rdoN2LeftFront.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.rdoN2LeftFront.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.rdoN2LeftFront.RootElement.Text = null;
            this.rdoN2LeftFront.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.rdoN2LeftFront.Size = new System.Drawing.Size(77, 25);
            this.rdoN2LeftFront.TabIndex = 19;
            this.rdoN2LeftFront.Text = "FRONT";
            // 
            // rdoN2LeftAll
            // 
            this.rdoN2LeftAll.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.rdoN2LeftAll.ForeColor = System.Drawing.Color.White;
            this.rdoN2LeftAll.Location = new System.Drawing.Point(5, 28);
            this.rdoN2LeftAll.Name = "rdoN2LeftAll";
            // 
            // 
            // 
            this.rdoN2LeftAll.RootElement.AccessibleDescription = null;
            this.rdoN2LeftAll.RootElement.AccessibleName = null;
            this.rdoN2LeftAll.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.rdoN2LeftAll.RootElement.AngleTransform = 0F;
            this.rdoN2LeftAll.RootElement.FlipText = false;
            this.rdoN2LeftAll.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.rdoN2LeftAll.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.rdoN2LeftAll.RootElement.Text = null;
            this.rdoN2LeftAll.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.rdoN2LeftAll.Size = new System.Drawing.Size(50, 25);
            this.rdoN2LeftAll.TabIndex = 20;
            this.rdoN2LeftAll.TabStop = true;
            this.rdoN2LeftAll.Text = "ALL";
            this.rdoN2LeftAll.ToggleState = Telerik.WinControls.Enumerations.ToggleState.On;
            // 
            // btnLpmN2LeftValve
            // 
            this.btnLpmN2LeftValve.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLpmN2LeftValve.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnLpmN2LeftValve.ForeColor = System.Drawing.Color.White;
            this.btnLpmN2LeftValve.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLpmN2LeftValve.Location = new System.Drawing.Point(144, 59);
            this.btnLpmN2LeftValve.Name = "btnLpmN2LeftValve";
            // 
            // 
            // 
            this.btnLpmN2LeftValve.RootElement.AccessibleDescription = null;
            this.btnLpmN2LeftValve.RootElement.AccessibleName = null;
            this.btnLpmN2LeftValve.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnLpmN2LeftValve.RootElement.AngleTransform = 0F;
            this.btnLpmN2LeftValve.RootElement.FlipText = false;
            this.btnLpmN2LeftValve.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnLpmN2LeftValve.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnLpmN2LeftValve.RootElement.Text = null;
            this.btnLpmN2LeftValve.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnLpmN2LeftValve.Size = new System.Drawing.Size(133, 44);
            this.btnLpmN2LeftValve.TabIndex = 4;
            this.btnLpmN2LeftValve.Tag = "LEFT";
            this.btnLpmN2LeftValve.Text = "VALVE OPEN";
            this.btnLpmN2LeftValve.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLpmN2LeftValve.ThemeName = "Breeze";
            this.btnLpmN2LeftValve.Click += new System.EventHandler(this.btnLpmN2Valve_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmN2LeftValve.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmN2LeftValve.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmN2LeftValve.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmN2LeftValve.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmN2LeftValve.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmN2LeftValve.GetChildAt(0))).Text = "VALVE OPEN";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmN2LeftValve.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmN2LeftValve.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmN2LeftValve.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmN2LeftValve.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmN2LeftValve.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmN2LeftValve.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnLpmN2LeftNozzle
            // 
            this.btnLpmN2LeftNozzle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLpmN2LeftNozzle.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnLpmN2LeftNozzle.ForeColor = System.Drawing.Color.White;
            this.btnLpmN2LeftNozzle.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLpmN2LeftNozzle.Location = new System.Drawing.Point(5, 59);
            this.btnLpmN2LeftNozzle.Name = "btnLpmN2LeftNozzle";
            // 
            // 
            // 
            this.btnLpmN2LeftNozzle.RootElement.AccessibleDescription = null;
            this.btnLpmN2LeftNozzle.RootElement.AccessibleName = null;
            this.btnLpmN2LeftNozzle.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnLpmN2LeftNozzle.RootElement.AngleTransform = 0F;
            this.btnLpmN2LeftNozzle.RootElement.FlipText = false;
            this.btnLpmN2LeftNozzle.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnLpmN2LeftNozzle.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnLpmN2LeftNozzle.RootElement.Text = null;
            this.btnLpmN2LeftNozzle.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnLpmN2LeftNozzle.Size = new System.Drawing.Size(133, 44);
            this.btnLpmN2LeftNozzle.TabIndex = 5;
            this.btnLpmN2LeftNozzle.Tag = "LEFT";
            this.btnLpmN2LeftNozzle.Text = "NOZZLE UP";
            this.btnLpmN2LeftNozzle.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLpmN2LeftNozzle.ThemeName = "Breeze";
            this.btnLpmN2LeftNozzle.Click += new System.EventHandler(this.btnLpmN2Nozzle_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmN2LeftNozzle.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmN2LeftNozzle.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmN2LeftNozzle.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmN2LeftNozzle.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmN2LeftNozzle.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmN2LeftNozzle.GetChildAt(0))).Text = "NOZZLE UP";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmN2LeftNozzle.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmN2LeftNozzle.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmN2LeftNozzle.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmN2LeftNozzle.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmN2LeftNozzle.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmN2LeftNozzle.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpLpmN2Right
            // 
            this.grpLpmN2Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.grpLpmN2Right.Controls.Add(this.rdoN2RightRear);
            this.grpLpmN2Right.Controls.Add(this.rdoN2RightFront);
            this.grpLpmN2Right.Controls.Add(this.rdoN2RightAll);
            this.grpLpmN2Right.Controls.Add(this.btnLpmN2RightValve);
            this.grpLpmN2Right.Controls.Add(this.btnLpmN2RightNozzle);
            this.grpLpmN2Right.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpLpmN2Right.HeaderText = "LOADPORT - N2 - RIGHT";
            this.grpLpmN2Right.Location = new System.Drawing.Point(1198, 209);
            this.grpLpmN2Right.Name = "grpLpmN2Right";
            // 
            // 
            // 
            this.grpLpmN2Right.RootElement.Padding = new System.Windows.Forms.Padding(2, 18, 2, 2);
            this.grpLpmN2Right.Size = new System.Drawing.Size(282, 112);
            this.grpLpmN2Right.TabIndex = 16;
            this.grpLpmN2Right.Text = "LOADPORT - N2 - RIGHT";
            this.grpLpmN2Right.ThemeName = "Breeze";
            // 
            // rdoN2RightRear
            // 
            this.rdoN2RightRear.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.rdoN2RightRear.ForeColor = System.Drawing.Color.White;
            this.rdoN2RightRear.Location = new System.Drawing.Point(152, 28);
            this.rdoN2RightRear.Name = "rdoN2RightRear";
            // 
            // 
            // 
            this.rdoN2RightRear.RootElement.AccessibleDescription = null;
            this.rdoN2RightRear.RootElement.AccessibleName = null;
            this.rdoN2RightRear.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.rdoN2RightRear.RootElement.AngleTransform = 0F;
            this.rdoN2RightRear.RootElement.FlipText = false;
            this.rdoN2RightRear.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.rdoN2RightRear.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.rdoN2RightRear.RootElement.Text = null;
            this.rdoN2RightRear.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.rdoN2RightRear.Size = new System.Drawing.Size(64, 25);
            this.rdoN2RightRear.TabIndex = 22;
            this.rdoN2RightRear.Text = "REAR";
            // 
            // rdoN2RightFront
            // 
            this.rdoN2RightFront.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.rdoN2RightFront.ForeColor = System.Drawing.Color.White;
            this.rdoN2RightFront.Location = new System.Drawing.Point(66, 28);
            this.rdoN2RightFront.Name = "rdoN2RightFront";
            // 
            // 
            // 
            this.rdoN2RightFront.RootElement.AccessibleDescription = null;
            this.rdoN2RightFront.RootElement.AccessibleName = null;
            this.rdoN2RightFront.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.rdoN2RightFront.RootElement.AngleTransform = 0F;
            this.rdoN2RightFront.RootElement.FlipText = false;
            this.rdoN2RightFront.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.rdoN2RightFront.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.rdoN2RightFront.RootElement.Text = null;
            this.rdoN2RightFront.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.rdoN2RightFront.Size = new System.Drawing.Size(77, 25);
            this.rdoN2RightFront.TabIndex = 21;
            this.rdoN2RightFront.Text = "FRONT";
            // 
            // rdoN2RightAll
            // 
            this.rdoN2RightAll.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.rdoN2RightAll.ForeColor = System.Drawing.Color.White;
            this.rdoN2RightAll.Location = new System.Drawing.Point(5, 28);
            this.rdoN2RightAll.Name = "rdoN2RightAll";
            // 
            // 
            // 
            this.rdoN2RightAll.RootElement.AccessibleDescription = null;
            this.rdoN2RightAll.RootElement.AccessibleName = null;
            this.rdoN2RightAll.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.rdoN2RightAll.RootElement.AngleTransform = 0F;
            this.rdoN2RightAll.RootElement.FlipText = false;
            this.rdoN2RightAll.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.rdoN2RightAll.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.rdoN2RightAll.RootElement.Text = null;
            this.rdoN2RightAll.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.rdoN2RightAll.Size = new System.Drawing.Size(50, 25);
            this.rdoN2RightAll.TabIndex = 23;
            this.rdoN2RightAll.TabStop = true;
            this.rdoN2RightAll.Text = "ALL";
            this.rdoN2RightAll.ToggleState = Telerik.WinControls.Enumerations.ToggleState.On;
            // 
            // btnLpmN2RightValve
            // 
            this.btnLpmN2RightValve.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLpmN2RightValve.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnLpmN2RightValve.ForeColor = System.Drawing.Color.White;
            this.btnLpmN2RightValve.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLpmN2RightValve.Location = new System.Drawing.Point(144, 59);
            this.btnLpmN2RightValve.Name = "btnLpmN2RightValve";
            // 
            // 
            // 
            this.btnLpmN2RightValve.RootElement.AccessibleDescription = null;
            this.btnLpmN2RightValve.RootElement.AccessibleName = null;
            this.btnLpmN2RightValve.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnLpmN2RightValve.RootElement.AngleTransform = 0F;
            this.btnLpmN2RightValve.RootElement.FlipText = false;
            this.btnLpmN2RightValve.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnLpmN2RightValve.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnLpmN2RightValve.RootElement.Text = null;
            this.btnLpmN2RightValve.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnLpmN2RightValve.Size = new System.Drawing.Size(133, 44);
            this.btnLpmN2RightValve.TabIndex = 4;
            this.btnLpmN2RightValve.Tag = "RIGHT";
            this.btnLpmN2RightValve.Text = "VALVE OPEN";
            this.btnLpmN2RightValve.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLpmN2RightValve.ThemeName = "Breeze";
            this.btnLpmN2RightValve.Click += new System.EventHandler(this.btnLpmN2Valve_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmN2RightValve.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmN2RightValve.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmN2RightValve.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmN2RightValve.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmN2RightValve.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmN2RightValve.GetChildAt(0))).Text = "VALVE OPEN";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmN2RightValve.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmN2RightValve.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmN2RightValve.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmN2RightValve.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmN2RightValve.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmN2RightValve.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnLpmN2RightNozzle
            // 
            this.btnLpmN2RightNozzle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLpmN2RightNozzle.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnLpmN2RightNozzle.ForeColor = System.Drawing.Color.White;
            this.btnLpmN2RightNozzle.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLpmN2RightNozzle.Location = new System.Drawing.Point(5, 59);
            this.btnLpmN2RightNozzle.Name = "btnLpmN2RightNozzle";
            // 
            // 
            // 
            this.btnLpmN2RightNozzle.RootElement.AccessibleDescription = null;
            this.btnLpmN2RightNozzle.RootElement.AccessibleName = null;
            this.btnLpmN2RightNozzle.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.btnLpmN2RightNozzle.RootElement.AngleTransform = 0F;
            this.btnLpmN2RightNozzle.RootElement.FlipText = false;
            this.btnLpmN2RightNozzle.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.btnLpmN2RightNozzle.RootElement.Padding = new System.Windows.Forms.Padding(0);
            this.btnLpmN2RightNozzle.RootElement.Text = null;
            this.btnLpmN2RightNozzle.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.btnLpmN2RightNozzle.Size = new System.Drawing.Size(133, 44);
            this.btnLpmN2RightNozzle.TabIndex = 5;
            this.btnLpmN2RightNozzle.Tag = "RIGHT";
            this.btnLpmN2RightNozzle.Text = "NOZZLE UP";
            this.btnLpmN2RightNozzle.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLpmN2RightNozzle.ThemeName = "Breeze";
            this.btnLpmN2RightNozzle.Click += new System.EventHandler(this.btnLpmN2Nozzle_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmN2RightNozzle.GetChildAt(0))).Image = null;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmN2RightNozzle.GetChildAt(0))).ImageIndex = -1;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmN2RightNozzle.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmN2RightNozzle.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmN2RightNozzle.GetChildAt(0))).TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            ((Telerik.WinControls.UI.RadButtonElement)(this.btnLpmN2RightNozzle.GetChildAt(0))).Text = "NOZZLE UP";
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmN2RightNozzle.GetChildAt(0).GetChildAt(0))).BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(70)))), ((int)(((byte)(116)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmN2RightNozzle.GetChildAt(0).GetChildAt(0))).BackColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(49)))), ((int)(((byte)(86)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmN2RightNozzle.GetChildAt(0).GetChildAt(0))).BackColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(67)))), ((int)(((byte)(112)))));
            ((Telerik.WinControls.Primitives.FillPrimitive)(this.btnLpmN2RightNozzle.GetChildAt(0).GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(88)))), ((int)(((byte)(143)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmN2RightNozzle.GetChildAt(0).GetChildAt(1).GetChildAt(1))).ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(254)))));
            ((Telerik.WinControls.Primitives.TextPrimitive)(this.btnLpmN2RightNozzle.GetChildAt(0).GetChildAt(1).GetChildAt(1))).Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpLpmN2Purge
            // 
            this.grpLpmN2Purge.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.grpLpmN2Purge.Controls.Add(this.label7);
            this.grpLpmN2Purge.Controls.Add(this.label8);
            this.grpLpmN2Purge.Controls.Add(this.numN2Rear);
            this.grpLpmN2Purge.Controls.Add(this.label6);
            this.grpLpmN2Purge.Controls.Add(this.label5);
            this.grpLpmN2Purge.Controls.Add(this.numN2Front);
            this.grpLpmN2Purge.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpLpmN2Purge.HeaderText = "N2 PURGE SETTING";
            this.grpLpmN2Purge.Location = new System.Drawing.Point(1198, 327);
            this.grpLpmN2Purge.Name = "grpLpmN2Purge";
            // 
            // 
            // 
            this.grpLpmN2Purge.RootElement.AccessibleDescription = null;
            this.grpLpmN2Purge.RootElement.AccessibleName = null;
            this.grpLpmN2Purge.RootElement.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.grpLpmN2Purge.RootElement.AngleTransform = 0F;
            this.grpLpmN2Purge.RootElement.FlipText = false;
            this.grpLpmN2Purge.RootElement.Margin = new System.Windows.Forms.Padding(0);
            this.grpLpmN2Purge.RootElement.Padding = new System.Windows.Forms.Padding(2, 18, 2, 2);
            this.grpLpmN2Purge.RootElement.Text = null;
            this.grpLpmN2Purge.RootElement.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.grpLpmN2Purge.Size = new System.Drawing.Size(282, 107);
            this.grpLpmN2Purge.TabIndex = 17;
            this.grpLpmN2Purge.Text = "N2 PURGE SETTING";
            this.grpLpmN2Purge.ThemeName = "Breeze";
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label7.Location = new System.Drawing.Point(193, 68);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(44, 29);
            this.label7.TabIndex = 12;
            this.label7.Text = "Sml";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label8.Location = new System.Drawing.Point(32, 66);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(80, 29);
            this.label8.TabIndex = 10;
            this.label8.Text = "Rear :";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // numN2Rear
            // 
            this.numN2Rear.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.numN2Rear.Location = new System.Drawing.Point(118, 68);
            this.numN2Rear.Name = "numN2Rear";
            this.numN2Rear.Size = new System.Drawing.Size(69, 29);
            this.numN2Rear.TabIndex = 11;
            this.numN2Rear.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numN2Rear.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label6.Location = new System.Drawing.Point(193, 33);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(44, 29);
            this.label6.TabIndex = 9;
            this.label6.Text = "Sml";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label5.Location = new System.Drawing.Point(32, 31);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(80, 29);
            this.label5.TabIndex = 7;
            this.label5.Text = "Front :";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // numN2Front
            // 
            this.numN2Front.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.numN2Front.Location = new System.Drawing.Point(118, 33);
            this.numN2Front.Name = "numN2Front";
            this.numN2Front.Size = new System.Drawing.Size(69, 29);
            this.numN2Front.TabIndex = 8;
            this.numN2Front.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numN2Front.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // FORM_MANUAL
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(37)))), ((int)(((byte)(52)))));
            this.ClientSize = new System.Drawing.Size(1919, 935);
            this.Controls.Add(this.grpLpmN2Purge);
            this.Controls.Add(this.grpLpmN2Right);
            this.Controls.Add(this.grpLpmN2Left);
            this.Controls.Add(this.radGroupBox1);
            this.Controls.Add(this.grpChamberStatus);
            this.Controls.Add(this.grpStatus);
            this.Controls.Add(this.grpWbs1Status);
            this.Controls.Add(this.grpMscStatus);
            this.Controls.Add(this.grpMlcStatus);
            this.Controls.Add(this.grpWbs2Status);
            this.Controls.Add(this.grpRobot);
            this.Controls.Add(this.grpMlcChamber);
            this.Controls.Add(this.grpWbs2Chamber);
            this.Controls.Add(this.grpWbs1Chamber);
            this.Controls.Add(this.panel_MainWindows);
            this.Controls.Add(this.grpArm);
            this.Controls.Add(this.grpLpmRight);
            this.Controls.Add(this.grpLpmLeft);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FORM_MANUAL";
            this.Load += new System.EventHandler(this.FORM_MANUAL_Load);
            this.VisibleChanged += new System.EventHandler(this.FORM_MANUAL_VisibleChanged);
            ((System.ComponentModel.ISupportInitialize)(this.grpLpmLeft)).EndInit();
            this.grpLpmLeft.ResumeLayout(false);
            this.grpLpmLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmLeftMoveZPos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmLeftDocking)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmLeftDoorOpen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmLeftClamp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewLpmLeftMapData.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewLpmLeftMapData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmLeftLoadCassette)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmLeftInitialize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpLpmRight)).EndInit();
            this.grpLpmRight.ResumeLayout(false);
            this.grpLpmRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmRightMoveZPos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmRightDocking)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmRightDoorOpen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmRightClamp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewLpmRightMapData.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewLpmRightMapData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmRightLoadCassette)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmRightInitialize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpMlcStatus)).EndInit();
            this.grpMlcStatus.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpArm)).EndInit();
            this.grpArm.ResumeLayout(false);
            this.grpArm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rdoArmDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rdoArmUp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnAwcCalibration)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnArmVccOff)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnArmPutWafer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnArmGetWafer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnArmMove)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnArmVccOn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUDArmDestSlotID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUDArmSrcSlotID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnArmMoveReady)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnArmInitialize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnInitializeAll)).EndInit();
            this.panel_MainWindows.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btnClearError)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnDoorLock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnEstop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClearWaferPos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRobotSetSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpWbs1Chamber)).EndInit();
            this.grpWbs1Chamber.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btnWbs1VccOff)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnWbs1VccOn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpWbs2Chamber)).EndInit();
            this.grpWbs2Chamber.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btnWbs2VccOff)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnWbs2VccOn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpMlcChamber)).EndInit();
            this.grpMlcChamber.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btnMlcCenteringClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnMlcCenteringOpen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnMlcCalibration)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnMlcZeroSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnMlcCapClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnMlcCapOpen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpWbs2Status)).EndInit();
            this.grpWbs2Status.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpRobot)).EndInit();
            this.grpRobot.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpWbs1Status)).EndInit();
            this.grpWbs1Status.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpMscStatus)).EndInit();
            this.grpMscStatus.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpChamberStatus)).EndInit();
            this.grpChamberStatus.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpStatus)).EndInit();
            this.grpStatus.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox1)).EndInit();
            this.radGroupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpLpmN2Left)).EndInit();
            this.grpLpmN2Left.ResumeLayout(false);
            this.grpLpmN2Left.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rdoN2LeftRear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rdoN2LeftFront)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rdoN2LeftAll)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmN2LeftValve)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmN2LeftNozzle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpLpmN2Right)).EndInit();
            this.grpLpmN2Right.ResumeLayout(false);
            this.grpLpmN2Right.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rdoN2RightRear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rdoN2RightFront)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rdoN2RightAll)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmN2RightValve)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLpmN2RightNozzle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpLpmN2Purge)).EndInit();
            this.grpLpmN2Purge.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numN2Rear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numN2Front)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Telerik.WinControls.UI.RadGroupBox grpLpmLeft;
        private Telerik.WinControls.UI.RadButton btnLpmLeftLoadCassette;
        private Telerik.WinControls.UI.RadButton btnLpmLeftInitialize;
        private Telerik.WinControls.UI.RadGroupBox grpLpmRight;
        private Telerik.WinControls.UI.RadGroupBox grpArm;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbArmLocationSrc;
        private Telerik.WinControls.UI.RadButton btnLpmRightLoadCassette;
        private Telerik.WinControls.UI.RadButton btnLpmRightInitialize;
        private Telerik.WinControls.UI.RadGridView gridViewLpmLeftMapData;
        private Telerik.WinControls.UI.RadGridView gridViewLpmRightMapData;
        private Telerik.WinControls.UI.RadButton btnArmMoveReady;
        private Telerik.WinControls.UI.RadButton btnArmInitialize;
        private System.Windows.Forms.NumericUpDown numUDArmSrcSlotID;
        private System.Windows.Forms.ComboBox cmbArmLocationDest;
        private System.Windows.Forms.NumericUpDown numUDArmDestSlotID;
        private Telerik.WinControls.UI.RadButton btnInitializeAll;
        private System.Windows.Forms.Panel panel_MainWindows;
        private Telerik.WinControls.UI.RadButton btnClearWaferPos;
        private System.Windows.Forms.TextBox txtRFIDLeft;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtRFIDRight;
        private System.Windows.Forms.Label label2;
        private Telerik.WinControls.UI.RadButton btnArmPutWafer;
        private Telerik.WinControls.UI.RadButton btnArmGetWafer;
        private Telerik.WinControls.UI.RadButton btnArmMove;
        private Telerik.WinControls.UI.RadButton btnArmVccOn;
        private System.Windows.Forms.Label lblRobotWaferStatus;
        private Telerik.WinControls.UI.RadGroupBox grpWbs1Chamber;
        private Telerik.WinControls.UI.RadButton btnWbs1VccOff;
        private Telerik.WinControls.UI.RadButton btnWbs1VccOn;
        private Telerik.WinControls.UI.RadGroupBox grpWbs2Chamber;
        private Telerik.WinControls.UI.RadButton btnWbs2VccOff;
        private Telerik.WinControls.UI.RadButton btnWbs2VccOn;
        private Telerik.WinControls.UI.RadGroupBox grpMlcChamber;
        private Telerik.WinControls.UI.RadButton btnMlcCapClose;
        private Telerik.WinControls.UI.RadButton btnMlcCapOpen;
        private Telerik.WinControls.UI.RadButton btnMlcCalibration;
        private Telerik.WinControls.UI.RadButton btnMlcZeroSet;
        private System.Windows.Forms.ImageList ImgLstState;
        private Telerik.WinControls.UI.RadGroupBox grpWbs2Status;
        private System.Windows.Forms.Label label52;
        private System.Windows.Forms.Label lblStatusWbs2InWafer;
        private System.Windows.Forms.Label label56;
        private System.Windows.Forms.Label lblStatusWbs2Vacuum;
        private Telerik.WinControls.UI.RadGroupBox grpRobot;
        private System.Windows.Forms.Label label101;
        private Telerik.WinControls.UI.RadGroupBox grpMlcStatus;
        private System.Windows.Forms.Label label65;
        private System.Windows.Forms.Label lblStatusMlcDown;
        private System.Windows.Forms.Label label68;
        private System.Windows.Forms.Label lblStatusMlcUp;
        private Telerik.WinControls.UI.RadGroupBox grpWbs1Status;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label lblStatusWbs1InWafer;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label lblStatusWbs1Vacuum;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblStatusMlcInWafer;
        private Telerik.WinControls.UI.RadGroupBox grpMscStatus;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label lblStatusMscInWafer;
        private Telerik.WinControls.UI.RadGroupBox grpChamberStatus;
        private System.Windows.Forms.Panel pnlStateMeasure;
        private Telerik.WinControls.UI.RadGroupBox grpStatus;
        private System.Windows.Forms.Panel pnlStateWnd;
        private Telerik.WinControls.UI.RadButton btnEstop;
        private Telerik.WinControls.UI.RadButton btnLpmLeftClamp;
        private System.Windows.Forms.ImageList ImgLstFoup;
        private Telerik.WinControls.UI.RadButton btnLpmLeftDocking;
        private Telerik.WinControls.UI.RadButton btnLpmLeftDoorOpen;
        private Telerik.WinControls.UI.RadButton btnLpmRightDocking;
        private Telerik.WinControls.UI.RadButton btnLpmRightDoorOpen;
        private Telerik.WinControls.UI.RadButton btnLpmRightClamp;
        private Telerik.WinControls.UI.RadButton btnRobotSetSpeed;
        private Telerik.WinControls.UI.RadButton btnDoorLock;
        private Telerik.WinControls.UI.RadButton btnLpmLeftMoveZPos;
        private Telerik.WinControls.UI.RadButton btnLpmRightMoveZPos;
        private Telerik.WinControls.UI.RadGroupBox radGroupBox1;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.Label lblPressure;
        private System.Windows.Forms.Label lblTemperature;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.Label lblHumidity;
        private Libraries.SevenSegmentArray digitBalance;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Timer _tmrMonitor;
        private Telerik.WinControls.UI.RadButton btnClearError;
        private Telerik.WinControls.UI.RadButton btnArmVccOff;
        private Telerik.WinControls.UI.RadButton btnMlcCenteringClose;
        private Telerik.WinControls.UI.RadButton btnMlcCenteringOpen;
        private Telerik.WinControls.UI.RadGroupBox grpLpmN2Left;
        private Telerik.WinControls.UI.RadButton btnLpmN2LeftValve;
        private Telerik.WinControls.UI.RadButton btnLpmN2LeftNozzle;
        private Telerik.WinControls.UI.RadGroupBox grpLpmN2Right;
        private Telerik.WinControls.UI.RadButton btnLpmN2RightValve;
        private Telerik.WinControls.UI.RadButton btnLpmN2RightNozzle;
        private Telerik.WinControls.UI.RadGroupBox grpLpmN2Purge;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numN2Front;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown numN2Rear;
        private Telerik.WinControls.UI.RadButton btnAwcCalibration;
        private System.Windows.Forms.ComboBox cmbArmSpeed;
        private Telerik.WinControls.UI.RadRadioButton rdoArmDown;
        private Telerik.WinControls.UI.RadRadioButton rdoArmUp;
        private Telerik.WinControls.UI.RadRadioButton rdoN2LeftRear;
        private Telerik.WinControls.UI.RadRadioButton rdoN2LeftFront;
        private Telerik.WinControls.UI.RadRadioButton rdoN2LeftAll;
        private Telerik.WinControls.UI.RadRadioButton rdoN2RightRear;
        private Telerik.WinControls.UI.RadRadioButton rdoN2RightFront;
        private Telerik.WinControls.UI.RadRadioButton rdoN2RightAll;
    }
}