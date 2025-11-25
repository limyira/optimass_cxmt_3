using System;
using System.IO.Ports;
using System.Windows.Forms;
using System.Threading;

using uMass_ST.Definitions;
using uMass_ST.Utilities;

using uMass_ST.Libraries.HirataLoadPort;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Libraries
{
    public class CHirataLoadPort
    {
        /// <summary>
        /// Comm. Port
        /// </summary>
        SerialPort mComm;

        /// <summary>
        /// Comm. port open flag
        /// </summary>
        bool mIsDevOpen;
        /// <summary>
        /// Property boolean comm. port open flag
        /// </summary>
        public bool IsDeviceOpened
        {
            set { mIsDevOpen = value; }
            get { return mIsDevOpen; }
        }

        public bool IsRunning { set; get; }

        public bool IsLoaded { set; get; }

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

        public bool IsUnloaded { set; get; }

        public bool IsInititalized { set; get; }

        public LPM_N2_SENSOR_MODE m_nN2Foup { set; get; }

        /// <summary>
        /// Ok to operate output port no.
        /// </summary>
        int mnOutOkToOperate;
        /// <summary>
        /// Property integer Ok to operate port no.
        /// </summary>
        public int OutOkToOperate
        {
            set { mnOutOkToOperate = value; }
            get { return mnOutOkToOperate; }
        }
        /// <summary>
        /// AVAILABLE output port no.
        /// </summary>
        int mnOutAVAILABLE;
        /// <summary>
        /// Property integer Available port no.
        /// </summary>
        public int OutAVAILABLE
        {
            set { mnOutAVAILABLE = value; }
            get { return mnOutAVAILABLE; }
        }

        /// <summary>
        /// Operation status input port no.
        /// </summary>
        int mnInOperState;
        /// <summary>
        /// Property integer operation state input port no.
        /// </summary>
        public int InOperState
        {
            set { mnInOperState = value; }
            get { return mnInOperState; }
        }

        /// <summary>
        /// Foup on PRESENCE input port no.
        /// </summary>
        int mnInPRESENCE;
        /// <summary>
        /// Property integer Presence input port no.
        /// </summary>
        public int InPRESENCE
        {
            set { mnInPRESENCE = value; }
            get { return mnInPRESENCE; }
        }
        /// <summary>
        /// Foup on PLACEMENT input port no.
        /// </summary>
        int mnInPLACEMENT;
        /// <summary>
        /// Property integer Placement input port no.
        /// </summary>
        public int InPLACEMENT
        {
            set { mnInPLACEMENT = value; }
            get { return mnInPLACEMENT; }
        }

        /// <summary>
        /// Clamp on input port no.
        /// </summary>
        int mnInLoadPortReady;
        /// <summary>
        /// Property integer Clamp on input port no.
        /// </summary>
        public int InLoadPortReady
        {
            set { mnInLoadPortReady = value; }
            get { return mnInLoadPortReady; }
        }
        /// <summary>
        /// Load completed port no.
        /// </summary>
        int mnInDoorOpen;
        /// <summary>
        /// Property integer Load completed port no.
        /// </summary>
        public int InDoorOpen
        {
            set { mnInDoorOpen = value; }
            get { return mnInDoorOpen; }
        }

        /// <summary>
        /// Current map data
        /// </summary>
        LDP_MAPSTATE[] mMapData;
        /// <summary>
        /// Property array map data
        /// </summary>
        public LDP_MAPSTATE[] MapData
        {
            set { mMapData = value; }
            get { return mMapData; }
        }

        /// <summary>
        /// I/O Use flag
        /// </summary>
        bool mIsUseIO;
        /// <summary>
        /// Property I/O Use flag
        /// </summary>
        public bool IsUseIO
        {
            get { return mIsUseIO; }
        }

        /// <summary>
        /// Interface I/O controls
        /// </summary>

        /// <summary>
        /// Response message
        /// </summary>
        string[] msResponseMsg;
        /// <summary>
        /// Interlock error message
        /// </summary>
        string[] msInterlockErrMsg;

        /// <summary>
        /// current state
        /// </summary>
        LDPSTATE mCurState;
        /// <summary>
        /// Property current state
        /// </summary>
        public LDPSTATE CurState
        {
            get { return mCurState; }
        }

        /// <summary>
        /// current N2 state
        /// </summary>
        LDPN2STATE mCurN2State;
        /// <summary>
        /// Property current N2 state
        /// </summary>
        public LDPN2STATE CurN2State
        {
            get { return mCurN2State; }
        }

        /// <summary>
        /// Config path
        /// </summary>
        string msCfgPath = "";
        /// <summary>
        /// Property string configuration path
        /// </summary>
        public string ConfigPath
        {
            set { msCfgPath = value; }
            get { return msCfgPath; }
        }

        /// <summary>
        /// Delegate send data function
        /// </summary>
        /// <param name="sSendData">string send datga</param>
        public delegate void VwDATASend(string sSendData);
        /// <summary>
        /// Data Send event function
        /// </summary>
        public event VwDATASend OnVwSendData = null;

        /// <summary>
        /// Delegate data received function
        /// </summary>
        /// <param name="sRecData"></param>
        public delegate void VwDataRec(string sRecData);
        /// <summary>
        /// Data received event function
        /// </summary>
        public event VwDataRec OnVwRecData = null;

        private IniFile _iniFile;
        public string ComPortName;
        public int ComBaudRate;

        /// <summary>
        /// load-port class constructor
        /// </summary>
        public CHirataLoadPort(LPM_USE_MODE typeLoadPort)
        {
            //clear resource
            mComm = null;

            //clear i/o resource
            //set default
            //create response message
            msResponseMsg = new string[]
            {
                "Finish", "Check SUM Error", "Order Error", "", "Inter Lock",
                "Alarm ", "Order Exeting", "Mode Error", "Mapping Error"
            };

            //create interlock error message
            msInterlockErrMsg = new string[]
            {
                "Host AVAILABLE Not input", "FOUP Not Clamp", "", "Not 0 Position ",
                "Not Loading Finish ", "Not Clamp Finish", "Not Docking Finish", "Not Door Finish",
                "Not Unlaching Finish", "Not Door Open Finish", "Not Mapping Start ", "Not Mapping Finish",
                "", "Not Z Door Position", "Not Mapping Position", "Not UnDocking Finish", "UnDefined Error Code"
            };

            //create state
            mCurState = new LDPSTATE();
            //clear default state
            mCurState.msState = "00000000000000000000";

            //create N2 state
            mCurN2State = new LDPN2STATE();

            //use i/o flag default don't use
            mIsUseIO = false;

            var sfile = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_MACHINE_FOLDER + DEF_MACHINE._FILE_SETUP_FOLDER + "Setup.ini";

            for (int i = 0; i < (int)LOADPORT_ID.MAX; i++)
            {
                if (System.IO.File.Exists(sfile))
                {
                    _iniFile = new IniFile(sfile);
                    LoadCfg((LOADPORT_ID)i);
                }
                else
                {
                    _iniFile = new IniFile(sfile);
                    SaveCfg((LOADPORT_ID)i);
                }
            }
        }

        public void SaveCfg(LOADPORT_ID LoadPortID)
        {
            try
            {
                var sectionName = Enum.GetName(typeof(LOADPORT_ID), LoadPortID);
                _iniFile.WriteValue(sectionName, "PORT", ComPortName);
                _iniFile.WriteValue(sectionName, "BAUDRATE", ComBaudRate.ToString());

                _iniFile.WriteValue(sectionName, "OK_OPERATE", mnOutOkToOperate.ToString());
                _iniFile.WriteValue(sectionName, "AVAILABLE", mnOutAVAILABLE.ToString());

                _iniFile.WriteValue(sectionName, "PRESENCE", mnInPRESENCE.ToString());
                _iniFile.WriteValue(sectionName, "PLACEMENT", mnInPLACEMENT.ToString());
                _iniFile.WriteValue(sectionName, "LDP_READY", mnInLoadPortReady.ToString());
                _iniFile.WriteValue(sectionName, "LOAD_COMPLETED", mnInDoorOpen.ToString());

            }
            catch
            {
                if (LoadPortID == LOADPORT_ID.LEFT)
                    WriteLogModule(DEVICE_MODULE_ID.LOADPORT_LEFT, "The Loadport Left SaveCfg Warning.", MSG_TYPE.WARNING);
                else
                    WriteLogModule(DEVICE_MODULE_ID.LOADPORT_RIGHT, "The Loadport Right SaveCfg Warning.", MSG_TYPE.WARNING);
            }
        }

        /// <summary>
        /// Config load function
        /// </summary>
        public void LoadCfg(LOADPORT_ID LoadPortID)
        {
            //Get port name
            ComPortName = "COM4";
            //get baud rate
            ComBaudRate = 19200;

            //Output port number
            mnOutOkToOperate = 0;
            mnOutAVAILABLE = 1;

            //Input port number
            mnInPRESENCE = 0;
            mnInPLACEMENT = 1;
            mnInLoadPortReady = 2;
            mnInDoorOpen = 3;

            //check file
            //Get port name
            var sectionName = Enum.GetName(typeof(LOADPORT_ID), LoadPortID);

            ComPortName = _iniFile.ReadValue(sectionName, "PORT", "COM4");
            ComBaudRate = _iniFile.ReadValue(sectionName, "BAUDRATE", 19200);

            mnOutOkToOperate = _iniFile.ReadValue(sectionName, "OK_OPERATE", 0);
            mnOutAVAILABLE = _iniFile.ReadValue(sectionName, "AVAILABLE", 1);

            mnInPRESENCE = _iniFile.ReadValue(sectionName, "PRESENCE", 0);
            mnInPLACEMENT = _iniFile.ReadValue(sectionName, "PLACEMENT", 1);
            mnInLoadPortReady = _iniFile.ReadValue(sectionName, "LDP_READY", 2);
            mnInDoorOpen = _iniFile.ReadValue(sectionName, "LOAD_COMPLETED", 3);
        }

        /// <summary>
        /// Device open flag
        /// </summary>
        public void Open(LOADPORT_ID LoadPortID, out string sErr, bool IsUseIO = false)
        {
            sErr = "";
            mIsDevOpen = false;

            LoadCfg(LoadPortID);

            IsInititalized = false;
            ErrMsg = string.Empty;
            IsRunning = false;
            IsLoaded = false;
            IsUnloaded = false;

            try
            {
                //check null comm. port
                if (mComm == null)
                    //create
                    mComm = new SerialPort();

                //Set property
                mComm.PortName = ComPortName;
                mComm.BaudRate = ComBaudRate;

                mComm.DataBits = 8;
                mComm.Parity = Parity.None;
                mComm.StopBits = StopBits.One;
                mComm.Handshake = Handshake.None;

                mComm.ReadBufferSize = 1024;
                mComm.WriteBufferSize = 512;

                //mComm.ReceivedBytesThreshold = 1;

                //check open port
                if (!mComm.IsOpen)
                    mComm.Open();

                //send to use I/O flag
                mIsUseIO = IsUseIO;

                //set open flag
                mIsDevOpen = true;
            }
            catch
            {
                //set error message
                if (LoadPortID == LOADPORT_ID.LEFT)
                {
                    sErr = "The Loadport Left OpenDevice Error.";
                    WriteLogModule(DEVICE_MODULE_ID.LOADPORT_LEFT, sErr, MSG_TYPE.ERROR);
                }
                else
                {
                    sErr = "The Loadport Right OpenDevice Error.";
                    WriteLogModule(DEVICE_MODULE_ID.LOADPORT_RIGHT, sErr, MSG_TYPE.ERROR);
                }
            }

            ErrMsg = sErr;

            return;
        }

        /// <summary>
        /// Comm. port close
        /// </summary>
        public void Close()
        {
            //clear open flag
            mIsDevOpen = false;
            IsInititalized = false;

            try
            {
                //check port null
                if (mComm != null)
                {
                    //close
                    mComm.Close();
                }
            }
            catch { }

            //clear resource
            mComm = null;

            return;
        }

        /// <summary>
        /// Get Foup on state
        /// </summary>
        /// <returns></returns>
        public bool IsFoupOn()
        {
            bool IsReval = false;

            //check state
            if (mCurState.FoupState == LDP_CONST.STCOD_1)
                IsReval = true;
            else
                IsReval = false;

            return IsReval;
        }

        /// <summary>
        /// check clamp on function
        /// </summary>
        /// <returns></returns>
        public bool IsClampOn()
        {
            bool IsReval = false;

            //check current state
            if (mCurState.Clamp == LDP_CONST.STCOD_1)
                IsReval = true;
            else
                IsReval = false;

            return IsReval;
        }

        public bool IsLatchClosed()
        {
            bool IsReval = false;

            if (mCurState.DoorLatch == LDP_CONST.STCOD_1)
                IsReval = true;
            else
                IsReval = false;

            return IsReval;
        }

        public bool IsVacuumOn()
        {
            bool IsReval = false;

            if (mCurState.Adsorption == LDP_CONST.STCOD_1)
                IsReval = true;
            else
                IsReval = false;

            return IsReval;
        }

        public bool IsDocked()
        {
            bool IsReval = false;

            if (mCurState.DockPos == LDP_CONST.STCOD_1)
                IsReval = true;
            else
                IsReval = false;

            return IsReval;
        }

        public bool IsMappingEnd()
        {
            bool IsReval = false;

            if (mCurState.MappingState == LDP_CONST.STCOD_1)
                IsReval = true;
            else
                IsReval = false;

            return IsReval;
        }

        /// <summary>
        /// check Foup load completed function
        /// </summary>
        /// <returns></returns>
        public bool IsLoadCompleted()
        {
            bool IsReval = false;

            //check state
            if (mCurState.DoorPos == LDP_CONST.STCOD_0)
                IsReval = true;
            else
                IsReval = false;

            return IsReval;
        }

        /// <summary>
        /// Command reset function
        /// </summary>
        /// <param name="loadPortID">LOADPORT_ID</param>
        /// <param name="nMaxWaitTimeOut">Max. response wait time</param>
        /// <param name="IsUseAppDoEvents">Use application do events function</param>
        /// <returns>string error message</returns>
        public string CmdReset(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            string sErrMsg = "";

            try
            {
                IsError = false;

                //send command
                sErrMsg = SendCmd(loadPortID, CLDP_CMD.RSET);
                //check error message
                if (sErrMsg == "")
                {
                    //Wait response
                    string sResponse = WaitRec(loadPortID, IsUseAppDoEvents, 1200, out sErrMsg);
                    //check error message
                    if (sErrMsg == "")
                    {
                        ////check response
                        //if (sResponse.Contains(CLDP_CMD.RSET))
                        //{
                        //check error reset
                        string sCode = sResponse.Substring(1, 2);
                        //check error
                        if (sCode != "00")
                            sErrMsg = GetResponseErrMsg(sCode);
                        //}
                        //else
                        //    sErrMsg = "There is an error in the Reset response.";
                    }
                    //check wait respones error
                }
                Thread.Sleep(10);
                //check online error
            }
            catch
            {
                //set error message
                sErrMsg = "Loadport CmdReset Error";
            }

            #region check this code
            /*
            //check error message
            //wait event
            if (sErrMsg == "")
                sErrMsg = WaitEvent(nMaxWaitTimeOut, IsUseAppDoEvents);
            */
            #endregion
            ErrMsg = sErrMsg;

            return sErrMsg;
        }

        //개별동작
        public string CmdClampClose(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            return CmpDoAct(loadPortID, CLDP_CMD.MOV_ClampClose, nMaxWaitTimeOut, IsUseAppDoEvents);
        }

        public string CmdClampOpen(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            return CmpDoAct(loadPortID, CLDP_CMD.MOV_ClampOpen, nMaxWaitTimeOut, IsUseAppDoEvents);
        }

        public string CmdDoorClampOpen(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            return CmpDoAct(loadPortID, CLDP_CMD.MOV_DoorClampOpen, nMaxWaitTimeOut, IsUseAppDoEvents);
        }

        public string CmdDoorClampClose(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            return CmpDoAct(loadPortID, CLDP_CMD.MOV_DoorClampClose, nMaxWaitTimeOut, IsUseAppDoEvents);
        }

        public string CmdVacuumOn(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            return CmpDoAct(loadPortID, CLDP_CMD.MOV_VacuumOn, nMaxWaitTimeOut, IsUseAppDoEvents);
        }

        public string CmdVacuumOff(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            return CmpDoAct(loadPortID, CLDP_CMD.MOV_VacuumOff, nMaxWaitTimeOut, IsUseAppDoEvents);
        }

        public string CmdMoveMappingPos(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            return CmpDoAct(loadPortID, CLDP_CMD.MOV_MappingPos, nMaxWaitTimeOut, IsUseAppDoEvents);
        }

        public string CmdMoveMappingWaitPos(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            return CmpDoAct(loadPortID, CLDP_CMD.MOV_MappingWaitPos, nMaxWaitTimeOut, IsUseAppDoEvents);
        }

        public string CmdZMoveDoorOpenPos(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            return CmpDoAct(loadPortID, CLDP_CMD.MOV_ZDoorOpenPos, nMaxWaitTimeOut, IsUseAppDoEvents);
        }

        public string CmdZMoveLoadPos(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            return CmpDoAct(loadPortID, CLDP_CMD.MOV_ZLoadPos, nMaxWaitTimeOut, IsUseAppDoEvents);
        }

        public string CmdZMoveMappingStartPos(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            return CmpDoAct(loadPortID, CLDP_CMD.MOV_ZMappingStartPos, nMaxWaitTimeOut, IsUseAppDoEvents);
        }

        public string CmdZMoveMappingEndPos(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            return CmpDoAct(loadPortID, CLDP_CMD.MOV_ZMappingEndPos, nMaxWaitTimeOut, IsUseAppDoEvents);
        }

        public string CmdUnDock(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            return CmpDoAct(loadPortID, CLDP_CMD.MOV_UnDockPos, nMaxWaitTimeOut, IsUseAppDoEvents);
        }

        public string CmdDock(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            return CmpDoAct(loadPortID, CLDP_CMD.MOV_DockPos, nMaxWaitTimeOut, IsUseAppDoEvents);
        }

        public string CmdDoorOpen(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            return CmpDoAct(loadPortID, CLDP_CMD.MOV_DoorOpen, nMaxWaitTimeOut, IsUseAppDoEvents);
        }

        public string CmdDoorClose(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            return CmpDoAct(loadPortID, CLDP_CMD.MOV_DoorClose, nMaxWaitTimeOut, IsUseAppDoEvents);
        }

        //yuntest Loadport 재매핑 관련
        public string CmdReMapping(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            return CmpDoAct(loadPortID, CLDP_CMD.MOV_REMAPPING, nMaxWaitTimeOut, IsUseAppDoEvents);
        }
        public string CmdMapping(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            return CmpDoAct(loadPortID, CLDP_CMD.MOV_MAPPING, nMaxWaitTimeOut, IsUseAppDoEvents);
        }

        public string CmdStepLoad(LOADPORT_ID loadPortID, bool bStepClamp, bool bStepDock, bool bStepLoad, bool IsUseAppDoEvents = false, int nMaxWaitTimeOut = 30000)
        {
            string sErrMsg = string.Empty;

            if (bStepClamp)
            {
                sErrMsg = CmpDoAct(loadPortID, CLDP_CMD.MOV_ClampClose, nMaxWaitTimeOut, IsUseAppDoEvents);
                if (sErrMsg != string.Empty) return sErrMsg;
            }

            if (bStepDock)
            {
                sErrMsg = CmpDoAct(loadPortID, CLDP_CMD.MOV_DockPos, nMaxWaitTimeOut, IsUseAppDoEvents);
                if (sErrMsg != string.Empty) return sErrMsg;
            }

            if (bStepLoad)
            {
                sErrMsg = CmdFoupLoad(loadPortID, nMaxWaitTimeOut, IsUseAppDoEvents);
                if (sErrMsg != string.Empty) return sErrMsg;
            }

            return sErrMsg;
        }

        public string CmdStepUnLoad(LOADPORT_ID loadPortID, bool bStepZDoorOpenPos, bool bStepDoorClose, bool bStepDoorClampClose, bool bStepUnDockPos, bool bStepClampOpen, bool IsUseAppDoEvents = false, int nMaxWaitTimeOut = 30000)
        {
            string sErrMsg = string.Empty;

            if (bStepZDoorOpenPos)
            {
                sErrMsg = CmpDoAct(loadPortID, CLDP_CMD.MOV_ZDoorOpenPos, nMaxWaitTimeOut, IsUseAppDoEvents);
                //sErrMsg = CmpDoAct(CLDP_CMD.MOV_ZLoadPos, nMaxWaitTimeOut, IsUseAppDoEvents);
                if (sErrMsg != string.Empty) return sErrMsg;
            }

            if (bStepDoorClose)
            {
                sErrMsg = CmpDoAct(loadPortID, CLDP_CMD.MOV_DoorClose, nMaxWaitTimeOut, IsUseAppDoEvents);
                if (sErrMsg != string.Empty) return sErrMsg;
            }

            if (bStepDoorClampClose)
            {
                sErrMsg = CmpDoAct(loadPortID, CLDP_CMD.MOV_DoorClampClose, nMaxWaitTimeOut, IsUseAppDoEvents);
                if (sErrMsg != string.Empty) return sErrMsg;
            }

            if (bStepUnDockPos)
            {
                sErrMsg = CmpDoAct(loadPortID, CLDP_CMD.MOV_UnDockPos, nMaxWaitTimeOut, IsUseAppDoEvents);
                if (sErrMsg != string.Empty) return sErrMsg;
            }

            if (bStepClampOpen)
            {
                sErrMsg = CmpDoAct(loadPortID, CLDP_CMD.MOV_ClampOpen, nMaxWaitTimeOut, IsUseAppDoEvents);
                if (sErrMsg != string.Empty) return sErrMsg;
            }

            return sErrMsg;
        }

        //N2 Purge
        public string CmdN2NozzleUp(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            return CmpDoAct(loadPortID, N2PURGE_CMD.MOV_BRUP, nMaxWaitTimeOut, IsUseAppDoEvents, true);
        }

        public string CmdN2NozzleDown(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            return CmpDoAct(loadPortID, N2PURGE_CMD.MOV_BPDW, nMaxWaitTimeOut, IsUseAppDoEvents, true);
        }

        public string CmdN2ValveAllOpen(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            return CmpDoAct(loadPortID, N2PURGE_CMD.MOV_SVOP, nMaxWaitTimeOut, IsUseAppDoEvents);
        }

        public string CmdN2ValveEachOpen(LOADPORT_ID loadPortID, N2_VALVE_ID valveId, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            return CmpDoAct(loadPortID, N2PURGE_CMD.MOV_SVO + (int)valveId, nMaxWaitTimeOut, IsUseAppDoEvents);
        }

        public string CmdN2SolenoidValveOpen(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            return CmpDoAct(loadPortID, N2PURGE_CMD.MOV_SVOF, nMaxWaitTimeOut, IsUseAppDoEvents);
        }

        public string CmdN2ValveClose(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            return CmpDoAct(loadPortID, N2PURGE_CMD.MOV_SVCL, nMaxWaitTimeOut, IsUseAppDoEvents);
        }

        public string CmdN2ExhaustOpen(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            return CmpDoAct(loadPortID, N2PURGE_CMD.MOV_SVO4, nMaxWaitTimeOut, IsUseAppDoEvents);
        }

        public string CmdN2ExhaustClose(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            return CmpDoAct(loadPortID, N2PURGE_CMD.MOV_SVC4, nMaxWaitTimeOut, IsUseAppDoEvents);
        }

        public string CmdN2ClampNozzleUp(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            return CmpDoAct(loadPortID, N2PURGE_CMD.MOV_FCCL, nMaxWaitTimeOut, IsUseAppDoEvents, true);
        }

        public string CmdN2UnClampNozzleDown(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            return CmpDoAct(loadPortID, N2PURGE_CMD.MOV_FCOP, nMaxWaitTimeOut, IsUseAppDoEvents, true);
        }

        /// <summary>
        /// Move org function
        /// </summary>
        /// <param name="loadPortID">LOADPORT_ID</param>
        /// <param name="nMaxWaitTimeOut">Max. time out</param>
        /// <param name="IsUseAppDoEvents">use application do events function</param>
        /// <returns></returns>
        public string CmdMovORG(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            string sErrMsg = "";
            string sResponse = "";

            IsRunning = true;
            IsLoaded = false;
            IsUnloaded = false;

            try
            {
                IsInititalized = true;
                //get state
                sErrMsg = CmdGetState(loadPortID, 1200, IsUseAppDoEvents);
                //check error
                if (sErrMsg != "")
                    return sErrMsg;

                //check org state
                if (mCurState.DevState == LDP_CONST.STCOD_1)
                    return "";

                //send command
                sErrMsg = SendCmd(loadPortID, CLDP_CMD.MOV_ABGN);
                //check error message
                if (sErrMsg == "")
                {
                    //Wait response
                    sResponse = WaitRec(loadPortID, IsUseAppDoEvents, 1200, out sErrMsg);
                    //check error message
                    if (sErrMsg == "")
                    {
                        //check response
                        if (sResponse.Contains(CLDP_CMD.MOV_ABGN))
                        {
                            //check error reset
                            string sCode = sResponse.Substring(1, 2);
                            //check error
                            if (sCode != "00")
                                sErrMsg = GetResponseErrMsg(sCode);
                            else
                            {
                                //check error
                                if (sResponse.Contains("/"))
                                {
                                    //get index
                                    int nStartID = sResponse.IndexOf('/');
                                    int nEndID = sResponse.IndexOf(';');

                                    //check size
                                    if (nEndID > nStartID)
                                    {
                                        //set size
                                        int nLen = nEndID - (nStartID + 1);
                                        //send to current state
                                        string sInterlockCode = sResponse.Substring(nStartID + 1, nLen);
                                        //get error message
                                        sErrMsg = GetInterlockAlarmMsg(sInterlockCode);
                                        //check error string
                                        if (sErrMsg == "")
                                            sErrMsg = string.Format("ERROR -> Interlock code : {0}", sInterlockCode);
                                    }
                                    else
                                        sErrMsg = string.Format("ERROR -> Response string error : {0}", sResponse);
                                }
                            }
                        }
                        else
                            sErrMsg = "ORG response has an error.";
                    }
                    //check wait respones error
                }
                //check send command error
            }
            catch
            {
                //set error message
                sErrMsg = "Loadport CmdMovORG Error";
            }

            //check error message
            //wait event
            if (sErrMsg == "")
            {
                //Off load
                LED_OnOrOff(loadPortID, LDP_ACT.Load, LDP_LED_ONOFF.Off, IsUseAppDoEvents);
                //Off Unload
                LED_OnOrOff(loadPortID, LDP_ACT.Unload, LDP_LED_ONOFF.Off, IsUseAppDoEvents);

                sErrMsg = WaitEvent(loadPortID, nMaxWaitTimeOut, LDP_CONST.STCOD_1, IsUseAppDoEvents);
                IsInititalized = true;
            }
            else
                IsInititalized = false;

            ErrMsg = sErrMsg;
            IsRunning = false;

            return sErrMsg;
        }

        /// <summary>
        /// Other command string function
        /// </summary>
        /// <param name="loadPortID">LOADPORT_ID</param>
        /// <param name="sCmd">string command</param>
        /// <param name="nMaxWaitTimeOut">max. wait time</param>
        /// <param name="IsUseAppDoEvents">use application do events function</param>
        /// <param name="IsWaitEvent">use wait event</param>
        /// <returns>Error message</returns>
        public string CmdExtStr(LOADPORT_ID loadPortID, string sCmd, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false, bool IsWaitEvent = false)
        {
            string sErrMsg = "";
            string sResponse = "";

            try
            {
                //send command
                sErrMsg = SendCmd(loadPortID, sCmd);
                //check error message
                if (sErrMsg == "")
                {
                    //Wait response
                    sResponse = WaitRec(loadPortID, IsUseAppDoEvents, 1200, out sErrMsg);
                    //check error message
                    if (sErrMsg == "")
                    {
                        //check response
                        if (sResponse.Contains(sCmd))
                        {
                            //check error reset
                            string sCode = sResponse.Substring(1, 2);
                            //check error
                            if (sCode != "00")
                                sErrMsg = GetResponseErrMsg(sCode);
                            else
                            {
                                //check error
                                if (sResponse.Contains("/"))
                                {
                                    //get index
                                    int nStartID = sResponse.IndexOf('/');
                                    int nEndID = sResponse.IndexOf(';');

                                    //check size
                                    if (nEndID > nStartID)
                                    {
                                        //set size
                                        int nLen = nEndID - (nStartID + 1);
                                        //send to current state
                                        string sInterlockCode = sResponse.Substring(nStartID + 1, nLen);
                                        //get error message
                                        sErrMsg = GetInterlockAlarmMsg(sInterlockCode);
                                        //check error string
                                        if (sErrMsg == "")
                                            sErrMsg = string.Format("ERROR -> Alarm code : {0}", sInterlockCode);
                                    }
                                    else
                                        sErrMsg = string.Format("ERROR -> Response string error : {0}", sResponse);
                                }
                            }
                        }
                        else
                            sErrMsg = string.Format("There is an error in the response of {0}. {1}", sCmd, sResponse);
                    }
                    //check wait respones error
                }
                //check send command error
            }
            catch
            {
                //set error message
                sErrMsg = "Loadport CmdExtStr Error";
            }

            //check wait event
            if (IsWaitEvent)
            {
                //check error message
                if (sErrMsg == "")
                    sErrMsg = WaitEvent(loadPortID, nMaxWaitTimeOut, LDP_CONST.STCOD_1, IsUseAppDoEvents);
            }

            return sErrMsg;
        }

        /// <summary>
        /// Command Foup load event function
        /// </summary>
        /// <param name="loadPortID">LOADPORT_ID</param>
        /// <param name="nMaxWaitTimeOut">Max wait time out</param>
        /// <param name="IsUseAppDoEvents">Use application do events function</param>
        /// <returns>Error message</returns>
        public string CmdFoupLoad(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            string sErrMsg = "";
            string sResponse = "";

            IsRunning = true;

            try
            {
                //check use I/O
                if (!mIsUseIO)
                {
                    sErrMsg = CmdGetState(loadPortID, 1200, IsUseAppDoEvents);
                    //check error
                    if (sErrMsg != "")
                        return sErrMsg;
                }

                LED_OnOrOff(loadPortID, LDP_ACT.Unload, LDP_LED_ONOFF.Off, IsUseAppDoEvents);

                //send command
                sErrMsg = SendCmd(loadPortID, CLDP_CMD.MOV_LOAD);
                //check error message
                if (sErrMsg == "")
                {
                    //Wait response
                    sResponse = WaitRec(loadPortID, IsUseAppDoEvents, 1200, out sErrMsg);
                    //check error message
                    if (sErrMsg == "")
                    {
                        //check response
                        if (sResponse.Contains(CLDP_CMD.MOV_LOAD))
                        {
                            //check error reset
                            string sCode = sResponse.Substring(1, 2);
                            //check error
                            if (sCode != "00")
                                sErrMsg = GetResponseErrMsg(sCode);
                            else
                            {
                                //check error
                                if (sResponse.Contains("/"))
                                {
                                    //get index
                                    int nStartID = sResponse.IndexOf('/');
                                    int nEndID = sResponse.IndexOf(';');

                                    //check size
                                    if (nEndID > nStartID)
                                    {
                                        //set size
                                        int nLen = nEndID - (nStartID + 1);
                                        //send to current state
                                        string sInterlockCode = sResponse.Substring(nStartID + 1, nLen);
                                        //get error message
                                        sErrMsg = GetInterlockAlarmMsg(sInterlockCode);
                                        //check error string
                                        if (sErrMsg == "")
                                            sErrMsg = string.Format("ERROR -> Alarm code : {0}", sInterlockCode);
                                    }
                                    else
                                        sErrMsg = string.Format("ERROR -> Response string error : {0}", sResponse);
                                }
                            }
                        }
                        else
                            sErrMsg = string.Format("There is an error in the response of the FOUP Load. {0}", sResponse);
                    }
                    //check wait respones error
                }
                //check send command error
            }
            catch
            {
                //set error message
                sErrMsg = "Loadport CmdFoupLoad Error";
            }

            //check error message
            if (sErrMsg == "")
            {
                //LED On or Off
                sErrMsg = LED_OnOrOff(loadPortID, LDP_ACT.Load, LDP_LED_ONOFF.OnOff, IsUseAppDoEvents);

                //check error
                //wait event
                if (sErrMsg == "")
                    sErrMsg = WaitEvent(loadPortID, nMaxWaitTimeOut, LDP_CONST.STCOD_2, IsUseAppDoEvents);

                //check error
                if (sErrMsg == "")
                {
                    //check IO
                    if (IsClampOn() && IsLoadCompleted())
                    {
                        //On load
                        sErrMsg = LED_OnOrOff(loadPortID, LDP_ACT.Load, LDP_LED_ONOFF.On, IsUseAppDoEvents);
                        //Off Unload
                        LED_OnOrOff(loadPortID, LDP_ACT.Unload, LDP_LED_ONOFF.Off, IsUseAppDoEvents);
                    }
                    else
                        //set error message
                        sErrMsg = "ERROR -> Could not confirm completion of Load operation of Load-Port.";
                }
                else
                    LED_OnOrOff(loadPortID, LDP_ACT.Load, LDP_LED_ONOFF.Off, IsUseAppDoEvents);
            }
            else
            {
                //Off load
                sErrMsg = LED_OnOrOff(loadPortID, LDP_ACT.Load, LDP_LED_ONOFF.Off, IsUseAppDoEvents);
                //Off Unload
                LED_OnOrOff(loadPortID, LDP_ACT.Unload, LDP_LED_ONOFF.Off, IsUseAppDoEvents);
            }

            ErrMsg = sErrMsg;
            IsRunning = false;
            if (IsError == false)
            {
                IsLoaded = true;
                IsUnloaded = false;
            }

            return sErrMsg;
        }

        /// <summary>
        /// Command foup unload event function
        /// </summary>
        /// <param name="loadPortID">LOADPORT_ID</param>
        /// <param name="nMaxWaitTimeOut">Max. wait time</param>
        /// <param name="IsUseAppDoEvents">use application do events function</param>
        /// <param name="UseMapping"> use mapping</param>
        /// <returns></returns>
        public string CmdFoupUnload(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false, bool UseMapping = false)
        {
            string sErrMsg = "";
            string sResponse = "";
            IsRunning = true;

            try
            {
                //check use I/O
                if (!mIsUseIO)
                {
                    sErrMsg = CmdGetState(loadPortID, 1200, IsUseAppDoEvents);
                    //check error
                    if (sErrMsg != "")
                        return sErrMsg;
                }
                LED_OnOrOff(loadPortID, LDP_ACT.Load, LDP_LED_ONOFF.Off, IsUseAppDoEvents);

                string sCmd = CLDP_CMD.MOV_UNLOAD;
                if (UseMapping) sCmd = CLDP_CMD.MOV_UNLOADAndMapping;

                sErrMsg = SendCmd(loadPortID, sCmd);
                //check error message
                if (sErrMsg == "")
                {
                    //Wait response
                    sResponse = WaitRec(loadPortID, IsUseAppDoEvents, 1200, out sErrMsg);
                    //check error message
                    if (sErrMsg == "")
                    {
                        //check response
                        if (sResponse.Contains(sCmd))
                        {
                            //check error reset
                            string sCode = sResponse.Substring(1, 2);
                            //check error
                            if (sCode != "00")
                                sErrMsg = GetResponseErrMsg(sCode);
                            else
                            {
                                //check error
                                if (sResponse.Contains("/"))
                                {
                                    //get index
                                    int nStartID = sResponse.IndexOf('/');
                                    int nEndID = sResponse.IndexOf(';');

                                    //check size
                                    if (nEndID > nStartID)
                                    {
                                        //set size
                                        int nLen = nEndID - (nStartID + 1);
                                        //send to current state
                                        string sInterlockCode = sResponse.Substring(nStartID + 1, nLen);
                                        //get error message
                                        sErrMsg = GetInterlockAlarmMsg(sInterlockCode);
                                        //check error string
                                        if (sErrMsg == "")
                                            sErrMsg = string.Format("ERROR -> Alarm code : {0}", sInterlockCode);
                                    }
                                    else
                                        sErrMsg = string.Format("ERROR -> Response string error : {0}", sResponse);
                                }
                            }
                        }
                        else
                            sErrMsg = string.Format("There is an error in the response of FOUP Unload. {0}", sResponse);
                    }
                    //check wait respones error
                }
                //check send command error
            }
            catch
            {
                //set error message
                sErrMsg = "Loadport CmdFoupUnload Error";
            }

            //check error message
            if (sErrMsg == "")
            {
                //LED On or Off
                sErrMsg = LED_OnOrOff(loadPortID, LDP_ACT.Unload, LDP_LED_ONOFF.OnOff, IsUseAppDoEvents);

                //check error
                //wait event
                if (sErrMsg == "")
                    sErrMsg = WaitEvent(loadPortID, nMaxWaitTimeOut, LDP_CONST.STCOD_1, IsUseAppDoEvents);

                //check error
                if (sErrMsg == "")
                {
                    //check IO
                    if (!IsClampOn() && !IsLoadCompleted())
                    {
                        //On unload
                        sErrMsg = LED_OnOrOff(loadPortID, LDP_ACT.Unload, LDP_LED_ONOFF.Off, IsUseAppDoEvents);
                        //Off load
                        LED_OnOrOff(loadPortID, LDP_ACT.Load, LDP_LED_ONOFF.Off, IsUseAppDoEvents);
                    }
                    else
                        sErrMsg = "ERROR -> Unable to confirm completion of Load-Port's Unload operation.";
                }
                else
                    LED_OnOrOff(loadPortID, LDP_ACT.Unload, LDP_LED_ONOFF.Off, IsUseAppDoEvents);
            }
            else
            {
                //Off load
                sErrMsg = LED_OnOrOff(loadPortID, LDP_ACT.Load, LDP_LED_ONOFF.Off, IsUseAppDoEvents);
                //Off Unload
                LED_OnOrOff(loadPortID, LDP_ACT.Unload, LDP_LED_ONOFF.Off, IsUseAppDoEvents);
            }

            ErrMsg = sErrMsg;
            IsRunning = false;

            if (IsError == false)
            {
                IsLoaded = false;
                IsUnloaded = true;
            }
            return sErrMsg;
        }

        /// <summary>
        /// Command foup unload to clamp event function
        /// </summary>
        /// <param name="loadPortID">LOADPORT_ID</param>
        /// <param name="nMaxWaitTimeOut">Max. wait time</param>
        /// <param name="IsUseAppDoEvents">use application do events function</param>
        /// <param name="UseMapping"> use mapping</param>
        /// <returns></returns>
        public string CmdFoupUnloadToClamp(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false, bool UseMapping = false)
        {
            string sErrMsg = "";
            string sResponse = "";
            IsRunning = true;

            try
            {
                //check use I/O
                if (!mIsUseIO)
                {
                    sErrMsg = CmdGetState(loadPortID, 1200, IsUseAppDoEvents);
                    //check error
                    if (sErrMsg != "")
                        return sErrMsg;
                }

                LED_OnOrOff(loadPortID, LDP_ACT.Load, LDP_LED_ONOFF.Off, IsUseAppDoEvents);

                string sCmd = CLDP_CMD.MOV_UNLOADCLAMP;
                if (UseMapping) sCmd = CLDP_CMD.MOV_UNLOADCLAMPAndMapping;

                sErrMsg = SendCmd(loadPortID, sCmd);
                //check error message
                if (sErrMsg == "")
                {
                    //Wait response
                    sResponse = WaitRec(loadPortID, IsUseAppDoEvents, 1200, out sErrMsg);
                    //check error message
                    if (sErrMsg == "")
                    {
                        //check response
                        if (sResponse.Contains(sCmd))
                        {
                            //check error reset
                            string sCode = sResponse.Substring(1, 2);
                            //check error
                            if (sCode != "00")
                                sErrMsg = GetResponseErrMsg(sCode);
                            else
                            {
                                //check error
                                if (sResponse.Contains("/"))
                                {
                                    //get index
                                    int nStartID = sResponse.IndexOf('/');
                                    int nEndID = sResponse.IndexOf(';');

                                    //check size
                                    if (nEndID > nStartID)
                                    {
                                        //set size
                                        int nLen = nEndID - (nStartID + 1);
                                        //send to current state
                                        string sInterlockCode = sResponse.Substring(nStartID + 1, nLen);
                                        //get error message
                                        sErrMsg = GetInterlockAlarmMsg(sInterlockCode);
                                        //check error string
                                        if (sErrMsg == "")
                                            sErrMsg = string.Format("ERROR -> Alarm code : {0}", sInterlockCode);
                                    }
                                    else
                                        sErrMsg = string.Format("ERROR -> Response string error : {0}", sResponse);
                                }
                            }
                        }
                        else
                            sErrMsg = string.Format("There is an error in the response of FOUP Unload. {0}", sResponse);
                    }
                    //check wait respones error
                }
                //check send command error
            }
            catch
            {
                //set error message
                sErrMsg = "Loadport CmdFoupUnloadToClamp Error";
            }

            //check error message
            if (sErrMsg == "")
            {
                //LED On or Off
                sErrMsg = LED_OnOrOff(loadPortID, LDP_ACT.Unload, LDP_LED_ONOFF.OnOff, IsUseAppDoEvents);

                //check error
                //wait event
                if (sErrMsg == "")
                    sErrMsg = WaitEvent(loadPortID, nMaxWaitTimeOut, LDP_CONST.STCOD_0, IsUseAppDoEvents);

                //check error
                if (sErrMsg == "")
                {
                    //check IO
                    if (IsClampOn() && !IsLoadCompleted())
                    {
                        //On unload
                        sErrMsg = LED_OnOrOff(loadPortID, LDP_ACT.Unload, LDP_LED_ONOFF.On, IsUseAppDoEvents);
                        //Off load
                        LED_OnOrOff(loadPortID, LDP_ACT.Load, LDP_LED_ONOFF.Off, IsUseAppDoEvents);
                    }
                    else
                        sErrMsg = "ERROR -> Unable to confirm completion of Load-Port's UnloadClamp operation.";
                }
                else
                    LED_OnOrOff(loadPortID, LDP_ACT.Unload, LDP_LED_ONOFF.Off, IsUseAppDoEvents);
            }
            else
            {
                //Off load
                sErrMsg = LED_OnOrOff(loadPortID, LDP_ACT.Load, LDP_LED_ONOFF.Off, IsUseAppDoEvents);
                //Off Unload
                LED_OnOrOff(loadPortID, LDP_ACT.Unload, LDP_LED_ONOFF.Off, IsUseAppDoEvents);
            }

            ErrMsg = sErrMsg;
            IsRunning = false;

            if (IsError == false)
            {
                IsLoaded = false;
                IsUnloaded = true;
            }
            return sErrMsg;
        }

        /// <summary>
        /// Command get state function
        /// </summary>
        /// <param name="loadPortID">LOADPORT_ID</param>
        /// <param name="nMaxWaitTimeOut">Max. wait time</param>
        /// <param name="IsUseAppDoEvents">use application do events function</param>
        /// <returns>error message</returns>
        public string CmdGetState(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            string sErrMsg = "";

            try
            {
                //send command
                sErrMsg = SendCmd(loadPortID, CLDP_CMD.GET_STATE, "00", false);
                //check error message
                if (sErrMsg == "")
                {
                    //Wait response
                    string sResponse = WaitRec(loadPortID, IsUseAppDoEvents, nMaxWaitTimeOut, out sErrMsg, false, false);
                    //check error message
                    if (sErrMsg == "")
                    {
                        //check response
                        if (sResponse.Contains(CLDP_CMD.GET_STATE))
                        {
                            //check error reset
                            string sCode = sResponse.Substring(1, 2);
                            //check error
                            if (sCode != "00")
                                sErrMsg = GetResponseErrMsg(sCode);
                            else
                            {
                                //get index
                                int nStartID = sResponse.IndexOf('/');
                                int nEndID = sResponse.IndexOf(';');

                                //check size
                                if (nEndID > nStartID)
                                {
                                    //set size
                                    int nLen = nEndID - (nStartID + 1);
                                    //send to current state
                                    mCurState.msState = sResponse.Substring(nStartID + 1, nLen);
                                    //check size
                                    if (mCurState.msState.Length != 20)
                                    {
                                        //set error
                                        sErrMsg = string.Format("There is an error in the Status response value. {0}", mCurState.msState);
                                        //clear state
                                        mCurState.msState = "00000000000000000000";
                                    }
                                }
                                else
                                    sErrMsg = string.Format("ERROR -> Response string error : {0}", sResponse);
                            }
                        }
                        //else
                        //    sErrMsg = "There is an error in the Status response.";    //0902
                    }
                    //check wait respones error
                }
            }
            catch
            {
                //set error message
                sErrMsg = "Loadport CmdGetState Error";
            }

            if (mCurState.Err != LDP_CONST.STCOD_0 || mCurState.ErrCode != "00")
                //set error message
                sErrMsg = string.Format("ERROR -> Alarm code : {0}", mCurState.ErrCode);

            ErrMsg = sErrMsg;

            return sErrMsg;
        }

        /// <summary>
        /// Command get state function
        /// </summary>
        /// <param name="loadPortID">LOADPORT_ID</param>
        /// <param name="nMaxWaitTimeOut">Max. wait time</param>
        /// <param name="IsUseAppDoEvents">use application do events function</param>
        /// <returns>error message</returns>
        public string CmdGetN2State(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false)
        {
            string sErrMsg = "";

            try
            {
                //send command
                sErrMsg = SendCmd(loadPortID, CLDP_CMD.GET_N2_FOUP, "00", false);
                //check error message
                if (sErrMsg == "")
                {
                    //Wait response
                    string sResponse = WaitRec(loadPortID, IsUseAppDoEvents, nMaxWaitTimeOut, out sErrMsg);
                    //check error message
                    if (sErrMsg == "")
                    {
                        //check response
                        if (sResponse.Contains(CLDP_CMD.GET_N2_FOUP))
                        {
                            //check error reset
                            string sCode = sResponse.Substring(1, 2);
                            //check error
                            if (sCode != "00")
                                sErrMsg = GetResponseErrMsg(sCode);
                            else
                            {
                                //get index
                                int nStartID = sResponse.IndexOf('/');
                                int nEndID = sResponse.IndexOf(';');

                                //check size
                                if (nEndID > nStartID)
                                {
                                    //set size
                                    int nLen = nEndID - (nStartID + 1);
                                    //send to current state
                                    string strMapData = sResponse.Substring(nStartID + 1, nLen);

                                    //check size
                                    if (strMapData.Length != 8)
                                    {
                                        //set error
                                        sErrMsg = string.Format("There is an error in the N2 State response. {0}", strMapData);
                                    }
                                    else
                                    {
                                        string strN2State = strMapData.Substring(6, 1);
                                        if (strN2State == "0")
                                            m_nN2Foup = LPM_N2_SENSOR_MODE.NONE;
                                        else if (strN2State == "3")
                                            m_nN2Foup = LPM_N2_SENSOR_MODE.AND;
                                        else
                                            m_nN2Foup = LPM_N2_SENSOR_MODE.OR;

                                        //send to current N2 state
                                        mCurN2State.msN2State = strMapData;
                                    }
                                }
                                else
                                    sErrMsg = string.Format("ERROR -> Response string error : {0}", sResponse);
                            }
                        }
                        else
                            sErrMsg = "There is an error in the N2State response.";
                    }
                    //check wait respones error
                }
            }
            catch
            {
                //set error message
                sErrMsg = "Loadport CmdGetN2State Error";
            }

            if (mCurState.Err != LDP_CONST.STCOD_0 || mCurState.ErrCode != "00")
                //set error message
                sErrMsg = string.Format("ERROR -> Alarm code : {0}", mCurState.ErrCode);

            ErrMsg = sErrMsg;

            return sErrMsg;
        }

        /// <summary>
        /// Get mapping data function
        /// </summary>
        /// <param name="loadPortID">LOADPORT_ID</param>
        /// <param name="nMaxWaitTimeOut">max wait time</param>
        /// <param name="nFoupMaxSlot">max. foup slot</param>
        /// <param name="IsUseAppDoEvents">use application do events function</param>
        /// <returns>error message</returns>
        public string CmdGetMapData(LOADPORT_ID loadPortID, int nMaxWaitTimeOut, int nFoupMaxSlot = 25, bool IsUseAppDoEvents = false)
        {
            string sErrMsg = "";

            //clear old map data
            mMapData = null;

            try
            {
                //send command
                sErrMsg = SendCmd(loadPortID, CLDP_CMD.GET_MAP);
                //check error message
                if (sErrMsg == "")
                {
                    //Wait response
                    string sResponse = WaitRec(loadPortID, IsUseAppDoEvents, nMaxWaitTimeOut, out sErrMsg);
                    //check error message
                    if (sErrMsg == "")
                    {
                        //check response
                        if (sResponse.Contains(CLDP_CMD.GET_MAP))
                        {
                            //check error reset
                            string sCode = sResponse.Substring(1, 2);
                            //check error
                            if (sCode != "00")
                                sErrMsg = GetResponseErrMsg(sCode);
                            else
                            {
                                //get index
                                int nStartID = sResponse.IndexOf('/');
                                int nEndID = sResponse.IndexOf(';');

                                //check size
                                if (nEndID > nStartID)
                                {
                                    //set size
                                    int nLen = nEndID - (nStartID + 1);
                                    //send to current state
                                    string strMapData = sResponse.Substring(nStartID + 1, nLen);

                                    //check size
                                    if (strMapData.Length != nFoupMaxSlot)
                                    {
                                        //set error
                                        sErrMsg = string.Format("There is an error in the Map data response. {0}", strMapData);
                                    }
                                    else
                                    {
                                        //create map data
                                        mMapData = new LDP_MAPSTATE[nFoupMaxSlot];

                                        //send to map data
                                        for (int ir = 0; ir < nFoupMaxSlot; ir++)
                                        {
                                            //check map data state
                                            switch (strMapData[ir])
                                            {
                                                case '0':
                                                    mMapData[ir] = LDP_MAPSTATE.Empty;
                                                    break;

                                                case '1':
                                                    mMapData[ir] = LDP_MAPSTATE.InWafer;
                                                    break;

                                                case '2':
                                                    mMapData[ir] = LDP_MAPSTATE.Cross;
                                                    break;

                                                case '3':
                                                    mMapData[ir] = LDP_MAPSTATE.ThicknessOvr;
                                                    break;

                                                case '4':
                                                    mMapData[ir] = LDP_MAPSTATE.ThicknessLow;
                                                    break;

                                                default:
                                                    mMapData[ir] = LDP_MAPSTATE.PosErr;
                                                    break;
                                            }
                                        }
                                        //send to map data
                                    }
                                    //check map data
                                }
                                else
                                    sErrMsg = string.Format("ERROR -> Response string error : {0}", sResponse);
                            }
                        }
                        else
                            sErrMsg = "There is an error in the Get map data response.";
                    }
                    //check wait respones error
                }
                //check send command error
            }
            catch
            {
                //set error message
                sErrMsg = "Loadport CmdGetMapData Error";
            }

            ErrMsg = sErrMsg;
            IsRunning = false;
            return sErrMsg;
        }

        private string CmpDoAct(LOADPORT_ID loadPortID, string msg, int nMaxWaitTimeOut, bool IsUseAppDoEvents = false, bool IsN2Check = false)
        {
            string sErrMsg = "";
            string sResponse = "";
            IsRunning = true;

            try
            {
                //check use I/O
                if (!mIsUseIO)
                {
                    if (IsN2Check)
                        sErrMsg = CmdGetN2State(loadPortID, nMaxWaitTimeOut, IsUseAppDoEvents);
                    else
                        sErrMsg = CmdGetState(loadPortID, nMaxWaitTimeOut, IsUseAppDoEvents);

                    //check error
                    if (sErrMsg != "")
                        return sErrMsg;
                }

                //send command
                sErrMsg = SendCmd(loadPortID, msg);
                //check error message
                if (sErrMsg == "")
                {
                    //Wait response
                    sResponse = WaitRec(loadPortID, IsUseAppDoEvents, nMaxWaitTimeOut, out sErrMsg);
                    //check error message
                    if (sErrMsg == "")
                    {
                        //check response
                        if (sResponse.Contains(msg))
                        {
                            //check error reset
                            string sCode = sResponse.Substring(1, 2);
                            //check error
                            if (sCode != "00")
                                sErrMsg = GetResponseErrMsg(sCode);
                            else
                            {
                                //check error
                                if (sResponse.Contains("/"))
                                {
                                    //get index
                                    int nStartID = sResponse.IndexOf('/');
                                    int nEndID = sResponse.IndexOf(';');

                                    //check size
                                    if (nEndID > nStartID)
                                    {
                                        //set size
                                        int nLen = nEndID - (nStartID + 1);
                                        //send to current state
                                        string sInterlockCode = sResponse.Substring(nStartID + 1, nLen);
                                        //get error message
                                        sErrMsg = GetInterlockAlarmMsg(sInterlockCode);
                                        //check error string
                                        if (sErrMsg == "")
                                            sErrMsg = string.Format("ERROR -> Alarm code : {0}", sInterlockCode);
                                    }
                                    else
                                        sErrMsg = string.Format("ERROR -> Response string error : {0}", sResponse);
                                }
                            }
                        }
                        else
                            sErrMsg = string.Format("There is an error in the response of FOUP Unload. {0}", sResponse);
                    }
                    //check wait respones error
                }
                //check send command error
            }
            catch
            {
                //set error message
                sErrMsg = "Loadport CmpDoAct Error";
            }

            if (sErrMsg == "")
            {
                if (IsN2Check)
                    sErrMsg = WaitEventN2(loadPortID, nMaxWaitTimeOut, msg, IsUseAppDoEvents);
                else
                    sErrMsg = WaitEvent(loadPortID, nMaxWaitTimeOut, LDP_CONST.STCOD_0, IsUseAppDoEvents);
            }

            //check error message
            ErrMsg = sErrMsg;
            IsRunning = false;
            return sErrMsg;
        }

        /// <summary>
        /// Led On or Off
        /// </summary>
        /// <param name="loadPortID">LOADPORT_ID</param>
        /// <param name="ledMode"></param>
        /// <param name="IsUseAppDoEvents"></param>
        /// <returns></returns>
        public string LED_OnOrOff(LOADPORT_ID loadPortID, LDP_ACT ldpActMode, LDP_LED_ONOFF ledMode, bool IsUseAppDoEvents)
        {
            string sErrMsg = "";

            try
            {
                string sCurCmd = "";

                //check action mode
                if (ldpActMode == LDP_ACT.Manual)
                {
                    //check led mode
                    if (ledMode == LDP_LED_ONOFF.Off)
                        sCurCmd = CLDP_CMD.MANUAL_OFF;
                    else
                        sCurCmd = CLDP_CMD.MANUAL_ON;
                }
                else if (ldpActMode == LDP_ACT.Auto)
                {
                    //check led mode
                    if (ledMode == LDP_LED_ONOFF.Off)
                        sCurCmd = CLDP_CMD.AUTO_OFF;
                    else
                        sCurCmd = CLDP_CMD.AUTO_ON;
                }
                else if (ldpActMode == LDP_ACT.Load)
                {
                    //check led mode
                    if (ledMode == LDP_LED_ONOFF.Off)
                        sCurCmd = CLDP_CMD.LOAD_OFF;
                    else if (ledMode == LDP_LED_ONOFF.On)
                        sCurCmd = CLDP_CMD.LOAD_ON;
                    else
                        sCurCmd = CLDP_CMD.LOAD_ONOFF;
                }
                else
                {
                    //check led mode
                    if (ledMode == LDP_LED_ONOFF.Off)
                        sCurCmd = CLDP_CMD.UNLOAD_OFF;
                    else if (ledMode == LDP_LED_ONOFF.On)
                        sCurCmd = CLDP_CMD.UNLOAD_ON;
                    else
                        sCurCmd = CLDP_CMD.UNLOAD_ONOFF;
                }

                //send command
                sErrMsg = SendCmd(loadPortID, sCurCmd);
                //check error message
                if (sErrMsg == "")
                {
                    //Wait response
                    string sResponse = WaitRec(loadPortID, IsUseAppDoEvents, 1200, out sErrMsg);
                    //check error message
                    if (sErrMsg == "")
                    {
                        //check response
                        if (sResponse.Contains(sCurCmd))
                        {
                            //check error reset
                            string sCode = sResponse.Substring(1, 2);
                            //check error
                            if (sCode != "00")
                                sErrMsg = GetResponseErrMsg(sCode);
                        }
                        else
                            sErrMsg = string.Format("There is an error in the response of {0}. Response : {1}", sCurCmd, sResponse);
                    }
                    //check wait respones error
                }
                //check send command error
            }
            catch
            {
                //set error message
                sErrMsg = "Loadport LED_OnOrOff Error";
            }

            return sErrMsg;
        }

        /// <summary>
        /// Wait event function
        /// </summary>
        /// <param name="loadPortID">LOADPORT_ID</param>
        /// <param name="nMaxWaitTime">Max. event wait time</param>
        /// <param name="IsUseAppDoEvents">use application do events function</param>
        /// <returns></returns>
        string WaitEvent(LOADPORT_ID loadPortID, int nMaxWaitTime, char cChkState, bool IsUseAppDoEvents)
        {
            string sErrMsg = "";

            try
            {
                #region do not use event
                /*
                //Wait response
                string sResponse = WaitRec(IsUseAppDoEvents, nMaxWaitTime, out sErrMsg);
                //check error message
                if (sErrMsg == "" && sResponse.Length > 3)
                {
                    //check error reset
                    string sCode = sResponse.Substring(1, 2);
                    //check error
                    if (sCode != "00")
                        sErrMsg = GetResponseErrMsg(sCode);
                    else
                    {
                        //check error
                        if (sResponse.Contains("/"))
                        {
                            //get index
                            int nStartID = sResponse.IndexOf('/');
                            int nEndID = sResponse.IndexOf(';');

                            //check size
                            if (nEndID > nStartID)
                            {
                                //set size
                                int nLen = nEndID - (nStartID + 1);
                                //send to current state
                                string sInterlockCode = sResponse.Substring(nStartID + 1, nLen);
                                //get error message
                                sErrMsg = GetInterlockAlarmMsg(sInterlockCode);
                                //check error string
                                if (sErrMsg == "")
                                    sErrMsg = string.Format("ERROR -> Alarm code : {0}", sInterlockCode);
                            }
                            else
                                sErrMsg = string.Format("ERROR -> Response string error : {0}", sResponse);
                        }
                    }
                }
                else
                {
                    //check error string
                    if (sErrMsg == "")
                        sErrMsg = string.Format("ERROR -> Event response : {0}", sResponse);
                }
                //check wait respones error
                */
                #endregion

                //set wait time tick
                uint nTick = Win32.GetTickCount();

                do
                {
                    //check time out
                    if ((Win32.GetTickCount() - nTick) >= nMaxWaitTime)
                    {
                        //set error message
                        sErrMsg = "Unable to confirm operation completion from Load-Port.";
                        break;
                    }

                    //get state
                    sErrMsg = CmdGetState(loadPortID, 1200, IsUseAppDoEvents);
                    //check error
                    if (sErrMsg != "")
                        break;

                    //check state
                    if (cChkState == LDP_CONST.STCOD_0)
                    {
                        if (mCurState.Operation == LDP_CONST.STCOD_0)
                            break;
                    }
                    else
                    {
                        if (mCurState.DevState == cChkState)// || (mCurState.Operation != LDP_CONST.STCOD_0))
                            break;
                    }

                    //check error
                    if (mCurState.Err != LDP_CONST.STCOD_0)
                    {
                        //set error message
                        sErrMsg = string.Format("ERROR -> Alarm code : {0}", mCurState.ErrCode);
                        break;
                    }

                    //Sleep
                    Thread.Sleep(500);
                    //check use application do events
                    if (IsUseAppDoEvents)
                        Application.DoEvents();

                } while (true);

            }
            catch
            {
                //set error message
                sErrMsg = "Loadport WaitEvent Error";
            }

            return sErrMsg;
        }

        /// <summary>
        /// Wait event N2 function
        /// </summary>
        /// <param name="loadPortID">LOADPORT_ID</param>
        /// <param name="nMaxWaitTime">Max. event wait time</param>
        /// <param name="IsUseAppDoEvents">use application do events function</param>
        /// <returns></returns>
        string WaitEventN2(LOADPORT_ID loadPortID, int nMaxWaitTime, string msg, bool IsUseAppDoEvents)
        {
            string sErrMsg = "";

            try
            {
                #region do not use event
                /*
                //Wait response
                string sResponse = WaitRec(IsUseAppDoEvents, nMaxWaitTime, out sErrMsg);
                //check error message
                if (sErrMsg == "" && sResponse.Length > 3)
                {
                    //check error reset
                    string sCode = sResponse.Substring(1, 2);
                    //check error
                    if (sCode != "00")
                        sErrMsg = GetResponseErrMsg(sCode);
                    else
                    {
                        //check error
                        if (sResponse.Contains("/"))
                        {
                            //get index
                            int nStartID = sResponse.IndexOf('/');
                            int nEndID = sResponse.IndexOf(';');

                            //check size
                            if (nEndID > nStartID)
                            {
                                //set size
                                int nLen = nEndID - (nStartID + 1);
                                //send to current state
                                string sInterlockCode = sResponse.Substring(nStartID + 1, nLen);
                                //get error message
                                sErrMsg = GetInterlockAlarmMsg(sInterlockCode);
                                //check error string
                                if (sErrMsg == "")
                                    sErrMsg = string.Format("ERROR -> Alarm code : {0}", sInterlockCode);
                            }
                            else
                                sErrMsg = string.Format("ERROR -> Response string error : {0}", sResponse);
                        }
                    }
                }
                else
                {
                    //check error string
                    if (sErrMsg == "")
                        sErrMsg = string.Format("ERROR -> Event response : {0}", sResponse);
                }
                //check wait respones error
                */
                #endregion

                //set wait time tick
                uint nTick = Win32.GetTickCount();

                do
                {
                    //check time out
                    if ((Win32.GetTickCount() - nTick) >= nMaxWaitTime)
                    {
                        //set error message
                        sErrMsg = "Unable to confirm operation completion from Load-Port.";
                        break;
                    }

                    //get state
                    sErrMsg = CmdGetN2State(loadPortID, 1200, IsUseAppDoEvents);
                    //check error
                    if (sErrMsg != "")
                        break;

                    //check state
                    if (msg == N2PURGE_CMD.MOV_BPDW || msg == N2PURGE_CMD.MOV_FCOP)
                    {
                        if (mCurN2State.UpDownState == LDP_N2_CONST.NZ_DOWN)
                        {
                            Thread.Sleep(1000);
                            break;
                        }
                    }
                    else if (msg == N2PURGE_CMD.MOV_BRUP || msg == N2PURGE_CMD.MOV_FCCL)
                    {
                        if (mCurN2State.UpDownState == LDP_N2_CONST.NZ_UP)
                        {
                            Thread.Sleep(1000);
                            break;
                        }
                    }
                    else
                        break;

                    //Sleep
                    Thread.Sleep(500);
                    //check use application do events
                    if (IsUseAppDoEvents)
                        Application.DoEvents();

                } while (true);

            }
            catch
            {
                //set error message
                sErrMsg = "Loadport WaitEventN2 Error";
            }

            return sErrMsg;
        }

        /// <summary>
        /// Waite receive data function
        /// </summary>
        /// <param name="loadPortID">LOADPORT_ID</param>
        /// <param name="IsChkEvent">동작 완료 이벤트 확인</param>
        /// <param name="IsUseAppDoEvents">Application do event function 사용 여부</param>
        /// <param name="nMaxWaitTime">최대 수신 대기시간 밀리초</param>
        /// <param name="sErr">오류 메시지</param>
        /// <param name="IsSaveLog">bool savelog</param>
        /// <returns>수신 데이터 값</returns>
        string WaitRec(LOADPORT_ID loadPortID, bool IsUseAppDoEvents, int nMaxWaitTime, out string sErr, bool IsChkEvent = false, bool IsSaveLog = true)
        {
            sErr = "";
            bool IsRecAck = false;
            bool IsRecEvent = false;
            string sResponseVal = "";
            string stmpRecData = "";
            string sVwPacketData = "";

            //get current tick
            uint nCurTick = Win32.GetTickCount();

            try
            {
                do
                {
                    //read comm. buffer
                    string sData = mComm.ReadExisting();

                    //add string
                    stmpRecData += sData;

                    //set view data
                    sVwPacketData = stmpRecData;

                    //check SOH and CR
                    if ((stmpRecData.IndexOf((char)LDP_SOHCR.SOH) >= 0) &&
                       (stmpRecData.IndexOf((char)LDP_SOHCR.CR) > 0))
                    {
                        //send to index
                        int nSohID = stmpRecData.IndexOf((char)LDP_SOHCR.SOH);
                        int nCrID = stmpRecData.IndexOf((char)LDP_SOHCR.CR);

                        //check index range
                        if (nCrID > nSohID)
                        {
                            //set string size
                            int nRecLen = (nCrID - nSohID) + 1;

                            //copy string data
                            string sCopyResponse = stmpRecData.Substring(nSohID, nRecLen);

                            //check sum
                            if (!IsChkSum(sCopyResponse))
                            {
                                //Set error message
                                sErr = "Check sum error.";
                                break;
                            }

                            //send to response value
                            sResponseVal = sCopyResponse;

                            if (IsSaveLog)
                            {
                                if (loadPortID == LOADPORT_ID.LEFT)
                                    WriteLogModule(DEVICE_MODULE_ID.LOADPORT_LEFT, "RECV : " + sResponseVal.Replace("\r", string.Empty), MSG_TYPE.WORK);
                                else
                                    WriteLogModule(DEVICE_MODULE_ID.LOADPORT_RIGHT, "RECV : " + sResponseVal.Replace("\r", string.Empty), MSG_TYPE.WORK);
                            }

                            //clear old response data
                            stmpRecData = "";

                            //check old ack
                            if (IsRecAck)
                                IsRecEvent = true;
                            else
                                IsRecAck = true;
                        }
                    }

                    //check event
                    if (!IsChkEvent)
                    {
                        //check ack
                        if (IsRecAck)
                            break;
                    }
                    else
                    {
                        //check receive event
                        if (IsRecAck && IsRecEvent)
                            break;
                    }

                    //check time out tick
                    if ((Win32.GetTickCount() - nCurTick) >= nMaxWaitTime)
                    {
                        //set error message
                        sErr = "Could not check response from Load-Port.";
                        break;
                    }

                    //check use application do events
                    if (IsUseAppDoEvents)
                    {
                        System.Threading.Thread.Sleep(1);
                        Application.DoEvents();
                    }

                } while (true);
            }
            catch
            {
                //set error message
                sErr = "Loadport WaitRec Error";
            }

            //check string
            if (sVwPacketData != "")
                OnVwRecData?.Invoke(sVwPacketData);

            //clear input buffer
            mComm.DiscardInBuffer();

            return sResponseVal;
        }

        /// <summary>
        /// Wait send command
        /// </summary>
        void WaitSend()
        {
            //set time out tick
            uint nCurTick = Win32.GetTickCount();

            do
            {
                //check time out
                if ((Win32.GetTickCount() - nCurTick) >= 1200)
                    break;

            } while (mComm.BytesToWrite > 0);

            return;
        }

        /// <summary>
        /// Send command function
        /// </summary>
        /// <param name="loadPortID">LOADPORT_ID</param>
        /// <param name="sCmd">string command</param>
        /// <param name="sAddr">string address</param>
        /// <param name="IsSaveLog">bool savelog</param>
        /// <returns>string error message</returns>
        string SendCmd(LOADPORT_ID loadPortID, string sCmd, string sAddr = "00", bool IsSaveLog = true)
        {
            string sErr = "";

            //create send data
            string sSendData = string.Format("00{0}{1};", sAddr, sCmd);

            //create check sum
            string sChkSum = CalcChkSum(sSendData);
            //check size
            if (sChkSum.Length != 2)
            {
                //set error message
                sErr = "Error generating check sum.";
                return sErr;
            }

            //add send data to string
            sSendData += sChkSum;

            try
            {
                //create tx buffer
                byte[] ucTxBuff = new byte[sSendData.Length + 2];

                //set tx data
                //set SOH
                ucTxBuff[0] = (byte)LDP_SOHCR.SOH;
                //set CR
                ucTxBuff[ucTxBuff.Length - 1] = (byte)LDP_SOHCR.CR;

                //to buffer
                for (int ir = 1; ir < (ucTxBuff.Length - 1); ir++)
                    ucTxBuff[ir] = (byte)sSendData[ir - 1];

                //clear tx, rx buffer
                mComm.DiscardOutBuffer();
                mComm.DiscardInBuffer();

                //write to comm
                mComm.Write(ucTxBuff, 0, ucTxBuff.Length);

                if (IsSaveLog)
                {
                    if (loadPortID == LOADPORT_ID.LEFT)
                        WriteLogModule(DEVICE_MODULE_ID.LOADPORT_LEFT, "SEND : " + sSendData, MSG_TYPE.WORK);
                    else
                        WriteLogModule(DEVICE_MODULE_ID.LOADPORT_RIGHT, "SEND : " + sSendData, MSG_TYPE.WORK);
                }

                //Wait tx
                WaitSend();

                //check send event
                OnVwSendData?.Invoke(string.Format("[SOH]{0}[CR]", sSendData));
            }
            catch
            {
                //set error message
                sErr = "Loadport SendCmd Error";
            }

            return sErr;
        }

        /// <summary>
        /// Get interlock alarm message function
        /// </summary>
        /// <param name="aCode">Interlock alarm code</param>
        /// <returns></returns>
        string GetInterlockAlarmMsg(string sCode)
        {
            string sReval = "";
            LDP_INTERLOCK_ALARM aCode = LDP_INTERLOCK_ALARM.None;

            try
            {
                //get interlock code
                int ntmpCurCode = Convert.ToInt16(sCode, 16);
                //send to a code
                aCode = (LDP_INTERLOCK_ALARM)ntmpCurCode;
            }
            catch { aCode = LDP_INTERLOCK_ALARM.None; }

            try
            {
                int nCodeID = -1;

                //check current code
                if (aCode != LDP_INTERLOCK_ALARM.None)
                {
                    //check code
                    if ((int)aCode > (int)LDP_INTERLOCK_ALARM.AVAILABLE_OFF)
                    {
                        //check code
                        if (((int)aCode != 0x11) && ((int)aCode != 0x1b))
                            nCodeID = (int)aCode - 15;
                    }
                    else
                        nCodeID = 0;

                    //check code index range
                    if (nCodeID >= 0 && nCodeID < msInterlockErrMsg.Length)
                        sReval = msInterlockErrMsg[nCodeID];
                }

                //check result code
                if (aCode == LDP_INTERLOCK_ALARM.None || sReval == "")
                    sReval = string.Format("ERROR -> undefined Interlock code : {0}", sCode);
            }
            catch { sReval = string.Format("ERROR -> Try::Catch Interlock Code : {0}", sCode); }

            return sReval;
        }

        /// <summary>
        /// Get response error message
        /// </summary>
        /// <param name="rtCode">Response code</param>
        /// <returns></returns>
        string GetResponseErrMsg(string sCode)
        {
            string sReval = "";
            LDP_RT_CODE rtCode = LDP_RT_CODE.Normal;

            try
            {
                int nCurCode = (int)LDP_RT_CODE.Normal;

                //check parse
                if (!int.TryParse(sCode, out nCurCode))
                    //set error message
                    sReval = string.Format("ERROR -> undefined response code : {0}", sCode);
                else
                {
                    //check code
                    if (nCurCode > (int)LDP_RT_CODE.Err_Mapping)
                        //set error message
                        sReval = string.Format("ERROR -> Response Coordination Error (Maximum response code value exceeded. : {0}", sCode);
                    else
                    {
                        //send to return code
                        rtCode = (LDP_RT_CODE)nCurCode;

                        //check code
                        if ((rtCode != LDP_RT_CODE.Normal) && ((int)rtCode != 3))
                            //set message
                            sReval = msResponseMsg[(int)rtCode];
                    }
                }
            }
            catch
            {
                sReval = "Loadport GetResponseErrMsg Error";
            }

            return sReval;
        }

        /// <summary>
        /// Create check sum function
        /// </summary>
        /// <param name="data">byte array data</param>
        /// <returns></returns>
        string CalcChkSum(string data)
        {
            string sReval = "";

            //check null
            if (data == null)
                return sReval;

            try
            {
                //Start check sum
                UInt16 nChkSum = Convert.ToByte(data[1]);
                //calc. check sum for
                for (int ncnt = 1; ncnt < data.Length; ncnt++)
                    nChkSum += (byte)data[ncnt];

                //send to byte
                byte ucReval = (byte)(nChkSum & 0x00FF);

                //send to string
                sReval = string.Format("{0:X2}", ucReval);
            }
            catch { sReval = ""; }

            return sReval;
        }

        /// <summary>
        /// Compare check sum function
        /// </summary>
        /// <param name="data">byte array receive data</param>
        /// <returns></returns>
        bool IsChkSum(string data)
        {
            bool IsReval = false;

            //check null
            if (data == null)
                return IsReval;

            try
            {
                //check protocol
                if (((byte)data[0] == (byte)LDP_SOHCR.SOH) &&
                  ((byte)data[data.Length - 1] == (byte)LDP_SOHCR.CR))
                {
                    //create check sum data
                    string sRecChkSum = string.Format("{0}{1}", data[data.Length - 3], data[data.Length - 2]);

                    uint nCkSum = 0;
                    //Calc. shcek sum
                    for (int nir = 1; nir < (data.Length - 3); nir++)
                        nCkSum += (byte)data[nir];

                    //send to byte check sum
                    byte ucChkSum = (byte)(nCkSum & 0x00FF);

                    //send to string
                    string sCompareChkSum = string.Format("{0:X2}", ucChkSum);

                    //check string
                    if (sRecChkSum == sCompareChkSum)
                        IsReval = true;
                }
            }
            catch { IsReval = false; }

            return IsReval;
        }
    }
}
