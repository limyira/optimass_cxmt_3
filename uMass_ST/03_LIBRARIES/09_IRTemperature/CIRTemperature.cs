using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.IO.Ports;
using System.IO;

using uMass_ST.Definitions;
using uMass_ST.Utilities;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Libraries
{
    public class CIRTemperature
    {
        #region <Defines>
        #endregion </Defines>

        private SerialPort m_CommPort;
        public string ComPortName;
        public int ComBaudRate;

        private IniFile _iniFile;

        public bool IsDeviceOpened { get; private set; }
        public bool IsError;
        public string ErrorMsg;

        public double Value { get; private set; }

        public CIRTemperature()
        {
            InitilizeProperties();
            InitializeIni();
        }

        private void InitilizeProperties()
        {
            m_CommPort = new SerialPort();
            m_CommPort.BaudRate = 115200;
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
                WriteLogModule(DEVICE_MODULE_ID.WBS1_TEMPERATURE, "The Ir Temperature inifile does not exist.", MSG_TYPE.WARNING);
                return;
            }
            //set default
            ComPortName = "COM9";
            ComBaudRate = 115200;

            try
            {
                var stmp = _iniFile.ReadValue("WBS1_TEMPERATURE", "PORT", "COM9");
                if (stmp != "")
                    ComPortName = stmp;

                ComBaudRate = _iniFile.ReadValue("WBS1_TEMPERATURE", "BAUDRATE", 115200);
            }
            catch
            {
                WriteLogModule(DEVICE_MODULE_ID.WBS1_TEMPERATURE, "The Ir Temperature LoadCfg Warning.", MSG_TYPE.WARNING);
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
                WriteLogModule(DEVICE_MODULE_ID.WBS1_TEMPERATURE, "The Ir Temperature inifile does not exist.", MSG_TYPE.WARNING);
                return;
            }

            try
            {
                _iniFile.WriteValue("WBS1_TEMPERATURE", "PORT", ComPortName);
                _iniFile.WriteValue("WBS1_TEMPERATURE", "BAUDRATE", ComBaudRate);
            }
            catch
            {
                WriteLogModule(DEVICE_MODULE_ID.WBS1_TEMPERATURE, "The Ir Temperature SaveCfg Warning.", MSG_TYPE.WARNING);
            }
        }
        #endregion </Config file>

        public bool Open()
        {
            try
            {
                m_CommPort.PortName = ComPortName;
                m_CommPort.BaudRate = ComBaudRate;
                m_CommPort.DataBits = 8;
                m_CommPort.StopBits = StopBits.One;
                m_CommPort.Parity = Parity.None;
                m_CommPort.Open();
                m_CommPort.DiscardInBuffer();
                m_CommPort.DiscardOutBuffer();

                IsDeviceOpened = true;
                WriteLog("OPEN OK");
                return true;
            }
            catch
            {
                WriteLogModule(DEVICE_MODULE_ID.WBS1_TEMPERATURE, "The Ir Temperature Open Error.", MSG_TYPE.ERROR);
                IsError = true;
                ErrorMsg = "Open Error.";
                return false;
            }
        }

        public void Close()
        {
            if (IsDeviceOpened)
            {
                IsDeviceOpened = false;
                m_CommPort.DiscardOutBuffer();
                m_CommPort.DiscardInBuffer();

                m_CommPort.Close();
            }
        }

        public void SendMsgStart()
        {
            if (IsDeviceOpened == false) return;

            m_CommPort.DiscardOutBuffer();
            m_CommPort.DiscardInBuffer();

            byte[] sendByte = new byte[1];

            sendByte[0] = 0x01;

            m_CommPort.Write(sendByte, 0, sendByte.Length);
        }

        public void ReadValue()
        {
            try
            {
                int len = m_CommPort.BytesToRead;

                //check receive buffer
                if (len > 0)
                {
                    //create buffer
                    byte[] cRxbuff = new byte[len];
                    //read data
                    m_CommPort.Read(cRxbuff, 0, cRxbuff.Length);

                    if (cRxbuff.Length < 2)
                        return;

                    string sRecData = cRxbuff[0].ToString("X");
                    if (cRxbuff[1].ToString("X").Length == 1)
                        sRecData += "0";

                    sRecData += cRxbuff[1].ToString("X");

                    sRecData = sRecData.Replace("AA", "");

                    int nData = int.Parse(sRecData.Substring(0, 3), System.Globalization.NumberStyles.HexNumber);
                    double fData = (Convert.ToDouble(nData) - 1000) / 10;
                    Value = fData;
                }
            }
            catch
            {
                WriteLogModule(DEVICE_MODULE_ID.WBS1_TEMPERATURE, "ReadValue Error.", MSG_TYPE.ERROR);
                IsError = true;
                ErrorMsg = "ReadValue Error.";
            }
        }
    }
}
