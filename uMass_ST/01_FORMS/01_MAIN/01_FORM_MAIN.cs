using System;
using System.Drawing;
using System.Windows.Forms;

using Telerik.WinControls.UI;

using uMass_ST.Definitions;
using uMass_ST.Processes;
using uMass_ST.Utilities;
using uMass_ST.Libraries;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Forms
{
    /// <summary>
    /// Main form class 
    /// </summary>
    public partial class FORM_MAIN : RadForm
    {
        private ProcessMain _procMain;

        public FORM_MAIN()
        {
            InitializeComponent();
            
            this.Text = DEF_MACHINE._MACHINE_NAME + " MACHINE";

            InitProcesses();
        }

        private void InitProcesses()
        {
            _procMain = new ProcessMain(this);

            _procMain.InitializeMachinePaths();

            /// Init Log form to save log of init program...
            _procMain.InitializeLogForm();

            _procMain.InitializeSubProcesses();

            // Create instance of Initialize process and Init Form
            _procMain.InitializeFormInit();
            _procMain.InitializeMenuForms(panel_MainWindows);
        }

        public ProcessMain GetMainProc()
        {
            return _procMain;
        }

        /// <summary>
        /// Initialization function
        /// </summary>
        private void Init()
        {
            GetProgramVer();

            InitTimer();
        }

        private void GetProgramVer()
        {
            lb_Version.Text = WinFormUtils.GetProgramVer();
        }

        private void InitTimer()
        {
            _timerClock.Enabled = true;
        }

        private void timer_Clock_Tick(object sender, EventArgs e)
        {
            string strDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            if (strDate != lb_CurTime.Text)
                lb_CurTime.Text = strDate;
        }

        public void SetLabelStatus(string strStatus, int sttType)
        {
            lb_Status.Text = strStatus;
            if (sttType == (int)MSG_TYPE.WORK)
            {
                lb_Status.BackColor = Color.FromArgb(30, 37, 52); ;
                lb_Status.ForeColor = Color.White;
            }
            else if (sttType == (int)MSG_TYPE.ERROR)
            {
                lb_Status.BackColor = Color.FromArgb(30, 37, 52); ;
                lb_Status.ForeColor = Color.Red;
            }
            else if (sttType == (int)MSG_TYPE.EVENT)
            {
                lb_Status.BackColor = Color.FromArgb(30, 37, 52); ;
                lb_Status.ForeColor = Color.Yellow;
            }
        }

        /// <summary>
        /// Program shutdown
        /// </summary>
        private void ShutDown()
        {
            string strMsg = string.Empty;

            _procMain.ProcDevice.CloseDevices();

            _timerClock.Enabled = false;

            //set run time log
            strMsg = "Program Shutdown.";
            WriteLog(strMsg);
        }

        private void InitializeFormInit()
        {
            string strMsg = string.Empty;

            this.Hide();

            SetLabelUser(USER_MODE.USER);

            //set run time log
            strMsg = "Program Start : " + WinFormUtils.GetProgramVer();
            WriteLog(strMsg);
            
            //set form position
            Location = new Point(0, 0);
            //set form state
            ShowInTaskbar = false;
            WindowState = FormWindowState.Minimized;

            //Initialize
            Init();

            //Machine init.
            _procMain.RunFormInitialization();

            System.Threading.Thread.Sleep(100);

            if(_procMain.ProcDevice.IsInitialized)
                _procMain.ProcDevice.AutoJobThreadStart();

            ////set main form state
            ShowInTaskbar = true;
            WindowState = FormWindowState.Normal;
        }

        public void SetLabelUser(USER_MODE userName)
        {
            SetUser(userName);
            _procMain.UserMode = userName;
            _procMain.IsInitUser = true;

            if (userName == USER_MODE.USER)
                _procMain.FormRecipe.MeasureRecipeTypeChange(true);
            else
            {
                _procMain.FormRecipe.CheckWaferTypeReset();
                _procMain.FormRecipe.MeasureRecipeTypeChange(true);
            }

            _procMain.ProcRecipe.UpdateMeasureRecipeForms(_procMain.FormRecipe.GetSelectMeasureRecipe() == "" ? "DEFAULT" : _procMain.FormRecipe.GetSelectMeasureRecipe());
            _procMain.ProcRecipe.UpdateN2RecipeForms(_procMain.FormRecipe.GetSelectN2Recipe() == "" ? "DEFAULT" : _procMain.FormRecipe.GetSelectN2Recipe());
        }

        private void SetUser(USER_MODE userName)
        {
            lblUser.Text = userName.ToString();

            if (userName == USER_MODE.USER)
            {
                cmdBarBtn_Recipe.Enabled = false;
                cmdBarBtn_Manual.Enabled = false;
                cmdBarBtn_Setup.Enabled = false;
                cmdBarBtn_Service.Enabled = false;
            }
            else
            {
                cmdBarBtn_Recipe.Enabled = true;
                cmdBarBtn_Manual.Enabled = true;
                cmdBarBtn_Setup.Enabled = true;
                cmdBarBtn_Service.Enabled = true;
            }
        }

        #region <Winform events>
        /// <summary>
        /// Main form load event function
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void frmMain_Load(object sender, EventArgs e)
        {
            string strMsg = string.Empty;

            try
            {
                InitializeFormInit();
                if (!this.IsDisposed)
                    this.Show();

                cmdBarBtn_Jobs.ImageIndex = (int)BUTTON_MOTION.ON;
            }
            catch
            {
                strMsg = "FROM_MAIN Load Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
        }

        /// <summary>
        /// Form closed event function
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void frmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            ShutDown();
            Application.ExitThread();
        }

        #region <Button Mouse Event>
        private void cmdBarBtn_User_Click(object sender, EventArgs e)
        {
            var btn = sender as RadButton;
            if (btn.ImageIndex != (int)BUTTON_MOTION.ON)
                btn.ImageIndex = (int)BUTTON_MOTION.ON;

            //check system state
            _procMain.ShowLoginForm();
        }

        /// <summary>
        /// button Jobs menu click event function
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdBarBtn_Jobs_Click(object sender, EventArgs e)
        {
            string strMsg = string.Empty;

            strMsg = Enum.GetName(typeof(MENU_WIN_DLG), MENU_WIN_DLG.JOBS) + " Button Click.";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            if (_procMain.CheckUserSelected() == RETURN_CODE._FALSE)
            {
                strMsg = "Please Log in first!!";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return;
            }
            
            if (_procMain.UserMode != USER_MODE.ADMIN)
            {
                if (!_procMain.ProcInit.IsMachineInitialized)
                {
                    strMsg = "Machine is not initialized!";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                    return;
                }
            }

            if (!_procMain.ProcJobs._isReadOnly && !_procMain._AutorunDlg && _procMain.ProcJobs.IsRunningAutorun() == RETURN_CODE._FALSE)
            {
                if (_procMain.ProcJobs.IsLoadedLeftModules() == RETURN_CODE._TRUE || _procMain.ProcJobs.IsLoadedRightModules() == RETURN_CODE._TRUE)
                {
                    strMsg = "Please unload the loadport!!";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                    return;
                }

                if(!_procMain.ProcDevice._MscRun)
                {
                    var ArmInWafer = _procMain.ProcDevice.GetCurrentWaferPosRobot();
                    if (ArmInWafer[(int)ROBOT_ARM_ID.UP] == WAFER_POS_STATUS.ON_WAFER || ArmInWafer[(int)ROBOT_ARM_ID.DOWN] == WAFER_POS_STATUS.ON_WAFER)
                    {
                        strMsg = "Please remove the wafer from the arm!!";
                        WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                        return;
                    }

                    var MeasurementInWafer = _procMain.ProcDevice.GetCurrentWaferPosMeasurement();
                    if (MeasurementInWafer[(int)MEASUREMENT_ID.WBS1] == WAFER_POS_STATUS.ON_WAFER || MeasurementInWafer[(int)MEASUREMENT_ID.WBS2] == WAFER_POS_STATUS.ON_WAFER ||
                        MeasurementInWafer[(int)MEASUREMENT_ID.MLC] == WAFER_POS_STATUS.ON_WAFER)
                    {
                        strMsg = "Please remove the wafer from the Measurement!!";
                        WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                        return;
                    }
                }

                _procMain.ProcDevice.AutoJobStart();
            }
                _procMain.ProcJobs._isReadOnly = false;

            var btn = sender as RadButton;
            if (btn.ImageIndex != (int)BUTTON_MOTION.ON)
            {
                btn.ImageIndex = (int)BUTTON_MOTION.ON;
                
                cmdBarBtn_Recipe.ImageIndex     = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Data.ImageIndex       = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Manual.ImageIndex     = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Setup.ImageIndex      = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Service.ImageIndex    = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Log.ImageIndex        = (int)BUTTON_MOTION.OFF;
            }

            _procMain.ChangeMainMenu(MENU_WIN_DLG.JOBS);
        }

        /// <summary>
        /// button Recipe menu click event function
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdBarBtn_Recipe_Click(object sender, EventArgs e)
        {
            string strMsg = string.Empty;

            strMsg = Enum.GetName(typeof(MENU_WIN_DLG), MENU_WIN_DLG.RECIPE) + " Button Click.";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            if (_procMain.CheckUserSelected() == RETURN_CODE._FALSE)
            {
                strMsg = "Please Log in first!!";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return;
            }

            if (_procMain.UserMode != USER_MODE.ADMIN)
            {
                if (!_procMain.ProcInit.IsMachineInitialized)
                {
                    strMsg = "Machine is not initialized!";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                    return;
                }
            }

            if (_procMain.UserMode == USER_MODE.USER)
            {
                strMsg = "Access is not allowed!";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return;
            }

            //if (!_procMain._AutorunDlg && _procMain.ProcJobs.IsRunningAutorun() == RETURN_CODE._FALSE)
            //{
            //    if (_procMain.ProcJobs.IsLoadedLeftModules() == RETURN_CODE._TRUE || _procMain.ProcJobs.IsLoadedRightModules() == RETURN_CODE._TRUE)
            //    {
            //        strMsg = "Please unload the loadport!!";
            //        WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            //        return;
            //    }

            //    if (!_procMain.ProcDevice._MscRun)
            //    {
            //        var ArmInWafer = _procMain.ProcDevice.GetCurrentWaferPosRobot();
            //        if (ArmInWafer[(int)ROBOT_ARM_ID.UP] == WAFER_POS_STATUS.ON_WAFER || ArmInWafer[(int)ROBOT_ARM_ID.DOWN] == WAFER_POS_STATUS.ON_WAFER)
            //        {
            //            strMsg = "Please remove the wafer from the arm!!";
            //            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            //            return;
            //        }

            //        var MeasurementInWafer = _procMain.ProcDevice.GetCurrentWaferPosMeasurement();
            //        if (MeasurementInWafer[(int)MEASUREMENT_ID.WBS1] == WAFER_POS_STATUS.ON_WAFER || MeasurementInWafer[(int)MEASUREMENT_ID.WBS2] == WAFER_POS_STATUS.ON_WAFER ||
            //            MeasurementInWafer[(int)MEASUREMENT_ID.MLC] == WAFER_POS_STATUS.ON_WAFER)
            //        {
            //            strMsg = "Please remove the wafer from the Measurement!!";
            //            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            //            return;
            //        }
            //    }

            //    _procMain.ProcDevice.AutoJobStart();
            //}
            //if(_procMain.ProcJobs.IsRunningAutorun() == RETURN_CODE._FALSE && _procMain._AutorunDlg)
            //{
            //    var ArmInWafer = _procMain.ProcDevice.GetCurrentWaferPosRobot();
            //    var MeasurementInWafer = _procMain.ProcDevice.GetCurrentWaferPosMeasurement();
            //    if (_procMain.ProcJobs.IsLoadedLeftModules() == RETURN_CODE._FALSE && _procMain.ProcJobs.IsLoadedRightModules() == RETURN_CODE._FALSE &&
            //        ArmInWafer[(int)ROBOT_ARM_ID.UP] == WAFER_POS_STATUS.NONE || ArmInWafer[(int)ROBOT_ARM_ID.DOWN] == WAFER_POS_STATUS.NONE &&
            //        MeasurementInWafer[(int)MEASUREMENT_ID.WBS1] == WAFER_POS_STATUS.NONE && MeasurementInWafer[(int)MEASUREMENT_ID.WBS2] == WAFER_POS_STATUS.NONE &&
            //        MeasurementInWafer[(int)MEASUREMENT_ID.MLC] == WAFER_POS_STATUS.NONE)
            //    {
            //        _procMain.ProcDevice.AuotJobStop();
            //    }
            //}

            var btn = sender as RadButton;
            if (btn.ImageIndex != (int)BUTTON_MOTION.ON)
            {
                btn.ImageIndex = (int)BUTTON_MOTION.ON;

                cmdBarBtn_Jobs.ImageIndex       = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Data.ImageIndex       = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Manual.ImageIndex     = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Setup.ImageIndex      = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Service.ImageIndex    = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Log.ImageIndex        = (int)BUTTON_MOTION.OFF;
            }

            _procMain.ChangeMainMenu(MENU_WIN_DLG.RECIPE);
        }

        /// <summary>
        /// button Data menu click event function
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdBarBtn_Data_Click(object sender, EventArgs e)
        {
            string strMsg = string.Empty;

            strMsg = Enum.GetName(typeof(MENU_WIN_DLG), MENU_WIN_DLG.DATA) + " Button Click.";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            //if (!_procMain._AutorunDlg && _procMain.ProcJobs.IsRunningAutorun() == RETURN_CODE._FALSE)
            //{
            //    if (_procMain.ProcJobs.IsLoadedLeftModules() == RETURN_CODE._TRUE || _procMain.ProcJobs.IsLoadedRightModules() == RETURN_CODE._TRUE)
            //    {
            //        strMsg = "Please unload the loadport!!";
            //        WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            //        return;
            //    }

            //    if (!_procMain.ProcDevice._MscRun)
            //    {
            //        var ArmInWafer = _procMain.ProcDevice.GetCurrentWaferPosRobot();
            //        if (ArmInWafer[(int)ROBOT_ARM_ID.UP] == WAFER_POS_STATUS.ON_WAFER || ArmInWafer[(int)ROBOT_ARM_ID.DOWN] == WAFER_POS_STATUS.ON_WAFER)
            //        {
            //            strMsg = "Please remove the wafer from the arm!!";
            //            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            //            return;
            //        }

            //        var MeasurementInWafer = _procMain.ProcDevice.GetCurrentWaferPosMeasurement();
            //        if (MeasurementInWafer[(int)MEASUREMENT_ID.WBS1] == WAFER_POS_STATUS.ON_WAFER || MeasurementInWafer[(int)MEASUREMENT_ID.WBS2] == WAFER_POS_STATUS.ON_WAFER ||
            //            MeasurementInWafer[(int)MEASUREMENT_ID.MLC] == WAFER_POS_STATUS.ON_WAFER)
            //        {
            //            strMsg = "Please remove the wafer from the Measurement!!";
            //            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            //            return;
            //        }
            //    }

            //    _procMain.ProcDevice.AutoJobStart();
            //}
            //if (_procMain.ProcJobs.IsRunningAutorun() == RETURN_CODE._FALSE && _procMain._AutorunDlg)
            //{
            //    var ArmInWafer = _procMain.ProcDevice.GetCurrentWaferPosRobot();
            //    var MeasurementInWafer = _procMain.ProcDevice.GetCurrentWaferPosMeasurement();
            //    if (_procMain.ProcJobs.IsLoadedLeftModules() == RETURN_CODE._FALSE && _procMain.ProcJobs.IsLoadedRightModules() == RETURN_CODE._FALSE &&
            //        ArmInWafer[(int)ROBOT_ARM_ID.UP] == WAFER_POS_STATUS.NONE || ArmInWafer[(int)ROBOT_ARM_ID.DOWN] == WAFER_POS_STATUS.NONE &&
            //        MeasurementInWafer[(int)MEASUREMENT_ID.WBS1] == WAFER_POS_STATUS.NONE && MeasurementInWafer[(int)MEASUREMENT_ID.WBS2] == WAFER_POS_STATUS.NONE &&
            //        MeasurementInWafer[(int)MEASUREMENT_ID.MLC] == WAFER_POS_STATUS.NONE)
            //    {
            //        _procMain.ProcDevice.AuotJobStop();
            //    }
            //}

            var btn = sender as RadButton;
            if (btn.ImageIndex != (int)BUTTON_MOTION.ON)
            {
                btn.ImageIndex = (int)BUTTON_MOTION.ON;

                cmdBarBtn_Jobs.ImageIndex       = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Recipe.ImageIndex     = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Manual.ImageIndex     = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Setup.ImageIndex      = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Service.ImageIndex    = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Log.ImageIndex        = (int)BUTTON_MOTION.OFF;
            }

            _procMain.ChangeMainMenu(MENU_WIN_DLG.DATA);
        }

        /// <summary>
        /// button Manual menu click event function
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdBarBtn_Manual_Click(object sender, EventArgs e)
        {
            string strMsg = string.Empty;

            strMsg = Enum.GetName(typeof(MENU_WIN_DLG), MENU_WIN_DLG.MANUAL) + " Button Click.";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            if (_procMain.ProcJobs.IsLocalAndManual() == RETURN_CODE._FALSE)
            {
                strMsg = "Please check the communication status, Only Local And Manual";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return;
            }

            if (_procMain.ProcJobs.IsRunningAutorun() == RETURN_CODE._TRUE)
            {
                strMsg = "Autorun is running!";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return;
            }

            if (_procMain.CheckUserSelected() == RETURN_CODE._FALSE)
            {
                strMsg = "Please Log in first!!";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return;
            }

            if (_procMain.UserMode != USER_MODE.ADMIN)
            {
                if (!_procMain.ProcInit.IsMachineInitialized)
                {
                    strMsg = "Machine is not initialized!";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                    return;
                }
            }

            if (_procMain.UserMode == USER_MODE.USER)
            {
                strMsg = "Access is not allowed!";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return;
            }

            if (_procMain._AutorunDlg && !_procMain.ProcJobs._isReadOnly)
            {
                if(_procMain.ProcDevice._MscRun)
                {
                    strMsg = "Check Wafer Run!!";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                    return;
                }

                if(!_procMain.ProcDevice.IsError)
                {
                    if (_procMain.ProcJobs.IsLoadedLeftModules() == RETURN_CODE._TRUE || _procMain.ProcJobs.IsLoadedRightModules() == RETURN_CODE._TRUE)
                    {
                        strMsg = "Please unload the loadport!!";
                        WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                        return;
                    }

                    var ArmInWafer = _procMain.ProcDevice.GetCurrentWaferPosRobot();
                    if (ArmInWafer[(int)ROBOT_ARM_ID.UP] == WAFER_POS_STATUS.ON_WAFER || ArmInWafer[(int)ROBOT_ARM_ID.DOWN] == WAFER_POS_STATUS.ON_WAFER)
                    {
                        strMsg = "Please remove the wafer from the arm!!";
                        WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                        return;
                    }

                    var MeasurementInWafer = _procMain.ProcDevice.GetCurrentWaferPosMeasurement();
                    if (MeasurementInWafer[(int)MEASUREMENT_ID.WBS1] == WAFER_POS_STATUS.ON_WAFER || MeasurementInWafer[(int)MEASUREMENT_ID.WBS2] == WAFER_POS_STATUS.ON_WAFER ||
                        MeasurementInWafer[(int)MEASUREMENT_ID.MLC] == WAFER_POS_STATUS.ON_WAFER)
                    {
                        strMsg = "Please remove the wafer from the Measurement!!";
                        WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                        return;
                    }
                }

                _procMain.ProcDevice.AutoJobStop();
            }

            var btn = sender as RadButton;
            if (btn.ImageIndex != (int)BUTTON_MOTION.ON)
            {
                btn.ImageIndex = (int)BUTTON_MOTION.ON;

                cmdBarBtn_Jobs.ImageIndex       = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Recipe.ImageIndex     = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Data.ImageIndex       = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Setup.ImageIndex      = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Service.ImageIndex    = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Log.ImageIndex        = (int)BUTTON_MOTION.OFF;
            }

            _procMain.ChangeMainMenu(MENU_WIN_DLG.MANUAL);
        }

        /// <summary>
        /// button Setup menu click event function
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdBarBtn_Setup_Click(object sender, EventArgs e)
        {
            string strMsg = string.Empty;

            strMsg = Enum.GetName(typeof(MENU_WIN_DLG), MENU_WIN_DLG.SETUP) + " Button Click.";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            if (_procMain.ProcJobs.IsLocalAndManual() == RETURN_CODE._FALSE)
            {
                strMsg = "SetUp Click! But Communication Status is Not Local And Manual";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._FALSE);
                _procMain.ProcJobs._isReadOnly = true;
            }

            if (_procMain.ProcJobs.IsRunningAutorun() == RETURN_CODE._TRUE)
            {
                strMsg = "SetUp Click! But Autorun is running!";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._FALSE);
                _procMain.ProcJobs._isReadOnly = true;
            }

            if (_procMain.CheckUserSelected() == RETURN_CODE._FALSE)
            {
                strMsg = "Please Log in first!!";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return;
            }
            
            if (_procMain.UserMode != USER_MODE.ADMIN)
            {
                if (!_procMain.ProcInit.IsMachineInitialized)
                {
                    strMsg = "Machine is not initialized!";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                    return;
                }
            }

            if (_procMain.UserMode == USER_MODE.USER)
            {
                strMsg = "Access is not allowed!";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return;
            }

            if (_procMain._AutorunDlg && !_procMain.ProcJobs._isReadOnly)
            {
                if (_procMain.ProcDevice._MscRun)
                {
                    strMsg = "SetUp Click! But Check Wafer Run!!";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._FALSE);
                    _procMain.ProcJobs._isReadOnly = true;
                }

                if (!_procMain.ProcDevice.IsError)
                {
                    if (_procMain.ProcJobs.IsLoadedLeftModules() == RETURN_CODE._TRUE || _procMain.ProcJobs.IsLoadedRightModules() == RETURN_CODE._TRUE)
                    {
                        strMsg = "SetUp Click! But Loadport Status is LOADING";
                        WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._FALSE);
                        _procMain.ProcJobs._isReadOnly = true;
                    }

                    var ArmInWafer = _procMain.ProcDevice.GetCurrentWaferPosRobot();
                    if (ArmInWafer[(int)ROBOT_ARM_ID.UP] == WAFER_POS_STATUS.ON_WAFER || ArmInWafer[(int)ROBOT_ARM_ID.DOWN] == WAFER_POS_STATUS.ON_WAFER)
                    {
                        strMsg = "SetUp Click! But There's a Wafer On Robot";
                        WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._FALSE);
                        _procMain.ProcJobs._isReadOnly = true;
                    }

                    var MeasurementInWafer = _procMain.ProcDevice.GetCurrentWaferPosMeasurement();
                    if (MeasurementInWafer[(int)MEASUREMENT_ID.WBS1] == WAFER_POS_STATUS.ON_WAFER || MeasurementInWafer[(int)MEASUREMENT_ID.WBS2] == WAFER_POS_STATUS.ON_WAFER ||
                        MeasurementInWafer[(int)MEASUREMENT_ID.MLC] == WAFER_POS_STATUS.ON_WAFER)
                    {
                        strMsg = "SetUp Click! But There's a Wafer In The Chamber";
                        WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._FALSE);
                        _procMain.ProcJobs._isReadOnly = true;
                    }
                }
                if (!_procMain.ProcJobs._isReadOnly) _procMain.ProcDevice.AutoJobStop();
            }

            var btn = sender as RadButton;
            if (btn.ImageIndex != (int)BUTTON_MOTION.ON)
            {
                btn.ImageIndex = (int)BUTTON_MOTION.ON;

                cmdBarBtn_Jobs.ImageIndex       = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Recipe.ImageIndex     = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Data.ImageIndex       = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Manual.ImageIndex     = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Service.ImageIndex    = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Log.ImageIndex        = (int)BUTTON_MOTION.OFF;
            }

            _procMain.ChangeMainMenu(MENU_WIN_DLG.SETUP);
        }

        /// <summary>
        /// button Service click event function
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdBarBtn_Service_Click(object sender, EventArgs e)
        {
            string strMsg = string.Empty;

            strMsg = Enum.GetName(typeof(MENU_WIN_DLG), MENU_WIN_DLG.SERVICE) + " Button Click.";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            if (_procMain.ProcJobs.IsLocalAndManual() == RETURN_CODE._FALSE)
            {
                strMsg = "Please check the communication status, Only Local And Manual";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return;
            }

            if (_procMain.ProcJobs.IsRunningAutorun() == RETURN_CODE._TRUE)
            {
                strMsg = "Autorun is running!";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return;
            }

            if (_procMain.CheckUserSelected() == RETURN_CODE._FALSE)
            {
                strMsg = "Please Log in first!!";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return;
            }

            if (_procMain.UserMode != USER_MODE.ADMIN)
            {
                if (!_procMain.ProcInit.IsMachineInitialized)
                {
                    strMsg = "Machine is not initialized!";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                    return;
                }
            }

            if (_procMain.UserMode == USER_MODE.USER)
            {
                strMsg = "Access is not allowed!";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return;
            }

            if (_procMain._AutorunDlg)
            {
                if (_procMain.ProcDevice._MscRun)
                {
                    strMsg = "Check Wafer Run!!";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                    return;
                }

                if (!_procMain.ProcDevice.IsError)
                {
                    if (_procMain.ProcJobs.IsLoadedLeftModules() == RETURN_CODE._TRUE || _procMain.ProcJobs.IsLoadedRightModules() == RETURN_CODE._TRUE)
                    {
                        strMsg = "Please unload the loadport!!";
                        WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                        return;
                    }

                    var ArmInWafer = _procMain.ProcDevice.GetCurrentWaferPosRobot();
                    if (ArmInWafer[(int)ROBOT_ARM_ID.UP] == WAFER_POS_STATUS.ON_WAFER || ArmInWafer[(int)ROBOT_ARM_ID.DOWN] == WAFER_POS_STATUS.ON_WAFER)
                    {
                        strMsg = "Please remove the wafer from the arm!!";
                        WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                        return;
                    }

                    var MeasurementInWafer = _procMain.ProcDevice.GetCurrentWaferPosMeasurement();
                    if (MeasurementInWafer[(int)MEASUREMENT_ID.WBS1] == WAFER_POS_STATUS.ON_WAFER || MeasurementInWafer[(int)MEASUREMENT_ID.WBS2] == WAFER_POS_STATUS.ON_WAFER ||
                        MeasurementInWafer[(int)MEASUREMENT_ID.MLC] == WAFER_POS_STATUS.ON_WAFER)
                    {
                        strMsg = "Please remove the wafer from the Measurement!!";
                        WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                        return;
                    }
                }

                _procMain.ProcDevice.AutoJobStop();
            }

            var btn = sender as RadButton;
            if (btn.ImageIndex != (int)BUTTON_MOTION.ON)
            {
                btn.ImageIndex = (int)BUTTON_MOTION.ON;

                cmdBarBtn_Jobs.ImageIndex   = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Recipe.ImageIndex = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Data.ImageIndex   = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Manual.ImageIndex = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Setup.ImageIndex  = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Log.ImageIndex    = (int)BUTTON_MOTION.OFF;
            }

            _procMain.ChangeMainMenu(MENU_WIN_DLG.SERVICE);
        }

        /// <summary>
        /// button Log click event function
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdBarBtn_Log_Click(object sender, EventArgs e)
        {
            string strMsg = string.Empty;

            strMsg = Enum.GetName(typeof(MENU_WIN_DLG), MENU_WIN_DLG.LOG) + " Button Click.";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            //if (!_procMain._AutorunDlg && _procMain.ProcJobs.IsRunningAutorun() == RETURN_CODE._FALSE)
            //{
            //    if (_procMain.ProcJobs.IsLoadedLeftModules() == RETURN_CODE._TRUE || _procMain.ProcJobs.IsLoadedRightModules() == RETURN_CODE._TRUE)
            //    {
            //        strMsg = "Please unload the loadport!!";
            //        WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            //        return;
            //    }

            //    if (!_procMain.ProcDevice._MscRun)
            //    {
            //        var ArmInWafer = _procMain.ProcDevice.GetCurrentWaferPosRobot();
            //        if (ArmInWafer[(int)ROBOT_ARM_ID.UP] == WAFER_POS_STATUS.ON_WAFER || ArmInWafer[(int)ROBOT_ARM_ID.DOWN] == WAFER_POS_STATUS.ON_WAFER)
            //        {
            //            strMsg = "Please remove the wafer from the arm!!";
            //            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            //            return;
            //        }

            //        var MeasurementInWafer = _procMain.ProcDevice.GetCurrentWaferPosMeasurement();
            //        if (MeasurementInWafer[(int)MEASUREMENT_ID.WBS1] == WAFER_POS_STATUS.ON_WAFER || MeasurementInWafer[(int)MEASUREMENT_ID.WBS2] == WAFER_POS_STATUS.ON_WAFER ||
            //            MeasurementInWafer[(int)MEASUREMENT_ID.MLC] == WAFER_POS_STATUS.ON_WAFER)
            //        {
            //            strMsg = "Please remove the wafer from the Measurement!!";
            //            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            //            return;
            //        }
            //    }

            //    _procMain.ProcDevice.AutoJobStart();
            //}
            //if (_procMain.ProcJobs.IsRunningAutorun() == RETURN_CODE._FALSE && _procMain._AutorunDlg)
            //{
            //    var ArmInWafer = _procMain.ProcDevice.GetCurrentWaferPosRobot();
            //    var MeasurementInWafer = _procMain.ProcDevice.GetCurrentWaferPosMeasurement();
            //    if (_procMain.ProcJobs.IsLoadedLeftModules() == RETURN_CODE._FALSE && _procMain.ProcJobs.IsLoadedRightModules() == RETURN_CODE._FALSE &&
            //        ArmInWafer[(int)ROBOT_ARM_ID.UP] == WAFER_POS_STATUS.NONE || ArmInWafer[(int)ROBOT_ARM_ID.DOWN] == WAFER_POS_STATUS.NONE &&
            //        MeasurementInWafer[(int)MEASUREMENT_ID.WBS1] == WAFER_POS_STATUS.NONE && MeasurementInWafer[(int)MEASUREMENT_ID.WBS2] == WAFER_POS_STATUS.NONE &&
            //        MeasurementInWafer[(int)MEASUREMENT_ID.MLC] == WAFER_POS_STATUS.NONE)
            //    {
            //        _procMain.ProcDevice.AuotJobStop();
            //    }
            //}

            var btn = sender as RadButton;
            if (btn.ImageIndex != (int)BUTTON_MOTION.ON)
            {
                btn.ImageIndex = (int)BUTTON_MOTION.ON;

                cmdBarBtn_Jobs.ImageIndex       = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Recipe.ImageIndex     = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Data.ImageIndex       = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Manual.ImageIndex     = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Setup.ImageIndex      = (int)BUTTON_MOTION.OFF;
                cmdBarBtn_Service.ImageIndex    = (int)BUTTON_MOTION.OFF;
            }

            //Change Menu View log
            _procMain.ChangeMainMenu(MENU_WIN_DLG.LOG);
        }

        /// <summary>
        /// Form Exit click event function
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdBarBtn_Exit_Click(object sender, EventArgs e)
        {
            string strMsg = string.Empty;

            strMsg = "EXIT Button Click.";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            if (_procMain.ProcJobs.IsRunningAutorun() == RETURN_CODE._TRUE)
            {
                strMsg = "Autorun is running!";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return;
            }
            if (_procMain.ProcJobs.IsCheckCheckWafer() == RETURN_CODE._TRUE)
            {
                strMsg = "CheckWafer is running!";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return;
            }

            var popupMsg = new POPUP_MESSAGE_BOX();

            strMsg = "Do you want to exit program?";
            popupMsg.SetWorkText(strMsg, true, true);
            if (popupMsg.DialogResult == DialogResult.No)
                return;

            var btn = sender as RadButton;
            if (btn.ImageIndex != (int)BUTTON_MOTION.ON)
                btn.ImageIndex = (int)BUTTON_MOTION.ON;
            else
                btn.ImageIndex = (int)BUTTON_MOTION.OFF;

            if (_procMain.ProcDevice.DioMapCtrl.IsDeviceOpened)
                _procMain.ProcDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_1.DO_RESET_SW_LAMP, AXT_BOOLEAN.FALSE);

            _procMain.IsShuttingDownProg = true;

            this.BeginInvoke((MethodInvoker)delegate { this.Close(); });
        }
        
        public void cmdBarBtn_User_Off()
        {
            cmdBarBtn_User.ImageIndex = (int)BUTTON_MOTION.OFF;
        }

        private void cmdBarBtn_MouseEnter(object sender, EventArgs e)
        {
            var btn = sender as RadButton;
            if (btn.ImageIndex != (int)BUTTON_MOTION.ON)
                btn.ImageIndex = (int)BUTTON_MOTION.IN;
        }

        private void cmdBarBtn_MouseLeave(object sender, EventArgs e)
        {
            var btn = sender as RadButton;
            if (btn.ImageIndex != (int)BUTTON_MOTION.ON)
                btn.ImageIndex = (int)BUTTON_MOTION.OFF;
        }
        #endregion </Button Mouse Event>

        #endregion </Winform events>
    }
}
