namespace uMass_ST.Libraries.HirataLoadPort
{
    /// <summary>
    /// Load-port protocol ( SOH, CR )
    /// </summary>
    public enum LDP_SOHCR { SOH = 0x01, CR = 0x0d }

    /// <summary>
    /// Load-port response code
    /// </summary>
    public enum LDP_RT_CODE
    {
        Normal = 0, Err_ChkSum, Err_Cmd, Interlock = 4,
        Alarm_Is_Occurring, Processing_Command, Err_Mode, Err_Mapping
    }

    /// <summary>
    /// Load-port interlock alarm code
    /// </summary>
    public enum LDP_INTERLOCK_ALARM
    {
        AVAILABLE_OFF = 1, FOUP_Unsettled = 0x10, Not_Origin = 0x12,
        NotLoadCompletedPos, Not_Clamp, Not_Dock, Not_Absorption,
        Not_DoorLock, Not_DoorOpen, Not_mpStart, Not_mpCompleted,
        Not_ZAxisDoorPos = 0x1c, Not_mpPosRng, Not_UndockCompleted, None
    }

    /// </summary>
    public enum ERRORCODE
    {
        None = 0,
        Clamp_TimeOver = 0x10,
        UnClamp_TimeOver = 0x11,
        Dock_TimeOver = 0x12,
        UnDock_TimeOver = 0x13,
        Latch_TimeOver = 0x14,
        UnLatch_TimeOver = 0x15,
        Absorption_TimeOver = 0x16,
        UnAbsorption_TimeOver = 0x17,
        Door_Open_TimeOver = 0x18,
        Door_Close_TimeOver = 0x19,
        Mapping_Forward_TimeOver = 0x1A,
        Mapping_Backward_TimeOver = 0x1B,
        Comm_Error = 0x1F,

        Home_TimeOver = 0x20,
        Loading_TimeOver = 0x21,
        Unloading_TimeOver = 0x22,
        InPosition_TimeOver = 0x23,

        Door_Close_Position_Move_TimeOver = 0x28,
        Mapping_Start_Position_Move_TimeOver = 0x29,
        Mapping_End_Position_Move_TimeOver = 0x2A,
        Loading_Position_Move_TimeOver = 0x2B,

        Mapping_Data_Error = 0x40,
        Mode_Change_Error = 0x41,

        Clamp_Sensor_Error = 0x70,
        Dock_Sensor_Error = 0x71,
        Latch_Sensor_Error = 0x72,
        Door_Sensor_Error = 0x73,
        Mapping_Sensor_Error = 0x74,
        Top_Axis_Sensor_Error = 0x77,

        Work_Fall = 0xA0,
        Wafer_Protrusion = 0xA1,
        Foup_Error1 = 0xA2,
        Foup_Error2 = 0xA3,
        Air_LOW = 0xA5,

        Top_Device_Error = 0xB0,
        Parameter_Error = 0xC0,

        Fan_Stop = 0xE0,
        Volt_Low = 0xE3,

        Dock_Stricture = 0xFE,
    }

    /// <summary>
    /// Mapping state
    /// </summary>
    public enum LDP_MAPSTATE
    {
        Empty = 0, InWafer, Cross,
        ThicknessOvr, ThicknessLow, PosErr
    }

    /// <summary>
    /// Load-Port Led state mode
    /// </summary>
    public enum LDP_LED_ONOFF { Off = 0, On, OnOff }

    /// <summary>
    /// Load-port action mode
    /// </summary>
    public enum LDP_ACT { Manual, Auto, Load, Unload }

    /// <summary>
    /// Class load-port command
    /// </summary>
    internal static class CLDP_CMD
    {
        //yuntest Loadport 재매핑 관련
        public static string MOV_REMAPPING = "MOV:RMAP";
        /// <summary>
        /// Reset command
        /// </summary>
        public static string RSET = "SET:RSET";
        /// <summary>
        /// Stop command
        /// </summary>
        public static string STOP = "SET:STPP";
        /// <summary>
        /// Pause command
        /// </summary>
        public static string PASE = "SET:PASE";
        /// <summary>
        /// Resume command
        /// </summary>
        public static string RESM = "SET:RESM";

        /// <summary>
        /// Presence led On
        /// </summary>
        public static string PRESENCE_ON = "SET:LPON";
        /// <summary>
        /// Presence led off
        /// </summary>
        public static string PRESENCE_OFF = "SET:LOON";

        /// <summary>
        /// Manual led on
        /// </summary>
        public static string MANUAL_ON = "SET:LPS1";
        /// <summary>
        /// Manual led off
        /// </summary>
        public static string MANUAL_OFF = "SET:LOS1";
        /// <summary>
        /// Auto led on
        /// </summary>
        public static string AUTO_ON = "SET:LPS2";
        /// <summary>
        /// Auto led off
        /// </summary>
        public static string AUTO_OFF = "SET:LOS2";
        /// <summary>
        /// Load led on
        /// </summary>
        public static string LOAD_ON = "SET:LPLD";
        /// <summary>
        /// Load led on/off
        /// </summary>
        public static string LOAD_ONOFF = "SET:BLLD";
        /// <summary>
        /// Load led off
        /// </summary>
        public static string LOAD_OFF = "SET:LOLD";
        /// <summary>
        /// Unload led on
        /// </summary>
        public static string UNLOAD_ON = "SET:LPUD";
        /// <summary>
        /// Unload led on/off
        /// </summary>
        public static string UNLOAD_ONOFF = "SET:BLUD";
        /// <summary>
        /// Unload led off
        /// </summary>
        public static string UNLOAD_OFF = "SET:LOUD";

        /// <summary>
        /// Get status command
        /// </summary>
        public static string GET_STATE = "GET:STAS";
        /// <summary>
        /// Get map data command
        /// </summary>
        public static string GET_MAP = "GET:MAPR";
        /// <summary>
        /// Get N2 Foup command
        /// </summary>
        public static string GET_N2_FOUP = "GET:BNST";

        /// <summary>
        /// 초기 위치로 이동(원점 복귀 동작)
        /// </summary>
        public static string MOV_ORG = "MOV:ORGN";
        /// <summary>
        /// 초기 위치로 강제적으로 이동(강제 원점 복귀 동작)
        /// </summary>
        public static string MOV_ABGN = "MOV:ABGN";

        /// <summary>
        /// 언로드 상태에서 맵핑 동작 후, 로드 상태로 이동
        /// </summary>
        public static string MOV_LOAD = "MOV:FPML";
        /// <summary>
        /// 로드 상태에서, 언로드 상태로 이동
        /// </summary>
        public static string MOV_UNLOAD = "MOV:FPUL";
        /// <summary>
        /// 로드 상태에서 맵핑 동작 후, 언로드 상태로 이동
        /// </summary>
        public static string MOV_UNLOADAndMapping = "MOV:FPMU";
        /// <summary>
        /// 로드 상태에서, 클램프 상태로 이동
        /// </summary>
        public static string MOV_UNLOADCLAMP = "MOV:FUDC";
        /// <summary>
        /// 로드 상태에서 맵핑 동작 후, 클램프 상태로 이동
        /// </summary>
        public static string MOV_UNLOADCLAMPAndMapping = "MOV:FUMD";

        public static string MOV_MAPPING = "MOV:MAPP";

        public static string MOV_ClampOpen = "MOV:FCOP";//클램프 오픈
        public static string MOV_ClampClose = "MOV:FCCL";
        public static string MOV_VacuumOn = "MOV:VCON";
        public static string MOV_VacuumOff = "MOV:VCOF";
        public static string MOV_DoorClampOpen = "MOV:DROP";
        public static string MOV_DoorClampClose = "MOV:DRCL";
        public static string MOV_MappingPos = "MOV:MAFW";
        public static string MOV_MappingWaitPos = "MOV:MABW";
        public static string MOV_ZDoorOpenPos = "MOV:Z_UP";
        public static string MOV_ZLoadPos = "MOV:Z_DN";
        public static string MOV_ZMappingStartPos = "MOV:Z_ST";
        public static string MOV_ZMappingEndPos = "MOV:Z_ED";
        public static string MOV_UnDockPos = "MOV:Y_BW";
        public static string MOV_DockPos = "MOV:Y_FW";
        public static string MOV_DoorOpen = "MOV:DRFW";
        public static string MOV_DoorClose = "MOV:DRBW";
    }

    /// <summary>
    /// class load-port const
    /// </summary>
    internal static class LDP_CONST
    {
        /// <summary>
        /// Error state none
        /// </summary>
        public const char STERR_None = '0';
        /// <summary>
        /// Error state 복구 가능 에러
        /// </summary>
        public const char STERR_LV_A = 'A';
        /// <summary>
        /// Error state 복구 불가능 에러
        /// </summary>
        public const char STERR_LV_E = 'E';

        /// <summary>
        /// State code 0
        /// </summary>
        public const char STCOD_0 = '0';
        /// <summary>
        /// State code 1
        /// </summary>
        public const char STCOD_1 = '1';
        /// <summary>
        /// State code 2
        /// </summary>
        public const char STCOD_2 = '2';
        /// <summary>
        /// State code 3
        /// </summary>
        public const char STCOD_3 = '3';
        /// <summary>
        /// State code 4
        /// </summary>
        public const char STCOD_4 = '4';
        /// <summary>
        /// State code abnormal
        /// </summary>
        public const char STAbnormal = '?';

        /// <summary>
        /// State string size error
        /// </summary>
        public const char STSizeErr = '-';
    }

    /// <summary>
    /// class load-port N2 const
    /// </summary>
    internal static class LDP_N2_CONST
    {
        /// <summary>
        /// Nozzle Down
        /// </summary>
        public const char NZ_DOWN = '0';
        /// <summary>
        /// Nozzle Up
        /// </summary>
        public const char NZ_UP = '1';
        /// <summary>
        /// Nozzle Moving
        /// </summary>
        public const char NZ_MOVE = '?';
    }

    /// <summary>
    /// N2 Purge용 Command
    /// </summary>
    internal static class N2PURGE_CMD
    {
        /// <summary>
        /// 상태 취득 Command
        /// </summary>
        public static string GET_BNST = "GET:BNST";
        /// <summary>
        /// Nozzle 상승 Command
        /// </summary>
        public static string MOV_BRUP = "MOV:BRUP";
        /// <summary>
        /// Nozzle 하강 Command
        /// </summary>
        public static string MOV_BPDW = "MOV:BPDW";

        /// <summary>
        /// N2 가스용 Valve Open Command(Interlock 있음)
        /// </summary>
        public static string MOV_SVOP = "MOV:SVOP";
        /// <summary>
        /// N2 가스용 Valve 개별 Open Command(Interlock 있음)
        /// </summary>
        public static string MOV_SVO = "MOV:SVO";
        /// <summary>
        /// N2 가스용 Solenoid Valve Open Command(Interlock 없음)
        /// </summary>
        public static string MOV_SVOF = "MOV:SVOF";
        /// <summary>
        /// N2 가스용 SV Close Command
        /// </summary>
        public static string MOV_SVCL = "MOV:SVCL";

        /// <summary>
        /// 배기측 Valve Open Command
        /// </summary>
        public static string MOV_SVO4 = "MOV:SVO4";
        /// <summary>
        /// 배기측 Valve Close Command
        /// </summary>
        public static string MOV_SVC4 = "MOV:SVC4";

        /// <summary>
        /// 클램프 동작에 연동하여 Nozzle Up 동작 Command
        /// </summary>
        public static string MOV_FCCL = "MOV:FCCL";
        /// <summary>
        /// 클램프 동작에 연동하여 Nozzle Down 동작 Command
        /// </summary>
        public static string MOV_FCOP = "MOV:FCOP";
    }

    /// <summary>
    /// Load-port state
    /// </summary>
    public struct LDPSTATE
    {
        /// <summary>
        /// Set state variable
        /// </summary>
        public string msState;

        /// <summary>
        /// Error state = 0：정상 A：복구 가능 에러 E：복구 불가능 에러
        /// </summary>
        public char Err
        {
            get
            {
                if (msState.Length != 20)
                    return '-';
                else
                    return msState[0];
            }
        }
        /// <summary>
        /// Mode = 0：온라인 1：티칭 2：메인터넌스
        /// </summary>
        public char Mode
        {
            get
            {
                if (msState.Length != 20)
                    return '-';
                else
                    return msState[1];
            }
        }
        /// <summary>
        /// 장치 상태 = 0：동작 상태 1：원점 상태 2：LOAD 상태
        /// </summary>
        public char DevState
        {
            get
            {
                if (msState.Length != 20)
                    return '-';
                else
                    return msState[2];
            }
        }
        /// <summary>
        /// 동작 상태 = 0：정지 중 1：동작 중
        /// </summary>
        public char Operation
        {
            get
            {
                if (msState.Length != 20)
                    return '-';
                else
                    return msState[3];
            }
        }
        /// <summary>
        /// Error code = 00 ~ FF
        /// </summary>
        public string ErrCode
        {
            get
            {
                if (msState.Length != 20)
                    return "--";
                else
                    return msState.Substring(4, 2);
            }
        }
        /// <summary>
        /// Foup state = 0：없음 1：정상 안착 2：이상 안착
        /// </summary>
        public char FoupState
        {
            get
            {
                if (msState.Length != 20)
                    return '-';
                else
                    return msState[6];
            }
        }
        /// <summary>
        /// Clamp state = 0：언클램프 1：클램프 ?：부정확
        /// </summary>
        public char Clamp
        {
            get
            {
                if (msState.Length != 20)
                    return '-';
                else
                    return msState[7];
            }
        }
        /// <summary>
        /// 도어 래치 위치 = 0：오픈 1：클로즈 ?：부정확
        /// </summary>
        public char DoorLatch
        {
            get
            {
                if (msState.Length != 20)
                    return '-';
                else
                    return msState[8];
            }
        }
        /// <summary>
        /// 흡착 상태 = 0：OFF 1：ON
        /// </summary>
        public char Adsorption
        {
            get
            {
                if (msState.Length != 20)
                    return '-';
                else
                    return msState[9];
            }
        }
        /// <summary>
        /// 도어 위치 = 0：오픈 1：클로즈 ?：부정확
        /// </summary>
        public char DoorPos
        {
            get
            {
                if (msState.Length != 20)
                    return '-';
                else
                    return msState[10];
            }
        }
        /// <summary>
        /// 웨이퍼 돌출 센서 = 0：차광 상태 1：입광 상태
        /// </summary>
        public char WfrProtrusion
        {
            get
            {
                if (msState.Length != 20)
                    return '-';
                else
                    return msState[11];
            }
        }
        /// <summary>
        /// 승강축 위치 = 0：상승 위치, 1：하강 위치, 2：맵핑 개시 위치, 
        ///                    3：맵핑 종료 위치, ?：부정확
        /// </summary>
        public char ZAxisPos
        {
            get
            {
                if (msState.Length != 20)
                    return '-';
                else
                    return msState[12];
            }
        }
        /// <summary>
        /// Dock position = 0：언독 위치 1：독 위치 ?：부정확
        /// </summary>
        public char DockPos
        {
            get
            {
                if (msState.Length != 20)
                    return '-';
                else
                    return msState[13];
            }
        }
        /// <summary>
        /// 맵핑 대기 위치 = 0：대기 위치 1：측정 위치 ?：부정확
        /// </summary>
        public char MapReadyPos
        {
            get
            {
                if (msState.Length != 20)
                    return '-';
                else
                    return msState[15];
            }
        }
        /// <summary>
        /// 맵핑 상태 = 0：미실행 1：정상 종료 2：이상 종료
        /// </summary>
        public char MappingState
        {
            get
            {
                if (msState.Length != 20)
                    return '-';
                else
                    return msState[17];
            }
        }
        /// <summary>
        /// 기종 = 0：TYPE-1, 1：TYPE-2, 2：TYPE-3, 3：TYPE-4, 4：TYPE-5
        /// </summary>
        public char DevType
        {
            get
            {
                if (msState.Length != 20)
                    return '-';
                else
                    return msState[18];
            }
        }
    }

    /// <summary>
    /// Load-port N2 state
    /// </summary>
    public struct LDPN2STATE
    {
        /// <summary>
        /// Set state variable
        /// </summary>
        public string msN2State;

        /// <summary>
        /// 장치 상태 = 0：Down 1：Up ?：구동중
        /// </summary>
        public char UpDownState
        {
            get
            {
                if (msN2State.Length != 8)
                    return '-';
                else
                    return msN2State[0];
            }
        }
    }
}
