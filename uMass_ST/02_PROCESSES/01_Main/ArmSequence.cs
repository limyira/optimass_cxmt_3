using System;
using System.Threading;
using System.Diagnostics;

using uMass_ST.Libraries;
using uMass_ST.Definitions;
using uMass_ST.Utilities;

using static uMass_ST.Utilities.Log;
using static uMass_ST.Definitions.RETURN_CODE;

namespace uMass_ST.Processes
{
    public enum ARM_SEQ : int
    {
        N000_END = 0,

        N201_PAUSE = 201,

        N301_STOP = 301,        //STOP 동작

        N501_RUN = 501,        //RUN 동작(조건대기)

        // 받기
        N601_GET = 601,

        //보내기
        N701_PUT = 701,

        N1001_LOADPORT_GET = 1001,
        N1101_MEASUREMENT_WBS1_GET = 1101,       //얼라인 & 온도
        N1201_MEASUREMENT_MSC_GET = 1201,       //마스터
        N1301_MEASUREMENT_WBS2_GET = 1301,       //얼라인
        N1401_MEASUREMENT_MLC_GET = 1401,       //측정

        N2001_LOADPORT_PUT = 2001,
        N2101_MEASUREMENT_WBS1_PUT = 2101,       //얼라인 & 온도
        N2201_MEASUREMENT_MSC_PUT = 2201,       //마스터
        N2301_MEASUREMENT_WBS2_PUT = 2301,       //얼라인
        N2401_MEASUREMENT_MLC_PUT = 2401,       //측정

        Nxx_MAX,
    }

    public enum ARM_COMMUNICATION : int
    {
        ARM_NONE = 0,

        ARM1_GET_LEFT_LOADPORT_READY,
        ARM1_GET_LEFT_LOADPORT_FINISH,
        ARM1_GET_RIGHT_LOADPORT_READY,
        ARM1_GET_RIGHT_LOADPORT_FINISH,
        ARM1_GET_MEASUREMENT_WBS1_READY,
        ARM1_GET_MEASUREMENT_WBS1_FINISH,
        ARM1_GET_MEASUREMENT_MSC_READY,
        ARM1_GET_MEASUREMENT_MSC_FINISH,
        ARM1_GET_MEASUREMENT_WBS2_READY,
        ARM1_GET_MEASUREMENT_WBS2_FINISH,
        ARM1_GET_MEASUREMENT_MLC_READY,
        ARM1_GET_MEASUREMENT_MLC_FINISH,

        ARM2_GET_LEFT_LOADPORT_READY = 51,
        ARM2_GET_LEFT_LOADPORT_FINISH,
        ARM2_GET_RIGHT_LOADPORT_READY,
        ARM2_GET_RIGHT_LOADPORT_FINISH,
        ARM2_GET_MEASUREMENT_WBS1_READY,
        ARM2_GET_MEASUREMENT_WBS1_FINISH,
        ARM2_GET_MEASUREMENT_MSC_READY,
        ARM2_GET_MEASUREMENT_MSC_FINISH,
        ARM2_GET_MEASUREMENT_WBS2_READY,
        ARM2_GET_MEASUREMENT_WBS2_FINISH,
        ARM2_GET_MEASUREMENT_MLC_READY,
        ARM2_GET_MEASUREMENT_MLC_FINISH,

        ARM1_PUT_LEFT_LOADPORT_READY = 101,
        ARM1_PUT_LEFT_LOADPORT_FINISH,
        ARM1_PUT_RIGHT_LOADPORT_READY,
        ARM1_PUT_RIGHT_LOADPORT_FINISH,
        ARM1_PUT_MEASUREMENT_WBS1_READY,
        ARM1_PUT_MEASUREMENT_WBS1_FINISH,
        ARM1_PUT_MEASUREMENT_MSC_READY,
        ARM1_PUT_MEASUREMENT_MSC_FINISH,
        ARM1_PUT_MEASUREMENT_WBS2_READY,
        ARM1_PUT_MEASUREMENT_WBS2_FINISH,
        ARM1_PUT_MEASUREMENT_MLC_READY,
        ARM1_PUT_MEASUREMENT_MLC_FINISH,

        ARM2_PUT_LEFT_LOADPORT_READY = 151,
        ARM2_PUT_LEFT_LOADPORT_FINISH,
        ARM2_PUT_RIGHT_LOADPORT_READY,
        ARM2_PUT_RIGHT_LOADPORT_FINISH,
        ARM2_PUT_MEASUREMENT_WBS1_READY,
        ARM2_PUT_MEASUREMENT_WBS1_FINISH,
        ARM2_PUT_MEASUREMENT_MSC_READY,
        ARM2_PUT_MEASUREMENT_MSC_FINISH,
        ARM2_PUT_MEASUREMENT_WBS2_READY,
        ARM2_PUT_MEASUREMENT_WBS2_FINISH,
        ARM2_PUT_MEASUREMENT_MLC_READY,
        ARM2_PUT_MEASUREMENT_MLC_FINISH,
    }

    public class ArmSequence
    {
        private ProcessMain _procMain;
        private ProcessJobs _procJobs;
        private ProcessDevice _procDevice;

        private LoadPortSequence _LoadPortSeq;
        private MeasurementSequence _MeasurementSeq;

        private CYaskawaRobot _RobotArm;

        MachineConfigModel _machineConfig;

        private Thread _thrArm;

        public int _currArmSeq;
        //public int _lastAutoSeq;
        public ARM_COMMUNICATION _ArmCommunication;

        public bool CommunicationInterlock = false;

        public WaferInfo _ArmUpWaferInfo;
        public WaferInfo _ArmDownWaferInfo;

        public LOADPORT_ID _currLoadPort;
        public ROBOT_ARM_ID _RunArm;

        private bool bUpGetCheck;
        private bool bDownGetCheck;
        private bool bUpPutCheck;
        private bool bDownPutCheck;

        public bool bAborting;

        //public bool bthrStopcheck;

        DateTime dtStartTime;
        const int TIMEOUT = 30;
        const int MaxSlotCount = 25;

        Stopwatch sw = new Stopwatch();
        TimeSpan ts = new TimeSpan();
        DateTime startTime;
        DateTime endTime;
        TimeSpan tsTime = new TimeSpan();

        public bool bLpmGetStart;
        public ArmSequence(ProcessMain procMain)
        {
            _procMain = procMain;
            _procJobs = _procMain.ProcJobs;
            _procDevice = _procMain.ProcDevice;

            _RobotArm = _procDevice.RobotArm;
        }

        public void StartThread()
        {
            _machineConfig = _procMain.ProcSetup.GetMachineConfig();

            if (_thrArm != null) return;

            _thrArm = new Thread(new ThreadStart(ArmThreadSeq));
            _thrArm.Start();

            _procJobs = _procMain.ProcJobs;
            _LoadPortSeq = _procJobs._procLoadport;
            _MeasurementSeq = _procJobs._procMeasurement;

            Start();
        }

        public void StopThread()
        {
            if (_thrArm != null)
            {
                _thrArm.Join();
                Thread.Sleep(100);

                _thrArm.Abort();
                _thrArm = null;
            }
        }

        public void Start()
        {
            if (_thrArm == null)
            {
                WriteSeqMsg("_thrArm == null", MSG_TYPE.ERROR);
                return;
            }

            while (true)
            {
                if (_currArmSeq == (int)ARM_SEQ.N000_END)
                    break;
            }

            _currArmSeq = (int)ARM_SEQ.N501_RUN;
            _ArmCommunication = ARM_COMMUNICATION.ARM_NONE;

            bAborting = false;
        }

        public void Stop()
        {
            while (true)
            {
                if (_currArmSeq == (int)ARM_SEQ.N000_END)
                    break;

                Thread.Sleep(100);
            }
        }

        public void ArmThreadSeq()
        {
            try
            {
                string strMsg = string.Empty;

                while (true)
                {
                    if (_procDevice.runInitializing) continue;
                    if (!_procDevice.CheckIsInitialized() && !bAborting)
                    {
                        strMsg = "EFEM Is Not Initialized.";
                        WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                        _procMain.SendGemError("[Arm] " + strMsg, 305);
                        if (!bAborting) bAborting = true;
                        if (!_procJobs._doAbortAutorunThr) _procJobs._doAbortAutorunThr = true;
                        NextSeq((int)ARM_SEQ.N000_END);
                    }

                    switch (_currArmSeq)
                    {
                        case (int)ARM_SEQ.N000_END:
                            break;

                        case 1:
                            NextSeq((int)LOADPORT_SEQ.N000_END);
                            break;

                        case (int)ARM_SEQ.N201_PAUSE:
                            break;

                        ////////////////////////////////////////////////////////////////
                        //STOP 동작
                        ////////////////////////////////////////////////////////////////
                        case (int)ARM_SEQ.N301_STOP:
                            WriteSeqMsg("STOP SEQUENCE START", MSG_TYPE.WORK);
                            if (_procMain._TowerState.Main_State != SYSTEM_STATE_MAIN.PRE_STOP) _procMain._TowerState.Main_State = SYSTEM_STATE_MAIN.PRE_STOP;
                            if (!bAborting) bAborting = true;
                            else
                            {
                                strMsg = "Stop Sequence Error";
                                WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                _procMain.SendGemError("[Arm] " + strMsg, 301);
                                _procJobs._doAbortAutorunThr = true;
                                NextSeq((int)ARM_SEQ.N000_END);
                                break;
                            }
                            NextSeq();
                            break;

                        case 302:
                            if (_procDevice.IsError)
                            {
                                strMsg = "Stop Sequence Device Error";
                                WriteSeqMsg(_procDevice.ErrorDescription, MSG_TYPE.ERROR);
                                _procMain.SendGemError("[Arm] " + strMsg, 302);
                                NextSeq();
                                break;
                            }

                            var ArmUseState = _machineConfig.GetArmUseState();

                            if (_ArmUpWaferInfo != null)
                            {
                                if (_ArmUpWaferInfo.MSC_Wafer)
                                {
                                    _RunArm = ROBOT_ARM_ID.UP;
                                    startTime = DateTime.Now;
                                    NextSeq((int)ARM_SEQ.N2201_MEASUREMENT_MSC_PUT);
                                }
                                else
                                {
                                    _RunArm = ROBOT_ARM_ID.UP;
                                    startTime = DateTime.Now;
                                    if (_ArmUpWaferInfo.LoadportId == LOADPORT_ID.LEFT) NextSeq(2011);
                                    else if (_ArmUpWaferInfo.LoadportId == LOADPORT_ID.RIGHT) NextSeq(2061);
                                }
                            }
                            else if (_ArmDownWaferInfo != null)
                            {
                                if (_ArmDownWaferInfo.MSC_Wafer)
                                {
                                    _RunArm = ROBOT_ARM_ID.DOWN;
                                    startTime = DateTime.Now;
                                    NextSeq((int)ARM_SEQ.N2201_MEASUREMENT_MSC_PUT);
                                }
                                else
                                {
                                    _RunArm = ROBOT_ARM_ID.DOWN;
                                    startTime = DateTime.Now;
                                    if (_ArmDownWaferInfo.LoadportId == LOADPORT_ID.LEFT) NextSeq(2011);
                                    else if (_ArmDownWaferInfo.LoadportId == LOADPORT_ID.RIGHT) NextSeq(2061);
                                }
                            }
                            else if (_MeasurementSeq._MeasurementMLC_WaferInfo != null)
                            {
                                if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true)
                                    _RunArm = ROBOT_ARM_ID.DOWN;
                                else if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == false)
                                    _RunArm = ROBOT_ARM_ID.UP;
                                else if (ArmUseState[(int)ROBOT_ARM_ID.UP] == false && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true)
                                    _RunArm = ROBOT_ARM_ID.DOWN;

                                startTime = DateTime.Now;
                                NextSeq((int)ARM_SEQ.N1401_MEASUREMENT_MLC_GET);
                            }
                            else if (_MeasurementSeq._MeasurementWBS2_WaferInfo != null)
                            {
                                if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true)
                                    _RunArm = ROBOT_ARM_ID.DOWN;
                                else if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == false)
                                    _RunArm = ROBOT_ARM_ID.UP;
                                else if (ArmUseState[(int)ROBOT_ARM_ID.UP] == false && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true)
                                    _RunArm = ROBOT_ARM_ID.DOWN;

                                startTime = DateTime.Now;
                                NextSeq((int)ARM_SEQ.N1301_MEASUREMENT_WBS2_GET);
                            }
                            else if (_MeasurementSeq._MeasurementWBS1_WaferInfo != null)
                            {
                                if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true)
                                    _RunArm = ROBOT_ARM_ID.DOWN;
                                else if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == false)
                                    _RunArm = ROBOT_ARM_ID.UP;
                                else if (ArmUseState[(int)ROBOT_ARM_ID.UP] == false && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true)
                                    _RunArm = ROBOT_ARM_ID.DOWN;

                                startTime = DateTime.Now;
                                NextSeq((int)ARM_SEQ.N1101_MEASUREMENT_WBS1_GET);
                            }
                            else if (_ArmUpWaferInfo != null || _ArmDownWaferInfo != null || _MeasurementSeq._MeasurementWBS1_WaferInfo != null || _MeasurementSeq._MeasurementWBS2_WaferInfo != null || _MeasurementSeq._MeasurementMLC_WaferInfo != null)
                                break;
                            else
                                NextSeq();
                            break;

                        case 303:
                            bAborting = false;
                            WriteSeqMsg("STOP SEQUENCE FINISH", MSG_TYPE.WORK);
                            NextSeq((int)ARM_SEQ.N000_END);
                            break;

                        ////////////////////////////////////////////////////////////////
                        //RUN 동작(조건대기)
                        ////////////////////////////////////////////////////////////////
                        case (int)ARM_SEQ.N501_RUN:
                            if (_procJobs._doAbortAutorunThr && !bAborting)
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            NextSeq(511);
                            break;

                        case 511:
                            if (_procJobs._doAbortAutorunThr && !bAborting)
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            ArmUseState = _machineConfig.GetArmUseState();
                            var ArmInWafer = _procDevice.GetCurrentWaferPosRobot();

                            if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmInWafer[(int)ROBOT_ARM_ID.UP] == WAFER_POS_STATUS.NONE && !bUpGetCheck)
                            {
                                bUpPutCheck = false;
                                NextSeq((int)ARM_SEQ.N601_GET);
                            }
                            else if (ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true && ArmInWafer[(int)ROBOT_ARM_ID.DOWN] == WAFER_POS_STATUS.NONE && !bDownGetCheck)
                            {
                                bDownPutCheck = false;
                                NextSeq((int)ARM_SEQ.N601_GET);
                            }
                            else if (ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true && ArmInWafer[(int)ROBOT_ARM_ID.DOWN] == WAFER_POS_STATUS.ON_WAFER && !bDownPutCheck)
                            {
                                bDownGetCheck = false;
                                NextSeq((int)ARM_SEQ.N701_PUT);
                            }
                            else if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmInWafer[(int)ROBOT_ARM_ID.UP] == WAFER_POS_STATUS.ON_WAFER && !bUpPutCheck)
                            {
                                bUpGetCheck = false;
                                NextSeq((int)ARM_SEQ.N701_PUT);
                            }
                            else
                            {
                                bUpGetCheck = false;
                                bUpPutCheck = false;
                                bDownGetCheck = false;
                                bDownPutCheck = false;
                                NextSeq((int)ARM_SEQ.N501_RUN);
                            }
                            break;

                        ////////////////////////////////////////////////////////////////
                        //받기 조건체크
                        ////////////////////////////////////////////////////////////////
                        case (int)ARM_SEQ.N601_GET:
                            ArmUseState = _machineConfig.GetArmUseState();
                            bool bLastWafer = false;

                            if (_ArmUpWaferInfo != null && _ArmUpWaferInfo.LoadportId != LOADPORT_ID.NONE && _ArmUpWaferInfo.LastWafer)
                                bLastWafer = true;
                            if (_ArmDownWaferInfo != null && _ArmDownWaferInfo.LoadportId != LOADPORT_ID.NONE && _ArmDownWaferInfo.LastWafer)
                                bLastWafer = true;
                            if (_MeasurementSeq._MeasurementWBS1_WaferInfo != null && _MeasurementSeq._MeasurementWBS1_WaferInfo.LoadportId != LOADPORT_ID.NONE && _MeasurementSeq._MeasurementWBS1_WaferInfo.LastWafer)
                                bLastWafer = true;
                            if (_MeasurementSeq._MeasurementWBS2_WaferInfo != null && _MeasurementSeq._MeasurementWBS2_WaferInfo.LoadportId != LOADPORT_ID.NONE && _MeasurementSeq._MeasurementWBS2_WaferInfo.LastWafer)
                                bLastWafer = true;
                            if (_MeasurementSeq._MeasurementMLC_WaferInfo != null && _MeasurementSeq._MeasurementMLC_WaferInfo.LoadportId != LOADPORT_ID.NONE && _MeasurementSeq._MeasurementMLC_WaferInfo.LastWafer)
                                bLastWafer = true;

                            if  (AllModuleEmptyCheck() && _procJobs._procMeasurement.bCheckWaferRun && _MeasurementSeq._MeasurementMSC_WaferInfo != null && //공통조건
                                ((_machineConfig.CorrectionUse && !_procDevice._isOnlyCal && (!_MeasurementSeq.CheckWaferFirst || (_MeasurementSeq.CheckWaferFirst &&
                                (_LoadPortSeq._nowRunPort == LOADPORT_ID.LEFT && _LoadPortSeq._LeftFoupInfo != null && _LoadPortSeq._LeftFoupInfo.MeasureOK == 1 ||
                                _LoadPortSeq._nowRunPort == LOADPORT_ID.RIGHT && _LoadPortSeq._RightFoupInfo != null && _LoadPortSeq._RightFoupInfo.MeasureOK == 1)))) || //ABA 조건
                                !_machineConfig.CorrectionUse && _LoadPortSeq._nowRunPort == LOADPORT_ID.NONE)) //Original 조건
                            {
                                if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true)
                                {
                                    bUpGetCheck = true;
                                    _RunArm = ROBOT_ARM_ID.UP;
                                }
                                else if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == false)
                                {
                                    bUpGetCheck = true;
                                    _RunArm = ROBOT_ARM_ID.UP;
                                }
                                else if (ArmUseState[(int)ROBOT_ARM_ID.UP] == false && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true)
                                {
                                    bDownGetCheck = true;
                                    _RunArm = ROBOT_ARM_ID.DOWN;
                                }

                                WriteSeqMsg("MSC TO ARM GET" + _procJobs.WaferInfo(_MeasurementSeq._MeasurementMSC_WaferInfo), MSG_TYPE.WORK);
                                NextSeq((int)ARM_SEQ.N1201_MEASUREMENT_MSC_GET);
                            }
                            else if (((!_procDevice._MscRun || (_procDevice._MscRun && _procDevice._nMscNowCount >= _procDevice._nMscTotalCount)) || !bLastWafer) && ((_machineConfig.CorrectionUse && !_procDevice._isOnlyCal) || !_machineConfig.CorrectionUse) &&
                                  (_LoadPortSeq._nowRunPort != LOADPORT_ID.NONE && _procJobs.IsRunningAutorun() == _TRUE && (_ArmUpWaferInfo == null && _ArmDownWaferInfo == null && (_MeasurementSeq._MeasurementMSC_WaferInfo != null || !_MeasurementSeq.bMSCCheckWaferWorking) &&
                                  ((_LoadPortSeq._nowRunPort == LOADPORT_ID.LEFT && _LoadPortSeq._currLeftSlot > 0 && (((_LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs1SeqNo == 1 || (_LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs1SeqNo == 2 && _LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs2SeqNo == 0)) && _MeasurementSeq._MeasurementWBS1_WaferInfo == null) ||
                                                                                                                       ((_LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs2SeqNo == 1 || (_LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs2SeqNo == 2 && _LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs1SeqNo == 0)) && _MeasurementSeq._MeasurementWBS2_WaferInfo == null))) ||
                                   (_LoadPortSeq._nowRunPort == LOADPORT_ID.RIGHT && _LoadPortSeq._currRightSlot > 0 && (((_LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs1SeqNo == 1 || (_LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs1SeqNo == 2 && _LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs2SeqNo == 0)) && _MeasurementSeq._MeasurementWBS1_WaferInfo == null) ||
                                                                                                                         ((_LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs2SeqNo == 1 || (_LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs2SeqNo == 2 && _LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs1SeqNo == 0)) && _MeasurementSeq._MeasurementWBS2_WaferInfo == null)))))))
                            {
                                if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true)
                                {
                                    bUpGetCheck = true;
                                    if (_LoadPortSeq._nowRunPort == LOADPORT_ID.LEFT)
                                    {
                                        if (((_LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs1SeqNo == 1 || (_LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs1SeqNo == 2 && _LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs2SeqNo == 0)) && _MeasurementSeq._MeasurementWBS1_WaferInfo != null) ||
                                            ((_LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs2SeqNo == 1 || (_LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs2SeqNo == 2 && _LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs1SeqNo == 0)) && _MeasurementSeq._MeasurementWBS2_WaferInfo != null))
                                        {
                                            NextSeq((int)ARM_SEQ.N501_RUN);
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        if (((_LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs1SeqNo == 1 || (_LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs1SeqNo == 2 && _LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs2SeqNo == 0)) && _MeasurementSeq._MeasurementWBS1_WaferInfo != null) ||
                                            ((_LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs2SeqNo == 1 || (_LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs2SeqNo == 2 && _LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs1SeqNo == 0)) && _MeasurementSeq._MeasurementWBS2_WaferInfo != null))
                                        {
                                            NextSeq((int)ARM_SEQ.N501_RUN);
                                            break;
                                        }
                                    }
                                    _RunArm = ROBOT_ARM_ID.UP;
                                }
                                else if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == false)
                                {
                                    bUpGetCheck = true;
                                    if (_LoadPortSeq._nowRunPort == LOADPORT_ID.LEFT)
                                    {
                                        if (((_LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs1SeqNo == 1 || (_LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs1SeqNo == 2 && _LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs2SeqNo == 0)) && _MeasurementSeq._MeasurementWBS1_WaferInfo != null) ||
                                            ((_LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs2SeqNo == 1 || (_LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs2SeqNo == 2 && _LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs1SeqNo == 0)) && _MeasurementSeq._MeasurementWBS2_WaferInfo != null))
                                        {
                                            NextSeq((int)ARM_SEQ.N501_RUN);
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        if (((_LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs1SeqNo == 1 || (_LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs1SeqNo == 2 && _LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs2SeqNo == 0)) && _MeasurementSeq._MeasurementWBS1_WaferInfo != null) ||
                                            ((_LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs2SeqNo == 1 || (_LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs2SeqNo == 2 && _LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs1SeqNo == 0)) && _MeasurementSeq._MeasurementWBS2_WaferInfo != null))
                                        {
                                            NextSeq((int)ARM_SEQ.N501_RUN);
                                            break;
                                        }
                                    }
                                    _RunArm = ROBOT_ARM_ID.UP;
                                }
                                else if (ArmUseState[(int)ROBOT_ARM_ID.UP] == false && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true)
                                {
                                    bDownGetCheck = true;
                                    if (_LoadPortSeq._nowRunPort == LOADPORT_ID.LEFT)
                                    {
                                        if (((_LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs1SeqNo == 1 || (_LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs1SeqNo == 2 && _LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs2SeqNo == 0)) && _MeasurementSeq._MeasurementWBS1_WaferInfo != null) ||
                                            ((_LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs2SeqNo == 1 || (_LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs2SeqNo == 2 && _LoadPortSeq._LeftFoupInfo.MeasureRecipe.Wbs1SeqNo == 0)) && _MeasurementSeq._MeasurementWBS2_WaferInfo != null))
                                        {
                                            NextSeq((int)ARM_SEQ.N501_RUN);
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        if (((_LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs1SeqNo == 1 || (_LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs1SeqNo == 2 && _LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs2SeqNo == 0)) && _MeasurementSeq._MeasurementWBS1_WaferInfo != null) ||
                                            ((_LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs2SeqNo == 1 || (_LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs2SeqNo == 2 && _LoadPortSeq._RightFoupInfo.MeasureRecipe.Wbs1SeqNo == 0)) && _MeasurementSeq._MeasurementWBS2_WaferInfo != null))
                                        {
                                            NextSeq((int)ARM_SEQ.N501_RUN);
                                            break;
                                        }
                                    }
                                    _RunArm = ROBOT_ARM_ID.DOWN;
                                }

                                WriteSeqMsg("LP TO ARM GET" + _procJobs.WaferInfo(_LoadPortSeq._nowRunPort == LOADPORT_ID.LEFT ? _LoadPortSeq._LeftWaferInfo : _LoadPortSeq._RightWaferInfo), MSG_TYPE.WORK);
                                NextSeq((int)ARM_SEQ.N1001_LOADPORT_GET);
                            }

                            else if (((ArmUseState[(int)ROBOT_ARM_ID.DOWN] == false && _ArmUpWaferInfo == null) ||
                                      (ArmUseState[(int)ROBOT_ARM_ID.UP] == false && _ArmDownWaferInfo == null) ||
                                      (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true && _ArmUpWaferInfo == null && _ArmDownWaferInfo == null)) && ((_MeasurementSeq._MeasurementWBS2_WaferInfo != null && _MeasurementSeq._MeasurementWBS2_WaferInfo.WBS2_TimeOK) &&
                                                                                                                                                                                              ((_MeasurementSeq._MeasurementWBS1_WaferInfo == null && _MeasurementSeq._MeasurementWBS2_WaferInfo.AlignRemainNum != 0) ||
                                                                                                                                                                                               (_MeasurementSeq._MeasurementMLC_WaferInfo == null && (_MeasurementSeq._MeasurementWBS2_WaferInfo.AlignRemainNum == 0 ||
                                                                                                                                                                                                                                                      _MeasurementSeq._MeasurementWBS2_WaferInfo.AlignRemainNum - _MeasurementSeq._MeasurementWBS2_WaferInfo.MeasureRecipe.Wbs2SeqNo == 0)))))
                            {
                                if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true)
                                {
                                    bDownGetCheck = true;
                                    _RunArm = ROBOT_ARM_ID.DOWN;
                                }
                                else if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == false)
                                {
                                    bUpGetCheck = true;
                                    if ((_MeasurementSeq._MeasurementWBS2_WaferInfo != null && _MeasurementSeq._MeasurementWBS2_WaferInfo.WBS2_TimeOK) &&
                                        ((_MeasurementSeq._MeasurementWBS1_WaferInfo == null && _MeasurementSeq._MeasurementWBS2_WaferInfo.AlignRemainNum != 0) ||
                                         (_MeasurementSeq._MeasurementMLC_WaferInfo == null && (_MeasurementSeq._MeasurementWBS2_WaferInfo.AlignRemainNum == 0 || _MeasurementSeq._MeasurementWBS2_WaferInfo.AlignRemainNum - _MeasurementSeq._MeasurementWBS2_WaferInfo.MeasureRecipe.Wbs2SeqNo == 0))))
                                        _RunArm = ROBOT_ARM_ID.UP;
                                    else
                                    {
                                        NextSeq((int)ARM_SEQ.N501_RUN);
                                        break;
                                    }
                                }
                                else if (ArmUseState[(int)ROBOT_ARM_ID.UP] == false && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true)
                                {
                                    bDownGetCheck = true;
                                    if ((_MeasurementSeq._MeasurementWBS2_WaferInfo != null && _MeasurementSeq._MeasurementWBS2_WaferInfo.WBS2_TimeOK) &&
                                        ((_MeasurementSeq._MeasurementWBS1_WaferInfo == null && _MeasurementSeq._MeasurementWBS2_WaferInfo.AlignRemainNum != 0) ||
                                         (_MeasurementSeq._MeasurementMLC_WaferInfo == null && (_MeasurementSeq._MeasurementWBS2_WaferInfo.AlignRemainNum == 0 || _MeasurementSeq._MeasurementWBS2_WaferInfo.AlignRemainNum - _MeasurementSeq._MeasurementWBS2_WaferInfo.MeasureRecipe.Wbs2SeqNo == 0))))
                                        _RunArm = ROBOT_ARM_ID.DOWN;
                                    else
                                    {
                                        NextSeq((int)ARM_SEQ.N501_RUN);
                                        break;
                                    }
                                }

                                WriteSeqMsg("WBS2 TO ARM GET" + _procJobs.WaferInfo(_MeasurementSeq._MeasurementWBS2_WaferInfo), MSG_TYPE.WORK);
                                startTime = DateTime.Now;
                                NextSeq((int)ARM_SEQ.N1301_MEASUREMENT_WBS2_GET);
                            }
                            else if (((ArmUseState[(int)ROBOT_ARM_ID.DOWN] == false && _ArmUpWaferInfo == null) ||
                                      (ArmUseState[(int)ROBOT_ARM_ID.UP] == false && _ArmDownWaferInfo == null) ||
                                      (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true && _ArmUpWaferInfo == null && _ArmDownWaferInfo == null)) && ((_MeasurementSeq._MeasurementWBS1_WaferInfo != null && _MeasurementSeq._MeasurementWBS1_WaferInfo.WBS1_TimeOK) &&
                                                                                                                                                                                              ((_MeasurementSeq._MeasurementWBS2_WaferInfo == null && _MeasurementSeq._MeasurementWBS1_WaferInfo.AlignRemainNum != 0) ||
                                                                                                                                                                                               (_MeasurementSeq._MeasurementMLC_WaferInfo == null && (_MeasurementSeq._MeasurementWBS1_WaferInfo.AlignRemainNum == 0 ||
                                                                                                                                                                                                                                                      _MeasurementSeq._MeasurementWBS1_WaferInfo.AlignRemainNum - _MeasurementSeq._MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1SeqNo == 0)))))
                            {
                                if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true)
                                {
                                    bDownGetCheck = true;
                                    _RunArm = ROBOT_ARM_ID.DOWN;
                                }
                                else if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == false)
                                {
                                    bUpGetCheck = true;
                                    if ((_MeasurementSeq._MeasurementWBS1_WaferInfo != null && _MeasurementSeq._MeasurementWBS1_WaferInfo.WBS1_TimeOK) &&
                                        ((_MeasurementSeq._MeasurementWBS2_WaferInfo == null && _MeasurementSeq._MeasurementWBS1_WaferInfo.AlignRemainNum != 0) ||
                                         (_MeasurementSeq._MeasurementMLC_WaferInfo == null && (_MeasurementSeq._MeasurementWBS1_WaferInfo.AlignRemainNum == 0 || _MeasurementSeq._MeasurementWBS1_WaferInfo.AlignRemainNum - _MeasurementSeq._MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1SeqNo == 0))))
                                        _RunArm = ROBOT_ARM_ID.UP;
                                    else
                                    {
                                        NextSeq((int)ARM_SEQ.N501_RUN);
                                        break;
                                    }
                                }
                                else if (ArmUseState[(int)ROBOT_ARM_ID.UP] == false && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true)
                                {
                                    bDownGetCheck = true;
                                    if ((_MeasurementSeq._MeasurementWBS1_WaferInfo != null && _MeasurementSeq._MeasurementWBS1_WaferInfo.WBS1_TimeOK) &&
                                        ((_MeasurementSeq._MeasurementWBS2_WaferInfo == null && _MeasurementSeq._MeasurementWBS1_WaferInfo.AlignRemainNum != 0) ||
                                         (_MeasurementSeq._MeasurementMLC_WaferInfo == null && (_MeasurementSeq._MeasurementWBS1_WaferInfo.AlignRemainNum == 0 || _MeasurementSeq._MeasurementWBS1_WaferInfo.AlignRemainNum - _MeasurementSeq._MeasurementWBS1_WaferInfo.MeasureRecipe.Wbs1SeqNo == 0))))
                                        _RunArm = ROBOT_ARM_ID.DOWN;
                                    else
                                    {
                                        NextSeq((int)ARM_SEQ.N501_RUN);
                                        break;
                                    }
                                }

                                WriteSeqMsg("WBS1 TO ARM GET" + _procJobs.WaferInfo(_MeasurementSeq._MeasurementWBS1_WaferInfo), MSG_TYPE.WORK);
                                startTime = DateTime.Now;
                                NextSeq((int)ARM_SEQ.N1101_MEASUREMENT_WBS1_GET);
                            }
                            else if (((ArmUseState[(int)ROBOT_ARM_ID.DOWN] == false && _ArmUpWaferInfo == null) ||
                                      (ArmUseState[(int)ROBOT_ARM_ID.UP] == false && _ArmDownWaferInfo == null) ||
                                      (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true && _ArmUpWaferInfo == null && _ArmDownWaferInfo == null)) && (_MeasurementSeq._MeasurementMLC_WaferInfo != null && _MeasurementSeq._MeasurementMLC_WaferInfo.MeasureOK > 0))
                            {
                                if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true)
                                {
                                    bDownGetCheck = true;
                                    _RunArm = ROBOT_ARM_ID.DOWN;
                                }
                                else if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == false)
                                {
                                    bUpGetCheck = true;
                                    _RunArm = ROBOT_ARM_ID.UP;
                                }
                                else if (ArmUseState[(int)ROBOT_ARM_ID.UP] == false && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true)
                                {
                                    bDownGetCheck = true;
                                    _RunArm = ROBOT_ARM_ID.DOWN;
                                }

                                WriteSeqMsg("MLC TO ARM GET" + _procJobs.WaferInfo(_MeasurementSeq._MeasurementMLC_WaferInfo), MSG_TYPE.WORK);
                                NextSeq((int)ARM_SEQ.N1401_MEASUREMENT_MLC_GET);
                            }

                            else
                            {
                                bUpGetCheck = true;
                                bDownGetCheck = true;
                                NextSeq((int)ARM_SEQ.N501_RUN);
                            }
                            break;

                        ////////////////////////////////////////////////////////////////
                        //보내기 조건체크
                        ////////////////////////////////////////////////////////////////
                        case (int)ARM_SEQ.N701_PUT:
                            ArmUseState = _machineConfig.GetArmUseState();
                            if ((_ArmUpWaferInfo != null && _ArmUpWaferInfo.MeasureOK > 0 && !_ArmUpWaferInfo.MSC_Wafer) ||
                                (_ArmDownWaferInfo != null && _ArmDownWaferInfo.MeasureOK > 0 && !_ArmDownWaferInfo.MSC_Wafer))
                            {
                                if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true)
                                {
                                    if (_ArmUpWaferInfo != null && _ArmUpWaferInfo.MeasureOK > 0 && !_ArmUpWaferInfo.MSC_Wafer)
                                    {
                                        bUpPutCheck = true;
                                        _RunArm = ROBOT_ARM_ID.UP;
                                    }
                                    else if (_ArmDownWaferInfo != null && _ArmDownWaferInfo.MeasureOK > 0 && !_ArmDownWaferInfo.MSC_Wafer)
                                    {
                                        bDownPutCheck = true;
                                        _RunArm = ROBOT_ARM_ID.DOWN;
                                    }
                                    else
                                    {
                                        bUpPutCheck = false;
                                        bDownPutCheck = false;
                                        NextSeq((int)ARM_SEQ.N501_RUN);
                                        break;
                                    }
                                }
                                else if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == false)
                                {
                                    bUpPutCheck = true;
                                    _RunArm = ROBOT_ARM_ID.UP;
                                }
                                else if (ArmUseState[(int)ROBOT_ARM_ID.UP] == false && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true)
                                {
                                    bDownPutCheck = true;
                                    _RunArm = ROBOT_ARM_ID.DOWN;
                                }

                                WriteSeqMsg("ARM TO LP PUT" + _procJobs.WaferInfo(_RunArm == ROBOT_ARM_ID.UP ? _ArmUpWaferInfo : _ArmDownWaferInfo), MSG_TYPE.WORK);
                                NextSeq((int)ARM_SEQ.N2001_LOADPORT_PUT);
                            }
                            else if ((_ArmUpWaferInfo != null && _ArmUpWaferInfo.MSC_Wafer && !_procJobs._procMeasurement.bCheckWaferRun) ||
                                     (_ArmDownWaferInfo != null && _ArmDownWaferInfo.MSC_Wafer && !_procJobs._procMeasurement.bCheckWaferRun))
                            {
                                if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true)
                                {
                                    if (_ArmUpWaferInfo != null && _ArmUpWaferInfo.MSC_Wafer && !_procJobs._procMeasurement.bCheckWaferRun)
                                    {
                                        bUpPutCheck = true;
                                        _RunArm = ROBOT_ARM_ID.UP;
                                    }
                                    else if (_ArmDownWaferInfo != null && _ArmDownWaferInfo.MSC_Wafer && !_procJobs._procMeasurement.bCheckWaferRun)
                                    {
                                        bDownPutCheck = true;
                                        _RunArm = ROBOT_ARM_ID.DOWN;
                                    }
                                    else
                                    {
                                        bUpPutCheck = false;
                                        bDownPutCheck = false;
                                        NextSeq((int)ARM_SEQ.N501_RUN);
                                        break;
                                    }
                                }
                                else if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == false)
                                {
                                    bUpPutCheck = true;
                                    _RunArm = ROBOT_ARM_ID.UP;
                                }
                                else if (ArmUseState[(int)ROBOT_ARM_ID.UP] == false && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true)
                                {
                                    bDownPutCheck = true;
                                    _RunArm = ROBOT_ARM_ID.DOWN;
                                }

                                WriteSeqMsg("ARM TO MSC PUT" + _procJobs.WaferInfo(_RunArm == ROBOT_ARM_ID.UP ? _ArmUpWaferInfo : _ArmDownWaferInfo), MSG_TYPE.WORK);
                                NextSeq((int)ARM_SEQ.N2201_MEASUREMENT_MSC_PUT);
                            }
                            else if ((_ArmUpWaferInfo != null && ((_ArmUpWaferInfo.MeasureRecipe.Wbs1SeqNo != 0 && _ArmUpWaferInfo.WBS1_TimeOK) || _ArmUpWaferInfo.MeasureRecipe.Wbs1SeqNo == 0) &&
                                                                 ((_ArmUpWaferInfo.MeasureRecipe.Wbs2SeqNo != 0 && _ArmUpWaferInfo.WBS2_TimeOK) || _ArmUpWaferInfo.MeasureRecipe.Wbs2SeqNo == 0)) ||
                                     (_ArmDownWaferInfo != null && ((_ArmDownWaferInfo.MeasureRecipe.Wbs1SeqNo != 0 && _ArmDownWaferInfo.WBS1_TimeOK) || _ArmDownWaferInfo.MeasureRecipe.Wbs1SeqNo == 0) &&
                                                                  ((_ArmDownWaferInfo.MeasureRecipe.Wbs2SeqNo != 0 && _ArmDownWaferInfo.WBS2_TimeOK) || _ArmDownWaferInfo.MeasureRecipe.Wbs2SeqNo == 0)))
                            {
                                if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true)
                                {
                                    if (_ArmUpWaferInfo != null && ((_ArmUpWaferInfo.MeasureRecipe.Wbs1SeqNo != 0 && _ArmUpWaferInfo.WBS1_TimeOK) || _ArmUpWaferInfo.MeasureRecipe.Wbs1SeqNo == 0) &&
                                                                   ((_ArmUpWaferInfo.MeasureRecipe.Wbs2SeqNo != 0 && _ArmUpWaferInfo.WBS2_TimeOK) || _ArmUpWaferInfo.MeasureRecipe.Wbs2SeqNo == 0))
                                    {
                                        bUpPutCheck = true;
                                        _RunArm = ROBOT_ARM_ID.UP;
                                    }
                                    else if (_ArmDownWaferInfo != null && ((_ArmDownWaferInfo.MeasureRecipe.Wbs1SeqNo != 0 && _ArmDownWaferInfo.WBS1_TimeOK) || _ArmDownWaferInfo.MeasureRecipe.Wbs1SeqNo == 0) &&
                                                                         ((_ArmDownWaferInfo.MeasureRecipe.Wbs2SeqNo != 0 && _ArmDownWaferInfo.WBS2_TimeOK) || _ArmDownWaferInfo.MeasureRecipe.Wbs2SeqNo == 0))
                                    {
                                        bDownPutCheck = true;
                                        _RunArm = ROBOT_ARM_ID.DOWN;
                                    }
                                    else
                                    {
                                        bUpPutCheck = false;
                                        bDownPutCheck = false;
                                        NextSeq((int)ARM_SEQ.N501_RUN);
                                        break;
                                    }
                                }
                                else if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == false)
                                {
                                    bUpPutCheck = true;
                                    _RunArm = ROBOT_ARM_ID.UP;
                                }
                                else if (ArmUseState[(int)ROBOT_ARM_ID.UP] == false && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true)
                                {
                                    bDownPutCheck = true;
                                    _RunArm = ROBOT_ARM_ID.DOWN;
                                }

                                WriteSeqMsg("ARM TO MLC PUT" + _procJobs.WaferInfo(_RunArm == ROBOT_ARM_ID.UP ? _ArmUpWaferInfo : _ArmDownWaferInfo), MSG_TYPE.WORK);
                                NextSeq((int)ARM_SEQ.N2401_MEASUREMENT_MLC_PUT);
                            }
                            else if ((_machineConfig.Wbs2Use && _ArmUpWaferInfo != null && (_ArmUpWaferInfo.MeasureRecipe.Wbs2SeqNo != 0 && !_ArmUpWaferInfo.WBS2_TimeOK && (_ArmUpWaferInfo.MeasureRecipe.Wbs2SeqNo - _ArmUpWaferInfo.AlignSeqNum == 1))) ||
                                     (_machineConfig.Wbs2Use && _ArmDownWaferInfo != null && (_ArmDownWaferInfo.MeasureRecipe.Wbs2SeqNo != 0 && !_ArmDownWaferInfo.WBS2_TimeOK && (_ArmDownWaferInfo.MeasureRecipe.Wbs2SeqNo - _ArmDownWaferInfo.AlignSeqNum == 1))))
                            {
                                if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true)
                                {
                                    if (_machineConfig.Wbs2Use && _ArmUpWaferInfo != null && (_ArmUpWaferInfo.MeasureRecipe.Wbs2SeqNo != 0 && !_ArmUpWaferInfo.WBS2_TimeOK && (_ArmUpWaferInfo.MeasureRecipe.Wbs2SeqNo - _ArmUpWaferInfo.AlignSeqNum == 1)))
                                    {
                                        bUpPutCheck = true;
                                        _RunArm = ROBOT_ARM_ID.UP;
                                    }
                                    else if (_machineConfig.Wbs2Use && _ArmDownWaferInfo != null && (_ArmDownWaferInfo.MeasureRecipe.Wbs2SeqNo != 0 && !_ArmDownWaferInfo.WBS2_TimeOK && (_ArmDownWaferInfo.MeasureRecipe.Wbs2SeqNo - _ArmDownWaferInfo.AlignSeqNum == 1)))
                                    {
                                        bDownPutCheck = true;
                                        _RunArm = ROBOT_ARM_ID.DOWN;
                                    }
                                    else
                                    {
                                        bUpPutCheck = false;
                                        bDownPutCheck = false;
                                        NextSeq((int)ARM_SEQ.N501_RUN);
                                        break;
                                    }
                                }
                                else if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == false)
                                {
                                    bUpPutCheck = true;
                                    _RunArm = ROBOT_ARM_ID.UP;
                                }
                                else if (ArmUseState[(int)ROBOT_ARM_ID.UP] == false && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true)
                                {
                                    bDownPutCheck = true;
                                    _RunArm = ROBOT_ARM_ID.DOWN;
                                }

                                WriteSeqMsg("ARM TO WBS2 PUT" + _procJobs.WaferInfo(_RunArm == ROBOT_ARM_ID.UP ? _ArmUpWaferInfo : _ArmDownWaferInfo), MSG_TYPE.WORK);
                                NextSeq((int)ARM_SEQ.N2301_MEASUREMENT_WBS2_PUT);
                            }
                            else if ((_machineConfig.Wbs1Use && _ArmUpWaferInfo != null && (_ArmUpWaferInfo.MeasureRecipe.Wbs1SeqNo != 0 && !_ArmUpWaferInfo.WBS1_TimeOK && (_ArmUpWaferInfo.MeasureRecipe.Wbs1SeqNo - _ArmUpWaferInfo.AlignSeqNum == 1))) ||
                                     (_machineConfig.Wbs1Use && _ArmDownWaferInfo != null && (_ArmDownWaferInfo.MeasureRecipe.Wbs1SeqNo != 0 && !_ArmDownWaferInfo.WBS1_TimeOK && (_ArmDownWaferInfo.MeasureRecipe.Wbs1SeqNo - _ArmDownWaferInfo.AlignSeqNum == 1))))
                            {
                                if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true)
                                {
                                    if (_machineConfig.Wbs1Use && _ArmUpWaferInfo != null && (_ArmUpWaferInfo.MeasureRecipe.Wbs1SeqNo != 0 && !_ArmUpWaferInfo.WBS1_TimeOK && (_ArmUpWaferInfo.MeasureRecipe.Wbs1SeqNo - _ArmUpWaferInfo.AlignSeqNum == 1)))
                                    {
                                        bUpPutCheck = true;
                                        _RunArm = ROBOT_ARM_ID.UP;
                                    }
                                    else if (_machineConfig.Wbs1Use && _ArmDownWaferInfo != null && (_ArmDownWaferInfo.MeasureRecipe.Wbs1SeqNo != 0 && !_ArmDownWaferInfo.WBS1_TimeOK && (_ArmDownWaferInfo.MeasureRecipe.Wbs1SeqNo - _ArmDownWaferInfo.AlignSeqNum == 1)))
                                    {
                                        bDownPutCheck = true;
                                        _RunArm = ROBOT_ARM_ID.DOWN;
                                    }
                                    else
                                    {
                                        bUpPutCheck = false;
                                        bDownPutCheck = false;
                                        NextSeq((int)ARM_SEQ.N501_RUN);
                                        break;
                                    }
                                }
                                else if (ArmUseState[(int)ROBOT_ARM_ID.UP] == true && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == false)
                                {
                                    bUpPutCheck = true;
                                    _RunArm = ROBOT_ARM_ID.UP;
                                }
                                else if (ArmUseState[(int)ROBOT_ARM_ID.UP] == false && ArmUseState[(int)ROBOT_ARM_ID.DOWN] == true)
                                {
                                    bDownPutCheck = true;
                                    _RunArm = ROBOT_ARM_ID.DOWN;
                                }

                                WriteSeqMsg("ARM TO WBS1 PUT" + _procJobs.WaferInfo(_RunArm == ROBOT_ARM_ID.UP ? _ArmUpWaferInfo : _ArmDownWaferInfo), MSG_TYPE.WORK);
                                NextSeq((int)ARM_SEQ.N2101_MEASUREMENT_WBS1_PUT);
                            }
                            else
                            {
                                bUpPutCheck = true;
                                bDownPutCheck = true;
                                NextSeq((int)ARM_SEQ.N501_RUN);
                            }
                            break;

                        ////////////////////////////////////////////////////////////////
                        //LOADPORT에서 받기
                        ////////////////////////////////////////////////////////////////
                        case (int)ARM_SEQ.N1001_LOADPORT_GET:
                            if (_procJobs._doAbortAutorunThr && !bAborting)
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_procJobs.IsRunningAutorun() == _FALSE)
                            {
                                NextSeq((int)ARM_SEQ.N501_RUN);
                                break;
                            }

                            if (_LoadPortSeq._nowRunPort == LOADPORT_ID.NONE)
                                NextSeq((int)ARM_SEQ.N501_RUN);
                            else if (_LoadPortSeq._nowRunPort == LOADPORT_ID.LEFT || _LoadPortSeq._nowRunPort == LOADPORT_ID.RIGHT)
                            {
                                startTime = DateTime.Now;
                                NextSeq();
                            }

                            break;

                        case 1002:
                            if (_procJobs._doAbortAutorunThr && !bAborting)
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(1002)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 311);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_ArmDownWaferInfo == null && _LoadPortSeq._nowRunPort == LOADPORT_ID.LEFT && _LoadPortSeq._LeftLoadportCommunication == LOADPORT_LEFT_COMMUNICATION.LOADPORT_LEFT_PUT_READY)
                            {
                                startTime = DateTime.Now;
                                NextSeq(1011);
                            }
                            else if (_ArmDownWaferInfo == null && _LoadPortSeq._nowRunPort == LOADPORT_ID.RIGHT && _LoadPortSeq._RightLoadportCommunication == LOADPORT_RIGHT_COMMUNICATION.LOADPORT_RIGHT_PUT_READY)
                            {
                                startTime = DateTime.Now;
                                NextSeq(1061);
                            }
                            else
                                NextSeq((int)ARM_SEQ.N501_RUN);

                            break;

                        ////////////////////////////////////////////////////////////////
                        //LEFT LOADPORT에서 받기
                        case 1011:
                            if (_procJobs._doAbortAutorunThr && !bAborting)
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(1011)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 312);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            ArmInWafer = _procDevice.GetCurrentWaferPosRobot();
                            ArmUseState = _machineConfig.GetArmUseState();

                            if (ArmUseState[(int)ROBOT_ARM_ID.UP] && ArmUseState[(int)ROBOT_ARM_ID.DOWN])
                            {
                                if (ArmInWafer[(int)ROBOT_ARM_ID.UP] != WAFER_POS_STATUS.NONE)
                                {
                                    if (_RunArm == ROBOT_ARM_ID.UP) bUpGetCheck = true;
                                    else bDownGetCheck = true;

                                    NextSeq((int)ARM_SEQ.N501_RUN);
                                    break;
                                }
                            }
                            else
                            {
                                if (ArmInWafer[(int)_RunArm] != WAFER_POS_STATUS.NONE)
                                {
                                    if (_RunArm == ROBOT_ARM_ID.UP) bUpGetCheck = true;
                                    else bDownGetCheck = true;

                                    NextSeq((int)ARM_SEQ.N501_RUN);
                                    break;
                                }
                            }

                            //if (_procJobs.IsLoadedLeftModules() == _FALSE)
                            //{
                            //    strMsg = "The Left loadport is not loaded";
                            //    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                            //    _procMain.SendGemError(strMsg, 11);
                            //    _procJobs._doAbortAutorunThr = true;
                            //    NextSeq((int)ARM_SEQ.N301_STOP);
                            //    break;
                            //}
                            if (_LoadPortSeq._LeftLoadportCommunication != LOADPORT_LEFT_COMMUNICATION.LOADPORT_LEFT_PUT_READY) break;

                            CommunicationInterlock = true;
                            _ArmCommunication = _RunArm == ROBOT_ARM_ID.UP ? ARM_COMMUNICATION.ARM1_GET_LEFT_LOADPORT_READY : ARM_COMMUNICATION.ARM2_GET_LEFT_LOADPORT_READY;
                            WriteSeqMsg("LP1 TO ARM GET START" + _procJobs.WaferInfo(_LoadPortSeq._LeftWaferInfo), MSG_TYPE.WORK);
                            NextSeq();
                            break;

                        case 1012:
                            sw.Restart();
                            if (_procDevice.TakeWaferFromASrc(ROBOT_STAGES_NAME.LOADPORT_LEFT, _LoadPortSeq._currLeftSlot, _RunArm, false, _LoadPortSeq._LeftFoupInfo) == _FALSE)
                            {
                                strMsg = "Left Loadport Take Wafer Error";
                                WriteSeqMsg(_procDevice.ErrorDescription, MSG_TYPE.ERROR, _currArmSeq);
                                _procMain.SendGemError("[Arm] " + strMsg, 341);
                                _procJobs._doAbortAutorunThr = true;
                                NextSeq((int)ARM_SEQ.N301_STOP);
                            }
                            else
                            {
                                if (_procJobs.bDryRun) Thread.Sleep(500);

                                _ArmCommunication = _RunArm == ROBOT_ARM_ID.UP ? ARM_COMMUNICATION.ARM1_GET_LEFT_LOADPORT_FINISH : ARM_COMMUNICATION.ARM2_GET_LEFT_LOADPORT_FINISH;
                                startTime = DateTime.Now;
                                NextSeq();
                            }
                            sw.Stop();
                            ts = sw.Elapsed;
                            _procDevice.ArmLpmLeftGetTime = (ts.Hours * 3600) + (ts.Minutes * 60) + ts.Seconds;
                            break;

                        case 1013:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(1013)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 313);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_LoadPortSeq._LeftLoadportCommunication != LOADPORT_LEFT_COMMUNICATION.LOADPORT_LEFT_PUT_FINISH) break;
                            if ((_RunArm == ROBOT_ARM_ID.UP && _ArmUpWaferInfo == null) || (_RunArm == ROBOT_ARM_ID.DOWN && _ArmDownWaferInfo == null)) break;

                            CommunicationInterlock = false;
                            _ArmCommunication = ARM_COMMUNICATION.ARM_NONE;
                            NextSeq();
                            break;

                        case 1014:
                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            {
                                if (_RunArm == ROBOT_ARM_ID.UP)
                                    _procDevice.Gem.SendS6F11_MODULE_WAFER_RECEIVED(_ArmUpWaferInfo.LoadportId, _ArmUpWaferInfo.FoupID, _ArmUpWaferInfo.LotID, MOVE_MODULE_ID.ARM_UP, _ArmUpWaferInfo.WaferID, _ArmUpWaferInfo.SlotNum + 1);
                                else
                                    _procDevice.Gem.SendS6F11_MODULE_WAFER_RECEIVED(_ArmDownWaferInfo.LoadportId, _ArmDownWaferInfo.FoupID, _ArmDownWaferInfo.LotID, MOVE_MODULE_ID.ARM_DOWN, _ArmDownWaferInfo.WaferID, _ArmDownWaferInfo.SlotNum + 1);
                            }

                            if (_RunArm == ROBOT_ARM_ID.UP)
                                _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_UP, Enum.GetName(typeof(LOADPORT_ID), _ArmUpWaferInfo.LoadportId) + "_" + (_ArmUpWaferInfo.SlotNum + 1).ToString());
                            else
                                _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_DOWN, Enum.GetName(typeof(LOADPORT_ID), _ArmDownWaferInfo.LoadportId) + "_" + (_ArmDownWaferInfo.SlotNum + 1).ToString());

                            WriteSeqMsg("LP1 TO ARM  GET FINISH" + _procJobs.WaferInfo(_RunArm == ROBOT_ARM_ID.UP ? _ArmUpWaferInfo : _ArmDownWaferInfo), MSG_TYPE.WORK);
                            NextSeq((int)ARM_SEQ.N501_RUN);

                            break;

                        ////////////////////////////////////////////////////////////////
                        //RIGHT LOADPORT에서 받기
                        case 1061:
                            if (_procJobs._doAbortAutorunThr && !bAborting)
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(1061)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 314);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            ArmInWafer = _procDevice.GetCurrentWaferPosRobot();
                            ArmUseState = _machineConfig.GetArmUseState();

                            if (ArmUseState[(int)ROBOT_ARM_ID.UP] && ArmUseState[(int)ROBOT_ARM_ID.DOWN])
                            {
                                if (ArmInWafer[(int)ROBOT_ARM_ID.UP] != WAFER_POS_STATUS.NONE)
                                {
                                    if (_RunArm == ROBOT_ARM_ID.UP) bUpGetCheck = true;
                                    else bDownGetCheck = true;

                                    NextSeq((int)ARM_SEQ.N501_RUN);
                                    break;
                                }
                            }
                            else
                            {
                                if (ArmInWafer[(int)_RunArm] != WAFER_POS_STATUS.NONE)
                                {
                                    if (_RunArm == ROBOT_ARM_ID.UP) bUpGetCheck = true;
                                    else bDownGetCheck = true;

                                    NextSeq((int)ARM_SEQ.N501_RUN);
                                    break;
                                }
                            }

                            //if (_procJobs.IsLoadedRightModules() == _FALSE)
                            //{
                            //    strMsg = "The Right loadport is not loaded";
                            //    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                            //    _procMain.SendGemError(strMsg, 25);
                            //    _procJobs._doAbortAutorunThr = true;
                            //    NextSeq((int)ARM_SEQ.N301_STOP);
                            //    break;
                            //}
                            if (_LoadPortSeq._RightLoadportCommunication != LOADPORT_RIGHT_COMMUNICATION.LOADPORT_RIGHT_PUT_READY) break;

                            CommunicationInterlock = true;
                            _ArmCommunication = _RunArm == ROBOT_ARM_ID.UP ? ARM_COMMUNICATION.ARM1_GET_RIGHT_LOADPORT_READY : ARM_COMMUNICATION.ARM2_GET_RIGHT_LOADPORT_READY;
                            WriteSeqMsg("LP2 TO ARM GET START" + _procJobs.WaferInfo(_LoadPortSeq._RightWaferInfo), MSG_TYPE.WORK);
                            NextSeq();
                            break;

                        case 1062:
                            sw.Restart();
                            if (_procDevice.TakeWaferFromASrc(ROBOT_STAGES_NAME.LOADPORT_RIGHT, _LoadPortSeq._currRightSlot, _RunArm, false, _LoadPortSeq._RightFoupInfo) == _FALSE)
                            {
                                strMsg = "Right Loadport Take Wafer Error";
                                WriteSeqMsg(_procDevice.ErrorDescription, MSG_TYPE.ERROR, _currArmSeq);
                                _procMain.SendGemError("[Arm] " + strMsg, 342);
                                _procJobs._doAbortAutorunThr = true;
                                NextSeq((int)ARM_SEQ.N301_STOP);
                            }
                            else
                            {
                                if (_procJobs.bDryRun) Thread.Sleep(500);

                                _ArmCommunication = _RunArm == ROBOT_ARM_ID.UP ? ARM_COMMUNICATION.ARM1_GET_RIGHT_LOADPORT_FINISH : ARM_COMMUNICATION.ARM2_GET_RIGHT_LOADPORT_FINISH;
                                startTime = DateTime.Now;
                                NextSeq();
                            }
                            sw.Stop();
                            ts = sw.Elapsed;
                            _procDevice.ArmLpmRightGetTime = (ts.Hours * 3600) + (ts.Minutes * 60) + ts.Seconds;
                            break;

                        case 1063:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(1063)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 315);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_LoadPortSeq._RightLoadportCommunication != LOADPORT_RIGHT_COMMUNICATION.LOADPORT_RIGHT_PUT_FINISH) break;
                            if ((_RunArm == ROBOT_ARM_ID.UP && _ArmUpWaferInfo == null) || (_RunArm == ROBOT_ARM_ID.DOWN && _ArmDownWaferInfo == null)) break;

                            CommunicationInterlock = false;
                            _ArmCommunication = ARM_COMMUNICATION.ARM_NONE;
                            NextSeq();
                            break;

                        case 1064:
                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            {
                                if (_RunArm == ROBOT_ARM_ID.UP)
                                    _procDevice.Gem.SendS6F11_MODULE_WAFER_RECEIVED(_ArmUpWaferInfo.LoadportId, _ArmUpWaferInfo.FoupID, _ArmUpWaferInfo.LotID, MOVE_MODULE_ID.ARM_UP, _ArmUpWaferInfo.WaferID, _ArmUpWaferInfo.SlotNum + 1);
                                else
                                    _procDevice.Gem.SendS6F11_MODULE_WAFER_RECEIVED(_ArmDownWaferInfo.LoadportId, _ArmDownWaferInfo.FoupID, _ArmDownWaferInfo.LotID, MOVE_MODULE_ID.ARM_DOWN, _ArmDownWaferInfo.WaferID, _ArmDownWaferInfo.SlotNum + 1);
                            }

                            if (_RunArm == ROBOT_ARM_ID.UP)
                                _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_UP, Enum.GetName(typeof(LOADPORT_ID), _ArmUpWaferInfo.LoadportId) + "_" + (_ArmUpWaferInfo.SlotNum + 1).ToString());
                            else
                                _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_DOWN, Enum.GetName(typeof(LOADPORT_ID), _ArmDownWaferInfo.LoadportId) + "_" + (_ArmDownWaferInfo.SlotNum + 1).ToString());

                            WriteSeqMsg("LP2 TO ARM  GET FINISH" + _procJobs.WaferInfo(_RunArm == ROBOT_ARM_ID.UP ? _ArmUpWaferInfo : _ArmDownWaferInfo), MSG_TYPE.WORK);
                            NextSeq((int)ARM_SEQ.N501_RUN);

                            break;

                        ////////////////////////////////////////////////////////////////
                        //MEASURE 1 에서 받기(얼라인 & 온도)
                        ////////////////////////////////////////////////////////////////
                        case (int)ARM_SEQ.N1101_MEASUREMENT_WBS1_GET:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if ((_MeasurementSeq._MeasurementMLC_WaferInfo != null && _MeasurementSeq._MeasurementWBS1_WaferInfo.AlignRemainNum == 0) ||
                                //(_MeasurementSeq._MeasurementWBS1_WaferInfo != null && _MeasurementSeq._MeasurementWBS1_WaferInfo.AlignRemainNum != 0) ||
                                _MeasurementSeq._MeasurementWBS1_WaferInfo == null)
                            {
                                if (_RunArm == ROBOT_ARM_ID.UP) bUpGetCheck = true;
                                else bDownGetCheck = true;

                                NextSeq((int)ARM_SEQ.N501_RUN);
                                break;
                            }

                            if ((_RunArm == ROBOT_ARM_ID.UP && _ArmUpWaferInfo != null) || (_RunArm == ROBOT_ARM_ID.DOWN && _ArmDownWaferInfo != null))
                            {
                                if (_RunArm == ROBOT_ARM_ID.UP) bUpGetCheck = true;
                                else bDownGetCheck = true;

                                NextSeq((int)ARM_SEQ.N501_RUN);
                                break;
                            }

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(1101)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 316);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (!bAborting && !_MeasurementSeq._MeasurementWBS1_WaferInfo.WBS1_TimeOK) break;

                            startTime = DateTime.Now;
                            NextSeq(1111);
                            break;

                        case 1111:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(1111)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 317);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementWBS1_Communication != MEASUREMENT_WBS1_COMMUNICATION.MEASUREMENT_PUT_READY) break;

                            CommunicationInterlock = true;
                            _ArmCommunication = _RunArm == ROBOT_ARM_ID.UP ? ARM_COMMUNICATION.ARM1_GET_MEASUREMENT_WBS1_READY : ARM_COMMUNICATION.ARM2_GET_MEASUREMENT_WBS1_READY;
                            WriteSeqMsg("WBS1 TO ARM GET START" + _procJobs.WaferInfo(_MeasurementSeq._MeasurementWBS1_WaferInfo), MSG_TYPE.WORK);
                            startTime = DateTime.Now;
                            NextSeq();
                            break;

                        case 1112:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(1112)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 318);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementWBS1_Communication != MEASUREMENT_WBS1_COMMUNICATION.MEASUREMENT_PUT_CHECK) break;
                            
                            WriteSeqMsg("WBS1 CHECK FINISH", MSG_TYPE.WORK);
                            NextSeq();
                            break;

                        case 1113:
                            sw.Restart();
                            if (_procDevice.TakeWaferFromASrc(ROBOT_STAGES_NAME.MEASUREMENT_WBS1, 1, _RunArm, false) == _FALSE)
                            {
                                strMsg = "WBS1 Take Wafer Error";
                                WriteSeqMsg(_procDevice.ErrorDescription, MSG_TYPE.ERROR, _currArmSeq);
                                _procMain.SendGemError("[Arm] " + strMsg, 343);
                                _procJobs._doAbortAutorunThr = true;
                                NextSeq((int)ARM_SEQ.N301_STOP);
                            }
                            else
                            {
                                if (_procJobs.bDryRun) Thread.Sleep(500);

                                _ArmCommunication = _RunArm == ROBOT_ARM_ID.UP ? ARM_COMMUNICATION.ARM1_GET_MEASUREMENT_WBS1_FINISH : ARM_COMMUNICATION.ARM2_GET_MEASUREMENT_WBS1_FINISH;
                                startTime = DateTime.Now;
                                NextSeq();
                            }
                            sw.Stop();
                            ts = sw.Elapsed;
                            _procDevice.ArmWbs1GetTime = (ts.Hours * 3600) + (ts.Minutes * 60) + ts.Seconds;
                            break;

                        case 1114:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(1114)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 319);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementWBS1_Communication != MEASUREMENT_WBS1_COMMUNICATION.MEASUREMENT_PUT_FINISH) break;
                            if ((_RunArm == ROBOT_ARM_ID.UP && _ArmUpWaferInfo == null) || (_RunArm == ROBOT_ARM_ID.DOWN && _ArmDownWaferInfo == null)) break;

                            CommunicationInterlock = false;
                            _ArmCommunication = ARM_COMMUNICATION.ARM_NONE;
                            startTime = DateTime.Now;
                            NextSeq();
                            break;

                        case 1115:
                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(1115)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 320);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementWBS1_Communication != MEASUREMENT_WBS1_COMMUNICATION.MEASUREMENT_NONE) break;

                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            {
                                if (_RunArm == ROBOT_ARM_ID.UP)
                                    _procDevice.Gem.SendS6F11_MODULE_WAFER_RECEIVED(_ArmUpWaferInfo.LoadportId, _ArmUpWaferInfo.FoupID, _ArmUpWaferInfo.LotID, MOVE_MODULE_ID.ARM_UP, _ArmUpWaferInfo.WaferID, _ArmUpWaferInfo.SlotNum + 1);
                                else
                                    _procDevice.Gem.SendS6F11_MODULE_WAFER_RECEIVED(_ArmDownWaferInfo.LoadportId, _ArmDownWaferInfo.FoupID, _ArmDownWaferInfo.LotID, MOVE_MODULE_ID.ARM_DOWN, _ArmDownWaferInfo.WaferID, _ArmDownWaferInfo.SlotNum + 1);
                            }

                            if (_RunArm == ROBOT_ARM_ID.UP)
                            {
                                if (_ArmUpWaferInfo.MSC_Wafer)
                                    _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_UP, "CHECK_WAFER");
                                else
                                    _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_UP, Enum.GetName(typeof(LOADPORT_ID), _ArmUpWaferInfo.LoadportId) + "_" + (_ArmUpWaferInfo.SlotNum + 1).ToString());
                            }
                            else
                            {
                                if (_ArmDownWaferInfo.MSC_Wafer)
                                    _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_DOWN, "CHECK_WAFER");
                                else
                                    _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_DOWN, Enum.GetName(typeof(LOADPORT_ID), _ArmDownWaferInfo.LoadportId) + "_" + (_ArmDownWaferInfo.SlotNum + 1).ToString());
                            }

                            WriteSeqMsg("WBS1 TO ARM  GET FINISH" + _procJobs.WaferInfo(_RunArm == ROBOT_ARM_ID.UP ? _ArmUpWaferInfo : _ArmDownWaferInfo), MSG_TYPE.WORK);
                            if (bAborting) NextSeq(302);
                            else NextSeq((int)ARM_SEQ.N501_RUN);
                            break;

                        ////////////////////////////////////////////////////////////////
                        //MEASURE 2 에서 받기(마스터)
                        ////////////////////////////////////////////////////////////////
                        case (int)ARM_SEQ.N1201_MEASUREMENT_MSC_GET:
                            if (_MeasurementSeq._MeasurementMSC_WaferInfo == null)
                            {
                                if (_RunArm == ROBOT_ARM_ID.UP) bUpGetCheck = true;
                                else bDownGetCheck = true;

                                NextSeq((int)ARM_SEQ.N501_RUN);
                                break;
                            }

                            if ((_RunArm == ROBOT_ARM_ID.UP && _ArmUpWaferInfo != null) || (_RunArm == ROBOT_ARM_ID.DOWN && _ArmDownWaferInfo != null))
                            {
                                if (_RunArm == ROBOT_ARM_ID.UP) bUpGetCheck = true;
                                else bDownGetCheck = true;

                                NextSeq((int)ARM_SEQ.N501_RUN);
                                break;
                            }

                            NextSeq(1211);
                            startTime = DateTime.Now;
                            break;

                        case 1211:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(1211)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 322);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementMSC_Communication != MEASUREMENT_MSC_COMMUNICATION.MEASUREMENT_PUT_READY) break;

                            CommunicationInterlock = true;
                            _ArmCommunication = _RunArm == ROBOT_ARM_ID.UP ? ARM_COMMUNICATION.ARM1_GET_MEASUREMENT_MSC_READY : ARM_COMMUNICATION.ARM2_GET_MEASUREMENT_MSC_READY;
                            WriteSeqMsg("MSC TO ARM GET START" + _procJobs.WaferInfo(_MeasurementSeq._MeasurementMSC_WaferInfo), MSG_TYPE.WORK);
                            startTime = DateTime.Now;
                            NextSeq();
                            break;

                        case 1212:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(1212)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 323);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementMSC_Communication != MEASUREMENT_MSC_COMMUNICATION.MEASUREMENT_PUT_CHECK) break;

                            WriteSeqMsg("MSC CHECK FINISH", MSG_TYPE.WORK);
                            NextSeq();
                            break;

                        case 1213:
                            sw.Restart();
                            if (_procDevice.TakeWaferFromASrc(ROBOT_STAGES_NAME.MEASUREMENT_MSC, 1, _RunArm, false) == _FALSE)
                            {
                                strMsg = "MSC Take Wafer Error";
                                WriteSeqMsg(_procDevice.ErrorDescription, MSG_TYPE.ERROR, _currArmSeq);
                                _procMain.SendGemError("[Arm] " + strMsg, 344);
                                _procJobs._doAbortAutorunThr = true;
                                NextSeq((int)ARM_SEQ.N301_STOP);
                            }
                            else
                            {
                                if (_procJobs.bDryRun) Thread.Sleep(500);

                                _ArmCommunication = _RunArm == ROBOT_ARM_ID.UP ? ARM_COMMUNICATION.ARM1_GET_MEASUREMENT_MSC_FINISH : ARM_COMMUNICATION.ARM2_GET_MEASUREMENT_MSC_FINISH;
                                startTime = DateTime.Now;
                                NextSeq();
                            }
                            sw.Stop();
                            ts = sw.Elapsed;
                            _procDevice.ArmMscGetTime = (ts.Hours * 3600) + (ts.Minutes * 60) + ts.Seconds;
                            break;

                        case 1214:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(1214)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 324);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementMSC_Communication != MEASUREMENT_MSC_COMMUNICATION.MEASUREMENT_PUT_FINISH) break;
                            if ((_RunArm == ROBOT_ARM_ID.UP && _ArmUpWaferInfo == null) || (_RunArm == ROBOT_ARM_ID.DOWN && _ArmDownWaferInfo == null)) break;

                            CommunicationInterlock = false;
                            _ArmCommunication = ARM_COMMUNICATION.ARM_NONE;
                            startTime = DateTime.Now;

                            if (!_MeasurementSeq.CheckWaferFirst)
                                bLpmGetStart = true;
                            else
                                bLpmGetStart = false;
                            NextSeq();
                            break;

                        case 1215:
                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(1215)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 325);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementMSC_Communication != MEASUREMENT_MSC_COMMUNICATION.MEASUREMENT_NONE) break;

                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            {
                                if (_RunArm == ROBOT_ARM_ID.UP)
                                    _procDevice.Gem.SendS6F11_MODULE_WAFER_RECEIVED(_ArmUpWaferInfo.LoadportId, _ArmUpWaferInfo.FoupID, _ArmUpWaferInfo.LotID, MOVE_MODULE_ID.ARM_UP, _ArmUpWaferInfo.WaferID, _ArmUpWaferInfo.SlotNum + 1);
                                else
                                    _procDevice.Gem.SendS6F11_MODULE_WAFER_RECEIVED(_ArmDownWaferInfo.LoadportId, _ArmDownWaferInfo.FoupID, _ArmDownWaferInfo.LotID, MOVE_MODULE_ID.ARM_DOWN, _ArmDownWaferInfo.WaferID, _ArmDownWaferInfo.SlotNum + 1);
                            }

                            if (_RunArm == ROBOT_ARM_ID.UP)
                            {
                                if (_ArmUpWaferInfo.MSC_Wafer)
                                    _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_UP, "CHECK_WAFER");
                                else
                                    _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_UP, Enum.GetName(typeof(LOADPORT_ID), _ArmUpWaferInfo.LoadportId) + "_" + (_ArmUpWaferInfo.SlotNum + 1).ToString());
                            }
                            else
                            {
                                if (_ArmDownWaferInfo.MSC_Wafer)
                                    _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_DOWN, "CHECK_WAFER");
                                else
                                    _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_DOWN, Enum.GetName(typeof(LOADPORT_ID), _ArmDownWaferInfo.LoadportId) + "_" + (_ArmDownWaferInfo.SlotNum + 1).ToString());
                            }

                            WriteSeqMsg("MSC TO ARM  GET FINISH" + _procJobs.WaferInfo(_RunArm == ROBOT_ARM_ID.UP ? _ArmUpWaferInfo : _ArmDownWaferInfo), MSG_TYPE.WORK);
                            NextSeq((int)ARM_SEQ.N501_RUN);
                            break;

                        ////////////////////////////////////////////////////////////////
                        //MEASURE 3 에서 받기(얼라인)
                        ////////////////////////////////////////////////////////////////
                        case (int)ARM_SEQ.N1301_MEASUREMENT_WBS2_GET:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if ((_MeasurementSeq._MeasurementMLC_WaferInfo != null && _MeasurementSeq._MeasurementWBS2_WaferInfo.AlignRemainNum == 0) ||
                                //(_MeasurementSeq._MeasurementWBS2_WaferInfo != null && _MeasurementSeq._MeasurementWBS2_WaferInfo.AlignRemainNum != 0) ||
                                _MeasurementSeq._MeasurementWBS2_WaferInfo == null)
                            {
                                if (_RunArm == ROBOT_ARM_ID.UP) bUpGetCheck = true;
                                else bDownGetCheck = true;

                                NextSeq((int)ARM_SEQ.N501_RUN);
                                break;
                            }

                            if ((_RunArm == ROBOT_ARM_ID.UP && _ArmUpWaferInfo != null) || (_RunArm == ROBOT_ARM_ID.DOWN && _ArmDownWaferInfo != null))
                            {
                                if (_RunArm == ROBOT_ARM_ID.UP) bUpGetCheck = true;
                                else bDownGetCheck = true;

                                NextSeq((int)ARM_SEQ.N501_RUN);
                                break;
                            }

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(1301)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 326);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (!bAborting && !_MeasurementSeq._MeasurementWBS2_WaferInfo.WBS2_TimeOK) break;

                            startTime = DateTime.Now;
                            NextSeq(1311);
                            break;

                        case 1311:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(1311)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 327);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementWBS2_Communication != MEASUREMENT_WBS2_COMMUNICATION.MEASUREMENT_PUT_READY) break;

                            CommunicationInterlock = true;
                            _ArmCommunication = _RunArm == ROBOT_ARM_ID.UP ? ARM_COMMUNICATION.ARM1_GET_MEASUREMENT_WBS2_READY : ARM_COMMUNICATION.ARM2_GET_MEASUREMENT_WBS2_READY;
                            WriteSeqMsg("WBS2 TO ARM GET START" + _procJobs.WaferInfo(_MeasurementSeq._MeasurementWBS2_WaferInfo), MSG_TYPE.WORK);
                            startTime = DateTime.Now;
                            NextSeq();
                            break;

                        case 1312:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(1312)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 328);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementWBS2_Communication != MEASUREMENT_WBS2_COMMUNICATION.MEASUREMENT_PUT_CHECK) break;

                            WriteSeqMsg("WBS2 CHECK FINISH", MSG_TYPE.WORK);
                            NextSeq();
                            break;

                        case 1313:
                            sw.Restart();
                            if (_procDevice.TakeWaferFromASrc(ROBOT_STAGES_NAME.MEASUREMENT_WBS2, 1, _RunArm, false) == _FALSE)
                            {
                                strMsg = "WBS2 Take Wafer Error";
                                WriteSeqMsg(_procDevice.ErrorDescription, MSG_TYPE.ERROR, _currArmSeq);
                                _procMain.SendGemError("[Arm] " + strMsg, 345);
                                _procJobs._doAbortAutorunThr = true;
                                NextSeq((int)ARM_SEQ.N301_STOP);
                            }
                            else
                            {
                                if (_procJobs.bDryRun) Thread.Sleep(500);

                                _ArmCommunication = _RunArm == ROBOT_ARM_ID.UP ? ARM_COMMUNICATION.ARM1_GET_MEASUREMENT_WBS2_FINISH : ARM_COMMUNICATION.ARM2_GET_MEASUREMENT_WBS2_FINISH;
                                startTime = DateTime.Now;
                                NextSeq();
                            }
                            sw.Stop();
                            ts = sw.Elapsed;
                            _procDevice.ArmWbs2GetTime = (ts.Hours * 3600) + (ts.Minutes * 60) + ts.Seconds;
                            break;

                        case 1314:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(1314)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 329);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementWBS2_Communication != MEASUREMENT_WBS2_COMMUNICATION.MEASUREMENT_PUT_FINISH) break;
                            if ((_RunArm == ROBOT_ARM_ID.UP && _ArmUpWaferInfo == null) || (_RunArm == ROBOT_ARM_ID.DOWN && _ArmDownWaferInfo == null)) break;

                            CommunicationInterlock = false;
                            _ArmCommunication = ARM_COMMUNICATION.ARM_NONE;
                            startTime = DateTime.Now;
                            NextSeq();
                            break;

                        case 1315:
                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(1315)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 330);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementWBS2_Communication != MEASUREMENT_WBS2_COMMUNICATION.MEASUREMENT_NONE) break;

                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            {
                                if (_RunArm == ROBOT_ARM_ID.UP)
                                    _procDevice.Gem.SendS6F11_MODULE_WAFER_RECEIVED(_ArmUpWaferInfo.LoadportId, _ArmUpWaferInfo.FoupID, _ArmUpWaferInfo.LotID, MOVE_MODULE_ID.ARM_UP, _ArmUpWaferInfo.WaferID, _ArmUpWaferInfo.SlotNum + 1);
                                else
                                    _procDevice.Gem.SendS6F11_MODULE_WAFER_RECEIVED(_ArmDownWaferInfo.LoadportId, _ArmDownWaferInfo.FoupID, _ArmDownWaferInfo.LotID, MOVE_MODULE_ID.ARM_DOWN, _ArmDownWaferInfo.WaferID, _ArmDownWaferInfo.SlotNum + 1);
                            }

                            if (_RunArm == ROBOT_ARM_ID.UP)
                            {
                                if (_ArmUpWaferInfo.MSC_Wafer)
                                    _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_UP, "CHECK_WAFER");
                                else
                                    _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_UP, Enum.GetName(typeof(LOADPORT_ID), _ArmUpWaferInfo.LoadportId) + "_" + (_ArmUpWaferInfo.SlotNum + 1).ToString());
                            }
                            else
                            {
                                if (_ArmDownWaferInfo.MSC_Wafer)
                                    _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_DOWN, "CHECK_WAFER");
                                else
                                    _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_DOWN, Enum.GetName(typeof(LOADPORT_ID), _ArmDownWaferInfo.LoadportId) + "_" + (_ArmDownWaferInfo.SlotNum + 1).ToString());
                            }

                            WriteSeqMsg("WBS2 TO ARM  GET FINISH" + _procJobs.WaferInfo(_RunArm == ROBOT_ARM_ID.UP ? _ArmUpWaferInfo : _ArmDownWaferInfo), MSG_TYPE.WORK);
                            if (bAborting) NextSeq(302);
                            else NextSeq((int)ARM_SEQ.N501_RUN);
                            break;

                        ////////////////////////////////////////////////////////////////
                        //MEASURE 4 에서 받기(측정)
                        ////////////////////////////////////////////////////////////////
                        case (int)ARM_SEQ.N1401_MEASUREMENT_MLC_GET:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }
                            if (_MeasurementSeq._MeasurementMLC_WaferInfo == null)
                            {
                                if (_RunArm == ROBOT_ARM_ID.UP) bUpGetCheck = true;
                                else bDownGetCheck = true;

                                NextSeq((int)ARM_SEQ.N501_RUN);
                                break;
                            }

                            if ((_RunArm == ROBOT_ARM_ID.UP && _ArmUpWaferInfo != null) || (_RunArm == ROBOT_ARM_ID.DOWN && _ArmDownWaferInfo != null))
                            {
                                if (_RunArm == ROBOT_ARM_ID.UP) bUpGetCheck = true;
                                else bDownGetCheck = true;

                                NextSeq((int)ARM_SEQ.N501_RUN);
                                break;
                            }

                            if (_MeasurementSeq._MeasurementMLC_WaferInfo.MeasureOK > 0 || bAborting)
                            {
                                startTime = DateTime.Now;
                                NextSeq(1411);
                            }

                            break;

                        case 1411:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(1411)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 332);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementMLC_Communication != MEASUREMENT_MLC_COMMUNICATION.MEASUREMENT_PUT_READY) break;

                            CommunicationInterlock = true;
                            _ArmCommunication = _RunArm == ROBOT_ARM_ID.UP ? ARM_COMMUNICATION.ARM1_GET_MEASUREMENT_MLC_READY : ARM_COMMUNICATION.ARM2_GET_MEASUREMENT_MLC_READY;
                            WriteSeqMsg("MLC TO ARM GET START" + _procJobs.WaferInfo(_MeasurementSeq._MeasurementMLC_WaferInfo), MSG_TYPE.WORK);
                            startTime = DateTime.Now;
                            NextSeq();
                            break;

                        case 1412:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(1412)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 333);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementMLC_Communication != MEASUREMENT_MLC_COMMUNICATION.MEASUREMENT_PUT_CHECK) break;

                            WriteSeqMsg("MLC CHECK FINISH", MSG_TYPE.WORK);
                            NextSeq();
                            break;

                        case 1413:
                            sw.Restart();
                            if (_procDevice.TakeWaferFromASrc(ROBOT_STAGES_NAME.MEASUREMENT_MLC, 1, _RunArm, false) == _FALSE)
                            {
                                strMsg = "MLC Take Wafer Error";
                                WriteSeqMsg(_procDevice.ErrorDescription, MSG_TYPE.ERROR, _currArmSeq);
                                _procMain.SendGemError("[Arm] " + strMsg, 346);
                                _procJobs._doAbortAutorunThr = true;
                                NextSeq((int)ARM_SEQ.N301_STOP);
                            }
                            else
                            {
                                if (_procJobs.bDryRun) Thread.Sleep(500);

                                _ArmCommunication = _RunArm == ROBOT_ARM_ID.UP ? ARM_COMMUNICATION.ARM1_GET_MEASUREMENT_MLC_FINISH : ARM_COMMUNICATION.ARM2_GET_MEASUREMENT_MLC_FINISH;
                                startTime = DateTime.Now;
                                NextSeq();
                            }
                            sw.Stop();
                            ts = sw.Elapsed;
                            _procDevice.ArmMlcGetTime = (ts.Hours * 3600) + (ts.Minutes * 60) + ts.Seconds;
                            break;

                        case 1414:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(1414)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 334);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementMLC_Communication != MEASUREMENT_MLC_COMMUNICATION.MEASUREMENT_PUT_FINISH) break;
                            if ((_RunArm == ROBOT_ARM_ID.UP && _ArmUpWaferInfo == null) || (_RunArm == ROBOT_ARM_ID.DOWN && _ArmDownWaferInfo == null)) break;

                            double revise_X = 0;
                            double revise_Y = 0;

                            _procDevice.CheckReviseValue(ref revise_X, ref revise_Y);

                            WriteLogAwc(MEASUREMENT_ID.MLC, _procJobs.WaferInfo(_RunArm == ROBOT_ARM_ID.UP ? _ArmUpWaferInfo : _ArmDownWaferInfo) + "GET AWC = " + revise_X + "," + revise_Y);
                            //WriteLogModule(DEVICE_MODULE_ID.NONE, _procJobs.WaferInfo(_RunArm == ROBOT_ARM_ID.UP ? _ArmUpWaferInfo : _ArmDownWaferInfo) + "GET AWC = " + revise_X + "," + revise_Y, MSG_TYPE.WORK);
                            CommunicationInterlock = false;
                            _ArmCommunication = ARM_COMMUNICATION.ARM_NONE;
                            startTime = DateTime.Now;
                            NextSeq();
                            break;

                        case 1415:
                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(1415)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 335);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementMLC_Communication != MEASUREMENT_MLC_COMMUNICATION.MEASUREMENT_NONE) break;

                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            {
                                if (_RunArm == ROBOT_ARM_ID.UP)
                                    _procDevice.Gem.SendS6F11_MODULE_WAFER_RECEIVED(_ArmUpWaferInfo.LoadportId, _ArmUpWaferInfo.FoupID, _ArmUpWaferInfo.LotID, MOVE_MODULE_ID.ARM_UP, _ArmUpWaferInfo.WaferID, _ArmUpWaferInfo.SlotNum + 1);
                                else
                                    _procDevice.Gem.SendS6F11_MODULE_WAFER_RECEIVED(_ArmDownWaferInfo.LoadportId, _ArmDownWaferInfo.FoupID, _ArmDownWaferInfo.LotID, MOVE_MODULE_ID.ARM_DOWN, _ArmDownWaferInfo.WaferID, _ArmDownWaferInfo.SlotNum + 1);
                            }

                            if (_RunArm == ROBOT_ARM_ID.UP)
                            {
                                if (_ArmUpWaferInfo.MSC_Wafer)
                                    _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_UP, "CHECK_WAFER");
                                else
                                    _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_UP, Enum.GetName(typeof(LOADPORT_ID), _ArmUpWaferInfo.LoadportId) + "_" + (_ArmUpWaferInfo.SlotNum + 1).ToString());
                            }
                            else
                            {
                                if (_ArmDownWaferInfo.MSC_Wafer)
                                    _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_DOWN, "CHECK_WAFER");
                                else
                                    _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_DOWN, Enum.GetName(typeof(LOADPORT_ID), _ArmDownWaferInfo.LoadportId) + "_" + (_ArmDownWaferInfo.SlotNum + 1).ToString());
                            }

                            WriteSeqMsg("MLC TO ARM  GET FINISH" + _procJobs.WaferInfo(_RunArm == ROBOT_ARM_ID.UP ? _ArmUpWaferInfo : _ArmDownWaferInfo), MSG_TYPE.WORK);
                            if (bAborting) NextSeq(302);
                            else NextSeq((int)ARM_SEQ.N501_RUN);
                            break;

                        ////////////////////////////////////////////////////////////////
                        //LOADPORT로 보내기
                        ////////////////////////////////////////////////////////////////
                        case (int)ARM_SEQ.N2001_LOADPORT_PUT:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_procJobs.IsRunningAutorun() == _FALSE && !_procDevice._MscRun)
                            {
                                NextSeq((int)ARM_SEQ.N501_RUN);
                                break;
                            }

                            if (_LoadPortSeq._nowRunPort == LOADPORT_ID.NONE || (_RunArm == ROBOT_ARM_ID.UP && _ArmUpWaferInfo == null) || (_RunArm == ROBOT_ARM_ID.DOWN && _ArmDownWaferInfo == null))
                                NextSeq((int)ARM_SEQ.N501_RUN);
                            else if (_LoadPortSeq._nowRunPort == LOADPORT_ID.LEFT || _LoadPortSeq._nowRunPort == LOADPORT_ID.RIGHT)
                            {
                                startTime = DateTime.Now;
                                NextSeq();
                            }

                            break;

                        case 2002:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(2002)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 361);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (((_RunArm == ROBOT_ARM_ID.UP && _ArmUpWaferInfo.LoadportId == LOADPORT_ID.LEFT) || (_RunArm == ROBOT_ARM_ID.DOWN && _ArmDownWaferInfo.LoadportId == LOADPORT_ID.LEFT)) &&
                                _LoadPortSeq._LeftLoadportCommunication == LOADPORT_LEFT_COMMUNICATION.LOADPORT_LEFT_GET_READY)
                                NextSeq(2011);
                            else if (((_RunArm == ROBOT_ARM_ID.UP && _ArmUpWaferInfo.LoadportId == LOADPORT_ID.RIGHT) || (_RunArm == ROBOT_ARM_ID.DOWN && _ArmDownWaferInfo.LoadportId == LOADPORT_ID.RIGHT)) &&
                                _LoadPortSeq._RightLoadportCommunication == LOADPORT_RIGHT_COMMUNICATION.LOADPORT_RIGHT_GET_READY)
                                NextSeq(2061);

                            break;

                        ////////////////////////////////////////////////////////////////
                        //LEFT LOADPORT로 보내기
                        case 2011:
                            ArmInWafer = _procDevice.GetCurrentWaferPosRobot();
                            if (ArmInWafer[(int)_RunArm] != WAFER_POS_STATUS.ON_WAFER)
                            {
                                if (_RunArm == ROBOT_ARM_ID.UP) bUpPutCheck = true;
                                else bDownPutCheck = true;

                                NextSeq((int)ARM_SEQ.N501_RUN);
                                break;
                            }

                            if (_procJobs.IsLoadedLeftModules() == _FALSE) break;

                            CommunicationInterlock = true;
                            _ArmCommunication = _RunArm == ROBOT_ARM_ID.UP ? ARM_COMMUNICATION.ARM1_PUT_LEFT_LOADPORT_READY : ARM_COMMUNICATION.ARM2_PUT_LEFT_LOADPORT_READY;

                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            {
                                if (_RunArm == ROBOT_ARM_ID.UP)
                                    _procDevice.Gem.SendS6F11_WAFER_IN_TO_FOUP(_ArmUpWaferInfo.LoadportId, _ArmUpWaferInfo.FoupID, _ArmUpWaferInfo.LotID, _ArmUpWaferInfo.WaferID, _ArmUpWaferInfo.SlotNum + 1);
                                else
                                    _procDevice.Gem.SendS6F11_WAFER_IN_TO_FOUP(_ArmDownWaferInfo.LoadportId, _ArmDownWaferInfo.FoupID, _ArmDownWaferInfo.LotID, _ArmDownWaferInfo.WaferID, _ArmDownWaferInfo.SlotNum + 1);
                            }

                            WriteSeqMsg("ARM TO LP1 PUT START" + _procJobs.WaferInfo(_RunArm == ROBOT_ARM_ID.UP ? _ArmUpWaferInfo : _ArmDownWaferInfo), MSG_TYPE.WORK);
                            if (_RunArm == ROBOT_ARM_ID.UP)
                                _ArmUpWaferInfo.Time.ARM_RobotToLpm_Move_StartTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                            else
                                _ArmDownWaferInfo.Time.ARM_RobotToLpm_Move_StartTime = DateTime.Now.ToString("yyyyMMddHHmmssff");

                            NextSeq();
                            break;

                        case 2012:
                            sw.Restart();
                            if (_procDevice.PutWaferToADest(ROBOT_STAGES_NAME.LOADPORT_LEFT, _RunArm == ROBOT_ARM_ID.UP ? _ArmUpWaferInfo.SlotNum + 1 : _ArmDownWaferInfo.SlotNum + 1, _RunArm, false) == _FALSE)
                            {
                                strMsg = "Left Loadport Put Wafer Error";
                                WriteSeqMsg(_procDevice.ErrorDescription, MSG_TYPE.ERROR, _currArmSeq);
                                _procMain.SendGemError("[Arm] " + strMsg, 351);
                                _procJobs._doAbortAutorunThr = true;
                                NextSeq((int)ARM_SEQ.N301_STOP);
                            }
                            else
                            {
                                if (_procJobs.bDryRun) Thread.Sleep(500);

                                if (_RunArm == ROBOT_ARM_ID.UP)
                                {
                                    _ArmCommunication = ARM_COMMUNICATION.ARM1_PUT_LEFT_LOADPORT_FINISH;
                                    _ArmUpWaferInfo.Time.ARM_RobotToLpm_Move_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");

                                    //if (_ArmUpWaferInfo.WaferStatus != SLOT_STATUS.FINISH)
                                    //    _ArmUpWaferInfo.WaferStatus = SLOT_STATUS.IN_WAFER;
                                }
                                else
                                {
                                    _ArmCommunication = ARM_COMMUNICATION.ARM2_PUT_LEFT_LOADPORT_FINISH;
                                    _ArmDownWaferInfo.Time.ARM_RobotToLpm_Move_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");

                                    //if (_ArmDownWaferInfo.WaferStatus != SLOT_STATUS.FINISH)
                                    //    _ArmDownWaferInfo.WaferStatus = SLOT_STATUS.IN_WAFER;
                                }

                                var gridViewLeft = _procMain.FormJobs._frmJobsMain.GetGridViewObject(LOADPORT_ID.LEFT);

                                if (gridViewLeft.InvokeRequired)
                                {
                                    gridViewLeft.Invoke(new System.Windows.Forms.MethodInvoker(() =>
                                    {
                                        if (_RunArm == ROBOT_ARM_ID.UP)
                                            WinFormUtils.ReDrawAutoMapData(gridViewLeft, _ArmUpWaferInfo.SlotNum + 1, _ArmUpWaferInfo);
                                        else
                                            WinFormUtils.ReDrawAutoMapData(gridViewLeft, _ArmDownWaferInfo.SlotNum + 1, _ArmDownWaferInfo);
                                    }));
                                }

                                //Gem
                                if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                {
                                    if (_RunArm == ROBOT_ARM_ID.UP)
                                        _procDevice.Gem.SendS6F11_MODULE_WAFER_REMOVED(_ArmUpWaferInfo.LoadportId, _ArmUpWaferInfo.FoupID, _ArmUpWaferInfo.LotID, MOVE_MODULE_ID.ARM_UP, _ArmUpWaferInfo.WaferID, _ArmUpWaferInfo.SlotNum + 1);
                                    else
                                        _procDevice.Gem.SendS6F11_MODULE_WAFER_REMOVED(_ArmDownWaferInfo.LoadportId, _ArmDownWaferInfo.FoupID, _ArmDownWaferInfo.LotID, MOVE_MODULE_ID.ARM_DOWN, _ArmDownWaferInfo.WaferID, _ArmDownWaferInfo.SlotNum + 1);
                                }

                                if (_RunArm == ROBOT_ARM_ID.UP)
                                {
                                    _LoadPortSeq._LeftFoupInfo.Mapdata[_ArmUpWaferInfo.SlotNum] = SLOT_STATUS.IN_WAFER;

                                    //Wafer Info
                                    _LoadPortSeq._LeftWaferInfo = _ArmUpWaferInfo;
                                    _LoadPortSeq._LeftWaferInfo.PosInfo = WAFER_POS_INFO.LOADPORT_LEFT;
                                    _ArmUpWaferInfo = null;

                                    _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_UP, "NO_WAFER");
                                }
                                else
                                {
                                    _LoadPortSeq._LeftFoupInfo.Mapdata[_ArmDownWaferInfo.SlotNum] = SLOT_STATUS.IN_WAFER;

                                    //Wafer Info
                                    _LoadPortSeq._LeftWaferInfo = _ArmDownWaferInfo;
                                    _LoadPortSeq._LeftWaferInfo.PosInfo = WAFER_POS_INFO.LOADPORT_LEFT;
                                    _ArmDownWaferInfo = null;

                                    _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_DOWN, "NO_WAFER");
                                }
                                //Delete
                                //CommunicationInterlock = false;
                                startTime = DateTime.Now;
                                NextSeq();
                            }
                            sw.Stop();
                            ts = sw.Elapsed;
                            _procDevice.ArmLpmLeftPutTime = (ts.Hours * 3600) + (ts.Minutes * 60) + ts.Seconds;
                            break;

                        case 2013:
                            //if ((_procJobs._doAbortAutorunThr && !bAborting))
                            //{
                            //    NextSeq((int)ARM_SEQ.N301_STOP);
                            //    break;
                            //}

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(2013)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 362);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_LoadPortSeq._LeftLoadportCommunication != LOADPORT_LEFT_COMMUNICATION.LOADPORT_LEFT_GET_FINISH) break;
                            //ADD
                            CommunicationInterlock = false;
                            _ArmCommunication = ARM_COMMUNICATION.ARM_NONE;
                            startTime = DateTime.Now;
                            NextSeq();
                            break;

                        case 2014:
                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(2014)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 363);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_LoadPortSeq._LeftLoadportCommunication != LOADPORT_LEFT_COMMUNICATION.LOADPORT_LEFT_NONE) break;
                            
                            WriteSeqMsg("ARM TO LP1 PUT FINISH" + _procJobs.WaferInfo(_LoadPortSeq._LeftWaferInfo), MSG_TYPE.WORK);
                            if (bAborting) NextSeq(302);
                            else NextSeq((int)ARM_SEQ.N501_RUN);

                            break;

                        ////////////////////////////////////////////////////////////////
                        //RIGHT LOADPORT로 보내기
                        case 2061:
                            ArmInWafer = _procDevice.GetCurrentWaferPosRobot();
                            if (ArmInWafer[(int)_RunArm] != WAFER_POS_STATUS.ON_WAFER)
                            {
                                if (_RunArm == ROBOT_ARM_ID.UP) bUpPutCheck = true;
                                else bDownPutCheck = true;

                                NextSeq((int)ARM_SEQ.N501_RUN);
                                break;
                            }

                            if (_procJobs.IsLoadedRightModules() == _FALSE) break;

                            CommunicationInterlock = true;
                            _ArmCommunication = _RunArm == ROBOT_ARM_ID.UP ? ARM_COMMUNICATION.ARM1_PUT_RIGHT_LOADPORT_READY : ARM_COMMUNICATION.ARM2_PUT_RIGHT_LOADPORT_READY;

                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            {
                                if (_RunArm == ROBOT_ARM_ID.UP)
                                    _procDevice.Gem.SendS6F11_WAFER_IN_TO_FOUP(_ArmUpWaferInfo.LoadportId, _ArmUpWaferInfo.FoupID, _ArmUpWaferInfo.LotID, _ArmUpWaferInfo.WaferID, _ArmUpWaferInfo.SlotNum + 1);
                                else
                                    _procDevice.Gem.SendS6F11_WAFER_IN_TO_FOUP(_ArmDownWaferInfo.LoadportId, _ArmDownWaferInfo.FoupID, _ArmDownWaferInfo.LotID, _ArmDownWaferInfo.WaferID, _ArmDownWaferInfo.SlotNum + 1);
                            }

                            WriteSeqMsg("ARM TO LP2 PUT START" + _procJobs.WaferInfo(_RunArm == ROBOT_ARM_ID.UP ? _ArmUpWaferInfo : _ArmDownWaferInfo), MSG_TYPE.WORK);
                            if (_RunArm == ROBOT_ARM_ID.UP)
                                _ArmUpWaferInfo.Time.ARM_RobotToLpm_Move_StartTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                            else
                                _ArmDownWaferInfo.Time.ARM_RobotToLpm_Move_StartTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                            NextSeq();
                            break;

                        case 2062:
                            sw.Restart();
                            if (_procDevice.PutWaferToADest(ROBOT_STAGES_NAME.LOADPORT_RIGHT, _RunArm == ROBOT_ARM_ID.UP ? _ArmUpWaferInfo.SlotNum + 1 : _ArmDownWaferInfo.SlotNum + 1, _RunArm, false) == _FALSE)
                            {
                                strMsg = "Right Loadport Put Wafer Error";
                                WriteSeqMsg(_procDevice.ErrorDescription, MSG_TYPE.ERROR, _currArmSeq);
                                _procMain.SendGemError("[Arm] " + strMsg, 352);
                                _procJobs._doAbortAutorunThr = true;
                                NextSeq((int)ARM_SEQ.N301_STOP);
                            }
                            else
                            {
                                if (_procJobs.bDryRun) Thread.Sleep(500);

                                if (_RunArm == ROBOT_ARM_ID.UP)
                                {
                                    _ArmCommunication = ARM_COMMUNICATION.ARM1_PUT_RIGHT_LOADPORT_FINISH;
                                    _ArmUpWaferInfo.Time.ARM_RobotToLpm_Move_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");

                                    //if (_ArmUpWaferInfo.WaferStatus != SLOT_STATUS.FINISH)
                                    //    _ArmUpWaferInfo.WaferStatus = SLOT_STATUS.IN_WAFER;
                                }
                                else
                                {
                                    _ArmCommunication = ARM_COMMUNICATION.ARM2_PUT_RIGHT_LOADPORT_FINISH;
                                    _ArmDownWaferInfo.Time.ARM_RobotToLpm_Move_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");

                                    //if (_ArmDownWaferInfo.WaferStatus != SLOT_STATUS.FINISH)
                                    //    _ArmDownWaferInfo.WaferStatus = SLOT_STATUS.IN_WAFER;
                                }

                                var gridViewRight = _procMain.FormJobs._frmJobsMain.GetGridViewObject(LOADPORT_ID.RIGHT);

                                if (gridViewRight.InvokeRequired)
                                {
                                    gridViewRight.Invoke(new System.Windows.Forms.MethodInvoker(() =>
                                    {
                                        if (_RunArm == ROBOT_ARM_ID.UP)
                                            WinFormUtils.ReDrawAutoMapData(gridViewRight, _ArmUpWaferInfo.SlotNum + 1, _ArmUpWaferInfo);
                                        else
                                            WinFormUtils.ReDrawAutoMapData(gridViewRight, _ArmDownWaferInfo.SlotNum + 1, _ArmDownWaferInfo);
                                    }));
                                }

                                //Gem
                                if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                {
                                    if (_RunArm == ROBOT_ARM_ID.UP)
                                        _procDevice.Gem.SendS6F11_MODULE_WAFER_REMOVED(_ArmUpWaferInfo.LoadportId, _ArmUpWaferInfo.FoupID, _ArmUpWaferInfo.LotID, MOVE_MODULE_ID.ARM_UP, _ArmUpWaferInfo.WaferID, _ArmUpWaferInfo.SlotNum + 1);
                                    else
                                        _procDevice.Gem.SendS6F11_MODULE_WAFER_REMOVED(_ArmDownWaferInfo.LoadportId, _ArmDownWaferInfo.FoupID, _ArmDownWaferInfo.LotID, MOVE_MODULE_ID.ARM_DOWN, _ArmDownWaferInfo.WaferID, _ArmDownWaferInfo.SlotNum + 1);
                                }

                                if (_RunArm == ROBOT_ARM_ID.UP)
                                {
                                    _LoadPortSeq._RightFoupInfo.Mapdata[_ArmUpWaferInfo.SlotNum] = SLOT_STATUS.IN_WAFER;

                                    //Wafer Info
                                    _LoadPortSeq._RightWaferInfo = _ArmUpWaferInfo;
                                    _LoadPortSeq._RightWaferInfo.PosInfo = WAFER_POS_INFO.LOADPORT_RIGHT;
                                    _ArmUpWaferInfo = null;

                                    _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_UP, "NO_WAFER");
                                }
                                else
                                {
                                    _LoadPortSeq._RightFoupInfo.Mapdata[_ArmDownWaferInfo.SlotNum] = SLOT_STATUS.IN_WAFER;

                                    //Wafer Info
                                    _LoadPortSeq._RightWaferInfo = _ArmDownWaferInfo;
                                    _LoadPortSeq._RightWaferInfo.PosInfo = WAFER_POS_INFO.LOADPORT_RIGHT;
                                    _ArmDownWaferInfo = null;

                                    _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_DOWN, "NO_WAFER");
                                }
                                //Delete
                                //CommunicationInterlock = false;
                                startTime = DateTime.Now;
                                NextSeq();
                            }
                            sw.Stop();
                            ts = sw.Elapsed;
                            _procDevice.ArmLpmRigntPutTime = (ts.Hours * 3600) + (ts.Minutes * 60) + ts.Seconds;
                            break;

                        case 2063:
                            //if ((_procJobs._doAbortAutorunThr && !bAborting))
                            //{
                            //    NextSeq((int)ARM_SEQ.N301_STOP);
                            //    break;
                            //}

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(2063)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 364);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_LoadPortSeq._RightLoadportCommunication != LOADPORT_RIGHT_COMMUNICATION.LOADPORT_RIGHT_GET_FINISH) break;
                            //ADD
                            CommunicationInterlock = false;
                            _ArmCommunication = ARM_COMMUNICATION.ARM_NONE;
                            startTime = DateTime.Now;
                            NextSeq();
                            break;

                        case 2064:
                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(2064)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 365);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_LoadPortSeq._RightLoadportCommunication != LOADPORT_RIGHT_COMMUNICATION.LOADPORT_RIGHT_NONE) break;
                            
                            WriteSeqMsg("ARM TO LP2 PUT FINISH" + _procJobs.WaferInfo(_LoadPortSeq._RightWaferInfo), MSG_TYPE.WORK);
                            if (bAborting) NextSeq(302);
                            else NextSeq((int)ARM_SEQ.N501_RUN);

                            break;

                        ////////////////////////////////////////////////////////////////
                        //MEASURE 1 로 보내기(얼라인 & 온도)
                        ////////////////////////////////////////////////////////////////
                        case (int)ARM_SEQ.N2101_MEASUREMENT_WBS1_PUT:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_MeasurementSeq._MeasurementWBS1_WaferInfo != null)
                            {
                                if (_RunArm == ROBOT_ARM_ID.UP) bUpPutCheck = true;
                                else bDownPutCheck = true;

                                NextSeq((int)ARM_SEQ.N501_RUN);
                                break;
                            }

                            if ((_RunArm == ROBOT_ARM_ID.UP && _ArmUpWaferInfo == null) || (_RunArm == ROBOT_ARM_ID.DOWN && _ArmDownWaferInfo == null))
                            {
                                if (_RunArm == ROBOT_ARM_ID.UP) bUpPutCheck = true;
                                else bDownPutCheck = true;

                                NextSeq((int)ARM_SEQ.N501_RUN);
                                break;
                            }

                            startTime = DateTime.Now;
                            NextSeq(2111);
                            break;

                        case 2111:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(2111)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 367);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementWBS1_Communication != MEASUREMENT_WBS1_COMMUNICATION.MEASUREMENT_GET_READY && _MeasurementSeq._MeasurementWBS1_Communication != MEASUREMENT_WBS1_COMMUNICATION.MEASUREMENT_GET_CHECK) break;

                            ////Gem
                            //if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                            //{
                            //    double revise_X = 0;
                            //    double revise_Y = 0;

                            //    _procDevice.CheckReviseValue(ref revise_X, ref revise_Y);
                            //    _procDevice.Gem.SendS6F11_FDC_WBS1_REVISE_VALUE(revise_X, revise_Y);
                            //}

                            CommunicationInterlock = true;
                            if (_RunArm == ROBOT_ARM_ID.UP)
                            {
                                _ArmCommunication = ARM_COMMUNICATION.ARM1_PUT_MEASUREMENT_WBS1_READY;
                                _ArmUpWaferInfo.Time.ARM_RobotToWBS1_Move_StartTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                            }
                            else
                            {
                                _ArmCommunication = ARM_COMMUNICATION.ARM2_PUT_MEASUREMENT_WBS1_READY;
                                _ArmDownWaferInfo.Time.ARM_RobotToWBS1_Move_StartTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                            }
                            WriteSeqMsg("ARM TO WBS1 PUT START" + _procJobs.WaferInfo(_RunArm == ROBOT_ARM_ID.UP ? _ArmUpWaferInfo : _ArmDownWaferInfo), MSG_TYPE.WORK);
                            startTime = DateTime.Now;
                            NextSeq();
                            break;

                        case 2112:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(2112)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 368);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementWBS1_Communication != MEASUREMENT_WBS1_COMMUNICATION.MEASUREMENT_GET_CHECK) break;

                            WriteSeqMsg("WBS1 CHECK FINISH", MSG_TYPE.WORK);
                            NextSeq();
                            break;

                        case 2113:
                            sw.Restart();
                            if (_procDevice.PutWaferToADest(ROBOT_STAGES_NAME.MEASUREMENT_WBS1, 1, _RunArm, false) == _FALSE)
                            {
                                strMsg = "WBS1 Put Wafer Error";
                                WriteSeqMsg(_procDevice.ErrorDescription, MSG_TYPE.ERROR, _currArmSeq);
                                _procMain.SendGemError("[Arm] " + strMsg, 353);
                                _procJobs._doAbortAutorunThr = true;
                                NextSeq((int)ARM_SEQ.N301_STOP);
                            }
                            else
                            {
                                if (_procJobs.bDryRun) Thread.Sleep(500);

                                if (_RunArm == ROBOT_ARM_ID.UP)
                                {
                                    _ArmCommunication = ARM_COMMUNICATION.ARM1_PUT_MEASUREMENT_WBS1_FINISH;
                                    _ArmUpWaferInfo.Time.ARM_RobotToWBS1_Move_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                                }
                                else
                                {
                                    _ArmCommunication = ARM_COMMUNICATION.ARM2_PUT_MEASUREMENT_WBS1_FINISH;
                                    _ArmDownWaferInfo.Time.ARM_RobotToWBS1_Move_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                                }

                                //Gem
                                if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                {
                                    if (_RunArm == ROBOT_ARM_ID.UP)
                                        _procDevice.Gem.SendS6F11_MODULE_WAFER_REMOVED(_ArmUpWaferInfo.LoadportId, _ArmUpWaferInfo.FoupID, _ArmUpWaferInfo.LotID, MOVE_MODULE_ID.ARM_UP, _ArmUpWaferInfo.WaferID, _ArmUpWaferInfo.SlotNum + 1);
                                    else
                                        _procDevice.Gem.SendS6F11_MODULE_WAFER_REMOVED(_ArmDownWaferInfo.LoadportId, _ArmDownWaferInfo.FoupID, _ArmDownWaferInfo.LotID, MOVE_MODULE_ID.ARM_DOWN, _ArmDownWaferInfo.WaferID, _ArmDownWaferInfo.SlotNum + 1);
                                }

                                if (_RunArm == ROBOT_ARM_ID.UP)
                                {
                                    //Wafer Info
                                    _MeasurementSeq._MeasurementWBS1_WaferInfo = _ArmUpWaferInfo;
                                    _MeasurementSeq._MeasurementWBS1_WaferInfo.PosInfo = WAFER_POS_INFO.MEASUREMENT_WBS1;
                                    _ArmUpWaferInfo = null;

                                    _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_UP, "NO_WAFER");
                                }
                                else
                                {
                                    //Wafer Info
                                    _MeasurementSeq._MeasurementWBS1_WaferInfo = _ArmDownWaferInfo;
                                    _MeasurementSeq._MeasurementWBS1_WaferInfo.PosInfo = WAFER_POS_INFO.MEASUREMENT_WBS1;
                                    _ArmDownWaferInfo = null;

                                    _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_DOWN, "NO_WAFER");
                                }
                                //Delete
                                //CommunicationInterlock = false;
                                startTime = DateTime.Now;
                                NextSeq();
                            }
                            sw.Stop();
                            ts = sw.Elapsed;
                            _procDevice.ArmWbs1PutTime = (ts.Hours * 3600) + (ts.Minutes * 60) + ts.Seconds;
                            break;

                        case 2114:
                            //if ((_procJobs._doAbortAutorunThr && !bAborting))
                            //{
                            //    NextSeq((int)ARM_SEQ.N301_STOP);
                            //    break;
                            //}

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(2114)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 369);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementWBS1_Communication != MEASUREMENT_WBS1_COMMUNICATION.MEASUREMENT_GET_FINISH) break;
                            //ADD
                            CommunicationInterlock = false;
                            _ArmCommunication = ARM_COMMUNICATION.ARM_NONE;
                            startTime = DateTime.Now;
                            NextSeq();
                            break;

                        case 2115:
                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(2115)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 370);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementWBS1_Communication != MEASUREMENT_WBS1_COMMUNICATION.MEASUREMENT_NONE) break;

                            WriteSeqMsg("ARM TO WBS1 PUT FINISH" + _procJobs.WaferInfo(_MeasurementSeq._MeasurementWBS1_WaferInfo), MSG_TYPE.WORK);
                            if (bAborting) NextSeq(302);
                            else NextSeq((int)ARM_SEQ.N501_RUN);
                            break;

                        ////////////////////////////////////////////////////////////////
                        //MEASURE 2 로 보내기(마스터)
                        ////////////////////////////////////////////////////////////////
                        case (int)ARM_SEQ.N2201_MEASUREMENT_MSC_PUT:
                            if (_procJobs._doAbortAutorunThr && !bAborting)
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_MeasurementSeq._MeasurementMSC_WaferInfo != null)
                            {
                                if (_RunArm == ROBOT_ARM_ID.UP) bUpPutCheck = true;
                                else bDownPutCheck = true;

                                NextSeq((int)ARM_SEQ.N501_RUN);
                                break;
                            }

                            if ((_RunArm == ROBOT_ARM_ID.UP && _ArmUpWaferInfo == null) || (_RunArm == ROBOT_ARM_ID.DOWN && _ArmDownWaferInfo == null))
                            {
                                if (_RunArm == ROBOT_ARM_ID.UP) bUpPutCheck = true;
                                else bDownPutCheck = true;

                                NextSeq((int)ARM_SEQ.N501_RUN);
                                break;
                            }

                            startTime = DateTime.Now;
                            NextSeq(2211);
                            break;

                        case 2211:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(2211)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 372);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementMSC_Communication != MEASUREMENT_MSC_COMMUNICATION.MEASUREMENT_GET_READY && _MeasurementSeq._MeasurementMSC_Communication != MEASUREMENT_MSC_COMMUNICATION.MEASUREMENT_GET_CHECK) break;

                            CommunicationInterlock = true;
                            _ArmCommunication = _RunArm == ROBOT_ARM_ID.UP ? ARM_COMMUNICATION.ARM1_PUT_MEASUREMENT_MSC_READY : ARM_COMMUNICATION.ARM2_PUT_MEASUREMENT_MSC_READY;
                            WriteSeqMsg("ARM TO MSC PUT START" + _procJobs.WaferInfo(_RunArm == ROBOT_ARM_ID.UP ? _ArmUpWaferInfo : _ArmDownWaferInfo), MSG_TYPE.WORK);
                            startTime = DateTime.Now;
                            NextSeq();
                            break;

                        case 2212:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(2212)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 373);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementMSC_Communication != MEASUREMENT_MSC_COMMUNICATION.MEASUREMENT_GET_CHECK) break;

                            WriteSeqMsg("MSC CHECK FINISH", MSG_TYPE.WORK);
                            NextSeq();
                            break;

                        case 2213:
                            sw.Restart();
                            if (_procDevice.PutWaferToADest(ROBOT_STAGES_NAME.MEASUREMENT_MSC, 1, _RunArm, false) == _FALSE)
                            {
                                strMsg = "MSC Put Wafer Error";
                                WriteSeqMsg(_procDevice.ErrorDescription, MSG_TYPE.ERROR, _currArmSeq);
                                _procMain.SendGemError("[Arm] " + strMsg, 354);
                                _procJobs._doAbortAutorunThr = true;
                                NextSeq((int)ARM_SEQ.N301_STOP);
                            }
                            else
                            {
                                if (_procJobs.bDryRun) Thread.Sleep(500);

                                _ArmCommunication = _RunArm == ROBOT_ARM_ID.UP ? ARM_COMMUNICATION.ARM1_PUT_MEASUREMENT_MSC_FINISH : ARM_COMMUNICATION.ARM2_PUT_MEASUREMENT_MSC_FINISH;

                                //Gem
                                if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                {
                                    if (_RunArm == ROBOT_ARM_ID.UP)
                                        _procDevice.Gem.SendS6F11_MODULE_WAFER_REMOVED(_ArmUpWaferInfo.LoadportId, _ArmUpWaferInfo.FoupID, _ArmUpWaferInfo.LotID, MOVE_MODULE_ID.ARM_UP, _ArmUpWaferInfo.WaferID, _ArmUpWaferInfo.SlotNum + 1);
                                    else
                                        _procDevice.Gem.SendS6F11_MODULE_WAFER_REMOVED(_ArmDownWaferInfo.LoadportId, _ArmDownWaferInfo.FoupID, _ArmDownWaferInfo.LotID, MOVE_MODULE_ID.ARM_DOWN, _ArmDownWaferInfo.WaferID, _ArmDownWaferInfo.SlotNum + 1);
                                }

                                if (_RunArm == ROBOT_ARM_ID.UP)
                                {
                                    //Wafer Info
                                    _MeasurementSeq._MeasurementMSC_WaferInfo = _ArmUpWaferInfo;
                                    _MeasurementSeq._MeasurementMSC_WaferInfo.PosInfo = WAFER_POS_INFO.MEASUREMENT_MSC;
                                    _ArmUpWaferInfo = null;

                                    _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_UP, "NO_WAFER");
                                }
                                else
                                {
                                    //Wafer Info
                                    _MeasurementSeq._MeasurementMSC_WaferInfo = _ArmDownWaferInfo;
                                    _MeasurementSeq._MeasurementMSC_WaferInfo.PosInfo = WAFER_POS_INFO.MEASUREMENT_MSC;
                                    _ArmDownWaferInfo = null;

                                    _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_DOWN, "NO_WAFER");
                                }
                                //Delete
                                //CommunicationInterlock = false;
                                startTime = DateTime.Now;
                                NextSeq();
                            }
                            sw.Stop();
                            ts = sw.Elapsed;
                            _procDevice.ArmMscPutTime = (ts.Hours * 3600) + (ts.Minutes * 60) + ts.Seconds;
                            break;

                        case 2214:
                            //if ((_procJobs._doAbortAutorunThr && !bAborting))
                            //{
                            //    NextSeq((int)ARM_SEQ.N301_STOP);
                            //    break;
                            //}

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(2214)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 374);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementMSC_Communication != MEASUREMENT_MSC_COMMUNICATION.MEASUREMENT_GET_FINISH) break;
                            //ADD
                            CommunicationInterlock = false;
                            _ArmCommunication = ARM_COMMUNICATION.ARM_NONE;
                            startTime = DateTime.Now;
                            NextSeq();
                            break;

                        case 2215:
                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(2215)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 375);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementMSC_Communication != MEASUREMENT_MSC_COMMUNICATION.MEASUREMENT_NONE) break;

                            WriteSeqMsg("ARM TO MSC PUT FINISH" + _procJobs.WaferInfo(_MeasurementSeq._MeasurementMSC_WaferInfo), MSG_TYPE.WORK);
                            if (bAborting) NextSeq(302);
                            else NextSeq((int)ARM_SEQ.N501_RUN);
                            break;

                        ////////////////////////////////////////////////////////////////
                        //MEASURE 3 로 보내기(얼라인)
                        ////////////////////////////////////////////////////////////////
                        case (int)ARM_SEQ.N2301_MEASUREMENT_WBS2_PUT:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_MeasurementSeq._MeasurementWBS2_WaferInfo != null)
                            {
                                if (_RunArm == ROBOT_ARM_ID.UP) bUpPutCheck = true;
                                else bDownPutCheck = true;

                                NextSeq((int)ARM_SEQ.N501_RUN);
                                break;
                            }

                            if ((_RunArm == ROBOT_ARM_ID.UP && _ArmUpWaferInfo == null) || (_RunArm == ROBOT_ARM_ID.DOWN && _ArmDownWaferInfo == null))
                            {
                                if (_RunArm == ROBOT_ARM_ID.UP) bUpPutCheck = true;
                                else bDownPutCheck = true;

                                NextSeq((int)ARM_SEQ.N501_RUN);
                                break;
                            }

                            startTime = DateTime.Now;
                            NextSeq(2311);
                            break;

                        case 2311:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(2311)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 377);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementWBS2_Communication != MEASUREMENT_WBS2_COMMUNICATION.MEASUREMENT_GET_READY && _MeasurementSeq._MeasurementWBS2_Communication != MEASUREMENT_WBS2_COMMUNICATION.MEASUREMENT_GET_CHECK) break;

                            CommunicationInterlock = true;
                            if (_RunArm == ROBOT_ARM_ID.UP)
                            {
                                _ArmCommunication = ARM_COMMUNICATION.ARM1_PUT_MEASUREMENT_WBS2_READY;
                                _ArmUpWaferInfo.Time.ARM_RobotToWBS2_Move_StartTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                            }
                            else
                            {
                                _ArmCommunication = ARM_COMMUNICATION.ARM2_PUT_MEASUREMENT_WBS2_READY;
                                _ArmDownWaferInfo.Time.ARM_RobotToWBS2_Move_StartTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                            }
                            WriteSeqMsg("ARM TO WBS2 PUT START" + _procJobs.WaferInfo(_RunArm == ROBOT_ARM_ID.UP ? _ArmUpWaferInfo : _ArmDownWaferInfo), MSG_TYPE.WORK);
                            startTime = DateTime.Now;
                            NextSeq();
                            break;

                        case 2312:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(2312)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 378);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementWBS2_Communication != MEASUREMENT_WBS2_COMMUNICATION.MEASUREMENT_GET_CHECK) break;

                            WriteSeqMsg("WBS2 CHECK FINISH", MSG_TYPE.WORK);
                            NextSeq();
                            break;

                        case 2313:
                            sw.Restart();
                            if (_procDevice.PutWaferToADest(ROBOT_STAGES_NAME.MEASUREMENT_WBS2, 1, _RunArm, false) == _FALSE)
                            {
                                strMsg = "WBS2 Put Wafer Error";
                                WriteSeqMsg(_procDevice.ErrorDescription, MSG_TYPE.ERROR, _currArmSeq);
                                _procMain.SendGemError("[Arm] " + strMsg, 355);
                                _procJobs._doAbortAutorunThr = true;
                                NextSeq((int)ARM_SEQ.N301_STOP);
                            }
                            else
                            {
                                if (_procJobs.bDryRun) Thread.Sleep(500);

                                if (_RunArm == ROBOT_ARM_ID.UP)
                                {
                                    _ArmCommunication = ARM_COMMUNICATION.ARM1_PUT_MEASUREMENT_WBS2_FINISH;
                                    _ArmUpWaferInfo.Time.ARM_RobotToWBS2_Move_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                                }
                                else
                                {
                                    _ArmCommunication = ARM_COMMUNICATION.ARM2_PUT_MEASUREMENT_WBS2_FINISH;
                                    _ArmDownWaferInfo.Time.ARM_RobotToWBS2_Move_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                                }

                                //Gem
                                if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                {
                                    if (_RunArm == ROBOT_ARM_ID.UP)
                                        _procDevice.Gem.SendS6F11_MODULE_WAFER_REMOVED(_ArmUpWaferInfo.LoadportId, _ArmUpWaferInfo.FoupID, _ArmUpWaferInfo.LotID, MOVE_MODULE_ID.ARM_UP, _ArmUpWaferInfo.WaferID, _ArmUpWaferInfo.SlotNum + 1);
                                    else
                                        _procDevice.Gem.SendS6F11_MODULE_WAFER_REMOVED(_ArmDownWaferInfo.LoadportId, _ArmDownWaferInfo.FoupID, _ArmDownWaferInfo.LotID, MOVE_MODULE_ID.ARM_DOWN, _ArmDownWaferInfo.WaferID, _ArmDownWaferInfo.SlotNum + 1);
                                }

                                if (_RunArm == ROBOT_ARM_ID.UP)
                                {
                                    //Wafer Info
                                    _MeasurementSeq._MeasurementWBS2_WaferInfo = _ArmUpWaferInfo;
                                    _MeasurementSeq._MeasurementWBS2_WaferInfo.PosInfo = WAFER_POS_INFO.MEASUREMENT_WBS2;
                                    _ArmUpWaferInfo = null;

                                    _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_UP, "NO_WAFER");
                                }
                                else
                                {
                                    //Wafer Info
                                    _MeasurementSeq._MeasurementWBS2_WaferInfo = _ArmDownWaferInfo;
                                    _MeasurementSeq._MeasurementWBS2_WaferInfo.PosInfo = WAFER_POS_INFO.MEASUREMENT_WBS2;
                                    _ArmDownWaferInfo = null;

                                    _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_DOWN, "NO_WAFER");
                                }
                                //Delete
                                //CommunicationInterlock = false;
                                startTime = DateTime.Now;
                                NextSeq();
                            }
                            sw.Stop();
                            ts = sw.Elapsed;
                            _procDevice.ArmWbs2PutTime = (ts.Hours * 3600) + (ts.Minutes * 60) + ts.Seconds;
                            break;

                        case 2314:
                            //if ((_procJobs._doAbortAutorunThr && !bAborting))
                            //{
                            //    NextSeq((int)ARM_SEQ.N301_STOP);
                            //    break;
                            //}

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(2314)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 379);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementWBS2_Communication != MEASUREMENT_WBS2_COMMUNICATION.MEASUREMENT_GET_FINISH) break;
                            //ADD
                            CommunicationInterlock = false;
                            _ArmCommunication = ARM_COMMUNICATION.ARM_NONE;
                            startTime = DateTime.Now;
                            NextSeq();
                            break;

                        case 2315:
                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(2315)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 380);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementWBS2_Communication != MEASUREMENT_WBS2_COMMUNICATION.MEASUREMENT_NONE) break;

                            WriteSeqMsg("ARM TO WBS2 PUT FINISH" + _procJobs.WaferInfo(_MeasurementSeq._MeasurementWBS2_WaferInfo), MSG_TYPE.WORK);
                            if (bAborting) NextSeq(302);
                            else NextSeq((int)ARM_SEQ.N501_RUN);
                            break;

                        ////////////////////////////////////////////////////////////////
                        //MEASURE 4 로 보내기(측정)
                        ////////////////////////////////////////////////////////////////
                        case (int)ARM_SEQ.N2401_MEASUREMENT_MLC_PUT:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_MeasurementSeq._MeasurementMLC_WaferInfo != null)
                            {
                                if (_RunArm == ROBOT_ARM_ID.UP) bUpPutCheck = true;
                                else bDownPutCheck = true;

                                NextSeq((int)ARM_SEQ.N501_RUN);
                                break;
                            }

                            if ((_RunArm == ROBOT_ARM_ID.UP && _ArmUpWaferInfo == null) || (_RunArm == ROBOT_ARM_ID.DOWN && _ArmDownWaferInfo == null))
                            {
                                if (_RunArm == ROBOT_ARM_ID.UP) bUpPutCheck = true;
                                else bDownPutCheck = true;

                                NextSeq((int)ARM_SEQ.N501_RUN);
                                break;
                            }

                            startTime = DateTime.Now;
                            NextSeq(2411);
                            break;

                        case 2411:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(2411)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 382);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementMLC_Communication != MEASUREMENT_MLC_COMMUNICATION.MEASUREMENT_GET_READY && _MeasurementSeq._MeasurementMLC_Communication != MEASUREMENT_MLC_COMMUNICATION.MEASUREMENT_GET_CHECK) break;

                            CommunicationInterlock = true;
                            if (_RunArm == ROBOT_ARM_ID.UP)
                            {
                                _ArmCommunication = ARM_COMMUNICATION.ARM1_PUT_MEASUREMENT_MLC_READY;
                                _ArmUpWaferInfo.Time.ARM_RobotToMLC_Move_StartTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                            }
                            else
                            {
                                _ArmCommunication = ARM_COMMUNICATION.ARM2_PUT_MEASUREMENT_MLC_READY;
                                _ArmDownWaferInfo.Time.ARM_RobotToMLC_Move_StartTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                            }
                            WriteSeqMsg("ARM TO MLC PUT START" + _procJobs.WaferInfo(_RunArm == ROBOT_ARM_ID.UP ? _ArmUpWaferInfo : _ArmDownWaferInfo), MSG_TYPE.WORK);
                            startTime = DateTime.Now;
                            NextSeq();
                            break;

                        case 2412:
                            if ((_procJobs._doAbortAutorunThr && !bAborting))
                            {
                                NextSeq((int)ARM_SEQ.N301_STOP);
                                break;
                            }

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(2412)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 383);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementMLC_Communication != MEASUREMENT_MLC_COMMUNICATION.MEASUREMENT_GET_CHECK) break;

                            WriteSeqMsg("MLC CHECK FINISH", MSG_TYPE.WORK);
                            NextSeq();
                            break;

                        case 2413:
                            sw.Restart();
                            if (_procDevice.PutWaferToADest(ROBOT_STAGES_NAME.MEASUREMENT_MLC, 1, _RunArm, false) == _FALSE)
                            {
                                strMsg = "MLC Put Wafer Error";
                                WriteSeqMsg(_procDevice.ErrorDescription, MSG_TYPE.ERROR, _currArmSeq);
                                _procMain.SendGemError("[Arm] " + strMsg, 356);
                                _procJobs._doAbortAutorunThr = true;
                                NextSeq((int)ARM_SEQ.N301_STOP);
                            }
                            else
                            {
                                if (_procJobs.bDryRun) Thread.Sleep(500);

                                if (_RunArm == ROBOT_ARM_ID.UP)
                                {
                                    _ArmCommunication = ARM_COMMUNICATION.ARM1_PUT_MEASUREMENT_MLC_FINISH;
                                    _ArmUpWaferInfo.Time.ARM_RobotToMLC_Move_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                                }
                                else
                                {
                                    _ArmCommunication = ARM_COMMUNICATION.ARM2_PUT_MEASUREMENT_MLC_FINISH;
                                    _ArmDownWaferInfo.Time.ARM_RobotToMLC_Move_EndTime = DateTime.Now.ToString("yyyyMMddHHmmssff");
                                }

                                //Gem
                                if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                {
                                    if (_RunArm == ROBOT_ARM_ID.UP)
                                        _procDevice.Gem.SendS6F11_MODULE_WAFER_REMOVED(_ArmUpWaferInfo.LoadportId, _ArmUpWaferInfo.FoupID, _ArmUpWaferInfo.LotID, MOVE_MODULE_ID.ARM_UP, _ArmUpWaferInfo.WaferID, _ArmUpWaferInfo.SlotNum + 1);
                                    else
                                        _procDevice.Gem.SendS6F11_MODULE_WAFER_REMOVED(_ArmDownWaferInfo.LoadportId, _ArmDownWaferInfo.FoupID, _ArmDownWaferInfo.LotID, MOVE_MODULE_ID.ARM_DOWN, _ArmDownWaferInfo.WaferID, _ArmDownWaferInfo.SlotNum + 1);
                                }

                                if (_RunArm == ROBOT_ARM_ID.UP)
                                {
                                    //Wafer Info
                                    _MeasurementSeq._MeasurementMLC_WaferInfo = _ArmUpWaferInfo;
                                    _MeasurementSeq._MeasurementMLC_WaferInfo.PosInfo = WAFER_POS_INFO.MEASUREMENT_MLC;
                                    _ArmUpWaferInfo = null;

                                    _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_UP, "NO_WAFER");
                                }
                                else
                                {
                                    //Wafer Info
                                    _MeasurementSeq._MeasurementMLC_WaferInfo = _ArmDownWaferInfo;
                                    _MeasurementSeq._MeasurementMLC_WaferInfo.PosInfo = WAFER_POS_INFO.MEASUREMENT_MLC;
                                    _ArmDownWaferInfo = null;

                                    _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_DOWN, "NO_WAFER");
                                }
                                //Delete
                                //CommunicationInterlock = false;
                                startTime = DateTime.Now;
                                NextSeq();
                            }

                            sw.Stop();
                            ts = sw.Elapsed;
                            _procDevice.ArmMlcPutTime = (ts.Hours * 3600) + (ts.Minutes * 60) + ts.Seconds;
                            break;

                        case 2414:
                            //if ((_procJobs._doAbortAutorunThr && !bAborting))
                            //{
                            //    NextSeq((int)ARM_SEQ.N301_STOP);
                            //    break;
                            //}

                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(2414)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 384);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementMLC_Communication != MEASUREMENT_MLC_COMMUNICATION.MEASUREMENT_GET_FINISH) break;

                            revise_X = 0;
                            revise_Y = 0;

                            _procDevice.CheckReviseValue(ref revise_X, ref revise_Y);

                            //Gem
                            if (_procMain.SystemOperatingState == SYSTEM_OPERATION.REMOTE && !_procJobs.bGemPass)
                                _procDevice.Gem.SendS6F11_FDC_MLC_REVISE_VALUE(revise_X, revise_Y);

                            WriteLogAwc(MEASUREMENT_ID.MLC, _procJobs.WaferInfo(_MeasurementSeq._MeasurementMLC_WaferInfo) + "PUT AWC = " + revise_X + "," + revise_Y);
                            //WriteLogModule(DEVICE_MODULE_ID.NONE, _procJobs.WaferInfo(_MeasurementSeq._MeasurementMLC_WaferInfo) + "PUT AWC = " + revise_X + "," + revise_Y, MSG_TYPE.WORK);
                            //ADD
                            CommunicationInterlock = false;
                            _ArmCommunication = ARM_COMMUNICATION.ARM_NONE;
                            startTime = DateTime.Now;
                            NextSeq();
                            break;

                        case 2415:
                            if (_machineConfig.RobotTimeOut > 0)
                            {
                                endTime = DateTime.Now;
                                tsTime = endTime - startTime;
                                if (tsTime.Minutes >= _machineConfig.RobotTimeOut)
                                {
                                    strMsg = "Sequence Time Out(2415)";
                                    WriteSeqMsg(strMsg, MSG_TYPE.ERROR, _currArmSeq);
                                    _procMain.SendGemError("[Arm] " + strMsg, 385);
                                    _procJobs._doAbortAutorunThr = true;
                                    NextSeq((int)ARM_SEQ.N301_STOP);
                                    break;
                                }
                            }

                            if (_MeasurementSeq._MeasurementMLC_Communication != MEASUREMENT_MLC_COMMUNICATION.MEASUREMENT_NONE) break;

                            WriteSeqMsg("ARM TO MLC PUT FINISH" + _procJobs.WaferInfo(_MeasurementSeq._MeasurementMLC_WaferInfo), MSG_TYPE.WORK);
                            if (bAborting) NextSeq(302);
                            else NextSeq((int)ARM_SEQ.N501_RUN);
                            break;
                    }

                    Thread.Sleep(10);

                    if (_procMain.IsShuttingDownProg) break;
                }
            }
            catch
            {
                string strMsg = string.Format("Sequence Error({0})", _currArmSeq);
                WriteSeqMsg(strMsg, MSG_TYPE.ERROR);
                _procMain.SendGemError("[Arm] " + strMsg, 399);
            }
        }

        double TimeOutCheck()
        {
            return (DateTime.Now - dtStartTime).TotalSeconds;
        }

        void TimeReset()
        {
            dtStartTime = DateTime.Now;
        }

        public bool AllModuleEmptyCheck() //MSC 제외 나머지 모든 모듈
        {
            bool bRet = false;

            if (_MeasurementSeq._MeasurementWBS1_WaferInfo == null && _MeasurementSeq._MeasurementWBS2_WaferInfo == null && _MeasurementSeq._MeasurementMLC_WaferInfo == null &&
                _ArmUpWaferInfo == null && _ArmDownWaferInfo == null)
                bRet = true;
            else
                bRet = false;

            return bRet;
        }

        private void NextSeq(int next = -1)
        {
            if (next < 0)
                _currArmSeq++;
            else
                _currArmSeq = next;
        }
        
        public bool UpMeasureCheck()
        {
            try
            {
                if (_ArmUpWaferInfo != null && _ArmUpWaferInfo.MeasureOK > 0 && !_ArmUpWaferInfo.MSC_Wafer)
                    return true;
                else
                    return false;
            }
            catch
            {
                return false;
            }
        }
        
        public bool DownMeasureCheck()
        {
            try
            {
                if (_ArmDownWaferInfo != null && _ArmDownWaferInfo.MeasureOK > 0 && !_ArmDownWaferInfo.MSC_Wafer)
                    return true;
                else
                    return false;
            }
            catch
            {
                return false;
            }
        }

        private void WriteSeqMsg(string msg, MSG_TYPE msg_Type, int currSequence = 0)
        {
            if (currSequence == 0)  WriteLog(string.Format("ARM : {0}", msg),                     TYPE.AUTO, msg_Type);
            else                    WriteLog(string.Format("ARM({0}) : {1}", currSequence, msg),  TYPE.AUTO, msg_Type);
        }
    }
}
