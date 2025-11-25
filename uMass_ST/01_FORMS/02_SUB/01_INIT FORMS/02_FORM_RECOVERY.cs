using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using System.IO;

using uMass_ST.Libraries;
using uMass_ST.Processes;
using uMass_ST.Utilities;
using uMass_ST.Definitions;

using static uMass_ST.Utilities.Log;
using static uMass_ST.Definitions.RETURN_CODE;

namespace uMass_ST.Forms
{
    /// <summary>
    /// System initialization form class
    /// </summary>
    public partial class FORM_RECOVERY : Form
    {
        #region <Defines>
        //Message callback
        private delegate void RunTimeMsgCallBack(string sMsg, Color fcolor);

        private const int TOGGLE_VIEW_DELAY = 500; //ms
        #endregion </Defines>
        /// <summary>
        /// Object of FormMain for show form when init finish
        /// </summary>
        private FORM_MAIN _frmMain;
        private ProcessMain _procMain;
        private ProcessDevice _procDevice;
        private ProcessRecovery _procRecovery;

        private IniFile _iniFile;

        public string[] strModuleText;
        public string strArmSpeed = string.Empty;
        private uint _countMonitorTick = 0;
        /// <summary>
        /// LED Toggle view flag
        /// </summary>
        private bool _isToggleViewer = false;

        /// <summary>
        /// 생성자
        /// </summary>
        public FORM_RECOVERY(ProcessMain procMain, FORM_MAIN frmMain)
        {
            InitializeComponent();

            _frmMain = frmMain;
            _procMain = procMain;
            _procDevice = procMain.ProcDevice;
            _procRecovery = procMain.ProcRecovery;

            InitializeIni();
            strModuleText = new string[6];
            InitComboBoxesArmSpeed();
        }

        private void MonitorTick()
        {
            if (Win32.GetTickCount() - _countMonitorTick > TOGGLE_VIEW_DELAY)
            {
                _countMonitorTick = Win32.GetTickCount();
                _isToggleViewer = !_isToggleViewer;
            }

            if (_isToggleViewer)
                lblMessage.ForeColor = Color.White;
            else
                lblMessage.ForeColor = Color.DarkGray;
        }

        /// <summary>
        /// Form start function
        /// </summary>
        public void Start()
        {
            string strMsg = string.Empty;
            var machineConfig = _procMain.ProcSetup.GetMachineConfig();
            var Status = _iniFile.ReadValue("WAFER_POS", Enum.GetName(typeof(MOVE_MODULE_ID), MOVE_MODULE_ID.ARM_UP), "NO_WAFER");

            if (Status == "NO_WAFER" || Status == "" || _procDevice.CheckIsWaferOnArm(ROBOT_ARM_ID.UP) == "")
            {
                lblArmUp.ImageIndex = 0;
                lblArmUpID.BackColor = Color.DimGray;
            }
            else
            {
                lblArmUp.ImageIndex = 1;
                lblArmUpID.BackColor = Color.Lime;
            }

            lblArmUpID.Text = Status;
            strModuleText[0] = Status;

            Status = _iniFile.ReadValue("WAFER_POS", Enum.GetName(typeof(MOVE_MODULE_ID), MOVE_MODULE_ID.ARM_DOWN), "NO_WAFER");

            if (Status == "NO_WAFER" || Status == "" || _procDevice.CheckIsWaferOnArm(ROBOT_ARM_ID.DOWN) == "")
            {
                lblArmDown.ImageIndex = 0;
                lblArmDownID.BackColor = Color.DimGray;
            }
            else
            {
                lblArmDown.ImageIndex = 1;
                lblArmDownID.BackColor = Color.Lime;
            }

            lblArmDownID.Text = Status;
            strModuleText[1] = Status;

            Status = _iniFile.ReadValue("WAFER_POS", Enum.GetName(typeof(MEASUREMENT_ID), MEASUREMENT_ID.WBS1), "NO_WAFER");

            if (Status == "NO_WAFER" || Status == "")
            {
                if (machineConfig.Wbs1InWaferUse && _procDevice.DioStates.D303_DI_WBS1_Chamber_Wafer_In_b == false)
                {
                    lblWbs1.BackColor = Color.Lime;
                    _procDevice.SetMeasurementWaferIn(MEASUREMENT_ID.WBS1, WAFER_POS_STATUS.ON_WAFER);
                }
                else
                {
                    if (_procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_3.DO_WBS1_CHAMBER_WAFER_VACUUM, AXT_BOOLEAN.TRUE) == _FALSE)
                    {
                        strMsg = "WriteOutBit " + Enum.GetName(typeof(DIO_OUTPUT_B1_3), DIO_OUTPUT_B1_3.DO_WBS1_CHAMBER_WAFER_VACUUM) + " " + Enum.GetName(typeof(AXT_BOOLEAN), AXT_BOOLEAN.TRUE) + " Error";
                        WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }

                    Thread.Sleep(1000);

                    if (_procDevice.DioStates.D300_DI_WBS1_Chamber_Wafer_Vacuum_OK == true)
                    {
                        lblWbs1.BackColor = Color.Lime;
                        _procDevice.SetMeasurementWaferIn(MEASUREMENT_ID.WBS1, WAFER_POS_STATUS.ON_WAFER);
                    }
                    else
                        lblWbs1.BackColor = Color.DimGray;

                    if (_procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_3.DO_WBS1_CHAMBER_WAFER_VACUUM, AXT_BOOLEAN.FALSE) == _FALSE)
                    {
                        strMsg = "WriteOutBit " + Enum.GetName(typeof(DIO_OUTPUT_B1_3), DIO_OUTPUT_B1_3.DO_WBS1_CHAMBER_WAFER_VACUUM) + " " + Enum.GetName(typeof(AXT_BOOLEAN), AXT_BOOLEAN.FALSE) + " Error";
                        WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }
            }
            else
            {
                lblWbs1.BackColor = Color.Lime;
                _procDevice.SetMeasurementWaferIn(MEASUREMENT_ID.WBS1, WAFER_POS_STATUS.ON_WAFER);
            }
            
            lblWbs1.Text = Status;
            strModuleText[2] = Status;

            Status = _iniFile.ReadValue("WAFER_POS", Enum.GetName(typeof(MEASUREMENT_ID), MEASUREMENT_ID.MSC), "NO_WAFER");

            if (Status == "NO_WAFER" || Status == "")
            {
                if (machineConfig.MscInWaferUse && _procDevice.DioStates.D302_DI_MSC_Chamber_Wafer_In == true)
                {
                    lblMsc.BackColor = Color.Lime;
                    _procDevice.SetMeasurementWaferIn(MEASUREMENT_ID.MSC, WAFER_POS_STATUS.ON_WAFER);
                }
                else
                    lblMsc.BackColor = Color.DimGray;
            }
            else
            {
                lblMsc.BackColor = Color.Lime;
                _procDevice.SetMeasurementWaferIn(MEASUREMENT_ID.MSC, WAFER_POS_STATUS.ON_WAFER);
            }

            lblMsc.Text = Status;
            strModuleText[3] = Status;

            Status = _iniFile.ReadValue("WAFER_POS", Enum.GetName(typeof(MEASUREMENT_ID), MEASUREMENT_ID.WBS2), "NO_WAFER");

            if (Status == "NO_WAFER" || Status == "")
            {
                if (machineConfig.Wbs2InWaferUse && _procDevice.DioStates.D305_DI_WBS2_Chamber_Wafer_In == true)
                {
                    lblWbs2.BackColor = Color.Lime;
                    _procDevice.SetMeasurementWaferIn(MEASUREMENT_ID.WBS2, WAFER_POS_STATUS.ON_WAFER);
                }
                else
                {
                    if (_procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_3.DO_WBS2_CHAMBER_WAFER_VACUUM, AXT_BOOLEAN.TRUE) == _FALSE)
                    {
                        strMsg = "WriteOutBit " + Enum.GetName(typeof(DIO_OUTPUT_B1_3), DIO_OUTPUT_B1_3.DO_WBS2_CHAMBER_WAFER_VACUUM) + " " + Enum.GetName(typeof(AXT_BOOLEAN), AXT_BOOLEAN.TRUE) + " Error";
                        WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }

                    Thread.Sleep(1000);

                    if (_procDevice.DioStates.D304_DI_WBS2_Chamber_Wafer_Vacuum_OK == true)
                    {
                        lblWbs2.BackColor = Color.Lime;
                        _procDevice.SetMeasurementWaferIn(MEASUREMENT_ID.WBS2, WAFER_POS_STATUS.ON_WAFER);
                    }
                    else
                        lblWbs2.BackColor = Color.DimGray;

                    if (_procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_3.DO_WBS2_CHAMBER_WAFER_VACUUM, AXT_BOOLEAN.FALSE) == _FALSE)
                    {
                        strMsg = "WriteOutBit " + Enum.GetName(typeof(DIO_OUTPUT_B1_3), DIO_OUTPUT_B1_3.DO_WBS2_CHAMBER_WAFER_VACUUM) + " " + Enum.GetName(typeof(AXT_BOOLEAN), AXT_BOOLEAN.FALSE) + " Error";
                        WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }
            }
            else
            {
                lblWbs2.BackColor = Color.Lime;
                _procDevice.SetMeasurementWaferIn(MEASUREMENT_ID.WBS2, WAFER_POS_STATUS.ON_WAFER);
            }

            lblWbs2.Text = Status;
            strModuleText[4] = Status;

            Status = _iniFile.ReadValue("WAFER_POS", Enum.GetName(typeof(MEASUREMENT_ID), MEASUREMENT_ID.MLC), "NO_WAFER");

            if (Status == "NO_WAFER" || Status == "")
            {
                if (machineConfig.MlcInWaferUse && _procDevice.DioStates.D409_DI_MLC_Chamber_Wafer_In == true)
                {
                    lblMlc.BackColor = Color.Lime;
                    _procDevice.SetMeasurementWaferIn(MEASUREMENT_ID.MLC, WAFER_POS_STATUS.ON_WAFER);
                }
                else
                    lblMlc.BackColor = Color.DimGray;
            }
            else
            {
                lblMlc.BackColor = Color.Lime;
                _procDevice.SetMeasurementWaferIn(MEASUREMENT_ID.MLC, WAFER_POS_STATUS.ON_WAFER);
            }

            lblMlc.Text = Status;
            strModuleText[5] = Status;

            //set interval
            _tmrMonitor.Interval = 100;
            _tmrMonitor.Tick += TimerMonitor_Tick;
            _tmrMonitor.Start();
            //start timer
            _tmrMonitor.Enabled = false;
        }

        private void TimerMonitor_Tick(object sender, EventArgs e)
        {
            _tmrMonitor.Enabled = false;

            MonitorTick();

            _tmrMonitor.Enabled = true;
        }

        ///// <summary>
        ///// Form stop function
        ///// </summary>
        //public void Stop()
        //{
        //    //stop timer
        //    _tmrMonitor.Enabled = false;
        //}

        private void InitializeIni()
        {
            var sfile = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_MACHINE_FOLDER + DEF_MACHINE._FILE_SETUP_FOLDER + "Recovery.ini";

            if (File.Exists(sfile))
                _iniFile = new IniFile(sfile);
            else
            {
                _iniFile = new IniFile(sfile);
                SaveRecovery();
            }
        }

        private void InitComboBoxesArmSpeed()
        {
            //clear old data
            cmbArmSpeed.Items.Clear();

            //create items
            var itemNames = new string[(int)ROBOT_ARM_SPEED.LOW];

            for (int i = 0; i < (int)ROBOT_ARM_SPEED.MAX - 1; i++)
                itemNames[i] = Enum.GetName(typeof(ROBOT_ARM_SPEED), i + 1);

            cmbArmSpeed.Items.AddRange(itemNames);
            cmbArmSpeed.SelectedIndex = (int)ROBOT_ARM_SPEED.LOW - 1;
            strArmSpeed = cmbArmSpeed.Text;
        }

        public RETURN_CODE SaveRecovery()
        {
            var strMsg = string.Empty;

            try
            {
                _iniFile.WriteValue("WAFER_POS", Enum.GetName(typeof(MOVE_MODULE_ID), MOVE_MODULE_ID.ARM_UP), "NO_WAFER");
                _iniFile.WriteValue("WAFER_POS", Enum.GetName(typeof(MOVE_MODULE_ID), MOVE_MODULE_ID.ARM_DOWN), "NO_WAFER");
                _iniFile.WriteValue("WAFER_POS", Enum.GetName(typeof(MEASUREMENT_ID), MEASUREMENT_ID.WBS1), "NO_WAFER");
                _iniFile.WriteValue("WAFER_POS", Enum.GetName(typeof(MEASUREMENT_ID), MEASUREMENT_ID.MSC), "NO_WAFER");
                _iniFile.WriteValue("WAFER_POS", Enum.GetName(typeof(MEASUREMENT_ID), MEASUREMENT_ID.WBS2), "NO_WAFER");
                _iniFile.WriteValue("WAFER_POS", Enum.GetName(typeof(MEASUREMENT_ID), MEASUREMENT_ID.MLC), "NO_WAFER");

                return RETURN_CODE._TRUE;
            }
            catch
            {
                strMsg = "Recovery SaveRecovery Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return RETURN_CODE._FALSE;
            }
        }

        private void btnRecovery_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();

            strMsg = "Recovery Start Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            if((lblArmUpID.BackColor == Color.Lime && (lblArmUpID.Text == "NO_WAFER" || lblArmUpID.Text == "")) || (lblArmDownID.BackColor == Color.Lime && (lblArmDownID.Text == "NO_WAFER" || lblArmDownID.Text == "")) || 
                (lblWbs1.BackColor == Color.Lime && (lblWbs1.Text == "NO_WAFER" || lblWbs1.Text == "")) || (lblMsc.BackColor == Color.Lime && (lblMsc.Text == "NO_WAFER" || lblMsc.Text == "")) ||
                (lblWbs2.BackColor == Color.Lime && (lblWbs2.Text == "NO_WAFER" || lblWbs2.Text == "")) || (lblMlc.BackColor == Color.Lime && (lblMlc.Text == "NO_WAFER" || lblMlc.Text == "")))
            {
                strMsg = "There are places where there is no Wafer information. Are you sure you want to proceed?";
                popupMsg.SetWorkText(strMsg, true, true);
                if (popupMsg.DialogResult == DialogResult.No)
                    return;
            }

            _procRecovery.AssignRecoveryFormInstance(this);

            //Disable buttons
            btnRecovery.Enabled = false;

            _tmrMonitor.Enabled = true;

            //Start thread
            _procRecovery.StartRunRecoveryMachine();

            if (_procRecovery.IsMachineRecovery)
            {
                Thread.Sleep(100);
                ////Form main close
                _procRecovery.StopRecoveryMachine();
                //_frmMain.Close();
                this.Close();

                _frmMain.StartPosition = FormStartPosition.CenterScreen;
                _frmMain.WindowState = FormWindowState.Maximized;
            }
            _tmrMonitor.Enabled = false;
            btnRecovery.Enabled = true;
        }

        /// <summary>
        /// button Close click event function
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Recovery Cancel Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            ////Form main close
            _procRecovery.StopRecoveryMachine();
            _frmMain.Close();
            this.Close();
        }

        /// <summary>
        /// Run time message function
        /// </summary>
        /// <param name="sMsg">string message</param>
        public void SetRunTimeMsg(string sMsg, Color fcolor)
        {
            //check invoke
            if (lblMessage.InvokeRequired)
            {
                //create delegate
                var dFunc = new RunTimeMsgCallBack(SetRunTimeMsg);

                //add items
                try
                {
                    //Invoke
                    if (this != null)
                        lblMessage.Invoke(dFunc, sMsg, fcolor);
                }
                catch
                {
                }
            }
            else
            {
                //add items
                try
                {
                    //set label message
                    if (!lblMessage.IsDisposed)
                    {
                        lblMessage.Text = sMsg;
                        lblMessage.ForeColor = fcolor;
                    }
                }
                catch
                {
                }
            }
        }

        private void lblModule_DoubleClick(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            Label tmplbl = sender as Label;
            var tag = tmplbl.Tag.ToString();
            POPUP_INPUT_WAFER_DATA popUp = null;

            try
            {
                strMsg = tag + " Label Double Click.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);
                string strtmplbl = string.Empty;
                if (tmplbl.Name == "lblArmUp")
                    strtmplbl = lblArmUpID.Text;
                else if (tmplbl.Name == "lblArmDown")
                    strtmplbl = lblArmDownID.Text;
                else
                    strtmplbl = tmplbl.Text;

                string[] strText = strtmplbl.Split('_');
                popUp = new POPUP_INPUT_WAFER_DATA();

                if(strText[0] == "NO" || strText[0] == "")
                    popUp.SetControl(0, 1);
                else if (strText[0] == "CHECK")
                    popUp.SetControl(1, 1);
                else if (strText[0] == "LEFT")
                    popUp.SetControl(2, Convert.ToInt32(strText[1]));
                else
                    popUp.SetControl(3, Convert.ToInt32(strText[1]));

                if (popUp.DialogResult == DialogResult.Yes)
                {
                    var strControl = popUp.GetControl();

                    switch (tag)
                    {
                        case "ARM UP":
                            if (strControl == "NO_WAFER" || strControl == "")
                            {
                                lblArmUp.ImageIndex = 0;
                                lblArmUpID.BackColor = Color.DimGray;
                            }
                            else
                            {
                                lblArmUp.ImageIndex = 1;
                                lblArmUpID.BackColor = Color.Lime;
                            }

                            lblArmUpID.Text = strControl;
                            strModuleText[0] = strControl;
                            break;

                        case "ARM DOWN":
                            if (strControl == "NO_WAFER" || strControl == "")
                            {
                                lblArmDown.ImageIndex = 0;
                                lblArmDownID.BackColor = Color.DimGray;
                            }
                            else
                            {
                                lblArmDown.ImageIndex = 1;
                                lblArmDownID.BackColor = Color.Lime;
                            }

                            lblArmDownID.Text = strControl;
                            strModuleText[1] = strControl;
                            break;

                        case "WBS1":
                            if (strControl == "NO_WAFER" || strControl == "")
                            {
                                lblWbs1.BackColor = Color.DimGray;
                                _procDevice.SetMeasurementWaferIn(MEASUREMENT_ID.WBS1, WAFER_POS_STATUS.NONE);
                            }
                            else
                            {
                                lblWbs1.BackColor = Color.Lime;
                                _procDevice.SetMeasurementWaferIn(MEASUREMENT_ID.WBS1, WAFER_POS_STATUS.ON_WAFER);
                            }

                            lblWbs1.Text = strControl;
                            strModuleText[2] = strControl;
                            break;

                        case "MSC":
                            if (strControl == "NO_WAFER" || strControl == "")
                            {
                                lblMsc.BackColor = Color.DimGray;
                                _procDevice.SetMeasurementWaferIn(MEASUREMENT_ID.MSC, WAFER_POS_STATUS.NONE);
                            }
                            else
                            {
                                lblMsc.BackColor = Color.Lime;
                                _procDevice.SetMeasurementWaferIn(MEASUREMENT_ID.MSC, WAFER_POS_STATUS.ON_WAFER);
                            }

                            lblMsc.Text = strControl;
                            strModuleText[3] = strControl;
                            break;

                        case "WBS2":
                            if (strControl == "NO_WAFER" || strControl == "")
                            {
                                lblWbs2.BackColor = Color.DimGray;
                                _procDevice.SetMeasurementWaferIn(MEASUREMENT_ID.WBS2, WAFER_POS_STATUS.NONE);
                            }
                            else
                            {
                                lblWbs2.BackColor = Color.Lime;
                                _procDevice.SetMeasurementWaferIn(MEASUREMENT_ID.WBS2, WAFER_POS_STATUS.ON_WAFER);
                            }

                            lblWbs2.Text = strControl;
                            strModuleText[4] = strControl;
                            break;

                        case "MLC":
                            if (strControl == "NO_WAFER" || strControl == "")
                            {
                                lblMlc.BackColor = Color.DimGray;
                                _procDevice.SetMeasurementWaferIn(MEASUREMENT_ID.MLC, WAFER_POS_STATUS.NONE);
                            }
                            else
                            {
                                lblMlc.BackColor = Color.Lime;
                                _procDevice.SetMeasurementWaferIn(MEASUREMENT_ID.MLC, WAFER_POS_STATUS.ON_WAFER);
                            }

                            lblMlc.Text = strControl;
                            strModuleText[5] = strControl;
                            break;
                    }
                }
            }
            catch
            {
                strMsg = tag + " Label Double Click Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
            finally
            {
                popUp.Dispose();
            }
        }

        public void SetModuleInfo(MOVE_MODULE_ID moduleID, bool IsNoWafer)
        {
            this.Invoke(new EventHandler(delegate
            {
                switch (moduleID)
                {
                    case MOVE_MODULE_ID.ARM_UP:
                        lblArmUp.ImageIndex = 0;
                        lblArmUpID.BackColor = Color.DimGray;
                        lblArmUpID.Text = "NO_WAFER";
                        strModuleText[0] = "NO_WAFER";
                        break;

                    case MOVE_MODULE_ID.ARM_DOWN:
                        lblArmDown.ImageIndex = 0;
                        lblArmDownID.BackColor = Color.DimGray;
                        lblArmDownID.Text = "NO_WAFER";
                        strModuleText[1] = "NO_WAFER";
                        break;

                    case MOVE_MODULE_ID.WBS1:
                        lblWbs1.BackColor = Color.DimGray;
                        _procDevice.SetMeasurementWaferIn(MEASUREMENT_ID.WBS1, WAFER_POS_STATUS.NONE);
                        lblWbs1.Text = "NO_WAFER";
                        strModuleText[2] = "NO_WAFER";
                        break;

                    case MOVE_MODULE_ID.MSC:
                        if (IsNoWafer)
                        {
                            lblMsc.BackColor = Color.DimGray;
                            _procDevice.SetMeasurementWaferIn(MEASUREMENT_ID.MSC, WAFER_POS_STATUS.NONE);
                            lblMsc.Text = "NO_WAFER";
                            strModuleText[3] = "NO_WAFER";
                        }
                        else
                        {
                            lblMsc.BackColor = Color.Lime;
                            _procDevice.SetMeasurementWaferIn(MEASUREMENT_ID.MSC, WAFER_POS_STATUS.ON_WAFER);
                            lblMsc.Text = "CHECK_WAFER";
                            strModuleText[3] = "CHECK_WAFER";
                        }
                        break;

                    case MOVE_MODULE_ID.WBS2:
                        lblWbs2.BackColor = Color.DimGray;
                        _procDevice.SetMeasurementWaferIn(MEASUREMENT_ID.WBS2, WAFER_POS_STATUS.NONE);
                        lblWbs2.Text = "NO_WAFER";
                        strModuleText[4] = "NO_WAFER";
                        break;

                    case MOVE_MODULE_ID.MLC:
                        lblMlc.BackColor = Color.DimGray;
                        _procDevice.SetMeasurementWaferIn(MEASUREMENT_ID.MLC, WAFER_POS_STATUS.NONE);
                        lblMlc.Text = "NO_WAFER";
                        strModuleText[5] = "NO_WAFER";
                        break;
                }
            }));
        }

        private void cmbArmSpeed_SelectedIndexChanged(object sender, EventArgs e)
        {
            strArmSpeed = cmbArmSpeed.Text;
        }
    }
    // End Class //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
}
