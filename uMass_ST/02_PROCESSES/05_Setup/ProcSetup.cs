using System;
using System.IO;

using uMass_ST.Definitions;
using uMass_ST.Utilities;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Processes
{
    public class ProcessSetup
    {
        #region <Defines>
        #endregion </Defines>

        #region <Properties>
        private ProcessDevice _procDevice;
        private ComConnectInfo[] _comPortsConns;
        private EthernetConnectInfo[] _ethernetConns;
        private MachineConfigModel _configMachine;

        string m_strFileName;

        private IniFile _iniFile;
        #endregion </Properties>

        public ProcessSetup(ProcessMain procMain)
        {
            _procDevice = procMain.ProcDevice;

            InitializeProperties();

            InitializeIni();
        }

        private void InitializeProperties()
        {
            _comPortsConns = new ComConnectInfo[(int)COM_DEVICE_ID.MAX];
            _ethernetConns = new EthernetConnectInfo[(int)ETHERNET.MAX];

            _configMachine = new MachineConfigModel();
            _configMachine.Init();
        }

        #region <Configuration file>
        private void InitializeIni()
        {
            var sfile = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_MACHINE_FOLDER + DEF_MACHINE._FILE_SETUP_FOLDER + "Setup.ini";
            m_strFileName = sfile;

            if (File.Exists(sfile))
                _iniFile = new IniFile(sfile);
            else
            {
                _iniFile = new IniFile(sfile);
                SaveCfg();
            }
        }

        /// <summary>
        /// config save function
        /// </summary>
        public string SaveCfg()
        {
            var strMsg = string.Empty;

            //check string
            if (_iniFile == null)
            {
                strMsg = "The SaveCfg inifile does not exist.";
                return strMsg;
            }

            try
            {
                _iniFile.WriteValue("CHECK_WAFER", "MASS", _configMachine.CheckWaferMass);
                _iniFile.WriteValue("CYCLE", "CALIBRATION_CYCLE", _configMachine.CalibrationCycle.ToString("HH:mm"));
                _iniFile.WriteValue("CYCLE", "CHECK_WAFER_CYCLE", _configMachine.CheckWaferCycle.ToString("HH:mm"));
                _iniFile.WriteValue("LIMIT", "CHECK_LIMIT_LSL", _configMachine.LimitLSL);
                _iniFile.WriteValue("LIMIT", "CHECK_LIMIT_USL", _configMachine.LimitUSL);
                _iniFile.WriteValue("FOUP", "BASE", (int)_configMachine.MeasureBase);
                _iniFile.WriteValue("FOUP", "WAIT_NEXT", Convert.ToInt32(_configMachine.WaitNextFoup));
                _iniFile.WriteValue("UNLOAD", "MAPPING_USE", Convert.ToInt32(_configMachine.UnloadMappingUse));
                _iniFile.WriteValue("CYCLE", "CAL_TIME_OUT", _configMachine.CalTimeOut);
                _iniFile.WriteValue("CYCLE", "ZERO_TIME_OUT", _configMachine.ZeroTimeOut);
                _iniFile.WriteValue("CYCLE", "CAL_RETRY", _configMachine.CalRetry);
                _iniFile.WriteValue("CYCLE", "ZERO_RETRY", _configMachine.ZeroRetry);
                _iniFile.WriteValue("CYCLE", "CAL_STABLE_TIME", _configMachine.CalStableTime);
                _iniFile.WriteValue("CYCLE", "ZERO_STABLE_TIME", _configMachine.ZeroStableTime);
                _iniFile.WriteValue("CYCLE", "CAL_WAIT_TIME", _configMachine.CalWaitTime);
                _iniFile.WriteValue("CYCLE", "ZERO_WAIT_TIME", _configMachine.ZeroWaitTime);
                _iniFile.WriteValue("USE", "ARM", (int)_configMachine.ArmUse);
                _iniFile.WriteValue("USE", "LOADPORT", (int)_configMachine.LoadPortUse);
                _iniFile.WriteValue("USE", "WBS1", Convert.ToInt32(_configMachine.Wbs1Use));
                _iniFile.WriteValue("USE", "WBS2", Convert.ToInt32(_configMachine.Wbs2Use));
                _iniFile.WriteValue("USE", "IONIZER", Convert.ToInt32(_configMachine.IonUse));
                _iniFile.WriteValue("MASS", "OFFSET", _configMachine.MassOffset);
                _iniFile.WriteValue("FFUSET", "PRESSURE", _configMachine.FfuPressure);
                _iniFile.WriteValue("FFULIMIT", "RPM", _configMachine.FfuRpmLimit);
                _iniFile.WriteValue("O2", "LOW_LIMIT", _configMachine.O2LowLimit);
                _iniFile.WriteValue("N2", "REMOTE_MODE", Convert.ToInt32(_configMachine.N2RemoteMode));
                _iniFile.WriteValue("N2", "SENSOR_MODE", (int)_configMachine.N2SensorMode);

                _iniFile.WriteValue("USE", "WBS1_IN_WAFER", Convert.ToInt32(_configMachine.Wbs1InWaferUse));
                _iniFile.WriteValue("USE", "MSC_IN_WAFER", Convert.ToInt32(_configMachine.MscInWaferUse));
                _iniFile.WriteValue("USE", "WBS2_IN_WAFER", Convert.ToInt32(_configMachine.Wbs2InWaferUse));
                _iniFile.WriteValue("USE", "MLC_IN_WAFER", Convert.ToInt32(_configMachine.MlcInWaferUse));
                _iniFile.WriteValue("USE", "MEASURE_RETRY_USE", Convert.ToInt32(_configMachine.MeasureRetryUse));
                _iniFile.WriteValue("CYCLE", "MEASURE_RETRY_COUNT", _configMachine.MeasureRetryCount);
                _iniFile.WriteValue("USE", "MAP_DATA_ERROR", Convert.ToInt32(_configMachine.MapErrorUse));
                _iniFile.WriteValue("ROBOT_TIME", "TIME_OUT", _configMachine.RobotTimeOut);
                _iniFile.WriteValue("OHT", "TP1_TIME_OUT", _configMachine.OhtTp1Timeout);
                _iniFile.WriteValue("OHT", "TP2_TIME_OUT", _configMachine.OhtTp2Timeout);
                _iniFile.WriteValue("OHT", "TP3_TIME_OUT", _configMachine.OhtTp3Timeout);
                _iniFile.WriteValue("OHT", "TP4_TIME_OUT", _configMachine.OhtTp4Timeout);

                _iniFile.WriteValue("ROBOT", "MOVE_SPEED", Convert.ToInt32(_configMachine.MoveSpeed));
                _iniFile.WriteValue("ROBOT", "AWC_SPEED", Convert.ToInt32(_configMachine.AwcSpeed));
                _iniFile.WriteValue("CYCLE", "DATA_DELETE_CYCLE", _configMachine.DataDeleteCycle);
                _iniFile.WriteValue("CYCLE", "CHECK_WAFER_DELETE_CYCLE", _configMachine.CheckWaferDeleteCycle);
                _iniFile.WriteValue("CYCLE", "LOG_DELETE_CYCLE", _configMachine.LogDeleteCycle);
                _iniFile.WriteValue("DATA_VIEW", "DATA_SPACE_MASS", _configMachine.DataViewSpaceMass);
                _iniFile.WriteValue("DATA_VIEW", "DATA_SPACE_PRESSURE", _configMachine.DataViewSpacePressure);
                _iniFile.WriteValue("DATA_VIEW", "DATA_SPACE_TEMPERATURE", _configMachine.DataViewSpaceTemp);
                _iniFile.WriteValue("DATA_VIEW", "DATA_SPACE_HUMIDITY", _configMachine.DataViewSpaceHumidity);
                
                _iniFile.WriteValue("POSITION", "MLC_CAP_OPEN_Z", _configMachine.MotionMlcCapOpenPos);
                _iniFile.WriteValue("POSITION", "MLC_CAP_CLOSE_Z", _configMachine.MotionMlcCapClosePos);
                _iniFile.WriteValue("POSITION", "MLC_CENTERING_CLOSE_X1", _configMachine.MotionMlcCenteringCloseX1Pos);
                _iniFile.WriteValue("POSITION", "MLC_CENTERING_OPEN_X1", _configMachine.MotionMlcCenteringOpenX1Pos);
                _iniFile.WriteValue("POSITION", "MLC_CENTERING_CLOSE_X2", _configMachine.MotionMlcCenteringCloseX2Pos);
                _iniFile.WriteValue("POSITION", "MLC_CENTERING_OPEN_X2", _configMachine.MotionMlcCenteringOpenX2Pos);
                
                _iniFile.WriteValue("SPEED", "MLC_CAP_OPEN_Z", _configMachine.MotionMlcCapOpenSpeed);
                _iniFile.WriteValue("SPEED", "MLC_CAP_CLOSE_Z", _configMachine.MotionMlcCapCloseSpeed);
                _iniFile.WriteValue("SPEED", "MLC_CENTERING_CLOSE_X1", _configMachine.MotionMlcCenteringCloseX1Speed);
                _iniFile.WriteValue("SPEED", "MLC_CENTERING_OPEN_X1", _configMachine.MotionMlcCenteringOpenX1Speed);
                _iniFile.WriteValue("SPEED", "MLC_CENTERING_CLOSE_X2", _configMachine.MotionMlcCenteringCloseX2Speed);
                _iniFile.WriteValue("SPEED", "MLC_CENTERING_OPEN_X2", _configMachine.MotionMlcCenteringOpenX2Speed);
                
                _iniFile.WriteValue("ACC", "MLC_CAP_OPEN_Z", _configMachine.MotionMlcCapOpenAcc);
                _iniFile.WriteValue("ACC", "MLC_CAP_CLOSE_Z", _configMachine.MotionMlcCapCloseAcc);
                _iniFile.WriteValue("ACC", "MLC_CENTERING_CLOSE_X1", _configMachine.MotionMlcCenteringCloseX1Acc);
                _iniFile.WriteValue("ACC", "MLC_CENTERING_OPEN_X1", _configMachine.MotionMlcCenteringOpenX1Acc);
                _iniFile.WriteValue("ACC", "MLC_CENTERING_CLOSE_X2", _configMachine.MotionMlcCenteringCloseX2Acc);
                _iniFile.WriteValue("ACC", "MLC_CENTERING_OPEN_X2", _configMachine.MotionMlcCenteringOpenX2Acc);
                
                _iniFile.WriteValue("DEC", "MLC_CAP_OPEN_Z", _configMachine.MotionMlcCapOpenDec);
                _iniFile.WriteValue("DEC", "MLC_CAP_CLOSE_Z", _configMachine.MotionMlcCapCloseDec);
                _iniFile.WriteValue("DEC", "MLC_CENTERING_CLOSE_X1", _configMachine.MotionMlcCenteringCloseX1Dec);
                _iniFile.WriteValue("DEC", "MLC_CENTERING_OPEN_X1", _configMachine.MotionMlcCenteringOpenX1Dec);
                _iniFile.WriteValue("DEC", "MLC_CENTERING_CLOSE_X2", _configMachine.MotionMlcCenteringCloseX2Dec);
                _iniFile.WriteValue("DEC", "MLC_CENTERING_OPEN_X2", _configMachine.MotionMlcCenteringOpenX2Dec);
                
                _iniFile.WriteValue("TIME_OUT", "MLC_CAP_OPEN_Z", _configMachine.MotionMlcCapOpenTimeout);
                _iniFile.WriteValue("TIME_OUT", "MLC_CAP_CLOSE_Z", _configMachine.MotionMlcCapCloseTimeout);
                _iniFile.WriteValue("TIME_OUT", "MLC_CENTERING_CLOSE_X1", _configMachine.MotionMlcCenteringCloseX1Timeout);
                _iniFile.WriteValue("TIME_OUT", "MLC_CENTERING_OPEN_X1", _configMachine.MotionMlcCenteringOpenX1Timeout);
                _iniFile.WriteValue("TIME_OUT", "MLC_CENTERING_CLOSE_X2", _configMachine.MotionMlcCenteringCloseX2Timeout);
                _iniFile.WriteValue("TIME_OUT", "MLC_CENTERING_OPEN_X2", _configMachine.MotionMlcCenteringOpenX2Timeout);

                _iniFile.WriteValue("USE", "CHECK_WAFER_CORRECTION", Convert.ToInt32(_configMachine.CorrectionUse));

                return strMsg;
            }
            catch
            {
                strMsg = "SaveCfg Error.";
                return strMsg;
            }
        }

        /// <summary>
        /// config load function
        /// </summary>
        public string LoadCfg(ref MachineConfigModel configMachine)
        {
            var strMsg = string.Empty;

            //check string
            if (_iniFile == null)
            {
                strMsg = "The LoadCfg inifile does not exist.";
                return strMsg;
            }

            try
            {
                decimal dTemp = 0;

                configMachine.CheckWaferMass                    = _iniFile.ReadValue("CHECK_WAFER", "MASS", 0.0);
                configMachine.CalibrationCycle                  = Convert.ToDateTime(_iniFile.ReadValue("CYCLE", "CALIBRATION_CYCLE", "00:00"));
                configMachine.CheckWaferCycle                   = Convert.ToDateTime(_iniFile.ReadValue("CYCLE", "CHECK_WAFER_CYCLE", "00:00"));
                configMachine.LimitLSL                          = _iniFile.ReadValue("LIMIT", "CHECK_LIMIT_LSL", 0.0);
                configMachine.LimitUSL                          = _iniFile.ReadValue("LIMIT", "CHECK_LIMIT_USL", 0.0);
                configMachine.MeasureBase                       = (MEASUREMENT_BASE)_iniFile.ReadValue("FOUP", "BASE", 0);
                configMachine.WaitNextFoup                      = Convert.ToBoolean(_iniFile.ReadValue("FOUP", "WAIT_NEXT", 1));
                configMachine.UnloadMappingUse                  = Convert.ToBoolean(_iniFile.ReadValue("UNLOAD", "MAPPING_USE", 0));
                configMachine.CalTimeOut                        = _iniFile.ReadValue("CYCLE", "CAL_TIME_OUT", 0);
                configMachine.ZeroTimeOut                       = _iniFile.ReadValue("CYCLE", "ZERO_TIME_OUT", 0);
                configMachine.CalRetry                          = _iniFile.ReadValue("CYCLE", "CAL_RETRY", 0);
                configMachine.ZeroRetry                         = _iniFile.ReadValue("CYCLE", "ZERO_RETRY", 0);
                configMachine.CalStableTime                     = _iniFile.ReadValue("CYCLE", "CAL_STABLE_TIME", 0.0);
                configMachine.ZeroStableTime                    = _iniFile.ReadValue("CYCLE", "ZERO_STABLE_TIME", 0.0);
                configMachine.CalWaitTime                       = _iniFile.ReadValue("CYCLE", "CAL_WAIT_TIME", 0.0);
                configMachine.ZeroWaitTime                      = _iniFile.ReadValue("CYCLE", "ZERO_WAIT_TIME", 0.0);
                configMachine.ArmUse                            = (ARM_USE_MODE)_iniFile.ReadValue("USE", "ARM", 0);
                configMachine.LoadPortUse                       = (LPM_USE_MODE)_iniFile.ReadValue("USE", "LOADPORT", 0);
                configMachine.Wbs1Use                           = Convert.ToBoolean(_iniFile.ReadValue("USE", "WBS1", 0));
                configMachine.Wbs2Use                           = Convert.ToBoolean(_iniFile.ReadValue("USE", "WBS2", 0));
                configMachine.IonUse                            = Convert.ToBoolean(_iniFile.ReadValue("USE", "IONIZER", 0));
                configMachine.MassOffset                        = _iniFile.ReadValue("MASS", "OFFSET", dTemp);
                configMachine.FfuPressure                       = _iniFile.ReadValue("FFUSET", "PRESSURE", 0.0);
                configMachine.FfuRpmLimit                       = _iniFile.ReadValue("FFULIMIT", "RPM", 0);
                configMachine.O2LowLimit                        = _iniFile.ReadValue("O2", "LOW_LIMIT", 0.0);
                configMachine.N2RemoteMode                      = (LPM_N2_REMOTE_MODE)_iniFile.ReadValue("N2", "REMOTE_MODE", 0);
                configMachine.N2SensorMode                      = (LPM_N2_SENSOR_MODE)_iniFile.ReadValue("N2", "SENSOR_MODE", 0);
                configMachine.Wbs1InWaferUse                    = Convert.ToBoolean(_iniFile.ReadValue("USE", "WBS1_IN_WAFER", 0));
                configMachine.MscInWaferUse                     = Convert.ToBoolean(_iniFile.ReadValue("USE", "MSC_IN_WAFER", 0));
                configMachine.Wbs2InWaferUse                    = Convert.ToBoolean(_iniFile.ReadValue("USE", "WBS2_IN_WAFER", 0));
                configMachine.MlcInWaferUse                     = Convert.ToBoolean(_iniFile.ReadValue("USE", "MLC_IN_WAFER", 0));
                configMachine.MeasureRetryUse                   = Convert.ToBoolean(_iniFile.ReadValue("USE", "MEASURE_RETRY_USE", 0));
                configMachine.MeasureRetryCount                 = _iniFile.ReadValue("CYCLE", "MEASURE_RETRY_COUNT", 0);
                configMachine.MapErrorUse                       = Convert.ToBoolean(_iniFile.ReadValue("USE", "MAP_DATA_ERROR", 0));
                configMachine.RobotTimeOut                      = _iniFile.ReadValue("ROBOT_TIME", "TIME_OUT", 0);
                configMachine.OhtTp1Timeout                     = _iniFile.ReadValue("OHT", "TP1_TIME_OUT", 60);
                configMachine.OhtTp2Timeout                     = _iniFile.ReadValue("OHT", "TP2_TIME_OUT", 60);
                configMachine.OhtTp3Timeout                     = _iniFile.ReadValue("OHT", "TP3_TIME_OUT", 60);
                configMachine.OhtTp4Timeout                     = _iniFile.ReadValue("OHT", "TP4_TIME_OUT", 60);

                configMachine.MoveSpeed                         = (ROBOT_ARM_SPEED)_iniFile.ReadValue("ROBOT", "MOVE_SPEED", 1);
                configMachine.AwcSpeed                          = (ROBOT_ARM_SPEED)_iniFile.ReadValue("ROBOT", "AWC_SPEED", 1);
                configMachine.DataDeleteCycle                   = _iniFile.ReadValue("CYCLE", "DATA_DELETE_CYCLE", 0);
                configMachine.CheckWaferDeleteCycle             = _iniFile.ReadValue("CYCLE", "CHECK_WAFER_DELETE_CYCLE", 0);
                configMachine.LogDeleteCycle                    = _iniFile.ReadValue("CYCLE", "LOG_DELETE_CYCLE", 0);
                configMachine.DataViewSpaceMass                 = _iniFile.ReadValue("DATA_VIEW", "DATA_SPACE_MASS", dTemp);
                configMachine.DataViewSpacePressure             = _iniFile.ReadValue("DATA_VIEW", "DATA_SPACE_PRESSURE", dTemp);
                configMachine.DataViewSpaceTemp                 = _iniFile.ReadValue("DATA_VIEW", "DATA_SPACE_TEMPERATURE", dTemp);
                configMachine.DataViewSpaceHumidity             = _iniFile.ReadValue("DATA_VIEW", "DATA_SPACE_HUMIDITY", dTemp);
                
                configMachine.MotionMlcCapOpenPos               = _iniFile.ReadValue("POSITION", "MLC_CAP_OPEN_Z", 0.0);
                configMachine.MotionMlcCapClosePos              = _iniFile.ReadValue("POSITION", "MLC_CAP_CLOSE_Z", 0.0);
                configMachine.MotionMlcCenteringCloseX1Pos      = _iniFile.ReadValue("POSITION", "MLC_CENTERING_CLOSE_X1", 0.0);
                configMachine.MotionMlcCenteringOpenX1Pos       = _iniFile.ReadValue("POSITION", "MLC_CENTERING_OPEN_X1", 0.0);
                configMachine.MotionMlcCenteringCloseX2Pos      = _iniFile.ReadValue("POSITION", "MLC_CENTERING_CLOSE_X2", 0.0);
                configMachine.MotionMlcCenteringOpenX2Pos       = _iniFile.ReadValue("POSITION", "MLC_CENTERING_OPEN_X2", 0.0);
                
                configMachine.MotionMlcCapOpenSpeed             = _iniFile.ReadValue("SPEED", "MLC_CAP_OPEN_Z", 0.0);
                configMachine.MotionMlcCapCloseSpeed            = _iniFile.ReadValue("SPEED", "MLC_CAP_CLOSE_Z", 0.0);
                configMachine.MotionMlcCenteringCloseX1Speed    = _iniFile.ReadValue("SPEED", "MLC_CENTERING_CLOSE_X1", 0.0);
                configMachine.MotionMlcCenteringOpenX1Speed     = _iniFile.ReadValue("SPEED", "MLC_CENTERING_OPEN_X1", 0.0);
                configMachine.MotionMlcCenteringCloseX2Speed    = _iniFile.ReadValue("SPEED", "MLC_CENTERING_CLOSE_X2", 0.0);
                configMachine.MotionMlcCenteringOpenX2Speed     = _iniFile.ReadValue("SPEED", "MLC_CENTERING_OPEN_X2", 0.0);
                
                configMachine.MotionMlcCapOpenAcc               = _iniFile.ReadValue("ACC", "MLC_CAP_OPEN_Z", 0.0);
                configMachine.MotionMlcCapCloseAcc              = _iniFile.ReadValue("ACC", "MLC_CAP_CLOSE_Z", 0.0);
                configMachine.MotionMlcCenteringCloseX1Acc      = _iniFile.ReadValue("ACC", "MLC_CENTERING_CLOSE_X1", 0.0);
                configMachine.MotionMlcCenteringOpenX1Acc       = _iniFile.ReadValue("ACC", "MLC_CENTERING_OPEN_X1", 0.0);
                configMachine.MotionMlcCenteringCloseX2Acc      = _iniFile.ReadValue("ACC", "MLC_CENTERING_CLOSE_X2", 0.0);
                configMachine.MotionMlcCenteringOpenX2Acc       = _iniFile.ReadValue("ACC", "MLC_CENTERING_OPEN_X2", 0.0);
                
                configMachine.MotionMlcCapOpenDec               = _iniFile.ReadValue("DEC", "MLC_CAP_OPEN_Z", 0.0);
                configMachine.MotionMlcCapCloseDec              = _iniFile.ReadValue("DEC", "MLC_CAP_CLOSE_Z", 0.0);
                configMachine.MotionMlcCenteringCloseX1Dec      = _iniFile.ReadValue("DEC", "MLC_CENTERING_CLOSE_X1", 0.0);
                configMachine.MotionMlcCenteringOpenX1Dec       = _iniFile.ReadValue("DEC", "MLC_CENTERING_OPEN_X1", 0.0);
                configMachine.MotionMlcCenteringCloseX2Dec      = _iniFile.ReadValue("DEC", "MLC_CENTERING_CLOSE_X2", 0.0);
                configMachine.MotionMlcCenteringOpenX2Dec       = _iniFile.ReadValue("DEC", "MLC_CENTERING_OPEN_X2", 0.0);
                
                configMachine.MotionMlcCapOpenTimeout           = _iniFile.ReadValue("TIME_OUT", "MLC_CAP_OPEN_Z", 0);
                configMachine.MotionMlcCapCloseTimeout          = _iniFile.ReadValue("TIME_OUT", "MLC_CAP_CLOSE_Z", 0);
                configMachine.MotionMlcCenteringCloseX1Timeout  = _iniFile.ReadValue("TIME_OUT", "MLC_CENTERING_CLOSE_X1", 0);
                configMachine.MotionMlcCenteringOpenX1Timeout   = _iniFile.ReadValue("TIME_OUT", "MLC_CENTERING_OPEN_X1", 0);
                configMachine.MotionMlcCenteringCloseX2Timeout  = _iniFile.ReadValue("TIME_OUT", "MLC_CENTERING_CLOSE_X2", 0);
                configMachine.MotionMlcCenteringOpenX2Timeout   = _iniFile.ReadValue("TIME_OUT", "MLC_CENTERING_OPEN_X2", 0);

                configMachine.CorrectionUse = Convert.ToBoolean(_iniFile.ReadValue("USE", "CHECK_WAFER_CORRECTION", 0));

                _configMachine.Copy(configMachine);
                return strMsg;
            }

            catch
            {
                strMsg = "LoadCfg Error.";
                return strMsg;
            }
        }

        /// <summary>
        /// config value load function
        /// </summary>
        public string LoadValue(ref double fPressure, ref double fCurrent, ref double fCorrection)
        {
            var strMsg = string.Empty;

            //check string
            if (_iniFile == null)
            {
                strMsg = "The LoadValue inifile does not exist.";
                return strMsg;
            }

            try
            {
                fPressure = _iniFile.ReadValue("REFERENCE", "PRESSURE", 0.0);
                fCurrent = _iniFile.ReadValue("REFERENCE", "CURRENT", 0.0);
                fCorrection = _iniFile.ReadValue("REFERENCE", "CORRECTION", 0.0);

                return strMsg;
            }

            catch
            {
                strMsg = "LoadValue Error.";
                return strMsg;
            }
        }

        public bool LoadConnectionConfig(ref ComConnectInfo[] comPortsConns, ref EthernetConnectInfo[] ethernetConns)
        {
            try
            {
                if (!_procDevice.IsLoadedMachineConfig)
                    _procDevice.LoadConfigsFromFile();

                comPortsConns = _procDevice.GetComPortsConnnectionInfo();
                ethernetConns = _procDevice.GetEthernetConnnectionInfo();

                _comPortsConns = comPortsConns;
                _ethernetConns = ethernetConns;

                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool SaveConnectionConfig(ComConnectInfo[] comPortsConns, EthernetConnectInfo[] ethernetConns)
        {
            try
            {
                _procDevice.ApplyComPortsConnectionInfo(comPortsConns);
                _comPortsConns = comPortsConns;

                _procDevice.ApplyEthernetConnectionInfo(ethernetConns);
                _ethernetConns = ethernetConns;

                _procDevice.SaveConfigsToFile();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public ComConnectInfo CreateAComInfo(string comPortName, int nBaudRate)
        {
            var connInfo = new ComConnectInfo();

            connInfo.ComPortName = comPortName;
            connInfo.ComBaudRate = nBaudRate;

            return connInfo;
        }

        public EthernetConnectInfo CreateAEthernetInfo(string ipAddress, int port)
        {
            var ethernetConn = new EthernetConnectInfo();

            ethernetConn.IpAddress = ipAddress;
            ethernetConn.PortNo = port;

            return ethernetConn;
        }

        public bool UpdateConnectionConfig(ComConnectInfo[] comPortsConns, EthernetConnectInfo[] ethernetConns)
        {
            try
            {
                if(!_procDevice.ApplyAndSaveComPortCfg(comPortsConns))
                    return false;

                _comPortsConns = comPortsConns;

                if(!_procDevice.ApplyAndSaveEthernetConnCfg(ethernetConns))
                    return false;

                _ethernetConns = ethernetConns;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateMachineConfig(MachineConfigModel configMachine)
        {
            try
            {
                _configMachine.Copy(configMachine);
                return true;
            }
            catch
            {
                return false;
            }
        }
        #endregion </Configuration file>

        public ComConnectInfo[] GetModelComPortsConfigs()
        {
            return _comPortsConns;
        }

        public EthernetConnectInfo[] GetModelEthernetConfigs()
        {
            return _ethernetConns;
        }

        public MachineConfigModel GetMachineConfig()
        {
            return _configMachine;
        }
    }

    public class MachineConfigModel
    {
        #region <Properties - Machine Config>
        public double CheckWaferMass;
        public DateTime CalibrationCycle;
        public DateTime CheckWaferCycle;
        public double LimitLSL;
        public double LimitUSL;
        public MEASUREMENT_BASE MeasureBase;
        public bool WaitNextFoup;
        public bool UnloadMappingUse;
        public int CalTimeOut;
        public int ZeroTimeOut;
        public int CalRetry;
        public int ZeroRetry;
        public double CalStableTime;
        public double ZeroStableTime;
        public double CalWaitTime;
        public double ZeroWaitTime;
        public ARM_USE_MODE ArmUse;
        public LPM_USE_MODE LoadPortUse;
        public bool Wbs1Use;
        public bool Wbs2Use;
        public bool IonUse;
        public decimal MassOffset;
        public double FfuPressure;
        public int FfuRpmLimit;
        public double O2LowLimit;
        public LPM_N2_REMOTE_MODE N2RemoteMode;
        public LPM_N2_SENSOR_MODE N2SensorMode;
        public bool Wbs1InWaferUse;
        public bool MscInWaferUse;
        public bool Wbs2InWaferUse;
        public bool MlcInWaferUse;
        public bool MeasureRetryUse;
        public int MeasureRetryCount;
        public bool MapErrorUse;
        public int RobotTimeOut;
        public int OhtTp1Timeout;
        public int OhtTp2Timeout;
        public int OhtTp3Timeout;
        public int OhtTp4Timeout;

        public ROBOT_ARM_SPEED MoveSpeed;
        public ROBOT_ARM_SPEED AwcSpeed;
        public int DataDeleteCycle;
        public int CheckWaferDeleteCycle;
        public int LogDeleteCycle;
        public decimal DataViewSpaceMass;
        public decimal DataViewSpacePressure;
        public decimal DataViewSpaceTemp;
        public decimal DataViewSpaceHumidity;
        
        public double MotionMlcCapOpenPos;
        public double MotionMlcCapClosePos;
        public double MotionMlcCenteringCloseX1Pos;
        public double MotionMlcCenteringOpenX1Pos;
        public double MotionMlcCenteringCloseX2Pos;
        public double MotionMlcCenteringOpenX2Pos;
        
        public double MotionMlcCapOpenSpeed;
        public double MotionMlcCapCloseSpeed;
        public double MotionMlcCenteringCloseX1Speed;
        public double MotionMlcCenteringOpenX1Speed;
        public double MotionMlcCenteringCloseX2Speed;
        public double MotionMlcCenteringOpenX2Speed;
        
        public double MotionMlcCapOpenAcc;
        public double MotionMlcCapCloseAcc;
        public double MotionMlcCenteringCloseX1Acc;
        public double MotionMlcCenteringOpenX1Acc;
        public double MotionMlcCenteringCloseX2Acc;
        public double MotionMlcCenteringOpenX2Acc;
        
        public double MotionMlcCapOpenDec;
        public double MotionMlcCapCloseDec;
        public double MotionMlcCenteringCloseX1Dec;
        public double MotionMlcCenteringOpenX1Dec;
        public double MotionMlcCenteringCloseX2Dec;
        public double MotionMlcCenteringOpenX2Dec;
        
        public int MotionMlcCapOpenTimeout;
        public int MotionMlcCapCloseTimeout;
        public int MotionMlcCenteringCloseX1Timeout;
        public int MotionMlcCenteringOpenX1Timeout;
        public int MotionMlcCenteringCloseX2Timeout;
        public int MotionMlcCenteringOpenX2Timeout;

        public bool CorrectionUse;
        #endregion </Properties - Machine Config>

        internal void Init()
        {
            CheckWaferMass                      = 0;
            CalibrationCycle                    = new DateTime();
            CheckWaferCycle                     = new DateTime();
            LimitLSL                            = 0.0;
            LimitUSL                            = 0.0;
            MeasureBase                         = MEASUREMENT_BASE.FOUP_BASE;
            WaitNextFoup                        = true;
            UnloadMappingUse                    = true;
            CalTimeOut                          = 0;
            ZeroTimeOut                         = 0;
            CalRetry                            = 0;
            ZeroRetry                           = 0;
            CalStableTime                       = 0.0;
            ZeroStableTime                      = 0.0;
            CalWaitTime                         = 0.0;
            ZeroWaitTime                        = 0.0;
            ArmUse                              = ARM_USE_MODE.ALL;
            LoadPortUse                         = LPM_USE_MODE.ALL;
            Wbs1Use                             = true;
            Wbs2Use                             = true;
            IonUse                              = true;
            MassOffset                          = 0;
            FfuPressure                         = 0.0;
            FfuRpmLimit                         = 0;
            O2LowLimit                          = 0.0;
            N2RemoteMode                        = LPM_N2_REMOTE_MODE.ON;
            N2SensorMode                        = LPM_N2_SENSOR_MODE.AND;
            Wbs1InWaferUse                      = true;
            MscInWaferUse                       = true;
            Wbs2InWaferUse                      = true;
            MlcInWaferUse                       = true;
            MeasureRetryUse                     = true;
            MeasureRetryCount                   = 0;
            MapErrorUse                         = true;
            RobotTimeOut                        = 0;
            OhtTp1Timeout                       = 0;
            OhtTp2Timeout                       = 0;
            OhtTp3Timeout                       = 0;
            OhtTp4Timeout                       = 0;

            MoveSpeed                           = ROBOT_ARM_SPEED.HIGH;
            AwcSpeed                            = ROBOT_ARM_SPEED.HIGH;
            DataDeleteCycle                     = 0;
            CheckWaferDeleteCycle               = 0;
            LogDeleteCycle                      = 0;
            DataViewSpaceMass                   = 0;
            DataViewSpacePressure               = 0;
            DataViewSpaceTemp                   = 0;
            DataViewSpaceHumidity               = 0;
            
            MotionMlcCapOpenPos                 = 0.0;
            MotionMlcCapClosePos                = 0.0;
            MotionMlcCenteringCloseX1Pos        = 0.0;
            MotionMlcCenteringOpenX1Pos         = 0.0;
            MotionMlcCenteringCloseX2Pos        = 0.0;
            MotionMlcCenteringOpenX2Pos         = 0.0;
            
            MotionMlcCapOpenSpeed               = 0.0;
            MotionMlcCapCloseSpeed              = 0.0;
            MotionMlcCenteringCloseX1Speed      = 0.0;
            MotionMlcCenteringOpenX1Speed       = 0.0;
            MotionMlcCenteringCloseX2Speed      = 0.0;
            MotionMlcCenteringOpenX2Speed       = 0.0;
            
            MotionMlcCapOpenAcc                 = 0.0;
            MotionMlcCapCloseAcc                = 0.0;
            MotionMlcCenteringCloseX1Acc        = 0.0;
            MotionMlcCenteringOpenX1Acc         = 0.0;
            MotionMlcCenteringCloseX2Acc        = 0.0;
            MotionMlcCenteringOpenX2Acc         = 0.0;
            
            MotionMlcCapOpenDec                 = 0.0;
            MotionMlcCapCloseDec                = 0.0;
            MotionMlcCenteringCloseX1Dec        = 0.0;
            MotionMlcCenteringOpenX1Dec         = 0.0;
            MotionMlcCenteringCloseX2Dec        = 0.0;
            MotionMlcCenteringOpenX2Dec         = 0.0;
            
            MotionMlcCapOpenTimeout             = 0;
            MotionMlcCapCloseTimeout            = 0;
            MotionMlcCenteringCloseX1Timeout    = 0;
            MotionMlcCenteringOpenX1Timeout     = 0;
            MotionMlcCenteringCloseX2Timeout    = 0;
            MotionMlcCenteringOpenX2Timeout     = 0;

            CorrectionUse = true;
        }

        internal void Copy(MachineConfigModel srcConfigMachine)
        {
            try
            {
                this.CheckWaferMass                     = srcConfigMachine.CheckWaferMass;
                this.CalibrationCycle                   = srcConfigMachine.CalibrationCycle;
                this.CheckWaferCycle                    = srcConfigMachine.CheckWaferCycle;
                this.LimitLSL                           = srcConfigMachine.LimitLSL;
                this.LimitUSL                           = srcConfigMachine.LimitUSL;
                this.MeasureBase                        = srcConfigMachine.MeasureBase;
                this.WaitNextFoup                       = srcConfigMachine.WaitNextFoup;
                this.UnloadMappingUse                   = srcConfigMachine.UnloadMappingUse;
                this.CalTimeOut                         = srcConfigMachine.CalTimeOut;
                this.ZeroTimeOut                        = srcConfigMachine.ZeroTimeOut;
                this.CalRetry                           = srcConfigMachine.CalRetry;
                this.ZeroRetry                          = srcConfigMachine.ZeroRetry;
                this.CalStableTime                      = srcConfigMachine.CalStableTime;
                this.ZeroStableTime                     = srcConfigMachine.ZeroStableTime;
                this.CalWaitTime                        = srcConfigMachine.CalWaitTime;
                this.ZeroWaitTime                       = srcConfigMachine.ZeroWaitTime;
                this.ArmUse                             = srcConfigMachine.ArmUse;
                this.LoadPortUse                        = srcConfigMachine.LoadPortUse;
                this.Wbs1Use                            = srcConfigMachine.Wbs1Use;
                this.Wbs2Use                            = srcConfigMachine.Wbs2Use;
                this.IonUse                             = srcConfigMachine.IonUse;
                this.MassOffset                         = srcConfigMachine.MassOffset;
                this.FfuPressure                        = srcConfigMachine.FfuPressure;
                this.FfuRpmLimit                        = srcConfigMachine.FfuRpmLimit;
                this.O2LowLimit                         = srcConfigMachine.O2LowLimit;
                this.N2RemoteMode                       = srcConfigMachine.N2RemoteMode;
                this.N2SensorMode                       = srcConfigMachine.N2SensorMode;
                this.Wbs1InWaferUse                     = srcConfigMachine.Wbs1InWaferUse;
                this.MscInWaferUse                      = srcConfigMachine.MscInWaferUse;
                this.Wbs2InWaferUse                     = srcConfigMachine.Wbs2InWaferUse;
                this.MlcInWaferUse                      = srcConfigMachine.MlcInWaferUse;
                this.MeasureRetryUse                    = srcConfigMachine.MeasureRetryUse;
                this.MeasureRetryCount                  = srcConfigMachine.MeasureRetryCount;
                this.MapErrorUse                        = srcConfigMachine.MapErrorUse;
                this.RobotTimeOut                       = srcConfigMachine.RobotTimeOut;
                this.OhtTp1Timeout                      = srcConfigMachine.OhtTp1Timeout;
                this.OhtTp2Timeout                      = srcConfigMachine.OhtTp2Timeout;
                this.OhtTp3Timeout                      = srcConfigMachine.OhtTp3Timeout;
                this.OhtTp4Timeout                      = srcConfigMachine.OhtTp4Timeout;

                this.MoveSpeed                          = srcConfigMachine.MoveSpeed;
                this.AwcSpeed                           = srcConfigMachine.AwcSpeed;
                this.DataDeleteCycle                    = srcConfigMachine.DataDeleteCycle;
                this.CheckWaferDeleteCycle              = srcConfigMachine.CheckWaferDeleteCycle;
                this.LogDeleteCycle                     = srcConfigMachine.LogDeleteCycle;
                this.DataViewSpaceMass                  = srcConfigMachine.DataViewSpaceMass;
                this.DataViewSpacePressure              = srcConfigMachine.DataViewSpacePressure;
                this.DataViewSpaceTemp                  = srcConfigMachine.DataViewSpaceTemp;
                this.DataViewSpaceHumidity              = srcConfigMachine.DataViewSpaceHumidity;
                
                this.MotionMlcCapOpenPos                = srcConfigMachine.MotionMlcCapOpenPos;
                this.MotionMlcCapClosePos               = srcConfigMachine.MotionMlcCapClosePos;
                this.MotionMlcCenteringCloseX1Pos       = srcConfigMachine.MotionMlcCenteringCloseX1Pos;
                this.MotionMlcCenteringOpenX1Pos        = srcConfigMachine.MotionMlcCenteringOpenX1Pos;
                this.MotionMlcCenteringCloseX2Pos       = srcConfigMachine.MotionMlcCenteringCloseX2Pos;
                this.MotionMlcCenteringOpenX2Pos        = srcConfigMachine.MotionMlcCenteringOpenX2Pos;
                
                this.MotionMlcCapOpenSpeed              = srcConfigMachine.MotionMlcCapOpenSpeed;
                this.MotionMlcCapCloseSpeed             = srcConfigMachine.MotionMlcCapCloseSpeed;
                this.MotionMlcCenteringCloseX1Speed     = srcConfigMachine.MotionMlcCenteringCloseX1Speed;
                this.MotionMlcCenteringOpenX1Speed      = srcConfigMachine.MotionMlcCenteringOpenX1Speed;
                this.MotionMlcCenteringCloseX2Speed     = srcConfigMachine.MotionMlcCenteringCloseX2Speed;
                this.MotionMlcCenteringOpenX2Speed      = srcConfigMachine.MotionMlcCenteringOpenX2Speed;
                
                this.MotionMlcCapOpenAcc                = srcConfigMachine.MotionMlcCapOpenAcc;
                this.MotionMlcCapCloseAcc               = srcConfigMachine.MotionMlcCapCloseAcc;
                this.MotionMlcCenteringCloseX1Acc       = srcConfigMachine.MotionMlcCenteringCloseX1Acc;
                this.MotionMlcCenteringOpenX1Acc        = srcConfigMachine.MotionMlcCenteringOpenX1Acc;
                this.MotionMlcCenteringCloseX2Acc       = srcConfigMachine.MotionMlcCenteringCloseX2Acc;
                this.MotionMlcCenteringOpenX2Acc        = srcConfigMachine.MotionMlcCenteringOpenX2Acc;
                
                this.MotionMlcCapOpenDec                = srcConfigMachine.MotionMlcCapOpenDec;
                this.MotionMlcCapCloseDec               = srcConfigMachine.MotionMlcCapCloseDec;
                this.MotionMlcCenteringCloseX1Dec       = srcConfigMachine.MotionMlcCenteringCloseX1Dec;
                this.MotionMlcCenteringOpenX1Dec        = srcConfigMachine.MotionMlcCenteringOpenX1Dec;
                this.MotionMlcCenteringCloseX2Dec       = srcConfigMachine.MotionMlcCenteringCloseX2Dec;
                this.MotionMlcCenteringOpenX2Dec        = srcConfigMachine.MotionMlcCenteringOpenX2Dec;
                
                this.MotionMlcCapOpenTimeout            = srcConfigMachine.MotionMlcCapOpenTimeout;
                this.MotionMlcCapCloseTimeout           = srcConfigMachine.MotionMlcCapCloseTimeout;
                this.MotionMlcCenteringCloseX1Timeout   = srcConfigMachine.MotionMlcCenteringCloseX1Timeout;
                this.MotionMlcCenteringOpenX1Timeout    = srcConfigMachine.MotionMlcCenteringOpenX1Timeout;
                this.MotionMlcCenteringCloseX2Timeout   = srcConfigMachine.MotionMlcCenteringCloseX2Timeout;
                this.MotionMlcCenteringOpenX2Timeout    = srcConfigMachine.MotionMlcCenteringOpenX2Timeout;

                this.CorrectionUse                      = srcConfigMachine.CorrectionUse;
            }
            catch
            {
            }
        }

        public bool[] GetArmUseState()
        {
            bool[] ArmUseState = new bool[2];

            if (ArmUse == ARM_USE_MODE.ALL)
            {
                ArmUseState[(int)ROBOT_ARM_ID.DOWN] = true;
                ArmUseState[(int)ROBOT_ARM_ID.UP] = true;
            }
            else if (ArmUse == ARM_USE_MODE.ARM_UP)
            {
                ArmUseState[(int)ROBOT_ARM_ID.DOWN] = false;
                ArmUseState[(int)ROBOT_ARM_ID.UP] = true;
            }
            else
            {
                ArmUseState[(int)ROBOT_ARM_ID.DOWN] = true;
                ArmUseState[(int)ROBOT_ARM_ID.UP] = false;
            }

            return ArmUseState;
        }
    }
}
