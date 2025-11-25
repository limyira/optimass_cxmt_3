using System;
using System.Drawing;
using System.Windows.Forms;

using uMass_ST.Definitions;
using uMass_ST.Processes;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Forms
{
    public partial class FORM_JOBS_MEASURE : Form
    {
        private enum STATE_ID { NORMAL, RUN, ERROR }
        #region <Properties>
        private ProcessMain _procMain;

        public bool _isErrWbs1 = false;
        public bool _isErrMsc = false;
        public bool _isErrWbs2 = false;
        public bool _isErrMlc = false;

        public bool _isRunningWbs1 = false;
        public bool _isRunningMsc = false;
        public bool _isRunningWbs2 = false;
        public bool _isRunningMlc = false;
        #endregion </Properties>

        public FORM_JOBS_MEASURE(ProcessMain procMain)
        {
            InitializeComponent();

            _procMain = procMain;
        }

        private void FORM_JOBS_MEASURE_Load(object sender, EventArgs e)
        {
            InitDigital();
        }

        void InitDigital()
        {
            digitBalance.ColorBackground = Color.FromArgb(7, 8, 17);
            digitBalance.ColorDark = Color.FromArgb(25, 25, 25);
            digitBalance.ColorLight = Color.LawnGreen;
            digitBalance.Value = "0.000000";
        }

        #region <Display>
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
                strMsg = "Jobs Measure Display Analog Sensor Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
            }
        }

        public void DisplayLoadcell()
        {
            var strMsg = string.Empty;

            try
            {
                this.Invoke(new EventHandler(delegate
                {
                    digitBalance.Value = string.Format("{0:F6}", Convert.ToDecimal(Math.Round(_procMain.ProcDevice.Loadcell.Value, 6))); ;
                }));
            }
            catch
            {
                strMsg = "Jobs Measure Display Loadcell Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
            }
        }

        public void DisplayWbs1Temperature()
        {
            var strMsg = string.Empty;

            try
            {
                this.Invoke(new EventHandler(delegate
                {
                    lblWbs1WaferTemperature.Text = _procMain.ProcDevice.Wbs1Temperature.Value.ToString();
                }));
            }
            catch
            {
                strMsg = "Jobs Measure Display Wbs1 Temperature Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
            }
        }

        public void DisplayWbs1Peltier_1()
        {
            var strMsg = string.Empty;

            try
            {
                if (this.InvokeRequired)
                {
                    this.Invoke(new EventHandler(delegate
                    {
                        if (_procMain.ProcDevice._isPeltierStart)
                        {
                            lblPeltierCurrent1.Text = _procMain.ProcDevice.Wbs1Peltier[0].ReadCurrent(0, 1);
                            lblPeltierCurrent2.Text = _procMain.ProcDevice.Wbs1Peltier[0].ReadCurrent(0, 2);
                        }
                        else
                        {
                            lblPeltierCurrent1.Text = "0";
                            lblPeltierCurrent2.Text = "0";
                        }
                    }));
                }
                else
                {
                    if (_procMain.ProcDevice._isPeltierStart)
                    {
                        lblPeltierCurrent1.Text = _procMain.ProcDevice.Wbs1Peltier[0].ReadCurrent(0, 1);
                        lblPeltierCurrent2.Text = _procMain.ProcDevice.Wbs1Peltier[0].ReadCurrent(0, 2);
                    }
                    else
                    {
                        lblPeltierCurrent1.Text = "0";
                        lblPeltierCurrent2.Text = "0";
                    }
                }
            }
            catch
            {
                strMsg = "Jobs Measure Display Wbs1 Peltier Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
            }
        }

        public void DisplayWbs1Peltier_2()
        {
            var strMsg = string.Empty;

            try
            {
                if (this.InvokeRequired)
                {
                    this.Invoke(new EventHandler(delegate
                    {
                        if (_procMain.ProcDevice._isPeltierStart)
                        {
                            lblPeltierCurrent3.Text = _procMain.ProcDevice.Wbs1Peltier[1].ReadCurrent(0, 1);
                            lblPeltierCurrent4.Text = _procMain.ProcDevice.Wbs1Peltier[1].ReadCurrent(0, 2);
                        }
                        else
                        {
                            lblPeltierCurrent3.Text = "0";
                            lblPeltierCurrent4.Text = "0";
                        }
                    }));
                }
                else
                {
                    if (_procMain.ProcDevice._isPeltierStart)
                    {
                        lblPeltierCurrent3.Text = _procMain.ProcDevice.Wbs1Peltier[1].ReadCurrent(0, 1);
                        lblPeltierCurrent4.Text = _procMain.ProcDevice.Wbs1Peltier[1].ReadCurrent(0, 2);
                    }
                    else
                    {
                        lblPeltierCurrent3.Text = "0";
                        lblPeltierCurrent4.Text = "0";
                    }
                }
            }
            catch
            {
                strMsg = "Jobs Measure Display Wbs1 Peltier Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
            }
        }

        public void DisplayWbs1MotorValue()
        {
            var strMsg = string.Empty;

            try
            {
                this.Invoke(new EventHandler(delegate
                {
                    if (_procMain.ProcDevice.Motion.IsDeviceOpened)
                    {
                        txtCapPos.Text = _procMain.ProcDevice.Motion.GetActPosition(Libraries.AXIS.MLC_Z).ToString();
                    }
                    else
                    {
                        txtCapPos.Text = "0";
                    }
                }));
            }
            catch
            {
                strMsg = "Jobs Measure Display Wbs1 Motor Value Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
            }
        }

        public void UpdateState()
        {
            var strMsg = string.Empty;
            var configMachine = _procMain.ProcSetup.GetMachineConfig();
            var status = _procMain.ProcDevice.Motion.GetMotorStatus(Libraries.AXIS.MLC_Z); //250811Test

            try
            {
                if (_procMain.ProcDevice.IsOpenedDevices())
                {
                    if (this.InvokeRequired)
                    {
                        this.Invoke(new MethodInvoker(() =>
                        {
                            SetLEDColor(lblStatusWbs1Vacuum, _procMain.ProcDevice.DioStates.D300_DI_WBS1_Chamber_Wafer_Vacuum_OK);
                            SetLEDColor(lblStatusWbs1InWafer, !_procMain.ProcDevice.DioStates.D303_DI_WBS1_Chamber_Wafer_In_b);

                            SetLEDColor(lblStatusMscInWafer, _procMain.ProcDevice.DioStates.D302_DI_MSC_Chamber_Wafer_In);

                            SetLEDColor(lblStatusWbs2Vacuum, _procMain.ProcDevice.DioStates.D304_DI_WBS2_Chamber_Wafer_Vacuum_OK);
                            SetLEDColor(lblStatusWbs2InWafer, _procMain.ProcDevice.DioStates.D305_DI_WBS2_Chamber_Wafer_In);

                            SetLEDColor(lblStatusMlcInWafer, _procMain.ProcDevice.DioStates.D409_DI_MLC_Chamber_Wafer_In);
                            SetLEDColor(lblStatusMlcUp, _procMain.ProcDevice.DioStates.D410_DI_MLC_Chamber_Cap_Up && status.bPositiveLimit);
                            SetLEDColor(lblStatusMlcDown, _procMain.ProcDevice.DioStates.D411_DI_MLC_Chamber_Cap_Down && status.bNegativeLimit);
                        }));
                    }
                    else
                    {
                        SetLEDColor(lblStatusWbs1Vacuum, _procMain.ProcDevice.DioStates.D300_DI_WBS1_Chamber_Wafer_Vacuum_OK);
                        SetLEDColor(lblStatusWbs1InWafer, !_procMain.ProcDevice.DioStates.D303_DI_WBS1_Chamber_Wafer_In_b);

                        SetLEDColor(lblStatusMscInWafer, _procMain.ProcDevice.DioStates.D302_DI_MSC_Chamber_Wafer_In);

                        SetLEDColor(lblStatusWbs2Vacuum, _procMain.ProcDevice.DioStates.D304_DI_WBS2_Chamber_Wafer_Vacuum_OK);                        
                        SetLEDColor(lblStatusWbs2InWafer, _procMain.ProcDevice.DioStates.D305_DI_WBS2_Chamber_Wafer_In);

                        SetLEDColor(lblStatusMlcInWafer, _procMain.ProcDevice.DioStates.D409_DI_MLC_Chamber_Wafer_In);
                        SetLEDColor(lblStatusMlcUp, _procMain.ProcDevice.DioStates.D410_DI_MLC_Chamber_Cap_Up && status.bPositiveLimit);
                        SetLEDColor(lblStatusMlcDown, _procMain.ProcDevice.DioStates.D411_DI_MLC_Chamber_Cap_Down && status.bNegativeLimit);
                    }
                }
            }
            catch
            {
                strMsg = "Jobs Measure Update State Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
            }
        }

        public void SetEmgState()
        {
            var strMsg = string.Empty;

            try
            {
                if (_procMain.ProcDevice.IsOpenedDevices())
                {
                    if (this.InvokeRequired)
                    {
                        this.Invoke(new MethodInvoker(() =>
                        {
                            SetMeasureModule(MEASUREMENT_ID.WBS1, true, false);
                            SetMeasureModule(MEASUREMENT_ID.WBS2, true, false);
                            SetMeasureModule(MEASUREMENT_ID.MLC, true, false);
                        }));
                    }
                    else
                    {
                        SetMeasureModule(MEASUREMENT_ID.WBS1, true, false);
                        SetMeasureModule(MEASUREMENT_ID.WBS2, true, false);
                        SetMeasureModule(MEASUREMENT_ID.MLC, true, false);
                    }
                }
            }
            catch
            {
                strMsg = "Jobs Measure Set Emg State Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
            }
        }

        public void DisplayStatusMeasurement()
        {
            var strMsg = string.Empty;

            try
            {
                if (_procMain.ProcDevice.IsOpenedDevices())
                {
                    if (this.InvokeRequired)
                    {
                        this.Invoke(new MethodInvoker(() =>
                        {
                            SetMeasureModule(MEASUREMENT_ID.WBS1, _isErrWbs1, _isRunningWbs1);
                            SetMeasureModule(MEASUREMENT_ID.MSC, _isErrMsc, _isRunningMsc);
                            SetMeasureModule(MEASUREMENT_ID.WBS2, _isErrWbs2, _isRunningWbs2);
                            SetMeasureModule(MEASUREMENT_ID.MLC, _isErrMlc, _isRunningMlc);
                        }));
                    }
                    else
                    {
                        SetMeasureModule(MEASUREMENT_ID.WBS1, _isErrWbs1, _isRunningWbs1);
                        SetMeasureModule(MEASUREMENT_ID.MSC, _isErrMsc, _isRunningMsc);
                        SetMeasureModule(MEASUREMENT_ID.WBS2, _isErrWbs2, _isRunningWbs2);
                        SetMeasureModule(MEASUREMENT_ID.MLC, _isErrMlc, _isRunningMlc);
                    }
                }
            }
            catch
            {
                strMsg = "Jobs Measure Display Status Measurement Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
            }
        }

        private void SetLEDColor(object sender, bool isOnOff)
        {
            //send object
            var tmplbl = sender as Label;

            if(isOnOff)
            {
                if (tmplbl == lblStatusWbs1Error || tmplbl == lblStatusWbs2Error || tmplbl == lblStatusMlcError)
                    tmplbl.ImageIndex = (int)STATE_ID.ERROR;
                else
                    tmplbl.ImageIndex = (int)STATE_ID.RUN;
            }
            else
                tmplbl.ImageIndex = (int)STATE_ID.NORMAL;
        }
      
        private void SetMeasureModule(MEASUREMENT_ID id, bool isError, bool isRunning)
        {
            if(id == MEASUREMENT_ID.WBS1)
            {
                if(isError)
                {
                    SetLEDColor(lblStatusWbs1Idle, false);
                    SetLEDColor(lblStatusWbs1Run, false);
                    SetLEDColor(lblStatusWbs1Error, true);
                }
                else
                {
                    if (isRunning)
                    {
                        if(_procMain.ProcJobs._procMeasurement._MeasurementWBS1_WaferInfo != null)
                            txtWbs1WaferID.Text = _procMain.ProcJobs._procMeasurement._MeasurementWBS1_WaferInfo.WaferID;
                        SetLEDColor(lblStatusWbs1Idle, false);
                        SetLEDColor(lblStatusWbs1Run, true);
                        SetLEDColor(lblStatusWbs1Error, false);
                    }
                    else
                    {
                        txtWbs1WaferID.Text = string.Empty;
                        SetLEDColor(lblStatusWbs1Idle, true);
                        SetLEDColor(lblStatusWbs1Run, false);
                        SetLEDColor(lblStatusWbs1Error, false);
                    }
                }
            }
            else if (id == MEASUREMENT_ID.MSC)
            {
                if (isRunning)
                {
                    if (_procMain.ProcJobs._procMeasurement._MeasurementMSC_WaferInfo != null)
                        txtMscWaferID.Text = _procMain.ProcJobs._procMeasurement._MeasurementMSC_WaferInfo.WaferID;
                }
                else
                    txtMscWaferID.Text = string.Empty;
            }
            else if (id == MEASUREMENT_ID.WBS2)
            {
                if (isError)
                {
                    SetLEDColor(lblStatusWbs2Idle, false);
                    SetLEDColor(lblStatusWbs2Run, false);
                    SetLEDColor(lblStatusWbs2Error, true);
                }
                else
                {
                    if (isRunning)
                    {
                        if(_procMain.ProcJobs._procMeasurement._MeasurementWBS2_WaferInfo != null)
                            txtWbs2WaferID.Text = _procMain.ProcJobs._procMeasurement._MeasurementWBS2_WaferInfo.WaferID;
                        SetLEDColor(lblStatusWbs2Idle, false);
                        SetLEDColor(lblStatusWbs2Run, true);
                        SetLEDColor(lblStatusWbs2Error, false);
                    }
                    else
                    {
                        txtWbs2WaferID.Text = string.Empty;
                        SetLEDColor(lblStatusWbs2Idle, true);
                        SetLEDColor(lblStatusWbs2Run, false);
                        SetLEDColor(lblStatusWbs2Error, false);
                    }
                }
            }
            else if (id == MEASUREMENT_ID.MLC)
            {
                if (isError)
                {
                    SetLEDColor(lblStatusMlcIdle, false);
                    SetLEDColor(lblStatusMlcRun, false);
                    SetLEDColor(lblStatusMlcError, true);
                }
                else
                {
                    if (isRunning)
                    {
                        if(_procMain.ProcJobs._procMeasurement._MeasurementMLC_WaferInfo != null)
                            txtMlcWaferID.Text = _procMain.ProcJobs._procMeasurement._MeasurementMLC_WaferInfo.WaferID;
                        SetLEDColor(lblStatusMlcIdle, false);
                        SetLEDColor(lblStatusMlcRun, true);
                        SetLEDColor(lblStatusMlcError, false);
                    }
                    else
                    {
                        txtMlcWaferID.Text = string.Empty;
                        SetLEDColor(lblStatusMlcIdle, true);
                        SetLEDColor(lblStatusMlcRun, false);
                        SetLEDColor(lblStatusMlcError, false);
                    }
                }
            }
        }

        public void ProcessDisplay(MEASUREMENT_ID id, string strProcess)
        {
            var strMsg = string.Empty;

            try
            {
                this.BeginInvoke((MethodInvoker)delegate
                {
                    if (id == MEASUREMENT_ID.WBS1)
                        txtProcessWbs1.Text = strProcess;
                    else if (id == MEASUREMENT_ID.MSC)
                        txtProcessMsc.Text = strProcess;
                    else if (id == MEASUREMENT_ID.WBS2)
                        txtProcessWbs2.Text = strProcess;
                    else if (id == MEASUREMENT_ID.MLC)
                        txtProcessMlc.Text = strProcess;
                });

                //if (this.InvokeRequired)
                //{
                //    this.Invoke(new MethodInvoker(() =>
                //    {
                //        if (id == MEASUREMENT_ID.WBS1)
                //            txtProcessWbs1.Text = strProcess;
                //        else if (id == MEASUREMENT_ID.MSC)
                //            txtProcessMsc.Text = strProcess;
                //        else if (id == MEASUREMENT_ID.WBS2)
                //            txtProcessWbs2.Text = strProcess;
                //        else if (id == MEASUREMENT_ID.MLC)
                //            txtProcessMlc.Text = strProcess;
                //    }));
                //}
                //else
                //{
                //    if (id == MEASUREMENT_ID.WBS1)
                //        txtProcessWbs1.Text = strProcess;
                //    else if (id == MEASUREMENT_ID.MSC)
                //        txtProcessMsc.Text = strProcess;
                //    else if (id == MEASUREMENT_ID.WBS2)
                //        txtProcessWbs2.Text = strProcess;
                //    else if (id == MEASUREMENT_ID.MLC)
                //        txtProcessMlc.Text = strProcess;
                //}
            }
            catch
            {
                strMsg = "Jobs Measure Process Display Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
            }
        }

        #endregion </Display>
    }
}
