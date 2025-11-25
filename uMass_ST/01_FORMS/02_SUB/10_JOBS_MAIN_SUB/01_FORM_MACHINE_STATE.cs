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
    public partial class FORM_MACHINE_STATE : Form
    {
        #region Definitions
        private const int TOGGLE_VIEW_INTERVAL_TIME = 300;
        /// <summary>
        /// State Image index
        /// </summary>
        private enum STATE_ID { NORMAL, RUN, ERROR }
        #endregion <Definitions>

        #region <Properties>
        private ProcessMain _procMain;

        private bool _isErrLpmLeft = false;
        private bool _isErrLpmRight = false;
        private bool _isErrArmUp = false;
        private bool _isErrArmDown = false;
        private bool _isErrMeasurement = false;
        private bool _isWarningO2 = false;

        private bool _isRunningLpmLeft = false;
        private bool _isRunningLpmRight = false;
        private bool _isRunningArmUp = false;
        private bool _isRunningArmDown = false;
        private bool _isRunningMeasurement = false;

        private int[,] nLocationX;
        private int[,] nLocationY;
        #endregion </Properties>

        public FORM_MACHINE_STATE(ProcessMain procMain)
        {
            InitializeComponent();

            _procMain = procMain;

            InitUI();
            InitProperties();
        }

        ~FORM_MACHINE_STATE()
        {
        }

        private void InitUI()
        {
            lblLpmLeft.Text = string.Empty;
            lblLpmRight.Text = string.Empty;
            lblArmUp.Text = string.Empty;
            lblArmDown.Text = string.Empty;
            lblMeasurement.Text = string.Empty;
        }

        private void InitProperties()
        {
            _isErrLpmLeft = false;
            _isErrLpmRight = false;
            _isErrArmUp = false;
            _isErrArmDown = false;
            _isErrMeasurement = false;
            _isWarningO2 = false;

            _isRunningLpmLeft = false;
            _isRunningLpmRight = false;
            _isRunningArmUp = false;
            _isRunningArmDown = false;
            _isRunningMeasurement = false;

            nLocationX = new int[(int)LOADPORT_ID.MAX, (int)STATE_ID.ERROR];
            nLocationY = new int[(int)LOADPORT_ID.MAX, (int)STATE_ID.ERROR];

            nLocationX[(int)LOADPORT_ID.LEFT, (int)STATE_ID.NORMAL] = 95;
            nLocationY[(int)LOADPORT_ID.LEFT, (int)STATE_ID.NORMAL] = 193;
            nLocationX[(int)LOADPORT_ID.RIGHT, (int)STATE_ID.NORMAL] = 175;
            nLocationY[(int)LOADPORT_ID.RIGHT, (int)STATE_ID.NORMAL] = 193;
            nLocationX[(int)LOADPORT_ID.LEFT, (int)STATE_ID.RUN] = 95;
            nLocationY[(int)LOADPORT_ID.LEFT, (int)STATE_ID.RUN] = 180;
            nLocationX[(int)LOADPORT_ID.RIGHT, (int)STATE_ID.RUN] = 175;
            nLocationY[(int)LOADPORT_ID.RIGHT, (int)STATE_ID.RUN] = 180;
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

                if (tmplbl == lblLpmLeft && _procMain.ProcJobs._procLoadport._LeftFoupInfo != null)
                {
                    lblLpmLeftID.Text = _procMain.ProcJobs._procLoadport._LeftFoupInfo.FoupID;
                    lblLpmLeftID.BackColor = Color.Lime;
                }
                else if (tmplbl == lblLpmLeft && _procMain.ProcJobs._procLoadport._LeftFoupInfo == null)
                {
                    lblLpmLeftID.Text = string.Empty;
                    lblLpmLeftID.BackColor = Color.DimGray;
                }
                else if (tmplbl == lblLpmLeft && nId == 2)
                {
                    lblLpmLeftID.Text = string.Empty;
                    lblLpmLeftID.BackColor = Color.Red;
                }

                if (tmplbl == lblLpmRight && _procMain.ProcJobs._procLoadport._RightFoupInfo != null)
                {
                    lblLpmRightID.Text = _procMain.ProcJobs._procLoadport._RightFoupInfo.FoupID;
                    lblLpmRightID.BackColor = Color.Lime;
                }
                else if (tmplbl == lblLpmRight && _procMain.ProcJobs._procLoadport._RightFoupInfo == null)
                {
                    lblLpmRightID.Text = string.Empty;
                    lblLpmRightID.BackColor = Color.DimGray;
                }
                else if (tmplbl == lblLpmRight && nId == 2)
                {
                    lblLpmRightID.Text = string.Empty;
                    lblLpmRightID.BackColor = Color.Red;
                }

                if (tmplbl == lblArmUp && _procMain.ProcJobs._procArm._ArmUpWaferInfo != null)
                {
                    lblArmUpID.Text = _procMain.ProcJobs._procArm._ArmUpWaferInfo.WaferID;
                    lblArmUpID.BackColor = Color.Lime;
                }
                else if(tmplbl == lblArmUp && _procMain.ProcJobs._procArm._ArmUpWaferInfo == null)
                {
                    lblArmUpID.Text = string.Empty;
                    lblArmUpID.BackColor = Color.DimGray;
                }
                else if(tmplbl == lblArmUp && nId == 2)
                {
                    lblArmUpID.Text = string.Empty;
                    lblArmUpID.BackColor = Color.Red;
                }

                if (tmplbl == lblArmDown && _procMain.ProcJobs._procArm._ArmDownWaferInfo != null)
                {
                    lblArmDownID.Text = _procMain.ProcJobs._procArm._ArmDownWaferInfo.WaferID;
                    lblArmDownID.BackColor = Color.Lime;
                }
                else if (tmplbl == lblArmDown && _procMain.ProcJobs._procArm._ArmDownWaferInfo == null)
                {
                    lblArmDownID.Text = string.Empty;
                    lblArmDownID.BackColor = Color.DimGray;
                }
                else if (tmplbl == lblArmDown && nId == 2)
                {
                    lblArmDownID.Text = string.Empty;
                    lblArmDownID.BackColor = Color.Red;
                }

                if (tmplbl == lblO2Sensor)
                {
                    lblO2Sensor.Text = _procMain.ProcDevice.O2Sensor.Value.ToString();
                    lblO2Sensor.BackColor = Color.Lime;
                }
                else if (tmplbl == lblO2Sensor && nId == 2)
                {
                    lblO2Sensor.Text = _procMain.ProcDevice.O2Sensor.Value.ToString();
                    lblO2Sensor.BackColor = Color.Red;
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
                SetState();
            else
                DisplayAutorunStt();
        }

        private void SetState()
        {
            SetStateImg(lblLpmLeft, (int)STATE_ID.ERROR);
            SetStateImg(lblLpmRight, (int)STATE_ID.ERROR);
            SetStateImg(lblArmUp, (int)STATE_ID.ERROR);
            SetStateImg(lblArmDown, (int)STATE_ID.ERROR);
            SetStateImg(lblMeasurement, (int)STATE_ID.ERROR);
            SetStateImg(lblO2Sensor, (int)STATE_ID.ERROR);

            DisplayRunOrErrorStatus(lblLpmLeft, true, false);
            DisplayRunOrErrorStatus(lblLpmRight, true, false);
            DisplayRunOrErrorStatus(lblArmUp, true, false);
            DisplayRunOrErrorStatus(lblArmDown, true, false);
            DisplayRunOrErrorStatus(lblMeasurement, true, false);
            DisplayRunOrErrorStatus(lblO2Sensor, true, false);

            DisplayRunOrErrorLocation(LOADPORT_ID.LEFT, lblLpmLeft, false);
            DisplayRunOrErrorLocation(LOADPORT_ID.RIGHT, lblLpmRight, false);
        }

        /// <summary>
        /// State read function
        /// </summary>
        private void GetState()
        {
            var configMachine = _procMain.ProcSetup.GetMachineConfig();

            if (_procMain.ProcDevice.IsOpenedDevices())
            {
                //Get arm error
                _isErrLpmLeft = _procMain.ProcDevice.IsErrorADevice(DEVICE_MODULE_ID.LOADPORT_LEFT);
                _isErrLpmRight = _procMain.ProcDevice.IsErrorADevice(DEVICE_MODULE_ID.LOADPORT_RIGHT);
                _isErrArmUp = _procMain.ProcDevice.IsErrorADevice(DEVICE_MODULE_ID.ROBOT_ARM);
                _isErrArmDown = _procMain.ProcDevice.IsErrorADevice(DEVICE_MODULE_ID.ROBOT_ARM);
                _isErrMeasurement = _procMain.ProcDevice.IsErrorADevice(DEVICE_MODULE_ID.MOTION);

                if (_procMain.ProcDevice.O2Sensor.Value >= configMachine.O2LowLimit)
                    _isWarningO2 = false;
                else
                    _isWarningO2 = true;

                var LoadportInFoup = _procMain.ProcDevice.GetLoadportStates();
                var ArmInWafer = _procMain.ProcDevice.GetCurrentWaferPosRobot();
                var MeasurementInWafer = _procMain.ProcDevice.GetCurrentWaferPosMeasurement();

                //_isRunningLpmLeft = _procMain.ProcJobs.IsLoadedLeftModules() == RETURN_CODE._TRUE ? true : false;
                //_isRunningLpmRight = _procMain.ProcJobs.IsLoadedRightModules() == RETURN_CODE._TRUE ? true : false;
                _isRunningLpmLeft = LoadportInFoup[(int)LOADPORT_ID.LEFT] == LOADPORT_POS_STATES.LOADED ? true : false;
                _isRunningLpmRight = LoadportInFoup[(int)LOADPORT_ID.RIGHT] == LOADPORT_POS_STATES.LOADED ? true : false;
                _isRunningArmUp = ArmInWafer[(int)ROBOT_ARM_ID.UP] == WAFER_POS_STATUS.ON_WAFER ? true : false;
                _isRunningArmDown = ArmInWafer[(int)ROBOT_ARM_ID.DOWN] == WAFER_POS_STATUS.ON_WAFER ? true : false;

                _isRunningMeasurement = MeasurementInWafer[(int)MEASUREMENT_ID.WBS1] == WAFER_POS_STATUS.ON_WAFER ||
                                        MeasurementInWafer[(int)MEASUREMENT_ID.WBS2] == WAFER_POS_STATUS.ON_WAFER ||
                                        MeasurementInWafer[(int)MEASUREMENT_ID.MLC] == WAFER_POS_STATUS.ON_WAFER ? true : false;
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

        private void DisplayRunOrErrorLocation(LOADPORT_ID devID, object labelObj, bool isRunning)
        {
            //send window form label
            Label tmplbl = labelObj as Label;
            
            if (tmplbl.InvokeRequired)
            {
                tmplbl.Invoke(new MethodInvoker(() =>
                {
                    //set label index
                    if (isRunning) tmplbl.Location = new Point(nLocationX[(int)devID, (int)STATE_ID.RUN], nLocationY[(int)devID, (int)STATE_ID.RUN]);
                    else tmplbl.Location = new Point(nLocationX[(int)devID, (int)STATE_ID.NORMAL], nLocationY[(int)devID, (int)STATE_ID.NORMAL]);
                }));
            }
            else
            {
                //set label index
                if (isRunning) tmplbl.Location = new Point(nLocationX[(int)devID, (int)STATE_ID.RUN], nLocationY[(int)devID, (int)STATE_ID.RUN]);
                else tmplbl.Location = new Point(nLocationX[(int)devID, (int)STATE_ID.NORMAL], nLocationY[(int)devID, (int)STATE_ID.NORMAL]);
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
                            DisplayRunOrErrorStatus(lblLpmLeft, _isErrLpmLeft, _isRunningLpmLeft);
                            DisplayRunOrErrorStatus(lblLpmRight, _isErrLpmRight, _isRunningLpmRight);
                            DisplayRunOrErrorStatus(lblArmUp, _isErrArmUp, _isRunningArmUp);
                            DisplayRunOrErrorStatus(lblArmDown, _isErrArmDown, _isRunningArmDown);
                            DisplayRunOrErrorStatus(lblMeasurement, _isErrMeasurement, _isRunningMeasurement);
                            DisplayRunOrErrorStatus(lblO2Sensor, _isWarningO2, true);

                            DisplayRunOrErrorLocation(LOADPORT_ID.LEFT, lblLpmLeft, _isRunningLpmLeft);
                            DisplayRunOrErrorLocation(LOADPORT_ID.RIGHT, lblLpmRight, _isRunningLpmRight);
                        }));
                    }
                    else
                    {
                        DisplayRunOrErrorStatus(lblLpmLeft, _isErrLpmLeft, _isRunningLpmLeft);
                        DisplayRunOrErrorStatus(lblLpmRight, _isErrLpmRight, _isRunningLpmRight);
                        DisplayRunOrErrorStatus(lblArmUp, _isErrArmUp, _isRunningArmUp);
                        DisplayRunOrErrorStatus(lblArmDown, _isErrArmDown, _isRunningArmDown);
                        DisplayRunOrErrorStatus(lblMeasurement, _isErrMeasurement, _isRunningMeasurement);
                        DisplayRunOrErrorStatus(lblO2Sensor, _isWarningO2, true);

                        DisplayRunOrErrorLocation(LOADPORT_ID.LEFT, lblLpmLeft, _isRunningLpmLeft);
                        DisplayRunOrErrorLocation(LOADPORT_ID.RIGHT, lblLpmRight, _isRunningLpmRight);
                    }
                }
            }
            catch
            {
                strMsg = "Machine State Display Autorun Stt Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
        }
    }
}
