using System;
using System.IO;
using System.Windows.Forms;

using uMass_ST.Definitions;
using uMass_ST.Forms;
using uMass_ST.Utilities;
using uMass_ST.Libraries;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Processes
{
    public class ProcessMain
    {
        #region <Defines>
        private const int TOGGLE_VIEW_DELAY = 500;
        public enum LanguageType { Korea, English, China };
        #endregion </Defines>

        #region <Properties>
        public static bool IsUseRfid = false;

        // Processes
        public ProcessInitMachine ProcInit;
        public ProcessRecovery ProcRecovery;
        public ProcessJobs ProcJobs;
        public ProcessDevice ProcDevice;
        public ProcessRecipe ProcRecipe;
        public ProcessSetup ProcSetup;        

        /// <summary>
        /// Main form class
        /// </summary>
        public FORM_MAIN FormMain;
        public FORM_RECOVERY FormRecovery;
        public FORM_LOGIN FormLogin;
        public FORM_JOBS FormJobs;
        public FORM_RECIPE FormRecipe;
        public FORM_DATA FormData;
        public FORM_MANUAL FormManual;
        public FORM_SETUP FormSetup;
        public FORM_SERVICE FormService;
        public FORM_LOG FormLog;
        public FORM_GRAPH FormGraph;

        //Machine initialize form
        private FORM_INIT_MACHINE _frmInitMachine;

        private MENU_WIN_DLG _currentDlg;
        public bool _AutorunDlg;
        private object[] _dlgMenus;

        private uint _countMonitorTick = 0;
        private bool _isToggleViewer = false;
        public int nErrorNo = 0;

        private System.Windows.Forms.Timer _timer;

        private SYSTEM_OPERATION _systemOperatingState;
        public SYSTEM_OPERATION SystemOperatingState
        {
            get
            {
                return _systemOperatingState;
            }
            set
            {
                _systemOperatingState = value;
            }
        }

        private SYSTEM_FOUP_LOAD _systemFoupLoadStateLeft;
        public SYSTEM_FOUP_LOAD SystemFoupLoadStateLeft
        {
            get
            {
                return _systemFoupLoadStateLeft;
            }
            set
            {
                _systemFoupLoadStateLeft = value;
            }
        }

        private SYSTEM_FOUP_LOAD _systemFoupLoadStateRight;
        public SYSTEM_FOUP_LOAD SystemFoupLoadStateRight
        {
            get
            {
                return _systemFoupLoadStateRight;
            }
            set
            {
                _systemFoupLoadStateRight = value;
            }
        }

        public TOWER_STATE_INFO _TowerState;

        public bool bTowerRed;
        public bool bTowerYellow;
        public bool bTowerGreen;
        public bool bTowerBlue;
        public bool bTowerBuzzer;

        /// <summary>
        /// System reset flag
        /// </summary>
        public bool IsSystemReset = false;

        public USER_MODE UserMode = USER_MODE.USER;
        public USER_MODE _prevUserMode = USER_MODE.USER;
        public LanguageType LangSelected = LanguageType.English;
        public bool IsInitUser;

        public bool IsShuttingDownProg;
        #endregion </Properties>

        public ProcessMain(FORM_MAIN frmMain)
        {
            FormMain = frmMain;

            InitializeProperties();

            _timer = new System.Windows.Forms.Timer();
            _timer.Enabled = true;
            _timer.Interval = 100;
            _timer.Tick += Timer_Tick;
        }

        private void InitializeProperties()
        {
            SystemOperatingState = SYSTEM_OPERATION.OFFLINE;
            //SystemState = SYSTEM_STATE.STANDBY;

            IsSystemReset = false;

            IsInitUser = false;

            IsShuttingDownProg = false;
        }

        public void InitializeFormInit()
        {
            FormRecovery = new FORM_RECOVERY(this, FormMain);
            _frmInitMachine = new FORM_INIT_MACHINE(FormMain, FormRecovery, ProcInit);
        }

        public void RunFormInitialization()
        {
            //set startup position
            _frmInitMachine.StartPosition = FormStartPosition.Manual;

            //set position
            _frmInitMachine.StartPosition = FormStartPosition.CenterScreen;

            //set top most
            // later set optmost = true
            _frmInitMachine.TopMost = false;

            //start from
            _frmInitMachine.Start();

            //show form
            _frmInitMachine.ShowDialog();

            //stop form
            _frmInitMachine.Stop();

            //close
            _frmInitMachine.Close();
            _frmInitMachine = null;
        }

        public void InitializeSubProcesses()
        {
            if (ProcRecipe == null)
                ProcRecipe = new ProcessRecipe(this);

            // Init Device objects 
            if (ProcDevice == null)
                ProcDevice = new ProcessDevice(this);

            if (ProcRecovery == null)
                ProcRecovery = new ProcessRecovery(this);

            // Run Init machine
            if (ProcInit == null)
                ProcInit = new ProcessInitMachine(this);

            // Load Configuration form file
            if (ProcSetup == null)
                ProcSetup = new ProcessSetup(this);

            if (ProcJobs == null)
                ProcJobs = new ProcessJobs(this);
        }

        public void InitializeMachinePaths()
        {
            try
            {
                var strDirMachine = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_MACHINE_FOLDER;
                if (!Directory.Exists(strDirMachine))
                    Directory.CreateDirectory(strDirMachine);

                var strDirMachineConfig = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_MACHINE_FOLDER + DEF_MACHINE._FILE_SETUP_FOLDER;
                if (!Directory.Exists(strDirMachineConfig))
                    Directory.CreateDirectory(strDirMachineConfig);

                var strDirRecipe = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_MEASURE_RECIPE_FOLDER + DEF_MACHINE._FILE_NORMALRECIPE_FOLDER;
                if (!Directory.Exists(strDirRecipe))
                    Directory.CreateDirectory(strDirRecipe);
                
                var strDirData = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_DATA_FOLDER;
                if (!Directory.Exists(strDirData))
                    Directory.CreateDirectory(strDirData);

                var strDirDataBase = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_DATABASE_FOLDER;
                if (!Directory.Exists(strDirDataBase))
                    Directory.CreateDirectory(strDirDataBase);

                var strDirLog = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_LOG_FOLDER;
                if (!Directory.Exists(strDirLog))
                    Directory.CreateDirectory(strDirLog);
            }
            catch
            {
                string strMsg = string.Empty;
                strMsg = "Initialize Machine Paths Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.ERROR);
            }
        }

        public void InitializeLogForm()
        {
            var strDirLog = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_LOG_FOLDER;
            // Init Main menu
            FormLog = new FORM_LOG(FormMain, strDirLog);
        }

        public void InitializeMenuForms(Panel mainPanel)
        {
            try
            {
                FormMain.Hide();
                
                FormLogin   = new FORM_LOGIN(this);
                FormJobs    = new FORM_JOBS(this);
                FormRecipe  = new FORM_RECIPE(this);
                FormData    = new FORM_DATA(this);
                FormManual  = new FORM_MANUAL(this);
                FormSetup   = new FORM_SETUP(this);
                FormService = new FORM_SERVICE(this);

                ProcDevice.UpdateECID();

                //create menu dialog
                _dlgMenus = new object[(int)MENU_WIN_DLG.MAX];
                //set object array
                _dlgMenus[(int)MENU_WIN_DLG.JOBS]       = FormJobs;
                _dlgMenus[(int)MENU_WIN_DLG.RECIPE]     = FormRecipe;
                _dlgMenus[(int)MENU_WIN_DLG.DATA]       = FormData;
                _dlgMenus[(int)MENU_WIN_DLG.MANUAL]     = FormManual;
                _dlgMenus[(int)MENU_WIN_DLG.SETUP]      = FormSetup;
                _dlgMenus[(int)MENU_WIN_DLG.SERVICE]    = FormService;
                _dlgMenus[(int)MENU_WIN_DLG.LOG]        = FormLog;
                
                //all form add
                for (int i = 0; i < (int)MENU_WIN_DLG.MAX; i++)
                    WinFormUtils.FormShow(_dlgMenus[i], mainPanel);

                //set current window
                _currentDlg = MENU_WIN_DLG.MAX;

                //change menu
                ChangeMainMenu(MENU_WIN_DLG.JOBS);

                FormMain.Show();
            }
            catch
            {
                string strMsg = string.Empty;
                strMsg = "Initialize Menu Forms Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.ERROR);
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            MonitorTick();

            if (_systemOperatingState == SYSTEM_OPERATION.REMOTE)
                return;

            // Check Initialized machine
            if (ProcInit == null)
                return;

            if (UserMode != USER_MODE.ADMIN)
                if (!ProcInit.IsMachineInitialized)
                    return;

            if (_prevUserMode != UserMode)
                _prevUserMode = UserMode;
        }

        private void MonitorTick()
        {
            if (Win32.GetTickCount() - _countMonitorTick > TOGGLE_VIEW_DELAY)
            {
                _countMonitorTick = Win32.GetTickCount();
                _isToggleViewer = !_isToggleViewer;

                SetLampState(_TowerState);
            }
        }

        /// <summary>
        /// Change dialog menu
        /// </summary>
        /// <param name="mDlg"></param>
        public void ChangeMainMenu(MENU_WIN_DLG mDlg)
        {
            //check system state
            //if (mDlg != MENU_WIN_DLG.JOBS && mDlg != MENU_WIN_DLG.RECIPE && mDlg != MENU_WIN_DLG.SEARCH && 
            //    mDlg != MENU_WIN_DLG.LOG && SystemOperatingState == SYSTEM_OPERATION.AUTORUN)
            //{
            //    //Show error message
            //    MessageBox.Show("Autorun is running now.");
            //    return;
            //}

            Form prevform = null, form;
            IUnit pUnit = null;
            string strMsg = string.Empty;

            //check max
            if (mDlg >= MENU_WIN_DLG.MAX)
                return;

            //check current
            if (_currentDlg == mDlg)
                return;

            //check previouse
            if (_currentDlg != mDlg && _currentDlg < MENU_WIN_DLG.MAX)
            {
                pUnit = _dlgMenus[(int)_currentDlg] as IUnit;
                if (pUnit != null)
                    pUnit.Stop();

                prevform = _dlgMenus[(int)_currentDlg] as Form;
            }

            try
            {
                //create now current menu
                _currentDlg = mDlg;
                if (_currentDlg == MENU_WIN_DLG.JOBS)           _AutorunDlg = true;
                //else if (_currentDlg == MENU_WIN_DLG.RECIPE)    _AutorunDlg = true;
                //else if (_currentDlg == MENU_WIN_DLG.DATA)      _AutorunDlg = true;
                else if(_currentDlg == MENU_WIN_DLG.MANUAL)     _AutorunDlg = false;
                else if (_currentDlg == MENU_WIN_DLG.SETUP)     _AutorunDlg = false;
                else if (_currentDlg == MENU_WIN_DLG.SERVICE)   _AutorunDlg = false;
                //else if (_currentDlg == MENU_WIN_DLG.LOG)       _AutorunDlg = false;

                form = _dlgMenus[(int)_currentDlg] as Form;

                if (form == null)
                    return;

                form.Visible = true;

                pUnit = _dlgMenus[(int)_currentDlg] as IUnit;
                if (pUnit != null)
                    pUnit.Start();
                
                if (prevform != null)
                    prevform.Visible = false;

                strMsg = Enum.GetName(typeof(MENU_WIN_DLG), mDlg) + " Change Menu.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);
            }
            catch
            {
                strMsg = Enum.GetName(typeof(MENU_WIN_DLG), mDlg) + " Change Menu Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.ERROR);
            }
        }

        public MENU_WIN_DLG GetCurrentMenu()
        {
            return _currentDlg;
        }

        public RETURN_CODE CheckUserSelected()
        {
            if (IsInitUser == false)
                return RETURN_CODE._FALSE;

            return RETURN_CODE._TRUE;
        }

        public void ShowLoginForm()
        {
            //check system state
            //if (SystemOperatingState == SYSTEM_OPERATION.AUTORUN)
            //{
            //    //Show error message
            //    MessageBox.Show("Autorun is running now.");
            //    return;
            //}

            FormLogin.StartPosition = FormStartPosition.CenterScreen;
            FormLogin.Show();
            FormLogin.BringToFront();
        }

        public void SendGemError(string strErrorDescription, int nErrorCode, MSG_TYPE MsgType = MSG_TYPE.ERROR, SHOW_MSB isShowErrMsgBox = SHOW_MSB._TRUE)
        {
            if (nErrorNo != 0) return;

            nErrorNo = nErrorCode;

            if (SystemOperatingState != SYSTEM_OPERATION.OFFLINE && !ProcJobs.bGemPass)
                ProcDevice.Gem.GEMSetAlarm(1, nErrorCode);

            WriteLog(strErrorDescription, TYPE.AUTO, MsgType, isShowErrMsgBox);

            if (SystemOperatingState != SYSTEM_OPERATION.OFFLINE && !ProcJobs.bGemPass)
                ProcDevice.Gem.GEMSetAlarm(0, nErrorCode);

            nErrorNo = 0;

            if (ProcJobs._doAbortAutorunThr) ProcJobs._doAbortAutorunThr = false;
        }

        public void SetLampState(TOWER_STATE_INFO TowerStateInfo)
        {
            switch (TowerStateInfo.Main_State)
            {
                case SYSTEM_STATE_MAIN.INITIALIZE:
                    ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BUZZER, AXT_BOOLEAN.FALSE);
                    ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_RED, AXT_BOOLEAN.FALSE);
                    bTowerBuzzer = false;
                    bTowerRed = false;
                    if (_isToggleViewer)
                    {
                        ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BLUE, AXT_BOOLEAN.TRUE);
                        ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_YELLOW, AXT_BOOLEAN.TRUE);
                        ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_GREEN, AXT_BOOLEAN.TRUE);
                        bTowerBlue = true;
                        bTowerYellow = true;
                        bTowerGreen = true;
                    }
                    else
                    {
                        ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BLUE, AXT_BOOLEAN.FALSE);
                        ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_YELLOW, AXT_BOOLEAN.FALSE);
                        ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_GREEN, AXT_BOOLEAN.FALSE);
                        bTowerBlue = false;
                        bTowerYellow = false;
                        bTowerGreen = false;
                    }
                    break;
                case SYSTEM_STATE_MAIN.PRE_RUN:
                case SYSTEM_STATE_MAIN.PRE_STOP:
                    ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BUZZER, AXT_BOOLEAN.FALSE);
                    ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_RED, AXT_BOOLEAN.FALSE);
                    ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BLUE, AXT_BOOLEAN.FALSE);
                    bTowerBuzzer = false;
                    bTowerRed = false;
                    bTowerBlue = false;
                    if (_isToggleViewer)
                    {
                        ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BLUE, AXT_BOOLEAN.TRUE);
                        ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_YELLOW, AXT_BOOLEAN.TRUE);
                        ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_GREEN, AXT_BOOLEAN.TRUE);
                        bTowerBlue = true;
                        bTowerYellow = true;
                        bTowerGreen = true;
                    }
                    else
                    {
                        ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BLUE, AXT_BOOLEAN.FALSE);
                        ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_YELLOW, AXT_BOOLEAN.FALSE);
                        ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_GREEN, AXT_BOOLEAN.FALSE);
                        bTowerBlue = false;
                        bTowerYellow = false;
                        bTowerGreen = false;
                    }
                    break;
                case SYSTEM_STATE_MAIN.CST_FINISH:
                    ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BUZZER, AXT_BOOLEAN.TRUE);
                    ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_RED, AXT_BOOLEAN.FALSE);
                    bTowerBuzzer = true;
                    bTowerRed = false;
                    if (_isToggleViewer)
                    {
                        ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_YELLOW, AXT_BOOLEAN.TRUE);
                        ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_GREEN, AXT_BOOLEAN.TRUE);
                        ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BLUE, AXT_BOOLEAN.TRUE);
                        bTowerYellow = true;
                        bTowerGreen = true;
                        bTowerBlue = true;
                    }
                    else
                    {
                        ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_YELLOW, AXT_BOOLEAN.FALSE);
                        ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_GREEN, AXT_BOOLEAN.FALSE);
                        ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BLUE, AXT_BOOLEAN.FALSE);
                        bTowerYellow = false;
                        bTowerGreen = false;
                        bTowerBlue = false;
                    }
                    break;
                case SYSTEM_STATE_MAIN.NONE:
                    switch (TowerStateInfo.Blue_State)
                    {
                        case SYSTEM_STATE_BLUE.LOCAL:
                            if (_isToggleViewer)
                            {
                                ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BLUE, AXT_BOOLEAN.TRUE);
                                bTowerBlue = true;
                            }
                            else
                            {
                                ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BLUE, AXT_BOOLEAN.FALSE);
                                bTowerBlue = false;
                            }
                            break;
                        case SYSTEM_STATE_BLUE.REMOTE:
                            ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BLUE, AXT_BOOLEAN.TRUE);
                            bTowerBlue = true;
                            break;
                        case SYSTEM_STATE_BLUE.OFFLINE:
                            ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BLUE, AXT_BOOLEAN.FALSE);
                            bTowerBlue = false;
                            break;
                    }

                    switch (TowerStateInfo.Green_State)     // Green 셋팅
                    {
                        case SYSTEM_STATE_GREEN.RUN:
                            ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_GREEN, AXT_BOOLEAN.TRUE);
                            bTowerGreen = true;
                            break;
                        case SYSTEM_STATE_GREEN.STOP:
                            if (_isToggleViewer)
                            {
                                ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_GREEN, AXT_BOOLEAN.TRUE);
                                bTowerGreen = true;
                            }
                            else
                            {
                                ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_GREEN, AXT_BOOLEAN.FALSE);
                                bTowerGreen = false;
                            }
                            break;
                    }
                    
                    switch (TowerStateInfo.Yellow_State)    // Yellow 셋팅
                    {
                        case SYSTEM_STATE_YELLOW.FOUP_NO:
                            ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_YELLOW, AXT_BOOLEAN.FALSE);
                            bTowerYellow = false;
                            break;

                        case SYSTEM_STATE_YELLOW.FOUP_IN:
                            if (_isToggleViewer)
                            {
                                ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_YELLOW, AXT_BOOLEAN.TRUE);
                                bTowerYellow = true;
                            }
                            else
                            {
                                ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_YELLOW, AXT_BOOLEAN.FALSE);
                                bTowerYellow = false;
                            }
                            break;
                    }

                    switch(TowerStateInfo.Red_State)        // Red / Buzzer 셋팅
                    {
                        case SYSTEM_STATE_RED.NONE:
                            ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_RED, AXT_BOOLEAN.FALSE);
                            break;
                        case SYSTEM_STATE_RED.WARNING:
                            ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BUZZER, AXT_BOOLEAN.FALSE);
                            bTowerBuzzer = false;

                            if (_isToggleViewer)
                            {
                                ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_RED, AXT_BOOLEAN.TRUE);
                                bTowerRed = true;
                            }
                            else
                            {
                                ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_RED, AXT_BOOLEAN.FALSE);
                                bTowerRed = false;
                            }
                            break;

                        case SYSTEM_STATE_RED.ERROR:
                            if (ProcDevice.BuzzerOff == true)
                            {
                                ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BUZZER, AXT_BOOLEAN.FALSE);
                                bTowerBuzzer = false;
                            }
                            else
                            {
                                ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BUZZER, AXT_BOOLEAN.TRUE);
                                bTowerBuzzer = true;
                            }

                            if (_isToggleViewer)
                            {
                                ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_RED, AXT_BOOLEAN.TRUE);
                                bTowerRed = true;
                            }
                            else
                            {
                                ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_RED, AXT_BOOLEAN.FALSE);
                                bTowerRed = false;
                            }
                            break;
                    }
                    break;
            }
        }
    }
}
