using System;
using System.Threading;
using System.IO.Ports;
using System.IO;

using uMass_ST.Definitions;
using uMass_ST.Utilities;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Libraries
{
    public enum ADDR : byte
    {
        FAN_RPM = 0x00,
        FAN_SET = 0x20,
        FAN_STATE = 0x40,
        FAN_RST = 0x7F,
        FAN_PA = 0x80,
        MOD1_DATA = 0xC0,
        MOD1_RUN = 0xD0,
        MOD1_RST = 0xD1,
    }

    public enum FUNC : byte
    {
        Read = 0x03,
        Write = 0x06,
        WriteAndMemory = 0x10,
    }

    public enum EMODE : int
    {
        RPM,
        PRE,
    }

    public struct SFanState
    {
        public EMODE mode;
        public bool Run;
        public bool CommState;
        public bool TimeOver;
        public bool HumL;
        public bool HumH;
        public bool RPML;
        public bool RPMH;
        public bool HumSensorState;
        public bool FanState;
    }

    public struct SErrors
    {
        public bool SpareTempL;
        public bool SpareTempH;
        public bool Heater2L;
        public bool Heater2H;
        public bool Heater1L;
        public bool Heater1H;
        public bool EFEMTemp2L;
        public bool EFEMTemp2H;
        public bool EFEMTemp1L;
        public bool EFEMTemp1H;
        public bool EFEMHumL;
        public bool EFEMHumH;
    }

    public struct SHMCState
    {
        public bool TempHumSensorCommErr;
        public bool Temp4ChControllerCommErr;
        public bool TempControllerCommErr;
        public bool HumControllerCommErr;
        public bool ControllerFail;
    }

    public struct SModuleData
    {
        public int Value;
        public int EfemHumidity;
        public int EfemTemp1;
        public int EfemTemp2;
        public int HeaterTemp1;
        public int HeaterTemp2;
        public int SpareTemp;
        public int OutSideTemp;
        public int OutsideHum;
        public SErrors Alarm;
        public SErrors Warming;
        public SHMCState HMC;
        public bool Run;
    }

    public class CFfu
    {
        #region <Defines>
        #endregion </Defines>

        private SerialPort m_CommPort;

        public string ComPortName;
        public int ComBaudRate;

        private IniFile _iniFile;

        object olock;
        bool m_isSet;

        public SFanState[] m_FanState { get; private set; }
        public int[] m_FanRPM { get; private set; }
        public int[] m_Pa { get; private set; }
        public SModuleData[] m_ModuleData { get; private set; }

        public bool IsDeviceOpened { get; private set; }
        public bool IsError;
        public string ErrorMsg;
        public int nRevCnt = 0;
        public bool IsRevCheck;
        private int nCheckRevCnt = 0;

        public CFfu()
        {
            InitilizeProperties();
            InitializeIni();

            m_FanState = new SFanState[2];
            m_FanRPM = new int[2];
            m_Pa = new int[2];
            m_ModuleData = new SModuleData[2];
        }

        private void InitilizeProperties()
        {
            m_CommPort = new SerialPort();
            m_CommPort.BaudRate = 9600;
            m_CommPort.DataBits = 8;
            m_CommPort.StopBits = StopBits.One;
            m_CommPort.Parity = Parity.None;
            IsDeviceOpened = false;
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
        public void LoadCfg()
        {
            //check string
            if (_iniFile == null)
            {
                WriteLogModule(DEVICE_MODULE_ID.FFU, "The Ffu inifile does not exist.", MSG_TYPE.WARNING);
                return;
            }
            //set default
            ComPortName = "COM7";
            ComBaudRate = 9600;

            try
            {
                var stmp = _iniFile.ReadValue("FFU", "PORT", "COM7");
                if (stmp != "")
                    ComPortName = stmp;

                ComBaudRate = _iniFile.ReadValue("FFU", "BAUDRATE", 9600);
            }
            catch
            {
                WriteLogModule(DEVICE_MODULE_ID.FFU, "The Ffu LoadCfg Warning.", MSG_TYPE.WARNING);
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
                WriteLogModule(DEVICE_MODULE_ID.FFU, "The Ffu inifile does not exist.", MSG_TYPE.WARNING);
                return;
            }

            try
            {
                _iniFile.WriteValue("FFU", "PORT", ComPortName);
                _iniFile.WriteValue("FFU", "BAUDRATE", ComBaudRate);
            }
            catch
            {
                WriteLogModule(DEVICE_MODULE_ID.FFU, "The Ffu SaveCfg Warning.", MSG_TYPE.WARNING);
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

                olock = new object();
                IsDeviceOpened = true;
                IsRevCheck = true;
                nRevCnt = 0;
                nCheckRevCnt = 0;
                return true;
            }
            catch
            {
                WriteLogModule(DEVICE_MODULE_ID.FFU, "The Ffu OpenDevice Error.", MSG_TYPE.ERROR);
                IsError = true;
                ErrorMsg = "The Ffu OpenDevice Error.";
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
            olock = null;
        }

        public void UpdateData()
        {
            if (IsDeviceOpened == false) return;
            if (m_isSet == true) return;

            ReadEFEMData();
            ReadFanSpeed();
            ReadFanState();
            ReadPa();

            if (nCheckRevCnt > 5000)
                IsRevCheck = true;
        }

        public bool FfuErrorCheck()
        {
            if (m_FanState[0].FanState == false || m_FanState[1].FanState == false)
            {
                IsError = true;
                //alarm
            }

            return IsError;
        }

        public bool FfuRpmLimitCheck(int rpmLimit)
        {
            if (m_FanState[0].mode == EMODE.RPM && m_FanState[1].mode == EMODE.RPM && rpmLimit != 0)
            {
                if (m_FanRPM[0] < rpmLimit || m_FanRPM[1] < rpmLimit)
                {
                    IsError = true;
                    //alarm
                }
            }
            return IsError;
        }

        public bool SetValue(int v1, int v2)
        {
            if (!IsDeviceOpened) return false;

            return SendSetWriteAndMemory(ADDR.FAN_SET, FUNC.WriteAndMemory, new int[] { v1, v2 })
                && CheckSetting(ADDR.FAN_SET, 2);
        }

        public bool SetReset()
        {
            return SendSetWriteAndMemory(ADDR.FAN_RST, FUNC.WriteAndMemory, new int[] { 1, 1 })
                && CheckSetting(ADDR.FAN_RST, 2);
        }

        public bool SetTempHum(int value)
        {
            if (!IsDeviceOpened) return false;

            return SendSetWrite(ADDR.MOD1_DATA, FUNC.Write, value)
                && CheckSetting(ADDR.MOD1_DATA, 1);
        }

        public bool SetRunStop(bool Start)
        {
            return SendSetWrite(ADDR.MOD1_RUN, FUNC.Write, Start ? 1 : 0)
                && CheckSetting(ADDR.MOD1_RUN, 1);
        }

        public bool SetAlarmReset()
        {
            return SendSetWrite(ADDR.MOD1_RST, FUNC.Write, 1)
                && CheckSetting(ADDR.MOD1_RST, 1);
        }

        private void ReadFanSpeed()
        {
            if (IsRevCheck && nRevCnt == 0)
            {
                if (SendReadMsg(ADDR.FAN_RPM, 2) == false) return;
            }
            else
                nCheckRevCnt++;

            if (nRevCnt == 0)
            {
                byte[] datsa = new byte[2 * 2];
                if (ReadingValues(2, ref datsa) == false) return;

                for (int nCnt = 0; nCnt < 2; nCnt++)
                    m_FanRPM[nCnt] = (datsa[nCnt * 2] << 8) | datsa[(nCnt * 2) + 1];
            }
        }

        private void ReadPa()
        {
            if (IsRevCheck && nRevCnt == 1)
            {
                if (SendReadMsg(ADDR.FAN_PA, 2) == false) return;
            }

            if (nRevCnt == 1)
            {
                byte[] datsa = new byte[2 * 2];
                if (ReadingValues(2, ref datsa) == false) return;

                for (int nCnt = 0; nCnt < 2; nCnt++)
                    m_Pa[nCnt] = (datsa[nCnt * 2] << 8) | datsa[(nCnt * 2) + 1];
            }
        }

        public void ReadFanState()
        {
            if (IsRevCheck && nRevCnt == 2)
            {
                if (SendReadMsg(ADDR.FAN_STATE, 2) == false) return;
            }

            if (nRevCnt == 2)
            {
                byte[] datsa = new byte[2 * 2];
                if (ReadingValues(2, ref datsa) == false) return;

                for (int nCnt = 0; nCnt < 2; nCnt++)
                {
                    m_FanState[nCnt] = new SFanState();
                    byte data1 = datsa[0 + nCnt * 2];

                    m_FanState[nCnt].Run = (byte)(data1 & 2) == 2;
                    m_FanState[nCnt].mode = (byte)(data1 & 4) == 4 ? EMODE.PRE : EMODE.RPM;

                    data1 = datsa[1 + nCnt * 2];

                    m_FanState[nCnt].CommState = (byte)(data1 & 128) != 128;
                    m_FanState[nCnt].TimeOver = (byte)(data1 & 64) != 64;
                    m_FanState[nCnt].HumL = (byte)(data1 & 32) != 32;
                    m_FanState[nCnt].HumH = (byte)(data1 & 16) != 16;
                    m_FanState[nCnt].RPML = (byte)(data1 & 8) != 8;
                    m_FanState[nCnt].RPMH = (byte)(data1 & 4) != 4;
                    m_FanState[nCnt].HumSensorState = (byte)(data1 & 2) != 2;
                    m_FanState[nCnt].FanState = (byte)(data1 & 1) != 1;
                }
            }
        }

        public void ReadEFEMData()
        {
            if (IsRevCheck && nRevCnt == 3)
            {
                if (SendReadMsg(ADDR.MOD1_DATA, 17) == false) return;
            }

            if (nRevCnt == 3)
            {
                byte[] datsa = new byte[2 * 17];
                if (ReadingValues(17, ref datsa) == false) return;

                m_ModuleData[0] = new SModuleData();
                m_ModuleData[0].Value = (datsa[0] << 8) | datsa[1];
                m_ModuleData[0].EfemHumidity = (datsa[2] << 8) | datsa[3];
                m_ModuleData[0].EfemTemp1 = (datsa[4] << 8) | datsa[5];
                m_ModuleData[0].EfemTemp2 = (datsa[6] << 8) | datsa[7];
                m_ModuleData[0].HeaterTemp1 = (datsa[8] << 8) | datsa[9];
                m_ModuleData[0].HeaterTemp2 = (datsa[10] << 8) | datsa[11];
                m_ModuleData[0].SpareTemp = (datsa[12] << 8) | datsa[13];
                m_ModuleData[0].OutSideTemp = (datsa[14] << 8) | datsa[15];
                m_ModuleData[0].OutsideHum = (datsa[16] << 8) | datsa[17];

                byte[] alarm = new byte[2];
                Array.Copy(datsa, 18, alarm, 0, 2);
                m_ModuleData[0].Alarm = SetAlarmData(alarm);

                Array.Copy(datsa, 20, alarm, 0, 2);
                m_ModuleData[0].Warming = SetAlarmData(alarm);

                Array.Copy(datsa, 22, alarm, 0, 2);
                m_ModuleData[0].HMC = SetHMC(alarm);
                m_ModuleData[0].Run = BitConverter.ToInt16(datsa, 30) == 1;
            }
        }

        private SErrors SetAlarmData(byte[] data)
        {
            SErrors erros = new SErrors();

            erros.EFEMHumH = (data[1] & 1) == 1;
            erros.EFEMHumL = (data[1] & 2) == 2;
            erros.EFEMTemp1H = (data[1] & 4) == 4;
            erros.EFEMTemp1L = (data[1] & 8) == 8;
            erros.EFEMTemp2H = (data[1] & 16) == 16;
            erros.EFEMTemp2L = (data[1] & 32) == 32;
            erros.Heater1H = (data[1] & 64) == 64;
            erros.Heater1L = (data[1] & 128) == 128;
            erros.Heater2H = (data[0] & 1) == 1;
            erros.Heater2L = (data[0] & 2) == 2;
            erros.SpareTempH = (data[0] & 4) == 4;
            erros.SpareTempL = (data[0] & 8) == 8;
            return erros;
        }

        private SHMCState SetHMC(byte[] data)
        {
            SHMCState erros = new SHMCState();

            erros.ControllerFail = (data[1] & 1) == 1;
            erros.HumControllerCommErr = (data[1] & 2) == 2;
            erros.TempControllerCommErr = (data[1] & 4) == 4;
            erros.Temp4ChControllerCommErr = (data[1] & 8) == 8;
            erros.TempHumSensorCommErr = (data[1] & 16) == 16;
            return erros;
        }

        private bool SendSetWriteAndMemory(ADDR addr, FUNC func, params int[] datas)
        {
            m_isSet = true;
            byte[] sendData = new byte[9 + datas.Length * 2];
            byte[] sendDataTemp = new byte[7 + datas.Length * 2];

            sendData[0] = 0x01;
            sendData[1] = (byte)func;

            sendData[2] = (byte)addr;
            sendData[2] = (byte)(sendData[2] >> 8);
            sendData[3] = (byte)((byte)addr & 0x00ff);

            sendData[4] = (byte)datas.Length;
            sendData[4] = (byte)(sendData[4] >> 8);
            sendData[5] = (byte)((byte)datas.Length & 0x00ff);

            sendData[6] = (byte)(datas.Length * 2);

            for (int nCnt = 0; nCnt < datas.Length; nCnt++)
            {
                sendData[7 + nCnt * 2] = (byte)datas[nCnt];
                sendData[7 + nCnt * 2] = (byte)(datas[nCnt] >> 8);
                sendData[8 + nCnt * 2] = (byte)(datas[nCnt] & 0x00ff);
            }

            Array.Copy(sendData, sendDataTemp, sendDataTemp.Length);

            byte[] crc = GetCrc16_Modbus(sendDataTemp);

            sendData[7 + (int)sendData[6]] = crc[0];
            sendData[8 + (int)sendData[6]] = crc[1];

            return SendByte(sendData);
        }

        private bool SendSetWrite(ADDR addr, FUNC func, int datas)
        {
            m_isSet = true;
            byte[] sendData = new byte[8];
            byte[] sendDataTemp = new byte[6];

            sendData[0] = 0x01;
            sendData[1] = (byte)func;

            sendData[2] = (byte)addr;
            sendData[2] = (byte)(sendData[2] >> 8);
            sendData[3] = (byte)((byte)addr & 0x00ff);

            sendData[4] = (byte)datas;
            sendData[4] = (byte)(sendData[4] >> 8);
            sendData[5] = (byte)((byte)datas & 0x00ff);

            Array.Copy(sendData, sendDataTemp, sendDataTemp.Length);

            byte[] crc = GetCrc16_Modbus(sendDataTemp);

            sendData[6] = crc[0];
            sendData[7] = crc[1];

            return SendByte(sendData);
        }

        private bool CheckSetting(ADDR addr, int count)
        {
            byte[] sendChkBuffer = new byte[8];
            byte[] sendChkBufferTemp = new byte[6];

            sendChkBuffer[0] = 0x01;
            sendChkBuffer[1] = 0x10;

            sendChkBuffer[2] = (byte)addr;
            sendChkBuffer[2] = (byte)(sendChkBuffer[2] >> 8);
            sendChkBuffer[3] = (byte)((byte)addr & 0x00ff);

            sendChkBuffer[4] = (byte)count;
            sendChkBuffer[4] = (byte)(sendChkBuffer[4] >> 8);
            sendChkBuffer[5] = (byte)((byte)count & 0x00ff);

            Array.Copy(sendChkBuffer, sendChkBufferTemp, sendChkBufferTemp.Length);

            byte[] crc = GetCrc16_Modbus(sendChkBufferTemp);

            sendChkBuffer[6] = crc[0];
            sendChkBuffer[7] = crc[1];

            Thread.Sleep(100);

            int bufferCnt = m_CommPort.BytesToRead;

            if (bufferCnt < 8) return false;

            byte[] rcvBuffer = new byte[8];
            m_CommPort.Read(rcvBuffer, 0, 8);

            m_isSet = false;

            for (int nCnt = 0; nCnt < 8; nCnt++)
            {
                if (sendChkBuffer[nCnt] != rcvBuffer[nCnt])
                    return false;
            }
            return true;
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
                    nCheckRevCnt = 0;
                }
                catch
                {
                    return false;
                }
                return true;
            }
        }

        private bool SendReadMsg(ADDR addr, int cnt)
        {
            byte[] sendData = new byte[8];
            byte[] sendDataTemp = new byte[6];

            sendData[0] = 0x01;
            sendData[1] = (byte)FUNC.Read;

            sendData[2] = (byte)addr;
            sendData[2] = (byte)(sendData[2] >> 8);
            sendData[3] = (byte)((byte)addr & 0x00ff);

            sendData[4] = (byte)cnt;
            sendData[4] = (byte)(sendData[4] >> 8);
            sendData[5] = (byte)((byte)cnt & 0x00ff);

            Array.Copy(sendData, sendDataTemp, sendDataTemp.Length);

            byte[] crc = GetCrc16_Modbus(sendDataTemp);

            sendData[6] = crc[0];
            sendData[7] = crc[1];

            return SendByte(sendData);
        }

        private bool ReadingValues(int count, ref byte[] datas)
        {
            int byteCount = 5 + (count * 2);

            int bufferCnt = m_CommPort.BytesToRead;

            if (bufferCnt < byteCount) return false;

            byte[] rcvBuffer = new byte[byteCount];

            m_CommPort.Read(rcvBuffer, 0, byteCount);

            if (rcvBuffer[0] != 0x01) return false;
            if (rcvBuffer[1] != 0x03) return false;
            if (rcvBuffer[2] != (byte)(count * 2)) return false;

            Array.Copy(rcvBuffer, 3, datas, 0, count * 2);
            IsRevCheck = true;
            if (nRevCnt >= 3)
                nRevCnt = 0;
            else
                nRevCnt++;

            return true;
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
