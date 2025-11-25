using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;

using uMass_ST.Definitions;
using uMass_ST.Libraries;
using uMass_ST.Forms;
using uMass_ST.Libraries.Motion;
using uMass_ST.Utilities;
using uMass_ST.Libraries.HirataLoadPort;

using static uMass_ST.Utilities.Log;
using static uMass_ST.Definitions.RETURN_CODE;

namespace uMass_ST.Processes
{
    public class ProcessDevice
    {
        #region <Defines>
        #region <Defines - Delegate procedure>
        /// <summary>
        /// run time log view delegate procedure
        /// </summary>
        /// <param name="sMsg">string run-time message</param>
        /// <param name="fcolor">Fore color</param>
        public delegate void RunTimeLogView(string sMsg, Color fcolor);
        /// <summary>
        /// Emergency stop delegate procedure
        /// </summary>
        public delegate void OnEmergencyStop();
        /// <summary>
        /// 일시 정지 대리자 함수
        /// </summary>
        public delegate void OnPause();
        #endregion </Defines - Delegate procedure>
        #endregion </Defines>

        #region <Properties>
        private ProcessMain _procMain;

        #region <Properties - modules>
        public CHirataLoadPort LoadPortLeft;
        public CHirataLoadPort LoadPortRight;
        public CYaskawaRobot RobotArm;
        public CDIOMap DioMapCtrl;
        public CMotion Motion;
        public clsMWC215 Loadcell;
        public CNiAnalogRead NiDigital;
        public CFfu Ffu;
        public CIRTemperature Wbs1Temperature;
        public CWbs1Peltier[] Wbs1Peltier;
        public CLpmN2 LpmN2LeftFront;
        public CLpmN2 LpmN2LeftRear;
        public CLpmN2 LpmN2RightFront;
        public CLpmN2 LpmN2RightRear;
        public CO2Sensor O2Sensor;
        public RfidCv640 Rfid;
        public CDataBase DataBase;
        public C_XComPro300 Gem;
        #endregion </Properties - modules>

        #region  <Properties - Return Error>
        public string ErrorDescription;
        private bool _isError;
        
        public bool IsError
        {
            get
            {
                if (LoadPortLeft.IsError || LoadPortRight.IsError || RobotArm.IsError || Ffu.IsError || Motion.ErrorDescription != string.Empty /*|| ErrorDescription != string.Empty*/)
                    _isError = true;
                else
                    _isError = false;

                return _isError;
            }
            set
            {
                _isError = value;
                if ((LoadPortLeft != null && LoadPortLeft.IsError) ||
                    (LoadPortRight != null && LoadPortRight.IsError) ||
                    (RobotArm != null && RobotArm.IsError) ||
                    (Motion != null && Motion.ErrorDescription != string.Empty) ||
                    Ffu != null && Ffu.IsError ||
                    ErrorDescription != string.Empty)
                    _isError = true;
                else
                    _isError = false;
            }
        }

        #endregion </Properties - Return Error>

        #region <Properties - Status>
        /// <summary>
        /// I/O Input State
        /// </summary>
        public DIO_INPUT_OUTPUT_STATE DioStates;

        private WAFER_POS_STATUS[] _currWaferPosLpm;
        private WAFER_POS_STATUS[] _currWaferPosRobot;
        private WAFER_POS_STATUS[] _currWaferPosMeasurement;
        private LOADPORT_POS_STATES[] _currPosLpm;
        private LOADPORT_N2_STATES[] _currN2Lpm;
        private ROBOT_POS_STATES[] _currPosRobot;
        private MEASUREMENT_POS_STATES[] _currPosMeasurement;
        #endregion </Properties - Status>

        FDCTraceSVID FDCTraceSvid;
        public double MLC_Pressure_Value;
        public double MLC_Temperature_Value;
        public double MLC_Humidity_Value;
        public double Lpm_N2Purge_Pressure_Left;
        public double Lpm_N2Exhaust_Pressure_Left;
        public double Lpm_N2Purge_Pressure_Right;
        public double Lpm_N2Exhaust_Pressure_Right;
        public double Main_PC_CPU_Temperature;
        public double Main_PC_Memory;
        public double Main_PC_C_Drive_Volume;
        public double Main_PC_D_Drive_Volume;

        public int LpmLeftLoadingTime;
        public int LpmLeftUnLoadingTime;
        public int LpmRightLoadingTime;
        public int LpmRightUnLoadingTime;
        public int ArmLpmLeftGetTime;
        public int ArmLpmLeftPutTime;
        public int ArmLpmRightGetTime;
        public int ArmLpmRigntPutTime;
        public int ArmWbs1GetTime;
        public int ArmWbs1PutTime;
        public int ArmMscGetTime;
        public int ArmMscPutTime;
        public int ArmWbs2GetTime;
        public int ArmWbs2PutTime;
        public int ArmMlcGetTime;
        public int ArmMlcPutTime;
        public int Wbs1ProcessTime;
        public int Wbs2ProcessTime;
        public int MlcProcessTime;
        public int MlcCalibrationTime;
        public int MlcZeroSetTime;
        public int MlcGetBalanceTime;

        /// <summary>
        /// I/O check thread
        /// </summary>
        private bool _isIOCheckStop;
        private Thread _thrModulesSttCheck;
        private Thread _thrModulesIoCheck;
        private Thread _thrModulesUpdate;

        public bool _isStatusStartLpmLeft;
        public bool _isStatusStartLpmRight;

        public bool _isSendStartLpmLeft;
        public bool _isSendStartLpmRight;
        public bool _isOnlyCal;

        public bool runInitializing;
        private bool _isInitialized;

        public bool IsInitialized
        {
            get
            {
                if (_procMain.ProcJobs.bDryRun) _isInitialized = true;
                else
                {
                    if (LoadPortLeft.IsInititalized && LoadPortRight.IsInititalized && RobotArm.IsInitialized && Motion.IsInitialized)
                        _isInitialized = true;
                    else
                        _isInitialized = false;
                }

                return _isInitialized;
            }
            set
            {
                _isInitialized = value;
                if ((LoadPortLeft != null && LoadPortLeft.IsInititalized) ||
                    (LoadPortRight != null && LoadPortRight.IsInititalized) ||
                    (RobotArm != null && RobotArm.IsInitialized) ||
                    (Motion != null && Motion.IsInitialized))
                    _isInitialized = true;
                else
                    _isInitialized = false;
            }
        }

        private int _nIoTimeOut = 5000;
        private int _nVccTimeOut = 10000;

        public bool IsInitializedObjects;
        public bool IsLoadedMachineConfig;

        public bool BuzzerOff;

        public bool _MscRun;
        public bool _MscRepeat;
        public int _nMscNowCount = 0;
        public int _nMscTotalCount = 1;
        public int nPeltierCnt = 0;
        private bool _isCheck = false;
        int nWbs1PeltierCnt = 2;
        public bool _isPeltierStart = false;
        private int nOldMinit = 0;
        private double fPressure = 0.0;
        private double fCurrent = 0.0;
        private double fCorrection = 0.0;
        public bool _AutoCal;
        private int nOldTime;
        /// <summary>
        /// run time log view delegate procedure
        /// </summary>
        public RunTimeLogView RunTimLogViewProc = null;
        /// <summary>
        /// Emergency stop delegate procedure
        /// </summary>
        public OnEmergencyStop OnEmergencyStopProc = null;
        /// <summary>
        /// Run pause delegate procedure
        /// </summary>
        public OnPause OnPauseProc = null;

        private IniFile _iniFile;

        Stopwatch sw = new Stopwatch();

        POPUP_MESSAGE_BOX popupMsg;

        #endregion </Properties>

        public ProcessDevice(ProcessMain procMain)
        {
            _procMain = procMain;

            InitializeProperties();

            InitializeModuleControlers();

            InitializeIni();

            popupMsg = new POPUP_MESSAGE_BOX(_procMain);
        }

        private void InitializeProperties()
        {
            _currWaferPosLpm = new WAFER_POS_STATUS[(int)LOADPORT_ID.MAX];
            _currWaferPosRobot = new WAFER_POS_STATUS[(int)ROBOT_ARM_ID.MAX];
            _currWaferPosMeasurement = new WAFER_POS_STATUS[(int)MEASUREMENT_ID.MAX];
            _currPosLpm = new LOADPORT_POS_STATES[(int)LOADPORT_ID.MAX];
            _currN2Lpm = new LOADPORT_N2_STATES[(int)LOADPORT_ID.MAX];
            _currPosRobot = new ROBOT_POS_STATES[(int)ROBOT_ARM_ID.MAX];
            _currPosMeasurement = new MEASUREMENT_POS_STATES[(int)MEASUREMENT_ID.MAX];
            Wbs1Peltier = new CWbs1Peltier[2];
            ErrorDescription = string.Empty;
            IsError = false;
        }

        private void InitializeModuleControlers()
        {
            IsInitializedObjects = false;

            if (Gem == null)
            {
                Gem = new C_XComPro300(_procMain);

                Process[] processList = Process.GetProcessesByName("XGem");
                if (processList.Length > 0)
                    processList[0].Kill();

                Gem.GEMInitialize(@"D:\CXMT\EqSample.cfg");
                Gem.GEMStart();
                Gem.GemStart = true;
                FDCTraceSvid = new FDCTraceSVID();
            }

            if (DioMapCtrl == null)
                DioMapCtrl = new CDIOMap();

            if (DioMapCtrl.IsError == true)
                IsError = true;

            if (LoadPortLeft == null)
                LoadPortLeft = new CHirataLoadPort(LPM_USE_MODE.LPM_LEFT);

            if (LoadPortRight == null)
                LoadPortRight = new CHirataLoadPort(LPM_USE_MODE.LPM_RIGHT);

            if (RobotArm == null)
                RobotArm = new CYaskawaRobot();

            if (Motion == null)
                Motion = new CMotion();

            if (Loadcell == null)
                Loadcell = new clsMWC215(this);

            if (NiDigital == null)
                NiDigital = new CNiAnalogRead(this);

            if (Ffu == null)
                Ffu = new CFfu();

            if (Wbs1Temperature == null)
                Wbs1Temperature = new CIRTemperature();

            for (int i = 0; i < nWbs1PeltierCnt; i++)
            {
                if (Wbs1Peltier[i] == null)
                    Wbs1Peltier[i] = new CWbs1Peltier();
            }

            if (LpmN2LeftFront == null)
                LpmN2LeftFront = new CLpmN2();

            if (LpmN2LeftRear == null)
                LpmN2LeftRear = new CLpmN2();

            if (LpmN2RightFront == null)
                LpmN2RightFront = new CLpmN2();

            if (LpmN2RightRear == null)
                LpmN2RightRear = new CLpmN2();

            if (O2Sensor == null)
                O2Sensor = new CO2Sensor();

            if (Rfid == null)
                Rfid = new RfidCv640();

            if (DataBase == null)
                DataBase = new CDataBase();

            IsInitializedObjects = true;
        }

        private void InitializeIni()
        {
            var sfile = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_MACHINE_FOLDER + DEF_MACHINE._FILE_SETUP_FOLDER + "Recovery.ini";

            _iniFile = new IniFile(sfile);
        }

        #region <Error Message>
        public void ClsError()
        {
            LoadPortLeft.IsError = false;
            LoadPortRight.IsError = false;
            RobotArm.IsError = false;
            IsError = false;
            ErrorDescription = string.Empty;
        }

        public void ResetError()
        {
            //check device open
            if (!IsOpenedDevices())
                return;

            //Reset IO
            ResetIO();

            Thread.Sleep(1200);

            //Load Port reset
            ResetLoadPorts();
            //check error
            if (IsError)
                return;

            //Index robot reset
            ResetArmRobot();
            //check error
            if (IsError)
                return;
        }
        #endregion </Error Control>

        public LOADPORT_POS_STATES[] GetLoadportStates()
        {
            return _currPosLpm;
        }

        public LOADPORT_POS_STATES GetLeftLoadportStates()
        {
            return _currPosLpm[(int)LOADPORT_ID.LEFT];
        }

        public LOADPORT_POS_STATES GetRightLoadportStates()
        {
            return _currPosLpm[(int)LOADPORT_ID.RIGHT];
        }

        public LOADPORT_N2_STATES[] GetLoadportN2States()
        {
            return _currN2Lpm;
        }

        public LOADPORT_N2_STATES GetLeftLoadportN2States()
        {
            return _currN2Lpm[(int)LOADPORT_ID.LEFT];
        }

        public LOADPORT_N2_STATES GetRightLoadportN2States()
        {
            return _currN2Lpm[(int)LOADPORT_ID.RIGHT];
        }

        public WAFER_POS_STATUS[] GetCurrentWaferPosRobot()
        {
            return _currWaferPosRobot;
        }

        public WAFER_POS_STATUS[] GetCurrentWaferPosMeasurement()
        {
            return _currWaferPosMeasurement;
        }

        public ROBOT_POS_STATES GetCurrentRobotPos(int nArmNo)
        {
            return _currPosRobot[nArmNo];
        }

        #region <Save, Load configuration>
        public bool LoadConfigsFromFile()
        {
            IsLoadedMachineConfig = false;

            LoadPortLeft?.LoadCfg(LOADPORT_ID.LEFT);
            LoadPortRight?.LoadCfg(LOADPORT_ID.RIGHT);
            RobotArm?.LoadCfg();
            Loadcell?.LoadCfg();
            Ffu?.LoadCfg();

            Wbs1Temperature?.LoadCfg();

            for (int i = 0; i < nWbs1PeltierCnt; i++)
                Wbs1Peltier[i]?.LoadCfg(i);

            LpmN2LeftFront?.LoadCfg(DEVICE_MODULE_ID.LPM_N2_LEFT_FRONT);
            LpmN2LeftRear?.LoadCfg(DEVICE_MODULE_ID.LPM_N2_LEFT_REAR);
            LpmN2RightFront?.LoadCfg(DEVICE_MODULE_ID.LPM_N2_RIGHT_FRONT);
            LpmN2RightRear?.LoadCfg(DEVICE_MODULE_ID.LPM_N2_RIGHT_REAR);
            O2Sensor?.LoadCfg();
            // Rfid
            Rfid?.LoadCfg();

            _procMain.ProcSetup.LoadValue(ref fPressure, ref fCurrent, ref fCorrection);

            IsLoadedMachineConfig = true;
            return IsLoadedMachineConfig;
        }

        public void SaveConfigsToFile()
        {
            LoadPortLeft?.SaveCfg(LOADPORT_ID.LEFT);
            LoadPortRight?.SaveCfg(LOADPORT_ID.RIGHT);
            RobotArm?.SaveCfg();
            Loadcell?.SaveCfg();
            Ffu?.SaveCfg();

            Wbs1Temperature?.SaveCfg();

            for (int i = 0; i < nWbs1PeltierCnt; i++)
                Wbs1Peltier[i]?.SaveCfg(i);

            LpmN2LeftFront?.SaveCfg(DEVICE_MODULE_ID.LPM_N2_LEFT_FRONT);
            LpmN2LeftRear?.SaveCfg(DEVICE_MODULE_ID.LPM_N2_LEFT_REAR);
            LpmN2RightFront?.SaveCfg(DEVICE_MODULE_ID.LPM_N2_RIGHT_FRONT);
            LpmN2RightRear?.SaveCfg(DEVICE_MODULE_ID.LPM_N2_RIGHT_REAR);
            O2Sensor?.SaveCfg();
            // Rfid
            Rfid?.SaveCfg();
        }

        public ComConnectInfo[] GetComPortsConnnectionInfo()
        {
            var comPortsConns = new ComConnectInfo[(int)COM_DEVICE_ID.MAX];
            var currDeviceModule = COM_DEVICE_ID.NONE;

            while (true)
            {
                if (currDeviceModule == COM_DEVICE_ID.MAX)
                    break;

                switch (currDeviceModule)
                {
                    case COM_DEVICE_ID.LOADPORT_LEFT:
                        comPortsConns[(int)currDeviceModule].ComPortName = LoadPortLeft.ComPortName;
                        comPortsConns[(int)currDeviceModule].ComBaudRate = LoadPortLeft.ComBaudRate;
                        break;

                    case COM_DEVICE_ID.LOADPORT_RIGHT:
                        comPortsConns[(int)currDeviceModule].ComPortName = LoadPortRight.ComPortName;
                        comPortsConns[(int)currDeviceModule].ComBaudRate = LoadPortRight.ComBaudRate;
                        break;

                    case COM_DEVICE_ID.LOADCELL:
                        comPortsConns[(int)currDeviceModule].ComPortName = Loadcell.ComPortName;
                        comPortsConns[(int)currDeviceModule].ComBaudRate = Loadcell.ComBaudRate;
                        break;

                    case COM_DEVICE_ID.FFU:
                        comPortsConns[(int)currDeviceModule].ComPortName = Ffu.ComPortName;
                        comPortsConns[(int)currDeviceModule].ComBaudRate = Ffu.ComBaudRate;
                        break;

                    case COM_DEVICE_ID.WBS1_TEMPERATURE:
                        comPortsConns[(int)currDeviceModule].ComPortName = Wbs1Temperature.ComPortName;
                        comPortsConns[(int)currDeviceModule].ComBaudRate = Wbs1Temperature.ComBaudRate;
                        break;

                    case COM_DEVICE_ID.WBS1_PELTIER_1:
                        comPortsConns[(int)currDeviceModule].ComPortName = Wbs1Peltier[0].ComPortName;
                        comPortsConns[(int)currDeviceModule].ComBaudRate = Wbs1Peltier[0].ComBaudRate;
                        break;

                    case COM_DEVICE_ID.WBS1_PELTIER_2:
                        comPortsConns[(int)currDeviceModule].ComPortName = Wbs1Peltier[1].ComPortName;
                        comPortsConns[(int)currDeviceModule].ComBaudRate = Wbs1Peltier[1].ComBaudRate;
                        break;

                    case COM_DEVICE_ID.LPM_N2_LEFT_FRONT:
                        comPortsConns[(int)currDeviceModule].ComPortName = LpmN2LeftFront.ComPortName;
                        comPortsConns[(int)currDeviceModule].ComBaudRate = LpmN2LeftFront.ComBaudRate;
                        break;

                    case COM_DEVICE_ID.LPM_N2_LEFT_REAR:
                        comPortsConns[(int)currDeviceModule].ComPortName = LpmN2LeftRear.ComPortName;
                        comPortsConns[(int)currDeviceModule].ComBaudRate = LpmN2LeftRear.ComBaudRate;
                        break;

                    case COM_DEVICE_ID.LPM_N2_RIGHT_FRONT:
                        comPortsConns[(int)currDeviceModule].ComPortName = LpmN2RightFront.ComPortName;
                        comPortsConns[(int)currDeviceModule].ComBaudRate = LpmN2RightFront.ComBaudRate;
                        break;

                    case COM_DEVICE_ID.LPM_N2_RIGHT_REAR:
                        comPortsConns[(int)currDeviceModule].ComPortName = LpmN2RightRear.ComPortName;
                        comPortsConns[(int)currDeviceModule].ComBaudRate = LpmN2RightRear.ComBaudRate;
                        break;

                    case COM_DEVICE_ID.O2_SENSOR:
                        comPortsConns[(int)currDeviceModule].ComPortName = O2Sensor.ComPortName;
                        comPortsConns[(int)currDeviceModule].ComBaudRate = O2Sensor.ComBaudRate;
                        break;
                }
                currDeviceModule++;
            }
            return comPortsConns;
        }

        public EthernetConnectInfo[] GetEthernetConnnectionInfo()
        {
            var ethernetConns = new EthernetConnectInfo[(int)ETHERNET.MAX];
            var currDeviceModule = ETHERNET.NONE;

            while (true)
            {
                if (currDeviceModule == ETHERNET.MAX)
                    break;

                switch (currDeviceModule)
                {
                    case ETHERNET.ROBOT_ARM:
                        ethernetConns[(int)currDeviceModule].IpAddress = RobotArm.IpAddr;
                        ethernetConns[(int)currDeviceModule].PortNo = RobotArm.PortNo;
                        break;

                    case ETHERNET.RFID:
                        ethernetConns[(int)currDeviceModule].IpAddress = Rfid.IpAddr;
                        ethernetConns[(int)currDeviceModule].PortNo = Rfid.PortNo;
                        break;
                }
                currDeviceModule++;
            }
            return ethernetConns;
        }

        public void ApplyComPortsConnectionInfo(ComConnectInfo[] comPortsConns)
        {
            var currDeviceModule = COM_DEVICE_ID.NONE;

            while (true)
            {
                if (currDeviceModule == COM_DEVICE_ID.MAX)
                    break;

                switch (currDeviceModule)
                {
                    case COM_DEVICE_ID.LOADPORT_LEFT:
                        LoadPortLeft.ComPortName = comPortsConns[(int)currDeviceModule].ComPortName;
                        LoadPortLeft.ComBaudRate = comPortsConns[(int)currDeviceModule].ComBaudRate;
                        break;

                    case COM_DEVICE_ID.LOADPORT_RIGHT:
                        LoadPortRight.ComPortName = comPortsConns[(int)currDeviceModule].ComPortName;
                        LoadPortRight.ComBaudRate = comPortsConns[(int)currDeviceModule].ComBaudRate;
                        break;

                    case COM_DEVICE_ID.LOADCELL:
                        Loadcell.ComPortName = comPortsConns[(int)currDeviceModule].ComPortName;
                        Loadcell.ComBaudRate = comPortsConns[(int)currDeviceModule].ComBaudRate;
                        break;

                    case COM_DEVICE_ID.FFU:
                        Ffu.ComPortName = comPortsConns[(int)currDeviceModule].ComPortName;
                        Ffu.ComBaudRate = comPortsConns[(int)currDeviceModule].ComBaudRate;
                        break;

                    case COM_DEVICE_ID.WBS1_TEMPERATURE:
                        Wbs1Temperature.ComPortName = comPortsConns[(int)currDeviceModule].ComPortName;
                        Wbs1Temperature.ComBaudRate = comPortsConns[(int)currDeviceModule].ComBaudRate;
                        break;

                    case COM_DEVICE_ID.WBS1_PELTIER_1:
                        Wbs1Peltier[0].ComPortName = comPortsConns[(int)currDeviceModule].ComPortName;
                        Wbs1Peltier[0].ComBaudRate = comPortsConns[(int)currDeviceModule].ComBaudRate;
                        break;

                    case COM_DEVICE_ID.WBS1_PELTIER_2:
                        Wbs1Peltier[1].ComPortName = comPortsConns[(int)currDeviceModule].ComPortName;
                        Wbs1Peltier[1].ComBaudRate = comPortsConns[(int)currDeviceModule].ComBaudRate;
                        break;

                    case COM_DEVICE_ID.LPM_N2_LEFT_FRONT:
                        LpmN2LeftFront.ComPortName = comPortsConns[(int)currDeviceModule].ComPortName;
                        LpmN2LeftFront.ComBaudRate = comPortsConns[(int)currDeviceModule].ComBaudRate;
                        break;

                    case COM_DEVICE_ID.LPM_N2_LEFT_REAR:
                        LpmN2LeftRear.ComPortName = comPortsConns[(int)currDeviceModule].ComPortName;
                        LpmN2LeftRear.ComBaudRate = comPortsConns[(int)currDeviceModule].ComBaudRate;
                        break;

                    case COM_DEVICE_ID.LPM_N2_RIGHT_FRONT:
                        LpmN2RightFront.ComPortName = comPortsConns[(int)currDeviceModule].ComPortName;
                        LpmN2RightFront.ComBaudRate = comPortsConns[(int)currDeviceModule].ComBaudRate;
                        break;

                    case COM_DEVICE_ID.LPM_N2_RIGHT_REAR:
                        LpmN2RightRear.ComPortName = comPortsConns[(int)currDeviceModule].ComPortName;
                        LpmN2RightRear.ComBaudRate = comPortsConns[(int)currDeviceModule].ComBaudRate;
                        break;

                    case COM_DEVICE_ID.O2_SENSOR:
                        O2Sensor.ComPortName = comPortsConns[(int)currDeviceModule].ComPortName;
                        O2Sensor.ComBaudRate = comPortsConns[(int)currDeviceModule].ComBaudRate;
                        break;
                }
                currDeviceModule++;
            }
        }

        public void ApplyEthernetConnectionInfo(EthernetConnectInfo[] ethernetConns)
        {
            var currDeviceModule = ETHERNET.NONE;

            while (true)
            {
                if (currDeviceModule == ETHERNET.MAX)
                    break;

                switch (currDeviceModule)
                {
                    case ETHERNET.ROBOT_ARM:
                        RobotArm.IpAddr = ethernetConns[(int)currDeviceModule].IpAddress;
                        RobotArm.PortNo = ethernetConns[(int)currDeviceModule].PortNo;
                        break;

                    case ETHERNET.RFID:
                        Rfid.IpAddr = ethernetConns[(int)currDeviceModule].IpAddress;
                        Rfid.PortNo = ethernetConns[(int)currDeviceModule].PortNo;
                        break;
                }
                currDeviceModule++;
            }
        }

        /// <summary>
        /// Save Config port
        /// </summary>
        /// <param name="comPortsInfo"></param>
        public bool ApplyAndSaveComPortCfg(ComConnectInfo[] comPortsInfo)
        {
            //check null
            if (comPortsInfo == null)
                return false;

            try
            {
                //set loadport
                LoadPortLeft.ComPortName = comPortsInfo[(int)COM_DEVICE_ID.LOADPORT_LEFT].ComPortName;
                LoadPortLeft.ComBaudRate = comPortsInfo[(int)COM_DEVICE_ID.LOADPORT_LEFT].ComBaudRate;
                LoadPortLeft.SaveCfg(LOADPORT_ID.LEFT);

                //set loadport
                LoadPortRight.ComPortName = comPortsInfo[(int)COM_DEVICE_ID.LOADPORT_RIGHT].ComPortName;
                LoadPortRight.ComBaudRate = comPortsInfo[(int)COM_DEVICE_ID.LOADPORT_RIGHT].ComBaudRate;
                LoadPortRight.SaveCfg(LOADPORT_ID.RIGHT);
                
                Loadcell.ComPortName = comPortsInfo[(int)COM_DEVICE_ID.LOADCELL].ComPortName;
                Loadcell.ComBaudRate = comPortsInfo[(int)COM_DEVICE_ID.LOADCELL].ComBaudRate;
                Loadcell.SaveCfg();
                
                Ffu.ComPortName = comPortsInfo[(int)COM_DEVICE_ID.FFU].ComPortName;
                Ffu.ComBaudRate = comPortsInfo[(int)COM_DEVICE_ID.FFU].ComBaudRate;
                Ffu.SaveCfg();

                Wbs1Temperature.ComPortName = comPortsInfo[(int)COM_DEVICE_ID.WBS1_TEMPERATURE].ComPortName;
                Wbs1Temperature.ComBaudRate = comPortsInfo[(int)COM_DEVICE_ID.WBS1_TEMPERATURE].ComBaudRate;
                Wbs1Temperature.SaveCfg();

                Wbs1Peltier[0].ComPortName = comPortsInfo[(int)COM_DEVICE_ID.WBS1_PELTIER_1].ComPortName;
                Wbs1Peltier[0].ComBaudRate = comPortsInfo[(int)COM_DEVICE_ID.WBS1_PELTIER_1].ComBaudRate;
                Wbs1Peltier[0].SaveCfg(0);

                Wbs1Peltier[1].ComPortName = comPortsInfo[(int)COM_DEVICE_ID.WBS1_PELTIER_2].ComPortName;
                Wbs1Peltier[1].ComBaudRate = comPortsInfo[(int)COM_DEVICE_ID.WBS1_PELTIER_2].ComBaudRate;
                Wbs1Peltier[1].SaveCfg(1);

                LpmN2LeftFront.ComPortName = comPortsInfo[(int)COM_DEVICE_ID.LPM_N2_LEFT_FRONT].ComPortName;
                LpmN2LeftFront.ComBaudRate = comPortsInfo[(int)COM_DEVICE_ID.LPM_N2_LEFT_FRONT].ComBaudRate;
                LpmN2LeftFront.SaveCfg(DEVICE_MODULE_ID.LPM_N2_LEFT_FRONT);

                LpmN2LeftRear.ComPortName = comPortsInfo[(int)COM_DEVICE_ID.LPM_N2_LEFT_REAR].ComPortName;
                LpmN2LeftRear.ComBaudRate = comPortsInfo[(int)COM_DEVICE_ID.LPM_N2_LEFT_REAR].ComBaudRate;
                LpmN2LeftRear.SaveCfg(DEVICE_MODULE_ID.LPM_N2_LEFT_REAR);

                LpmN2RightFront.ComPortName = comPortsInfo[(int)COM_DEVICE_ID.LPM_N2_RIGHT_FRONT].ComPortName;
                LpmN2RightFront.ComBaudRate = comPortsInfo[(int)COM_DEVICE_ID.LPM_N2_RIGHT_FRONT].ComBaudRate;
                LpmN2RightFront.SaveCfg(DEVICE_MODULE_ID.LPM_N2_RIGHT_FRONT);

                LpmN2RightRear.ComPortName = comPortsInfo[(int)COM_DEVICE_ID.LPM_N2_RIGHT_REAR].ComPortName;
                LpmN2RightRear.ComBaudRate = comPortsInfo[(int)COM_DEVICE_ID.LPM_N2_RIGHT_REAR].ComBaudRate;
                LpmN2RightRear.SaveCfg(DEVICE_MODULE_ID.LPM_N2_RIGHT_REAR);

                O2Sensor.ComPortName = comPortsInfo[(int)COM_DEVICE_ID.O2_SENSOR].ComPortName;
                O2Sensor.ComBaudRate = comPortsInfo[(int)COM_DEVICE_ID.O2_SENSOR].ComBaudRate;
                O2Sensor.SaveCfg();
                return true;
            }
            catch
            {
                WriteLog("ApplyAndSaveComPortCfg Error.", TYPE.SYSTEM, MSG_TYPE.ERROR);
                return false;
            }
        }

        public bool ApplyAndSaveEthernetConnCfg(EthernetConnectInfo[] ethernetConns)
        {
            //check null
            if (ethernetConns == null)
                return false;

            try
            {
                RobotArm.IpAddr = ethernetConns[(int)ETHERNET.ROBOT_ARM].IpAddress;
                RobotArm.PortNo = ethernetConns[(int)ETHERNET.ROBOT_ARM].PortNo;
                RobotArm.RobotID = 0;
                RobotArm.SaveCfg();

                //Rfid
                Rfid.IpAddr = ethernetConns[(int)ETHERNET.RFID].IpAddress;
                Rfid.PortNo = ethernetConns[(int)ETHERNET.RFID].PortNo;
                Rfid.SaveCfg();
                return true;
            }
            catch
            {
                WriteLog("ApplyAndSaveEthernetConnCfg Error.", TYPE.SYSTEM, MSG_TYPE.ERROR);
                return false;
            }
        }
        #endregion </Save, Load configuration>

        #region <Check flags>
        public bool CheckInitADevice(DEVICE_MODULE_ID devID)
        {
            bool retVal = false;

            if (_procMain.ProcJobs.bDryRun) return true;

            //check device id
            switch (devID)
            {
                case DEVICE_MODULE_ID.LOADPORT_LEFT:
                    retVal = LoadPortLeft.IsInititalized;
                    break;

                case DEVICE_MODULE_ID.LOADPORT_RIGHT:
                    retVal = LoadPortRight.IsInititalized;
                    break;

                case DEVICE_MODULE_ID.ROBOT_ARM:
                    retVal = RobotArm.IsInitialized;
                    break;

                case DEVICE_MODULE_ID.MOTION:
                    retVal = Motion.IsInitialized;
                    break;
            }
            return retVal;
        }

        public bool CheckOpenedADevice(DEVICE_MODULE_ID devID)
        {
            bool retVal = false;

            switch (devID)
            {
                case DEVICE_MODULE_ID.LOADPORT_LEFT:
                    retVal = LoadPortLeft.IsDeviceOpened;
                    break;

                case DEVICE_MODULE_ID.LOADPORT_RIGHT:
                    retVal = LoadPortRight.IsDeviceOpened;
                    break;

                case DEVICE_MODULE_ID.ROBOT_ARM:
                    retVal = RobotArm.IsDeviceOpened;
                    break;

                case DEVICE_MODULE_ID.IO:
                    retVal = DioMapCtrl.IsDeviceOpened;
                    break;

                case DEVICE_MODULE_ID.MOTION:
                    retVal = Motion.IsDeviceOpened;
                    break;

                case DEVICE_MODULE_ID.LOADCELL:
                    retVal = Loadcell.IsOpen;
                    break;

                case DEVICE_MODULE_ID.NI_SENSOR:
                    retVal = NiDigital.IsDeviceOpened;
                    break;

                case DEVICE_MODULE_ID.FFU:
                    retVal = Ffu.IsDeviceOpened;
                    break;

                case DEVICE_MODULE_ID.WBS1_TEMPERATURE:
                    retVal = Wbs1Temperature.IsDeviceOpened;
                    break;

                case DEVICE_MODULE_ID.WBS1_PELTIER_1:
                    retVal = Wbs1Peltier[0].IsDeviceOpened;
                    break;

                case DEVICE_MODULE_ID.WBS1_PELTIER_2:
                    retVal = Wbs1Peltier[1].IsDeviceOpened;
                    break;

                case DEVICE_MODULE_ID.LPM_N2_LEFT_FRONT:
                    retVal = LpmN2LeftFront.IsDeviceOpened;
                    break;

                case DEVICE_MODULE_ID.LPM_N2_LEFT_REAR:
                    retVal = LpmN2LeftRear.IsDeviceOpened;
                    break;

                case DEVICE_MODULE_ID.LPM_N2_RIGHT_FRONT:
                    retVal = LpmN2RightFront.IsDeviceOpened;
                    break;

                case DEVICE_MODULE_ID.LPM_N2_RIGHT_REAR:
                    retVal = LpmN2RightRear.IsDeviceOpened;
                    break;

                case DEVICE_MODULE_ID.O2_SENSOR:
                    retVal = O2Sensor.IsDeviceOpened;
                    break;

                case DEVICE_MODULE_ID.RFID:
                    retVal = Rfid.IsDeviceOpened;
                    break;
            }
            if (_procMain.ProcJobs.bDryRun) retVal = true;

            return retVal;
        }

        public bool IsOpenedDevices()
        {
            if (_procMain.ProcJobs.bDryRun) return true;

            var machineConfig = _procMain.ProcSetup.GetMachineConfig();

            //check null
            if (RobotArm == null || (machineConfig.LoadPortUse != LPM_USE_MODE.LPM_RIGHT && LoadPortLeft == null) ||
                                   (machineConfig.LoadPortUse != LPM_USE_MODE.LPM_LEFT && LoadPortRight == null) ||
                                   DioMapCtrl == null || Motion == null || Loadcell == null || NiDigital == null ||
                                   Ffu == null || (machineConfig.Wbs1Use && Wbs1Temperature == null) || (machineConfig.Wbs1Use && Wbs1Peltier == null) ||
                                   LpmN2LeftFront == null || LpmN2LeftRear == null || LpmN2RightFront == null || LpmN2RightRear == null || O2Sensor == null)
                return false;

            //check open flags
            if ((!RobotArm.IsDeviceOpened) ||
                (machineConfig.LoadPortUse != LPM_USE_MODE.LPM_RIGHT && !LoadPortLeft.IsDeviceOpened) ||
                (machineConfig.LoadPortUse != LPM_USE_MODE.LPM_LEFT && !LoadPortRight.IsDeviceOpened) ||
                (!DioMapCtrl.IsDeviceOpened) ||
                (!Motion.IsDeviceOpened) ||
                (!Loadcell.IsOpen) ||
                //(!NiDigital.IsDeviceOpened) ||
                (machineConfig.Wbs1Use && !Wbs1Temperature.IsDeviceOpened) ||
                (machineConfig.Wbs1Use && !Wbs1Peltier[0].IsDeviceOpened) ||
                (machineConfig.Wbs1Use && !Wbs1Peltier[1].IsDeviceOpened) ||
                (!LpmN2LeftFront.IsDeviceOpened) ||
                (!LpmN2LeftRear.IsDeviceOpened) ||
                (!LpmN2RightFront.IsDeviceOpened) ||
                (!LpmN2RightRear.IsDeviceOpened) ||
                (!O2Sensor.IsDeviceOpened) ||
                (!Ffu.IsDeviceOpened) ||
                (!Rfid.IsDeviceOpened))
                return false;

            return true;
        }
        #endregion </Check flags>

        #region <Thread Check IO>
        public void InitThreadUpdate()
        {
            if (IsOpenedDevices())
            {
                //  Device modules 
                _thrModulesSttCheck = new Thread(new ThreadStart(JobThreadCheckModulesStt));
                _thrModulesSttCheck.IsBackground = true;
                _thrModulesSttCheck.Start();
                _thrModulesSttCheck.Name = "Modules Status thread";

                //  Device Io 
                _thrModulesIoCheck = new Thread(new ThreadStart(JobThreadCheckModulesIo));
                _thrModulesIoCheck.IsBackground = true;
                _thrModulesIoCheck.Start();
                _thrModulesIoCheck.Name = "Modules Io thread";

                Thread.Sleep(100);

                //  Module Update 
                _thrModulesUpdate = new Thread(new ThreadStart(JobThreadCheckModulesUpdate));
                _thrModulesUpdate.IsBackground = true;
                _thrModulesUpdate.Start();
                _thrModulesUpdate.Name = "Modules Update thread";
            }
        }

        private bool CheckWaferRunCheck()
        {
            var machineConfig = _procMain.ProcSetup.GetMachineConfig();
            var totalSecond = (machineConfig.CheckWaferCycle.Hour * 60 * 60) + (machineConfig.CheckWaferCycle.Minute * 60);
            var nowSecond = (DateTime.Now.Hour * 60 * 60) + (DateTime.Now.Minute * 60);

            if (totalSecond == 0)
                return false;

            if (nowSecond % totalSecond == 0 && _isCheck)
            {
                _isCheck = false;
                return true;
            }
            else
            {
                _isCheck = true;
                return false;
            }
        }

        private bool AutoCalRunCheck()
        {
            var machineConfig = _procMain.ProcSetup.GetMachineConfig();
            var totalSecond = (machineConfig.CalibrationCycle.Hour * 60 * 60) + (machineConfig.CalibrationCycle.Minute * 60);
            var nowSecond = (DateTime.Now.Hour * 60 * 60) + (DateTime.Now.Minute * 60);

            if (totalSecond == 0)
                return false;

            if (nOldTime == nowSecond)
                return false;

            if (nowSecond % totalSecond == 0 && _isCheck)
            {
                _isCheck = false;
                return true;
            }
            else
            {
                nOldTime = nowSecond;
                _isCheck = true;
                return false;
            }
        }


        #region <Update DIO signal from machine>
        private void UpdateDIsFromDevice()
        {
            if (DioMapCtrl.IsDeviceOpened)
            {
                DioStates.D100_DI_Reset_SW                      = GetDIBits(DIO_INPUT_B1_1.DI_RESET_SW);
                DioStates.D101_DI_EMG_Left_SW                   = GetDIBits(DIO_INPUT_B1_1.DI_EMG_LEFT_SW);
                DioStates.D102_DI_EMG_Right_SW                  = GetDIBits(DIO_INPUT_B1_1.DI_EMG_RIGHT_SW);
                DioStates.D105_DI_By_Pass_SW                    = GetDIBits(DIO_INPUT_B1_1.DI_BY_PASS_SW);
                DioStates.D106_DI_Light_Curtain_Sensing_On_1    = GetDIBits(DIO_INPUT_B1_1.DI_LIGHT_CURTAIN_SENSING_ON_1);
                DioStates.D107_DI_Light_Curtain_Sensing_On_2    = GetDIBits(DIO_INPUT_B1_1.DI_LIGHT_CURTAIN_SENSING_ON_2);
                DioStates.D108_DI_Door_Safety_On                = GetDIBits(DIO_INPUT_B1_1.DI_DOOR_SAFETY_ON);
                DioStates.D111_DI_Smog_Sensor_On                = GetDIBits(DIO_INPUT_B1_1.DI_SMOG_SENSOR_ON);
                DioStates.D112_DI_Panel_Inner_Temp_Alarm        = GetDIBits(DIO_INPUT_B1_1.DI_PANEL_INNER_TEMP_ALARM);
                DioStates.D113_DI_Main_Air_Alarm                = GetDIBits(DIO_INPUT_B1_1.DI_MAIN_AIR_ALARM);
                DioStates.D114_DI_Main_Vacuum_Air_Alarm         = GetDIBits(DIO_INPUT_B1_1.DI_MAIN_VACUUM_AIR_ALARM);
                DioStates.D115_DI_Main_N2_Alarm                 = GetDIBits(DIO_INPUT_B1_1.DI_MAIN_N2_ALARM);

                DioStates.D200_DI_PIO1_Valid                    = GetDIBits(DIO_INPUT_B1_2.DI_PIO1_VALID);
                DioStates.D201_DI_PIO1_CS0                      = GetDIBits(DIO_INPUT_B1_2.DI_PIO1_CS_0);
                DioStates.D202_DI_PIO1_CS1                      = GetDIBits(DIO_INPUT_B1_2.DI_PIO1_CS_1);
                DioStates.D203_DI_PIO1_Am_AVBL                  = GetDIBits(DIO_INPUT_B1_2.DI_PIO1_AM_AVBL);
                DioStates.D204_DI_PIO1_TR_REQ                   = GetDIBits(DIO_INPUT_B1_2.DI_PIO1_TR_REQ);
                DioStates.D205_DI_PIO1_Busy                     = GetDIBits(DIO_INPUT_B1_2.DI_PIO1_BUSY);
                DioStates.D206_DI_PIO1_Compt                    = GetDIBits(DIO_INPUT_B1_2.DI_PIO1_COMPT);
                DioStates.D207_DI_PIO1_Cont                     = GetDIBits(DIO_INPUT_B1_2.DI_PIO1_CONT);
                DioStates.D208_DI_PIO2_Valid                    = GetDIBits(DIO_INPUT_B1_2.DI_PIO2_VALID);
                DioStates.D209_DI_PIO2_CS0                      = GetDIBits(DIO_INPUT_B1_2.DI_PIO2_CS_0);
                DioStates.D210_DI_PIO2_CS1                      = GetDIBits(DIO_INPUT_B1_2.DI_PIO2_CS_1);
                DioStates.D211_DI_PIO2_Am_AVBL                  = GetDIBits(DIO_INPUT_B1_2.DI_PIO2_AM_AVBL);
                DioStates.D212_DI_PIO2_TR_REQ                   = GetDIBits(DIO_INPUT_B1_2.DI_PIO2_TR_REQ);
                DioStates.D213_DI_PIO2_Busy                     = GetDIBits(DIO_INPUT_B1_2.DI_PIO2_BUSY);
                DioStates.D214_DI_PIO2_Compt                    = GetDIBits(DIO_INPUT_B1_2.DI_PIO2_COMPT);
                DioStates.D215_DI_PIO2_Cont                     = GetDIBits(DIO_INPUT_B1_2.DI_PIO2_CONT);

                DioStates.D300_DI_WBS1_Chamber_Wafer_Vacuum_OK  = GetDIBits(DIO_INPUT_B1_3.DI_WBS1_CHAMBER_WAFER_VACUUM_OK);
                DioStates.D302_DI_MSC_Chamber_Wafer_In          = GetDIBits(DIO_INPUT_B1_3.DI_MSC_CHAMBER_WAFER_IN);
                DioStates.D303_DI_WBS1_Chamber_Wafer_In_b       = GetDIBits(DIO_INPUT_B1_3.DI_WBS1_CHAMBER_WAFER_IN_B);
                DioStates.D304_DI_WBS2_Chamber_Wafer_Vacuum_OK  = GetDIBits(DIO_INPUT_B1_3.DI_WBS2_CHAMBER_WAFER_VACUUM_OK);
                DioStates.D305_DI_WBS2_Chamber_Wafer_In         = GetDIBits(DIO_INPUT_B1_3.DI_WBS2_CHAMBER_WAFER_IN);
                DioStates.D306_DI_IONIZER1_RUN_STATE            = GetDIBits(DIO_INPUT_B1_3.DI_IONIZER1_RUN_STATE);
                DioStates.D307_DI_IONIZER1_ALARM                = GetDIBits(DIO_INPUT_B1_3.DI_IONIZER1_ALARM);
                DioStates.D308_DI_IONIZER2_RUN_STATE            = GetDIBits(DIO_INPUT_B1_3.DI_IONIZER2_RUN_STATE);
                DioStates.D309_DI_IONIZER2_ALARM                = GetDIBits(DIO_INPUT_B1_3.DI_IONIZER2_ALARM);
                DioStates.D310_LoadPort_Left_N2_Out             = GetDIBits(DIO_INPUT_B1_4.LOAD_PORT_LEFT_N2_OUT);
                DioStates.D311_LoadPort_Right_N2_Out            = GetDIBits(DIO_INPUT_B1_4.LOAD_PORT_RIGHT_N2_OUT);

                DioStates.D400_DI_CDA_Flow_Alarm                = GetDIBits(DIO_INPUT_B1_4.DI_CDA_ALARM_FLOW);
                DioStates.D401_DI_Vacuum_Flow_Alarm             = GetDIBits(DIO_INPUT_B1_4.DI_VACUUM_ALARM_FLOW);
                DioStates.D402_DI_N2_Flow_Alarm                 = GetDIBits(DIO_INPUT_B1_4.DI_N2_ALARM_FLOW);
                DioStates.D403_DI_Door1_Open_SW                 = GetDIBits(DIO_INPUT_B1_4.DI_DOOR1_OPEN_SW);
                DioStates.D404_DI_Door2_Open_SW                 = GetDIBits(DIO_INPUT_B1_4.DI_DOOR2_OPEN_SW);
                DioStates.D405_DI_Door3_Open_SW                 = GetDIBits(DIO_INPUT_B1_4.DI_DOOR3_OPEN_SW);
                DioStates.D409_DI_MLC_Chamber_Wafer_In          = GetDIBits(DIO_INPUT_B1_4.DI_MLC_CHAMBER_WAFER_IN);
                DioStates.D410_DI_MLC_Chamber_Cap_Up            = GetDIBits(DIO_INPUT_B1_4.DI_MLC_CHAMBER_CAP_UP);
                DioStates.D411_DI_MLC_Chamber_Cap_Down          = GetDIBits(DIO_INPUT_B1_4.DI_MLC_CHAMBER_CAP_DOWN);

                DioStates.D500_DI_Peltier_1_Fan_Alarm           = GetDIBits(DIO_INPUT_B2_1.DI_PELTIER1_FAN_ALARM);
                DioStates.D501_DI_Peltier_2_Fan_Alarm           = GetDIBits(DIO_INPUT_B2_1.DI_PELTIER2_FAN_ALARM);
                DioStates.D502_DI_Peltier_3_Fan_Alarm           = GetDIBits(DIO_INPUT_B2_1.DI_PELTIER3_FAN_ALARM);
                DioStates.D503_DI_Peltier_4_Fan_Alarm           = GetDIBits(DIO_INPUT_B2_1.DI_PELTIER4_FAN_ALARM);
                DioStates.D504_DI_Peltier_5_Fan_Alarm           = GetDIBits(DIO_INPUT_B2_1.DI_PELTIER5_FAN_ALARM);
                DioStates.D505_DI_Peltier_6_Fan_Alarm           = GetDIBits(DIO_INPUT_B2_1.DI_PELTIER6_FAN_ALARM);
                DioStates.D506_DI_Peltier_7_Fan_Alarm           = GetDIBits(DIO_INPUT_B2_1.DI_PELTIER7_FAN_ALARM);
                DioStates.D507_DI_Peltier_8_Fan_Alarm           = GetDIBits(DIO_INPUT_B2_1.DI_PELTIER8_FAN_ALARM);
                DioStates.D508_DI_Peltier_9_Fan_Alarm           = GetDIBits(DIO_INPUT_B2_1.DI_PELTIER9_FAN_ALARM);
                DioStates.D509_DI_Peltier_10_Fan_Alarm          = GetDIBits(DIO_INPUT_B2_1.DI_PELTIER10_FAN_ALARM);
                DioStates.D510_DI_Peltier_11_Fan_Alarm          = GetDIBits(DIO_INPUT_B2_1.DI_PELTIER11_FAN_ALARM);
                DioStates.D511_DI_Peltier_12_Fan_Alarm          = GetDIBits(DIO_INPUT_B2_1.DI_PELTIER12_FAN_ALARM);

                DioStates.D1100_DO_Main_Air_Sol_On              = GetDOBits(DIO_OUTPUT_B1_1.DO_MAIN_AIR_SOL_ON);
                DioStates.D1101_DO_Main_Vacuum_Sol_On           = GetDOBits(DIO_OUTPUT_B1_1.DO_MAIN_VACUUM_SOL_ON);
                DioStates.D1102_DO_Main_N2_Sol_On               = GetDOBits(DIO_OUTPUT_B1_1.DO_MAIN_N2_SOL_ON);
                DioStates.D1104_DO_Door_Lock_Open               = GetDOBits(DIO_OUTPUT_B1_1.DO_DOOR_LOCK_OPEN);
                DioStates.D1105_DO_Chamber_Fan_On               = GetDOBits(DIO_OUTPUT_B1_1.DO_CHAMBER_FAN_ON);
                DioStates.D1109_DO_Reset_SW_Lamp                = GetDOBits(DIO_OUTPUT_B1_1.DO_RESET_SW_LAMP);
                DioStates.D1110_DO_Tower_Lamp_Red               = GetDOBits(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_RED);
                DioStates.D1111_DO_Tower_Lamp_Yellow            = GetDOBits(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_YELLOW);
                DioStates.D1114_DO_Tower_Lamp_Green             = GetDOBits(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_GREEN);
                DioStates.D1115_DO_Tower_Lamp_BLUE              = GetDOBits(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BLUE);
                DioStates.D1116_DO_Tower_Lamp_Buzzer            = GetDOBits(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BUZZER);

                DioStates.D1200_DO_PIO1_Mode_Signal             = GetDOBits(DIO_OUTPUT_B1_2.DO_PIO1_MODE_SIGNAL);
                DioStates.D1201_DO_PIO1_Select_Signal           = GetDOBits(DIO_OUTPUT_B1_2.DO_PIO1_SELECT_SIGNAL);
                DioStates.D1202_DO_PIO1_Go_Signal               = GetDOBits(DIO_OUTPUT_B1_2.DO_PIO1_GO_SIGNAL);
                DioStates.D1203_DO_PIO2_Mode_Signal             = GetDOBits(DIO_OUTPUT_B1_2.DO_PIO2_MODE_SIGNAL);
                DioStates.D1204_DO_PIO2_Select_Signal           = GetDOBits(DIO_OUTPUT_B1_2.DO_PIO2_SELECT_SIGNAL);
                DioStates.D1205_DO_PIO2_Go_Signal               = GetDOBits(DIO_OUTPUT_B1_2.DO_PIO2_GO_SIGNAL);
                DioStates.D1206_DO_Peltier_1_MC_ON              = GetDOBits(DIO_OUTPUT_B1_2.DO_PELTIER_1_MC_ON);
                DioStates.D1207_DO_Peltier_2_MC_ON              = GetDOBits(DIO_OUTPUT_B1_2.DO_PELTIER_2_MC_ON);

                DioStates.D1301_DO_WBS1_Chamber_Wafer_Vacuum    = GetDOBits(DIO_OUTPUT_B1_3.DO_WBS1_CHAMBER_WAFER_VACUUM);
                DioStates.D1302_DO_WBS2_Chamber_Wafer_Vacuum    = GetDOBits(DIO_OUTPUT_B1_3.DO_WBS2_CHAMBER_WAFER_VACUUM);
                DioStates.D1303_DO_IONIZER_SOL_ON               = GetDOBits(DIO_OUTPUT_B1_3.DO_IONIZER_SOL_ON);
                DioStates.D1304_DO_IONIZER_POWER                = GetDOBits(DIO_OUTPUT_B1_3.DO_IONIZER_POWER);
                DioStates.D1305_DO_IONIZER1_REMOTE              = GetDOBits(DIO_OUTPUT_B1_3.DO_IONIZER1_REMOTE);
                DioStates.D1306_DO_IONIZER2_REMOTE              = GetDOBits(DIO_OUTPUT_B1_3.DO_IONIZER2_REMOTE);

                DioStates.D1400_DO_PIO1_L_REQ                   = GetDOBits(DIO_OUTPUT_B1_4.DO_PIO1_L_REQ);
                DioStates.D1401_DO_PIO1_U_REQ                   = GetDOBits(DIO_OUTPUT_B1_4.DO_PIO1_U_REQ);
                DioStates.D1402_DO_PIO1_VA                      = GetDOBits(DIO_OUTPUT_B1_4.DO_PIO1_VA);
                DioStates.D1403_DO_PIO1_Ready                   = GetDOBits(DIO_OUTPUT_B1_4.DO_PIO1_READY);
                DioStates.D1404_DO_PIO1_VS_0                    = GetDOBits(DIO_OUTPUT_B1_4.DO_PIO1_VS_0);
                DioStates.D1405_DO_PIO1_VS_1                    = GetDOBits(DIO_OUTPUT_B1_4.DO_PIO1_VS_1);
                DioStates.D1406_DO_PIO1_HO_Avaiable             = GetDOBits(DIO_OUTPUT_B1_4.DO_PIO1_HO_AVAIABLE);
                DioStates.D1407_DO_PIO1_ES                      = GetDOBits(DIO_OUTPUT_B1_4.DO_PIO1_ES);
                DioStates.D1408_DO_PIO2_L_REQ                   = GetDOBits(DIO_OUTPUT_B1_4.DO_PIO2_L_REQ);
                DioStates.D1409_DO_PIO2_U_REQ                   = GetDOBits(DIO_OUTPUT_B1_4.DO_PIO2_U_REQ);
                DioStates.D1410_DO_PIO2_VA                      = GetDOBits(DIO_OUTPUT_B1_4.DO_PIO2_VA);
                DioStates.D1411_DO_PIO2_Ready                   = GetDOBits(DIO_OUTPUT_B1_4.DO_PIO2_READY);
                DioStates.D1412_DO_PIO2_VS_0                    = GetDOBits(DIO_OUTPUT_B1_4.DO_PIO2_VS_0);
                DioStates.D1413_DO_PIO2_VS_1                    = GetDOBits(DIO_OUTPUT_B1_4.DO_PIO2_VS_1);
                DioStates.D1414_DO_PIO2_HO_Avaiable             = GetDOBits(DIO_OUTPUT_B1_4.DO_PIO2_HO_AVAIABLE);
                DioStates.D1415_DO_PIO2_ES                      = GetDOBits(DIO_OUTPUT_B1_4.DO_PIO2_ES);
            }
        }

        private bool GetDIBits(DIO_INPUT_B1_1 portID)
        {
            bool retVal = false;
            var inputStatus = AXT_BOOLEAN.FALSE;

            //read input data
            DioMapCtrl.ReadInBit(portID, ref inputStatus);

            //check reference value
            if (inputStatus == AXT_BOOLEAN.TRUE)
                retVal = true;

            return retVal;
        }

        private bool GetDIBits(DIO_INPUT_B1_2 portID)
        {
            bool retVal = false;
            var inputStatus = AXT_BOOLEAN.FALSE;

            //read input data
            DioMapCtrl.ReadInBit(portID, ref inputStatus);

            //check reference value
            if (inputStatus == AXT_BOOLEAN.TRUE)
                retVal = true;

            return retVal;
        }

        private bool GetDIBits(DIO_INPUT_B1_3 portID)
        {
            bool retVal = false;
            var inputStatus = AXT_BOOLEAN.FALSE;

            //read input data
            DioMapCtrl.ReadInBit(portID, ref inputStatus);

            //check reference value
            if (inputStatus == AXT_BOOLEAN.TRUE)
                retVal = true;

            return retVal;
        }

        private bool GetDIBits(DIO_INPUT_B1_4 portID)
        {
            bool retVal = false;
            var inputStatus = AXT_BOOLEAN.FALSE;

            //read input data
            DioMapCtrl.ReadInBit(portID, ref inputStatus);

            //check reference value
            if (inputStatus == AXT_BOOLEAN.TRUE)
                retVal = true;

            return retVal;
        }

        private bool GetDIBits(DIO_INPUT_B2_1 portID)
        {
            bool retVal = false;
            var inputStatus = AXT_BOOLEAN.FALSE;

            //read input data
            DioMapCtrl.ReadInBit(portID, ref inputStatus);

            //check reference value
            if (inputStatus == AXT_BOOLEAN.TRUE)
                retVal = true;

            return retVal;
        }

        private bool GetDOBits(DIO_OUTPUT_B1_1 portID)
        {
            bool retVal = false;
            var outputStatus = AXT_BOOLEAN.FALSE;

            //read input data
            DioMapCtrl.ReadOutBit(portID, ref outputStatus);

            //check reference value
            if (outputStatus == AXT_BOOLEAN.TRUE)
                retVal = true;

            return retVal;
        }

        private bool GetDOBits(DIO_OUTPUT_B1_2 portID)
        {
            bool retVal = false;
            var outputStatus = AXT_BOOLEAN.FALSE;

            //read input data
            DioMapCtrl.ReadOutBit(portID, ref outputStatus);

            //check reference value
            if (outputStatus == AXT_BOOLEAN.TRUE)
                retVal = true;

            return retVal;
        }

        private bool GetDOBits(DIO_OUTPUT_B1_3 portID)
        {
            bool retVal = false;
            var outputStatus = AXT_BOOLEAN.FALSE;

            //read input data
            DioMapCtrl.ReadOutBit(portID, ref outputStatus);

            //check reference value
            if (outputStatus == AXT_BOOLEAN.TRUE)
                retVal = true;

            return retVal;
        }

        private bool GetDOBits(DIO_OUTPUT_B1_4 portID)
        {
            bool retVal = false;
            var outputStatus = AXT_BOOLEAN.FALSE;

            //read input data
            DioMapCtrl.ReadOutBit(portID, ref outputStatus);

            //check reference value
            if (outputStatus == AXT_BOOLEAN.TRUE)
                retVal = true;

            return retVal;
        }
        #endregion </Update DIO signal from machine>

        #region <Update DIO status to database, show message>
        private void CheckDIOSignalAndUpdateToDB()
        {
            var strMsg = string.Empty;
            int ErrorCode = 0;
            var outputStatus = AXT_BOOLEAN.FALSE;

            if (!DioMapCtrl.IsDeviceOpened)
                return;

            if (CheckDoorSafetyOnStatus(ref ErrorCode) != string.Empty)
            {
                DioMapCtrl.ReadOutBit(DIO_OUTPUT_B1_1.DO_RESET_SW_LAMP, ref outputStatus);

                if (outputStatus == AXT_BOOLEAN.TRUE)
                    DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_1.DO_RESET_SW_LAMP, AXT_BOOLEAN.FALSE);
            }
            else
            {
                DioMapCtrl.ReadOutBit(DIO_OUTPUT_B1_1.DO_RESET_SW_LAMP, ref outputStatus);

                if (outputStatus == AXT_BOOLEAN.FALSE)
                    DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_1.DO_RESET_SW_LAMP, AXT_BOOLEAN.TRUE);
            }

            strMsg = string.Empty;

            strMsg = CheckEmgBtnPushed(ref ErrorCode);
            if (strMsg != string.Empty)
                goto END;

            strMsg = CheckMainAirStatus(ref ErrorCode);
            if (strMsg != string.Empty)
                goto END;

            strMsg = CheckMainVacuumStatus(ref ErrorCode);
            if (strMsg != string.Empty)
                goto END;

            strMsg = CheckMainN2Status(ref ErrorCode);
            if (strMsg != string.Empty)
                goto END;

            strMsg = CheckOutDoor1OpenState(ref ErrorCode);
            if (strMsg != string.Empty)
                goto END;

            strMsg = CheckOutDoor2OpenState(ref ErrorCode);
            if (strMsg != string.Empty)
                goto END;

            strMsg = CheckOutChamberDoorOpenState(ref ErrorCode);
            if (strMsg != string.Empty)
                goto END;

            strMsg = CheckMainVacuumStatus(ref ErrorCode);
            if (strMsg != string.Empty)
                goto END;

            strMsg = CheckLightCurtainStatus(ref ErrorCode);
            if (strMsg != string.Empty)
                goto END;

            strMsg = CheckDoorSafetyOnStatus(ref ErrorCode);
            if (strMsg != string.Empty)
                goto END;

            strMsg = CheckSmogSensorStatus(ref ErrorCode);
            if (strMsg != string.Empty)
                goto END;

            strMsg = CheckPanelTempAlarmStatus(ref ErrorCode);
            if (strMsg != string.Empty)
                goto END;

            strMsg = CheckFfuAlarmStatus(ref ErrorCode);
            if (strMsg != string.Empty)
                goto END;

            //strMsg = CheckPeltierFanStatus();



        END:
            if (strMsg != string.Empty)
            {
                var tempState = _procMain._TowerState;

                if (!popupMsg.CanFocus)
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.ERROR);

                if (ErrorCode == 7)
                {
                    _procMain._TowerState.Red_State = SYSTEM_STATE_RED.WARNING;
                    if (_procMain.SystemOperatingState != SYSTEM_OPERATION.OFFLINE && !_procMain.ProcJobs.bGemPass)
                    {
                        _procMain.ProcDevice.Gem.GEMSetAlarm(1, ErrorCode);
                        _procMain.nErrorNo = ErrorCode;
                    }
                    
                    popupMsg.SetWorkText(strMsg, false, true, true);

                    if (_procMain.SystemOperatingState != SYSTEM_OPERATION.OFFLINE && !_procMain.ProcJobs.bGemPass)
                    {
                        _procMain.ProcDevice.Gem.GEMSetAlarm(0, ErrorCode);
                        _procMain.nErrorNo = 0;
                    }

                    _procMain._TowerState = tempState;
                }
                else
                {
                    if (_procMain.SystemOperatingState != SYSTEM_OPERATION.OFFLINE && !_procMain.ProcJobs.bGemPass)
                    {
                        _procMain.ProcDevice.Gem.GEMSetAlarm(1, ErrorCode);
                        _procMain.nErrorNo = ErrorCode;
                    }

                    _procMain._TowerState.Red_State = SYSTEM_STATE_RED.ERROR;
                    _procMain.ProcDevice.LoadPortLeft.IsError = true;
                    _procMain.ProcDevice.LoadPortRight.IsError = true;
                    popupMsg.SetWorkText(strMsg, false, true);

                    if (_procMain.SystemOperatingState != SYSTEM_OPERATION.OFFLINE && !_procMain.ProcJobs.bGemPass)
                    {
                        _procMain.ProcDevice.Gem.GEMSetAlarm(0, ErrorCode);
                        _procMain.nErrorNo = 0;
                    }
                    //_procMain._TowerState.Red_State = SYSTEM_STATE_RED.NONE;
                }
            }
            else _procMain._TowerState.Red_State = SYSTEM_STATE_RED.NONE;
        }

        private string CheckMainAirStatus(ref int ErrorCode)
        {
            var strMsg = string.Empty;
            ErrorCode = 0;

            if (DioStates.D113_DI_Main_Air_Alarm)
            {
                //On Pause
                if (OnPauseProc != null)
                    OnPauseProc();

                strMsg = "Main : CDA State Alarm. Please Check.";
                ErrorCode = 2;
                //set flag
                _procMain.IsSystemReset = true;
            }

            return strMsg;
        }

        private string CheckMainVacuumStatus(ref int ErrorCode)
        {
            var strMsg = string.Empty;
            ErrorCode = 0;

            //check main vaccum
            if (DioStates.D114_DI_Main_Vacuum_Air_Alarm)
            {
                //On Pause
                if (OnPauseProc != null)
                    OnPauseProc();

                strMsg = "Main : Vaccuum State Alarm. Please Check Main Vaccuum";
                ErrorCode = 3;
                _procMain.IsSystemReset = true;
            }

            return strMsg;
        }

        private string CheckMainN2Status(ref int ErrorCode)
        {
            var strMsg = string.Empty;
            
            if (DioStates.D115_DI_Main_N2_Alarm)
            {
                //On Pause
                if (OnPauseProc != null)
                    OnPauseProc();

                strMsg = "Main : N2 State Alarm. Please Check Main N2";
                ErrorCode = 11;
                _procMain.IsSystemReset = true;
            }

            return strMsg;
        }

        private string CheckOutDoor1OpenState(ref int ErrorCode)
        {
            var strMsg = string.Empty;
            ErrorCode = 0;

            if (DioStates.D403_DI_Door1_Open_SW)
            {
                //On Pause
                if (OnPauseProc != null)
                    OnPauseProc();

                if (BuzzerOff == false)
                    BuzzerOff = true;

                strMsg = "Main : Opening Door 1 State Alarm. Please Close Door 1 To Keep Running Machine.";
                ErrorCode = 4;
                _procMain.IsSystemReset = true;
            }

            return strMsg;
        }

        private string CheckOutDoor2OpenState(ref int ErrorCode)
        {
            var strMsg = string.Empty;
            ErrorCode = 0;

            if (DioStates.D404_DI_Door2_Open_SW)
            {
                //On Pause
                if (OnPauseProc != null)
                    OnPauseProc();

                if (BuzzerOff == false)
                    BuzzerOff = true;

                strMsg = "Main : Opening Door 2 State Alarm. Please Close Door 2 To Keep Running Machine.";
                ErrorCode = 5;
                _procMain.IsSystemReset = true;
            }

            return strMsg;
        }

        private string CheckOutChamberDoorOpenState(ref int ErrorCode)
        {
            var strMsg = string.Empty;
            ErrorCode = 0;

            if (DioStates.D405_DI_Door3_Open_SW)
            {
                //On Pause
                if (OnPauseProc != null)
                    OnPauseProc();

                if (BuzzerOff == false)
                    BuzzerOff = true;

                strMsg = "Main : Opening Chamber Door State Alarm. Please Close Chamber Door To Keep Running Machine.";
                ErrorCode = 6;
                _procMain.IsSystemReset = true;
            }

            return strMsg;
        }

        private string CheckLightCurtainStatus(ref int ErrorCode)
        {
            var strMsg = string.Empty;
            ErrorCode = 0;

            if ((!DioStates.D106_DI_Light_Curtain_Sensing_On_1 || !DioStates.D107_DI_Light_Curtain_Sensing_On_2))
            {
                DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_ES, AXT_BOOLEAN.FALSE);
                DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_ES, AXT_BOOLEAN.FALSE);

                if (_procMain.SystemFoupLoadStateLeft == SYSTEM_FOUP_LOAD.AUTORUN || _procMain.SystemFoupLoadStateRight == SYSTEM_FOUP_LOAD.AUTORUN)
                {
                    //On Pause
                    if (OnPauseProc != null)
                        OnPauseProc();

                    strMsg = "Main : Light Curtain Sensing. Please Check.";
                    ErrorCode = 7;
                    //set flag
                    _procMain.IsSystemReset = true;
                }

                return strMsg;
            }
            else
            {
                DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO1_ES, AXT_BOOLEAN.TRUE);
                DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_4.DO_PIO2_ES, AXT_BOOLEAN.TRUE);
                return strMsg;
            }
        }

        private string CheckDoorSafetyOnStatus(ref int ErrorCode)
        {
            var strMsg = string.Empty;
            ErrorCode = 0;

            if (!DioStates.D108_DI_Door_Safety_On)
            {
                //On Pause
                if (OnPauseProc != null)
                    OnPauseProc();

                strMsg = "Main : Door Safety On State Alarm. Please Check.";
                ErrorCode = 8;
                _procMain.IsSystemReset = true;
            }

            return strMsg;
        }

        private string CheckSmogSensorStatus(ref int ErrorCode)
        {
            var strMsg = string.Empty;
            ErrorCode = 0;

            if (DioStates.D111_DI_Smog_Sensor_On)
            {
                //On Pause
                if (OnPauseProc != null)
                    OnPauseProc();

                strMsg = "Main : Smog Sensor State Alarm. Please Check.";
                ErrorCode = 9;
                _procMain.IsSystemReset = true;
            }

            return strMsg;
        }

        private string CheckPanelTempAlarmStatus(ref int ErrorCode)
        {
            var strMsg = string.Empty;
            ErrorCode = 0;

            if (DioStates.D112_DI_Panel_Inner_Temp_Alarm)
            {
                //On Pause
                if (OnPauseProc != null)
                    OnPauseProc();

                strMsg = "Main : Panel Temperature State Alarm. Please Check.";
                ErrorCode = 10;
                _procMain.IsSystemReset = true;
            }

            return strMsg;
        }

        private string CheckFfuAlarmStatus(ref int ErrorCode)
        {
            var configMachine = _procMain.ProcSetup.GetMachineConfig();
            var strMsg = string.Empty;
            ErrorCode = 0;

            if (Ffu.IsDeviceOpened && _procMain.ProcInit.IsMachineInitialized)
            {
                //if (Ffu.FfuErrorCheck())
                //{
                //    //On Pause
                //    if (OnPauseProc != null)
                //        OnPauseProc();

                //    strMsg = "Main : FFU Error Detected! Please Check FFU!";
                //    ErrorCode = 900;
                //    _procMain.IsSystemReset = true;
                //    return strMsg;
                //}

                if (Ffu.FfuRpmLimitCheck(configMachine.FfuRpmLimit))
                {
                    //On Pause
                    if (OnPauseProc != null)
                        OnPauseProc();

                    strMsg = "Main : FFU RPM Lower Than Limit! Please Check FFU RPM";
                    ErrorCode = 901;
                    _procMain.IsSystemReset = true;
                    return strMsg;
                }
            }

            return strMsg;
        }

        private string CheckPeltierFanStatus()
        {
            var strMsg = string.Empty;

            if (!DioStates.D500_DI_Peltier_1_Fan_Alarm ||
                !DioStates.D501_DI_Peltier_2_Fan_Alarm ||
                !DioStates.D502_DI_Peltier_3_Fan_Alarm ||
                !DioStates.D503_DI_Peltier_4_Fan_Alarm ||
                !DioStates.D504_DI_Peltier_5_Fan_Alarm ||
                !DioStates.D505_DI_Peltier_6_Fan_Alarm ||
                !DioStates.D506_DI_Peltier_7_Fan_Alarm ||
                !DioStates.D507_DI_Peltier_8_Fan_Alarm ||
                !DioStates.D508_DI_Peltier_9_Fan_Alarm ||
                !DioStates.D509_DI_Peltier_10_Fan_Alarm ||
                !DioStates.D510_DI_Peltier_11_Fan_Alarm ||
                !DioStates.D511_DI_Peltier_12_Fan_Alarm)
                nPeltierCnt++;
            else
                nPeltierCnt = 0;

            if (nPeltierCnt > 10)
            {
                //On Pause
                if (OnPauseProc != null)
                    OnPauseProc();

                strMsg = "Peltier Fan state alarm. Please check.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.ERROR);
                _procMain.IsSystemReset = true;
            }

            return strMsg;
        }

        private string CheckLpmDoorOpen(LOADPORT_ID loadportID)
        {
            var strMsg = string.Empty;
            var openingStatus = false;

            //switch (loadportID)
            //{
            //    case LOADPORT_ID.LEFT:
            //        openingStatus = DioStates.D104_DoorOpen_LpmLeft;
            //        break;
            //    case LOADPORT_ID.RIGHT:
            //        openingStatus = DioStates.D105_DoorOpen_LpmRight;
            //        break;
            //    case LOADPORT_ID.MAX:
            //        break;
            //}

            if (openingStatus)
            {
                strMsg = "LPM " + loadportID.ToString() + " door is opening";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.ERROR);

                _procMain.IsSystemReset = true;
            }

            return strMsg;
        }

        private string CheckEmgBtnPushed(ref int ErrorCode)
        {
            var strMsg = string.Empty;
            ErrorCode = 0;

            var btnEmgIn = false;
            if (DioStates.D101_DI_EMG_Left_SW ||
                DioStates.D102_DI_EMG_Right_SW)
                btnEmgIn = true;
            else
                btnEmgIn = false;

            if (btnEmgIn)
            {
                strMsg = "Emergency stop switch pressed. Please check and restart machine";
                ErrorCode = 1;
            }

            return strMsg;
        }
        #endregion </Update DIO status to data base, Show message>
        #endregion </Thread Check IO>

        #region <Thread Check Status of modules>
        private void JobThreadCheckModulesStt()
        {
            var machineConfig = _procMain.ProcSetup.GetMachineConfig();
            DateTime time = DateTime.Now;

            while (true)
            {
                if (IsOpenedDevices())
                    UpdateAllStatus();

                if (Loadcell.IsOpen)
                {
                    Loadcell.ReadValue();
                    _procMain.FormJobs._frmJobsMain.DisplayLoadcell();
                    _procMain.FormJobs._frmJobsMeasure.DisplayLoadcell();
                    _procMain.FormManual.DisplayLoadcell();
                    _procMain.FormSetup.FormSetupConnect.DisplayLoadcell();
                }

                if (DioMapCtrl.IsDeviceOpened)
                {
                    _procMain.FormJobs._frmJobsMeasure.UpdateState();
                    _procMain.FormManual.UpdateState();

                    DioMapCtrl.GetVoltage();

                    decimal[] dCurData = new decimal[7];

                    dCurData[0] = Convert.ToDecimal(Math.Round(((((DioMapCtrl.m_values[0] / 10) / 250) - fCurrent) * fCorrection) + fPressure, 3));
                    dCurData[1] = Convert.ToDecimal(Math.Round((DioMapCtrl.m_values[1] / 1000) - 40, 2));
                    dCurData[2] = Convert.ToDecimal(Math.Round(DioMapCtrl.m_values[2] / 1000, 2));
                    dCurData[3] = Convert.ToDecimal(Math.Round((DioMapCtrl.m_values[4] / 10000), 2));
                    dCurData[4] = Convert.ToDecimal(Math.Round((DioMapCtrl.m_values[5] / 10000), 2));
                    dCurData[5] = Convert.ToDecimal(Math.Round((DioMapCtrl.m_values[6] / 10000), 2));
                    dCurData[6] = Convert.ToDecimal(Math.Round((DioMapCtrl.m_values[7] / 10000), 2));

                    //gem용
                    MLC_Pressure_Value = Convert.ToDouble(dCurData[0]);
                    MLC_Temperature_Value = Convert.ToDouble(dCurData[1]);
                    MLC_Humidity_Value = Convert.ToDouble(dCurData[2]);
                    Lpm_N2Purge_Pressure_Left = Convert.ToDouble(dCurData[3]);
                    Lpm_N2Exhaust_Pressure_Left = Convert.ToDouble(dCurData[4]);
                    Lpm_N2Purge_Pressure_Right = Convert.ToDouble(dCurData[5]);
                    Lpm_N2Exhaust_Pressure_Right = Convert.ToDouble(dCurData[6]);

                    _procMain.FormJobs._frmJobsMain.DisplayAnalogSensor(dCurData);
                    _procMain.FormJobs._frmJobsMeasure.DisplayAnalogSensor(dCurData);
                    _procMain.FormManual.DisplayAnalogSensor(dCurData);
                    _procMain.FormJobs._frmJobsSystem.DisplayN2Pressure(dCurData);
                }

                if (_procMain.ProcJobs.bDryRun)
                {
                    _procMain.FormJobs._frmJobsMain.TowerRed(_procMain.bTowerRed);
                    _procMain.FormJobs._frmJobsMain.TowerYellow(_procMain.bTowerYellow);
                    _procMain.FormJobs._frmJobsMain.TowerGreen(_procMain.bTowerGreen);
                    _procMain.FormJobs._frmJobsMain.TowerBlue(_procMain.bTowerBlue);
                    _procMain.FormJobs._frmJobsMain.TowerBuzzer(_procMain.bTowerBuzzer);
                }

                if (Wbs1Temperature.IsDeviceOpened)
                {
                    Wbs1Temperature.ReadValue();
                    _procMain.FormJobs._frmJobsMeasure.DisplayWbs1Temperature();
                    _procMain.FormSetup.FormSetupConnect.DisplayWbs1Temperature();
                    Wbs1Temperature.SendMsgStart();
                }

                if (Wbs1Peltier[0].IsDeviceOpened)
                    _procMain.FormJobs._frmJobsMeasure.DisplayWbs1Peltier_1();

                if (Wbs1Peltier[1].IsDeviceOpened)
                    _procMain.FormJobs._frmJobsMeasure.DisplayWbs1Peltier_2();

                if (Motion.IsDeviceOpened)
                    _procMain.FormJobs._frmJobsMeasure.DisplayWbs1MotorValue();

                if (O2Sensor.IsDeviceOpened)
                {
                    if (O2Sensor.ReadO2Value() == string.Empty)
                    {
                        O2Sensor.ReadValue();
                        _procMain.FormJobs._frmJobsSystem.DisplayO2Sensor();
                    }
                }

                if (LpmN2LeftFront.IsDeviceOpened)
                {
                    if (LpmN2LeftFront.ReadFlow() == string.Empty)
                    {
                        LpmN2LeftFront.ReadValue();
                        _procMain.FormJobs._frmJobsSystem.DisplayLpmN2FlowLeftFront();
                    }
                }

                if (LpmN2LeftRear.IsDeviceOpened)
                {
                    if (LpmN2LeftRear.ReadFlow() == string.Empty)
                    {
                        LpmN2LeftRear.ReadValue();
                        _procMain.FormJobs._frmJobsSystem.DisplayLpmN2FlowLeftRear();
                    }
                }

                if (LpmN2RightFront.IsDeviceOpened)
                {
                    if (LpmN2RightFront.ReadFlow() == string.Empty)
                    {
                        LpmN2RightFront.ReadValue();
                        _procMain.FormJobs._frmJobsSystem.DisplayLpmN2FlowRightFront();
                    }
                }

                if (LpmN2RightRear.IsDeviceOpened)
                {
                    if (LpmN2RightRear.ReadFlow() == string.Empty)
                    {
                        LpmN2RightRear.ReadValue();
                        _procMain.FormJobs._frmJobsSystem.DisplayLpmN2FlowRightRear();
                    }
                }

                if (Ffu.IsDeviceOpened)
                {
                    Ffu.UpdateData();
                    _procMain.FormJobs._frmJobsSystem.DisplayStatusFfu();
                }

                if (_procMain._AutorunDlg)
                {
                    _procMain.FormJobs._frmJobsMain._frmStatus.JobUpdate();
                    _procMain.FormJobs._frmJobsMain._frmStatusMeasure.JobUpdate();
                }
                else
                {
                    _procMain.FormManual._frmManualStatus.JobUpdate();
                    _procMain.FormManual._frmManualStatusMeasure.JobUpdate();
                }

                int nMinit = DateTime.Now.Minute;

                if (nMinit == 0)
                    nMinit = 10;

                if (nMinit % 10 == 0 && (nOldMinit != nMinit))
                {
                    Wbs1Peltier[0].SetTemperature(0, 1, (float)_procMain.ProcDevice.MLC_Temperature_Value);
                    Wbs1Peltier[0].SetTemperature(0, 2, (float)_procMain.ProcDevice.MLC_Temperature_Value);
                    Wbs1Peltier[1].SetTemperature(0, 1, (float)_procMain.ProcDevice.MLC_Temperature_Value);
                    Wbs1Peltier[1].SetTemperature(0, 2, (float)_procMain.ProcDevice.MLC_Temperature_Value);
                    nOldMinit = nMinit;
                    var strMsg = string.Empty;
                    strMsg = "Wbs1 Peltier synchronization ";
                    WriteLog(strMsg, TYPE.NONE, MSG_TYPE.EVENT);
                }

                Thread.Sleep(10);
            }
        }

        private void JobThreadCheckModulesIo()
        {
            DateTime time = DateTime.Now;
            bool preAbaSetting = false;
            bool currAbaSetting = false;

            sw.Start();

            while (true)
            {
                var configMachine = _procMain.ProcSetup.GetMachineConfig();
                currAbaSetting = configMachine.CorrectionUse;

                if (preAbaSetting != currAbaSetting)
                {
                    preAbaSetting = currAbaSetting;

                    if (!currAbaSetting) //ABA 미사용으로 변경 시 Check Wafer Cycle SW 재시작 (사고방지)
                        sw.Restart();
                }

                if ((DateTime.Now - time).TotalMilliseconds > 1000)
                {
                    if (!_procMain.ProcJobs.bDryRun) FDC_UpdateSVID();
                    time = DateTime.Now;
                }


                if (!_isIOCheckStop)
                {
                    //update DIO status from machine
                    UpdateDIsFromDevice();

                    if (sw.IsRunning)
                    {
                        if (sw.Elapsed.Hours < 1)
                            continue;

                        sw.Stop();
                    }

                    if (!currAbaSetting && _procMain.ProcJobs._procMeasurement._MeasurementMSC_WaferInfo != null)
                    {
                        if (!_MscRun && CheckWaferRunCheck())
                            _MscRun = true;
                    }

                    if (currAbaSetting && !_MscRepeat)
                    {
                        if (!_AutoCal && AutoCalRunCheck())
                            _AutoCal = true;
                    }
                    //if (_procMain.ProcJobs._procMeasurement._MeasurementMSC_WaferInfo != null)
                    //{
                    //    if (!_MscRun && CheckWaferRunCheck())
                    //        _MscRun = true;
                    //}
                }
                Thread.Sleep(10);
            }
        }

        private void JobThreadCheckModulesUpdate()
        {
            while (true)
            {
                if (!_isIOCheckStop)
                {
                    // Check and display IO signals to UI (user)
                    CheckDIOSignalAndUpdateToDB();
                }
                Thread.Sleep(10);
            }
        }

        public void FDC_UpdateSVID()
        {
            FDCTraceSvid.WBS1_Peltier_Current_1 = Convert.ToDouble(Wbs1Peltier[0].ReadCurrent(0, 1));
            FDCTraceSvid.WBS1_Peltier_Current_2 = Convert.ToDouble(Wbs1Peltier[0].ReadCurrent(0, 2));
            FDCTraceSvid.WBS1_Peltier_Current_3 = Convert.ToDouble(Wbs1Peltier[1].ReadCurrent(0, 1));
            FDCTraceSvid.WBS1_Peltier_Current_4 = Convert.ToDouble(Wbs1Peltier[1].ReadCurrent(0, 2));

            FDCTraceSvid.WBS1_Peltier_Temperature_1 = Convert.ToDouble(Wbs1Peltier[0].ReadTemperature(0, 1));
            FDCTraceSvid.WBS1_Peltier_Temperature_2 = Convert.ToDouble(Wbs1Peltier[0].ReadTemperature(0, 2));
            FDCTraceSvid.WBS1_Peltier_Temperature_3 = Convert.ToDouble(Wbs1Peltier[1].ReadTemperature(0, 1));
            FDCTraceSvid.WBS1_Peltier_Temperature_4 = Convert.ToDouble(Wbs1Peltier[1].ReadTemperature(0, 2));

            FDCTraceSvid.MLC_Loadcell_Value                     = Math.Round(Loadcell.Value, 6);
            FDCTraceSvid.MLC_Pressure_Value                     = MLC_Pressure_Value;
            FDCTraceSvid.MLC_Temperature_Value                  = MLC_Temperature_Value;
            FDCTraceSvid.MLC_Humidity_Value                     = MLC_Humidity_Value;

            FDCTraceSvid.FFU_Fan1_RPM                           = (double)Ffu.m_FanRPM[0];
            FDCTraceSvid.FFU_Fan1_Pressure                      = (double)Ffu.m_Pa[0] / 10;
            FDCTraceSvid.FFU_Fan2_RPM                           = (double)Ffu.m_FanRPM[1];
            FDCTraceSvid.FFU_Fan2_Pressure                      = (double)Ffu.m_Pa[1] / 10;

            FDCTraceSvid.Main_PC_CPU_Temperature                = Main_PC_CPU_Temperature;
            FDCTraceSvid.Main_PC_Memory                         = Main_PC_Memory;
            FDCTraceSvid.Main_PC_C_Drive_Volume                 = Main_PC_C_Drive_Volume;
            FDCTraceSvid.Main_PC_D_Drive_Volume                 = Main_PC_D_Drive_Volume;
            
            FDCTraceSvid.MLC_Centering_X1_Motor_Position_Value  = Motion.GetActPosition(AXIS.MLC_C1);
            FDCTraceSvid.MLC_Centering_X2_Motor_Position_Value  = Motion.GetActPosition(AXIS.MLC_C2);
            FDCTraceSvid.MLC_Cap_OpenClose_Motor_Position_Value = Motion.GetActPosition(AXIS.MLC_Z);

            if (_procMain.ProcJobs._procLoadport._LeftFoupInfo != null)
            {
                FDCTraceSvid.Left_Foup_ID                       = _procMain.ProcJobs._procLoadport._LeftFoupInfo.FoupID == null ? string.Empty : _procMain.ProcJobs._procLoadport._LeftFoupInfo.FoupID;
                FDCTraceSvid.Left_Foup_Lot_ID                   = _procMain.ProcJobs._procLoadport._LeftFoupInfo.LotID == null ? string.Empty : _procMain.ProcJobs._procLoadport._LeftFoupInfo.LotID;
                FDCTraceSvid.Left_Foup_Recipe_Name              = _procMain.ProcJobs._procLoadport._LeftFoupInfo.MeasureRecipeName == null ? string.Empty : _procMain.ProcJobs._procLoadport._LeftFoupInfo.MeasureRecipeName;
            }
            else
            {
                FDCTraceSvid.Left_Foup_ID                       = string.Empty;
                FDCTraceSvid.Left_Foup_Lot_ID                   = string.Empty;
                FDCTraceSvid.Left_Foup_Recipe_Name              = string.Empty;
            }

            if (_procMain.ProcJobs._procLoadport._RightFoupInfo != null)
            {
                FDCTraceSvid.Right_Foup_ID                      = _procMain.ProcJobs._procLoadport._RightFoupInfo.FoupID == null ? string.Empty : _procMain.ProcJobs._procLoadport._RightFoupInfo.FoupID;
                FDCTraceSvid.Right_Foup_Lot_ID                  = _procMain.ProcJobs._procLoadport._RightFoupInfo.LotID == null ? string.Empty : _procMain.ProcJobs._procLoadport._RightFoupInfo.LotID;
                FDCTraceSvid.Right_Foup_Recipe_Name             = _procMain.ProcJobs._procLoadport._RightFoupInfo.MeasureRecipeName == null ? string.Empty : _procMain.ProcJobs._procLoadport._RightFoupInfo.MeasureRecipeName;
            }
            else
            {
                FDCTraceSvid.Right_Foup_ID                      = string.Empty;
                FDCTraceSvid.Right_Foup_Lot_ID                  = string.Empty;
                FDCTraceSvid.Right_Foup_Recipe_Name             = string.Empty;
            }

            if (_procMain.ProcJobs._procMeasurement._MeasurementMLC_WaferInfo == null)
            {
                FDCTraceSvid.Measurement_Wafer_ID               = string.Empty;
                FDCTraceSvid.MES_MLC_LOT                        = string.Empty;
                FDCTraceSvid.MES_MLC_RECIPE                     = string.Empty;
                FDCTraceSvid.MES_MLC_SLOT                       = string.Empty;
            }
            else
            {
                FDCTraceSvid.Measurement_Wafer_ID               = _procMain.ProcJobs._procMeasurement._MeasurementMLC_WaferInfo.WaferID;
                FDCTraceSvid.MES_MLC_LOT                        = _procMain.ProcJobs._procMeasurement._MeasurementMLC_WaferInfo.LotID;
                FDCTraceSvid.MES_MLC_RECIPE                     = _procMain.ProcJobs._procMeasurement._MeasurementMLC_WaferInfo.RecipeName;
                FDCTraceSvid.MES_MLC_SLOT                       = (_procMain.ProcJobs._procMeasurement._MeasurementMLC_WaferInfo.SlotNum + 1).ToString();
            }

            FDCTraceSvid.LpmLeftLoadingTime                     = Convert.ToInt32(LpmLeftLoadingTime);
            FDCTraceSvid.LpmLeftUnLoadingTime                   = Convert.ToInt32(LpmLeftUnLoadingTime);
            FDCTraceSvid.LpmRightLoadingTime                    = Convert.ToInt32(LpmRightLoadingTime);
            FDCTraceSvid.LpmRightUnLoadingTime                  = Convert.ToInt32(LpmRightUnLoadingTime);
            FDCTraceSvid.ArmLpmLeftGetTime                      = Convert.ToInt32(ArmLpmLeftGetTime);
            FDCTraceSvid.ArmLpmLeftPutTime                      = Convert.ToInt32(ArmLpmLeftPutTime);
            FDCTraceSvid.ArmLpmRightGetTime                     = Convert.ToInt32(ArmLpmRightGetTime);
            FDCTraceSvid.ArmLpmRigntPutTime                     = Convert.ToInt32(ArmLpmRigntPutTime);
            FDCTraceSvid.ArmWbs1GetTime                         = Convert.ToInt32(ArmWbs1GetTime);
            FDCTraceSvid.ArmWbs1PutTime                         = Convert.ToInt32(ArmWbs1PutTime);
            FDCTraceSvid.ArmMscGetTime                          = Convert.ToInt32(ArmMscGetTime);
            FDCTraceSvid.ArmMscPutTime                          = Convert.ToInt32(ArmMscPutTime);
            FDCTraceSvid.ArmWbs2GetTime                         = Convert.ToInt32(ArmWbs2GetTime);
            FDCTraceSvid.ArmWbs2PutTime                         = Convert.ToInt32(ArmWbs2PutTime);
            FDCTraceSvid.ArmMlcGetTime                          = Convert.ToInt32(ArmMlcGetTime);
            FDCTraceSvid.ArmMlcPutTime                          = Convert.ToInt32(ArmMlcPutTime);
            FDCTraceSvid.Wbs1ProcessTime                        = Convert.ToInt32(Wbs1ProcessTime);
            FDCTraceSvid.Wbs2ProcessTime                        = Convert.ToInt32(Wbs2ProcessTime);
            FDCTraceSvid.MlcProcessTime                         = Convert.ToInt32(MlcProcessTime);
            FDCTraceSvid.MlcCalibrationTime                     = Convert.ToInt32(MlcCalibrationTime);
            FDCTraceSvid.MlcZeroSetTime                         = Convert.ToInt32(MlcZeroSetTime);
            FDCTraceSvid.MlcGetBalanceTime                      = Convert.ToInt32(MlcGetBalanceTime);

            FDCTraceSvid.Robot_Arm_Up_Wafer_ID                  = _procMain.ProcJobs._procArm._ArmUpWaferInfo == null ?                     string.Empty : _procMain.ProcJobs._procArm._ArmUpWaferInfo.WaferID;
            FDCTraceSvid.Robot_Arm_Down_Wafer_ID                = _procMain.ProcJobs._procArm._ArmDownWaferInfo == null ?                   string.Empty : _procMain.ProcJobs._procArm._ArmDownWaferInfo.WaferID;
            FDCTraceSvid.WBS1_Wafer_ID                          = _procMain.ProcJobs._procMeasurement._MeasurementWBS1_WaferInfo == null ?  string.Empty : _procMain.ProcJobs._procMeasurement._MeasurementWBS1_WaferInfo.WaferID;
            FDCTraceSvid.MSC_Wafer_ID                           = _procMain.ProcJobs._procMeasurement._MeasurementMSC_WaferInfo == null ?   string.Empty : _procMain.ProcJobs._procMeasurement._MeasurementMSC_WaferInfo.WaferID;
            FDCTraceSvid.WBS2_Wafer_ID                          = _procMain.ProcJobs._procMeasurement._MeasurementWBS2_WaferInfo == null ?  string.Empty : _procMain.ProcJobs._procMeasurement._MeasurementWBS2_WaferInfo.WaferID;
            FDCTraceSvid.MLC_Wafer_ID                           = _procMain.ProcJobs._procMeasurement._MeasurementMLC_WaferInfo == null ?   string.Empty : _procMain.ProcJobs._procMeasurement._MeasurementMLC_WaferInfo.WaferID;

            FDCTraceSvid.WBS1_Average_Temperature               = (FDCTraceSvid.WBS1_Peltier_Temperature_1 + FDCTraceSvid.WBS1_Peltier_Temperature_2 + FDCTraceSvid.WBS1_Peltier_Temperature_3 + FDCTraceSvid.WBS1_Peltier_Temperature_4) / 4;
            FDCTraceSvid.MLC_Average_Pressure_Value             = FDCTraceSvid.MLC_Pressure_Value;
            FDCTraceSvid.MLC_Average_Temperature_Value          = FDCTraceSvid.MLC_Temperature_Value;
            FDCTraceSvid.MLC_Average_Humidity_Value             = FDCTraceSvid.MLC_Humidity_Value;

            //추가
            FDCTraceSvid.LpmFrontN2Left_Value                   = LpmN2LeftFront.Value;
            FDCTraceSvid.LpmRearN2Left_Value                    = LpmN2LeftRear.Value;
            FDCTraceSvid.LpmFrontN2Right_Value                  = LpmN2RightFront.Value;
            FDCTraceSvid.LpmRearN2Right_Value                   = LpmN2RightRear.Value;
            FDCTraceSvid.LpmN2PurgePressureLeft                 = Lpm_N2Purge_Pressure_Left;
            FDCTraceSvid.LpmN2ExhaustPressureLeft               = Lpm_N2Exhaust_Pressure_Left;
            FDCTraceSvid.LpmN2PurgePressureRight                = Lpm_N2Purge_Pressure_Right;
            FDCTraceSvid.LpmN2ExhaustPressureRight              = Lpm_N2Exhaust_Pressure_Right;
            FDCTraceSvid.O2_Sensor                              = O2Sensor.Value;

            FDCTraceSvid.DI_Reset_SW                            = Convert.ToInt32(DioStates.D100_DI_Reset_SW);
            FDCTraceSvid.DI_EMG_Left_SW                         = Convert.ToInt32(DioStates.D101_DI_EMG_Left_SW);
            FDCTraceSvid.DI_EMG_Right_SW                        = Convert.ToInt32(DioStates.D102_DI_EMG_Right_SW);
            FDCTraceSvid.DI_By_Pass_SW                          = Convert.ToInt32(DioStates.D105_DI_By_Pass_SW);
            FDCTraceSvid.DI_Light_Curtain_Sensing_On_1          = Convert.ToInt32(DioStates.D106_DI_Light_Curtain_Sensing_On_1);
            FDCTraceSvid.DI_Light_Curtain_Sensing_On_2          = Convert.ToInt32(DioStates.D107_DI_Light_Curtain_Sensing_On_2);
            FDCTraceSvid.DI_Door_Safety_On                      = Convert.ToInt32(DioStates.D108_DI_Door_Safety_On);
            FDCTraceSvid.DI_Smog_Sensor_On                      = Convert.ToInt32(DioStates.D111_DI_Smog_Sensor_On);
            FDCTraceSvid.DI_Panel_Inner_Temp_Alarm              = Convert.ToInt32(DioStates.D112_DI_Panel_Inner_Temp_Alarm);
            FDCTraceSvid.DI_Main_Air_Alarm                      = Convert.ToInt32(DioStates.D113_DI_Main_Air_Alarm);
            FDCTraceSvid.DI_Main_Vacuum_Air_Alarm               = Convert.ToInt32(DioStates.D114_DI_Main_Vacuum_Air_Alarm);
            FDCTraceSvid.DI_Main_N2_Alarm                       = Convert.ToInt32(DioStates.D115_DI_Main_N2_Alarm);
            FDCTraceSvid.DI_PIO1_Valid                          = Convert.ToInt32(DioStates.D200_DI_PIO1_Valid);
            FDCTraceSvid.DI_PIO1_CS0                            = Convert.ToInt32(DioStates.D201_DI_PIO1_CS0);
            FDCTraceSvid.DI_PIO1_CS1                            = Convert.ToInt32(DioStates.D202_DI_PIO1_CS1);
            FDCTraceSvid.DI_PIO1_Am_AVBL                        = Convert.ToInt32(DioStates.D203_DI_PIO1_Am_AVBL);
            FDCTraceSvid.DI_PIO1_TR_REQ                         = Convert.ToInt32(DioStates.D204_DI_PIO1_TR_REQ);
            FDCTraceSvid.DI_PIO1_Busy                           = Convert.ToInt32(DioStates.D205_DI_PIO1_Busy);
            FDCTraceSvid.DI_PIO1_Compt                          = Convert.ToInt32(DioStates.D206_DI_PIO1_Compt);
            FDCTraceSvid.DI_PIO1_Cont                           = Convert.ToInt32(DioStates.D207_DI_PIO1_Cont);
            FDCTraceSvid.DI_PIO2_Valid                          = Convert.ToInt32(DioStates.D208_DI_PIO2_Valid);
            FDCTraceSvid.DI_PIO2_CS0                            = Convert.ToInt32(DioStates.D209_DI_PIO2_CS0);
            FDCTraceSvid.DI_PIO2_CS1                            = Convert.ToInt32(DioStates.D210_DI_PIO2_CS1);
            FDCTraceSvid.DI_PIO2_Am_AVBL                        = Convert.ToInt32(DioStates.D211_DI_PIO2_Am_AVBL);
            FDCTraceSvid.DI_PIO2_TR_REQ                         = Convert.ToInt32(DioStates.D212_DI_PIO2_TR_REQ);
            FDCTraceSvid.DI_PIO2_Busy                           = Convert.ToInt32(DioStates.D213_DI_PIO2_Busy);
            FDCTraceSvid.DI_PIO2_Compt                          = Convert.ToInt32(DioStates.D214_DI_PIO2_Compt);
            FDCTraceSvid.DI_PIO2_Cont                           = Convert.ToInt32(DioStates.D215_DI_PIO2_Cont);
            FDCTraceSvid.DI_WBS1_Chamber_Wafer_Vacuum_OK        = Convert.ToInt32(DioStates.D300_DI_WBS1_Chamber_Wafer_Vacuum_OK);
            FDCTraceSvid.DI_MSC_Chamber_Wafer_In                = Convert.ToInt32(DioStates.D302_DI_MSC_Chamber_Wafer_In);
            FDCTraceSvid.DI_WBS1_Chamber_Wafer_In               = Convert.ToInt32(DioStates.D303_DI_WBS1_Chamber_Wafer_In_b);
            FDCTraceSvid.DI_WBS2_Chamber_Wafer_Vacuum_OK        = Convert.ToInt32(DioStates.D304_DI_WBS2_Chamber_Wafer_Vacuum_OK);
            FDCTraceSvid.DI_WBS2_Chamber_Wafer_In               = Convert.ToInt32(DioStates.D305_DI_WBS2_Chamber_Wafer_In);
            FDCTraceSvid.DI_Ionizer1_Run_Stop_State             = Convert.ToInt32(DioStates.D306_DI_IONIZER1_RUN_STATE);
            FDCTraceSvid.DI_Ionizer1_Alarm                      = Convert.ToInt32(DioStates.D307_DI_IONIZER1_ALARM);
            FDCTraceSvid.DI_Ionizer2_Run_Stop_State             = Convert.ToInt32(DioStates.D308_DI_IONIZER2_RUN_STATE);
            FDCTraceSvid.DI_Ionizer2_Alarm                      = Convert.ToInt32(DioStates.D309_DI_IONIZER2_ALARM);
            FDCTraceSvid.DI_LoadPort_Left_N2_Out                = Convert.ToInt32(DioStates.D310_LoadPort_Left_N2_Out);
            FDCTraceSvid.DI_LoadPort_Right_N2_Out               = Convert.ToInt32(DioStates.D311_LoadPort_Right_N2_Out);
            FDCTraceSvid.DI_CDA_Flow_Alarm                      = Convert.ToInt32(DioStates.D400_DI_CDA_Flow_Alarm);
            FDCTraceSvid.DI_Vacuum_Flow_Alarm                   = Convert.ToInt32(DioStates.D401_DI_Vacuum_Flow_Alarm);
            FDCTraceSvid.DI_N2_Flow_Alarm                       = Convert.ToInt32(DioStates.D402_DI_N2_Flow_Alarm);
            FDCTraceSvid.DI_Door1_Open_SW                       = Convert.ToInt32(DioStates.D403_DI_Door1_Open_SW);
            FDCTraceSvid.DI_Door2_Open_SW                       = Convert.ToInt32(DioStates.D404_DI_Door2_Open_SW);
            FDCTraceSvid.DI_Door3_Open_SW                       = Convert.ToInt32(DioStates.D405_DI_Door3_Open_SW);
            FDCTraceSvid.DI_MLC_Chamber_Wafer_In                = Convert.ToInt32(DioStates.D409_DI_MLC_Chamber_Wafer_In);
            FDCTraceSvid.DI_MLC_Chamber_Cap_Up                  = Convert.ToInt32(DioStates.D410_DI_MLC_Chamber_Cap_Up);
            FDCTraceSvid.DI_MLC_Chamber_Cap_Down                = Convert.ToInt32(DioStates.D411_DI_MLC_Chamber_Cap_Down);
            FDCTraceSvid.DI_Peltier_1_Fan_Alarm                 = Convert.ToInt32(DioStates.D500_DI_Peltier_1_Fan_Alarm);
            FDCTraceSvid.DI_Peltier_2_Fan_Alarm                 = Convert.ToInt32(DioStates.D501_DI_Peltier_2_Fan_Alarm);
            FDCTraceSvid.DI_Peltier_3_Fan_Alarm                 = Convert.ToInt32(DioStates.D502_DI_Peltier_3_Fan_Alarm);
            FDCTraceSvid.DI_Peltier_4_Fan_Alarm                 = Convert.ToInt32(DioStates.D503_DI_Peltier_4_Fan_Alarm);
            FDCTraceSvid.DI_Peltier_5_Fan_Alarm                 = Convert.ToInt32(DioStates.D504_DI_Peltier_5_Fan_Alarm);
            FDCTraceSvid.DI_Peltier_6_Fan_Alarm                 = Convert.ToInt32(DioStates.D505_DI_Peltier_6_Fan_Alarm);
            FDCTraceSvid.DI_Peltier_7_Fan_Alarm                 = Convert.ToInt32(DioStates.D506_DI_Peltier_7_Fan_Alarm);
            FDCTraceSvid.DI_Peltier_8_Fan_Alarm                 = Convert.ToInt32(DioStates.D507_DI_Peltier_8_Fan_Alarm);
            FDCTraceSvid.DI_Peltier_9_Fan_Alarm                 = Convert.ToInt32(DioStates.D508_DI_Peltier_9_Fan_Alarm);
            FDCTraceSvid.DI_Peltier_10_Fan_Alarm                = Convert.ToInt32(DioStates.D509_DI_Peltier_10_Fan_Alarm);
            FDCTraceSvid.DI_Peltier_11_Fan_Alarm                = Convert.ToInt32(DioStates.D510_DI_Peltier_11_Fan_Alarm);
            FDCTraceSvid.DI_Peltier_12_Fan_Alarm                = Convert.ToInt32(DioStates.D511_DI_Peltier_12_Fan_Alarm);
            FDCTraceSvid.DO_Main_N2_Sol_On                      = Convert.ToInt32(DioStates.D1102_DO_Main_N2_Sol_On);
            FDCTraceSvid.DO_Door_Lock_Open                      = Convert.ToInt32(DioStates.D1104_DO_Door_Lock_Open);
            FDCTraceSvid.DO_Chamber_Fan_On                      = Convert.ToInt32(DioStates.D1105_DO_Chamber_Fan_On);
            FDCTraceSvid.DO_Reset_SW_Lamp                       = Convert.ToInt32(DioStates.D1109_DO_Reset_SW_Lamp);
            FDCTraceSvid.DO_Tower_Lamp_Red                      = Convert.ToInt32(DioStates.D1110_DO_Tower_Lamp_Red);
            FDCTraceSvid.DO_Tower_Lamp_Yellow                   = Convert.ToInt32(DioStates.D1111_DO_Tower_Lamp_Yellow);
            FDCTraceSvid.DO_Tower_Lamp_Green                    = Convert.ToInt32(DioStates.D1114_DO_Tower_Lamp_Green);
            FDCTraceSvid.DO_Tower_Lamp_Blue                     = Convert.ToInt32(DioStates.D1115_DO_Tower_Lamp_BLUE);
            FDCTraceSvid.DO_Tower_Lamp_Buzzer                   = Convert.ToInt32(DioStates.D1116_DO_Tower_Lamp_Buzzer);
            FDCTraceSvid.DO_PIO1_Mode_Signal                    = Convert.ToInt32(DioStates.D1200_DO_PIO1_Mode_Signal);
            FDCTraceSvid.DO_PIO1_Select_Signal                  = Convert.ToInt32(DioStates.D1201_DO_PIO1_Select_Signal);
            FDCTraceSvid.DO_PIO1_Go_Signal                      = Convert.ToInt32(DioStates.D1202_DO_PIO1_Go_Signal);
            FDCTraceSvid.DO_PIO2_Mode_Signal                    = Convert.ToInt32(DioStates.D1203_DO_PIO2_Mode_Signal);
            FDCTraceSvid.DO_PIO2_Select_Signal                  = Convert.ToInt32(DioStates.D1204_DO_PIO2_Select_Signal);
            FDCTraceSvid.DO_PIO2_Go_Signal                      = Convert.ToInt32(DioStates.D1205_DO_PIO2_Go_Signal);
            FDCTraceSvid.DO_Peltier_1_MC_ON                     = Convert.ToInt32(DioStates.D1206_DO_Peltier_1_MC_ON);
            FDCTraceSvid.DO_Peltier_2_MC_ON                     = Convert.ToInt32(DioStates.D1207_DO_Peltier_2_MC_ON);
            FDCTraceSvid.DO_WBS1_Chamber_Wafer_Vacuum           = Convert.ToInt32(DioStates.D1301_DO_WBS1_Chamber_Wafer_Vacuum);
            FDCTraceSvid.DO_WBS2_Chamber_Wafer_Vacuum           = Convert.ToInt32(DioStates.D1302_DO_WBS2_Chamber_Wafer_Vacuum);
            FDCTraceSvid.DO_Ionizer_On_Off_Sol                  = Convert.ToInt32(DioStates.D1303_DO_IONIZER_SOL_ON);
            FDCTraceSvid.DO_Ionizer_Power                       = Convert.ToInt32(DioStates.D1304_DO_IONIZER_POWER);
            FDCTraceSvid.DO_Ionizer1_Remote                     = Convert.ToInt32(DioStates.D1305_DO_IONIZER1_REMOTE);
            FDCTraceSvid.DO_Ionizer2_Remote                     = Convert.ToInt32(DioStates.D1306_DO_IONIZER2_REMOTE);
            FDCTraceSvid.DO_PIO1_L_REQ                          = Convert.ToInt32(DioStates.D1400_DO_PIO1_L_REQ);
            FDCTraceSvid.DO_PIO1_U_REQ                          = Convert.ToInt32(DioStates.D1401_DO_PIO1_U_REQ);
            FDCTraceSvid.DO_PIO1_VA                             = Convert.ToInt32(DioStates.D1402_DO_PIO1_VA);
            FDCTraceSvid.DO_PIO1_Ready                          = Convert.ToInt32(DioStates.D1403_DO_PIO1_Ready);
            FDCTraceSvid.DO_PIO1_VS_0                           = Convert.ToInt32(DioStates.D1404_DO_PIO1_VS_0);
            FDCTraceSvid.DO_PIO1_VS_1                           = Convert.ToInt32(DioStates.D1405_DO_PIO1_VS_1);
            FDCTraceSvid.DO_PIO1_HO_Avaiable                    = Convert.ToInt32(DioStates.D1406_DO_PIO1_HO_Avaiable);
            FDCTraceSvid.DO_PIO1_ES                             = Convert.ToInt32(DioStates.D1407_DO_PIO1_ES);
            FDCTraceSvid.DO_PIO2_L_REQ                          = Convert.ToInt32(DioStates.D1408_DO_PIO2_L_REQ);
            FDCTraceSvid.DO_PIO2_U_REQ                          = Convert.ToInt32(DioStates.D1409_DO_PIO2_U_REQ);
            FDCTraceSvid.DO_PIO2_VA                             = Convert.ToInt32(DioStates.D1410_DO_PIO2_VA);
            FDCTraceSvid.DO_PIO2_Ready                          = Convert.ToInt32(DioStates.D1411_DO_PIO2_Ready);
            FDCTraceSvid.DO_PIO2_VS_0                           = Convert.ToInt32(DioStates.D1412_DO_PIO2_VS_0);
            FDCTraceSvid.DO_PIO2_VS_1                           = Convert.ToInt32(DioStates.D1413_DO_PIO2_VS_1);
            FDCTraceSvid.DO_PIO2_HO_Avaiable                    = Convert.ToInt32(DioStates.D1414_DO_PIO2_HO_Avaiable);
            FDCTraceSvid.DO_PIO2_ES                             = Convert.ToInt32(DioStates.D1415_DO_PIO2_ES);

            Gem.FDCUpdateSVID(FDCTraceSvid);
        }

        public void UpdateECID()
        {
            List<ECID_DATA> ECIDList = new List<ECID_DATA>();

            var configMachine = _procMain.ProcSetup.GetMachineConfig();
            var setupComPort = _procMain.ProcSetup.GetModelComPortsConfigs();
            var setupEthernet = _procMain.ProcSetup.GetModelEthernetConfigs();
            ECID_DATA ECIDData = new ECID_DATA();

            ////////////////////////////////////////////////////////////////////////////////////////////////
            //version
            ECIDData.ECID_No = 12000; ECIDData.Value = WinFormUtils.GetProgramVer(); ECIDList.Add(ECIDData);

            ////////////////////////////////////////////////////////////////////////////////////////////////
            //Setup_Connect
            //Comport
            ECIDData.ECID_No = 12101; ECIDData.Value = setupComPort[(int)COM_DEVICE_ID.LOADPORT_LEFT].ComPortName; ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12102; ECIDData.Value = setupComPort[(int)COM_DEVICE_ID.LOADPORT_LEFT].ComBaudRate.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12103; ECIDData.Value = setupComPort[(int)COM_DEVICE_ID.LOADPORT_RIGHT].ComPortName; ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12104; ECIDData.Value = setupComPort[(int)COM_DEVICE_ID.LOADPORT_RIGHT].ComBaudRate.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12105; ECIDData.Value = setupComPort[(int)COM_DEVICE_ID.LOADCELL].ComPortName; ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12106; ECIDData.Value = setupComPort[(int)COM_DEVICE_ID.LOADCELL].ComBaudRate.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12107; ECIDData.Value = setupComPort[(int)COM_DEVICE_ID.FFU].ComPortName; ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12108; ECIDData.Value = setupComPort[(int)COM_DEVICE_ID.FFU].ComBaudRate.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12109; ECIDData.Value = setupComPort[(int)COM_DEVICE_ID.WBS1_TEMPERATURE].ComPortName; ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12110; ECIDData.Value = setupComPort[(int)COM_DEVICE_ID.WBS1_TEMPERATURE].ComBaudRate.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12111; ECIDData.Value = setupComPort[(int)COM_DEVICE_ID.WBS1_PELTIER_1].ComPortName; ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12112; ECIDData.Value = setupComPort[(int)COM_DEVICE_ID.WBS1_PELTIER_1].ComBaudRate.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12113; ECIDData.Value = setupComPort[(int)COM_DEVICE_ID.WBS1_PELTIER_2].ComPortName; ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12114; ECIDData.Value = setupComPort[(int)COM_DEVICE_ID.WBS1_PELTIER_2].ComBaudRate.ToString(); ECIDList.Add(ECIDData);

            //Ethernet
            ECIDData.ECID_No = 12115; ECIDData.Value = setupEthernet[(int)ETHERNET.ROBOT_ARM].IpAddress; ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12116; ECIDData.Value = setupEthernet[(int)ETHERNET.ROBOT_ARM].PortNo.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12117; ECIDData.Value = setupEthernet[(int)ETHERNET.RFID].IpAddress; ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12118; ECIDData.Value = setupEthernet[(int)ETHERNET.RFID].PortNo.ToString(); ECIDList.Add(ECIDData);

            //N2용
            ECIDData.ECID_No = 12119; ECIDData.Value = setupComPort[(int)COM_DEVICE_ID.O2_SENSOR].ComPortName; ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12120; ECIDData.Value = setupComPort[(int)COM_DEVICE_ID.O2_SENSOR].ComBaudRate.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12121; ECIDData.Value = setupComPort[(int)COM_DEVICE_ID.LPM_N2_LEFT_FRONT].ComPortName; ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12122; ECIDData.Value = setupComPort[(int)COM_DEVICE_ID.LPM_N2_LEFT_FRONT].ComBaudRate.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12123; ECIDData.Value = setupComPort[(int)COM_DEVICE_ID.LPM_N2_LEFT_REAR].ComPortName; ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12124; ECIDData.Value = setupComPort[(int)COM_DEVICE_ID.LPM_N2_LEFT_REAR].ComBaudRate.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12125; ECIDData.Value = setupComPort[(int)COM_DEVICE_ID.LPM_N2_RIGHT_FRONT].ComPortName; ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12126; ECIDData.Value = setupComPort[(int)COM_DEVICE_ID.LPM_N2_RIGHT_FRONT].ComBaudRate.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12127; ECIDData.Value = setupComPort[(int)COM_DEVICE_ID.LPM_N2_RIGHT_REAR].ComPortName; ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12128; ECIDData.Value = setupComPort[(int)COM_DEVICE_ID.LPM_N2_RIGHT_REAR].ComBaudRate.ToString(); ECIDList.Add(ECIDData);

            ////////////////////////////////////////////////////////////////////////////////////////////////
            //Setup Motion pos
            ECIDData.ECID_No = 12141; ECIDData.Value = configMachine.MotionMlcCapOpenPos.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12142; ECIDData.Value = configMachine.MotionMlcCapOpenSpeed.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12143; ECIDData.Value = configMachine.MotionMlcCapOpenAcc.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12144; ECIDData.Value = configMachine.MotionMlcCapOpenDec.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12145; ECIDData.Value = configMachine.MotionMlcCapOpenTimeout.ToString(); ECIDList.Add(ECIDData);

            ECIDData.ECID_No = 12146; ECIDData.Value = configMachine.MotionMlcCapClosePos.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12147; ECIDData.Value = configMachine.MotionMlcCapCloseSpeed.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12148; ECIDData.Value = configMachine.MotionMlcCapCloseAcc.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12149; ECIDData.Value = configMachine.MotionMlcCapCloseDec.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12150; ECIDData.Value = configMachine.MotionMlcCapCloseTimeout.ToString(); ECIDList.Add(ECIDData);

            ECIDData.ECID_No = 12151; ECIDData.Value = configMachine.MotionMlcCenteringCloseX1Pos.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12152; ECIDData.Value = configMachine.MotionMlcCenteringCloseX1Speed.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12153; ECIDData.Value = configMachine.MotionMlcCenteringCloseX1Acc.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12154; ECIDData.Value = configMachine.MotionMlcCenteringCloseX1Dec.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12155; ECIDData.Value = configMachine.MotionMlcCenteringCloseX1Timeout.ToString(); ECIDList.Add(ECIDData);

            ECIDData.ECID_No = 12156; ECIDData.Value = configMachine.MotionMlcCenteringOpenX1Pos.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12157; ECIDData.Value = configMachine.MotionMlcCenteringOpenX1Speed.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12158; ECIDData.Value = configMachine.MotionMlcCenteringOpenX1Acc.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12159; ECIDData.Value = configMachine.MotionMlcCenteringOpenX1Dec.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12160; ECIDData.Value = configMachine.MotionMlcCenteringOpenX1Timeout.ToString(); ECIDList.Add(ECIDData);

            ECIDData.ECID_No = 12161; ECIDData.Value = configMachine.MotionMlcCenteringCloseX2Pos.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12162; ECIDData.Value = configMachine.MotionMlcCenteringCloseX2Speed.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12163; ECIDData.Value = configMachine.MotionMlcCenteringCloseX2Acc.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12164; ECIDData.Value = configMachine.MotionMlcCenteringCloseX2Dec.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12165; ECIDData.Value = configMachine.MotionMlcCenteringCloseX2Timeout.ToString(); ECIDList.Add(ECIDData);

            ECIDData.ECID_No = 12166; ECIDData.Value = configMachine.MotionMlcCenteringOpenX2Pos.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12167; ECIDData.Value = configMachine.MotionMlcCenteringOpenX2Speed.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12168; ECIDData.Value = configMachine.MotionMlcCenteringOpenX2Acc.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12169; ECIDData.Value = configMachine.MotionMlcCenteringOpenX2Dec.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12170; ECIDData.Value = configMachine.MotionMlcCenteringOpenX2Timeout.ToString(); ECIDList.Add(ECIDData);

            ////////////////////////////////////////////////////////////////////////////////////////////////
            //Setup Setting
            ECIDData.ECID_No = 12171; ECIDData.Value = configMachine.MoveSpeed.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12172; ECIDData.Value = configMachine.AwcSpeed.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12173; ECIDData.Value = configMachine.OhtTp1Timeout.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12174; ECIDData.Value = configMachine.OhtTp2Timeout.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12175; ECIDData.Value = configMachine.OhtTp3Timeout.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12176; ECIDData.Value = configMachine.OhtTp4Timeout.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12177; ECIDData.Value = configMachine.DataDeleteCycle.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12178; ECIDData.Value = configMachine.CheckWaferDeleteCycle.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12179; ECIDData.Value = configMachine.LogDeleteCycle.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12180; ECIDData.Value = configMachine.DataViewSpaceMass.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12181; ECIDData.Value = configMachine.DataViewSpacePressure.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12182; ECIDData.Value = configMachine.DataViewSpaceTemp.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12183; ECIDData.Value = configMachine.DataViewSpaceHumidity.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12184; ECIDData.Value = configMachine.CalTimeOut.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12185; ECIDData.Value = configMachine.CalRetry.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12186; ECIDData.Value = configMachine.CalStableTime.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12187; ECIDData.Value = configMachine.CalWaitTime.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12188; ECIDData.Value = configMachine.ZeroTimeOut.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12189; ECIDData.Value = configMachine.ZeroRetry.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12190; ECIDData.Value = configMachine.ZeroStableTime.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12191; ECIDData.Value = configMachine.ZeroWaitTime.ToString(); ECIDList.Add(ECIDData);

            //N2용
            ECIDData.ECID_No = 12192; if (setupComPort[(int)COM_DEVICE_ID.O2_SENSOR].ComPortName != null)
                ECIDData.Value = configMachine.N2RemoteMode.ToString();
            else
                ECIDData.Value = null; ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12193; if (setupComPort[(int)COM_DEVICE_ID.O2_SENSOR].ComPortName != null)
                ECIDData.Value = configMachine.N2SensorMode.ToString();
            else
                ECIDData.Value = null; ECIDList.Add(ECIDData);

            ECIDData.ECID_No = 12194; ECIDData.Value = Convert.ToInt32(configMachine.Wbs1Use).ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12195; ECIDData.Value = Convert.ToInt32(configMachine.Wbs1InWaferUse).ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12196; ECIDData.Value = Convert.ToInt32(configMachine.MscInWaferUse).ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12197; ECIDData.Value = Convert.ToInt32(configMachine.Wbs2Use).ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12198; ECIDData.Value = Convert.ToInt32(configMachine.Wbs2InWaferUse).ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12199; ECIDData.Value = Convert.ToInt32(configMachine.MlcInWaferUse).ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12200; ECIDData.Value = Convert.ToInt32(configMachine.UnloadMappingUse).ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12201; ECIDData.Value = Convert.ToInt32(configMachine.LoadPortUse).ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12202; ECIDData.Value = Convert.ToInt32(configMachine.WaitNextFoup).ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12203; ECIDData.Value = configMachine.FfuPressure.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12204; ECIDData.Value = configMachine.MassOffset.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12205; ECIDData.Value = Convert.ToInt32(configMachine.MeasureBase).ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12206; ECIDData.Value = configMachine.ArmUse.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12207; ECIDData.Value = Convert.ToInt32(configMachine.IonUse).ToString(); ECIDList.Add(ECIDData);

            //N2용
            ECIDData.ECID_No = 12208; if (setupComPort[(int)COM_DEVICE_ID.O2_SENSOR].ComPortName != null)
                ECIDData.Value = configMachine.O2LowLimit.ToString();
            else
                ECIDData.Value = null; ECIDList.Add(ECIDData);

            ECIDData.ECID_No = 12209; ECIDData.Value = Convert.ToInt32(configMachine.MeasureRetryUse).ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12210; ECIDData.Value = configMachine.MeasureRetryCount.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12211; ECIDData.Value = Convert.ToInt32(configMachine.MapErrorUse).ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12212; ECIDData.Value = configMachine.CheckWaferCycle.Hour.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12213; ECIDData.Value = configMachine.CheckWaferCycle.Minute.ToString(); ECIDList.Add(ECIDData);
            //ECIDData.ECID_No = 12212; ECIDData.Value = configMachine.CheckWaferMass.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12214; ECIDData.Value = configMachine.LimitLSL.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12215; ECIDData.Value = configMachine.LimitUSL.ToString(); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12216; ECIDData.Value = configMachine.RobotTimeOut.ToString(); ECIDList.Add(ECIDData);

            ////////////////////////////////////////////////////////////////////////////////////////////////
            //Service Para
            // Axis-MLC_Z
            ECIDData.ECID_No = 12311; ECIDData.Value = Motion.m_MotionParam[0].fCommandUnit.ToString("F4"); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12312; ECIDData.Value = Motion.m_MotionParam[0].fPositionSpeed.ToString("F3"); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12313; ECIDData.Value = Motion.m_MotionParam[0].fJogSpeed.ToString("F3"); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12314; ECIDData.Value = Motion.m_MotionParam[0].fHomeSpeed.ToString("F3"); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12315; ECIDData.Value = Motion.m_MotionParam[0].fHomeOffset.ToString("F3"); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12316; ECIDData.Value = Motion.m_MotionParam[0].fPositiveLimit.ToString("F3"); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12317; ECIDData.Value = Motion.m_MotionParam[0].fNegativeLimit.ToString("F3"); ECIDList.Add(ECIDData);

            // Axis-MLC_C1
            ECIDData.ECID_No = 12321; ECIDData.Value = Motion.m_MotionParam[1].fCommandUnit.ToString("F4"); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12322; ECIDData.Value = Motion.m_MotionParam[1].fPositionSpeed.ToString("F3"); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12323; ECIDData.Value = Motion.m_MotionParam[1].fJogSpeed.ToString("F3"); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12324; ECIDData.Value = Motion.m_MotionParam[1].fHomeSpeed.ToString("F3"); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12325; ECIDData.Value = Motion.m_MotionParam[1].fHomeOffset.ToString("F3"); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12326; ECIDData.Value = Motion.m_MotionParam[1].fPositiveLimit.ToString("F3"); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12327; ECIDData.Value = Motion.m_MotionParam[1].fNegativeLimit.ToString("F3"); ECIDList.Add(ECIDData);

            // Axis-MLC_C2
            ECIDData.ECID_No = 12331; ECIDData.Value = Motion.m_MotionParam[2].fCommandUnit.ToString("F4"); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12332; ECIDData.Value = Motion.m_MotionParam[2].fPositionSpeed.ToString("F3"); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12333; ECIDData.Value = Motion.m_MotionParam[2].fJogSpeed.ToString("F3"); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12334; ECIDData.Value = Motion.m_MotionParam[2].fHomeSpeed.ToString("F3"); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12335; ECIDData.Value = Motion.m_MotionParam[2].fHomeOffset.ToString("F3"); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12336; ECIDData.Value = Motion.m_MotionParam[2].fPositiveLimit.ToString("F3"); ECIDList.Add(ECIDData);
            ECIDData.ECID_No = 12337; ECIDData.Value = Motion.m_MotionParam[2].fNegativeLimit.ToString("F3"); ECIDList.Add(ECIDData);

            Gem.GEMSetECVChanged(ECIDList);
        }

        public void UpdateModuleStatesFromDevices(DEVICE_MODULE_ID devID)
        {
            var sRet = string.Empty;

            if (_procMain.ProcJobs.bDryRun) return;

            switch (devID)
            {
                case DEVICE_MODULE_ID.LOADPORT_LEFT:
                    if (_isSendStartLpmLeft) break;

                    _isStatusStartLpmLeft = true;
                    sRet = LoadPortLeft.CmdGetState(LOADPORT_ID.LEFT, 2000, true);
                    sRet = LoadPortLeft.CmdGetN2State(LOADPORT_ID.LEFT, 2000, true);
                    _isStatusStartLpmLeft = false;
                    break;

                case DEVICE_MODULE_ID.LOADPORT_RIGHT:
                    if (_isSendStartLpmRight) break;

                    _isStatusStartLpmRight = true;
                    sRet = LoadPortRight.CmdGetState(LOADPORT_ID.RIGHT, 2000, true);
                    sRet = LoadPortRight.CmdGetN2State(LOADPORT_ID.RIGHT, 2000, true);
                    _isStatusStartLpmRight = false;
                    break;
            }
        }
        #endregion  </Thread Check Status of modules>

        #region <Open devices>
        public string OpenDeviceModules()
        {
            var machineConfig = _procMain.ProcSetup.GetMachineConfig();

            if (_procMain.ProcJobs.bDryRun) return string.Empty;

            if (!OpenLoadPort())
                return ErrorDescription;

            if (!OpenRobotArm())
                return ErrorDescription;

            if (Motion.OpenController() != 0)
                return "Motion Open Error.";

            if (DioMapCtrl.OpenDevice())
            {
                //All off lamp
                //DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BLUE, AXT_BOOLEAN.FALSE);
                //DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_GREEN, AXT_BOOLEAN.FALSE);
                //DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_YELLOW, AXT_BOOLEAN.TRUE);
                DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_RED, AXT_BOOLEAN.FALSE);
                DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BUZZER, AXT_BOOLEAN.FALSE);

                DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_1.DO_MAIN_AIR_SOL_ON, AXT_BOOLEAN.TRUE);
                DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_1.DO_MAIN_VACUUM_SOL_ON, AXT_BOOLEAN.TRUE);
                DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_1.DO_MAIN_N2_SOL_ON, AXT_BOOLEAN.TRUE);
                DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_1.DO_CHAMBER_FAN_ON, AXT_BOOLEAN.TRUE);

                DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_3.DO_IONIZER_POWER, AXT_BOOLEAN.TRUE);
            }
            else
                return DioMapCtrl.ErrorDescription;

            if (!OpenLoadcell())
                return ErrorDescription;

            //if (!OpenNiSensor())
            //    return ErrorDescription;

            if (!OpenFfu())
                return ErrorDescription;

            if (machineConfig.Wbs1Use)
            {
                if (!OpenWbs1Temperature())
                    return ErrorDescription;

                for (int i = 0; i < nWbs1PeltierCnt; i++)
                {
                    if (!OpenWbs1Peltier(i))
                        return ErrorDescription;
                }
            }

            if (!OpenLpmN2LeftFront())
                return ErrorDescription;

            if (!OpenLpmN2LeftRear())
                return ErrorDescription;

            if (!OpenLpmN2RightFront())
                return ErrorDescription;

            if (!OpenLpmN2RightRear())
                return ErrorDescription;

            if (!OpenO2Sensor())
                return ErrorDescription;

            if (Rfid.ConnectDevice() != true)
                return "Rfid Open Error.";

            return string.Empty;
        }

        public void CloseDevices()
        {
            //set exit thread flag
            _isIOCheckStop = true;
            Thread.Sleep(500);

            if (runInitializing) runInitializing = false;

            AutoJobThreadStop();

            LoadPortLeft?.Close();
            LoadPortRight?.Close();
            RobotArm?.CloseDevice();
            Motion?.Close();
            Loadcell?.Close();
            //NiDigital?.Close();
            Ffu?.Close();

            Wbs1Temperature?.Close();

            for (int i = 0; i < nWbs1PeltierCnt; i++)
                Wbs1Peltier[i]?.Close();

            LpmN2LeftFront?.Close();
            LpmN2LeftRear?.Close();
            LpmN2RightFront?.Close();
            LpmN2RightRear?.Close();
            O2Sensor?.Close();

            Rfid?.CloseDevice();
            
            DioMapCtrl?.Close();

            Gem?.GEMClose();

            DataBase.Close();
        }

        private bool OpenLoadPort()
        {
            bool retVal = true;
            var machineConfig = _procMain.ProcSetup.GetMachineConfig();

            try
            {
                //load config
                string err;

                if(machineConfig.LoadPortUse != LPM_USE_MODE.LPM_RIGHT)
                {
                    LoadPortLeft.Open(LOADPORT_ID.LEFT, out err, false);
                    retVal = LoadPortLeft.IsDeviceOpened;
                    //check disconnect
                    if (!retVal)
                    {
                        IsError = true;
                        ErrorDescription += err;
                        return false;
                    }
                }

                if (machineConfig.LoadPortUse != LPM_USE_MODE.LPM_LEFT)
                {
                    LoadPortRight.Open(LOADPORT_ID.RIGHT, out err, false);
                    retVal = LoadPortRight.IsDeviceOpened;
                    //check disconnect
                    if (!retVal)
                    {
                        IsError = true;
                        ErrorDescription += err;
                        return false;
                    }
                }
            }
            catch
            {
                IsError = true;
                ErrorDescription = "Open LoadPort Error.";
                return retVal;
            }
            return retVal;
        }

        private bool OpenRobotArm()
        {
            var configMachine = _procMain.ProcSetup.GetMachineConfig();
            bool retVal = false;

            try
            {
                RobotArm.ConnectDevice();

                Thread.Sleep(1000);

                retVal = RobotArm.IsDeviceOpened;
                if (!retVal)
                {
                    IsError = true;
                    //ErrorDescription = "Arm의 제어 Port를 열수 없습니다.";
                    ErrorDescription = " Can not open the Comport of the arm.";
                }
                else
                    retVal = true;
            }
            catch
            {
                IsError = true;
                ErrorDescription = "Open RobotArm Error.";
                return retVal;
            }
            return retVal;
        }

        private bool OpenLoadcell()
        {
            bool retVal = false;

            try
            {
                Loadcell.Open();

                retVal = Loadcell.IsOpen;
                if (!retVal)
                {
                    IsError = true;
                    ErrorDescription = " Can not open the Comport of the Loadcell.";
                }
                else
                    retVal = true;
            }
            catch
            {
                IsError = true;
                ErrorDescription = "Open Loadcell Error.";
                return retVal;
            }
            return retVal;
        }
        
        private bool OpenNiSensor()
        {
            bool retVal = false;

            try
            {
                string[] names = new string[3];
                names[0] = "cDAQ9189-1F73C10Mod2/ai0";
                names[1] = "cDAQ9189-1F73C10Mod3/ai0";
                names[2] = "cDAQ9189-1F73C10Mod3/ai2";
                //names[3] = "cDAQ9189-1F73C10Mod4/ai0";
                //names[4] = "cDAQ9189-1F73C10Mod4/ai1";

                NiDigital.SensorReadStart(10000, 1000, NationalInstruments.DAQmx.AITerminalConfiguration.Rse, names);

                retVal = NiDigital.IsDeviceOpened;
                if (!retVal)
                {
                    IsError = true;
                    ErrorDescription = " Can not open the Comport of the Ni Sensor.";
                }
                else
                    retVal = true;
            }
            catch
            {
                IsError = true;
                ErrorDescription = "Open NiSensor Error.";
                return retVal;
            }
            return retVal;
        }

        private bool OpenFfu()
        {
            bool retVal = false;

            try
            {
                Ffu.Open();

                retVal = Ffu.IsDeviceOpened;
                if (!retVal)
                {
                    IsError = true;
                    ErrorDescription = " Can not open the Comport of the FFU.";
                }
                else
                    retVal = true;
            }
            catch
            {
                IsError = true;
                ErrorDescription = "Open Ffu Error.";
                return retVal;
            }
            return retVal;
        }

        private bool OpenWbs1Temperature()
        {
            bool retVal = false;

            try
            {
                Wbs1Temperature.Open();

                retVal = Wbs1Temperature.IsDeviceOpened;
                if (!retVal)
                {
                    IsError = true;
                    ErrorDescription = " Can not open the Comport of the Wbs1Temperature.";
                }
                else
                    retVal = true;
            }
            catch
            {
                IsError = true;
                ErrorDescription = "Open Wbs1Temperature Error.";
                return retVal;
            }
            return retVal;
        }

        private bool OpenWbs1Peltier(int nNum)
        {
            bool retVal = false;

            try
            {
                Wbs1Peltier[nNum].Open(nNum);

                retVal = Wbs1Peltier[nNum].IsDeviceOpened;
                if (!retVal)
                {
                    IsError = true;
                    ErrorDescription = " Can not open the Comport of the Wbs1 Peltier.";
                }
                else
                    retVal = true;
            }
            catch
            {
                IsError = true;
                ErrorDescription = "Open Wbs1 Peltier Error.";
                return retVal;
            }
            return retVal;
        }

        private bool OpenLpmN2LeftFront()
        {
            bool retVal = false;

            try
            {
                LpmN2LeftFront.Open(DEVICE_MODULE_ID.LPM_N2_LEFT_FRONT);

                retVal = LpmN2LeftFront.IsDeviceOpened;
                if (!retVal)
                {
                    IsError = true;
                    ErrorDescription = " Can not open the Comport of the Lpm N2 Left Front.";
                }
                else
                    retVal = true;
            }
            catch
            {
                IsError = true;
                ErrorDescription = "Open Lpm N2 Left Front Error.";
                return retVal;
            }
            return retVal;
        }

        private bool OpenLpmN2LeftRear()
        {
            bool retVal = false;

            try
            {
                LpmN2LeftRear.Open(DEVICE_MODULE_ID.LPM_N2_LEFT_REAR);

                retVal = LpmN2LeftRear.IsDeviceOpened;
                if (!retVal)
                {
                    IsError = true;
                    ErrorDescription = " Can not open the Comport of the Lpm N2 Left Rear.";
                }
                else
                    retVal = true;
            }
            catch
            {
                IsError = true;
                ErrorDescription = "Open Lpm N2 Left Rear Error.";
                return retVal;
            }
            return retVal;
        }

        private bool OpenLpmN2RightFront()
        {
            bool retVal = false;

            try
            {
                LpmN2RightFront.Open(DEVICE_MODULE_ID.LPM_N2_RIGHT_FRONT);

                retVal = LpmN2RightFront.IsDeviceOpened;
                if (!retVal)
                {
                    IsError = true;
                    ErrorDescription = " Can not open the Comport of the Lpm N2 Right Front.";
                }
                else
                    retVal = true;
            }
            catch
            {
                IsError = true;
                ErrorDescription = "Open Lpm N2 Right Front Error.";
                return retVal;
            }
            return retVal;
        }

        private bool OpenLpmN2RightRear()
        {
            bool retVal = false;

            try
            {
                LpmN2RightRear.Open(DEVICE_MODULE_ID.LPM_N2_RIGHT_REAR);

                retVal = LpmN2RightRear.IsDeviceOpened;
                if (!retVal)
                {
                    IsError = true;
                    ErrorDescription = " Can not open the Comport of the Lpm N2 Right Rear.";
                }
                else
                    retVal = true;
            }
            catch
            {
                IsError = true;
                ErrorDescription = "Open Lpm N2 Right Rear Error.";
                return retVal;
            }
            return retVal;
        }

        private bool OpenO2Sensor()
        {
            bool retVal = false;

            try
            {
                O2Sensor.Open();

                retVal = O2Sensor.IsDeviceOpened;
                if (!retVal)
                {
                    IsError = true;
                    ErrorDescription = " Can not open the Comport of the O2 Sensor.";
                }
                else
                    retVal = true;
            }
            catch
            {
                IsError = true;
                ErrorDescription = "Open O2 Sensor Error.";
                return retVal;
            }
            return retVal;
        }
        #endregion </Open devices>

        #region <Init Process and Machine>

        #region <Reset Devices>
        public bool ResetIO()
        {
            if (!DioMapCtrl.IsDeviceOpened)
            {
                IsError = true;
                ErrorDescription = DioMapCtrl.ErrorDescription;
                return false;
            }
            else
            {
                //All off
                //DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BLUE, AXT_BOOLEAN.FALSE);
                //DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_GREEN, AXT_BOOLEAN.FALSE);
                //DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_YELLOW, AXT_BOOLEAN.TRUE);
                DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_RED, AXT_BOOLEAN.FALSE);
                DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BUZZER, AXT_BOOLEAN.FALSE);
                return true;
            }
        }

        private void ResetLoadPort(LOADPORT_ID loadportId)
        {
            var deviceLP = DEVICE_MODULE_ID.LOADPORT_LEFT;

            CHirataLoadPort loadportCtrl = null;

            if (loadportId == LOADPORT_ID.LEFT)
            {
                deviceLP = DEVICE_MODULE_ID.LOADPORT_LEFT;
                loadportCtrl = LoadPortLeft;
            }
            else if (loadportId == LOADPORT_ID.RIGHT)
            {
                deviceLP = DEVICE_MODULE_ID.LOADPORT_RIGHT;
                loadportCtrl = LoadPortRight;
            }

            if (!CheckOpenedADevice(deviceLP))
                return;

            loadportCtrl.ErrMsg = string.Empty;

            var sRet = loadportCtrl.CmdReset(loadportId, 5000, true);
            if (sRet != string.Empty)
            {
                _isError = true;
                ErrorDescription = sRet;
            }
            else
            {
                SetCurrPosLpm(loadportId, LOADPORT_POS_STATES.NONE);
                SetCurrN2Lpm(loadportId, LOADPORT_N2_STATES.NONE);
            }
        }

        private bool ResetLoadPorts()
        {
            string sRet;
            var machineConfig = _procMain.ProcSetup.GetMachineConfig();

            if (machineConfig.LoadPortUse != LPM_USE_MODE.LPM_RIGHT)
            {
                if (!CheckOpenedADevice(DEVICE_MODULE_ID.LOADPORT_LEFT))
                    return false;
            }

            if (machineConfig.LoadPortUse != LPM_USE_MODE.ALL)
            {
                if (!CheckOpenedADevice(DEVICE_MODULE_ID.LOADPORT_RIGHT))
                    return false;
            }

            //Wait old command
            if (machineConfig.LoadPortUse != LPM_USE_MODE.LPM_LEFT)
            {
                LoadPortRight.ErrMsg = string.Empty;

                //send command
                Thread.Sleep(100);
                sRet = LoadPortRight.CmdReset(LOADPORT_ID.LEFT, 10000, true);
                if (sRet != string.Empty)
                {
                    ErrorDescription = sRet;
                    return false;
                }
                else
                    _currPosLpm[(int)LOADPORT_ID.RIGHT] = LOADPORT_POS_STATES.NONE;
            }

            if (machineConfig.LoadPortUse != LPM_USE_MODE.LPM_RIGHT)
            {
                LoadPortLeft.ErrMsg = string.Empty;

                Thread.Sleep(100);
                sRet = LoadPortLeft.CmdReset(LOADPORT_ID.RIGHT, 10000, true);
                //check command error
                if (sRet != string.Empty)
                {
                    ErrorDescription = sRet;
                    return false;
                }
                else
                    _currPosLpm[(int)LOADPORT_ID.LEFT] = LOADPORT_POS_STATES.NONE;
            }

            return true;
        }

        private bool ResetArmRobot()
        {
            if (!CheckOpenedADevice(DEVICE_MODULE_ID.ROBOT_ARM))
                return false;

            RobotArm.ClearErr();

            if (RobotArm.IsRunning[(int)ROBOT_ARM_ID.UP] || RobotArm.IsRunning[(int)ROBOT_ARM_ID.DOWN])
                return false;

            _currPosRobot[(int)ROBOT_ARM_ID.UP] = ROBOT_POS_STATES.NONE;
            _currPosRobot[(int)ROBOT_ARM_ID.DOWN] = ROBOT_POS_STATES.NONE;

            return true;
        }

        public string ResetDeviceModules()
        {
            if (_procMain.ProcJobs.bDryRun) return string.Empty;

            if (!ResetIO())
                return ErrorDescription;

            if (!ResetArmRobot())
                return "Robot Reset Error.";

            if (!ResetLoadPorts())
                return ErrorDescription;

            return string.Empty;
        }
        #endregion </Reset Devices>

        public string ClearWaferPos()
        {
            var strMsg = string.Empty;

            try
            {
                if(CheckIsWaferOnArm(ROBOT_ARM_ID.UP) != string.Empty)
                {
                    IsError = true;
                    strMsg = "There is still has wafer on " + Enum.GetName(typeof(ROBOT_ARM_ID), ROBOT_ARM_ID.UP) + ". Please remove wafer on Arm.!!";
                    ErrorDescription = strMsg;
                    _currWaferPosRobot[(int)ROBOT_ARM_ID.UP] = WAFER_POS_STATUS.ON_WAFER;
                    return strMsg;
                }
                
                if (CheckIsWaferOnArm(ROBOT_ARM_ID.DOWN) != string.Empty)
                {
                    IsError = true;
                    strMsg = "There is still has wafer on " + Enum.GetName(typeof(ROBOT_ARM_ID), ROBOT_ARM_ID.DOWN) + ". Please remove wafer on Arm.!!";
                    ErrorDescription = strMsg;
                    _currWaferPosRobot[(int)ROBOT_ARM_ID.DOWN] = WAFER_POS_STATUS.ON_WAFER;
                    return strMsg;
                }

                if (CheckIsWaferOnWBS1Chamber() && !_procMain.ProcJobs.bDryRun)
                {
                    IsError = true;
                    _currWaferPosMeasurement[(int)MEASUREMENT_ID.WBS1] = WAFER_POS_STATUS.ON_WAFER;
                    strMsg = "There is still has wafer on " + Enum.GetName(typeof(MEASUREMENT_ID), MEASUREMENT_ID.WBS1) + ", Please remove wafer on " + Enum.GetName(typeof(MEASUREMENT_ID), MEASUREMENT_ID.WBS1);
                    ErrorDescription = strMsg;
                    return strMsg;
                }

                if (CheckIsWaferOnMSCChamber() == true)
                    _currWaferPosMeasurement[(int)MEASUREMENT_ID.MSC] = WAFER_POS_STATUS.ON_WAFER;
                else
                    _currWaferPosMeasurement[(int)MEASUREMENT_ID.MSC] = WAFER_POS_STATUS.NONE;

                if (CheckIsWaferOnWBS2Chamber() == true)
                {
                    IsError = true;
                    strMsg = "There is still has wafer on " + Enum.GetName(typeof(MEASUREMENT_ID), MEASUREMENT_ID.WBS2) + ", Please remove wafer on " + Enum.GetName(typeof(MEASUREMENT_ID), MEASUREMENT_ID.WBS2);
                    ErrorDescription = strMsg;
                    _currWaferPosMeasurement[(int)MEASUREMENT_ID.WBS2] = WAFER_POS_STATUS.ON_WAFER;
                    return strMsg;
                }

                if (CheckIsWaferOnMLCChamber() == true)
                {
                    IsError = true;
                    strMsg = "There is still has wafer on " + Enum.GetName(typeof(MEASUREMENT_ID), MEASUREMENT_ID.MLC) + ", Please remove wafer on " + Enum.GetName(typeof(MEASUREMENT_ID), MEASUREMENT_ID.MLC);
                    ErrorDescription = strMsg;
                    _currWaferPosMeasurement[(int)MEASUREMENT_ID.MLC] = WAFER_POS_STATUS.ON_WAFER;
                    return strMsg;
                }

                _currWaferPosLpm[(int)LOADPORT_ID.LEFT] = WAFER_POS_STATUS.NONE;
                _currWaferPosLpm[(int)LOADPORT_ID.RIGHT] = WAFER_POS_STATUS.NONE;
                _currWaferPosRobot[(int)ROBOT_ARM_ID.UP] = WAFER_POS_STATUS.NONE;
                _currWaferPosRobot[(int)ROBOT_ARM_ID.DOWN] = WAFER_POS_STATUS.NONE;
                _currWaferPosMeasurement[(int)MEASUREMENT_ID.WBS1] = WAFER_POS_STATUS.NONE;
                _currWaferPosMeasurement[(int)MEASUREMENT_ID.WBS2] = WAFER_POS_STATUS.NONE;
                _currWaferPosMeasurement[(int)MEASUREMENT_ID.MLC] = WAFER_POS_STATUS.NONE;

                _procMain.ProcJobs._procLoadport._LeftFoupInfo = null;
                _procMain.ProcJobs._procLoadport._RightFoupInfo = null;
                _procMain.ProcJobs._procLoadport._LeftWaferInfo = null;
                _procMain.ProcJobs._procLoadport._RightWaferInfo = null;
                _procMain.ProcJobs._procArm._ArmUpWaferInfo = null;
                _procMain.ProcJobs._procArm._ArmDownWaferInfo = null;
                _procMain.ProcJobs._procMeasurement._MeasurementWBS1_WaferInfo = null;
                _procMain.ProcJobs._procMeasurement._MeasurementWBS2_WaferInfo = null;
                _procMain.ProcJobs._procMeasurement._MeasurementMLC_WaferInfo = null;
                
                return strMsg;
            }
            catch
            {
                IsError = true;
                strMsg = "ClearWaferPos Error.";
                ErrorDescription = strMsg;
                return strMsg;
            }
        }

        public RETURN_CODE DoInitializeAll()
        {
            var strMsg = string.Empty;

            try
            {
                _procMain.nErrorNo = 0;
                ClsError();

                strMsg = ResetDeviceModules();
                if (strMsg != string.Empty)
                {
                    IsError = true;
                    ErrorDescription = strMsg;
                    return _FALSE;
                }

                _procMain._TowerState.Main_State = SYSTEM_STATE_MAIN.INITIALIZE;
                
                if (_procMain.ProcJobs.bDryRun)
                {
                    InitializeDevice();
                }
                else
                {
                    //Initialize Index robot
                    if (InitializeRobotArm() == _FALSE)
                    {
                        IsError = true;
                        return _FALSE;
                    }

                    //Initialize loadport
                    var retInitLpm = InitializeLoadPorts();
                    if (retInitLpm != DEVICE_MODULE_ID.NONE)
                    {
                        IsError = true;
                        return _FALSE;
                    }

                    //Servo Home
                    if (InitializeMotion() != string.Empty)
                    {
                        IsError = true;
                        return _FALSE;
                    }

                    strMsg = InitDeviceModuleStatus();
                    if (strMsg != string.Empty)
                    {
                        IsError = true;
                        ErrorDescription = strMsg;
                        return _FALSE;
                    }
                }

                _currPosRobot[(int)ROBOT_ARM_ID.UP] = ROBOT_POS_STATES.INITIALIZED;
                _currPosRobot[(int)ROBOT_ARM_ID.DOWN] = ROBOT_POS_STATES.INITIALIZED;
                _currPosLpm[(int)LOADPORT_ID.LEFT] = LOADPORT_POS_STATES.INITIALIZED;
                _currPosLpm[(int)LOADPORT_ID.RIGHT] = LOADPORT_POS_STATES.INITIALIZED;
                _currPosMeasurement[(int)MEASUREMENT_ID.WBS1] = MEASUREMENT_POS_STATES.INITIALIZED;
                _currPosMeasurement[(int)MEASUREMENT_ID.WBS2] = MEASUREMENT_POS_STATES.INITIALIZED;
                _currPosMeasurement[(int)MEASUREMENT_ID.MLC] = MEASUREMENT_POS_STATES.INITIALIZED;

                Wbs1VacuumOn(AXT_BOOLEAN.FALSE);
                Wbs2VacuumOn(AXT_BOOLEAN.FALSE);
                //MlcDoorOpen(AXT_BOOLEAN.FALSE);

                _procMain._TowerState.Main_State = SYSTEM_STATE_MAIN.NONE;

                return _TRUE;
            }
            catch
            {
                IsError = true;
                strMsg = "DoInitializeAll Error.";
                ErrorDescription = strMsg;
                return _FALSE;
            }
        }

        public bool CheckIsInitialized()
        {
            return IsInitialized;
        }

        public void InitializeDevice()
        {
            LoadPortLeft.IsInititalized = true;
            LoadPortRight.IsInititalized = true;
            RobotArm.IsInitialized = true;
            RobotArm.IsRunning[(int)ROBOT_ARM_ID.UP] = false;
            RobotArm.IsRunning[(int)ROBOT_ARM_ID.DOWN] = false;
            _currPosRobot[(int)ROBOT_ARM_ID.UP] = ROBOT_POS_STATES.INITIALIZED;
            _currPosRobot[(int)ROBOT_ARM_ID.DOWN] = ROBOT_POS_STATES.INITIALIZED;
            _currPosLpm[(int)LOADPORT_ID.LEFT] = LOADPORT_POS_STATES.INITIALIZED;
            _currPosLpm[(int)LOADPORT_ID.RIGHT] = LOADPORT_POS_STATES.INITIALIZED;
        }

        public RETURN_CODE InitializeLoadPort(LOADPORT_ID loadPortID)
        {
            if (_procMain.ProcJobs.bDryRun)
            {
                SetCurrPosLpm(loadPortID, LOADPORT_POS_STATES.INITIALIZED);
                return _TRUE;
            }
            var machineConfig = _procMain.ProcSetup.GetMachineConfig();
            if ((machineConfig.LoadPortUse == LPM_USE_MODE.LPM_LEFT && loadPortID == LOADPORT_ID.RIGHT) ||
                (machineConfig.LoadPortUse == LPM_USE_MODE.LPM_RIGHT && loadPortID == LOADPORT_ID.LEFT))
                return _TRUE;

            if (DoN2ValveClose(loadPortID) == _FALSE)
            {
                IsError = true;
                return _FALSE;
            }

            if (DoN2NozzleDown(loadPortID) == _FALSE)
            {
                IsError = true;
                return _FALSE;
            }

            CHirataLoadPort loadPortCtrl = null;
            if (loadPortID == LOADPORT_ID.LEFT)
                loadPortCtrl = LoadPortLeft;
            else if (loadPortID == LOADPORT_ID.RIGHT)
                loadPortCtrl = LoadPortRight;

            while (true)
            {
                if (loadPortID == LOADPORT_ID.LEFT)
                {
                    if (!_isStatusStartLpmLeft)
                        break;
                }
                else
                {
                    if (!_isStatusStartLpmRight)
                        break;
                }
            }

            if (loadPortID == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = true;
            else
                _isSendStartLpmRight = true;

            // Do reset lpm
            ResetLoadPort(loadPortID);
            if (loadPortCtrl.IsError)
            {
                if (loadPortID == LOADPORT_ID.LEFT)
                    _isSendStartLpmLeft = false;
                else
                    _isSendStartLpmRight = false;
                
                return _FALSE;
            }

            string sRet = loadPortCtrl?.CmdMovORG(loadPortID, 30000, true);
            
            if (loadPortID == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = false;
            else
                _isSendStartLpmRight = false;

            if (sRet != string.Empty)
            {
                _isError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            return _TRUE;
        }

        public DEVICE_MODULE_ID InitializeLoadPorts()
        {
            if (InitializeLoadPort(LOADPORT_ID.RIGHT) == _FALSE)
                return DEVICE_MODULE_ID.LOADPORT_RIGHT;

            _procMain.ProcJobs.RightFoupLoading = false;
            _procMain.ProcJobs.SetLoadedLpms(LOADPORT_ID.RIGHT, false);
            _procMain.FormJobs._frmJobsMain.SetRightLoading("RIGHT\nLOAD", true);
            SetCurrPosLpm(LOADPORT_ID.RIGHT, LOADPORT_POS_STATES.INITIALIZED);


            Thread.Sleep(100);

            if (InitializeLoadPort(LOADPORT_ID.LEFT) == _FALSE)
                return DEVICE_MODULE_ID.LOADPORT_LEFT;

            _procMain.ProcJobs.LeftFoupLoading = false;
            _procMain.ProcJobs.SetLoadedLpms(LOADPORT_ID.LEFT, false);
            _procMain.FormJobs._frmJobsMain.SetLeftLoading("LEFT\nLOAD", true);
            SetCurrPosLpm(LOADPORT_ID.LEFT, LOADPORT_POS_STATES.INITIALIZED);

            return DEVICE_MODULE_ID.NONE;
        }

        public RETURN_CODE InitializeRobotArm()
        {
            var strMsg = string.Empty;

            if (!CheckOpenedADevice(DEVICE_MODULE_ID.ROBOT_ARM))
            {
                strMsg = "Device port is closed.";
                ErrorDescription = strMsg;
                return _FALSE;
            }

            RobotArm.ClearErr();

            strMsg = RobotArm.DoHome();

            if (strMsg != string.Empty)
            {
                ErrorDescription = strMsg;
                return _FALSE;
            }
            else
            {
                _currPosRobot[(int)ROBOT_ARM_ID.UP] = ROBOT_POS_STATES.INITIALIZED;
                _currPosRobot[(int)ROBOT_ARM_ID.DOWN] = ROBOT_POS_STATES.INITIALIZED;
                return _TRUE;
            }
        }

        public string InitializeMotion()
        {
            var strMsg = string.Empty;

            if (_procMain.ProcJobs.bDryRun)
            {
                _currPosMeasurement[(int)MEASUREMENT_ID.WBS1] = MEASUREMENT_POS_STATES.INITIALIZED;
                _currPosMeasurement[(int)MEASUREMENT_ID.WBS2] = MEASUREMENT_POS_STATES.INITIALIZED;
                _currPosMeasurement[(int)MEASUREMENT_ID.MLC] = MEASUREMENT_POS_STATES.INITIALIZED;
                Motion.IsInitialized = true;
                return strMsg;
            }

            if (!CheckOpenedADevice(DEVICE_MODULE_ID.MOTION))
                return strMsg;

            Motion.ErrorDescription = string.Empty;

            var errMotion = Motion.Homming();

            if (errMotion != ErrCodeMotion.NONE)
            {
                IsError = true;
                ErrorDescription = Motion.ErrorDescription;
                return ErrorDescription;
            }
            _currPosMeasurement[(int)MEASUREMENT_ID.WBS1] = MEASUREMENT_POS_STATES.INITIALIZED;
            _currPosMeasurement[(int)MEASUREMENT_ID.WBS2] = MEASUREMENT_POS_STATES.INITIALIZED;
            _currPosMeasurement[(int)MEASUREMENT_ID.MLC] = MEASUREMENT_POS_STATES.INITIALIZED;
            return strMsg;
        }

        public bool InitializeIO()
        {
            if (DioMapCtrl == null)
                DioMapCtrl = new CDIOMap();

            if (_procMain.ProcJobs.bDryRun) return true;

            if (!DioMapCtrl.IsDeviceOpened)
            {
                IsError = true;
                ErrorDescription = DioMapCtrl.ErrorDescription;
                return false;
            }
            else
            {
                //DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BLUE, AXT_BOOLEAN.FALSE);
                //DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_GREEN, AXT_BOOLEAN.FALSE);
                //DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_YELLOW, AXT_BOOLEAN.TRUE);
                DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_RED, AXT_BOOLEAN.FALSE);
                DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BUZZER, AXT_BOOLEAN.FALSE);

                DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_1.DO_MAIN_AIR_SOL_ON, AXT_BOOLEAN.TRUE);
                DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_1.DO_MAIN_VACUUM_SOL_ON, AXT_BOOLEAN.TRUE);
                DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_1.DO_MAIN_N2_SOL_ON, AXT_BOOLEAN.TRUE);  

                DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_1.DO_DOOR_LOCK_OPEN, AXT_BOOLEAN.FALSE);
                DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_1.DO_CHAMBER_FAN_ON, AXT_BOOLEAN.TRUE);

                DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_2.DO_PELTIER_1_MC_ON, AXT_BOOLEAN.TRUE);
                DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_2.DO_PELTIER_2_MC_ON, AXT_BOOLEAN.TRUE);

                DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_3.DO_IONIZER_POWER, AXT_BOOLEAN.TRUE);

                return true;
            }
        }

        public string InitDeviceModuleStatus()
        {
            var strMsg = string.Empty;

            if (!CheckInitADevice(DEVICE_MODULE_ID.LOADPORT_LEFT) || !CheckInitADevice(DEVICE_MODULE_ID.LOADPORT_RIGHT) ||
                !CheckInitADevice(DEVICE_MODULE_ID.ROBOT_ARM) || !CheckInitADevice(DEVICE_MODULE_ID.MOTION))
            {
                _isError = true;
                strMsg = "InitADevice Check Error";
                ErrorDescription = strMsg;
                return strMsg;
            }

            //while (true)
            //{
            //    if (!_isStatusStartArm)
            //        break;
            //}

            //_isSendStartArm = true;

            //if (CheckIsWaferOnArm(ROBOT_ARM_ID.UP) != string.Empty)
            //{
            //    _isError = true;
            //    _currWaferPosRobot[(int)ROBOT_ARM_ID.UP] = WAFER_POS_STATUS.ON_WAFER;
            //    _isSendStartArm = false;
            //    strMsg = "There is a wafer on " + Enum.GetName(typeof(ROBOT_ARM_ID), ROBOT_ARM_ID.UP) + ", Please remove wafer and do Initialization again...";
            //    ErrorDescription = strMsg;
            //    return strMsg;
            //}

            //if (CheckIsWaferOnArm(ROBOT_ARM_ID.DOWN) != string.Empty)
            //{
            //    _isError = true;
            //    _currWaferPosRobot[(int)ROBOT_ARM_ID.DOWN] = WAFER_POS_STATUS.ON_WAFER;
            //    _isSendStartArm = false;
            //    strMsg = "There is a wafer on " + Enum.GetName(typeof(ROBOT_ARM_ID), ROBOT_ARM_ID.DOWN) + ", Please remove wafer and do Initialization again...";
            //    ErrorDescription = strMsg;
            //    return strMsg;
            //}

            //_isSendStartArm = false;
            
            //if (CheckIsWaferOnWBS1Chamber())
            //{
            //    _isError = true;
            //    _currWaferPosMeasurement[(int)MEASUREMENT_ID.WBS1] = WAFER_POS_STATUS.ON_WAFER;
            //    strMsg = "There is a wafer on " + Enum.GetName(typeof(MEASUREMENT_ID), MEASUREMENT_ID.WBS1) + ", Please remove wafer and do Initialization again...";
            //    ErrorDescription = strMsg;
            //    return strMsg;
            //}

            //if (CheckIsWaferOnMSCChamber())
            //    _currWaferPosMeasurement[(int)MEASUREMENT_ID.MSC] = WAFER_POS_STATUS.ON_WAFER;
            //else
            //    _currWaferPosMeasurement[(int)MEASUREMENT_ID.MSC] = WAFER_POS_STATUS.NONE;

            //if (CheckIsWaferOnWBS2Chamber())
            //{
            //    _isError = true;
            //    _currWaferPosMeasurement[(int)MEASUREMENT_ID.WBS2] = WAFER_POS_STATUS.ON_WAFER;
            //    strMsg = "There is a wafer on " + Enum.GetName(typeof(MEASUREMENT_ID), MEASUREMENT_ID.WBS2) + ", Please remove wafer and do Initialization again...";
            //    ErrorDescription = strMsg;
            //    return strMsg;
            //}

            //if (CheckIsWaferOnMLCChamber())
            //{
            //    _isError = true;
            //    _currWaferPosMeasurement[(int)MEASUREMENT_ID.MLC] = WAFER_POS_STATUS.ON_WAFER;
            //    strMsg = "There is a wafer on " + Enum.GetName(typeof(MEASUREMENT_ID), MEASUREMENT_ID.MLC) + ", Please remove wafer and do Initialization again...";
            //    ErrorDescription = strMsg;
            //    return strMsg;
            //}

            return strMsg;
        }
        #endregion </Init Process and Machine>

        #region <Sequence Process>
        #region <Loadport>
        public void SetCurrPosLpm(LOADPORT_ID loadportId, LOADPORT_POS_STATES lpmPos)
        {
            _currPosLpm[(int)loadportId] = lpmPos;
        }

        public RETURN_CODE DoLpmLedOnOff(LOADPORT_ID loadportId, LDP_ACT ldpActMode, LDP_LED_ONOFF ledMode)
        {
            CHirataLoadPort loadportCtrl = null;

            if (loadportId == LOADPORT_ID.LEFT)
                loadportCtrl = LoadPortLeft;
            else if (loadportId == LOADPORT_ID.RIGHT)
                loadportCtrl = LoadPortRight;

            if (_procMain.ProcJobs.bDryRun)
                return _TRUE;

            while (true)
            {
                if (loadportId == LOADPORT_ID.LEFT)
                {
                    if (!_isStatusStartLpmLeft)
                        break;
                }
                else
                {
                    if (!_isStatusStartLpmRight)
                        break;
                }
            }

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = true;
            else
                _isSendStartLpmRight = true;

            loadportCtrl.ErrMsg = string.Empty;

            //set loaded command
            var sRet = loadportCtrl.LED_OnOrOff(loadportId, ldpActMode, ledMode, true);

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = false;
            else
                _isSendStartLpmRight = false;

            //check result
            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            return _TRUE;
        }

        public RETURN_CODE DoLoadLpm(LOADPORT_ID loadportId)
        {
            CHirataLoadPort loadportCtrl = null;

            if (loadportId == LOADPORT_ID.LEFT)
                loadportCtrl = LoadPortLeft;
            else if (loadportId == LOADPORT_ID.RIGHT)
                loadportCtrl = LoadPortRight;

            if (_procMain.ProcJobs.bDryRun)
            {
                loadportCtrl.IsLoaded = true;
                loadportCtrl.IsUnloaded = false;
                SetCurrPosLpm(loadportId, LOADPORT_POS_STATES.LOADED);

                return _TRUE;
            }

            while(true)
            {
                if (loadportId == LOADPORT_ID.LEFT)
                {
                    if (!_isStatusStartLpmLeft)
                        break;
                }
                else
                {
                    if (!_isStatusStartLpmRight)
                        break;
                }
            }

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = true;
            else
                _isSendStartLpmRight = true;

            loadportCtrl.ErrMsg = string.Empty;
            
            //set loaded command
            var sRet = loadportCtrl.CmdFoupLoad(loadportId, 30000, true);

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = false;
            else
                _isSendStartLpmRight = false;

            //check result
            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            SetCurrPosLpm(loadportId, LOADPORT_POS_STATES.LOADED);
            loadportCtrl.IsRunning = true;

            return _TRUE;
        }

        public RETURN_CODE DoStepLoadLpm(LOADPORT_ID loadportId, bool bStepClamp, bool bStepDock, bool bStepLoad)
        {
            CHirataLoadPort loadportCtrl = null;

            if (loadportId == LOADPORT_ID.LEFT)
                loadportCtrl = LoadPortLeft;
            else if (loadportId == LOADPORT_ID.RIGHT)
                loadportCtrl = LoadPortRight;

            if (_procMain.ProcJobs.bDryRun)
            {
                loadportCtrl.IsLoaded = true;
                loadportCtrl.IsUnloaded = false;
                SetCurrPosLpm(loadportId, LOADPORT_POS_STATES.LOADED);
                SetCurrN2Lpm(loadportId, LOADPORT_N2_STATES.CLAMP);

                return _TRUE;
            }

            while (true)
            {
                if (loadportId == LOADPORT_ID.LEFT)
                {
                    if (!_isStatusStartLpmLeft)
                        break;
                }
                else
                {
                    if (!_isStatusStartLpmRight)
                        break;
                }
            }

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = true;
            else
                _isSendStartLpmRight = true;

            loadportCtrl.ErrMsg = string.Empty;

            //set loaded command
            var sRet = loadportCtrl.CmdStepLoad(loadportId, bStepClamp, bStepDock, bStepLoad, true, 30000);

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = false;
            else
                _isSendStartLpmRight = false;

            //check result
            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            if (bStepLoad)
            {
                SetCurrPosLpm(loadportId, LOADPORT_POS_STATES.LOADED);
                SetCurrN2Lpm(loadportId, LOADPORT_N2_STATES.CLAMP);
                loadportCtrl.IsRunning = true;
            }

            return _TRUE;
        }

        public RETURN_CODE DoUnloadLpm(LOADPORT_ID loadportId, bool UseMapping = false)
        {
            CHirataLoadPort loadportCtrl = null;

            if (loadportId == LOADPORT_ID.LEFT)
                loadportCtrl = LoadPortLeft;
            else if (loadportId == LOADPORT_ID.RIGHT)
                loadportCtrl = LoadPortRight;

            if (_procMain.ProcJobs.bDryRun)
            {
                loadportCtrl.IsLoaded = false;
                loadportCtrl.IsUnloaded = true;
                SetCurrPosLpm(loadportId, LOADPORT_POS_STATES.UNLOADED);
                SetCurrN2Lpm(loadportId, LOADPORT_N2_STATES.NONE);

                Gem.CMSSetPresenceSensor(loadportId == LOADPORT_ID.LEFT ? "LP1" : "LP2", 0);

                return _TRUE;
            }

            while (true)
            {
                if (loadportId == LOADPORT_ID.LEFT)
                {
                    if (!_isStatusStartLpmLeft)
                        break;
                }
                else
                {
                    if (!_isStatusStartLpmRight)
                        break;
                }
            }

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = true;
            else
                _isSendStartLpmRight = true;

            loadportCtrl.ErrMsg = string.Empty;

            if (_currN2Lpm[(int)loadportId] == LOADPORT_N2_STATES.N2_VALVE_UP || _currN2Lpm[(int)loadportId] == LOADPORT_N2_STATES.N2_VALVE_OPEN)
            {
                if (DoN2PurgeClose(loadportId) == _FALSE)
                {
                    IsError = true;
                    ErrorDescription = "N2 Purge Close Error.";
                    return _FALSE;
                }
            }

            //set send command
            string sRet = loadportCtrl.CmdFoupUnload(loadportId, 30000, true, UseMapping);

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = false;
            else
                _isSendStartLpmRight = false;

            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            SetCurrPosLpm(loadportId, LOADPORT_POS_STATES.UNLOADED);
            SetCurrN2Lpm(loadportId, LOADPORT_N2_STATES.NONE);
            loadportCtrl.IsRunning = false;
            Gem.CMSSetPresenceSensor(loadportId == LOADPORT_ID.LEFT ? "LP1" : "LP2", 0);

            return _TRUE;
        }

        public RETURN_CODE DoUnloadToClampLpm(LOADPORT_ID loadportId, bool UseMapping = false)
        {
            CHirataLoadPort loadportCtrl = null;

            if (loadportId == LOADPORT_ID.LEFT)
                loadportCtrl = LoadPortLeft;
            else if (loadportId == LOADPORT_ID.RIGHT)
                loadportCtrl = LoadPortRight;

            if (_procMain.ProcJobs.bDryRun)
            {
                loadportCtrl.IsLoaded = false;
                loadportCtrl.IsUnloaded = true;
                SetCurrPosLpm(loadportId, LOADPORT_POS_STATES.CLAMP);

                return _TRUE;
            }

            while (true)
            {
                if (loadportId == LOADPORT_ID.LEFT)
                {
                    if (!_isStatusStartLpmLeft)
                        break;
                }
                else
                {
                    if (!_isStatusStartLpmRight)
                        break;
                }
            }

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = true;
            else
                _isSendStartLpmRight = true;

            loadportCtrl.ErrMsg = string.Empty;

            //set send command
            string sRet = loadportCtrl.CmdFoupUnloadToClamp(loadportId, 30000, true, UseMapping);

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = false;
            else
                _isSendStartLpmRight = false;

            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            SetCurrPosLpm(loadportId, LOADPORT_POS_STATES.CLAMP);
            loadportCtrl.IsRunning = false;

            return _TRUE;
        }

        public RETURN_CODE DoStepUnloadLpm(LOADPORT_ID loadportId, bool bStepZDoorOpenPos, bool bStepDoorClose, bool bStepDoorClampClose, bool bStepUnDockPos, bool bStepClampOpen)
        {
            CHirataLoadPort loadportCtrl = null;

            if (loadportId == LOADPORT_ID.LEFT)
                loadportCtrl = LoadPortLeft;
            else if (loadportId == LOADPORT_ID.RIGHT)
                loadportCtrl = LoadPortRight;

            if (_procMain.ProcJobs.bDryRun)
            {
                loadportCtrl.IsLoaded = false;
                loadportCtrl.IsUnloaded = true;
                SetCurrPosLpm(loadportId, LOADPORT_POS_STATES.UNLOADED);
                SetCurrN2Lpm(loadportId, LOADPORT_N2_STATES.NONE);

                return _TRUE;
            }

            while (true)
            {
                if (loadportId == LOADPORT_ID.LEFT)
                {
                    if (!_isStatusStartLpmLeft)
                        break;
                }
                else
                {
                    if (!_isStatusStartLpmRight)
                        break;
                }
            }

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = true;
            else
                _isSendStartLpmRight = true;

            loadportCtrl.ErrMsg = string.Empty;
            
            //set send command
            string sRet = loadportCtrl.CmdStepUnLoad(loadportId, bStepZDoorOpenPos, bStepDoorClose, bStepDoorClampClose, bStepUnDockPos, bStepClampOpen, true, 30000);

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = false;
            else
                _isSendStartLpmRight = false;

            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            SetCurrPosLpm(loadportId, LOADPORT_POS_STATES.UNLOADED);
            SetCurrN2Lpm(loadportId, LOADPORT_N2_STATES.NONE);
            loadportCtrl.IsRunning = false;

            return _TRUE;
        }

        public RETURN_CODE DoClampOpenLpm(LOADPORT_ID loadportId)
        {
            CHirataLoadPort loadportCtrl = null;

            if (loadportId == LOADPORT_ID.LEFT)
                loadportCtrl = LoadPortLeft;
            else if (loadportId == LOADPORT_ID.RIGHT)
                loadportCtrl = LoadPortRight;

            if (_procMain.ProcJobs.bDryRun)
            {
                loadportCtrl.IsLoaded = false;
                loadportCtrl.IsUnloaded = false;
                SetCurrPosLpm(loadportId, LOADPORT_POS_STATES.UNLOADED);
                SetCurrN2Lpm(loadportId, LOADPORT_N2_STATES.NONE);

                return _TRUE;
            }

            while (true)
            {
                if (loadportId == LOADPORT_ID.LEFT)
                {
                    if (!_isStatusStartLpmLeft)
                        break;
                }
                else
                {
                    if (!_isStatusStartLpmRight)
                        break;
                }
            }

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = true;
            else
                _isSendStartLpmRight = true;

            loadportCtrl.ErrMsg = string.Empty;

            //set loaded command
            var sRet = loadportCtrl.CmdClampOpen(loadportId, 30000, true);

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = false;
            else
                _isSendStartLpmRight = false;

            //check result
            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            SetCurrPosLpm(loadportId, LOADPORT_POS_STATES.UNLOADED);
            SetCurrN2Lpm(loadportId, LOADPORT_N2_STATES.NONE);
            loadportCtrl.IsRunning = false;

            return _TRUE;
        }

        public RETURN_CODE DoClampCloseLpm(LOADPORT_ID loadportId)
        {
            CHirataLoadPort loadportCtrl = null;

            if (loadportId == LOADPORT_ID.LEFT)
                loadportCtrl = LoadPortLeft;
            else if (loadportId == LOADPORT_ID.RIGHT)
                loadportCtrl = LoadPortRight;

            if (_procMain.ProcJobs.bDryRun)
            {
                loadportCtrl.IsLoaded = false;
                loadportCtrl.IsUnloaded = true;
                SetCurrPosLpm(loadportId, LOADPORT_POS_STATES.CLAMP);
                SetCurrN2Lpm(loadportId, LOADPORT_N2_STATES.CLAMP);

                return _TRUE;
            }

            while (true)
            {
                if (loadportId == LOADPORT_ID.LEFT)
                {
                    if (!_isStatusStartLpmLeft)
                        break;
                }
                else
                {
                    if (!_isStatusStartLpmRight)
                        break;
                }
            }

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = true;
            else
                _isSendStartLpmRight = true;

            loadportCtrl.ErrMsg = string.Empty;

            if (_currPosLpm[(int)loadportId] != LOADPORT_POS_STATES.CLAMP)
            {
                //set loaded command
                var sRet = loadportCtrl.CmdClampClose(loadportId, 30000, true);
                //check result
                if (sRet != string.Empty)
                {
                    IsError = true;
                    ErrorDescription = sRet;
                    return _FALSE;
                }
            }

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = false;
            else
                _isSendStartLpmRight = false;

            SetCurrPosLpm(loadportId, LOADPORT_POS_STATES.CLAMP);
            SetCurrN2Lpm(loadportId, LOADPORT_N2_STATES.CLAMP);
            loadportCtrl.IsLoaded = false;
            loadportCtrl.IsUnloaded = true;
            loadportCtrl.IsRunning = false;

            return _TRUE;
        }

        public RETURN_CODE DoDockLpm(LOADPORT_ID loadportId)
        {
            CHirataLoadPort loadportCtrl = null;

            if (loadportId == LOADPORT_ID.LEFT)
                loadportCtrl = LoadPortLeft;
            else if (loadportId == LOADPORT_ID.RIGHT)
                loadportCtrl = LoadPortRight;

            if (_procMain.ProcJobs.bDryRun)
            {
                loadportCtrl.IsLoaded = false;
                loadportCtrl.IsUnloaded = false;
                SetCurrPosLpm(loadportId, LOADPORT_POS_STATES.DOCK);

                return _TRUE;
            }

            while (true)
            {
                if (loadportId == LOADPORT_ID.LEFT)
                {
                    if (!_isStatusStartLpmLeft)
                        break;
                }
                else
                {
                    if (!_isStatusStartLpmRight)
                        break;
                }
            }

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = true;
            else
                _isSendStartLpmRight = true;

            string sRet = string.Empty;

            loadportCtrl.ErrMsg = string.Empty;

            if(_currPosLpm[(int)loadportId] != LOADPORT_POS_STATES.CLAMP)
            {
                //set loaded command
                sRet = loadportCtrl.CmdClampClose(loadportId, 30000, true);
                //check result
                if (sRet != string.Empty)
                {
                    IsError = true;
                    ErrorDescription = sRet;
                    return _FALSE;
                }
            }

            //set loaded command
            sRet = loadportCtrl.CmdDock(loadportId, 30000, true);
            //check result
            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            //set loaded command
            sRet = loadportCtrl.CmdVacuumOn(loadportId, 30000, true);
            //check result
            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            //set loaded command
            sRet = loadportCtrl.CmdDoorClampClose(loadportId, 30000, true);

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = false;
            else
                _isSendStartLpmRight = false;

            //check result
            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            SetCurrPosLpm(loadportId, LOADPORT_POS_STATES.DOCK);
            loadportCtrl.IsRunning = true;

            return _TRUE;
        }

        public RETURN_CODE DoUnDockLpm(LOADPORT_ID loadportId)
        {
            CHirataLoadPort loadportCtrl = null;

            if (loadportId == LOADPORT_ID.LEFT)
                loadportCtrl = LoadPortLeft;
            else if (loadportId == LOADPORT_ID.RIGHT)
                loadportCtrl = LoadPortRight;

            if (_procMain.ProcJobs.bDryRun)
            {
                loadportCtrl.IsLoaded = false;
                loadportCtrl.IsUnloaded = false;
                SetCurrPosLpm(loadportId, LOADPORT_POS_STATES.CLAMP);

                return _TRUE;
            }

            while (true)
            {
                if (loadportId == LOADPORT_ID.LEFT)
                {
                    if (!_isStatusStartLpmLeft)
                        break;
                }
                else
                {
                    if (!_isStatusStartLpmRight)
                        break;
                }
            }

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = true;
            else
                _isSendStartLpmRight = true;

            loadportCtrl.ErrMsg = string.Empty;

            //set loaded command
            var sRet = loadportCtrl.CmdDoorClampOpen(loadportId, 30000, true);
            //check result
            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            //set loaded command
            sRet = loadportCtrl.CmdVacuumOff(loadportId, 30000, true);
            //check result
            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            //set loaded command
            sRet = loadportCtrl.CmdUnDock(loadportId, 30000, true);

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = false;
            else
                _isSendStartLpmRight = false;

            //check result
            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            SetCurrPosLpm(loadportId, LOADPORT_POS_STATES.CLAMP);
            loadportCtrl.IsRunning = false;

            return _TRUE;
        }

        public RETURN_CODE DoDoorOpenLpm(LOADPORT_ID loadportId)
        {
            CHirataLoadPort loadportCtrl = null;

            if (loadportId == LOADPORT_ID.LEFT)
                loadportCtrl = LoadPortLeft;
            else if (loadportId == LOADPORT_ID.RIGHT)
                loadportCtrl = LoadPortRight;

            if (_procMain.ProcJobs.bDryRun)
            {
                loadportCtrl.IsLoaded = false;
                loadportCtrl.IsUnloaded = false;
                SetCurrPosLpm(loadportId, LOADPORT_POS_STATES.DOOR_OPEN);

                return _TRUE;
            }

            while (true)
            {
                if (loadportId == LOADPORT_ID.LEFT)
                {
                    if (!_isStatusStartLpmLeft)
                        break;
                }
                else
                {
                    if (!_isStatusStartLpmRight)
                        break;
                }
            }

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = true;
            else
                _isSendStartLpmRight = true;

            loadportCtrl.ErrMsg = string.Empty;

            //set loaded command
            var sRet = loadportCtrl.CmdDoorOpen(loadportId, 30000, true);

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = false;
            else
                _isSendStartLpmRight = false;

            //check result
            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            SetCurrPosLpm(loadportId, LOADPORT_POS_STATES.DOOR_OPEN);
            loadportCtrl.IsRunning = true;

            return _TRUE;
        }

        public RETURN_CODE DoDoorCloseLpm(LOADPORT_ID loadportId)
        {
            CHirataLoadPort loadportCtrl = null;

            if (loadportId == LOADPORT_ID.LEFT)
                loadportCtrl = LoadPortLeft;
            else if (loadportId == LOADPORT_ID.RIGHT)
                loadportCtrl = LoadPortRight;

            if (_procMain.ProcJobs.bDryRun)
            {
                loadportCtrl.IsLoaded = false;
                loadportCtrl.IsUnloaded = false;
                SetCurrPosLpm(loadportId, LOADPORT_POS_STATES.DOCK);

                return _TRUE;
            }

            while (true)
            {
                if (loadportId == LOADPORT_ID.LEFT)
                {
                    if (!_isStatusStartLpmLeft)
                        break;
                }
                else
                {
                    if (!_isStatusStartLpmRight)
                        break;
                }
            }

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = true;
            else
                _isSendStartLpmRight = true;

            loadportCtrl.ErrMsg = string.Empty;

            //set loaded command
            var sRet = loadportCtrl.CmdDoorClose(loadportId, 30000, true);

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = false;
            else
                _isSendStartLpmRight = false;

            //check result
            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            SetCurrPosLpm(loadportId, LOADPORT_POS_STATES.DOCK);
            loadportCtrl.IsRunning = true;

            return _TRUE;
        }

        public RETURN_CODE DoMoveLoadPosLpm(LOADPORT_ID loadportId)
        {
            CHirataLoadPort loadportCtrl = null;

            if (loadportId == LOADPORT_ID.LEFT)
                loadportCtrl = LoadPortLeft;
            else if (loadportId == LOADPORT_ID.RIGHT)
                loadportCtrl = LoadPortRight;

            if (_procMain.ProcJobs.bDryRun)
            {
                loadportCtrl.IsLoaded = true;
                loadportCtrl.IsUnloaded = false;
                SetCurrPosLpm(loadportId, LOADPORT_POS_STATES.LOADED);

                return _TRUE;
            }

            while (true)
            {
                if (loadportId == LOADPORT_ID.LEFT)
                {
                    if (!_isStatusStartLpmLeft)
                        break;
                }
                else
                {
                    if (!_isStatusStartLpmRight)
                        break;
                }
            }

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = true;
            else
                _isSendStartLpmRight = true;

            loadportCtrl.ErrMsg = string.Empty;

            //set loaded command
            var sRet = loadportCtrl.CmdZMoveLoadPos(loadportId, 30000, true);

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = false;
            else
                _isSendStartLpmRight = false;

            //check result
            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            SetCurrPosLpm(loadportId, LOADPORT_POS_STATES.LOADED);
            loadportCtrl.IsLoaded = true;
            loadportCtrl.IsUnloaded = false;
            loadportCtrl.IsRunning = true;

            return _TRUE;
        }

        public RETURN_CODE DoMoveUnLoadPosLpm(LOADPORT_ID loadportId)
        {
            CHirataLoadPort loadportCtrl = null;

            if (loadportId == LOADPORT_ID.LEFT)
                loadportCtrl = LoadPortLeft;
            else if (loadportId == LOADPORT_ID.RIGHT)
                loadportCtrl = LoadPortRight;

            if (_procMain.ProcJobs.bDryRun)
            {
                loadportCtrl.IsLoaded = false;
                loadportCtrl.IsUnloaded = false;
                SetCurrPosLpm(loadportId, LOADPORT_POS_STATES.DOOR_OPEN);

                return _TRUE;
            }

            while (true)
            {
                if (loadportId == LOADPORT_ID.LEFT)
                {
                    if (!_isStatusStartLpmLeft)
                        break;
                }
                else
                {
                    if (!_isStatusStartLpmRight)
                        break;
                }
            }

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = true;
            else
                _isSendStartLpmRight = true;

            loadportCtrl.ErrMsg = string.Empty;

            //set loaded command
            var sRet = loadportCtrl.CmdZMoveDoorOpenPos(loadportId, 30000, true);

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = false;
            else
                _isSendStartLpmRight = false;

            //check result
            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            SetCurrPosLpm(loadportId, LOADPORT_POS_STATES.DOOR_OPEN);
            loadportCtrl.IsRunning = true;

            return _TRUE;
        }

        //yuntest Loadport 재매핑 관련
        public RETURN_CODE DoReMapping(LOADPORT_ID loadportId)
        {
            CHirataLoadPort loadportCtrl = null;

            if (loadportId == LOADPORT_ID.LEFT)
                loadportCtrl = LoadPortLeft;
            else if (loadportId == LOADPORT_ID.RIGHT)
                loadportCtrl = LoadPortRight;

            if (_procMain.ProcJobs.bDryRun)
            {
                //loadportCtrl.IsLoaded = true;
                //loadportCtrl.IsUnloaded = false;
                //SetCurrPosLpm(loadportId, LOADPORT_POS_STATES.LOADED);

                return _TRUE;
            }

            while (true)
            {
                if (loadportId == LOADPORT_ID.LEFT)
                {
                    if (!_isStatusStartLpmLeft)
                        break;
                }
                else
                {
                    if (!_isStatusStartLpmRight)
                        break;
                }
            }

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = true;
            else
                _isSendStartLpmRight = true;

            loadportCtrl.ErrMsg = string.Empty;

            var sRet = loadportCtrl.CmdReMapping(loadportId, 30000, true);

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = false;
            else
                _isSendStartLpmRight = false;

            //check result
            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            //SetCurrPosLpm(loadportId, LOADPORT_POS_STATES.LOADED);
            loadportCtrl.IsRunning = true;

            return _TRUE;
        }

        //N2 Purge
        public void SetCurrN2Lpm(LOADPORT_ID loadportId, LOADPORT_N2_STATES lpmN2)
        {
            _currN2Lpm[(int)loadportId] = lpmN2;
        }

        public void DoN2PurgeLeft()
        {
            var strMsg = string.Empty;
            var configMachine = _procMain.ProcSetup.GetMachineConfig();

            if (!IsError && _procMain.ProcJobs._procLoadport._isN2LeftUse)
            {
                if (O2Sensor.Value < configMachine.O2LowLimit && _currN2Lpm[(int)LOADPORT_ID.LEFT] == LOADPORT_N2_STATES.N2_VALVE_OPEN)
                {
                    //O2 Sensor is lower than the set value.
                    if (DoN2ValveClose(LOADPORT_ID.LEFT) == _FALSE)
                    {
                        strMsg = "N2 Purge Left Close Fail(Device)";
                        IsError = true;
                        ErrorDescription = strMsg;
                        _procMain.SendGemError("[Left Loadport] " + strMsg, 146);
                        _procMain.ProcJobs._doAbortAutorunThr = true;
                    }
                }
                else if (O2Sensor.Value >= configMachine.O2LowLimit && _currN2Lpm[(int)LOADPORT_ID.LEFT] == LOADPORT_N2_STATES.N2_VALVE_UP)
                {
                    if (_currPosLpm[(int)LOADPORT_ID.LEFT] == LOADPORT_POS_STATES.CLAMP || _currPosLpm[(int)LOADPORT_ID.LEFT] == LOADPORT_POS_STATES.DOCK)
                    {
                        if (_procMain.ProcJobs._procLoadport._LeftFoupInfo.N2Recipe.N2FrontUseClose && _procMain.ProcJobs._procLoadport._LeftFoupInfo.N2Recipe.N2RearUseClose)
                        {
                            if (DoN2PurgeOpen(LOADPORT_ID.LEFT, N2_VALVE_ID.ALL, _procMain.ProcJobs._procLoadport._LeftFoupInfo.N2Recipe.N2FrontCloseSml,
                                _procMain.ProcJobs._procLoadport._LeftFoupInfo.N2Recipe.N2RearCloseSml) == _FALSE)
                            {
                                strMsg = "N2 Purge Left All Open Fail(Device1)";
                                IsError = true;
                                ErrorDescription = strMsg;
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 151);
                                _procMain.ProcJobs._doAbortAutorunThr = true;
                            }
                        }
                        else if (_procMain.ProcJobs._procLoadport._LeftFoupInfo.N2Recipe.N2FrontUseClose)
                        {
                            if (DoN2PurgeOpen(LOADPORT_ID.LEFT, N2_VALVE_ID.FRONT, _procMain.ProcJobs._procLoadport._LeftFoupInfo.N2Recipe.N2FrontCloseSml,
                                _procMain.ProcJobs._procLoadport._LeftFoupInfo.N2Recipe.N2RearCloseSml) == _FALSE)
                            {
                                strMsg = "N2 Purge Left Front Open Fail(Device1)";
                                IsError = true;
                                ErrorDescription = strMsg;
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 152);
                                _procMain.ProcJobs._doAbortAutorunThr = true;
                            }
                        }
                        else if (_procMain.ProcJobs._procLoadport._LeftFoupInfo.N2Recipe.N2RearUseClose)
                        {
                            if (DoN2PurgeOpen(LOADPORT_ID.LEFT, N2_VALVE_ID.REAR, _procMain.ProcJobs._procLoadport._LeftFoupInfo.N2Recipe.N2FrontCloseSml,
                                _procMain.ProcJobs._procLoadport._LeftFoupInfo.N2Recipe.N2RearCloseSml) == _FALSE)
                            {
                                strMsg = "N2 Purge Left Rear Open Fail(Device1)";
                                IsError = true;
                                ErrorDescription = strMsg;
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 153);
                                _procMain.ProcJobs._doAbortAutorunThr = true;
                            }
                        }
                    }
                    else
                    {
                        if (_procMain.ProcJobs._procLoadport._LeftFoupInfo.N2Recipe.N2FrontUseOpen && _procMain.ProcJobs._procLoadport._LeftFoupInfo.N2Recipe.N2RearUseOpen)
                        {
                            if (DoN2PurgeOpen(LOADPORT_ID.LEFT, N2_VALVE_ID.ALL, _procMain.ProcJobs._procLoadport._LeftFoupInfo.N2Recipe.N2FrontOpenSml,
                                _procMain.ProcJobs._procLoadport._LeftFoupInfo.N2Recipe.N2RearOpenSml) == _FALSE)
                            {
                                strMsg = "N2 Purge Left All Open Fail(Device2)";
                                IsError = true;
                                ErrorDescription = strMsg;
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 154);
                                _procMain.ProcJobs._doAbortAutorunThr = true;
                            }
                        }
                        else if (_procMain.ProcJobs._procLoadport._LeftFoupInfo.N2Recipe.N2FrontUseOpen)
                        {
                            if (DoN2PurgeOpen(LOADPORT_ID.LEFT, N2_VALVE_ID.FRONT, _procMain.ProcJobs._procLoadport._LeftFoupInfo.N2Recipe.N2FrontOpenSml,
                                _procMain.ProcJobs._procLoadport._LeftFoupInfo.N2Recipe.N2RearOpenSml) == _FALSE)
                            {
                                strMsg = "N2 Purge Left Front Open Fail(Device2)";
                                IsError = true;
                                ErrorDescription = strMsg;
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 155);
                                _procMain.ProcJobs._doAbortAutorunThr = true;
                            }
                        }
                        else if (_procMain.ProcJobs._procLoadport._LeftFoupInfo.N2Recipe.N2RearUseOpen)
                        {
                            if (DoN2PurgeOpen(LOADPORT_ID.LEFT, N2_VALVE_ID.REAR, _procMain.ProcJobs._procLoadport._LeftFoupInfo.N2Recipe.N2FrontOpenSml,
                                _procMain.ProcJobs._procLoadport._LeftFoupInfo.N2Recipe.N2RearOpenSml) == _FALSE)
                            {
                                strMsg = "N2 Purge Left Rear Open Fail(Device2)";
                                IsError = true;
                                ErrorDescription = strMsg;
                                _procMain.SendGemError("[Left Loadport] " + strMsg, 156);
                                _procMain.ProcJobs._doAbortAutorunThr = true;
                            }
                        }
                    }
                }
            }
        }

        public void DoN2PurgeRight()
        {
            var strMsg = string.Empty;
            var configMachine = _procMain.ProcSetup.GetMachineConfig();

            if (!IsError && _procMain.ProcJobs._procLoadport._isN2RightUse)
            {
                if (O2Sensor.Value < configMachine.O2LowLimit && _currN2Lpm[(int)LOADPORT_ID.RIGHT] == LOADPORT_N2_STATES.N2_VALVE_OPEN)
                {
                    if (DoN2ValveClose(LOADPORT_ID.RIGHT) == _FALSE)
                    {
                        strMsg = "N2 Purge Right Close Fail(Device)";
                        IsError = true;
                        ErrorDescription = strMsg;
                        _procMain.SendGemError("[Right Loadport] " + strMsg, 246);
                        _procMain.ProcJobs._doAbortAutorunThr = true;
                    }
                }
                else if (O2Sensor.Value >= configMachine.O2LowLimit && _currN2Lpm[(int)LOADPORT_ID.RIGHT] == LOADPORT_N2_STATES.N2_VALVE_UP)
                {
                    if (_currPosLpm[(int)LOADPORT_ID.RIGHT] == LOADPORT_POS_STATES.CLAMP || _currPosLpm[(int)LOADPORT_ID.RIGHT] == LOADPORT_POS_STATES.DOCK)
                    {
                        if (_procMain.ProcJobs._procLoadport._RightFoupInfo.N2Recipe.N2FrontUseClose && _procMain.ProcJobs._procLoadport._RightFoupInfo.N2Recipe.N2RearUseClose)
                        {
                            if (DoN2PurgeOpen(LOADPORT_ID.RIGHT, N2_VALVE_ID.ALL, _procMain.ProcJobs._procLoadport._RightFoupInfo.N2Recipe.N2FrontCloseSml,
                                _procMain.ProcJobs._procLoadport._RightFoupInfo.N2Recipe.N2RearCloseSml) == _FALSE)
                            {
                                strMsg = "N2 Purge Right All Open Fail(Device1)";
                                IsError = true;
                                ErrorDescription = strMsg;
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 251);
                                _procMain.ProcJobs._doAbortAutorunThr = true;
                            }
                        }
                        else if (_procMain.ProcJobs._procLoadport._RightFoupInfo.N2Recipe.N2FrontUseClose)
                        {
                            if (DoN2PurgeOpen(LOADPORT_ID.RIGHT, N2_VALVE_ID.FRONT, _procMain.ProcJobs._procLoadport._RightFoupInfo.N2Recipe.N2FrontCloseSml,
                                _procMain.ProcJobs._procLoadport._RightFoupInfo.N2Recipe.N2RearCloseSml) == _FALSE)
                            {
                                strMsg = "N2 Purge Right Front Open Fail(Device1)";
                                IsError = true;
                                ErrorDescription = strMsg;
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 252);
                                _procMain.ProcJobs._doAbortAutorunThr = true;
                            }
                        }
                        else if (_procMain.ProcJobs._procLoadport._RightFoupInfo.N2Recipe.N2RearUseClose)
                        {
                            if (DoN2PurgeOpen(LOADPORT_ID.RIGHT, N2_VALVE_ID.REAR, _procMain.ProcJobs._procLoadport._RightFoupInfo.N2Recipe.N2FrontCloseSml,
                                _procMain.ProcJobs._procLoadport._RightFoupInfo.N2Recipe.N2RearCloseSml) == _FALSE)
                            {
                                strMsg = "N2 Purge Right Rear Open Fail(Device1)";
                                IsError = true;
                                ErrorDescription = strMsg;
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 253);
                                _procMain.ProcJobs._doAbortAutorunThr = true;
                            }
                        }
                    }
                    else
                    {
                        if (_procMain.ProcJobs._procLoadport._RightFoupInfo.N2Recipe.N2FrontUseOpen && _procMain.ProcJobs._procLoadport._RightFoupInfo.N2Recipe.N2RearUseOpen)
                        {
                            if (DoN2PurgeOpen(LOADPORT_ID.RIGHT, N2_VALVE_ID.ALL, _procMain.ProcJobs._procLoadport._RightFoupInfo.N2Recipe.N2FrontOpenSml,
                                _procMain.ProcJobs._procLoadport._RightFoupInfo.N2Recipe.N2RearOpenSml) == _FALSE)
                            {
                                strMsg = "N2 Purge Right All Open Fail(Device2)";
                                IsError = true;
                                ErrorDescription = strMsg;
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 254);
                                _procMain.ProcJobs._doAbortAutorunThr = true;
                            }
                        }
                        else if (_procMain.ProcJobs._procLoadport._RightFoupInfo.N2Recipe.N2FrontUseOpen)
                        {
                            if (DoN2PurgeOpen(LOADPORT_ID.RIGHT, N2_VALVE_ID.FRONT, _procMain.ProcJobs._procLoadport._RightFoupInfo.N2Recipe.N2FrontOpenSml,
                                _procMain.ProcJobs._procLoadport._RightFoupInfo.N2Recipe.N2RearOpenSml) == _FALSE)
                            {
                                strMsg = "N2 Purge Right Front Open Fail(Device2)";
                                IsError = true;
                                ErrorDescription = strMsg;
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 255);
                                _procMain.ProcJobs._doAbortAutorunThr = true;
                            }
                        }
                        else if (_procMain.ProcJobs._procLoadport._RightFoupInfo.N2Recipe.N2RearUseOpen)
                        {
                            if (DoN2PurgeOpen(LOADPORT_ID.RIGHT, N2_VALVE_ID.REAR, _procMain.ProcJobs._procLoadport._RightFoupInfo.N2Recipe.N2FrontOpenSml,
                                _procMain.ProcJobs._procLoadport._RightFoupInfo.N2Recipe.N2RearOpenSml) == _FALSE)
                            {
                                strMsg = "N2 Purge Right Rear Open Fail(Device2)";
                                IsError = true;
                                ErrorDescription = strMsg;
                                _procMain.SendGemError("[Right Loadport] " + strMsg, 256);
                                _procMain.ProcJobs._doAbortAutorunThr = true;
                            }
                        }
                    }
                }
            }
        }

        public RETURN_CODE DoN2PurgeOpen(LOADPORT_ID loadportId, N2_VALVE_ID valveId, float fFront, float fRear)
        {
            CHirataLoadPort loadportCtrl = null;

            if (loadportId == LOADPORT_ID.LEFT)
                loadportCtrl = LoadPortLeft;
            else if (loadportId == LOADPORT_ID.RIGHT)
                loadportCtrl = LoadPortRight;

            if (_procMain.ProcJobs.bDryRun)
            {
                loadportCtrl.IsLoaded = false;
                loadportCtrl.IsUnloaded = false;
                SetCurrN2Lpm(loadportId, LOADPORT_N2_STATES.N2_VALVE_OPEN);

                return _TRUE;
            }

            while (true)
            {
                if (loadportId == LOADPORT_ID.LEFT)
                {
                    if (!_isStatusStartLpmLeft)
                        break;
                }
                else
                {
                    if (!_isStatusStartLpmRight)
                        break;
                }
            }

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = true;
            else
                _isSendStartLpmRight = true;

            string sRet = string.Empty;

            loadportCtrl.ErrMsg = string.Empty;

            if (_currN2Lpm[(int)loadportId] == LOADPORT_N2_STATES.NONE)
            {
                //set loaded command
                sRet = loadportCtrl.CmdClampClose(loadportId, 30000, true);
                //check result
                if (sRet != string.Empty)
                {
                    IsError = true;
                    ErrorDescription = sRet;
                    return _FALSE;
                }
            }

            //set loaded command
            sRet = loadportCtrl.CmdN2NozzleUp(loadportId, 30000, true);
            //check result
            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            if (loadportId == LOADPORT_ID.LEFT)
            {
                sRet = LpmN2LeftFront.WriteSetPoint(fFront);
                //check result
                if (sRet != string.Empty)
                {
                    IsError = true;
                    ErrorDescription = sRet;
                    return _FALSE;
                }

                sRet = LpmN2LeftRear.WriteSetPoint(fRear);
                //check result
                if (sRet != string.Empty)
                {
                    IsError = true;
                    ErrorDescription = sRet;
                    return _FALSE;
                }
            }
            else
            {
                sRet = LpmN2RightFront.WriteSetPoint(fFront);
                //check result
                if (sRet != string.Empty)
                {
                    IsError = true;
                    ErrorDescription = sRet;
                    return _FALSE;
                }

                sRet = LpmN2RightRear.WriteSetPoint(fRear);
                //check result
                if (sRet != string.Empty)
                {
                    IsError = true;
                    ErrorDescription = sRet;
                    return _FALSE;
                }
            }

            if (valveId == N2_VALVE_ID.ALL)
            {
                //set loaded command
                sRet = loadportCtrl.CmdN2ValveAllOpen(loadportId, 30000, true);

                //check result
                if (sRet != string.Empty)
                {
                    IsError = true;
                    ErrorDescription = sRet;
                    return _FALSE;
                }
            }
            else
            {
                //set loaded command
                sRet = loadportCtrl.CmdN2ValveEachOpen(loadportId, N2_VALVE_ID.MAIN, 30000, true);

                //check result
                if (sRet != string.Empty)
                {
                    IsError = true;
                    ErrorDescription = sRet;
                    return _FALSE;
                }

                //set loaded command
                sRet = loadportCtrl.CmdN2ValveEachOpen(loadportId, valveId, 30000, true);

                //check result
                if (sRet != string.Empty)
                {
                    IsError = true;
                    ErrorDescription = sRet;
                    return _FALSE;
                }
            }

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = false;
            else
                _isSendStartLpmRight = false;

            //check result
            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            SetCurrN2Lpm(loadportId, LOADPORT_N2_STATES.N2_VALVE_OPEN);
            loadportCtrl.IsRunning = true;

            return _TRUE;
        }

        public RETURN_CODE DoN2PurgeClose(LOADPORT_ID loadportId)
        {
            CHirataLoadPort loadportCtrl = null;

            if (loadportId == LOADPORT_ID.LEFT)
                loadportCtrl = LoadPortLeft;
            else if (loadportId == LOADPORT_ID.RIGHT)
                loadportCtrl = LoadPortRight;

            if (_procMain.ProcJobs.bDryRun)
            {
                loadportCtrl.IsLoaded = false;
                loadportCtrl.IsUnloaded = false;
                SetCurrN2Lpm(loadportId, LOADPORT_N2_STATES.CLAMP);

                return _TRUE;
            }

            string sRet = string.Empty;

            loadportCtrl.ErrMsg = string.Empty;

            if (_currN2Lpm[(int)loadportId] == LOADPORT_N2_STATES.N2_VALVE_OPEN)
            {
                //set loaded command
                sRet = loadportCtrl.CmdN2ValveClose(loadportId, 30000, true);
                //check result
                if (sRet != string.Empty)
                {
                    IsError = true;
                    ErrorDescription = sRet;
                    return _FALSE;
                }
            }

            //set loaded command
            sRet = loadportCtrl.CmdN2NozzleDown(loadportId, 30000, true);

            //check result
            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            SetCurrN2Lpm(loadportId, LOADPORT_N2_STATES.CLAMP);

            return _TRUE;
        }

        public RETURN_CODE DoN2NozzleUp(LOADPORT_ID loadportId)
        {
            CHirataLoadPort loadportCtrl = null;

            if (loadportId == LOADPORT_ID.LEFT)
                loadportCtrl = LoadPortLeft;
            else if (loadportId == LOADPORT_ID.RIGHT)
                loadportCtrl = LoadPortRight;

            if (_procMain.ProcJobs.bDryRun)
            {
                loadportCtrl.IsLoaded = false;
                loadportCtrl.IsUnloaded = false;
                SetCurrN2Lpm(loadportId, LOADPORT_N2_STATES.N2_VALVE_UP);

                return _TRUE;
            }

            while (true)
            {
                if (loadportId == LOADPORT_ID.LEFT)
                {
                    if (!_isStatusStartLpmLeft)
                        break;
                }
                else
                {
                    if (!_isStatusStartLpmRight)
                        break;
                }
            }

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = true;
            else
                _isSendStartLpmRight = true;

            string sRet = string.Empty;

            loadportCtrl.ErrMsg = string.Empty;

            if (_currN2Lpm[(int)loadportId] == LOADPORT_N2_STATES.NONE)
            {
                //set loaded command
                sRet = loadportCtrl.CmdClampClose(loadportId, 30000, true);
                //check result
                if (sRet != string.Empty)
                {
                    IsError = true;
                    ErrorDescription = sRet;
                    return _FALSE;
                }
            }

            //set loaded command
            sRet = loadportCtrl.CmdN2NozzleUp(loadportId, 30000, true);
            //check result
            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = false;
            else
                _isSendStartLpmRight = false;

            //check result
            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            SetCurrN2Lpm(loadportId, LOADPORT_N2_STATES.N2_VALVE_UP);
            loadportCtrl.IsRunning = true;

            return _TRUE;
        }

        public RETURN_CODE DoN2NozzleDown(LOADPORT_ID loadportId)
        {
            CHirataLoadPort loadportCtrl = null;

            if (loadportId == LOADPORT_ID.LEFT)
                loadportCtrl = LoadPortLeft;
            else if (loadportId == LOADPORT_ID.RIGHT)
                loadportCtrl = LoadPortRight;

            if (_procMain.ProcJobs.bDryRun)
            {
                loadportCtrl.IsLoaded = false;
                loadportCtrl.IsUnloaded = false;
                SetCurrN2Lpm(loadportId, LOADPORT_N2_STATES.CLAMP);

                return _TRUE;
            }

            while (true)
            {
                if (loadportId == LOADPORT_ID.LEFT)
                {
                    if (!_isStatusStartLpmLeft)
                        break;
                }
                else
                {
                    if (!_isStatusStartLpmRight)
                        break;
                }
            }

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = true;
            else
                _isSendStartLpmRight = true;

            string sRet = string.Empty;

            loadportCtrl.ErrMsg = string.Empty;

            if (_currN2Lpm[(int)loadportId] == LOADPORT_N2_STATES.N2_VALVE_OPEN)
            {
                //set loaded command
                sRet = loadportCtrl.CmdN2ValveClose(loadportId, 30000, true);
                //check result
                if (sRet != string.Empty)
                {
                    IsError = true;
                    ErrorDescription = sRet;
                    return _FALSE;
                }
            }

            //set loaded command
            sRet = loadportCtrl.CmdN2NozzleDown(loadportId, 30000, true);

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = false;
            else
                _isSendStartLpmRight = false;

            //check result
            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            SetCurrN2Lpm(loadportId, LOADPORT_N2_STATES.CLAMP);
            loadportCtrl.IsRunning = true;

            return _TRUE;
        }

        public RETURN_CODE DoN2ValveOpen(LOADPORT_ID loadportId, N2_VALVE_ID valveId, float fFront, float fRear)
        {
            CHirataLoadPort loadportCtrl = null;

            if (loadportId == LOADPORT_ID.LEFT)
                loadportCtrl = LoadPortLeft;
            else if (loadportId == LOADPORT_ID.RIGHT)
                loadportCtrl = LoadPortRight;

            if (_procMain.ProcJobs.bDryRun)
            {
                loadportCtrl.IsLoaded = false;
                loadportCtrl.IsUnloaded = false;
                SetCurrN2Lpm(loadportId, LOADPORT_N2_STATES.N2_VALVE_OPEN);

                return _TRUE;
            }

            while (true)
            {
                if (loadportId == LOADPORT_ID.LEFT)
                {
                    if (!_isStatusStartLpmLeft)
                        break;
                }
                else
                {
                    if (!_isStatusStartLpmRight)
                        break;
                }
            }

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = true;
            else
                _isSendStartLpmRight = true;

            string sRet = string.Empty;

            loadportCtrl.ErrMsg = string.Empty;

            if (_currN2Lpm[(int)loadportId] != LOADPORT_N2_STATES.N2_VALVE_UP)
            {
                //set loaded command
                sRet = loadportCtrl.CmdN2NozzleUp(loadportId, 30000, true);
                //check result
                if (sRet != string.Empty)
                {
                    IsError = true;
                    ErrorDescription = sRet;
                    return _FALSE;
                }
            }

            sRet = LpmN2LeftFront.WriteSetPoint(fFront);
            //check result
            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            sRet = LpmN2LeftRear.WriteSetPoint(fRear);
            //check result
            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            if (valveId == N2_VALVE_ID.ALL)
            {
                //set loaded command
                sRet = loadportCtrl.CmdN2ValveAllOpen(loadportId, 30000, true);

                //check result
                if (sRet != string.Empty)
                {
                    IsError = true;
                    ErrorDescription = sRet;
                    return _FALSE;
                }
            }
            else
            {
                //set loaded command
                sRet = loadportCtrl.CmdN2ValveEachOpen(loadportId, N2_VALVE_ID.MAIN, 30000, true);

                //check result
                if (sRet != string.Empty)
                {
                    IsError = true;
                    ErrorDescription = sRet;
                    return _FALSE;
                }

                //set loaded command
                sRet = loadportCtrl.CmdN2ValveEachOpen(loadportId, valveId, 30000, true);

                //check result
                if (sRet != string.Empty)
                {
                    IsError = true;
                    ErrorDescription = sRet;
                    return _FALSE;
                }
            }

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = false;
            else
                _isSendStartLpmRight = false;

            //check result
            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            SetCurrN2Lpm(loadportId, LOADPORT_N2_STATES.N2_VALVE_OPEN);
            loadportCtrl.IsRunning = true;

            return _TRUE;
        }

        public RETURN_CODE DoN2ValveClose(LOADPORT_ID loadportId)
        {
            CHirataLoadPort loadportCtrl = null;

            if (loadportId == LOADPORT_ID.LEFT)
                loadportCtrl = LoadPortLeft;
            else if (loadportId == LOADPORT_ID.RIGHT)
                loadportCtrl = LoadPortRight;

            if (_procMain.ProcJobs.bDryRun)
            {
                loadportCtrl.IsLoaded = false;
                loadportCtrl.IsUnloaded = false;
                SetCurrN2Lpm(loadportId, LOADPORT_N2_STATES.N2_VALVE_UP);

                return _TRUE;
            }

            while (true)
            {
                if (loadportId == LOADPORT_ID.LEFT)
                {
                    if (!_isStatusStartLpmLeft)
                        break;
                }
                else
                {
                    if (!_isStatusStartLpmRight)
                        break;
                }
            }

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = true;
            else
                _isSendStartLpmRight = true;
            
            loadportCtrl.ErrMsg = string.Empty;

            //set loaded command
            string sRet = loadportCtrl.CmdN2ValveClose(loadportId, 30000, true);

            if (loadportId == LOADPORT_ID.LEFT)
                _isSendStartLpmLeft = false;
            else
                _isSendStartLpmRight = false;

            //check result
            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            SetCurrN2Lpm(loadportId, LOADPORT_N2_STATES.N2_VALVE_UP);
            loadportCtrl.IsRunning = true;

            return _TRUE;
        }

        public SLOT_STATUS[] GetLoadportMapFromLpm(LOADPORT_ID loadportID)
        {
            var numSlots = 25;
            SLOT_STATUS[] lpmMap = null;

            switch (loadportID)
            {
                case LOADPORT_ID.LEFT:
                    while (true)
                    {
                        if (!_isStatusStartLpmLeft)
                            break;
                    }

                    _isSendStartLpmLeft = true;

                    if (LoadPortLeft.CmdGetMapData(loadportID, 3000, numSlots, true) != string.Empty)
                    {
                        _isSendStartLpmLeft = false;
                        return null;
                    }                        

                    if (LoadPortLeft.MapData == null)
                    {
                        _isSendStartLpmLeft = false;
                        return null;
                    }                        

                    lpmMap = new SLOT_STATUS[numSlots];
                    for (int i = 0; i < numSlots; i++)
                        lpmMap[i] = GetSlotStatus(LoadPortLeft.MapData[i]);

                    _isSendStartLpmLeft = false;
                    break;

                case LOADPORT_ID.RIGHT:
                    while (true)
                    {
                        if (!_isStatusStartLpmRight)
                            break;
                    }

                    _isSendStartLpmRight = true;

                    if (LoadPortRight.CmdGetMapData(loadportID, 3000, numSlots, true) != string.Empty)
                    {
                        _isSendStartLpmRight = false;
                        return null;
                    }

                    if (LoadPortRight.MapData == null)
                    {
                        _isSendStartLpmRight = false;
                        return null;
                    }

                    lpmMap = new SLOT_STATUS[numSlots];
                    for (int i = 0; i < numSlots; i++)
                        lpmMap[i] = GetSlotStatus(LoadPortRight.MapData[i]);

                    _isSendStartLpmRight = false;
                    break;
            }

            return lpmMap;
        }

        private SLOT_STATUS GetSlotStatus(LDP_MAPSTATE slotStt)
        {
            var retVal = SLOT_STATUS.NO_WAFER;
            switch (slotStt)
            {
                case LDP_MAPSTATE.Empty:
                case LDP_MAPSTATE.PosErr:
                    retVal = SLOT_STATUS.NO_WAFER;
                    break;

                case LDP_MAPSTATE.InWafer:
                    retVal = SLOT_STATUS.IN_WAFER;
                    break;

                case LDP_MAPSTATE.Cross:
                    retVal = SLOT_STATUS.WAFER_CROSS;
                    break;

                case LDP_MAPSTATE.ThicknessLow:
                case LDP_MAPSTATE.ThicknessOvr:
                    retVal = SLOT_STATUS.WAFER_DOUBLE;
                    break;
            }
            return retVal;
        }
        #endregion </Loadport>

        #region <Robot>
        private SLOT_STATUS[] GetLoadportMapFromGridView(LOADPORT_ID loadportID, bool isManualMode)
        {
            Telerik.WinControls.UI.RadGridView gridView = null;
            if(isManualMode) gridView = _procMain.FormManual.GetGridViewObject(loadportID);
            else             gridView = _procMain.FormJobs._frmJobsMain.GetGridViewObject(loadportID);

            var numElements = gridView.RowCount;

            var slotStt = new SLOT_STATUS[numElements];
            try
            {
                slotStt = WinFormUtils.GetWaferSlotStt(gridView);
                //if (_procMain.ProcJobs.bDryRun)
                //{
                //    for (int i = 0; i < slotStt.Length; i++)
                //    {
                //        slotStt[i] = SLOT_STATUS.IN_WAFER;
                //    }
                //}

                return slotStt;
            }
            catch
            {
                return null;
            }
        }

        private RETURN_CODE CheckReadyRobotStageID(ROBOT_STAGES_NAME stageName)
        {
            if (_procMain.ProcJobs.bDryRun) return _TRUE;

            switch (stageName)
            {
                case ROBOT_STAGES_NAME.LOADPORT_LEFT:
                    if (!LoadPortLeft.IsLoaded || LoadPortLeft.IsUnloaded || _currPosLpm[(int)LOADPORT_ID.LEFT] == LOADPORT_POS_STATES.UNLOADED)
                    {
                        IsError = true;
                        ErrorDescription = "Loadport " + stageName.ToString() + "  is not loaded";
                        return _FALSE;
                    }
                    break;

                case ROBOT_STAGES_NAME.LOADPORT_RIGHT:
                    if (!LoadPortRight.IsLoaded || LoadPortRight.IsUnloaded || _currPosLpm[(int)LOADPORT_ID.RIGHT] == LOADPORT_POS_STATES.UNLOADED)
                    {
                        IsError = true;
                        ErrorDescription = "Loadport " + stageName.ToString() + "  is not loaded";
                        return _FALSE;
                    }
                    break;

                case ROBOT_STAGES_NAME.MEASUREMENT_WBS1:
                    if (!Motion.IsInitialized)
                    {
                        IsError = true;
                        ErrorDescription = stageName.ToString() + "  Error";
                        return _FALSE;
                    }

                    if (_currPosMeasurement[(int)MEASUREMENT_ID.WBS1] != MEASUREMENT_POS_STATES.READY)
                    {
                        IsError = true;
                        ErrorDescription = stageName.ToString() + "  is not Ready";
                        return _FALSE;
                    }
                    break;

                case ROBOT_STAGES_NAME.MEASUREMENT_WBS2:
                    if (!Motion.IsInitialized)
                    {
                        IsError = true;
                        ErrorDescription = stageName.ToString() + "  Error";
                        return _FALSE;
                    }

                    if (_currPosMeasurement[(int)MEASUREMENT_ID.WBS2] != MEASUREMENT_POS_STATES.READY)
                    {
                        IsError = true;
                        ErrorDescription = stageName.ToString() + "  is not Ready";
                        return _FALSE;
                    }
                    break;

                case ROBOT_STAGES_NAME.MEASUREMENT_MLC:
                    if (!Motion.IsInitialized)
                    {
                        IsError = true;
                        ErrorDescription = stageName.ToString() + "  Error";
                        return _FALSE;
                    }

                    if (_currPosMeasurement[(int)MEASUREMENT_ID.MLC] != MEASUREMENT_POS_STATES.READY)
                    {
                        IsError = true;
                        ErrorDescription = stageName.ToString() + "  is not Ready";
                        return _FALSE;
                    }
                    break;
            }
            return _TRUE;
        }

        public RETURN_CODE CheckPreGetWafer(ROBOT_STAGES_NAME srcStage, int slotId, bool isManualMode, FoupInfo foupInfo = null, bool[] listCheckedSlots = null)
        {
            if (!CheckOpenedADevice(DEVICE_MODULE_ID.ROBOT_ARM))
            {
                IsError = true;
                ErrorDescription = "Not connected to the device.";
                return _FALSE;
            }

            var retVal = _TRUE;
            SLOT_STATUS[] slotsStts = null;
            bool isChecked = false;

            if (listCheckedSlots != null)
            {
                isChecked = listCheckedSlots[slotId - 1];
                if (!isChecked)
                    return _FALSE;
            }

            switch (srcStage)
            {
                case ROBOT_STAGES_NAME.LOADPORT_LEFT:
                    if(foupInfo == null)    slotsStts = GetLoadportMapFromGridView(LOADPORT_ID.LEFT, isManualMode);
                    else                    slotsStts = foupInfo.Mapdata;

                    if (slotsStts[slotId - 1] != SLOT_STATUS.IN_WAFER || (foupInfo != null && foupInfo.WaferList[slotId - 1] != null && foupInfo.WaferList[slotId - 1].MeasureOK == 1))
                    {
                        if (slotsStts[slotId - 1] == SLOT_STATUS.WAFER_DOUBLE)
                        {
                            IsError = true;
                            ErrorDescription = "There is a double wafer in slot: " + slotId;
                            return _FALSE;
                        }
                        else
                        {
                            //IsError = true;
                            //ErrorDescription = "There is no correct wafer in slot: " + slotId;
                            return _FALSE;
                        }
                    }

                    if (_currPosLpm[(int)LOADPORT_ID.LEFT] != LOADPORT_POS_STATES.LOADED)
                    {
                        IsError = true;
                        ErrorDescription = "Left Loadport is not Loaded.";
                        return _FALSE;
                    }

                    break;

                case ROBOT_STAGES_NAME.LOADPORT_RIGHT:
                    if (foupInfo == null)   slotsStts = GetLoadportMapFromGridView(LOADPORT_ID.RIGHT, isManualMode);
                    else                    slotsStts = foupInfo.Mapdata;

                    if (slotsStts[slotId - 1] != SLOT_STATUS.IN_WAFER || (foupInfo != null && foupInfo.WaferList[slotId - 1] != null && foupInfo.WaferList[slotId - 1].MeasureOK == 1))
                    {
                        // Check double
                        if (slotsStts[slotId - 1] == SLOT_STATUS.WAFER_DOUBLE)
                        {
                            IsError = true;
                            ErrorDescription = "There is a double wafer in slot: " + slotId;
                            return _FALSE;
                        }
                        else
                        {
                            //IsError = true;
                            //ErrorDescription = "There is a double wafer in slot: " + slotId;
                            return _FALSE;
                        }

                    }

                    if (_currPosLpm[(int)LOADPORT_ID.RIGHT] != LOADPORT_POS_STATES.LOADED)
                    {
                        IsError = true;
                        ErrorDescription = "Right Loadport is not Loaded.";
                        return _FALSE;
                    }

                    break;

                case ROBOT_STAGES_NAME.MEASUREMENT_WBS1:
                    if (_currWaferPosMeasurement[(int)MEASUREMENT_ID.WBS1] != WAFER_POS_STATUS.ON_WAFER)
                    {
                        IsError = true;
                        ErrorDescription = "Current wafer pos is in: " + _currWaferPosMeasurement[(int)MEASUREMENT_ID.WBS1].ToString();
                        retVal = _FALSE;
                    }
                    break;

                case ROBOT_STAGES_NAME.MEASUREMENT_MSC:
                    if (_currWaferPosMeasurement[(int)MEASUREMENT_ID.MSC] != WAFER_POS_STATUS.ON_WAFER)
                    {
                        IsError = true;
                        ErrorDescription = "Current wafer pos is in: " + _currWaferPosMeasurement[(int)MEASUREMENT_ID.MSC].ToString();
                        retVal = _FALSE;
                    }
                    break;

                case ROBOT_STAGES_NAME.MEASUREMENT_WBS2:
                    if (_currWaferPosMeasurement[(int)MEASUREMENT_ID.WBS2] != WAFER_POS_STATUS.ON_WAFER)
                    {
                        IsError = true;
                        ErrorDescription = "Current wafer pos is in: " + _currWaferPosMeasurement[(int)MEASUREMENT_ID.WBS2].ToString();
                        retVal = _FALSE;
                    }
                    break;

                case ROBOT_STAGES_NAME.MEASUREMENT_MLC:
                    if (_currWaferPosMeasurement[(int)MEASUREMENT_ID.MLC] != WAFER_POS_STATUS.ON_WAFER)
                    {
                        IsError = true;
                        ErrorDescription = "Current wafer pos is in: " + _currWaferPosMeasurement[(int)MEASUREMENT_ID.MLC].ToString();
                        retVal = _FALSE;
                    }
                    break;
            }
            return retVal;
        }

        private RETURN_CODE CheckPrePutWafer(ROBOT_STAGES_NAME destStage, int slotId, bool isManualMode)
        {
            if (isManualMode)
                return _TRUE;
            
            SLOT_STATUS[] slotStt = null;
            switch (destStage)
            {
                case ROBOT_STAGES_NAME.LOADPORT_LEFT:
                    slotStt = GetLoadportMapFromGridView(LOADPORT_ID.LEFT, isManualMode);
                    if (slotStt[slotId - 1] != SLOT_STATUS.NO_WAFER)
                    {
                        IsError = true;
                        ErrorDescription = "There is a wafer in slot: " + slotId;
                        return _FALSE;
                    }

                    if (_currPosLpm[(int)LOADPORT_ID.LEFT] != LOADPORT_POS_STATES.LOADED)
                    {
                        IsError = true;
                        ErrorDescription = "Left Loadport is not Loaded.";
                        return _FALSE;
                    }

                    break;

                case ROBOT_STAGES_NAME.LOADPORT_RIGHT:
                    slotStt = GetLoadportMapFromGridView(LOADPORT_ID.RIGHT, isManualMode);
                    if (slotStt[slotId - 1] != SLOT_STATUS.NO_WAFER)
                    {
                        IsError = true;
                        ErrorDescription = "There is a wafer in slot: " + slotId;
                        return _FALSE;
                    }

                    if (_currPosLpm[(int)LOADPORT_ID.RIGHT] != LOADPORT_POS_STATES.LOADED)
                    {
                        IsError = true;
                        ErrorDescription = "Right Loadport is not Loaded.";
                        return _FALSE;
                    }

                    break;

                case ROBOT_STAGES_NAME.MEASUREMENT_WBS1:
                    if (_currWaferPosMeasurement[(int)MEASUREMENT_ID.WBS1] == WAFER_POS_STATUS.ON_WAFER)
                    {
                        IsError = true;
                        ErrorDescription = "Wafer is already on Wbs1 Chamber!";
                        return _FALSE;
                    }
                    break;

                case ROBOT_STAGES_NAME.MEASUREMENT_MSC:
                    if (_currWaferPosMeasurement[(int)MEASUREMENT_ID.MSC] == WAFER_POS_STATUS.ON_WAFER)
                    {
                        IsError = true;
                        ErrorDescription = "Wafer is already on Msc Chamber!";
                        return _FALSE;
                    }
                    break;

                case ROBOT_STAGES_NAME.MEASUREMENT_WBS2:
                    if (_currWaferPosMeasurement[(int)MEASUREMENT_ID.WBS2] == WAFER_POS_STATUS.ON_WAFER)
                    {
                        IsError = true;
                        ErrorDescription = "Wafer is already on Wbs2 Chamber!";
                        return _FALSE;
                    }
                    break;

                case ROBOT_STAGES_NAME.MEASUREMENT_MLC:
                    if (_currWaferPosMeasurement[(int)MEASUREMENT_ID.MLC] == WAFER_POS_STATUS.ON_WAFER)
                    {
                        IsError = true;
                        ErrorDescription = "Wafer is already on Mlc Chamber!";
                        return _FALSE;
                    }
                    break;
            }
            return _TRUE;
        }

        private RETURN_CODE AssignWaferPosAfterGet(ROBOT_STAGES_NAME stageSrc, ROBOT_ARM_ID ArmId)
        {
            try
            {
                _currPosRobot[(int)ArmId] = ROBOT_POS_STATES.GET;
                _currWaferPosRobot[(int)ArmId] = WAFER_POS_STATUS.ON_WAFER;

                switch (stageSrc)
                {
                    case ROBOT_STAGES_NAME.LOADPORT_LEFT:
                        _currWaferPosLpm[(int)LOADPORT_ID.LEFT] = WAFER_POS_STATUS.NONE;
                        break;
                    case ROBOT_STAGES_NAME.LOADPORT_RIGHT:
                        _currWaferPosLpm[(int)LOADPORT_ID.RIGHT] = WAFER_POS_STATUS.NONE;
                        break;
                    case ROBOT_STAGES_NAME.MEASUREMENT_WBS1:
                        _currWaferPosMeasurement[(int)MEASUREMENT_ID.WBS1] = WAFER_POS_STATUS.NONE;
                        break;
                    case ROBOT_STAGES_NAME.MEASUREMENT_MSC:
                        _currWaferPosMeasurement[(int)MEASUREMENT_ID.MSC] = WAFER_POS_STATUS.NONE;
                        break;
                    case ROBOT_STAGES_NAME.MEASUREMENT_WBS2:
                        _currWaferPosMeasurement[(int)MEASUREMENT_ID.WBS2] = WAFER_POS_STATUS.NONE;
                        break;
                    case ROBOT_STAGES_NAME.MEASUREMENT_MLC:
                        _currWaferPosMeasurement[(int)MEASUREMENT_ID.MLC] = WAFER_POS_STATUS.NONE;
                        break;
                    default:
                        return _FALSE;
                }
                return _TRUE;
            }
            catch 
            {
                IsError = true;
                ErrorDescription = "Assign WaferPos After Get Error.";
                return _FALSE;
            }
        }

        private RETURN_CODE AssignWaferPosAfterPut(ROBOT_STAGES_NAME stageDest, ROBOT_ARM_ID ArmId)
        {
            try
            {
                _currPosRobot[(int)ArmId] = ROBOT_POS_STATES.PUT;
                _currWaferPosRobot[(int)ArmId] = WAFER_POS_STATUS.NONE;

                switch (stageDest)
                {
                    case ROBOT_STAGES_NAME.LOADPORT_LEFT:
                        _currWaferPosLpm[(int)LOADPORT_ID.LEFT] = WAFER_POS_STATUS.ON_WAFER;
                        break;
                    case ROBOT_STAGES_NAME.LOADPORT_RIGHT:
                        _currWaferPosLpm[(int)LOADPORT_ID.RIGHT] = WAFER_POS_STATUS.ON_WAFER;
                        break;
                    case ROBOT_STAGES_NAME.MEASUREMENT_WBS1:
                        _currWaferPosMeasurement[(int)MEASUREMENT_ID.WBS1] = WAFER_POS_STATUS.ON_WAFER;
                        break;
                    case ROBOT_STAGES_NAME.MEASUREMENT_MSC:
                        _currWaferPosMeasurement[(int)MEASUREMENT_ID.MSC] = WAFER_POS_STATUS.ON_WAFER;
                        break;
                    case ROBOT_STAGES_NAME.MEASUREMENT_WBS2:
                        _currWaferPosMeasurement[(int)MEASUREMENT_ID.WBS2] = WAFER_POS_STATUS.ON_WAFER;
                        break;
                    case ROBOT_STAGES_NAME.MEASUREMENT_MLC:
                        _currWaferPosMeasurement[(int)MEASUREMENT_ID.MLC] = WAFER_POS_STATUS.ON_WAFER;
                        break;
                    default:
                        return _FALSE;
                }
                return _TRUE;
            }
            catch
            {
                return _FALSE;
            }
        }

        public void SetMeasurementWaferIn(MEASUREMENT_ID mId, WAFER_POS_STATUS status)
        {
            _currWaferPosMeasurement[(int)mId] = status;
        }

        public WAFER_POS_STATUS GetMeasurementWaferIn(MEASUREMENT_ID mId)
        {
            return _currWaferPosMeasurement[(int)mId];
        }

        public RETURN_CODE MoveArmRobot(ROBOT_STAGES_NAME srcStage, int srcSlot, ROBOT_STAGES_NAME destStage, int destSlot, ROBOT_ARM_ID ArmId, bool isManualMode)
        {
            var strMsg = string.Empty;

            RobotArm.ClearErr();

            //check slot number
            if ((srcSlot == 0) || (destSlot == 0))
            {
                IsError = true;
                ErrorDescription = "Invalid slot number.";
                return _FALSE;
            }

            if (CheckReadyRobotStageID(srcStage) == _FALSE || _isError)
                return _FALSE;

            if (CheckReadyRobotStageID(destStage) == _FALSE || _isError)
                return _FALSE;

            var sSrcName = GetStageName(srcStage);
            var sDestName = GetStageName(destStage);

            //check stage location
            if (srcStage == destStage)
            {
                IsError = true;
                ErrorDescription = "Wafer cannot move to the same stage.";
                return _FALSE;
            }
            // Check Slot
            if (CheckPreGetWafer(srcStage, srcSlot, isManualMode) == _FALSE || _isError)
                return _FALSE;

            // Check Slot
            if (CheckPrePutWafer(destStage, destSlot, isManualMode) == _FALSE || _isError)
                return _FALSE;
            
            var sRet = string.Empty;
            if (sRet == string.Empty)
            {
                // Check on Arm
                if (CheckIsWaferOnArm(ArmId) != "")
                    _currWaferPosRobot[(int)ArmId] = WAFER_POS_STATUS.ON_WAFER;

                if (_currWaferPosRobot[(int)ArmId] == WAFER_POS_STATUS.ON_WAFER)
                {
                    IsError = true;
                    ErrorDescription = "Wafer is already on ARM!";
                    return _FALSE;
                }

                // Get Wafer
                var stageIdSrc = GetRobotStageVal(srcStage);
                sRet = RobotArm.TakeWaferAStage(stageIdSrc, srcSlot, ArmId);

                if(srcStage == ROBOT_STAGES_NAME.MEASUREMENT_MSC)
                    WriteRecovery(MOVE_MODULE_ID.MSC, "NO_WAFER");

                if (sRet != string.Empty)
                {
                    IsError = true;
                    ErrorDescription = sRet;
                    return _FALSE;
                }

                if (AssignWaferPosAfterGet(srcStage, ArmId) == _FALSE || _isError)
                    return _FALSE;

                // Check on arm
                if (CheckIsWaferOnArm(ArmId) == "" || _currWaferPosRobot[(int)ArmId] != WAFER_POS_STATUS.ON_WAFER)
                {
                    IsError = true;
                    ErrorDescription = "Wafer is not in ARM to put!";
                    return _FALSE;
                }

                var stageIdDest = GetRobotStageVal(destStage);
                sRet = RobotArm.PutWaferToStage(stageIdDest, destSlot, ArmId);

                if (destStage == ROBOT_STAGES_NAME.MEASUREMENT_MSC)
                    WriteRecovery(MOVE_MODULE_ID.MSC, "CHECK_WAFER");

                if (sRet != string.Empty)
                {
                    IsError = true;
                    ErrorDescription = sRet;
                    return _FALSE;
                }

                if (AssignWaferPosAfterPut(destStage, ArmId) == _FALSE || _isError)
                    return _FALSE;

                _currWaferPosRobot[(int)ArmId] = WAFER_POS_STATUS.NONE;
            }
            return _TRUE;
        }

        public RETURN_CODE ApproachRobot(ROBOT_STAGES_NAME stageName, int destSlot, ROBOT_ARM_ID ArmId)
        {
            if (!CheckOpenedADevice(DEVICE_MODULE_ID.ROBOT_ARM))
            {
                IsError = true;
                ErrorDescription = "Not connected to the device.";
                return _FALSE;
            }

            if (destSlot == 0)
            {
                IsError = true;
                ErrorDescription = "Invalid slot number.";
                return _FALSE;
            }

            var strErr = string.Empty;
            var stageIdDest = GetRobotStageVal(stageName);
            if (!_procMain.ProcJobs.bDryRun)
                strErr = RobotArm.ApproachToAStage(stageIdDest, destSlot, ArmId);
            
            if (strErr != string.Empty)
            {
                IsError = true;
                ErrorDescription = strErr;
                return _FALSE;
            }

            return _TRUE;
        }

        public RETURN_CODE TakeWaferFromASrc(ROBOT_STAGES_NAME srcStage, int srcSlot, ROBOT_ARM_ID ArmId, bool isManualMode, FoupInfo foupInfo = null)
        {
            if (!CheckOpenedADevice(DEVICE_MODULE_ID.ROBOT_ARM))
            {
                IsError = true;
                ErrorDescription = "Not connected to the device.";
                return _FALSE;
            }
            if (srcSlot == 0)
            {
                IsError = true;
                ErrorDescription = "Invalid slot number.";
                return _FALSE;
            }

            // Check robot stage is ready pos or not``
            if (CheckReadyRobotStageID(srcStage) == _FALSE)
                return _FALSE;

            var sSrcName = GetStageName(srcStage);
            if (srcStage == ROBOT_STAGES_NAME.MEASUREMENT_WBS1 || srcStage == ROBOT_STAGES_NAME.MEASUREMENT_MSC || srcStage == ROBOT_STAGES_NAME.MEASUREMENT_WBS2 || srcStage == ROBOT_STAGES_NAME.MEASUREMENT_MLC)
                srcSlot = 1;

            if (CheckPreGetWafer(srcStage, srcSlot, isManualMode, foupInfo) == _FALSE || _isError)
                return _FALSE;

            // Check on Arm
            if (CheckIsWaferOnArm(ArmId) != "")   _currWaferPosRobot[(int)ArmId] = WAFER_POS_STATUS.ON_WAFER;
            else                                  _currWaferPosRobot[(int)ArmId] = WAFER_POS_STATUS.NONE;

            if (_currWaferPosRobot[(int)ArmId] == WAFER_POS_STATUS.ON_WAFER)
            {
                IsError = true;
                ErrorDescription = "Wafer is already on ARM!";
                return _FALSE;
            }

            var strErr = string.Empty;
            var stageVal = GetRobotStageVal(srcStage);

            if (!_procMain.ProcJobs.bDryRun)
                strErr = RobotArm.TakeWaferAStage(stageVal, srcSlot, ArmId);

            if (strErr != string.Empty)
            {
                IsError = true;
                ErrorDescription = strErr;
                return _FALSE;
            }
            else
                return AssignWaferPosAfterGet(srcStage, ArmId);
        }

        public RETURN_CODE PutWaferToADest(ROBOT_STAGES_NAME destStage, int destSlot, ROBOT_ARM_ID ArmId, bool isManualMode)
        {
            if (!CheckOpenedADevice(DEVICE_MODULE_ID.ROBOT_ARM))
            {
                IsError = true;
                ErrorDescription = "Not connected to the device.";
                return _FALSE;
            }

            // Check robot stage is ready pos or not
            if (CheckReadyRobotStageID(destStage) == _FALSE)
                return _FALSE;

            if (destSlot == 0)
            {
                IsError = true;
                ErrorDescription = "Invalid slot number.";
                return _FALSE;
            }

            var sDestName = GetStageName(destStage);
            if (CheckPrePutWafer(destStage, destSlot, isManualMode) == _FALSE)
                return _FALSE;

            // Check on Arm
            if (CheckIsWaferOnArm(ArmId) != "")
                _currWaferPosRobot[(int)ArmId] = WAFER_POS_STATUS.ON_WAFER;

            if (_currWaferPosRobot[(int)ArmId] != WAFER_POS_STATUS.ON_WAFER)
            {
                IsError = true;
                ErrorDescription = "Wafer is not in ARM to put!";
                return _FALSE;
            }

            var strErr = string.Empty;
            var stageIdDest = GetRobotStageVal(destStage);
              if (!_procMain.ProcJobs.bDryRun)
                strErr = RobotArm.PutWaferToStage(stageIdDest, destSlot, ArmId);

            if (strErr != string.Empty)
            {
                IsError = true;
                ErrorDescription = strErr;
                return _FALSE;
            }
            else
                return AssignWaferPosAfterPut(destStage, ArmId);
        }

        public RETURN_CODE CheckReviseValue(ref double revise_X, ref double revise_Y)
        {
            if (!CheckOpenedADevice(DEVICE_MODULE_ID.ROBOT_ARM))
            {
                IsError = true;
                ErrorDescription = "Not connected to the device.";
                return _FALSE;
            }

            var strErr = string.Empty;
            if (!_procMain.ProcJobs.bDryRun)
                strErr = RobotArm.RefAwcResultCmd();

            if (strErr != string.Empty)
            {
                IsError = true;
                ErrorDescription = strErr;
                return _FALSE;
            }

            revise_X = RobotArm.fAwcX;
            revise_Y = RobotArm.fAwcY;

            return _TRUE;
        }

        public RETURN_CODE StopRobotArm(bool isEmgStop)
        {
            if (!CheckOpenedADevice(DEVICE_MODULE_ID.ROBOT_ARM))
            {
                IsError = true;
                ErrorDescription = "Not connected to the device.";
                return _FALSE;
            }

            var retVal = string.Empty;
            if (isEmgStop)
                retVal = RobotArm.StopEmg();
            else
                retVal = RobotArm.Stop();

            return _TRUE;
        }

        public RETURN_CODE SetArmVacuum(SOLENOID_CHUCKING armVcc, ROBOT_ARM_ID ArmId)
        {
            var sRet = string.Empty;

            RobotArm.ClearErr();

            sRet = RobotArm.SetArmVacuum(armVcc, ArmId);
            
            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            //Thread.Sleep(100);

            //var armVccSolenoidChucking = SOLENOID_CHUCKING.ON;

            //if (GetArmSolenoidChucking(ref armVccSolenoidChucking, ArmId) == _FALSE || IsError)
            //    return _FALSE;

            return _TRUE;
        }

        public RETURN_CODE GetArmSolenoidChucking(ref SOLENOID_CHUCKING armVcc, ROBOT_ARM_ID ArmId)
        {
            var sRet = string.Empty;

            if (_procMain.ProcJobs.bDryRun) return _TRUE;

            RobotArm.ClearErr();

            sRet = RobotArm.GetArmSolenoidChucking(ref armVcc, ArmId);
            
            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }
            return _TRUE;
        }

        public RETURN_CODE SetSpeed(int nMoveSpeed, int nAwcSpeed)
        {
            var sRet = string.Empty;

            if (!RobotArm.IsDeviceOpened)
                return _TRUE;

            RobotArm.ClearErr();

            sRet = RobotArm.SetSpeed(nMoveSpeed);

            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            if (nMoveSpeed == nAwcSpeed)
                sRet = RobotArm.SetTransportMode(1);
            else
                sRet = RobotArm.SetTransportMode(0);

            if (sRet != string.Empty)
            {
                IsError = true;
                ErrorDescription = sRet;
                return _FALSE;
            }

            return _TRUE;
        }
        #endregion </Robot>

        #region <Motion>

        public RETURN_CODE MoveMlcOpenZ(double posZ, double speed, double acc, double dec, int timeout)
        {
            string actPos = string.Empty;
            string cmdPos = string.Empty;
            MOTION_STATUS status;

            if (_procMain.ProcJobs.bDryRun)
            {
                _currPosMeasurement[(int)MEASUREMENT_ID.MLC] = MEASUREMENT_POS_STATES.READY;
                return _TRUE;
            }

            if (!CheckOpenedADevice(DEVICE_MODULE_ID.MOTION))
            {
                IsError = true;
                ErrorDescription = "Not connected to the device.";
                return _FALSE;
            }

            var errMotion = Motion.MoveToMlcZ(posZ, speed, acc, dec, timeout);

            status = Motion.GetMotorStatus(AXIS.MLC_Z);

            if (errMotion != ErrCodeMotion.NONE && !status.bError)
            {
                IsError = true;
                ErrorDescription = Motion.ErrorDescription + "Motion Error : " + status.bError.ToString();
                return _FALSE;
            }

            Thread.Sleep(300);

            var uiTick = Win32.GetTickCount();
            bool jogSent = false; // jog 명령 보냈는지 여부

            while (true)
            {
                status = Motion.GetMotorStatus(AXIS.MLC_Z);
                var ready = Motion.GetAxisReady(AXIS.MLC_Z);
                bool bCapOpen = DioStates.D410_DI_MLC_Chamber_Cap_Up
                               && !DioStates.D411_DI_MLC_Chamber_Cap_Down
                               && status.bPositiveLimit;

                if (bCapOpen && ready)
                    break;

                if (!jogSent)
                {
                    // 조건 충족하지 못할 때, 첫 체크에서 한 번만 jog 명령 실행
                    errMotion = Motion.JogToLimit(AXIS.MLC_Z, true);
                    jogSent = true;

                    if (errMotion != ErrCodeMotion.NONE)
                    {
                        IsError = true;
                        ErrorDescription = Motion.ErrorDescription;
                        return _FALSE;
                    }
                }

                if (Win32.GetTickCount() - uiTick > _nIoTimeOut)
                {
                    status = Motion.GetMotorStatus(AXIS.MLC_Z);
                    actPos = Motion.GetActPosition(AXIS.MLC_Z).ToString();
                    cmdPos = Motion.GetCmdPosition(AXIS.MLC_Z).ToString();

                    ErrorDescription = "MLC Chamber Open Z Time Out." + "ActPos: " + actPos + "CmdPos: " + cmdPos + status.bError;
                    IsError = true;
                    return _FALSE;
                }

                System.Threading.Thread.Sleep(20);
            }

            _currPosMeasurement[(int)MEASUREMENT_ID.MLC] = MEASUREMENT_POS_STATES.READY;
            return _TRUE;
        }

        public RETURN_CODE MoveMlcCloseZ(double posZ, double speed, double acc, double dec, int timeout)
        {
            string actPos = string.Empty;
            string cmdPos = string.Empty;
            MOTION_STATUS status;

            if (_procMain.ProcJobs.bDryRun)
            {
                _currPosMeasurement[(int)MEASUREMENT_ID.MLC] = MEASUREMENT_POS_STATES.NOT_READY;
                return _TRUE;
            }

            if (!CheckOpenedADevice(DEVICE_MODULE_ID.MOTION))
            {
                IsError = true;
                ErrorDescription = "Not connected to the device.";
                return _FALSE;
            }

            double fActPosC1 = Motion.GetActPosition(AXIS.MLC_C1);
            double fActPosC2 = Motion.GetActPosition(AXIS.MLC_C2);

            if (fActPosC1 > 10 || fActPosC2 > 10)
            {
                IsError = true;
                ErrorDescription = "Mlc Chamber Centering is not open.";
                return _FALSE;
            }

            var errMotion = Motion.MoveToMlcZ(posZ, speed, acc, dec, timeout);

            status = Motion.GetMotorStatus(AXIS.MLC_Z);

            if (errMotion != ErrCodeMotion.NONE && !status.bError)
            {
                IsError = true;
                ErrorDescription = Motion.ErrorDescription + "Motion Error : " + status.bError.ToString();
                return _FALSE;
            }

            Thread.Sleep(300);

            var uiTick = Win32.GetTickCount();
            bool jogSent = false; // jog 명령 보냈는지 여부

            while (true)
            {
                status = Motion.GetMotorStatus(AXIS.MLC_Z);
                var ready = Motion.GetAxisReady(AXIS.MLC_Z);
                bool bCapClose = !DioStates.D410_DI_MLC_Chamber_Cap_Up
                                && DioStates.D411_DI_MLC_Chamber_Cap_Down
                                && status.bNegativeLimit;

                if (bCapClose && ready)
                    break;

                if (!jogSent)
                {
                    // 조건 충족하지 못할 때, 첫 체크에서 한 번만 jog 명령 실행
                    errMotion = Motion.JogToLimit(AXIS.MLC_Z, false);
                    jogSent = true;

                    if (errMotion != ErrCodeMotion.NONE)
                    {
                        IsError = true;
                        ErrorDescription = Motion.ErrorDescription;
                        return _FALSE;
                    }
                }

                if (Win32.GetTickCount() - uiTick > _nIoTimeOut)
                {
                    status = Motion.GetMotorStatus(AXIS.MLC_Z);
                    actPos = Motion.GetActPosition(AXIS.MLC_Z).ToString();
                    cmdPos = Motion.GetCmdPosition(AXIS.MLC_Z).ToString();

                    IsError = true;
                    ErrorDescription = "MLC Chamber Close Z Time Out." + "ActPos: " + actPos + "CmdPos: " + cmdPos + status.bError;
                    return _FALSE;
                }
            }

            _currPosMeasurement[(int)MEASUREMENT_ID.MLC] = MEASUREMENT_POS_STATES.NOT_READY;
            return _TRUE;
        }

        public RETURN_CODE MoveMlcCloseCentering(double posX1, double posX2, double speedX1, double speedX2, double accX1, double accX2, double decX1, double decX2, int timeoutX1, int timeoutX2)
        {
            var machineConfig = _procMain.ProcSetup.GetMachineConfig();
            var status = Motion.GetMotorStatus(AXIS.MLC_Z);

            if (_procMain.ProcJobs.bDryRun)
            {                
                _currPosMeasurement[(int)MEASUREMENT_ID.MLC] = MEASUREMENT_POS_STATES.NOT_READY;
                return _TRUE;
            }

            if (!CheckOpenedADevice(DEVICE_MODULE_ID.MOTION))
            {
                IsError = true;
                ErrorDescription = "Not connected to the device.";
                return _FALSE;
            }

            var uiTick = Win32.GetTickCount();

            while (true)
            {
                status = Motion.GetMotorStatus(AXIS.MLC_Z);
                if (DioStates.D410_DI_MLC_Chamber_Cap_Up == true &&
                    DioStates.D411_DI_MLC_Chamber_Cap_Down == false &&
                    status.bPositiveLimit && !status.bNegativeLimit)
                    break;

                if (Win32.GetTickCount() - uiTick > _nIoTimeOut)
                {
                    IsError = true;
                    ErrorDescription = "Mlc Chamber Cap is not close.";
                    return _FALSE;
                }
            }

            var errMotion = Motion.MoveToMlcCentering(posX1, posX2, speedX1, speedX2, accX1, accX2, decX1, decX2, timeoutX1, timeoutX2);

            if (errMotion != ErrCodeMotion.NONE)
            {
                IsError = true;
                ErrorDescription = Motion.ErrorDescription;
                return _FALSE;
            }

            _currPosMeasurement[(int)MEASUREMENT_ID.MLC] = MEASUREMENT_POS_STATES.NOT_READY;
            return _TRUE;
        }

        public RETURN_CODE MoveMlcOpenCentering(double posX1, double posX2, double speedX1, double speedX2, double accX1, double accX2, double decX1, double decX2, int timeoutX1, int timeoutX2)
        {
            if (_procMain.ProcJobs.bDryRun)
                return _TRUE;

            if (!CheckOpenedADevice(DEVICE_MODULE_ID.MOTION))
            {
                IsError = true;
                ErrorDescription = "Not connected to the device.";
                return _FALSE;
            }

            var errMotion = Motion.MoveToMlcCentering(posX1, posX2, speedX1, speedX2, accX1, accX2, decX1, decX2, timeoutX1, timeoutX2);

            if (errMotion != ErrCodeMotion.NONE)
            {
                IsError = true;
                ErrorDescription = Motion.ErrorDescription;
                return _FALSE;
            }

            return _TRUE;
        }
        #endregion </Motion>

        #region <Measurement>
        public RETURN_CODE Wbs1GetReady()
        {
            var machineConfig = _procMain.ProcSetup.GetMachineConfig();

            if (_procMain.ProcJobs.bDryRun)
            {
                _currPosMeasurement[(int)MEASUREMENT_ID.WBS1] = MEASUREMENT_POS_STATES.READY;
                return _TRUE;
            }

            if (!CheckOpenedADevice(DEVICE_MODULE_ID.MOTION))
            {
                IsError = true;
                ErrorDescription = "Not connected to the device.";
                return _FALSE;
            }

            if (machineConfig.Wbs1InWaferUse)
            {
                var uiTick = Win32.GetTickCount();

                while (true)
                {
                    if (DioStates.D303_DI_WBS1_Chamber_Wafer_In_b == true)
                        break;

                    if (Win32.GetTickCount() - uiTick > _nIoTimeOut)
                    {
                        IsError = true;
                        ErrorDescription = "WBS1 Chamber In Wafer! Please Remove Wafer!";
                        return _FALSE;
                    }
                }
            }

            if (Wbs1VacuumOn(AXT_BOOLEAN.FALSE) == _FALSE || IsError)
                return _FALSE;

            _currPosMeasurement[(int)MEASUREMENT_ID.WBS1] = MEASUREMENT_POS_STATES.READY;
            return _TRUE;
        }

        public RETURN_CODE Wbs1PutReady()
        {
            var machineConfig = _procMain.ProcSetup.GetMachineConfig();

            if (_procMain.ProcJobs.bDryRun)
            {
                _currPosMeasurement[(int)MEASUREMENT_ID.WBS1] = MEASUREMENT_POS_STATES.READY;
                return _TRUE;
            }

            if (!CheckOpenedADevice(DEVICE_MODULE_ID.MOTION))
            {
                IsError = true;
                ErrorDescription = "Not connected to the device.";
                return _FALSE;
            }

            if (machineConfig.Wbs1InWaferUse)
            {
                var uiTick = Win32.GetTickCount();

                while (true)
                {
                    if (DioStates.D303_DI_WBS1_Chamber_Wafer_In_b == false)
                        break;

                    if (Win32.GetTickCount() - uiTick > _nIoTimeOut)
                    {
                        IsError = true;
                        ErrorDescription = "WBS1 Chamber No Wafer! Please Check!";
                        return _FALSE;
                    }
                }
            }

            if (Wbs1VacuumOn(AXT_BOOLEAN.FALSE) == _FALSE || IsError)
                return _FALSE;

            _currPosMeasurement[(int)MEASUREMENT_ID.WBS1] = MEASUREMENT_POS_STATES.READY;
            return _TRUE;
        }

        public RETURN_CODE Wbs1InWaferCheck()
        {
            var machineConfig = _procMain.ProcSetup.GetMachineConfig();

            if (_procMain.ProcJobs.bDryRun)
                return _TRUE;

            if (machineConfig.Wbs1InWaferUse)
            {
                var uiTick = Win32.GetTickCount();

                while (true)
                {
                    if (DioStates.D303_DI_WBS1_Chamber_Wafer_In_b == false)
                        break;

                    if (Win32.GetTickCount() - uiTick > _nIoTimeOut)
                    {
                        IsError = true;
                        ErrorDescription = "WBS1 Chamber No Wafer! Please Check!";
                        return _FALSE;
                    }
                }
            }

            return _TRUE;
        }

        public RETURN_CODE Wbs1VacuumCheck()
        {
            var machineConfig = _procMain.ProcSetup.GetMachineConfig();

            if (_procMain.ProcJobs.bDryRun)
                return _TRUE;

            if (machineConfig.Wbs1InWaferUse)
            {
                if (DioStates.D300_DI_WBS1_Chamber_Wafer_Vacuum_OK == false)
                {
                    IsError = true;
                    ErrorDescription = "WBS1 Chamber Vacuum Check Error! Please Check!";
                    return _FALSE;
                }
            }

            return _TRUE;
        }

        public RETURN_CODE MscGetReady()
        {
            var machineConfig = _procMain.ProcSetup.GetMachineConfig();

            if (_procMain.ProcJobs.bDryRun)
            {
                _currPosMeasurement[(int)MEASUREMENT_ID.MSC] = MEASUREMENT_POS_STATES.READY;
                return _TRUE;
            }

            if (machineConfig.MscInWaferUse)
            {
                var uiTick = Win32.GetTickCount();

                while (true)
                {
                    if (DioStates.D302_DI_MSC_Chamber_Wafer_In == false)
                        break;

                    if (Win32.GetTickCount() - uiTick > _nIoTimeOut)
                    {
                        IsError = true;
                        ErrorDescription = "MSC Chamber In Wafer! Please Remove Wafer!";
                        return _FALSE;
                    }
                }
            }

            _currPosMeasurement[(int)MEASUREMENT_ID.MSC] = MEASUREMENT_POS_STATES.READY;
            return _TRUE;
        }

        public RETURN_CODE MscPutReady()
        {
            var machineConfig = _procMain.ProcSetup.GetMachineConfig();

            if (_procMain.ProcJobs.bDryRun)
            {
                _currPosMeasurement[(int)MEASUREMENT_ID.MSC] = MEASUREMENT_POS_STATES.READY;
                return _TRUE;
            }

            if (machineConfig.MscInWaferUse)
            {
                var uiTick = Win32.GetTickCount();

                while (true)
                {
                    if (DioStates.D302_DI_MSC_Chamber_Wafer_In == true)
                        break;

                    if (Win32.GetTickCount() - uiTick > _nIoTimeOut)
                    {
                        IsError = true;
                        ErrorDescription = "MSC Chamber No Wafer! Please Check!";
                        return _FALSE;
                    }
                }
            }

            _currPosMeasurement[(int)MEASUREMENT_ID.MSC] = MEASUREMENT_POS_STATES.READY;
            return _TRUE;
        }

        public RETURN_CODE Wbs2GetReady(bool IsUseVacuum)
        {
            var machineConfig = _procMain.ProcSetup.GetMachineConfig();

            if (_procMain.ProcJobs.bDryRun)
            {
                _currPosMeasurement[(int)MEASUREMENT_ID.WBS2] = MEASUREMENT_POS_STATES.READY;
                return _TRUE;
            }

            if (machineConfig.Wbs2InWaferUse)
            {
                var uiTick = Win32.GetTickCount();

                while (true)
                {
                    if (DioStates.D305_DI_WBS2_Chamber_Wafer_In == false)
                        break;

                    if (Win32.GetTickCount() - uiTick > _nIoTimeOut)
                    {
                        IsError = true;
                        ErrorDescription = "WBS2 Chamber In Wafer! Please Remove Wafer!";
                        return _FALSE;
                    }
                }
            }

            if (IsUseVacuum)
            {
                if (Wbs2VacuumOn(AXT_BOOLEAN.FALSE) == _FALSE || IsError)
                    return _FALSE;
            }

            _currPosMeasurement[(int)MEASUREMENT_ID.WBS2] = MEASUREMENT_POS_STATES.READY;
            return _TRUE;
        }

        public RETURN_CODE Wbs2PutReady()
        {
            var machineConfig = _procMain.ProcSetup.GetMachineConfig();

            if (_procMain.ProcJobs.bDryRun)
            {
                _currPosMeasurement[(int)MEASUREMENT_ID.WBS2] = MEASUREMENT_POS_STATES.READY;
                return _TRUE;
            }

            if (machineConfig.Wbs2InWaferUse)
            {
                var uiTick = Win32.GetTickCount();

                while (true)
                {
                    if (DioStates.D305_DI_WBS2_Chamber_Wafer_In == true)
                        break;

                    if (Win32.GetTickCount() - uiTick > _nIoTimeOut)
                    {
                        IsError = true;
                        ErrorDescription = "WBS2 Chamber No Wafer! Please Check!";
                        return _FALSE;
                    }
                }
            }

            if (Wbs2VacuumOn(AXT_BOOLEAN.FALSE) == _FALSE || IsError)
                return _FALSE;

            _currPosMeasurement[(int)MEASUREMENT_ID.WBS2] = MEASUREMENT_POS_STATES.READY;
            return _TRUE;
        }

        public RETURN_CODE Wbs2InWaferCheck()
        {
            var machineConfig = _procMain.ProcSetup.GetMachineConfig();

            if (_procMain.ProcJobs.bDryRun)
                return _TRUE;

            if (machineConfig.Wbs2InWaferUse)
            {
                var uiTick = Win32.GetTickCount();

                while (true)
                {
                    if (DioStates.D305_DI_WBS2_Chamber_Wafer_In == true)
                        break;

                    if (Win32.GetTickCount() - uiTick > _nIoTimeOut)
                    {
                        IsError = true;
                        ErrorDescription = "WBS2 Chamber No Wafer! Please Check!";
                        return _FALSE;
                    }
                }
            }

            return _TRUE;
        }

        public RETURN_CODE Wbs2VacuumCheck()
        {
            var machineConfig = _procMain.ProcSetup.GetMachineConfig();

            if (_procMain.ProcJobs.bDryRun)
                return _TRUE;

            if (machineConfig.Wbs2InWaferUse)
            {
                if (DioStates.D304_DI_WBS2_Chamber_Wafer_Vacuum_OK == false)
                {
                    IsError = true;
                    ErrorDescription = "WBS2 Chamber Vacuum Check Error! Please Check!";
                    return _FALSE;
                }
            }

            return _TRUE;
        }

        public RETURN_CODE MlcGetReady()
        {
            var machineConfig = _procMain.ProcSetup.GetMachineConfig();

            if (_procMain.ProcJobs.bDryRun)
            {
                _currPosMeasurement[(int)MEASUREMENT_ID.MLC] = MEASUREMENT_POS_STATES.READY;
                return _TRUE;
            }

            if (!CheckOpenedADevice(DEVICE_MODULE_ID.MOTION))
            {
                IsError = true;
                ErrorDescription = "Not connected to the device.";
                return _FALSE;
            }

            if (machineConfig.MlcInWaferUse)
            {
                var uiTick = Win32.GetTickCount();

                while (true)
                {
                    if (DioStates.D409_DI_MLC_Chamber_Wafer_In == false)
                        break;

                    if (Win32.GetTickCount() - uiTick > _nIoTimeOut)
                    {
                        IsError = true;
                        ErrorDescription = "MLC Chamber In Wafer! Please Remove Wafer!";
                        return _FALSE;
                    }
                }
            }

            if (MoveMlcOpenCentering(machineConfig.MotionMlcCenteringOpenX1Pos, machineConfig.MotionMlcCenteringOpenX2Pos, machineConfig.MotionMlcCenteringOpenX1Speed, machineConfig.MotionMlcCenteringOpenX2Speed,
                                     machineConfig.MotionMlcCenteringOpenX1Acc, machineConfig.MotionMlcCenteringOpenX2Acc, machineConfig.MotionMlcCenteringOpenX1Dec, machineConfig.MotionMlcCenteringOpenX2Dec,
                                     machineConfig.MotionMlcCenteringOpenX1Timeout, machineConfig.MotionMlcCenteringOpenX2Timeout) == _FALSE || IsError)
                return _FALSE;

            if (MoveMlcOpenZ(machineConfig.MotionMlcCapOpenPos, machineConfig.MotionMlcCapOpenSpeed, machineConfig.MotionMlcCapOpenAcc, machineConfig.MotionMlcCapOpenDec, machineConfig.MotionMlcCapOpenTimeout) == _FALSE || IsError)
                return _FALSE;

            _currPosMeasurement[(int)MEASUREMENT_ID.MLC] = MEASUREMENT_POS_STATES.READY;
            return _TRUE;
        }

        public RETURN_CODE MlcPutReady()
        {
            var machineConfig = _procMain.ProcSetup.GetMachineConfig();

            if (_procMain.ProcJobs.bDryRun)
            {
                _currPosMeasurement[(int)MEASUREMENT_ID.MLC] = MEASUREMENT_POS_STATES.READY;
                return _TRUE;
            }

            if (!CheckOpenedADevice(DEVICE_MODULE_ID.MOTION))
            {
                IsError = true;
                ErrorDescription = "Not connected to the device.";
                return _FALSE;
            }

            if (machineConfig.MlcInWaferUse)
            {
                var uiTick = Win32.GetTickCount();

                while (true)
                {
                    if (DioStates.D409_DI_MLC_Chamber_Wafer_In == true)
                        break;

                    if (Win32.GetTickCount() - uiTick > _nIoTimeOut)
                    {
                        IsError = true;
                        ErrorDescription = "MLC Chamber No Wafer! Please Check!!";
                        return _FALSE;
                    }
                }
            }

            if (MoveMlcOpenCentering(machineConfig.MotionMlcCenteringOpenX1Pos, machineConfig.MotionMlcCenteringOpenX2Pos, machineConfig.MotionMlcCenteringOpenX1Speed, machineConfig.MotionMlcCenteringOpenX2Speed,
                                     machineConfig.MotionMlcCenteringOpenX1Acc, machineConfig.MotionMlcCenteringOpenX2Acc, machineConfig.MotionMlcCenteringOpenX1Dec, machineConfig.MotionMlcCenteringOpenX2Dec,
                                     machineConfig.MotionMlcCenteringOpenX1Timeout, machineConfig.MotionMlcCenteringOpenX2Timeout) == _FALSE || IsError)
                return _FALSE;

            if (MoveMlcOpenZ(machineConfig.MotionMlcCapOpenPos, machineConfig.MotionMlcCapOpenSpeed, machineConfig.MotionMlcCapOpenAcc, machineConfig.MotionMlcCapOpenDec, machineConfig.MotionMlcCapOpenTimeout) == _FALSE || IsError)
                return _FALSE;

            _currPosMeasurement[(int)MEASUREMENT_ID.MLC] = MEASUREMENT_POS_STATES.READY;
            return _TRUE;
        }

        public RETURN_CODE MlcCloseAll()
        {
            var machineConfig = _procMain.ProcSetup.GetMachineConfig();
            var status = Motion.GetMotorStatus(AXIS.MLC_Z);

            if (_procMain.ProcJobs.bDryRun)
            {
                _currPosMeasurement[(int)MEASUREMENT_ID.MLC] = MEASUREMENT_POS_STATES.READY;
                return _TRUE;
            }

            if (!CheckOpenedADevice(DEVICE_MODULE_ID.MOTION))
            {
                IsError = true;
                ErrorDescription = "Not connected to the device.";
                return _FALSE;
            }

            if (machineConfig.MlcInWaferUse && DioStates.D410_DI_MLC_Chamber_Cap_Up && status.bPositiveLimit)
            {
                var uiTick = Win32.GetTickCount();

                while (true)
                {
                    if (DioStates.D409_DI_MLC_Chamber_Wafer_In == false)
                        break;

                    if (Win32.GetTickCount() - uiTick > _nIoTimeOut)
                    {
                        IsError = true;
                        ErrorDescription = "MLC Chamber In Wafer! Please Check!!";
                        return _FALSE;
                    }
                }
            }

            if (MoveMlcCloseZ(machineConfig.MotionMlcCapClosePos, machineConfig.MotionMlcCapCloseSpeed, machineConfig.MotionMlcCapCloseAcc, machineConfig.MotionMlcCapCloseDec, machineConfig.MotionMlcCapCloseTimeout) == _FALSE || IsError)
                return _FALSE;

            _currPosMeasurement[(int)MEASUREMENT_ID.MLC] = MEASUREMENT_POS_STATES.READY;
            return _TRUE;
        }

        public RETURN_CODE Wbs1VacuumOn(AXT_BOOLEAN isOnOff)
        {
            if (_procMain.ProcJobs.bDryRun)
                return _TRUE;

            if (DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_3.DO_WBS1_CHAMBER_WAFER_VACUUM, isOnOff) == _FALSE)
            {
                IsError = true;
                ErrorDescription = "WriteOutBit " + Enum.GetName(typeof(DIO_OUTPUT_B1_3), DIO_OUTPUT_B1_3.DO_WBS1_CHAMBER_WAFER_VACUUM) + " " + Enum.GetName(typeof(AXT_BOOLEAN), isOnOff) + " Error";
                return _FALSE;
            }

            var uiTick = Win32.GetTickCount();

            while (true)
            {
                if (isOnOff == AXT_BOOLEAN.TRUE)
                    break;
                else if (isOnOff == AXT_BOOLEAN.FALSE)
                {
                    if (DioStates.D300_DI_WBS1_Chamber_Wafer_Vacuum_OK == false)
                        break;
                }
                if (Win32.GetTickCount() - uiTick > _nVccTimeOut)
                {
                    IsError = true;
                    ErrorDescription = "Wbs1 Vacuum Time Out.";
                    return _FALSE;
                }
            }

            return _TRUE;
        }

        public RETURN_CODE IonizerOn(AXT_BOOLEAN isOnOff)
        {
            if (_procMain.ProcJobs.bDryRun)
                return _TRUE;

            if (DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_3.DO_IONIZER_SOL_ON, isOnOff) == _FALSE)
            {
                IsError = true;
                ErrorDescription = "WriteOutBit " + Enum.GetName(typeof(DIO_OUTPUT_B1_3), DIO_OUTPUT_B1_3.DO_IONIZER_SOL_ON) + " " + Enum.GetName(typeof(AXT_BOOLEAN), isOnOff) + " Error";
                return _FALSE;
            }

            return _TRUE;
        }

        public RETURN_CODE Wbs2VacuumOn(AXT_BOOLEAN isOnOff)
        {
            if (_procMain.ProcJobs.bDryRun)
                return _TRUE;

            if (DioMapCtrl.WriteOutBit(DIO_OUTPUT_B1_3.DO_WBS2_CHAMBER_WAFER_VACUUM, isOnOff) == _FALSE)
            {
                IsError = true;
                ErrorDescription = "WriteOutBit " + Enum.GetName(typeof(DIO_OUTPUT_B1_3), DIO_OUTPUT_B1_3.DO_WBS2_CHAMBER_WAFER_VACUUM) + " " + Enum.GetName(typeof(AXT_BOOLEAN), isOnOff) + " Error";
                return _FALSE;
            }

            var uiTick = Win32.GetTickCount();

            while (true)
            {
                if (isOnOff == AXT_BOOLEAN.TRUE)
                    break;
                else if (isOnOff == AXT_BOOLEAN.FALSE)
                {
                    if (DioStates.D304_DI_WBS2_Chamber_Wafer_Vacuum_OK == false)
                        break;
                }
                if (Win32.GetTickCount() - uiTick > _nVccTimeOut)
                {
                    IsError = true;
                    ErrorDescription = "Wbs2 Vacuum Time Out.";
                    return _FALSE;
                }
            }

            return _TRUE;
        }
        #endregion </Measurement>

        #region <Loadcell>
        public RETURN_CODE GetBalanceValue(MeasureRecipe measureRecipe, ref decimal dValue)
        {
            Queue<double> qData = new Queue<double>();
            Loadcell.ErrorDescription = string.Empty;
            int nType = 0;
            int nGetCount = 12;
            double[] fData = new double[nGetCount];
            decimal dGetTemp = 0;

            try
            {
                if (_procMain.ProcJobs.bDryRun)
                    return _TRUE;

                if (!CheckOpenedADevice(DEVICE_MODULE_ID.LOADCELL))
                {
                    IsError = true;
                    ErrorDescription = "Not connected to the device.";
                    return _FALSE;
                }

                uint nTimeOutTick = 0;

                //get tick
                nTimeOutTick = Win32.GetTickCount();

                Loadcell.IsGoodData = false;

                while (true)
                {
                    nType = 1;
                    Loadcell.ReadValue();
                    WriteLogModule(DEVICE_MODULE_ID.LOADCELL, Loadcell.Value.ToString());

                    if (measureRecipe.GetLCType == 0)
                    {
                        if (Loadcell.IsGoodData)
                        {
                            for (int i = 0; i < nGetCount; i++)
                            {
                                nType = 2;
                                Loadcell.ReadValue();
                                fData[i] = Loadcell.Value;
                                Thread.Sleep(100);
                                continue;
                            }

                            if (fData.Length != nGetCount)
                                continue;

                            for (int j = 2; j < nGetCount - 2; j++)
                            {
                                nType = 3;
                                dGetTemp += Convert.ToDecimal(fData[j]);
                            }

                            nType = 4;
                            dGetTemp /= nGetCount - 4;
                            dValue = Math.Round(dGetTemp, 6);
                            break;
                        }
                        else
                        {
                            //check time out
                            if ((Win32.GetTickCount() - nTimeOutTick) > measureRecipe.LCTimeOut * 1000)
                            {
                                Loadcell.ErrorDescription = "Loadcell Get Data Time Out.";
                                return _TIMEOUT;
                            }
                        }
                        Thread.Sleep(100);
                        continue;
                    }
                    else
                    {
                        nType = 5;
                        if (qData.Count > 20)
                        {
                            nType = 6;
                            if (qData.All(x => x == qData.First()))
                            {
                                nType = 7;
                                dValue = Convert.ToDecimal(Loadcell.Value);
                                break;
                            }

                            nType = 8;
                            qData.Dequeue();
                            nType = 9;
                            qData.Enqueue(Loadcell.Value);
                        }
                        else
                        {
                            nType = 10;
                            qData.Enqueue(Loadcell.Value);
                        }

                        //check time out
                        if ((Win32.GetTickCount() - nTimeOutTick) > measureRecipe.LCTimeOut * 1000)
                        {
                            Loadcell.ErrorDescription = "Loadcell Get Data Time Out.";
                            return _TIMEOUT;
                        }

                        Thread.Sleep(100);
                        continue;
                    }
                }

                return _TRUE;
            }
            catch
            {
                Loadcell.ErrorDescription = "Loadcell Get Data Error. Type = " + nType.ToString() + " Value = " + Loadcell.Value.ToString();
                return _TIMEOUT;
            }
        }

        public RETURN_CODE SetCalibration(int nTimeOut, double fWaitTime)
        {
            if (_procMain.ProcJobs.bDryRun) return _TRUE;

            if (!CheckOpenedADevice(DEVICE_MODULE_ID.LOADCELL))
            {
                IsError = true;
                ErrorDescription = "Not connected to the device.";
                return _FALSE;
            }

            int errorType = 0;
            if (!Loadcell.SetCalibration(nTimeOut, ref errorType))
            {
                if (errorType == 3)
                {
                    Loadcell.ErrorDescription = "Loadcell SetCalibration TimeOut.";
                    return _TIMEOUT;
                }
                else
                {
                    Loadcell.ErrorDescription = "SetCalibration catch" + Loadcell.strValue + "&&" + errorType.ToString();
                    return _FALSE;
                }
            }

            //if (!Loadcell.SetReStart())
            //{
            //    Loadcell.ErrorDescription = "Loadcell SetReStart Error.";
            //    return _TIMEOUT;
            //}

            Thread.Sleep(Convert.ToInt32(fWaitTime * 1000));

            return _TRUE;
        }

        public RETURN_CODE SetZero(int nTimeOut, double fWaitTime)
        {
            try
            {
                if (_procMain.ProcJobs.bDryRun) return _TRUE;

                if (!CheckOpenedADevice(DEVICE_MODULE_ID.LOADCELL))
                {
                    IsError = true;
                    ErrorDescription = "Not connected to the device.";
                    return _FALSE;
                }

                uint nTimeOutTick = 0;

                //get tick
                nTimeOutTick = Win32.GetTickCount();

                Loadcell.IsGoodData = false;

                while (true)
                {
                    Loadcell.ReadValue();

                    if (!Loadcell.IsGoodData)
                    {
                        //check time out
                        if ((Win32.GetTickCount() - nTimeOutTick) > nTimeOut * 1000)
                        {
                            Loadcell.SetReStart();
                            Loadcell.ErrorDescription = "Loadcell Zero Set TimeOut.";
                            return _TIMEOUT;
                        }

                        Thread.Sleep(100);
                        continue;
                    }

                    Loadcell.Zero();
                    break;
                }

                //if (!Loadcell.SetReStart())
                //{
                //    Loadcell.ErrorDescription = "Loadcell SetReStart Error.";
                //    return _TIMEOUT;
                //}

                Thread.Sleep(Convert.ToInt32(fWaitTime * 1000));

                return _TRUE;
            }
            catch(Exception ex)
            {
                Loadcell.ErrorDescription = "SetZero catch" + ex.ToString();
                return _FALSE;
            }
        }
        #endregion </Loadcell>

        #region <Rfid Opeterations>
        public RETURN_CODE ReadRfidInfo(LOADPORT_ID lpmID, ref string rfidData)
        {
            string sErr = string.Empty;
            string sRspn = string.Empty;

            //get read
            var pages = new int[2]
            {
                1,
                2,
            };

            while (true)
            {
                if (!Rfid.IsSendCheck)
                    break;
            }

            Rfid.IsSendCheck = true;
            sRspn = Rfid.GetPageData(lpmID, pages, out sErr);

            //check error
            if (sErr != string.Empty)
            {
                rfidData = sErr;
                return _FALSE;
            }
            rfidData = sRspn.Trim();

            return _TRUE;
        }
        #endregion </Rfid Opeterations>

        #region <Check Wafer on module>
        public string CheckIsWaferOnArm(ROBOT_ARM_ID ArmId)
        {
            var strMsg = string.Empty;

            try
            {
                var armVccSolenoidChucking = SOLENOID_CHUCKING.ON;

                if(GetArmSolenoidChucking(ref armVccSolenoidChucking, ArmId) == _FALSE || IsError)
                    return ErrorDescription;

                Thread.Sleep(50);

                if (armVccSolenoidChucking == SOLENOID_CHUCKING.OFF)
                {
                    SetArmVacuum(SOLENOID_CHUCKING.ON, ArmId);
                    Thread.Sleep(200);
                }

                var vccSensor = RobotArm.GetArmWaferPresence(ArmId);

                if (armVccSolenoidChucking == SOLENOID_CHUCKING.OFF)
                {
                    SetArmVacuum(armVccSolenoidChucking, ArmId);
                    Thread.Sleep(50);
                }

                if (vccSensor == WAFER_PRESENCE.ON)
                    strMsg = "have wafer";

                return strMsg;
            }
            catch
            {
                strMsg = "Check Is WaferOnArm Error.";
                return strMsg;
            }
        }

        public bool CheckIsWaferOnWBS1Chamber()
        {
            var machineConfig = _procMain.ProcSetup.GetMachineConfig();

            if (machineConfig.Wbs1InWaferUse)
                return !DioStates.D303_DI_WBS1_Chamber_Wafer_In_b;

            return false;
        }

        public bool CheckIsWaferOnMSCChamber()
        {
            var machineConfig = _procMain.ProcSetup.GetMachineConfig();

            if (machineConfig.MscInWaferUse)
                return DioStates.D302_DI_MSC_Chamber_Wafer_In;

            return false;
        }

        public bool CheckIsWaferOnWBS2Chamber()
        {
            var machineConfig = _procMain.ProcSetup.GetMachineConfig();

            if (machineConfig.Wbs2InWaferUse)
                return DioStates.D305_DI_WBS2_Chamber_Wafer_In;

            return false;
        }

        public bool CheckIsWaferOnMLCChamber()
        {
            var machineConfig = _procMain.ProcSetup.GetMachineConfig();

            if (machineConfig.MlcInWaferUse)
                return DioStates.D409_DI_MLC_Chamber_Wafer_In;

            return false;
        }
        #endregion <Check Wafer on module>
        #endregion <Sequence Process>

        public void UpdateAllStatus()
        {
            UpdateModuleStatesFromDevices(DEVICE_MODULE_ID.LOADPORT_LEFT);
            UpdateModuleStatesFromDevices(DEVICE_MODULE_ID.LOADPORT_RIGHT);
        }

        public bool IsErrorADevice(DEVICE_MODULE_ID devID)
        {
            bool retVal = false;

            switch (devID)
            {
                case DEVICE_MODULE_ID.LOADPORT_LEFT:
                    if (LoadPortLeft.IsError)
                    {
                        retVal = true;
                        IsError = true;
                        ErrorDescription = LoadPortLeft.ErrMsg;
                    }
                    break;

                case DEVICE_MODULE_ID.LOADPORT_RIGHT:
                    if (LoadPortRight.IsError)
                    {
                        retVal = true;
                        IsError = true;
                        ErrorDescription = LoadPortRight.ErrMsg;
                    }
                    break;

                case DEVICE_MODULE_ID.ROBOT_ARM:
                    if (RobotArm.IsError)
                    {
                        retVal = true;
                        IsError = true;
                        ErrorDescription = RobotArm.ErrMsg;
                    }
                    break;

                case DEVICE_MODULE_ID.MOTION:
                    if (Motion.ErrorDescription != "")
                    {
                        retVal = true;
                        IsError = true;
                        ErrorDescription = Motion.ErrorDescription;
                    }
                    break;
            }
            return retVal;
        }

        #region <DEVICE Utility>
        public int GetRobotStageVal(ROBOT_STAGES_NAME robotStage)
        {
            int stageVal = 0;

            switch (robotStage)
            {
                case ROBOT_STAGES_NAME.LOADPORT_LEFT:
                    stageVal = (int)ROBOT_STAGE_ID.LOADPORT_LEFT;
                    break;
                case ROBOT_STAGES_NAME.LOADPORT_RIGHT:
                    stageVal = (int)ROBOT_STAGE_ID.LOADPORT_RIGHT;
                    break;
                case ROBOT_STAGES_NAME.MEASUREMENT_WBS1:
                    stageVal = (int)ROBOT_STAGE_ID.MEASUREMENT_WBS1;
                    break;
                case ROBOT_STAGES_NAME.MEASUREMENT_MSC:
                    stageVal = (int)ROBOT_STAGE_ID.MEASUREMENT_MSC;
                    break;
                case ROBOT_STAGES_NAME.MEASUREMENT_WBS2:
                    stageVal = (int)ROBOT_STAGE_ID.MEASUREMENT_WBS2;
                    break;
                case ROBOT_STAGES_NAME.MEASUREMENT_MLC:
                    stageVal = (int)ROBOT_STAGE_ID.MEASUREMENT_MLC;
                    break;
                case ROBOT_STAGES_NAME.MAX:
                    break;
                default:
                    break;
            }
            return stageVal;
        }

        private string GetStageName(ROBOT_STAGES_NAME stagename)
        {
            var retVal = string.Empty;
            if (stagename == ROBOT_STAGES_NAME.MAX)
                return retVal;

            retVal = Enum.GetName(typeof(ROBOT_STAGES_NAME), stagename);
            return retVal;
        }

        public CHirataLoadPort GetLoadportController(LOADPORT_ID lpmId)
        {
            CHirataLoadPort loadPortRet = null;
            switch (lpmId)
            {
                case LOADPORT_ID.LEFT:
                    if (LoadPortLeft != null)
                        loadPortRet = LoadPortLeft;
                    break;
                case LOADPORT_ID.RIGHT:
                    if (LoadPortRight != null)
                        loadPortRet = LoadPortRight;
                    break;
                case LOADPORT_ID.MAX:
                    break;
            }
            return loadPortRet;
        }

        public void AutoJobThreadStart()
        {
            if (_procMain.ProcJobs._doStopAutorunThr) _procMain.ProcJobs._doStopAutorunThr = false;
            if (_procMain.ProcJobs._doAbortAutorunThr) _procMain.ProcJobs._doAbortAutorunThr = false;

            _procMain.ProcJobs._procLoadport.StartThread();
            _procMain.ProcJobs._procArm.StartThread();
            _procMain.ProcJobs._procMeasurement.StartThread();
        }

        public void AutoJobThreadStop()
        {
            _procMain.ProcJobs._procLoadport.StopThread();
            _procMain.ProcJobs._procArm.StopThread();
            _procMain.ProcJobs._procMeasurement.StopThread();
        }

        public void AutoJobStart()
        {
            if (_procMain.ProcJobs._doAbortAutorunThr) _procMain.ProcJobs._doAbortAutorunThr = false;

            _procMain.ProcJobs._procLoadport.Start();
            _procMain.ProcJobs._procArm.Start();
            _procMain.ProcJobs._procMeasurement.Start();
        }

        public void AutoJobStop()
        {
            _procMain.ProcJobs._doAbortAutorunThr = true;
            _procMain.ProcJobs._procLoadport.Stop();
            _procMain.ProcJobs._procArm.Stop();
            _procMain.ProcJobs._procMeasurement.Stop();
        }

        public void WriteRecovery(MOVE_MODULE_ID ModuleID, string strWaferName)
        {
            //check string
            if (_iniFile == null)
            {
                WriteLog("The WriteRecovery inifile does not exist.", TYPE.SYSTEM, MSG_TYPE.WARNING);
                return;
            }

            try
            {
                _iniFile.WriteValue("WAFER_POS", Enum.GetName(typeof(MOVE_MODULE_ID), ModuleID), strWaferName);
                return;
            }
            catch
            {
                WriteLog("WriteRecovery Error.", TYPE.SYSTEM, MSG_TYPE.WARNING);
                return;
            }
        }
        #endregion <DEVICE Utility>
    }
}
