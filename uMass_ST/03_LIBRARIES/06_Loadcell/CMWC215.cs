using System.Linq;
using System.Text;
using System.Threading;
using System.IO.Ports;
using System.IO;

using uMass_ST.Processes;
using uMass_ST.Definitions;
using uMass_ST.Utilities;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Libraries
{
    public enum Filiter : int
    {
        VaryStable,
        Stable,
        UnStable,
    }

    public class clsMWC215
    {
        #region <Defines>
        private ProcessDevice _procDevice;
        #endregion </Defines>
        const string ETX = "\r\n";

        private SerialPort m_CommPort;
        public string ComPortName;
        public int ComBaudRate;

        private IniFile _iniFile;

        private string m_RcvBuffer = "";
        public double RValue { get; private set; }
        public bool IsOpen { get; private set; }

        public bool IsErr { get; private set; }

        public int ErrNo { get; private set; }

        public double Value { get; private set; }

        public string strValue { get; private set; }

        public bool IsGoodData { get; set; }

        public string ErrorDescription;
        private bool IsRevCheck = false;

        public clsMWC215(ProcessDevice procDevice)
        {
            _procDevice = procDevice;
            InitilizeProperties();
            InitializeIni();
        }

        private void InitilizeProperties()
        {
            m_CommPort = new SerialPort();
            m_CommPort.BaudRate = 9600;
            m_CommPort.DataBits = 8;
            m_CommPort.StopBits = StopBits.One;
            m_CommPort.Parity = Parity.None;
            m_CommPort.ReadBufferSize = 22;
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
                WriteLogModule(DEVICE_MODULE_ID.LOADCELL, "The Loadcell inifile does not exist.", MSG_TYPE.WARNING);
                return;
            }
            //set default
            ComPortName = "COM6";
            ComBaudRate = 9600;

            try
            {
                var stmp = _iniFile.ReadValue("LOADCELL", "PORT", "COM6");
                if (stmp != "")
                    ComPortName = stmp;

                ComBaudRate = _iniFile.ReadValue("LOADCELL", "BAUDRATE", 9600);
            }
            catch
            {
                WriteLogModule(DEVICE_MODULE_ID.LOADCELL, "The Loadcell LoadCfg Warning.", MSG_TYPE.WARNING);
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
                WriteLogModule(DEVICE_MODULE_ID.LOADCELL, "The Loadcell inifile does not exist.", MSG_TYPE.WARNING);
                return;
            }

            try
            {
                _iniFile.WriteValue("LOADCELL", "PORT", ComPortName);
                _iniFile.WriteValue("LOADCELL", "BAUDRATE", ComBaudRate);
            }
            catch
            {
                WriteLogModule(DEVICE_MODULE_ID.LOADCELL, "The Loadcell SaveCfg Warning.", MSG_TYPE.WARNING);
            }
        }
        #endregion </Config file>

        public bool Open()
        {
            ErrorDescription = string.Empty;

            try
            {
                ErrNo = -1;

                m_CommPort.PortName = ComPortName;
                m_CommPort.BaudRate = ComBaudRate;
                m_CommPort.DataBits = 8;
                m_CommPort.StopBits = StopBits.One;
                m_CommPort.Parity = Parity.None;
                m_CommPort.ReadBufferSize = 22;

                m_CommPort.Open();
                m_CommPort.DiscardInBuffer();
                m_CommPort.DiscardOutBuffer();

                IsOpen = true;
            }
            catch
            {
                ErrorDescription = "The Loadcell Open Error.";
                WriteLogModule(DEVICE_MODULE_ID.LOADCELL, ErrorDescription, MSG_TYPE.ERROR);
                IsOpen = false;
            }
            return IsOpen;
        }

        public void Close()
        {
            if (m_CommPort == null) return;

            IsOpen = false;
            m_CommPort.Close();
        }

        public void ReadValue()
        {
            if (IsRevCheck)
                return;

            try
            {
                IsRevCheck = true;
                string data = m_CommPort.ReadExisting();

                m_RcvBuffer += data;

                int length = m_RcvBuffer.Length;

                int nEtx = m_RcvBuffer.LastIndexOf(ETX);

                if (nEtx == 0) return;

                if (nEtx == length - 2)
                {
                    m_CommPort.DiscardOutBuffer();
                    m_CommPort.DiscardInBuffer();


                    char[] sss = new char[2];
                    sss[0] = (char)13;
                    sss[1] = (char)10;

                    string[] buffer = m_RcvBuffer.Split(sss).Where(s => s != string.Empty).ToArray();

                    for (int nCnt = 0; nCnt < buffer.Length; nCnt++)
                        buffer[nCnt] = buffer[nCnt].Trim();

                    //+  0.00014
                    //+  0.00006 g
                    //Err 09
                    foreach (string s in buffer)
                    {
                        if (s == string.Empty) continue;

                        if (s.Length < 7) continue;

                        IsErr = s.Substring(0, 3) == "Err";
                        if (IsErr)
                        {
                            int tmp = -1;
                            bool ok = int.TryParse(s.Substring(5, 2), out tmp);
                            if (ok) ErrNo = tmp;
                        }
                        else
                        {
                            if (s.Substring(s.Length - 1, 1) == "g")
                                IsGoodData = true;

                            string sValue = s.Replace("g", "");
                            sValue = sValue.Replace(" ", "");
                            ErrNo = -1;

                            double dTmp = 0;
                            if (double.TryParse(sValue, out dTmp)) Value = dTmp;
                        }

                        strValue = s;
                    }
                    m_RcvBuffer = "";
                }
                IsRevCheck = false;
            }
            catch
            { }
        }

        private void SendMsg(string msg)
        {
            ErrorDescription = string.Empty;

            try
            {
                if (IsOpen == false) return;

                m_CommPort.DiscardOutBuffer();
                m_CommPort.DiscardInBuffer();

                msg = "ESC " + msg;
                msg += ETX;
                byte[] datas = ASCIIEncoding.ASCII.GetBytes(msg);

                m_CommPort.Write(datas, 0, datas.Length);
            }
            catch
            {
                ErrorDescription = "SendMsg Error.";
                WriteLogModule(DEVICE_MODULE_ID.LOADCELL, ErrorDescription, MSG_TYPE.ERROR);
            }
        }

        private void SetFiliter(Filiter filiter)
        {
            string msg = string.Empty;
            switch (filiter)
            {
                case Filiter.VaryStable:
                    msg = "K";
                    break;

                case Filiter.Stable:
                    msg = "L";
                    break;

                case Filiter.UnStable:
                    msg = "M";
                    break;
            }
            SendMsg(msg);
        }

        private void AcousticSignal()
        {
            SendMsg("Q");
        }

        public void ReStart()
        {
            SendMsg("S");
        }

        public void Zero()
        {
            SendMsg("V");
        }

        private void Tarebalance()
        {
            SendMsg("T");
        }

        private void Taring()
        {
            SendMsg("U");
        }

        private void StartAdjustment()
        {
            SendMsg("Z");
        }

        public bool SetCalibration(int nTimeOut, ref int errorType)
        {
            try
            {
                SendMsg("T");
                SendMsg("Z");
                errorType = 1;

                uint nTimeOutTick = Win32.GetTickCount();

                while (true)
                {
                    if (_procDevice.IsError)
                    {
                        SetReStart();
                        errorType = 2;
                        return false;
                    }

                    if ((Win32.GetTickCount() - nTimeOutTick) < 10000)
                        continue;

                    ReadValue();
                    errorType = 2;

                    if ((Win32.GetTickCount() - nTimeOutTick) >= nTimeOut * 1000)
                    {
                        SetReStart();
                        errorType = 3;
                        return false;
                    }

                    string strTemp = string.Empty;

                    if (strValue.Length == 0)
                        continue;

                    if (strValue.Length < 7)
                    {
                        errorType = 4;
                        strTemp = strValue.Substring(strValue.Length - 1, 1);
                        if (strTemp == "g")
                            return true;
                    }
                    else
                    {
                        errorType = 5;
                        strTemp = strValue.Substring(0, 7);
                        if (strTemp == "Cal.Int")
                        {
                            Thread.Sleep(1);
                            continue;
                        }
                        else if (strTemp == "Cal.run")
                        {
                            Thread.Sleep(1);
                            continue;
                        }
                        else if (strTemp == "Cal.end")
                            return true;
                    }

                    Thread.Sleep(1);
                }
            }
            catch
            {
                ErrorDescription = "SetCalibration catch" + strValue + "&&" + errorType.ToString();
                return false;
            }
        }

        public bool SetReStart()
        {
            SendMsg("S");

            uint nTimeOutTick = Win32.GetTickCount();

            while (true)
            {
                if (_procDevice.IsError)
                    return true;

                if ((Win32.GetTickCount() - nTimeOutTick) < 1000)
                    continue;

                ReadValue();
                string strTemp = strValue.Substring(strValue.Length - 1, 1);
                if (strTemp == "g")
                {
                    Thread.Sleep(5000);
                    return true;
                }
                else if ((Win32.GetTickCount() - nTimeOutTick) >= 60000)
                    return false;

                Thread.Sleep(1);
            }
        }
    }
}
