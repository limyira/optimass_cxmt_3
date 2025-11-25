using System.Drawing;
using System.Windows.Forms;

using uMass_ST.Processes;
using uMass_ST.Definitions;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Forms
{
    /// <summary>
    /// Class machine state view form class
    /// </summary>
    public partial class FORM_MEASURE_STATE : Form
    {
        #region Definitions
        /// <summary>
        /// State Image index
        /// </summary>
        private enum STATE_ID { NORMAL, RUN, ERROR }
        #endregion <Definitions>

        #region <Properties>
        private ProcessMain _procMain;

        private bool _isErrWbs1 = false;
        private bool _isErrMsc = false;
        private bool _isErrWbs2 = false;
        private bool _isErrMlc = false;

        private bool _isRunningWbs1 = false;
        private bool _isRunningMsc = false;
        private bool _isRunningWbs2 = false;
        private bool _isRunningMlc = false;
        #endregion </Properties>

        public FORM_MEASURE_STATE(ProcessMain procMain)
        {
            InitializeComponent();

            _procMain = procMain;

            InitUI();
            InitProperties();
        }

        ~FORM_MEASURE_STATE()
        {
        }

        private void InitUI()
        {
            //lblWbs1.Text = string.Empty;
            //lblMsc.Text = string.Empty;
            //lblWbs2.Text = string.Empty;
            //lblMlc.Text = string.Empty;
        }

        private void InitProperties()
        {
            _isErrWbs1 = false;
            _isErrMsc = false;
            _isErrWbs2 = false;
            _isErrMlc = false;

            _isRunningWbs1 = false;
            _isRunningMsc = false;
            _isRunningWbs2 = false;
            _isRunningMlc = false;
        }

        /// <summary>
        /// Set state image function
        /// </summary>
        /// <param name="sender">Window form label control</param>
        /// <param name="nId">Image index</param>
        private void SetStateImg(object sender, int nId)
        {
            var strMsg = string.Empty;

            try
            {
                //send window form label
                Label tmplbl = sender as Label;
                //set label index
                tmplbl.ImageIndex = nId;

                if (tmplbl == lblWbs1 && nId == 1)
                {
                    if(_procMain.ProcJobs._procMeasurement._MeasurementWBS1_WaferInfo != null)
                        lblWbs1.Text = _procMain.ProcJobs._procMeasurement._MeasurementWBS1_WaferInfo.WaferID;
                    lblWbs1.BackColor = Color.Lime;
                }
                else if (tmplbl == lblWbs1 && nId == 0)
                {
                    lblWbs1.Text = string.Empty;
                    lblWbs1.BackColor = Color.DimGray;
                }
                else if (tmplbl == lblWbs1 && nId == 2)
                {
                    lblWbs1.Text = string.Empty;
                    lblWbs1.BackColor = Color.Red;
                }

                if (tmplbl == lblMsc && nId == 1)
                {
                    if(_procMain.ProcJobs._procMeasurement._MeasurementMSC_WaferInfo != null)
                        lblMsc.Text = _procMain.ProcJobs._procMeasurement._MeasurementMSC_WaferInfo.WaferID;
                    lblMsc.BackColor = Color.Lime;
                }
                else if (tmplbl == lblMsc && nId == 0)
                {
                    lblMsc.Text = string.Empty;
                    lblMsc.BackColor = Color.DimGray;
                }
                else if (tmplbl == lblMsc && nId == 2)
                {
                    lblMsc.Text = string.Empty;
                    lblMsc.BackColor = Color.Red;
                }

                if (tmplbl == lblWbs2 && nId == 1)
                {
                    if(_procMain.ProcJobs._procMeasurement._MeasurementWBS2_WaferInfo != null)
                        lblWbs2.Text = _procMain.ProcJobs._procMeasurement._MeasurementWBS2_WaferInfo.WaferID;
                    lblWbs2.BackColor = Color.Lime;
                }
                else if (tmplbl == lblWbs2 && nId == 0)
                {
                    lblWbs2.Text = string.Empty;
                    lblWbs2.BackColor = Color.DimGray;
                }
                else if (tmplbl == lblWbs2 && nId == 2)
                {
                    lblWbs2.Text = string.Empty;
                    lblWbs2.BackColor = Color.Red;
                }

                if (tmplbl == lblMlc && nId == 1)
                {
                    if(_procMain.ProcJobs._procMeasurement._MeasurementMLC_WaferInfo != null)
                        lblMlc.Text = _procMain.ProcJobs._procMeasurement._MeasurementMLC_WaferInfo.WaferID;
                    lblMlc.BackColor = Color.Lime;
                }
                else if (tmplbl == lblMlc && nId == 0)
                {
                    lblMlc.Text = string.Empty;
                    lblMlc.BackColor = Color.DimGray;
                }
                else if (tmplbl == lblMlc && nId == 2)
                {
                    lblMlc.Text = string.Empty;
                    lblMlc.BackColor = Color.Red;
                }
            }
            catch
            {
            }
        }

        public void JobUpdate()
        {
            GetState();

            if (_procMain._TowerState.Red_State == SYSTEM_STATE_RED.ERROR)
            {
                SetState();
                if (_procMain.FormJobs._frmJobsMeasure != null)
                    _procMain.FormJobs._frmJobsMeasure.SetEmgState();
            }
            else
            {
                DisplayAutorunStt();
                if (_procMain.FormJobs._frmJobsMeasure != null)
                    _procMain.FormJobs._frmJobsMeasure.DisplayStatusMeasurement();
            }
        }

        private void SetState()
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new MethodInvoker(() =>
                {
                    SetStateImg(lblWbs1, (int)STATE_ID.ERROR);
                    SetStateImg(lblMsc, (int)STATE_ID.ERROR);
                    SetStateImg(lblWbs2, (int)STATE_ID.ERROR);
                    SetStateImg(lblMlc, (int)STATE_ID.ERROR);

                    DisplayRunOrErrorStatus(lblWbs1, true, false);
                    DisplayRunOrErrorStatus(lblMsc, true, false);
                    DisplayRunOrErrorStatus(lblWbs2, true, false);
                    DisplayRunOrErrorStatus(lblMlc, true, false);
                }));
            }
            else
            {
                SetStateImg(lblWbs1, (int)STATE_ID.ERROR);
                SetStateImg(lblMsc, (int)STATE_ID.ERROR);
                SetStateImg(lblWbs2, (int)STATE_ID.ERROR);
                SetStateImg(lblMlc, (int)STATE_ID.ERROR);

                DisplayRunOrErrorStatus(lblWbs1, true, false);
                DisplayRunOrErrorStatus(lblMsc, true, false);
                DisplayRunOrErrorStatus(lblWbs2, true, false);
                DisplayRunOrErrorStatus(lblMlc, true, false);
            }
        }

        /// <summary>
        /// State read function
        /// </summary>
        private void GetState()
        {
            if (_procMain.ProcDevice.IsOpenedDevices())
            {
                //Get error
                if (_procMain.ProcDevice.CheckIsWaferOnWBS1Chamber() && _procMain.ProcDevice.IsError)
                    _isErrWbs1 = true;
                else
                    _isErrWbs1 = false;

                if (_procMain.ProcDevice.CheckIsWaferOnWBS2Chamber() && _procMain.ProcDevice.IsError)
                    _isErrWbs2 = true;
                else
                    _isErrWbs2 = false;

                if (_procMain.ProcDevice.CheckIsWaferOnMLCChamber() && _procMain.ProcDevice.IsError)
                    _isErrMlc = true;
                else
                    _isErrMlc = false;

                _procMain.FormJobs._frmJobsMeasure._isErrWbs1 = _isErrWbs1;
                _procMain.FormJobs._frmJobsMeasure._isErrMsc = _isErrMsc;
                _procMain.FormJobs._frmJobsMeasure._isErrWbs2 = _isErrWbs2;
                _procMain.FormJobs._frmJobsMeasure._isErrMlc = _isErrMlc;

                //run flag
                //_isRunningWbs1 = _procMain.ProcDevice.Motion.IsRunning[(int)MEASUREMENT_ID.WBS1];
                //_isRunningMsc = _procMain.ProcDevice.Motion.IsRunning[(int)MEASUREMENT_ID.MSC];
                //_isRunningWbs2 = _procMain.ProcDevice.Motion.IsRunning[(int)MEASUREMENT_ID.WBS2];
                //_isRunningMlc = _procMain.ProcDevice.Motion.IsRunning[(int)MEASUREMENT_ID.MLC];
                if (_procMain.ProcJobs.bDryRun)
                {
                    var MeasurementInWafer = _procMain.ProcDevice.GetCurrentWaferPosMeasurement();
                    _isRunningWbs1 = MeasurementInWafer[(int)MEASUREMENT_ID.WBS1] == WAFER_POS_STATUS.ON_WAFER ? true : false;
                    _isRunningMsc = MeasurementInWafer[(int)MEASUREMENT_ID.MSC] == WAFER_POS_STATUS.ON_WAFER ? true : false;
                    _isRunningWbs2 = MeasurementInWafer[(int)MEASUREMENT_ID.WBS2] == WAFER_POS_STATUS.ON_WAFER ? true : false;
                    _isRunningMlc = MeasurementInWafer[(int)MEASUREMENT_ID.MLC] == WAFER_POS_STATUS.ON_WAFER ? true : false;

                    _procMain.FormJobs._frmJobsMeasure._isRunningWbs1 = _isRunningWbs1;
                    _procMain.FormJobs._frmJobsMeasure._isRunningMsc = _isRunningMsc;
                    _procMain.FormJobs._frmJobsMeasure._isRunningWbs2 = _isRunningWbs2;
                    _procMain.FormJobs._frmJobsMeasure._isRunningMlc = _isRunningMlc;
                    //_isRunningWbs1 = _procMain.ProcJobs._procMeasurement._MeasurementWBS1_WaferInfo != null ? true : false;
                    //_isRunningMsc = _procMain.ProcJobs._procMeasurement._MeasurementMSC_WaferInfo != null ? true : false;
                    //_isRunningWbs2 = _procMain.ProcJobs._procMeasurement._MeasurementWBS2_WaferInfo != null ? true : false;
                    //_isRunningMlc = _procMain.ProcJobs._procMeasurement._MeasurementMLC_WaferInfo != null ? true : false;
                }
                else
                {
                    var MeasurementInWafer = _procMain.ProcDevice.GetCurrentWaferPosMeasurement();
                    _isRunningWbs1 = MeasurementInWafer[(int)MEASUREMENT_ID.WBS1] == WAFER_POS_STATUS.ON_WAFER ? true : false;
                    _isRunningMsc = MeasurementInWafer[(int)MEASUREMENT_ID.MSC] == WAFER_POS_STATUS.ON_WAFER ? true : false;
                    _isRunningWbs2 = MeasurementInWafer[(int)MEASUREMENT_ID.WBS2] == WAFER_POS_STATUS.ON_WAFER ? true : false;
                    _isRunningMlc = MeasurementInWafer[(int)MEASUREMENT_ID.MLC] == WAFER_POS_STATUS.ON_WAFER ? true : false;
                    //_isRunningWbs1 = _procMain.ProcDevice.DioStates.D305_DI_WBS1_Chamber_Wafer_In;
                    //_isRunningMsc = _procMain.ProcDevice.DioStates.D302_DI_MSC_Chamber_Wafer_In;
                    //_isRunningWbs2 = _procMain.ProcDevice.DioStates.D405_DI_WBS2_Chamber_Wafer_In;
                    //_isRunningMlc = _procMain.ProcDevice.DioStates.D502_DI_MLC_Chamber_Wafer_In;

                    _procMain.FormJobs._frmJobsMeasure._isRunningWbs1 = _isRunningWbs1;
                    _procMain.FormJobs._frmJobsMeasure._isRunningMsc = _isRunningMsc;
                    _procMain.FormJobs._frmJobsMeasure._isRunningWbs2 = _isRunningWbs2;
                    _procMain.FormJobs._frmJobsMeasure._isRunningMlc = _isRunningMlc;
                }
            }
        }

        private void DisplayRunOrErrorStatus(object labelObj, bool isError, bool isRunning)
        {
            if (isError)        SetStateImg(labelObj, (int)STATE_ID.ERROR);
            else
            {
                if (isRunning)  SetStateImg(labelObj, (int)STATE_ID.RUN);
                else            SetStateImg(labelObj, (int)STATE_ID.NORMAL);
            }
        }
        
        private void DisplayAutorunStt()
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
                            DisplayRunOrErrorStatus(lblWbs1, _isErrWbs1, _isRunningWbs1);
                            DisplayRunOrErrorStatus(lblMsc, _isErrMsc, _isRunningMsc);
                            DisplayRunOrErrorStatus(lblWbs2, _isErrWbs2, _isRunningWbs2);
                            DisplayRunOrErrorStatus(lblMlc, _isErrMlc, _isRunningMlc);
                        }));
                    }
                    else
                    {
                        DisplayRunOrErrorStatus(lblWbs1, _isErrWbs1, _isRunningWbs1);
                        DisplayRunOrErrorStatus(lblMsc, _isErrMsc, _isRunningMsc);
                        DisplayRunOrErrorStatus(lblWbs2, _isErrWbs2, _isRunningWbs2);
                        DisplayRunOrErrorStatus(lblMlc, _isErrMlc, _isRunningMlc);
                    }
                }
            }
            catch
            {
                strMsg = "Measure State Display Autorun Stt Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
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
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
        }
    }
}
