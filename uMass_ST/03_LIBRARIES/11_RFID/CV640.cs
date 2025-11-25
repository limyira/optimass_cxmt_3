using System;
using System.Threading;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

using uMass_ST.Utilities;
using uMass_ST.Definitions;

using static uMass_ST.Utilities.Log;

/* ----------------------------------------------------------------------------------------
  Default network settings(IP Address and Subnet mask)
  IP Address: 192.168.1.200 Subnet mask: 255.255.255.0 (Port: 7090)
------------------------------------------------------------------------------------------- */

namespace uMass_ST.Libraries
{
    /// <summary>
    /// RFID Lib. class
    /// </summary>
    public class RfidCv640
    {
        public string IpAddr;
        public int PortNo;
        public bool IsDeviceOpened;
        public bool IsSendCheck;

        private NETSOCKET _socket;
        private Thread _thrConnect;
        private int _timeOutConnect;
        private int _maxTimeConnect;
        private bool _isConnectTimeout;

        private IniFile _iniFile;

        public RfidCv640()
        {
            InitProperties();

            InitializeIni();
            //create struct
            _socket = new NETSOCKET();
        }

        private void InitProperties()
        {
            //clear
            IpAddr = "100.100.100.70";
            PortNo = 7090;
            IsDeviceOpened = false;
        }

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
        /// Load config file
        /// </summary>
        public void LoadCfg()
        {
            try
            {
                IpAddr = _iniFile.ReadValue("RFID", "IP_ADDR", "100.100.100.70");
                PortNo = _iniFile.ReadValue("RFID", "PORT", 7090);
            }
            catch
            {
                WriteLogModule(DEVICE_MODULE_ID.RFID, "RFID LoadCfg Warning.", MSG_TYPE.WARNING);
            }
        }

        /// <summary>
        /// config save function
        /// </summary>
        public void SaveCfg()
        {
            try
            {
                _iniFile.WriteValue("RFID", "IP_ADDR", IpAddr);
                _iniFile.WriteValue("RFID", "PORT", PortNo);
            }
            catch
            {
                WriteLogModule(DEVICE_MODULE_ID.RFID, "RFID SaveCfg Warning.", MSG_TYPE.WARNING);
            }
        }

        /// <summary>
        /// Device connection function
        /// </summary>
        public bool ConnectDevice()
        {
            //Old connection close
            CloseDevice();

            //clear connection flag
            IsDeviceOpened = false;

            try
            {
                //set port
                _socket.iPortNum = PortNo;
                //set IP Address
                _socket.IpAddr = IPAddress.Parse(IpAddr);

                //clear time out
                _timeOutConnect = 0;
                _maxTimeConnect = 2;
                //clear time out flag
                _isConnectTimeout = false;

                //create connect thread
                _thrConnect = new Thread(new ThreadStart(DevConnTrdProc));
                //Start thread
                _thrConnect.Start();
            }
            catch
            {
                WriteLogModule(DEVICE_MODULE_ID.RFID, "RFID ConnectDevice Warning.", MSG_TYPE.WARNING);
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

                            break;
                        }
                    }
                    else
                        break;
                }
                catch
                {
                    WriteLogModule(DEVICE_MODULE_ID.RFID, "RFID DevConnTrdProc Warning.", MSG_TYPE.WARNING);
                }

                //increment time out counter
                _timeOutConnect++;
                //check time out
                if (_timeOutConnect >= _maxTimeConnect)
                {
                    //set time out flag
                    _isConnectTimeout = true;
                    break;
                }
            }
        }

        /// <summary>
        /// Device close function
        /// </summary>
        public void CloseDevice()
        {
            IsDeviceOpened = false;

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
                    WriteLogModule(DEVICE_MODULE_ID.RFID, "RFID CloseDevice Warning.", MSG_TYPE.WARNING);
                }

                //clear resource
                _thrConnect = null;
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
                    WriteLogModule(DEVICE_MODULE_ID.RFID, "RFID CloseDevice Warning.", MSG_TYPE.WARNING);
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
                    WriteLogModule(DEVICE_MODULE_ID.RFID, "RFID CloseDevice Warning.", MSG_TYPE.WARNING);
                }

                _socket.TcpClnt = null;
            }

            return;
        }

        /// <summary>
        /// Check connected device function
        /// </summary>
        /// <param name="isErr">Boolean error flag</param>
        public void ChkConnected(out bool isErr)
        {
            //clear error
            isErr = false;

            //connected wait
            do
            {
                //check time out
                if (_isConnectTimeout)
                {
                    //set error
                    isErr = true;
                    //set error message
                    WriteLogModule(DEVICE_MODULE_ID.RFID, "RFID Not connected to the device.", MSG_TYPE.WARNING);
                    break;
                }

                //Sleep
                Thread.Sleep(1);
                System.Windows.Forms.Application.DoEvents();

            } while (!IsDeviceOpened);
        }

        /// <summary>
        /// Get Page data
        /// </summary>
        /// <param name="lpmID"></param>
        /// <param name="nPageID"></param>
        /// <returns></returns>
        public string GetPageData(LOADPORT_ID lpmID, int[] nPageID, out string sErrMsg)
        {
            string sReval = "";
            string sPageMap = "";
            string sCmd = "";
            string sTempCmd = "";
            sErrMsg = "";

            //check connected flag
            if (!IsDeviceOpened)
                //set error message
                sErrMsg = "Not connected to the device.";
            else
            {
                //check page index
                if (nPageID != null)
                {
                    try
                    {
                        //get page array size
                        int nlen = nPageID.Length;

                        //clear old page map
                        RFID_PAGE.ClsPageMAP();

                        //set page map
                        for (int nCnt = 0; nCnt < nlen; nCnt++)
                            RFID_PAGE.SetPage(nPageID[nCnt], RFID_PAGE.BIT_ON);

                        //Get page map
                        sPageMap = RFID_PAGE.GetPageMap();

                        //create read page command
                        sCmd = RFID_PAGE.ROH + string.Format("{0:D2}", (int)lpmID) + RFID_PAGE.CMD_READ + sPageMap;
                        sTempCmd = string.Format("{0:D2}", (int)lpmID) + RFID_PAGE.CMD_READ + sPageMap;
                        sCmd += RFID_PAGE.GetFcs(sTempCmd) + RFID_PAGE.CR;

                        //get string to byte buff
                        byte[] ucTx = StrToByte(sCmd);
                        //check null
                        if (ucTx != null)
                        {
                            //Write stream
                            _socket.NetStream.Write(ucTx, 0, ucTx.Length);

                            //send wait sleep
                            Thread.Sleep(500);

                            byte[] ucRx = new byte[4096];
                            string sRecData = "";
                            int nReadSize = 0;

                            uint nTick = Win32.GetTickCount();
                            uint nTimeOut = 5000;
                            bool isTimeOut = false;
                            bool isErrRspns = false;

                            do
                            {
                                //check time out
                                if ((Win32.GetTickCount() - nTick) > nTimeOut)
                                {
                                    //set time out flag
                                    isTimeOut = true;
                                    break;
                                }

                                //check data available
                                if (_socket.NetStream.DataAvailable)
                                {
                                    //read data
                                    nReadSize = _socket.NetStream.Read(ucRx, 0, ucRx.Length);
                                    //add string
                                    sRecData += ByteToStr(ucRx, nReadSize);

                                    //clear old buffer
                                    Array.Clear(ucRx, 0, ucRx.Length);

                                    //check rec data
                                    if (sRecData.IndexOf(RFID_PAGE.CR) >= 17)
                                        break;

                                    //check error code
                                    if (sRecData.IndexOf(RFID_PAGE.CR) == 2)
                                    {
                                        //set error flag
                                        isErrRspns = true;
                                        break;
                                    }

                                    //set error flag
                                    isErrRspns = true;
                                    break;
                                }

                                //sleep
                                Thread.Sleep(1);
                                System.Windows.Forms.Application.DoEvents();

                            } while (true);

                            //check time out
                            if (!isTimeOut || isErrRspns)
                            {
                                //get data
                                string stmpData = sRecData.Substring(5, sRecData.Length - 24);
                                //get ascii code
                                sReval = RFID_PAGE.HexToASCII(stmpData);

                                ////get code
                                //int nRetCode = RFID_PAGE.GetRetCode(sRet);

                                ////check return code
                                //if (nRetCode == (int)RFID_COMM_RET.OK)
                                //{
                                //    //get data
                                //    string stmpData = sRecData.Substring(5, sRecData.Length - 24);
                                //    //get ascii code
                                //    sReval = RFID_PAGE.HexToASCII(stmpData);
                                //}
                                //else
                                //    sErrMsg = RFID_PAGE.GetErrMsg(nRetCode);
                            }
                            else
                                sErrMsg = "Unable to check response from RFID.";
                        }
                        else
                            sErrMsg = "There is an error in the tag read command format.";
                        //tx check null
                    }
                    catch (Exception err) { sErrMsg = err.Message; err = null; }
                }
                else
                    sErrMsg = "No Page Index selected.";
            }

            IsSendCheck = false;
            return sReval;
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
    }

    /// <summary>
    /// RFID Page Define
    /// </summary>
    public static class RFID_PAGE
    {
        /// <summary>
        /// Bit off char
        /// </summary>
        public static char BIT_OFF = '0';
        /// <summary>
        /// Bit on char
        /// </summary>
        public static char BIT_ON = '1';
        /// <summary>
        /// Carridge ROH
        /// </summary>
        public static char ROH = Convert.ToChar(0x01);
        /// <summary>
        /// Carridge return
        /// </summary>
        public static char CR = Convert.ToChar(0x0d);

        /// <summary>
        /// Read command string
        /// </summary>
        public static string CMD_READ = "0100";
        /// <summary>
        /// Write command string
        /// </summary>
        public static string CMD_WRITE = "0200";

        /// <summary>
        /// Page map string
        /// </summary>
        static char[] PAGEMAP = null;

        /// <summary>
        /// Max page number
        /// </summary>
        static int MAX_PAGE = 32;

        /// <summary>
        /// Clear page map
        /// </summary>
        public static void ClsPageMAP()
        {
            //Old data clear
            PAGEMAP = null;
            //create array
            PAGEMAP = new char[MAX_PAGE];

            //clear bit
            for (int ir = 0; ir < MAX_PAGE; ir++)
                PAGEMAP[ir] = BIT_OFF;
        }

        /// <summary>
        /// Page set function
        /// </summary>
        /// <param name="nIndex">Bit Index</param>
        /// <param name="cBitOn">Bit On, Off Char</param>
        public static void SetPage(int nIndex, char cBitOn)
        {
            //check null
            if (PAGEMAP == null)
                return;

            //check page no
            if (nIndex < 1)
                return;

            //set page index
            int nPageID = MAX_PAGE - (nIndex + 2);
            //check range
            if ((nPageID > 1) && (nPageID < 32))
                PAGEMAP[nPageID] = cBitOn;
        }

        /// <summary>
        /// Get page map function
        /// </summary>
        /// <returns></returns>
        public static string GetPageMap()
        {
            string sReval = "";

            //check null
            if (PAGEMAP != null)
            {
                string stmp = "";

                //search page map
                for (int ir = 0; ir < MAX_PAGE; ir++)
                    stmp += PAGEMAP[ir];

                //convert hex value string
                sReval = string.Format("{0:X8}", Convert.ToUInt32(stmp, 2));
            }

            return sReval;
        }

        /// <summary>
        /// Get fcs data function
        /// </summary>
        /// <returns></returns>
        public static string GetFcs(string sVal)
        {
            byte[] datas = ASCIIEncoding.ASCII.GetBytes(sVal);

            int fcs = datas[0];
            for (int nCnt = 1; nCnt < datas.Length; nCnt++)
                fcs = fcs ^ datas[nCnt];

            int fist = fcs >> 4;
            int sec = fcs & 0x0f;

            return RtnFcs(fist) + RtnFcs(sec);
        }

        static private string RtnFcs(int value)
        {
            if (value < 10)
                return value.ToString();

            char fcs = (char)(0x41 + (value - 10));
            return fcs.ToString();
        }

        /// <summary>
        /// Hex string to Ascii 
        /// </summary>
        /// <param name="sHexVal">string hex value</param>
        /// <returns></returns>
        public static string HexToASCII(string sHexVal)
        {
            string sReval = "Invalid tag data.";

            //get size
            int nSize = sHexVal.Length;

            //check size
            if ((nSize >= 8) && ((nSize % 2) == 0))
            {
                //clear string
                sReval = "";

                //search hex data
                for (int nCnt = 0; nCnt < nSize; nCnt += 2)
                {
                    try
                    {
                        //get hex string
                        string stmpval = sHexVal.Substring(nCnt, 2);
                        //set hex value
                        int nVal = Convert.ToInt32(stmpval, 16);
                        //check value
                        if (nVal > 0x1d)
                            sReval += (char)nVal;
                    }
                    catch { sReval = "Invalid tag data.(to exception)"; break; }
                }
            }

            return sReval;
        }

        /// <summary>
        /// Get response to return code
        /// </summary>
        /// <param name="sRet">string response</param>
        /// <returns></returns>
        public static int GetRetCode(string sRet)
        {
            int nReval = 0;

            //check size
            if (sRet.Length != 2)
                nReval = (int)RFID_COMM_RET.FORMAT_ERR;
            else
            {
                //convert to int. code
                try
                {
                    nReval = Convert.ToInt32(sRet, 16);
                }
                catch
                { nReval = (int)RFID_COMM_RET.FORMAT_ERR; }
            }

            return nReval;
        }

        /// <summary>
        /// Get error code to message
        /// </summary>
        /// <param name="nErrCode">Integer error code</param>
        /// <returns></returns>
        public static string GetErrMsg(int nErrCode)
        {
            string sReval = "Undefined error code.";

            //check error code
            switch ((RFID_COMM_RET)nErrCode)
            {
                case RFID_COMM_RET.FORMAT_ERR:
                    //set message
                    sReval = "[ERROR] There is a mistake in the command format.";
                    break;

                case RFID_COMM_RET.COMM_ERR:
                    //set message
                    sReval = "[ERROR] Noise or another hindrance occurs during communications with an ID Tag, and communications cannot be completed normally.";
                    break;

                case RFID_COMM_RET.VRFY_ERR:
                    //set message
                    sReval = "[ERROR] Correct data cannot be written to an ID Tag.";
                    break;

                case RFID_COMM_RET.NO_TAG_ERR:
                    //set message
                    sReval = "[ERROR] Either there is no ID Tag in front of the CIDRW Head, or the CIDRW Head is unable to detect the ID Tag due to environmental factors.";
                    break;

                case RFID_COMM_RET.OUT_SIDE_WRITE_AREA_ERR:
                    //set message
                    sReval = "[ERROR] A write operation was not completed normally because the ID Tag was in an area in which the ID Tag could be read but not written.";
                    break;

                case RFID_COMM_RET.ID_SYS_ERR_1:
                    //set message
                    sReval = "[ERROR] The ID Tag is in a status where it cannot execute command processing.";
                    break;

                case RFID_COMM_RET.ID_SYS_ERR_2:
                    //set message
                    sReval = "[ERROR] An inapplicable ID Tag has been used.";
                    break;

                case RFID_COMM_RET.HW_ERR_IN_CPU:
                    //set message
                    sReval = "[ERROR] An error occurred when writing to EEPROM.";
                    break;
            }

            return sReval;
        }
    }

    /// <summary>
    /// RFID Comm. Return
    /// </summary>
    internal enum RFID_COMM_RET
    {
        OK = 0x00,
        FORMAT_ERR = 0x14,
        COMM_ERR = 0x70,
        VRFY_ERR = 0x71,
        NO_TAG_ERR = 0x72,
        OUT_SIDE_WRITE_AREA_ERR = 0x7B,
        ID_SYS_ERR_1 = 0x7E,
        ID_SYS_ERR_2 = 0x7F,
        HW_ERR_IN_CPU = 0x9A
    }
}
