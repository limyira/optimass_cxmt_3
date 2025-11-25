using System.Runtime.InteropServices;
using System.Collections.Generic;
using uMass_ST.Processes;
using System;

namespace uMass_ST.Definitions
{
    public enum LOADPORT_ID : int
    {
        NONE,
        LEFT,
        RIGHT,
        MAX,
    }

    /// <summary>
    /// Device run time log index
    /// </summary>
    public enum DEVICE_MODULE_ID : int
    {
        NONE,
        LOADPORT_LEFT,
        LOADPORT_RIGHT,
        ROBOT_ARM,
        IO,
        MOTION,
        LOADCELL,
        NI_SENSOR,
        WBS1_TEMPERATURE,
        WBS1_PELTIER_1,
        WBS1_PELTIER_2,
        FFU,
        LPM_N2_LEFT_FRONT,
        LPM_N2_LEFT_REAR,
        LPM_N2_RIGHT_FRONT,
        LPM_N2_RIGHT_REAR,
        O2_SENSOR,
        RFID,
        MAX
    }

    public enum COM_DEVICE_ID : int
    {
        NONE,
        LOADPORT_LEFT,
        LOADPORT_RIGHT,
        LOADCELL,
        WBS1_TEMPERATURE,
        WBS1_PELTIER_1,
        WBS1_PELTIER_2,
        FFU,
        LPM_N2_LEFT_FRONT,
        LPM_N2_LEFT_REAR,
        LPM_N2_RIGHT_FRONT,
        LPM_N2_RIGHT_REAR,
        O2_SENSOR,
        MAX
    }

    public enum ETHERNET : int
    {
        NONE,
        ROBOT_ARM,
        RFID,
        MAX
    }

    public enum MOVE_MODULE_ID
    {
        ARM_UP = 1,
        ARM_DOWN,
        WBS1,
        MSC,
        WBS2,
        MLC,
    }

    public enum WAFER_POS_STATUS : int
    {
        NONE,
        ON_WAFER,
    }

    public enum LOADPORT_TYPE : int
    {
        LOADER,
        UNLOADER
    }

    public enum N2_VALVE_ID : int
    {
        NONE,
        MAIN,
        REAR,
        FRONT,
        ALL,
    }

    public struct DIO_INPUT_OUTPUT_STATE
    {
        public bool D100_DI_Reset_SW { set; get; }
        public bool D101_DI_EMG_Left_SW { set; get; }
        public bool D102_DI_EMG_Right_SW { set; get; }
        public bool D105_DI_By_Pass_SW { set; get; }
        public bool D106_DI_Light_Curtain_Sensing_On_1 { set; get; }
        public bool D107_DI_Light_Curtain_Sensing_On_2 { set; get; }
        public bool D108_DI_Door_Safety_On { set; get; }
        public bool D111_DI_Smog_Sensor_On { set; get; }
        public bool D112_DI_Panel_Inner_Temp_Alarm { set; get; }
        public bool D113_DI_Main_Air_Alarm { set; get; }
        public bool D114_DI_Main_Vacuum_Air_Alarm { set; get; }
        public bool D115_DI_Main_N2_Alarm { set; get; }

        public bool D200_DI_PIO1_Valid { set; get; }
        public bool D201_DI_PIO1_CS0 { set; get; }
        public bool D202_DI_PIO1_CS1 { set; get; }
        public bool D203_DI_PIO1_Am_AVBL { set; get; }
        public bool D204_DI_PIO1_TR_REQ { set; get; }
        public bool D205_DI_PIO1_Busy { set; get; }
        public bool D206_DI_PIO1_Compt { set; get; }
        public bool D207_DI_PIO1_Cont { set; get; }
        public bool D208_DI_PIO2_Valid { set; get; }
        public bool D209_DI_PIO2_CS0 { set; get; }
        public bool D210_DI_PIO2_CS1 { set; get; }
        public bool D211_DI_PIO2_Am_AVBL { set; get; }
        public bool D212_DI_PIO2_TR_REQ { set; get; }
        public bool D213_DI_PIO2_Busy { set; get; }
        public bool D214_DI_PIO2_Compt { set; get; }
        public bool D215_DI_PIO2_Cont { set; get; }

        public bool D300_DI_WBS1_Chamber_Wafer_Vacuum_OK { set; get; }
        public bool D302_DI_MSC_Chamber_Wafer_In { set; get; }
        public bool D303_DI_WBS1_Chamber_Wafer_In_b { set; get; }
        public bool D304_DI_WBS2_Chamber_Wafer_Vacuum_OK { set; get; }
        public bool D305_DI_WBS2_Chamber_Wafer_In { set; get; }
        public bool D306_DI_IONIZER1_RUN_STATE { set; get; }
        public bool D307_DI_IONIZER1_ALARM { set; get; }
        public bool D308_DI_IONIZER2_RUN_STATE { set; get; }
        public bool D309_DI_IONIZER2_ALARM { set; get; }
        public bool D310_LoadPort_Left_N2_Out { set; get; }
        public bool D311_LoadPort_Right_N2_Out { set; get; }

        public bool D400_DI_CDA_Flow_Alarm { set; get; }
        public bool D401_DI_Vacuum_Flow_Alarm { set; get; }
        public bool D402_DI_N2_Flow_Alarm { set; get; }
        public bool D403_DI_Door1_Open_SW { set; get; }
        public bool D404_DI_Door2_Open_SW { set; get; }
        public bool D405_DI_Door3_Open_SW { set; get; }
        public bool D409_DI_MLC_Chamber_Wafer_In { set; get; }
        public bool D410_DI_MLC_Chamber_Cap_Up { set; get; }
        public bool D411_DI_MLC_Chamber_Cap_Down { set; get; }

        public bool D500_DI_Peltier_1_Fan_Alarm { set; get; }
        public bool D501_DI_Peltier_2_Fan_Alarm { set; get; }
        public bool D502_DI_Peltier_3_Fan_Alarm { set; get; }
        public bool D503_DI_Peltier_4_Fan_Alarm { set; get; }
        public bool D504_DI_Peltier_5_Fan_Alarm { set; get; }
        public bool D505_DI_Peltier_6_Fan_Alarm { set; get; }
        public bool D506_DI_Peltier_7_Fan_Alarm { set; get; }
        public bool D507_DI_Peltier_8_Fan_Alarm { set; get; }
        public bool D508_DI_Peltier_9_Fan_Alarm { set; get; }
        public bool D509_DI_Peltier_10_Fan_Alarm { set; get; }
        public bool D510_DI_Peltier_11_Fan_Alarm { set; get; }
        public bool D511_DI_Peltier_12_Fan_Alarm { set; get; }

        public bool D1100_DO_Main_Air_Sol_On { set; get; }
        public bool D1101_DO_Main_Vacuum_Sol_On { set; get; }
        public bool D1102_DO_Main_N2_Sol_On { set; get; }
        public bool D1104_DO_Door_Lock_Open { set; get; }
        public bool D1105_DO_Chamber_Fan_On { set; get; }
        public bool D1109_DO_Reset_SW_Lamp { set; get; }
        public bool D1110_DO_Tower_Lamp_Red { set; get; }
        public bool D1111_DO_Tower_Lamp_Yellow { set; get; }
        public bool D1114_DO_Tower_Lamp_Green { set; get; }
        public bool D1115_DO_Tower_Lamp_BLUE { set; get; }
        public bool D1116_DO_Tower_Lamp_Buzzer { set; get; }

        public bool D1200_DO_PIO1_Mode_Signal { set; get; }
        public bool D1201_DO_PIO1_Select_Signal { set; get; }
        public bool D1202_DO_PIO1_Go_Signal { set; get; }
        public bool D1203_DO_PIO2_Mode_Signal { set; get; }
        public bool D1204_DO_PIO2_Select_Signal { set; get; }
        public bool D1205_DO_PIO2_Go_Signal { set; get; }
        public bool D1206_DO_Peltier_1_MC_ON { set; get; }
        public bool D1207_DO_Peltier_2_MC_ON { set; get; }

        public bool D1301_DO_WBS1_Chamber_Wafer_Vacuum { set; get; }
        public bool D1302_DO_WBS2_Chamber_Wafer_Vacuum { set; get; }
        public bool D1303_DO_IONIZER_SOL_ON { set; get; }
        public bool D1304_DO_IONIZER_POWER { set; get; }
        public bool D1305_DO_IONIZER1_REMOTE { set; get; }
        public bool D1306_DO_IONIZER2_REMOTE { set; get; }

        public bool D1400_DO_PIO1_L_REQ { set; get; }
        public bool D1401_DO_PIO1_U_REQ { set; get; }
        public bool D1402_DO_PIO1_VA { set; get; }
        public bool D1403_DO_PIO1_Ready { set; get; }
        public bool D1404_DO_PIO1_VS_0 { set; get; }
        public bool D1405_DO_PIO1_VS_1 { set; get; }
        public bool D1406_DO_PIO1_HO_Avaiable { set; get; }
        public bool D1407_DO_PIO1_ES { set; get; }
        public bool D1408_DO_PIO2_L_REQ { set; get; }
        public bool D1409_DO_PIO2_U_REQ { set; get; }
        public bool D1410_DO_PIO2_VA { set; get; }
        public bool D1411_DO_PIO2_Ready { set; get; }
        public bool D1412_DO_PIO2_VS_0 { set; get; }
        public bool D1413_DO_PIO2_VS_1 { set; get; }
        public bool D1414_DO_PIO2_HO_Avaiable { set; get; }
        public bool D1415_DO_PIO2_ES { set; get; }

        /// <summary>
        /// Initialize function
        /// </summary>
        public void Init()
        {
            D100_DI_Reset_SW                        = false;
            D101_DI_EMG_Left_SW                     = false;
            D102_DI_EMG_Right_SW                    = false;
            D105_DI_By_Pass_SW                      = false;
            D106_DI_Light_Curtain_Sensing_On_1      = false;
            D107_DI_Light_Curtain_Sensing_On_2      = false;
            D108_DI_Door_Safety_On                  = false;
            D111_DI_Smog_Sensor_On                  = false;
            D112_DI_Panel_Inner_Temp_Alarm          = false;
            D113_DI_Main_Air_Alarm                  = false;
            D114_DI_Main_Vacuum_Air_Alarm           = false;
            D115_DI_Main_N2_Alarm                   = false;

            D200_DI_PIO1_Valid                      = false;
            D201_DI_PIO1_CS0                        = false;
            D202_DI_PIO1_CS1                        = false;
            D203_DI_PIO1_Am_AVBL                    = false;
            D204_DI_PIO1_TR_REQ                     = false;
            D205_DI_PIO1_Busy                       = false;
            D206_DI_PIO1_Compt                      = false;
            D207_DI_PIO1_Cont                       = false;
            D208_DI_PIO2_Valid                      = false;
            D209_DI_PIO2_CS0                        = false;
            D210_DI_PIO2_CS1                        = false;
            D211_DI_PIO2_Am_AVBL                    = false;
            D212_DI_PIO2_TR_REQ                     = false;
            D213_DI_PIO2_Busy                       = false;
            D214_DI_PIO2_Compt                      = false;
            D215_DI_PIO2_Cont                       = false;

            D300_DI_WBS1_Chamber_Wafer_Vacuum_OK    = false;
            D302_DI_MSC_Chamber_Wafer_In            = false;
            D303_DI_WBS1_Chamber_Wafer_In_b           = false;
            D304_DI_WBS2_Chamber_Wafer_Vacuum_OK    = false;
            D305_DI_WBS2_Chamber_Wafer_In           = false;
            D306_DI_IONIZER1_RUN_STATE              = false;
            D307_DI_IONIZER1_ALARM                  = false;
            D308_DI_IONIZER2_RUN_STATE              = false;
            D309_DI_IONIZER2_ALARM                  = false;
            D310_LoadPort_Left_N2_Out               = false;
            D311_LoadPort_Right_N2_Out              = false;

            D400_DI_CDA_Flow_Alarm                  = false;
            D401_DI_Vacuum_Flow_Alarm               = false;
            D402_DI_N2_Flow_Alarm                   = false;
            D403_DI_Door1_Open_SW                   = false;
            D404_DI_Door2_Open_SW                   = false;
            D405_DI_Door3_Open_SW                   = false;
            D409_DI_MLC_Chamber_Wafer_In            = false;
            D410_DI_MLC_Chamber_Cap_Up              = false;
            D411_DI_MLC_Chamber_Cap_Down            = false;

            D500_DI_Peltier_1_Fan_Alarm             = false;
            D501_DI_Peltier_2_Fan_Alarm             = false;
            D502_DI_Peltier_3_Fan_Alarm             = false;
            D503_DI_Peltier_4_Fan_Alarm             = false;
            D504_DI_Peltier_5_Fan_Alarm             = false;
            D505_DI_Peltier_6_Fan_Alarm             = false;
            D506_DI_Peltier_7_Fan_Alarm             = false;
            D507_DI_Peltier_8_Fan_Alarm             = false;
            D508_DI_Peltier_9_Fan_Alarm             = false;
            D509_DI_Peltier_10_Fan_Alarm            = false;
            D510_DI_Peltier_11_Fan_Alarm            = false;
            D511_DI_Peltier_12_Fan_Alarm            = false;

            D1100_DO_Main_Air_Sol_On                = false;
            D1101_DO_Main_Vacuum_Sol_On             = false;
            D1102_DO_Main_N2_Sol_On                 = false;
            D1104_DO_Door_Lock_Open                 = false;
            D1105_DO_Chamber_Fan_On                 = false;
            D1109_DO_Reset_SW_Lamp                  = false;
            D1110_DO_Tower_Lamp_Red                 = false;
            D1111_DO_Tower_Lamp_Yellow              = false;
            D1114_DO_Tower_Lamp_Green               = false;
            D1115_DO_Tower_Lamp_BLUE                = false;
            D1116_DO_Tower_Lamp_Buzzer              = false;

            D1200_DO_PIO1_Mode_Signal               = false;
            D1201_DO_PIO1_Select_Signal             = false;
            D1202_DO_PIO1_Go_Signal                 = false;
            D1203_DO_PIO2_Mode_Signal               = false;
            D1204_DO_PIO2_Select_Signal             = false;
            D1205_DO_PIO2_Go_Signal                 = false;
            D1206_DO_Peltier_1_MC_ON                = false;
            D1207_DO_Peltier_2_MC_ON                = false;

            D1301_DO_WBS1_Chamber_Wafer_Vacuum      = false;
            D1302_DO_WBS2_Chamber_Wafer_Vacuum      = false;
            D1303_DO_IONIZER_SOL_ON                = false;
            D1304_DO_IONIZER_POWER                  = false;
            D1305_DO_IONIZER1_REMOTE                = false;
            D1306_DO_IONIZER2_REMOTE                = false;

            D1400_DO_PIO1_L_REQ                     = false;
            D1401_DO_PIO1_U_REQ                     = false;
            D1402_DO_PIO1_VA                        = false;
            D1403_DO_PIO1_Ready                     = false;
            D1404_DO_PIO1_VS_0                      = false;
            D1405_DO_PIO1_VS_1                      = false;
            D1406_DO_PIO1_HO_Avaiable               = false;
            D1407_DO_PIO1_ES                        = false;
            D1408_DO_PIO2_L_REQ                     = false;
            D1409_DO_PIO2_U_REQ                     = false;
            D1410_DO_PIO2_VA                        = false;
            D1411_DO_PIO2_Ready                     = false;
            D1412_DO_PIO2_VS_0                      = false;
            D1413_DO_PIO2_VS_1                      = false;
            D1414_DO_PIO2_HO_Avaiable               = false;
            D1415_DO_PIO2_ES                        = false;
        }
    }

    /// <summary>
    /// Robot Stage const
    /// </summary>
    public enum ROBOT_STAGES_NAME : int
    {
        LOADPORT_LEFT,
        LOADPORT_RIGHT,
        MEASUREMENT_WBS1,
        MEASUREMENT_MSC,
        MEASUREMENT_WBS2,
        MEASUREMENT_MLC,
        MAX
    }

    /// <summary>
    /// Robot ARM const
    /// </summary>
    public enum ROBOT_ARM_ID : int
    {
        DOWN,
        UP,
        MAX
    }

    /// <summary>
    /// Robot ARM Speed
    /// </summary>
    public enum ROBOT_ARM_SPEED : int
    {
        HIGH = 1,
        MIDDLE,
        LOW,
        MAX
    }

    public enum ROBOT_STAGE_ID : int
    {
        NONE = 0,
        LOADPORT_LEFT,
        LOADPORT_RIGHT,
        MEASUREMENT_WBS1,
        MEASUREMENT_MSC,
        MEASUREMENT_WBS2,
        MEASUREMENT_MLC,
        STAGE_7,
        STAGE_8,
        STAGE_9,
        STAGE_10,
        STAGE_11,
        STAGE_12,
        STAGE_13,
        STAGE_14,
        STAGE_15,
        STAGE_16,
        STAGE_17,
        STAGE_18,
        STAGE_19,
        STAGE_20,
        STAGE_21,
        STAGE_22,
        STAGE_23,
        STAGE_24,
        STAGE_25,
        STAGE_26,
        STAGE_27,
        STAGE_28,
        STAGE_29,
        STAGE_30,
        STAGE_31,
        STAGE_32,
    }

    /// <summary>
    /// Measurement const
    /// </summary>
    public enum MEASUREMENT_ID : int
    {
        WBS1,
        MSC,
        WBS2,
        MLC,
        MAX
    }

    /// <summary>
    /// RobotArm stage
    /// </summary>
    public class RobotArmStage
    {
        public static string ST_WFRINCVYR = "1";
        public static string ST_BUFFER = "2";
        public static string ST_ALIGNER = "3";
        public static string ST_WFROUTCVYR = "4";
        public static string ST_LPM_13SLOT = "5";
        public static string ST_LPM_25SLOT = "6";
        public static string ST_MAPPING = "1";

        /// <summary>
        /// Buffer mapping max slot number
        /// </summary>
        public static int m_nBuffMapSlot = 10;
    }

    public class MeasureData
    {
        public int No;
        public string SaveTime;
        public double Mass;
        public double BalanceLC;
        public double Pressure;
        public double Temp;
        public double Humid;

        public MeasureData()
        {
            No = 0;
            SaveTime = string.Empty;
            Mass = 0.0;
            BalanceLC = 0.0;
            Pressure = 0.0;
            Temp = 0.0;
            Humid = 0.0;
        }
    }

	public class ProcessTime
    {
        public string LOADPORT_PIOAndClamp_StartTime;
        public string LOADPORT_PIOAndClamp_EndTime;
        public string LOADPORT_DockingAndLatch_StartTime;
        public string LOADPORT_DockingAndLatch_EndTime;
        public string LOADPORT_DoorOpenAndMapping_StartTime;
        public string LOADPORT_DoorOpenAndMapping_EndTime;
        public string ARM_LpmToRobot_Move_StartTime;
        public string ARM_LpmToRobot_Move_EndTime;
        public string ARM_RobotToWBS1_Move_StartTime;
        public string ARM_RobotToWBS1_Move_EndTime;
        public string WBS1_ProcessReady_StartTime;
        public string WBS1_ProcessReady_EndTime;
        public string WBS1_Process_StartTime;
        public string WBS1_Process_EndTime;
        public string ARM_WBS1ToRobot_Move_StartTime;
        public string ARM_WBS1ToRobot_Move_EndTime;
        public string ARM_RobotToWBS2_Move_StartTime;
        public string ARM_RobotToWBS2_Move_EndTime;
        public string WBS2_Process_StartTime;
        public string WBS2_Process_EndTime;
        public string ARM_WBS2ToRobot_Move_StartTime;
        public string ARM_WBS2ToRobot_Move_EndTime;
        public string ARM_RobotToMLC_Move_StartTime;
        public string ARM_RobotToMLC_Move_EndTime;
        public string MLC_CenteringClose_StartTime;
        public string MLC_CenteringClose_EndTime;
        public string MLC_CenteringOpen_StartTime;
        public string MLC_CenteringOpen_EndTime;
        public string MLC_CloseZ_StartTime;
        public string MLC_CloseZ_EndTime;
        public string MLC_Process_StartTime;
        public string MLC_Process_EndTime;
        public string MLC_Measure_StartTime;
        public string MLC_Measure_EndTime;
        public string MLC_OpenZ_StartTime;
        public string MLC_OpenZ_EndTime;
        public string ARM_MLCToRobot_Move_StartTime;
        public string ARM_MLCToRobot_Move_EndTime;
        public string ARM_RobotToLpm_Move_StartTime;
        public string ARM_RobotToLpm_Move_EndTime;

        public ProcessTime()
        {
            LOADPORT_PIOAndClamp_StartTime          = string.Empty;
            LOADPORT_PIOAndClamp_EndTime            = string.Empty;
            LOADPORT_DockingAndLatch_StartTime      = string.Empty;
            LOADPORT_DockingAndLatch_EndTime        = string.Empty;
            LOADPORT_DoorOpenAndMapping_StartTime   = string.Empty;
            LOADPORT_DoorOpenAndMapping_EndTime     = string.Empty;
            ARM_LpmToRobot_Move_StartTime           = string.Empty;
            ARM_LpmToRobot_Move_EndTime             = string.Empty;
            ARM_RobotToWBS1_Move_StartTime          = string.Empty;
            ARM_RobotToWBS1_Move_EndTime            = string.Empty;
            WBS1_ProcessReady_StartTime             = string.Empty;
            WBS1_ProcessReady_EndTime               = string.Empty;
            WBS1_Process_StartTime                  = string.Empty;
            WBS1_Process_EndTime                    = string.Empty;
            ARM_WBS1ToRobot_Move_StartTime          = string.Empty;
            ARM_WBS1ToRobot_Move_EndTime            = string.Empty;
            ARM_RobotToWBS2_Move_StartTime          = string.Empty;
            ARM_RobotToWBS2_Move_EndTime            = string.Empty;
            WBS2_Process_StartTime                  = string.Empty;
            WBS2_Process_EndTime                    = string.Empty;
            ARM_WBS2ToRobot_Move_StartTime          = string.Empty;
            ARM_WBS2ToRobot_Move_EndTime            = string.Empty;
            ARM_RobotToMLC_Move_StartTime           = string.Empty;
            ARM_RobotToMLC_Move_EndTime             = string.Empty;
            MLC_CenteringClose_StartTime            = string.Empty;
            MLC_CenteringClose_EndTime              = string.Empty;
            MLC_CenteringOpen_StartTime             = string.Empty;
            MLC_CenteringOpen_EndTime               = string.Empty;
            MLC_CloseZ_StartTime                    = string.Empty;
            MLC_CloseZ_EndTime                      = string.Empty;
            MLC_Process_StartTime                   = string.Empty;
            MLC_Process_EndTime                     = string.Empty;
            MLC_Measure_StartTime                   = string.Empty;
            MLC_Measure_EndTime                     = string.Empty;
            MLC_OpenZ_StartTime                     = string.Empty;
            MLC_OpenZ_EndTime                       = string.Empty;
            ARM_MLCToRobot_Move_StartTime           = string.Empty;
            ARM_MLCToRobot_Move_EndTime             = string.Empty;
            ARM_RobotToLpm_Move_StartTime           = string.Empty;
            ARM_RobotToLpm_Move_EndTime             = string.Empty;
        }
    }

    public class FoupInfo
    {
        public string MeasureRecipeName;
        public string N2RecipeName;
        public string FoupID;
        public string LotID;

        public MeasureRecipe MeasureRecipe;
        public N2Recipe N2Recipe;
        public bool WorkingStart;
        public int MeasureOK;    //0:미완료 1:완료 2:재측정 3:재측정NG

        public bool N2Purge;
        public bool _isCalProcessingCheck;

        public SLOT_STATUS[] Mapdata;
        public SLOT_STATUS[] RunMapdata;
        public WaferInfo[] WaferList;

        public FOUP_STATUS FoupStatus;

        public List<string> RunPJobID= new List<string>();

        public int RetryCount;

        //public string PIOAndClamp_StartTime;
        public string PIOAndClamp_EndTime;
        public string DockingAndLatch_StartTime;
        public string DockingAndLatch_EndTime;
        public string DoorOpenAndMapping_StartTime;
        public string DoorOpenAndMapping_EndTime;

        public CarrierInformation CarrierInfo;
        public List<ProcessJobInformation> PJobList;
        public ControlJobInformation CJobInfo;

        public FoupInfo()
        {
            MeasureRecipeName = string.Empty;
            N2RecipeName = string.Empty;
            FoupID = string.Empty;
            LotID = string.Empty;

            MeasureRecipe = new MeasureRecipe();
            N2Recipe = new N2Recipe();
            WorkingStart = false;
            MeasureOK = 0;

            N2Purge = false;
            _isCalProcessingCheck = false;

            Mapdata = new SLOT_STATUS[25];
            RunMapdata = new SLOT_STATUS[25];
            WaferList = new WaferInfo[25];

            FoupStatus = FOUP_STATUS.EMPTY;

            RetryCount = 0;

            //PIOAndClamp_StartTime = string.Empty;
            PIOAndClamp_EndTime = string.Empty;
            DockingAndLatch_StartTime = string.Empty;
            DockingAndLatch_EndTime = string.Empty;
            DoorOpenAndMapping_StartTime = string.Empty;
            DoorOpenAndMapping_EndTime = string.Empty;

            CarrierInfo = new CarrierInformation();
            PJobList = new List<ProcessJobInformation>();
            CJobInfo = new ControlJobInformation();
        }
    }

    public class CarrierInformation
    {
        public string LocationID;
        public CARRIER_ID_STATUS CarrierIDStatus;
        public CARRIER_ID_STATUS PrevCarrierIDStatus;
        public CARRIER_SLOTMAP_STATUS CarrierSlotMapStatus;
        public CARRIER_SLOTMAP_STATUS PrevCarrierSlotMapStatus;
        public CARRIER_ACCESSING_STATUS CarrierAccessingStatus;
        public CARRIER_ACCESSING_STATUS PrevCarrierAccessingStatus;
        public int CarrierVerifySucceed;
        public string SlotMap;
        public SlotInformation[] SlotInfo = new SlotInformation[25];
        public string Usage;
        public bool CarrierCancel;

        public CarrierInformation()
        {
            LocationID = string.Empty;
            CarrierIDStatus = CARRIER_ID_STATUS.ID_NOT_READ;
            PrevCarrierIDStatus = CARRIER_ID_STATUS.ID_NOT_READ;
            CarrierSlotMapStatus = CARRIER_SLOTMAP_STATUS.NOT_READ;
            PrevCarrierSlotMapStatus = CARRIER_SLOTMAP_STATUS.NOT_READ;
            CarrierAccessingStatus = CARRIER_ACCESSING_STATUS.CARRIER_ACCESSING_NOT_ACCESSED;
            PrevCarrierAccessingStatus = CARRIER_ACCESSING_STATUS.CARRIER_ACCESSING_NOT_ACCESSED;
            CarrierVerifySucceed = -1;
            SlotMap = string.Empty;
            for(int i = 0; i < 25; i++)
            {
                SlotInfo[i] = new SlotInformation(i);
            }
            Usage = string.Empty;
            CarrierCancel = false;
        }
    }

    public class SlotInformation
    {
        public int SlotNo;
        public int SlotType;
        public string LotID;
        public string SubstrateID;
        public SlotInformation(int i)
        {
            SlotNo = i + 1;
            SlotType = 0;
            LotID = string.Empty;
            SubstrateID = string.Empty;
        }
    }

    public class ProcessJobInformation
    {
        public string ID;
        public string InitiatingState;
        public int MeterialFormat;
        public int RcpMethod;
        public string RcpID;
        public bool AutoStart;
        public int MeterialOrder;
        public MeterialInformation MeterialInfo;
        public string RecipeParameter;
        public string pauseEvent;
        public ProcessJobInformation()
        {
            ID = string.Empty;
            InitiatingState = string.Empty;
            MeterialFormat = 0;
            RcpMethod = 0;
            RcpID = string.Empty;
            AutoStart = false;
            MeterialOrder = 0;
            MeterialInfo = new MeterialInformation();
            RecipeParameter = string.Empty;
            pauseEvent = string.Empty;
        }
    }

    public class MeterialInformation
    {
        public string CarrierID;
        public string SlotInfo;
        public List<int> RunSlotNo;
        public MeterialInformation()
        {
            CarrierID = string.Empty;
            SlotInfo = string.Empty;
            RunSlotNo = new List<int>();
        }
    }

    public class ControlJobInformation
    {
        public string ID;
        public string HOQState;
        public string DataCollectionPlan;
        public PROCESS_ORDER_MGMT PrcsOrderMgmt;
        public bool AutoStart;
        public string CarrierID;
        public string CurrentPRJob;
        public string MtrlOutByStatus;
        public string MtrlOutSpec;
        public string PauseEvent;
        public string[] ProcessJobID;
        public string[] ProcessJobCtrlRule;
        public string[] ProcessJobOutputRule;
        public string[] ProcessJobStatus;

        public ControlJobInformation()
        {
            ID = string.Empty;
            HOQState = string.Empty;
            DataCollectionPlan = string.Empty;
            PrcsOrderMgmt = PROCESS_ORDER_MGMT.ARRIVAL;
            AutoStart = false;
            CarrierID = string.Empty;
            CurrentPRJob = string.Empty;
            MtrlOutByStatus = string.Empty;
            MtrlOutSpec = string.Empty;
            PauseEvent = string.Empty;
            //ProcessJobID = string.Empty;
            //ProcessJobCtrlRule = string.Empty;
            //ProcessJobOutputRule = string.Empty;
            //ProcessJobStatus = string.Empty;
        }
    }

    public class WaferInfo
    {
        public string RecipeName;
        public string FoupID;
        public string LotID;
        public string WaferID;
        public string FoupInfo;
        public MeasureRecipe MeasureRecipe;
        public LOADPORT_ID LoadportId;
        public int SlotNum;
        public SLOT_STATUS WaferStatus;
        public WAFER_POS_INFO PosInfo;

        public bool WBS1_TimeOK;     //Measure1 Ok
        public bool WBS1_AlignOK;    //Align1 Ok
        public bool WBS2_TimeOK;     //Measure1 Ok

        public bool StartWafer;
        public bool LastWafer;

        public bool MSC_Wafer;

        public int AlignSeqNum;
        public int AlignRemainNum;

        public int WaferRetryCount;
        public int MeasureOK;       //0:미진행, 1:OK, 2:NG
        public MeasureData Data;

        public ProcessJobInformation PJobInfo;

		public ProcessTime Time;
        public WaferInfo()
        {
            RecipeName = string.Empty;
            FoupID = string.Empty;
            LotID = string.Empty;
            WaferID = string.Empty;
            FoupInfo = string.Empty;
            MeasureRecipe = new MeasureRecipe();
            LoadportId = LOADPORT_ID.NONE;
            SlotNum = 0;

            PosInfo = WAFER_POS_INFO.LOADPORT_LEFT;

            WBS1_TimeOK = false;
            WBS1_AlignOK = false;
            WBS2_TimeOK = false;

            StartWafer = false;
            LastWafer = false;

            MSC_Wafer = false;

            AlignSeqNum = 0;
            AlignRemainNum = 0;

            WaferRetryCount = 0;
            MeasureOK = 0;
            Data = new MeasureData();

            PJobInfo = new ProcessJobInformation();

            Time = new ProcessTime();        
        }
    }

    public enum WAFER_POS_INFO : int
    {
        LOADPORT_LEFT,
        LOADPORT_RIGHT,
        ARM_UP,
        ARM_DOWN,
        MEASUREMENT_WBS1,
        MEASUREMENT_MSC,
        MEASUREMENT_WBS2,
        MEASUREMENT_MLC,
        MAX
    }
}