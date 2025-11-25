using System.Drawing;
using System.Threading;
using System.Windows.Forms;

using uMass_ST.Forms;
using uMass_ST.Definitions;
using uMass_ST.Libraries;
using uMass_ST.Utilities;
using uMass_ST.Libraries.HirataLoadPort;

using static uMass_ST.Utilities.Log;
using static uMass_ST.Definitions.RETURN_CODE;

namespace uMass_ST.Processes
{
    public class ProcessInitMachine
    {
        #region <Defines>
        /// <summary>
        /// Init Sequence
        /// </summary>
        private enum INIT_SEQUENCE : int
        {
            N00_Ready = 0,
            N00_Ready_Completed,
            N00_Ready_Failed,

            N10_Open_Devices = 10,
            N10_Open_Devices_Completed,
            N10_Open_Devices_Failed,

            N20_Reset_Devices = 20,
            N20_Reset_Devices_Completed,
            N20_Reset_Devices_Failed,

            N30_Init_IO = 30,
            N30_Init_IO_Completed,
            N30_Init_IO_Failed,

            N40_Init_Robot_Modules = 40,
            N40_Init_Robot_Modules_Completed,
            N40_Init_Robot_Modules_Failed,

            N50_Init_Loadport_Modules = 50,
            N50_Init_Loadport_Modules_Completed,
            N50_Init_Loadport_Modules_Failed,

            N60_Init_Motion_Modules = 60,
            N60_Init_Motion_Modules_Completed,
            N60_Init_Motion_Modules_Failed,

            N70_Set_Robot_Speed = 70,
            N70_Set_Robot_Speed_Completed,
            N70_Set_Robot_Speed_Failed,

            N80_Init_Device_Modules_Status_Data = 80,
            N80_Init_Device_Modules_Status_Data_Completed,
            N80_Init_Device_Modules_Status_Data_Failed,

            N90_Init_Complete = 90,
            N99_Init_Error = 99,
            Nxx_Max,
        }
        #endregion </Defines>

        private ProcessMain _procMain;
        private ProcessDevice _procDevice;
        private FORM_INIT_MACHINE _frmInit; // To display status in Form

        private Thread _threadInit;
        private bool _isStopInitThr;
        private INIT_SEQUENCE _currInitState;

        private string _strInitMsg;
        private string[] _strMsgs;

        public bool IsError;
        public bool IsMachineInitialized;

        public ProcessInitMachine(ProcessMain procMain)
        {
            _procMain = procMain;
            _procDevice = _procMain.ProcDevice;

            InitializeProperties();
            InitializeMessages();

            IsError = _procDevice.IsError;
        }

        private void InitializeProperties()
        {
            _currInitState = INIT_SEQUENCE.N00_Ready;
            IsMachineInitialized = false;
            _strInitMsg = string.Empty;

            _isStopInitThr = true;

            IsError = false;
        }

        public void AssignInitFormInstance(FORM_INIT_MACHINE formInit)
        {
            _frmInit = formInit;
            _procDevice.LoadConfigsFromFile();
        }

        private void InitializeMessages()
        {
            _strMsgs = new string[(int)INIT_SEQUENCE.Nxx_Max];

            _strMsgs[(int)INIT_SEQUENCE.N00_Ready] = "Initializing robot object....";
            _strMsgs[(int)INIT_SEQUENCE.N00_Ready_Completed] = "Init robot object completed.";
            _strMsgs[(int)INIT_SEQUENCE.N00_Ready_Failed] = "Initialize oobject is failed.";

            _strMsgs[(int)INIT_SEQUENCE.N10_Open_Devices] = "Opening devices ....";
            _strMsgs[(int)INIT_SEQUENCE.N10_Open_Devices_Completed] = "Opening devices is completed.";
            _strMsgs[(int)INIT_SEQUENCE.N10_Open_Devices_Failed] = "Opening devices is failed.";

            _strMsgs[(int)INIT_SEQUENCE.N20_Reset_Devices] = "Reseting Devices ....";
            _strMsgs[(int)INIT_SEQUENCE.N20_Reset_Devices_Completed] = "Reseting Devices is completed.";
            _strMsgs[(int)INIT_SEQUENCE.N20_Reset_Devices_Failed] = "Reseting Devices is failed.";

            _strMsgs[(int)INIT_SEQUENCE.N30_Init_IO] = "Initializing IO ....";
            _strMsgs[(int)INIT_SEQUENCE.N30_Init_IO_Completed] = "Initializing IO is completed.";
            _strMsgs[(int)INIT_SEQUENCE.N30_Init_IO_Failed] = "Initializing IO is failed.";

            _strMsgs[(int)INIT_SEQUENCE.N40_Init_Robot_Modules] = "Initializing Robot Modules ....";
            _strMsgs[(int)INIT_SEQUENCE.N40_Init_Robot_Modules_Completed] = "Initializing Robot Modules is completed.";
            _strMsgs[(int)INIT_SEQUENCE.N40_Init_Robot_Modules_Failed] = "Initializing Robot Modules is failed.";

            _strMsgs[(int)INIT_SEQUENCE.N50_Init_Loadport_Modules] = "Initializing Loadport Modules ....";
            _strMsgs[(int)INIT_SEQUENCE.N50_Init_Loadport_Modules_Completed] = "Initializing Loadport Modules is completed.";
            _strMsgs[(int)INIT_SEQUENCE.N50_Init_Loadport_Modules_Failed] = "Initializing Loadport Modules is failed.";

            _strMsgs[(int)INIT_SEQUENCE.N60_Init_Motion_Modules] = "Initializing Motion Modules ....";
            _strMsgs[(int)INIT_SEQUENCE.N60_Init_Motion_Modules_Completed] = "Initializing Motion Modules is completed.";
            _strMsgs[(int)INIT_SEQUENCE.N60_Init_Motion_Modules_Failed] = "Initializing Motion Modules is failed.";

            _strMsgs[(int)INIT_SEQUENCE.N70_Set_Robot_Speed] = "Set Robot Speed ....";
            _strMsgs[(int)INIT_SEQUENCE.N70_Set_Robot_Speed_Completed] = "Set Robot Speed is completed.";
            _strMsgs[(int)INIT_SEQUENCE.N70_Set_Robot_Speed_Failed] = "Set Robot Speed is failed.";

            _strMsgs[(int)INIT_SEQUENCE.N80_Init_Device_Modules_Status_Data] = "Initializing Status ....";
            _strMsgs[(int)INIT_SEQUENCE.N80_Init_Device_Modules_Status_Data_Completed] = "Initialize Status is completed.";
            _strMsgs[(int)INIT_SEQUENCE.N80_Init_Device_Modules_Status_Data_Failed] = "Initialize Status is failed.";

            _strMsgs[(int)INIT_SEQUENCE.N90_Init_Complete] = "Init Machine Process is completed.";
            _strMsgs[(int)INIT_SEQUENCE.N99_Init_Error] = "Init Machine Process is failed";
        }

        private void WriteSeqMsg(INIT_SEQUENCE initState, IS_ERROR isErr)
        {
            if (isErr == IS_ERROR.TRUE)
            {
                WriteLog(_strMsgs[(int)initState], TYPE.SYSTEM,  MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                _frmInit.SetRunTimeMsg(_strMsgs[(int)initState], Color.Red);
            }
            else
            {
                WriteLog(_strMsgs[(int)initState], TYPE.SYSTEM, MSG_TYPE.WORK);
                _frmInit.SetRunTimeMsg(_strMsgs[(int)initState], Color.Silver);
            }
        }

        private void WriteSeqMsg(string strMsg, IS_ERROR isErr)
        {
            if (isErr == IS_ERROR.TRUE)
            {
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                _frmInit.SetRunTimeMsg(strMsg, Color.Red);
            }
            else
            {
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WORK);
                _frmInit.SetRunTimeMsg(strMsg, Color.Silver);
            }
        }

        public void StartRunInitializeMachine()
        {
            _threadInit = new Thread(new ThreadStart(ThreadInitJob));
            _threadInit.Start();
            _threadInit.Name = "Init Thread";
            Thread.Sleep(100);

            var uiTick = Win32.GetTickCount();
            var TIME_OUT_SEND = 300000; // 300sec =  min 

            while (true)
            {
                if(Win32.GetTickCount() - uiTick > TIME_OUT_SEND)
                {
                    //set time out flag
                    var strMsg = "Timeout of Initialization Machine. Please restart machine!";
                    _frmInit.SetRunTimeMsg(strMsg, Color.Red);
                    WriteSeqMsg(strMsg, IS_ERROR.TRUE);
                    _currInitState = INIT_SEQUENCE.N99_Init_Error;
                    IsMachineInitialized = false;
                }

                if (_currInitState == INIT_SEQUENCE.N90_Init_Complete)
                {
                    IsMachineInitialized = true;
                    break;
                }

                if (_currInitState == INIT_SEQUENCE.N99_Init_Error)
                {
                    IsMachineInitialized = false;
                    break;
                }

                Thread.Sleep(10);
                Application.DoEvents();
            }
        }

        private void ThreadInitJob()
        {
            var strMsg = string.Empty;
            _isStopInitThr = false;

            while (!_isStopInitThr)
            {
                Thread.Sleep(100);
                WriteSeqMsg(_currInitState, IS_ERROR.FALSE);

                switch (_currInitState)
                {
                    case INIT_SEQUENCE.N00_Ready:
                        if (_procDevice.IsInitializedObjects)
                        {
                            WriteSeqMsg(INIT_SEQUENCE.N00_Ready_Completed, IS_ERROR.FALSE);
                            _currInitState = INIT_SEQUENCE.N10_Open_Devices;
                        }
                        else
                        {
                            WriteSeqMsg(INIT_SEQUENCE.N00_Ready_Failed, IS_ERROR.TRUE);
                            _currInitState = INIT_SEQUENCE.N99_Init_Error;
                        }
                        break;

                    case INIT_SEQUENCE.N10_Open_Devices:
                        strMsg = _procDevice.OpenDeviceModules();
                        if (strMsg == string.Empty)
                        {
                            WriteSeqMsg(INIT_SEQUENCE.N10_Open_Devices_Completed, IS_ERROR.FALSE);
                            _currInitState = INIT_SEQUENCE.N20_Reset_Devices;
                        }
                        else
                        {
                            WriteSeqMsg(strMsg, IS_ERROR.TRUE);
                            WriteSeqMsg(INIT_SEQUENCE.N10_Open_Devices_Failed, IS_ERROR.TRUE);
                            _currInitState = INIT_SEQUENCE.N99_Init_Error;
                        }
                        break;

                    case INIT_SEQUENCE.N20_Reset_Devices:
                        strMsg = _procDevice.ResetDeviceModules();
                        if (strMsg == string.Empty)
                        {
                            _procMain.nErrorNo = 0;
                            _procDevice.ClsError();
                            WriteSeqMsg(INIT_SEQUENCE.N20_Reset_Devices_Completed, IS_ERROR.FALSE);
                            _currInitState = INIT_SEQUENCE.N30_Init_IO;
                            Thread.Sleep(500);
                        }
                        else
                        {
                            strMsg = _procDevice.ErrorDescription;
                            WriteSeqMsg(strMsg, IS_ERROR.TRUE);
                            WriteSeqMsg(INIT_SEQUENCE.N20_Reset_Devices_Failed, IS_ERROR.TRUE);
                            _currInitState = INIT_SEQUENCE.N99_Init_Error;
                        }
                        break;

                    case INIT_SEQUENCE.N30_Init_IO:
                        if (_procDevice.InitializeIO())
                        {
                            WriteSeqMsg(INIT_SEQUENCE.N30_Init_IO_Completed, IS_ERROR.FALSE);
                            _currInitState = INIT_SEQUENCE.N40_Init_Robot_Modules;
                            Thread.Sleep(500);
                            
                            _procDevice.InitThreadUpdate();
                            //_procDevice.InitializeGem();
                        }
                        else
                        {
                            WriteSeqMsg(INIT_SEQUENCE.N30_Init_IO_Failed, IS_ERROR.TRUE);
                            _currInitState = INIT_SEQUENCE.N99_Init_Error;
                        }
                        break;

                    case INIT_SEQUENCE.N40_Init_Robot_Modules:
                        _procMain._TowerState.Blue_State = SYSTEM_STATE_BLUE.LOCAL;
                        if (_procMain.ProcJobs.bDryRun)
                        {
                            _procDevice.InitializeDevice();
                            _currInitState = INIT_SEQUENCE.N80_Init_Device_Modules_Status_Data;
                        }
                        else
                        {
                            //Initialize Index robot
                            if (_procDevice.InitializeRobotArm() == _TRUE)
                            {
                                WriteSeqMsg(INIT_SEQUENCE.N40_Init_Robot_Modules_Completed, IS_ERROR.FALSE);
                                _currInitState = INIT_SEQUENCE.N50_Init_Loadport_Modules;
                            }
                            else
                            {
                                strMsg = _procDevice.ErrorDescription;
                                WriteSeqMsg(strMsg, IS_ERROR.TRUE);
                                WriteSeqMsg(INIT_SEQUENCE.N40_Init_Robot_Modules_Failed, IS_ERROR.TRUE);
                                _currInitState = INIT_SEQUENCE.N99_Init_Error;
                            }
                        }
                        break;

                    case INIT_SEQUENCE.N50_Init_Loadport_Modules:
                        //Initialize loadport
                        var retInitLpm = _procDevice.InitializeLoadPorts();
                        if (retInitLpm == DEVICE_MODULE_ID.NONE)
                        {
                            WriteSeqMsg(INIT_SEQUENCE.N50_Init_Loadport_Modules_Completed, IS_ERROR.FALSE);
                            _currInitState = INIT_SEQUENCE.N60_Init_Motion_Modules;
                        }
                        else
                        {
                            strMsg = _procDevice.ErrorDescription;
                            WriteSeqMsg(strMsg, IS_ERROR.TRUE);
                            WriteSeqMsg(INIT_SEQUENCE.N50_Init_Loadport_Modules_Failed, IS_ERROR.TRUE);
                            _currInitState = INIT_SEQUENCE.N99_Init_Error;
                        }
                        break;

                    case INIT_SEQUENCE.N60_Init_Motion_Modules:
                        //Servo Home
                        strMsg = _procDevice.InitializeMotion();
                        if (strMsg == string.Empty)
                        {
                            WriteSeqMsg(INIT_SEQUENCE.N60_Init_Motion_Modules_Completed, IS_ERROR.FALSE);
                            _currInitState = INIT_SEQUENCE.N70_Set_Robot_Speed;
                        }
                        else
                        {
                            strMsg = _procDevice.ErrorDescription;
                            WriteSeqMsg(strMsg, IS_ERROR.TRUE);
                            WriteSeqMsg(INIT_SEQUENCE.N60_Init_Motion_Modules_Failed, IS_ERROR.TRUE);
                            _currInitState = INIT_SEQUENCE.N99_Init_Error;
                        }
                        break;

                    case INIT_SEQUENCE.N70_Set_Robot_Speed:
                        var machineConfig = _procMain.ProcSetup.GetMachineConfig();
                        if (_procDevice.SetSpeed((int)machineConfig.MoveSpeed, (int)machineConfig.AwcSpeed) == RETURN_CODE._TRUE)
                        {
                            WriteSeqMsg(INIT_SEQUENCE.N70_Set_Robot_Speed_Completed, IS_ERROR.FALSE);
                            _currInitState = INIT_SEQUENCE.N80_Init_Device_Modules_Status_Data;
                        }
                        else
                        {
                            WriteSeqMsg(_procDevice.ErrorDescription, IS_ERROR.TRUE);
                            WriteSeqMsg(INIT_SEQUENCE.N70_Set_Robot_Speed_Failed, IS_ERROR.TRUE);
                            _currInitState = INIT_SEQUENCE.N99_Init_Error;
                        }
                        break;

                    case INIT_SEQUENCE.N80_Init_Device_Modules_Status_Data:
                        strMsg = _procDevice.InitDeviceModuleStatus();
                        if (strMsg == string.Empty)
                        {
                            WriteSeqMsg(INIT_SEQUENCE.N80_Init_Device_Modules_Status_Data_Completed, IS_ERROR.FALSE);
                            _currInitState = INIT_SEQUENCE.N90_Init_Complete;
                        }
                        else
                        {
                            WriteSeqMsg(strMsg, IS_ERROR.TRUE);
                            WriteSeqMsg(INIT_SEQUENCE.N80_Init_Device_Modules_Status_Data_Failed, IS_ERROR.TRUE);
                            _currInitState = INIT_SEQUENCE.N99_Init_Error;
                        }
                        break;

                    case INIT_SEQUENCE.N90_Init_Complete:
                        _procDevice.Gem.PJDelAllJobInfo();
                        _procDevice.Gem.CJDelAllJobInfo();
                        _procDevice.Gem.CMSDeleteAllCarrierInfo();
                        _procDevice.Gem.STSDeleteAllSubstrateInfo();
                        _procDevice.Gem.SendS6F11_EQUIPMENT_PROCESS_STATE_CHANGED_INIT_TO_IDLE();  

                        if (_procDevice.LoadPortLeft.IsDeviceOpened)
                        {
                            _procDevice.DoLpmLedOnOff(LOADPORT_ID.LEFT, LDP_ACT.Auto, LDP_LED_ONOFF.Off);
                            _procDevice.DoLpmLedOnOff(LOADPORT_ID.LEFT, LDP_ACT.Manual, LDP_LED_ONOFF.On);
                        }

                        if (_procDevice.LoadPortRight.IsDeviceOpened)
                        {
                            _procDevice.DoLpmLedOnOff(LOADPORT_ID.RIGHT, LDP_ACT.Auto, LDP_LED_ONOFF.Off);
                            _procDevice.DoLpmLedOnOff(LOADPORT_ID.RIGHT, LDP_ACT.Manual, LDP_LED_ONOFF.On);
                        }
                        WriteSeqMsg(INIT_SEQUENCE.N90_Init_Complete, IS_ERROR.FALSE);
                        //if (_frmInit.testc != false) { _procMain.FormManual.BtnMlcCalibration_Click(null, null); }
                        

                        _isStopInitThr = true;
                        break;

                    case INIT_SEQUENCE.N99_Init_Error:
                        _isStopInitThr = true;
                        break;

                    case INIT_SEQUENCE.Nxx_Max:
                        _isStopInitThr = true;
                        break;
                }
            }
        }

        /// <summary>
        /// Init. stop funtion
        /// </summary>
        public void StopInitializeMachine()
        {
            _isStopInitThr = true;
            Thread.Sleep(10);

            try
            {
                //check thread
                if (_threadInit != null)
                    //stop old thread
                    _threadInit.Abort();
            }
            catch { }

            //clear resource
            _threadInit = null;
            //clear run flag

            //clear init. state
            _currInitState = INIT_SEQUENCE.N99_Init_Error;

            //set init. flag
            IsMachineInitialized = false;
        }
    }
}
