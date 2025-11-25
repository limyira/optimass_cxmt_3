using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;

using Telerik.WinControls.UI;

using uMass_ST.Processes;
using uMass_ST.Definitions;
using uMass_ST.Libraries;
using uMass_ST.Utilities;

using static uMass_ST.Utilities.Log;
using static uMass_ST.Definitions.RETURN_CODE;

namespace uMass_ST.Forms
{
    public partial class FORM_MANUAL : Form
    {
        #region <Defines>
        private enum STATE_ID { NORMAL, RUN, ERROR }
        #endregion </Defines>

        #region <Properties>
        private ProcessMain _procMain;
        private ProcessDevice _procDevice;
        private ProcessSetup _procSetup;

        public FORM_MANUAL_MACHINE_STATE _frmManualStatus;
        public FORM_MANUAL_MEASURE_STATE _frmManualStatusMeasure;

        /// <summary>
        /// Last selected slot no.
        /// </summary>
        private string _lastSelectedSlotSrc;
        private string _lastSelectedSlotDest;

        private ROBOT_ARM_ID ArmId;
        #endregion </Properties>

        public FORM_MANUAL(ProcessMain procMain)
        {
            InitializeComponent();

            _procMain = procMain;
            _procDevice = procMain.ProcDevice;
            _procSetup = procMain.ProcSetup;

            _frmManualStatus = new FORM_MANUAL_MACHINE_STATE(_procMain);
            WinFormUtils.CreateMainWindow(pnlStateWnd, _frmManualStatus, WinFormUtils.SHOW_FORM._TRUE);

            _frmManualStatusMeasure = new FORM_MANUAL_MEASURE_STATE(_procMain);
            WinFormUtils.CreateMainWindow(pnlStateMeasure, _frmManualStatusMeasure, WinFormUtils.SHOW_FORM._TRUE);

            InitProperties();

            InitUI();

            InitDigital();
        }

        private void FORM_MANUAL_Load(object sender, EventArgs e)
        {
            var configMachine = _procSetup.GetMachineConfig();
            UpdateFromUI(configMachine);
        }

        private void FORM_MANUAL_VisibleChanged(object sender, EventArgs e)
        {
            var configMachine = _procSetup.GetMachineConfig();

            if (!this.Visible) _procDevice.SetSpeed((int)configMachine.MoveSpeed, (int)configMachine.AwcSpeed);
            Thread.Sleep(300);

            //if (this.Visible)
            //    _procDevice.SetSpeed((int)Enum.Parse(typeof(ROBOT_ARM_SPEED), cmbArmSpeed.Text), (int)configMachine.AwcSpeed);
            //else
            //    _procDevice.SetSpeed((int)configMachine.MoveSpeed, (int)configMachine.AwcSpeed);

            ArmUseSet();
        }

        public void UpdateState()
        {
            string strMsg = string.Empty;
            var status = _procMain.ProcDevice.Motion.GetMotorStatus(Libraries.AXIS.MLC_Z); //250811Test
            try
            {
                if (_procDevice.IsOpenedDevices())
                {
                    if (this.InvokeRequired)
                    {
                        this.Invoke(new MethodInvoker(() =>
                        {
                            SetLEDColor(lblStatusWbs1Vacuum, _procDevice.DioStates.D300_DI_WBS1_Chamber_Wafer_Vacuum_OK);
                            SetLEDColor(lblStatusWbs1InWafer, !_procDevice.DioStates.D303_DI_WBS1_Chamber_Wafer_In_b);

                            SetLEDColor(lblStatusMscInWafer, _procDevice.DioStates.D302_DI_MSC_Chamber_Wafer_In);

                            SetLEDColor(lblStatusWbs2Vacuum, _procDevice.DioStates.D304_DI_WBS2_Chamber_Wafer_Vacuum_OK);
                            SetLEDColor(lblStatusWbs2InWafer, _procDevice.DioStates.D305_DI_WBS2_Chamber_Wafer_In);

                            SetLEDColor(lblStatusMlcInWafer, _procDevice.DioStates.D409_DI_MLC_Chamber_Wafer_In);
                            SetLEDColor(lblStatusMlcUp, _procDevice.DioStates.D410_DI_MLC_Chamber_Cap_Up && status.bPositiveLimit);
                            SetLEDColor(lblStatusMlcDown, _procDevice.DioStates.D411_DI_MLC_Chamber_Cap_Down && status.bNegativeLimit);
                        }));
                    }
                    else
                    {
                        SetLEDColor(lblStatusWbs1Vacuum, _procDevice.DioStates.D300_DI_WBS1_Chamber_Wafer_Vacuum_OK);
                        SetLEDColor(lblStatusWbs1InWafer, !_procDevice.DioStates.D303_DI_WBS1_Chamber_Wafer_In_b);

                        SetLEDColor(lblStatusMscInWafer, _procDevice.DioStates.D302_DI_MSC_Chamber_Wafer_In);

                        SetLEDColor(lblStatusWbs2Vacuum, _procDevice.DioStates.D304_DI_WBS2_Chamber_Wafer_Vacuum_OK);
                        SetLEDColor(lblStatusWbs2InWafer, _procDevice.DioStates.D305_DI_WBS2_Chamber_Wafer_In);

                        SetLEDColor(lblStatusMlcInWafer, _procDevice.DioStates.D409_DI_MLC_Chamber_Wafer_In);
                        SetLEDColor(lblStatusMlcUp, _procDevice.DioStates.D410_DI_MLC_Chamber_Cap_Up && status.bPositiveLimit);
                        SetLEDColor(lblStatusMlcDown, _procDevice.DioStates.D411_DI_MLC_Chamber_Cap_Down && status.bNegativeLimit);
                    }
                }
            }
            catch
            {
                strMsg = "Manual Update State Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
        }

        private void SetLEDColor(object sender, bool isOnOff)
        {
            //send object
            var tmplbl = sender as Label;

            if (isOnOff)
                tmplbl.ImageIndex = (int)STATE_ID.RUN;
            else
                tmplbl.ImageIndex = (int)STATE_ID.NORMAL;
        }

        public void DisplayAnalogSensor(decimal[] dCurData)
        {
            var strMsg = string.Empty;

            try
            {
                if (this.InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(() =>
                    {
                        if (dCurData[0] != 0)
                            lblPressure.Text = dCurData[0].ToString();

                        if (dCurData[1] != 0)
                            lblTemperature.Text = dCurData[1].ToString();

                        if (dCurData[2] != 0)
                            lblHumidity.Text = dCurData[2].ToString();
                        //if (dCurData[3] != 0)
                        //    lblWbs1Temp.Text = dCurData[3].ToString();
                        //if (dCurData[4] != 0)
                        //    lblWbs2Temp.Text = dCurData[4].ToString();
                    }));
                }
                else
                {
                    if (dCurData[0] != 0)
                        lblPressure.Text = dCurData[0].ToString();

                    if (dCurData[1] != 0)
                        lblTemperature.Text = dCurData[1].ToString();

                    if (dCurData[2] != 0)
                        lblHumidity.Text = dCurData[2].ToString();
                    //if (dCurData[3] != 0)
                    //    lblWbs1Temp.Text = dCurData[3].ToString();
                    //if (dCurData[4] != 0)
                    //    lblWbs2Temp.Text = dCurData[4].ToString();
                }
            }
            catch
            {
                strMsg = "Manual Display Analog Sensor Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
        }

        public void DisplayLoadcell()
        {
            var strMsg = string.Empty;

            try
            {
                this.Invoke(new EventHandler(delegate
                {
                    digitBalance.Value = string.Format("{0:F6}", Convert.ToDecimal(Math.Round(_procDevice.Loadcell.Value, 6)));
                }));
            }
            catch
            {
                strMsg = "Manual Display Loadcell Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
        }

        #region <Init form>
        private void InitProperties()
        {
            ArmId = ROBOT_ARM_ID.UP;
        }

        private int GetNumSlot(LOADPORT_ID loadPortID)
        {
            int numSlots = 25;
            return numSlots;
        }

        private void InitUI()
        {
            //Init. map grid
            var numSlotsLeft = GetNumSlot(LOADPORT_ID.LEFT);
            WinFormUtils.CreateMapGridCheck(gridViewLpmLeftMapData, numSlotsLeft, false);

            var numSlotsRight = GetNumSlot(LOADPORT_ID.RIGHT);
            WinFormUtils.CreateMapGridCheck(gridViewLpmRightMapData, numSlotsLeft, false);

            numN2Front.Minimum = 0;
            numN2Front.Maximum = 100;
            numN2Rear.Minimum = 0;
            numN2Rear.Maximum = 100;

            //clear slot num
            _lastSelectedSlotSrc = "1";
            _lastSelectedSlotDest = "1";

            numUDArmSrcSlotID.Minimum = 1;
            numUDArmSrcSlotID.Maximum = 25;
            numUDArmDestSlotID.Minimum = 1;
            numUDArmDestSlotID.Maximum = 25;
        }

        void InitDigital()
        {
            digitBalance.ColorBackground = Color.FromArgb(7, 8, 17);
            digitBalance.ColorDark = Color.FromArgb(25, 25, 25);
            digitBalance.ColorLight = Color.LawnGreen;
            digitBalance.Value = "0.000000";
        }

        private void InitComboBoxesArm()
        {
            var configMachine = _procSetup.GetMachineConfig();

            //clear old data
            cmbArmLocationSrc.Items.Clear();
            cmbArmLocationDest.Items.Clear();

            int nCount = 0;
            for (int i = 0; i < (int)ROBOT_STAGES_NAME.MAX; i++)
            {
                if (configMachine.LoadPortUse == LPM_USE_MODE.LPM_LEFT && i == (int)ROBOT_STAGES_NAME.LOADPORT_LEFT)
                    continue;
                else if (configMachine.LoadPortUse == LPM_USE_MODE.LPM_RIGHT && i == (int)ROBOT_STAGES_NAME.LOADPORT_RIGHT)
                    continue;

                if (!configMachine.Wbs1Use && i == (int)ROBOT_STAGES_NAME.MEASUREMENT_WBS1)
                    continue;

                if (!configMachine.Wbs2Use && i == (int)ROBOT_STAGES_NAME.MEASUREMENT_WBS2)
                    continue;

                nCount++;
            }

            //create items
            var itemNames = new string[nCount];
            nCount = 0;
            for (int i = 0; i < (int)ROBOT_STAGES_NAME.MAX; i++)
            {
                if (configMachine.LoadPortUse == LPM_USE_MODE.LPM_LEFT && i == (int)ROBOT_STAGES_NAME.LOADPORT_LEFT)
                    continue;
                else if (configMachine.LoadPortUse == LPM_USE_MODE.LPM_RIGHT && i == (int)ROBOT_STAGES_NAME.LOADPORT_RIGHT)
                    continue;

                if (!configMachine.Wbs1Use && i == (int)ROBOT_STAGES_NAME.MEASUREMENT_WBS1)
                    continue;

                if (!configMachine.Wbs2Use && i == (int)ROBOT_STAGES_NAME.MEASUREMENT_WBS2)
                    continue;

                itemNames[nCount] = Enum.GetName(typeof(ROBOT_STAGES_NAME), i);
                nCount++;
            }

            cmbArmLocationSrc.Items.AddRange(itemNames);
            cmbArmLocationSrc.SelectedIndex = 0;

            cmbArmLocationDest.Items.AddRange(itemNames);
            cmbArmLocationDest.SelectedIndex = 1;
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
            cmbArmSpeed.SelectedIndex = (int)ROBOT_ARM_SPEED.HIGH - 1;
        }

        public void UpdateFromUI(MachineConfigModel configMachine)
        {
            if (configMachine.LoadPortUse == LPM_USE_MODE.ALL)
            {
                grpLpmLeft.Enabled = true;
                grpLpmRight.Enabled = true;
            }
            else if (configMachine.LoadPortUse == LPM_USE_MODE.LPM_LEFT)
                grpLpmRight.Enabled = false;
            else
                grpLpmLeft.Enabled = false;

            if (configMachine.Wbs1Use)
                grpWbs1Chamber.Enabled = true;
            else
                grpWbs1Chamber.Enabled = false;

            if (configMachine.Wbs2Use)
                grpWbs2Chamber.Enabled = true;
            else
                grpWbs2Chamber.Enabled = false;

            InitComboBoxesArm();
            InitComboBoxesArmSpeed();
        }
        #endregion </Init form>

        #region <LoadPort Operations>

        public RadGridView GetGridViewObject(LOADPORT_ID loadPortID)
        {
            RadGridView tempGridView = null;
            if (loadPortID == LOADPORT_ID.LEFT)
                tempGridView = gridViewLpmLeftMapData;
            else if (loadPortID == LOADPORT_ID.RIGHT)
                tempGridView = gridViewLpmRightMapData;

            return tempGridView;
        }

        private string InitializeLoadPort(LOADPORT_ID loadPortID)
        {
            string strMsg = string.Empty;
            var deviceLoadPort = DEVICE_MODULE_ID.LOADPORT_LEFT;

            if (loadPortID == LOADPORT_ID.LEFT)
                deviceLoadPort = DEVICE_MODULE_ID.LOADPORT_LEFT;
            else if (loadPortID == LOADPORT_ID.RIGHT)
                deviceLoadPort = DEVICE_MODULE_ID.LOADPORT_RIGHT;

            var machineConfig = _procSetup.GetMachineConfig();
            if ((machineConfig.LoadPortUse == LPM_USE_MODE.LPM_LEFT && loadPortID == LOADPORT_ID.RIGHT) ||
                (machineConfig.LoadPortUse == LPM_USE_MODE.LPM_RIGHT && loadPortID == LOADPORT_ID.LEFT))
            {
                strMsg = "Please Check LoadPortUse!";
                return strMsg;
            }

            try
            {
                if (!_procDevice.CheckOpenedADevice(deviceLoadPort))
                {
                    strMsg = "Device port is closed.";
                    return strMsg;
                }

                Thread.Sleep(100);
                // Do Initialize lom
                if (_procDevice.InitializeLoadPort(loadPortID) == _FALSE)
                    return _procDevice.ErrorDescription;

                if (loadPortID == LOADPORT_ID.LEFT)
                {
                    btnLpmLeftLoadCassette.Text = "LOAD FOUP";
                    btnLpmLeftClamp.Text = "CLAMP";
                    btnLpmLeftDocking.Text = "DOCKING";
                    btnLpmLeftDoorOpen.Text = "DOOR OPEN";
                    btnLpmLeftMoveZPos.Text = "MOVE LOAD POS";
                }
                else
                {
                    btnLpmRightLoadCassette.Text = "LOAD FOUP";
                    btnLpmRightClamp.Text = "CLAMP";
                    btnLpmRightDocking.Text = "DOCKING";
                    btnLpmRightDoorOpen.Text = "DOOR OPEN";
                    btnLpmRightMoveZPos.Text = "MOVE LOAD POS";
                }

                if (!_procDevice.CheckInitADevice(deviceLoadPort))
                    return _procDevice.ErrorDescription;

                return strMsg;
            }
            catch
            {
                strMsg = "Initialize LoadPort Error.";
                return strMsg;
            }
        }

        private string LoadCassette(LOADPORT_ID loadPortID)
        {
            string strMsg = string.Empty;
            var deviceLoadPort = ConvertLoadportToDeviceModule(loadPortID);

            var numSlots = GetNumSlot(loadPortID);
            var gridviewObj = GetGridViewObject(loadPortID);

            if (!_procDevice.CheckOpenedADevice(deviceLoadPort))
            {
                strMsg = "Device port is closed.";
                return strMsg;
            }

            // Check Loaded
            var lpmCtrl = _procDevice.LoadPortLeft;
            if (loadPortID == LOADPORT_ID.LEFT)
                lpmCtrl = _procDevice.LoadPortLeft;
            else if (loadPortID == LOADPORT_ID.RIGHT)
                lpmCtrl = _procDevice.LoadPortRight;

            if (lpmCtrl.IsLoaded)
            {
                strMsg = "LPM " + loadPortID.ToString() + " is already loaded!";
                return strMsg;
            }

            try
            {
                // Init gridview of mapdata
                WinFormUtils.CreateMapGridCheck(gridviewObj, numSlots, false);

                if (_procDevice.DoLoadLpm(loadPortID) == _FALSE || _procDevice.IsError)
                    return _procDevice.ErrorDescription;

                // Redraw mapdata
                SLOT_STATUS[] waferMap;

                if (!_procMain.ProcJobs.bDryRun)
                    waferMap = _procDevice.GetLoadportMapFromLpm(loadPortID);
                else
                {
                    var lpmMap = new SLOT_STATUS[numSlots];
                    for (int i = 0; i < numSlots; i++)
                        lpmMap[i] = SLOT_STATUS.IN_WAFER;

                    waferMap = lpmMap;
                }

                if (waferMap != null)
                    WinFormUtils.ReDrawMapData(gridviewObj, numSlots, waferMap);
                else
                    strMsg = "Can not read LPM map";

                return strMsg;
            }
            catch
            {
                strMsg = "Load Cassette Error.";
                return strMsg;
            }
        }

        private string UnloadCassette(LOADPORT_ID loadPortID)
        {
            string strMsg = string.Empty;
            var deviceLoadPort = ConvertLoadportToDeviceModule(loadPortID);

            var numSlots = GetNumSlot(loadPortID);
            var gridviewObj = GetGridViewObject(loadPortID);

            if (!_procDevice.CheckOpenedADevice(deviceLoadPort))
            {
                strMsg = "Device port is closed.";
                return strMsg;
            }

            // Check Loaded
            var lpmCtrl = _procDevice.LoadPortLeft;
            if (loadPortID == LOADPORT_ID.LEFT)
                lpmCtrl = _procDevice.LoadPortLeft;
            else if (loadPortID == LOADPORT_ID.RIGHT)
                lpmCtrl = _procDevice.LoadPortRight;


            if (!lpmCtrl.IsLoaded)
            {
                strMsg = "LPM " + loadPortID.ToString() + " is not loaded!";
                return strMsg;
            }

            try
            {
                // Init gridview of mapdata
                WinFormUtils.CreateMapGridCheck(gridviewObj, numSlots, false);

                if (_procDevice.DoUnloadLpm(loadPortID) == _FALSE || _procDevice.IsError)
                    return _procDevice.ErrorDescription;

                // Redraw mapdata
                SLOT_STATUS[] waferMap;

                if (!_procMain.ProcJobs.bDryRun)
                    waferMap = _procDevice.GetLoadportMapFromLpm(loadPortID);
                else
                {
                    var lpmMap = new SLOT_STATUS[numSlots];
                    for (int i = 0; i < numSlots; i++)
                        lpmMap[i] = SLOT_STATUS.IN_WAFER;

                    waferMap = lpmMap;
                }

                if (waferMap != null)
                    WinFormUtils.ReDrawMapData(gridviewObj, numSlots, waferMap);
                else
                    strMsg = "Can not read LPM map";

                return strMsg;
            }
            catch
            {
                strMsg = "Unload Cassette Error.";
                return strMsg;
            }
        }

        private string ClampOpenCassette(LOADPORT_ID loadPortID)
        {
            string strMsg = string.Empty;
            var deviceLoadPort = ConvertLoadportToDeviceModule(loadPortID);

            if (!_procDevice.CheckOpenedADevice(deviceLoadPort))
            {
                strMsg = "Device port is closed.";
                return strMsg;
            }

            // Check Loaded
            var lpmCtrl = _procDevice.LoadPortLeft;
            if (loadPortID == LOADPORT_ID.LEFT)
                lpmCtrl = _procDevice.LoadPortLeft;
            else if (loadPortID == LOADPORT_ID.RIGHT)
                lpmCtrl = _procDevice.LoadPortRight;

            if (lpmCtrl.IsLoaded)
            {
                strMsg = "LPM " + loadPortID.ToString() + " is already loaded!";
                return strMsg;
            }

            try
            {
                if (_procDevice.DoClampOpenLpm(loadPortID) == _FALSE || _procDevice.IsError)
                    return _procDevice.ErrorDescription;

                return strMsg;
            }
            catch
            {
                strMsg = "Clamp Open Cassette Error.";
                return strMsg;
            }
        }

        private string ClampCloseCassette(LOADPORT_ID loadPortID)
        {
            string strMsg = string.Empty;
            var deviceLoadPort = ConvertLoadportToDeviceModule(loadPortID);

            if (!_procDevice.CheckOpenedADevice(deviceLoadPort))
            {
                strMsg = "Device port is closed.";
                return strMsg;
            }

            // Check Loaded
            var lpmCtrl = _procDevice.LoadPortLeft;
            if (loadPortID == LOADPORT_ID.LEFT)
                lpmCtrl = _procDevice.LoadPortLeft;
            else if (loadPortID == LOADPORT_ID.RIGHT)
                lpmCtrl = _procDevice.LoadPortRight;

            if (lpmCtrl.IsLoaded)
            {
                strMsg = "LPM " + loadPortID.ToString() + " is already loaded!";
                return strMsg;
            }

            try
            {
                if (_procDevice.DoClampCloseLpm(loadPortID) == _FALSE || _procDevice.IsError)
                    return _procDevice.ErrorDescription;

                return strMsg;
            }
            catch
            {
                strMsg = "Clamp Close Cassette Error.";
                return strMsg;
            }
        }

        private string DockingCassette(LOADPORT_ID loadPortID)
        {
            string strMsg = string.Empty;
            var deviceLoadPort = ConvertLoadportToDeviceModule(loadPortID);

            if (!_procDevice.CheckOpenedADevice(deviceLoadPort))
            {
                strMsg = "Device port is closed.";
                return strMsg;
            }

            // Check Loaded
            var lpmCtrl = _procDevice.LoadPortLeft;
            if (loadPortID == LOADPORT_ID.LEFT)
                lpmCtrl = _procDevice.LoadPortLeft;
            else if (loadPortID == LOADPORT_ID.RIGHT)
                lpmCtrl = _procDevice.LoadPortRight;

            if (lpmCtrl.IsLoaded)
            {
                strMsg = "LPM " + loadPortID.ToString() + " is already loaded!";
                return strMsg;
            }

            try
            {
                if (_procDevice.DoDockLpm(loadPortID) == _FALSE || _procDevice.IsError)
                    return _procDevice.ErrorDescription;

                return strMsg;
            }
            catch
            {
                strMsg = "Docking Cassette.";
                return strMsg;
            }
        }

        private string UnDockingCassette(LOADPORT_ID loadPortID)
        {
            string strMsg = string.Empty;
            var deviceLoadPort = ConvertLoadportToDeviceModule(loadPortID);

            if (!_procDevice.CheckOpenedADevice(deviceLoadPort))
            {
                strMsg = "Device port is closed.";
                return strMsg;
            }

            // Check Loaded
            var lpmCtrl = _procDevice.LoadPortLeft;
            if (loadPortID == LOADPORT_ID.LEFT)
                lpmCtrl = _procDevice.LoadPortLeft;
            else if (loadPortID == LOADPORT_ID.RIGHT)
                lpmCtrl = _procDevice.LoadPortRight;

            if (lpmCtrl.IsLoaded)
            {
                strMsg = "LPM " + loadPortID.ToString() + " is already loaded!";
                return strMsg;
            }

            try
            {
                if (_procDevice.DoUnDockLpm(loadPortID) == _FALSE || _procDevice.IsError)
                    return _procDevice.ErrorDescription;

                return strMsg;
            }
            catch
            {
                strMsg = "UnDocking Cassette Error.";
                return strMsg;
            }
        }

        private string DoorOpenCassette(LOADPORT_ID loadPortID)
        {
            string strMsg = string.Empty;
            var deviceLoadPort = ConvertLoadportToDeviceModule(loadPortID);

            if (!_procDevice.CheckOpenedADevice(deviceLoadPort))
            {
                strMsg = "Device port is closed.";
                return strMsg;
            }

            try
            {
                if (_procDevice.DoDoorOpenLpm(loadPortID) == _FALSE || _procDevice.IsError)
                    return _procDevice.ErrorDescription;

                return strMsg;
            }
            catch
            {
                strMsg = "Door Open Cassette Error.";
                return strMsg;
            }
        }

        private string DoorCloseCassette(LOADPORT_ID loadPortID)
        {
            string strMsg = string.Empty;
            var deviceLoadPort = ConvertLoadportToDeviceModule(loadPortID);

            if (!_procDevice.CheckOpenedADevice(deviceLoadPort))
            {
                strMsg = "Device port is closed.";
                return strMsg;
            }

            try
            {
                if (_procDevice.DoDoorCloseLpm(loadPortID) == _FALSE || _procDevice.IsError)
                    return _procDevice.ErrorDescription;

                return strMsg;
            }
            catch
            {
                strMsg = "Door Close Cassette Error.";
                return strMsg;
            }
        }

        private string MoveLoadPosCassette(LOADPORT_ID loadPortID)
        {
            string strMsg = string.Empty;
            var deviceLoadPort = ConvertLoadportToDeviceModule(loadPortID);

            if (!_procDevice.CheckOpenedADevice(deviceLoadPort))
            {
                strMsg = "Device port is closed.";
                return strMsg;
            }

            try
            {
                if (_procDevice.DoMoveLoadPosLpm(loadPortID) == _FALSE || _procDevice.IsError)
                    return _procDevice.ErrorDescription;

                return strMsg;
            }
            catch
            {
                strMsg = "Move Load Pos Cassette Error.";
                return strMsg;
            }
        }

        private string MoveUnLoadPosCassette(LOADPORT_ID loadPortID)
        {
            string strMsg = string.Empty;
            var deviceLoadPort = ConvertLoadportToDeviceModule(loadPortID);

            if (!_procDevice.CheckOpenedADevice(deviceLoadPort))
            {
                strMsg = "Device port is closed.";
                return strMsg;
            }

            try
            {
                if (_procDevice.DoMoveUnLoadPosLpm(loadPortID) == _FALSE || _procDevice.IsError)
                    return _procDevice.ErrorDescription;

                return strMsg;
            }
            catch
            {
                strMsg = "Move UnLoad Pos Cassette Error.";
                return strMsg;
            }
        }

        private string N2NozzleUp(LOADPORT_ID loadPortID)
        {
            string strMsg = string.Empty;
            var deviceLoadPort = ConvertLoadportToDeviceModule(loadPortID);

            if (!_procDevice.CheckOpenedADevice(deviceLoadPort))
            {
                strMsg = "Device port is closed.";
                return strMsg;
            }

            try
            {
                if (_procDevice.DoN2NozzleUp(loadPortID) == _FALSE || _procDevice.IsError)
                    return _procDevice.ErrorDescription;

                return strMsg;
            }
            catch
            {
                strMsg = "N2 Nozzle Up Error.";
                return strMsg;
            }
        }

        private string N2NozzleDown(LOADPORT_ID loadPortID)
        {
            string strMsg = string.Empty;
            var deviceLoadPort = ConvertLoadportToDeviceModule(loadPortID);

            if (!_procDevice.CheckOpenedADevice(deviceLoadPort))
            {
                strMsg = "Device port is closed.";
                return strMsg;
            }

            try
            {
                if (_procDevice.DoN2NozzleDown(loadPortID) == _FALSE || _procDevice.IsError)
                    return _procDevice.ErrorDescription;

                return strMsg;
            }
            catch
            {
                strMsg = "N2 Nozzle Down Error.";
                return strMsg;
            }
        }

        private string N2ValveOpen(LOADPORT_ID loadPortID, N2_VALVE_ID valveId)
        {
            string strMsg = string.Empty;
            var deviceLoadPort = ConvertLoadportToDeviceModule(loadPortID);

            if (!_procDevice.CheckOpenedADevice(deviceLoadPort))
            {
                strMsg = "Device port is closed.";
                return strMsg;
            }

            try
            {
                if (_procDevice.DoN2ValveOpen(loadPortID, valveId, Convert.ToSingle(numN2Front.Value), Convert.ToSingle(numN2Rear.Value)) == _FALSE || _procDevice.IsError)
                    return _procDevice.ErrorDescription;

                return strMsg;
            }
            catch
            {
                strMsg = "N2 Valve Open Error.";
                return strMsg;
            }
        }

        private string N2ValveClose(LOADPORT_ID loadPortID)
        {
            string strMsg = string.Empty;
            var deviceLoadPort = ConvertLoadportToDeviceModule(loadPortID);

            if (!_procDevice.CheckOpenedADevice(deviceLoadPort))
            {
                strMsg = "Device port is closed.";
                return strMsg;
            }

            try
            {
                if (_procDevice.DoN2ValveClose(loadPortID) == _FALSE || _procDevice.IsError)
                    return _procDevice.ErrorDescription;

                return strMsg;
            }
            catch
            {
                strMsg = "N2 Valve Close Error.";
                return strMsg;
            }
        }

        private void ClearButtonLeft()
        {
            btnLpmLeftLoadCassette.Text = "LOAD FOUP";
            btnLpmLeftClamp.Text = "CLAMP";
            btnLpmLeftDocking.Text = "DOCKING";
            btnLpmLeftDoorOpen.Text = "DOOR OPEN";
            btnLpmLeftMoveZPos.Text = "MOVE LOAD POS";
            _procMain.ProcJobs.SetLoadedLpms(LOADPORT_ID.LEFT, false);
            btnLpmN2LeftNozzle.Text = "NOZZLE UP";
            btnLpmN2LeftValve.Text = "VALVE OPEN";
        }

        private void ClearButtonRight()
        {
            btnLpmRightLoadCassette.Text = "LOAD FOUP";
            btnLpmRightClamp.Text = "CLAMP";
            btnLpmRightDocking.Text = "DOCKING";
            btnLpmRightDoorOpen.Text = "DOOR OPEN";
            btnLpmRightMoveZPos.Text = "MOVE LOAD POS";
            _procMain.ProcJobs.SetLoadedLpms(LOADPORT_ID.RIGHT, false);
            btnLpmN2RightNozzle.Text = "NOZZLE UP";
            btnLpmN2RightValve.Text = "VALVE OPEN";
        }
        #endregion </LoadPort Operations>

        #region <Arm Operations>
        private string InitializeArm()
        {
            var strMsg = string.Empty;

            try
            {
                if (!_procDevice.CheckOpenedADevice(DEVICE_MODULE_ID.ROBOT_ARM))
                {
                    strMsg = "Robot arm comport is closed.";
                    return strMsg;
                }

                Thread.Sleep(100);

                //Do init.
                if (_procDevice.InitializeRobotArm() == _FALSE)
                    return _procDevice.ErrorDescription;

                //check init. flag
                if (!_procDevice.CheckInitADevice(DEVICE_MODULE_ID.ROBOT_ARM))
                    return _procDevice.ErrorDescription;

                return strMsg;
            }
            catch
            {
                strMsg = "Initialize Arm Error.";
                return strMsg;
            }
        }

        private string MoveArmFromSourceToDest()
        {
            var strMsg = string.Empty;

            try
            {
                strMsg = CheckArmInputSrcDestSlot();

                if (strMsg != string.Empty)
                    return strMsg;

                // Get stageID of souce from here..
                var stageSrcName = WinFormUtils.ComboBoxGetStageName(cmbArmLocationSrc);
                var strSrcSlot = Convert.ToInt32(numUDArmSrcSlotID.Value);

                var stageDestName = WinFormUtils.ComboBoxGetStageName(cmbArmLocationDest);
                var strDestSlot = Convert.ToInt32(numUDArmDestSlotID.Value);

                //Move robot command
                if (_procDevice.MoveArmRobot(stageSrcName, strSrcSlot, stageDestName, strDestSlot, ArmId, true) == _FALSE || _procDevice.IsError)
                    return _procDevice.ErrorDescription;

                return DrawWaferMapToGridView(stageSrcName, strSrcSlot, stageDestName, strDestSlot);
            }
            catch
            {
                strMsg = "Move Arm From Source To Dest Error.";
                return strMsg;
            }
        }

        private string MoveArmTakeWafer()
        {
            var strMsg = string.Empty;

            try
            {
                if (cmbArmLocationSrc.SelectedIndex < 2)
                {
                    if (_lastSelectedSlotSrc == "0" || _lastSelectedSlotSrc == "")
                    {
                        strMsg = "There is no selected cassette slot.";
                        return strMsg;
                    }
                }

                var stageSrcName = WinFormUtils.ComboBoxGetStageName(cmbArmLocationSrc);
                var strSrcSlot = Convert.ToInt32(numUDArmSrcSlotID.Value);

                strMsg = "Robot arm is moving to take wafer from " + stageSrcName.ToString() + " -Slot: " + strSrcSlot.ToString();
                WriteLog(strMsg, TYPE.MANUAL);
                strMsg = string.Empty;

                //Move robot command
                if (_procDevice.TakeWaferFromASrc(stageSrcName, strSrcSlot, ArmId, true) == _FALSE || _procDevice.IsError)
                    return _procDevice.ErrorDescription;

                if (stageSrcName == ROBOT_STAGES_NAME.MEASUREMENT_MSC)
                    _procDevice.WriteRecovery(MOVE_MODULE_ID.MSC, "NO_WAFER");

                DrawGetWaferMapToGridView(stageSrcName, strSrcSlot);
                return strMsg;
            }
            catch
            {
                strMsg = "Move Arm Take Wafer Error.";
                return strMsg;
            }
        }

        private string MoveArmPutWafer()
        {
            var strMsg = string.Empty;

            try
            {
                if (cmbArmLocationDest.SelectedIndex < 2)
                {
                    if (_lastSelectedSlotDest == "0" || _lastSelectedSlotDest == "")
                    {
                        strMsg = "There is no selected cassette slot.";
                        return strMsg;
                    }
                }

                var stageDestName = WinFormUtils.ComboBoxGetStageName(cmbArmLocationDest);
                var strDestSlot = Convert.ToInt32(numUDArmDestSlotID.Value);

                strMsg = "Robot arm is moving to Put Wafer to " + stageDestName.ToString() + " -Slot: " + strDestSlot.ToString();
                WriteLog(strMsg, TYPE.MANUAL);
                strMsg = string.Empty;

                //Move robot command
                if (_procDevice.PutWaferToADest(stageDestName, strDestSlot, ArmId, true) == _FALSE || _procDevice.IsError)
                    return _procDevice.ErrorDescription;

                if (stageDestName == ROBOT_STAGES_NAME.MEASUREMENT_MSC)
                    _procDevice.WriteRecovery(MOVE_MODULE_ID.MSC, "CHECK_WAFER");

                var gridViewDest = GetGridViewObject(stageDestName);
                if (gridViewDest != null)
                    return WinFormUtils.ReDrawMapData(gridViewDest, strDestSlot, SLOT_STATUS.IN_WAFER);

                return strMsg;
            }
            catch
            {
                strMsg = "Move Arm Put Wafer Error.";
                return strMsg;
            }
        }

        private string MoveArmAwcCalibraion()
        {
            var configMachine = _procMain.ProcSetup.GetMachineConfig();
            var strMsg = string.Empty;
            var strErr = string.Empty;

            try
            {
                if(_procDevice.SetSpeed((int)configMachine.AwcSpeed, (int)configMachine.AwcSpeed) == _FALSE || _procDevice.IsError)
                    return _procDevice.ErrorDescription;

                strErr = _procDevice.RobotArm.SetTransportMode(2);

                if (strErr != string.Empty)
                    return strErr;

                var stageDestName = ROBOT_STAGES_NAME.MEASUREMENT_MLC;

                strMsg = "Robot arm is moving to Put Wafer to " + stageDestName.ToString() + " -Slot: 1";
                WriteLog(strMsg, TYPE.MANUAL);
                strMsg = string.Empty;

                //Move robot command
                if (_procDevice.PutWaferToADest(stageDestName, 1, ArmId, true) == _FALSE || _procDevice.IsError)
                    return _procDevice.ErrorDescription;

                var stageSrcName = ROBOT_STAGES_NAME.MEASUREMENT_MLC;

                strMsg = "Robot arm is moving to take wafer from " + stageSrcName.ToString() + " -Slot: 1";
                WriteLog(strMsg, TYPE.MANUAL);
                strMsg = string.Empty;

                //Move robot command
                if (_procDevice.TakeWaferFromASrc(stageSrcName, 1, ArmId, true) == _FALSE || _procDevice.IsError)
                    return _procDevice.ErrorDescription;

                if (_procDevice.SetSpeed((int)Enum.Parse(typeof(ROBOT_ARM_SPEED), cmbArmSpeed.Text), (int)configMachine.AwcSpeed) == _FALSE || _procDevice.IsError)
                    return _procDevice.ErrorDescription;

                return strMsg;
            }
            catch
            {
                strMsg = "Move Arm Awc Calibraion Error.";
                return strMsg;
            }
        }

        private string SetArmVacuum(SOLENOID_CHUCKING armVcc)
        {
            var strMsg = string.Empty;

            try
            {
                if (_procDevice.SetArmVacuum(armVcc, ArmId) == _FALSE || _procDevice.IsError)
                    return _procDevice.ErrorDescription;

                return strMsg;
            }
            catch
            {
                strMsg = "Set Arm Vacuum Error.";
                return strMsg;
            }
        }

        private string CheckArmInputSrcDestSlot()
        {
            var strMsg = string.Empty;

            //check selected index
            if (cmbArmLocationSrc.SelectedIndex == cmbArmLocationDest.SelectedIndex)
            {
                //show error message
                strMsg = "Can not go to the same Stage.";
                return strMsg;
            }

            if (cmbArmLocationSrc.SelectedIndex < 2)
            {
                if (_lastSelectedSlotSrc == "0" || _lastSelectedSlotSrc == "")
                {
                    strMsg = "There is no selected cassette slot.";
                    return strMsg;
                }
            }
            if (cmbArmLocationDest.SelectedIndex < 2)
            {
                if (_lastSelectedSlotDest == "0" || _lastSelectedSlotDest == "")
                {
                    strMsg = "There is no selected cassette slot.";
                    return strMsg;
                }
            }

            return strMsg;
        }

        private string DrawWaferMapToGridView(ROBOT_STAGES_NAME stageSrc, int slotSrc, ROBOT_STAGES_NAME stageDest, int slotDest)
        {
            var strMsg = string.Empty;

            try
            {
                var gridViewSrc = GetGridViewObject(stageSrc);
                if (gridViewSrc != null)
                    WinFormUtils.ReDrawMapData(gridViewSrc, slotSrc, SLOT_STATUS.NO_WAFER);
                Thread.Sleep(10);

                var gridViewDest = GetGridViewObject(stageDest);
                if (gridViewDest != null)
                    WinFormUtils.ReDrawMapData(gridViewDest, slotDest, SLOT_STATUS.IN_WAFER);

                return strMsg;
            }
            catch
            {
                strMsg = "Draw WaferMap To GridView Error.";
                return strMsg;
            }
        }

        private void DrawGetWaferMapToGridView(ROBOT_STAGES_NAME stageSrc, int slotSrc)
        {
            try
            {
                var gridViewSrc = GetGridViewObject(stageSrc);
                if (gridViewSrc != null)
                    WinFormUtils.ReDrawMapData(gridViewSrc, slotSrc, SLOT_STATUS.NO_WAFER);
            }
            catch
            {
            }
        }

        private RadGridView GetGridViewObject(ROBOT_STAGES_NAME stageName)
        {
            RadGridView tempGridView = null;
            switch (stageName)
            {
                case ROBOT_STAGES_NAME.LOADPORT_LEFT:
                    tempGridView = gridViewLpmLeftMapData;
                    break;
                case ROBOT_STAGES_NAME.LOADPORT_RIGHT:
                    tempGridView = gridViewLpmRightMapData;
                    break;
                case ROBOT_STAGES_NAME.MEASUREMENT_WBS1:
                case ROBOT_STAGES_NAME.MEASUREMENT_MSC:
                case ROBOT_STAGES_NAME.MEASUREMENT_WBS2:
                case ROBOT_STAGES_NAME.MEASUREMENT_MLC:
                case ROBOT_STAGES_NAME.MAX:
                default:
                    break;
            }
            return tempGridView;
        }
        #endregion </Arm Operations>

        #region <Utilities>
        private void EnableGroupBoxs(bool isEnabled)
        {
            grpLpmLeft.Enabled = isEnabled;
            grpLpmRight.Enabled = isEnabled;
            grpLpmN2Left.Enabled = isEnabled;
            grpLpmN2Right.Enabled = isEnabled;
            grpLpmN2Purge.Enabled = isEnabled;
            grpArm.Enabled = isEnabled;
            grpWbs1Chamber.Enabled = isEnabled;
            grpWbs2Chamber.Enabled = isEnabled;
            grpMlcChamber.Enabled = isEnabled;
            btnDoorLock.Enabled = isEnabled;
            btnInitializeAll.Enabled = isEnabled;
            btnClearWaferPos.Enabled = isEnabled;
            btnClearError.Enabled = isEnabled;
            btnRobotSetSpeed.Enabled = isEnabled;
        }

        public void ArmUseSet()
        {
            var configMachine = _procSetup.GetMachineConfig();

            if (configMachine.ArmUse == ARM_USE_MODE.ALL)
            {
                rdoArmUp.Enabled = true;
                rdoArmDown.Enabled = true;
            }
            else if (configMachine.ArmUse == ARM_USE_MODE.ARM_UP)
            {
                rdoArmUp.IsChecked = true;
                rdoArmUp.Enabled = true;
                rdoArmDown.Enabled = false;
            }
            else
            {
                rdoArmDown.IsChecked = true;
                rdoArmUp.Enabled = false;
                rdoArmDown.Enabled = true;
            }
        }

        private DEVICE_MODULE_ID ConvertLoadportToDeviceModule(LOADPORT_ID loadPortID)
        {
            var retVal = DEVICE_MODULE_ID.NONE;

            switch (loadPortID)
            {
                case LOADPORT_ID.LEFT:
                    retVal = DEVICE_MODULE_ID.LOADPORT_LEFT;
                    break;
                case LOADPORT_ID.RIGHT:
                    retVal = DEVICE_MODULE_ID.LOADPORT_RIGHT;
                    break;

                case LOADPORT_ID.MAX:
                    retVal = DEVICE_MODULE_ID.NONE;
                    break;
            }
            return retVal;
        }

        public void SetTextRfid(LOADPORT_ID lpmId, string strRfid)
        {
            switch (lpmId)
            {
                case LOADPORT_ID.LEFT:
                    txtRFIDLeft.Text = strRfid;
                    break;
                case LOADPORT_ID.RIGHT:
                    txtRFIDRight.Text = strRfid;
                    break;
            }
        }
        #endregion </Utilities>

        #region <Timer>
        private void _tmrMonitor_Tick(object sender, EventArgs e)
        {
            // Check focus
            if (!this.CanFocus) return;

            if (_procDevice.IsOpenedDevices() == false) return;

            _tmrMonitor.Enabled = false;



            _tmrMonitor.Enabled = true;
        }
        #endregion </Timer>

        #region <Winform events>
        private void btnInitializeAll_Click(object sender, EventArgs e)
        {
            var configMachine = _procSetup.GetMachineConfig();
            string strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();

            try
            {
                strMsg = "InitializeAll Button Click.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

                var curWaferPosRobot = _procDevice.GetCurrentWaferPosRobot();
                if (curWaferPosRobot[(int)ROBOT_ARM_ID.UP] == WAFER_POS_STATUS.ON_WAFER || curWaferPosRobot[(int)ROBOT_ARM_ID.DOWN] == WAFER_POS_STATUS.ON_WAFER)
                {
                    strMsg = " There already have Wafer on Arm. Please remove wafer and re-run Initalize All ";
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING);
                    popupMsg.SetWorkText(strMsg, false, true);
                    if (popupMsg.DialogResult == DialogResult.No)
                        return;
                }

                var curWaferPosMeasurement = _procDevice.GetCurrentWaferPosMeasurement();
                if (curWaferPosMeasurement[(int)MEASUREMENT_ID.WBS1] == WAFER_POS_STATUS.ON_WAFER || curWaferPosMeasurement[(int)MEASUREMENT_ID.WBS2] == WAFER_POS_STATUS.ON_WAFER
                    || curWaferPosMeasurement[(int)MEASUREMENT_ID.MLC] == WAFER_POS_STATUS.ON_WAFER)
                {
                    strMsg = " There already have Wafer on Chamber. Please remove wafer and re-run Initalize All ";
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING);
                    popupMsg.SetWorkText(strMsg, false, true);
                    if (popupMsg.DialogResult == DialogResult.No)
                        return;
                }

                _procDevice.runInitializing = true;
                EnableGroupBoxs(false);

                strMsg = "Do you want to perform Initialize All Modules ?";
                popupMsg.SetWorkText(strMsg, true, true);
                if (popupMsg.DialogResult == DialogResult.No)
                    return;

                if (_procDevice.DoInitializeAll() == _FALSE)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }

                _procDevice.SetSpeed((int)Enum.Parse(typeof(ROBOT_ARM_SPEED), cmbArmSpeed.Text), (int)configMachine.AwcSpeed);
                _procDevice.runInitializing = false;
                ClearButtonLeft();
                ClearButtonRight();
                strMsg = "Modules are Initialzied successfully!!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
            }
            catch
            {
                strMsg = "InitializeAll is Error!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                EnableGroupBoxs(true);
                popupMsg.Dispose();
            }
        }

        private void btnClearWaferPos_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();

            try
            {
                strMsg = "ClearWaferPos Button Click.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

                btnInitializeAll.Enabled = false;
                EnableGroupBoxs(false);
                _procDevice.ClsError();

                strMsg = _procDevice.ClearWaferPos();
                if (strMsg != string.Empty)
                {
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }
                strMsg = "ClearWaferPos successfully!!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
            }
            catch
            {
                strMsg = "ClearWaferPos is Error!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                btnInitializeAll.Enabled = true;
                EnableGroupBoxs(true);
                popupMsg.Dispose();
            }
        }

        private void btnClearError_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "ClearError Button Click.";
            WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

            _procMain.nErrorNo = 0;
            _procDevice.ClsError();

            strMsg = "ClearError successfully!!";
            WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
        }

        private void btnEstop_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Estop Button Click.";
            WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

            if (_procDevice.RobotArm.IsDeviceOpened)
                strMsg = _procDevice.RobotArm.Stop();

            if (strMsg != string.Empty)
            {
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                return;
            }

            if (_procDevice.Motion.IsDeviceOpened)
                _procDevice.Motion.StopAll();

            strMsg = "Estop successfully!!";
            WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
        }

        private void btnRobotSetSpeed_Click(object sender, EventArgs e)
        {
            var configMachine = _procSetup.GetMachineConfig();
            var strMsg = string.Empty;

            strMsg = "Robot SetSpeed Button Click.";
            WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

            if (_procDevice.SetSpeed((int)Enum.Parse(typeof(ROBOT_ARM_SPEED), cmbArmSpeed.Text), (int)configMachine.AwcSpeed) == _FALSE || _procDevice.IsError)
            {
                WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                return;
            }
            Thread.Sleep(300);
            strMsg = "Robot SetSpeed successfully!!";
            WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
        }

        private void btnDoorLock_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Door Loack Button Click.";
            WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

            if (_procDevice.DioMapCtrl.IsDeviceOpened)
                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_1.DO_DOOR_LOCK_OPEN, AXT_BOOLEAN.TRUE);

            strMsg = "Door Loack successfully!!";
            WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
        }

        private void btnInit_Click(object sender, EventArgs e)
        {
            var configMachine = _procSetup.GetMachineConfig();
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();
            var btn = sender as RadButton;
            var tag = btn.Tag.ToString();

            try
            {
                strMsg = tag + " Init Button Click.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

                _procDevice.ClsError();

                switch (tag)
                {
                    case "LEFT":
                        strMsg = "Do you want to initialize the Left Loadport?";
                        popupMsg.SetWorkText(strMsg, true, true);
                        if (popupMsg.DialogResult == DialogResult.No)
                            return;

                        EnableGroupBoxs(false);

                        strMsg = InitializeLoadPort(LOADPORT_ID.LEFT);
                        if (strMsg == string.Empty)
                        {
                            ClearButtonLeft();
                            _procMain.ProcJobs.LeftFoupLoading = false;
                            _procMain.ProcJobs.SetLoadedLpms(LOADPORT_ID.LEFT, false);
                            _procMain.FormJobs._frmJobsMain.SetLeftLoading("LEFT\nLOAD", true);
                            _procDevice.SetCurrPosLpm(LOADPORT_ID.LEFT, LOADPORT_POS_STATES.INITIALIZED);
                        }
                        break;

                    case "RIGHT":
                        strMsg = "Do you want to initialize the Right loadport?";
                        popupMsg.SetWorkText(strMsg, true, true);
                        if (popupMsg.DialogResult == DialogResult.No)
                            return;

                        EnableGroupBoxs(false);

                        strMsg = InitializeLoadPort(LOADPORT_ID.RIGHT);
                        if (strMsg == string.Empty)
                        {
                            ClearButtonRight();
                            _procMain.ProcJobs.RightFoupLoading = false;
                            _procMain.ProcJobs.SetLoadedLpms(LOADPORT_ID.RIGHT, false);
                            _procMain.FormJobs._frmJobsMain.SetRightLoading("RIGHT\nLOAD", true);
                            _procDevice.SetCurrPosLpm(LOADPORT_ID.RIGHT, LOADPORT_POS_STATES.INITIALIZED);
                        }
                        break;

                    case "ARM":
                        strMsg = "Do you want to initialize the Arm?";
                        popupMsg.SetWorkText(strMsg, true, true);
                        if (popupMsg.DialogResult == DialogResult.No)
                            return;

                        EnableGroupBoxs(false);

                        strMsg = InitializeArm();
                        _procDevice.SetSpeed((int)Enum.Parse(typeof(ROBOT_ARM_SPEED), cmbArmSpeed.Text), (int)configMachine.AwcSpeed);
                        break;
                }

                if (strMsg == string.Empty)
                {
                    strMsg = tag == "ARM" ? "Arm Initialize Successfully!!" : tag == "LEFT" ? "Left Loadport Initialize Successfully!!" : "Right Loadport Initialize Successfully!!";
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
                }
                else
                    WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            catch
            {
                strMsg = tag + " Init is Error!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                EnableGroupBoxs(true);
                popupMsg.Dispose();
            }
        }

        private void btn_LoadCassette_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();
            var btn = sender as RadButton;
            var tag = btn.Tag.ToString();

            try
            {
                strMsg = tag + " Load Cassette Button Click.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

                _procDevice.ClsError();

                string strStatus = tag == "LEFT" ? btnLpmLeftLoadCassette.Text : btnLpmRightLoadCassette.Text;

                if (tag == "LEFT")
                {
                    if (!_procDevice.LoadPortLeft.IsInititalized)
                    {
                        strMsg = "Please do initialize LoadPortLeft first.";
                        WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }
                else
                {
                    if (!_procDevice.LoadPortRight.IsInititalized)
                    {
                        strMsg = "Please do initialize LoadPortRight first.";
                        WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }

                switch (tag)
                {
                    case "LEFT":
                        strMsg = strStatus == "LOAD FOUP" ? "Left Foup Loading?" : "Left Foup UnLoading?";

                        popupMsg.SetWorkText(strMsg, true, true);
                        if (popupMsg.DialogResult == DialogResult.No)
                            return;

                        if (strStatus == "LOAD FOUP")
                        {
                            if (_procDevice.GetLeftLoadportStates() == LOADPORT_POS_STATES.LOADED)
                            {
                                strMsg = "Left Loadports are in Semi-Auto mode. Please do Unload first!";
                                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                                return;
                            }

                            EnableGroupBoxs(false);
                            strMsg = LoadCassette(LOADPORT_ID.LEFT);
                            if (strMsg == string.Empty)
                            {
                                btnLpmLeftLoadCassette.Text = "UNLOAD FOUP";
                                btnLpmLeftClamp.Text = "UNCLAMP";
                                btnLpmLeftDocking.Text = "UNDOCKING";
                                btnLpmLeftDoorOpen.Text = "DOOR CLOSE";
                                btnLpmLeftMoveZPos.Text = "MOVE UNLOAD POS";
                                _procMain.ProcJobs.SetLoadedLpms(LOADPORT_ID.LEFT, true);
                            }
                        }
                        else
                        {
                            if (_procDevice.GetLeftLoadportStates() == LOADPORT_POS_STATES.UNLOADED)
                            {
                                strMsg = "Left Loadports are in Semi-Auto mode. Please do load first!";
                                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                                return;
                            }

                            EnableGroupBoxs(false);
                            strMsg = UnloadCassette(LOADPORT_ID.LEFT);
                            if (strMsg == string.Empty)
                            {
                                btnLpmLeftLoadCassette.Text = "LOAD FOUP";
                                btnLpmLeftClamp.Text = "CLAMP";
                                btnLpmLeftDocking.Text = "DOCKING";
                                btnLpmLeftDoorOpen.Text = "DOOR OPEN";
                                btnLpmLeftMoveZPos.Text = "MOVE LOAD POS";
                                _procMain.ProcJobs.SetLoadedLpms(LOADPORT_ID.LEFT, false);
                            }
                        }
                        break;

                    case "RIGHT":
                        strMsg = strStatus == "LOAD FOUP" ? "Right Foup Loading?" : "Right Foup UnLoading?";

                        popupMsg.SetWorkText(strMsg, true, true);
                        if (popupMsg.DialogResult == DialogResult.No)
                            return;

                        if (strStatus == "LOAD FOUP")
                        {
                            if (_procDevice.GetRightLoadportStates() == LOADPORT_POS_STATES.LOADED)
                            {
                                strMsg = "Right Loadports are in Semi-Auto mode. Please do Unload first!";
                                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                                return;
                            }

                            EnableGroupBoxs(false);
                            strMsg = LoadCassette(LOADPORT_ID.RIGHT);
                            if (strMsg == string.Empty)
                            {
                                btnLpmRightLoadCassette.Text = "UNLOAD FOUP";
                                btnLpmRightClamp.Text = "UNCLAMP";
                                btnLpmRightDocking.Text = "UNDOCKING";
                                btnLpmRightDoorOpen.Text = "DOOR CLOSE";
                                btnLpmRightMoveZPos.Text = "MOVE UNLOAD POS";
                                _procMain.ProcJobs.SetLoadedLpms(LOADPORT_ID.RIGHT, true);
                            }
                        }
                        else
                        {
                            if (_procDevice.GetRightLoadportStates() == LOADPORT_POS_STATES.UNLOADED)
                            {
                                strMsg = "Right Loadports are in Semi-Auto mode. Please do load first!";
                                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                                return;
                            }

                            EnableGroupBoxs(false);
                            strMsg = UnloadCassette(LOADPORT_ID.RIGHT);
                            if (strMsg == string.Empty)
                            {
                                btnLpmRightLoadCassette.Text = "LOAD FOUP";
                                btnLpmRightClamp.Text = "CLAMP";
                                btnLpmRightDocking.Text = "DOCKING";
                                btnLpmRightDoorOpen.Text = "DOOR OPEN";
                                btnLpmRightMoveZPos.Text = "MOVE LOAD POS";
                                _procMain.ProcJobs.SetLoadedLpms(LOADPORT_ID.RIGHT, false);
                            }
                        }
                        break;
                }

                if (strMsg == string.Empty)
                {
                    strMsg = tag + " " + strStatus + " is completed!";
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
                }
                else
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            catch
            {
                strMsg = tag + " Load Cassette is Error!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                EnableGroupBoxs(true);
                popupMsg.Dispose();
            }
        }

        private void btnLpmClamp_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();
            var btn = sender as RadButton;
            var tag = btn.Tag.ToString();

            try
            {
                strMsg = tag + " Lpm Clamp Button Click.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

                _procDevice.ClsError();

                string strStatus = tag == "LEFT" ? btnLpmLeftClamp.Text : btnLpmRightClamp.Text;

                if (tag == "LEFT")
                {
                    if (!_procDevice.LoadPortLeft.IsInititalized)
                    {
                        strMsg = "Please do initialize LoadPortLeft first.";
                        WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }
                else
                {
                    if (!_procDevice.LoadPortRight.IsInititalized)
                    {
                        strMsg = "Please do initialize LoadPortRight first.";
                        WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }

                switch (tag)
                {
                    case "LEFT":
                        strMsg = strStatus == "CLAMP" ? "Left Foup Clamping?" : "Left Foup UnClamping?";

                        popupMsg.SetWorkText(strMsg, true, true);
                        if (popupMsg.DialogResult == DialogResult.No)
                            return;

                        if (strStatus == "CLAMP")
                        {
                            if (_procDevice.GetLeftLoadportStates() != LOADPORT_POS_STATES.UNLOADED && _procDevice.GetLeftLoadportStates() != LOADPORT_POS_STATES.INITIALIZED)
                            {
                                strMsg = "The Left Loadport is not ready. Please check the initialization and status!";
                                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                                return;
                            }

                            EnableGroupBoxs(false);
                            strMsg = ClampCloseCassette(LOADPORT_ID.LEFT);
                            if (strMsg == string.Empty)
                                btnLpmLeftClamp.Text = "UNCLAMP";
                        }
                        else
                        {
                            if (_procDevice.GetLeftLoadportStates() != LOADPORT_POS_STATES.CLAMP)
                            {
                                strMsg = "The Left Loadport is not ready. The Door is not Clamped!";
                                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                                return;
                            }

                            EnableGroupBoxs(false);
                            strMsg = ClampOpenCassette(LOADPORT_ID.LEFT);
                            if (strMsg == string.Empty)
                            {
                                btnLpmLeftClamp.Text = "CLAMP";
                                btnLpmLeftLoadCassette.Text = "LOAD FOUP";
                                _procMain.ProcJobs.SetLoadedLpms(LOADPORT_ID.LEFT, false);
                            }
                        }
                        break;

                    case "RIGHT":
                        strMsg = strStatus == "CLAMP" ? "Right Foup Clamping?" : "Right Foup UnClamping?";

                        popupMsg.SetWorkText(strMsg, true, true);
                        if (popupMsg.DialogResult == DialogResult.No)
                            return;

                        if (strStatus == "CLAMP")
                        {
                            if (_procDevice.GetRightLoadportStates() != LOADPORT_POS_STATES.UNLOADED && _procDevice.GetRightLoadportStates() != LOADPORT_POS_STATES.INITIALIZED)
                            {
                                strMsg = "The Right Loadport is not ready. Please check the initialization and status!";
                                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                                return;
                            }

                            EnableGroupBoxs(false);
                            strMsg = ClampCloseCassette(LOADPORT_ID.RIGHT);
                            if (strMsg == string.Empty)
                                btnLpmRightClamp.Text = "UNCLAMP";
                        }
                        else
                        {
                            if (_procDevice.GetRightLoadportStates() != LOADPORT_POS_STATES.CLAMP)
                            {
                                strMsg = "The Right Loadport is not ready. The Door is not Clamped!";
                                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                                return;
                            }

                            EnableGroupBoxs(false);
                            strMsg = ClampOpenCassette(LOADPORT_ID.RIGHT);
                            if (strMsg == string.Empty)
                            {
                                btnLpmRightClamp.Text = "CLAMP";
                                btnLpmRightLoadCassette.Text = "LOAD FOUP";
                                _procMain.ProcJobs.SetLoadedLpms(LOADPORT_ID.RIGHT, false);
                            }
                        }
                        break;
                }

                if (strMsg == string.Empty)
                {
                    strMsg = tag + " " + strStatus + " is completed!";
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
                }
                else
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            catch
            {
                strMsg = tag + " Lpm Clamp is Error!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                EnableGroupBoxs(true);
                popupMsg.Dispose();
            }
        }

        private void btnLpmDocking_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();
            var btn = sender as RadButton;
            var tag = btn.Tag.ToString();

            try
            {
                strMsg = tag + " Lpm Docking Button Click.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

                _procDevice.ClsError();

                string strStatus = tag == "LEFT" ? btnLpmLeftDocking.Text : btnLpmRightDocking.Text;

                if (tag == "LEFT")
                {
                    if (!_procDevice.LoadPortLeft.IsInititalized)
                    {
                        strMsg = "Please do initialize LoadPortLeft first.";
                        WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }
                else
                {
                    if (!_procDevice.LoadPortRight.IsInititalized)
                    {
                        strMsg = "Please do initialize LoadPortRight first.";
                        WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }

                switch (tag)
                {
                    case "LEFT":
                        strMsg = strStatus == "DOCKING" ? "Left Foup docking?" : "Left Foup UnDocking?";

                        popupMsg.SetWorkText(strMsg, true, true);
                        if (popupMsg.DialogResult == DialogResult.No)
                            return;

                        if (strStatus == "DOCKING")
                        {
                            if (_procDevice.GetLeftLoadportStates() != LOADPORT_POS_STATES.CLAMP)
                            {
                                strMsg = "The Left Loadport is not ready. Please Clamp first!";
                                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                                return;
                            }

                            EnableGroupBoxs(false);
                            strMsg = DockingCassette(LOADPORT_ID.LEFT);
                            if (strMsg == string.Empty)
                                btnLpmLeftDocking.Text = "UNDOCKING";
                        }
                        else
                        {
                            if (_procDevice.GetLeftLoadportStates() != LOADPORT_POS_STATES.DOOR_OPEN)
                            {
                                strMsg = "The Left Loadport is not ready. The Door is not open!";
                                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                                return;
                            }

                            EnableGroupBoxs(false);
                            strMsg = UnDockingCassette(LOADPORT_ID.LEFT);
                            if (strMsg == string.Empty)
                                btnLpmLeftDocking.Text = "DOCKING";
                        }
                        break;

                    case "RIGHT":
                        strMsg = strStatus == "DOCKING" ? "Right Foup Docking?" : "Right Foup UnDocking?";

                        popupMsg.SetWorkText(strMsg, true, true);
                        if (popupMsg.DialogResult == DialogResult.No)
                            return;

                        if (strStatus == "DOCKING")
                        {
                            if (_procDevice.GetRightLoadportStates() != LOADPORT_POS_STATES.CLAMP)
                            {
                                strMsg = "The Right Loadport is not ready. Please Clamp first!";
                                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                                return;
                            }

                            EnableGroupBoxs(false);
                            strMsg = DockingCassette(LOADPORT_ID.RIGHT);
                            if (strMsg == string.Empty)
                                btnLpmRightDocking.Text = "UNDOCKING";
                        }
                        else
                        {
                            if (_procDevice.GetRightLoadportStates() != LOADPORT_POS_STATES.DOOR_OPEN)
                            {
                                strMsg = "The Right Loadport is not ready. The Door is not open!";
                                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                                return;
                            }

                            EnableGroupBoxs(false);
                            strMsg = UnDockingCassette(LOADPORT_ID.RIGHT);
                            if (strMsg == string.Empty)
                                btnLpmRightDocking.Text = "DOCKING";
                        }
                        break;
                }

                if (strMsg == string.Empty)
                {
                    strMsg = tag + " " + strStatus + " is completed!";
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
                }
                else
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            catch
            {
                strMsg = tag + " Lpm Docking is Error!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                EnableGroupBoxs(true);
                popupMsg.Dispose();
            }
        }

        private void btnLpmDoorOpen_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();
            var btn = sender as RadButton;
            var tag = btn.Tag.ToString();

            try
            {
                strMsg = tag + " Lpm Door Open Button Click.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

                _procDevice.ClsError();

                string strStatus = tag == "LEFT" ? btnLpmLeftDoorOpen.Text : btnLpmRightDoorOpen.Text;

                if (tag == "LEFT")
                {
                    if (!_procDevice.LoadPortLeft.IsInititalized)
                    {
                        strMsg = "Please do initialize LoadPortLeft first.";
                        WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }
                else
                {
                    if (!_procDevice.LoadPortRight.IsInititalized)
                    {
                        strMsg = "Please do initialize LoadPortRight first.";
                        WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }

                switch (tag)
                {
                    case "LEFT":
                        strMsg = strStatus == "DOOR OPEN" ? "Left Foup Door Open?" : "Left Foup Door Close?";

                        popupMsg.SetWorkText(strMsg, true, true);
                        if (popupMsg.DialogResult == DialogResult.No)
                            return;

                        if (strStatus == "DOOR OPEN")
                        {
                            if (_procDevice.GetLeftLoadportStates() != LOADPORT_POS_STATES.DOCK)
                            {
                                strMsg = "The Left Loadport is not ready. Please Docking first!";
                                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                                return;
                            }

                            EnableGroupBoxs(false);
                            strMsg = DoorOpenCassette(LOADPORT_ID.LEFT);
                            if (strMsg == string.Empty)
                                btnLpmLeftDoorOpen.Text = "DOOR CLOSE";
                        }
                        else
                        {
                            if (_procDevice.GetLeftLoadportStates() != LOADPORT_POS_STATES.DOOR_OPEN)
                            {
                                strMsg = "The Left Loadport is not ready. The Door is not open!";
                                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                                return;
                            }

                            EnableGroupBoxs(false);
                            strMsg = DoorCloseCassette(LOADPORT_ID.LEFT);
                            if (strMsg == string.Empty)
                                btnLpmLeftDoorOpen.Text = "DOOR OPEN";
                        }
                        break;

                    case "RIGHT":
                        strMsg = strStatus == "DOOR OPEN" ? "Right Foup Door Open?" : "Right Foup Door Close?";

                        popupMsg.SetWorkText(strMsg, true, true);
                        if (popupMsg.DialogResult == DialogResult.No)
                            return;

                        if (strStatus == "DOOR OPEN")
                        {
                            if (_procDevice.GetRightLoadportStates() != LOADPORT_POS_STATES.DOCK)
                            {
                                strMsg = "The Right Loadport is not ready. Please Docking first!";
                                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                                return;
                            }

                            EnableGroupBoxs(false);
                            strMsg = DoorOpenCassette(LOADPORT_ID.RIGHT);
                            if (strMsg == string.Empty)
                                btnLpmRightDoorOpen.Text = "DOOR CLOSE";
                        }
                        else
                        {
                            if (_procDevice.GetRightLoadportStates() != LOADPORT_POS_STATES.DOOR_OPEN)
                            {
                                strMsg = "The Right Loadport is not ready. The Door is not open!";
                                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                                return;
                            }

                            EnableGroupBoxs(false);
                            strMsg = DoorCloseCassette(LOADPORT_ID.RIGHT);
                            if (strMsg == string.Empty)
                                btnLpmRightDoorOpen.Text = "DOOR OPEN";
                        }
                        break;
                }

                if (strMsg == string.Empty)
                {
                    strMsg = tag + " " + strStatus + " is completed!";
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
                }
                else
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            catch
            {
                strMsg = tag + " Lpm Door Open is Error!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                EnableGroupBoxs(true);
                popupMsg.Dispose();
            }
        }

        private void btnLpmMoveZPos_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();
            var btn = sender as RadButton;
            var tag = btn.Tag.ToString();

            try
            {
                strMsg = tag + " Lpm MoveZ Pos Button Click.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

                _procDevice.ClsError();

                string strStatus = tag == "LEFT" ? btnLpmLeftMoveZPos.Text : btnLpmRightMoveZPos.Text;

                if (tag == "LEFT")
                {
                    if (!_procDevice.LoadPortLeft.IsInititalized)
                    {
                        strMsg = "Please do initialize LoadPortLeft first.";
                        WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }
                else
                {
                    if (!_procDevice.LoadPortRight.IsInititalized)
                    {
                        strMsg = "Please do initialize LoadPortRight first.";
                        WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }

                switch (tag)
                {
                    case "LEFT":
                        strMsg = strStatus == "MOVE LOAD POS" ? "Left Foup Move Load Pos?" : "Left Foup Move UnLoad Pos?";

                        popupMsg.SetWorkText(strMsg, true, true);
                        if (popupMsg.DialogResult == DialogResult.No)
                            return;

                        if (strStatus == "MOVE LOAD POS")
                        {
                            if (_procDevice.GetLeftLoadportStates() != LOADPORT_POS_STATES.DOOR_OPEN)
                            {
                                strMsg = "The Left Loadport is not ready. Please Door Open first!";
                                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                                return;
                            }

                            EnableGroupBoxs(false);
                            strMsg = MoveLoadPosCassette(LOADPORT_ID.LEFT);
                            if (strMsg == string.Empty)
                            {
                                btnLpmLeftLoadCassette.Text = "UNLOAD FOUP";
                                btnLpmLeftMoveZPos.Text = "MOVE UNLOAD POS";
                                _procMain.ProcJobs.SetLoadedLpms(LOADPORT_ID.LEFT, true);
                            }
                        }
                        else
                        {
                            if (_procDevice.GetLeftLoadportStates() != LOADPORT_POS_STATES.UNLOADED)
                            {
                                strMsg = "The Left Loadport is not ready. The Door is not Unload Pos!";
                                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                                return;
                            }

                            EnableGroupBoxs(false);
                            strMsg = MoveUnLoadPosCassette(LOADPORT_ID.LEFT);
                            if (strMsg == string.Empty)
                            {
                                btnLpmLeftMoveZPos.Text = "MOVE LOAD POS";
                                _procMain.ProcJobs.SetLoadedLpms(LOADPORT_ID.LEFT, false);
                            }
                        }
                        break;

                    case "RIGHT":
                        strMsg = strStatus == "MOVE LOAD POS" ? "Right Foup Move Load Pos?" : "Right Foup Move UnLoad Pos?";

                        popupMsg.SetWorkText(strMsg, true, true);
                        if (popupMsg.DialogResult == DialogResult.No)
                            return;

                        if (strStatus == "MOVE LOAD POS")
                        {
                            if (_procDevice.GetRightLoadportStates() != LOADPORT_POS_STATES.DOOR_OPEN)
                            {
                                strMsg = "The Right Loadport is not ready. Please Door Open first!";
                                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                                return;
                            }

                            EnableGroupBoxs(false);
                            strMsg = MoveLoadPosCassette(LOADPORT_ID.RIGHT);
                            if (strMsg == string.Empty)
                            {
                                btnLpmRightLoadCassette.Text = "UNLOAD FOUP";
                                btnLpmRightMoveZPos.Text = "MOVE UNLOAD POS";
                                _procMain.ProcJobs.SetLoadedLpms(LOADPORT_ID.RIGHT, true);
                            }
                        }
                        else
                        {
                            if (_procDevice.GetRightLoadportStates() != LOADPORT_POS_STATES.UNLOADED)
                            {
                                strMsg = "The Right Loadport is not ready. The Door is not Unload Pos!";
                                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                                return;
                            }

                            EnableGroupBoxs(false);
                            strMsg = MoveUnLoadPosCassette(LOADPORT_ID.RIGHT);
                            if (strMsg == string.Empty)
                            {
                                btnLpmRightMoveZPos.Text = "MOVE LOAD POS";
                                _procMain.ProcJobs.SetLoadedLpms(LOADPORT_ID.RIGHT, false);
                            }
                        }
                        break;
                }

                if (strMsg == string.Empty)
                {
                    strMsg = tag + " " + strStatus + " is completed!";
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
                }
                else
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            catch
            {
                strMsg = tag + " Lpm MoveZ Pos is Error!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                EnableGroupBoxs(true);
                popupMsg.Dispose();
            }
        }

        private void btnLpmN2Nozzle_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();
            var btn = sender as RadButton;
            var tag = btn.Tag.ToString();

            try
            {
                strMsg = tag + " Lpm N2 Nozzle Button Click.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

                _procDevice.ClsError();

                string strStatus = tag == "LEFT" ? btnLpmN2LeftNozzle.Text : btnLpmN2RightNozzle.Text;

                if (tag == "LEFT")
                {
                    if (!_procDevice.LoadPortLeft.IsInititalized)
                    {
                        strMsg = "Please do initialize LoadPortLeft first.";
                        WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }
                else
                {
                    if (!_procDevice.LoadPortRight.IsInititalized)
                    {
                        strMsg = "Please do initialize LoadPortRight first.";
                        WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }

                switch (tag)
                {
                    case "LEFT":
                        strMsg = strStatus == "NOZZLE UP" ? "Left Foup N2 Nozzle Up?" : "Left Foup N2 Nozzle Down?";

                        popupMsg.SetWorkText(strMsg, true, true);
                        if (popupMsg.DialogResult == DialogResult.No)
                            return;

                        if (strStatus == "NOZZLE UP")
                        {
                            EnableGroupBoxs(false);
                            strMsg = N2NozzleUp(LOADPORT_ID.LEFT);
                            if (strMsg == string.Empty)
                                btnLpmN2LeftNozzle.Text = "NOZZLE DOWN";
                        }
                        else
                        {
                            EnableGroupBoxs(false);
                            strMsg = N2NozzleDown(LOADPORT_ID.LEFT);
                            if (strMsg == string.Empty)
                                btnLpmN2LeftNozzle.Text = "NOZZLE UP";
                        }
                        break;

                    case "RIGHT":
                        strMsg = strStatus == "NOZZLE UP" ? "Right Foup N2 Nozzle Up?" : "Right Foup N2 Nozzle Down?";

                        popupMsg.SetWorkText(strMsg, true, true);
                        if (popupMsg.DialogResult == DialogResult.No)
                            return;

                        if (strStatus == "NOZZLE UP")
                        {
                            EnableGroupBoxs(false);
                            strMsg = N2NozzleUp(LOADPORT_ID.RIGHT);
                            if (strMsg == string.Empty)
                                btnLpmN2RightNozzle.Text = "NOZZLE DOWN";
                        }
                        else
                        {
                            EnableGroupBoxs(false);
                            strMsg = N2NozzleDown(LOADPORT_ID.RIGHT);
                            if (strMsg == string.Empty)
                                btnLpmN2RightNozzle.Text = "NOZZLE UP";
                        }
                        break;
                }

                if (strMsg == string.Empty)
                {
                    strMsg = tag + " " + strStatus + " is completed!";
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
                }
                else
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            catch
            {
                strMsg = tag + " Lpm N2 Nozzle is Error!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                EnableGroupBoxs(true);
                popupMsg.Dispose();
            }
        }

        private void btnLpmN2Valve_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();
            var btn = sender as RadButton;
            var tag = btn.Tag.ToString();

            try
            {
                strMsg = tag + " Lpm N2 Valve Button Click.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

                _procDevice.ClsError();

                string strStatus = tag == "LEFT" ? btnLpmN2LeftValve.Text : btnLpmN2RightValve.Text;

                if (tag == "LEFT")
                {
                    if (!_procDevice.LoadPortLeft.IsInititalized)
                    {
                        strMsg = "Please do initialize LoadPortLeft first.";
                        WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }
                else
                {
                    if (!_procDevice.LoadPortRight.IsInititalized)
                    {
                        strMsg = "Please do initialize LoadPortRight first.";
                        WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }

                switch (tag)
                {
                    case "LEFT":
                        strMsg = strStatus == "VALVE OPEN" ? "Left Foup N2 Valve Open?" : "Left Foup N2 Valve Close?";

                        popupMsg.SetWorkText(strMsg, true, true);
                        if (popupMsg.DialogResult == DialogResult.No)
                            return;

                        if (strStatus == "VALVE OPEN")
                        {
                            EnableGroupBoxs(false);
                            if(rdoN2LeftAll.IsChecked)
                                strMsg = N2ValveOpen(LOADPORT_ID.LEFT, N2_VALVE_ID.ALL);
                            else if (rdoN2LeftFront.IsChecked)
                                strMsg = N2ValveOpen(LOADPORT_ID.LEFT, N2_VALVE_ID.FRONT);
                            else
                                strMsg = N2ValveOpen(LOADPORT_ID.LEFT, N2_VALVE_ID.REAR);

                            if (strMsg == string.Empty)
                                btnLpmN2LeftValve.Text = "VALVE CLOSE";
                        }
                        else
                        {
                            EnableGroupBoxs(false);
                            strMsg = N2ValveClose(LOADPORT_ID.LEFT);
                            if (strMsg == string.Empty)
                                btnLpmN2LeftValve.Text = "VALVE OPEN";
                        }
                        break;

                    case "RIGHT":
                        strMsg = strStatus == "VALVE OPEN" ? "Right Foup N2 Valve Open?" : "Right Foup N2 Valve Close?";

                        popupMsg.SetWorkText(strMsg, true, true);
                        if (popupMsg.DialogResult == DialogResult.No)
                            return;

                        if (strStatus == "VALVE OPEN")
                        {
                            EnableGroupBoxs(false);
                            if (rdoN2RightAll.IsChecked)
                                strMsg = N2ValveOpen(LOADPORT_ID.RIGHT, N2_VALVE_ID.ALL);
                            else if (rdoN2RightFront.IsChecked)
                                strMsg = N2ValveOpen(LOADPORT_ID.RIGHT, N2_VALVE_ID.FRONT);
                            else
                                strMsg = N2ValveOpen(LOADPORT_ID.RIGHT, N2_VALVE_ID.REAR);
                            
                            if (strMsg == string.Empty)
                                btnLpmN2RightValve.Text = "VALVE CLOSE";
                        }
                        else
                        {
                            EnableGroupBoxs(false);
                            strMsg = N2ValveClose(LOADPORT_ID.RIGHT);
                            if (strMsg == string.Empty)
                                btnLpmN2RightValve.Text = "VALVE OPEN";
                        }
                        break;
                }

                if (strMsg == string.Empty)
                {
                    strMsg = tag + " " + strStatus + " is completed!";
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
                }
                else
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            catch
            {
                strMsg = tag + " Lpm N2 Valve is Error!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                EnableGroupBoxs(true);
                popupMsg.Dispose();
            }
        }

        private void rdoArm_ToggleStateChanged(object sender, StateChangedEventArgs args)
        {
            var strMsg = string.Empty;

            strMsg = "Arm Checked Changed.";
            WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

            if (rdoArmUp.IsChecked)
                ArmId = ROBOT_ARM_ID.UP;
            else
                ArmId = ROBOT_ARM_ID.DOWN;
        }

        private void btnArmMove_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();
            var configMachine = _procSetup.GetMachineConfig();

            try
            {
                strMsg = "Arm Move Button Click.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

                _procDevice.ClsError();

                var stageSrcName = WinFormUtils.ComboBoxGetStageName(cmbArmLocationSrc);
                var strSrcSlot = Convert.ToInt32(numUDArmSrcSlotID.Value);

                var stageDestName = WinFormUtils.ComboBoxGetStageName(cmbArmLocationDest);
                var strDestSlot = Convert.ToInt32(numUDArmDestSlotID.Value);

                EnableGroupBoxs(false);

                if (!_procDevice.CheckOpenedADevice(DEVICE_MODULE_ID.ROBOT_ARM))
                {
                    strMsg = "Robot arm comport is closed.";
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }

                if (!_procDevice.RobotArm.IsInitialized)
                {
                    strMsg = "Please do initialize Robot first.";
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }

                if (stageSrcName == ROBOT_STAGES_NAME.LOADPORT_LEFT || stageDestName == ROBOT_STAGES_NAME.LOADPORT_LEFT)
                {
                    if (_procMain.ProcJobs.IsLoadedLeftModules() == _FALSE)
                    {
                        strMsg = "Left Loadports are in Semi-Auto mode. Please do Unload in AUTORUN first!";
                        WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                        return;
                    }
                }

                if (stageSrcName == ROBOT_STAGES_NAME.LOADPORT_RIGHT || stageDestName == ROBOT_STAGES_NAME.LOADPORT_RIGHT)
                {
                    if (_procMain.ProcJobs.IsLoadedRightModules() == _FALSE)
                    {
                        strMsg = "Right Loadports are in Semi-Auto mode. Please do Unload in AUTORUN first!";
                        WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                        return;
                    }
                }

                strMsg = "Do you want to move wafer \nfrom: [" + stageSrcName.ToString() + " - Slot: " + strSrcSlot +
                    "] to [" + stageDestName.ToString() + " - Slot: " + strDestSlot + "] ?";
                popupMsg.SetWorkText(strMsg, true, true);
                if (popupMsg.DialogResult == DialogResult.No)
                    return;

                if (stageSrcName == ROBOT_STAGES_NAME.MEASUREMENT_WBS1)
                {
                    if (_procDevice.Wbs1PutReady() == _FALSE || _procDevice.IsError)
                    {
                        WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }
                else if (stageSrcName == ROBOT_STAGES_NAME.MEASUREMENT_MSC)
                {
                    if (_procDevice.MscPutReady() == _FALSE || _procDevice.IsError)
                    {
                        WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }
                else if (stageSrcName == ROBOT_STAGES_NAME.MEASUREMENT_WBS2)
                {
                    if (_procDevice.Wbs2PutReady() == _FALSE || _procDevice.IsError)
                    {
                        WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }
                else if (stageSrcName == ROBOT_STAGES_NAME.MEASUREMENT_MLC)
                {
                    if (_procDevice.MlcPutReady() == _FALSE || _procDevice.IsError)
                    {
                        WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }

                if (stageDestName == ROBOT_STAGES_NAME.MEASUREMENT_WBS1)
                {
                    if (_procDevice.Wbs1GetReady() == _FALSE || _procDevice.IsError)
                    {
                        WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }
                else if (stageDestName == ROBOT_STAGES_NAME.MEASUREMENT_MSC)
                {
                    if (_procDevice.MscGetReady() == _FALSE || _procDevice.IsError)
                    {
                        WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }
                else if (stageDestName == ROBOT_STAGES_NAME.MEASUREMENT_WBS2)
                {
                    if (_procDevice.Wbs2GetReady(false) == _FALSE || _procDevice.IsError)
                    {
                        WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }
                else if (stageDestName == ROBOT_STAGES_NAME.MEASUREMENT_MLC)
                {
                    if (_procDevice.MlcGetReady() == _FALSE || _procDevice.IsError)
                    {
                        WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }

                strMsg = MoveArmFromSourceToDest();

                if (strMsg != string.Empty)
                {
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }
                else
                {
                    if (stageDestName == ROBOT_STAGES_NAME.MEASUREMENT_WBS1)
                    {
                        if (_procDevice.Wbs1InWaferCheck() == _FALSE || _procDevice.IsError)
                        {
                            WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                            return;
                        }
                    }
                    else if (stageDestName == ROBOT_STAGES_NAME.MEASUREMENT_WBS2)
                    {
                        if (_procDevice.Wbs2InWaferCheck() == _FALSE || _procDevice.IsError)
                        {
                            WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                            return;
                        }
                    }
                    strMsg = "Moving wafer is completed!";
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
                }
            }
            catch
            {
                strMsg = "Arm Move is Error!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                EnableGroupBoxs(true);
                popupMsg.Dispose();
            }
        }

        private void btnArmMoveReady_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();
            var stageSrcName = WinFormUtils.ComboBoxGetStageName(cmbArmLocationSrc);
            var strSrcSlot = Convert.ToInt32(numUDArmSrcSlotID.Value);

            try
            {
                strMsg = "Arm Move Ready Button Click.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

                _procDevice.ClsError();

                EnableGroupBoxs(false);

                if (!_procDevice.CheckOpenedADevice(DEVICE_MODULE_ID.ROBOT_ARM))
                {
                    strMsg = "Not connected to the device.";
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }

                if (!_procDevice.RobotArm.IsInitialized)
                {
                    strMsg = "Please do initialize Robot first.";
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }

                strMsg = "Do you want to Arm Move ReadyPos?";
                popupMsg.SetWorkText(strMsg, true, true);
                if (popupMsg.DialogResult == DialogResult.No)
                    return;

                //Move robot command
                if (_procDevice.ApproachRobot(stageSrcName, strSrcSlot, ROBOT_ARM_ID.UP) == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }
                strMsg = "Move Arm To Standby Pos Successfully!!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
            }
            catch
            {
                strMsg = "Arm Move Ready is Error!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                EnableGroupBoxs(true);
                popupMsg.Dispose();
            }
        }

        private void btnArmVccOn_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();

            try
            {
                strMsg = "Arm Vcc On Button Click.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

                _procDevice.ClsError();

                EnableGroupBoxs(false);

                strMsg = SetArmVacuum(SOLENOID_CHUCKING.ON);

                if (strMsg != string.Empty)
                {
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }
                strMsg = "Arm Vacuum On Successfully!!";

                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
            }
            catch
            {
                strMsg = "Arm Vcc On is Error!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                EnableGroupBoxs(true);
                popupMsg.Dispose();
            }
        }

        private void btnArmVccOff_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();

            try
            {
                strMsg = "Arm Vcc Off Button Click.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

                _procDevice.ClsError();

                EnableGroupBoxs(false);

                strMsg = SetArmVacuum(SOLENOID_CHUCKING.OFF);

                if (strMsg != string.Empty)
                {
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }
                strMsg = "Arm Vacuum Off Successfully!!";

                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
            }
            catch
            {
                strMsg = "Arm Vcc Off is Error!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                EnableGroupBoxs(true);
                popupMsg.Dispose();
            }
        }

        private void btnArmGetWafer_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();
            var configMachine = _procSetup.GetMachineConfig();
            var stageSrcName = WinFormUtils.ComboBoxGetStageName(cmbArmLocationSrc);
            var strSrcSlot = Convert.ToInt32(numUDArmSrcSlotID.Value);

            try
            {
                strMsg = "Arm Get Wafer Button Click.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

                _procDevice.ClsError();

                EnableGroupBoxs(false);

                if (!_procDevice.CheckOpenedADevice(DEVICE_MODULE_ID.ROBOT_ARM))
                {
                    strMsg = "Robot arm comport is closed.";
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }

                if (!_procDevice.RobotArm.IsInitialized)
                {
                    strMsg = "Please do initialize Robot first.";
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }

                if (stageSrcName == ROBOT_STAGES_NAME.LOADPORT_LEFT)
                {
                    if (_procMain.ProcJobs.IsLoadedLeftModules() == _FALSE)
                    {
                        strMsg = "Left Loadports are in Semi-Auto mode. Please do Unload in AUTORUN first!";
                        WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                        return;
                    }
                }
                else if (stageSrcName == ROBOT_STAGES_NAME.LOADPORT_RIGHT)
                {
                    if (_procMain.ProcJobs.IsLoadedRightModules() == _FALSE)
                    {
                        strMsg = "Right Loadports are in Semi-Auto mode. Please do Unload in AUTORUN first!";
                        WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                        return;
                    }
                }

                strMsg = "Do you want to Get wafer \nfrom: [" + stageSrcName.ToString() + " - Slot: " + strSrcSlot +
                    "] ?";
                popupMsg.SetWorkText(strMsg, true, true);
                if (popupMsg.DialogResult == DialogResult.No)
                    return;

                if (stageSrcName == ROBOT_STAGES_NAME.MEASUREMENT_WBS1)
                {
                    if (_procDevice.Wbs1PutReady() == _FALSE || _procDevice.IsError)
                    {
                        WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }
                else if (stageSrcName == ROBOT_STAGES_NAME.MEASUREMENT_MSC)
                {
                    if (_procDevice.MscPutReady() == _FALSE || _procDevice.IsError)
                    {
                        WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }
                else if (stageSrcName == ROBOT_STAGES_NAME.MEASUREMENT_WBS2)
                {
                    if (_procDevice.Wbs2PutReady() == _FALSE || _procDevice.IsError)
                    {
                        WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }
                else if (stageSrcName == ROBOT_STAGES_NAME.MEASUREMENT_MLC)
                {
                    if (_procDevice.MlcPutReady() == _FALSE || _procDevice.IsError)
                    {
                        WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }

                strMsg = MoveArmTakeWafer();
                if (strMsg != string.Empty)
                {
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }
                strMsg = "Get wafer is completed!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
            }
            catch
            {
                strMsg = "Arm Get Wafer is Error!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                EnableGroupBoxs(true);
                popupMsg.Dispose();
            }
        }

        private void BtnArmPutWafer_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();
            var configMachine = _procSetup.GetMachineConfig();
            var stageDestName = WinFormUtils.ComboBoxGetStageName(cmbArmLocationDest);
            var strDestSlot = Convert.ToInt32(numUDArmDestSlotID.Value);

            try
            {
                strMsg = "Arm Put Wafer Button Click.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

                _procDevice.ClsError();

                EnableGroupBoxs(false);

                if (!_procDevice.CheckOpenedADevice(DEVICE_MODULE_ID.ROBOT_ARM))
                {
                    strMsg = "Robot arm comport is closed.";
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }

                if (!_procDevice.RobotArm.IsInitialized)
                {
                    strMsg = "Please do initialize Robot first.";
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }

                if (stageDestName == ROBOT_STAGES_NAME.LOADPORT_LEFT)
                {
                    if (_procMain.ProcJobs.IsLoadedLeftModules() == _FALSE)
                    {
                        strMsg = "Left Loadports are in Semi-Auto mode. Please do Load first!";
                        WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                        return;
                    }
                }
                else if (stageDestName == ROBOT_STAGES_NAME.LOADPORT_RIGHT)
                {
                    if (_procMain.ProcJobs.IsLoadedRightModules() == _FALSE)
                    {
                        strMsg = "Right Loadports are in Semi-Auto mode. Please do Load first!";
                        WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                        return;
                    }
                }

                strMsg = "Do you want to put wafer \nfrom: [" + stageDestName.ToString() + " - Slot: " + strDestSlot + "] ?";
                popupMsg.SetWorkText(strMsg, true, true);
                if (popupMsg.DialogResult == DialogResult.No)
                    return;

                if (stageDestName == ROBOT_STAGES_NAME.MEASUREMENT_WBS1)
                {
                    if (_procDevice.Wbs1GetReady() == _FALSE || _procDevice.IsError)
                    {
                        WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }
                else if (stageDestName == ROBOT_STAGES_NAME.MEASUREMENT_MSC)
                {
                    if (_procDevice.MscGetReady() == _FALSE || _procDevice.IsError)
                    {
                        WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }
                else if (stageDestName == ROBOT_STAGES_NAME.MEASUREMENT_WBS2)
                {
                    if (_procDevice.Wbs2GetReady(false) == _FALSE || _procDevice.IsError)
                    {
                        WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }
                else if (stageDestName == ROBOT_STAGES_NAME.MEASUREMENT_MLC)
                {
                    if (_procDevice.MlcGetReady() == _FALSE || _procDevice.IsError)
                    {
                        WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                        return;
                    }
                }

                strMsg = MoveArmPutWafer();
                if (strMsg != string.Empty)
                {
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }
                else
                {
                    if (stageDestName == ROBOT_STAGES_NAME.MEASUREMENT_WBS1)
                    {
                        if (_procDevice.Wbs1InWaferCheck() == _FALSE || _procDevice.IsError)
                        {
                            WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                            return;
                        }
                    }
                    else if (stageDestName == ROBOT_STAGES_NAME.MEASUREMENT_WBS2)
                    {
                        if (_procDevice.Wbs2InWaferCheck() == _FALSE || _procDevice.IsError)
                        {
                            WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                            return;
                        }
                    }
                    strMsg = "Put wafer is completed!";
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
                }
            }
            catch
            {
                strMsg = "Arm Put Wafer is Error!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                EnableGroupBoxs(true);
                popupMsg.Dispose();
            }
        }

        private void BtnAwcCalibration_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();
            var configMachine = _procSetup.GetMachineConfig();
            var stageDestName = WinFormUtils.ComboBoxGetStageName(cmbArmLocationDest);
            var strDestSlot = Convert.ToInt32(numUDArmDestSlotID.Value);

            try
            {
                strMsg = "Arm Awc Calibration Button Click.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

                _procDevice.ClsError();

                EnableGroupBoxs(false);

                if (!_procDevice.CheckOpenedADevice(DEVICE_MODULE_ID.ROBOT_ARM))
                {
                    strMsg = "Robot arm comport is closed.";
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }

                if (!_procDevice.RobotArm.IsInitialized)
                {
                    strMsg = "Please do initialize Robot first.";
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }

                strMsg = "Do you want to Awc Calibration ?";
                popupMsg.SetWorkText(strMsg, true, true);
                if (popupMsg.DialogResult == DialogResult.No)
                    return;

                if (_procDevice.MlcGetReady() == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }

                strMsg = MoveArmAwcCalibraion();
                if (strMsg != string.Empty)
                {
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }
                else
                {
                    strMsg = "Awc Calibration is completed!";
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
                }
            }
            catch
            {
                strMsg = "Arm Awc Calibration is Error!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                EnableGroupBoxs(true);
                popupMsg.Dispose();
            }
        }

        private void gridViewLpmLeftMapData_CellClick(object sender, GridViewCellEventArgs e)
        {
            var strMsg = string.Empty;

            try
            {
                //check index
                if (e.RowIndex < 0 || e.RowIndex > (gridViewLpmLeftMapData.Rows.Count - 1))
                    return;

                //send row & col. index
                int nRow = e.RowIndex;
                int nColNo = (int)GRIDVIEW_COLS.NO;

                //send slot number
                _lastSelectedSlotSrc = WinFormUtils.DgvGetVal(gridViewLpmLeftMapData, nRow, nColNo);

                //check selected index
                if (cmbArmLocationSrc.SelectedIndex == (int)DEVICE_MODULE_ID.LOADPORT_LEFT - 1)
                    numUDArmSrcSlotID.Text = _lastSelectedSlotSrc;
                if (cmbArmLocationDest.SelectedIndex == (int)DEVICE_MODULE_ID.LOADPORT_LEFT - 1)
                    numUDArmDestSlotID.Text = _lastSelectedSlotSrc;
            }
            catch
            {
                strMsg = "gridViewLpmLeftMapData Cell Click Fail.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING);
            }
        }

        private void gridViewLpmRightMapData_CellClick(object sender, GridViewCellEventArgs e)
        {
            var strMsg = string.Empty;

            try
            {
                //check index
                if (e.RowIndex < 0 || e.RowIndex > (gridViewLpmRightMapData.Rows.Count - 1))
                    return;

                //send row & col. index
                int nRow = e.RowIndex;
                int nColNo = (int)GRIDVIEW_COLS.NO;

                //send slot number
                _lastSelectedSlotSrc = WinFormUtils.DgvGetVal(gridViewLpmRightMapData, nRow, nColNo);

                //check selected index
                if (cmbArmLocationSrc.SelectedIndex == (int)DEVICE_MODULE_ID.LOADPORT_RIGHT - 1)
                    numUDArmSrcSlotID.Text = _lastSelectedSlotSrc;
                if (cmbArmLocationDest.SelectedIndex == (int)DEVICE_MODULE_ID.LOADPORT_RIGHT - 1)
                    numUDArmDestSlotID.Text = _lastSelectedSlotSrc;
            }
            catch
            {
                strMsg = "gridViewLpmLeftMapData Cell Click Fail.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WARNING);
            }
        }

        private void cmbArmLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var comboBox = sender as ComboBox;
            var robotStage = (ROBOT_STAGES_NAME)comboBox.SelectedIndex;

            strMsg = "Arm Location Selected Index Changed.";
            WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

            switch (robotStage)
            {
                case ROBOT_STAGES_NAME.LOADPORT_LEFT:
                    if (comboBox.Name == "cmbArmLocationSrc")
                    {
                        if (_lastSelectedSlotSrc != null)
                            numUDArmSrcSlotID.Value = Convert.ToDecimal(_lastSelectedSlotSrc);
                        numUDArmSrcSlotID.Enabled = true;
                    }
                    else if (comboBox.Name == "cmbArmLocationDest")
                    {
                        if (_lastSelectedSlotDest != null)
                            numUDArmDestSlotID.Value = Convert.ToDecimal(_lastSelectedSlotDest);
                        numUDArmDestSlotID.Enabled = true;
                    }
                    break;

                case ROBOT_STAGES_NAME.LOADPORT_RIGHT:
                    if (comboBox.Name == "cmbArmLocationSrc")
                    {
                        if (_lastSelectedSlotSrc != null)
                            numUDArmSrcSlotID.Value = Convert.ToDecimal(_lastSelectedSlotSrc);
                        numUDArmSrcSlotID.Enabled = true;
                    }
                    else if (comboBox.Name == "cmbArmLocationDest")
                    {
                        if (_lastSelectedSlotDest != null)
                            numUDArmDestSlotID.Value = Convert.ToDecimal(_lastSelectedSlotDest);
                        numUDArmDestSlotID.Enabled = true;
                    }
                    break;

                case ROBOT_STAGES_NAME.MEASUREMENT_WBS1:
                    if (comboBox.Name == "cmbArmLocationSrc")
                    {
                        numUDArmSrcSlotID.Value = 1;
                        numUDArmSrcSlotID.Enabled = false;
                    }
                    else if (comboBox.Name == "cmbArmLocationDest")
                    {
                        numUDArmDestSlotID.Value = 1;
                        numUDArmDestSlotID.Enabled = false;
                    }
                    break;

                case ROBOT_STAGES_NAME.MEASUREMENT_MSC:
                    if (comboBox.Name == "cmbArmLocationSrc")
                    {
                        numUDArmSrcSlotID.Value = 1;
                        numUDArmSrcSlotID.Enabled = false;
                    }
                    else if (comboBox.Name == "cmbArmLocationDest")
                    {
                        numUDArmDestSlotID.Value = 1;
                        numUDArmDestSlotID.Enabled = false;
                    }
                    break;

                case ROBOT_STAGES_NAME.MEASUREMENT_WBS2:
                    if (comboBox.Name == "cmbArmLocationSrc")
                    {
                        numUDArmSrcSlotID.Value = 1;
                        numUDArmSrcSlotID.Enabled = false;
                    }
                    else if (comboBox.Name == "cmbArmLocationDest")
                    {
                        numUDArmDestSlotID.Value = 1;
                        numUDArmDestSlotID.Enabled = false;
                    }
                    break;

                case ROBOT_STAGES_NAME.MEASUREMENT_MLC:
                    if (comboBox.Name == "cmbArmLocationSrc")
                    {
                        numUDArmSrcSlotID.Value = 1;
                        numUDArmSrcSlotID.Enabled = false;
                    }
                    else if (comboBox.Name == "cmbArmLocationDest")
                    {
                        numUDArmDestSlotID.Value = 1;
                        numUDArmDestSlotID.Enabled = false;
                    }
                    break;
                case ROBOT_STAGES_NAME.MAX:
                    break;
                default:
                    break;
            }
        }

        private void numUDArmSrcSlotID_ValueChanged(object sender, EventArgs e)
        {
            _lastSelectedSlotSrc = Convert.ToString(numUDArmSrcSlotID.Value);
        }

        private void numUDArmDestSlotID_ValueChanged(object sender, EventArgs e)
        {
            _lastSelectedSlotDest = Convert.ToString(numUDArmDestSlotID.Value);
        }

        private void btnWbs1VccOn_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();

            try
            {
                strMsg = "Wbs1 Vcc On Button Click.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

                _procDevice.ClsError();

                EnableGroupBoxs(false);

                strMsg = "Do you want to proceed with Wbs1 Vacuum On?";
                popupMsg.SetWorkText(strMsg, true, true);
                if (popupMsg.DialogResult == DialogResult.No)
                    return;

                if (_procDevice.Wbs1VacuumOn(AXT_BOOLEAN.TRUE) == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }
                strMsg = "Wbs1 Chamber Vaccum On successfully!!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
            }
            catch
            {
                strMsg = "Wbs1 Vcc On Error.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                EnableGroupBoxs(true);
                popupMsg.Dispose();
            }
        }

        private void btnWbs1VccOff_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();

            try
            {
                strMsg = "Wbs1 Vcc Off Button Click.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

                _procDevice.ClsError();

                EnableGroupBoxs(false);

                strMsg = "Do you want to proceed with Wbs1 Vacuum Off?";
                popupMsg.SetWorkText(strMsg, true, true);
                if (popupMsg.DialogResult == DialogResult.No)
                    return;

                if (_procDevice.Wbs1VacuumOn(AXT_BOOLEAN.FALSE) == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }
                strMsg = "Wbs1 Chamber Vaccum Off successfully!!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
            }
            catch
            {
                strMsg = "Wbs1 Vcc Off Error.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                EnableGroupBoxs(true);
                popupMsg.Dispose();
            }
        }

        private void btnWbs2VccOn_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();

            try
            {
                strMsg = "Wbs2 Vcc On Button Click.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

                _procDevice.ClsError();

                EnableGroupBoxs(false);

                strMsg = "Do you want to proceed with Wbs2 Vacuum On?";
                popupMsg.SetWorkText(strMsg, true, true);
                if (popupMsg.DialogResult == DialogResult.No)
                    return;

                if (_procDevice.Wbs2VacuumOn(AXT_BOOLEAN.TRUE) == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }
                strMsg = "Wbs2 Chamber Vaccum On successfully!!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
            }
            catch
            {
                strMsg = "Wbs2 Vcc On Error.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                EnableGroupBoxs(true);
                popupMsg.Dispose();
            }
        }

        private void btnWbs2VccOff_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();

            try
            {
                strMsg = "Wbs2 Vcc Off Button Click.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

                _procDevice.ClsError();

                EnableGroupBoxs(false);

                strMsg = "Do you want to proceed with Wbs2 Vacuum Off?";
                popupMsg.SetWorkText(strMsg, true, true);
                if (popupMsg.DialogResult == DialogResult.No)
                    return;

                if (_procDevice.Wbs2VacuumOn(AXT_BOOLEAN.FALSE) == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }
                strMsg = "Wbs2 Chamber Vaccum Off successfully!!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
            }
            catch
            {
                strMsg = "Wbs2 Vcc Off Error.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                EnableGroupBoxs(true);
                popupMsg.Dispose();
            }
        }

        private void btnMlcCapOpen_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();
            var configMachine = _procMain.ProcSetup.GetMachineConfig();

            try
            {
                strMsg = "Mlc Cap Open Button Click.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

                _procDevice.ClsError();

                EnableGroupBoxs(false);

                if (!_procDevice.Motion.IsInitialized)
                {
                    strMsg = "Please do initialize Motion first.";
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }

                strMsg = "Do you want to proceed with Mlc Cap Open?";
                popupMsg.SetWorkText(strMsg, true, true);
                if (popupMsg.DialogResult == DialogResult.No)
                    return;

                if (_procDevice.MoveMlcOpenZ(configMachine.MotionMlcCapOpenPos, configMachine.MotionMlcCapOpenSpeed, configMachine.MotionMlcCapOpenAcc,
                                             configMachine.MotionMlcCapOpenDec, configMachine.MotionMlcCapOpenTimeout) == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }
                strMsg = "Mlc Chamber Cap Open successfully!!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
            }
            catch
            {
                strMsg = "Mlc Cap Open Error.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                EnableGroupBoxs(true);
                popupMsg.Dispose();
            }
        }

        private void btnMlcCapClose_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();
            var configMachine = _procMain.ProcSetup.GetMachineConfig();

            try
            {
                strMsg = "Mlc Cap Close Button Click.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

                _procDevice.ClsError();

                EnableGroupBoxs(false);

                if (!_procDevice.Motion.IsInitialized)
                {
                    strMsg = "Please do initialize Motion first.";
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }

                strMsg = "Do you want to proceed with Mlc Cap Close Pos?";
                popupMsg.SetWorkText(strMsg, true, true);
                if (popupMsg.DialogResult == DialogResult.No)
                    return;

                if (_procDevice.MoveMlcCloseZ(configMachine.MotionMlcCapClosePos, configMachine.MotionMlcCapCloseSpeed, configMachine.MotionMlcCapCloseAcc,
                                              configMachine.MotionMlcCapCloseDec, configMachine.MotionMlcCapCloseTimeout) == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }
                strMsg = "Mlc Chamber Cap Close successfully!!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
            }
            catch
            {
                strMsg = "Mlc Cap Close Error.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                EnableGroupBoxs(true);
                popupMsg.Dispose();
            }
        }

        private void btnMlcCenteringOpen_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();
            var configMachine = _procMain.ProcSetup.GetMachineConfig();

            try
            {
                strMsg = "Mlc Centering Open Button Click.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

                _procDevice.ClsError();

                EnableGroupBoxs(false);

                if (!_procDevice.Motion.IsInitialized)
                {
                    strMsg = "Please do initialize Motion first.";
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }

                strMsg = "Do you want to proceed with Mlc Centering Open?";
                popupMsg.SetWorkText(strMsg, true, true);
                if (popupMsg.DialogResult == DialogResult.No)
                    return;

                if (_procDevice.MoveMlcOpenCentering(configMachine.MotionMlcCenteringOpenX1Pos, configMachine.MotionMlcCenteringOpenX2Pos, configMachine.MotionMlcCenteringOpenX1Speed,
                                                     configMachine.MotionMlcCenteringOpenX2Speed, configMachine.MotionMlcCenteringOpenX1Acc, configMachine.MotionMlcCenteringOpenX2Acc,
                                                     configMachine.MotionMlcCenteringOpenX1Dec, configMachine.MotionMlcCenteringOpenX2Dec, configMachine.MotionMlcCenteringOpenX1Timeout,
                                                     configMachine.MotionMlcCenteringOpenX2Timeout) == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }
                strMsg = "Mlc Centering Open successfully!!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
            }
            catch
            {
                strMsg = "Mlc Centering Open Error.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                EnableGroupBoxs(true);
                popupMsg.Dispose();
            }
        }

        private void btnMlcCenteringClose_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();
            var configMachine = _procMain.ProcSetup.GetMachineConfig();

            try
            {
                strMsg = "Mlc Centering Close Button Click.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

                _procDevice.ClsError();

                EnableGroupBoxs(false);

                if (!_procDevice.Motion.IsInitialized)
                {
                    strMsg = "Please do initialize Motion first.";
                    WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }

                strMsg = "Do you want to proceed with Mlc Centering Close?";
                popupMsg.SetWorkText(strMsg, true, true);
                if (popupMsg.DialogResult == DialogResult.No)
                    return;

                if (_procDevice.MoveMlcCloseCentering(configMachine.MotionMlcCenteringCloseX1Pos, configMachine.MotionMlcCenteringCloseX2Pos, configMachine.MotionMlcCenteringCloseX1Speed,
                                                      configMachine.MotionMlcCenteringCloseX2Speed, configMachine.MotionMlcCenteringOpenX1Acc, configMachine.MotionMlcCenteringOpenX2Acc,
                                                      configMachine.MotionMlcCenteringOpenX1Dec, configMachine.MotionMlcCenteringOpenX2Dec, configMachine.MotionMlcCenteringOpenX1Timeout,
                                                      configMachine.MotionMlcCenteringOpenX2Timeout) == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }
                strMsg = "Mlc Centering Close successfully!!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
            }
            catch
            {
                strMsg = "Mlc Centering Close Error.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                EnableGroupBoxs(true);
                popupMsg.Dispose();
            }
        }

        private void btnMlcZeroSet_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();
            var configMachine = _procMain.ProcSetup.GetMachineConfig();

            try
            {
                strMsg = "Mlc ZeroSet Button Click.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

                _procDevice.ClsError();

                EnableGroupBoxs(false);

                strMsg = "Do you want to proceed with Zero Set?";
                popupMsg.SetWorkText(strMsg, true, true);
                if (popupMsg.DialogResult == DialogResult.No)
                    return;

                if (_procDevice.SetZero(configMachine.ZeroTimeOut, configMachine.ZeroWaitTime) == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }
                strMsg = "Zero Set successfully!!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
            }
            catch
            {
                strMsg = "Mlc Calibration Error.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                EnableGroupBoxs(true);
                popupMsg.Dispose();
            }
        }

        private void BtnMlcCalibration_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();
            var configMachine = _procMain.ProcSetup.GetMachineConfig();

            try
            {
                strMsg = "Mlc Calibration Button Click.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.EVENT);

                _procDevice.ClsError();

                EnableGroupBoxs(false);

                strMsg = "Do you want to proceed with Calibration?";
                popupMsg.SetWorkText(strMsg, true, true);
                if (popupMsg.DialogResult == DialogResult.No)
                    return;

                if (_procDevice.SetCalibration(configMachine.CalTimeOut, configMachine.CalWaitTime) == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }
                strMsg = "Calibration successfully!!";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.WORK, SHOW_MSB._TRUE);
            }
            catch
            {
                strMsg = "Mlc Calibration Error.";
                WriteLog(strMsg, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                EnableGroupBoxs(true);
                popupMsg.Dispose();
            }
        }
        #endregion </Winform events>
    }
}