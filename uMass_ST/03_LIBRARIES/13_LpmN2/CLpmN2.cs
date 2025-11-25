using System;
using System.IO;
using System.IO.Ports;
using System.Threading;

using uMass_ST.Definitions;
using uMass_ST.Utilities;
using uMass_ST.Libraries.LpmN2;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Libraries
{
    public class CLpmN2
    {
        #region <Defines>
        #endregion </Defines>

        private SerialPort m_CommPort;

        public string ComPortName;
        public int ComBaudRate;

        private IniFile _iniFile;

        object olock;

        public bool IsDeviceOpened { get; private set; }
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

        public double Value { get; private set; }

        public bool IsRevCheck;

        public CLpmN2()
        {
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
                SaveCfg(0);
            }
        }

        /// <summary>
        /// Load Config function from INI file
        /// </summary>
        public void LoadCfg(DEVICE_MODULE_ID devID)
        {
            //check string
            if (_iniFile == null)
            {
                WriteLogModule(devID, "The Lpm N2 does not exist.", MSG_TYPE.WARNING);

                return;
            }
            //set default
            ComPortName = "COM12";
            ComBaudRate = 9600;

            try
            {
                var sectionName = Enum.GetName(typeof(DEVICE_MODULE_ID), devID);

                ComPortName = _iniFile.ReadValue(sectionName, "PORT", "COM12");
                ComBaudRate = _iniFile.ReadValue(sectionName, "BAUDRATE", 9600);
            }
            catch
            {
                WriteLogModule(devID, "The Lpm N2 LoadCfg Warning..", MSG_TYPE.WARNING);
            }
        }

        /// <summary>
        /// Save config function
        /// </summary>
        public void SaveCfg(DEVICE_MODULE_ID devID)
        {
            //check string
            if (_iniFile == null)
            {
                WriteLogModule(devID, "The Lpm N2 does not exist.", MSG_TYPE.WARNING);

                return;
            }

            try
            {
                var sectionName = Enum.GetName(typeof(DEVICE_MODULE_ID), devID);
                _iniFile.WriteValue(sectionName, "PORT", ComPortName);
                _iniFile.WriteValue(sectionName, "BAUDRATE", ComBaudRate.ToString());
            }
            catch
            {
                WriteLogModule(devID, "The Lpm N2 SaveCfg Warning.", MSG_TYPE.WARNING);
            }
        }
        #endregion </Config file>
        
        public bool Open(DEVICE_MODULE_ID devID)
        {
            try
            {
                m_CommPort.PortName = ComPortName;
                m_CommPort.BaudRate = ComBaudRate;
                m_CommPort.DataBits = 8;
                m_CommPort.StopBits = StopBits.One;
                m_CommPort.Parity = Parity.Odd;
                m_CommPort.Open();
                m_CommPort.DiscardInBuffer();
                m_CommPort.DiscardOutBuffer();

                olock = new object();
                IsDeviceOpened = true;
                IsRevCheck = true;
                return true;
            }
            catch
            {
                WriteLogModule(devID, "The Lpm N2 OpenDevice Error.", MSG_TYPE.ERROR);
                return false;
            }
        }

        public void Close()
        {
            if (IsDeviceOpened)
            {
                IsDeviceOpened = false;
                IsRevCheck = false;

                m_CommPort.DiscardOutBuffer();
                m_CommPort.DiscardInBuffer();

                m_CommPort.Close();
            }
        }

        public string WriteSetPoint(float Data)
        {
            return SendData(LpmN2Com.WRITE_SET_POINT, 7, FloatAsHex(Data));
        }

        public string ReadSetPoint()
        {
            return SendData(LpmN2Com.READ_SET_POINT, 0, string.Empty);
        }

        public string ReadFlow()
        {
            return SendData(LpmN2Com.READ_FLOW, 0, string.Empty);
        }

        public string ReadReadingError()
        {
            return SendData(LpmN2Com.READ_READING_ERROR, 0, string.Empty);
        }

        public string WriteReadingError(float Data)
        {
            return SendData(LpmN2Com.WRITE_READING_ERROR, 7, FloatAsHex(Data));
        }

        public string ReadN2Status()
        {
            return SendData(LpmN2Com.READ_N2_STATUS, 0, string.Empty);
        }

        public string WriteDeviceID(string sDeviceID)
        {
            return SendData(LpmN2Com.WRITE_DEVICE_ID, 2, sDeviceID);
        }

        public string ReadDeviceID()
        {
            return SendData(LpmN2Com.READ_DEVICE_ID, 0, string.Empty);
        }

        private string SendData(string sCmd, int nDataType, string sData)
        {
            string sSendCmd = string.Empty;
            string sCheckSum = string.Empty;

            if (IsDeviceOpened == false)
            {
                ErrMsg = "[Error] Lpm N2 Device Not Open.";
                return ErrMsg;
            }

            try
            {
                //create command
                sSendCmd = LpmN2Com.START + LpmN2Com.DEVICE_ID + sCmd + string.Format("{0:D2}", nDataType) + sData;
                sCheckSum = CheckSum(sSendCmd);
                sSendCmd += sCheckSum + LpmN2Com.CR;

                //get string to byte buff
                byte[] ucTx = StrToByte(sSendCmd);
                //check null
                if (ucTx != null)
                    SendByte(ucTx);
                else
                    ErrMsg = "[Error] There is an error in the Lpm N2 command format.";
            }
            catch (Exception err) { ErrMsg = err.Message; err = null; }

            return ErrMsg;
        }

        private bool SendByte(byte[] buffer)
        {
            lock (olock)
            {
                try
                {
                    m_CommPort.DiscardOutBuffer();
                    m_CommPort.DiscardInBuffer();
                    m_CommPort.Write(buffer, 0, buffer.Length);
                    IsRevCheck = false;
                }
                catch
                {
                    return false;
                }
                return true;
            }
        }

        public void ReadValue()
        {
            for (int nNum = 0; nNum < 100; nNum++)
            {
                try
                {
                    int len = m_CommPort.BytesToRead;

                    if (len > 9)
                    {
                        IsRevCheck = true;

                        //create buffer
                        byte[] cRxbuff = new byte[len];

                        //read data
                        m_CommPort.Read(cRxbuff, 0, cRxbuff.Length);

                        string sResponse = ByteToStr(cRxbuff, cRxbuff.Length);

                        if (sResponse.Substring(3, 2) != LpmN2Com.RES_READ_FLOW)
                            break;

                        int nLength = Convert.ToInt32(sResponse.Substring(5, 2));
                        string sRecData = "";

                        for (int i = 0; i <= nLength; i++)
                            sRecData += sResponse.Substring(7 + i, 1);

                        Value = IEEEtoDouble(sRecData);
                        break;
                    }
                    Thread.Sleep(1);
                }
                catch
                { }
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
                    buff ^= Convert.ToByte(sData[ir]);
            }

            return Convert.ToString(buff, 16);
        }

        private double IEEEtoDouble(string hex32Input)
        {
            int len = hex32Input.Length / 2;

            byte[] bytes = new byte[len];
            for (int i = 0; i < len; i++)
                bytes[i] = Convert.ToByte(hex32Input.Substring(i * 2, 2), 16);

            Array.Reverse(bytes);

            float data = BitConverter.ToSingle(bytes, 0);
            return Math.Round(Convert.ToDouble(data), 4);
        }

        string FloatAsHex(float myFloat)
        {
            byte[] Tbytes = BitConverter.GetBytes(myFloat);
            string strResult = string.Empty;

            Array.Reverse(Tbytes);

            for (int i = 0; i < Tbytes.Length; i++)
            {
                string temp = Convert.ToString(Tbytes[i], 16);
                strResult += temp.Length == 1 ? "0" + temp : temp;
            }

            return strResult;
        }
    }
}