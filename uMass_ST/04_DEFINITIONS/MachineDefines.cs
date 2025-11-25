using System.Runtime.InteropServices;
using System.Net;
using System.Net.Sockets;

namespace uMass_ST.Definitions
{
    /// <summary>
    /// Definitions for File Directory
    /// </summary>
    sealed class DEF_MACHINE
    {
        public const string _MACHINE_NAME = "uMass_ST";
#if DEBUG
        public static readonly string _FILE_ROOT = System.Windows.Forms.Application.StartupPath + @"\" + _MACHINE_NAME;
#else
        public const string _FILE_ROOT = "C:\\" + _MACHINE_NAME;
#endif
        public const string _FILE_DEFAULT_RECIPE = "DEFAULT";
        public const string _FILE_MACHINE_FOLDER = "\\MACHINE\\";
        public const string _FILE_RECIPE_FOLDER = "\\RECIPES";
        public const string _FILE_MEASURE_RECIPE_FOLDER = "\\MEASUREMENT";
        public const string _FILE_N2_RECIPE_FOLDER = "\\N2\\";
        public const string _FILE_NORMALRECIPE_FOLDER = "\\NORMALRECIPE\\";
        public const string _FILE_CHECKRECIPE_FOLDER = "\\CHECKRECIPE\\";
        public const string _FILE_DATA_FOLDER = "\\DATA\\";
        public const string _FILE_DATABASE_FOLDER = "\\DATABASE\\";
        public const string _FILE_LOG_FOLDER = "\\LOG\\";

        public const string _FILE_SETUP_FOLDER = "SETUP\\";
        public const string _FILE_BASE_FOLDER = "BASE\\";

        public const string _FILE_DATA_TYPE = ".dat";
        public const string _FILE_LOG_TYPE = ".log";

        public const int LPM_MIN_SLOTS = 1;
    }

    public enum LANG : int
    {
        EN, // english language
        KOR // korean language
    }

    /// <summary>
    /// Interface class
    /// </summary>
    public interface IUnit
    {
        void Start();
        void Stop();
    }

    /// <summary>
    /// Com Connection infomation structure
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct ComConnectInfo
    {
        public string ComPortName;
        public int ComBaudRate;
    }

    /// <summary>
    /// Ehternet Connection infomation structure
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct EthernetConnectInfo
    {
        public string IpAddress;
        public int PortNo;
    }

    /// <summary>
    /// Network socket struct
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct NETSOCKET
    {
        /// <summary>
        /// Connect Ip Address
        /// </summary>
        public IPAddress IpAddr;
        /// <summary>
        /// TCP Client
        /// </summary>
        public TcpClient TcpClnt;
        /// <summary>
        /// NetWork Stream
        /// </summary>
        public NetworkStream NetStream;
        /// <summary>
        /// Connect port number
        /// </summary>
        public int iPortNum;
    }

    /// <summary>
    /// Window dialog menus
    /// </summary>
    public enum MENU_WIN_DLG
    {
        JOBS,
        RECIPE,
        DATA,
        MANUAL,
        SETUP,
        SERVICE,
        LOG,
        MAX
    }

    /// <summary>
    /// System operaton enum
    /// </summary>
    public enum SYSTEM_OPERATION
    {
        REMOTE,
        LOCAL,
        OFFLINE,
    }

    public enum SYSTEM_FOUP_LOAD
    {
        MANUAL,
        AUTORUN
    }

    public enum SYSTEM_STATE_RED
    {
        NONE,
        WARNING,
        ERROR
    }

    public enum SYSTEM_STATE_YELLOW
    {
        FOUP_NO,
        FOUP_IN 
    }

    public enum SYSTEM_STATE_GREEN
    {
        STOP,
        RUN
    }

    public enum SYSTEM_STATE_BLUE
    {
        LOCAL,
        REMOTE,
        OFFLINE
    }

    public enum SYSTEM_STATE_MAIN
    {
        //고유동작용
        NONE,
        INITIALIZE, //초기화 동작중
        PRE_RUN,    //  런   동작중
        PRE_STOP,   //스톱   동작중
        CST_FINISH, //카세트 측정완료(3초간유지) 필요시 나중 추가
    }

    public struct TOWER_STATE_INFO
    {
        public SYSTEM_STATE_MAIN    Main_State;
        public SYSTEM_STATE_RED     Red_State;
        public SYSTEM_STATE_YELLOW  Yellow_State;
        public SYSTEM_STATE_GREEN   Green_State;
        public SYSTEM_STATE_BLUE    Blue_State;
    }

    public enum BUTTON_MOTION
    {
        OFF,
        IN,
        ON
    }

    public enum ARM_USE_MODE
    {
        ALL,
        ARM_UP,
        ARM_DOWN
    }

    public enum LPM_USE_MODE
    {
        ALL,
        LPM_LEFT,
        LPM_RIGHT
    }

    public enum LPM_N2_REMOTE_MODE
    {
        ON,
        OFF
    }

    public enum LPM_N2_SENSOR_MODE
    {
        AND,
        OR,
        NONE
    }

    public enum WAFER_SORT_TYPE
    {
        UP_DOWN,
        DOWN_UP,
    }

    public enum MEASUREMENT_BASE
    {
        FOUP_BASE,
        SLOT_BASE,
    }

    public enum CALIBRATION_CYCLE
    {
        NONE,
        FOUP,
        EVERY,
    }

    public enum ZERO_SET_CYCLE
    {
        NONE,
        EVERY,
        NOT_ZERO,
    }

    public enum SEQUENCE_NO
    {
        NONE,
        FIRST,
        SECOND,
    }

    public enum WAIT_TYPE
    {
        TEMPERATURE,
        TIME,
        AUTO_WAIT
    }

    /// <summary>
    /// LED Color enum
    /// </summary>
    public enum LED_COLOR
    {
        GRAY,
        YELLOW,
        RED,
        GREEN
    }

    public enum IS_ERROR
    {
        FALSE,
        TRUE
    }

    public enum LOADPORT_POS_STATES
    {
        NONE,
        INITIALIZED,
        LOADED,
        UNLOADED,
        CLAMP,
        DOCK,
        DOOR_OPEN,
        LOAD_POS,
        ALARM
    }

    public enum LOADPORT_N2_STATES
    {
        NONE,
        CLAMP,
        N2_VALVE_UP,
        N2_VALVE_OPEN,
        ALARM
    }

    public enum ROBOT_POS_STATES
    {
        NONE,
        INITIALIZED,
        STANDPOS,
        GET,
        PUT,
        ALARM
    }

    public enum MEASUREMENT_POS_STATES
    {
        NONE,
        INITIALIZED,
        READY,
        NOT_READY,
        ALARM
    }

    public enum WBS2_POS_STATES
    {
        NONE,
        INITIALIZED,
        READY,
        NOT_READY,
        ALARM
    }

    public enum MLC_POS_STATES
    {
        NONE,
        INITIALIZED,
        READY,
        NOT_READY,
        ALARM
    }

    public enum SLOT_STATUS
    {
        NO_WAFER,
        IN_WAFER,
        WAFER_CROSS,
        WAFER_DOUBLE,
        WORKING,
        FINISH,
        NG,
    }

    public enum FOUP_STATUS
    {
        EMPTY,              //없다
        INPUT,              //안착
        LOAD_CLAMP,         //Foup Load Clamp
        RFID_READ,          //Rfid Read
        RFID_READ_FAILED,   //Rfid Read Failed
        DOCKING,            //Docking
        DOCKING_FAILED,     //Docking Failed
        LOAD,               //Load & Mapping
        LOAD_FAILED,        //Load & Mapping Failed
        UNLOAD_CLAMP,       //Foup Unload Clamp
        UNLOAD,             //UnLoad
        START,
        STOP,
    }

    public enum CARRIER_ID_STATUS
    {
        ID_NOT_READ,
        WAITING_FOR_HOST,
        ID_VERIFICATION_OK,
        ID_VERIFICATION_FAILED,
    }

    public enum CARRIER_SLOTMAP_STATUS
    {
        NOT_READ,
        WAITING_FOR_HOST,
        VERIFICATION_OK,
        VERIFICATION_FAILED,
        RECEIVED_FROM_BIND,
    }

    public enum CARRIER_ACCESSING_STATUS
    {
        CARRIER_ACCESSING_NOT_ACCESSED,
        CARRIER_ACCESSING_INACCESS,
        CARRIER_ACCESSING_CARRIER_COMPLETE,
        CARRIER_ACCESSING_STOPPED,
    }
    public enum PROCESS_ORDER_MGMT
    {
        ARRIVAL = 1,
        OPTIMIZE,
        LIST,
    }

    public enum GRIDVIEW_COLS
    {
        NO,
        WAFER_INFO,
        CHECK,
        MAX
    }

    public enum ROBOT_ACTION
    {
        NONE,
        PUT,
        GET
    }

    public enum SOLENOID_CHUCKING
    {
        ON,
        OFF
    }

    public enum WAFER_PRESENCE
    {
        ON,
        OFF
    }

    public enum SENSING_SENSOR
    {
        ON,
        OFF
    }

    public enum USER_MODE
    {
        USER,
        ENGINEER,
        ADMIN
    }

    public enum WARNING_TYPE
    {
        CAUTION,
        WARNING,
        INFO
    }

    public enum DATA_SAVE_MODE
    {
        AUTO_SAVE,
        MANUAL_SAVE
    }

    public enum AUTORUN_SPEED_LEVEL
    {
        LEVEL_1,
        LEVEL_2,
        LEVEL_3,
        LEVEL_4,
        LEVEL_5,
    }
}