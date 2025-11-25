using System;
using System.Threading;
using System.Diagnostics;

using uMass_ST.Libraries;
using uMass_ST.Definitions;
using uMass_ST.Utilities;
using uMass_ST.Forms;

using System.Diagnostics;

using static uMass_ST.Utilities.Log;
using static uMass_ST.Definitions.RETURN_CODE;

namespace uMass_ST.Processes
{
    public enum LOADPORT_SEQ : int
    {
        N000_END = 0,

        N201_PAUSE = 201,

        N301_STOP = 301,                    //STOP 동작

        N501_RUN = 501,                     //RUN 동작(조건대기)

        N601_GET_CASSETTE_PIO = 601,        //카세트 받기 동작(PIO & 유저)

        N621_FOUP_CLAMP = 621,              //FOUP CLAMP

        N651_RFID_READ = 651,               //RFID 읽기

        N701_LOADING = 701,                 //Cassette Open & Mapping (Loading)

        N801_GET_WAFER = 801,               //웨이퍼 받기 동작

        N1301_DOOROPEN = 1301,             //Cassette DOOROPEN (slot용)

        N1401_DOORCLOSE = 1401,             //Cassette DOORCLOSE (slot용)

        N1501_UNLOADING = 1501,             //Cassette Close (Loading)

        N1601_PUT_CASSETTE_PIO = 1601,      //카세트 보내기 동작(PIO & 유저)

        N1801_PUT_WAFER = 1801,             //웨이퍼 보내기 동작

        Nxx_MAX,
    }

    public enum LOADPORT_LEFT_COMMUNICATION : int
    {
        LOADPORT_LEFT_NONE = 0,

        LOADPORT_LEFT_GET_READY,
        LOADPORT_LEFT_GET_FINISH,

        LOADPORT_LEFT_PUT_READY,
        LOADPORT_LEFT_PUT_FINISH,
    }

    public enum LOADPORT_RIGHT_COMMUNICATION : int
    {
        LOADPORT_RIGHT_NONE = 0,

        LOADPORT_RIGHT_GET_READY,
        LOADPORT_RIGHT_GET_FINISH,

        LOADPORT_RIGHT_PUT_READY,
        LOADPORT_RIGHT_PUT_FINISH,
    }

    public class LoadPortSequence
    {
        private ProcessMain _procMain;
        private ProcessJobs _procJobs;
        private ProcessDevice _procDevice;

        private ArmSequence _ArmSeq;
        private MeasurementSequence _MeasurementSeq;

        private CHirataLoadPort _LeftLoadPort;
        private CHirataLoadPort _RightLoadPort;

        private MachineConfigModel _machineConfig;

        private Thread _thrLeftLoadPort;
        private Thread _thrRightLoadPort;

        public LOADPORT_LEFT_COMMUNICATION _LeftLoadportCommunication;
        public LOADPORT_RIGHT_COMMUNICATION _RightLoadportCommunication;

        public FoupInfo _LeftFoupInfo;
        public FoupInfo _RightFoupInfo;

        public WaferInfo _LeftWaferInfo;
        public WaferInfo _RightWaferInfo;

        public LOADPORT_ID _nowRunPort;

        public int _currLeftSeq;
        public int _currRightSeq;
        //public int _lastAutoSeq;

        public int _currLeftSlot;
        public int _currRightSlot;

        int RfidTimeOut = 60;

        public bool[] _LeftlistCheckedSlots;
        public bool[] _RightlistCheckedSlots;

        public bool _nextFoup;
        public bool _LeftFirstCheck;
        public bool _RightFirstCheck;
        public bool _LeftLastCheck;
        public bool _RightLastCheck;


        public bool _isLeftLast = false;
        public bool _isRightLast = false;

        public bool _LeftInFoupCheck;
        public bool _RightInFoupCheck;

        bool bLeftAborting;
        bool bRightAborting;

        //bool bthrLeftStopcheck;
        //bool bthrRightStopcheck;

        public int LeftRepeatCount = 0;
        public int RightRepeatCount = 0;

        DateTime dtRfidLeftReadStartTime;
        DateTime dtRfidRightReadStartTime;
        DateTime dtLeftStartTime;
        DateTime dtRightStartTime;
        DateTime dtLeftMappingEndTime;
        DateTime dtRightMappingEndTime;

        const int TIMEOUT = 30;
        const int MaxSlotCount = 25;

        Stopwatch swLeft = new Stopwatch();
        Stopwatch swRight = new Stopwatch();
        TimeSpan tsLeft = new TimeSpan();
        TimeSpan tsRight = new TimeSpan();

        public bool _isN2LeftUse = false;
        public bool _isN2RightUse = false;

        bool GemCarrierWait = false;

        public LoadPortSequence(ProcessMain procMain)
        {
            _procMain = procMain;
            _procJobs = _procMain.ProcJobs;
            _procDevice = _procMain.ProcDevice;

            _LeftLoadPort = _procDevice.LoadPortLeft;
            _RightLoadPort = _procDevice.LoadPortRight;
        }

        public void StartThread()
        {
            _machineConfig = _procMain.ProcSetup.GetMachineConfig();

            if (_machineConfig.LoadPortUse != LPM_USE_MODE.LPM_RIGHT)
            {
                _thrLeftLoadPort = new Thread(new ThreadStart(LeftThreadSeq));
                _thrLeftLoadPort.Start();
            }

            if (_machineConfig.LoadPortUse != LPM_USE_MODE.LPM_LEFT)
            {
                _thrRightLoadPort = new Thread(new ThreadStart(RightThreadSeq));
                _thrRightLoadPort.Start();
            }

            _procJobs = _procMain.ProcJobs;
            _ArmSeq = _procJobs._procArm;
            _MeasurementSeq = _procJobs._procMeasurement;

            Start();
        }

        public void StopThread()
        {
            if (_thrLeftLoadPort != null)
            {
                _thrLeftLoadPort.Join();
                Thread.Sleep(100);

                _thrLeftLoadPort.Abort();
                _thrLeftLoadPort = null;
            }

            if (_thrRightLoadPort != null)
            {
                _thrRightLoadPort.Join();
                Thread.Sleep(100);

                _thrRightLoadPort.Abort();
                _thrRightLoadPort = null;
            }
        }

        public void Start()
        {
            if (_thrLeftLoadPort == null)
            {
                WriteSeqMsg(LOADPORT_ID.LEFT, "_thrLeftLoadPort == null", MSG_TYPE.ERROR);
                return;

            }
            if (_thrRightLoadPort == null)
            {
                WriteSeqMsg(LOADPORT_ID.RIGHT, "_thrRightLoadPort == null", MSG_TYPE.ERROR);
                return;
            }

            while (true)
            {
                if (_currLeftSeq == (int)LOADPORT_SEQ.N000_END && _currRightSeq == (int)LOADPORT_SEQ.N000_END)
                    break;
            }

            if (_machineConfig.LoadPortUse != LPM_USE_MODE.LPM_RIGHT)
            {
                bLeftAborting = false;
                _LeftLastCheck = false;
                _LeftFoupInfo = null;
                _LeftWaferInfo = null;
                _currLeftSlot = -1;

                if (_procJobs.bDryRun)
                {
                    _procJobs.LeftFoupOn = false;
                }

                LeftRepeatCount = 0;

                _procMain.FormJobs._frmJobsMain.SetRfid(LOADPORT_ID.LEFT, string.Empty);
                _procMain.FormJobs._frmJobsMain.SetLotId(LOADPORT_ID.LEFT, string.Empty);

                _currLeftSeq = (int)LOADPORT_SEQ.N501_RUN;
                _LeftLoadportCommunication = LOADPORT_LEFT_COMMUNICATION.LOADPORT_LEFT_NONE;
            }

            if (_machineConfig.LoadPortUse != LPM_USE_MODE.LPM_LEFT)
            {
                bRightAborting = false;
                _RightLastCheck = false;
                _RightFoupInfo = null;
                _RightWaferInfo = null;
                _currRightSlot = -1;

                if (_procJobs.bDryRun)
                {
                    _procJobs.RightFoupOn = false;
                }

                RightRepeatCount = 0;

                _procMain.FormJobs._frmJobsMain.SetRfid(LOADPORT_ID.RIGHT, string.Empty);
                _procMain.FormJobs._frmJobsMain.SetLotId(LOADPORT_ID.RIGHT, string.Empty);

                _currRightSeq = (int)LOADPORT_SEQ.N501_RUN;
                _RightLoadportCommunication = LOADPORT_RIGHT_COMMUNICATION.LOADPORT_RIGHT_NONE;
            }

            _nextFoup = false;
            _nowRunPort = LOADPORT_ID.NONE;
        }

        public void Stop()
        {
            while (true)
            {
                if (_currLeftSeq == (int)LOADPORT_SEQ.N000_END && _currRightSeq == (int)LOADPORT_SEQ.N000_END)
                    break;

                Thread.Sleep(100);
            }
        }

        public void LeftThreadSeq()
        {
            try
            {
                string strMsg = string.Empty;

                while (true)
                {
                    if (_procDevice.runInitializing) continue;
                    if (!_procDevice.CheckIsInitialized() && !bLeftAborting)
                    {
                        strMsg = "EFEM Is Not Initialized.";
                        WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                        _procMain.SendGemError("[Left Loadport] " + strMsg, 105);
                        if (!bLeftAborting) bLeftAborting = true;
                        if (!_procJobs._doAbortAutorunThr) _procJobs._doAbortAutorunThr = true;
                        NextLeftSeq((int)LOADPORT_SEQ.N000_END);
                    }

                    _procDevice.DoN2PurgeLeft();

                    switch (_currLeftSeq)
                    {
                        case (int)LOADPORT_SEQ.N000_END:
                            if (_LeftFoupInfo != null && (_LeftFoupInfo.FoupStatus == Definitions.FOUP_STATUS.LOAD_CLAMP ||
                                                          _LeftFoupInfo.FoupStatus == Definitions.FOUP_STATUS.LOAD_FAILED ||
                                                          _LeftFoupInfo.FoupStatus == Definitions.FOUP_STATUS.UNLOAD_CLAMP ||
                                                          _LeftFoupInfo.FoupStatus == Definitions.FOUP_STATUS.RFID_READ))
                            {
                                if (_procDevice.DoUnloadLpm(LOADPORT_ID.LEFT) == _TRUE)
                                    _LeftFoupInfo.FoupStatus = Definitions.FOUP_STATUS.UNLOAD;

                                //끄기
                                _machineConfig = _procMain.ProcSetup.GetMachineConfig();

                                if (_machineConfig.IonUse)
                                {
                                    if (_procMain.ProcDevice.DioStates.D307_DI_IONIZER1_ALARM)
                                    {
                                        strMsg = "Check The Ionizer1 Alarm";
                                        WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                        _procMain.SendGemError("[Left Loadport] " + strMsg, 850);
                                        //_procJobs._doAbortAutorunThr = true;
                                        //NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                        break;
                                    }

                                    if (_procMain.ProcDevice.DioStates.D309_DI_IONIZER2_ALARM)
                                    {
                                        strMsg = "Check The Ionizer2 Alarm";
                                        WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                        _procMain.SendGemError("[Left Loadport] " + strMsg, 851);
                                        //_procJobs._doAbortAutorunThr = true;
                                        //NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                        break;
                                    }
                                    
                                    _procDevice.IonizerOn(AXT_BOOLEAN.FALSE);
                                    Thread.Sleep(100);

                                    _procMain.ProcDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_3.DO_IONIZER1_REMOTE, AXT_BOOLEAN.TRUE);
                                    Thread.Sleep(500);
                                    //if (_procMain.ProcDevice.DioStates.D306_DI_IONIZER1_RUN_STATE)
                                    //{
                                    //    strMsg = "Check The Ionizer1 Stop State";
                                    //    WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                    //    _procMain.SendGemError("[Left Loadport] " + strMsg, 854);
                                    //    //_procJobs._doAbortAutorunThr = true;
                                    //    //NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    //    break;
                                    //}
                                    
                                    _procMain.ProcDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_3.DO_IONIZER2_REMOTE, AXT_BOOLEAN.TRUE);
                                    Thread.Sleep(500);
                                    //if (_procMain.ProcDevice.DioStates.D308_DI_IONIZER2_RUN_STATE)
                                    //{
                                    //    strMsg = "Check The Ionizer2 Stop State";
                                    //    WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                    //    _procMain.SendGemError("[Left Loadport] " + strMsg, 855);
                                    //    //_procJobs._doAbortAutorunThr = true;
                                    //    //NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    //    break;
                                    //}
                                }

                                _procMain._TowerState.Green_State = SYSTEM_STATE_GREEN.STOP;
                            }
                            break;

                        case 1:
                            NextLeftSeq((int)LOADPORT_SEQ.N000_END);
                            break;

                        case (int)LOADPORT_SEQ.N201_PAUSE:
                            break;

                        ////////////////////////////////////////////////////////////////
                        //STOP 동작
                        ////////////////////////////////////////////////////////////////
                        case (int)LOADPORT_SEQ.N301_STOP:
                            WriteSeqMsg(LOADPORT_ID.LEFT, "STOP SEQUENCE START", MSG_TYPE.WARNING);
                            if (_procMain._TowerState.Main_State != SYSTEM_STATE_MAIN.PRE_STOP) _procMain._TowerState.Main_State = SYSTEM_STATE_MAIN.PRE_STOP;
                            if (!bLeftAborting) bLeftAborting = true;
                            else
                            {
                                strMsg = "Stop Sequence Error";
                                WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 101);
                                _procJobs._doAbortAutorunThr = true;
                                NextLeftSeq((int)LOADPORT_SEQ.N000_END);
                                break;
                            }
                            NextLeftSeq();
                            break;

                        case 302:
                            if (_procDevice.IsError)
                            {
                                _isN2LeftUse = false;
                                bLeftAborting = false;
                                if (_LeftFoupInfo != null) _LeftFoupInfo.WorkingStart = false;
                                if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE || _procJobs.bGemPass)
                                    _procMain.FormJobs._frmJobsMain.GrpAutorunActions(true);
                                strMsg = "Stop Sequence Device Error";
                                WriteSeqMsg(LOADPORT_ID.LEFT, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currLeftSeq);
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 102);
                                WriteSeqMsg(LOADPORT_ID.LEFT, "STOP SEQUENCE FINISH", MSG_TYPE.WORK);
                                NextLeftSeq((int)LOADPORT_SEQ.N000_END);
                                break;
                            }

                            if (_procJobs.IsLoadedLeftModules() == _TRUE)
                            {
                                if ((_ArmSeq._ArmUpWaferInfo != null && _ArmSeq._ArmUpWaferInfo.LoadportId == LOADPORT_ID.LEFT) ||
                                    (_ArmSeq._ArmDownWaferInfo != null && _ArmSeq._ArmDownWaferInfo.LoadportId == LOADPORT_ID.LEFT) ||
                                    (_MeasurementSeq._MeasurementWBS1_WaferInfo != null && _MeasurementSeq._MeasurementWBS1_WaferInfo.LoadportId == LOADPORT_ID.LEFT) ||
                                    (_MeasurementSeq._MeasurementWBS2_WaferInfo != null && _MeasurementSeq._MeasurementWBS2_WaferInfo.LoadportId == LOADPORT_ID.LEFT) ||
                                    (_MeasurementSeq._MeasurementMLC_WaferInfo != null && _MeasurementSeq._MeasurementMLC_WaferInfo.LoadportId == LOADPORT_ID.LEFT))
                                    NextLeftSeq((int)LOADPORT_SEQ.N801_GET_WAFER);
                                else if (_ArmSeq.bAborting == false && _ArmSeq._currArmSeq != 0)
                                    break;
                                else
                                    NextLeftSeq((int)LOADPORT_SEQ.N1501_UNLOADING);
                            }
                            else
                            {
                                if ((_LeftFoupInfo != null && _nowRunPort == LOADPORT_ID.LEFT) && (_ArmSeq._ArmUpWaferInfo != null || _ArmSeq._ArmDownWaferInfo != null || _MeasurementSeq._MeasurementWBS1_WaferInfo != null || _MeasurementSeq._MeasurementWBS2_WaferInfo != null || _MeasurementSeq._MeasurementMLC_WaferInfo != null))
                                    NextLeftSeq((int)LOADPORT_SEQ.N701_LOADING);
                                else if (_ArmSeq._currArmSeq != (int)ARM_SEQ.N000_END)
                                    break;
                                else
                                    NextLeftSeq();
                            }
                            break;

                        case 303:
                            if (_procJobs.LeftFoupLoading)
                            {
                                _procJobs.LeftFoupLoading = false;
                                if (_procDevice.GetLeftLoadportStates() != LOADPORT_POS_STATES.UNLOADED)
                                {
                                    _procJobs.SetLoadedLpms(LOADPORT_ID.LEFT, false);
                                    if (_procMain.ProcDevice.DoUnloadLpm(LOADPORT_ID.LEFT) == _FALSE)
                                    {
                                        strMsg = "Stop Sequence Unloading Fail";
                                        _procJobs.SetLoadedLpms(LOADPORT_ID.LEFT, false);
                                        WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                        _procMain.SendGemError("[Left Loadport] " + strMsg, 103);
                                    }
                                }

                                _procMain.FormJobs._frmJobsMain.SetLeftLoading("LEFT\nLOAD", true);
                            }
                            bLeftAborting = false;
                            if (_LeftFoupInfo != null) _LeftFoupInfo.WorkingStart = false;
                            if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE || _procJobs.bGemPass)
                                _procMain.FormJobs._frmJobsMain.GrpAutorunActions(true);

                            if (_LeftFoupInfo != null && _currRightSeq == (int)LOADPORT_SEQ.N000_END)
                            {
                                _procDevice.Gem.PJDelAllJobInfo();
                                _procDevice.Gem.CJDelAllJobInfo();
                                _procDevice.Gem.CMSDeleteAllCarrierInfo();
                                _procDevice.Gem.STSDeleteAllSubstrateInfo();
                                _procDevice.Gem.SendS6F11_EQUIPMENT_PROCESS_STATE_CHANGED_INIT_TO_IDLE();
                            }

                            _procMain.FormJobs._frmJobsMain.SetLeftLoading("LEFT\nLOAD", true);
                            WriteSeqMsg(LOADPORT_ID.LEFT, "STOP SEQUENCE FINISH", MSG_TYPE.WORK);
                            NextLeftSeq((int)LOADPORT_SEQ.N000_END);
                            break;

                        ////////////////////////////////////////////////////////////////
                        //RUN 동작(조건대기)
                        ////////////////////////////////////////////////////////////////
                        case (int)LOADPORT_SEQ.N501_RUN:
                            if (_procJobs._doAbortAutorunThr && !bLeftAborting)
                            {
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            NextLeftSeq();
                            break;

                        case 502:
                            NextLeftSeq(511);
                            break;

                        case 511:
                            if (_procJobs._doAbortAutorunThr && !bLeftAborting)
                            {
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }
                            NextLeftSeq();
                            break;

                        case 512:
                            //Left LoadPort 상태체크
                            if (((_procJobs.bDryRun && _procJobs.LeftFoupOn) || _LeftLoadPort.IsFoupOn()) && _LeftFoupInfo == null && !_LeftInFoupCheck)
                                _LeftInFoupCheck = true;
                            if (_LeftFoupInfo == null)
                                NextLeftSeq((int)LOADPORT_SEQ.N601_GET_CASSETTE_PIO);
                            else if (_LeftFoupInfo != null && _LeftFoupInfo.FoupStatus == Definitions.FOUP_STATUS.INPUT && _LeftFoupInfo.MeasureOK == 0)
                                NextLeftSeq((int)LOADPORT_SEQ.N621_FOUP_CLAMP);
                            else if (_LeftFoupInfo != null && _LeftFoupInfo.FoupStatus == Definitions.FOUP_STATUS.LOAD_CLAMP && _LeftFoupInfo.MeasureOK == 0)
                                NextLeftSeq((int)LOADPORT_SEQ.N651_RFID_READ);
                            else if (_procJobs.LeftFoupLoading && (_LeftFoupInfo != null && _LeftFoupInfo.FoupStatus == Definitions.FOUP_STATUS.RFID_READ && _LeftFoupInfo.MeasureOK == 0) && ((_procJobs.bDryRun && _procJobs.LeftFoupOn) || _LeftLoadPort.IsFoupOn()) && _procJobs.IsLoadedLeftModules() == _FALSE)
                                NextLeftSeq((int)LOADPORT_SEQ.N701_LOADING);
                            else if (_procMain.ProcJobs.IsRunningAutorun() == _TRUE && _procJobs.IsLoadedLeftModules() == _TRUE && _LeftFoupInfo.MeasureOK == 0 && _LeftFoupInfo.FoupStatus != Definitions.FOUP_STATUS.LOAD_FAILED)
                                NextLeftSeq((int)LOADPORT_SEQ.N1801_PUT_WAFER);
                            else if (_procMain.ProcJobs.IsRunningAutorun() == _TRUE && !_ArmSeq.CommunicationInterlock && _procJobs.IsLoadedLeftModules() == _TRUE &&
                                    ((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmUpWaferInfo != null && _ArmSeq._ArmUpWaferInfo.MeasureOK > 0) ||
                                     (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmDownWaferInfo != null && _ArmSeq._ArmDownWaferInfo.MeasureOK > 0)))
                                NextLeftSeq((int)LOADPORT_SEQ.N801_GET_WAFER);
                            else if (_procJobs.IsLoadedLeftModules() == _TRUE && ((_procMain.ProcJobs.IsRunningAutorun() == _FALSE && !_procJobs.LeftFoupLoading) || 
                                                                                  (_procMain.ProcJobs.IsRunningAutorun() == _TRUE && ((_procJobs.bDryRun && _procJobs.LeftFoupOn) || _LeftLoadPort.IsFoupOn()) &&
                                                                                  (_LeftFoupInfo.MeasureOK == 1 || _LeftFoupInfo.MeasureOK == 3)) || (!_procJobs.LeftFoupLoading && _nowRunPort != LOADPORT_ID.LEFT) ||
                                                                                  (((_procJobs.bDryRun && _procJobs.LeftFoupOn) || 
                                                                                  _LeftLoadPort.IsFoupOn()) && _LeftFoupInfo.FoupStatus == Definitions.FOUP_STATUS.LOAD_FAILED)))
                                NextLeftSeq((int)LOADPORT_SEQ.N1501_UNLOADING);
                            else if ((_LeftLoadPort.IsFoupOn() || (_procJobs.bDryRun && _procJobs.LeftFoupOn)) &&
                                     (_procJobs.IsLoadedLeftModules() == _FALSE && (_LeftFoupInfo.FoupStatus == Definitions.FOUP_STATUS.UNLOAD || _LeftFoupInfo.FoupStatus == Definitions.FOUP_STATUS.UNLOAD_CLAMP || _LeftFoupInfo.FoupStatus == Definitions.FOUP_STATUS.RFID_READ_FAILED || _LeftFoupInfo.FoupStatus == Definitions.FOUP_STATUS.LOAD_FAILED)) &&
                                     ((_LeftFoupInfo != null && ((_LeftFoupInfo.MeasureOK == 1 || _LeftFoupInfo.MeasureOK == 3) || _LeftFoupInfo.FoupStatus == Definitions.FOUP_STATUS.RFID_READ_FAILED || _LeftFoupInfo.FoupStatus == Definitions.FOUP_STATUS.LOAD_FAILED)) || (_LeftFoupInfo != null && _nowRunPort == LOADPORT_ID.NONE)))
                                NextLeftSeq((int)LOADPORT_SEQ.N1601_PUT_CASSETTE_PIO);
                            else if (_LeftFoupInfo != null && ((!_procJobs.bDryRun && !_LeftLoadPort.IsFoupOn()) || (_procJobs.bDryRun && !_procJobs.LeftFoupOn)))
                                NextLeftSeq((int)LOADPORT_SEQ.N1601_PUT_CASSETTE_PIO);
                            else if (_LeftFoupInfo.MeasureOK == 2)
                                NextLeftSeq((int)LOADPORT_SEQ.N1401_DOORCLOSE);
                            else
                                NextLeftSeq((int)LOADPORT_SEQ.N501_RUN);
                            break;

                        ////////////////////////////////////////////////////////////////
                        //카세트 받기 동작(PIO & 유저)
                        ////////////////////////////////////////////////////////////////
                        case (int)LOADPORT_SEQ.N601_GET_CASSETTE_PIO:
                            if (_procJobs._doAbortAutorunThr && !bLeftAborting)
                            {
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            NextLeftSeq();
                            break;

                        case 602:
                            if (_procJobs._doAbortAutorunThr && !bLeftAborting)
                            {
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }
                            if (_procMain.SystemFoupLoadStateLeft == SYSTEM_FOUP_LOAD.AUTORUN)
                            {
                                //Gem
                                if (_procMain.SystemOperatingState != SYSTEM_OPERATION.OFFLINE && _procMain.SystemFoupLoadStateLeft == SYSTEM_FOUP_LOAD.AUTORUN && !_procJobs.bGemPass)
                                    _procDevice.Gem.SendS6F11_FOUP_READY_TO_LOAD(LOADPORT_ID.LEFT);

                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_HO_AVAIABLE, AXT_BOOLEAN.TRUE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_ES, AXT_BOOLEAN.TRUE);
                                //_procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_2.DO_PIO1_GO_SIGNAL,       AXT_BOOLEAN.TRUE);

                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_L_REQ, AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_U_REQ, AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_VA, AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_READY, AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_VS_0, AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_VS_1, AXT_BOOLEAN.FALSE);
                            }
                            else
                            {
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_HO_AVAIABLE, AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_ES, AXT_BOOLEAN.TRUE);
                                //_procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_2.DO_PIO1_GO_SIGNAL,       AXT_BOOLEAN.FALSE);

                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_L_REQ, AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_U_REQ, AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_VA, AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_READY, AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_VS_0, AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_VS_1, AXT_BOOLEAN.FALSE);
                            }
                            if (_procMain.SystemOperatingState != SYSTEM_OPERATION.OFFLINE && !_procJobs.bGemPass)
                                _procDevice.Gem.SendS6F11_FOUP_READY_TO_LOAD(LOADPORT_ID.LEFT);

                            LeftTimeReset();
                            NextLeftSeq(611);
                            break;

                        ////////////////////////////////////////////////////////////////////
                        case 611:   // Get PIO 통신
                            if (_procJobs._doAbortAutorunThr && !bLeftAborting)
                            {
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            var outputStatusHo = AXT_BOOLEAN.FALSE;

                            _procDevice.DioMapCtrl.ReadOutBit(DIO_OUTPUT_B1_4.DO_PIO1_HO_AVAIABLE, ref outputStatusHo);
                            if ((outputStatusHo == AXT_BOOLEAN.FALSE && _procMain.SystemFoupLoadStateLeft == SYSTEM_FOUP_LOAD.AUTORUN) ||
                                (outputStatusHo == AXT_BOOLEAN.TRUE && _procMain.SystemFoupLoadStateLeft == SYSTEM_FOUP_LOAD.MANUAL))
                                NextLeftSeq((int)LOADPORT_SEQ.N601_GET_CASSETTE_PIO);

                            if (_procMain.SystemFoupLoadStateLeft == SYSTEM_FOUP_LOAD.MANUAL)
                            {
                                if (_LeftLoadPort.IsFoupOn() || (_procJobs.bDryRun && _procJobs.LeftFoupOn))   // 자제 감지
                                {
                                    _procDevice.Gem.CMSSetPIOSignalState("LP1", 7, 1);
                                    NextLeftSeq(616);
                                }
                                else
                                {
                                    if (LeftTimeOutCheck() > TIMEOUT * 2)
                                    {
                                        _procDevice.Gem.SendS6F11_FOUP_READY_TO_LOAD(LOADPORT_ID.LEFT);
                                        LeftTimeReset();
                                        break;
                                    }
                                }
                                break;
                            }
                            else if(_procMain.SystemFoupLoadStateLeft == SYSTEM_FOUP_LOAD.AUTORUN)
                            {
                                if (_LeftLoadPort.IsFoupOn() || (_procJobs.bDryRun && _procJobs.LeftFoupOn))   // 자제 감지
                                {
                                    _procDevice.Gem.CMSSetPIOSignalState("LP1", 7, 1);
                                    NextLeftSeq(616);
                                    break;
                                }
                                
                                //Gem
                                if (_procMain.SystemOperatingState != SYSTEM_OPERATION.OFFLINE && _procMain.SystemFoupLoadStateLeft == SYSTEM_FOUP_LOAD.AUTORUN && !_procJobs.bGemPass)
                                {
                                    if (LeftTimeOutCheck() > TIMEOUT * 2)
                                    {
                                        _procDevice.Gem.SendS6F11_FOUP_READY_TO_LOAD(LOADPORT_ID.LEFT);
                                        LeftTimeReset();
                                        break;
                                    }
                                }
                                
                                if (!_procDevice.DioStates.D201_DI_PIO1_CS0) break;
                                if (!_procDevice.DioStates.D200_DI_PIO1_Valid) break;

                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_L_REQ, AXT_BOOLEAN.TRUE);

                                WriteSeqMsg(LOADPORT_ID.LEFT, "PIO GET CASSETTE START", MSG_TYPE.WORK);
                                _procJobs.Left_PIOAndClamp_StartTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                                LeftTimeReset();
                                NextLeftSeq();
                            }
                            
                            break;

                        case 612:   // PIO Start
                                    // Time out
                            if (LeftTimeOutCheck() > _machineConfig.OhtTp1Timeout) //TP1
                            {
                                LeftTimeReset();
                                strMsg = "PIO Get Cassette TP1 Time Out";
                                WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 111);
                                _procJobs._doAbortAutorunThr = true;
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (!_procDevice.DioStates.D204_DI_PIO1_TR_REQ) break;

                            _procDevice.Gem.CMSSetPIOSignalState("LP1", 7, 1);
                            _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_READY, AXT_BOOLEAN.TRUE);
                            LeftTimeReset();
                            NextLeftSeq();
                            break;

                        case 613:
                            // Time out
                            if (LeftTimeOutCheck() > _machineConfig.OhtTp2Timeout) //TP2
                            {
                                LeftTimeReset();
                                strMsg = "PIO Get Cassette TP2 Time Out";
                                WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 112);
                                _procJobs._doAbortAutorunThr = true;
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (!_procDevice.DioStates.D205_DI_PIO1_Busy) break;
                            //if (!_procDevice.DioStates.D206_DI_PIO1_Compt) break;
                            if (!_LeftLoadPort.IsFoupOn()) break;

                            _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_L_REQ, AXT_BOOLEAN.FALSE);
                            LeftTimeReset();
                            NextLeftSeq();
                            break;

                        case 614:
                            // Time out
                            if (LeftTimeOutCheck() > _machineConfig.OhtTp3Timeout) //TP3
                            {
                                LeftTimeReset();
                                strMsg = "PIO Get Cassette TP3 Time Out";
                                WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 113);
                                _procJobs._doAbortAutorunThr = true;
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_procDevice.DioStates.D205_DI_PIO1_Busy) break;
                            if (_procDevice.DioStates.D204_DI_PIO1_TR_REQ) break;
                            if (!_procDevice.DioStates.D206_DI_PIO1_Compt) break;

                            _procDevice.Gem.CMSSetPIOSignalState("LP1", 7, 0);
                            _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_READY, AXT_BOOLEAN.FALSE);
                            _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_HO_AVAIABLE, AXT_BOOLEAN.FALSE);
                            LeftTimeReset();
                            NextLeftSeq();
                            break;

                        case 615:
                            // Time out
                            if (LeftTimeOutCheck() > _machineConfig.OhtTp4Timeout) //TP4
                            {
                                LeftTimeReset();
                                strMsg = "PIO Get Cassette TP4 Time Out";
                                WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 114);
                                _procJobs._doAbortAutorunThr = true;
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_procDevice.DioStates.D200_DI_PIO1_Valid) break;
                            if (_procDevice.DioStates.D201_DI_PIO1_CS0) break;
                            if (_procDevice.DioStates.D206_DI_PIO1_Compt) break;

                            WriteSeqMsg(LOADPORT_ID.LEFT, "PIO GET CASSETTE FINISH", MSG_TYPE.WORK);
                            LeftTimeReset();
                            NextLeftSeq();
                            break;

                        case 616:
                            _LeftFoupInfo = new FoupInfo();
                            _procMain._TowerState.Yellow_State = SYSTEM_STATE_YELLOW.FOUP_IN;

                            var gridViewLeft = _procMain.FormJobs._frmJobsMain.GetGridViewObject(LOADPORT_ID.LEFT);
                            if (gridViewLeft.InvokeRequired)
                            {
                                gridViewLeft.Invoke(new System.Windows.Forms.MethodInvoker(() =>
                                {
                                    WinFormUtils.CreateMapGridCheck(gridViewLeft, MaxSlotCount, true);
                                }));
                            }
                            LeftTimeReset();
                            NextLeftSeq();
                            break;

                        case 617:
                            if (GemCarrierWait) break;

                            //Gem
                            if (_procMain.SystemOperatingState != SYSTEM_OPERATION.OFFLINE && _procMain.SystemFoupLoadStateLeft == SYSTEM_FOUP_LOAD.AUTORUN && !_procJobs.bGemPass)
                            {
                                _procDevice.Gem.SendS6F11_FOUP_ARRIVED(LOADPORT_ID.LEFT);
                                _procDevice.Gem.CMSSetCarrierOnOff("LP1", 1);
                            }

                            _LeftFoupInfo.FoupStatus = Definitions.FOUP_STATUS.INPUT;
                            LeftTimeReset();
                            NextLeftSeq((int)LOADPORT_SEQ.N501_RUN);
                            break;

                        ////////////////////////////////////////////////////////////////
                        //FOUP CLAMP
                        ////////////////////////////////////////////////////////////////
                        case (int)LOADPORT_SEQ.N621_FOUP_CLAMP:
                            if (_procJobs._doAbortAutorunThr && !bLeftAborting)
                            {
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (!_LeftLoadPort.IsFoupOn() && (_procJobs.bDryRun && !_procJobs.LeftFoupOn))   // 자제 미감지
                            {
                                NextLeftSeq((int)LOADPORT_SEQ.N601_GET_CASSETTE_PIO);
                                break;
                            }

                            if ((_procMain.SystemOperatingState == SYSTEM_OPERATION.LOCAL && _procMain.SystemFoupLoadStateLeft == SYSTEM_FOUP_LOAD.MANUAL) || _procMain.SystemOperatingState == SYSTEM_OPERATION.OFFLINE)
                            {
                                NextLeftSeq(623);
                                break;
                            }

                            WriteSeqMsg(LOADPORT_ID.LEFT, "FOUP CLAMP START", MSG_TYPE.WORK);
                            LeftTimeReset();
                            NextLeftSeq();
                            break;

                        case 622:
                            if (_procDevice.DoClampCloseLpm(LOADPORT_ID.LEFT) == _FALSE)
                            {
                                LeftTimeReset();
                                strMsg = "Clamp Close Fail(622)";
                                WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 121);
                                _procJobs._doAbortAutorunThr = true;
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            _procDevice.Gem.CMSSetPresenceSensor("LP1", 1);
                            WriteSeqMsg(LOADPORT_ID.LEFT, "FOUP CLAMP FINISH", MSG_TYPE.WORK);
                            NextLeftSeq();
                            break;

                        case 623:
                            _LeftFoupInfo.FoupStatus = Definitions.FOUP_STATUS.LOAD_CLAMP;
                            NextLeftSeq((int)LOADPORT_SEQ.N501_RUN);
                            break;

                        ////////////////////////////////////////////////////////////////
                        //RFID 읽기
                        ////////////////////////////////////////////////////////////////
                        case (int)LOADPORT_SEQ.N651_RFID_READ:
                            if (_procJobs._doAbortAutorunThr && !bLeftAborting)
                            {
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            WriteSeqMsg(LOADPORT_ID.LEFT, "RFID READ START", MSG_TYPE.WORK);
                            LeftTimeReset();
                            NextLeftSeq();
                            break;

                        case 652:
                            if (_procJobs._doAbortAutorunThr && !bLeftAborting)
                            {
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (LeftTimeOutCheck() > TIMEOUT)
                            {
                                LeftTimeReset();
                                strMsg = "RFID Read Sequence Time Out";
                                WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 123);
                                _procJobs._doAbortAutorunThr = true;
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            var strRFIDData = string.Empty;
                            
                            if (_procJobs.bDryRun)
                            {
                                strRFIDData = "CARRIER01";
                                _LeftFoupInfo.FoupID = strRFIDData;

                                _procMain.FormJobs._frmJobsMain.SetRfid(LOADPORT_ID.LEFT, strRFIDData);
                                WriteSeqMsg(LOADPORT_ID.LEFT, "RFID READ : " + strRFIDData, MSG_TYPE.WORK);

                                //Gem
                                _procDevice.Gem.SendS6F11_FOUP_ID_READ(LOADPORT_ID.LEFT, strRFIDData);
                                //yuntest RFID
                                Thread.Sleep(1500);

                                if (_procMain.SystemOperatingState == SYSTEM_OPERATION.LOCAL && !_procJobs.bGemPass)
                                {
                                    _procDevice.Gem.SendS6F11_FOUP_ID_VERIFIED(LOADPORT_ID.LEFT, strRFIDData);
                                }

                                WriteSeqMsg(LOADPORT_ID.LEFT, "RFID READ FINISH", MSG_TYPE.WORK);
                                dtRfidLeftReadStartTime = DateTime.Now;
                                LeftTimeReset();
                                NextLeftSeq();
                            }
                            else
                            {
                                if (_procDevice.ReadRfidInfo(LOADPORT_ID.LEFT, ref strRFIDData) == _TRUE)
                                {
                                    if (_procJobs.bDryRun) strRFIDData = "CARRIER01";
                                    _LeftFoupInfo.FoupID = strRFIDData;

                                    _procMain.FormJobs._frmJobsMain.SetRfid(LOADPORT_ID.LEFT, strRFIDData);
                                    WriteSeqMsg(LOADPORT_ID.LEFT, "RFID READ : " + strRFIDData, MSG_TYPE.WORK);

                                    //Gem
                                    if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                    {
                                        _procDevice.Gem.SendS6F11_FOUP_ID_READ(LOADPORT_ID.LEFT, strRFIDData);
                                    }
                                        

                                    WriteSeqMsg(LOADPORT_ID.LEFT, "RFID READ FINISH", MSG_TYPE.WORK);
                                    Thread.Sleep(1500);
                                    dtRfidLeftReadStartTime = DateTime.Now;
                                    LeftTimeReset();
                                    NextLeftSeq();
                                }
                                else
                                {
                                    if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE)
                                        strRFIDData = "NOT L RFID";
                                    else if (strRFIDData.Length > 24)
                                        strRFIDData = "";

                                    _LeftFoupInfo.FoupID = strRFIDData;
                                    _procMain.FormJobs._frmJobsMain.SetRfid(LOADPORT_ID.LEFT, strRFIDData);
                                    WriteSeqMsg(LOADPORT_ID.LEFT, "RFID READ : " + strRFIDData, MSG_TYPE.WORK);

                                    //Gem
                                    if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                    {
                                        _procDevice.Gem.SendS6F11_FOUP_ID_READ_FAILED(LOADPORT_ID.LEFT, strRFIDData);
                                    }
                                        

                                    WriteSeqMsg(LOADPORT_ID.LEFT, "RFID READ FAILED", MSG_TYPE.WORK);
                                    Thread.Sleep(1500);
                                    LeftTimeReset();
                                    NextLeftSeq();
                                }
                            }
                            break;

                        case 653:
                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            {
                                //_LeftFoupInfo.CarrierInfo.CarrierIDStatus = CARRIER_ID_STATUS.ID_NOT_READ;

                                if (_LeftFoupInfo.CarrierInfo.CarrierIDStatus == CARRIER_ID_STATUS.ID_VERIFICATION_OK)
                                    NextLeftSeq();
                                else if (_LeftFoupInfo.CarrierInfo.CarrierIDStatus == CARRIER_ID_STATUS.ID_VERIFICATION_FAILED)
                                {
                                    strMsg = "RFID ID VERIFICATION FAILED";
                                    _procMain.SendGemError("[Left Loadport] " + strMsg, 124, MSG_TYPE.WARNING);
                                    _LeftFoupInfo.FoupStatus = Definitions.FOUP_STATUS.RFID_READ_FAILED;
                                    NextLeftSeq((int)LOADPORT_SEQ.N501_RUN);
                                }
                                else if (_LeftFoupInfo.CarrierInfo.CarrierIDStatus == CARRIER_ID_STATUS.WAITING_FOR_HOST)
                                {
                                    //시간체크 타임아웃 추가
                                    if (RfidLeftReadTimeOutCheck() > 120)
                                    {
                                        strMsg = "WAITING FOR HOST time is more than 120s";
                                        _procMain.SendGemError("[Left Loadport] " + strMsg, 123, MSG_TYPE.WARNING, SHOW_MSB._FALSE);
                                        _LeftFoupInfo.FoupStatus = Definitions.FOUP_STATUS.RFID_READ_FAILED;
                                        NextLeftSeq((int)LOADPORT_SEQ.N501_RUN);
                                    }
                                }
                                else
                                {
                                    if (RfidLeftReadTimeOutCheck() > 60)
                                    {
                                        strMsg = "RFID ID NOT READ Unnormal Time Out";
                                        _procMain.SendGemError("[Left Loadport] " + strMsg, 123, MSG_TYPE.WARNING);
                                        _LeftFoupInfo.FoupStatus = Definitions.FOUP_STATUS.RFID_READ_FAILED;
                                        _procJobs.LeftFoupLoading = false;
                                        NextLeftSeq((int)LOADPORT_SEQ.N501_RUN);
                                    }
                                }
                            }
                            else
                                NextLeftSeq();

                            break;

                        case 654:
                            _LeftFoupInfo.FoupStatus = Definitions.FOUP_STATUS.RFID_READ;
                            if (_LeftInFoupCheck)
                            {
                                _LeftInFoupCheck = false;
                                NextLeftSeq((int)LOADPORT_SEQ.N1601_PUT_CASSETTE_PIO);
                            }
                            else
                                NextLeftSeq((int)LOADPORT_SEQ.N501_RUN);

                            break;

                        ////////////////////////////////////////////////////////////////
                        //Cassette Open & Mapping
                        ////////////////////////////////////////////////////////////////
                        case (int)LOADPORT_SEQ.N701_LOADING:
                            if (_procJobs._doAbortAutorunThr && !bLeftAborting)
                            {
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);  
                                break;
                            }

                            if ((_procJobs.bDryRun && !_procJobs.LeftFoupOn) || (!_procJobs.bDryRun && !_LeftLoadPort.IsFoupOn()))
                            {
                                NextLeftSeq((int)LOADPORT_SEQ.N1601_PUT_CASSETTE_PIO);
                                break;
                            }

                            //if (_procJobs.IsRunningAutorun() == _FALSE && _procDevice.GetLeftLoadportStates() != LOADPORT_POS_STATES.CLAMP) break;

                            _LeftFoupInfo.PIOAndClamp_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");

                            //if (_procJobs.LeftFoupLoading)
                            //{
                            //    if (_LeftFoupInfo != null && LeftRepeatCount >= _procMain.FormJobs._frmJobsMain.GetNumRepeat() && _LeftFoupInfo.ModelRecipe.Base != MEASUREMENT_BASE.LOT_BASE) break;
                            //}

                            if (_procJobs.IsLoadedLeftModules() == _TRUE)
                            {
                                strMsg = "Is Not Unloaded";
                                WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 125);
                                _procJobs._doAbortAutorunThr = true;
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_procJobs._doStopAutorunThr && _nowRunPort == LOADPORT_ID.RIGHT)
                            {
                                _nextFoup = false;
                                if (_procJobs.LeftFoupLoading)
                                {
                                    _procJobs.LeftFoupLoading = false;
                                    _procMain.FormJobs._frmJobsMain.SetLeftLoading("LEFT\nLOAD", true);
                                    break;
                                }
                            }

                            //if ((_LeftFoupInfo != null && _machineConfig.MeasureBase != MEASUREMENT_BASE.SLOT_BASE) && (_nowRunPort != LOADPORT_ID.NONE && _machineConfig.WaitNextFoup && !_nextFoup)) break;

                            NextLeftSeq(710);
                            break;

                        case 710:
                            if (_procJobs._doAbortAutorunThr && !bLeftAborting)
                            {
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_LeftLastCheck && _ArmSeq._ArmUpWaferInfo == null && _ArmSeq._ArmDownWaferInfo == null &&
                                                    _MeasurementSeq._MeasurementWBS1_WaferInfo == null &&
                                                    _MeasurementSeq._MeasurementWBS2_WaferInfo == null &&
                                                    _MeasurementSeq._MeasurementMLC_WaferInfo == null)
                            {
                                _procJobs.LeftFoupLoading = false;
                                _procMain.FormJobs._frmJobsMain.SetLeftLoading("LEFT\nLOAD", true);

                                _nowRunPort = LOADPORT_ID.NONE;
                                _LeftLastCheck = false;
                                _nextFoup = false;
                                if (_machineConfig.MeasureRetryUse)
                                {
                                    for (int i = 0; i < _LeftFoupInfo.WaferList.Length; i++)
                                    {
                                        if (_LeftFoupInfo.WaferList[i] == null) continue;
                                        if (_LeftFoupInfo.WaferList[i].MeasureOK == 2)
                                        {
                                            if (_LeftFoupInfo.RetryCount < _machineConfig.MeasureRetryCount)
                                            {
                                                _LeftFoupInfo.MeasureOK = 2;
                                                break;
                                            }
                                            else
                                            {
                                                _LeftFoupInfo.MeasureOK = 3;
                                                break;
                                            }
                                        }

                                        if (i == _LeftFoupInfo.WaferList.Length - 1)
                                            _LeftFoupInfo.MeasureOK = 1;
                                    }
                                }
                                else
                                    _LeftFoupInfo.MeasureOK = 1;

                                if (_LeftFoupInfo.MeasureOK == 0) _LeftFoupInfo.MeasureOK = 1;

                                NextLeftSeq((int)LOADPORT_SEQ.N501_RUN);
                                break;
                            }

                            if (bLeftAborting)
                            {
                                if (_ArmSeq._ArmUpWaferInfo == null && _ArmSeq._ArmDownWaferInfo == null && _MeasurementSeq._MeasurementWBS1_WaferInfo == null && _MeasurementSeq._MeasurementWBS2_WaferInfo == null && _MeasurementSeq._MeasurementMLC_WaferInfo == null)
                                {
                                    NextLeftSeq(302);
                                    break;
                                }
                            }

                            if (_procDevice.DoClampCloseLpm(LOADPORT_ID.LEFT) == _FALSE)
                            {
                                LeftTimeReset();
                                strMsg = "Clamp Close Fail(710)";
                                WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 122);
                                _procJobs._doAbortAutorunThr = true;
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }
                            NextLeftSeq();
                            break;

                        case 711:
                            if (_procMain.FormJobs._frmJobsMain.InvokeRequired)
                            {
                                _procMain.FormJobs._frmJobsMain.Invoke(new System.Windows.Forms.MethodInvoker(() =>
                                {
                                    _LeftFoupInfo.N2RecipeName = _procMain.FormJobs._frmJobsMain.GetLeftN2RecipeName();
                                }));
                            }

                            _LeftFoupInfo.N2Recipe = _procMain.ProcRecipe.GetN2RecipeModel(_LeftFoupInfo.N2RecipeName);

                            if (_machineConfig.N2RemoteMode == LPM_N2_REMOTE_MODE.ON && _LeftFoupInfo.N2Purge == false)
                                _isN2LeftUse = false;
                            else if (_machineConfig.N2SensorMode == LPM_N2_SENSOR_MODE.NONE)
                                _isN2LeftUse = true;
                            else if (_machineConfig.N2SensorMode == LPM_N2_SENSOR_MODE.OR && _procDevice.LoadPortLeft.m_nN2Foup != LPM_N2_SENSOR_MODE.NONE)
                                _isN2LeftUse = true;
                            else if (_machineConfig.N2SensorMode == LPM_N2_SENSOR_MODE.AND && _procDevice.LoadPortLeft.m_nN2Foup == LPM_N2_SENSOR_MODE.AND)
                                _isN2LeftUse = true;
                            else
                                _isN2LeftUse = false;

                            if (_isN2LeftUse)
                            {
                                WriteSeqMsg(LOADPORT_ID.LEFT, "N2 PURGE START", MSG_TYPE.WORK);
                                if (_LeftFoupInfo.N2Recipe.N2FrontUseClose && _LeftFoupInfo.N2Recipe.N2RearUseClose)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.LEFT, N2_VALVE_ID.ALL, _LeftFoupInfo.N2Recipe.N2FrontCloseSml, _LeftFoupInfo.N2Recipe.N2RearCloseSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Left All Open Fail(711)";
                                        WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                        _procMain.SendGemError("[Left Loadport] " + strMsg, 157);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                                else if (_LeftFoupInfo.N2Recipe.N2FrontUseClose)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.LEFT, N2_VALVE_ID.FRONT, _LeftFoupInfo.N2Recipe.N2FrontCloseSml, _LeftFoupInfo.N2Recipe.N2RearCloseSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Left Front Open Fail(711)";
                                        WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                        _procMain.SendGemError("[Left Loadport] " + strMsg, 158);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                                else if (_LeftFoupInfo.N2Recipe.N2RearUseClose)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.LEFT, N2_VALVE_ID.REAR, _LeftFoupInfo.N2Recipe.N2FrontCloseSml, _LeftFoupInfo.N2Recipe.N2RearCloseSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Left Rear Open Fail(711)";
                                        WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                        _procMain.SendGemError("[Left Loadport] " + strMsg, 159);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                            }
                            NextLeftSeq();
                            break;

                        case 712:
                            WriteSeqMsg(LOADPORT_ID.LEFT, "DOCKING START", MSG_TYPE.WORK);
                            _LeftFoupInfo.DockingAndLatch_StartTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                            swLeft.Restart();

                            if (_procDevice.DoDockLpm(LOADPORT_ID.LEFT) == _TRUE)
                            {
                                if (_procJobs.bDryRun) Thread.Sleep(500);

                                _LeftFoupInfo.DockingAndLatch_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                                NextLeftSeq();
                            }
                            else
                            {
                                _procJobs.SetLoadedLpms(LOADPORT_ID.LEFT, false);
                                strMsg = "Docking Fail";
                                WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 131);
                                _LeftFoupInfo.FoupStatus = Definitions.FOUP_STATUS.DOCKING_FAILED;
                                _procJobs._doAbortAutorunThr = true;
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                            }
                            break;

                        case 713:
                            //if (_procJobs._doAbortAutorunThr && !bLeftAborting)
                            //{
                            //    NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                            //    break;
                            //}

                            if (_isN2LeftUse)
                            {
                                WriteSeqMsg(LOADPORT_ID.LEFT, "N2 PURGE START", MSG_TYPE.WORK);
                                if (_procDevice.GetLeftLoadportN2States() == LOADPORT_N2_STATES.N2_VALVE_OPEN)
                                {
                                    if (_procDevice.DoN2ValveClose(LOADPORT_ID.LEFT) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Left Close Fail(713)";
                                        WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                        _procMain.SendGemError("[Left Loadport] " + strMsg, 147);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }

                                if (_LeftFoupInfo.N2Recipe.N2FrontUseOpen && _LeftFoupInfo.N2Recipe.N2RearUseOpen)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.LEFT, N2_VALVE_ID.ALL, _LeftFoupInfo.N2Recipe.N2FrontOpenSml, _LeftFoupInfo.N2Recipe.N2RearOpenSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Left All Open Fail(713)";
                                        WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                        _procMain.SendGemError("[Left Loadport] " + strMsg, 160);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                                else if (_LeftFoupInfo.N2Recipe.N2FrontUseOpen)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.LEFT, N2_VALVE_ID.FRONT, _LeftFoupInfo.N2Recipe.N2FrontOpenSml, _LeftFoupInfo.N2Recipe.N2RearOpenSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Left Front Open Fail(713)";
                                        WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                        _procMain.SendGemError("[Left Loadport] " + strMsg, 161);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                                else if (_LeftFoupInfo.N2Recipe.N2RearUseOpen)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.LEFT, N2_VALVE_ID.REAR, _LeftFoupInfo.N2Recipe.N2FrontOpenSml, _LeftFoupInfo.N2Recipe.N2RearOpenSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Left Rear Open Fail(713)";
                                        WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                        _procMain.SendGemError("[Left Loadport] " + strMsg, 162);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                            }
                            NextLeftSeq();
                            break;

                        case 714:
                            //if (_procJobs._doAbortAutorunThr && !bLeftAborting)
                            //{
                            //    NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                            //    break;
                            //}

                            WriteSeqMsg(LOADPORT_ID.LEFT, "LOADING START", MSG_TYPE.WORK);
                            _LeftFoupInfo.DoorOpenAndMapping_StartTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                            if (_procDevice.DoLoadLpm(LOADPORT_ID.LEFT) == _TRUE)
                            {
                                if (_procJobs.bDryRun) Thread.Sleep(500);

                                _procJobs.SetLoadedLpms(LOADPORT_ID.LEFT, true);
                                if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE || _procJobs.bGemPass)
                                    _procMain.FormJobs._frmJobsMain.GrpAutorunActions(true);

                                if (_nowRunPort == LOADPORT_ID.NONE) 
                                    _nowRunPort = LOADPORT_ID.LEFT;

                                //켜기
                                _machineConfig = _procMain.ProcSetup.GetMachineConfig();

                                if (_machineConfig.IonUse)
                                {
                                    if (_procMain.ProcDevice.DioStates.D307_DI_IONIZER1_ALARM)
                                    {
                                        strMsg = "Check The Ionizer1 Alarm";
                                        WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                        _procMain.SendGemError("[Left Loadport] " + strMsg, 850);
                                        //_procJobs._doAbortAutorunThr = true;
                                        //NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                        break;
                                    }

                                    if (_procMain.ProcDevice.DioStates.D309_DI_IONIZER2_ALARM)
                                    {
                                        strMsg = "Check The Ionizer2 Alarm";
                                        WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                        _procMain.SendGemError("[Left Loadport] " + strMsg, 851);
                                        //_procJobs._doAbortAutorunThr = true;
                                        //NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                        break;
                                    }
                                    
                                    _procDevice.IonizerOn(AXT_BOOLEAN.TRUE);
                                    Thread.Sleep(100);

                                    _procMain.ProcDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_3.DO_IONIZER1_REMOTE, AXT_BOOLEAN.FALSE);
                                    Thread.Sleep(500);
                                    //if (!_procMain.ProcDevice.DioStates.D306_DI_IONIZER1_RUN_STATE && !_procJobs.bDryRun)
                                    //{
                                    //    strMsg = "Check The Ionizer1 Run State";
                                    //    WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                    //    _procMain.SendGemError("[Left Loadport] " + strMsg, 852);
                                    //    //_procJobs._doAbortAutorunThr = true;
                                    //    //NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    //    break;
                                    //}
                                    
                                    _procMain.ProcDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_3.DO_IONIZER2_REMOTE, AXT_BOOLEAN.FALSE);
                                    Thread.Sleep(500);
                                    //if (!_procMain.ProcDevice.DioStates.D308_DI_IONIZER2_RUN_STATE && !_procJobs.bDryRun)
                                    //{
                                    //    strMsg = "Check The Ionizer2 Run State";
                                    //    WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                    //    _procMain.SendGemError("[Left Loadport] " + strMsg, 853);
                                    //    //_procJobs._doAbortAutorunThr = true;
                                    //    //NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    //    break;
                                    //}
                                }
                                

                                _procMain._TowerState.Green_State = SYSTEM_STATE_GREEN.RUN;

                                _procJobs.LeftFoupLoading = true;
                                
                                if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE)
                                    _procMain.FormJobs._frmJobsMain.SetLeftLoading("LEFT\nUNLOAD", _procJobs.IsRunningAutorun() == RETURN_CODE._FALSE ? true : _procJobs._procLoadport._nowRunPort == LOADPORT_ID.RIGHT ? true : false);

                                if (_LeftFoupInfo.WorkingStart)
                                {
                                    WriteSeqMsg(LOADPORT_ID.LEFT, "LOADING FINISH", MSG_TYPE.WORK);
                                    NextLeftSeq((int)LOADPORT_SEQ.N501_RUN);
                                }
                                else
                                {
                                    if (!_procJobs.bDryRun)
                                        _LeftFoupInfo.Mapdata = _procDevice.GetLoadportMapFromLpm(LOADPORT_ID.LEFT);
                                    else
                                    {
                                        SLOT_STATUS[] lpmMap = new SLOT_STATUS[25];

                                        for (int i = 0; i < lpmMap.Length; i++)
                                        {
                                            if (i == 0 || i == 1 || i == 11 || i == 12 || i == 13) lpmMap[i] = SLOT_STATUS.IN_WAFER;

                                            //if (i == 0) break;
                                        }

                                        _LeftFoupInfo.Mapdata = lpmMap;

                                        //_LeftFoupInfo.Mapdata = null;
                                    }

                                    GemCarrierWait = true;
                                    if (_LeftFoupInfo.Mapdata != null || _procJobs.bDryRun)
                                    {
                                        //Gem
                                        if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                            _procDevice.Gem.SendS6F11_FOUP_SLOTMAP_READ(LOADPORT_ID.LEFT, _LeftFoupInfo.FoupID, GetMapData(_LeftFoupInfo.Mapdata));
                                    }
                                    else
                                    {
                                        //Gem
                                        if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                        {
                                            _LeftFoupInfo.FoupStatus = Definitions.FOUP_STATUS.LOAD_FAILED;
                                            _procDevice.Gem.SendS6F11_FOUP_SLOTMAP_READ_FAILED(LOADPORT_ID.LEFT, _LeftFoupInfo.FoupID, GetMapData(_LeftFoupInfo.Mapdata));
                                        }
                                    }
                                    _currLeftSlot = 0;
                                    _LeftFoupInfo.DoorOpenAndMapping_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                                    dtLeftMappingEndTime = DateTime.Now;
                                    NextLeftSeq();
                                }
                            }
                            else
                            {
                                _procJobs.SetLoadedLpms(LOADPORT_ID.LEFT, false);
                                strMsg = "Loading Fail";
                                WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 132);
                                _LeftFoupInfo.FoupStatus = Definitions.FOUP_STATUS.LOAD_FAILED;
                                _procJobs._doAbortAutorunThr = true;
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                            }
                            swLeft.Stop();
                            tsLeft = swLeft.Elapsed;
                            _procDevice.LpmLeftLoadingTime = (tsLeft.Hours * 3600) + (tsLeft.Minutes * 60) + tsLeft.Seconds;
                            break;

                        case 715:
                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            {
                                if (_LeftFoupInfo.CarrierInfo.CarrierSlotMapStatus == CARRIER_SLOTMAP_STATUS.VERIFICATION_OK && _LeftFoupInfo.CarrierInfo.CarrierVerifySucceed == 1)
                                {
                                    if (_LeftFoupInfo.CarrierInfo.CarrierCancel)
                                    {
                                        strMsg = "Cancel Carrier After SlotMap OK";
                                        _LeftFoupInfo.CarrierInfo.CarrierCancel = false;
                                        //20240524
                                        LeftRepeatCount = 0;
                                        _procMain.FormJobs._frmJobsMain.SetRepeatCountLeft(LeftRepeatCount);
                                        GemCarrierWait = false;

                                        _procJobs.LeftFoupLoading = false;
                                        _LeftFoupInfo.FoupStatus = Definitions.FOUP_STATUS.LOAD_FAILED;
                                        WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.WORK);
                                        NextLeftSeq((int)LOADPORT_SEQ.N501_RUN);
                                        break;
                                    }

                                    if (_LeftFoupInfo.PJobList.Count > 0 && (_LeftFoupInfo.CJobInfo.ProcessJobID != null && _LeftFoupInfo.CJobInfo.ProcessJobID[0] == _LeftFoupInfo.PJobList[0].ID))
                                        NextLeftSeq();
                                }
                                else if (_LeftFoupInfo.CarrierInfo.CarrierSlotMapStatus == CARRIER_SLOTMAP_STATUS.VERIFICATION_FAILED)
                                {
                                    _LeftFoupInfo.CarrierInfo.CarrierCancel = false;
                                    //20240524
                                    LeftRepeatCount = 0;
                                    _procMain.FormJobs._frmJobsMain.SetRepeatCountLeft(LeftRepeatCount);
                                    _procJobs.LeftFoupLoading = false;
                                    strMsg = "Loading Failed";
                                    GemCarrierWait = false;
                                    //SendGemError 파라미터 추가
                                    _procMain.SendGemError("[Left Loadport] " + strMsg, 133, MSG_TYPE.ERROR, SHOW_MSB._FALSE);
                                    _LeftFoupInfo.FoupStatus = Definitions.FOUP_STATUS.LOAD_FAILED;
                                    WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.WORK);
                                    NextLeftSeq((int)LOADPORT_SEQ.N501_RUN);
                                }
                                else if (_LeftFoupInfo.CarrierInfo.CarrierSlotMapStatus == CARRIER_SLOTMAP_STATUS.WAITING_FOR_HOST)
                                {
                                    //시간체크 타임아웃 추가
                                    if (LeftDoorOpenAndMappingEndTimeOutCheck() > 120)
                                    {
                                        strMsg = "WAITING FOR HOST time is more than 120s";
                                        //133 [Left Loadport] Loading Failed
                                        _procMain.SendGemError("[Left Loadport] " + strMsg, 133, MSG_TYPE.ERROR, SHOW_MSB._FALSE);
                                        _procJobs.LeftFoupLoading = false;
                                        GemCarrierWait = false;
                                        _LeftFoupInfo.FoupStatus = Definitions.FOUP_STATUS.LOAD_FAILED;
                                        NextLeftSeq((int)LOADPORT_SEQ.N501_RUN);
                                    }
                                }
                            }
                            else
                                NextLeftSeq();

                            break;

                        case 716:
                            GemCarrierWait = false;

                            if (_LeftFoupInfo.Mapdata == null)
                            {
                                if (_procJobs.bDryRun)
                                {
                                    var lpmMap = new SLOT_STATUS[MaxSlotCount];
                                    for (int i = 0; i < MaxSlotCount; i++)
                                        lpmMap[i] = SLOT_STATUS.IN_WAFER;

                                    _LeftFoupInfo.Mapdata = lpmMap;
                                }
                                else
                                {
                                    //에러 메시지 처리 추가
                                    _procJobs._doAbortAutorunThr = true;
                                    NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    break;
                                }
                            }
                            if (LeftRepeatCount == 0) LeftRepeatCount = 1;
                            _procMain.FormJobs._frmJobsMain.SetRepeatCountLeft(LeftRepeatCount);
                            
                            _LeftFoupInfo.MeasureOK = 0;
                            _LeftFoupInfo.WorkingStart = false;
                            _LeftFoupInfo.WaferList = new WaferInfo[MaxSlotCount];
                           
                            if (_procMain.FormJobs._frmJobsMain.InvokeRequired)
                            {
                                _procMain.FormJobs._frmJobsMain.Invoke(new System.Windows.Forms.MethodInvoker(() =>
                                {
                                    _LeftFoupInfo.MeasureRecipeName = _procMain.FormJobs._frmJobsMain.GetLeftMeasureRecipeName();
                                }));
                            }
                            _LeftFoupInfo.MeasureRecipe = _procMain.ProcRecipe.GetMeasureRecipeModel(_LeftFoupInfo.MeasureRecipeName);

                            if (_machineConfig.MapErrorUse)
                            {
                                for (int i = 0; i < MaxSlotCount; i++)
                                {
                                    if (_LeftFoupInfo.Mapdata[i] == SLOT_STATUS.WAFER_DOUBLE || _LeftFoupInfo.Mapdata[i] == SLOT_STATUS.WAFER_CROSS)
                                    {
                                        _procMain.SendGemError("[Left Loadport] MapData Error", 134);
                                        _procJobs._doAbortAutorunThr = true;
                                        _procDevice.LoadPortLeft.IsError = true;
                                        NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                        break;
                                    }
                                }
                            }

                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            {
                                for (int i = 0; i < _LeftFoupInfo.CarrierInfo.SlotInfo.Length; i++)
                                {
                                    if (_LeftFoupInfo.CarrierInfo.SlotInfo[i].SubstrateID != "")
                                    {
                                        WaferInfo TempWafer = new WaferInfo();
                                        TempWafer.FoupID = _LeftFoupInfo.FoupID;
                                        TempWafer.LotID = string.Format("{0}", _LeftFoupInfo.CarrierInfo.SlotInfo[i].LotID);
                                        if (_LeftFoupInfo.LotID == "") _LeftFoupInfo.LotID = TempWafer.LotID;
                                        TempWafer.WaferID = string.Format("{0}", _LeftFoupInfo.CarrierInfo.SlotInfo[i].SubstrateID);
                                        //202312_kovis
                                        TempWafer.RecipeName = GetRecipe(LOADPORT_ID.LEFT, _LeftFoupInfo.FoupID, TempWafer.LotID);
                                        TempWafer.MeasureRecipe = _procMain.ProcRecipe.GetMeasureRecipeModel(TempWafer.RecipeName);
                                        TempWafer.SlotNum = i;
                                        TempWafer.WaferStatus = SLOT_STATUS.IN_WAFER;
                                        TempWafer.MeasureOK = 0;
                                        TempWafer.StartWafer = false;
                                        TempWafer.LastWafer = false;
                                        TempWafer.WBS1_TimeOK = false;
                                        TempWafer.WBS1_AlignOK = false;
                                        TempWafer.WBS2_TimeOK = false;
                                        TempWafer.MSC_Wafer = false;
                                        TempWafer.AlignSeqNum = 0;
                                        //202401_kovis
                                        if (TempWafer.MeasureRecipe != null)
                                            TempWafer.AlignRemainNum = TempWafer.MeasureRecipe.Wbs1SeqNo + TempWafer.MeasureRecipe.Wbs2SeqNo;
                                        TempWafer.PosInfo = WAFER_POS_INFO.LOADPORT_LEFT;
                                        TempWafer.LoadportId = LOADPORT_ID.LEFT;

                                        TempWafer.Time.LOADPORT_PIOAndClamp_StartTime           = _procJobs.Left_PIOAndClamp_StartTime;
                                        TempWafer.Time.LOADPORT_PIOAndClamp_EndTime             = _LeftFoupInfo.PIOAndClamp_EndTime;
                                        TempWafer.Time.LOADPORT_DockingAndLatch_StartTime       = _LeftFoupInfo.DockingAndLatch_StartTime;
                                        TempWafer.Time.LOADPORT_DockingAndLatch_EndTime         = _LeftFoupInfo.DockingAndLatch_EndTime;
                                        TempWafer.Time.LOADPORT_DoorOpenAndMapping_StartTime    = _LeftFoupInfo.DoorOpenAndMapping_StartTime;
                                        TempWafer.Time.LOADPORT_DoorOpenAndMapping_EndTime      = _LeftFoupInfo.DoorOpenAndMapping_EndTime;

                                        _LeftFoupInfo.WaferList[i] = TempWafer;
                                    }
                                }
                            }
                            else
                            {
                                for (int i = 0; i < MaxSlotCount; i++)
                                {
                                    if (_LeftFoupInfo.Mapdata[i] == SLOT_STATUS.IN_WAFER)
                                    {
                                        WaferInfo TempWafer = new WaferInfo();
                                        TempWafer.FoupID = _LeftFoupInfo.FoupID;
                                        TempWafer.LotID = string.Format("{0}", TempWafer.FoupID);
                                        if (_LeftFoupInfo.LotID == "") _LeftFoupInfo.LotID = TempWafer.LotID;
                                        TempWafer.WaferID = string.Format("{0}.{1:D2}", TempWafer.FoupID, i + 1);
                                        TempWafer.RecipeName = _LeftFoupInfo.MeasureRecipeName;
                                        TempWafer.MeasureRecipe = _LeftFoupInfo.MeasureRecipe;
                                        TempWafer.SlotNum = i;
                                        TempWafer.WaferStatus = SLOT_STATUS.IN_WAFER;
                                        TempWafer.MeasureOK = 0;
                                        TempWafer.WBS1_TimeOK = false;
                                        TempWafer.WBS1_AlignOK = false;
                                        TempWafer.WBS2_TimeOK = false;
                                        TempWafer.MSC_Wafer = false;
                                        TempWafer.AlignSeqNum = 0;
                                        TempWafer.AlignRemainNum = TempWafer.MeasureRecipe.Wbs1SeqNo + TempWafer.MeasureRecipe.Wbs2SeqNo;
                                        TempWafer.PosInfo = WAFER_POS_INFO.LOADPORT_LEFT;
                                        TempWafer.LoadportId = LOADPORT_ID.LEFT;

                                        TempWafer.Time.LOADPORT_PIOAndClamp_StartTime           = _procJobs.Left_PIOAndClamp_StartTime;
                                        TempWafer.Time.LOADPORT_PIOAndClamp_EndTime             = _LeftFoupInfo.PIOAndClamp_EndTime;
                                        TempWafer.Time.LOADPORT_DockingAndLatch_StartTime       = _LeftFoupInfo.DockingAndLatch_StartTime;
                                        TempWafer.Time.LOADPORT_DockingAndLatch_EndTime         = _LeftFoupInfo.DockingAndLatch_EndTime;
                                        TempWafer.Time.LOADPORT_DoorOpenAndMapping_StartTime    = _LeftFoupInfo.DoorOpenAndMapping_StartTime;
                                        TempWafer.Time.LOADPORT_DoorOpenAndMapping_EndTime      = _LeftFoupInfo.DoorOpenAndMapping_EndTime;

                                        _LeftFoupInfo.WaferList[i] = TempWafer;
                                    }
                                }
                            }
                                
                            _procMain.FormJobs._frmJobsMain.RedrawLpmMapGrid(LOADPORT_ID.LEFT, MaxSlotCount, _LeftFoupInfo);

                           // _procMain.FormJobs._frmJobsMain.SetLotId(LOADPORT_ID.LEFT, _LeftFoupInfo.LotID);

                            if (_LeftFoupInfo.MeasureRecipe.SortType == WAFER_SORT_TYPE.DOWN_UP) _currLeftSlot = 1;
                            else _currLeftSlot = 25;
                            
                            _LeftFoupInfo.FoupStatus = Definitions.FOUP_STATUS.LOAD;
                            WriteSeqMsg(LOADPORT_ID.LEFT, "LOADING FINISH", MSG_TYPE.WORK);
                            _LeftFirstCheck = true;
                            NextLeftSeq((int)LOADPORT_SEQ.N501_RUN);
                            break;

                        ////////////////////////////////////////////////////////////////
                        //웨이퍼 받기 동작
                        ////////////////////////////////////////////////////////////////
                        case (int)LOADPORT_SEQ.N801_GET_WAFER: //준비동작
                            if (_procJobs._doAbortAutorunThr && !bLeftAborting)
                            {
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }
                            
                            if (_procJobs.IsLoadedLeftModules() == _FALSE)
                            {
                                strMsg = "Is Not Loaded(801)";
                                WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 141);
                                _procJobs._doAbortAutorunThr = true;
                              
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_nextFoup && (_ArmSeq._ArmUpWaferInfo == null || _ArmSeq._ArmUpWaferInfo.LoadportId == LOADPORT_ID.RIGHT) &&
                                                (_ArmSeq._ArmDownWaferInfo == null || _ArmSeq._ArmDownWaferInfo.LoadportId == LOADPORT_ID.RIGHT) &&
                                                (_MeasurementSeq._MeasurementWBS1_WaferInfo == null || _MeasurementSeq._MeasurementWBS1_WaferInfo.LoadportId == LOADPORT_ID.RIGHT) &&
                                                (_MeasurementSeq._MeasurementWBS2_WaferInfo == null || _MeasurementSeq._MeasurementWBS2_WaferInfo.LoadportId == LOADPORT_ID.RIGHT) &&
                                                (_MeasurementSeq._MeasurementMLC_WaferInfo == null || _MeasurementSeq._MeasurementMLC_WaferInfo.LoadportId == LOADPORT_ID.RIGHT))
                            {
                                _nowRunPort = LOADPORT_ID.RIGHT;

                                _LeftLastCheck = false;
                                _nextFoup = false;
                                if (_machineConfig.MeasureRetryUse)
                                {
                                    for (int i = 0; i < _LeftFoupInfo.WaferList.Length; i++)
                                    {
                                        if (_LeftFoupInfo.WaferList[i] == null) continue;
                                        if (_LeftFoupInfo.WaferList[i].MeasureOK == 2)
                                        {
                                            if (_LeftFoupInfo.RetryCount < _machineConfig.MeasureRetryCount)
                                            {
                                                _LeftFoupInfo.MeasureOK = 2;
                                                break;
                                            }
                                            else
                                            {
                                                _LeftFoupInfo.MeasureOK = 3;
                                                break;
                                            }
                                        }

                                        if (i == _LeftFoupInfo.WaferList.Length - 1)
                                            _LeftFoupInfo.MeasureOK = 1;
                                    }
                                }
                                else
                                    _LeftFoupInfo.MeasureOK = 1;

                                if (_LeftFoupInfo.MeasureOK == 0) _LeftFoupInfo.MeasureOK = 1;

                                NextLeftSeq((int)LOADPORT_SEQ.N501_RUN);
                                break;
                            }

                            _LeftLoadportCommunication = LOADPORT_LEFT_COMMUNICATION.LOADPORT_LEFT_GET_READY;
                            NextLeftSeq(811);
                            break;

                        case 811:
                            if (_procJobs._doAbortAutorunThr && !bLeftAborting && !_ArmSeq.CommunicationInterlock)
                            {
                                _LeftLoadportCommunication = LOADPORT_LEFT_COMMUNICATION.LOADPORT_LEFT_NONE;
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_ArmSeq._RunArm != ROBOT_ARM_ID.UP && _ArmSeq._RunArm != ROBOT_ARM_ID.DOWN) break;

                            if ((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM1_PUT_LEFT_LOADPORT_READY) ||
                                (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM2_PUT_LEFT_LOADPORT_READY))
                                break;

                            WriteSeqMsg(LOADPORT_ID.LEFT, "ARM TO LP1 GET WAFER START" + _procJobs.WaferInfo(_ArmSeq._RunArm == ROBOT_ARM_ID.UP ? _ArmSeq._ArmUpWaferInfo : _ArmSeq._ArmDownWaferInfo), MSG_TYPE.WORK);
                            NextLeftSeq();
                            break;

                        case 812:
                            if (_procJobs._doAbortAutorunThr && !bLeftAborting && !_ArmSeq.CommunicationInterlock)
                            {
                                _LeftLoadportCommunication = LOADPORT_LEFT_COMMUNICATION.LOADPORT_LEFT_NONE;
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if ((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM1_PUT_LEFT_LOADPORT_FINISH) ||
                                (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM2_PUT_LEFT_LOADPORT_FINISH))
                                break;
                            if (_LeftWaferInfo == null) break;

                            _LeftLoadportCommunication = LOADPORT_LEFT_COMMUNICATION.LOADPORT_LEFT_GET_FINISH;
                            NextLeftSeq();
                            break;

                        case 813:
                            if (_procJobs._doAbortAutorunThr && !bLeftAborting && !_ArmSeq.CommunicationInterlock)
                            {
                                _LeftLoadportCommunication = LOADPORT_LEFT_COMMUNICATION.LOADPORT_LEFT_NONE;
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM_NONE) break;
                            if (_ArmSeq.CommunicationInterlock) break;

                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            {
                                if (!_machineConfig.CorrectionUse)
                                {
                                    _procDevice.Gem.SendS6F11_WAFER_PROCESS_END(_LeftWaferInfo.LoadportId, _LeftWaferInfo.FoupID, _LeftWaferInfo.LotID, _LeftWaferInfo.WaferID, _LeftWaferInfo.SlotNum + 1);
                                }
                                _procDevice.Gem.SendS6F11_WAFER_PROCESS_PART_TIME(_LeftWaferInfo.LoadportId, _LeftWaferInfo.FoupID, _LeftWaferInfo.LotID, _LeftWaferInfo.WaferID, _LeftWaferInfo.SlotNum + 1, _LeftWaferInfo.Time);

                                _procDevice.Gem.SendS6F11_WAFER_IN_TO_FOUP(_LeftWaferInfo.LoadportId, _LeftWaferInfo.FoupID, _LeftWaferInfo.LotID, _LeftWaferInfo.WaferID, _LeftWaferInfo.SlotNum + 1);

                                //var sNextRecipe = GetNextRecipe(_LeftWaferInfo.LoadportId, _LeftWaferInfo.FoupID, _LeftWaferInfo.LotID);
                                //if (sNextRecipe != "")
                                //{
                                //    _procDevice.Gem.SendS6F11_PPID_SELECT(sNextRecipe);
                                //}

                            }

                            _LeftLoadportCommunication = LOADPORT_LEFT_COMMUNICATION.LOADPORT_LEFT_NONE;
                            NextLeftSeq();
                            break;

                        case 814:
                            //Gem
                            if (!_machineConfig.CorrectionUse && _procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            {
                                if ((_ArmSeq._ArmUpWaferInfo == null || _ArmSeq._ArmUpWaferInfo.MSC_Wafer) &&
                                    (_ArmSeq._ArmDownWaferInfo == null || _ArmSeq._ArmDownWaferInfo.MSC_Wafer) &&
                                    (_MeasurementSeq._MeasurementWBS1_WaferInfo == null || _MeasurementSeq._MeasurementWBS1_WaferInfo.MSC_Wafer) &&
                                    (_MeasurementSeq._MeasurementWBS2_WaferInfo == null || _MeasurementSeq._MeasurementWBS2_WaferInfo.MSC_Wafer) &&
                                    (_MeasurementSeq._MeasurementMLC_WaferInfo == null || _MeasurementSeq._MeasurementMLC_WaferInfo.MSC_Wafer))
                                {
                                    if (!_machineConfig.MeasureRetryUse || _LeftFoupInfo.RetryCount >=_machineConfig.MeasureRetryCount || !_MeasurementSeq.bNgWafer)
                                    {
                                        Thread.Sleep(500);
                                        //202312_kovis
                                        if (_LeftFoupInfo.PJobList.Count > 1)
                                        {
                                            _LeftFoupInfo.PJobList.ForEach(t =>
                                            {
                                                _procDevice.Gem.PJSetState(t.ID, 4);
                                            });
                                        }
                                        else
                                        {
                                            string[] test = { _LeftFoupInfo.MeasureRecipeName, _LeftFoupInfo.FoupID, "1" };
                                            _procDevice.Gem.updateTest(test);
                                            _procDevice.Gem.PJSetState(_LeftWaferInfo.PJobInfo.ID, 4);
                                        }

                                        _procDevice.Gem.SendS6F11_PROCESSING_END();
                                        _MeasurementSeq.bNgWafer = false;
                                    }
                                }
                            }

                            _LeftFoupInfo.WaferList[_LeftWaferInfo.SlotNum] = _LeftWaferInfo;
                            if (_ArmSeq.AllModuleEmptyCheck())
                            {
                                for (int i = 0; i < _LeftlistCheckedSlots.Length; i++)
                                {
                                    if (_LeftlistCheckedSlots[i] == true)
                                    {
                                        if (_LeftFoupInfo.WaferList[i] != null && !(_LeftFoupInfo.WaferList[i].WaferStatus == SLOT_STATUS.FINISH || _LeftFoupInfo.WaferList[i].WaferStatus == SLOT_STATUS.NG))
                                        {
                                            _isLeftLast = false;
                                            break;
                                        }
                                    }

                                    if (i == _LeftlistCheckedSlots.Length - 1)
                                        _isLeftLast = true;
                                }

                                if (_LeftWaferInfo.LastWafer || _isLeftLast)
                                {
                                    _LeftLastCheck = false;
                                    if (_machineConfig.MeasureRetryUse)
                                    {
                                        for (int i = 0; i < _LeftFoupInfo.WaferList.Length; i++)
                                        {
                                            if (_LeftFoupInfo.WaferList[i] == null) continue;
                                            if (_LeftFoupInfo.WaferList[i].MeasureOK == 2)
                                            {
                                                if (_LeftFoupInfo.RetryCount < _machineConfig.MeasureRetryCount)
                                                {
                                                    _LeftFoupInfo.MeasureOK = 2;
                                                    break;
                                                }
                                                else
                                                {
                                                    _LeftFoupInfo.MeasureOK = 3;
                                                    break;
                                                }
                                            }

                                            if (i == _LeftFoupInfo.WaferList.Length - 1)
                                                _LeftFoupInfo.MeasureOK = 1;
                                        }
                                    }
                                    else
                                        _LeftFoupInfo.MeasureOK = 1;

                                    if (_LeftFoupInfo.MeasureOK == 0) _LeftFoupInfo.MeasureOK = 1;
                                }
                            }
                            
                            WriteSeqMsg(LOADPORT_ID.LEFT, "ARM TO LP1 GET WAFER FINISH" + _procJobs.WaferInfo(_LeftWaferInfo), MSG_TYPE.WORK);
                            _LeftWaferInfo = null;

                            if (bLeftAborting) NextLeftSeq(302);
                            else
                            {
                                if (_machineConfig.MeasureBase == MEASUREMENT_BASE.SLOT_BASE)
                                {
                                    if (_LeftFoupInfo.MeasureOK == 0)
                                        NextLeftSeq((int)LOADPORT_SEQ.N1401_DOORCLOSE);
                                    else
                                        NextLeftSeq((int)LOADPORT_SEQ.N1501_UNLOADING);
                                }
                                else
                                    NextLeftSeq((int)LOADPORT_SEQ.N501_RUN);
                            }
                            break;

                        ////////////////////////////////////////////////////////////////
                        //Cassette DOOROPEN(slot용)
                        ////////////////////////////////////////////////////////////////
                        case (int)LOADPORT_SEQ.N1301_DOOROPEN:
                            //if (_procJobs._doAbortAutorunThr && !bLeftAborting)
                            //{
                            //    NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                            //    break;
                            //}

                            if (!_machineConfig.CorrectionUse && _nowRunPort == LOADPORT_ID.NONE && _procJobs.LeftFoupLoading)
                            {
                                if (!_procDevice._MscRun) _nowRunPort = LOADPORT_ID.LEFT;
                                else _nowRunPort = LOADPORT_ID.NONE;
                            }
                            else if (_machineConfig.CorrectionUse && _nowRunPort == LOADPORT_ID.NONE && _procJobs.LeftFoupLoading)
                            {
                                if (!_procDevice._AutoCal) _nowRunPort = LOADPORT_ID.LEFT;
                                else _nowRunPort = LOADPORT_ID.NONE;
                            }
                            var ArmUseState = _machineConfig.GetArmUseState();
                            if (!_procJobs._doAbortAutorunThr || bLeftAborting)
                            {
                                if (!bLeftAborting)
                                {
                                    if (_nowRunPort != LOADPORT_ID.LEFT) break;
                                    if (_MeasurementSeq._MeasurementMSC_WaferInfo == null && _MeasurementSeq.bMSCCheckWaferWorking) break;

                                    if (_machineConfig.MeasureBase == MEASUREMENT_BASE.SLOT_BASE)
                                    {
                                        if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true)
                                        {
                                            if ((_ArmSeq._ArmUpWaferInfo != null || (_LeftFoupInfo.MeasureRecipe.Wbs1SeqNo == 1 && _MeasurementSeq._MeasurementWBS1_WaferInfo != null) || (_LeftFoupInfo.MeasureRecipe.Wbs2SeqNo == 1 && _MeasurementSeq._MeasurementWBS2_WaferInfo != null) || _LeftLastCheck) && ((_ArmSeq._ArmDownWaferInfo != null && _ArmSeq._ArmDownWaferInfo.MeasureOK == 0) || _ArmSeq._ArmDownWaferInfo == null)) break;
                                        }
                                        else
                                        {
                                            if (_ArmSeq._RunArm == ROBOT_ARM_ID.UP)
                                            {
                                                if ((_ArmSeq._ArmUpWaferInfo != null && _ArmSeq._ArmUpWaferInfo.MeasureOK == 0) ||
                                                    (_ArmSeq._ArmUpWaferInfo == null && ((_LeftFoupInfo.MeasureRecipe.Wbs1SeqNo == 1 && ((_LeftLastCheck && _MeasurementSeq._MeasurementWBS1_WaferInfo == null) || (!_LeftLastCheck && _MeasurementSeq._MeasurementWBS1_WaferInfo != null))) ||
                                                                                         (_LeftFoupInfo.MeasureRecipe.Wbs2SeqNo == 1 && ((_LeftLastCheck && _MeasurementSeq._MeasurementWBS2_WaferInfo == null) || (!_LeftLastCheck && _MeasurementSeq._MeasurementWBS2_WaferInfo != null))))))
                                                    break;
                                            }
                                            else if (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN)
                                            {
                                                if ((_ArmSeq._ArmDownWaferInfo != null && _ArmSeq._ArmDownWaferInfo.MeasureOK == 0) ||
                                                    (_ArmSeq._ArmDownWaferInfo == null && ((_LeftFoupInfo.MeasureRecipe.Wbs1SeqNo == 1 && ((_LeftLastCheck && _MeasurementSeq._MeasurementWBS1_WaferInfo == null) || (!_LeftLastCheck && _MeasurementSeq._MeasurementWBS1_WaferInfo != null))) ||
                                                                                           (_LeftFoupInfo.MeasureRecipe.Wbs2SeqNo == 1 && ((_LeftLastCheck && _MeasurementSeq._MeasurementWBS2_WaferInfo == null) || (!_LeftLastCheck && _MeasurementSeq._MeasurementWBS2_WaferInfo != null))))))
                                                    break;
                                            }
                                            else
                                                break;
                                        }
                                    }
                                }
                                else
                                {
                                    if (_ArmSeq._ArmUpWaferInfo == null && _ArmSeq._ArmDownWaferInfo == null && _MeasurementSeq._MeasurementWBS1_WaferInfo == null && _MeasurementSeq._MeasurementWBS2_WaferInfo == null && _MeasurementSeq._MeasurementMLC_WaferInfo == null)
                                    {
                                        NextLeftSeq(302);
                                        break;
                                    }
                                }
                            }

                            WriteSeqMsg(LOADPORT_ID.LEFT, "DOOROPEN START", MSG_TYPE.WORK);
                            if (_procDevice.DoDoorOpenLpm(LOADPORT_ID.LEFT) == _FALSE)
                            {
                                _procJobs.SetLoadedLpms(LOADPORT_ID.LEFT, false);
                                strMsg = "Door Open Fail";
                                WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 136);
                                _procJobs._doAbortAutorunThr = true;
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                            }
                            NextLeftSeq();
                            break;

                        case 1302:
                            if (_isN2LeftUse)
                            {
                                WriteSeqMsg(LOADPORT_ID.LEFT, "N2 PURGE START", MSG_TYPE.WORK);
                                if (_procDevice.GetLeftLoadportN2States() == LOADPORT_N2_STATES.N2_VALVE_OPEN)
                                {
                                    if (_procDevice.DoN2ValveClose(LOADPORT_ID.LEFT) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Left Close Fail(1302)";
                                        WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                        _procMain.SendGemError("[Left Loadport] " + strMsg, 148);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }


                                if (_LeftFoupInfo.N2Recipe.N2FrontUseOpen && _LeftFoupInfo.N2Recipe.N2RearUseOpen)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.LEFT, N2_VALVE_ID.ALL, _LeftFoupInfo.N2Recipe.N2FrontOpenSml, _LeftFoupInfo.N2Recipe.N2RearOpenSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Left All Open Fail(1302)";
                                        WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                        _procMain.SendGemError("[Left Loadport] " + strMsg, 163);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                                else if (_LeftFoupInfo.N2Recipe.N2FrontUseOpen)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.LEFT, N2_VALVE_ID.FRONT, _LeftFoupInfo.N2Recipe.N2FrontOpenSml, _LeftFoupInfo.N2Recipe.N2RearOpenSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Left Front Open Fail(1302)";
                                        WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                        _procMain.SendGemError("[Left Loadport] " + strMsg, 164);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                                else if (_LeftFoupInfo.N2Recipe.N2RearUseOpen)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.LEFT, N2_VALVE_ID.REAR, _LeftFoupInfo.N2Recipe.N2FrontOpenSml, _LeftFoupInfo.N2Recipe.N2RearOpenSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Left Rear Open Fail(1302)";
                                        WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                        _procMain.SendGemError("[Left Loadport] " + strMsg, 165);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                            }
                            NextLeftSeq();
                            break;

                        case 1303:
                            //if (_procJobs._doAbortAutorunThr && !bLeftAborting)
                            //{
                            //    NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                            //    break;
                            //}

                            if (_procDevice.DoMoveLoadPosLpm(LOADPORT_ID.LEFT) == _TRUE)
                            {
                                WriteSeqMsg(LOADPORT_ID.LEFT, "DOOROPEN FINISH", MSG_TYPE.WORK);
                                _MeasurementSeq.bNgWafer = false;
                                _procJobs.SetLoadedLpms(LOADPORT_ID.LEFT, true);
                                if (bLeftAborting)
                                {
                                    _nowRunPort = LOADPORT_ID.NONE;
                                    NextLeftSeq(302);
                                }
                                else
                                {
                                    NextLeftSeq((int)LOADPORT_SEQ.N501_RUN);
                                }
                            }
                            else
                            {
                                _procJobs.SetLoadedLpms(LOADPORT_ID.LEFT, false);
                                strMsg = "Door Down Move Fail";
                                WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 137);
                                _procJobs._doAbortAutorunThr = true;
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                            }
                            break;

                        ////////////////////////////////////////////////////////////////
                        //Cassette DOORCLOSE(slot용)
                        ////////////////////////////////////////////////////////////////
                        case (int)LOADPORT_SEQ.N1401_DOORCLOSE:
                            //if (_procJobs._doAbortAutorunThr && !bLeftAborting)
                            //{
                            //    NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                            //    break;
                            //}

                            WriteSeqMsg(LOADPORT_ID.LEFT, "DOORCLOSE START", MSG_TYPE.WORK);
                            _procJobs.SetLoadedLpms(LOADPORT_ID.LEFT, false);
                            if (_procDevice.DoMoveUnLoadPosLpm(LOADPORT_ID.LEFT) == _FALSE)
                            {
                                _procJobs.SetLoadedLpms(LOADPORT_ID.LEFT, false);
                                strMsg = "Door Up Move Fail";
                                WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 183);
                                _procJobs._doAbortAutorunThr = true;
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                            }

                            if (_isN2LeftUse)
                            {
                                WriteSeqMsg(LOADPORT_ID.LEFT, "N2 PURGE START", MSG_TYPE.WORK);
                                if (_LeftFoupInfo.N2Recipe.N2FrontUseClose && _LeftFoupInfo.N2Recipe.N2RearUseClose)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.LEFT, N2_VALVE_ID.ALL, _LeftFoupInfo.N2Recipe.N2FrontCloseSml, _LeftFoupInfo.N2Recipe.N2RearCloseSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Left All Open Fail(1401)";
                                        WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                        _procMain.SendGemError("[Left Loadport] " + strMsg, 166);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                                else if (_LeftFoupInfo.N2Recipe.N2FrontUseClose)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.LEFT, N2_VALVE_ID.FRONT, _LeftFoupInfo.N2Recipe.N2FrontCloseSml, _LeftFoupInfo.N2Recipe.N2RearCloseSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Left Front Open Fail(1401)";
                                        WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                        _procMain.SendGemError("[Left Loadport] " + strMsg, 167);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                                else if (_LeftFoupInfo.N2Recipe.N2RearUseClose)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.LEFT, N2_VALVE_ID.REAR, _LeftFoupInfo.N2Recipe.N2FrontCloseSml, _LeftFoupInfo.N2Recipe.N2RearCloseSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Left Rear Open Fail(1401)";
                                        WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                        _procMain.SendGemError("[Left Loadport] " + strMsg, 168);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                            }
                            NextLeftSeq();
                            break;

                        case 1402:
                            //if (_procJobs._doAbortAutorunThr && !bLeftAborting)
                            //{
                            //    NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                            //    break;
                            //}

                            if (_procDevice.DoDoorCloseLpm(LOADPORT_ID.LEFT) == _TRUE)
                            {
                                WriteSeqMsg(LOADPORT_ID.LEFT, "DOORCLOSE FINISH", MSG_TYPE.WORK);

                                if (bLeftAborting)
                                {
                                    _nowRunPort = LOADPORT_ID.NONE;
                                    NextLeftSeq(302);
                                }
                                else
                                {
                                    if (_machineConfig.MeasureRetryUse)
                                    {
                                        if (_LeftFoupInfo.MeasureOK == 2 && _LeftFoupInfo.RetryCount < _machineConfig.MeasureRetryCount)
                                        {
                                            if (_LeftFoupInfo.MeasureRecipe.SortType == WAFER_SORT_TYPE.DOWN_UP) _currLeftSlot = 1;
                                            else _currLeftSlot = 25;
                                            _LeftFoupInfo.MeasureOK = 0;
                                            _LeftFoupInfo.RetryCount++;
                                        }
                                    }

                                    NextLeftSeq((int)LOADPORT_SEQ.N1301_DOOROPEN);
                                }
                            }
                            else
                            {
                                _procJobs.SetLoadedLpms(LOADPORT_ID.LEFT, false);
                                strMsg = "Door Close Fail";
                                WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 184);
                                _procJobs._doAbortAutorunThr = true;
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                            }
                            break;

                        ////////////////////////////////////////////////////////////////
                        //Cassette Close(UnLoading)
                        ////////////////////////////////////////////////////////////////
                        case (int)LOADPORT_SEQ.N1501_UNLOADING:
                            if (_procJobs._doAbortAutorunThr && !bLeftAborting)
                            {
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }
                            //if (_procJobs.IsLoadedLeftModules() == _FALSE)
                            //{
                            //    strMsg = "The Left loadport is not loaded";
                            //    WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR);
                            //    _procJobs._doAbortAutorunThr = true;
                            //    NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                            //    break;
                            //}

                            NextLeftSeq(1510);
                            break;

                        case 1510:
                            if (_procJobs._doAbortAutorunThr && !bLeftAborting)
                            {
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_machineConfig.CorrectionUse)
                            {
                                //Finish
                                if (_machineConfig.MeasureRetryUse && _LeftFoupInfo.MeasureOK == 3)
                                {
                                    strMsg = "Foup Measurement Data Error!!";
                                    _procDevice.LoadPortLeft.IsError = true;
                                    _procDevice.LoadPortRight.IsError = true;
                                    _procDevice.RobotArm.IsError = true;
                                    _procJobs._doAbortAutorunThr = true;
                                    _procMain.SendGemError("[Left Loadport] " + strMsg, 142);
                                    NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                }
                            }

                            if (_machineConfig.CorrectionUse && !_MeasurementSeq.CheckWaferRunFinish && _MeasurementSeq.CheckWaferFirst)
                                break;

                            if (_machineConfig.CorrectionUse && _procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            {
                                for (int i = 0; i < _LeftFoupInfo.WaferList.Length; i++)
                                {
                                    if (_LeftFoupInfo.WaferList[i] != null && _LeftFoupInfo.WaferList[i].MeasureOK == 1)
                                    {
                                        _procDevice.Gem.SendS6F11_WAFER_PROCESS_END(_LeftFoupInfo.WaferList[i].LoadportId, _LeftFoupInfo.WaferList[i].FoupID, _LeftFoupInfo.WaferList[i].LotID, _LeftFoupInfo.WaferList[i].WaferID, _LeftFoupInfo.WaferList[i].SlotNum + 1);
                                    }
                                }
                            }

                            if (_isN2LeftUse)
                            {
                                WriteSeqMsg(LOADPORT_ID.LEFT, "N2 PURGE START", MSG_TYPE.WORK);
                                if (_procDevice.GetLeftLoadportN2States() == LOADPORT_N2_STATES.N2_VALVE_OPEN)
                                {
                                    if (_procDevice.DoN2ValveClose(LOADPORT_ID.LEFT) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Left Close Fail(1510)";
                                        WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                        _procMain.SendGemError("[Left Loadport] " + strMsg, 149);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }

                                if (_LeftFoupInfo.N2Recipe.N2FrontUseClose && _LeftFoupInfo.N2Recipe.N2RearUseClose)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.LEFT, N2_VALVE_ID.ALL, _LeftFoupInfo.N2Recipe.N2FrontCloseSml, _LeftFoupInfo.N2Recipe.N2RearCloseSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Left All Open Fail(1510)";
                                        WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                        _procMain.SendGemError("[Left Loadport] " + strMsg, 169);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                                else if (_LeftFoupInfo.N2Recipe.N2FrontUseClose)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.LEFT, N2_VALVE_ID.FRONT, _LeftFoupInfo.N2Recipe.N2FrontCloseSml, _LeftFoupInfo.N2Recipe.N2RearCloseSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Left Front Open Fail(1510)";
                                        WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                        _procMain.SendGemError("[Left Loadport] " + strMsg, 170);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                                else if (_LeftFoupInfo.N2Recipe.N2RearUseClose)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.LEFT, N2_VALVE_ID.REAR, _LeftFoupInfo.N2Recipe.N2FrontCloseSml, _LeftFoupInfo.N2Recipe.N2RearCloseSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Left Rear Open Fail(1510)";
                                        WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                        _procMain.SendGemError("[Left Loadport] " + strMsg, 171);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                            }

                            LeftTimeReset();
                            NextLeftSeq();
                            break;

                        case 1511:
                            if (_procJobs._doAbortAutorunThr && !bLeftAborting)
                            {
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }
                            WriteSeqMsg(LOADPORT_ID.LEFT, "UNLOADING START", MSG_TYPE.WORK);
                            _MeasurementSeq.bNgWafer = false;
                            if (_procDevice._AutoCal)
                                _procDevice._isOnlyCal = true;
             
                            swLeft.Restart();
                            _procJobs.SetLoadedLpms(LOADPORT_ID.LEFT, false);
                            if (_procDevice.DoUnloadToClampLpm(LOADPORT_ID.LEFT, _machineConfig.UnloadMappingUse) == _TRUE)
                            {
                                if ((_LeftFoupInfo.MeasureOK == 1 || _LeftFoupInfo.MeasureOK == 3) || _procMain.ProcJobs.IsRunningAutorun() == _FALSE)
                                {
                                    _procJobs.LeftFoupLoading = false;
                                    _LeftFoupInfo.WorkingStart = false;
                                    _LeftFoupInfo._isCalProcessingCheck = false;
                                    _isLeftLast = false;
                                    _LeftFoupInfo.RetryCount = 0;
                                    _procMain.FormJobs._frmJobsMain.SetLeftLoading("LEFT\nLOAD", true);
                                    if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                    {
                                        if (_nowRunPort == LOADPORT_ID.LEFT && (_LeftFoupInfo.MeasureOK == 0)) _nowRunPort = LOADPORT_ID.NONE; 
                                    }
                                    else
                                    {
                                        if (_nowRunPort == LOADPORT_ID.LEFT) _nowRunPort = LOADPORT_ID.NONE;
                                    }
                                }
                                if (_machineConfig.UnloadMappingUse)
                                {
                                    if (!_procJobs.bDryRun)
                                        _LeftFoupInfo.RunMapdata = _procDevice.GetLoadportMapFromLpm(LOADPORT_ID.LEFT);
                                    else
                                        _LeftFoupInfo.RunMapdata = null;

                                    if (!MappingMatchCheck(LOADPORT_ID.LEFT))
                                    {
                                        _procJobs.SetLoadedLpms(LOADPORT_ID.LEFT, false);
                                        strMsg = "Unloading Mapping Data Does Not Match";
                                        WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                        _procMain.SendGemError("[Left Loadport] " + strMsg, 181);
                                        swLeft.Stop();
                                        tsLeft = swLeft.Elapsed;
                                        _procDevice.LpmLeftUnLoadingTime = (tsLeft.Hours * 3600) + (tsLeft.Minutes * 60) + tsLeft.Seconds;
                                        _procJobs._doAbortAutorunThr = true;
                                        NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                        break;
                                    }
                                }

                                _procJobs.SetLoadedLpms(LOADPORT_ID.LEFT, false);
                                
                                if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE)
                                    _procMain.FormJobs._frmJobsMain.SetLeftLoading("LEFT\nLOAD", _procJobs.IsRunningAutorun() == RETURN_CODE._FALSE ? true : _procJobs._procLoadport._nowRunPort != LOADPORT_ID.LEFT ? true : false);

                                if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE || _procJobs.bGemPass)
                                    _procMain.FormJobs._frmJobsMain.GrpAutorunActions(true);

                                _LeftFoupInfo.FoupStatus = Definitions.FOUP_STATUS.UNLOAD_CLAMP;

                                WriteSeqMsg(LOADPORT_ID.LEFT, "UNLOADING FINISH", MSG_TYPE.WORK);

                                //202312_kovis
                                //if (_LeftFoupInfo.PJobList.Count > 0)
                                //    _LeftFoupInfo.PJobList.Clear();

                                if (_LeftFoupInfo.MeasureOK == 1 || _LeftFoupInfo.MeasureOK == 3)
                                {
                                    if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                        _procDevice.Gem.CMSSetCarrierAccessing(LOADPORT_ID.LEFT.ToString(), 2, _LeftFoupInfo.FoupID);

                                    if (!bLeftAborting && !_procJobs._doStopAutorunThr && _procJobs.IsRunningAutorun() == _TRUE && LeftRepeatCount < _procMain.FormJobs._frmJobsMain.GetNumRepeatLeft())
                                    {
                                        _LeftFoupInfo.FoupStatus = Definitions.FOUP_STATUS.INPUT;

                                        _LeftFoupInfo.MeasureOK = 0;
                                        _LeftFoupInfo.WorkingStart = false;

                                        _procJobs.LeftFoupLoading = true;
                                        _procMain.FormJobs._frmJobsMain.SetLeftLoading("LEFT\nUNLOAD", false);

                                        LeftRepeatCount++;
                                        _procMain.FormJobs._frmJobsMain.SetRepeatCountLeft(LeftRepeatCount);

                                        _procMain.FormJobs._frmJobsMain.InitDataGrid();
                                        _procMain.FormJobs._frmJobsMain.InitResultGrid();

                                        //_procMain.FormJobs._frmJobsMain.RedrawLpmMapGrid(LOADPORT_ID.LEFT, MaxSlotCount, _LeftFoupInfo);

                                        if (_LeftFoupInfo.MeasureRecipe.SortType == WAFER_SORT_TYPE.DOWN_UP) _currLeftSlot = 1;
                                        else _currLeftSlot = 25;

                                        swLeft.Stop();
                                        tsLeft = swLeft.Elapsed;
                                        _procDevice.LpmLeftUnLoadingTime = (tsLeft.Hours * 3600) + (tsLeft.Minutes * 60) + tsLeft.Seconds;
                                        NextLeftSeq((int)LOADPORT_SEQ.N501_RUN);
                                        break;
                                    }
                                    else
                                    {

                                        if (_machineConfig.CorrectionUse && _procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                        {
                                            if ((_ArmSeq._ArmUpWaferInfo == null || _ArmSeq._ArmUpWaferInfo.MSC_Wafer) &&
                                                (_ArmSeq._ArmDownWaferInfo == null || _ArmSeq._ArmDownWaferInfo.MSC_Wafer) &&
                                                (_MeasurementSeq._MeasurementWBS1_WaferInfo == null || _MeasurementSeq._MeasurementWBS1_WaferInfo.MSC_Wafer) &&
                                                (_MeasurementSeq._MeasurementWBS2_WaferInfo == null || _MeasurementSeq._MeasurementWBS2_WaferInfo.MSC_Wafer) &&
                                                (_MeasurementSeq._MeasurementMLC_WaferInfo == null || _MeasurementSeq._MeasurementMLC_WaferInfo.MSC_Wafer))
                                            {
                                                Thread.Sleep(500);
                                                // Repeat Test
                                                //int checkRepeat = _procMain.FormJobs._frmJobsMain.GetNumRepeatLeft();
                                                if ( LeftRepeatCount == 1)
                                                {
                                                    if (_LeftFoupInfo.PJobList.Count != 0)
                                                    {
                                                        if (_LeftFoupInfo.PJobList.Count > 1)
                                                        {
                                                            _LeftFoupInfo.PJobList.ForEach(t =>
                                                            {
                                                                _procDevice.Gem.PJSetState(t.ID, 4);
                                                            });
                                                        }
                                                        else
                                                        {
                                                            string[] test = { _LeftFoupInfo.MeasureRecipeName, _LeftFoupInfo.FoupID, "1" };
                                                            _procDevice.Gem.updateTest(test);
                                                            _procDevice.Gem.PJSetState(_LeftFoupInfo.PJobList[0].ID, 4);
                                                        }
                                                        _procDevice.Gem.SendS6F11_PROCESSING_END();
                                                    }
                                                }
                                            }
                                        }
                                        _LeftFoupInfo.RetryCount = 0;
                                        LeftRepeatCount = 0;
                           
                                        _procMain.FormJobs._frmJobsMain.SetRepeatCountLeft(LeftRepeatCount);
                                        _procMain.FormJobs._frmJobsMain.SetNumRepeatLeft();
                                        if (_LeftFoupInfo.PJobList.Count > 0)
                                            _LeftFoupInfo.PJobList.Clear();
                                        if (_LeftFoupInfo.RunPJobID.Count > 0)
                                            _LeftFoupInfo.RunPJobID.Clear();
                                    }

                                    if (!_machineConfig.CorrectionUse)
                                    {
                                        if (_RightFoupInfo != null && _RightFoupInfo.FoupStatus == Definitions.FOUP_STATUS.LOAD)
                                        {
                                            if (!_procDevice._MscRun) _nowRunPort = LOADPORT_ID.RIGHT;
                                            else _nowRunPort = LOADPORT_ID.NONE;
                                        }
                                        else _nowRunPort = LOADPORT_ID.NONE;
                                    }
                                    else
                                    {
                                        if (_RightFoupInfo != null && _RightFoupInfo.FoupStatus == Definitions.FOUP_STATUS.LOAD)
                                        {
                                            if (!_procDevice._AutoCal) _nowRunPort = LOADPORT_ID.RIGHT;
                                            else _nowRunPort = LOADPORT_ID.NONE;
                                        }
                                        else _nowRunPort = LOADPORT_ID.NONE;
                                    }
                                }

                                //조건부 끄기
                                _machineConfig = _procMain.ProcSetup.GetMachineConfig();

                                if (_machineConfig.IonUse)
                                {
                                    if (_procMain.ProcDevice.DioStates.D307_DI_IONIZER1_ALARM)
                                    {
                                        strMsg = "Check The Ionizer1 Alarm";
                                        WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                        _procMain.SendGemError("[Left Loadport] " + strMsg, 850);
                                        //_procJobs._doAbortAutorunThr = true;
                                        //NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                        break;
                                    }

                                    if (_procMain.ProcDevice.DioStates.D309_DI_IONIZER2_ALARM)
                                    {
                                        strMsg = "Check The Ionizer2 Alarm";
                                        WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                        _procMain.SendGemError("[Left Loadport] " + strMsg, 851);
                                        //_procJobs._doAbortAutorunThr = true;
                                        //NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                        break;
                                    }
                                    
                                    _procDevice.IonizerOn(AXT_BOOLEAN.FALSE);
                                    Thread.Sleep(500);

                                    _procMain.ProcDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_3.DO_IONIZER1_REMOTE, AXT_BOOLEAN.TRUE);
                                    Thread.Sleep(500);
                                    //if (_procMain.ProcDevice.DioStates.D306_DI_IONIZER1_RUN_STATE)
                                    //{
                                    //    strMsg = "Check The Ionizer1 Stop State";
                                    //    WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                    //    _procMain.SendGemError("[Left Loadport] " + strMsg, 854);
                                    //    //_procJobs._doAbortAutorunThr = true;
                                    //    //NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    //    break;
                                    //}
                                    
                                    _procMain.ProcDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_3.DO_IONIZER2_REMOTE, AXT_BOOLEAN.TRUE);
                                    Thread.Sleep(500);
                                    //if (_procMain.ProcDevice.DioStates.D308_DI_IONIZER2_RUN_STATE)
                                    //{
                                    //    strMsg = "Check The Ionizer2 Stop State";
                                    //    WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                    //    _procMain.SendGemError("[Left Loadport] " + strMsg, 855);
                                    //    //_procJobs._doAbortAutorunThr = true;
                                    //    //NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    //    break;
                                    //}
                                }

                                _procMain._TowerState.Green_State = SYSTEM_STATE_GREEN.STOP;

                                if (bLeftAborting)
                                {
                                    _nowRunPort = LOADPORT_ID.NONE;
                                    NextLeftSeq(302);
                                }
                                else
                                {
                                    if (_procJobs.IsRunningAutorun() == _TRUE)
                                    {
                                        if (_LeftFoupInfo.MeasureOK == 0 && _machineConfig.MeasureBase == MEASUREMENT_BASE.SLOT_BASE)
                                            NextLeftSeq((int)LOADPORT_SEQ.N1301_DOOROPEN);
                                        else
                                        {
                                            //Finish
                                            if (_machineConfig.MeasureRetryUse && _LeftFoupInfo.MeasureOK == 3)
                                            {
                                                strMsg = "Foup Measurement Data Error!!";
                                                _procDevice.LoadPortLeft.IsError = true;
                                                _procDevice.LoadPortRight.IsError = true;
                                                _procDevice.RobotArm.IsError = true;
                                                _procJobs._doAbortAutorunThr = true;
                                                _procMain.SendGemError("[Left Loadport] " + strMsg, 142);
                                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                            }
                                            if (_procJobs._doStopAutorunThr)                _procJobs._doAbortAutorunThr = true;
                                            if (!_nextFoup && !_procJobs.RightFoupLoading)  _procJobs._doFinishAutorunThr = true;

                                            NextLeftSeq((int)LOADPORT_SEQ.N501_RUN);
                                        }
                                    }
                                    else
                                    {
                                        NextLeftSeq((int)LOADPORT_SEQ.N501_RUN);
                                    }
                                        
                                }
                            }
                            else
                            {
                                _procJobs.SetLoadedLpms(LOADPORT_ID.LEFT, false);
                                strMsg = "Unloading Fail";
                                WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 182);
                                _procJobs._doAbortAutorunThr = true;
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                            }
                            swLeft.Stop();
                            tsLeft = swLeft.Elapsed;
                            _procDevice.LpmLeftUnLoadingTime = (tsLeft.Hours * 3600) + (tsLeft.Minutes * 60) + tsLeft.Seconds;
                            break;

                        ////////////////////////////////////////////////////////////////
                        //카세트 보내기 동작(PIO & 유저)
                        ////////////////////////////////////////////////////////////////
                        case (int)LOADPORT_SEQ.N1601_PUT_CASSETTE_PIO:
                            if (_procJobs._doAbortAutorunThr && !bLeftAborting)
                            {
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            NextLeftSeq();
                            break;

                        case 1602:
                            if (_procJobs._doAbortAutorunThr && !bLeftAborting)
                            {
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_procMain.SystemFoupLoadStateLeft == SYSTEM_FOUP_LOAD.AUTORUN)
                            {
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_HO_AVAIABLE,     AXT_BOOLEAN.TRUE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_ES,              AXT_BOOLEAN.TRUE);
                                //_procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_2.DO_PIO1_GO_SIGNAL,       AXT_BOOLEAN.TRUE);

                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_L_REQ,           AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_U_REQ,           AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_VA,              AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_READY,           AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_VS_0,            AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_VS_1,            AXT_BOOLEAN.FALSE);

                                if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                {
                                    _procDevice.Gem.SendS6F11_FOUP_READY_TO_UNLOAD(LOADPORT_ID.LEFT, _LeftFoupInfo.FoupID);
                                }
                            }
                            else
                            {
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_HO_AVAIABLE,     AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_ES,              AXT_BOOLEAN.FALSE);
                                //_procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_2.DO_PIO1_GO_SIGNAL,       AXT_BOOLEAN.FALSE);

                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_L_REQ,           AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_U_REQ,           AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_VA,              AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_READY,           AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_VS_0,            AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_VS_1,            AXT_BOOLEAN.FALSE);

                                if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                {
                                    _procDevice.Gem.SendS6F11_FOUP_READY_TO_UNLOAD(LOADPORT_ID.LEFT, _LeftFoupInfo.FoupID);
                                }
                            }
                            LeftTimeReset();
                            NextLeftSeq(1611);
                            break;

                        ////////////////////////////////////////////////////////////////////
                        case 1611:
                            if (_procJobs._doAbortAutorunThr && !bLeftAborting)
                            {
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }
                            if (_procJobs.LeftFoupLoading)
                            {
                                if (_nowRunPort == LOADPORT_ID.NONE)
                                {
                                    _procMain.FormJobs._frmJobsMain.InitDataGrid();
                                    _procMain.FormJobs._frmJobsMain.InitResultGrid();
                                }

                                string FoupID = _LeftFoupInfo.FoupID;
                                _LeftFoupInfo = new FoupInfo();
                                _LeftFoupInfo.FoupID = FoupID;
                                NextLeftSeq((int)LOADPORT_SEQ.N621_FOUP_CLAMP);
                                break;
                            }

                            outputStatusHo = AXT_BOOLEAN.FALSE;

                            _procDevice.DioMapCtrl.ReadOutBit(DIO_OUTPUT_B1_4.DO_PIO1_HO_AVAIABLE, ref outputStatusHo);
                            if ((outputStatusHo == AXT_BOOLEAN.FALSE && _procMain.SystemFoupLoadStateLeft == SYSTEM_FOUP_LOAD.AUTORUN) ||
                                (outputStatusHo == AXT_BOOLEAN.TRUE && _procMain.SystemFoupLoadStateLeft == SYSTEM_FOUP_LOAD.MANUAL))
                                NextLeftSeq((int)LOADPORT_SEQ.N1601_PUT_CASSETTE_PIO);

                            if (_procMain.SystemFoupLoadStateLeft == SYSTEM_FOUP_LOAD.MANUAL)
                            {
                                if (_LeftFoupInfo.FoupStatus != Definitions.FOUP_STATUS.UNLOAD)
                                {
                                    if (_procDevice.DoUnloadLpm(LOADPORT_ID.LEFT) == _TRUE)
                                    {
                                        _isN2LeftUse = false;
                                        _LeftFoupInfo.FoupStatus = Definitions.FOUP_STATUS.UNLOAD;
                                        break;
                                    }
                                }
                                
                                if ((!_procJobs.bDryRun && !_LeftLoadPort.IsFoupOn()) || (_procJobs.bDryRun && !_procJobs.LeftFoupOn))   // 자제 미감지
                                {
                                    _procDevice.Gem.CMSSetPIOSignalState("LP1", 7, 0);

                                    //Gem
                                    if (_procMain.SystemOperatingState != SYSTEM_OPERATION.OFFLINE && !_procJobs.bGemPass)
                                        _procDevice.Gem.SendS6F11_FOUP_REMOVED(LOADPORT_ID.LEFT, _LeftFoupInfo.FoupID);

                                    NextLeftSeq(1651);
                                }
                            }
                            else if(_procMain.SystemFoupLoadStateLeft == SYSTEM_FOUP_LOAD.AUTORUN)
                            {
                                //Gem
                                if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                {
                                    if (LeftTimeOutCheck() > TIMEOUT * 2)   //30간격으로 다시 전송
                                    {
                                        _procDevice.Gem.SendS6F11_FOUP_READY_TO_UNLOAD(LOADPORT_ID.LEFT, _LeftFoupInfo.FoupID);
                                        LeftTimeReset();
                                        break;
                                    }
                                }

                                if (!_procDevice.DioStates.D201_DI_PIO1_CS0) break;
                                if (!_procDevice.DioStates.D200_DI_PIO1_Valid) break;

                                if (_procDevice.DoUnloadLpm(LOADPORT_ID.LEFT) == _TRUE)
                                {
                                    _isN2LeftUse = false;
                                    _LeftFoupInfo.FoupStatus = Definitions.FOUP_STATUS.UNLOAD;
                                }

                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_U_REQ, AXT_BOOLEAN.TRUE);

                                WriteSeqMsg(LOADPORT_ID.LEFT, "PIO PUT CASSETTE START", MSG_TYPE.WORK);
                                LeftTimeReset();
                                NextLeftSeq();
                            }
                            break;

                        case 1612:
                            // Time out
                            if (LeftTimeOutCheck() > _machineConfig.OhtTp1Timeout)
                            {
                                LeftTimeReset();
                                strMsg = "PIO Put Cassette TP1 Time Out";
                                WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 191);
                                _procJobs._doAbortAutorunThr = true;
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (!_procDevice.DioStates.D204_DI_PIO1_TR_REQ) break;

                            _procDevice.Gem.CMSSetPIOSignalState("LP1", 7, 1);
                            _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_READY, AXT_BOOLEAN.TRUE);
                            LeftTimeReset();
                            NextLeftSeq();
                            break;

                        case 1613:
                            // Time out
                            if (LeftTimeOutCheck() > _machineConfig.OhtTp2Timeout)
                            {
                                LeftTimeReset();
                                strMsg = "PIO Put Cassette TP2 Time Out";
                                WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 192);
                                _procJobs._doAbortAutorunThr = true;
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (!_procDevice.DioStates.D205_DI_PIO1_Busy) break;
                            //if (!_procDevice.DioStates.D206_DI_PIO1_Compt) break;
                            if (_LeftLoadPort.IsFoupOn()) break;

                            _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_U_REQ, AXT_BOOLEAN.FALSE);
                            LeftTimeReset();
                            NextLeftSeq();
                            break;

                        case 1614:
                            // Time out
                            if (LeftTimeOutCheck() > _machineConfig.OhtTp3Timeout)
                            {
                                LeftTimeReset();
                                strMsg = "PIO Put Cassette TP3 Time Out";
                                WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 193);
                                _procJobs._doAbortAutorunThr = true;
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_procDevice.DioStates.D205_DI_PIO1_Busy) break;
                            if (_procDevice.DioStates.D204_DI_PIO1_TR_REQ) break;
                            if (!_procDevice.DioStates.D206_DI_PIO1_Compt) break;

                            _procDevice.Gem.CMSSetPIOSignalState("LP1", 7, 0);
                            _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_READY, AXT_BOOLEAN.FALSE);
                            _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_HO_AVAIABLE, AXT_BOOLEAN.FALSE);
                            LeftTimeReset();
                            NextLeftSeq();
                            break;

                        case 1615:
                            // Time out
                            if (LeftTimeOutCheck() > _machineConfig.OhtTp4Timeout)
                            {
                                LeftTimeReset();
                                strMsg = "PIO Put Cassette TP4 Time Out";
                                WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 194);
                                _procJobs._doAbortAutorunThr = true;
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_procDevice.DioStates.D200_DI_PIO1_Valid) break;
                            if (_procDevice.DioStates.D201_DI_PIO1_CS0) break;
                            if (_procDevice.DioStates.D206_DI_PIO1_Compt) break;

                            //Gem
                            if (_procMain.SystemOperatingState != SYSTEM_OPERATION.OFFLINE && _procMain.SystemFoupLoadStateLeft == SYSTEM_FOUP_LOAD.AUTORUN && !_procJobs.bGemPass)
                                _procDevice.Gem.SendS6F11_FOUP_REMOVED(LOADPORT_ID.LEFT, _LeftFoupInfo.FoupID);

                            WriteSeqMsg(LOADPORT_ID.LEFT, "PIO PUT CASSETTE FINISH", MSG_TYPE.WORK);
                            
                            LeftTimeReset();
                            NextLeftSeq(1651);
                            break;

                        //데이터 저장 / 클리어
                        case 1651:
                            _LeftFoupInfo = null;
                            if (_RightFoupInfo == null) _procMain._TowerState.Yellow_State = SYSTEM_STATE_YELLOW.FOUP_NO;

                            gridViewLeft = _procMain.FormJobs._frmJobsMain.GetGridViewObject(LOADPORT_ID.LEFT);
                            if (gridViewLeft.InvokeRequired)
                            {
                                gridViewLeft.Invoke(new System.Windows.Forms.MethodInvoker(() =>
                                {
                                    WinFormUtils.CreateMapGridCheck(gridViewLeft, MaxSlotCount, true);
                                }));
                            }

                            _procMain.FormJobs._frmJobsMain.SetNumRepeatLeft();
                            _procMain.FormJobs._frmJobsMain.SetLeftMeasureRecipe("");

                            //Gem
                            if (_procMain.SystemOperatingState != SYSTEM_OPERATION.OFFLINE && _procMain.SystemFoupLoadStateLeft == SYSTEM_FOUP_LOAD.AUTORUN && !_procJobs.bGemPass)
                                _procDevice.Gem.SendS6F11_FOUP_READY_TO_LOAD(LOADPORT_ID.LEFT);

                            NextLeftSeq();
                            break;

                        case 1652:
                            if (_nowRunPort == LOADPORT_ID.NONE)
                            {
                                _procMain.FormJobs._frmJobsMain.InitDataGrid();
                                _procMain.FormJobs._frmJobsMain.InitResultGrid();
                            }
                            _procMain.FormJobs._frmJobsMain.SetRfid(LOADPORT_ID.LEFT, "");
                            _procMain.FormJobs._frmJobsMain.SetLotId(LOADPORT_ID.LEFT, "");
                            NextLeftSeq((int)LOADPORT_SEQ.N501_RUN);
                            break;

                        ////////////////////////////////////////////////////////////////
                        //웨이퍼 보내기 동작
                        ////////////////////////////////////////////////////////////////
                        case (int)LOADPORT_SEQ.N1801_PUT_WAFER:
                            if (_procJobs._doAbortAutorunThr && !bLeftAborting)
                            {
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_procJobs.IsLoadedLeftModules() == _FALSE)
                            {
                                strMsg = "Is Not Loaded(1801)";
                                WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 143);
                                _procJobs._doAbortAutorunThr = true;
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            LeftTimeReset();
                            NextLeftSeq();
                            break;

                        case 1802:
                            if (_procJobs._doAbortAutorunThr && !bLeftAborting)
                            {
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (LeftTimeOutCheck() > TIMEOUT * 50)
                            {
                                LeftTimeReset();
                                strMsg = "Carrier Not Access";
                                WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 135);
                                _procJobs._doAbortAutorunThr = true;
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            {
                                if (_LeftFoupInfo.CarrierInfo.CarrierAccessingStatus != CARRIER_ACCESSING_STATUS.CARRIER_ACCESSING_INACCESS) break;
                            }

                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            {
                                //202312_kovis
                                if (_LeftFoupInfo.RunPJobID == null || _LeftFoupInfo.RunPJobID.Count == 0) break;
                            }

                            //if (!_procJobs.LeftFoupLoading)
                            //    NextLeftSeq((int)LOADPORT_SEQ.N1501_UNLOADING);

                            if (_nowRunPort != LOADPORT_ID.LEFT)
                            {
                                NextLeftSeq((int)LOADPORT_SEQ.N1401_DOORCLOSE);
                                break;
                            }
                            //if (_nowRunPort != LOADPORT_ID.LEFT) break;

                            _LeftlistCheckedSlots = _procMain.ProcJobs.GetListWaferCheckedFromGridView(LOADPORT_ID.LEFT);
                            NextLeftSeq();
                            break;

                        case 1803:
                            if (_procJobs._doAbortAutorunThr && !bLeftAborting)
                            {
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_currLeftSlot > MaxSlotCount || _currLeftSlot < DEF_MACHINE.LPM_MIN_SLOTS)
                            {
                                int waferCount = 0;

                                // Wafer가 Stage에 있으면
                                if (_ArmSeq._ArmUpWaferInfo != null && _ArmSeq._ArmUpWaferInfo.LoadportId == LOADPORT_ID.LEFT) waferCount++;
                                if (_ArmSeq._ArmDownWaferInfo != null && _ArmSeq._ArmDownWaferInfo.LoadportId == LOADPORT_ID.LEFT) waferCount++;
                                if (_MeasurementSeq._MeasurementWBS1_WaferInfo != null && _MeasurementSeq._MeasurementWBS1_WaferInfo.LoadportId == LOADPORT_ID.LEFT) waferCount++;
                                if (_MeasurementSeq._MeasurementWBS2_WaferInfo != null && _MeasurementSeq._MeasurementWBS2_WaferInfo.LoadportId == LOADPORT_ID.LEFT) waferCount++;
                                if (_MeasurementSeq._MeasurementMLC_WaferInfo != null && _MeasurementSeq._MeasurementMLC_WaferInfo.LoadportId == LOADPORT_ID.LEFT) waferCount++;

                                if (_machineConfig.CorrectionUse)
                                    _procDevice._MscRun = true;

                                if (waferCount > 0)
                                {
                                    if (_procJobs._doStopAutorunThr) _nextFoup = false;
                                    else if (_machineConfig.WaitNextFoup && _RightFoupInfo != null && _RightFoupInfo.MeasureOK == 0 && _procJobs.RightFoupLoading) _nextFoup = true;
                                    else _nextFoup = false;

                                    NextLeftSeq((int)LOADPORT_SEQ.N801_GET_WAFER);
                                }
                                else
                                {
                                    //_nowRunPort = LOADPORT_ID.NONE;

                                    _nextFoup = false;
                                    _LeftLastCheck = false;
                                    if (_machineConfig.MeasureRetryUse)
                                    {
                                        for (int i = 0; i < _LeftFoupInfo.WaferList.Length; i++)
                                        {
                                            if (_LeftFoupInfo.WaferList[i] == null) continue;
                                            if (_LeftFoupInfo.WaferList[i].MeasureOK == 2)
                                            {
                                                if (_LeftFoupInfo.RetryCount < _machineConfig.MeasureRetryCount)
                                                {
                                                    _LeftFoupInfo.MeasureOK = 2;
                                                    break;
                                                }
                                                else
                                                {
                                                    _LeftFoupInfo.MeasureOK = 3;
                                                    break;
                                                }
                                            }

                                            if (i == _LeftFoupInfo.WaferList.Length - 1)
                                                _LeftFoupInfo.MeasureOK = 1;
                                        }
                                    }
                                    else
                                        _LeftFoupInfo.MeasureOK = 1;

                                    if (_LeftFoupInfo.MeasureOK == 0) _LeftFoupInfo.MeasureOK = 1;

                                    NextLeftSeq((int)LOADPORT_SEQ.N501_RUN);
                                }
                                break;
                            }

                            if (!_LeftFoupInfo.WorkingStart)
                                SetStartLastWafer(LOADPORT_ID.LEFT, _LeftlistCheckedSlots);

                            if (_machineConfig.CorrectionUse && _LeftFirstCheck)
                            {
                                _procDevice._MscRun = true;
                                if (!_ArmSeq.bLpmGetStart)
                                    break;
                                _LeftFirstCheck = false;
                            }
                           
                            if (_procDevice.CheckPreGetWafer(ROBOT_STAGES_NAME.LOADPORT_LEFT, _currLeftSlot, false, _LeftFoupInfo, _LeftlistCheckedSlots) == _TRUE)
                            {
                                _LeftWaferInfo = _LeftFoupInfo.WaferList[_currLeftSlot - 1];

                                for (int i = 0; i < _LeftFoupInfo.PJobList.Count; i++)
                                {
                                    //202312_kovis
                                    //if (_LeftFoupInfo.RunPJobID == _LeftFoupInfo.PJobList[i].ID)
                                    //    _LeftWaferInfo.PJobInfo = _LeftFoupInfo.PJobList[i];

                                    //if (_LeftFoupInfo.RunPJobID[i] == _LeftFoupInfo.PJobList[i].ID)
                                    //{
                                        _LeftWaferInfo.PJobInfo = _LeftFoupInfo.PJobList[i];
                                        _LeftFoupInfo.MeasureRecipeName = _LeftFoupInfo.PJobList[i].RcpID;
                                   // }

                                    if (_LeftFoupInfo.PJobList[i].ID.Contains(_LeftWaferInfo.LotID)) break;
                                }

                                //202312_kovis
                                _LeftFoupInfo.MeasureRecipe = _procMain.ProcRecipe.GetMeasureRecipeModel(_LeftFoupInfo.MeasureRecipeName);
                              


                                _LeftFoupInfo.WaferList[_currLeftSlot - 1] = null;
                                _LeftWaferInfo.PosInfo = WAFER_POS_INFO.LOADPORT_LEFT;
                                _LeftWaferInfo.WaferStatus = SLOT_STATUS.WORKING;

                                if (_LeftWaferInfo.MeasureOK == 2)
                                {
                                    _LeftWaferInfo.WBS1_AlignOK = false;
                                    _LeftWaferInfo.WBS1_TimeOK = false;
                                    _LeftWaferInfo.WBS2_TimeOK = false;
                                    _LeftWaferInfo.MeasureOK = 0;
                                    _LeftWaferInfo.AlignSeqNum = 0;
                                    _LeftWaferInfo.LastWafer = false;
                                    _LeftWaferInfo.AlignRemainNum = _LeftWaferInfo.MeasureRecipe.Wbs1SeqNo + _LeftWaferInfo.MeasureRecipe.Wbs2SeqNo;

                                    for (int i = 0; i < _LeftFoupInfo.WaferList.Length; i++)
                                    {
                                        if (_LeftFoupInfo.WaferList[i] == null) continue;
                                        if (_LeftFoupInfo.WaferList[i].MeasureOK == 2)
                                        {
                                            _LeftWaferInfo.LastWafer = false;
                                            break;
                                        }
                                        else if (i == _LeftFoupInfo.WaferList.Length - 1)
                                        {
                                            _LeftWaferInfo.LastWafer = true;
                                            break;
                                        }
                                    }
                                }

                                _LeftLoadportCommunication = LOADPORT_LEFT_COMMUNICATION.LOADPORT_LEFT_PUT_READY;
                                NextLeftSeq(1811);
                            }
                            else
                                _currLeftSlot = GetNextSlot(LOADPORT_ID.LEFT, _currLeftSlot, _LeftFoupInfo);

                            break;

                        case 1811:
                            if (_procJobs._doAbortAutorunThr && !bLeftAborting)
                            {
                                _LeftLoadportCommunication = LOADPORT_LEFT_COMMUNICATION.LOADPORT_LEFT_NONE;
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }


                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                _procDevice.Gem.SendS6F11_WAFER_OUT_OF_FOUP(_LeftWaferInfo.LoadportId, _LeftWaferInfo.FoupID, _LeftWaferInfo.LotID, _LeftWaferInfo.WaferID, _LeftWaferInfo.SlotNum + 1);

                            if (!_LeftFoupInfo.WorkingStart)
                            {
                                _LeftFoupInfo.WorkingStart = true;
                                _procMain.FormJobs._frmJobsMain.SetLeftLoading("LEFT\nUNLOAD", false);

                                //Gem
                                if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                    _procDevice.Gem.SendS6F11_PROCESSING_START(LOADPORT_ID.LEFT, _LeftFoupInfo.FoupID, _LeftFoupInfo.LotID, _LeftFoupInfo.MeasureRecipe.RecipeName);
                            }

                            NextLeftSeq();
                            break;

                        case 1812:
                            if (_procJobs._doAbortAutorunThr && !bLeftAborting)
                            {
                                _LeftLoadportCommunication = LOADPORT_LEFT_COMMUNICATION.LOADPORT_LEFT_NONE;
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            var ArmInWafer = _procDevice.GetCurrentWaferPosRobot();
                            ArmUseState = _machineConfig.GetArmUseState();
                            if ((!ArmUseState[(int)ROBOT_ARM_ID.UP] || !ArmUseState[(int)ROBOT_ARM_ID.DOWN]) || (_ArmSeq._ArmUpWaferInfo != null && _ArmSeq._ArmDownWaferInfo != null))
                            {
                                if (!_ArmSeq.CommunicationInterlock && (_ArmSeq._RunArm == ROBOT_ARM_ID.UP ? _ArmSeq.UpMeasureCheck() : _ArmSeq.DownMeasureCheck()))
                                {
                                    /*wbs1 lmc 타임체크 우선순위 추가*/
                                    _LeftWaferInfo.WaferStatus = SLOT_STATUS.IN_WAFER;
                                    _LeftFoupInfo.WaferList[_currLeftSlot - 1] = _LeftWaferInfo;
                                    _LeftWaferInfo = null;
                                    NextLeftSeq((int)LOADPORT_SEQ.N801_GET_WAFER);
                                    break;
                                }
                            }
                            else
                            {
                                if (_ArmSeq.CommunicationInterlock && _ArmSeq._ArmCommunication >= ARM_COMMUNICATION.ARM1_GET_MEASUREMENT_WBS1_READY) break;
                                else if (!_ArmSeq.CommunicationInterlock && _ArmSeq.DownMeasureCheck())
                                {
                                    /*wbs1 lmc 타임체크 우선순위 추가*/
                                    _LeftWaferInfo.WaferStatus = SLOT_STATUS.IN_WAFER;
                                    _LeftFoupInfo.WaferList[_currLeftSlot - 1] = _LeftWaferInfo;
                                    _LeftWaferInfo = null;
                                    NextLeftSeq((int)LOADPORT_SEQ.N801_GET_WAFER);
                                    break;
                                }
                            }

                            if (_ArmSeq._RunArm != ROBOT_ARM_ID.UP && _ArmSeq._RunArm != ROBOT_ARM_ID.DOWN) break;

                            if ((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM1_GET_LEFT_LOADPORT_READY) ||
                                (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM2_GET_LEFT_LOADPORT_READY))
                                break;

                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                _procDevice.Gem.SendS6F11_WAFER_PROCESS_START(_LeftWaferInfo.LoadportId, _LeftWaferInfo.FoupID, _LeftWaferInfo.LotID, _LeftWaferInfo.WaferID, _LeftWaferInfo.SlotNum + 1);

                            WriteSeqMsg(LOADPORT_ID.LEFT, "LP1 TO ARM PUT WAFER START" + _procJobs.WaferInfo(_LeftWaferInfo), MSG_TYPE.WORK);
                            _LeftWaferInfo.Time.ARM_LpmToRobot_Move_StartTime = DateTime.Now.ToString("yyyyMMddHHmmssff");

                            NextLeftSeq();
                            break;

                        case 1813:
                            if (_procJobs._doAbortAutorunThr && !bLeftAborting && (_ArmSeq.bAborting || _ArmSeq._currArmSeq == 0))
                            {
                                _LeftLoadportCommunication = LOADPORT_LEFT_COMMUNICATION.LOADPORT_LEFT_NONE;
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }
                            if ((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM1_GET_LEFT_LOADPORT_FINISH) ||
                                (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM2_GET_LEFT_LOADPORT_FINISH))
                                break;

                            _LeftLoadportCommunication = LOADPORT_LEFT_COMMUNICATION.LOADPORT_LEFT_PUT_FINISH;
                            _LeftWaferInfo.Time.ARM_LpmToRobot_Move_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");

                            gridViewLeft = _procMain.FormJobs._frmJobsMain.GetGridViewObject(LOADPORT_ID.LEFT);
                            if (gridViewLeft.InvokeRequired)
                            {
                                gridViewLeft.Invoke(new System.Windows.Forms.MethodInvoker(() =>
                                {
                                    WinFormUtils.ReDrawAutoMapData(gridViewLeft, _currLeftSlot, _LeftWaferInfo);
                                }));
                            }

                            _LeftFoupInfo.Mapdata[_currLeftSlot - 1] = SLOT_STATUS.WORKING;

                            //202312_kovis
                            if (_LeftFoupInfo.PJobList.Count > 1)
                            {
                                _procMain.FormJobs._frmJobsMain.Invoke(new System.Windows.Forms.MethodInvoker(() =>
                                {
                                    _procMain.FormJobs._frmJobsMain.SetLeftMeasureRecipe(_LeftFoupInfo.MeasureRecipeName);
                                }));

                                _procMain.FormJobs._frmJobsMain.SetLotId(LOADPORT_ID.LEFT, _LeftWaferInfo.LotID);
                            }

                           

                            if (_ArmSeq._RunArm == ROBOT_ARM_ID.UP)
                            {
                                //Wafer Info
                                _ArmSeq._ArmUpWaferInfo = _LeftWaferInfo;
                                _ArmSeq._ArmUpWaferInfo.PosInfo = WAFER_POS_INFO.ARM_UP;
                                _LeftWaferInfo = null;
                            }
                            else
                            {
                                //Wafer Info
                                _ArmSeq._ArmDownWaferInfo = _LeftWaferInfo;
                                _ArmSeq._ArmDownWaferInfo.PosInfo = WAFER_POS_INFO.ARM_DOWN;
                                _LeftWaferInfo = null;
                            }

                            NextLeftSeq();
                            break;

                        case 1814:
                            if (_procJobs._doAbortAutorunThr && !bLeftAborting)
                            {
                                _LeftLoadportCommunication = LOADPORT_LEFT_COMMUNICATION.LOADPORT_LEFT_NONE;
                                NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM_NONE) break;
                            if (_ArmSeq.CommunicationInterlock) break;

                            _LeftLoadportCommunication = LOADPORT_LEFT_COMMUNICATION.LOADPORT_LEFT_NONE;
                            WriteSeqMsg(LOADPORT_ID.LEFT, "LP1 TO ARM PUT WAFER FINISH" + _procJobs.WaferInfo(_ArmSeq._RunArm == ROBOT_ARM_ID.UP ? _ArmSeq._ArmUpWaferInfo : _ArmSeq._ArmDownWaferInfo), MSG_TYPE.WORK);

                            

                            if (_machineConfig.MeasureBase  == MEASUREMENT_BASE.SLOT_BASE)
                                NextLeftSeq((int)LOADPORT_SEQ.N1401_DOORCLOSE);
                            else
                                NextLeftSeq((int)LOADPORT_SEQ.N501_RUN);
                            break;
                    }

                    Thread.Sleep(10);

                    if (_procMain.IsShuttingDownProg)
                    {
                        if (_LeftFoupInfo != null && _LeftFoupInfo.FoupStatus != Definitions.FOUP_STATUS.UNLOAD)
                        {
                            if (_procDevice.DoUnloadLpm(LOADPORT_ID.LEFT) == _TRUE)
                                _LeftFoupInfo.FoupStatus = Definitions.FOUP_STATUS.UNLOAD;
                        }
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                string strMsg = string.Format("Sequence Error({0})" + ex.ToString(), _currLeftSeq);
                WriteSeqMsg(LOADPORT_ID.LEFT, strMsg, MSG_TYPE.ERROR);
                _procMain.SendGemError("[Left Loadport] " + strMsg, 199);
            }
        }

        public void RightThreadSeq()
        {
            try
            {
                string strMsg = string.Empty;

                while (true)
                {
                    if (_procDevice.runInitializing) continue;
                    if (!_procDevice.CheckIsInitialized() && !bRightAborting)
                    {
                        strMsg = "EFEM Is Not Initialized.";
                        WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                        _procMain.SendGemError("[Right Loadport] " + strMsg, 205);
                        if (!bRightAborting) bRightAborting = true;
                        if (!_procJobs._doAbortAutorunThr) _procJobs._doAbortAutorunThr = true;
                        NextRightSeq((int)LOADPORT_SEQ.N000_END);
                    }

                    _procDevice.DoN2PurgeRight();

                    switch (_currRightSeq)
                    {
                        case (int)LOADPORT_SEQ.N000_END:
                            if (_RightFoupInfo != null && (_RightFoupInfo.FoupStatus == Definitions.FOUP_STATUS.LOAD_CLAMP ||
                                                           _RightFoupInfo.FoupStatus == Definitions.FOUP_STATUS.LOAD_FAILED ||
                                                           _RightFoupInfo.FoupStatus == Definitions.FOUP_STATUS.UNLOAD_CLAMP ||
                                                           _RightFoupInfo.FoupStatus == Definitions.FOUP_STATUS.RFID_READ))
                            {
                                if (_procDevice.DoUnloadLpm(LOADPORT_ID.RIGHT) == _TRUE)
                                    _RightFoupInfo.FoupStatus = Definitions.FOUP_STATUS.UNLOAD;

                                //끄기
                                _machineConfig = _procMain.ProcSetup.GetMachineConfig();

                                if (_machineConfig.IonUse)
                                {
                                    if (_procMain.ProcDevice.DioStates.D307_DI_IONIZER1_ALARM)
                                    {
                                        strMsg = "Check The Ionizer1 Alarm";
                                        WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                        _procMain.SendGemError("[Right Loadport] " + strMsg, 856);
                                        //_procJobs._doAbortAutorunThr = true;
                                        //NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                        break;
                                    }

                                    if (_procMain.ProcDevice.DioStates.D309_DI_IONIZER2_ALARM)
                                    {
                                        strMsg = "Check The Ionizer2 Alarm";
                                        WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                        _procMain.SendGemError("[Right Loadport] " + strMsg, 857);
                                        //_procJobs._doAbortAutorunThr = true;
                                        //NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                        break;
                                    }
                                    
                                    _procDevice.IonizerOn(AXT_BOOLEAN.FALSE);
                                    Thread.Sleep(100);

                                    _procMain.ProcDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_3.DO_IONIZER1_REMOTE, AXT_BOOLEAN.TRUE);
                                    Thread.Sleep(500);
                                    //if (_procMain.ProcDevice.DioStates.D306_DI_IONIZER1_RUN_STATE)
                                    //{
                                    //    strMsg = "Check The Ionizer1 Stop State";
                                    //    WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                    //    _procMain.SendGemError("[Right Loadport] " + strMsg, 860);
                                    //    //_procJobs._doAbortAutorunThr = true;
                                    //    //NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    //    break;
                                    //}
                                    
                                    _procMain.ProcDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_3.DO_IONIZER2_REMOTE, AXT_BOOLEAN.TRUE);
                                    Thread.Sleep(500);
                                    //if (_procMain.ProcDevice.DioStates.D308_DI_IONIZER2_RUN_STATE)
                                    //{
                                    //    strMsg = "Check The Ionizer2 Stop State";
                                    //    WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                    //    _procMain.SendGemError("[Right Loadport] " + strMsg, 861);
                                    //    //_procJobs._doAbortAutorunThr = true;
                                    //    //NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    //    break;
                                    //}
                                }

                                _procMain._TowerState.Green_State = SYSTEM_STATE_GREEN.STOP;
                            }
                            break;

                        case 1:
                            NextRightSeq((int)LOADPORT_SEQ.N000_END);
                            break;

                        case (int)LOADPORT_SEQ.N201_PAUSE:
                            break;

                        ////////////////////////////////////////////////////////////////
                        //STOP 동작
                        ////////////////////////////////////////////////////////////////
                        case (int)LOADPORT_SEQ.N301_STOP:
                            WriteSeqMsg(LOADPORT_ID.RIGHT, "STOP SEQUENCE START", MSG_TYPE.WORK);
                            if (_procMain._TowerState.Main_State != SYSTEM_STATE_MAIN.PRE_STOP) _procMain._TowerState.Main_State = SYSTEM_STATE_MAIN.PRE_STOP;
                            if (!bRightAborting)  bRightAborting = true;
                            else
                            {
                                strMsg = "Stop Sequence Error";
                                WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 201);
                                _procJobs._doAbortAutorunThr = true;
                                NextRightSeq((int)LOADPORT_SEQ.N000_END);
                                break;
                            }
                            NextRightSeq();
                            break;

                        case 302:
                            if (_procDevice.IsError)
                            {
                                _isN2RightUse = false;
                                bRightAborting = false;
                                if (_RightFoupInfo != null) _RightFoupInfo.WorkingStart = false;
                                if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE || _procJobs.bGemPass)
                                    _procMain.FormJobs._frmJobsMain.GrpAutorunActions(true);
                                strMsg = "Stop Sequence Device Error";
                                WriteSeqMsg(LOADPORT_ID.RIGHT, _procDevice.ErrorDescription, MSG_TYPE.ERROR, _currRightSeq);
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 202);
                                WriteSeqMsg(LOADPORT_ID.RIGHT, "STOP SEQUENCE FINISH", MSG_TYPE.WORK);
                                NextRightSeq((int)LOADPORT_SEQ.N000_END);
                                break;
                            }

                            if (_procJobs.IsLoadedRightModules() == _TRUE)
                            {
                                if ((_ArmSeq._ArmUpWaferInfo != null && _ArmSeq._ArmUpWaferInfo.LoadportId == LOADPORT_ID.RIGHT) ||
                                    (_ArmSeq._ArmDownWaferInfo != null && _ArmSeq._ArmDownWaferInfo.LoadportId == LOADPORT_ID.RIGHT) ||
                                    (_MeasurementSeq._MeasurementWBS1_WaferInfo != null && _MeasurementSeq._MeasurementWBS1_WaferInfo.LoadportId == LOADPORT_ID.RIGHT) ||
                                    (_MeasurementSeq._MeasurementWBS2_WaferInfo != null && _MeasurementSeq._MeasurementWBS2_WaferInfo.LoadportId == LOADPORT_ID.RIGHT) ||
                                    (_MeasurementSeq._MeasurementMLC_WaferInfo != null && _MeasurementSeq._MeasurementMLC_WaferInfo.LoadportId == LOADPORT_ID.RIGHT))
                                    NextRightSeq((int)LOADPORT_SEQ.N801_GET_WAFER);
                                else if (_ArmSeq.bAborting == false && _ArmSeq._currArmSeq != 0)
                                    break;
                                else
                                    NextRightSeq((int)LOADPORT_SEQ.N1501_UNLOADING);
                            }
                            else
                            {
                                if ((_RightFoupInfo != null && _nowRunPort == LOADPORT_ID.RIGHT) && (_ArmSeq._ArmUpWaferInfo != null || _ArmSeq._ArmDownWaferInfo != null || _MeasurementSeq._MeasurementWBS1_WaferInfo != null || _MeasurementSeq._MeasurementWBS2_WaferInfo != null || _MeasurementSeq._MeasurementMLC_WaferInfo != null))
                                    NextRightSeq((int)LOADPORT_SEQ.N701_LOADING);
                                else if (_ArmSeq._currArmSeq != (int)ARM_SEQ.N000_END)
                                    break;
                                else
                                    NextRightSeq();
                            }
                            break;

                        case 303:
                            if (_procJobs.RightFoupLoading)
                            {
                                _procJobs.RightFoupLoading = false;
                                if (_procDevice.GetRightLoadportStates() != LOADPORT_POS_STATES.UNLOADED)
                                {
                                    _procJobs.SetLoadedLpms(LOADPORT_ID.RIGHT, false);
                                    if (_procMain.ProcDevice.DoUnloadLpm(LOADPORT_ID.RIGHT) == _FALSE)
                                    {
                                        strMsg = "Stop Sequence Unloading Fail";
                                        _procJobs.SetLoadedLpms(LOADPORT_ID.RIGHT, false);
                                        WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                        _procMain.SendGemError("[Right Loadport] " + strMsg, 203);
                                    }
                                }

                                _procMain.FormJobs._frmJobsMain.SetRightLoading("RIGHT\nLOAD", true);
                            }
                            bRightAborting = false;
                            if (_RightFoupInfo != null) _RightFoupInfo.WorkingStart = false;
                            if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE || _procJobs.bGemPass)
                                _procMain.FormJobs._frmJobsMain.GrpAutorunActions(true);

                            if (_RightFoupInfo != null && _currLeftSeq == (int)LOADPORT_SEQ.N000_END)
                            {
                                _procDevice.Gem.PJDelAllJobInfo();
                                _procDevice.Gem.CJDelAllJobInfo();
                                _procDevice.Gem.CMSDeleteAllCarrierInfo();
                                _procDevice.Gem.STSDeleteAllSubstrateInfo();
                                _procDevice.Gem.SendS6F11_EQUIPMENT_PROCESS_STATE_CHANGED_INIT_TO_IDLE();
                            }

                            _procMain.FormJobs._frmJobsMain.SetRightLoading("RIGHT\nLOAD", true);
                            WriteSeqMsg(LOADPORT_ID.RIGHT, "STOP SEQUENCE FINISH", MSG_TYPE.WORK);
                            NextRightSeq((int)LOADPORT_SEQ.N000_END);
                            break;

                        ////////////////////////////////////////////////////////////////
                        //RUN 동작(조건대기)
                        ////////////////////////////////////////////////////////////////
                        case (int)LOADPORT_SEQ.N501_RUN:
                            if (_procJobs._doAbortAutorunThr && !bRightAborting)
                            {
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            NextRightSeq();
                            break;

                        case 502:
                            NextRightSeq(511);
                            break;

                        case 511:
                            if (_procJobs._doAbortAutorunThr && !bRightAborting)
                            {
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }
                            NextRightSeq();
                            break;

                        case 512:
                            //Right LoadPort 상태체크
                            if (((_procJobs.bDryRun && _procJobs.RightFoupOn) || _RightLoadPort.IsFoupOn()) && _RightFoupInfo == null && !_RightInFoupCheck)
                                _RightInFoupCheck = true;
                            if (_RightFoupInfo == null)
                                NextRightSeq((int)LOADPORT_SEQ.N601_GET_CASSETTE_PIO);
                            else if (_RightFoupInfo != null && _RightFoupInfo.FoupStatus == Definitions.FOUP_STATUS.INPUT && _RightFoupInfo.MeasureOK == 0)
                                NextRightSeq((int)LOADPORT_SEQ.N621_FOUP_CLAMP);
                            else if (_RightFoupInfo != null && _RightFoupInfo.FoupStatus == Definitions.FOUP_STATUS.LOAD_CLAMP && _RightFoupInfo.MeasureOK == 0)
                                NextRightSeq((int)LOADPORT_SEQ.N651_RFID_READ);                    
                            else if (_procJobs.RightFoupLoading && (_RightFoupInfo != null && _RightFoupInfo.FoupStatus == Definitions.FOUP_STATUS.RFID_READ && _RightFoupInfo.MeasureOK == 0) && ((_procJobs.bDryRun && _procJobs.RightFoupOn) || _RightLoadPort.IsFoupOn()) && _procJobs.IsLoadedRightModules() == _FALSE)
                                NextRightSeq((int)LOADPORT_SEQ.N701_LOADING);
                            else if (_procMain.ProcJobs.IsRunningAutorun() == _TRUE && _procJobs.IsLoadedRightModules() == _TRUE && _RightFoupInfo.MeasureOK == 0 && _RightFoupInfo.FoupStatus != Definitions.FOUP_STATUS.LOAD_FAILED)
                                NextRightSeq((int)LOADPORT_SEQ.N1801_PUT_WAFER);
                            else if (_procMain.ProcJobs.IsRunningAutorun() == _TRUE && !_ArmSeq.CommunicationInterlock && _procJobs.IsLoadedRightModules() == _TRUE &&
                                    ((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmUpWaferInfo != null && _ArmSeq._ArmUpWaferInfo.MeasureOK > 0) ||
                                     (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmDownWaferInfo != null && _ArmSeq._ArmDownWaferInfo.MeasureOK > 0)))
                                NextRightSeq((int)LOADPORT_SEQ.N801_GET_WAFER);
                            else if (_procJobs.IsLoadedRightModules() == _TRUE && ((_procMain.ProcJobs.IsRunningAutorun() == _FALSE && !_procJobs.RightFoupLoading) ||
                                                                                   (_procMain.ProcJobs.IsRunningAutorun() == _TRUE && ((_procJobs.bDryRun && _procJobs.RightFoupOn) || 
                                                                                   _RightLoadPort.IsFoupOn()) && (_RightFoupInfo.MeasureOK == 1 || _RightFoupInfo.MeasureOK == 3)) ||
                                                                                   (!_procJobs.RightFoupLoading && _nowRunPort != LOADPORT_ID.RIGHT) ||
                                                                                   (((_procJobs.bDryRun && _procJobs.RightFoupOn) || _RightLoadPort.IsFoupOn()) && 
                                                                                   _RightFoupInfo.FoupStatus == Definitions.FOUP_STATUS.LOAD_FAILED)))
                                NextRightSeq((int)LOADPORT_SEQ.N1501_UNLOADING);
                            else if ((_RightLoadPort.IsFoupOn() || (_procJobs.bDryRun && _procJobs.RightFoupOn)) &&
                                     (_procJobs.IsLoadedRightModules() == _FALSE && (_RightFoupInfo.FoupStatus == Definitions.FOUP_STATUS.UNLOAD || _RightFoupInfo.FoupStatus == Definitions.FOUP_STATUS.UNLOAD_CLAMP || _RightFoupInfo.FoupStatus == Definitions.FOUP_STATUS.RFID_READ_FAILED || _RightFoupInfo.FoupStatus == Definitions.FOUP_STATUS.LOAD_FAILED)) &&
                                     ((_RightFoupInfo != null && ((_RightFoupInfo.MeasureOK == 1 || _RightFoupInfo.MeasureOK == 3) || _RightFoupInfo.FoupStatus == Definitions.FOUP_STATUS.RFID_READ_FAILED || _RightFoupInfo.FoupStatus == Definitions.FOUP_STATUS.LOAD_FAILED)) || (_RightFoupInfo != null && _nowRunPort == LOADPORT_ID.NONE)))
                                NextRightSeq((int)LOADPORT_SEQ.N1601_PUT_CASSETTE_PIO);
                            else if (_RightFoupInfo != null && ((!_procJobs.bDryRun && !_RightLoadPort.IsFoupOn()) || (_procJobs.bDryRun && !_procJobs.RightFoupOn)))
                                NextRightSeq((int)LOADPORT_SEQ.N1601_PUT_CASSETTE_PIO);
                            else if (_RightFoupInfo.MeasureOK == 2)
                                NextRightSeq((int)LOADPORT_SEQ.N1401_DOORCLOSE);
                            else
                                NextRightSeq((int)LOADPORT_SEQ.N501_RUN);
                            break;

                        ////////////////////////////////////////////////////////////////
                        //카세트 받기 동작(PIO & 유저)
                        ////////////////////////////////////////////////////////////////
                        case (int)LOADPORT_SEQ.N601_GET_CASSETTE_PIO:
                            if (_procJobs._doAbortAutorunThr && !bRightAborting)
                            {
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            NextRightSeq();
                            break;

                        case 602:
                            if (_procJobs._doAbortAutorunThr && !bRightAborting)
                            {
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }
                            if (_procMain.SystemFoupLoadStateRight == SYSTEM_FOUP_LOAD.AUTORUN)
                            {
                                //Gem
                                if (_procMain.SystemOperatingState != SYSTEM_OPERATION.OFFLINE && _procMain.SystemFoupLoadStateRight == SYSTEM_FOUP_LOAD.AUTORUN && !_procJobs.bGemPass)
                                    _procDevice.Gem.SendS6F11_FOUP_READY_TO_LOAD(LOADPORT_ID.RIGHT);

                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_HO_AVAIABLE, AXT_BOOLEAN.TRUE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_ES, AXT_BOOLEAN.TRUE);
                                //_procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_2.DO_PIO2_GO_SIGNAL,       AXT_BOOLEAN.TRUE);

                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_L_REQ, AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_U_REQ, AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_VA, AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_READY, AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_VS_0, AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_VS_1, AXT_BOOLEAN.FALSE);
                            }
                            else
                            {
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_HO_AVAIABLE, AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_ES, AXT_BOOLEAN.TRUE);
                                //_procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_2.DO_PIO2_GO_SIGNAL,       AXT_BOOLEAN.FALSE);

                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_L_REQ, AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_U_REQ, AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_VA, AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_READY, AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_VS_0, AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_VS_1, AXT_BOOLEAN.FALSE);
                            }
                            if (_procMain.SystemOperatingState != SYSTEM_OPERATION.OFFLINE && !_procJobs.bGemPass)
                                _procDevice.Gem.SendS6F11_FOUP_READY_TO_LOAD(LOADPORT_ID.RIGHT);

                            RightTimeReset();
                            NextRightSeq(611);
                            break;

                        ////////////////////////////////////////////////////////////////////
                        case 611:   // Get PIO 통신
                            if (_procJobs._doAbortAutorunThr && !bRightAborting)
                            {
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            var outputStatusHo = AXT_BOOLEAN.FALSE;

                            _procDevice.DioMapCtrl.ReadOutBit(DIO_OUTPUT_B1_4.DO_PIO2_HO_AVAIABLE, ref outputStatusHo);
                            if ((outputStatusHo == AXT_BOOLEAN.FALSE && _procMain.SystemFoupLoadStateRight == SYSTEM_FOUP_LOAD.AUTORUN) ||
                                (outputStatusHo == AXT_BOOLEAN.TRUE && _procMain.SystemFoupLoadStateRight == SYSTEM_FOUP_LOAD.MANUAL))
                                NextRightSeq((int)LOADPORT_SEQ.N601_GET_CASSETTE_PIO);

                            if (_procMain.SystemFoupLoadStateRight == SYSTEM_FOUP_LOAD.MANUAL)
                            {
                                if (_RightLoadPort.IsFoupOn() || (_procJobs.bDryRun && _procJobs.RightFoupOn))   // 자제 감지
                                {
                                    _procDevice.Gem.CMSSetPIOSignalState("LP2", 7, 1);
                                    NextRightSeq(616);
                                }
                                else
                                {
                                    if (RightTimeOutCheck() > TIMEOUT * 2)
                                    {
                                        _procDevice.Gem.SendS6F11_FOUP_READY_TO_LOAD(LOADPORT_ID.RIGHT);
                                        RightTimeReset();
                                        break;
                                    }
                                }
                                break;
                            }
                            else if(_procMain.SystemFoupLoadStateRight == SYSTEM_FOUP_LOAD.AUTORUN)
                            {
                                if (_RightLoadPort.IsFoupOn() || (_procJobs.bDryRun && _procJobs.RightFoupOn))   // 자제 감지
                                {
                                    _procDevice.Gem.CMSSetPIOSignalState("LP2", 7, 1);
                                    NextRightSeq(616);
                                    break;
                                }
                                //Gem
                                if (_procMain.SystemOperatingState != SYSTEM_OPERATION.OFFLINE && _procMain.SystemFoupLoadStateRight == SYSTEM_FOUP_LOAD.AUTORUN && !_procJobs.bGemPass)
                                {
                                    if (RightTimeOutCheck() > TIMEOUT * 2)
                                    {
                                        _procDevice.Gem.SendS6F11_FOUP_READY_TO_LOAD(LOADPORT_ID.RIGHT);
                                        RightTimeReset();
                                        break;
                                    }
                                }

                                if (!_procDevice.DioStates.D209_DI_PIO2_CS0) break;
                                if (!_procDevice.DioStates.D208_DI_PIO2_Valid) break;

                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_L_REQ, AXT_BOOLEAN.TRUE);

                                WriteSeqMsg(LOADPORT_ID.RIGHT, "PIO GET CASSETTE START", MSG_TYPE.WORK);
                                _procJobs.Right_PIOAndClamp_StartTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                                RightTimeReset();
                                NextRightSeq();
                            }
                            
                            break;

                        case 612:   // PIO Start
                                    // Time out
                            if (RightTimeOutCheck() > _machineConfig.OhtTp1Timeout)
                            {
                                RightTimeReset();
                                strMsg = "PIO Get Cassette TP1 Time Out";
                                WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 211);
                                _procJobs._doAbortAutorunThr = true;
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (!_procDevice.DioStates.D212_DI_PIO2_TR_REQ) break;

                            _procDevice.Gem.CMSSetPIOSignalState("LP2", 7, 1);
                            _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_READY, AXT_BOOLEAN.TRUE);
                            RightTimeReset();
                            NextRightSeq();
                            break;

                        case 613:
                            // Time out
                            if (RightTimeOutCheck() > _machineConfig.OhtTp2Timeout)
                            {
                                RightTimeReset();
                                strMsg = "PIO Get Cassette TP2 Time Out";
                                WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 212);
                                _procJobs._doAbortAutorunThr = true;
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (!_procDevice.DioStates.D213_DI_PIO2_Busy) break;
                            //if (!_procDevice.DioStates.D214_DI_PIO2_Compt) break;
                            if (!_RightLoadPort.IsFoupOn()) break;

                            _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_L_REQ, AXT_BOOLEAN.FALSE);

                            RightTimeReset();
                            NextRightSeq();
                            break;

                        case 614:
                            // Time out
                            if (RightTimeOutCheck() > _machineConfig.OhtTp3Timeout)
                            {
                                RightTimeReset();
                                strMsg = "PIO Get Cassette TP3 Time Out";
                                WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 213);
                                _procJobs._doAbortAutorunThr = true;
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_procDevice.DioStates.D213_DI_PIO2_Busy) break;
                            if (_procDevice.DioStates.D212_DI_PIO2_TR_REQ) break;
                            if (!_procDevice.DioStates.D214_DI_PIO2_Compt) break;

                            _procDevice.Gem.CMSSetPIOSignalState("LP2", 7, 0);
                            _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_READY, AXT_BOOLEAN.FALSE);
                            _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_HO_AVAIABLE, AXT_BOOLEAN.FALSE);
                            RightTimeReset();
                            NextRightSeq();
                            break;

                        case 615:
                            // Time out
                            if (RightTimeOutCheck() > _machineConfig.OhtTp4Timeout)
                            {
                                RightTimeReset();
                                strMsg = "PIO Get Cassette TP4 Time Out";
                                WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 214);
                                _procJobs._doAbortAutorunThr = true;
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_procDevice.DioStates.D208_DI_PIO2_Valid) break;
                            if (_procDevice.DioStates.D209_DI_PIO2_CS0) break;
                            if (_procDevice.DioStates.D214_DI_PIO2_Compt) break;

                            WriteSeqMsg(LOADPORT_ID.RIGHT, "PIO GET CASSETTE FINISH", MSG_TYPE.WORK);
                            RightTimeReset();
                            NextRightSeq();
                            break;
                             
                        case 616:
                            _RightFoupInfo = new FoupInfo();
                            _procMain._TowerState.Yellow_State = SYSTEM_STATE_YELLOW.FOUP_IN;

                            var gridViewRight = _procMain.FormJobs._frmJobsMain.GetGridViewObject(LOADPORT_ID.RIGHT);
                            if (gridViewRight.InvokeRequired)
                            {
                                gridViewRight.Invoke(new System.Windows.Forms.MethodInvoker(() =>
                                {
                                    WinFormUtils.CreateMapGridCheck(gridViewRight, MaxSlotCount, true);
                                }));
                            }
                            RightTimeReset();
                            NextRightSeq();
                            break;

                        case 617:
                            if (GemCarrierWait) break;

                            //Gem
                            if (_procMain.SystemOperatingState != SYSTEM_OPERATION.OFFLINE && _procMain.SystemFoupLoadStateRight == SYSTEM_FOUP_LOAD.AUTORUN && !_procJobs.bGemPass)
                            {
                                _procDevice.Gem.SendS6F11_FOUP_ARRIVED(LOADPORT_ID.RIGHT);
                                _procDevice.Gem.CMSSetCarrierOnOff("LP2", 1);
                            }

                            _RightFoupInfo.FoupStatus = Definitions.FOUP_STATUS.INPUT;
                            RightTimeReset();
                            NextRightSeq((int)LOADPORT_SEQ.N501_RUN);
                            break;

                        ////////////////////////////////////////////////////////////////
                        //FOUP CLAMP
                        ////////////////////////////////////////////////////////////////
                        case (int)LOADPORT_SEQ.N621_FOUP_CLAMP:
                            if (_procJobs._doAbortAutorunThr && !bRightAborting)
                            {
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (!_RightLoadPort.IsFoupOn() && (_procJobs.bDryRun && !_procJobs.RightFoupOn))   // 자제 미감지
                            {
                                NextRightSeq((int)LOADPORT_SEQ.N601_GET_CASSETTE_PIO);
                                break;
                            }

                            if ((_procMain.SystemOperatingState == SYSTEM_OPERATION.LOCAL && _procMain.SystemFoupLoadStateRight == SYSTEM_FOUP_LOAD.MANUAL) || _procMain.SystemOperatingState == SYSTEM_OPERATION.OFFLINE)
                            {
                                NextRightSeq(623);
                                break;
                            }

                            WriteSeqMsg(LOADPORT_ID.RIGHT, "FOUP CLAMP START", MSG_TYPE.WORK);

                            RightTimeReset();
                            NextRightSeq();
                            break;

                        case 622:
                            if (_procDevice.DoClampCloseLpm(LOADPORT_ID.RIGHT) == _FALSE)
                            {
                                RightTimeReset();
                                strMsg = "Clamp Close Fail(622)";
                                WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 221);
                                _procJobs._doAbortAutorunThr = true;
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            _procDevice.Gem.CMSSetPresenceSensor("LP2", 1);
                            WriteSeqMsg(LOADPORT_ID.RIGHT, "FOUP CLAMP FINISH", MSG_TYPE.WORK);
                            NextRightSeq();
                            break;

                        case 623:
                            _RightFoupInfo.FoupStatus = Definitions.FOUP_STATUS.LOAD_CLAMP;
                            NextRightSeq((int)LOADPORT_SEQ.N501_RUN);
                            break;

                        ////////////////////////////////////////////////////////////////
                        //RFID 읽기
                        ////////////////////////////////////////////////////////////////
                        case (int)LOADPORT_SEQ.N651_RFID_READ:
                            if (_procJobs._doAbortAutorunThr && !bRightAborting)
                            {
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }
                            
                            WriteSeqMsg(LOADPORT_ID.RIGHT, "RFID READ START", MSG_TYPE.WORK);
                            RightTimeReset();
                            NextRightSeq();
                            break;

                        case 652:
                            if (_procJobs._doAbortAutorunThr && !bRightAborting)
                            {
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (RightTimeOutCheck() > TIMEOUT)
                            {
                                RightTimeReset();
                                strMsg = "RFID Read Sequence Time Out";
                                WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 223);
                                _procJobs._doAbortAutorunThr = true;
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            var strRFIDData = string.Empty;

                            if (_procJobs.bDryRun)
                            {
                                strRFIDData = "CARRIER02";
                                _RightFoupInfo.FoupID = strRFIDData;

                                _procMain.FormJobs._frmJobsMain.SetRfid(LOADPORT_ID.RIGHT, strRFIDData);
                                WriteSeqMsg(LOADPORT_ID.RIGHT, "RFID READ : " + strRFIDData, MSG_TYPE.WORK);

                                //Gem
                                _procDevice.Gem.SendS6F11_FOUP_ID_READ(LOADPORT_ID.RIGHT, strRFIDData);
                                //yuntest RFID
                                Thread.Sleep(1500);

                                if (_procMain.SystemOperatingState == SYSTEM_OPERATION.LOCAL && !_procJobs.bGemPass)
                                {
                                    _procDevice.Gem.SendS6F11_FOUP_ID_VERIFIED(LOADPORT_ID.RIGHT, strRFIDData);
                                }

                                WriteSeqMsg(LOADPORT_ID.RIGHT, "RFID READ FINISH", MSG_TYPE.WORK);
                                dtRfidRightReadStartTime = DateTime.Now;
                                RightTimeReset();
                                NextRightSeq();
                            }
                            else
                            {
                                if (_procDevice.ReadRfidInfo(LOADPORT_ID.RIGHT, ref strRFIDData) == _TRUE)
                                {
                                    if (_procJobs.bDryRun) strRFIDData = "CARRIER02";
                                    _RightFoupInfo.FoupID = strRFIDData;

                                    _procMain.FormJobs._frmJobsMain.SetRfid(LOADPORT_ID.RIGHT, strRFIDData);
                                    WriteSeqMsg(LOADPORT_ID.RIGHT, "RFID READ : " + strRFIDData, MSG_TYPE.WORK);

                                    //Gem
                                    if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                    {
                                        _procDevice.Gem.SendS6F11_FOUP_ID_READ(LOADPORT_ID.RIGHT, strRFIDData);
                                    }
                                        

                                    WriteSeqMsg(LOADPORT_ID.RIGHT, "RFID READ FINISH", MSG_TYPE.WORK);
                                    Thread.Sleep(1500);
                                    dtRfidRightReadStartTime = DateTime.Now;
                                    RightTimeReset();
                                    NextRightSeq();
                                }
                                else
                                {
                                    if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE)
                                        strRFIDData = "NOT R RFID";
                                    else if (strRFIDData.Length > 24)
                                        strRFIDData = "";

                                    _RightFoupInfo.FoupID = strRFIDData;
                                    _procMain.FormJobs._frmJobsMain.SetRfid(LOADPORT_ID.RIGHT, strRFIDData);
                                    WriteSeqMsg(LOADPORT_ID.RIGHT, "RFID READ : " + strRFIDData, MSG_TYPE.WORK);

                                    //Gem
                                    if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                    {
                                        _procDevice.Gem.SendS6F11_FOUP_ID_READ_FAILED(LOADPORT_ID.LEFT, strRFIDData);
                                    }

                                    WriteSeqMsg(LOADPORT_ID.RIGHT, "RFID READ FAILED", MSG_TYPE.WORK);
                                    Thread.Sleep(1500);
                                    RightTimeReset();
                                    NextRightSeq();
                                }
                            }
                            break;

                        case 653:
                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            {
                                //_RightFoupInfo.CarrierInfo.CarrierIDStatus = CARRIER_ID_STATUS.ID_NOT_READ;

                                if (_RightFoupInfo.CarrierInfo.CarrierIDStatus == CARRIER_ID_STATUS.ID_VERIFICATION_OK)
                                    NextRightSeq();
                                else if (_RightFoupInfo.CarrierInfo.CarrierIDStatus == CARRIER_ID_STATUS.ID_VERIFICATION_FAILED)
                                {
                                    strMsg = "RFID ID VERIFICATION FAILED";
                                    _procMain.SendGemError("[Right Loadport] " + strMsg, 224, MSG_TYPE.WARNING);
                                    _RightFoupInfo.FoupStatus = Definitions.FOUP_STATUS.RFID_READ_FAILED;
                                    NextRightSeq((int)LOADPORT_SEQ.N501_RUN);
                                }
                                else if (_RightFoupInfo.CarrierInfo.CarrierIDStatus == CARRIER_ID_STATUS.WAITING_FOR_HOST)
                                {
                                    //시간체크 타임아웃 추가
                                    if (RfidRightReadTimeOutCheck() > 120)
                                    {
                                        strMsg = "WAITING FOR HOST time is more than 120s";
                                        _procMain.SendGemError("[Right Loadport] " + strMsg, 223, MSG_TYPE.WARNING, SHOW_MSB._FALSE);
                                        _RightFoupInfo.FoupStatus = Definitions.FOUP_STATUS.RFID_READ_FAILED;
                                        NextRightSeq((int)LOADPORT_SEQ.N501_RUN);
                                    }
                                }
                                else
                                {
                                    if (RfidRightReadTimeOutCheck() > 60)
                                    {
                                        strMsg = "RFID ID NOT READ Unnormal Time out";
                                        _procMain.SendGemError("[Right Loadport] " + strMsg, 223, MSG_TYPE.WARNING);
                                        _RightFoupInfo.FoupStatus = Definitions.FOUP_STATUS.RFID_READ_FAILED;
                                        _procJobs.RightFoupLoading = false;
                                        NextRightSeq((int)LOADPORT_SEQ.N501_RUN);
                                    }
                                }
                            }
                            else
                                NextRightSeq();

                            break;

                        case 654:
                            _RightFoupInfo.FoupStatus = Definitions.FOUP_STATUS.RFID_READ;
                            if (_RightInFoupCheck)
                            {
                                _RightInFoupCheck = false;
                                NextRightSeq((int)LOADPORT_SEQ.N1601_PUT_CASSETTE_PIO);
                            }
                            else
                                NextRightSeq((int)LOADPORT_SEQ.N501_RUN);
                            break;

                        ////////////////////////////////////////////////////////////////
                        //Cassette Open & Mapping
                        ////////////////////////////////////////////////////////////////
                        case (int)LOADPORT_SEQ.N701_LOADING:
                            if (_procJobs._doAbortAutorunThr && !bRightAborting)
                            {
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if ((_procJobs.bDryRun && !_procJobs.RightFoupOn) || (!_procJobs.bDryRun && !_RightLoadPort.IsFoupOn()))
                            {
                                NextRightSeq((int)LOADPORT_SEQ.N1601_PUT_CASSETTE_PIO);
                                break;
                            }

                            //if (_procJobs.IsRunningAutorun() == _FALSE && _procDevice.GetRightLoadportStates() != LOADPORT_POS_STATES.CLAMP) break;

                            _RightFoupInfo.PIOAndClamp_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");

                            //if (_procJobs.RightFoupLoading)
                            //{
                            //    if (_RightFoupInfo != null && RightRepeatCount >= _procMain.FormJobs._frmJobsMain.GetNumRepeat() && _RightFoupInfo.ModelRecipe.Base != MEASUREMENT_BASE.LOT_BASE) break;
                            //}

                            if (_procJobs.IsLoadedRightModules() == _TRUE)
                            {
                                strMsg = "Is Not Unloaded";
                                WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 225);
                                _procJobs._doAbortAutorunThr = true;
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_procJobs._doStopAutorunThr && _nowRunPort == LOADPORT_ID.LEFT)
                            {
                                _nextFoup = false;
                                if (_procJobs.RightFoupLoading)
                                {
                                    _procJobs.RightFoupLoading = false;
                                    _procMain.FormJobs._frmJobsMain.SetRightLoading("RIGHT\nLOAD", true);
                                    break;
                                }
                            }

                            //if ((_RightFoupInfo != null && _machineConfig.MeasureBase != MEASUREMENT_BASE.SLOT_BASE) && (_nowRunPort != LOADPORT_ID.NONE && _machineConfig.WaitNextFoup && !_nextFoup)) break;

                            NextRightSeq(710);
                            break;

                        case 710:
                            if (_procJobs._doAbortAutorunThr && !bRightAborting)
                            {
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_RightLastCheck && _ArmSeq._ArmUpWaferInfo == null && _ArmSeq._ArmDownWaferInfo == null &&
                                                    _MeasurementSeq._MeasurementWBS1_WaferInfo == null &&
                                                    _MeasurementSeq._MeasurementWBS2_WaferInfo == null &&
                                                    _MeasurementSeq._MeasurementMLC_WaferInfo == null)
                            {
                                _procJobs.RightFoupLoading = false;
                                _procMain.FormJobs._frmJobsMain.SetRightLoading("RIGHT\nLOAD", true);

                                _nowRunPort = LOADPORT_ID.NONE;
                                _RightLastCheck = false;
                                _nextFoup = false;
                                if (_machineConfig.MeasureRetryUse)
                                {
                                    for (int i = 0; i < _RightFoupInfo.WaferList.Length; i++)
                                    {
                                        if (_RightFoupInfo.WaferList[i] == null) continue;
                                        if (_RightFoupInfo.WaferList[i].MeasureOK == 2)
                                        {
                                            if (_RightFoupInfo.RetryCount < _machineConfig.MeasureRetryCount)
                                            {
                                                _RightFoupInfo.MeasureOK = 2;
                                                break;
                                            }
                                            else
                                            {
                                                _RightFoupInfo.MeasureOK = 3;
                                                break;
                                            }
                                        }

                                        if (i == _RightFoupInfo.WaferList.Length - 1)
                                            _RightFoupInfo.MeasureOK = 1;
                                    }
                                }
                                else
                                    _RightFoupInfo.MeasureOK = 1;

                                if (_RightFoupInfo.MeasureOK == 0) _RightFoupInfo.MeasureOK = 1;

                                NextRightSeq((int)LOADPORT_SEQ.N501_RUN);
                                break;
                            }

                            if (bRightAborting)
                            {
                                if (_ArmSeq._ArmUpWaferInfo == null && _ArmSeq._ArmDownWaferInfo == null && _MeasurementSeq._MeasurementWBS1_WaferInfo == null && _MeasurementSeq._MeasurementWBS2_WaferInfo == null && _MeasurementSeq._MeasurementMLC_WaferInfo == null)
                                {
                                    NextRightSeq(302);
                                    break;
                                }
                            }

                            if (_procDevice.DoClampCloseLpm(LOADPORT_ID.RIGHT) == _FALSE)
                            {
                                RightTimeReset();
                                strMsg = "Clamp Close Fail(710)";
                                WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 222);
                                _procJobs._doAbortAutorunThr = true;
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }
                            NextRightSeq();
                            break;

                        case 711:
                            if (_procMain.FormJobs._frmJobsMain.InvokeRequired)
                            {
                                _procMain.FormJobs._frmJobsMain.Invoke(new System.Windows.Forms.MethodInvoker(() =>
                                {
                                    _RightFoupInfo.N2RecipeName = _procMain.FormJobs._frmJobsMain.GetRightN2RecipeName();
                                }));
                            }

                            _RightFoupInfo.N2Recipe = _procMain.ProcRecipe.GetN2RecipeModel(_RightFoupInfo.N2RecipeName);

                            if (_machineConfig.N2RemoteMode == LPM_N2_REMOTE_MODE.ON && _RightFoupInfo.N2Purge == false)
                                _isN2LeftUse = false;
                            else if (_machineConfig.N2SensorMode == LPM_N2_SENSOR_MODE.NONE)
                                _isN2RightUse = true;
                            else if (_machineConfig.N2SensorMode == LPM_N2_SENSOR_MODE.OR && _procDevice.LoadPortRight.m_nN2Foup != LPM_N2_SENSOR_MODE.NONE)
                                _isN2RightUse = true;
                            else if (_machineConfig.N2SensorMode == LPM_N2_SENSOR_MODE.AND && _procDevice.LoadPortRight.m_nN2Foup == LPM_N2_SENSOR_MODE.AND)
                                _isN2RightUse = true;
                            else
                                _isN2RightUse = false;

                            if (_isN2RightUse)
                            {
                                WriteSeqMsg(LOADPORT_ID.RIGHT, "N2 PURGE START", MSG_TYPE.WORK);
                                if (_RightFoupInfo.N2Recipe.N2FrontUseClose && _RightFoupInfo.N2Recipe.N2RearUseClose)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.RIGHT, N2_VALVE_ID.ALL, _RightFoupInfo.N2Recipe.N2FrontCloseSml, _RightFoupInfo.N2Recipe.N2RearCloseSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Right All Open Fail(711)";
                                        WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                        _procMain.SendGemError("[Right Loadport] " + strMsg, 257);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                                else if (_RightFoupInfo.N2Recipe.N2FrontUseClose)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.RIGHT, N2_VALVE_ID.FRONT, _RightFoupInfo.N2Recipe.N2FrontCloseSml, _RightFoupInfo.N2Recipe.N2RearCloseSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Right Front Open Fail(711)";
                                        WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                        _procMain.SendGemError("[Right Loadport] " + strMsg, 258);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                                else if (_RightFoupInfo.N2Recipe.N2RearUseClose)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.RIGHT, N2_VALVE_ID.REAR, _RightFoupInfo.N2Recipe.N2FrontCloseSml, _RightFoupInfo.N2Recipe.N2RearCloseSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Right Rear Open Fail(711)";
                                        WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                        _procMain.SendGemError("[Right Loadport] " + strMsg, 259);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                            }
                            NextRightSeq();
                            break;

                        case 712:
                            WriteSeqMsg(LOADPORT_ID.RIGHT, "DOCKING START", MSG_TYPE.WORK);
                            _RightFoupInfo.DockingAndLatch_StartTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                            swRight.Restart();
                            if (_procDevice.DoDockLpm(LOADPORT_ID.RIGHT) == _TRUE)
                            {
                                if (_procJobs.bDryRun) Thread.Sleep(500);

                                _RightFoupInfo.DockingAndLatch_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                                NextRightSeq();
                            }
                            else
                            {
                                _procJobs.SetLoadedLpms(LOADPORT_ID.RIGHT, false);
                                strMsg = "Docking Fail";
                                WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 231);
                                _RightFoupInfo.FoupStatus = Definitions.FOUP_STATUS.DOCKING_FAILED;
                                _procJobs._doAbortAutorunThr = true;
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                            }
                            break;

                        case 713:
                            //if (_procJobs._doAbortAutorunThr && !bRightAborting)
                            //{
                            //    NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                            //    break;
                            //}

                            if (_isN2RightUse)
                            {
                                WriteSeqMsg(LOADPORT_ID.RIGHT, "N2 PURGE START", MSG_TYPE.WORK);
                                if (_procDevice.GetRightLoadportN2States() == LOADPORT_N2_STATES.N2_VALVE_OPEN)
                                {
                                    if (_procDevice.DoN2ValveClose(LOADPORT_ID.RIGHT) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Right Close Fail(713)";
                                        WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                        _procMain.SendGemError("[Right Loadport] " + strMsg, 247);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }

                                if (_RightFoupInfo.N2Recipe.N2FrontUseOpen && _RightFoupInfo.N2Recipe.N2RearUseOpen)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.RIGHT, N2_VALVE_ID.ALL, _RightFoupInfo.N2Recipe.N2FrontOpenSml, _RightFoupInfo.N2Recipe.N2RearOpenSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Right All Open Fail(713)";
                                        WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                        _procMain.SendGemError("[Right Loadport] " + strMsg, 260);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                                else if (_RightFoupInfo.N2Recipe.N2FrontUseOpen)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.RIGHT, N2_VALVE_ID.FRONT, _RightFoupInfo.N2Recipe.N2FrontOpenSml, _RightFoupInfo.N2Recipe.N2RearOpenSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Right Front Open Fail(713)";
                                        WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                        _procMain.SendGemError("[Right Loadport] " + strMsg, 261);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                                else if (_RightFoupInfo.N2Recipe.N2RearUseOpen)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.RIGHT, N2_VALVE_ID.REAR, _RightFoupInfo.N2Recipe.N2FrontOpenSml, _RightFoupInfo.N2Recipe.N2RearOpenSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Right Rear Open Fail(713)";
                                        WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                        _procMain.SendGemError("[Right Loadport] " + strMsg, 262);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                            }
                            NextRightSeq();
                            break;

                        case 714:
                            //if (_procJobs._doAbortAutorunThr && !bRightAborting)
                            //{
                            //    NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                            //    break;
                            //}

                            WriteSeqMsg(LOADPORT_ID.RIGHT, "LOADING START", MSG_TYPE.WORK);
                            _RightFoupInfo.DoorOpenAndMapping_StartTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                            if (_procDevice.DoLoadLpm(LOADPORT_ID.RIGHT) == _TRUE)
                            {
                                if (_procJobs.bDryRun) Thread.Sleep(500);

                                _procJobs.SetLoadedLpms(LOADPORT_ID.RIGHT, true);
                                if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE || _procJobs.bGemPass)
                                    _procMain.FormJobs._frmJobsMain.GrpAutorunActions(true);

                                if (_nowRunPort == LOADPORT_ID.NONE) _nowRunPort = LOADPORT_ID.RIGHT;

                                //켜기
                                _machineConfig = _procMain.ProcSetup.GetMachineConfig();

                                if (_machineConfig.IonUse)
                                {
                                    if (_procMain.ProcDevice.DioStates.D307_DI_IONIZER1_ALARM)
                                    {
                                        strMsg = "Check The Ionizer1 Alarm";
                                        WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                        _procMain.SendGemError("[Right Loadport] " + strMsg, 856);
                                        //_procJobs._doAbortAutorunThr = true;
                                        //NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                        break;
                                    }

                                    if (_procMain.ProcDevice.DioStates.D309_DI_IONIZER2_ALARM)
                                    {
                                        strMsg = "Check The Ionizer2 Alarm";
                                        WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                        _procMain.SendGemError("[Right Loadport] " + strMsg, 857);
                                        //_procJobs._doAbortAutorunThr = true;
                                        //NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                        break;
                                    }
                                    
                                    _procDevice.IonizerOn(AXT_BOOLEAN.TRUE);
                                    Thread.Sleep(100);

                                    _procMain.ProcDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_3.DO_IONIZER1_REMOTE, AXT_BOOLEAN.FALSE);
                                    Thread.Sleep(500);
                                    //if (!_procMain.ProcDevice.DioStates.D306_DI_IONIZER1_RUN_STATE && !_procJobs.bDryRun)
                                    //{
                                    //    strMsg = "Check The Ionizer1 Run State";
                                    //    WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                    //    _procMain.SendGemError("[Right Loadport] " + strMsg, 858);
                                    //    //_procJobs._doAbortAutorunThr = true;
                                    //    //NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    //    break;
                                    //}
                                    
                                    _procMain.ProcDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_3.DO_IONIZER2_REMOTE, AXT_BOOLEAN.FALSE);
                                    Thread.Sleep(500);
                                    //if (!_procMain.ProcDevice.DioStates.D308_DI_IONIZER2_RUN_STATE && !_procJobs.bDryRun)
                                    //{
                                    //    strMsg = "Check The Ionizer2 Run State";
                                    //    WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                    //    _procMain.SendGemError("[Right Loadport] " + strMsg, 859);
                                    //    //_procJobs._doAbortAutorunThr = true;
                                    //    //NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    //    break;
                                    //}
                                }

                                _procMain._TowerState.Green_State = SYSTEM_STATE_GREEN.RUN;

                                _procJobs.RightFoupLoading = true;
                                
                                if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE)
                                    _procMain.FormJobs._frmJobsMain.SetRightLoading("RIGHT\nUNLOAD", _procJobs.IsRunningAutorun() == RETURN_CODE._FALSE ? true : _procJobs._procLoadport._nowRunPort == LOADPORT_ID.LEFT ? true : false);

                                if (_RightFoupInfo.WorkingStart)
                                {
                                    WriteSeqMsg(LOADPORT_ID.RIGHT, "LOADING FINISH", MSG_TYPE.WORK);
                                    NextRightSeq((int)LOADPORT_SEQ.N501_RUN);
                                }
                                else
                                {
                                    if (!_procJobs.bDryRun)
                                        _RightFoupInfo.Mapdata = _procDevice.GetLoadportMapFromLpm(LOADPORT_ID.RIGHT);
                                    else
                                    {
                                        SLOT_STATUS[] lpmMap = new SLOT_STATUS[25];

                                        for (int i = 0; i < lpmMap.Length; i++)
                                        {
                                            if ( i == 10 || i == 11 || i == 12 || i == 13)
                                                lpmMap[i] = SLOT_STATUS.IN_WAFER;
                                        }

                                        _RightFoupInfo.Mapdata = lpmMap;

                                        //_RightFoupInfo.Mapdata = null;
                                    }

                                    GemCarrierWait = true;
                                    if (_RightFoupInfo.Mapdata != null || _procJobs.bDryRun)
                                    {
                                        //Gem
                                        if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                            _procDevice.Gem.SendS6F11_FOUP_SLOTMAP_READ(LOADPORT_ID.RIGHT, _RightFoupInfo.FoupID, GetMapData(_RightFoupInfo.Mapdata));
                                    }
                                    else
                                    {
                                        //Gem
                                        if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                        {
                                            _RightFoupInfo.FoupStatus = Definitions.FOUP_STATUS.LOAD_FAILED;
                                            _procDevice.Gem.SendS6F11_FOUP_SLOTMAP_READ_FAILED(LOADPORT_ID.RIGHT, _RightFoupInfo.FoupID, GetMapData(_RightFoupInfo.Mapdata));
                                        }
                                    }
                                    _currRightSlot = 0;
                                    _RightFoupInfo.DoorOpenAndMapping_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                                    dtRightMappingEndTime = DateTime.Now;
                                    NextRightSeq();
                                }
                            }
                            else
                            {
                                _procJobs.SetLoadedLpms(LOADPORT_ID.RIGHT, false);
                                strMsg = "Loading Fail";                                
                                WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 232);
                                _RightFoupInfo.FoupStatus = Definitions.FOUP_STATUS.LOAD_FAILED;
                                _procJobs._doAbortAutorunThr = true;
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                            }
                            swRight.Stop();
                            tsRight = swRight.Elapsed;
                            _procDevice.LpmRightLoadingTime = (tsRight.Hours * 3600) + (tsRight.Minutes * 60) + tsRight.Seconds;
                            break;

                        case 715:
                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            {
                                if (_RightFoupInfo.CarrierInfo.CarrierSlotMapStatus == CARRIER_SLOTMAP_STATUS.VERIFICATION_OK && _RightFoupInfo.CarrierInfo.CarrierVerifySucceed == 1)
                                {
                                    if (_RightFoupInfo.CarrierInfo.CarrierCancel)
                                    {
                                        strMsg = "Cancel Carrier After SlotMap OK";
                                        _RightFoupInfo.CarrierInfo.CarrierCancel = false;
                                        //20240524
                                        RightRepeatCount = 0;
                                        _procMain.FormJobs._frmJobsMain.SetRepeatCountRight(RightRepeatCount);
                                        _procJobs.RightFoupLoading = false;
                                        GemCarrierWait = false;

                                        _RightFoupInfo.FoupStatus = Definitions.FOUP_STATUS.LOAD_FAILED;
                                        WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.WORK);
                                        NextRightSeq((int)LOADPORT_SEQ.N501_RUN);
                                        break;
                                    }

                                    if (_RightFoupInfo.PJobList.Count > 0 && (_RightFoupInfo.CJobInfo.ProcessJobID != null && _RightFoupInfo.CJobInfo.ProcessJobID[0] == _RightFoupInfo.PJobList[0].ID))
                                        NextRightSeq();
                                }
                                else if (_RightFoupInfo.CarrierInfo.CarrierSlotMapStatus == CARRIER_SLOTMAP_STATUS.VERIFICATION_FAILED) 
                                {
                                    //20240425 Cancel carrier Test
                                    _RightFoupInfo.CarrierInfo.CarrierCancel = false;
                                    //20240524
                                    RightRepeatCount = 0;
                                    _procMain.FormJobs._frmJobsMain.SetRepeatCountRight(RightRepeatCount);
                                    _procJobs.RightFoupLoading = false;

                                    strMsg = "Loading Failed";
                                    GemCarrierWait = false;
                                    //SendGemError 파라미터 추가
                                    _procMain.SendGemError("[Right Loadport] " + strMsg, 233, MSG_TYPE.ERROR, SHOW_MSB._FALSE);
                                    _RightFoupInfo.FoupStatus = Definitions.FOUP_STATUS.LOAD_FAILED;
                                    WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.WORK);
                                    NextRightSeq((int)LOADPORT_SEQ.N501_RUN);
                                }
                                else if (_RightFoupInfo.CarrierInfo.CarrierSlotMapStatus == CARRIER_SLOTMAP_STATUS.WAITING_FOR_HOST)
                                {
                                    //시간체크 타임아웃 추가

                                    if (RightDoorOpenAndMappingEndTimeOutCheck() > 120)
                                    {
                                        strMsg = "WAITING FOR HOST time is more than 120s";
                                        //133 [Right Loadport] Loading Failed
                                        _procMain.SendGemError("[Right Loadport] " + strMsg, 233, MSG_TYPE.ERROR, SHOW_MSB._FALSE);
                                        _procJobs.RightFoupLoading = false;
                                        GemCarrierWait = false;
                                        _RightFoupInfo.FoupStatus = Definitions.FOUP_STATUS.LOAD_FAILED;
                                        NextRightSeq((int)LOADPORT_SEQ.N501_RUN);
                                    }
                                }
                            }
                            else
                                NextRightSeq();

                            break;

                        case 716:
                            GemCarrierWait = false;

                            if (_RightFoupInfo.Mapdata == null)
                            {
                                if (_procJobs.bDryRun)
                                {
                                    var lpmMap = new SLOT_STATUS[MaxSlotCount];
                                    for (int i = 0; i < MaxSlotCount; i++)
                                        lpmMap[i] = SLOT_STATUS.IN_WAFER;

                                    _RightFoupInfo.Mapdata = lpmMap;
                                }
                                else
                                {
                                    //에러 메시지 처리 추가
                                    _procJobs._doAbortAutorunThr = true;
                                    NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                    break;
                                }
                            }
                            if (RightRepeatCount == 0) RightRepeatCount = 1;
                            _procMain.FormJobs._frmJobsMain.SetRepeatCountRight(RightRepeatCount);

                            _RightFoupInfo.MeasureOK = 0;
                            _RightFoupInfo.WorkingStart = false;
                            _RightFoupInfo.WaferList = new WaferInfo[MaxSlotCount];

                            if (_procMain.FormJobs._frmJobsMain.InvokeRequired)
                            {
                                _procMain.FormJobs._frmJobsMain.Invoke(new System.Windows.Forms.MethodInvoker(() =>
                                {
                                    _RightFoupInfo.MeasureRecipeName = _procMain.FormJobs._frmJobsMain.GetRightMeasureRecipeName();
                                }));
                            }
                            _RightFoupInfo.MeasureRecipe = _procMain.ProcRecipe.GetMeasureRecipeModel(_RightFoupInfo.MeasureRecipeName);

                            if (_machineConfig.MapErrorUse)
                            {
                                for (int i = 0; i < MaxSlotCount; i++)
                                {
                                    if (_RightFoupInfo.Mapdata[i] == SLOT_STATUS.WAFER_DOUBLE || _RightFoupInfo.Mapdata[i] == SLOT_STATUS.WAFER_CROSS)
                                    {
                                        _procMain.SendGemError("[Right Loadport] MapData Error", 234);
                                        _procJobs._doAbortAutorunThr = true;
                                        _procDevice.LoadPortRight.IsError = true;
                                        NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                        break;
                                    }
                                }
                            }

                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            {
                                for (int i = 0; i < _RightFoupInfo.CarrierInfo.SlotInfo.Length; i++)
                                {
                                    if (_RightFoupInfo.CarrierInfo.SlotInfo[i].SubstrateID != "")
                                    {
                                        WaferInfo TempWafer = new WaferInfo();
                                        TempWafer.FoupID = _RightFoupInfo.FoupID;
                                        TempWafer.LotID = string.Format("{0}", _RightFoupInfo.CarrierInfo.SlotInfo[i].LotID);
                                        if (_RightFoupInfo.LotID == "") _RightFoupInfo.LotID = TempWafer.LotID;
                                        TempWafer.WaferID = string.Format("{0}", _RightFoupInfo.CarrierInfo.SlotInfo[i].SubstrateID);
                                        //202312_kovis
                                        TempWafer.RecipeName = GetRecipe(LOADPORT_ID.RIGHT, _RightFoupInfo.FoupID, TempWafer.LotID);
                                        TempWafer.MeasureRecipe = _procMain.ProcRecipe.GetMeasureRecipeModel(TempWafer.RecipeName);
                                        TempWafer.SlotNum = i;
                                        TempWafer.WaferStatus = SLOT_STATUS.IN_WAFER;
                                        TempWafer.MeasureOK = 0;
                                        TempWafer.StartWafer = false;
                                        TempWafer.LastWafer = false;
                                        TempWafer.WBS1_TimeOK = false;
                                        TempWafer.WBS1_AlignOK = false;
                                        TempWafer.WBS2_TimeOK = false;
                                        TempWafer.MSC_Wafer = false;
                                        TempWafer.AlignSeqNum = 0;
                                        //202401_kovis
                                        if (TempWafer.MeasureRecipe != null)
                                            TempWafer.AlignRemainNum = TempWafer.MeasureRecipe.Wbs1SeqNo + TempWafer.MeasureRecipe.Wbs2SeqNo;
                                        TempWafer.PosInfo = WAFER_POS_INFO.LOADPORT_RIGHT;
                                        TempWafer.LoadportId = LOADPORT_ID.RIGHT;

                                        TempWafer.Time.LOADPORT_PIOAndClamp_StartTime           = _procJobs.Right_PIOAndClamp_StartTime;
                                        TempWafer.Time.LOADPORT_PIOAndClamp_EndTime             = _RightFoupInfo.PIOAndClamp_EndTime;
                                        TempWafer.Time.LOADPORT_DockingAndLatch_StartTime       = _RightFoupInfo.DockingAndLatch_StartTime;
                                        TempWafer.Time.LOADPORT_DockingAndLatch_EndTime         = _RightFoupInfo.DockingAndLatch_EndTime;
                                        TempWafer.Time.LOADPORT_DoorOpenAndMapping_StartTime    = _RightFoupInfo.DoorOpenAndMapping_StartTime;
                                        TempWafer.Time.LOADPORT_DoorOpenAndMapping_EndTime      = _RightFoupInfo.DoorOpenAndMapping_EndTime;

                                        _RightFoupInfo.WaferList[i] = TempWafer;
                                    }
                                }
                            }
                            else
                            {
                                for (int i = 0; i < MaxSlotCount; i++)
                                {
                                    if (_RightFoupInfo.Mapdata[i] == SLOT_STATUS.IN_WAFER)
                                    {
                                        WaferInfo TempWafer = new WaferInfo();
                                        TempWafer.FoupID = _RightFoupInfo.FoupID;
                                        TempWafer.LotID = string.Format("{0}", TempWafer.FoupID);
                                        if (_RightFoupInfo.LotID == "") _RightFoupInfo.LotID = TempWafer.LotID;
                                        TempWafer.WaferID = string.Format("{0}.{1:D2}", TempWafer.FoupID, i + 1);
                                        TempWafer.RecipeName = _RightFoupInfo.MeasureRecipeName;
                                        TempWafer.MeasureRecipe = _RightFoupInfo.MeasureRecipe;
                                        TempWafer.SlotNum = i;
                                        TempWafer.WaferStatus = SLOT_STATUS.IN_WAFER;
                                        TempWafer.MeasureOK = 0;
                                        TempWafer.WBS1_TimeOK = false;
                                        TempWafer.WBS1_AlignOK = false;
                                        TempWafer.WBS2_TimeOK = false;
                                        TempWafer.MSC_Wafer = false;
                                        TempWafer.AlignSeqNum = 0;
                                        TempWafer.AlignRemainNum = TempWafer.MeasureRecipe.Wbs1SeqNo + TempWafer.MeasureRecipe.Wbs2SeqNo;
                                        TempWafer.PosInfo = WAFER_POS_INFO.LOADPORT_RIGHT;
                                        TempWafer.LoadportId = LOADPORT_ID.RIGHT;

                                        TempWafer.Time.LOADPORT_PIOAndClamp_StartTime           = _procJobs.Right_PIOAndClamp_StartTime;
                                        TempWafer.Time.LOADPORT_PIOAndClamp_EndTime             = _RightFoupInfo.PIOAndClamp_EndTime;
                                        TempWafer.Time.LOADPORT_DockingAndLatch_StartTime       = _RightFoupInfo.DockingAndLatch_StartTime;
                                        TempWafer.Time.LOADPORT_DockingAndLatch_EndTime         = _RightFoupInfo.DockingAndLatch_EndTime;
                                        TempWafer.Time.LOADPORT_DoorOpenAndMapping_StartTime    = _RightFoupInfo.DoorOpenAndMapping_StartTime;
                                        TempWafer.Time.LOADPORT_DoorOpenAndMapping_EndTime      = _RightFoupInfo.DoorOpenAndMapping_EndTime;

                                        _RightFoupInfo.WaferList[i] = TempWafer;
                                    }
                                }
                            }

                            _procMain.FormJobs._frmJobsMain.RedrawLpmMapGrid(LOADPORT_ID.RIGHT, MaxSlotCount, _RightFoupInfo);
                            //if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            //{
                            //    _procMain.FormJobs._frmJobsMain.RedrawLpmMapGrid(LOADPORT_ID.RIGHT, MaxSlotCount, _RightFoupInfo);
                            //    _procMain.FormJobs._frmJobsMain.SetLotId(LOADPORT_ID.RIGHT, _RightFoupInfo.LotID);
                            //}

                            if (_RightFoupInfo.MeasureRecipe.SortType == WAFER_SORT_TYPE.DOWN_UP) _currRightSlot = 1;
                            else _currRightSlot = 25;

                            _RightFoupInfo.FoupStatus = Definitions.FOUP_STATUS.LOAD;
                            WriteSeqMsg(LOADPORT_ID.RIGHT, "LOADING FINISH", MSG_TYPE.WORK);
                            _RightFirstCheck = true;
                            NextRightSeq((int)LOADPORT_SEQ.N501_RUN);
                            break;

                        ////////////////////////////////////////////////////////////////
                        //웨이퍼 받기 동작
                        ////////////////////////////////////////////////////////////////
                        case (int)LOADPORT_SEQ.N801_GET_WAFER: //준비동작
                            if (_procJobs._doAbortAutorunThr && !bRightAborting)
                            {
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_procJobs.IsLoadedRightModules() == _FALSE)
                            {
                                strMsg = "Is Not Loaded(801)";
                                WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 241);
                                _procJobs._doAbortAutorunThr = true;
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_nextFoup && (_ArmSeq._ArmUpWaferInfo == null || _ArmSeq._ArmUpWaferInfo.LoadportId == LOADPORT_ID.LEFT) &&
                                                (_ArmSeq._ArmDownWaferInfo == null || _ArmSeq._ArmDownWaferInfo.LoadportId == LOADPORT_ID.LEFT) &&
                                                (_MeasurementSeq._MeasurementWBS1_WaferInfo == null || _MeasurementSeq._MeasurementWBS1_WaferInfo.LoadportId == LOADPORT_ID.LEFT) &&
                                                (_MeasurementSeq._MeasurementWBS2_WaferInfo == null || _MeasurementSeq._MeasurementWBS2_WaferInfo.LoadportId == LOADPORT_ID.LEFT) &&
                                                (_MeasurementSeq._MeasurementMLC_WaferInfo == null || _MeasurementSeq._MeasurementMLC_WaferInfo.LoadportId == LOADPORT_ID.LEFT))
                            {
                                _nowRunPort = LOADPORT_ID.LEFT;

                                _RightLastCheck = false;
                                _nextFoup = false;
                                if (_machineConfig.MeasureRetryUse)
                                {
                                    for (int i = 0; i < _RightFoupInfo.WaferList.Length; i++)
                                    {
                                        if (_RightFoupInfo.WaferList[i] == null) continue;
                                        if (_RightFoupInfo.WaferList[i].MeasureOK == 2)
                                        {
                                            if (_RightFoupInfo.RetryCount < _machineConfig.MeasureRetryCount)
                                            {
                                                _RightFoupInfo.MeasureOK = 2;
                                                break;
                                            }
                                            else
                                            {
                                                _RightFoupInfo.MeasureOK = 3;
                                                break;
                                            }
                                        }

                                        if (i == _RightFoupInfo.WaferList.Length - 1)
                                            _RightFoupInfo.MeasureOK = 1;
                                    }
                                }
                                else
                                    _RightFoupInfo.MeasureOK = 1;

                                if (_RightFoupInfo.MeasureOK == 0) _RightFoupInfo.MeasureOK = 1;

                                NextRightSeq((int)LOADPORT_SEQ.N501_RUN);
                                break;
                            }

                            _RightLoadportCommunication = LOADPORT_RIGHT_COMMUNICATION.LOADPORT_RIGHT_GET_READY;
                            NextRightSeq(811);
                            break;

                        case 811:
                            if (_procJobs._doAbortAutorunThr && !bRightAborting && !_ArmSeq.CommunicationInterlock)
                            {
                                _RightLoadportCommunication = LOADPORT_RIGHT_COMMUNICATION.LOADPORT_RIGHT_NONE;
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_ArmSeq._RunArm != ROBOT_ARM_ID.UP && _ArmSeq._RunArm != ROBOT_ARM_ID.DOWN) break;

                            if ((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM1_PUT_RIGHT_LOADPORT_READY) ||
                                (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM2_PUT_RIGHT_LOADPORT_READY))
                                break;

                            WriteSeqMsg(LOADPORT_ID.RIGHT, "ARM TO LP2 GET WAFER START" + _procJobs.WaferInfo(_ArmSeq._RunArm == ROBOT_ARM_ID.UP ? _ArmSeq._ArmUpWaferInfo : _ArmSeq._ArmDownWaferInfo), MSG_TYPE.WORK);
                            NextRightSeq();
                            break;

                        case 812:
                            if (_procJobs._doAbortAutorunThr && !bRightAborting && !_ArmSeq.CommunicationInterlock)
                            {
                                _RightLoadportCommunication = LOADPORT_RIGHT_COMMUNICATION.LOADPORT_RIGHT_NONE;
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if ((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM1_PUT_RIGHT_LOADPORT_FINISH) ||
                                (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM2_PUT_RIGHT_LOADPORT_FINISH))
                                break;
                            if (_RightWaferInfo == null) break;

                            _RightLoadportCommunication = LOADPORT_RIGHT_COMMUNICATION.LOADPORT_RIGHT_GET_FINISH;
                            NextRightSeq();
                            break;

                        case 813:
                            if (_procJobs._doAbortAutorunThr && !bRightAborting && !_ArmSeq.CommunicationInterlock)
                            {
                                _RightLoadportCommunication = LOADPORT_RIGHT_COMMUNICATION.LOADPORT_RIGHT_NONE;
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM_NONE) break;
                            if (_ArmSeq.CommunicationInterlock) break;

                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            {
                                if (!_machineConfig.CorrectionUse)
                                {
                                    _procDevice.Gem.SendS6F11_WAFER_PROCESS_END(_RightWaferInfo.LoadportId, _RightWaferInfo.FoupID, _RightWaferInfo.LotID, _RightWaferInfo.WaferID, _RightWaferInfo.SlotNum + 1);
                                }
                                _procDevice.Gem.SendS6F11_WAFER_PROCESS_PART_TIME(_RightWaferInfo.LoadportId, _RightWaferInfo.FoupID, _RightWaferInfo.LotID, _RightWaferInfo.WaferID, _RightWaferInfo.SlotNum + 1, _RightWaferInfo.Time);

                                _procDevice.Gem.SendS6F11_WAFER_IN_TO_FOUP(_RightWaferInfo.LoadportId, _RightWaferInfo.FoupID, _RightWaferInfo.LotID, _RightWaferInfo.WaferID, _RightWaferInfo.SlotNum + 1);

                                //var sNextRecipe = GetNextRecipe(_RightWaferInfo.LoadportId, _RightWaferInfo.FoupID, _RightWaferInfo.LotID);
                                //if (sNextRecipe != "")
                                //{
                                //    _procDevice.Gem.SendS6F11_PPID_SELECT(sNextRecipe);
                                //}
                            }

                            _RightLoadportCommunication = LOADPORT_RIGHT_COMMUNICATION.LOADPORT_RIGHT_NONE;
                            NextRightSeq();
                            break;

                        case 814:
                            //Gem
                            if (!_machineConfig.CorrectionUse && _procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            {
                              
                                if ((_ArmSeq._ArmUpWaferInfo == null || _ArmSeq._ArmUpWaferInfo.MSC_Wafer) &&
                                    (_ArmSeq._ArmDownWaferInfo == null || _ArmSeq._ArmDownWaferInfo.MSC_Wafer) &&
                                    (_MeasurementSeq._MeasurementWBS1_WaferInfo == null || _MeasurementSeq._MeasurementWBS1_WaferInfo.MSC_Wafer) &&
                                    (_MeasurementSeq._MeasurementWBS2_WaferInfo == null || _MeasurementSeq._MeasurementWBS2_WaferInfo.MSC_Wafer) &&
                                    (_MeasurementSeq._MeasurementMLC_WaferInfo == null || _MeasurementSeq._MeasurementMLC_WaferInfo.MSC_Wafer))
                                {
                                    if (!_machineConfig.MeasureRetryUse || _RightFoupInfo.RetryCount >= _machineConfig.MeasureRetryCount || !_MeasurementSeq.bNgWafer)
                                    {
                                        Thread.Sleep(500);
                                        //202312_kovis
                                        if (_RightFoupInfo.PJobList.Count > 1)
                                        {
                                            _RightFoupInfo.PJobList.ForEach(t =>
                                            {
                                                _procDevice.Gem.PJSetState(t.ID, 4);
                                            });
                                        }
                                        else
                                        {
                                            string[] test = { _RightFoupInfo.MeasureRecipeName, _RightFoupInfo.FoupID, "2" };
                                            _procDevice.Gem.updateTest(test);
                                            _procDevice.Gem.PJSetState(_RightWaferInfo.PJobInfo.ID, 4);
                                        }

                                        _procDevice.Gem.SendS6F11_PROCESSING_END();
                                        _MeasurementSeq.bNgWafer = false;
                                    }
                                    
                                }
                            }

                            _RightFoupInfo.WaferList[_RightWaferInfo.SlotNum] = _RightWaferInfo;

                            if (_ArmSeq.AllModuleEmptyCheck())
                            {
                                for (int i = 0; i < _RightlistCheckedSlots.Length; i++)
                                {
                                    if (_RightlistCheckedSlots[i] == true)
                                    {
                                        if (_RightFoupInfo.WaferList[i] != null && !(_RightFoupInfo.WaferList[i].WaferStatus == SLOT_STATUS.FINISH || _RightFoupInfo.WaferList[i].WaferStatus == SLOT_STATUS.NG))
                                        {
                                            _isRightLast = false;
                                            break;
                                        }
                                    }

                                    if (i == _RightlistCheckedSlots.Length - 1)
                                        _isRightLast = true;
                                }

                                if (_RightWaferInfo.LastWafer || _isRightLast)
                                {
                                    _RightLastCheck = false;
                                    if (_machineConfig.MeasureRetryUse)
                                    {
                                        for (int i = 0; i < _RightFoupInfo.WaferList.Length; i++)
                                        {
                                            if (_RightFoupInfo.WaferList[i] == null) continue;
                                            if (_RightFoupInfo.WaferList[i].MeasureOK == 2)
                                            {
                                                if (_RightFoupInfo.RetryCount < _machineConfig.MeasureRetryCount)
                                                {
                                                    _RightFoupInfo.MeasureOK = 2;
                                                    break;
                                                }
                                                else
                                                {
                                                    _RightFoupInfo.MeasureOK = 3;
                                                    break;
                                                }
                                            }

                                            if (i == _RightFoupInfo.WaferList.Length - 1)
                                                _RightFoupInfo.MeasureOK = 1;
                                        }
                                    }
                                    else
                                        _RightFoupInfo.MeasureOK = 1;

                                    if (_RightFoupInfo.MeasureOK == 0) _RightFoupInfo.MeasureOK = 1;
                                }
                            }
                            WriteSeqMsg(LOADPORT_ID.RIGHT, "ARM TO LP2 GET WAFER FINISH" + _procJobs.WaferInfo(_RightWaferInfo), MSG_TYPE.WORK);
                            _RightWaferInfo = null;

                            if (bRightAborting) NextRightSeq(302);
                            else
                            {
                                if (_machineConfig.MeasureBase == MEASUREMENT_BASE.SLOT_BASE)
                                {
                                    if (_RightFoupInfo.MeasureOK == 0)
                                        NextRightSeq((int)LOADPORT_SEQ.N1401_DOORCLOSE);
                                    else
                                        NextRightSeq((int)LOADPORT_SEQ.N1501_UNLOADING);
                                }
                                else
                                    NextRightSeq((int)LOADPORT_SEQ.N501_RUN);
                            }
                            break;

                        ////////////////////////////////////////////////////////////////
                        //Cassette DOOROPEN(slot용)
                        ////////////////////////////////////////////////////////////////
                        case (int)LOADPORT_SEQ.N1301_DOOROPEN:
                            //if (_procJobs._doAbortAutorunThr && !bRightAborting)
                            //{
                            //    NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                            //    break;
                            //}

                            if (!_machineConfig.CorrectionUse && _nowRunPort == LOADPORT_ID.NONE && _procJobs.RightFoupLoading)
                            {
                                if (!_procDevice._MscRun) _nowRunPort = LOADPORT_ID.RIGHT;
                                else _nowRunPort = LOADPORT_ID.NONE;
                            }
                            else if (_machineConfig.CorrectionUse && _nowRunPort == LOADPORT_ID.NONE && _procJobs.RightFoupLoading)
                            {
                                if (!_procDevice._AutoCal) _nowRunPort = LOADPORT_ID.RIGHT;
                                else _nowRunPort = LOADPORT_ID.NONE;
                            }

                            var ArmUseState = _machineConfig.GetArmUseState();
                            if (!_procJobs._doAbortAutorunThr || bRightAborting)
                            {
                                if (!bRightAborting)
                                {
                                    if (_nowRunPort != LOADPORT_ID.RIGHT) break;
                                    if (_MeasurementSeq._MeasurementMSC_WaferInfo == null && _MeasurementSeq.bMSCCheckWaferWorking) break;

                                    if (_machineConfig.MeasureBase == MEASUREMENT_BASE.SLOT_BASE)
                                    {
                                        if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true)
                                        {
                                            if ((_ArmSeq._ArmUpWaferInfo != null || (_RightFoupInfo.MeasureRecipe.Wbs1SeqNo == 1 && _MeasurementSeq._MeasurementWBS1_WaferInfo != null) || (_RightFoupInfo.MeasureRecipe.Wbs2SeqNo == 1 && _MeasurementSeq._MeasurementWBS2_WaferInfo != null) || _RightLastCheck) && ((_ArmSeq._ArmDownWaferInfo != null && _ArmSeq._ArmDownWaferInfo.MeasureOK == 0) || _ArmSeq._ArmDownWaferInfo == null)) break;
                                        }
                                        else
                                        {
                                            if (_ArmSeq._RunArm == ROBOT_ARM_ID.UP)
                                            {
                                                if ((_ArmSeq._ArmUpWaferInfo != null && _ArmSeq._ArmUpWaferInfo.MeasureOK == 0) ||
                                                    (_ArmSeq._ArmUpWaferInfo == null && ((_RightFoupInfo.MeasureRecipe.Wbs1SeqNo == 1 && ((_RightLastCheck && _MeasurementSeq._MeasurementWBS1_WaferInfo == null) || (!_RightLastCheck && _MeasurementSeq._MeasurementWBS1_WaferInfo != null))) ||
                                                                                         (_RightFoupInfo.MeasureRecipe.Wbs2SeqNo == 1 && ((_RightLastCheck && _MeasurementSeq._MeasurementWBS2_WaferInfo == null) || (!_RightLastCheck && _MeasurementSeq._MeasurementWBS2_WaferInfo != null))))))
                                                    break;
                                            }
                                            else if (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN)
                                            {
                                                if ((_ArmSeq._ArmDownWaferInfo != null && _ArmSeq._ArmDownWaferInfo.MeasureOK == 0) ||
                                                    (_ArmSeq._ArmDownWaferInfo == null && ((_RightFoupInfo.MeasureRecipe.Wbs1SeqNo == 1 && ((_RightLastCheck && _MeasurementSeq._MeasurementWBS1_WaferInfo == null) || (!_RightLastCheck && _MeasurementSeq._MeasurementWBS1_WaferInfo != null))) ||
                                                                                           (_RightFoupInfo.MeasureRecipe.Wbs2SeqNo == 1 && ((_RightLastCheck && _MeasurementSeq._MeasurementWBS2_WaferInfo == null) || (!_RightLastCheck && _MeasurementSeq._MeasurementWBS2_WaferInfo != null))))))
                                                    break;
                                            }
                                            else
                                                break;
                                        }
                                    }
                                }
                                else
                                {
                                    if (_ArmSeq._ArmUpWaferInfo == null && _ArmSeq._ArmDownWaferInfo == null && _MeasurementSeq._MeasurementWBS1_WaferInfo == null && _MeasurementSeq._MeasurementWBS2_WaferInfo == null && _MeasurementSeq._MeasurementMLC_WaferInfo == null)
                                    {
                                        NextRightSeq(302);
                                        break;
                                    }
                                }
                            }

                            WriteSeqMsg(LOADPORT_ID.RIGHT, "DOOROPEN START", MSG_TYPE.WORK);
                            if (_procDevice.DoDoorOpenLpm(LOADPORT_ID.RIGHT) == _FALSE)
                            {
                                _procJobs.SetLoadedLpms(LOADPORT_ID.RIGHT, false);
                                strMsg = "Door Open Fail";
                                WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 236);
                                _procJobs._doAbortAutorunThr = true;
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                            }
                            NextRightSeq();
                            break;

                        case 1302:
                            if (_isN2RightUse)
                            {
                                WriteSeqMsg(LOADPORT_ID.RIGHT, "N2 PURGE START", MSG_TYPE.WORK);
                                if (_procDevice.GetRightLoadportN2States() == LOADPORT_N2_STATES.N2_VALVE_OPEN)
                                {
                                    if (_procDevice.DoN2ValveClose(LOADPORT_ID.RIGHT) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Right Close Fail(1302)";
                                        WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                        _procMain.SendGemError("[Right Loadport] " + strMsg, 248);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }

                                if (_RightFoupInfo.N2Recipe.N2FrontUseOpen && _RightFoupInfo.N2Recipe.N2RearUseOpen)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.RIGHT, N2_VALVE_ID.ALL, _RightFoupInfo.N2Recipe.N2FrontOpenSml, _RightFoupInfo.N2Recipe.N2RearOpenSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Right All Open Fail(1302)";
                                        WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                        _procMain.SendGemError("[Right Loadport] " + strMsg, 263);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                                else if (_RightFoupInfo.N2Recipe.N2FrontUseOpen)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.RIGHT, N2_VALVE_ID.FRONT, _RightFoupInfo.N2Recipe.N2FrontOpenSml, _RightFoupInfo.N2Recipe.N2RearOpenSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Right Front Open Fail(1302)";
                                        WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                        _procMain.SendGemError("[Right Loadport] " + strMsg, 264);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                                else if (_RightFoupInfo.N2Recipe.N2RearUseOpen)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.RIGHT, N2_VALVE_ID.REAR, _RightFoupInfo.N2Recipe.N2FrontOpenSml, _RightFoupInfo.N2Recipe.N2RearOpenSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Right Rear Open Fail(1302)";
                                        WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                        _procMain.SendGemError("[Right Loadport] " + strMsg, 265);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                            }
                            NextRightSeq();
                            break;

                        case 1303:
                            //if (_procJobs._doAbortAutorunThr && !bRightAborting)
                            //{
                            //    NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                            //    break;
                            //}

                            if (_procDevice.DoMoveLoadPosLpm(LOADPORT_ID.RIGHT) == _TRUE)
                            {
                                WriteSeqMsg(LOADPORT_ID.RIGHT, "DOOROPEN FINISH", MSG_TYPE.WORK);
                                _MeasurementSeq.bNgWafer = false;
                                _procJobs.SetLoadedLpms(LOADPORT_ID.RIGHT, true);
                                if (bRightAborting)
                                {
                                    _nowRunPort = LOADPORT_ID.NONE;
                                    NextRightSeq(302);
                                }
                                else
                                {
                                    NextRightSeq((int)LOADPORT_SEQ.N501_RUN);
                                }
                            }
                            else
                            {
                                _procJobs.SetLoadedLpms(LOADPORT_ID.RIGHT, false);
                                strMsg = "Door Down Move Fail";
                                WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 237);
                                _procJobs._doAbortAutorunThr = true;
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                            }
                            break;

                        ////////////////////////////////////////////////////////////////
                        //Cassette DOORCLOSE(slot용)
                        ////////////////////////////////////////////////////////////////
                        case (int)LOADPORT_SEQ.N1401_DOORCLOSE:
                            //if (_procJobs._doAbortAutorunThr && !bRightAborting)
                            //{
                            //    NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                            //    break;
                            //}

                            WriteSeqMsg(LOADPORT_ID.RIGHT, "DOORCLOSE START", MSG_TYPE.WORK);
                            _procJobs.SetLoadedLpms(LOADPORT_ID.RIGHT, false);
                            if (_procDevice.DoMoveUnLoadPosLpm(LOADPORT_ID.RIGHT) == _FALSE)
                            {
                                _procJobs.SetLoadedLpms(LOADPORT_ID.RIGHT, false);
                                strMsg = "Door Up Move Fail";
                                WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 283);
                                _procJobs._doAbortAutorunThr = true;
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                            }

                            if (_isN2RightUse)
                            {
                                WriteSeqMsg(LOADPORT_ID.RIGHT, "N2 PURGE START", MSG_TYPE.WORK);
                                if (_RightFoupInfo.N2Recipe.N2FrontUseClose && _RightFoupInfo.N2Recipe.N2RearUseClose)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.RIGHT, N2_VALVE_ID.ALL, _RightFoupInfo.N2Recipe.N2FrontCloseSml, _RightFoupInfo.N2Recipe.N2RearCloseSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Right All Open Fail(1401)";
                                        WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                        _procMain.SendGemError("[Right Loadport] " + strMsg, 266);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                                else if (_RightFoupInfo.N2Recipe.N2FrontUseClose)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.RIGHT, N2_VALVE_ID.FRONT, _RightFoupInfo.N2Recipe.N2FrontCloseSml, _RightFoupInfo.N2Recipe.N2RearCloseSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Right Front Open Fail(1401)";
                                        WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                        _procMain.SendGemError("[Right Loadport] " + strMsg, 267);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                                else if (_RightFoupInfo.N2Recipe.N2RearUseClose)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.RIGHT, N2_VALVE_ID.REAR, _RightFoupInfo.N2Recipe.N2FrontCloseSml, _RightFoupInfo.N2Recipe.N2RearCloseSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Right Rear Open Fail(1401)";
                                        WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                        _procMain.SendGemError("[Right Loadport] " + strMsg, 268);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                            }
                            NextRightSeq();
                            break;

                        case 1402:
                            //if (_procJobs._doAbortAutorunThr && !bRightAborting)
                            //{
                            //    NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                            //    break;
                            //}

                            if (_procDevice.DoDoorCloseLpm(LOADPORT_ID.RIGHT) == _TRUE)
                            {
                                WriteSeqMsg(LOADPORT_ID.RIGHT, "DOORCLOSE FINISH", MSG_TYPE.WORK);

                                if (bRightAborting)
                                {
                                    _nowRunPort = LOADPORT_ID.NONE;
                                    NextRightSeq(302);
                                }
                                else
                                {
                                    if (_machineConfig.MeasureRetryUse)
                                    {
                                        if (_RightFoupInfo.MeasureOK == 2 && _RightFoupInfo.RetryCount < _machineConfig.MeasureRetryCount)
                                        {
                                            if (_RightFoupInfo.MeasureRecipe.SortType == WAFER_SORT_TYPE.DOWN_UP) _currRightSlot = 1;
                                            else _currRightSlot = 25;
                                            _RightFoupInfo.MeasureOK = 0;
                                            _RightFoupInfo.RetryCount++;
                                        }
                                    }
                                    //else
                                    //{
                                    //    if (_RightFoupInfo.MeasureOK == 2 && _RightFoupInfo.RetryCount < _machineConfig.MeasureRetryCount)
                                    //    {
                                    //        if (_RightFoupInfo.MeasureRecipe.SortType == WAFER_SORT_TYPE.DOWN_UP) _currRightSlot = 1;
                                    //        else _currRightSlot = 25;
                                    //        _RightFoupInfo.MeasureOK = 0;
                                    //        _RightFoupInfo.RetryCount++;
                                    //    }

                                    //}

                                    NextRightSeq((int)LOADPORT_SEQ.N1301_DOOROPEN);
                                }
                            }
                            else
                            {
                                _procJobs.SetLoadedLpms(LOADPORT_ID.RIGHT, false);
                                strMsg = "Door Close Fail";
                                WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 284);
                                _procJobs._doAbortAutorunThr = true;
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                            }
                            break;

                        ////////////////////////////////////////////////////////////////
                        ////////////////////////////////////////////////////////////////
                        //Cassette Close(UnLoading)
                        ////////////////////////////////////////////////////////////////
                        case (int)LOADPORT_SEQ.N1501_UNLOADING:
                            if (_procJobs._doAbortAutorunThr && !bRightAborting)
                            {
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            //if (_procJobs.IsLoadedRightModules() == _FALSE)
                            //{
                            //    strMsg = "The Right loadport is not loaded";
                            //    WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR);
                            //    _procJobs._doAbortAutorunThr = true;
                            //    NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                            //    break;
                            //}

                            NextRightSeq(1510);
                            break;

                        case 1510:
                            if (_procJobs._doAbortAutorunThr && !bRightAborting)
                            {
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_machineConfig.CorrectionUse)
                            {
                                //Finish
                                if (_machineConfig.MeasureRetryUse && _RightFoupInfo.MeasureOK == 3)
                                {
                                    strMsg = "Foup Measurement Data Error!!";
                                    _procDevice.LoadPortLeft.IsError = true;
                                    _procDevice.LoadPortRight.IsError = true;
                                    _procDevice.RobotArm.IsError = true;
                                    _procJobs._doAbortAutorunThr = true;
                                    _procMain.SendGemError("[Right Loadport] " + strMsg, 242);
                                    NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                }
                            }

                            if (_machineConfig.CorrectionUse && !_MeasurementSeq.CheckWaferRunFinish && _MeasurementSeq.CheckWaferFirst)
                                break;

                            if (_machineConfig.CorrectionUse && _procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            {
                                for (int i = 0; i < _RightFoupInfo.WaferList.Length; i++)
                                {
                                    if (_RightFoupInfo.WaferList[i] != null && _RightFoupInfo.WaferList[i].MeasureOK == 1)
                                    {
                                        _procDevice.Gem.SendS6F11_WAFER_PROCESS_END(_RightFoupInfo.WaferList[i].LoadportId, _RightFoupInfo.WaferList[i].FoupID, _RightFoupInfo.WaferList[i].LotID, _RightFoupInfo.WaferList[i].WaferID, _RightFoupInfo.WaferList[i].SlotNum + 1);
                                    }
                                }
                            }

                            if (_isN2RightUse)
                            {
                                WriteSeqMsg(LOADPORT_ID.RIGHT, "N2 PURGE START", MSG_TYPE.WORK);
                                if (_procDevice.GetRightLoadportN2States() == LOADPORT_N2_STATES.N2_VALVE_OPEN)
                                {
                                    if (_procDevice.DoN2ValveClose(LOADPORT_ID.RIGHT) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Right Close Fail(1510)";
                                        WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                        _procMain.SendGemError("[Right Loadport] " + strMsg, 249);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }

                                if (_RightFoupInfo.N2Recipe.N2FrontUseClose && _RightFoupInfo.N2Recipe.N2RearUseClose)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.RIGHT, N2_VALVE_ID.ALL, _RightFoupInfo.N2Recipe.N2FrontCloseSml, _RightFoupInfo.N2Recipe.N2RearCloseSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Right All Open Fail(1510)";
                                        WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                        _procMain.SendGemError("[Right Loadport] " + strMsg, 269);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                                else if (_RightFoupInfo.N2Recipe.N2FrontUseClose)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.RIGHT, N2_VALVE_ID.FRONT, _RightFoupInfo.N2Recipe.N2FrontCloseSml, _RightFoupInfo.N2Recipe.N2RearCloseSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Right Front Open Fail(1510)";
                                        WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                        _procMain.SendGemError("[Right Loadport] " + strMsg, 270);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                                else if (_RightFoupInfo.N2Recipe.N2RearUseClose)
                                {
                                    if (_procDevice.DoN2PurgeOpen(LOADPORT_ID.RIGHT, N2_VALVE_ID.REAR, _RightFoupInfo.N2Recipe.N2FrontCloseSml, _RightFoupInfo.N2Recipe.N2RearCloseSml) == _FALSE)
                                    {
                                        strMsg = "N2 Purge Right Rear Open Fail(1510)";
                                        WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                        _procMain.SendGemError("[Right Loadport] " + strMsg, 271);
                                        _procJobs._doAbortAutorunThr = true;
                                        NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                    }
                                }
                            }
                            RightTimeReset();
                            NextRightSeq();
                            break;

                        case 1511:
                            if (_procJobs._doAbortAutorunThr && !bRightAborting)
                            {
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }
                            WriteSeqMsg(LOADPORT_ID.RIGHT, "UNLOADING START", MSG_TYPE.WORK);
                            _MeasurementSeq.bNgWafer = false;
                            if (_procDevice._AutoCal)
                                _procDevice._isOnlyCal = true;
                            swRight.Restart();
                            _procJobs.SetLoadedLpms(LOADPORT_ID.RIGHT, false);
                            if (_procDevice.DoUnloadToClampLpm(LOADPORT_ID.RIGHT, _machineConfig.UnloadMappingUse) == _TRUE)
                            {
                                if ((_RightFoupInfo.MeasureOK == 1 || _RightFoupInfo.MeasureOK == 3) || _procMain.ProcJobs.IsRunningAutorun() == _FALSE)
                                {
                                    _procJobs.RightFoupLoading = false;
                                    _RightFoupInfo.WorkingStart = false;
                                    _RightFoupInfo._isCalProcessingCheck = false;
                                    _isRightLast = false;
                                    _RightFoupInfo.RetryCount = 0;
                                    _procMain.FormJobs._frmJobsMain.SetRightLoading("RIGHT\nLOAD", true);
                                    if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                    {
                                        if (_nowRunPort == LOADPORT_ID.RIGHT && (_RightFoupInfo.MeasureOK == 0)) _nowRunPort = LOADPORT_ID.NONE;
                                    }
                                    else
                                    {
                                        if (_nowRunPort == LOADPORT_ID.RIGHT) _nowRunPort = LOADPORT_ID.NONE;
                                    }
                                }

                                if (_machineConfig.UnloadMappingUse)
                                {
                                    if (!_procJobs.bDryRun)
                                        _RightFoupInfo.RunMapdata = _procDevice.GetLoadportMapFromLpm(LOADPORT_ID.RIGHT);
                                    else
                                        _RightFoupInfo.RunMapdata = null;

                                    if (!MappingMatchCheck(LOADPORT_ID.RIGHT))
                                    {
                                        _procJobs.SetLoadedLpms(LOADPORT_ID.RIGHT, false);
                                        strMsg = "Unloading Mapping Data Does Not Match";
                                        WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                        _procMain.SendGemError("[Right Loadport] " + strMsg, 281);
                                        swRight.Stop();
                                        tsRight = swRight.Elapsed;
                                        _procDevice.LpmRightUnLoadingTime = (tsRight.Hours * 3600) + (tsRight.Minutes * 60) + tsRight.Seconds;
                                        _procJobs._doAbortAutorunThr = true;
                                        NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                        break;
                                    }
                                }

                                _procJobs.SetLoadedLpms(LOADPORT_ID.RIGHT, false);

                                if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE)
                                    _procMain.FormJobs._frmJobsMain.SetRightLoading("RIGHT\nLOAD", _procJobs.IsRunningAutorun() == RETURN_CODE._FALSE ? true : _procJobs._procLoadport._nowRunPort != LOADPORT_ID.RIGHT ? true : false);

                                if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE || _procJobs.bGemPass)
                                    _procMain.FormJobs._frmJobsMain.GrpAutorunActions(true);

                                _RightFoupInfo.FoupStatus = Definitions.FOUP_STATUS.UNLOAD_CLAMP;

                                WriteSeqMsg(LOADPORT_ID.RIGHT, "UNLOADING FINISH", MSG_TYPE.WORK);

                                //202312_kovis
                                //if (_RightFoupInfo.PJobList.Count > 0)
                                //    _RightFoupInfo.PJobList.Clear();


                                if (_RightFoupInfo.MeasureOK == 1 || _RightFoupInfo.MeasureOK == 3)
                                {
                                    if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                        _procDevice.Gem.CMSSetCarrierAccessing(LOADPORT_ID.RIGHT.ToString(), 2, _RightFoupInfo.FoupID);

                                    if (!bRightAborting && !_procJobs._doStopAutorunThr && _procJobs.IsRunningAutorun() == _TRUE && RightRepeatCount < _procMain.FormJobs._frmJobsMain.GetNumRepeatRight())
                                    {
                                        _RightFoupInfo.FoupStatus = Definitions.FOUP_STATUS.INPUT;

                                        _RightFoupInfo.MeasureOK = 0;
                                        _RightFoupInfo.WorkingStart = false;

                                        _procJobs.RightFoupLoading = true;
                                        _procMain.FormJobs._frmJobsMain.SetRightLoading("RIGHT\nUNLOAD", false);

                                        RightRepeatCount++;
                                        _procMain.FormJobs._frmJobsMain.SetRepeatCountRight(RightRepeatCount);

                                        _procMain.FormJobs._frmJobsMain.InitDataGrid();
                                        _procMain.FormJobs._frmJobsMain.InitResultGrid();

                                        //_procMain.FormJobs._frmJobsMain.RedrawLpmMapGrid(LOADPORT_ID.RIGHT, MaxSlotCount, _RightFoupInfo);

                                        if (_RightFoupInfo.MeasureRecipe.SortType == WAFER_SORT_TYPE.DOWN_UP) _currRightSlot = 1;
                                        else _currRightSlot = 25;

                                        swRight.Stop();
                                        tsRight = swRight.Elapsed;
                                        _procDevice.LpmRightUnLoadingTime = (tsRight.Hours * 3600) + (tsRight.Minutes * 60) + tsRight.Seconds;
                                        NextRightSeq((int)LOADPORT_SEQ.N501_RUN);
                                        break;
                                    }
                                    else
                                    {
                                        if (_machineConfig.CorrectionUse && _procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                        {
                                            if ((_ArmSeq._ArmUpWaferInfo == null || _ArmSeq._ArmUpWaferInfo.MSC_Wafer) &&
                                                (_ArmSeq._ArmDownWaferInfo == null || _ArmSeq._ArmDownWaferInfo.MSC_Wafer) &&
                                                (_MeasurementSeq._MeasurementWBS1_WaferInfo == null || _MeasurementSeq._MeasurementWBS1_WaferInfo.MSC_Wafer) &&
                                                (_MeasurementSeq._MeasurementWBS2_WaferInfo == null || _MeasurementSeq._MeasurementWBS2_WaferInfo.MSC_Wafer) &&
                                                (_MeasurementSeq._MeasurementMLC_WaferInfo == null || _MeasurementSeq._MeasurementMLC_WaferInfo.MSC_Wafer))
                                            {
                                                Thread.Sleep(500);
                                                // Repeat Test
                                                //int checkRepeat = _procMain.FormJobs._frmJobsMain.GetNumRepeatLeft();
                                                if (RightRepeatCount == 1)
                                                {
                                                    if (_RightFoupInfo.PJobList.Count != 0)
                                                    {
                                                        if (_RightFoupInfo.PJobList.Count > 1)
                                                        {
                                                            _RightFoupInfo.PJobList.ForEach(t =>
                                                            {
                                                                _procDevice.Gem.PJSetState(t.ID, 4);
                                                            });
                                                        }
                                                        else
                                                        {
                                                            string[] test = { _RightFoupInfo.MeasureRecipeName, _RightFoupInfo.FoupID, "2" };
                                                            _procDevice.Gem.updateTest(test);
                                                            _procDevice.Gem.PJSetState(_RightFoupInfo.PJobList[0].ID, 4);
                                                        }
                                                        _procDevice.Gem.SendS6F11_PROCESSING_END();
                                                    }
                                                }
                                            }
                                        }
                                        _RightFoupInfo.RetryCount = 0;
                                        RightRepeatCount = 0;
                                        _procMain.FormJobs._frmJobsMain.SetRepeatCountRight(RightRepeatCount);
                                        _procMain.FormJobs._frmJobsMain.SetNumRepeatRight();

                                        if (_RightFoupInfo.PJobList.Count > 0)
                                            _RightFoupInfo.PJobList.Clear();
                                        if (_RightFoupInfo.RunPJobID.Count > 0)
                                            _RightFoupInfo.RunPJobID.Clear();
                                    }

                                    if (!_machineConfig.CorrectionUse)
                                    {
                                        if (_LeftFoupInfo != null && _LeftFoupInfo.FoupStatus == Definitions.FOUP_STATUS.LOAD)
                                        {
                                        if (!_procDevice._MscRun) _nowRunPort = LOADPORT_ID.LEFT;
                                        else _nowRunPort = LOADPORT_ID.NONE;
                                        }
                                        else _nowRunPort = LOADPORT_ID.NONE;
                                    }
                                    else
                                    {
                                        if (_LeftFoupInfo != null && _LeftFoupInfo.FoupStatus == Definitions.FOUP_STATUS.LOAD)
                                        {
                                            if (!_procDevice._AutoCal) _nowRunPort = LOADPORT_ID.LEFT;
                                            else _nowRunPort = LOADPORT_ID.NONE;
                                        }
                                        else _nowRunPort = LOADPORT_ID.NONE;
                                    }
                                }

                            //조건부 끄기
                            _machineConfig = _procMain.ProcSetup.GetMachineConfig();

                                if (_machineConfig.IonUse)
                                {
                                    if (_procMain.ProcDevice.DioStates.D307_DI_IONIZER1_ALARM)
                                    {
                                        strMsg = "Check The Ionizer1 Alarm";
                                        WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                        _procMain.SendGemError("[Right Loadport] " + strMsg, 856);
                                        //_procJobs._doAbortAutorunThr = true;
                                        //NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                        break;
                                    }
                                    
                                    if (_procMain.ProcDevice.DioStates.D309_DI_IONIZER2_ALARM)
                                    {
                                        strMsg = "Check The Ionizer2 Alarm";
                                        WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                        _procMain.SendGemError("[Right Loadport] " + strMsg, 857);
                                        //_procJobs._doAbortAutorunThr = true;
                                        //NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                        break;
                                    }
                                    
                                    _procDevice.IonizerOn(AXT_BOOLEAN.FALSE);
                                    Thread.Sleep(100);

                                    _procMain.ProcDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_3.DO_IONIZER1_REMOTE, AXT_BOOLEAN.TRUE);
                                    Thread.Sleep(500);
                                    //if (_procMain.ProcDevice.DioStates.D306_DI_IONIZER1_RUN_STATE)
                                    //{
                                    //    strMsg = "Check The Ionizer1 Stop State";
                                    //    WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                    //    _procMain.SendGemError("[Right Loadport] " + strMsg, 860);
                                    //    //_procJobs._doAbortAutorunThr = true;
                                    //    //NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    //    break;
                                    //}
                                    
                                    _procMain.ProcDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_3.DO_IONIZER2_REMOTE, AXT_BOOLEAN.TRUE);
                                    Thread.Sleep(500);
                                    //if (_procMain.ProcDevice.DioStates.D308_DI_IONIZER2_RUN_STATE)
                                    //{
                                    //    strMsg = "Check The Ionizer2 Stop State";
                                    //    WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currLeftSeq);
                                    //    _procMain.SendGemError("[Right Loadport] " + strMsg, 861);
                                    //    //_procJobs._doAbortAutorunThr = true;
                                    //    //NextLeftSeq((int)LOADPORT_SEQ.N301_STOP);
                                    //    break;
                                    //}
                                }

                                _procMain._TowerState.Green_State = SYSTEM_STATE_GREEN.STOP;

                                if (bRightAborting)
                                {
                                    _nowRunPort = LOADPORT_ID.NONE;
                                    NextRightSeq(302);
                                }
                                else
                                {
                                    if (_procJobs.IsRunningAutorun() == _TRUE)
                                    {
                                        if (_RightFoupInfo.MeasureOK == 0 && _machineConfig.MeasureBase == MEASUREMENT_BASE.SLOT_BASE)
                                            NextRightSeq((int)LOADPORT_SEQ.N1301_DOOROPEN);
                                        else
                                        {
                                            //Finish
                                            if (_machineConfig.MeasureRetryUse && _RightFoupInfo.MeasureOK == 3)
                                            {
                                                strMsg = "Foup Measurement Data Error!!";
                                                _procDevice.LoadPortLeft.IsError = true;
                                                _procDevice.LoadPortRight.IsError = true;
                                                _procDevice.RobotArm.IsError = true;
                                                _procJobs._doAbortAutorunThr = true;
                                                _procMain.SendGemError("[Right Loadport] " + strMsg, 242);
                                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                            }
                                            if (_procJobs._doStopAutorunThr)                _procJobs._doAbortAutorunThr = true;
                                            if (!_nextFoup && !_procJobs.LeftFoupLoading)   _procJobs._doFinishAutorunThr = true;

                                            NextRightSeq((int)LOADPORT_SEQ.N501_RUN);
                                        }
                                    }
                                    else
                                    {
                                        NextRightSeq((int)LOADPORT_SEQ.N501_RUN);
                                    }
                                }
                            }
                            else
                            {
                                _procJobs.SetLoadedLpms(LOADPORT_ID.RIGHT, false);
                                strMsg = "Unloading Fail";
                                WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 282);
                                _procJobs._doAbortAutorunThr = true;
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                            }
                            swRight.Stop();
                            tsRight = swRight.Elapsed;
                            _procDevice.LpmRightUnLoadingTime = (tsRight.Hours * 3600) + (tsRight.Minutes * 60) + tsRight.Seconds;
                            break;

                        ////////////////////////////////////////////////////////////////
                        //카세트 보내기 동작(PIO & 유저)
                        ////////////////////////////////////////////////////////////////
                        case (int)LOADPORT_SEQ.N1601_PUT_CASSETTE_PIO:
                            if (_procJobs._doAbortAutorunThr && !bRightAborting)
                            {
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            NextRightSeq();
                            break;

                        case 1602:
                            if (_procJobs._doAbortAutorunThr && !bRightAborting)
                            {
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_procMain.SystemFoupLoadStateRight == SYSTEM_FOUP_LOAD.AUTORUN)
                            {
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_HO_AVAIABLE,     AXT_BOOLEAN.TRUE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_ES,              AXT_BOOLEAN.TRUE);
                                //_procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_2.DO_PIO2_GO_SIGNAL,       AXT_BOOLEAN.TRUE);

                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_L_REQ,           AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_U_REQ,           AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_VA,              AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_READY,           AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_VS_0,            AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_VS_1,            AXT_BOOLEAN.FALSE);

                                if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                {
                                    _procDevice.Gem.SendS6F11_FOUP_READY_TO_UNLOAD(LOADPORT_ID.RIGHT, _RightFoupInfo.FoupID);
                                }
                            }
                            else
                            {
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_HO_AVAIABLE,     AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_ES,              AXT_BOOLEAN.TRUE);
                                //_procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_2.DO_PIO2_GO_SIGNAL,       AXT_BOOLEAN.FALSE);

                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_L_REQ,           AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_U_REQ,           AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_VA,              AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_READY,           AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_VS_0,            AXT_BOOLEAN.FALSE);
                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_VS_1,            AXT_BOOLEAN.FALSE);

                                if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                {
                                    _procDevice.Gem.SendS6F11_FOUP_READY_TO_UNLOAD(LOADPORT_ID.RIGHT, _RightFoupInfo.FoupID);
                                }
                            }
                            RightTimeReset();
                            NextRightSeq(1611);
                            break;

                        case 1611:
                            if (_procJobs._doAbortAutorunThr && !bRightAborting)
                            {
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_procJobs.RightFoupLoading)
                            {
                                if (_nowRunPort == LOADPORT_ID.NONE)
                                {
                                    _procMain.FormJobs._frmJobsMain.InitDataGrid();
                                    _procMain.FormJobs._frmJobsMain.InitResultGrid();
                                }

                                string FoupID = _RightFoupInfo.FoupID;
                                _RightFoupInfo = new FoupInfo();
                                _RightFoupInfo.FoupID = FoupID;
                                NextRightSeq((int)LOADPORT_SEQ.N621_FOUP_CLAMP);
                                break;
                            }

                            outputStatusHo = AXT_BOOLEAN.FALSE;

                            _procDevice.DioMapCtrl.ReadOutBit(DIO_OUTPUT_B1_4.DO_PIO2_HO_AVAIABLE, ref outputStatusHo);
                            if ((outputStatusHo == AXT_BOOLEAN.FALSE && _procMain.SystemFoupLoadStateRight == SYSTEM_FOUP_LOAD.AUTORUN) ||
                                (outputStatusHo == AXT_BOOLEAN.TRUE && _procMain.SystemFoupLoadStateRight == SYSTEM_FOUP_LOAD.MANUAL))
                                NextRightSeq((int)LOADPORT_SEQ.N1601_PUT_CASSETTE_PIO);

                            if (_procMain.SystemFoupLoadStateRight == SYSTEM_FOUP_LOAD.MANUAL)
                            {
                                if (_RightFoupInfo.FoupStatus != Definitions.FOUP_STATUS.UNLOAD)
                                {
                                    if (_procDevice.DoUnloadLpm(LOADPORT_ID.RIGHT) == _TRUE)
                                    {
                                        _isN2RightUse = false;
                                        _RightFoupInfo.FoupStatus = Definitions.FOUP_STATUS.UNLOAD;
                                        break;
                                    }
                                }

                                if ((!_procJobs.bDryRun && !_RightLoadPort.IsFoupOn()) || (_procJobs.bDryRun && !_procJobs.RightFoupOn))   // 자제 미감지
                                {
                                    _procDevice.Gem.CMSSetPIOSignalState("LP2", 7, 0);
                                    
                                    //Gem
                                    if (_procMain.SystemOperatingState != SYSTEM_OPERATION.OFFLINE && !_procJobs.bGemPass)
                                        _procDevice.Gem.SendS6F11_FOUP_REMOVED(LOADPORT_ID.RIGHT, _RightFoupInfo.FoupID);

                                    NextRightSeq(1651);
                                }
                            }
                            else if(_procMain.SystemFoupLoadStateRight == SYSTEM_FOUP_LOAD.AUTORUN)
                            {
                                //Gem
                                if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                {
                                    if (RightTimeOutCheck() > TIMEOUT * 2)   //30간격으로 다시 전송
                                    {
                                        _procDevice.Gem.SendS6F11_FOUP_READY_TO_UNLOAD(LOADPORT_ID.RIGHT, _RightFoupInfo.FoupID);
                                        RightTimeReset();
                                        break;
                                    }
                                }

                                if (!_procDevice.DioStates.D209_DI_PIO2_CS0) break;
                                if (!_procDevice.DioStates.D208_DI_PIO2_Valid) break;

                                if (_procDevice.DoUnloadLpm(LOADPORT_ID.RIGHT) == _TRUE)
                                {
                                    _isN2RightUse = false;
                                    _RightFoupInfo.FoupStatus = Definitions.FOUP_STATUS.UNLOAD;
                                }

                                _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_U_REQ, AXT_BOOLEAN.TRUE);

                                WriteSeqMsg(LOADPORT_ID.RIGHT, "PIO PUT CASSETTE START", MSG_TYPE.WORK);
                                RightTimeReset();
                                NextRightSeq();
                            }
                            break;

                        case 1612:
                            // Time out
                            if (RightTimeOutCheck() > _machineConfig.OhtTp1Timeout)
                            {
                                RightTimeReset();
                                strMsg = "PIO Put Cassette TP1 Time Out";
                                WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 291);
                                _procJobs._doAbortAutorunThr = true;
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (!_procDevice.DioStates.D212_DI_PIO2_TR_REQ) break;

                            _procDevice.Gem.CMSSetPIOSignalState("LP2", 7, 1);
                            _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_READY, AXT_BOOLEAN.TRUE);
                            RightTimeReset();
                            NextRightSeq();
                            break;

                        case 1613:
                            // Time out
                            if (RightTimeOutCheck() > _machineConfig.OhtTp2Timeout)
                            {
                                RightTimeReset();
                                strMsg = "PIO Put Cassette TP2 Time Out";
                                WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 292);
                                _procJobs._doAbortAutorunThr = true;
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (!_procDevice.DioStates.D213_DI_PIO2_Busy) break;
                            //if (!_procDevice.DioStates.D214_DI_PIO2_Compt) break;
                            if (_RightLoadPort.IsFoupOn()) break;

                            _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_U_REQ, AXT_BOOLEAN.FALSE);
                            RightTimeReset();
                            NextRightSeq();
                            break;

                        case 1614:
                            // Time out
                            if (RightTimeOutCheck() > _machineConfig.OhtTp3Timeout)
                            {
                                RightTimeReset();
                                strMsg = "PIO Put Cassette TP3 Time Out";
                                WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 293);
                                _procJobs._doAbortAutorunThr = true;
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_procDevice.DioStates.D213_DI_PIO2_Busy) break;
                            if (_procDevice.DioStates.D212_DI_PIO2_TR_REQ) break;
                            if (!_procDevice.DioStates.D214_DI_PIO2_Compt) break;

                            _procDevice.Gem.CMSSetPIOSignalState("LP2", 7, 0);
                            _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_READY, AXT_BOOLEAN.FALSE);
                            _procDevice.DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_HO_AVAIABLE, AXT_BOOLEAN.FALSE);
                            RightTimeReset();
                            NextRightSeq();
                            break;

                        case 1615:
                            // Time out
                            if (RightTimeOutCheck() > _machineConfig.OhtTp4Timeout)
                            {
                                RightTimeReset();
                                strMsg = "PIO Put Cassette TP4 Time Out";
                                WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 294);
                                _procJobs._doAbortAutorunThr = true;
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_procDevice.DioStates.D208_DI_PIO2_Valid) break;
                            if (_procDevice.DioStates.D209_DI_PIO2_CS0) break;
                            if (_procDevice.DioStates.D214_DI_PIO2_Compt) break;

                            //Gem
                            if (_procMain.SystemOperatingState != SYSTEM_OPERATION.OFFLINE && _procMain.SystemFoupLoadStateRight == SYSTEM_FOUP_LOAD.AUTORUN && !_procJobs.bGemPass)
                                _procDevice.Gem.SendS6F11_FOUP_REMOVED(LOADPORT_ID.RIGHT, _RightFoupInfo.FoupID);

                            WriteSeqMsg(LOADPORT_ID.RIGHT, "PIO PUT CASSETTE FINISH", MSG_TYPE.WORK);

                            RightTimeReset();
                            NextRightSeq(1651);
                            break;

                        //데이터 저장 / 클리어
                        case 1651:
                            _RightFoupInfo = null;
                            if(_LeftFoupInfo == null)   _procMain._TowerState.Yellow_State = SYSTEM_STATE_YELLOW.FOUP_NO;

                            gridViewRight = _procMain.FormJobs._frmJobsMain.GetGridViewObject(LOADPORT_ID.RIGHT);
                            if (gridViewRight.InvokeRequired)
                            {
                                gridViewRight.Invoke(new System.Windows.Forms.MethodInvoker(() =>
                                {
                                    WinFormUtils.CreateMapGridCheck(gridViewRight, MaxSlotCount, true);
                                }));
                            }

                            _procMain.FormJobs._frmJobsMain.SetNumRepeatRight();
                            _procMain.FormJobs._frmJobsMain.SetRightMeasureRecipe("");

                            //Gem
                            if (_procMain.SystemOperatingState != SYSTEM_OPERATION.OFFLINE && _procMain.SystemFoupLoadStateRight == SYSTEM_FOUP_LOAD.AUTORUN && !_procJobs.bGemPass)
                            {
                                _procDevice.Gem.SendS6F11_FOUP_READY_TO_LOAD(LOADPORT_ID.RIGHT);
                            }

                            NextRightSeq();
                            break;

                        case 1652:
                            if (_nowRunPort == LOADPORT_ID.NONE)
                            {
                                _procMain.FormJobs._frmJobsMain.InitDataGrid();
                                _procMain.FormJobs._frmJobsMain.InitResultGrid();
                            }
                            _procMain.FormJobs._frmJobsMain.SetRfid(LOADPORT_ID.RIGHT, "");
                            _procMain.FormJobs._frmJobsMain.SetLotId(LOADPORT_ID.RIGHT, "");
                            NextRightSeq((int)LOADPORT_SEQ.N501_RUN);
                            break;

                        ////////////////////////////////////////////////////////////////
                        //웨이퍼 보내기 동작
                        ////////////////////////////////////////////////////////////////
                        case (int)LOADPORT_SEQ.N1801_PUT_WAFER:
                            if (_procJobs._doAbortAutorunThr && !bRightAborting)
                            {
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_procJobs.IsLoadedRightModules() == _FALSE)
                            {
                                strMsg = "Is Not Loaded(1801)";
                                WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 243);
                                _procJobs._doAbortAutorunThr = true;
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            RightTimeReset();
                            NextRightSeq();
                            break;

                        case 1802:
                            if (_procJobs._doAbortAutorunThr && !bRightAborting)
                            {
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (RightTimeOutCheck() > TIMEOUT * 50)
                            {
                                RightTimeReset();
                                strMsg = "Carrier Not Access";
                                WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR, _currRightSeq);
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 235);
                                _procJobs._doAbortAutorunThr = true;
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            {
                                if (_RightFoupInfo.CarrierInfo.CarrierAccessingStatus != CARRIER_ACCESSING_STATUS.CARRIER_ACCESSING_INACCESS) break;
                            }

                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            {
                                if (_RightFoupInfo.RunPJobID == null || _RightFoupInfo.RunPJobID.Count == 0) break;
                            }

                            //if (_procDevice._MscRun && (_procDevice._nMscNowCount < _procDevice._nMscTotalCount))
                            //{
                            //    if ((_ArmSeq._ArmUpWaferInfo != null && _ArmSeq._ArmUpWaferInfo.LoadportId == LOADPORT_ID.RIGHT && _ArmSeq._ArmUpWaferInfo.LastWafer) ||
                            //        (_ArmSeq._ArmDownWaferInfo != null && _ArmSeq._ArmDownWaferInfo.LoadportId == LOADPORT_ID.RIGHT && _ArmSeq._ArmDownWaferInfo.LastWafer) ||
                            //        (_MeasurementSeq._MeasurementWBS1_WaferInfo != null && _MeasurementSeq._MeasurementWBS1_WaferInfo.LoadportId == LOADPORT_ID.RIGHT && _MeasurementSeq._MeasurementWBS1_WaferInfo.LastWafer) ||
                            //        (_MeasurementSeq._MeasurementWBS2_WaferInfo != null && _MeasurementSeq._MeasurementWBS2_WaferInfo.LoadportId == LOADPORT_ID.RIGHT && _MeasurementSeq._MeasurementWBS2_WaferInfo.LastWafer) ||
                            //        (_MeasurementSeq._MeasurementMLC_WaferInfo != null && _MeasurementSeq._MeasurementMLC_WaferInfo.LoadportId == LOADPORT_ID.RIGHT && _MeasurementSeq._MeasurementMLC_WaferInfo.LastWafer))
                            //    {

                            //    }
                            //    else
                            //        break;
                            //}

                            //if (!_procJobs.RightFoupLoading)
                            //    NextRightSeq((int)LOADPORT_SEQ.N1501_UNLOADING);

                            if (_nowRunPort != LOADPORT_ID.RIGHT)
                            {
                                NextRightSeq((int)LOADPORT_SEQ.N1401_DOORCLOSE);
                                break;
                            }
                            //if (_nowRunPort != LOADPORT_ID.RIGHT) break;

                            _RightlistCheckedSlots = _procMain.ProcJobs.GetListWaferCheckedFromGridView(LOADPORT_ID.RIGHT);
                            NextRightSeq();
                            break;

                        case 1803:
                            if (_procJobs._doAbortAutorunThr && !bRightAborting)
                            {
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_currRightSlot > MaxSlotCount || _currRightSlot < DEF_MACHINE.LPM_MIN_SLOTS)
                            {
                                int waferCount = 0;

                                // Wafer가 Stage에 있으면
                                if (_ArmSeq._ArmUpWaferInfo != null && _ArmSeq._ArmUpWaferInfo.LoadportId == LOADPORT_ID.RIGHT) waferCount++;
                                if (_ArmSeq._ArmDownWaferInfo != null && _ArmSeq._ArmDownWaferInfo.LoadportId == LOADPORT_ID.RIGHT) waferCount++;
                                if (_MeasurementSeq._MeasurementWBS1_WaferInfo != null && _MeasurementSeq._MeasurementWBS1_WaferInfo.LoadportId == LOADPORT_ID.RIGHT) waferCount++;
                                if (_MeasurementSeq._MeasurementWBS2_WaferInfo != null && _MeasurementSeq._MeasurementWBS2_WaferInfo.LoadportId == LOADPORT_ID.RIGHT) waferCount++;
                                if (_MeasurementSeq._MeasurementMLC_WaferInfo != null && _MeasurementSeq._MeasurementMLC_WaferInfo.LoadportId == LOADPORT_ID.RIGHT) waferCount++;

                                if (_machineConfig.CorrectionUse)
                                    _procDevice._MscRun = true;

                                if (waferCount > 0)
                                {
                                    if (_procJobs._doStopAutorunThr) _nextFoup = false;
                                    else if (_machineConfig.WaitNextFoup && _LeftFoupInfo != null && _LeftFoupInfo.MeasureOK == 0 && _procJobs.LeftFoupLoading) _nextFoup = true;
                                    else _nextFoup = false;

                                    NextRightSeq((int)LOADPORT_SEQ.N801_GET_WAFER);
                                }
                                else
                                {
                                    //_nowRunPort = LOADPORT_ID.NONE;

                                    _nextFoup = false;
                                    _RightLastCheck = false;
                                    if (_machineConfig.MeasureRetryUse)
                                    {
                                        for (int i = 0; i < _RightFoupInfo.WaferList.Length; i++)
                                        {
                                            if (_RightFoupInfo.WaferList[i] == null) continue;
                                            if (_RightFoupInfo.WaferList[i].MeasureOK == 2)
                                            {
                                                if (_RightFoupInfo.RetryCount < _machineConfig.MeasureRetryCount)
                                                {
                                                    _RightFoupInfo.MeasureOK = 2;
                                                    break;
                                                }
                                                else
                                                {
                                                    _RightFoupInfo.MeasureOK = 3;
                                                    break;
                                                }
                                            }

                                            if (i == _RightFoupInfo.WaferList.Length - 1)
                                                _RightFoupInfo.MeasureOK = 1;
                                        }
                                    }
                                    else
                                        _RightFoupInfo.MeasureOK = 1;

                                    if (_RightFoupInfo.MeasureOK == 0) _RightFoupInfo.MeasureOK = 1;

                                    NextRightSeq((int)LOADPORT_SEQ.N501_RUN);
                                }
                                break;
                            }

                            if (!_RightFoupInfo.WorkingStart)
                                SetStartLastWafer(LOADPORT_ID.RIGHT, _RightlistCheckedSlots);

                            if (_machineConfig.CorrectionUse && _RightFirstCheck)
                            {
                                _procDevice._MscRun = true;
                                if (!_ArmSeq.bLpmGetStart)
                                    break;

                                _RightFirstCheck = false;
                            }

                            if (_procDevice.CheckPreGetWafer(ROBOT_STAGES_NAME.LOADPORT_RIGHT, _currRightSlot, false, _RightFoupInfo, _RightlistCheckedSlots) == _TRUE)
                            {
                                 _RightWaferInfo = _RightFoupInfo.WaferList[_currRightSlot - 1];

                                //202312_kovis
                                for (int i = 0; i < _RightFoupInfo.PJobList.Count; i++)
                                {
                                    //if (_RightFoupInfo.RunPJobID[i] == _RightFoupInfo.PJobList[i].ID)
                                    //{
                                        _RightWaferInfo.PJobInfo = _RightFoupInfo.PJobList[i];

                                        _RightFoupInfo.MeasureRecipeName = _RightFoupInfo.PJobList[i].RcpID;
                                    //}


                                    if (_RightFoupInfo.PJobList[i].ID.Contains(_RightWaferInfo.LotID)) break;
                                }

                                //202312_kovis
                                _RightFoupInfo.MeasureRecipe = _procMain.ProcRecipe.GetMeasureRecipeModel(_RightFoupInfo.MeasureRecipeName);


                                _RightFoupInfo.WaferList[_currRightSlot - 1] = null;
                                _RightWaferInfo.PosInfo = WAFER_POS_INFO.LOADPORT_RIGHT;
                                _RightWaferInfo.WaferStatus = SLOT_STATUS.WORKING;




                                if (_RightWaferInfo.MeasureOK == 2)
                                {
                                    _RightWaferInfo.WBS1_AlignOK = false;
                                    _RightWaferInfo.WBS1_TimeOK = false;
                                    _RightWaferInfo.WBS2_TimeOK = false;
                                    _RightWaferInfo.MeasureOK = 0;
                                    _RightWaferInfo.AlignSeqNum = 0;
                                    _RightWaferInfo.LastWafer = false;
                                    _RightWaferInfo.AlignRemainNum = _RightWaferInfo.MeasureRecipe.Wbs1SeqNo + _RightWaferInfo.MeasureRecipe.Wbs2SeqNo;

                                    for (int i = 0; i < _RightFoupInfo.WaferList.Length; i++)
                                    {
                                        if (_RightFoupInfo.WaferList[i] == null) continue;
                                        if (_RightFoupInfo.WaferList[i].MeasureOK == 2)
                                        {
                                            _RightWaferInfo.LastWafer = false;
                                            break;
                                        }
                                        else if (i == _RightFoupInfo.WaferList.Length - 1)
                                        {
                                            _RightWaferInfo.LastWafer = true;
                                            break;
                                        }
                                    }
                                }

                                _RightLoadportCommunication = LOADPORT_RIGHT_COMMUNICATION.LOADPORT_RIGHT_PUT_READY;
                                NextRightSeq(1811);
                            }
                            else
                                _currRightSlot = GetNextSlot(LOADPORT_ID.RIGHT, _currRightSlot, _RightFoupInfo);
                            break;

                        case 1811:
                            if (_procJobs._doAbortAutorunThr && !bRightAborting)
                            {
                                _RightLoadportCommunication = LOADPORT_RIGHT_COMMUNICATION.LOADPORT_RIGHT_NONE;
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                _procDevice.Gem.SendS6F11_WAFER_OUT_OF_FOUP(_RightWaferInfo.LoadportId, _RightWaferInfo.FoupID, _RightWaferInfo.LotID, _RightWaferInfo.WaferID, _RightWaferInfo.SlotNum + 1);

                            if (!_RightFoupInfo.WorkingStart)
                            {
                                _RightFoupInfo.WorkingStart = true;
                                _procMain.FormJobs._frmJobsMain.SetRightLoading("RIGHT\nUNLOAD", false);

                                //Gem
                                if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                    _procDevice.Gem.SendS6F11_PROCESSING_START(LOADPORT_ID.RIGHT, _RightFoupInfo.FoupID, _RightFoupInfo.LotID, _RightFoupInfo.MeasureRecipe.RecipeName);
                            }

                            NextRightSeq();
                            break;

                        case 1812:
                            if (_procJobs._doAbortAutorunThr && !bRightAborting)
                            {
                                _RightLoadportCommunication = LOADPORT_RIGHT_COMMUNICATION.LOADPORT_RIGHT_NONE;
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            var ArmInWafer = _procDevice.GetCurrentWaferPosRobot();
                            ArmUseState = _machineConfig.GetArmUseState();
                            if ((!ArmUseState[(int)ROBOT_ARM_ID.UP] || !ArmUseState[(int)ROBOT_ARM_ID.DOWN])|| (_ArmSeq._ArmUpWaferInfo != null && _ArmSeq._ArmDownWaferInfo != null))
                            {
                                if (!_ArmSeq.CommunicationInterlock && (_ArmSeq._RunArm == ROBOT_ARM_ID.UP ? _ArmSeq.UpMeasureCheck() : _ArmSeq.DownMeasureCheck()))
                                {
                                    /*wbs1 lmc 타임체크 우선순위 추가*/
                                    _RightWaferInfo.WaferStatus = SLOT_STATUS.IN_WAFER;
                                    _RightFoupInfo.WaferList[_currRightSlot - 1] = _RightWaferInfo;
                                    _RightWaferInfo = null;
                                    NextRightSeq((int)LOADPORT_SEQ.N801_GET_WAFER);
                                    break;
                                }
                            }
                            else
                            {
                                if (_ArmSeq.CommunicationInterlock && _ArmSeq._ArmCommunication >= ARM_COMMUNICATION.ARM1_GET_MEASUREMENT_WBS1_READY) break;
                                else if (!_ArmSeq.CommunicationInterlock && _ArmSeq.DownMeasureCheck())
                                {
                                    /*wbs1 lmc 타임체크 우선순위 추가*/
                                    _RightWaferInfo.WaferStatus = SLOT_STATUS.IN_WAFER;
                                    _RightFoupInfo.WaferList[_currRightSlot - 1] = _RightWaferInfo;
                                    _RightWaferInfo = null;
                                    NextRightSeq((int)LOADPORT_SEQ.N801_GET_WAFER);
                                    break;
                                }
                            }

                            if (_ArmSeq._RunArm != ROBOT_ARM_ID.UP && _ArmSeq._RunArm != ROBOT_ARM_ID.DOWN) break;

                            if ((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM1_GET_RIGHT_LOADPORT_READY) ||
                                (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM2_GET_RIGHT_LOADPORT_READY))
                                break;

                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                _procDevice.Gem.SendS6F11_WAFER_PROCESS_START(_RightWaferInfo.LoadportId, _RightWaferInfo.FoupID, _RightWaferInfo.LotID, _RightWaferInfo.WaferID, _RightWaferInfo.SlotNum + 1);

                            WriteSeqMsg(LOADPORT_ID.RIGHT, "LP2 TO ARM PUT WAFER START" + _procJobs.WaferInfo(_RightWaferInfo), MSG_TYPE.WORK);
                            _RightWaferInfo.Time.ARM_LpmToRobot_Move_StartTime = DateTime.Now.ToString("yyyyMMddHHmmssff");

                            NextRightSeq();
                            break;

                        case 1813:
                            if (_procJobs._doAbortAutorunThr && !bRightAborting && (_ArmSeq.bAborting || _ArmSeq._currArmSeq == 0))
                            {
                                _RightLoadportCommunication = LOADPORT_RIGHT_COMMUNICATION.LOADPORT_RIGHT_NONE;
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }
                            if ((_ArmSeq._RunArm == ROBOT_ARM_ID.UP && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM1_GET_RIGHT_LOADPORT_FINISH) ||
                                (_ArmSeq._RunArm == ROBOT_ARM_ID.DOWN && _ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM2_GET_RIGHT_LOADPORT_FINISH))
                                break;

                            _RightLoadportCommunication = LOADPORT_RIGHT_COMMUNICATION.LOADPORT_RIGHT_PUT_FINISH;
                            _RightWaferInfo.Time.ARM_LpmToRobot_Move_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");

                            gridViewRight = _procMain.FormJobs._frmJobsMain.GetGridViewObject(LOADPORT_ID.RIGHT);
                            if (gridViewRight.InvokeRequired)
                            {
                                gridViewRight.Invoke(new System.Windows.Forms.MethodInvoker(() =>
                                {
                                    WinFormUtils.ReDrawAutoMapData(gridViewRight, _currRightSlot, _RightWaferInfo);
                                }));
                            }

                            _RightFoupInfo.Mapdata[_currRightSlot - 1] = SLOT_STATUS.WORKING;

                            //202312_kovis
                            if (_RightFoupInfo.PJobList.Count > 1)
                            {
                                _procMain.FormJobs._frmJobsMain.Invoke(new System.Windows.Forms.MethodInvoker(() =>
                                {
                                    _procMain.FormJobs._frmJobsMain.SetRightMeasureRecipe(_RightFoupInfo.MeasureRecipeName);
                                }));

                                _procMain.FormJobs._frmJobsMain.SetLotId(LOADPORT_ID.RIGHT, _RightWaferInfo.LotID);
                            }

                          

                            if (_ArmSeq._RunArm == ROBOT_ARM_ID.UP)
                            {
                                //Wafer Info
                                _ArmSeq._ArmUpWaferInfo = _RightWaferInfo;
                                _ArmSeq._ArmUpWaferInfo.PosInfo = WAFER_POS_INFO.ARM_UP;
                                _RightWaferInfo = null;
                            }
                            else
                            {
                                //Wafer Info
                                _ArmSeq._ArmDownWaferInfo = _RightWaferInfo;
                                _ArmSeq._ArmDownWaferInfo.PosInfo = WAFER_POS_INFO.ARM_DOWN;
                                _RightWaferInfo = null;
                            }

                            NextRightSeq();
                            break;

                        case 1814:
                            if (_procJobs._doAbortAutorunThr && !bRightAborting)
                            {
                                _RightLoadportCommunication = LOADPORT_RIGHT_COMMUNICATION.LOADPORT_RIGHT_NONE;
                                NextRightSeq((int)LOADPORT_SEQ.N301_STOP);
                                break;
                            }

                            if (_ArmSeq._ArmCommunication != ARM_COMMUNICATION.ARM_NONE) break;
                            if (_ArmSeq.CommunicationInterlock) break;

                            _RightLoadportCommunication = LOADPORT_RIGHT_COMMUNICATION.LOADPORT_RIGHT_NONE;
                            WriteSeqMsg(LOADPORT_ID.RIGHT, "LP2 TO ARM PUT WAFER FINISH" + _procJobs.WaferInfo(_ArmSeq._RunArm == ROBOT_ARM_ID.UP ? _ArmSeq._ArmUpWaferInfo : _ArmSeq._ArmDownWaferInfo), MSG_TYPE.WORK);

                            if (_machineConfig.MeasureBase == MEASUREMENT_BASE.SLOT_BASE)
                                NextRightSeq((int)LOADPORT_SEQ.N1401_DOORCLOSE);
                            else
                                NextRightSeq((int)LOADPORT_SEQ.N501_RUN);
                            break;
                    }

                    Thread.Sleep(10);

                    if (_procMain.IsShuttingDownProg)
                    {
                        if (_RightFoupInfo != null && _RightFoupInfo.FoupStatus != Definitions.FOUP_STATUS.UNLOAD)
                        {
                            if (_procDevice.DoUnloadLpm(LOADPORT_ID.RIGHT) == _TRUE)
                                _RightFoupInfo.FoupStatus = Definitions.FOUP_STATUS.UNLOAD;
                        }
                        break;
                    }
                }
            }
            catch(Exception ex)
            {
                string strMsg = string.Format("Sequence Error({0})" + ex.ToString(), _currRightSeq);
                WriteSeqMsg(LOADPORT_ID.RIGHT, strMsg, MSG_TYPE.ERROR);
                _procMain.SendGemError("[Right Loadport] " + strMsg, 299);
            }
        }

        double LeftDoorOpenAndMappingEndTimeOutCheck()
        {
            return (DateTime.Now - dtLeftMappingEndTime).TotalSeconds;
        }
        double RightDoorOpenAndMappingEndTimeOutCheck()
        {
            return (DateTime.Now - dtRightMappingEndTime).TotalSeconds;
        }

        double RfidLeftReadTimeOutCheck()
        {
            return (DateTime.Now - dtRfidLeftReadStartTime).TotalSeconds;
        }

        double RfidRightReadTimeOutCheck()
        {
            return (DateTime.Now - dtRfidRightReadStartTime).TotalSeconds;
        }

        double LeftTimeOutCheck()
        {
            return (DateTime.Now - dtLeftStartTime).TotalSeconds;
        }

        double RightTimeOutCheck()
        {
            return (DateTime.Now - dtRightStartTime).TotalSeconds;
        }

        void LeftTimeReset()
        {
            dtLeftStartTime = DateTime.Now;
        }

        void RightTimeReset()
        {
            dtRightStartTime = DateTime.Now;
        }

        private string GetMapData(SLOT_STATUS[] slot_status)
        {
            string strMapdata = string.Empty;
            for (int i = 0; i < slot_status.Length; i++)
            {
                if (slot_status[i] == SLOT_STATUS.NO_WAFER)
                    strMapdata += "1";
                else if (slot_status[i] == SLOT_STATUS.IN_WAFER)
                    strMapdata += "3";
                else if (slot_status[i] == SLOT_STATUS.WAFER_CROSS)
                    strMapdata += "5";
                else if (slot_status[i] == SLOT_STATUS.WAFER_DOUBLE)
                    strMapdata += "4";
            }

            return strMapdata;
        }

        private int GetNextSlot(LOADPORT_ID loadportId, int currSlot, FoupInfo carrierInfo)
        {
            int nextSlot = 0;

            try
            {
                if (carrierInfo.MeasureRecipe.SortType == WAFER_SORT_TYPE.DOWN_UP) nextSlot = currSlot + 1;
                else nextSlot = currSlot - 1;

                while (true)
                {
                    if (nextSlot > carrierInfo.Mapdata.Length || nextSlot < 1)
                        return -1;

                    if (carrierInfo.Mapdata[nextSlot - 1] == SLOT_STATUS.IN_WAFER)
                        break;

                    if (carrierInfo.MeasureRecipe.SortType == WAFER_SORT_TYPE.DOWN_UP) nextSlot++;
                    else nextSlot--;
                }

                return nextSlot;
            }
            catch
            {
                string strMsg = "Next Slot Error";
                WriteSeqMsg(loadportId, strMsg, MSG_TYPE.ERROR);
                return -1;
            }
        }

        private bool MappingMatchCheck(LOADPORT_ID loadportId)
        {
            if (loadportId == LOADPORT_ID.LEFT)
            {
                if (_LeftFoupInfo.RunMapdata == null)
                {
                    if (!_procJobs.bDryRun)
                        return false;
                }
                else
                {
                    for (int i = 0; i < MaxSlotCount; i++)
                    {
                        if (_LeftFoupInfo.Mapdata[i] != _LeftFoupInfo.RunMapdata[i])
                            return false;
                    }
                }
            }
            else
            {
                if (_RightFoupInfo.RunMapdata == null)
                {
                    if (!_procJobs.bDryRun)
                        return false;
                }
                else
                {
                    for (int i = 0; i < MaxSlotCount; i++)
                    {
                        if (_RightFoupInfo.Mapdata[i] != _RightFoupInfo.RunMapdata[i])
                            return false;
                    }
                }
            }
            return true;
        }

        private void SetStartLastWafer(LOADPORT_ID Port, bool[] listCheckedSlots)
        {
            FoupInfo foupInfo = null;
            int startIndex = -1;
            int lastIndex = -1;
            bool check = false;

            if (Port == LOADPORT_ID.LEFT) foupInfo = _LeftFoupInfo;
            else if (Port == LOADPORT_ID.RIGHT) foupInfo = _RightFoupInfo;

            if (foupInfo.MeasureRecipe.SortType == WAFER_SORT_TYPE.DOWN_UP)
            {
                for (int i = 0; i < listCheckedSlots.Length; i++)
                {
                    check = false;
                    if (startIndex == -1 && listCheckedSlots[i] && foupInfo.WaferList[i] != null) startIndex = i;

                    for (int j = i + 1; j < listCheckedSlots.Length; j++)
                    {
                        if (listCheckedSlots[j] && foupInfo.WaferList[j] != null) { check = true; break; }
                    }
                    if (check) continue;

                    if (lastIndex == -1 && listCheckedSlots[i] && foupInfo.WaferList[i] != null) lastIndex = i;
                }

                if (startIndex != -1)
                    foupInfo.WaferList[startIndex].StartWafer = true;

                if (lastIndex != -1)
                    foupInfo.WaferList[lastIndex].LastWafer = true;
            }
            else
            {
                for (int i = listCheckedSlots.Length - 1; i >= 0; i--)
                {
                    check = false;
                    if (startIndex == -1 && listCheckedSlots[i] && foupInfo.WaferList[i] != null) startIndex = i;

                    for (int j = i - 1; j >= 0; j--)
                    {
                        if (listCheckedSlots[j] && foupInfo.WaferList[j] != null) { check = true; break; }
                    }
                    if (check) continue;

                    if (lastIndex == -1 && listCheckedSlots[i] && foupInfo.WaferList[i] != null) lastIndex = i;
                }

                if (startIndex != -1)
                    foupInfo.WaferList[startIndex].StartWafer = true;

                if (lastIndex != -1)
                    foupInfo.WaferList[lastIndex].LastWafer = true;
            }
        }

        private void NextLeftSeq(int next = -1)
        {
            if (next < 0)
                _currLeftSeq++;
            else
                _currLeftSeq = next;
        }

        private void NextRightSeq(int next = -1)
        {
            if (next < 0)
                _currRightSeq++;
            else
                _currRightSeq = next;
        }

        private void WriteSeqMsg(LOADPORT_ID loadport, string msg, MSG_TYPE msg_Type, int currSequence = 0)
        {
            if (loadport == LOADPORT_ID.LEFT)
            {
                if (currSequence == 0)  WriteLog(string.Format("LEFT LOADPORT : {0}", msg),                       TYPE.AUTO, msg_Type);
                else                    WriteLog(string.Format("LEFT LOADPORT({0}) : {1}", currSequence, msg),    TYPE.AUTO, msg_Type);
            }
            else
            {
                if (currSequence == 0)  WriteLog(string.Format("RIGHT LOADPORT : {0}", msg),                      TYPE.AUTO, msg_Type);
                else                    WriteLog(string.Format("RIGHT LOADPORT({0}) : {1}", currSequence, msg),   TYPE.AUTO, msg_Type);
            }
        }

        private string GetNextRecipe(LOADPORT_ID loadport, string foupID, string lotID)
        {
            string ret = "";

            if (loadport == LOADPORT_ID.LEFT)
            {
                for (int n = 0; n < _LeftFoupInfo.PJobList.Count; n++)
                {
                    if (_LeftFoupInfo.PJobList.Count == n + 1) break;

                    if (_LeftFoupInfo.PJobList[n].MeterialInfo.CarrierID == foupID && _LeftFoupInfo.PJobList[n].ID.Contains(lotID))
                    {
                        ret = _LeftFoupInfo.PJobList[n + 1].RcpID;
                        break;
                    }
                }
            }
            else
            {
                for (int n = 0; n < _RightFoupInfo.PJobList.Count; n++)
                {
                    if (_RightFoupInfo.PJobList.Count == n + 1) break;

                    if (_RightFoupInfo.PJobList[n].MeterialInfo.CarrierID == foupID && _RightFoupInfo.PJobList[n].ID.Contains(lotID))
                    {
                        ret = _RightFoupInfo.PJobList[n + 1].RcpID;
                        break;
                    }
                }
            }
            return ret;
        }
        //202312_kovis
        private string GetRecipe(LOADPORT_ID loadport, string foupID, string lotID)
        {
            try
            {
                string ret = "";

                if (loadport == LOADPORT_ID.LEFT)
                {
                    for (int n = 0; n < _LeftFoupInfo.PJobList.Count; n++)
                    {
                        if (_LeftFoupInfo.PJobList[n].MeterialInfo.CarrierID == foupID && _LeftFoupInfo.PJobList[n].ID.Contains(lotID))
                        {
                            ret = _LeftFoupInfo.PJobList[n].RcpID;
                            break;
                        }
                    }
                }
                else if (loadport == LOADPORT_ID.RIGHT)
                {
                    for (int n = 0; n < _RightFoupInfo.PJobList.Count; n++)
                    {
                        if (_RightFoupInfo.PJobList[n].MeterialInfo.CarrierID == foupID && _RightFoupInfo.PJobList[n].ID.Contains(lotID))
                        {
                            ret = _RightFoupInfo.PJobList[n].RcpID;
                            break;
                        }
                    }
                }
                return ret;
            }
            catch (Exception ex)
            {
                string strMsg = "Get Recipe Error"+ ex.ToString();
                WriteSeqMsg(loadport, strMsg, MSG_TYPE.ERROR);
                return String.Empty;
            }
        }
        public FoupInfo GetFoupInfo(string foupInfo)
        {
            FoupInfo fRet;
            if (foupInfo == "LP1")
                fRet = _LeftFoupInfo;
            else
                fRet = _RightFoupInfo;
            return fRet;
        }
    }
}
