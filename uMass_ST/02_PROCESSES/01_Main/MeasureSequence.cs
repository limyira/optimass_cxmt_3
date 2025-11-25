using System;
using System.Threading;
using System.Diagnostics;
using System.Collections.Generic;

using uMass_ST.Forms;
using uMass_ST.Libraries;
using uMass_ST.Definitions;

using static uMass_ST.Utilities.Log;
using static uMass_ST.Definitions.RETURN_CODE;

namespace uMass_ST.Processes
{
    public enum MEASUREMENT_WBS1_SEQ : int
    {
        N000_END = 0,

        N201_PAUSE = 201,

        N301_STOP = 301,                //STOP 동작

        N501_RUN = 501,                 //RUN 동작(조건대기)

        N601_ARM_GET = 601,             // 받기

        N701_ARM_PUT = 701,             //보내기

        N801_WBS1 = 801,

        Nxx_MAX,
    }

    public enum MEASUREMENT_MSC_SEQ : int
    {
        N000_END = 0,

        N201_PAUSE = 201,

        N301_STOP = 301,                //STOP 동작

        N501_RUN = 501,                 //RUN 동작(조건대기)

        N601_ARM_GET = 601,             // 받기

        N701_ARM_PUT = 701,             //보내기

        N801_MSC = 801,

        Nxx_MAX,
    }

    public enum MEASUREMENT_WBS2_SEQ : int
    {
        N000_END = 0,

        N201_PAUSE = 201,

        N301_STOP = 301,                //STOP 동작

        N501_RUN = 501,                 //RUN 동작(조건대기)

        N601_ARM_GET = 601,             // 받기

        N701_ARM_PUT = 701,             //보내기

        N801_WBS2 = 801,

        Nxx_MAX,
    }

    public enum MEASUREMENT_MLC_SEQ : int
    {
        N000_END = 0,

        N201_PAUSE = 201,

        N301_STOP = 301,                //STOP 동작

        N501_RUN = 501,                 //RUN 동작(조건대기)

        N601_ARM_GET = 601,             // 받기

        N701_ARM_PUT = 701,             //보내기

        N801_MLC = 801,

        N901_CHECKCAL = 901,

        Nxx_MAX,
    }

    public enum MEASUREMENT_WBS1_COMMUNICATION : int
    {
        MEASUREMENT_NONE = 1000,

        MEASUREMENT_GET_READY = 1001,
        MEASUREMENT_GET_CHECK,
        MEASUREMENT_GET_FINISH,

        MEASUREMENT_PUT_READY = 1101,
        MEASUREMENT_PUT_CHECK,
        MEASUREMENT_PUT_FINISH,
    }

    public enum MEASUREMENT_MSC_COMMUNICATION : int
    {
        MEASUREMENT_NONE = 2000,

        MEASUREMENT_GET_READY = 2001,
        MEASUREMENT_GET_CHECK,
        MEASUREMENT_GET_FINISH,

        MEASUREMENT_PUT_READY = 2101,
        MEASUREMENT_PUT_CHECK,
        MEASUREMENT_PUT_FINISH,
    }

    public enum MEASUREMENT_WBS2_COMMUNICATION : int
    {
        MEASUREMENT_NONE = 3000,

        MEASUREMENT_GET_READY = 3001,
        MEASUREMENT_GET_CHECK,
        MEASUREMENT_GET_FINISH,

        MEASUREMENT_PUT_READY = 3101,
        MEASUREMENT_PUT_CHECK,
        MEASUREMENT_PUT_FINISH,
    }

    public enum MEASUREMENT_MLC_COMMUNICATION : int
    {
        MEASUREMENT_NONE = 4000,

        MEASUREMENT_GET_READY = 4001,
        MEASUREMENT_GET_CHECK,
        MEASUREMENT_GET_FINISH,

        MEASUREMENT_PUT_READY = 4101,
        MEASUREMENT_PUT_CHECK,
        MEASUREMENT_PUT_FINISH,
    }

    public class MeasurementSequence
    {
        private ProcessMain _procMain;
        private ProcessJobs _procJobs;
        private ProcessDevice _procDevice;

        private LoadPortSequence _LoadPortSeq;
        private ArmSequence _ArmSeq;

        private CYaskawaRobot _RobotArm;

        private MachineConfigModel _machineConfig;

        private Thread _thrMeasurement;
        private Thread _thrMLCMeasurement;

        public int _currMeasurementWBS1Seq;
        public int _currMeasurementMSCSeq;
        public int _currMeasurementWBS2Seq;
        public int _currMeasurementMLCSeq;

        public WaferInfo _MeasurementWBS1_WaferInfo;
        public WaferInfo _MeasurementMSC_WaferInfo;
        public WaferInfo _MeasurementWBS2_WaferInfo;
        public WaferInfo _MeasurementMLC_WaferInfo;

        public WaferInfo _Cal_WaferInfo;

        public MEASUREMENT_WBS1_COMMUNICATION _MeasurementWBS1_Communication;
        public MEASUREMENT_MSC_COMMUNICATION _MeasurementMSC_Communication;
        public MEASUREMENT_WBS2_COMMUNICATION _MeasurementWBS2_Communication;
        public MEASUREMENT_MLC_COMMUNICATION _MeasurementMLC_Communication;
        
        public bool bCheckWaferRun;
        public bool _isBalanceLogStart = false;

        double wbs1WaitTemp = 0;
        int index = 0;
        double nowTemp = 0;
        int[] wbs1Index = new int[4];
        
        public int calStatus = 0;  //0 : NOT Cal, 1 : 일반 켈, 2 : 체크 켈
        bool calFinish;

        public bool _isCwComplete = false;

        bool bWbs1Aborting;
        bool bMscAborting;
        bool bWbs2Aborting;
        bool bMlcAborting;

        public bool bNgWafer;

        //bool bthrWbs1Stopcheck;
        //bool bthrMscStopcheck;
        //bool bthrWbs2Stopcheck;
        //bool bthrMlcStopcheck;

        int CalRetryCount;
        int ZeroRetryCount;
        int LCRetryCount;
        int LCRepeatCount;

        public bool bMSCCheckWaferWorking;
        LOADPORT_ID _LastPort;

        DateTime dtStartWBS1Time;
        DateTime dtStartMSCTime;
        DateTime dtStartWBS2Time;
        DateTime dtStartMLCTime;

        const int TIMEOUT = 30;
        const int MaxSlotCount = 25;

        Stopwatch swWbs1 = new Stopwatch();
        Stopwatch swWbs2 = new Stopwatch();
        Stopwatch swMlc = new Stopwatch();
        Stopwatch swMlcProcess = new Stopwatch();

        TimeSpan tsWbs1 = new TimeSpan();
        TimeSpan tsWbs2 = new TimeSpan();
        TimeSpan tsMlc = new TimeSpan();
        TimeSpan tsMlcProcess = new TimeSpan();

        DateTime dtWbs1VacuumCheckStartTime;
        DateTime dtWbs2VacuumCheckStartTime;

        public bool CheckWaferFirst;
        public double CheckWaferFirstMass;
        public double CheckWaferLastMass;
        public bool CheckWaferRunFinish;
        FoupInfo foupInfo = null;

        public MeasurementSequence(ProcessMain procMain)
        {
            _procMain = procMain;
            _procJobs = _procMain.ProcJobs;
            _procDevice = _procMain.ProcDevice;

            _RobotArm = _procDevice.RobotArm;
        }

        public void StartThread()
        {
            if (_thrMeasurement != null || _thrMLCMeasurement != null) return;

            _thrMeasurement = new Thread(new ThreadStart(MeasurementThread));
            _thrMeasurement.Start();
            _thrMLCMeasurement = new Thread(new ThreadStart(MeasurementMLCThreadSeq));
            _thrMLCMeasurement.Start();

            _procJobs = _procMain.ProcJobs;
            _procDevice = _procMain.ProcDevice;
            _LoadPortSeq = _procJobs._procLoadport;
            _ArmSeq = _procJobs._procArm;

            Start();
        }

        public void StopThread()
        {
            if (_thrMeasurement != null)
            {
                _thrMeasurement.Join();
                Thread.Sleep(100);

                _thrMeasurement.Abort();
                _thrMeasurement = null;
            }

            if (_thrMLCMeasurement != null)
            {
                _thrMLCMeasurement.Join();
                Thread.Sleep(100);

                _thrMLCMeasurement.Abort();
                _thrMLCMeasurement = null;
            }
        }

        public void Start()
        {
            if (_thrMeasurement == null)
            {
                WriteSeqMsg(MEASUREMENT_ID.WBS1, "_thrMeasurement == null", MSG_TYPE.ERROR);
                return;

            }
            if (_thrMLCMeasurement == null)
            {
                WriteSeqMsg(MEASUREMENT_ID.MLC, "_thrMLCMeasurement == null", MSG_TYPE.ERROR);
                return;
            }

            while (true)
            {
                if (_currMeasurementWBS1Seq == (int)MEASUREMENT_WBS1_SEQ.N000_END && //_currMeasurementMSCSeq == (int)MEASUREMENT_MSC_SEQ.N000_END &&
                    _currMeasurementWBS2Seq == (int)MEASUREMENT_WBS2_SEQ.N000_END && _currMeasurementMLCSeq == (int)MEASUREMENT_MLC_SEQ.N000_END)
                    break;
            }

            _machineConfig = _procMain.ProcSetup.GetMachineConfig();

            if (_procDevice.DioStates.D302_DI_MSC_Chamber_Wafer_In || _procMain.ProcJobs.bDryRun)
            {
                _MeasurementMSC_WaferInfo = new WaferInfo();

                _MeasurementMSC_WaferInfo.FoupID = string.Empty;
                _MeasurementMSC_WaferInfo.LotID = "Check Wafer";
                _MeasurementMSC_WaferInfo.WaferID = "Check Wafer";
                _MeasurementMSC_WaferInfo.RecipeName = "CHECK WAFER";
                _MeasurementMSC_WaferInfo.MeasureRecipe = _procMain.ProcRecipe.GetCheckWaferRecipeModel();
                _MeasurementMSC_WaferInfo.SlotNum = 0;
                _MeasurementMSC_WaferInfo.MeasureOK = 0;
                _MeasurementMSC_WaferInfo.WBS1_TimeOK = false;
                _MeasurementMSC_WaferInfo.WBS1_AlignOK = false;
                _MeasurementMSC_WaferInfo.WBS2_TimeOK = false;
                _MeasurementMSC_WaferInfo.MSC_Wafer = true;
                _MeasurementMSC_WaferInfo.AlignSeqNum = 0;
                _MeasurementMSC_WaferInfo.AlignRemainNum = 0;
                _MeasurementMSC_WaferInfo.PosInfo = WAFER_POS_INFO.MEASUREMENT_MSC;
                _MeasurementMSC_WaferInfo.LoadportId = LOADPORT_ID.NONE;

                bMSCCheckWaferWorking = true;

                _procDevice.SetMeasurementWaferIn(MEASUREMENT_ID.MSC, WAFER_POS_STATUS.ON_WAFER);

                _currMeasurementMSCSeq = (int)MEASUREMENT_MSC_SEQ.N501_RUN;
                _MeasurementMSC_Communication = MEASUREMENT_MSC_COMMUNICATION.MEASUREMENT_NONE;
            }
            else
            {
                bMSCCheckWaferWorking = false;
                _MeasurementMSC_WaferInfo = null;

                _procDevice.SetMeasurementWaferIn(MEASUREMENT_ID.MSC, WAFER_POS_STATUS.NONE);

                _currMeasurementMSCSeq = (int)MEASUREMENT_MSC_SEQ.N000_END;
                _MeasurementMSC_Communication = MEASUREMENT_MSC_COMMUNICATION.MEASUREMENT_NONE;
            }
            
            calStatus = 0;
            calFinish = false;

            bWbs1Aborting = false;
            bMscAborting = false;
            bWbs2Aborting = false;
            bMlcAborting = false;
            bNgWafer = false;

            _currMeasurementWBS1Seq = (int)MEASUREMENT_WBS1_SEQ.N501_RUN;
            //_currMeasurementMSCSeq = (int)MEASUREMENT_MSC_SEQ.N501_RUN;
            _currMeasurementWBS2Seq = (int)MEASUREMENT_WBS2_SEQ.N501_RUN;
            _currMeasurementMLCSeq = (int)MEASUREMENT_MLC_SEQ.N501_RUN;

            _MeasurementWBS1_Communication = MEASUREMENT_WBS1_COMMUNICATION.MEASUREMENT_NONE;
            //_MeasurementMSC_Communication = MEASUREMENT_MSC_COMMUNICATION.MEASUREMENT_NONE;
            _MeasurementWBS2_Communication = MEASUREMENT_WBS2_COMMUNICATION.MEASUREMENT_NONE;
            _MeasurementMLC_Communication = MEASUREMENT_MLC_COMMUNICATION.MEASUREMENT_NONE;
            
            bCheckWaferRun = false;

            _LastPort = LOADPORT_ID.NONE;

            CalRetryCount = 0;
            ZeroRetryCount = 0;
        }

        public void Stop()
        {
            var machineConfig = _procMain.ProcSetup.GetMachineConfig();
            while (true)
            {
                if ((!machineConfig.Wbs1Use || (machineConfig.Wbs1Use && _currMeasurementWBS1Seq == (int)MEASUREMENT_WBS1_SEQ.N000_END)) &&
                    //_currMeasurementMSCSeq == (int)MEASUREMENT_MSC_SEQ.N000_END &&
                    (!machineConfig.Wbs2Use || (machineConfig.Wbs2Use && _currMeasurementWBS2Seq == (int)MEASUREMENT_WBS2_SEQ.N000_END)) &&
                    _currMeasurementMLCSeq == (int)MEASUREMENT_MLC_SEQ.N000_END)
                    break;

                Thread.Sleep(100);
            }
        }

        private void MeasurementThread()
        {
            //자제 감지면 추가
            if (_procDevice.DioStates.D302_DI_MSC_Chamber_Wafer_In || _procMain.ProcJobs.bDryRun)
            {
                _MeasurementMSC_WaferInfo = new WaferInfo();

                _MeasurementMSC_WaferInfo.FoupID = string.Empty;
                _MeasurementMSC_WaferInfo.LotID = "Check Wafer";
                _MeasurementMSC_WaferInfo.WaferID = "Check Wafer";
                _MeasurementMSC_WaferInfo.RecipeName = "CHECK WAFER";
                _MeasurementMSC_WaferInfo.MeasureRecipe = _procMain.ProcRecipe.GetCheckWaferRecipeModel();
                _MeasurementMSC_WaferInfo.SlotNum = 0;
                _MeasurementMSC_WaferInfo.MeasureOK = 0;
                _MeasurementMSC_WaferInfo.WBS1_TimeOK = false;
                _MeasurementMSC_WaferInfo.WBS1_AlignOK = false;
                _MeasurementMSC_WaferInfo.WBS2_TimeOK = false;
                _MeasurementMSC_WaferInfo.MSC_Wafer = true;
                _MeasurementMSC_WaferInfo.AlignSeqNum = 0;
                _MeasurementMSC_WaferInfo.AlignRemainNum = 0;
                _MeasurementMSC_WaferInfo.PosInfo = WAFER_POS_INFO.MEASUREMENT_MSC;
                _MeasurementMSC_WaferInfo.LoadportId = LOADPORT_ID.NONE;

                bMSCCheckWaferWorking = true;

                _procDevice.SetMeasurementWaferIn(MEASUREMENT_ID.MSC, WAFER_POS_STATUS.ON_WAFER);
            }
            else
                bMSCCheckWaferWorking = false;

            var machineConfig = _procMain.ProcSetup.GetMachineConfig();

            while (true)
            {
                if (machineConfig.Wbs1Use)
                {
                    MeasurementWBS1ThreadSeq();
                    Thread.Sleep(10);
                }
                MeasurementMSCThreadSeq();
                Thread.Sleep(10);

                if (machineConfig.Wbs2Use)
                {
                    MeasurementWBS2ThreadSeq();
                    Thread.Sleep(10);
                }

                if (_procMain.IsShuttingDownProg) break;
            }
        }

        public void MeasurementWBS1ThreadSeq()
        {
            try
            {
                string strMsg = string.Empty;

                if (_procDevice.runInitializing) return;
                if (!_procDevice.CheckIsInitialized() && !bWbs1Aborting)
                {
                    strMsg = "EFEM Is Not Initialized.";
                    WriteSeqMsg(MEASUREMENT_ID.WBS1, strMsg, MSG_TYPE.ERROR, _currMeasurementWBS1Seq);
                    _procMain.SendGemError("[WBS1] " + strMsg, 405);
                    if (!bWbs1Aborting) bWbs1Aborting = true;
                    if (!_procJobs._doAbortAutorunThr) _procJobs._doAbortAutorunThr = true;
                    NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N000_END);
                }

                switch (_currMeasurementWBS1Seq)
                {
                    case (int)MEASUREMENT_WBS1_SEQ.N000_END:
                        break;

                    case 1:
                        NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N000_END);
                        break;

                    case (int)MEASUREMENT_WBS1_SEQ.N201_PAUSE:
                        break;

                    ////////////////////////////////////////////////////////////////
                    //STOP 동작
                    ////////////////////////////////////////////////////////////////
                    case (int)MEASUREMENT_WBS1_SEQ.N301_STOP:
                        WriteSeqMsg(MEASUREMENT_ID.WBS1, "STOP SEQUENCE START", MSG_TYPE.WORK);
                        if (_procMain._TowerState.Main_State != SYSTEM_STATE_MAIN.PRE_STOP) _procMain._TowerState.Main_State = SYSTEM_STATE_MAIN.PRE_STOP;
                        if (!bWbs1Aborting) bWbs1Aborting = true;
                        else
                        {
                            strMsg = "Stop Sequence Error";
                            WriteSeqMsg(MEASUREMENT_ID.WBS1, strMsg, MSG_TYPE.ERROR, _currMeasurementWBS1Seq);
                            _procMain.SendGemError("[WBS1] " + strMsg, 401);
                            _procJobs._doAbortAutorunThr = true;
                            NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N000_END);
                            break;
                        }
                        NextSeq(MEASUREMENT_ID.WBS1);
                        break;

                    case 302:
                        if (_procDevice.IsError)
                        {
                            strMsg = "Stop Sequence Device Error";
                            WriteSeqMsg(MEASUREMENT_ID.WBS1, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementWBS1Seq);
                            _procMain.SendGemError("[WBS1] " + strMsg, 402);
                            NextSeq(MEASUREMENT_ID.WBS1);
                            break;
                        }

                        if (_MeasurementWBS1_WaferInfo != null)
                            NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N701_ARM_PUT);
                        else if (_ArmSeq._currArmSeq != (int)ARM_SEQ.N000_END)
                            break;
                        else
                            NextSeq(MEASUREMENT_ID.WBS1);

                        break;

                    case 303:
                        bWbs1Aborting = false;
                        _procDevice._isPeltierStart = false;
                        WriteSeqMsg(MEASUREMENT_ID.WBS1, "STOP SEQUENCE FINISH", MSG_TYPE.WORK);
                        NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N000_END);
                        break;

                    ////////////////////////////////////////////////////////////////
                    //RUN 동작(조건대기)
                    ////////////////////////////////////////////////////////////////
                    case (int)MEASUREMENT_WBS1_SEQ.N501_RUN:
                        if (_procJobs._doAbortAutorunThr && !bWbs1Aborting)
                        {
                            NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N301_STOP);
                            break;
                        }

                        if (_procJobs.IsRunningAutorun() == _FALSE && !bCheckWaferRun) break;
                        //if (_procJobs._procLoadport._nowRunPort == LOADPORT_ID.NONE) break;

                        if (_MeasurementWBS1_WaferInfo == null)
                            NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N601_ARM_GET);
                        else
                            NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N701_ARM_PUT);

                        break;

                    ////////////////////////////////////////////////////////////////
                    //ARM 에서 받기
                    ////////////////////////////////////////////////////////////////
                    case (int)MEASUREMENT_WBS1_SEQ.N601_ARM_GET:
                        if (_procJobs._doAbortAutorunThr && !bWbs1Aborting)
                        {
                            NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N301_STOP);
                            break;
                        }

                        if (_MeasurementWBS1_WaferInfo != null)
                        {
                            NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N501_RUN);
                            break;
                        }

                        _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.WBS1, "Ready...");
                        _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.WBS1, "Ready...");
                        WriteSeqMsg(MEASUREMENT_ID.WBS1, "WBS1 GET READY", MSG_TYPE.WORK);
                        if (_procDevice.Wbs1GetReady() == _FALSE)
                        {
                            //준비안됨 에러
                            strMsg = "Chamber Is GetReady Error";
                            WriteSeqMsg(MEASUREMENT_ID.WBS1, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementWBS1Seq);
                            _procMain.SendGemError("[WBS1] " + strMsg, 441);
                            _procJobs._doAbortAutorunThr = true;
                            NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N301_STOP);
                            break;
                        }
                        WriteSeqMsg(MEASUREMENT_ID.WBS1, "WBS1 GET READY FINISH", MSG_TYPE.WORK);
                        _MeasurementWBS1_Communication = MEASUREMENT_WBS1_COMMUNICATION.MEASUREMENT_GET_READY;
                        NextSeq(MEASUREMENT_ID.WBS1, 611);
                        break;

                    case 611:
                        if (_procJobs._doAbortAutorunThr && !bWbs1Aborting)
                        {
                            _MeasurementWBS1_Communication = MEASUREMENT_WBS1_COMMUNICATION.MEASUREMENT_NONE;
                            NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N301_STOP);
                            break;
                        }

                        if (((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmUpWaferInfo == null) || (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmDownWaferInfo == null)) && bWbs1Aborting)
                        {
                            _MeasurementWBS1_Communication = MEASUREMENT_WBS1_COMMUNICATION.MEASUREMENT_NONE;
                            NextSeq(MEASUREMENT_ID.WBS1, 302);
                            break;
                        }

                        if (_ArmSeq._ArmUpWaferInfo == null && _ArmSeq._ArmDownWaferInfo == null) break;
                        if (_ArmSeq._RunArm != ROBOT_ARM_ID.UP && _ArmSeq._RunArm != ROBOT_ARM_ID.DOWN) break;
                        if (_ArmSeq._ArmCommunication == ARM_COMMUNICATION.ARM_NONE) break;

                        if ((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM1_PUT_MEASUREMENT_WBS1_READY) ||
                            (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM2_PUT_MEASUREMENT_WBS1_READY))
                            break;
                        
                        _MeasurementWBS1_Communication = MEASUREMENT_WBS1_COMMUNICATION.MEASUREMENT_GET_CHECK;
                        WriteSeqMsg(MEASUREMENT_ID.WBS1, "ARM TO WBS1 GET START" + _procJobs.WaferInfo(_ArmSeq._RunArm == ROBOT_ARM_ID.UP ? _ArmSeq._ArmUpWaferInfo : _ArmSeq._ArmDownWaferInfo), MSG_TYPE.WORK);
                        if ((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmUpWaferInfo != null && _ArmSeq._ArmUpWaferInfo.MeasureRecipe.Wbs1UseVacuum) ||
                            (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmDownWaferInfo != null && _ArmSeq._ArmDownWaferInfo.MeasureRecipe.Wbs1UseVacuum))
                            NextSeq(MEASUREMENT_ID.WBS1);
                        else
                            NextSeq(MEASUREMENT_ID.WBS1, 613);

                        break;

                    case 612:
                        if (_procJobs._doAbortAutorunThr && !bWbs1Aborting)
                        {
                            _MeasurementWBS1_Communication = MEASUREMENT_WBS1_COMMUNICATION.MEASUREMENT_NONE;
                            NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N301_STOP);
                            break;
                        }
                        
                        WriteSeqMsg(MEASUREMENT_ID.WBS1, "WBS1 VACUUM ON", MSG_TYPE.WORK);
                        if (_procDevice.Wbs1VacuumOn(AXT_BOOLEAN.TRUE) == _FALSE)
                        {
                            strMsg = "Chamber Is VacuumOn Error";
                            WriteSeqMsg(MEASUREMENT_ID.WBS1, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementWBS1Seq);
                            _procMain.SendGemError("[WBS1] " + strMsg, 452);
                            _procJobs._doAbortAutorunThr = true;
                            NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N301_STOP);
                            break;
                        }
                        WriteSeqMsg(MEASUREMENT_ID.WBS1, "WBS1 VACUUM ON FINISH", MSG_TYPE.WORK);
                        NextSeq(MEASUREMENT_ID.WBS1);
                        break;

                    case 613:
                        if (_procJobs._doAbortAutorunThr && !bWbs1Aborting)
                        {
                            _MeasurementWBS1_Communication = MEASUREMENT_WBS1_COMMUNICATION.MEASUREMENT_NONE;
                            NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N301_STOP);
                            break;
                        }

                        if ((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM1_PUT_MEASUREMENT_WBS1_FINISH) ||
                            (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM2_PUT_MEASUREMENT_WBS1_FINISH))
                            break;
                        if (_MeasurementWBS1_WaferInfo == null) break;

                        _MeasurementWBS1_Communication = MEASUREMENT_WBS1_COMMUNICATION.MEASUREMENT_GET_FINISH;
                        NextSeq(MEASUREMENT_ID.WBS1);
                        break;

                    case 614:
                        if (_procJobs._doAbortAutorunThr && !bWbs1Aborting)
                        {
                            _MeasurementWBS1_Communication = MEASUREMENT_WBS1_COMMUNICATION.MEASUREMENT_NONE;
                            NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N301_STOP);
                            break;
                        }

                        if (_ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM_NONE) break;
                        if (_ArmSeq.CommunicationInterlock) break;

                        _MeasurementWBS1_Communication = MEASUREMENT_WBS1_COMMUNICATION.MEASUREMENT_NONE;
                        NextSeq(MEASUREMENT_ID.WBS1);
                        break;

                    case 615:
                        //if (_procJobs._doAbortAutorunThr && !bWbs1Aborting)
                        //{
                        //    _MeasurementWBS1_Communication = MEASUREMENT_WBS1_COMMUNICATION.MEASUREMENT_NONE;
                        //    NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N301_STOP);
                        //    break;
                        //}
                        
                        //Gem
                        if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            _procDevice.Gem.SendS6F11_MODULE_WAFER_RECEIVED(_MeasurementWBS1_WaferInfo.LoadportId, _MeasurementWBS1_WaferInfo.FoupID, _MeasurementWBS1_WaferInfo.LotID, MOVE_MODULE_ID.WBS1, _MeasurementWBS1_WaferInfo.WaferID, _MeasurementWBS1_WaferInfo.SlotNum + 1);

                        if (_MeasurementWBS1_WaferInfo.MSC_Wafer)
                            _procDevice.WriteRecovery(MOVE_MODULE_ID.WBS1, "CHECK_WAFER");
                        else
                            _procDevice.WriteRecovery(MOVE_MODULE_ID.WBS1, Enum.GetName(typeof(LOADPORT_ID), _MeasurementWBS1_WaferInfo.LoadportId) + "_" + (_MeasurementWBS1_WaferInfo.SlotNum + 1).ToString());

                        _procDevice._isPeltierStart = true;
                        _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.WBS1, "");
                        _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.WBS1, "");
                        WriteSeqMsg(MEASUREMENT_ID.WBS1, "ARM TO WBS1 GET FINISH" + _procJobs.WaferInfo(_MeasurementWBS1_WaferInfo), MSG_TYPE.WORK);
                        if (bWbs1Aborting) NextSeq(MEASUREMENT_ID.WBS1, 302);
                        else NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N801_WBS1);
                        break;

                    ////////////////////////////////////////////////////////////////
                    //ARM 으로 보내기
                    ////////////////////////////////////////////////////////////////
                    case (int)MEASUREMENT_WBS1_SEQ.N701_ARM_PUT:
                        if (_procJobs._doAbortAutorunThr && !bWbs1Aborting)
                        {
                            NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N301_STOP);
                            break;
                        }

                        if (_MeasurementWBS1_WaferInfo == null)
                        {
                            NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N501_RUN);
                            break;
                        }

                        if (!bWbs1Aborting && !_MeasurementWBS1_WaferInfo.WBS1_TimeOK)
                        {
                            NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N801_WBS1);
                            break;
                        }
                        NextSeq(MEASUREMENT_ID.WBS1);
                        break;

                    case 702:
                        if (_procJobs._doAbortAutorunThr && !bWbs1Aborting)
                        {
                            NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N301_STOP);
                            break;
                        }
                        
                        if (_MeasurementWBS1_WaferInfo.AlignRemainNum == 0 && !_procJobs._doAbortAutorunThr && !calFinish) break;

                        WriteSeqMsg(MEASUREMENT_ID.WBS1, "WBS1 PUT READY", MSG_TYPE.WORK);
                        if (_procDevice.Wbs1PutReady() == _FALSE)
                        {
                            //준비안됨 에러
                            strMsg = "Chamber Is PutReady Error";
                            WriteSeqMsg(MEASUREMENT_ID.WBS1, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementWBS1Seq);
                            _procMain.SendGemError("[WBS1] " + strMsg, 461);
                            _procJobs._doAbortAutorunThr = true;
                            _procDevice.Motion.ErrorDescription = strMsg;
                            NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N301_STOP);
                            break;
                        }
                        WriteSeqMsg(MEASUREMENT_ID.WBS1, "WBS1 PUT READY FINISH", MSG_TYPE.WORK);
                        _MeasurementWBS1_Communication = MEASUREMENT_WBS1_COMMUNICATION.MEASUREMENT_PUT_READY;
                        NextSeq(MEASUREMENT_ID.WBS1, 711);
                        break;

                    case 711:
                        if (_procJobs._doAbortAutorunThr && !bWbs1Aborting)
                        {
                            _MeasurementWBS1_Communication = MEASUREMENT_WBS1_COMMUNICATION.MEASUREMENT_NONE;
                            NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N301_STOP);
                            break;
                        }

                        if (_ArmSeq._RunArm != ROBOT_ARM_ID.UP && _ArmSeq._RunArm != ROBOT_ARM_ID.DOWN) break;
                        if (_ArmSeq._ArmCommunication == ARM_COMMUNICATION.ARM_NONE) break;

                        if ((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM1_GET_MEASUREMENT_WBS1_READY) ||
                            (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM2_GET_MEASUREMENT_WBS1_READY))
                            break;

                        _MeasurementWBS1_Communication = MEASUREMENT_WBS1_COMMUNICATION.MEASUREMENT_PUT_CHECK;
                        WriteSeqMsg(MEASUREMENT_ID.WBS1, "WBS1 TO ARM PUT START" + _procJobs.WaferInfo(_MeasurementWBS1_WaferInfo), MSG_TYPE.WORK);
                        _MeasurementWBS1_WaferInfo.Time.ARM_WBS1ToRobot_Move_StartTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                        NextSeq(MEASUREMENT_ID.WBS1);
                        break;

                    case 712:
                        if (_procJobs._doAbortAutorunThr && !bWbs1Aborting && (_ArmSeq.bAborting || _ArmSeq._currArmSeq == 0))
                        {
                            _MeasurementWBS1_Communication = MEASUREMENT_WBS1_COMMUNICATION.MEASUREMENT_NONE;
                            NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N301_STOP);
                            break;
                        }
                        if ((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM1_GET_MEASUREMENT_WBS1_FINISH) ||
                            (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM2_GET_MEASUREMENT_WBS1_FINISH))
                            break;

                        _MeasurementWBS1_Communication = MEASUREMENT_WBS1_COMMUNICATION.MEASUREMENT_PUT_FINISH;
                        _MeasurementWBS1_WaferInfo.Time.ARM_WBS1ToRobot_Move_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");

                        //Gem
                        if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            _procDevice.Gem.SendS6F11_MODULE_WAFER_REMOVED(_MeasurementWBS1_WaferInfo.LoadportId, _MeasurementWBS1_WaferInfo.FoupID, _MeasurementWBS1_WaferInfo.LotID, MOVE_MODULE_ID.WBS1, _MeasurementWBS1_WaferInfo.WaferID, _MeasurementWBS1_WaferInfo.SlotNum + 1);

                        if (_ArmSeq._RunArm == ROBOT_ARM_ID.UP)
                        {
                            //Wafer Info
                            _ArmSeq._ArmUpWaferInfo = _MeasurementWBS1_WaferInfo;
                            _ArmSeq._ArmUpWaferInfo.PosInfo = WAFER_POS_INFO.ARM_UP;
                            _MeasurementWBS1_WaferInfo = null;
                        }
                        else
                        {
                            //Wafer Info
                            _ArmSeq._ArmDownWaferInfo = _MeasurementWBS1_WaferInfo;
                            _ArmSeq._ArmDownWaferInfo.PosInfo = WAFER_POS_INFO.ARM_DOWN;
                            _MeasurementWBS1_WaferInfo = null;
                        }

                        NextSeq(MEASUREMENT_ID.WBS1);
                        break;

                    case 713:
                        if (_procJobs._doAbortAutorunThr && !bWbs1Aborting)
                        {
                            _MeasurementWBS1_Communication = MEASUREMENT_WBS1_COMMUNICATION.MEASUREMENT_NONE;
                            NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N301_STOP);
                            break;
                        }

                        if (_ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM_NONE) break;
                        if (_ArmSeq.CommunicationInterlock) break;

                        _MeasurementWBS1_Communication = MEASUREMENT_WBS1_COMMUNICATION.MEASUREMENT_NONE;

                        NextSeq(MEASUREMENT_ID.WBS1);
                        break;

                    case 714:
                        //if (_procJobs._doAbortAutorunThr && !bWbs1Aborting)
                        //{
                        //    _MeasurementWBS1_Communication = MEASUREMENT_WBS1_COMMUNICATION.MEASUREMENT_NONE;
                        //    NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N301_STOP);
                        //    break;
                        //}

                        _procDevice._isPeltierStart = false;
                        _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.WBS1, "");
                        _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.WBS1, "");
                        _procDevice.WriteRecovery(MOVE_MODULE_ID.WBS1, "NO_WAFER");
                        WriteSeqMsg(MEASUREMENT_ID.WBS1, "WBS1 TO ARM PUT FINISH" + _procJobs.WaferInfo(_ArmSeq._RunArm == ROBOT_ARM_ID.UP ? _ArmSeq._ArmUpWaferInfo : _ArmSeq._ArmDownWaferInfo), MSG_TYPE.WORK);
                        if (bWbs1Aborting) NextSeq(MEASUREMENT_ID.WBS1, 302);
                        else NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N501_RUN);
                        break;

                    ////////////////////////////////////////////////////////////////
                    //WBS1
                    ////////////////////////////////////////////////////////////////
                    case (int)MEASUREMENT_WBS1_SEQ.N801_WBS1:
                        if (_procJobs._doAbortAutorunThr && !bWbs1Aborting)
                        {
                            NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N301_STOP);
                            break;
                        }

                        if (_MeasurementWBS1_WaferInfo.WBS1_TimeOK)
                        {
                            NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N501_RUN);
                            break;
                        }

                        if (_procDevice.Wbs1InWaferCheck() == _FALSE)
                        {
                            strMsg = "Chamber Is In Wafer Error";
                            WriteSeqMsg(MEASUREMENT_ID.WBS1, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementWBS1Seq);
                            _procMain.SendGemError("[WBS1] " + strMsg, 451);
                            _procJobs._doAbortAutorunThr = true;
                            _procDevice.Motion.ErrorDescription = strMsg;
                            NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N301_STOP);
                            break;
                        }
                        Wbs1VacuumCheckTimeReset();
                        NextSeq(MEASUREMENT_ID.WBS1);
                        break;

                    case 802:
                        if (_MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1UseVacuum && !_procJobs.bDryRun)
                        {
                            if (Wbs1VacuumTimeCheck() > 5) //5초
                            {
                                Wbs1VacuumCheckTimeReset();
                                _procDevice.IsError = true;
                                _procDevice.ErrorDescription = "WBS1 Chamber Vacuum Check Error! Please Check!";
                                strMsg = "Chamber Is Vacuum Error";
                                _procJobs._doAbortAutorunThr = true;
                                _procDevice.Motion.ErrorDescription = strMsg;
                                WriteSeqMsg(MEASUREMENT_ID.WBS1, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementWBS1Seq);
                                _procMain.SendGemError("[WBS1] " + strMsg, 453);
                                //_procJobs._doAbortAutorunThr = true;
                                //_procDevice.Motion.ErrorDescription = strMsg;
                                NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N301_STOP);
                                break;
                            }
                            if (!_procDevice.DioStates.D300_DI_WBS1_Chamber_Wafer_Vacuum_OK == true) break;

                            //if (_procDevice.Wbs1VacuumCheck() == _FALSE)
                            //{
                            //    strMsg = "Chamber Is Vacuum Error";
                            //    WriteSeqMsg(MEASUREMENT_ID.WBS1, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementWBS1Seq);
                            //    _procMain.SendGemError("[WBS1] " + strMsg, 453);
                            //    _procJobs._doAbortAutorunThr = true;
                            //    _procDevice.Motion.ErrorDescription = strMsg;
                            //    NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N301_STOP);
                            //    break;
                            //}
                        }

                        //Gem
                        if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            _procDevice.Gem.SendS6F11_MODULE_WAFER_PROCESS_START(_MeasurementWBS1_WaferInfo.LoadportId, _MeasurementWBS1_WaferInfo.FoupID, _MeasurementWBS1_WaferInfo.LotID, MOVE_MODULE_ID.WBS1, _MeasurementWBS1_WaferInfo.WaferID, _MeasurementWBS1_WaferInfo.SlotNum + 1);

                        WriteSeqMsg(MEASUREMENT_ID.WBS1, "WBS1 RUN START", MSG_TYPE.WORK);
                        _MeasurementWBS1_WaferInfo.Time.WBS1_Process_StartTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                        swWbs1.Restart();
                        TimeReset(MEASUREMENT_ID.WBS1);
                        NextSeq(MEASUREMENT_ID.WBS1);
                        break;

                    case 803:
                        //온도체크
                        if (_MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1WaitType == WAIT_TYPE.TEMPERATURE)
                            NextSeq(MEASUREMENT_ID.WBS1, 811);
                        else if (_MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1WaitType == WAIT_TYPE.TIME)
                        {
                            TimeReset(MEASUREMENT_ID.WBS1);
                            NextSeq(MEASUREMENT_ID.WBS1, 821);
                        }
                        else
                        {
                            //온도별 타임 체크
                            TimeReset(MEASUREMENT_ID.WBS1);
                            NextSeq(MEASUREMENT_ID.WBS1, 831);
                        }
                        break;

                    case 811:   //TEMPERATURE
                        if (_MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1AutoType)    //wbs2 온도체크
                            wbs1WaitTemp = _procDevice.MLC_Temperature_Value;

                        TimeReset(MEASUREMENT_ID.WBS1);
                        NextSeq(MEASUREMENT_ID.WBS1);
                        break;

                    case 812:
                        double fTime = TimeOutCheck(MEASUREMENT_ID.WBS1);
                        if (fTime > _MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1MaxTime)
                        {
                            _MeasurementWBS1_WaferInfo.WBS1_TimeOK = true;
                            _MeasurementWBS1_WaferInfo.AlignSeqNum = _MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1SeqNo;
                            _MeasurementWBS1_WaferInfo.AlignRemainNum -= _MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1SeqNo;

                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                _procDevice.Gem.SendS6F11_MODULE_WAFER_PROCESS_END(_MeasurementWBS1_WaferInfo.LoadportId, _MeasurementWBS1_WaferInfo.FoupID, _MeasurementWBS1_WaferInfo.LotID, MOVE_MODULE_ID.WBS1, _MeasurementWBS1_WaferInfo.WaferID, _MeasurementWBS1_WaferInfo.SlotNum + 1);

                            _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.WBS1, "Wafer Put Ready...");
                            _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.WBS1, "Wafer Put Ready...");
                            WriteSeqMsg(MEASUREMENT_ID.WBS1, "WBS1 RUN FINISH", MSG_TYPE.WORK);
                            _MeasurementWBS1_WaferInfo.Time.WBS1_Process_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                            swWbs1.Stop();
                            tsWbs1 = swWbs1.Elapsed;
                            _procDevice.Wbs1ProcessTime = (tsWbs1.Hours * 3600) + (tsWbs1.Minutes * 60) + tsWbs1.Seconds;
                            NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N501_RUN);
                            break;
                        }
                        else
                        {
                            if (_procDevice.Wbs1Temperature.Value == 0) break;

                            if (_MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1AutoType)
                            {
                                if (_procDevice.Wbs1Temperature.Value > wbs1WaitTemp - 1 && _procDevice.Wbs1Temperature.Value < wbs1WaitTemp + 1)
                                {
                                    _MeasurementWBS1_WaferInfo.WBS1_TimeOK = true;
                                    _MeasurementWBS1_WaferInfo.AlignSeqNum = _MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1SeqNo;
                                    _MeasurementWBS1_WaferInfo.AlignRemainNum -= _MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1SeqNo;

                                    //Gem
                                    if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                        _procDevice.Gem.SendS6F11_MODULE_WAFER_PROCESS_END(_MeasurementWBS1_WaferInfo.LoadportId, _MeasurementWBS1_WaferInfo.FoupID, _MeasurementWBS1_WaferInfo.LotID, MOVE_MODULE_ID.WBS1, _MeasurementWBS1_WaferInfo.WaferID, _MeasurementWBS1_WaferInfo.SlotNum + 1);

                                    _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.WBS1, "");
                                    _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.WBS1, "");
                                    WriteSeqMsg(MEASUREMENT_ID.WBS1, "WBS1 RUN FINISH", MSG_TYPE.WORK);
                                    _MeasurementWBS1_WaferInfo.Time.WBS1_Process_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                                    swWbs1.Stop();
                                    tsWbs1 = swWbs1.Elapsed;
                                    _procDevice.Wbs1ProcessTime = (tsWbs1.Hours * 3600) + (tsWbs1.Minutes * 60) + tsWbs1.Seconds;
                                    NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N501_RUN);
                                    break;
                                }
                            }
                            else
                            {
                                if (_procDevice.Wbs1Temperature.Value > _MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1TempMin &&
                                    _procDevice.Wbs1Temperature.Value < _MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1TempMax)  //Manual
                                {
                                    _MeasurementWBS1_WaferInfo.WBS1_TimeOK = true;
                                    _MeasurementWBS1_WaferInfo.AlignSeqNum = _MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1SeqNo;
                                    _MeasurementWBS1_WaferInfo.AlignRemainNum -= _MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1SeqNo;

                                    //Gem
                                    if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                        _procDevice.Gem.SendS6F11_MODULE_WAFER_PROCESS_END(_MeasurementWBS1_WaferInfo.LoadportId, _MeasurementWBS1_WaferInfo.FoupID, _MeasurementWBS1_WaferInfo.LotID, MOVE_MODULE_ID.WBS1, _MeasurementWBS1_WaferInfo.WaferID, _MeasurementWBS1_WaferInfo.SlotNum + 1);

                                    _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.WBS1, "Wafer Put Ready...");
                                    _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.WBS1, "Wafer Put Ready...");
                                    WriteSeqMsg(MEASUREMENT_ID.WBS1, "WBS1 RUN FINISH", MSG_TYPE.WORK);
                                    _MeasurementWBS1_WaferInfo.Time.WBS1_Process_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                                    swWbs1.Stop();
                                    tsWbs1 = swWbs1.Elapsed;
                                    _procDevice.Wbs1ProcessTime = (tsWbs1.Hours * 3600) + (tsWbs1.Minutes * 60) + tsWbs1.Seconds;
                                    NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N501_RUN);
                                    break;
                                }
                            }
                            _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.WBS1, "Process Time : " + (_MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1MaxTime - Convert.ToInt32(fTime)).ToString() + "...");
                            _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.WBS1, "Process Time : " + (_MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1MaxTime - Convert.ToInt32(fTime)).ToString() + "...");
                        }
                        break;

                    case 821:   //TIME
                        fTime = TimeOutCheck(MEASUREMENT_ID.WBS1);
                        if (fTime > _MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1ProcTime)
                        {
                            _MeasurementWBS1_WaferInfo.WBS1_TimeOK = true;
                            _MeasurementWBS1_WaferInfo.AlignSeqNum = _MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1SeqNo;
                            _MeasurementWBS1_WaferInfo.AlignRemainNum -= _MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1SeqNo;

                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                _procDevice.Gem.SendS6F11_MODULE_WAFER_PROCESS_END(_MeasurementWBS1_WaferInfo.LoadportId, _MeasurementWBS1_WaferInfo.FoupID, _MeasurementWBS1_WaferInfo.LotID, MOVE_MODULE_ID.WBS1, _MeasurementWBS1_WaferInfo.WaferID, _MeasurementWBS1_WaferInfo.SlotNum + 1);

                            _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.WBS1, "Wafer Put Ready...");
                            _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.WBS1, "Wafer Put Ready...");
                            WriteSeqMsg(MEASUREMENT_ID.WBS1, "WBS1 RUN FINISH", MSG_TYPE.WORK);
                            _MeasurementWBS1_WaferInfo.Time.WBS1_Process_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                            swWbs1.Stop();
                            tsWbs1 = swWbs1.Elapsed;
                            _procDevice.Wbs1ProcessTime = (tsWbs1.Hours * 3600) + (tsWbs1.Minutes * 60) + tsWbs1.Seconds;
                            NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N501_RUN);
                            break;
                        }
                        _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.WBS1, "Process Time : " + (_MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1ProcTime - Convert.ToInt32(fTime)).ToString() + "...");
                        _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.WBS1, "Process Time : " + (_MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1ProcTime - Convert.ToInt32(fTime)).ToString() + "...");

                        break;

                    case 831:   //AUTO_WAIT
                        if (_MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1AutoType)    //wbs2 온도체크
                            wbs1WaitTemp = _procDevice.MLC_Temperature_Value;

                        if (_MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1AutoTemp[0] < _MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1AutoTemp[1])
                        {
                            if (_MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1AutoTemp[0] < _MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1AutoTemp[2])
                            {
                                if (_MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1AutoTemp[1] < _MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1AutoTemp[2])
                                {
                                    wbs1Index[0] = 1;
                                    wbs1Index[1] = 2;
                                    wbs1Index[2] = 3;
                                    wbs1Index[3] = 4;
                                }
                                else
                                {
                                    wbs1Index[0] = 1;
                                    wbs1Index[1] = 3;
                                    wbs1Index[2] = 2;
                                    wbs1Index[3] = 4;
                                }
                            }
                            else
                            {
                                wbs1Index[0] = 3;
                                wbs1Index[1] = 1;
                                wbs1Index[2] = 2;
                                wbs1Index[3] = 4;
                            }
                        }
                        else
                        {
                            if (_MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1AutoTemp[1] < _MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1AutoTemp[2])
                            {
                                if (_MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1AutoTemp[0] < _MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1AutoTemp[2])
                                {
                                    wbs1Index[0] = 2;
                                    wbs1Index[1] = 1;
                                    wbs1Index[2] = 3;
                                    wbs1Index[3] = 4;
                                }
                                else
                                {
                                    wbs1Index[0] = 2;
                                    wbs1Index[1] = 3;
                                    wbs1Index[2] = 1;
                                    wbs1Index[3] = 4;
                                }
                            }
                            else
                            {
                                wbs1Index[0] = 3;
                                wbs1Index[1] = 2;
                                wbs1Index[2] = 1;
                                wbs1Index[3] = 4;
                            }
                        }

                        TimeReset(MEASUREMENT_ID.WBS1);
                        NextSeq(MEASUREMENT_ID.WBS1);
                        break;

                    case 832:
                        if (!_procJobs.bDryRun && _procDevice.Wbs1Temperature.Value == 0) break;
                        nowTemp = _procDevice.Wbs1Temperature.Value;
                        index = 0;
                        TimeReset(MEASUREMENT_ID.WBS1);
                        NextSeq(MEASUREMENT_ID.WBS1);
                        break;

                    case 833:
                        if (_MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1AutoType)
                        {
                            if (wbs1WaitTemp - _MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1AutoTemp[wbs1Index[index] - 1] > nowTemp ||
                                wbs1WaitTemp + _MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1AutoTemp[wbs1Index[index] - 1] < nowTemp)
                            {
                                if (index >= 2)
                                    index++;
                                else
                                {
                                    index++;
                                    break;
                                }
                            }
                        }
                        else
                        {
                            if (_MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1Temp - _MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1AutoTemp[wbs1Index[index] - 1] > nowTemp ||
                                _MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1Temp + _MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1AutoTemp[wbs1Index[index] - 1] < nowTemp)
                            {
                                if (index >= 2)
                                    index++;
                                else
                                {
                                    index++;
                                    break;
                                }
                            }
                        }

                        TimeReset(MEASUREMENT_ID.WBS1);
                        NextSeq(MEASUREMENT_ID.WBS1);
                        break;

                    case 834:
                        int tempindex = index > 2 ? 3 : wbs1Index[index] - 1;

                        fTime = TimeOutCheck(MEASUREMENT_ID.WBS1);
                        if (fTime > _MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1AutoTime[tempindex])
                        {
                            _MeasurementWBS1_WaferInfo.WBS1_TimeOK = true;
                            _MeasurementWBS1_WaferInfo.AlignSeqNum = _MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1SeqNo;
                            _MeasurementWBS1_WaferInfo.AlignRemainNum -= _MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1SeqNo;

                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                _procDevice.Gem.SendS6F11_MODULE_WAFER_PROCESS_END(_MeasurementWBS1_WaferInfo.LoadportId, _MeasurementWBS1_WaferInfo.FoupID, _MeasurementWBS1_WaferInfo.LotID, MOVE_MODULE_ID.WBS1, _MeasurementWBS1_WaferInfo.WaferID, _MeasurementWBS1_WaferInfo.SlotNum + 1);

                            _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.WBS1, "Wafer Put Ready...");
                            _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.WBS1, "Wafer Put Ready...");
                            WriteSeqMsg(MEASUREMENT_ID.WBS1, "WBS1 RUN FINISH", MSG_TYPE.WORK);
                            _MeasurementWBS1_WaferInfo.Time.WBS1_Process_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                            swWbs1.Stop();
                            tsWbs1 = swWbs1.Elapsed;
                            _procDevice.Wbs1ProcessTime = (tsWbs1.Hours * 3600) + (tsWbs1.Minutes * 60) + tsWbs1.Seconds;
                            NextSeq(MEASUREMENT_ID.WBS1, (int)MEASUREMENT_WBS1_SEQ.N501_RUN);
                            break;
                        }
                        _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.WBS1, "Process Time : " + (_MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1AutoTime[tempindex] - Convert.ToInt32(fTime)).ToString() + "...");
                        _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.WBS1, "Process Time : " + (_MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1AutoTime[tempindex] - Convert.ToInt32(fTime)).ToString() + "...");
                        break;
                }
            }
            catch
            {
                string strMsg = string.Format("Sequence Error({0})", _currMeasurementWBS1Seq);
                WriteSeqMsg(MEASUREMENT_ID.WBS1, strMsg, MSG_TYPE.ERROR);
                _procMain.SendGemError("[WBS1] " + strMsg, 499);
            }
        }

        public void MeasurementMSCThreadSeq()
        {
            try
            {
                string strMsg = string.Empty;
                if (_procDevice.runInitializing) return;
                if (!_procDevice.CheckIsInitialized() && !bMscAborting)
                {
                    strMsg = "EFEM Is Not Initialized.";
                    WriteSeqMsg(MEASUREMENT_ID.MSC, strMsg, MSG_TYPE.ERROR, _currMeasurementMSCSeq);
                    _procMain.SendGemError("[MSC] " + strMsg, 505);
                    if (!bMscAborting) bMscAborting = true;
                    if (!_procJobs._doAbortAutorunThr) _procJobs._doAbortAutorunThr = true;
                    NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N000_END);
                }

                switch (_currMeasurementMSCSeq)
                {
                    case (int)MEASUREMENT_MSC_SEQ.N000_END:
                        CheckWaferRunFinish = false;
                        _procDevice._MscRepeat = false;
                        if (_procJobs._procArm._currArmSeq != (int)ARM_SEQ.N000_END && !_procDevice.IsError)
                            NextSeq(MEASUREMENT_ID.MSC, 501);

                        break;

                    case 1:
                        NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N000_END);
                        break;

                    case (int)MEASUREMENT_MSC_SEQ.N201_PAUSE:
                        break;

                    ////////////////////////////////////////////////////////////////
                    //STOP 동작
                    ////////////////////////////////////////////////////////////////
                    case (int)MEASUREMENT_MSC_SEQ.N301_STOP:
                        WriteSeqMsg(MEASUREMENT_ID.MSC, "STOP SEQUENCE START", MSG_TYPE.WORK);
                        CheckWaferRunFinish = false;
                        _procDevice._MscRepeat = false;
                        if (!bMscAborting) bMscAborting = true;
                        else
                        {
                            strMsg = "Stop Sequence Error";
                            WriteSeqMsg(MEASUREMENT_ID.MSC, strMsg, MSG_TYPE.ERROR, _currMeasurementMSCSeq);
                            _procMain.SendGemError("[MSC] " + strMsg, 501);
                            _procJobs._doAbortAutorunThr = true;
                            NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N000_END);
                            break;
                        }
                        NextSeq(MEASUREMENT_ID.MSC);
                        break;

                    case 302:
                        if (_procDevice.IsError)
                        {
                            strMsg = "Stop Sequence Device Error";
                            WriteSeqMsg(MEASUREMENT_ID.MSC, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementMSCSeq);
                            _procMain.SendGemError("[MSC] " + strMsg, 502);
                            NextSeq(MEASUREMENT_ID.MSC);
                            break;
                        }

                        if (_MeasurementMSC_WaferInfo == null)
                            NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N601_ARM_GET);
                        else if (_ArmSeq._currArmSeq != (int)ARM_SEQ.N000_END)
                            break;
                        else
                            NextSeq(MEASUREMENT_ID.MSC);
                        break;

                    case 303:
                        bMscAborting = false;
                        _procDevice._MscRun = false;
                        WriteSeqMsg(MEASUREMENT_ID.MSC, "STOP SEQUENCE FINISH", MSG_TYPE.WORK);
                        NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N000_END);
                        break;

                    ////////////////////////////////////////////////////////////////
                    //RUN 동작(조건대기)
                    ////////////////////////////////////////////////////////////////
                    case (int)MEASUREMENT_MSC_SEQ.N501_RUN:
                        if (_procJobs._doAbortAutorunThr && !bMscAborting)
                        {
                            NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N301_STOP);
                            break;
                        }

                        if(!bMSCCheckWaferWorking)
                        {
                            NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N000_END);
                            break;
                        }
                        //if (_procJobs.IsRunningAutorun() == _FALSE) break;
                        //if (_procJobs._procLoadport._nowRunPort == LOADPORT_ID.NONE) break;

                        if (!bCheckWaferRun)
                            NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N801_MSC);
                        else if (_MeasurementMSC_WaferInfo == null)
                            NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N601_ARM_GET);
                        else
                            NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N701_ARM_PUT);
                        break;

                    ////////////////////////////////////////////////////////////////
                    //ARM 에서 받기
                    ////////////////////////////////////////////////////////////////
                    case (int)MEASUREMENT_MSC_SEQ.N601_ARM_GET:
                        if (_procJobs._doAbortAutorunThr && !bMscAborting)
                        {
                            NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N301_STOP);
                            break;
                        }

                        if (!bMSCCheckWaferWorking)
                        {
                            NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N000_END);
                            break;
                        }

                        if (_MeasurementMSC_WaferInfo != null)
                        {
                            NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N501_RUN);
                            break;
                        }

                        _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.MSC, "Ready...");
                        _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.MSC, "Ready...");

                        WriteSeqMsg(MEASUREMENT_ID.MSC, "MSC GET READY", MSG_TYPE.WORK);
                        if (_procDevice.MscGetReady() == _FALSE)
                        {
                            //준비안됨 에러
                            strMsg = "Chamber Is GetReady Error";
                            WriteSeqMsg(MEASUREMENT_ID.MSC, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementMSCSeq);
                            _procMain.SendGemError("[MSC] " + strMsg, 541);
                            _procJobs._doAbortAutorunThr = true;
                            NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N301_STOP);
                            break;
                        }
                        WriteSeqMsg(MEASUREMENT_ID.MSC, "MSC GET READY FINISH", MSG_TYPE.WORK);
                        _MeasurementMSC_Communication = MEASUREMENT_MSC_COMMUNICATION.MEASUREMENT_GET_READY;
                        NextSeq(MEASUREMENT_ID.MSC, 611);
                        break;

                    case 611:
                        if (_procJobs._doAbortAutorunThr && !bMscAborting)
                        {
                            _MeasurementMSC_Communication = MEASUREMENT_MSC_COMMUNICATION.MEASUREMENT_NONE;
                            NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N301_STOP);
                            break;
                        }

                        if (_ArmSeq._ArmUpWaferInfo == null && _ArmSeq._ArmDownWaferInfo == null) break;
                        if (_ArmSeq._RunArm != ROBOT_ARM_ID.UP && _ArmSeq._RunArm != ROBOT_ARM_ID.DOWN) break;
                        if (_ArmSeq._ArmCommunication == ARM_COMMUNICATION.ARM_NONE) break;

                        if ((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM1_PUT_MEASUREMENT_MSC_READY) ||
                            (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM2_PUT_MEASUREMENT_MSC_READY))
                            break;

                        _MeasurementMSC_Communication = MEASUREMENT_MSC_COMMUNICATION.MEASUREMENT_GET_CHECK;
                        WriteSeqMsg(MEASUREMENT_ID.MSC, "ARM TO MSC GET START" + _procJobs.WaferInfo(_ArmSeq._RunArm == ROBOT_ARM_ID.UP ? _ArmSeq._ArmUpWaferInfo : _ArmSeq._ArmDownWaferInfo), MSG_TYPE.WORK);
                        NextSeq(MEASUREMENT_ID.MSC);
                        break;

                    case 612:
                        if (_procJobs._doAbortAutorunThr && !bMscAborting)
                        {
                            _MeasurementMSC_Communication = MEASUREMENT_MSC_COMMUNICATION.MEASUREMENT_NONE;
                            NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N301_STOP);
                            break;
                        }

                        if ((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM1_PUT_MEASUREMENT_MSC_FINISH) ||
                            (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM2_PUT_MEASUREMENT_MSC_FINISH))
                            break;
                        if (_MeasurementMSC_WaferInfo == null) break;

                        _MeasurementMSC_Communication = MEASUREMENT_MSC_COMMUNICATION.MEASUREMENT_GET_FINISH;
                        NextSeq(MEASUREMENT_ID.MSC);
                        break;

                    case 613:
                        if (_procJobs._doAbortAutorunThr && !bMscAborting)
                        {
                            _MeasurementMSC_Communication = MEASUREMENT_MSC_COMMUNICATION.MEASUREMENT_NONE;
                            NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N301_STOP);
                            break;
                        }

                        if (_ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM_NONE) break;
                        if (_ArmSeq.CommunicationInterlock) break;

                        _MeasurementMSC_Communication = MEASUREMENT_MSC_COMMUNICATION.MEASUREMENT_NONE;
                        NextSeq(MEASUREMENT_ID.MSC);
                        break;

                    case 614:
                        //if (_procJobs._doAbortAutorunThr && !bMscAborting)
                        //{
                        //    _MeasurementMSC_Communication = MEASUREMENT_MSC_COMMUNICATION.MEASUREMENT_NONE;
                        //    NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N301_STOP);
                        //    break;
                        //}

                        //Gem
                        if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            _procDevice.Gem.SendS6F11_MODULE_WAFER_RECEIVED(_MeasurementMSC_WaferInfo.LoadportId, _MeasurementMSC_WaferInfo.FoupID, _MeasurementMSC_WaferInfo.LotID, MOVE_MODULE_ID.MSC, _MeasurementMSC_WaferInfo.WaferID, _MeasurementMSC_WaferInfo.SlotNum + 1);

                        if (_MeasurementMSC_WaferInfo.MSC_Wafer)
                            _procDevice.WriteRecovery(MOVE_MODULE_ID.MSC, "CHECK_WAFER");
                        else
                            _procDevice.WriteRecovery(MOVE_MODULE_ID.MSC, Enum.GetName(typeof(LOADPORT_ID), _MeasurementMSC_WaferInfo.LoadportId) + "_" + (_MeasurementMSC_WaferInfo.SlotNum + 1).ToString());

                        _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.MSC, "");
                        _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.MSC, "");
                        WriteSeqMsg(MEASUREMENT_ID.MSC, "ARM TO MSC GET FINISH" + _procJobs.WaferInfo(_MeasurementMSC_WaferInfo), MSG_TYPE.WORK);

                        if (_MeasurementMSC_WaferInfo.MeasureOK == 1)
                        {
                            if (CheckWaferFirst)
                                CheckWaferRunFinish = false;
                            else
                                CheckWaferRunFinish = true;

                            if (_procDevice._MscRepeat && _procDevice._nMscNowCount == 0)
                            {
                                _procMain.FormJobs._frmJobsMain.groupChangeEnable(true);
                                CheckWaferFirst = false;
                                CheckWaferRunFinish = false;
                                CheckWaferFirstMass = 0.0;
                                CheckWaferLastMass = 0.0;
                                _procDevice._MscRepeat = false;
                                if (_ArmSeq.bLpmGetStart)
                                    _ArmSeq.bLpmGetStart = false;
                            }

                            NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N801_MSC);
                        }
                        else
                        {
                            if (_machineConfig.MeasureRetryUse)
                            {
                                if (_MeasurementMSC_WaferInfo.WaferRetryCount < _machineConfig.MeasureRetryCount)
                                {
                                    _MeasurementMSC_WaferInfo.WaferRetryCount++;
                                    _MeasurementMSC_WaferInfo.MeasureOK = 0;
                                    _MeasurementMSC_WaferInfo.WBS1_TimeOK = false;
                                    _MeasurementMSC_WaferInfo.WBS1_AlignOK = false;
                                    _MeasurementMSC_WaferInfo.WBS2_TimeOK = false;
                                    _MeasurementMSC_WaferInfo.AlignSeqNum = 0;
                                    _MeasurementMSC_WaferInfo.AlignRemainNum = _MeasurementMSC_WaferInfo.MeasureRecipe.Wbs1SeqNo + _MeasurementMSC_WaferInfo.MeasureRecipe.Wbs2SeqNo;
                                }
                                else
                                {
                                    strMsg = "Check Wafer Measurement Data Error!!";
                                    WriteSeqMsg(MEASUREMENT_ID.MSC, strMsg, MSG_TYPE.ERROR, _currMeasurementMSCSeq);
                                    _procDevice.LoadPortLeft.IsError = true;
                                    _procDevice.LoadPortRight.IsError = true;
                                    _procDevice.RobotArm.IsError = true;
                                    _procJobs._doAbortAutorunThr = true;
                                    _procMain.SendGemError("[MSC] " + strMsg, 551);
                                    NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N301_STOP);
                                    break;
                                }

                                NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N701_ARM_PUT);
                            }
                            else
                                NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N801_MSC);
                        }
                        break;

                    ////////////////////////////////////////////////////////////////
                    //ARM 으로 보내기
                    ////////////////////////////////////////////////////////////////
                    case (int)MEASUREMENT_MSC_SEQ.N701_ARM_PUT:
                        if (_procJobs._doAbortAutorunThr && !bMscAborting)
                        {
                            NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N301_STOP);
                            break;
                        }

                        if (!bMSCCheckWaferWorking)
                        {
                            NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N000_END);
                            break;
                        }

                        if (_MeasurementMSC_WaferInfo == null)
                        {
                            NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N501_RUN);
                            break;
                        }

                        if (!bCheckWaferRun)
                        {
                            NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N501_RUN);
                            break;
                        }

                        NextSeq(MEASUREMENT_ID.MSC);
                        break;

                    case 702:
                        WriteSeqMsg(MEASUREMENT_ID.MSC, "MSC PUT READY", MSG_TYPE.WORK);
                        if (_procDevice.MscPutReady() == _FALSE)
                        {
                            //준비안됨 에러
                            strMsg = "Chamber Is PutReady Error";
                            WriteSeqMsg(MEASUREMENT_ID.MSC, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementMSCSeq);
                            _procMain.SendGemError("[MSC] " + strMsg, 561);
                            _procJobs._doAbortAutorunThr = true;
                            _procDevice.Motion.ErrorDescription = strMsg;
                            NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N301_STOP);
                            break;
                        }
                        WriteSeqMsg(MEASUREMENT_ID.MSC, "MSC PUT READY FINISH", MSG_TYPE.WORK);
                        _MeasurementMSC_Communication = MEASUREMENT_MSC_COMMUNICATION.MEASUREMENT_PUT_READY;
                        NextSeq(MEASUREMENT_ID.MSC, 711);
                        break;

                    case 711:
                        if (_procJobs._doAbortAutorunThr && !bMscAborting)
                        {
                            _MeasurementMSC_Communication = MEASUREMENT_MSC_COMMUNICATION.MEASUREMENT_NONE;
                            NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N301_STOP);
                            break;
                        }

                        if (_ArmSeq._RunArm != ROBOT_ARM_ID.UP && _ArmSeq._RunArm != ROBOT_ARM_ID.DOWN) break;
                        if (_ArmSeq._ArmCommunication == ARM_COMMUNICATION.ARM_NONE) break;

                        if ((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM1_GET_MEASUREMENT_MSC_READY) ||
                            (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM2_GET_MEASUREMENT_MSC_READY))
                            break;

                        _MeasurementMSC_Communication = MEASUREMENT_MSC_COMMUNICATION.MEASUREMENT_PUT_CHECK;
                        WriteSeqMsg(MEASUREMENT_ID.MSC, "MSC TO ARM PUT START" + _procJobs.WaferInfo(_MeasurementMSC_WaferInfo), MSG_TYPE.WORK);
                        CheckWaferRunFinish = false;
                        NextSeq(MEASUREMENT_ID.MSC);
                        break;

                    case 712:
                        if (_procJobs._doAbortAutorunThr && !bMscAborting && (_ArmSeq.bAborting || _ArmSeq._currArmSeq == 0))
                        {
                            _MeasurementMSC_Communication = MEASUREMENT_MSC_COMMUNICATION.MEASUREMENT_NONE;
                            NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N301_STOP);
                            break;
                        }
                        if ((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM1_GET_MEASUREMENT_MSC_FINISH) ||
                            (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM2_GET_MEASUREMENT_MSC_FINISH))
                            break;

                        _MeasurementMSC_Communication = MEASUREMENT_MSC_COMMUNICATION.MEASUREMENT_PUT_FINISH;

                        //Gem
                        if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            _procDevice.Gem.SendS6F11_MODULE_WAFER_REMOVED(_MeasurementMSC_WaferInfo.LoadportId, _MeasurementMSC_WaferInfo.FoupID, _MeasurementMSC_WaferInfo.LotID, MOVE_MODULE_ID.MSC, _MeasurementMSC_WaferInfo.WaferID, _MeasurementMSC_WaferInfo.SlotNum + 1);

                        if (_ArmSeq._RunArm == ROBOT_ARM_ID.UP)
                        {
                            //Wafer Info
                            _ArmSeq._ArmUpWaferInfo = _MeasurementMSC_WaferInfo;
                            _ArmSeq._ArmUpWaferInfo.PosInfo = WAFER_POS_INFO.ARM_UP;
                            _MeasurementMSC_WaferInfo = null;
                        }
                        else
                        {
                            //Wafer Info
                            _ArmSeq._ArmDownWaferInfo = _MeasurementMSC_WaferInfo;
                            _ArmSeq._ArmDownWaferInfo.PosInfo = WAFER_POS_INFO.ARM_DOWN;
                            _MeasurementMSC_WaferInfo = null;
                        }

                        NextSeq(MEASUREMENT_ID.MSC);
                        break;

                    case 713:
                        if (_procJobs._doAbortAutorunThr && !bMscAborting)
                        {
                            _MeasurementMSC_Communication = MEASUREMENT_MSC_COMMUNICATION.MEASUREMENT_NONE;
                            NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N301_STOP);
                            break;
                        }

                        if (_ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM_NONE) break;
                        if (_ArmSeq.CommunicationInterlock) break;

                        _MeasurementMSC_Communication = MEASUREMENT_MSC_COMMUNICATION.MEASUREMENT_NONE;
                        NextSeq(MEASUREMENT_ID.MSC);
                        break;

                    case 714:
                        //if (_procJobs._doAbortAutorunThr && !bMscAborting)
                        //{
                        //    _MeasurementMSC_Communication = MEASUREMENT_MSC_COMMUNICATION.MEASUREMENT_NONE;
                        //    NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N301_STOP);
                        //    break;
                        //}

                        _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.MSC, "");
                        _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.MSC, "");
                        _procDevice.WriteRecovery(MOVE_MODULE_ID.MSC, "NO_WAFER");
                        WriteSeqMsg(MEASUREMENT_ID.MSC, "MSC TO ARM PUT FINISH" + _procJobs.WaferInfo(_ArmSeq._RunArm == ROBOT_ARM_ID.UP ? _ArmSeq._ArmUpWaferInfo : _ArmSeq._ArmDownWaferInfo), MSG_TYPE.WORK);
                        NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N501_RUN);
                        break;

                    ////////////////////////////////////////////////////////////////
                    //MSC
                    ////////////////////////////////////////////////////////////////
                    case (int)MEASUREMENT_MSC_SEQ.N801_MSC:
                        if (_procJobs._doAbortAutorunThr && !bMscAborting)
                        {
                            NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N301_STOP);
                            break;
                        }

                        if (!bMSCCheckWaferWorking)
                        {
                            NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N000_END);
                            break;
                        }

                        if (_MeasurementMSC_WaferInfo == null)
                        {
                            NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N501_RUN);
                            break;
                        }

                        //조건부 끄기
                        _machineConfig = _procMain.ProcSetup.GetMachineConfig();

                        if (_machineConfig.IonUse)
                        {
                            if (_procMain.ProcDevice.DioStates.D307_DI_IONIZER1_ALARM)
                            {
                                strMsg = "Check The Ionizer1 Alarm";
                                WriteSeqMsg(MEASUREMENT_ID.MSC, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementMSCSeq);
                                _procMain.SendGemError("[MSC] " + strMsg, 862);
                                //_procJobs._doAbortAutorunThr = true;
                                //NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N301_STOP);
                                break;
                            }

                            if (_procMain.ProcDevice.DioStates.D309_DI_IONIZER2_ALARM)
                            {
                                strMsg = "Check The Ionizer2 Alarm";
                                WriteSeqMsg(MEASUREMENT_ID.MSC, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementMSCSeq);
                                _procMain.SendGemError("[MSC] " + strMsg, 863);
                                //_procJobs._doAbortAutorunThr = true;
                                //NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N301_STOP);
                                break;
                            }

                            _procDevice.IonizerOn(AXT_BOOLEAN.FALSE);
                            Thread.Sleep(100);

                            _procMain.ProcDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_3.DO_IONIZER1_REMOTE, AXT_BOOLEAN.TRUE);
                            Thread.Sleep(500);
                            //if (_procMain.ProcDevice.DioStates.D306_DI_IONIZER1_RUN_STATE)
                            //{
                            //    strMsg = "Check The Ionizer1 Stop State";
                            //    WriteSeqMsg(MEASUREMENT_ID.MSC, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementMSCSeq);
                            //    _procMain.SendGemError("[MSC] " + strMsg, 866);
                            //    //_procJobs._doAbortAutorunThr = true;
                            //    //NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N301_STOP);
                            //    break;
                            //}

                            _procMain.ProcDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_3.DO_IONIZER2_REMOTE, AXT_BOOLEAN.TRUE);
                            Thread.Sleep(500);
                            //if (_procMain.ProcDevice.DioStates.D308_DI_IONIZER2_RUN_STATE)
                            //{
                            //    strMsg = "Check The Ionizer2 Stop State";
                            //    WriteSeqMsg(MEASUREMENT_ID.MSC, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementMSCSeq);
                            //    _procMain.SendGemError("[MSC] " + strMsg, 867);
                            //    //_procJobs._doAbortAutorunThr = true;
                            //    //NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N301_STOP);
                            //    break;
                            //}
                        }

                        _procMain._TowerState.Green_State = SYSTEM_STATE_GREEN.STOP;

                        NextSeq(MEASUREMENT_ID.MSC);
                        break;

                    case 802:
                        if (_procJobs._doAbortAutorunThr && !bMscAborting)
                        {
                            NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N301_STOP);
                            break;
                        }

                        if (!bCheckWaferRun)
                        {
                            bCheckWaferRun = _procDevice._MscRun;
                            break;
                        }

                        _MeasurementMSC_WaferInfo.FoupID = string.Empty;
                        _MeasurementMSC_WaferInfo.LotID = "Check Wafer";
                        _MeasurementMSC_WaferInfo.WaferID = "Check Wafer";
                        _MeasurementMSC_WaferInfo.RecipeName = "CHECKWAFER";
                        _MeasurementMSC_WaferInfo.WaferRetryCount = 0;
                        _MeasurementMSC_WaferInfo.MeasureRecipe = _procMain.ProcRecipe.GetCheckWaferRecipeModel();
                        _MeasurementMSC_WaferInfo.SlotNum = 0;
                        _MeasurementMSC_WaferInfo.MeasureOK = 0;
                        _MeasurementMSC_WaferInfo.WBS1_TimeOK = false;
                        _MeasurementMSC_WaferInfo.WBS1_AlignOK = false;
                        _MeasurementMSC_WaferInfo.WBS2_TimeOK = false;
                        _MeasurementMSC_WaferInfo.MSC_Wafer = true;
                        _MeasurementMSC_WaferInfo.AlignSeqNum = 0;
                        _MeasurementMSC_WaferInfo.AlignRemainNum = _MeasurementMSC_WaferInfo.MeasureRecipe.Wbs1SeqNo + _MeasurementMSC_WaferInfo.MeasureRecipe.Wbs2SeqNo;
                        _MeasurementMSC_WaferInfo.PosInfo = WAFER_POS_INFO.MEASUREMENT_MSC;
                        _MeasurementMSC_WaferInfo.LoadportId = LOADPORT_ID.NONE;

                        //켜기
                        _machineConfig = _procMain.ProcSetup.GetMachineConfig();

                        if (_machineConfig.IonUse)
                        {
                            if (_procMain.ProcDevice.DioStates.D307_DI_IONIZER1_ALARM)
                            {
                                strMsg = "Check The Ionizer1 Alarm";
                                WriteSeqMsg(MEASUREMENT_ID.MSC, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementMSCSeq);
                                _procMain.SendGemError("[MSC] " + strMsg, 862);
                                //_procJobs._doAbortAutorunThr = true;
                                //NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N301_STOP);
                                break;
                            }

                            if (_procMain.ProcDevice.DioStates.D309_DI_IONIZER2_ALARM)
                            {
                                strMsg = "Check The Ionizer2 Alarm";
                                WriteSeqMsg(MEASUREMENT_ID.MSC, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementMSCSeq);
                                _procMain.SendGemError("[MSC] " + strMsg, 863);
                                //_procJobs._doAbortAutorunThr = true;
                                //NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N301_STOP);
                                break;
                            }
                            
                            _procDevice.IonizerOn(AXT_BOOLEAN.TRUE);
                            Thread.Sleep(100);

                            _procMain.ProcDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_3.DO_IONIZER1_REMOTE, AXT_BOOLEAN.FALSE);
                            Thread.Sleep(500);
                            //if (!_procMain.ProcDevice.DioStates.D306_DI_IONIZER1_RUN_STATE)
                            //{
                            //    strMsg = "Check The Ionizer1 Run State";
                            //    WriteSeqMsg(MEASUREMENT_ID.MSC, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementMSCSeq);
                            //    _procMain.SendGemError("[MSC] " + strMsg, 864);
                            //    //_procJobs._doAbortAutorunThr = true;
                            //    //NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N301_STOP);
                            //    break;
                            //}
                            
                            _procMain.ProcDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_3.DO_IONIZER2_REMOTE, AXT_BOOLEAN.FALSE);
                            Thread.Sleep(500);
                            //if (!_procMain.ProcDevice.DioStates.D308_DI_IONIZER2_RUN_STATE)
                            //{
                            //    strMsg = "Check The Ionizer2 Run State";
                            //    WriteSeqMsg(MEASUREMENT_ID.MSC, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementMSCSeq);
                            //    _procMain.SendGemError("[MSC] " + strMsg, 865);
                            //    //_procJobs._doAbortAutorunThr = true;
                            //    //NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N301_STOP);
                            //    break;
                            //}
                        }

                        _procMain._TowerState.Green_State = SYSTEM_STATE_GREEN.RUN;

                        _procDevice.SetMeasurementWaferIn(MEASUREMENT_ID.MSC, WAFER_POS_STATUS.ON_WAFER);
                        _procDevice._nMscNowCount++;
                        NextSeq(MEASUREMENT_ID.MSC, (int)MEASUREMENT_MSC_SEQ.N501_RUN);
                        break;
                }
            }
            catch
            {
                string strMsg = string.Format("Sequence Error({0})", _currMeasurementMSCSeq);
                WriteSeqMsg(MEASUREMENT_ID.MSC, strMsg, MSG_TYPE.ERROR);
                _procMain.SendGemError("[MSC] " + strMsg, 599);
            }
        }

        public void MeasurementWBS2ThreadSeq()
        {
            try
            {
                string strMsg = string.Empty;
                if (_procDevice.runInitializing) return;
                if (!_procDevice.CheckIsInitialized() && !bWbs2Aborting)
                {
                    strMsg = "EFEM Is Not Initialized.";
                    WriteSeqMsg(MEASUREMENT_ID.WBS2, strMsg, MSG_TYPE.ERROR, _currMeasurementWBS2Seq);
                    _procMain.SendGemError("[WBS2] " + strMsg, 605);
                    if (!bWbs2Aborting) bWbs2Aborting = true;
                    if (!_procJobs._doAbortAutorunThr) _procJobs._doAbortAutorunThr = true;
                    NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N000_END);
                }

                switch (_currMeasurementWBS2Seq)
                {
                    case (int)MEASUREMENT_WBS2_SEQ.N000_END:
                        break;

                    case 1:
                        NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N000_END);
                        break;

                    case (int)MEASUREMENT_WBS2_SEQ.N201_PAUSE:
                        break;

                    ////////////////////////////////////////////////////////////////
                    //STOP 동작
                    ////////////////////////////////////////////////////////////////
                    case (int)MEASUREMENT_WBS2_SEQ.N301_STOP:
                        WriteSeqMsg(MEASUREMENT_ID.WBS2, "STOP SEQUENCE START", MSG_TYPE.WORK);
                        if (_procMain._TowerState.Main_State != SYSTEM_STATE_MAIN.PRE_STOP) _procMain._TowerState.Main_State = SYSTEM_STATE_MAIN.PRE_STOP;
                        if (!bWbs2Aborting) bWbs2Aborting = true;
                        else
                        {
                            strMsg = "Stop Sequence Error";
                            WriteSeqMsg(MEASUREMENT_ID.WBS2, strMsg, MSG_TYPE.ERROR, _currMeasurementWBS2Seq);
                            _procMain.SendGemError("[WBS2] " + strMsg, 601);
                            _procJobs._doAbortAutorunThr = true;
                            NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N000_END);
                            break;
                        }
                        NextSeq(MEASUREMENT_ID.WBS2);
                        break;

                    case 302:
                        if (_procDevice.IsError)
                        {
                            strMsg = "Stop Sequence Device Error";
                            WriteSeqMsg(MEASUREMENT_ID.WBS2, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementWBS2Seq);
                            _procMain.SendGemError("[WBS2] " + strMsg, 602);
                            NextSeq(MEASUREMENT_ID.WBS2);
                            break;
                        }

                        if (_MeasurementWBS2_WaferInfo != null)
                            NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N701_ARM_PUT);
                        else if (_ArmSeq._currArmSeq != (int)ARM_SEQ.N000_END)
                            break;
                        else
                            NextSeq(MEASUREMENT_ID.WBS2);

                        break;

                    case 303:
                        bWbs2Aborting = false;
                        WriteSeqMsg(MEASUREMENT_ID.WBS2, "STOP SEQUENCE FINISH", MSG_TYPE.WORK);
                        NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N000_END);
                        break;

                    ////////////////////////////////////////////////////////////////
                    //RUN 동작(조건대기)
                    ////////////////////////////////////////////////////////////////
                    case (int)MEASUREMENT_WBS2_SEQ.N501_RUN:
                        if (_procJobs._doAbortAutorunThr && !bWbs2Aborting)
                        {
                            NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N301_STOP);
                            break;
                        }

                        if (_procJobs.IsRunningAutorun() == _FALSE && !bCheckWaferRun) break;
                        //if (_procJobs._procLoadport._nowRunPort == LOADPORT_ID.NONE) break;

                        if (_MeasurementWBS2_WaferInfo == null)
                            NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N601_ARM_GET);
                        else
                            NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N701_ARM_PUT);
                        break;

                    ////////////////////////////////////////////////////////////////
                    //ARM 에서 받기
                    ////////////////////////////////////////////////////////////////
                    case (int)MEASUREMENT_WBS2_SEQ.N601_ARM_GET:
                        if (_procJobs._doAbortAutorunThr && !bWbs2Aborting)
                        {
                            NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N301_STOP);
                            break;
                        }

                        if (_MeasurementWBS2_WaferInfo != null)
                        {
                            NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N501_RUN);
                            break;
                        }
                        bool bVacuum = false;
                        if(_procJobs._procLoadport._nowRunPort != LOADPORT_ID.NONE)
                        {
                            bVacuum = _procJobs._procLoadport._nowRunPort == LOADPORT_ID.LEFT ? _procJobs._procLoadport._LeftFoupInfo.MeasureRecipe.Wbs2UseVacuum : _procJobs._procLoadport._RightFoupInfo.MeasureRecipe.Wbs2UseVacuum;
                        }
                        else
                            bVacuum = _procMain.ProcRecipe.GetCheckWaferRecipeModel().Wbs2UseVacuum;

                        _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.WBS2, "Ready...");
                        _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.WBS2, "Ready...");
                        WriteSeqMsg(MEASUREMENT_ID.WBS2, "WBS2 GET READY", MSG_TYPE.WORK);
                        if (_procDevice.Wbs2GetReady(bVacuum) == _FALSE)
                        {
                            //준비안됨 에러
                            strMsg = "Chamber Is GetReady Error";
                            WriteSeqMsg(MEASUREMENT_ID.WBS2, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementWBS2Seq);
                            _procMain.SendGemError("[WBS2] " + strMsg, 641);
                            _procJobs._doAbortAutorunThr = true;
                            NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N301_STOP);
                            break;
                        }
                        WriteSeqMsg(MEASUREMENT_ID.WBS2, "WBS2 GET READY FINISH", MSG_TYPE.WORK);
                        _MeasurementWBS2_Communication = MEASUREMENT_WBS2_COMMUNICATION.MEASUREMENT_GET_READY;
                        NextSeq(MEASUREMENT_ID.WBS2, 611);
                        break;

                    case 611:
                        if (_procJobs._doAbortAutorunThr && !bWbs2Aborting)
                        {
                            _MeasurementWBS2_Communication = MEASUREMENT_WBS2_COMMUNICATION.MEASUREMENT_NONE;
                            NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N301_STOP);
                            break;
                        }

                        if (((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmUpWaferInfo == null) || (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmDownWaferInfo == null)) && bWbs2Aborting)
                        {
                            _MeasurementWBS2_Communication = MEASUREMENT_WBS2_COMMUNICATION.MEASUREMENT_NONE;
                            NextSeq(MEASUREMENT_ID.WBS2, 302);
                            break;
                        }

                        if (_ArmSeq._ArmUpWaferInfo == null && _ArmSeq._ArmDownWaferInfo == null) break;
                        if (_ArmSeq._RunArm != ROBOT_ARM_ID.UP && _ArmSeq._RunArm != ROBOT_ARM_ID.DOWN) break;
                        if (_ArmSeq._ArmCommunication == ARM_COMMUNICATION.ARM_NONE) break;

                        if ((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM1_PUT_MEASUREMENT_WBS2_READY) ||
                            (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM2_PUT_MEASUREMENT_WBS2_READY)) break;

                        _MeasurementWBS2_Communication = MEASUREMENT_WBS2_COMMUNICATION.MEASUREMENT_GET_CHECK;
                        WriteSeqMsg(MEASUREMENT_ID.WBS2, "ARM TO WBS2 GET START" + _procJobs.WaferInfo(_ArmSeq._RunArm == ROBOT_ARM_ID.UP ? _ArmSeq._ArmUpWaferInfo : _ArmSeq._ArmDownWaferInfo), MSG_TYPE.WORK);
                        if ((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmUpWaferInfo != null && _ArmSeq._ArmUpWaferInfo.MeasureRecipe.Wbs2UseVacuum) ||
                            (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmDownWaferInfo != null && _ArmSeq._ArmDownWaferInfo.MeasureRecipe.Wbs2UseVacuum))
                            NextSeq(MEASUREMENT_ID.WBS2);
                        else
                            NextSeq(MEASUREMENT_ID.WBS2, 613);

                        break;

                    case 612:
                        if (_procJobs._doAbortAutorunThr && !bWbs2Aborting)
                        {
                            _MeasurementWBS2_Communication = MEASUREMENT_WBS2_COMMUNICATION.MEASUREMENT_NONE;
                            NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N301_STOP);
                            break;
                        }

                        WriteSeqMsg(MEASUREMENT_ID.WBS2, "WBS2 VACUUM ON", MSG_TYPE.WORK);
                        if (_procDevice.Wbs2VacuumOn(AXT_BOOLEAN.TRUE) == _FALSE)
                        {
                            strMsg = "Chamber Is VacuumOn Error";
                            WriteSeqMsg(MEASUREMENT_ID.WBS2, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementWBS2Seq);
                            _procMain.SendGemError("[WBS2] " + strMsg, 652);
                            _procJobs._doAbortAutorunThr = true;
                            NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N301_STOP);
                            break;
                        }
                        WriteSeqMsg(MEASUREMENT_ID.WBS2, "WBS2 VACUUM ON FINISH", MSG_TYPE.WORK);
                        NextSeq(MEASUREMENT_ID.WBS2);
                        break;

                    case 613:
                        if (_procJobs._doAbortAutorunThr && !bWbs2Aborting)
                        {
                            _MeasurementWBS2_Communication = MEASUREMENT_WBS2_COMMUNICATION.MEASUREMENT_NONE;
                            NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N301_STOP);
                            break;
                        }

                        if ((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM1_PUT_MEASUREMENT_WBS2_FINISH) ||
                            (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM2_PUT_MEASUREMENT_WBS2_FINISH)) break;
                        if (_MeasurementWBS2_WaferInfo == null) break;

                        _MeasurementWBS2_Communication = MEASUREMENT_WBS2_COMMUNICATION.MEASUREMENT_GET_FINISH;
                        NextSeq(MEASUREMENT_ID.WBS2);
                        break;

                    case 614:
                        if (_procJobs._doAbortAutorunThr && !bWbs2Aborting)
                        {
                            _MeasurementWBS2_Communication = MEASUREMENT_WBS2_COMMUNICATION.MEASUREMENT_NONE;
                            NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N301_STOP);
                            break;
                        }

                        if (_ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM_NONE) break;
                        if (_ArmSeq.CommunicationInterlock) break;

                        _MeasurementWBS2_Communication = MEASUREMENT_WBS2_COMMUNICATION.MEASUREMENT_NONE;
                        NextSeq(MEASUREMENT_ID.WBS2);
                        break;

                    case 615:
                        //if (_procJobs._doAbortAutorunThr && !bWbs2Aborting)
                        //{
                        //    _MeasurementWBS2_Communication = MEASUREMENT_WBS2_COMMUNICATION.MEASUREMENT_NONE;
                        //    NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N301_STOP);
                        //    break;
                        //}
                        
                        //Gem
                        if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            _procDevice.Gem.SendS6F11_MODULE_WAFER_RECEIVED(_MeasurementWBS2_WaferInfo.LoadportId, _MeasurementWBS2_WaferInfo.FoupID, _MeasurementWBS2_WaferInfo.LotID, MOVE_MODULE_ID.WBS2, _MeasurementWBS2_WaferInfo.WaferID, _MeasurementWBS2_WaferInfo.SlotNum + 1);

                        if (_MeasurementWBS2_WaferInfo.MSC_Wafer)
                            _procDevice.WriteRecovery(MOVE_MODULE_ID.WBS2, "CHECK_WAFER");
                        else
                            _procDevice.WriteRecovery(MOVE_MODULE_ID.WBS2, Enum.GetName(typeof(LOADPORT_ID), _MeasurementWBS2_WaferInfo.LoadportId) + "_" + (_MeasurementWBS2_WaferInfo.SlotNum + 1).ToString());

                        _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.WBS2, "");
                        _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.WBS2, "");
                        WriteSeqMsg(MEASUREMENT_ID.WBS2, "ARM TO WBS2 GET FINISH" + _procJobs.WaferInfo(_MeasurementWBS2_WaferInfo), MSG_TYPE.WORK);
                        NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N801_WBS2);
                        break;

                    ////////////////////////////////////////////////////////////////
                    //ARM 으로 보내기
                    ////////////////////////////////////////////////////////////////
                    case (int)MEASUREMENT_WBS2_SEQ.N701_ARM_PUT:
                        if (_procJobs._doAbortAutorunThr && !bWbs2Aborting)
                        {
                            NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N301_STOP);
                            break;
                        }

                        if (_MeasurementWBS2_WaferInfo == null)
                        {
                            NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N501_RUN);
                            break;
                        }

                        if (!bWbs2Aborting && !_MeasurementWBS2_WaferInfo.WBS2_TimeOK)
                        {
                            NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N801_WBS2);
                            break;
                        }

                        NextSeq(MEASUREMENT_ID.WBS2);
                        break;

                    case 702:
                        if (_procJobs._doAbortAutorunThr && !bWbs2Aborting)
                        {
                            NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N301_STOP);
                            break;
                        }
                        
                        if (_MeasurementWBS2_WaferInfo.AlignRemainNum == 0 && !_procJobs._doAbortAutorunThr && !calFinish) break;

                        WriteSeqMsg(MEASUREMENT_ID.WBS2, "WBS2 PUT READY", MSG_TYPE.WORK);
                        if (_procDevice.Wbs2PutReady() == _FALSE)
                        {
                            //준비안됨 에러
                            strMsg = "Chamber Is PutReady Error";
                            WriteSeqMsg(MEASUREMENT_ID.WBS2, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementWBS2Seq);
                            _procMain.SendGemError("[WBS2] " + strMsg, 661);
                            _procJobs._doAbortAutorunThr = true;
                            _procDevice.Motion.ErrorDescription = strMsg;
                            NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N301_STOP);
                            break;
                        }
                        WriteSeqMsg(MEASUREMENT_ID.WBS2, "WBS2 PUT READY FINISH", MSG_TYPE.WORK);
                        _MeasurementWBS2_Communication = MEASUREMENT_WBS2_COMMUNICATION.MEASUREMENT_PUT_READY;
                        NextSeq(MEASUREMENT_ID.WBS2, 711);
                        break;

                    case 711:
                        if (_procJobs._doAbortAutorunThr && !bWbs2Aborting)
                        {
                            _MeasurementWBS2_Communication = MEASUREMENT_WBS2_COMMUNICATION.MEASUREMENT_NONE;
                            NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N301_STOP);
                            break;
                        }

                        if (_ArmSeq._RunArm != ROBOT_ARM_ID.UP && _ArmSeq._RunArm != ROBOT_ARM_ID.DOWN) break;
                        if (_ArmSeq._ArmCommunication == ARM_COMMUNICATION.ARM_NONE) break;

                        if ((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM1_GET_MEASUREMENT_WBS2_READY) ||
                            (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM2_GET_MEASUREMENT_WBS2_READY))
                            break;

                        _MeasurementWBS2_Communication = MEASUREMENT_WBS2_COMMUNICATION.MEASUREMENT_PUT_CHECK;
                        WriteSeqMsg(MEASUREMENT_ID.WBS2, "WBS2 TO ARM PUT START" + _procJobs.WaferInfo(_MeasurementWBS2_WaferInfo), MSG_TYPE.WORK);
                        _MeasurementWBS2_WaferInfo.Time.ARM_WBS2ToRobot_Move_StartTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                        NextSeq(MEASUREMENT_ID.WBS2);
                        break;

                    case 712:
                        if (_procJobs._doAbortAutorunThr && !bWbs2Aborting && (_ArmSeq.bAborting || _ArmSeq._currArmSeq == 0))
                        {
                            _MeasurementWBS2_Communication = MEASUREMENT_WBS2_COMMUNICATION.MEASUREMENT_NONE;
                            NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N301_STOP);
                            break;
                        }
                        if ((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM1_GET_MEASUREMENT_WBS2_FINISH) ||
                            (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM2_GET_MEASUREMENT_WBS2_FINISH))
                            break;

                        _MeasurementWBS2_Communication = MEASUREMENT_WBS2_COMMUNICATION.MEASUREMENT_PUT_FINISH;
                        _MeasurementWBS2_WaferInfo.Time.ARM_WBS2ToRobot_Move_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");

                        //Gem
                        if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            _procDevice.Gem.SendS6F11_MODULE_WAFER_REMOVED(_MeasurementWBS2_WaferInfo.LoadportId, _MeasurementWBS2_WaferInfo.FoupID, _MeasurementWBS2_WaferInfo.LotID, MOVE_MODULE_ID.WBS2, _MeasurementWBS2_WaferInfo.WaferID, _MeasurementWBS2_WaferInfo.SlotNum + 1);

                        if (_ArmSeq._RunArm == ROBOT_ARM_ID.UP)
                        {
                            //Wafer Info
                            _ArmSeq._ArmUpWaferInfo = _MeasurementWBS2_WaferInfo;
                            _ArmSeq._ArmUpWaferInfo.PosInfo = WAFER_POS_INFO.ARM_UP;
                            _MeasurementWBS2_WaferInfo = null;
                        }
                        else
                        {
                            //Wafer Info
                            _ArmSeq._ArmDownWaferInfo = _MeasurementWBS2_WaferInfo;
                            _ArmSeq._ArmDownWaferInfo.PosInfo = WAFER_POS_INFO.ARM_DOWN;
                            _MeasurementWBS2_WaferInfo = null;
                        }

                        NextSeq(MEASUREMENT_ID.WBS2);
                        break;

                    case 713:
                        if (_procJobs._doAbortAutorunThr && !bWbs2Aborting)
                        {
                            _MeasurementWBS2_Communication = MEASUREMENT_WBS2_COMMUNICATION.MEASUREMENT_NONE;
                            NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N301_STOP);
                            break;
                        }

                        if (_ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM_NONE) break;
                        if (_ArmSeq.CommunicationInterlock) break;

                        _MeasurementWBS2_Communication = MEASUREMENT_WBS2_COMMUNICATION.MEASUREMENT_NONE;
                        NextSeq(MEASUREMENT_ID.WBS2);
                        break;

                    case 714:
                        //if (_procJobs._doAbortAutorunThr && !bWbs2Aborting)
                        //{
                        //    _MeasurementWBS2_Communication = MEASUREMENT_WBS2_COMMUNICATION.MEASUREMENT_NONE;
                        //    NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N301_STOP);
                        //    break;
                        //}

                        _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.WBS2, "");
                        _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.WBS2, "");
                        _procDevice.WriteRecovery(MOVE_MODULE_ID.WBS2, "NO_WAFER");
                        WriteSeqMsg(MEASUREMENT_ID.WBS2, "WBS2 TO ARM PUT FINISH" + _procJobs.WaferInfo(_ArmSeq._RunArm == ROBOT_ARM_ID.UP ? _ArmSeq._ArmUpWaferInfo : _ArmSeq._ArmDownWaferInfo), MSG_TYPE.WORK);
                        if (bWbs2Aborting) NextSeq(MEASUREMENT_ID.WBS2, 302);
                        else NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N501_RUN);
                        break;

                    ////////////////////////////////////////////////////////////////
                    //WBS2
                    ////////////////////////////////////////////////////////////////
                    case (int)MEASUREMENT_WBS2_SEQ.N801_WBS2:
                        if (_procJobs._doAbortAutorunThr && !bWbs2Aborting)
                        {
                            NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N301_STOP);
                            break;

                        }
                        
                        if (_MeasurementWBS2_WaferInfo.WBS2_TimeOK)
                        {
                            NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N501_RUN);
                            break;
                        }
                        
                        if (_procDevice.Wbs2InWaferCheck() == _FALSE)
                        {
                            strMsg = "Chamber Is In Wafer Error";
                            WriteSeqMsg(MEASUREMENT_ID.WBS2, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementWBS2Seq);
                            _procMain.SendGemError("[WBS2] " + strMsg, 651);
                            _procJobs._doAbortAutorunThr = true;
                            _procDevice.Motion.ErrorDescription = strMsg;
                            NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N301_STOP);
                            break;
                        }
                        Wbs2VacuumCheckTimeReset();
                        NextSeq(MEASUREMENT_ID.WBS2);
                        break;

                    case 802:
                        if (_MeasurementWBS2_WaferInfo.MeasureRecipe.Wbs2UseVacuum && !_procJobs.bDryRun)
                        {
                            if (Wbs2VacuumTimeCheck() > 5) //5초
                            {
                                Wbs2VacuumCheckTimeReset();
                                _procDevice.IsError = true;
                                _procDevice.ErrorDescription = "WBS2 Chamber Vacuum Check Error! Please Check!";
                                strMsg = "Chamber Is Vacuum Error";
                                _procJobs._doAbortAutorunThr = true;
                                _procDevice.Motion.ErrorDescription = strMsg;
                                WriteSeqMsg(MEASUREMENT_ID.WBS2, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementWBS2Seq);
                                _procMain.SendGemError("[WBS2] " + strMsg, 653);
                                //_procJobs._doAbortAutorunThr = true;
                                //_procDevice.Motion.ErrorDescription = strMsg;
                                NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N301_STOP);
                                break;
                            }
                            if (!_procDevice.DioStates.D304_DI_WBS2_Chamber_Wafer_Vacuum_OK == true) break;

                            //if(_procDevice.Wbs2VacuumCheck() == _FALSE)
                            //{
                            //    strMsg = "Chamber Is Vacuum Error";
                            //    WriteSeqMsg(MEASUREMENT_ID.WBS2, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementWBS2Seq);
                            //    _procMain.SendGemError("[WBS2] " + strMsg, 653);
                            //    _procJobs._doAbortAutorunThr = true;
                            //    _procDevice.Motion.ErrorDescription = strMsg;
                            //    NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N301_STOP);
                            //    break;
                            //}
                        }

                        //Gem
                        if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            _procDevice.Gem.SendS6F11_MODULE_WAFER_PROCESS_START(_MeasurementWBS2_WaferInfo.LoadportId, _MeasurementWBS2_WaferInfo.FoupID, _MeasurementWBS2_WaferInfo.LotID, MOVE_MODULE_ID.WBS2, _MeasurementWBS2_WaferInfo.WaferID, _MeasurementWBS2_WaferInfo.SlotNum + 1);

                        WriteSeqMsg(MEASUREMENT_ID.WBS2, "WBS2 RUN START", MSG_TYPE.WORK);
                        _MeasurementWBS2_WaferInfo.Time.WBS2_Process_StartTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                        swWbs2.Restart();
                        TimeReset(MEASUREMENT_ID.WBS2);
                        NextSeq(MEASUREMENT_ID.WBS2);
                        break;

                    case 803:
                        double fTime = TimeOutCheck(MEASUREMENT_ID.WBS2);
                        if (fTime > _MeasurementWBS2_WaferInfo.MeasureRecipe.Wbs2ProcTime)
                        {
                            _MeasurementWBS2_WaferInfo.WBS2_TimeOK = true;
                            _MeasurementWBS2_WaferInfo.AlignSeqNum = _MeasurementWBS2_WaferInfo.MeasureRecipe.Wbs2SeqNo;
                            _MeasurementWBS2_WaferInfo.AlignRemainNum -= _MeasurementWBS2_WaferInfo.MeasureRecipe.Wbs2SeqNo;

                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                _procDevice.Gem.SendS6F11_MODULE_WAFER_PROCESS_END(_MeasurementWBS2_WaferInfo.LoadportId, _MeasurementWBS2_WaferInfo.FoupID, _MeasurementWBS2_WaferInfo.LotID, MOVE_MODULE_ID.WBS2, _MeasurementWBS2_WaferInfo.WaferID, _MeasurementWBS2_WaferInfo.SlotNum + 1);

                            _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.WBS2, "Wafer Put Ready...");
                            _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.WBS2, "Wafer Put Ready...");
                            WriteSeqMsg(MEASUREMENT_ID.WBS2, "WBS2 RUN FINISH", MSG_TYPE.WORK);
                            _MeasurementWBS2_WaferInfo.Time.WBS2_Process_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                            swWbs2.Stop();
                            tsWbs2 = swWbs2.Elapsed;
                            _procDevice.Wbs2ProcessTime = (tsWbs2.Hours * 3600) + (tsWbs2.Minutes * 60) + tsWbs2.Seconds;
                            NextSeq(MEASUREMENT_ID.WBS2, (int)MEASUREMENT_WBS2_SEQ.N501_RUN);
                            break;
                        }
                        _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.WBS2, "Process Time : " + (_MeasurementWBS2_WaferInfo.MeasureRecipe.Wbs2ProcTime - Convert.ToInt32(fTime)).ToString() + "...");
                        _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.WBS2, "Process Time : " + (_MeasurementWBS2_WaferInfo.MeasureRecipe.Wbs2ProcTime - Convert.ToInt32(fTime)).ToString() + "...");
                        break;
                }
            }
            catch
            {
                string strMsg = string.Format("Sequence Error({0})", _currMeasurementWBS2Seq);
                WriteSeqMsg(MEASUREMENT_ID.WBS2, strMsg, MSG_TYPE.ERROR);
                _procMain.SendGemError("[WBS2] " + strMsg, 699);
            }
        }

        public void MeasurementMLCThreadSeq()
        {
            try
            {
                string strMsg = string.Empty;
                FoupInfo curFoupInfo;
                while (true)
                {
                    if (_procDevice.runInitializing) continue;
                    if (!_procDevice.CheckIsInitialized() && !bMlcAborting)
                    {
                        strMsg = "EFEM Is Not Initialized.";
                        WriteSeqMsg(MEASUREMENT_ID.MLC, strMsg, MSG_TYPE.ERROR, _currMeasurementMLCSeq);
                        _procMain.SendGemError("[MLC] " + strMsg, 705);
                        if (!bMlcAborting) bMlcAborting = true;
                        if (!_procJobs._doAbortAutorunThr) _procJobs._doAbortAutorunThr = true;
                        NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N000_END);
                    }

                    switch (_currMeasurementMLCSeq)
                    {
                        case (int)MEASUREMENT_MLC_SEQ.N000_END:
                            CheckWaferFirst = false;
                            CheckWaferFirstMass = 0;
                            CheckWaferLastMass = 0;
                            break;

                        case 1:
                            NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N000_END);
                            break;

                        case (int)MEASUREMENT_MLC_SEQ.N201_PAUSE:
                            break;

                        ////////////////////////////////////////////////////////////////
                        //STOP 동작
                        ////////////////////////////////////////////////////////////////
                        case (int)MEASUREMENT_MLC_SEQ.N301_STOP:
                            WriteSeqMsg(MEASUREMENT_ID.MLC, "STOP SEQUENCE START", MSG_TYPE.WORK);
                            CheckWaferFirst = false;
                            CheckWaferFirstMass = 0;
                            CheckWaferLastMass = 0;
                            if (_procMain._TowerState.Main_State != SYSTEM_STATE_MAIN.PRE_STOP) _procMain._TowerState.Main_State = SYSTEM_STATE_MAIN.PRE_STOP;
                            if (!bMlcAborting) bMlcAborting = true;
                            else
                            {
                                strMsg = "Stop Sequence Error";
                                WriteSeqMsg(MEASUREMENT_ID.MLC, strMsg, MSG_TYPE.ERROR, _currMeasurementMLCSeq);
                                _procMain.SendGemError("[MLC] " + strMsg, 701);
                                _procJobs._doAbortAutorunThr = true;
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N000_END);
                                break;
                            }
                            NextSeq(MEASUREMENT_ID.MLC);
                            break;

                        case 302:
                            if (_procDevice.IsError)
                            {
                                strMsg = "Stop Sequence Device Error ";
                                WriteSeqMsg(MEASUREMENT_ID.MLC, strMsg + _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementMLCSeq);
                                _procMain.SendGemError("[MLC] " + strMsg, 702);
                                NextSeq(MEASUREMENT_ID.MLC);
                                break;
                            }

                            if (_MeasurementMLC_WaferInfo != null)
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N701_ARM_PUT);
                            else if (_ArmSeq._currArmSeq != (int)ARM_SEQ.N000_END)
                                break;
                            else
                                NextSeq(MEASUREMENT_ID.MLC);

                            break;

                        case 303:
                            bMlcAborting = false;
                            WriteSeqMsg(MEASUREMENT_ID.MLC, "STOP SEQUENCE FINISH", MSG_TYPE.WORK);
                            NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N000_END);
                            break;

                        ////////////////////////////////////////////////////////////////
                        //RUN 동작(조건대기)
                        ////////////////////////////////////////////////////////////////
                        case (int)MEASUREMENT_MLC_SEQ.N501_RUN:
                            if (_procJobs._doAbortAutorunThr && !bMlcAborting)
                            {
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                break;
                            }
                            
                            switch(NextCalConditionCheck(ref _Cal_WaferInfo))
                            {
                                case 0:
                                    calStatus = 0;
                                    break;
                                case 1:
                                    calStatus = 1;
                                    break;
                                case 2:
                                    calStatus = 2;
                                    break;
                            }
                            //checkwaferrunfinish
                            if (_procDevice._isOnlyCal && _procJobs.IsRunningAutorun() == _TRUE && _MeasurementMSC_WaferInfo != null)
                            {
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N901_CHECKCAL);
                                break;
                            }

                            if (_machineConfig.CorrectionUse && _procDevice._AutoCal && _LoadPortSeq._nowRunPort == LOADPORT_ID.NONE && !bCheckWaferRun && _MeasurementMSC_WaferInfo != null)
                            {
                                _procDevice._isOnlyCal = true;
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N901_CHECKCAL);
                                break;
                            }

                            if (_procJobs.IsRunningAutorun() == _FALSE && !bCheckWaferRun) break;
                            //if (_procJobs._procLoadport._nowRunPort == LOADPORT_ID.NONE && !bCheckWaferStart) break;

                            //임시
                            if (_procJobs.bDryRun)  _procMain.FormJobs._frmJobsMain.CalWaferPos(calStatus);
                            
                            if (_Cal_WaferInfo != null && _MeasurementMLC_WaferInfo == null && calStatus > 0)
                                //NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N601_ARM_GET);
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N901_CHECKCAL);
                            else if(_MeasurementMLC_WaferInfo != null && _MeasurementMLC_WaferInfo.MeasureOK != 0)
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N701_ARM_PUT);
                            break;

                        ////////////////////////////////////////////////////////////////
                        //ARM 에서 받기
                        ////////////////////////////////////////////////////////////////
                        case (int)MEASUREMENT_MLC_SEQ.N601_ARM_GET:
                            if (_procJobs._doAbortAutorunThr && !bMlcAborting)
                            {
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                break;
                            }

                            if (_MeasurementMLC_WaferInfo != null)
                            {
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N501_RUN);
                                break;
                            }

                            if (_ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM2_GET_MEASUREMENT_WBS2_READY) break;

                            _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, "Ready...");
                            _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, "Ready...");
                            WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC GET READY", MSG_TYPE.WORK);
                            if (_procDevice.MlcGetReady() == _FALSE)
                            {
                                //준비안됨 에러
                                strMsg = "Chamber Is GetReady Error";
                                WriteSeqMsg(MEASUREMENT_ID.MLC, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementMLCSeq);
                                _procMain.SendGemError("[MLC] " + strMsg, 741);
                                _procJobs._doAbortAutorunThr = true;
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                break;
                            }
                            WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC GET READY FINISH", MSG_TYPE.WORK);
                            _MeasurementMLC_Communication = MEASUREMENT_MLC_COMMUNICATION.MEASUREMENT_GET_READY;
                            NextSeq(MEASUREMENT_ID.MLC, 611);
                            break;

                        case 611:
                            if (_procJobs._doAbortAutorunThr && !bMlcAborting)
                            {
                                _MeasurementMLC_Communication = MEASUREMENT_MLC_COMMUNICATION.MEASUREMENT_NONE;
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                break;
                            }

                            if (_ArmSeq._ArmUpWaferInfo == null && _ArmSeq._ArmDownWaferInfo == null) break;
                            if (_ArmSeq._RunArm != ROBOT_ARM_ID.UP && _ArmSeq._RunArm != ROBOT_ARM_ID.DOWN) break;
                            if (_ArmSeq._ArmCommunication == ARM_COMMUNICATION.ARM_NONE) break;

                            if ((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM1_PUT_MEASUREMENT_MLC_READY) ||
                                (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM2_PUT_MEASUREMENT_MLC_READY))
                                break;

                            _MeasurementMLC_Communication = MEASUREMENT_MLC_COMMUNICATION.MEASUREMENT_GET_CHECK;
                            WriteSeqMsg(MEASUREMENT_ID.MLC, "ARM TO MLC GET START" + _procJobs.WaferInfo(_ArmSeq._RunArm == ROBOT_ARM_ID.UP ? _ArmSeq._ArmUpWaferInfo : _ArmSeq._ArmDownWaferInfo), MSG_TYPE.WORK);
                            NextSeq(MEASUREMENT_ID.MLC);
                            break;

                        case 612:
                            if (_procJobs._doAbortAutorunThr && !bMlcAborting)
                            {
                                _MeasurementMLC_Communication = MEASUREMENT_MLC_COMMUNICATION.MEASUREMENT_NONE;
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                break;
                            }

                            if ((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM1_PUT_MEASUREMENT_MLC_FINISH) ||
                                (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM2_PUT_MEASUREMENT_MLC_FINISH))
                                break;
                            if (_MeasurementMLC_WaferInfo == null) break;

                            _MeasurementMLC_Communication = MEASUREMENT_MLC_COMMUNICATION.MEASUREMENT_GET_FINISH;
                            NextSeq(MEASUREMENT_ID.MLC);
                            break;

                        case 613:
                            if (_procJobs._doAbortAutorunThr && !bMlcAborting)
                            {
                                _MeasurementMLC_Communication = MEASUREMENT_MLC_COMMUNICATION.MEASUREMENT_NONE;
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                break;
                            }

                            if (_ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM_NONE) break;
                            if (_ArmSeq.CommunicationInterlock) break;

                            _MeasurementMLC_Communication = MEASUREMENT_MLC_COMMUNICATION.MEASUREMENT_NONE;
                            NextSeq(MEASUREMENT_ID.MLC);
                            break;

                        case 614:
                            //if (_procJobs._doAbortAutorunThr && !bMlcAborting)
                            //{
                            //    _MeasurementMLC_Communication = MEASUREMENT_MLC_COMMUNICATION.MEASUREMENT_NONE;
                            //    NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                            //    break;
                            //}

                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                _procDevice.Gem.SendS6F11_MODULE_WAFER_RECEIVED(_MeasurementMLC_WaferInfo.LoadportId, _MeasurementMLC_WaferInfo.FoupID, _MeasurementMLC_WaferInfo.LotID, MOVE_MODULE_ID.MLC, _MeasurementMLC_WaferInfo.WaferID, _MeasurementMLC_WaferInfo.SlotNum + 1);

                            if (_MeasurementMLC_WaferInfo.MSC_Wafer)
                                _procDevice.WriteRecovery(MOVE_MODULE_ID.MLC, "CHECK_WAFER");
                            else
                                _procDevice.WriteRecovery(MOVE_MODULE_ID.MLC, Enum.GetName(typeof(LOADPORT_ID), _MeasurementMLC_WaferInfo.LoadportId) + "_" + (_MeasurementMLC_WaferInfo.SlotNum + 1).ToString());

                            calFinish = false;
                            _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, "");
                            _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, "");
                            WriteSeqMsg(MEASUREMENT_ID.MLC, "ARM TO MLC GET FINISH" + _procJobs.WaferInfo(_MeasurementMLC_WaferInfo), MSG_TYPE.WORK);
                            NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N801_MLC);
                            break;

                        ////////////////////////////////////////////////////////////////
                        //ARM 으로 보내기
                        ////////////////////////////////////////////////////////////////
                        case (int)MEASUREMENT_MLC_SEQ.N701_ARM_PUT:
                            if (_procJobs._doAbortAutorunThr && !bMlcAborting)
                            {
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                break;
                            }

                            if (_MeasurementMLC_WaferInfo == null)
                            {
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N501_RUN);
                                break;
                            }

                            if (!bMlcAborting && _MeasurementMLC_WaferInfo.MeasureOK <= 0)
                            {
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N501_RUN);
                                break;
                            }

                            NextSeq(MEASUREMENT_ID.MLC);
                            break;

                        case 702:
                            WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC PUT READY", MSG_TYPE.WORK);
                            _MeasurementMLC_WaferInfo.Time.MLC_OpenZ_StartTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                            if (_procDevice.MlcPutReady() == _FALSE)
                            {
                                //준비안됨 에러
                                strMsg = "Chamber Is PutReady Error";
                                WriteSeqMsg(MEASUREMENT_ID.MLC, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementMLCSeq);
                                _procMain.SendGemError("[MLC] " + strMsg, 761);
                                _procJobs._doAbortAutorunThr = true;
                                _procDevice.Motion.ErrorDescription = strMsg;
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                break;
                            }
                            WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC PUT READY FINISH", MSG_TYPE.WORK);
                            _MeasurementMLC_WaferInfo.Time.MLC_OpenZ_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                            _MeasurementMLC_Communication = MEASUREMENT_MLC_COMMUNICATION.MEASUREMENT_PUT_READY;
                            NextSeq(MEASUREMENT_ID.MLC, 711);
                            break;

                        case 711:
                            if (_procJobs._doAbortAutorunThr && !bMlcAborting)
                            {
                                _MeasurementMLC_Communication = MEASUREMENT_MLC_COMMUNICATION.MEASUREMENT_NONE;
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                break;
                            }

                            if (_ArmSeq._RunArm != ROBOT_ARM_ID.UP && _ArmSeq._RunArm != ROBOT_ARM_ID.DOWN) break;
                            if (_ArmSeq._ArmCommunication == ARM_COMMUNICATION.ARM_NONE) break;

                            if ((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM1_GET_MEASUREMENT_MLC_READY) ||
                                (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM2_GET_MEASUREMENT_MLC_READY))
                                break;

                            _MeasurementMLC_Communication = MEASUREMENT_MLC_COMMUNICATION.MEASUREMENT_PUT_CHECK;
                            WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC TO ARM PUT START" + _procJobs.WaferInfo(_MeasurementMLC_WaferInfo), MSG_TYPE.WORK);
                            _MeasurementMLC_WaferInfo.Time.ARM_MLCToRobot_Move_StartTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                            NextSeq(MEASUREMENT_ID.MLC);
                            break;

                        case 712:
                            if (_procJobs._doAbortAutorunThr && !bMlcAborting && (_ArmSeq.bAborting || _ArmSeq._currArmSeq == 0))
                            {
                                _MeasurementMLC_Communication = MEASUREMENT_MLC_COMMUNICATION.MEASUREMENT_NONE;
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                break;
                            }

                            if ((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM1_GET_MEASUREMENT_MLC_FINISH) ||
                                (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM2_GET_MEASUREMENT_MLC_FINISH))
                                break;

                            _MeasurementMLC_Communication = MEASUREMENT_MLC_COMMUNICATION.MEASUREMENT_PUT_FINISH;
                            _MeasurementMLC_WaferInfo.Time.ARM_MLCToRobot_Move_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");

                            if (_MeasurementMLC_WaferInfo.MSC_Wafer)
                            {
                                if (_machineConfig.MeasureRetryUse)
                                {
                                    if (_MeasurementMLC_WaferInfo.MeasureOK == 1)
                                        bCheckWaferRun = false;
                                    else if (_MeasurementMLC_WaferInfo.MeasureOK == 2)
                                    {
                                        if (_MeasurementMLC_WaferInfo.WaferRetryCount < _machineConfig.MeasureRetryCount)
                                        {
                                            _MeasurementMLC_WaferInfo.WaferRetryCount++;
                                            _MeasurementMLC_WaferInfo.MeasureOK = 0;
                                            _MeasurementMLC_WaferInfo.WBS1_TimeOK = false;
                                            _MeasurementMLC_WaferInfo.WBS1_AlignOK = false;
                                            _MeasurementMLC_WaferInfo.WBS2_TimeOK = false;
                                            _MeasurementMLC_WaferInfo.AlignSeqNum = 0;
                                            _MeasurementMLC_WaferInfo.AlignRemainNum = _MeasurementMLC_WaferInfo.MeasureRecipe.Wbs1SeqNo + _MeasurementMLC_WaferInfo.MeasureRecipe.Wbs2SeqNo;
                                        }
                                        else
                                        {
                                            strMsg = "Check Wafer Measurement Data Error!!";
                                            WriteSeqMsg(MEASUREMENT_ID.MLC, strMsg, MSG_TYPE.ERROR, _currMeasurementMLCSeq);
                                            _procMain.SendGemError("[MLC] " + strMsg, 751);
                                            _procJobs._doAbortAutorunThr = true;
                                            NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                            break;
                                        }
                                    }
                                }
                                else
                                    bCheckWaferRun = false;
                            }

                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                _procDevice.Gem.SendS6F11_MODULE_WAFER_REMOVED(_MeasurementMLC_WaferInfo.LoadportId, _MeasurementMLC_WaferInfo.FoupID, _MeasurementMLC_WaferInfo.LotID, MOVE_MODULE_ID.MLC, _MeasurementMLC_WaferInfo.WaferID, _MeasurementMLC_WaferInfo.SlotNum + 1);

                            if (_ArmSeq._RunArm == ROBOT_ARM_ID.UP)
                            {
                                //Wafer Info
                                _ArmSeq._ArmUpWaferInfo = _MeasurementMLC_WaferInfo;
                                _ArmSeq._ArmUpWaferInfo.PosInfo = WAFER_POS_INFO.ARM_UP;
                                _MeasurementMLC_WaferInfo = null;
                            }
                            else
                            {
                                //Wafer Info
                                _ArmSeq._ArmDownWaferInfo = _MeasurementMLC_WaferInfo;
                                _ArmSeq._ArmDownWaferInfo.PosInfo = WAFER_POS_INFO.ARM_DOWN;
                                _MeasurementMLC_WaferInfo = null;
                            }

                            NextSeq(MEASUREMENT_ID.MLC);
                            break;

                        case 713:
                            if (_procJobs._doAbortAutorunThr && !bMlcAborting)
                            {
                                _MeasurementMLC_Communication = MEASUREMENT_MLC_COMMUNICATION.MEASUREMENT_NONE;
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                break;
                            }

                            if (_ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM_NONE) break;
                            if (_ArmSeq.CommunicationInterlock) break;

                            _MeasurementMLC_Communication = MEASUREMENT_MLC_COMMUNICATION.MEASUREMENT_NONE;
                            NextSeq(MEASUREMENT_ID.MLC);
                            break;

                        case 714:
                            //if (_procJobs._doAbortAutorunThr && !bMlcAborting)
                            //{
                            //    _MeasurementMLC_Communication = MEASUREMENT_MLC_COMMUNICATION.MEASUREMENT_NONE;
                            //    NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                            //    break;
                            //}

                            _Cal_WaferInfo = null;
                            _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, "");
                            _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, "");
                            _procDevice.WriteRecovery(MOVE_MODULE_ID.MLC, "NO_WAFER");
                            WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC TO ARM PUT FINISH" + _procJobs.WaferInfo(_ArmSeq._RunArm == ROBOT_ARM_ID.UP ? _ArmSeq._ArmUpWaferInfo : _ArmSeq._ArmDownWaferInfo), MSG_TYPE.WORK);
                            NextSeq(MEASUREMENT_ID.MLC);
                            break;

                        case 715:
                            WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC CLOSE ALL", MSG_TYPE.WORK, _currMeasurementMLCSeq);
                            if (_procDevice.MlcCloseAll() == _FALSE)
                            {
                                strMsg = "Chamber Is CloseAll Error(715)";
                                WriteSeqMsg(MEASUREMENT_ID.MLC, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementMLCSeq);
                                _procMain.SendGemError("[MLC] " + strMsg, 721);
                                _procJobs._doAbortAutorunThr = true;
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                break;
                            }
                            WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC CLOSE ALL FINISH", MSG_TYPE.WORK, _currMeasurementMLCSeq);
                            if (bMlcAborting) NextSeq(MEASUREMENT_ID.MLC, 302);
                            else NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N501_RUN);
                            break;

                        ////////////////////////////////////////////////////////////////
                        //MLC
                        ////////////////////////////////////////////////////////////////
                        case (int)MEASUREMENT_MLC_SEQ.N801_MLC:
                            if (_procJobs._doAbortAutorunThr && !bMlcAborting)
                            {
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                break;
                            }

                            if (_MeasurementMLC_WaferInfo == null) break;

                            if (_MeasurementMLC_WaferInfo.MeasureOK > 0)
                            {
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N501_RUN);
                                break;
                            }

                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                _procDevice.Gem.SendS6F11_MODULE_WAFER_PROCESS_START(_MeasurementMLC_WaferInfo.LoadportId, _MeasurementMLC_WaferInfo.FoupID, _MeasurementMLC_WaferInfo.LotID, MOVE_MODULE_ID.MLC, _MeasurementMLC_WaferInfo.WaferID, _MeasurementMLC_WaferInfo.SlotNum + 1);

                            WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC RUN START", MSG_TYPE.WORK);
                            swMlcProcess.Restart();
                            NextSeq(MEASUREMENT_ID.MLC);
                            break;

                        case 802:
                            if (_MeasurementMLC_WaferInfo.MeasureRecipe.MlcUseCenter)
                            {
                                var machineConfig = _procMain.ProcSetup.GetMachineConfig();
                                _MeasurementMLC_WaferInfo.Time.MLC_CenteringClose_StartTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                                _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, "Centering...");
                                _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, "Centering...");
                                WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC CLOSE CENTERING", MSG_TYPE.WORK, _currMeasurementMLCSeq);
                                if (_procDevice.MoveMlcCloseCentering(_machineConfig.MotionMlcCenteringCloseX1Pos, _machineConfig.MotionMlcCenteringCloseX2Pos,
                                                                     _machineConfig.MotionMlcCenteringCloseX1Speed, _machineConfig.MotionMlcCenteringCloseX2Speed,
                                                                     _machineConfig.MotionMlcCenteringCloseX1Acc, _machineConfig.MotionMlcCenteringCloseX2Acc,
                                                                     _machineConfig.MotionMlcCenteringCloseX1Dec, _machineConfig.MotionMlcCenteringCloseX2Dec,
                                                                     _machineConfig.MotionMlcCenteringCloseX1Timeout, _machineConfig.MotionMlcCenteringCloseX2Timeout) == _FALSE)
                                {
                                    strMsg = "Chamber Is Close Centering Error";
                                    _MeasurementMLC_WaferInfo.MeasureOK = 2;
                                    _MeasurementMLC_WaferInfo.WaferStatus = SLOT_STATUS.NG;
                                    WriteSeqMsg(MEASUREMENT_ID.MLC, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementMLCSeq);
                                    _procMain.SendGemError("[MLC] " + strMsg, 733);
                                    swMlcProcess.Stop();
                                    tsMlcProcess = swMlcProcess.Elapsed;
                                    _procDevice.MlcProcessTime = (tsMlcProcess.Hours * 3600) + (tsMlcProcess.Minutes * 60) + tsMlcProcess.Seconds;
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                    break;
                                }

                                WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC CLOSE CENTERING FINISH", MSG_TYPE.WORK, _currMeasurementMLCSeq);
                                _MeasurementMLC_WaferInfo.Time.MLC_CenteringClose_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                                _MeasurementMLC_WaferInfo.Time.MLC_CenteringOpen_StartTime = DateTime.Now.ToString("yyyyMMddHHmmssff");

                                Thread.Sleep(1000);

                                if (_procDevice.MoveMlcOpenCentering(_machineConfig.MotionMlcCenteringOpenX1Pos, _machineConfig.MotionMlcCenteringOpenX2Pos,
                                                                     _machineConfig.MotionMlcCenteringOpenX1Speed, _machineConfig.MotionMlcCenteringOpenX2Speed,
                                                                     _machineConfig.MotionMlcCenteringOpenX1Acc, _machineConfig.MotionMlcCenteringOpenX2Acc,
                                                                     _machineConfig.MotionMlcCenteringOpenX1Dec, _machineConfig.MotionMlcCenteringOpenX2Dec,
                                                                     _machineConfig.MotionMlcCenteringOpenX1Timeout, _machineConfig.MotionMlcCenteringOpenX2Timeout) == _FALSE)
                                {
                                    _MeasurementMLC_WaferInfo.MeasureOK = 2;
                                    _MeasurementMLC_WaferInfo.WaferStatus = SLOT_STATUS.NG;
                                    WriteSeqMsg(MEASUREMENT_ID.MLC, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementMLCSeq);
                                    swMlcProcess.Stop();
                                    tsMlcProcess = swMlcProcess.Elapsed;
                                    _procDevice.MlcProcessTime = (tsMlcProcess.Hours * 3600) + (tsMlcProcess.Minutes * 60) + tsMlcProcess.Seconds;
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                    break;
                                }

                                WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC OPEN CENTERING FINISH", MSG_TYPE.WORK, _currMeasurementMLCSeq);
                                _MeasurementMLC_WaferInfo.Time.MLC_CenteringOpen_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                            }

                            LCRetryCount = 0;
                            LCRepeatCount = 1;
                            TimeReset(MEASUREMENT_ID.MLC);
                            NextSeq(MEASUREMENT_ID.MLC, 821);
                            break;

                        ////////////////////////////////////////////////////////////////
                        //측정
                        case 821:
                            _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, "Close Door...");
                            _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, "Close Door...");
                            WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC CLOSE CAP", MSG_TYPE.WORK, _currMeasurementMLCSeq);
                            _MeasurementMLC_WaferInfo.Time.MLC_CloseZ_StartTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                            if (_procDevice.MoveMlcCloseZ(_machineConfig.MotionMlcCapClosePos, _machineConfig.MotionMlcCapCloseSpeed, _machineConfig.MotionMlcCapCloseAcc,
                                                          _machineConfig.MotionMlcCapCloseDec, _machineConfig.MotionMlcCapCloseTimeout) == _FALSE)
                            {
                                strMsg = "Chamber Is Close Cap Error";
                                _MeasurementMLC_WaferInfo.MeasureOK = 2;
                                _MeasurementMLC_WaferInfo.WaferStatus = SLOT_STATUS.NG;
                                WriteSeqMsg(MEASUREMENT_ID.MLC, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementMLCSeq);
                                _procMain.SendGemError("[MLC] " + strMsg, 731);
                                swMlcProcess.Stop();
                                tsMlcProcess = swMlcProcess.Elapsed;
                                _procDevice.MlcProcessTime = (tsMlcProcess.Hours * 3600) + (tsMlcProcess.Minutes * 60) + tsMlcProcess.Seconds;
                                _procJobs._doAbortAutorunThr = true;
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                break;
                            }
                            WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC CLOSE CAP FINISH", MSG_TYPE.WORK, _currMeasurementMLCSeq);
                            _MeasurementMLC_WaferInfo.Time.MLC_CloseZ_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                            _MeasurementMLC_WaferInfo.Time.MLC_Process_StartTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                            TimeReset(MEASUREMENT_ID.MLC);
                            NextSeq(MEASUREMENT_ID.MLC);
                            break;

                        case 822:
                            double fTime = TimeOutCheck(MEASUREMENT_ID.MLC);
                            if (fTime < _MeasurementMLC_WaferInfo.MeasureRecipe.LCStableTime)
                            {
                                _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, "LC Stable Time : " + (_MeasurementMLC_WaferInfo.MeasureRecipe.LCStableTime - Convert.ToInt32(fTime)).ToString() + "...");
                                _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, "LC Stable Time : " + (_MeasurementMLC_WaferInfo.MeasureRecipe.LCStableTime - Convert.ToInt32(fTime)).ToString() + "...");
                                break;
                            }

                            _MeasurementMLC_WaferInfo.Time.MLC_Process_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                            _MeasurementMLC_WaferInfo.Time.MLC_Measure_StartTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                            decimal dcData = 0;
                            WriteSeqMsg(MEASUREMENT_ID.MLC, "Get Balance Value...", MSG_TYPE.WORK, _currMeasurementMLCSeq);
                            _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, "Get Balance Value...");
                            _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, "Get Balance Value...");
                            WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC GET BALANCE VALUE", MSG_TYPE.WORK);
                            swMlc.Restart();
                            var returnCode = _procDevice.GetBalanceValue(_MeasurementMLC_WaferInfo.MeasureRecipe, ref dcData);

                            swMlc.Stop();
                            tsMlc = swMlc.Elapsed;
                            _procDevice.MlcGetBalanceTime = (tsMlc.Hours * 3600) + (tsMlc.Minutes * 60) + tsMlc.Seconds;

                            if (returnCode == _FALSE)
                            {
                                strMsg = "Get Balance Value Error";
                                _MeasurementMLC_WaferInfo.MeasureOK = 2;
                                _MeasurementMLC_WaferInfo.WaferStatus = SLOT_STATUS.NG;
                                bNgWafer = true;
                                WriteSeqMsg(MEASUREMENT_ID.MLC, _procDevice.Loadcell.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementMLCSeq);
                                _procMain.SendGemError("[MLC] " + strMsg, 754);
                                swMlcProcess.Stop();
                                tsMlcProcess = swMlcProcess.Elapsed;
                                _procDevice.MlcProcessTime = (tsMlcProcess.Hours * 3600) + (tsMlcProcess.Minutes * 60) + tsMlcProcess.Seconds;
                                _procJobs._doAbortAutorunThr = true;
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                break;
                            }
                            else if (returnCode == _TIMEOUT)
                            {
                                WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC GET BALANCE VALUE TIMEOUT", MSG_TYPE.WORK);
                                strMsg = "Get Balance Value TimeOut";
                                _procMain.SendGemError("[MLC] " + strMsg, 753, MSG_TYPE.WARNING);
                                _MeasurementMLC_WaferInfo.MeasureOK = 2;
                                _MeasurementMLC_WaferInfo.WaferStatus = SLOT_STATUS.NG;
                                bNgWafer = true;
                                WriteSeqMsg(MEASUREMENT_ID.MLC, _procDevice.Loadcell.ErrorDescription, MSG_TYPE.WARNING, _currMeasurementMLCSeq);
                                _procDevice.Loadcell.ErrorDescription = string.Empty;
                                NextSeq(MEASUREMENT_ID.MLC, 826);
                                break;
                            }
                            WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC GET BALANCE VALUE FINISH", MSG_TYPE.WORK);
                            _MeasurementMLC_WaferInfo.Time.MLC_Measure_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");

                            //dcData = Convert.ToDecimal(1.5);    //임시
                            if (!_procJobs.bDryRun && _MeasurementMLC_WaferInfo.MSC_Wafer && (dcData == 0 || (Convert.ToDouble(dcData) < _machineConfig.LimitLSL || Convert.ToDouble(dcData) > _machineConfig.LimitUSL)) && (_machineConfig.LimitLSL != 0 && _machineConfig.LimitUSL != 0))
                            {
                                strMsg = "Check Wafer Value SpecOut";
                                WriteSeqMsg(MEASUREMENT_ID.MLC, strMsg, MSG_TYPE.WARNING);
                                _procMain.SendGemError("[MLC] " + strMsg, 752, MSG_TYPE.WARNING);
                                _MeasurementMLC_WaferInfo.MeasureOK = 2;
                                _MeasurementMLC_WaferInfo.WaferStatus = SLOT_STATUS.NG;
                                NextSeq(MEASUREMENT_ID.MLC, 826);
                                break;
                            }
                            else
                            {
                                if (!_MeasurementMLC_WaferInfo.MSC_Wafer)
                                {
                                    if (_LastPort != _MeasurementMLC_WaferInfo.LoadportId)
                                    {
                                        _procMain.FormJobs._frmJobsMain.InitDataGrid();
                                        _procMain.FormJobs._frmJobsMain.InitResultGrid();
                                    }
                                    _LastPort = _MeasurementMLC_WaferInfo.LoadportId;
                                }
                                NextSeq(MEASUREMENT_ID.MLC);
                                break;
                            }

                        case 823:
                            WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC VIEW DATA", MSG_TYPE.WORK);
                            _MeasurementMLC_WaferInfo.FoupInfo = FoupInfo(_MeasurementMLC_WaferInfo);
                            if (_procMain.FormJobs._frmJobsMain.ViewData(_MeasurementMLC_WaferInfo) == _FALSE)
                            {
                                _MeasurementMLC_WaferInfo.MeasureOK = 2;
                                _MeasurementMLC_WaferInfo.WaferStatus = SLOT_STATUS.NG;
                                strMsg = "View Data Error";
                                WriteSeqMsg(MEASUREMENT_ID.MLC, strMsg, MSG_TYPE.ERROR, _currMeasurementMLCSeq);
                                _procMain.SendGemError("[MLC] " + strMsg, 755);
                                swMlcProcess.Stop();
                                tsMlcProcess = swMlcProcess.Elapsed;
                                _procDevice.MlcProcessTime = (tsMlcProcess.Hours * 3600) + (tsMlcProcess.Minutes * 60) + tsMlcProcess.Seconds;
                                _procJobs._doAbortAutorunThr = true;
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                break;
                            }

                            WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC VIEW DATA FINISH", MSG_TYPE.WORK);

                            if (!_machineConfig.CorrectionUse)
                            {
                                WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC INSERT DATA", MSG_TYPE.WORK);
                                if (!_procDevice.DataBase.InsertData(_MeasurementMLC_WaferInfo, 0, 0, 0))
                                {
                                    _MeasurementMLC_WaferInfo.MeasureOK = 2;
                                    _MeasurementMLC_WaferInfo.WaferStatus = SLOT_STATUS.NG;
                                    strMsg = "Save Data Error";
                                    WriteSeqMsg(MEASUREMENT_ID.MLC, strMsg, MSG_TYPE.ERROR, _currMeasurementMLCSeq);
                                    _procMain.SendGemError("[MLC] " + strMsg, 756);
                                    swMlcProcess.Stop();
                                    tsMlcProcess = swMlcProcess.Elapsed;
                                    _procDevice.MlcProcessTime = (tsMlcProcess.Hours * 3600) + (tsMlcProcess.Minutes * 60) + tsMlcProcess.Seconds;
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                    break;
                                }
                                WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC INSERT DATA FINISH", MSG_TYPE.WORK);
                                //Gem
                                if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                {
                                    if (_MeasurementMLC_WaferInfo.LoadportId == LOADPORT_ID.LEFT && (_MeasurementMLC_WaferInfo.MeasureRecipe.LCRepeat - _LoadPortSeq.LeftRepeatCount == 0))
                                    {
                                        _procDevice.Gem.SendS6F11_WAFER_DATA_COLLECT(_MeasurementMLC_WaferInfo.LoadportId, _MeasurementMLC_WaferInfo.FoupID, _MeasurementMLC_WaferInfo.LotID, _MeasurementMLC_WaferInfo.WaferID, _MeasurementMLC_WaferInfo.Data, _MeasurementMLC_WaferInfo.SlotNum + 1);

                                    }
                                    else if (_MeasurementMLC_WaferInfo.LoadportId == LOADPORT_ID.RIGHT && (_MeasurementMLC_WaferInfo.MeasureRecipe.LCRepeat - _LoadPortSeq.RightRepeatCount == 0))
                                    {
                                        _procDevice.Gem.SendS6F11_WAFER_DATA_COLLECT(_MeasurementMLC_WaferInfo.LoadportId, _MeasurementMLC_WaferInfo.FoupID, _MeasurementMLC_WaferInfo.LotID, _MeasurementMLC_WaferInfo.WaferID, _MeasurementMLC_WaferInfo.Data, _MeasurementMLC_WaferInfo.SlotNum + 1);
                                    }
                                }

                                _procMain.FormJobs._frmJobsMain.ViewResult();
                            }

                            if (LCRepeatCount < 1)
                            {
                                WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC MEASUREMENT REPEAT", MSG_TYPE.WORK);
                                WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC OPEN CAP", MSG_TYPE.WORK, _currMeasurementMLCSeq);
                                if (_procDevice.MoveMlcOpenZ(_machineConfig.MotionMlcCapOpenPos, _machineConfig.MotionMlcCapOpenSpeed, _machineConfig.MotionMlcCapOpenAcc,
                                                          _machineConfig.MotionMlcCapOpenDec, _machineConfig.MotionMlcCapOpenTimeout) == _FALSE)
                                {
                                    strMsg = "Chamber Is Open Cap Error";
                                    _MeasurementMLC_WaferInfo.MeasureOK = 2;
                                    _MeasurementMLC_WaferInfo.WaferStatus = SLOT_STATUS.NG;
                                    WriteSeqMsg(MEASUREMENT_ID.MLC, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementMLCSeq);
                                    _procMain.SendGemError("[MLC] " + strMsg, 732);
                                    swMlcProcess.Stop();
                                    tsMlcProcess = swMlcProcess.Elapsed;
                                    _procDevice.MlcProcessTime = (tsMlcProcess.Hours * 3600) + (tsMlcProcess.Minutes * 60) + tsMlcProcess.Seconds;
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                    break;
                                }
                                WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC OPEN CAP FINISH", MSG_TYPE.WORK, _currMeasurementMLCSeq);
                                LCRepeatCount++;
                                Thread.Sleep(500);
                                WriteSeqMsg(MEASUREMENT_ID.MLC, "Measurement Repeat : " + LCRepeatCount.ToString(), MSG_TYPE.WORK, _currMeasurementMLCSeq);
                                NextSeq(MEASUREMENT_ID.MLC, 821);
                                break;
                            }

                            if (!_machineConfig.CorrectionUse)
                            {
                                NextSeq(MEASUREMENT_ID.MLC, 826);
                                break;
                            }

                            if (_MeasurementMLC_WaferInfo.MSC_Wafer && _procDevice._MscRepeat && _procDevice._nMscNowCount <= _procDevice._nMscTotalCount)
                            {
                                NextSeq(MEASUREMENT_ID.MLC, 825);
                                break;
                            }
                            else if (_MeasurementMLC_WaferInfo.MSC_Wafer && !CheckWaferFirst)
                            {
                                CheckWaferFirst = true;
                                CheckWaferFirstMass = _MeasurementMLC_WaferInfo.Data.Mass;
                                foupInfo = null;
                                NextSeq(MEASUREMENT_ID.MLC, 825);
                                break;
                            }
                            else if (_MeasurementMLC_WaferInfo.MSC_Wafer && CheckWaferFirst)
                            {
                                _isCwComplete = true;
                                CheckWaferLastMass = _MeasurementMLC_WaferInfo.Data.Mass;
                                if (!_procDevice.DataBase.InsertData(_MeasurementMLC_WaferInfo, 0, 0, 0))
                                {
                                    _MeasurementMLC_WaferInfo.MeasureOK = 2;
                                    _MeasurementMLC_WaferInfo.WaferStatus = SLOT_STATUS.NG;
                                    strMsg = "Save Data Error";
                                    WriteSeqMsg(MEASUREMENT_ID.MLC, strMsg, MSG_TYPE.ERROR, _currMeasurementMLCSeq);
                                    _procMain.SendGemError("[MLC] " + strMsg, 756);
                                    swMlcProcess.Stop();
                                    tsMlcProcess = swMlcProcess.Elapsed;
                                    _procDevice.MlcProcessTime = (tsMlcProcess.Hours * 3600) + (tsMlcProcess.Minutes * 60) + tsMlcProcess.Seconds;
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                    break;
                                }
                                NextSeq(MEASUREMENT_ID.MLC);
                                break;
                            }
                            else
                            {
                                if (_MeasurementMLC_WaferInfo.LoadportId == LOADPORT_ID.LEFT && _LoadPortSeq._LeftFoupInfo != null)
                                    foupInfo = _LoadPortSeq._LeftFoupInfo;
                                else if (_MeasurementMLC_WaferInfo.LoadportId == LOADPORT_ID.RIGHT && _LoadPortSeq._RightFoupInfo != null)
                                    foupInfo = _LoadPortSeq._RightFoupInfo;
                            }
                            NextSeq(MEASUREMENT_ID.MLC, 826);
                            break;

                        case 824:
                            WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC VIEW MASS DATA", MSG_TYPE.WORK);
                            if (_procMain.FormJobs._frmJobsMain.ViewMassData(foupInfo, CheckWaferFirstMass, CheckWaferLastMass) == _FALSE)
                            {
                                _MeasurementMLC_WaferInfo.MeasureOK = 2;
                                _MeasurementMLC_WaferInfo.WaferStatus = SLOT_STATUS.NG;
                                strMsg = "View Mass Data Error";
                                WriteSeqMsg(MEASUREMENT_ID.MLC, strMsg, MSG_TYPE.ERROR, _currMeasurementMLCSeq);
                                _procMain.SendGemError("[MLC] " + strMsg, 755);
                                swMlcProcess.Stop();
                                tsMlcProcess = swMlcProcess.Elapsed;
                                _procDevice.MlcProcessTime = (tsMlcProcess.Hours * 3600) + (tsMlcProcess.Minutes * 60) + tsMlcProcess.Seconds;
                                _procJobs._doAbortAutorunThr = true;
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                break;
                            }
                            WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC VIEW MASS DATA FINISH", MSG_TYPE.WORK);
                            NextSeq(MEASUREMENT_ID.MLC);
                            break;

                        case 825:
                            WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC INSERT DATA", MSG_TYPE.WORK);

                            if (!_procDevice._MscRepeat && foupInfo != null)
                            {
                                for (int i = 0; i < foupInfo.WaferList.Length; i++)
                                {
                                    if (foupInfo.WaferList[i] == null)
                                        continue;
                                    if (foupInfo.WaferList[i].MeasureOK == 1)
                                    {
                                        if (!_procDevice.DataBase.InsertData(foupInfo.WaferList[i], _machineConfig.CheckWaferMass, CheckWaferFirstMass, CheckWaferLastMass))
                                        {
                                            _MeasurementMLC_WaferInfo.MeasureOK = 2;
                                            _MeasurementMLC_WaferInfo.WaferStatus = SLOT_STATUS.NG;
                                            strMsg = "Save Data Error";
                                            WriteSeqMsg(MEASUREMENT_ID.MLC, strMsg, MSG_TYPE.ERROR, _currMeasurementMLCSeq);
                                            _procMain.SendGemError("[MLC] " + strMsg, 756);
                                            swMlcProcess.Stop();
                                            tsMlcProcess = swMlcProcess.Elapsed;
                                            _procDevice.MlcProcessTime = (tsMlcProcess.Hours * 3600) + (tsMlcProcess.Minutes * 60) + tsMlcProcess.Seconds;
                                            _procJobs._doAbortAutorunThr = true;
                                            NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                            break;
                                        }

                                        if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                        {
                                            if (foupInfo.WaferList[i].LoadportId == LOADPORT_ID.LEFT && (foupInfo.WaferList[i].MeasureRecipe.LCRepeat - _LoadPortSeq.LeftRepeatCount == 0))
                                            {
                                                _procDevice.Gem.SendS6F11_WAFER_DATA_COLLECT(foupInfo.WaferList[i].LoadportId, foupInfo.WaferList[i].FoupID, foupInfo.WaferList[i].LotID, foupInfo.WaferList[i].WaferID, foupInfo.WaferList[i].Data, foupInfo.WaferList[i].SlotNum + 1);
                                            }
                                            else if (foupInfo.WaferList[i].LoadportId == LOADPORT_ID.RIGHT && (foupInfo.WaferList[i].MeasureRecipe.LCRepeat - _LoadPortSeq.RightRepeatCount == 0))
                                            {
                                                _procDevice.Gem.SendS6F11_WAFER_DATA_COLLECT(foupInfo.WaferList[i].LoadportId, foupInfo.WaferList[i].FoupID, foupInfo.WaferList[i].LotID, foupInfo.WaferList[i].WaferID, foupInfo.WaferList[i].Data, foupInfo.WaferList[i].SlotNum + 1);
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                if (!_procDevice.DataBase.InsertData(_MeasurementMLC_WaferInfo, 0, 0, 0))
                                {
                                    _MeasurementMLC_WaferInfo.MeasureOK = 2;
                                    _MeasurementMLC_WaferInfo.WaferStatus = SLOT_STATUS.NG;
                                    strMsg = "Save Data Error";
                                    WriteSeqMsg(MEASUREMENT_ID.MLC, strMsg, MSG_TYPE.ERROR, _currMeasurementMLCSeq);
                                    _procMain.SendGemError("[MLC] " + strMsg, 756);
                                    swMlcProcess.Stop();
                                    tsMlcProcess = swMlcProcess.Elapsed;
                                    _procDevice.MlcProcessTime = (tsMlcProcess.Hours * 3600) + (tsMlcProcess.Minutes * 60) + tsMlcProcess.Seconds;
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                    break;
                                }
                            }
                            WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC INSERT DATA FINISH", MSG_TYPE.WORK);

                            if (!_MeasurementMLC_WaferInfo.MSC_Wafer)
                                _procMain.FormJobs._frmJobsMain.ViewResult();

                            if (_isCwComplete)
                            {
                                _isCwComplete = false;
                                CheckWaferFirst = false;
                            }

                            NextSeq(MEASUREMENT_ID.MLC);
                            break;

                        case 826:
                            if (_MeasurementMLC_WaferInfo.MSC_Wafer && !_LoadPortSeq._LeftLastCheck && !_LoadPortSeq._RightLastCheck && _procDevice._nMscNowCount >= _procDevice._nMscTotalCount)
                            {
                                _procDevice._nMscNowCount = 0;
                                _procDevice._nMscTotalCount = 1;
                                _procDevice._MscRun = false;
                            }

                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                _procDevice.Gem.SendS6F11_MODULE_WAFER_PROCESS_END(_MeasurementMLC_WaferInfo.LoadportId, _MeasurementMLC_WaferInfo.FoupID, _MeasurementMLC_WaferInfo.LotID, MOVE_MODULE_ID.MLC, _MeasurementMLC_WaferInfo.WaferID, _MeasurementMLC_WaferInfo.SlotNum + 1);

                            _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, "Wafer Put Ready...");
                            _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, "Wafer Put Ready...");
                            WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC RUN FINISH", MSG_TYPE.WORK);
                            swMlcProcess.Stop();
                            tsMlcProcess = swMlcProcess.Elapsed;
                            _procDevice.MlcProcessTime = (tsMlcProcess.Hours * 3600) + (tsMlcProcess.Minutes * 60) + tsMlcProcess.Seconds;
                            NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N501_RUN);
                            break;

                        ////////////////////////////////////////////////////////////////
                        //켈체크
                        ////////////////////////////////////////////////////////////////
                        case (int)MEASUREMENT_MLC_SEQ.N901_CHECKCAL:
                            if (_machineConfig.CorrectionUse && !_procDevice._MscRepeat && _LoadPortSeq._nowRunPort != LOADPORT_ID.NONE && !_procDevice._isOnlyCal)
                            {
                                LCRetryCount = 0;
                                LCRepeatCount = 1;
                                calFinish = true;
                                TimeReset(MEASUREMENT_ID.MLC);
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N601_ARM_GET);
                                break;
                            }

                            WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC CLOSE ALL", MSG_TYPE.WORK, _currMeasurementMLCSeq);
                            if (_procDevice.MlcCloseAll() == _FALSE)
                            {
                                strMsg = "Chamber Is CloseAll Error(901)";
                                WriteSeqMsg(MEASUREMENT_ID.MLC, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementMLCSeq);
                                _procMain.SendGemError("[MLC] " + strMsg, 722);
                                _procJobs._doAbortAutorunThr = true;
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                break;
                            }
                            WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC CLOSE ALL FINISH", MSG_TYPE.WORK, _currMeasurementMLCSeq);

                            if (_procDevice._AutoCal && (_LoadPortSeq._nowRunPort == LOADPORT_ID.NONE || _procDevice._isOnlyCal) && !bCheckWaferRun)
                            {
                                CalRetryCount = 0;
                                TimeReset(MEASUREMENT_ID.MLC);
                                NextSeq(MEASUREMENT_ID.MLC, 911);
                                break;
                            }

                            //yuntest cal 두번 관련 추후 다듬어야됨
                            if (!_machineConfig.CorrectionUse && !_procDevice._MscRun && !_procDevice._MscRepeat && _procJobs.IsRunningAutorun() == _TRUE)
                            {
                                _Cal_WaferInfo.FoupInfo = FoupInfo(_Cal_WaferInfo);
                                curFoupInfo = _LoadPortSeq.GetFoupInfo(_Cal_WaferInfo.FoupInfo);
                            }
                            else
                                curFoupInfo = new FoupInfo();

                            if ((_Cal_WaferInfo.MeasureRecipe.CalCycle == CALIBRATION_CYCLE.FOUP && _Cal_WaferInfo.StartWafer && !curFoupInfo._isCalProcessingCheck) || _Cal_WaferInfo.MeasureRecipe.CalCycle == CALIBRATION_CYCLE.EVERY || (_Cal_WaferInfo.MSC_Wafer && _Cal_WaferInfo.MeasureRecipe.CalCycle != CALIBRATION_CYCLE.NONE))
                            {
                                CalRetryCount = 0;
                                TimeReset(MEASUREMENT_ID.MLC);
                                NextSeq(MEASUREMENT_ID.MLC, 911);
                            }
                            else
                                NextSeq(MEASUREMENT_ID.MLC, 913);

                            break;

                        ////////////////////////////////////////////////////////////////
                        //켈체크
                        case 911:
                            if (_procJobs._doAbortAutorunThr && !bMlcAborting)
                            {
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                break;
                            }

                            fTime = TimeOutCheck(MEASUREMENT_ID.MLC);
                            if (fTime > _machineConfig.CalStableTime)
                            {
                                TimeReset(MEASUREMENT_ID.MLC);
                                NextSeq(MEASUREMENT_ID.MLC);
                                break;
                            }
                            _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, "Cal Stable Time : " + (_machineConfig.CalStableTime - Convert.ToInt32(fTime)).ToString() + "...");
                            _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, "Cal Stable Time : " + (_machineConfig.CalStableTime - Convert.ToInt32(fTime)).ToString() + "...");
                            break;

                        case 912:
                            WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC SET CALIBRATION", MSG_TYPE.WORK, _currMeasurementMLCSeq);
                            _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, "Set Calibration...");
                            _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, "Set Calibration...");
                            swMlc.Restart();
                            returnCode = _procDevice.SetCalibration(_machineConfig.CalTimeOut, _machineConfig.CalWaitTime);
                            swMlc.Stop();
                            tsMlc = swMlc.Elapsed;
                            _procDevice.MlcCalibrationTime = (tsMlc.Hours * 3600) + (tsMlc.Minutes * 60) + tsMlc.Seconds;

                            if (returnCode == _FALSE)
                            {
                                strMsg = "Chamber Is Set Calibration Error";
                                WriteSeqMsg(MEASUREMENT_ID.MLC, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementMLCSeq);
                                _procJobs._doAbortAutorunThr = true;
                                _procMain.SendGemError("[MLC] " + strMsg, 771);
                                //_procJobs._doAbortAutorunThr = true;
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                break;
                            }
                            else if (returnCode == _TIMEOUT)
                            {
                                WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC SET CALIBRATION TIMEOUT", MSG_TYPE.WORK, _currMeasurementMLCSeq);
                                if (CalRetryCount < _machineConfig.CalRetry)
                                {
                                    CalRetryCount++;
                                    WriteSeqMsg(MEASUREMENT_ID.MLC, _procDevice.Loadcell.ErrorDescription + "Loadcell SetCalibration Retry : " + CalRetryCount.ToString(), MSG_TYPE.WARNING, _currMeasurementMLCSeq);
                                    TimeReset(MEASUREMENT_ID.MLC);
                                    NextSeq(MEASUREMENT_ID.MLC, 911);
                                    break;
                                }
                                else
                                {
                                    strMsg = "Chamber Is Set Calibration Time Out";
                                    WriteSeqMsg(MEASUREMENT_ID.MLC, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementMLCSeq);
                                    _procJobs._doAbortAutorunThr = true;
                                    _procMain.SendGemError("[MLC] " + strMsg, 772);
                                    //_procJobs._doAbortAutorunThr = true;
                                    NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                    break;
                                }
                            }
                            //yuntest cal 두번 관련 추후 다듬어야됨
                            if (!_machineConfig.CorrectionUse && !_procDevice._MscRun && !_procDevice._MscRepeat && _Cal_WaferInfo.FoupInfo != string.Empty)
                            {
                                curFoupInfo = _LoadPortSeq.GetFoupInfo(_Cal_WaferInfo.FoupInfo);
                                curFoupInfo._isCalProcessingCheck = true;
                            }

                            WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC SET CALIBRATION FINISH", MSG_TYPE.WORK, _currMeasurementMLCSeq);
                            _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, "Calibration Finish...");
                            _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, "Calibration Finish...");
                            TimeReset(MEASUREMENT_ID.MLC);
                            NextSeq(MEASUREMENT_ID.MLC);
                            break;

                        case 913:
                            if (_procDevice._AutoCal)
                            {
                                ZeroRetryCount = 0;
                                NextSeq(MEASUREMENT_ID.MLC, 921);
                                break;
                            }

                            if (_Cal_WaferInfo.MeasureRecipe.ZeroCycle == ZERO_SET_CYCLE.EVERY ||
                                _Cal_WaferInfo.MeasureRecipe.ZeroCycle == ZERO_SET_CYCLE.NOT_ZERO)
                            {
                                ZeroRetryCount = 0;
                                NextSeq(MEASUREMENT_ID.MLC, 921);
                            }
                            else
                                NextSeq(MEASUREMENT_ID.MLC, 931);

                            TimeReset(MEASUREMENT_ID.MLC);
                            break;


                        ////////////////////////////////////////////////////////////////
                        //제로체크

                        case 921:
                            if (_Cal_WaferInfo != null)
                            {
                                if ((_Cal_WaferInfo.MeasureRecipe.CalCycle == CALIBRATION_CYCLE.FOUP && _Cal_WaferInfo.StartWafer) || _Cal_WaferInfo.MeasureRecipe.CalCycle == CALIBRATION_CYCLE.EVERY || (_Cal_WaferInfo.MSC_Wafer && _Cal_WaferInfo.MeasureRecipe.CalCycle != CALIBRATION_CYCLE.NONE))
                                {
                                    TimeReset(MEASUREMENT_ID.MLC);
                                    NextSeq(MEASUREMENT_ID.MLC);
                                    break;
                                }
                            }
                            fTime = TimeOutCheck(MEASUREMENT_ID.MLC);
                            if (fTime > _machineConfig.ZeroStableTime)
                            {
                                TimeReset(MEASUREMENT_ID.MLC);
                                NextSeq(MEASUREMENT_ID.MLC);
                                break;
                            }
                            _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, "Zero Stable Time : " + (_machineConfig.ZeroStableTime - Convert.ToInt32(fTime)).ToString() + "...");
                            _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, "Zero Stable Time : " + (_machineConfig.ZeroStableTime - Convert.ToInt32(fTime)).ToString() + "...");
                            break;

                        case 922:
                            if (_Cal_WaferInfo != null)
                            {
                                if (_Cal_WaferInfo.MeasureRecipe.ZeroCycle == ZERO_SET_CYCLE.NOT_ZERO && (_procDevice.Loadcell.Value < 0.00002 && _procDevice.Loadcell.Value > -0.00002))
                                {
                                    NextSeq(MEASUREMENT_ID.MLC, 931);
                                    break;
                                }
                            }
                            TimeReset(MEASUREMENT_ID.MLC);
                            NextSeq(MEASUREMENT_ID.MLC);
                            break;

                        case 923:
                            WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC SET ZERO", MSG_TYPE.WORK);
                            _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, "Set Zero...");
                            _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, "Set Zero...");
                            swMlc.Restart();
                            returnCode = _procDevice.SetZero(_machineConfig.ZeroTimeOut, _machineConfig.ZeroWaitTime);
                            swMlc.Stop();
                            tsMlc = swMlc.Elapsed;
                            _procDevice.MlcZeroSetTime = (tsMlc.Hours * 3600) + (tsMlc.Minutes * 60) + tsMlc.Seconds;

                            if (returnCode == _FALSE)
                            {
                                strMsg = "Chamber Is Set Zero Error";
                                WriteSeqMsg(MEASUREMENT_ID.MLC, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementMLCSeq);
                                _procMain.SendGemError("[MLC] " + strMsg, 781);
                                _procJobs._doAbortAutorunThr = true;
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                break;
                            }
                            else if (returnCode == _TIMEOUT)
                            {
                                WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC SET ZERO TIMEOUT", MSG_TYPE.WORK);
                                if (ZeroRetryCount < _machineConfig.ZeroRetry)
                                {
                                    ZeroRetryCount++;
                                    WriteSeqMsg(MEASUREMENT_ID.MLC, "Loadcell SetZero Retry : " + LCRetryCount.ToString(), MSG_TYPE.WARNING, _currMeasurementMLCSeq);
                                    break;
                                }
                                else
                                {
                                    strMsg = "Chamber Is Set Zero Time Out";
                                    WriteSeqMsg(MEASUREMENT_ID.MLC, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currMeasurementMLCSeq);
                                    _procMain.SendGemError("[MLC] " + strMsg, 782);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N301_STOP);
                                    break;
                                }
                            }
                            WriteSeqMsg(MEASUREMENT_ID.MLC, "MLC SET ZERO FINISH", MSG_TYPE.WORK);
                            _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, "Set Zero Finish...");
                            _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, "Set Zero Finish...");
                            TimeReset(MEASUREMENT_ID.MLC);
                            NextSeq(MEASUREMENT_ID.MLC, 931);
                            break;

                        case 931:
                            LCRetryCount = 0;
                            LCRepeatCount = 1;
                            calFinish = true;
                            TimeReset(MEASUREMENT_ID.MLC);
                            if (_machineConfig.CorrectionUse && _procDevice._AutoCal)
                            {
                                _procDevice._isOnlyCal = false;
                                _procDevice._AutoCal = false;
                                _procMain.FormJobs._frmJobsMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, string.Empty);
                                _procMain.FormJobs._frmJobsMain._frmStatusMeasure.ProcessDisplay(MEASUREMENT_ID.MLC, string.Empty);
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N501_RUN);
                            }
                            else
                                NextSeq(MEASUREMENT_ID.MLC, (int)MEASUREMENT_MLC_SEQ.N601_ARM_GET);

                            break;
                    }

                    Thread.Sleep(10);

                    if (_procMain.IsShuttingDownProg) break;
                }
            }
            catch (Exception ex)
            {
                string strMsg = string.Format("Sequence Error({0})", _currMeasurementMLCSeq) + ex.ToString();
                WriteSeqMsg(MEASUREMENT_ID.MLC, strMsg, MSG_TYPE.ERROR);
                _procMain.SendGemError("[MLC] " + strMsg, 799);
            }
        }
        
        int NextCalConditionCheck(ref WaferInfo calWaferInfo)
        {
            int result = 0; //0 대기 , 1 일반웨이퍼, 2 체크웨이퍼

            if (_LoadPortSeq._nowRunPort == LOADPORT_ID.NONE)
            {
                if (bCheckWaferRun)   result = 2;
                else                    result = 0;
            }
            else
            {
                if (bCheckWaferRun)
                {
                    int[] check = { 0, 0, 0, 0 };   //up,down,wbs1,wbs2

                    if (_ArmSeq._ArmUpWaferInfo != null && _ArmSeq._ArmUpWaferInfo.MSC_Wafer)
                    {
                        if (_ArmSeq._ArmDownWaferInfo != null && _ArmSeq._ArmDownWaferInfo.MeasureOK == 0)
                        {
                            if (_ArmSeq._ArmUpWaferInfo.AlignRemainNum < _ArmSeq._ArmDownWaferInfo.AlignRemainNum)      check[1] = 2; //체크우선
                            else                                                                                        check[1] = 1; //일반우선
                        }
                        if (_MeasurementWBS1_WaferInfo != null)
                        {
                            if (_ArmSeq._ArmUpWaferInfo.AlignRemainNum < _MeasurementWBS1_WaferInfo.AlignRemainNum)     check[2] = 2;
                            else                                                                                        check[2] = 1;
                        }
                        if (_MeasurementWBS2_WaferInfo != null)
                        {
                            if (_ArmSeq._ArmUpWaferInfo.AlignRemainNum < _MeasurementWBS2_WaferInfo.AlignRemainNum)     check[3] = 2;
                            else                                                                                        check[3] = 1;
                        }

                        //결과
                        if (check[1] == 1 || check[2] == 1 || check[3] == 1)
                        {
                            if (check[1] == 1 && check[2] != 1 && check[3] != 1)                                                    calWaferInfo = _ArmSeq._ArmDownWaferInfo;
                            else if (check[1] != 1 && check[2] == 1 && check[3] != 1)                                               calWaferInfo = _MeasurementWBS1_WaferInfo;
                            else if (check[1] != 1 && check[2] != 1 && check[3] == 1)                                               calWaferInfo = _MeasurementWBS2_WaferInfo;
                            else if (check[1] == 1 && check[2] == 1 && check[3] != 1)
                            {
                                if (_ArmSeq._ArmDownWaferInfo.AlignRemainNum < _MeasurementWBS1_WaferInfo.AlignRemainNum)           calWaferInfo = _ArmSeq._ArmDownWaferInfo;
                                else                                                                                                calWaferInfo = _MeasurementWBS1_WaferInfo;
                            }
                            else if (check[1] == 1 && check[2] != 1 && check[3] == 1)
                            {
                                if (_ArmSeq._ArmDownWaferInfo.AlignRemainNum < _MeasurementWBS2_WaferInfo.AlignRemainNum)           calWaferInfo = _ArmSeq._ArmDownWaferInfo;
                                else                                                                                                calWaferInfo = _MeasurementWBS2_WaferInfo;
                            }
                            else if (check[1] != 1 && check[2] == 1 && check[3] == 1)
                            {
                                if (_MeasurementWBS1_WaferInfo.AlignRemainNum < _MeasurementWBS2_WaferInfo.AlignRemainNum)          calWaferInfo = _MeasurementWBS1_WaferInfo;
                                else                                                                                                calWaferInfo = _MeasurementWBS2_WaferInfo;
                            }
                            else if (check[1] == 1 && check[2] == 1 && check[3] == 1)
                            {
                                if (_ArmSeq._ArmDownWaferInfo.AlignRemainNum < _MeasurementWBS1_WaferInfo.AlignRemainNum)
                                {
                                    if (_ArmSeq._ArmDownWaferInfo.AlignRemainNum < _MeasurementWBS2_WaferInfo.AlignRemainNum)       calWaferInfo = _ArmSeq._ArmDownWaferInfo;
                                    else                                                                                            calWaferInfo = _MeasurementWBS2_WaferInfo;
                                }
                                else
                                {
                                    if (_MeasurementWBS1_WaferInfo.AlignRemainNum < _MeasurementWBS2_WaferInfo.AlignRemainNum)      calWaferInfo = _MeasurementWBS1_WaferInfo;
                                    else                                                                                            calWaferInfo = _MeasurementWBS2_WaferInfo;
                                }
                            }
                            result = 1;
                        }
                        else result = 2;
                    }
                    else if (_ArmSeq._ArmDownWaferInfo != null && _ArmSeq._ArmDownWaferInfo.MSC_Wafer)
                    {
                        if (_ArmSeq._ArmUpWaferInfo != null)
                        {
                            if (_ArmSeq._ArmDownWaferInfo.AlignRemainNum < _ArmSeq._ArmUpWaferInfo.AlignRemainNum)      check[0] = 2; //체크우선
                            else                                                                                        check[0] = 1; //일반우선
                        }
                        if (_MeasurementWBS1_WaferInfo != null)
                        {
                            if (_ArmSeq._ArmDownWaferInfo.AlignRemainNum < _MeasurementWBS1_WaferInfo.AlignRemainNum)   check[2] = 2;
                            else                                                                                        check[2] = 1;
                        }
                        if (_MeasurementWBS2_WaferInfo != null)
                        {
                            if (_ArmSeq._ArmDownWaferInfo.AlignRemainNum < _MeasurementWBS2_WaferInfo.AlignRemainNum)   check[3] = 2;
                            else                                                                                        check[3] = 1;
                        }
                        //결과
                        if (check[0] == 1 || check[2] == 1 || check[3] == 1)
                        {
                            if (check[0] == 1 && check[2] != 1 && check[3] != 1)                                                    calWaferInfo = _ArmSeq._ArmUpWaferInfo;
                            else if (check[0] != 1 && check[2] == 1 && check[3] != 1)                                               calWaferInfo = _MeasurementWBS1_WaferInfo;
                            else if (check[0] != 1 && check[2] != 1 && check[3] == 1)                                               calWaferInfo = _MeasurementWBS2_WaferInfo;
                            else if (check[0] == 1 && check[2] == 1 && check[3] != 1)
                            {
                                if (_ArmSeq._ArmUpWaferInfo.AlignRemainNum < _MeasurementWBS1_WaferInfo.AlignRemainNum)             calWaferInfo = _ArmSeq._ArmUpWaferInfo;
                                else                                                                                                calWaferInfo = _MeasurementWBS1_WaferInfo;
                            }
                            else if (check[0] == 1 && check[2] != 1 && check[3] == 1)
                            {
                                if (_ArmSeq._ArmUpWaferInfo.AlignRemainNum < _MeasurementWBS2_WaferInfo.AlignRemainNum)             calWaferInfo = _ArmSeq._ArmUpWaferInfo;
                                else                                                                                                calWaferInfo = _MeasurementWBS2_WaferInfo;
                            }
                            else if (check[0] != 1 && check[2] == 1 && check[3] == 1)
                            {
                                if (_MeasurementWBS1_WaferInfo.AlignRemainNum < _MeasurementWBS2_WaferInfo.AlignRemainNum)          calWaferInfo = _MeasurementWBS1_WaferInfo;
                                else                                                                                                calWaferInfo = _MeasurementWBS2_WaferInfo;
                            }
                            else if (check[0] == 1 && check[2] == 1 && check[3] == 1)
                            {
                                if (_ArmSeq._ArmUpWaferInfo.AlignRemainNum < _MeasurementWBS1_WaferInfo.AlignRemainNum)
                                {
                                    if (_ArmSeq._ArmUpWaferInfo.AlignRemainNum < _MeasurementWBS2_WaferInfo.AlignRemainNum)         calWaferInfo = _ArmSeq._ArmUpWaferInfo;
                                    else                                                                                            calWaferInfo = _MeasurementWBS2_WaferInfo;
                                }
                                else
                                {
                                    if (_MeasurementWBS1_WaferInfo.AlignRemainNum < _MeasurementWBS2_WaferInfo.AlignRemainNum)      calWaferInfo = _MeasurementWBS1_WaferInfo;
                                    else                                                                                            calWaferInfo = _MeasurementWBS2_WaferInfo;
                                }
                            }
                            result = 1;
                        }
                        else result = 2;
                    }
                    else if (_MeasurementWBS1_WaferInfo != null && _MeasurementWBS1_WaferInfo.MSC_Wafer)
                    {
                        if (_ArmSeq._ArmUpWaferInfo != null)
                        {
                            if (_MeasurementWBS1_WaferInfo.AlignRemainNum < _ArmSeq._ArmUpWaferInfo.AlignRemainNum)     check[0] = 2; //체크우선
                            else                                                                                        check[0] = 1; //일반우선
                        }
                        if (_ArmSeq._ArmDownWaferInfo != null && _ArmSeq._ArmDownWaferInfo.MeasureOK == 0)
                        {
                            if (_MeasurementWBS1_WaferInfo.AlignRemainNum < _ArmSeq._ArmDownWaferInfo.AlignRemainNum)   check[1] = 2;
                            else                                                                                        check[1] = 1;
                        }
                        if (_MeasurementWBS2_WaferInfo != null)
                        {
                            if (_MeasurementWBS1_WaferInfo.AlignRemainNum < _MeasurementWBS2_WaferInfo.AlignRemainNum)  check[3] = 2;
                            else                                                                                        check[3] = 1;
                        }
                        //결과
                        if (check[0] == 1 || check[1] == 1 || check[3] == 1)
                        {
                            if (check[0] == 1 && check[1] != 1 && check[3] != 1)                                                    calWaferInfo = _ArmSeq._ArmUpWaferInfo;
                            else if (check[0] != 1 && check[1] == 1 && check[3] != 1)                                               calWaferInfo = _ArmSeq._ArmDownWaferInfo;
                            else if (check[0] != 1 && check[1] != 1 && check[3] == 1)                                               calWaferInfo = _MeasurementWBS2_WaferInfo;
                            else if (check[0] == 1 && check[1] == 1 && check[3] != 1)
                            {
                                if (_ArmSeq._ArmUpWaferInfo.AlignRemainNum < _ArmSeq._ArmDownWaferInfo.AlignRemainNum)              calWaferInfo = _ArmSeq._ArmUpWaferInfo;
                                else                                                                                                calWaferInfo = _ArmSeq._ArmDownWaferInfo;
                            }
                            else if (check[0] == 1 && check[1] != 1 && check[3] == 1)
                            {
                                if (_ArmSeq._ArmUpWaferInfo.AlignRemainNum < _MeasurementWBS2_WaferInfo.AlignRemainNum)             calWaferInfo = _ArmSeq._ArmUpWaferInfo;
                                else                                                                                                calWaferInfo = _MeasurementWBS2_WaferInfo;
                            }
                            else if (check[0] != 1 && check[1] == 1 && check[3] == 1)
                            {
                                if (_ArmSeq._ArmDownWaferInfo.AlignRemainNum < _MeasurementWBS2_WaferInfo.AlignRemainNum)           calWaferInfo = _ArmSeq._ArmDownWaferInfo;
                                else                                                                                                calWaferInfo = _MeasurementWBS2_WaferInfo;
                            }
                            else if (check[0] == 1 && check[1] == 1 && check[3] == 1)
                            {
                                if (_ArmSeq._ArmUpWaferInfo.AlignRemainNum < _ArmSeq._ArmDownWaferInfo.AlignRemainNum)
                                {
                                    if (_ArmSeq._ArmUpWaferInfo.AlignRemainNum < _MeasurementWBS2_WaferInfo.AlignRemainNum)         calWaferInfo = _ArmSeq._ArmUpWaferInfo;
                                    else                                                                                            calWaferInfo = _MeasurementWBS2_WaferInfo;
                                }
                                else
                                {
                                    if (_ArmSeq._ArmDownWaferInfo.AlignRemainNum < _MeasurementWBS2_WaferInfo.AlignRemainNum)       calWaferInfo = _ArmSeq._ArmDownWaferInfo;
                                    else                                                                                            calWaferInfo = _MeasurementWBS2_WaferInfo;
                                }
                            }
                            result = 1;
                        }
                        else result = 2;
                    }
                    else if (_MeasurementWBS2_WaferInfo != null && _MeasurementWBS2_WaferInfo.MSC_Wafer)
                    {
                        if (_ArmSeq._ArmUpWaferInfo != null)
                        {
                            if (_MeasurementWBS2_WaferInfo.AlignRemainNum < _ArmSeq._ArmUpWaferInfo.AlignRemainNum)     check[0] = 2; //체크우선
                            else                                                                                        check[0] = 1; //일반우선
                        }
                        if (_ArmSeq._ArmDownWaferInfo != null && _ArmSeq._ArmDownWaferInfo.MeasureOK == 0)
                        {
                            if (_MeasurementWBS2_WaferInfo.AlignRemainNum < _ArmSeq._ArmDownWaferInfo.AlignRemainNum)   check[1] = 2;
                            else                                                                                        check[1] = 1;
                        }
                        if (_MeasurementWBS1_WaferInfo != null)
                        {
                            if (_MeasurementWBS2_WaferInfo.AlignRemainNum < _MeasurementWBS1_WaferInfo.AlignRemainNum)  check[2] = 2;
                            else                                                                                        check[2] = 1;
                        }
                        //결과
                        if (check[0] == 1 || check[1] == 1 || check[2] == 1)
                        {
                            if (check[0] == 1 && check[1] != 1 && check[2] != 1)                                                    calWaferInfo = _ArmSeq._ArmUpWaferInfo;
                            else if (check[0] != 1 && check[1] == 1 && check[2] != 1)                                               calWaferInfo = _ArmSeq._ArmDownWaferInfo;
                            else if (check[0] != 1 && check[1] != 1 && check[2] == 1)                                               calWaferInfo = _MeasurementWBS1_WaferInfo;
                            else if (check[0] == 1 && check[1] == 1 && check[2] != 1)
                            {
                                if (_ArmSeq._ArmUpWaferInfo.AlignRemainNum < _ArmSeq._ArmDownWaferInfo.AlignRemainNum)              calWaferInfo = _ArmSeq._ArmUpWaferInfo;
                                else                                                                                                calWaferInfo = _ArmSeq._ArmDownWaferInfo;
                            }
                            else if (check[0] == 1 && check[1] != 1 && check[2] == 1)
                            {
                                if (_ArmSeq._ArmUpWaferInfo.AlignRemainNum < _MeasurementWBS1_WaferInfo.AlignRemainNum)             calWaferInfo = _ArmSeq._ArmUpWaferInfo;
                                else                                                                                                calWaferInfo = _MeasurementWBS1_WaferInfo;
                            }
                            else if (check[0] != 1 && check[1] == 1 && check[2] == 1)
                            {
                                if (_ArmSeq._ArmDownWaferInfo.AlignRemainNum < _MeasurementWBS1_WaferInfo.AlignRemainNum)           calWaferInfo = _ArmSeq._ArmDownWaferInfo;
                                else                                                                                                calWaferInfo = _MeasurementWBS1_WaferInfo;
                            }
                            else if (check[0] == 1 && check[1] == 1 && check[2] == 1)
                            {
                                if (_ArmSeq._ArmUpWaferInfo.AlignRemainNum < _ArmSeq._ArmDownWaferInfo.AlignRemainNum)
                                {
                                    if (_ArmSeq._ArmUpWaferInfo.AlignRemainNum < _MeasurementWBS1_WaferInfo.AlignRemainNum)         calWaferInfo = _ArmSeq._ArmUpWaferInfo;
                                    else                                                                                            calWaferInfo = _MeasurementWBS1_WaferInfo;
                                }
                                else
                                {
                                    if (_ArmSeq._ArmDownWaferInfo.AlignRemainNum < _MeasurementWBS1_WaferInfo.AlignRemainNum)       calWaferInfo = _ArmSeq._ArmDownWaferInfo;
                                    else                                                                                            calWaferInfo = _MeasurementWBS1_WaferInfo;
                                }
                            }
                            result = 1;
                        }
                        else result = 2;
                    }
                    else if (_MeasurementMSC_WaferInfo != null)
                    {
                        if (_ArmSeq._ArmUpWaferInfo != null)
                        {
                            if (_MeasurementMSC_WaferInfo.AlignRemainNum < _ArmSeq._ArmUpWaferInfo.AlignRemainNum)      check[0] = 2; //체크우선
                            else                                                                                        check[0] = 1; //일반우선
                        }
                        if (_ArmSeq._ArmDownWaferInfo != null && _ArmSeq._ArmDownWaferInfo.MeasureOK == 0)
                        {
                            if (_MeasurementMSC_WaferInfo.AlignRemainNum < _ArmSeq._ArmDownWaferInfo.AlignRemainNum)    check[1] = 2;
                            else                                                                                        check[1] = 1;
                        }
                        if (_MeasurementWBS1_WaferInfo != null)
                        {
                            if (_MeasurementMSC_WaferInfo.AlignRemainNum < _MeasurementWBS1_WaferInfo.AlignRemainNum)   check[2] = 2;
                            else                                                                                        check[2] = 1;
                        }
                        if (_MeasurementWBS2_WaferInfo != null)
                        {
                            if (_MeasurementMSC_WaferInfo.AlignRemainNum < _MeasurementWBS2_WaferInfo.AlignRemainNum)   check[3] = 2;
                            else                                                                                        check[3] = 1;
                        }
                        //결과
                        if (check[0] == 1 || check[1] == 1 || check[2] == 1 || check[3] == 1)
                        {
                            if (check[0] == 1 && check[1] != 1 && check[2] != 1 && check[3] != 1)                                   calWaferInfo = _ArmSeq._ArmUpWaferInfo;
                            else if (check[0] != 1 && check[1] == 1 && check[2] != 1 && check[3] != 1)                              calWaferInfo = _ArmSeq._ArmDownWaferInfo;
                            else if (check[0] != 1 && check[1] != 1 && check[2] == 1 && check[3] != 1)                              calWaferInfo = _MeasurementWBS1_WaferInfo;
                            else if (check[0] != 1 && check[1] != 1 && check[2] != 1 && check[3] == 1)                              calWaferInfo = _MeasurementWBS2_WaferInfo;
                            else if (check[0] == 1 && check[1] == 1 && check[2] != 1 && check[3] != 1)
                            {
                                if (_ArmSeq._ArmUpWaferInfo.AlignRemainNum < _ArmSeq._ArmDownWaferInfo.AlignRemainNum)              calWaferInfo = _ArmSeq._ArmUpWaferInfo;
                                else                                                                                                calWaferInfo = _ArmSeq._ArmDownWaferInfo;
                            }
                            else if (check[0] == 1 && check[1] != 1 && check[2] == 1 && check[3] != 1)
                            {
                                if (_ArmSeq._ArmUpWaferInfo.AlignRemainNum < _MeasurementWBS1_WaferInfo.AlignRemainNum)             calWaferInfo = _ArmSeq._ArmUpWaferInfo;
                                else                                                                                                calWaferInfo = _MeasurementWBS1_WaferInfo;
                            }
                            else if (check[0] != 1 && check[1] == 1 && check[2] == 1 && check[3] != 1)
                            {
                                if (_ArmSeq._ArmDownWaferInfo.AlignRemainNum < _MeasurementWBS1_WaferInfo.AlignRemainNum)           calWaferInfo = _ArmSeq._ArmDownWaferInfo;
                                else                                                                                                calWaferInfo = _MeasurementWBS1_WaferInfo;
                            }
                            else if (check[0] == 1 && check[1] != 1 && check[2] != 1 && check[3] == 1)
                            {
                                if (_ArmSeq._ArmUpWaferInfo.AlignRemainNum < _MeasurementWBS2_WaferInfo.AlignRemainNum)             calWaferInfo = _ArmSeq._ArmUpWaferInfo;
                                else                                                                                                calWaferInfo = _MeasurementWBS2_WaferInfo;
                            }
                            else if (check[0] != 1 && check[1] == 1 && check[2] != 1 && check[3] == 1)
                            {
                                if (_ArmSeq._ArmDownWaferInfo.AlignRemainNum < _MeasurementWBS2_WaferInfo.AlignRemainNum)           calWaferInfo = _ArmSeq._ArmDownWaferInfo;
                                else                                                                                                calWaferInfo = _MeasurementWBS2_WaferInfo;
                            }
                            else if (check[0] != 1 && check[1] != 1 && check[2] == 1 && check[3] == 1)
                            {
                                if (_MeasurementWBS1_WaferInfo.AlignRemainNum < _MeasurementWBS2_WaferInfo.AlignRemainNum)          calWaferInfo = _MeasurementWBS1_WaferInfo;
                                else                                                                                                calWaferInfo = _MeasurementWBS2_WaferInfo;
                            }
                            else if (check[0] == 1 && check[1] == 1 && check[2] == 1 && check[3] != 1)
                            {
                                if (_ArmSeq._ArmUpWaferInfo.AlignRemainNum < _ArmSeq._ArmDownWaferInfo.AlignRemainNum)              calWaferInfo = _ArmSeq._ArmUpWaferInfo;
                                else
                                {
                                    if (_ArmSeq._ArmDownWaferInfo.AlignRemainNum < _MeasurementWBS1_WaferInfo.AlignRemainNum)       calWaferInfo = _ArmSeq._ArmDownWaferInfo;
                                    else                                                                                            calWaferInfo = _MeasurementWBS1_WaferInfo;
                                }
                            }
                            else if (check[0] == 1 && check[1] == 1 && check[2] != 1 && check[3] == 1)
                            {
                                if (_ArmSeq._ArmUpWaferInfo.AlignRemainNum < _ArmSeq._ArmDownWaferInfo.AlignRemainNum)              calWaferInfo = _ArmSeq._ArmUpWaferInfo;
                                else
                                {
                                    if (_ArmSeq._ArmDownWaferInfo.AlignRemainNum < _MeasurementWBS2_WaferInfo.AlignRemainNum)       calWaferInfo = _ArmSeq._ArmDownWaferInfo;
                                    else                                                                                            calWaferInfo = _MeasurementWBS2_WaferInfo;
                                }
                            }
                            else if (check[0] == 1 && check[1] != 1 && check[2] == 1 && check[3] == 1)
                            {
                                if (_ArmSeq._ArmUpWaferInfo.AlignRemainNum < _MeasurementWBS1_WaferInfo.AlignRemainNum)             calWaferInfo = _ArmSeq._ArmUpWaferInfo;
                                else
                                {
                                    if (_MeasurementWBS1_WaferInfo.AlignRemainNum < _MeasurementWBS2_WaferInfo.AlignRemainNum)      calWaferInfo = _MeasurementWBS1_WaferInfo;
                                    else                                                                                            calWaferInfo = _MeasurementWBS2_WaferInfo;
                                }
                            }
                            else if (check[0] != 1 && check[1] == 1 && check[2] == 1 && check[3] == 1)
                            {
                                if (_ArmSeq._ArmDownWaferInfo.AlignRemainNum < _MeasurementWBS1_WaferInfo.AlignRemainNum)           calWaferInfo = _ArmSeq._ArmDownWaferInfo;
                                else
                                {
                                    if (_MeasurementWBS1_WaferInfo.AlignRemainNum < _MeasurementWBS2_WaferInfo.AlignRemainNum)      calWaferInfo = _MeasurementWBS1_WaferInfo;
                                    else                                                                                            calWaferInfo = _MeasurementWBS2_WaferInfo;
                                }
                            }
                            else if (check[0] == 1 && check[1] == 1 && check[2] == 1 && check[3] == 1)
                            {
                                if (_procJobs._procLoadport._nowRunPort == _ArmSeq._ArmUpWaferInfo.LoadportId)                      calWaferInfo = _ArmSeq._ArmUpWaferInfo;
                                else if (_procJobs._procLoadport._nowRunPort == _ArmSeq._ArmDownWaferInfo.LoadportId)               calWaferInfo = _ArmSeq._ArmDownWaferInfo;
                                else if (_procJobs._procLoadport._nowRunPort == _MeasurementWBS1_WaferInfo.LoadportId)              calWaferInfo = _MeasurementWBS1_WaferInfo;
                                else if (_procJobs._procLoadport._nowRunPort == _MeasurementWBS2_WaferInfo.LoadportId)              calWaferInfo = _MeasurementWBS2_WaferInfo;
                            }
                            result = 1;
                        }
                        else result = 2;
                    }
                }
                else
                {
                    if (_LoadPortSeq._nowRunPort == LOADPORT_ID.LEFT)
                    {
                        if (_LoadPortSeq._LeftFoupInfo == null) return 0;
                        if (_LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs1SeqNo == 1 && _LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs2SeqNo == 2)
                        {
                            if (_MeasurementWBS2_WaferInfo != null && _MeasurementWBS2_WaferInfo.MeasureOK == 0)        {   calWaferInfo = _MeasurementWBS2_WaferInfo;  result = 1; }
                            else if (_MeasurementWBS1_WaferInfo != null && _MeasurementWBS1_WaferInfo.MeasureOK == 0)   {   calWaferInfo = _MeasurementWBS1_WaferInfo;  result = 1; }
                            else if (_ArmSeq._ArmUpWaferInfo != null && _ArmSeq._ArmUpWaferInfo.MeasureOK == 0)         {   calWaferInfo = _ArmSeq._ArmUpWaferInfo;     result = 1; }
                            else if (_ArmSeq._ArmDownWaferInfo != null && _ArmSeq._ArmDownWaferInfo.MeasureOK == 0)     {   calWaferInfo = _ArmSeq._ArmDownWaferInfo;   result = 1; }
                            else                                                                                        {   calWaferInfo = null;                        result = 0; }
                        }
                        else if (_LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs2SeqNo == 1 && _LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs1SeqNo == 2)
                        {
                            if (_MeasurementWBS1_WaferInfo != null && _MeasurementWBS1_WaferInfo.MeasureOK == 0)        {   calWaferInfo = _MeasurementWBS1_WaferInfo;  result = 1; }
                            else if (_MeasurementWBS2_WaferInfo != null && _MeasurementWBS2_WaferInfo.MeasureOK == 0)   {   calWaferInfo = _MeasurementWBS2_WaferInfo;  result = 1; }
                            else if (_ArmSeq._ArmUpWaferInfo != null && _ArmSeq._ArmUpWaferInfo.MeasureOK == 0)         {   calWaferInfo = _ArmSeq._ArmUpWaferInfo;     result = 1; }
                            else if (_ArmSeq._ArmDownWaferInfo != null && _ArmSeq._ArmDownWaferInfo.MeasureOK == 0)     {   calWaferInfo = _ArmSeq._ArmDownWaferInfo;   result = 1; }
                            else                                                                                        {   calWaferInfo = null;                        result = 0; }
                        }
                        else if ((_LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs2SeqNo == 1 || _LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs2SeqNo == 2) && _LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs1SeqNo == 0)
                        {
                            if (_MeasurementWBS2_WaferInfo != null && _MeasurementWBS2_WaferInfo.MeasureOK == 0)        {   calWaferInfo = _MeasurementWBS2_WaferInfo;  result = 1; }
                            else if (_MeasurementWBS1_WaferInfo != null && _MeasurementWBS1_WaferInfo.MeasureOK == 0)   {   calWaferInfo = _MeasurementWBS1_WaferInfo;  result = 1; }
                            else if (_ArmSeq._ArmUpWaferInfo != null && _ArmSeq._ArmUpWaferInfo.MeasureOK == 0)         {   calWaferInfo = _ArmSeq._ArmUpWaferInfo;     result = 1; }
                            else if (_ArmSeq._ArmDownWaferInfo != null && _ArmSeq._ArmDownWaferInfo.MeasureOK == 0)     {   calWaferInfo = _ArmSeq._ArmDownWaferInfo;   result = 1; }
                            else                                                                                        {   calWaferInfo = null;                        result = 0; }
                        }
                        else if ((_LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs1SeqNo == 1 || _LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs1SeqNo == 2) && _LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs2SeqNo == 0)
                        {
                            if (_MeasurementWBS1_WaferInfo != null && _MeasurementWBS1_WaferInfo.MeasureOK == 0)        {   calWaferInfo = _MeasurementWBS1_WaferInfo;  result = 1; }
                            else if (_MeasurementWBS2_WaferInfo != null && _MeasurementWBS2_WaferInfo.MeasureOK == 0)   {   calWaferInfo = _MeasurementWBS2_WaferInfo;  result = 1; }
                            else if (_ArmSeq._ArmUpWaferInfo != null && _ArmSeq._ArmUpWaferInfo.MeasureOK == 0)         {   calWaferInfo = _ArmSeq._ArmUpWaferInfo;     result = 1; }
                            else if (_ArmSeq._ArmDownWaferInfo != null && _ArmSeq._ArmDownWaferInfo.MeasureOK == 0)     {   calWaferInfo = _ArmSeq._ArmDownWaferInfo;   result = 1; }
                            else                                                                                        {   calWaferInfo = null;                        result = 0; }
                        }
                    }
                    else if(_LoadPortSeq._nowRunPort == LOADPORT_ID.RIGHT)
                    {
                        if (_LoadPortSeq._RightFoupInfo == null) return 0;
                        if (_LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs1SeqNo == 1 && _LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs2SeqNo == 2)
                        {
                            if (_MeasurementWBS2_WaferInfo != null && _MeasurementWBS2_WaferInfo.MeasureOK == 0) { calWaferInfo = _MeasurementWBS2_WaferInfo; result = 1; }
                            else if (_MeasurementWBS1_WaferInfo != null && _MeasurementWBS1_WaferInfo.MeasureOK == 0) { calWaferInfo = _MeasurementWBS1_WaferInfo; result = 1; }
                            else if (_ArmSeq._ArmUpWaferInfo != null && _ArmSeq._ArmUpWaferInfo.MeasureOK == 0) { calWaferInfo = _ArmSeq._ArmUpWaferInfo; result = 1; }
                            else if (_ArmSeq._ArmDownWaferInfo != null && _ArmSeq._ArmDownWaferInfo.MeasureOK == 0) { calWaferInfo = _ArmSeq._ArmDownWaferInfo; result = 1; }
                            else { calWaferInfo = null; result = 0; }
                        }
                        else if (_LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs2SeqNo == 1 && _LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs1SeqNo == 2)
                        {
                            if (_MeasurementWBS1_WaferInfo != null && _MeasurementWBS1_WaferInfo.MeasureOK == 0) { calWaferInfo = _MeasurementWBS1_WaferInfo; result = 1; }
                            else if (_MeasurementWBS2_WaferInfo != null && _MeasurementWBS2_WaferInfo.MeasureOK == 0) { calWaferInfo = _MeasurementWBS2_WaferInfo; result = 1; }
                            else if (_ArmSeq._ArmUpWaferInfo != null && _ArmSeq._ArmUpWaferInfo.MeasureOK == 0) { calWaferInfo = _ArmSeq._ArmUpWaferInfo; result = 1; }
                            else if (_ArmSeq._ArmDownWaferInfo != null && _ArmSeq._ArmDownWaferInfo.MeasureOK == 0) { calWaferInfo = _ArmSeq._ArmDownWaferInfo; result = 1; }
                            else { calWaferInfo = null; result = 0; }
                        }
                        else if ((_LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs2SeqNo == 1 || _LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs2SeqNo == 2) && _LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs1SeqNo == 0)
                        {
                            if (_MeasurementWBS2_WaferInfo != null && _MeasurementWBS2_WaferInfo.MeasureOK == 0) { calWaferInfo = _MeasurementWBS2_WaferInfo; result = 1; }
                            else if (_MeasurementWBS1_WaferInfo != null && _MeasurementWBS1_WaferInfo.MeasureOK == 0) { calWaferInfo = _MeasurementWBS1_WaferInfo; result = 1; }
                            else if (_ArmSeq._ArmUpWaferInfo != null && _ArmSeq._ArmUpWaferInfo.MeasureOK == 0) { calWaferInfo = _ArmSeq._ArmUpWaferInfo; result = 1; }
                            else if (_ArmSeq._ArmDownWaferInfo != null && _ArmSeq._ArmDownWaferInfo.MeasureOK == 0) { calWaferInfo = _ArmSeq._ArmDownWaferInfo; result = 1; }
                            else { calWaferInfo = null; result = 0; }
                        }
                        else if ((_LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs1SeqNo == 1 || _LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs1SeqNo == 2) && _LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs2SeqNo == 0)
                        {
                            if (_MeasurementWBS1_WaferInfo != null && _MeasurementWBS1_WaferInfo.MeasureOK == 0) { calWaferInfo = _MeasurementWBS1_WaferInfo; result = 1; }
                            else if (_MeasurementWBS2_WaferInfo != null && _MeasurementWBS2_WaferInfo.MeasureOK == 0) { calWaferInfo = _MeasurementWBS2_WaferInfo; result = 1; }
                            else if (_ArmSeq._ArmUpWaferInfo != null && _ArmSeq._ArmUpWaferInfo.MeasureOK == 0) { calWaferInfo = _ArmSeq._ArmUpWaferInfo; result = 1; }
                            else if (_ArmSeq._ArmDownWaferInfo != null && _ArmSeq._ArmDownWaferInfo.MeasureOK == 0) { calWaferInfo = _ArmSeq._ArmDownWaferInfo; result = 1; }
                            else { calWaferInfo = null; result = 0; }
                        }
                    }
                }
            }

            if (result == 0) calWaferInfo = null;
            else if (result == 2)
            {
                //calWaferInfo = _MeasurementMSC_WaferInfo == null ? new WaferInfo() : _MeasurementMSC_WaferInfo;
                calWaferInfo = _MeasurementMSC_WaferInfo ?? new WaferInfo();
                calWaferInfo.MeasureRecipe = _procMain.ProcRecipe.GetCheckWaferRecipeModel();
                calWaferInfo.MSC_Wafer = true;
            }

            return result;
        }

        double TimeOutCheck(MEASUREMENT_ID Id)
        {
            double totalTime = 0;

            switch (Id)
            {
                case MEASUREMENT_ID.WBS1:
                    totalTime = (DateTime.Now - dtStartWBS1Time).TotalSeconds;
                    break;
                case MEASUREMENT_ID.MSC:
                    totalTime = (DateTime.Now - dtStartMSCTime).TotalSeconds;
                    break;
                case MEASUREMENT_ID.WBS2:
                    totalTime = (DateTime.Now - dtStartWBS2Time).TotalSeconds;
                    break;
                case MEASUREMENT_ID.MLC:
                    totalTime = (DateTime.Now - dtStartMLCTime).TotalSeconds;
                    break;
            }
            return totalTime;
        }

        void TimeReset(MEASUREMENT_ID Id)
        {
            switch (Id)
            {
                case MEASUREMENT_ID.WBS1:
                    dtStartWBS1Time = DateTime.Now;
                    break;
                case MEASUREMENT_ID.MSC:
                    dtStartMSCTime = DateTime.Now;
                    break;
                case MEASUREMENT_ID.WBS2:
                    dtStartWBS2Time = DateTime.Now;
                    break;
                case MEASUREMENT_ID.MLC:
                    dtStartMLCTime = DateTime.Now;
                    break;
            }
        }

        private void NextSeq(MEASUREMENT_ID Id, int next = -1)
        {
            switch (Id)
            {
                case MEASUREMENT_ID.WBS1:
                    if (next < 0) _currMeasurementWBS1Seq++;
                    else _currMeasurementWBS1Seq = next;
                    break;
                case MEASUREMENT_ID.MSC:
                    if (next < 0) _currMeasurementMSCSeq++;
                    else _currMeasurementMSCSeq = next;
                    break;
                case MEASUREMENT_ID.WBS2:
                    if (next < 0) _currMeasurementWBS2Seq++;
                    else _currMeasurementWBS2Seq = next;
                    break;
                case MEASUREMENT_ID.MLC:
                    if (next < 0) _currMeasurementMLCSeq++;
                    else _currMeasurementMLCSeq = next;
                    break;
            }
        }

        public bool MLCMeasureCheck()
        {
            try
            {
                if (_MeasurementMLC_WaferInfo != null && _MeasurementMLC_WaferInfo.MeasureOK > 0 && !_MeasurementMLC_WaferInfo.MSC_Wafer)
                    return true;
                else
                    return false;
            }
            catch
            {
                return false;
            }
        }

        private void WriteSeqMsg(MEASUREMENT_ID Id, string msg, MSG_TYPE msg_Type, int currSequence = 0)
        {
            switch (Id)
            {
                case MEASUREMENT_ID.WBS1:
                    if (currSequence == 0)  WriteLog(string.Format("MEASUREMENT WBS1 : {0}", msg), TYPE.AUTO, msg_Type);
                    else                    WriteLog(string.Format("MEASUREMENT WBS1({0}) : {1}", currSequence, msg), TYPE.AUTO, msg_Type);
                    break;

                case MEASUREMENT_ID.MSC:
                    if (currSequence == 0)  WriteLog(string.Format("MEASUREMENT MSC : {0}", msg), TYPE.AUTO, msg_Type);
                    else                    WriteLog(string.Format("MEASUREMENT MSC({0}) : {1}", currSequence, msg), TYPE.AUTO, msg_Type);
                    break;

                case MEASUREMENT_ID.WBS2:
                    if (currSequence == 0)  WriteLog(string.Format("MEASUREMENT WBS2 : {0}", msg), TYPE.AUTO, msg_Type);
                    else                    WriteLog(string.Format("MEASUREMENT WBS2({0}) : {1}", currSequence, msg), TYPE.AUTO, msg_Type);
                    break;

                case MEASUREMENT_ID.MLC:
                    if (currSequence == 0)  WriteLog(string.Format("MEASUREMENT MLC : {0}", msg), TYPE.AUTO, msg_Type);
                    else                    WriteLog(string.Format("MEASUREMENT MLC({0}) : {1}", currSequence, msg), TYPE.AUTO, msg_Type);
                    break;
            }
        }

        private string FoupInfo(WaferInfo waferInfo)
        {
            string strName = string.Empty;

            try
            {
                if (waferInfo.MSC_Wafer)
                    strName = "C/W";
                else
                {
                    if (waferInfo.LoadportId == LOADPORT_ID.LEFT)
                        strName = "LP1";
                    else
                        strName = "LP2";
                }
            }
            catch { }

            return strName;
        }

        double Wbs1VacuumTimeCheck()
        {
            return (DateTime.Now - dtWbs1VacuumCheckStartTime).TotalSeconds;
        }

        double Wbs2VacuumTimeCheck()
        {
            return (DateTime.Now - dtWbs2VacuumCheckStartTime).TotalSeconds;
        }

        void Wbs1VacuumCheckTimeReset()
        {
            dtWbs1VacuumCheckStartTime = DateTime.Now;
        }

        void Wbs2VacuumCheckTimeReset()
        {
            dtWbs2VacuumCheckStartTime = DateTime.Now;
        }
    }
}
