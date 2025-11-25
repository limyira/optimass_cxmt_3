using System;
using System.IO.Ports;
using System.IO;
using System.Threading;

using uMass_ST.Definitions;
using uMass_ST.Utilities;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Libraries
{
    public class CO2Sensor
    {
        #region <Defines>
        #endregion </Defines>

        private SerialPort m_CommPort;

        public string ComPortName;
        public int ComBaudRate;

        private IniFile _iniFile;

        object olock;

        public bool IsDeviceOpened { get; private set; }
        public bool IsError;
        public string ErrorMsg = string.Empty;

        public double Value { get; private set; }

        public bool IsRevCheck;

        #region <Commands>
        /// <summary>
        /// SlaveAddress
        /// </summary>
        private static byte SLAVE_ADDRESS = 0x01;
        /// Action Commands
        /// <summary>
        /// Function Code
        /// </summary>
        private static byte FUNC_CODE = 0x04;
        #endregion </Commands>

        public CO2Sensor()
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
            m_CommPort.Parity = Parity.Even;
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
                WriteLogModule(DEVICE_MODULE_ID.O2_SENSOR, "The O2 Sensor does not exist.", MSG_TYPE.WARNING);
                return;
            }
            //set default
            ComPortName = "COM8";
            ComBaudRate = 9600;

            try
            {
                var stmp = _iniFile.ReadValue("O2_SENSOR", "PORT", "COM8");
                if (stmp != "")
                    ComPortName = stmp;

                ComBaudRate = _iniFile.ReadValue("O2_SENSOR", "BAUDRATE", 9600);
            }
            catch
            {
                WriteLogModule(DEVICE_MODULE_ID.O2_SENSOR, "The O2 Sensor LoadCfg Warning.", MSG_TYPE.WARNING);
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
                WriteLogModule(DEVICE_MODULE_ID.O2_SENSOR, "The O2 Sensor does not exist.", MSG_TYPE.WARNING);
                return;
            }

            try
            {
                _iniFile.WriteValue("O2_SENSOR", "PORT", ComPortName);
                _iniFile.WriteValue("O2_SENSOR", "BAUDRATE", ComBaudRate);
            }
            catch
            {
                WriteLogModule(DEVICE_MODULE_ID.O2_SENSOR, "The O2 Sensor SaveCfg Warning.", MSG_TYPE.WARNING);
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
                m_CommPort.Parity = Parity.Even;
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
                WriteLogModule(DEVICE_MODULE_ID.O2_SENSOR, "The O2 Sensor OpenDevice Error.", MSG_TYPE.ERROR);
                IsError = true;
                ErrorMsg = "The O2 Sensor OpenDevice Error.";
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

        public string ReadO2Value()
        {
            string sSendCmd = string.Empty;
            string sCheckSum = string.Empty;

            if (IsDeviceOpened == false)
            {
                ErrorMsg = "[Error] O2 Sensor Device Not Open.";
                return ErrorMsg;
            }

            try
            {
                byte[] sendData = new byte[8];
                byte[] sendDataTemp = new byte[6];

                sendData[0] = SLAVE_ADDRESS;
                sendData[1] = FUNC_CODE;
                sendData[2] = 0x00;
                sendData[3] = 0x00;
                sendData[4] = 0x00;
                sendData[5] = 0x01;

                Array.Copy(sendData, sendDataTemp, sendDataTemp.Length);

                byte[] crc = GetCrc16_Modbus(sendDataTemp);

                sendData[6] = crc[0];
                sendData[7] = crc[1];

                m_CommPort.DiscardOutBuffer();
                m_CommPort.DiscardInBuffer();
                m_CommPort.Write(sendData, 0, sendData.Length);
            }
            catch (Exception err) { ErrorMsg = err.Message; err = null; }

            return ErrorMsg;
        }

        public void ReadValue()
        {
            for (int i = 0; i < 100; i++)
            {
                int len = m_CommPort.BytesToRead;

                if (len > 6)
                {
                    IsRevCheck = true;

                    //create buffer
                    byte[] cRxbuff = new byte[len];

                    //read data
                    m_CommPort.Read(cRxbuff, 0, cRxbuff.Length);

                    if (cRxbuff.Length != 7)
                        return;

                    if (cRxbuff[1] != 4)
                        return;

                    int nData = cRxbuff[4];

                    Value = Convert.ToDouble(nData) / 10;
                    break;
                }
                Thread.Sleep(1);
            }
        }

        private static byte[] GetCrc16_Modbus(byte[] Bytes)
        {
            ushort crc16 = 0xFFFF;

            for (int i = 0; i < Bytes.Length; i++)
                crc16 = (ushort)((crc16 >> 8) ^ crc16Table_modbus[(byte)((crc16 ^ Bytes[i]) & 0x00ff)]);

            byte[] crcBytes = new byte[2];
            crcBytes[0] = (byte)crc16;  //low crc
            crcBytes[1] = (byte)(crc16 >> 8);   //high crc

            return crcBytes;
        }

        private static ushort[] crc16Table_modbus =
        {
            0X0000, 0XC0C1, 0XC181, 0X0140, 0XC301, 0X03C0, 0X0280, 0XC241,
            0XC601, 0X06C0, 0X0780, 0XC741, 0X0500, 0XC5C1, 0XC481, 0X0440,
            0XCC01, 0X0CC0, 0X0D80, 0XCD41, 0X0F00, 0XCFC1, 0XCE81, 0X0E40,
            0X0A00, 0XCAC1, 0XCB81, 0X0B40, 0XC901, 0X09C0, 0X0880, 0XC841,
            0XD801, 0X18C0, 0X1980, 0XD941, 0X1B00, 0XDBC1, 0XDA81, 0X1A40,
            0X1E00, 0XDEC1, 0XDF81, 0X1F40, 0XDD01, 0X1DC0, 0X1C80, 0XDC41,
            0X1400, 0XD4C1, 0XD581, 0X1540, 0XD701, 0X17C0, 0X1680, 0XD641,
            0XD201, 0X12C0, 0X1380, 0XD341, 0X1100, 0XD1C1, 0XD081, 0X1040,
            0XF001, 0X30C0, 0X3180, 0XF141, 0X3300, 0XF3C1, 0XF281, 0X3240,
            0X3600, 0XF6C1, 0XF781, 0X3740, 0XF501, 0X35C0, 0X3480, 0XF441,
            0X3C00, 0XFCC1, 0XFD81, 0X3D40, 0XFF01, 0X3FC0, 0X3E80, 0XFE41,
            0XFA01, 0X3AC0, 0X3B80, 0XFB41, 0X3900, 0XF9C1, 0XF881, 0X3840,
            0X2800, 0XE8C1, 0XE981, 0X2940, 0XEB01, 0X2BC0, 0X2A80, 0XEA41,
            0XEE01, 0X2EC0, 0X2F80, 0XEF41, 0X2D00, 0XEDC1, 0XEC81, 0X2C40,
            0XE401, 0X24C0, 0X2580, 0XE541, 0X2700, 0XE7C1, 0XE681, 0X2640,
            0X2200, 0XE2C1, 0XE381, 0X2340, 0XE101, 0X21C0, 0X2080, 0XE041,
            0XA001, 0X60C0, 0X6180, 0XA141, 0X6300, 0XA3C1, 0XA281, 0X6240,
            0X6600, 0XA6C1, 0XA781, 0X6740, 0XA501, 0X65C0, 0X6480, 0XA441,
            0X6C00, 0XACC1, 0XAD81, 0X6D40, 0XAF01, 0X6FC0, 0X6E80, 0XAE41,
            0XAA01, 0X6AC0, 0X6B80, 0XAB41, 0X6900, 0XA9C1, 0XA881, 0X6840,
            0X7800, 0XB8C1, 0XB981, 0X7940, 0XBB01, 0X7BC0, 0X7A80, 0XBA41,
            0XBE01, 0X7EC0, 0X7F80, 0XBF41, 0X7D00, 0XBDC1, 0XBC81, 0X7C40,
            0XB401, 0X74C0, 0X7580, 0XB541, 0X7700, 0XB7C1, 0XB681, 0X7640,
            0X7200, 0XB2C1, 0XB381, 0X7340, 0XB101, 0X71C0, 0X7080, 0XB041,
            0X5000, 0X90C1, 0X9181, 0X5140, 0X9301, 0X53C0, 0X5280, 0X9241,
            0X9601, 0X56C0, 0X5780, 0X9741, 0X5500, 0X95C1, 0X9481, 0X5440,
            0X9C01, 0X5CC0, 0X5D80, 0X9D41, 0X5F00, 0X9FC1, 0X9E81, 0X5E40,
            0X5A00, 0X9AC1, 0X9B81, 0X5B40, 0X9901, 0X59C0, 0X5880, 0X9841,
            0X8801, 0X48C0, 0X4980, 0X8941, 0X4B00, 0X8BC1, 0X8A81, 0X4A40,
            0X4E00, 0X8EC1, 0X8F81, 0X4F40, 0X8D01, 0X4DC0, 0X4C80, 0X8C41,
            0X4400, 0X84C1, 0X8581, 0X4540, 0X8701, 0X47C0, 0X4680, 0X8641,
            0X8201, 0X42C0, 0X4380, 0X8341, 0X4100, 0X81C1, 0X8081, 0X4040
        };
    }
}
