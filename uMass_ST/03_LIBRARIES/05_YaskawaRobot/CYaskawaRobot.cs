#define LOGGING

using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;

using uMass_ST.Definitions;
using uMass_ST.Utilities;
using uMass_ST.Libraries.YaskawaRobot;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Libraries
{
    public struct ArmStatus
    {
        public bool IsReserve1;
        public bool IsUnitStatus;
        public bool IsServoStatus;
        public bool IsErrorStatus;
        public bool IsControllerBatteryStatus;
        public bool IsWaferPresenceStatus1;
        public bool IsWaferPresenceStatus2;
        public bool IsReserve2;
    }

    public struct ArmStatusInfo
    {
        public bool IsWaferPresenceOnBlade1;
        public bool IsWaferPresenceOnBlade2;
        public bool IsBlade1SolenoidChucking;
        public bool IsBlade2SolenoidChucking;
    }

    /// <summary>
    /// RobotArm class lib.
    /// </summary>
    public class CYaskawaRobot
    {
        #region <Defines>
        private const int TIME_OUT_SEND = 500; // 500ms
        private const int RESPONSE_TIME_OUT = 20000;
        private const int EXECUTION_TIME_OUT = 20000;
        private const int CSOL_EXECUTION_TIME_OUT = 500;
        #endregion </Defines>

        #region <Properties>
        /// <summary>
        /// Robot ID
        /// </summary>
        public int RobotID;

        public string IpAddr;
        public int PortNo;
        private NETSOCKET _socket;
        private Thread _thrConnect;
        private Thread _thrRev;
        private int _timeOutConnect;
        private int _maxTimeConnect;

        public double fAwcX = 0.0;
        public double fAwcY = 0.0;

        private IniFile _iniFile;

        public bool IsDeviceOpened { set; get; }

        public bool IsInitialized { set; get; }

        public bool[] IsRunning { set; get; }

        public bool IsError { set; get; }

        private string m_sErrMsg = string.Empty;

        public string ErrMsg
        {
            get
            {
                return m_sErrMsg;
            }

            set
            {
                if (value != string.Empty)
                    IsError = true;
                else
                    IsError = false;

                m_sErrMsg = value;
            }
        }

        private string strCmd = string.Empty;
        private bool IsResCheck = false;
        private bool IsExcCheck = false;

        private ArmStatus _robotStatus;
        private ArmStatusInfo _robotStatusInfo;
        #endregion </Properties>
        /// <summary>
        /// class 생성자
        /// </summary>
        public CYaskawaRobot()
        {
            InitilizeProperties();
            InitializeIni();
            //create struct
            _socket = new NETSOCKET();
        }

        private void InitilizeProperties()
        {
            //set init.
            RobotID = 0;

            //create
            IpAddr = "192.168.1.1";
            PortNo = 12800;

            //clear
            IsDeviceOpened = false;
            IsRunning = new bool[(int)ROBOT_ARM_ID.MAX];
            IsInitialized = false;

            _robotStatus = new ArmStatus();
            _robotStatusInfo = new ArmStatusInfo();
        }

        #region <Config file>
        /// <summary>
        /// Initialize INI onject and configuration directory
        /// </summary>
        private void InitializeIni()
        {
            var sfile = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_MACHINE_FOLDER + DEF_MACHINE._FILE_SETUP_FOLDER + "Setup.ini";

            if (File.Exists(sfile))
                _iniFile = new IniFile(sfile);
            else
            {
                _iniFile = new IniFile(sfile);
                SaveCfg();
            }
        }

        /// <summary>
        /// Load Config function from INI file
        /// </summary>
        /// <param name="sFileName">string path and file</param>
        public void LoadCfg()
        {
            //check string
            if (_iniFile == null)
            {
                WriteLogModule(DEVICE_MODULE_ID.ROBOT_ARM, "The Robot Arm inifile does not exist.", MSG_TYPE.WARNING);
                return;
            }
            //set default
            RobotID = 0;
            IpAddr = "192.168.1.1";
            PortNo = 12800;

            try
            {
                var stmp = _iniFile.ReadValue("ROBOT_ARM", "IP_ADDR", "192.168.1.1");
                if (stmp != "")
                    IpAddr = stmp;

                PortNo = _iniFile.ReadValue("ROBOT_ARM", "PORT", 12800);
            }
            catch
            {
                WriteLogModule(DEVICE_MODULE_ID.ROBOT_ARM, "LoadCfg Warning.", MSG_TYPE.WARNING);
            }
        }

        /// <summary>
        /// Save config function
        /// </summary>
        public void SaveCfg()
        {
            //check string
            if (_iniFile == null)
            {
                WriteLogModule(DEVICE_MODULE_ID.ROBOT_ARM, "The Robot Arm inifile does not exist.", MSG_TYPE.WARNING);
                return;
            }

            try
            {
                _iniFile.WriteValue("ROBOT_ARM", "IP_ADDR", IpAddr);
                _iniFile.WriteValue("ROBOT_ARM", "PORT", PortNo);
            }
            catch
            {
                WriteLogModule(DEVICE_MODULE_ID.ROBOT_ARM, "SaveCfg Warning.", MSG_TYPE.WARNING);
            }
        }
        #endregion </Config file>

        /// <summary>
        /// Device connection function
        /// </summary>
        public bool ConnectDevice()
        {
            //Old connection close
            CloseDevice();

            //clear port open flag
            IsDeviceOpened = false;
            IsInitialized = false;
            IsRunning[(int)ROBOT_ARM_ID.UP] = false;
            IsRunning[(int)ROBOT_ARM_ID.DOWN] = false;

            try
            {
                //set port
                _socket.iPortNum = PortNo;
                //set IP Address
                _socket.IpAddr = IPAddress.Parse(IpAddr);

                //clear time out
                _timeOutConnect = 0;
                _maxTimeConnect = 2;

                //create connect thread
                _thrConnect = new Thread(new ThreadStart(DevConnTrdProc));
                //Start thread
                _thrConnect.Start();

                //Init.Err Message
                RobotArmCom.InitErrMsg();
                RobotArmCom.InitServoErrMsg();
            }
            catch
            {
                WriteLogModule(DEVICE_MODULE_ID.ROBOT_ARM, "ROBOT_ARM ConnectDevice Warning.", MSG_TYPE.WARNING);
                return false;
            }

            return true;
        }

        /// <summary>
        /// Device connection thread procedure
        /// </summary>
        private void DevConnTrdProc()
        {
            //Thread loop
            while (true)
            {
                try
                {
                    //check connected flag
                    if (!IsDeviceOpened)
                    {
                        //Old Client tcp clear
                        _socket.TcpClnt = null;
                        //create Client tcp
                        _socket.TcpClnt = new TcpClient();

                        //Connect RFID
                        _socket.TcpClnt.Connect(_socket.IpAddr, _socket.iPortNum);
                        //check connected
                        if (_socket.TcpClnt.Connected)
                        {
                            //set buffer size
                            _socket.TcpClnt.ReceiveBufferSize = 30000;
                            _socket.TcpClnt.SendBufferSize = 2048;

                            //Get network stream
                            _socket.NetStream = _socket.TcpClnt.GetStream();

                            //clear time out count
                            _timeOutConnect = 0;
                            //set connected flag
                            IsDeviceOpened = true;

                            //create Rev thread
                            _thrRev = new Thread(new ThreadStart(DevRevTrdProc));
                            //Start thread
                            _thrRev.Start();

                            break;
                        }
                    }
                    else
                        break;
                }
                catch
                {
                    WriteLogModule(DEVICE_MODULE_ID.ROBOT_ARM, "ROBOT_ARM DevConnTrdProc Warning.", MSG_TYPE.WARNING);
                }

                //increment time out counter
                _timeOutConnect++;
                //check time out
                if (_timeOutConnect >= _maxTimeConnect)
                    break;
            }
        }

        /// <summary>
        /// Device Recieve thread procedure
        /// </summary>
        private void DevRevTrdProc()
        {
            string sResponse = string.Empty;
            string sErr = string.Empty;
            string[] sSplit;
            byte[] ucRx = new byte[4096];
            int nReadSize = 0;

            //Thread loop
            while (true)
            {
                //check data available
                if (_socket.NetStream.DataAvailable)
                {
                    //read data
                    nReadSize = _socket.NetStream.Read(ucRx, 0, ucRx.Length);

                    //add string
                    sResponse = ByteToStr(ucRx, nReadSize);

                    sResponse = sResponse.Replace(RobotArmCom.CR.ToString(), string.Empty);

                    //clear old buffer
                    Array.Clear(ucRx, 0, ucRx.Length);

                    //check rec data
                    if (sResponse.Contains(RobotArmCom.RESPONSE))
                    {
                        //response Check
                        sSplit = sResponse.Split(',');

                        if (sSplit.Length < 6)
                            m_sErrMsg = "Robot Response Length Error";

                        if (sSplit[4] != strCmd)
                        {
                            Thread.Sleep(1);
                            continue;
                        }

                        int[] nStatus = new int[sSplit[2].Length];
                        for (int i = 0; i < sSplit[2].Length; i++)
                            nStatus[i] = Convert.ToInt32(sSplit[2].Substring(i, 1), 16);

                        SetStatus(nStatus);

                        if (strCmd == RobotArmCom.RSTS)
                        {
                            int[] nStatusInfo = new int[sSplit[6].Length];
                            for (int i = 0; i < sSplit[6].Length; i++)
                                nStatusInfo[i] = Convert.ToInt32(sSplit[6].Substring(i, 1), 16);

                            SetStatusInfo(nStatusInfo);
                        }

                        if (strCmd == RobotArmCom.RAWC)
                        {
                            fAwcX = Convert.ToDouble(sSplit[5]);
                            fAwcY = Convert.ToDouble(sSplit[6]);
                        }
                        WriteLogModule(DEVICE_MODULE_ID.ROBOT_ARM, "RECV : " + sResponse, MSG_TYPE.WORK);
                        IsResCheck = true;
                    }
                    else if (sResponse.Contains(RobotArmCom.END_OF_EXECUTION))
                    {
                        //response Check
                        sSplit = sResponse.Split(',');

                        if (sSplit.Length < 4)
                            m_sErrMsg = "Robot Execution Length Error";

                        if (sSplit[4] != strCmd)
                        {
                            Thread.Sleep(1);
                            continue;
                        }

                        int nErrorCode = Convert.ToInt32(sSplit[3].Substring(1, sSplit[3].Length - 1), 16);
                        int nErrorCheck = Convert.ToInt32(sSplit[3].Substring(1, 1), 16);

                        if (nErrorCode != 0)
                        {
                            if (nErrorCheck >= 1 && nErrorCheck <= 5)
                            {
                                nErrorCode = Convert.ToInt32(sSplit[3].Substring(2, sSplit[3].Length - 2), 16);
                                m_sErrMsg = GetServoErrMsg(nErrorCode);
                            }
                            else
                                m_sErrMsg = GetErrMsg(nErrorCode);
                            
                            if (m_sErrMsg == "ROBOT" || m_sErrMsg == "ROBOT SERVO")
                                m_sErrMsg += sSplit[3].Substring(1, sSplit[3].Length - 1);
                        }

                        int[] nStatus = new int[sSplit[2].Length];
                        for (int i = 0; i < sSplit[2].Length; i++)
                            nStatus[i] = Convert.ToInt32(sSplit[2].Substring(i, 1), 16);

                        SetStatus(nStatus);
                        WriteLogModule(DEVICE_MODULE_ID.ROBOT_ARM, "EXEC : " + sResponse, MSG_TYPE.WORK);
                        IsExcCheck = true;
                    }
                }
                Thread.Sleep(1);
            }
        }

        /// <summary>
        /// Close Port function
        /// </summary>
        public void CloseDevice()
        {
            if (IsDeviceOpened)
                SetTransportMode(0);

            //clear open flag
            IsDeviceOpened = false;
            IsInitialized = false;

            //check null connection thread
            if (_thrConnect != null)
            {
                try
                {
                    //Stop thread
                    _thrConnect.Abort();
                }
                catch
                {
                    WriteLogModule(DEVICE_MODULE_ID.ROBOT_ARM, "ROBOT_ARM CloseDevice Warning.", MSG_TYPE.WARNING);
                }

                //clear resource
                _thrConnect = null;
            }

            //check null connection thread
            if (_thrRev != null)
            {
                try
                {
                    //Stop thread
                    _thrRev.Abort();
                }
                catch
                {
                }

                //clear resource
                _thrRev = null;
            }

            //check stream
            if (_socket.NetStream != null)
            {
                try
                {
                    //close stream
                    _socket.NetStream.Close();
                    _socket.NetStream.Dispose();
                }
                catch
                {
                    WriteLogModule(DEVICE_MODULE_ID.ROBOT_ARM, "ROBOT_ARM CloseDevice Warning.", MSG_TYPE.WARNING);
                }
            }

            //check TcpClient
            if (_socket.TcpClnt != null)
            {
                try
                {
                    //Close tcp client
                    _socket.TcpClnt.Close();
                }
                catch
                {
                    WriteLogModule(DEVICE_MODULE_ID.ROBOT_ARM, "ROBOT_ARM CloseDevice Warning.", MSG_TYPE.WARNING);
                }

                _socket.TcpClnt = null;
            }

            return;
        }

        #region <Send and receive command>

        private string SendCmd(string sCmd, string sParams, bool isChkAck)
        {
            string sSendCmd = string.Empty;

            //check Device open
            if (!IsDeviceOpened)
            {
                ErrMsg = "Robot Device Not Open.";
                return ErrMsg;
            }

            try
            {
                //create command
                sSendCmd = RobotArmCom.START + RobotArmCom.DELIMITER + RobotArmCom.UNO + RobotArmCom.DELIMITER;
                sSendCmd += sCmd + sParams + RobotArmCom.CR;

                //get string to byte buff
                byte[] ucTx = StrToByte(sSendCmd);
                //check null
                if (ucTx != null)
                {
                    //Write stream
                    IsResCheck = false;
                    IsExcCheck = false;
                    _socket.NetStream.Write(ucTx, 0, ucTx.Length);
                    WriteLogModule(DEVICE_MODULE_ID.ROBOT_ARM, "SEND : " + sSendCmd.Replace("\r", string.Empty), MSG_TYPE.WORK);
                    ErrMsg = ResData(isChkAck);
                }
                else
                    ErrMsg = "There is an error in the Robot command format.";
                //tx check null
            }
            catch (Exception err) { ErrMsg = err.Message; err = null; }

            return ErrMsg;
        }

        /// <summary>
        /// Response data function
        /// </summary>
        /// <param name="isChkAck">boolean Check Ack flag</param>
        /// <returns></returns>
        private string ResData(bool isChkAck)
        {
            uint nTick = Win32.GetTickCount();

            try
            {
                do
                {
                    if (m_sErrMsg != string.Empty)
                        return m_sErrMsg;

                    //check time out
                    if ((Win32.GetTickCount() - nTick) > RESPONSE_TIME_OUT)
                    {
                        m_sErrMsg = "Robot Response Time Out";
                        return m_sErrMsg;
                    }

                    if (IsResCheck)
                        break;

                    //sleep
                    Thread.Sleep(1);
                    System.Windows.Forms.Application.DoEvents();

                } while (true);

                if (isChkAck)
                    m_sErrMsg = ExecutionData();

                return m_sErrMsg;
            }
            catch
            {
                m_sErrMsg = "Robot ResData Error";
                return m_sErrMsg;
            }
        }

        /// <summary>
        /// Execution data function
        /// </summary>
        /// <returns></returns>
        private string ExecutionData()
        {
            uint nTick = Win32.GetTickCount();

            try
            {
                do
                {
                    if (m_sErrMsg != string.Empty)
                        return m_sErrMsg;

                    //check time out
                    if ((Win32.GetTickCount() - nTick) > EXECUTION_TIME_OUT)
                    {
                        m_sErrMsg = "Robot End Of Execution Time Out";
                        return m_sErrMsg;
                    }

                    if (IsExcCheck)
                        break;

                    //sleep
                    Thread.Sleep(1);
                    System.Windows.Forms.Application.DoEvents();

                } while (true);

                return m_sErrMsg;
            }
            catch
            {
                m_sErrMsg = "Robot ExecutionData Error";
                return m_sErrMsg;
            }
        }

        private void SetStatus(int[] data)
        {
            try
            {
                _robotStatus.IsReserve1 = (data[0] & 1) == 1;
                _robotStatus.IsUnitStatus = (data[0] & 2) == 2;
                _robotStatus.IsServoStatus = (data[0] & 4) == 4;
                _robotStatus.IsErrorStatus = (data[0] & 8) == 8;
                _robotStatus.IsControllerBatteryStatus = (data[1] & 1) == 1;
                _robotStatus.IsWaferPresenceStatus1 = (data[1] & 2) == 2;
                _robotStatus.IsWaferPresenceStatus2 = (data[1] & 4) == 4;
                _robotStatus.IsReserve2 = (data[1] & 8) == 8;
            }
            catch
            {

            }
        }

        private void SetStatusInfo(int[] data)
        {
            try
            {
                _robotStatusInfo.IsWaferPresenceOnBlade1 = (data[0] & 1) == 1;
                _robotStatusInfo.IsWaferPresenceOnBlade2 = (data[0] & 2) == 2;
                _robotStatusInfo.IsBlade1SolenoidChucking = (data[0] & 4) == 4;
                _robotStatusInfo.IsBlade2SolenoidChucking = (data[0] & 8) == 8;
            }
            catch
            {

            }
        }

        /// <summary>
        /// String to byte array
        /// </summary>
        /// <param name="sData">string data</param>
        /// <returns></returns>
        private byte[] StrToByte(string sData)
        {
            byte[] ucReval = null;

            //check data
            if (sData.Length > 0)
            {
                //send string size
                int len = sData.Length;
                //create buffer
                ucReval = new byte[len];

                //get byte
                for (int ir = 0; ir < len; ir++)
                    ucReval[ir] = Convert.ToByte(sData[ir]);
            }

            return ucReval;
        }

        /// <summary>
        /// byte to string function
        /// </summary>
        /// <param name="ucBuff">byte array</param>
        /// <returns></returns>
        private string ByteToStr(byte[] ucBuff, int nSize)
        {
            string sReVal = "";

            //check buffer null
            if (ucBuff != null)
            {
                //send size
                int len = ucBuff.Length;

                //check size
                if (nSize > 0)
                {
                    //check size & buffer size
                    if (nSize <= ucBuff.Length)
                        len = nSize;
                }

                //create byte to string
                for (int ir = 0; ir < len; ir++)
                    sReVal += Convert.ToChar(ucBuff[ir]);
            }

            return sReVal;
        }

        /// <summary>
        /// CheckSum function
        /// </summary>
        /// <param name="sData">string data</param>
        /// <returns></returns>
        private string CheckSum(string sData)
        {
            byte buff = 0;

            //check data
            if (sData.Length > 0)
            {
                //get byte
                for (int ir = 0; ir < sData.Length; ir++)
                    buff += Convert.ToByte(sData[ir]);
            }

            return Convert.ToString(buff, 16);
        }
        #endregion </Send and receive command>

        public string DoHome()
        {
            string sErr = string.Empty;
            string sPara = string.Empty;

            try
            {
                if (IsRunning[(int)ROBOT_ARM_ID.UP] || IsRunning[(int)ROBOT_ARM_ID.DOWN])
                {
                    sErr = "Robot is not are Running.";
                    return sErr;
                }

                IsInitialized = false;
                //set run flag
                IsRunning[(int)ROBOT_ARM_ID.UP] = true;
                IsRunning[(int)ROBOT_ARM_ID.DOWN] = true;
                //send command
                //ErrClr,SrvOn,Home('G':All, 'A':Arm Only, 'N':No Home)
                sPara = ",1,1,G";
                strCmd = RobotArmCom.INIT;
                sErr = SendCmd(strCmd, sPara, true);
                //check error
                if (sErr != "")
                {
                    IsInitialized = false;
                    IsRunning[(int)ROBOT_ARM_ID.UP] = false;
                    IsRunning[(int)ROBOT_ARM_ID.DOWN] = false;
                    return sErr;
                }

                SetTransportMode(1);

                IsInitialized = true;
                IsRunning[(int)ROBOT_ARM_ID.UP] = false;
                IsRunning[(int)ROBOT_ARM_ID.DOWN] = false;
                return sErr;
            }
            catch
            {
                sErr = "Robot is DoHome Error.";
                return sErr;
            }
            finally
            {
                //clear run flag
                IsRunning[(int)ROBOT_ARM_ID.UP] = false;
                IsRunning[(int)ROBOT_ARM_ID.DOWN] = false;
            }
        }

        public string ApproachToAStage(int stageVal, int nSlot, ROBOT_ARM_ID ArmId)
        {
            var sErr = string.Empty;
            string sPara = string.Empty;

            try
            {
                if (!IsInitialized)
                {
                    sErr = "Robot is Not Initialized";
                    return sErr;
                }

                if (IsRunning[(int)ArmId])
                {
                    //current get tick
                    uint uiTick = Win32.GetTickCount();
                    sErr = "Robot is running.";

                    //Wait loop
                    do
                    {
                        //check tick
                        if (Win32.GetTickCount() - uiTick > 20000)
                            break;

                        //sleep
                        Thread.Sleep(1);

                    } while (IsRunning[(int)ArmId]);

                    return sErr;
                }
                //set run flag
                IsRunning[(int)ArmId] = true;

                var sParam = string.Empty;
                //Motion Mode('G':Get, 'P':Put, 'E':Exchange), stageVal, nSlot, Posture('L':Left elbow, 'R':Right elbow, 'A':Automatic), Hand, Trspnt('G':Get, 'P':Put)
                sParam = RobotArmCom.DELIMITER + "G" + RobotArmCom.DELIMITER + "C" + stageVal.ToString("00") + RobotArmCom.DELIMITER + nSlot.ToString("00") + RobotArmCom.DELIMITER + "A" + RobotArmCom.DELIMITER;
                switch (ArmId)
                {
                    case ROBOT_ARM_ID.UP:
                        sParam += "2";
                        break;

                    case ROBOT_ARM_ID.DOWN:
                        sParam += "1";
                        break;
                }

                sParam += RobotArmCom.DELIMITER + "G1";

                //Send Command
                strCmd = RobotArmCom.MTRS;
                sErr = SendCmd(strCmd, sParam, true);

                IsRunning[(int)ArmId] = false;
                return sErr;
            }
            catch
            {
                sErr = "Robot is ApproachToAStage Error.";
                return sErr;
            }
            finally
            {
                //clear run flag
                IsRunning[(int)ArmId] = false;
            }
        }

        public string TakeWaferAStage(int stageVal, int nSlot, ROBOT_ARM_ID ArmId)
        {
            string sErr = string.Empty;
            string sPara = string.Empty;

            try
            {
                if (!IsInitialized)
                {
                    sErr = "Robot is Not Initialized";
                    return sErr;
                }

                if (IsRunning[(int)ArmId])
                {
                    sErr = "Robot is running.";
                    return sErr;
                }

                IsRunning[(int)ArmId] = true;

                var sParam = string.Empty;
                //Motion Mode('G':Get, 'P':Put, 'E':Exchange), stageVal, nSlot, Posture('L':Left elbow, 'R':Right elbow, 'A':Automatic), Hand, Trspnt('G':Get, 'P':Put)
                sParam = RobotArmCom.DELIMITER + "G" + RobotArmCom.DELIMITER + "C" + stageVal.ToString("00") + RobotArmCom.DELIMITER + nSlot.ToString("00") + RobotArmCom.DELIMITER + "A" + RobotArmCom.DELIMITER;
                switch (ArmId)
                {
                    case ROBOT_ARM_ID.UP:
                        sParam += "2";
                        break;

                    case ROBOT_ARM_ID.DOWN:
                        sParam += "1";
                        break;
                }

                sParam += RobotArmCom.DELIMITER + "G4";

                //Send Command
                strCmd = RobotArmCom.MTRS;
                return sErr = SendCmd(strCmd, sParam, true);
            }
            catch
            {
                sErr = "Robot is TakeWaferAStage Error.";
                return sErr;
            }
            finally
            {
                //clear run flag
                IsRunning[(int)ArmId] = false;
            }
        }

        /// <summary>
        /// Put wafer function
        /// </summary>
        /// <param name="stageId">Stage number</param>
        /// <param name="nSlot">Slot number</param>
        /// <param name="ArmId">Arm id</param>
        public string PutWaferToStage(int stageId, int nSlot, ROBOT_ARM_ID ArmId)
        {
            string sErr = string.Empty;
            string sPara = string.Empty;

            try
            {
                if (!IsInitialized)
                {
                    sErr = "Robot is Not Initialized";
                    return sErr;
                }

                if (IsRunning[(int)ArmId])
                {
                    sErr = "Robot is running.";
                    return sErr;
                }

                IsRunning[(int)ArmId] = true;

                var sParam = string.Empty;
                //Motion Mode('G':Get, 'P':Put, 'E':Exchange), stageVal, nSlot, Posture('L':Left elbow, 'R':Right elbow, 'A':Automatic), Hand, Trspnt('G':Get, 'P':Put)
                sParam = RobotArmCom.DELIMITER + "P" + RobotArmCom.DELIMITER + "C" + stageId.ToString("00") + RobotArmCom.DELIMITER + nSlot.ToString("00") + RobotArmCom.DELIMITER + "A" + RobotArmCom.DELIMITER;
                switch (ArmId)
                {
                    case ROBOT_ARM_ID.UP:
                        sParam += "2";
                        break;

                    case ROBOT_ARM_ID.DOWN:
                        sParam += "1";
                        break;
                }

                sParam += RobotArmCom.DELIMITER + "P4";

                //Send Command
                strCmd = RobotArmCom.MTRS;
                return sErr = SendCmd(strCmd, sParam, true);
            }
            catch
            {
                sErr = "Robot is PutWaferToStage Error.";
                return sErr;
            }
            finally
            {
                //clear run flag
                IsRunning[(int)ArmId] = false;
            }
        }

        public string SetArmVacuum(SOLENOID_CHUCKING armVcc, ROBOT_ARM_ID ArmId)
        {
            var sErr = string.Empty;
            string sPara = string.Empty;

            try
            {
                ClearErr();

                switch (ArmId)
                {
                    case ROBOT_ARM_ID.UP:
                        sPara = ",2";
                        break;
                    case ROBOT_ARM_ID.DOWN:
                        sPara = ",1";
                        break;
                }

                switch (armVcc)
                {
                    case SOLENOID_CHUCKING.ON:
                        //sPara += ",1,0";
                        sPara += ",1,1";
                        break;
                    case SOLENOID_CHUCKING.OFF:
                        //sPara += ",0,0";
                        sPara += ",0,1";
                        break;
                }

                strCmd = RobotArmCom.CSOL;
                return SendCmd(strCmd, sPara, true);
            }
            catch
            {
                sErr = "Robot is SetArmVacuum Error.";
                return sErr;
            }
        }

        public string GetArmSolenoidChucking(ref SOLENOID_CHUCKING armVcc, ROBOT_ARM_ID ArmId)
        {
            var sErr = string.Empty;

            try
            {
                UpdateRobotSttCmd();
                switch (ArmId)
                {
                    case ROBOT_ARM_ID.UP:
                        if (_robotStatusInfo.IsBlade2SolenoidChucking)
                            armVcc = SOLENOID_CHUCKING.ON;
                        else
                            armVcc = SOLENOID_CHUCKING.OFF;

                        break;

                    case ROBOT_ARM_ID.DOWN:
                        if (_robotStatusInfo.IsBlade1SolenoidChucking)
                            armVcc = SOLENOID_CHUCKING.ON;
                        else
                            armVcc = SOLENOID_CHUCKING.OFF;

                        break;
                }
                return sErr;
            }
            catch
            {
                sErr = "Robot is GetArmVacuumEnabled Error.";
                return sErr;
            }
        }

        public WAFER_PRESENCE GetArmWaferPresence(ROBOT_ARM_ID ArmId)
        {
            try
            {
                switch (ArmId)
                {
                    case ROBOT_ARM_ID.UP:
                        if (_robotStatus.IsWaferPresenceStatus2)
                            return WAFER_PRESENCE.ON;
                        else
                            return WAFER_PRESENCE.OFF;

                    case ROBOT_ARM_ID.DOWN:
                        if (_robotStatus.IsWaferPresenceStatus1)
                            return WAFER_PRESENCE.ON;
                        else
                            return WAFER_PRESENCE.OFF;
                }
                return WAFER_PRESENCE.OFF;
            }
            catch
            {
                return WAFER_PRESENCE.OFF;
            }
        }

        /// <summary>
        /// Set Speed function
        /// </summary>
        /// <param name="nMoveSpeed">Moving Speed number(1 ~ 3)</param>
        public string SetSpeed(int nMoveSpeed)
        {
            var sErr = string.Empty;
            string sPara = string.Empty;

            try
            {
                //1:Fast, 2:Normal, 3:Slow
                sPara = "," + nMoveSpeed.ToString();

                //Send Command
                strCmd = RobotArmCom.SSLV;
                return SendCmd(strCmd, sPara, false);
            }
            catch
            {
                sErr = "Robot is SetSpeed Error.";
                return sErr;
            }
            finally
            {
                //clear run flag
            }
        }
        
        /// <summary>
        /// Set Various Transport Modes function
        /// </summary>
        /// <param name="nMode"></param>
        public string SetTransportMode(int nMode)
        {
            var sErr = string.Empty;
            string sPara = string.Empty;

            try
            {
                //0:Normal, 1:AWC transport, 2:AWC Calibration
                sPara = "," + nMode.ToString() + ",0,0,0,0";

                //Send Command
                strCmd = RobotArmCom.STRM;
                return SendCmd(strCmd, sPara, false);
            }
            catch
            {
                sErr = "Robot is SetTransportMode Error.";
                return sErr;
            }
            finally
            {
                //clear run flag
            }
        }

        public string StopEmg()
        {
            string sErr = string.Empty;
            string sPara = string.Empty;

            try
            {
                if (!IsInitialized)
                {
                    sErr = "Robot is Not Initialized";
                    return sErr;
                }

                //set run flag
                IsRunning[(int)ROBOT_ARM_ID.UP] = true;
                IsRunning[(int)ROBOT_ARM_ID.DOWN] = true;
                //send command
                sPara = ",E";
                SetTransportMode(0);
                strCmd = RobotArmCom.CSTP;
                return SendCmd(strCmd, sPara, true);
            }
            catch
            {
                sErr = "Robot is StopEmg Error.";
                return sErr;
            }
            finally
            {
                //clear run flag
                IsRunning[(int)ROBOT_ARM_ID.UP] = false;
                IsRunning[(int)ROBOT_ARM_ID.DOWN] = false;
            }
        }

        public string Stop()
        {
            string sErr = string.Empty;
            string sPara = string.Empty;

            try
            {
                IsRunning[(int)ROBOT_ARM_ID.UP] = true;
                IsRunning[(int)ROBOT_ARM_ID.DOWN] = true;
                //send command
                sPara = ",H";
                SetTransportMode(0);
                strCmd = RobotArmCom.CSTP;
                return SendCmd(strCmd, sPara, true);
            }
            catch
            {
                sErr = "Robot is Stop Error.";
                return sErr;
            }
            finally
            {
                //clear run flag
                IsRunning[(int)ROBOT_ARM_ID.UP] = false;
                IsRunning[(int)ROBOT_ARM_ID.DOWN] = false;
            }
        }

        /// <summary>
        /// Get state function
        /// </summary>
        internal string UpdateRobotSttCmd()
        {
            var sErr = string.Empty;
            string sPara = string.Empty;

            try
            {
                //send command
                strCmd = RobotArmCom.RSTS;
                sErr = SendCmd(strCmd, sPara, false);

                return sErr;
            }
            catch
            {
                sErr = "Robot is UpdateRobotSttCmd Error.";
                return sErr;
            }
            finally
            {
            }
        }

        /// <summary>
        /// Reference The AWC result function
        /// </summary>
        public string RefAwcResultCmd()
        {
            var sErr = string.Empty;
            string sPara = string.Empty;

            try
            {
                //send command
                strCmd = RobotArmCom.RAWC;
                sErr = SendCmd(strCmd, sPara, false);

                return sErr;
            }
            catch
            {
                sErr = "Robot is UpdateRobotSttCmd Error.";
                return sErr;
            }
            finally
            {
            }
        }

        #region Error Message
        public string GetErrMsg(int nErrCode)
        {
            return RobotArmCom.GetErrMsg(nErrCode);
        }

        public string GetServoErrMsg(int nErrCode)
        {
            return RobotArmCom.GetServoErrMsg(nErrCode);
        }

        public void ClearErr()
        {
            ErrMsg = string.Empty;
        }
        #endregion
    }
}