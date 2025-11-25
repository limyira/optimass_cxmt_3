using System.IO;
using System.Threading;

using MeSoft.MeCom.Core;
using MeSoft.MeCom.PhyWrapper;

using uMass_ST.Definitions;
using uMass_ST.Utilities;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Libraries
{
    public class CWbs1Peltier
    {
        #region <Defines>
        #endregion </Defines>

        IMeComPhy meComPhy = null;
        MeComBasicCmd meComBasicCmd;

        public string ComPortName;
        public int ComBaudRate;

        private IniFile _iniFile;

        public bool IsDeviceOpened { get; private set; }
        public bool IsError;
        public string ErrorMsg;

        public CWbs1Peltier()
        {
            InitilizeProperties();
            InitializeIni();
        }

        private void InitilizeProperties()
        {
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
        /// <param name="sFileName">string path and file</param>
        public void LoadCfg(int nNum)
        {
            //check string
            if (_iniFile == null)
            {
                if (nNum == 0)
                    WriteLogModule(DEVICE_MODULE_ID.WBS1_PELTIER_1, "The Wbs1 Peltier 1 does not exist.", MSG_TYPE.WARNING);
                else
                    WriteLogModule(DEVICE_MODULE_ID.WBS1_PELTIER_2, "The Wbs1 Peltier 2 does not exist.", MSG_TYPE.WARNING);

                return;
            }
            //set default
            ComPortName = "COM20";
            ComBaudRate = 57600;

            try
            {
                var stmp = _iniFile.ReadValue("WBS1_PELTIER_" + nNum.ToString(), "PORT", "COM10");
                if (stmp != "")
                    ComPortName = stmp;

                ComBaudRate = _iniFile.ReadValue("WBS1_PELTIER_" + nNum.ToString(), "BAUDRATE", 57600);
            }
            catch
            {
                if (nNum == 0)
                    WriteLogModule(DEVICE_MODULE_ID.WBS1_PELTIER_1, "The Wbs1 Peltier 1 LoadCfg Warning..", MSG_TYPE.WARNING);
                else
                    WriteLogModule(DEVICE_MODULE_ID.WBS1_PELTIER_2, "The Wbs1 Peltier 2 LoadCfg Warning..", MSG_TYPE.WARNING);
            }
        }

        /// <summary>
        /// Save config function
        /// </summary>
        public void SaveCfg(int nNum)
        {
            //check string
            if (_iniFile == null)
            {
                if (nNum == 0)
                    WriteLogModule(DEVICE_MODULE_ID.WBS1_PELTIER_1, "The Wbs1 Peltier 1 does not exist.", MSG_TYPE.WARNING);
                else
                    WriteLogModule(DEVICE_MODULE_ID.WBS1_PELTIER_2, "The Wbs1 Peltier 2 does not exist.", MSG_TYPE.WARNING);

                return;
            }

            try
            {
                _iniFile.WriteValue("WBS1_PELTIER_" + nNum.ToString(), "PORT", ComPortName);
                _iniFile.WriteValue("WBS1_PELTIER_" + nNum.ToString(), "BAUDRATE", ComBaudRate);
            }
            catch
            {
                if (nNum == 0)
                    WriteLogModule(DEVICE_MODULE_ID.WBS1_PELTIER_1, "The Wbs1 Peltier 1 SaveCfg Warning.", MSG_TYPE.WARNING);
                else
                    WriteLogModule(DEVICE_MODULE_ID.WBS1_PELTIER_2, "The Wbs1 Peltier 2 SaveCfg Warning.", MSG_TYPE.WARNING);
            }
        }
        #endregion </Config file>

        IMeComPhy ConnectSerialPort(string portName)
        {
            MeComPhySerialPort meComPhySerialPort = new MeComPhySerialPort();
            meComPhySerialPort.OpenWithDefaultSettings(portName, ComBaudRate);
            return meComPhySerialPort;
        }

        public bool Open(int nNum)
        {
            try
            {
                meComPhy = ConnectSerialPort(ComPortName);
            }
            catch
            {
                meComPhy = null;
            }

            if (meComPhy == null)
            {
                if (nNum == 0)
                    WriteLogModule(DEVICE_MODULE_ID.WBS1_PELTIER_1, "The Wbs1 Peltier 1 OpenDevice Error.", MSG_TYPE.ERROR);
                else
                    WriteLogModule(DEVICE_MODULE_ID.WBS1_PELTIER_2, "The Wbs1 Peltier 2 OpenDevice Error.", MSG_TYPE.ERROR);

                IsError = true;
                ErrorMsg = "The Wbs1 Peltier OpenDevice Error.";
                return false;
            }

            MeComQuerySet meComQuerySet = new MeComQuerySet(meComPhy);
            meComQuerySet.SetDefaultDeviceAddress(0);
            meComQuerySet.SetIsReady(true);
            meComBasicCmd = new MeComBasicCmd(meComQuerySet);

            IsDeviceOpened = true;
            return true;
        }

        public void Close()
        {
            if (IsDeviceOpened)
            {
                IsDeviceOpened = false;
                if (meComPhy == null) return;
                ((MeComPhySerialPort)meComPhy).Close();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="addr"></param>
        /// <param name="inst">1 or 2</param>
        /// <returns></returns>
        public float ReadTargetTemperature(byte addr, byte inst)
        {
            float outValue = meComBasicCmd.GetFloatValue(addr, 1010, inst);
            return outValue;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="addr"></param>
        /// <param name="inst">1 or 2</param>
        /// <returns></returns>
        public string ReadTemperature(byte addr, byte inst)
        {
            try
            {
                float outValue = meComBasicCmd.GetFloatValue(addr, 1000, inst);
                return string.Format("{0:F1}", outValue);
            }
            catch
            {
                MeComQuerySet meComQuerySet = new MeComQuerySet(meComPhy);
                meComQuerySet.SetDefaultDeviceAddress(0);
                meComQuerySet.SetIsReady(true);
                meComBasicCmd = new MeComBasicCmd(meComQuerySet);
                return "0";
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="addr"></param>
        /// <param name="inst">1 or 2</param>
        /// <param name="value"></param>
        public void SetTemperature(byte addr, byte inst, float value)
        {
            try
            {
                //1010 or 1000
                meComBasicCmd.SetFloatValue(addr, 3000, inst, value);
            }
            catch
            {
                MeComQuerySet meComQuerySet = new MeComQuerySet(meComPhy);
                meComQuerySet.SetDefaultDeviceAddress(0);
                meComQuerySet.SetIsReady(true);
                meComBasicCmd = new MeComBasicCmd(meComQuerySet);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="addr"></param>
        /// <param name="inst">1 or 2</param>
        /// <returns></returns>
        public string ReadCurrent(byte addr, byte inst)
        { 
            try
            {
                float outValue = meComBasicCmd.GetFloatValue(addr, 1020, inst);
                return string.Format("{0:F2}", outValue);
            }
            catch
            {
                MeComQuerySet meComQuerySet = new MeComQuerySet(meComPhy);
                meComQuerySet.SetDefaultDeviceAddress(0);
                meComQuerySet.SetIsReady(true);
                meComBasicCmd = new MeComBasicCmd(meComQuerySet);
                return "0";
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="addr"></param>
        /// <param name="inst">1 or 2</param>
        /// <param name="value"></param>
        public void SetStatusOnOff(byte addr, byte inst, int value)
        {
            try
            {
                //1010 or 1000
                meComBasicCmd.SetINT32Value(addr, 2010, inst, value);
            }
            catch
            { }
        }
    }
}