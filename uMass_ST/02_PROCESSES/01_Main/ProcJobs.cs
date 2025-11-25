using System;
using System.Threading;
using System.Diagnostics;

using uMass_ST.Definitions;
using uMass_ST.Libraries;
using uMass_ST.Utilities;
using uMass_ST.Forms;

using static uMass_ST.Utilities.Log;
using static uMass_ST.Definitions.RETURN_CODE;

namespace uMass_ST.Processes
{
    #region <Defines>
    /// <summary>
    /// Struct definition for Displaing status of the main system (From DIO)
    /// </summary>
    public struct SystemPartStatus
    {
        public bool Reset;
        public bool EMG_Left;
        public bool EMG_Right;
        public bool By_Pass;
        public bool Light_Curtain_1;
        public bool Light_Curtain_2;
        public bool Door_Safety;        
        public bool Smog;
        public bool Panel_Temp;
        public bool Air;
        public bool Vacuum;
        public bool N2;
        public bool Door1_Open;
        public bool Door2_Open;
        public bool Door3_Open;
        public bool Ionizer1_Run;
        public bool Ionizer2_Run;
    }

    /// <summary>
    /// Struct definition for Displaing status of the PIO Input (From DIO)
    /// </summary>
    public struct InputPIOStatus
    {
        public bool PIO01_Valid;
        public bool PIO01_CS_0;
        public bool PIO01_CS_1;
        public bool PIO01_Am_AVBL;
        public bool PIO01_TR_REQ;
        public bool PIO01_Busy;
        public bool PIO01_Compt;
        public bool PIO01_Cont;
        public bool PIO02_Valid;
        public bool PIO02_CS_0;
        public bool PIO02_CS_1;
        public bool PIO02_Am_AVBL;
        public bool PIO02_TR_REQ;
        public bool PIO02_Busy;
        public bool PIO02_Compt;
        public bool PIO02_Cont;
    }

    /// <summary>
    /// Struct definition for Displaing status of the PIO Output (From DIO)
    /// </summary>
    public struct OutputPIOStatus
    {
        public bool PIO01_L_REQ;
        public bool PIO01_U_REQ;
        public bool PIO01_VA;
        public bool PIO01_Ready;
        public bool PIO01_VS_0;
        public bool PIO01_VS_1;
        public bool PIO01_HO_Avaiable;
        public bool PIO01_ES;
        public bool PIO02_L_REQ;
        public bool PIO02_U_REQ;
        public bool PIO02_VA;
        public bool PIO02_Ready;
        public bool PIO02_VS_0;
        public bool PIO02_VS_1;
        public bool PIO02_HO_Avaiable;
        public bool PIO02_ES;
    }

    /// <summary>
    /// Define status of Another modules
    /// </summary>
    public enum RUNNING_STATUS : int
    {
        IDLE,
        RUNNING,
        ERROR
    }

    public struct DRYRUN_OPTS
    {
        public bool EnableDryrun;
        public bool NoMapping;
        public bool NoAlignment;
        public bool NoWafer;
        public bool NoCheckDouble;
        public void Init()
        {
            EnableDryrun = false;
            NoMapping = false;
            NoAlignment = false;
            NoWafer = false;
            NoCheckDouble = false;
        }
    }
    
    public enum AUTORUN_MAIN_SEQ : int
    {
        N000_STANDBY = 0,
        N001_START_AUTO,

        N010_CHECK_MODULES_READY = 10,
        N010_CHECK_MODULES_READY_COMPLETED,
        N010_CHECK_MODULES_READY_FAILED,
        
        // Done autorun sequence
        N900_AUTORUN_COMPLETED = 900,
        N990_AUTORUN_FAILED = 990,

        Nxx_MAX,
    }
    
    #endregion </Defines>

    public class ProcessJobs
    {
        #region <Defines>
        public static string[] AUTORUN_SEQ_MSGS = new string[(int)AUTORUN_MAIN_SEQ.Nxx_MAX];

        #endregion <Defines>

        #region <Properties>
        private ProcessMain _procMain;
        private ProcessDevice _procDevice;

        private Thread _thrAutorunProcess = null;
        public bool _doAbortAutorunThr;
        public bool _doFinishAutorunThr;
        public bool _doStopAutorunThr;
        private bool _doPauseThread;
        public bool _isAutoRunning;
        public bool _isLocalChecked;
        public bool _isLeftManualChecked;
        public bool _isRightManualChecked;

        public bool _isReadOnly;

        private bool[] _isLoadedLpmModules;
        public string strLeftCarrierID;
        public string strRightCarrierID;
        
        public string Left_PIOAndClamp_StartTime = string.Empty;
        public string Right_PIOAndClamp_StartTime = string.Empty;

        private POPUP_MESSAGE_BOX PopupMsg;

        private Stopwatch swCycleTime = new Stopwatch();

        public LoadPortSequence _procLoadport;
        public ArmSequence _procArm;
        public MeasurementSequence _procMeasurement;

        #region <DryRun>
        public bool bDryRun;
        public bool bGemPass = false;

        public bool LeftFoupOn;
        public bool RightFoupOn;

        public bool LeftFoupLoading;
        public bool RightFoupLoading;

        #endregion </DryRun>

        #endregion </Properties>

        public ProcessJobs(ProcessMain procMain)
        {
            _procMain = procMain;
            _procDevice = procMain.ProcDevice;

            InitalizeProperties();

            InitializeMessages();
        }

        private void InitalizeProperties()
        {
            PopupMsg = new POPUP_MESSAGE_BOX();

            _doAbortAutorunThr = false;
            _doStopAutorunThr = false;
            _doPauseThread = false;
            _isAutoRunning = false;
            
            _isLoadedLpmModules = new bool[(int)LOADPORT_ID.MAX];

            _procLoadport = new LoadPortSequence(_procMain);
            _procArm = new ArmSequence(_procMain);
            _procMeasurement = new MeasurementSequence(_procMain);
        }

        private void InitializeMessages()
        {
            // TODO Init autorun message
            AUTORUN_SEQ_MSGS = new string[(int)AUTORUN_MAIN_SEQ.Nxx_MAX];

            AUTORUN_SEQ_MSGS[(int)AUTORUN_MAIN_SEQ.N000_STANDBY] = "Initializing robot object....";
            AUTORUN_SEQ_MSGS[(int)AUTORUN_MAIN_SEQ.N001_START_AUTO] = "Starting autorun sequence.";
            AUTORUN_SEQ_MSGS[(int)AUTORUN_MAIN_SEQ.N010_CHECK_MODULES_READY] = "Loading machine setting...";
            AUTORUN_SEQ_MSGS[(int)AUTORUN_MAIN_SEQ.N010_CHECK_MODULES_READY_COMPLETED] = "Load machine setting completed.";
            AUTORUN_SEQ_MSGS[(int)AUTORUN_MAIN_SEQ.N010_CHECK_MODULES_READY_FAILED] = "Load machine setting completed.";

            AUTORUN_SEQ_MSGS[(int)AUTORUN_MAIN_SEQ.N000_STANDBY] = "";
            AUTORUN_SEQ_MSGS[(int)AUTORUN_MAIN_SEQ.N001_START_AUTO] = "";
            AUTORUN_SEQ_MSGS[(int)AUTORUN_MAIN_SEQ.N010_CHECK_MODULES_READY] = "";
            AUTORUN_SEQ_MSGS[(int)AUTORUN_MAIN_SEQ.N010_CHECK_MODULES_READY_COMPLETED] = "";
            AUTORUN_SEQ_MSGS[(int)AUTORUN_MAIN_SEQ.N010_CHECK_MODULES_READY_FAILED] = "";
        }

        #region <Get Status of Modules>
        /// <summary>
        /// Get Main system status
        /// </summary>
        /// <param name="statusID"></param>
        /// <returns></returns>
        public SystemPartStatus GetMainSystemRunStatus()
        {
            var systemStt = new SystemPartStatus();

            systemStt.Reset                 = _procDevice.DioStates.D100_DI_Reset_SW;
            systemStt.EMG_Left              = _procDevice.DioStates.D101_DI_EMG_Left_SW;
            systemStt.EMG_Right             = _procDevice.DioStates.D102_DI_EMG_Right_SW;
            systemStt.By_Pass               = _procDevice.DioStates.D105_DI_By_Pass_SW;
            systemStt.Light_Curtain_1       = _procDevice.DioStates.D106_DI_Light_Curtain_Sensing_On_1;
            systemStt.Light_Curtain_2       = _procDevice.DioStates.D107_DI_Light_Curtain_Sensing_On_2;
            systemStt.Door_Safety           = _procDevice.DioStates.D108_DI_Door_Safety_On;            
            systemStt.Smog                  = _procDevice.DioStates.D111_DI_Smog_Sensor_On;
            systemStt.Panel_Temp            = _procDevice.DioStates.D112_DI_Panel_Inner_Temp_Alarm;
            systemStt.Air                   = _procDevice.DioStates.D113_DI_Main_Air_Alarm;
            systemStt.Vacuum                = _procDevice.DioStates.D114_DI_Main_Vacuum_Air_Alarm;
            systemStt.N2                    = _procDevice.DioStates.D115_DI_Main_N2_Alarm;
            systemStt.Door1_Open            = _procDevice.DioStates.D403_DI_Door1_Open_SW;
            systemStt.Door2_Open            = _procDevice.DioStates.D404_DI_Door2_Open_SW;
            systemStt.Door3_Open            = _procDevice.DioStates.D405_DI_Door3_Open_SW;
            systemStt.Ionizer1_Run          = _procDevice.DioStates.D306_DI_IONIZER1_RUN_STATE;
            systemStt.Ionizer2_Run          = _procDevice.DioStates.D308_DI_IONIZER2_RUN_STATE;

            return systemStt;
        }

        /// <summary>
        /// Get PIO Input status
        /// </summary>
        /// <param name="statusID"></param>
        /// <returns></returns>
        public InputPIOStatus GetInputPIOStatus()
        {
            var inputPIOStt = new InputPIOStatus();

            inputPIOStt.PIO01_Valid = _procDevice.DioStates.D200_DI_PIO1_Valid;
            inputPIOStt.PIO01_CS_0 = _procDevice.DioStates.D201_DI_PIO1_CS0;
            inputPIOStt.PIO01_CS_1 = _procDevice.DioStates.D202_DI_PIO1_CS1;
            inputPIOStt.PIO01_Am_AVBL = _procDevice.DioStates.D203_DI_PIO1_Am_AVBL;
            inputPIOStt.PIO01_TR_REQ = _procDevice.DioStates.D204_DI_PIO1_TR_REQ;
            inputPIOStt.PIO01_Busy = _procDevice.DioStates.D205_DI_PIO1_Busy;
            inputPIOStt.PIO01_Compt = _procDevice.DioStates.D206_DI_PIO1_Compt;
            inputPIOStt.PIO01_Cont = _procDevice.DioStates.D207_DI_PIO1_Cont;

            inputPIOStt.PIO02_Valid = _procDevice.DioStates.D208_DI_PIO2_Valid;
            inputPIOStt.PIO02_CS_0 = _procDevice.DioStates.D209_DI_PIO2_CS0;
            inputPIOStt.PIO02_CS_1 = _procDevice.DioStates.D210_DI_PIO2_CS1;
            inputPIOStt.PIO02_Am_AVBL = _procDevice.DioStates.D211_DI_PIO2_Am_AVBL;
            inputPIOStt.PIO02_TR_REQ = _procDevice.DioStates.D212_DI_PIO2_TR_REQ;
            inputPIOStt.PIO02_Busy = _procDevice.DioStates.D213_DI_PIO2_Busy;
            inputPIOStt.PIO02_Compt = _procDevice.DioStates.D214_DI_PIO2_Compt;
            inputPIOStt.PIO02_Cont = _procDevice.DioStates.D215_DI_PIO2_Cont;

            return inputPIOStt;
        }

        /// <summary>
        /// Get PIO Output status
        /// </summary>
        /// <param name="statusID"></param>
        /// <returns></returns>
        public OutputPIOStatus GetOutputPIOStatus()
        {
            var outputPIOStt = new OutputPIOStatus();

            outputPIOStt.PIO01_L_REQ = _procDevice.DioStates.D1400_DO_PIO1_L_REQ;
            outputPIOStt.PIO01_U_REQ = _procDevice.DioStates.D1401_DO_PIO1_U_REQ;
            outputPIOStt.PIO01_VA = _procDevice.DioStates.D1402_DO_PIO1_VA;
            outputPIOStt.PIO01_Ready = _procDevice.DioStates.D1403_DO_PIO1_Ready;
            outputPIOStt.PIO01_VS_0 = _procDevice.DioStates.D1404_DO_PIO1_VS_0;
            outputPIOStt.PIO01_VS_1 = _procDevice.DioStates.D1405_DO_PIO1_VS_1;
            outputPIOStt.PIO01_HO_Avaiable = _procDevice.DioStates.D1406_DO_PIO1_HO_Avaiable;
            outputPIOStt.PIO01_ES = _procDevice.DioStates.D1407_DO_PIO1_ES;

            outputPIOStt.PIO02_L_REQ = _procDevice.DioStates.D1408_DO_PIO2_L_REQ;
            outputPIOStt.PIO02_U_REQ = _procDevice.DioStates.D1409_DO_PIO2_U_REQ;
            outputPIOStt.PIO02_VA = _procDevice.DioStates.D1410_DO_PIO2_VA;
            outputPIOStt.PIO02_Ready = _procDevice.DioStates.D1411_DO_PIO2_Ready;
            outputPIOStt.PIO02_VS_0 = _procDevice.DioStates.D1412_DO_PIO2_VS_0;
            outputPIOStt.PIO02_VS_1 = _procDevice.DioStates.D1413_DO_PIO2_VS_1;
            outputPIOStt.PIO02_HO_Avaiable = _procDevice.DioStates.D1414_DO_PIO2_HO_Avaiable;
            outputPIOStt.PIO02_ES = _procDevice.DioStates.D1415_DO_PIO2_ES;

            return outputPIOStt;
        }

        public RETURN_CODE CheckCurrentWaferPosBeforeAutorun()
        {
            var curWaferPosRobot = _procDevice.GetCurrentWaferPosRobot();
            if (curWaferPosRobot[(int)ROBOT_ARM_ID.UP] == WAFER_POS_STATUS.ON_WAFER || curWaferPosRobot[(int)ROBOT_ARM_ID.DOWN] == WAFER_POS_STATUS.ON_WAFER)
                return _FALSE;

            var curWaferPosMeasurement = _procDevice.GetCurrentWaferPosMeasurement();
            if (curWaferPosMeasurement[(int)MEASUREMENT_ID.WBS1] == WAFER_POS_STATUS.ON_WAFER || curWaferPosMeasurement[(int)MEASUREMENT_ID.WBS2] == WAFER_POS_STATUS.ON_WAFER
                || curWaferPosMeasurement[(int)MEASUREMENT_ID.MLC] == WAFER_POS_STATUS.ON_WAFER)
                return _FALSE;

            return _TRUE;
        }
        #endregion </Get Status of Modules>

        public void BuzzerOff()
        {
            _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BUZZER, AXT_BOOLEAN.FALSE);
        }

        #region <Function of Autorun Sequence>

        public RETURN_CODE IsLoadedLeftModules()
        {
            if (_isLoadedLpmModules[(int)LOADPORT_ID.LEFT])
                return _TRUE;
            else
                return _FALSE;
        }

        public RETURN_CODE IsLoadedRightModules()
        {
            if (_isLoadedLpmModules[(int)LOADPORT_ID.RIGHT])
                return _TRUE;
            else
                return _FALSE;
        }

        public RETURN_CODE IsLocalAndManual()
        {
            if (_isLocalChecked && _isLeftManualChecked & _isRightManualChecked) return _TRUE;
            else return _FALSE;
        }

        public void SetLoadedLpms(LOADPORT_ID loadPortID, bool isLoadedAllModules)
        {
            _isLoadedLpmModules[(int)loadPortID] = isLoadedAllModules;
        }

        public RETURN_CODE IsRunningAutorun()
        {
            if (_isAutoRunning)
                return _TRUE;
            else
                return _FALSE;
        }

        public RETURN_CODE IsCheckCheckWafer()
        {
            if((_procMeasurement._MeasurementWBS1_WaferInfo != null && _procMeasurement._MeasurementWBS1_WaferInfo.MSC_Wafer) ||
               (_procMeasurement._MeasurementWBS2_WaferInfo != null && _procMeasurement._MeasurementWBS2_WaferInfo.MSC_Wafer) ||
               (_procMeasurement._MeasurementMLC_WaferInfo != null && _procMeasurement._MeasurementMLC_WaferInfo.MSC_Wafer) ||
               (_procArm._ArmUpWaferInfo != null && _procArm._ArmUpWaferInfo.MSC_Wafer) ||
               (_procArm._ArmDownWaferInfo != null && _procArm._ArmDownWaferInfo.MSC_Wafer))
                return _TRUE;
            else
                return _FALSE;
        }

        private RETURN_CODE ReadRfidInfo(LOADPORT_ID loadPortID, ref string strRfid)
        {
            strRfid = string.Empty;

            // Check autorun loadport use // TEmp remove
            _procDevice.ReadRfidInfo(loadPortID, ref strRfid);

            return _TRUE;
        }

        public bool[] GetListWaferCheckedFromGridView(LOADPORT_ID lpmId)
        {
            var gridViewMapDataAutoLPM = _procMain.FormJobs._frmJobsMain.GetGridViewObject(lpmId);
            var numElements = gridViewMapDataAutoLPM.RowCount;

            var checkedWaferList = new bool[numElements];
            var iColCheck = (int)GRIDVIEW_COLS.CHECK;

            try
            {
                for (int i = 0; i < numElements; i++)
                    checkedWaferList[numElements - 1 - i] = gridViewMapDataAutoLPM.IsCheckedCell(i, iColCheck);

                return checkedWaferList;
            }
            catch
            {
                return null;
            }
        }
        #endregion </Function of Autorun Sequence>

        #region <Autorun Thread manager>
        public void StartAutorunThread()
        {
            //if (_thrAutorunProcess != null)
            //{
            //    _doStopAutorunThr = true;

            //    Thread.Sleep(100);
            //    _thrAutorunProcess.Abort();
            //}

            _doAbortAutorunThr = false;
            _doStopAutorunThr = false;
            _isAutoRunning = false;

            _thrAutorunProcess = new Thread(new ThreadStart(AutorunJob));
            _thrAutorunProcess.Name = "Autorun Process";
            _thrAutorunProcess.IsBackground = true;
            _thrAutorunProcess.Start();
        }
        
        public void AbortAutorunThread()
        {
            var machineConfig = _procMain.ProcSetup.GetMachineConfig();

            // Check is pausing 
            if (_doPauseThread)
                _doPauseThread = false;

            _doAbortAutorunThr = true;

            swCycleTime.Stop();

            _procMain._TowerState.Green_State = SYSTEM_STATE_GREEN.STOP;
        }

        public void StopAutorunThread()
        {

            // Check is pausing
            if (_doPauseThread)
                _doPauseThread = false;

            _doStopAutorunThr = true;

            if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE || _procMain.ProcJobs.bGemPass)
                _procMain.FormJobs._frmJobsMain.GrpAutorunActions(true);

            swCycleTime.Stop();

            _procMain._TowerState.Green_State = SYSTEM_STATE_GREEN.STOP;
        }

        private void AutorunJob()
        {
            var strMsg = string.Empty;

            _procMain.FormJobs._frmJobsMain.SetButtenInit(false);

            //Gem
            if (_procMain.SystemOperatingState != SYSTEM_OPERATION.OFFLINE && !bGemPass)
            {
                _procDevice.Gem.SendS6F11_EQUIPMENT_PROCESS_STATE_CHANGED_IDLE_TO_RUN();
            }

            _procMain._TowerState.Green_State = SYSTEM_STATE_GREEN.RUN;
            _isAutoRunning = true;

            #region <Autorun loop>

            while (true)
            {
                // Check IO alarm
                if (_procMain._TowerState.Red_State == SYSTEM_STATE_RED.ERROR)
                {
                    if (_doPauseThread)
                        _doPauseThread = false;

                    _doAbortAutorunThr = true;
                    //_currAutoSeq = AUTORUN_MAIN_SEQ.N990_AUTORUN_FAILED;

                    //strMsg = "Machine is in Emergency state!!!";
                    //WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                }

                if (_doAbortAutorunThr || _doFinishAutorunThr)
                {
                    if (_procLoadport._currLeftSeq == (int)LOADPORT_SEQ.N000_END && _procLoadport._currRightSeq == (int)LOADPORT_SEQ.N000_END && _procArm._currArmSeq == (int)ARM_SEQ.N000_END &&
                        _procMeasurement._currMeasurementWBS1Seq == (int)MEASUREMENT_WBS1_SEQ.N000_END &&
                        _procMeasurement._currMeasurementWBS2Seq == (int)MEASUREMENT_WBS2_SEQ.N000_END && _procMeasurement._currMeasurementMLCSeq == (int)MEASUREMENT_MLC_SEQ.N000_END)
                    {
                        _procMain.FormJobs._frmJobsMain.Invoke(new System.Windows.Forms.MethodInvoker(() =>
                        {
                            _procMain.FormJobs._frmJobsMain.CWSettingChangeEnable(true);
                        }));
                        _isAutoRunning = false;
                        _doAbortAutorunThr = false;

                        if (_procDevice.CheckIsInitialized() && !_procDevice.IsError)
                        {
                            _procLoadport._currLeftSeq = (int)LOADPORT_SEQ.N501_RUN;
                            _procLoadport._currRightSeq = (int)LOADPORT_SEQ.N501_RUN;
                            _procArm._currArmSeq = (int)ARM_SEQ.N501_RUN;
                            _procMeasurement._currMeasurementWBS1Seq = (int)MEASUREMENT_WBS1_SEQ.N501_RUN;
                            _procMeasurement._currMeasurementWBS2Seq = (int)MEASUREMENT_WBS2_SEQ.N501_RUN;
                            _procMeasurement._currMeasurementMLCSeq = (int)MEASUREMENT_MLC_SEQ.N501_RUN;
                        }

                        //_procMain.SystemState = SYSTEM_STATE.STANDBY;
                        if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE || _procMain.ProcJobs.bGemPass)
                            _procMain.FormJobs._frmJobsMain.GrpAutorunActions(true);

                        //_procDevice.ClearWaferPos();
                        _procMain.FormJobs._frmJobsMain.SetButtenInit(true);

                        if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE && !bGemPass)
                        {
                            _procDevice.Gem.PJDelAllJobInfo();
                            _procDevice.Gem.CJDelAllJobInfo();
                            _procDevice.Gem.CMSDeleteAllCarrierInfo();
                            _procDevice.Gem.STSDeleteAllSubstrateInfo();
                        }

                        //Gem
                        if (_procMain.SystemOperatingState != SYSTEM_OPERATION.OFFLINE && !bGemPass)
                        {
                            _procDevice.Gem.SendS6F11_EQUIPMENT_PROCESS_STATE_CHANGED_RUN_TO_IDLE();
                        }

                        if (_procMain._TowerState.Main_State != SYSTEM_STATE_MAIN.NONE) _procMain._TowerState.Main_State = SYSTEM_STATE_MAIN.NONE;

                        if (_thrAutorunProcess != null)
                        {
                            Thread.Sleep(100);
                            _thrAutorunProcess.Abort();
                        }
                        break;
                    }
                    else if (_doFinishAutorunThr)
                    {
                        _procMain.FormJobs._frmJobsMain.Invoke(new System.Windows.Forms.MethodInvoker(() =>
                        {
                            _procMain.FormJobs._frmJobsMain.CWSettingChangeEnable(true);
                        }));
                        _isAutoRunning = false;
                        _doAbortAutorunThr = false;
                        _doFinishAutorunThr = false;

                        //_procMain.SystemState = SYSTEM_STATE.STANDBY;
                        if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE || _procMain.ProcJobs.bGemPass)
                            _procMain.FormJobs._frmJobsMain.GrpAutorunActions(true);

                        _procMain.FormJobs._frmJobsMain.SetButtenInit(true);

                        if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE && !bGemPass)
                        {
                            _procDevice.Gem.PJDelAllJobInfo();
                            _procDevice.Gem.CJDelAllJobInfo();
                            _procDevice.Gem.CMSDeleteAllCarrierInfo();
                            _procDevice.Gem.STSDeleteAllSubstrateInfo();
                        }

                        if (!LeftFoupLoading) _procMain.FormJobs._frmJobsMain.SetLeftLoading("LEFT\nLOAD", true);
                        if (!RightFoupLoading) _procMain.FormJobs._frmJobsMain.SetRightLoading("RIGHT\nLOAD", true);

                        //Gem
                        if (_procMain.SystemOperatingState != SYSTEM_OPERATION.OFFLINE && !bGemPass)
                        {
                            _procDevice.Gem.SendS6F11_EQUIPMENT_PROCESS_STATE_CHANGED_RUN_TO_IDLE();
                        }

                        if (_procMain._TowerState.Main_State != SYSTEM_STATE_MAIN.NONE) _procMain._TowerState.Main_State = SYSTEM_STATE_MAIN.NONE;

                        if (_thrAutorunProcess != null)
                        {
                            Thread.Sleep(100);
                            _thrAutorunProcess.Abort();
                        }
                        break;
                    }
                }

                if (_doPauseThread)
                {
                    Thread.Sleep(10);
                    continue; 
                }
                
                _isAutoRunning = true;
                
                //WriteSeqMsg(_currAutoSeq, IS_ERROR.FALSE);

                ////WriteCurrentSlots(currSrcSlot, lpmSrcMap.Length, currDestSlot, lpmDestMap.Length);
            }
            #endregion </Autorun loop>
        }

        public string MeasureData(WaferInfo waferInfo)
        {
            string strData;

            if (!waferInfo.MSC_Wafer)
            {
                strData = string.Format("INSERT INTO {0} (SAVE_TIME, RECIPE, FOUPID, LOTID, WAFERID, FOUP_INFO, MASS, LOADCELL, OFFSET, PRESSURE, TEMPERATURE, HUMIDITY) " +
                                        "VALUES ('{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}')",
                            "DATA",
                            waferInfo.Data.SaveTime,
                            waferInfo.RecipeName,
                            waferInfo.FoupID,
                            waferInfo.LotID,
                            waferInfo.WaferID,
                            waferInfo.FoupInfo,
                            waferInfo.Data.Mass,
                            waferInfo.Data.BalanceLC,
                            Math.Round(waferInfo.Data.Mass - waferInfo.Data.BalanceLC, 7),
                            waferInfo.Data.Pressure,
                            waferInfo.Data.Temp,
                            waferInfo.Data.Humid);
            }
            else
            {
                strData = string.Format("INSERT INTO {0} (SAVE_TIME, FOUP_INFO, MASS, LOADCELL, OFFSET, PRESSURE, TEMPERATURE, HUMIDITY) " +
                                        "VALUES ('{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}')",
                            "CHECK_WAFER",
                            waferInfo.Data.SaveTime,
                            waferInfo.FoupInfo,
                            waferInfo.Data.Mass,
                            waferInfo.Data.BalanceLC,
                            Math.Round(waferInfo.Data.Mass - waferInfo.Data.BalanceLC, 7),
                            waferInfo.Data.Pressure,
                            waferInfo.Data.Temp,
                            waferInfo.Data.Humid);
            }

            //return System.Text.Encoding.Default.GetBytes(strData);
            return strData;
        }

        public string WaferInfo(WaferInfo waferInfo)
        {
            string strName = string.Empty;

            try
            {
                if(waferInfo != null)
                {
                    if (waferInfo.MSC_Wafer)
                        strName = "(C/W)";
                    else
                    {
                        if (waferInfo.LoadportId == LOADPORT_ID.LEFT)
                            strName = "(LP1 " + (waferInfo.SlotNum + 1).ToString() + ")";
                        else
                            strName = "(LP2 " + (waferInfo.SlotNum + 1).ToString() + ")";
                    }
                }
            }
            catch { }

            return strName;
        }

        #endregion </Autorun Thread manage>
    }
}
