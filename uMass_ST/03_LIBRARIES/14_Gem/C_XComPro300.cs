using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using System.IO;

using GEM_XGem300Pro;
using uMass_ST.Definitions;
using uMass_ST.Processes;
using uMass_ST.Forms;
using static uMass_ST.Utilities.Log;
using static uMass_ST.Definitions.RETURN_CODE;
using System.Linq;
using System.Xml;

namespace uMass_ST.Libraries
{
    #region ENUM
    public enum VID
    {
        Clock,
        ALCD,
        AlarmSet,
        ControlState,
        EventsEnabled,
        ProcessState,
        PreviousProcessState,
        AlarmsEnabled,
        SpoolCountActual,
        SpoolCountTotal,
        SpoolFullTime,
        MDLN,
        SOFTREV,
        SpoolStartTime,
        SpoolStatus,
        SpoolFull,
        AlarmID,
        ChangedECID,
        EventLimit,
        LimitVariable,
        OperatorCommand,
        PPChangeName,
        PPChangeStatus,
        PPError,
        TransitionType,
        PortID,
        PreviousControlState,
        CommState,
        PreviousCommState,
        PJ_EventName,
        PJ_PauseEvent,
        PJQueueMaxSpace,
        PRJobID,
        PRJobIDList,
        PRJobList,
        PRJobPreviousState,
        PRJobSpace,
        PRJobState,
        PRMtlNameList,
        PRMtlType,
        PRProcessStart,
        PRRecipeMethod,
        RecID,
        RecVariableList,
        AccessMode,
        AvailPartitionCapacity,
        BufferCapacityList,
        BufferPartitionInfo,
        CarrierAccessingStatus,
        CarrierID,
        CarrierIDStatus,
        CarrierLocationMatrix,
        CMS_EventName,
        LoadPortReservationState,
        LoadPortReservationStateList,
        LocationID,
        PartitionCapacity,
        PartitionID,
        PartitionType,
        PortAssociationState,
        PortAssociationStateList,
        PortStateInfo,
        PortStateInfoList,
        PortTransferState,
        PortTransferStateList,
        Reason,
        SlotMap,
        SlotMapStatus,
        UnAllocatedPartitionCapacity,
        AccessMode1,
        CarrierID1,
        LoadPortReservationState1,
        LocationID1,
        PortAssociationState1,
        PortID1,
        PortStateInfo1,
        PortTransferState1,
        AccessMode2,
        CarrierID2,
        LoadPortReservationState2,
        LocationID2,
        PortAssociationState2,
        PortID2,
        PortStateInfo2,
        PortTransferState2,
        BatchLocID,
        BatchLocState,
        BatchSubstIDMap,
        STS_EventName,
        SubstBatchLocID,
        SubstDestination,
        SubstHistory,
        SubstID,
        SubstIDStatus,
        SubstLocID,
        SubstLocState,
        SubstLocSubstID,
        SubstLotID,
        SubstMtrlStatus,
        SubstPosInBatch,
        SubstProcState,
        SubstSource,
        SubstState,
        SubstSubstLocID,
        SubstType,
        SubstUsage,
        AcquiredID,
        AcquiredIDList,
        SubstIDList,
        SubstIDStatusList,
        SubstLotIDList,
        SubstMtrlStatusList,
        SubstSourceList,
        SubstDestinationList,
        SubstTypeList,
        SubstUsageList,
        SubstStateList,
        SubstProcStateList,
        SubstHistoryList,
        SubsBatchLocIDList,
        SubstPosInBatchList,
        SubstSubstLocIDList,
        SubstLocID1,
        SubstLocState1,
        SubstLocSubstID1,
        SubstLocID2,
        SubstLocState2,
        SubstLocSubstID2,
        SubstLocID3,
        SubstLocState3,
        SubstLocSubstID3,
        SubstLocID4,
        SubstLocState4,
        SubstLocSubstID4,
        SubstLocID5,
        SubstLocState5,
        SubstLocSubstID5,
        SubstLocID6,
        SubstLocState6,
        SubstLocSubstID6,
        CarrierInputSpec,
        CJ_EventName,
        CJPauseEvent,
        CtrlJobID,
        CtrlJobState,
        CurrentPRJob,
        DataCollectionPlan,
        MtrlOutByStatus,
        MtrlOutSpec,
        PRJobStatusList,
        ProcessingCtrlSpec,
        ProcessOrderMgmt,
        QueueAvailableSpace,
        QueuedCJobs,
        StartMethod,
        PP_ID,
        PP_BODY,
        PP_Change_Status,
        PP_Change_Name,
        Foup_ID,
        Foup_Status,
        Port_ID,
        Port_Status,
        Lot_ID,
        Lot_Status,
        Lot_PP_ID,
        Lot_Type,
        Lot_Wafer_Qty,
        Lot_TPWC,
        Lot_Data,
        Lot_Process_Time,
        Slot_Number,
        Slot_Map_Data,
        Wafer_ID,
        Wafer_Status,
        Wafer_Data,
        Data_WaferMass,
        Data_WaferWeight,
        Data_Temperature,
        Data_TempTrend,
        Data_Pressure,
        Data_Humidity,
        Module_ID,
        Module_Status,
        Foup_Insert_Mode,
        Check_Data_WaferMass,
        Check_Data_Temperature,
        Check_Data_Pressure,
        Check_Data_Humidity,

        WBS1_Peltier_Current_1,
        WBS1_Peltier_Current_2,
        WBS1_Peltier_Current_3,
        WBS1_Peltier_Current_4,
        WBS1_Peltier_Temperature_1,
        WBS1_Peltier_Temperature_2,
        WBS1_Peltier_Temperature_3,
        WBS1_Peltier_Temperature_4,
        MLC_Loadcell_Value,
        MLC_Pressure_Value,
        MLC_Temperature_Value,
        MLC_Humidity_Value,
        FFU_Fan1_RPM,
        FFU_Fan1_Pressure,
        FFU_Fan2_RPM,
        FFU_Fan2_Pressure,
        Main_PC_CPU_Temperature,
        Main_PC_Memory,
        Main_PC_C_Drive_Volume,
        Main_PC_D_Drive_Volume,

        MLC_Centering_X1_Motor_Position_Value,
        MLC_Centering_X2_Motor_Position_Value,
        MLC_Cap_OpenClose_Motor_Position_Value,
        Left_Foup_ID,
        Left_Foup_Lot_ID,
        Left_Foup_Recipe_Name,
        Right_Foup_ID,
        Right_Foup_Lot_ID,
        Right_Foup_Recipe_Name,
        Measurement_Loadcell_Value,
        Measurement_Pressure_Value,
        Measurement_Temperature_Value,
        Measurement_Humidity_Value,
        Measurement_Wafer_ID,
        Robot_Arm_Up_Wafer_ID,
        Robot_Arm_Down_Wafer_ID,
        WBS1_Wafer_ID,
        MSC_Wafer_ID,
        WBS2_Wafer_ID,
        MLC_Wafer_ID,
        WBS1_Average_Temperature,
        MLC_Average_Pressure_Value,
        MLC_Average_Temperature_Value,
        MLC_Average_Humidity_Value,
        MES_MLC_LOT,
        MES_MLC_RECIPE,
        MES_MLC_SLOT,

        LpmLeftLoadingTime,
        LpmLeftUnLoadingTime,
        LpmRightLoadingTime,
        LpmRightUnLoadingTime,
        ArmLpmLeftGetTime,
        ArmLpmLeftPutTime,
        ArmLpmRightGetTime,
        ArmLpmRigntPutTime,
        ArmWbs1GetTime,
        ArmWbs1PutTime,
        ArmMscGetTime,
        ArmMscPutTime,
        ArmWbs2GetTime,
        ArmWbs2PutTime,
        ArmMlcGetTime,
        ArmMlcPutTime,
        Wbs1ProcessTime,
        Wbs2ProcessTime,
        MlcProcessTime,
        MlcCalibrationTime,
        MlcZeroSetTime,
        MlcGetBalanceTime,

        //추가
        ActionList,

        LpmToRobot_MoveStartTime,
        LpmToRobot_MoveFinishTime,
        RobotToWBS1_MoveStartTime,
        RobotToWBS1_MoveFinishTime,
        WBS1ToRobot_MoveStartTime,
        WBS1ToRobot_MoveFinishTime,
        RobotToWBS2_MoveStartTime,
        RobotToWBS2_MoveFinishTime,
        WBS2ToRobot_MoveStartTime,
        WBS2ToRobot_MoveFinishTime,
        RobotToMLC_MoveStartTime,
        RobotToMLC_MoveFinishTime,
        MLCToRobot_MoveStartTime,
        MLCToRobot_MoveFinishTime,
        RobotToLpm_MoveStartTime,
        RobotToLpm_MoveFinishTime,
        WBS1_ProcessStartTime,
        WBS1_ProcessFinishTime,
        WBS2_ProcessStartTime,
        WBS2_ProcessFinishTime,
        MLC_ProcessStartTime,
        MLC_ProcessFinishTime,

        WBS1_Revise_X_Value,
        WBS1_Revise_Y_Value,
        MLC_Revise_X_Value,
        MLC_Revise_Y_Value,

        O2_Sensor,
        LpmFrontN2Left_Value,
        LpmRearN2Left_Value,
        LpmFrontN2Right_Value,
        LpmRearN2Right_Value,
        LpmN2PurgePressureLeft,
        LpmN2PurgePressureRight,
        LpmN2ExhaustPressureLeft,
        LpmN2ExhaustPressureRight,

        DI_Reset_SW,
        DI_EMG_Left_SW,
        DI_EMG_Right_SW,
        DI_By_Pass_SW,
        DI_Light_Curtain_Sensing_On_1,
        DI_Light_Curtain_Sensing_On_2,
        DI_Door_Safety_On,
        DI_Smog_Sensor_On,
        DI_Panel_Inner_Temp_Alarm,
        DI_Main_Air_Alarm,
        DI_Main_Vacuum_Air_Alarm,
        DI_Main_N2_Alarm,
        DI_PIO1_Valid,
        DI_PIO1_CS0,
        DI_PIO1_CS1,
        DI_PIO1_Am_AVBL,
        DI_PIO1_TR_REQ,
        DI_PIO1_Busy,
        DI_PIO1_Compt,
        DI_PIO1_Cont,
        DI_PIO2_Valid,
        DI_PIO2_CS0,
        DI_PIO2_CS1,
        DI_PIO2_Am_AVBL,
        DI_PIO2_TR_REQ,
        DI_PIO2_Busy,
        DI_PIO2_Compt,
        DI_PIO2_Cont,
        DI_WBS1_Chamber_Wafer_Vacuum_OK,
        DI_MSC_Chamber_Wafer_In,
        DI_WBS1_Chamber_Wafer_In,
        DI_WBS2_Chamber_Wafer_Vacuum_OK,
        DI_WBS2_Chamber_Wafer_In,
        DI_Ionizer1_Run_Stop_State,
        DI_Ionizer1_Alarm,
        DI_Ionizer2_Run_Stop_State,
        DI_Ionizer2_Alarm,
        DI_LoadPort_Left_N2_Out,
        DI_LoadPort_Right_N2_Out,
        DI_CDA_Flow_Alarm,
        DI_Vacuum_Flow_Alarm,
        DI_N2_Flow_Alarm,
        DI_Door1_Open_SW,
        DI_Door2_Open_SW,
        DI_Door3_Open_SW,
        DI_MLC_Chamber_Wafer_In,
        DI_MLC_Chamber_Cap_Up,
        DI_MLC_Chamber_Cap_Down,
        DI_Peltier_1_Fan_Alarm,
        DI_Peltier_2_Fan_Alarm,
        DI_Peltier_3_Fan_Alarm,
        DI_Peltier_4_Fan_Alarm,
        DI_Peltier_5_Fan_Alarm,
        DI_Peltier_6_Fan_Alarm,
        DI_Peltier_7_Fan_Alarm,
        DI_Peltier_8_Fan_Alarm,
        DI_Peltier_9_Fan_Alarm,
        DI_Peltier_10_Fan_Alarm,
        DI_Peltier_11_Fan_Alarm,
        DI_Peltier_12_Fan_Alarm,
        DO_Main_N2_Sol_On,
        DO_Door_Lock_Open,
        DO_Chamber_Fan_On,
        DO_Reset_SW_Lamp,
        DO_Tower_Lamp_Red,
        DO_Tower_Lamp_Green,
        DO_Tower_Lamp_Blue,
        DO_Tower_Lamp_Yellow,
        DO_Tower_Lamp_Buzzer,
        DO_PIO1_Mode_Signal,
        DO_PIO1_Select_Signal,
        DO_PIO1_Go_Signal,
        DO_PIO2_Mode_Signal,
        DO_PIO2_Select_Signal,
        DO_PIO2_Go_Signal,
        DO_Peltier_1_MC_ON,
        DO_Peltier_2_MC_ON,
        DO_WBS1_Chamber_Wafer_Vacuum,
        DO_WBS2_Chamber_Wafer_Vacuum,
        DO_Ionizer_On_Off_Sol,
        DO_Ionizer_Power,
        DO_Ionizer1_Remote,
        DO_Ionizer2_Remote,
        DO_PIO1_L_REQ,
        DO_PIO1_U_REQ,
        DO_PIO1_VA,
        DO_PIO1_Ready,
        DO_PIO1_VS_0,
        DO_PIO1_VS_1,
        DO_PIO1_HO_Avaiable,
        DO_PIO1_ES,
        DO_PIO2_L_REQ,
        DO_PIO2_U_REQ,
        DO_PIO2_VA,
        DO_PIO2_Ready,
        DO_PIO2_VS_0,
        DO_PIO2_VS_1,
        DO_PIO2_HO_Avaiable,
        DO_PIO2_ES,
        Num,
    }
    public enum CEID
    {
        Offline,
        Local,
        Remote,
        OperatorCommand,
        EquipmentConstantChanged,
        ProcessProgramChanged,
        ProcessRecipeSeleted,
        MaterialReceived,
        MaterialRemoved,
        SpoolActivated,
        SpoolDeactivated,
        SpoolTransmitFailure,
        MessageRecognition,
        PJ_NoStateToQueued,
        PJ_QueuedToSettingUp,
        PJ_SettingUpToWaitingForStart,
        PJ_SettingUpToProcessing,
        PJ_WaitingForStartToProcessing,
        PJ_ProcessingToProcessComplete,
        PJ_ProcessCompleteToComplete,
        PJ_AbortedToComplete,
        PJ_StoppedToComplete,
        PJ_AnyPostActiveToComplete,
        PJ_ExecutingToPausing,
        PJ_PausingToPaused,
        PJ_PauseToExecuting,
        PJ_ExecutingToStopping,
        PJ_PauseToStopping,
        PJ_ExecutingToAborting,
        PJ_StoppingToAborting,
        PJ_PauseToAborting,
        PJ_AbortingToAborted,
        PJ_StoppingToStopped,
        PJ_QueuedToNoState,
        Carrier_NoStateToIDNotRead,
        Carrier_NoStateToWaitingForHost,
        Carrier_NoStateToIDVerificationOK,
        Carrier_NoStateToIDVerificationFail,
        Carrier_IDNotReadToIdVerificationOK,
        Carrier_WaitingForHostToIDVerificationOK,
        Carrier_WaitingForHostToIDVerificationFail,
        Carrier_IDNotReadToWaitingForHost,
        Carrier_IDNotReadToIDVerificationOK_IDReaderNotInService,
        Carrier_IDNotReadToWaitingForHost_IDReaderNotInService,
        Carrier_SlotMapNotReadToSlotMapVerificationOK,
        Carrier_SlotMapNotReadToWaitingForHost,
        Carrier_WaitingForHostToSlotMapVerificationOK,
        Carrier_WaitingForHostToSlotMapVerificationFail,
        Carrier_NotAccessedToInAccess,
        Carrier_InAccessToCarrierComplete,
        Carrier_InAccessToCarrierStopped,
        Carrier_IDReadFailed,
        Carrier_IDDeleted,
        Carrier_IDUnknown,
        Carrier_LocationChanged,
        Carrier_BufferCapacityChanged,
        LoadPort_NoStateToOutOfService,
        LoadPort_NoStateToInService,
        LoadPort_NoStateToNotReserved,
        LoadPort_OutOfServiceToInService,
        LoadPort_InServiceToOutOfService,
        LoadPort_InServiceToTransferReady,
        LoadPort_InServiceToTransferBlocked,
        LoadPort_TransferReadyToReadyToLoad,
        LoadPort_TransferReadyToReadyToUnload,
        LoadPort_ReadyToLoadToTransferBlocked,
        LoadPort_ReadyToUnloadToTransferBlocked,
        LoadPort_TransferBlockedToReadyToLoad,
        LoadPort_TransferBlockedToReadyToUnload,
        LoadPort_TransferBlockedToTransferReady,
        LoadPort_NoStateToManual,
        LoadPort_NoStateToAuto,
        LoadPort_ManualToAuto,
        LoadPort_AutoToManual,
        LoadPortCarrier_NotAssociatedToAssociated,
        LoadPortCarrier_AssociatedToNotAssociated,
        LoadPortCarrier_AssociatedToAssociated,
        LoadPort_NotReservedToReserved,
        LoadPort_ReservedToNotReserved,
        STS_Transport_NoStateToAtSource,
        STS_Transport_AtSourceToAtWork,
        STS_Transport_AtWorkToAtSource,
        STS_Transport_AtWorkToAtWork,
        STS_Transport_AtWorkToAtDestination,
        STS_Transport_AtDestinationToAtWork,
        STS_Transport_AtDestinationToNoState,
        STS_Transport_AtDestinationToAtSource,
        STS_AnySubstrateStateToNoState,
        STS_Processing_NoStateToNeedProcessing,
        STS_Processing_NeedProcessingToInProcess,
        STS_Processing_InProcessToProcessed,
        STS_Processing_InProcessToRejected,
        STS_Processing_InProcessToStopped,
        STS_Processing_InProcessToAborted,
        STS_Processing_InProcessToLost,
        STS_Processing_InProcessToSkipped,
        STS_Processing_InProcessToProcessingComplete,
        STS_Processing_InProcessToNeedProcessing,
        STS_Processing_NeedProcessingToProcessed,
        STS_Processing_NeedProcessingToRejected,
        STS_Processing_NeedProcessingToStopped,
        STS_Processing_NeedProcessingToAborted,
        STS_Processing_NeedProcessingToLost,
        STS_Processing_NeedProcessingToSkipped,
        STS_Processing_NeedProcessingToProcessingComplete,
        STS_Reading_NotConfirmedToConfirmed,
        STS_Reading_NotConfirmedToWaitingForHost_ReadFailed,
        STS_Reading_NotConfirmedToWaitingForHost,
        STS_Reading_WaitingForHostToConfirmed,
        STS_Reading_WaitingForHostToConfirmationFailed,
        STS_SubstLoc_Occupied,
        STS_SubstLoc_UnOccupied,
        STS_BatchLoc_Occupied,
        STS_BatchLoc_UnOccupied,
        CJ_NoStateToQueued,
        CJ_QueuedToNoState,
        CJ_QueuedToSelected,
        CJ_SelectedToQueued,
        CJ_SelectedToExecuting,
        CJ_SelectedToWaitingForStart,
        CJ_WaitingForStartToExecuting,
        CJ_ExecutingToPaused,
        CJ_PausedToExecuting,
        CJ_ExecutingToCompleted,
        CJ_ActiveToStopped,
        CJ_ActiveToAborted,
        CJ_CompletedToNoState,
        AlarmSet,
        AlarmClear,
        EventLimit,
        CONTROL_STATE_CHANGED_Off_Line,
        CONTROL_STATE_CHANGED_Local,
        CONTROL_STATE_CHANGED_Remote,
        EQUIPMENT_PROCESS_STATE_CHANGED_INIT_TO_IDLE,
        EQUIPMENT_PROCESS_STATE_CHANGED_IDLE_TO_RUN,
        EQUIPMENT_PROCESS_STATE_CHANGED_RUN_TO_IDLE,
        FOUP_READY_TO_LOAD,
        FOUP_ARRIVED,
        FOUP_READY_TO_UNLOAD,
        FOUP_REMOVED,
        FOUP_ID_READ,
        FOUP_ID_READ_FAILED,
        FOUP_ID_VERIFIED,
        FOUP_SLOTMAP_READ,
        FOUP_SLOTMAP_READ_FAILED,
        FOUP_DATA_COLLECT,
        PROCESSING_SETUP,
        PROCESSING_START,
        PROCESSING_END,
        PROCESSING_ABORT,
        PROCESSING_PAUSE,
        PROCESSING_RESUME,
        PROCESSING_STOP,
        PROCESSING_CANCEL,
        WAFER_PROCESS_START,
        WAFER_PROCESS_END,
        WAFER_DATA_COLLECT,
        CHECK_WAFER_DATA_COLLECT,
        WAFER_PROCESS_PART_TIME,
        WAFER_IN_TO_FOUP,
        WAFER_OUT_OF_FOUP,
        MODULE_WAFER_RECEIVED,
        MODULE_WAFER_PROCESS_START,
        MODULE_WAFER_PROCESS_END,
        MODULE_WAFER_REMOVED,
        PPID_CHANGE,
        PPID_SELECT,
        PPBODY_DOWNLOAD,
        PPBODY_UPLOAD,
        WBS1_REVISE_VALUE,
        MLC_REVISE_VALUE,
        Num,
    }

    public enum MODULE_STATE
    {
        EMPTY = 1,
        START,
        END,
        NG,
        RECEIVED,
        REMOVE,
    }
    public enum FOUP_STATUS
    {
        READ = 1,
        VERIFIED,
        READING_FAIL,
    }
    public enum WAFER_STATUS
    {
        NONE = 1,
        START,
        END,
        NG,
        READ,
    }
    public enum LOT_STATUS
    {
        SETUP = 1,
        READY_TO_PROCESSING,
        PROCESSING_START,
        PROCESSING_COMPLETED,
        STOPPED,
        ABORTED,
        CANCELED,
    }
    public enum LOT_TYPE
    {
        WORK_ORDER = 1,
        REWORK,
        SAMPLE,
    }
    public enum PP_CHANGE_STATUS
    {
        CREATE = 1,
        EDIT,
        DELETE,
    }

    public enum PORT_STATE
    {
        PORT_OUT_OF_SERVICE = 0,
        PORT_TRANSFER_BLOCKED,
        PORT_READY_TO_LOAD,
        PORT_READY_TO_UNLOAD,
        PORT_ARRIVED,
        PORT_REMOVE,
    }

    public enum CONNECTION_MODE
    {
        NONE = -1,
        OFFLINE_EQP = 1,
        OFFLINE_ATTEMPT,
        OFFLINE_HOST,
        ONLINE,
        REMOTE,
    }

    public enum ALARM_INDEX
    {
        ALARM_CLEAR = 0,
        ALARM_SET,
    }
    public enum PP_DELETE
    {
        PPDEL_ACCEPTED = 0,
        PPDEL_ERR_PERMISSION,
        PPDEL_ERR_LENGTH,
        PPDEL_ERR_OVERFLOW,
        PPDEL_ERR_PPID_NOTFOUND,
        PPDEL_ERR_MODE_UNSUPPORTED,
        PPDEL_ERR_SIGNAL_TIMEOVE,
        PPDEL_ERR_OTHER,
    }
    public enum PP_LOADINQUIRE
    {
        PPLDINQ_ACCEPTED = 0,
        PPLDINQ_ERR_ALREADY_HAVE,
        PPLDINQ_ERR_NO_SPACE,
        PPLDINQ_ERR_INVALID_PPID,
        PPLDINQ_ERR_BUSY,
        PPLDINQ_ERR_NOT_ACCEPT,
        PPLDINQ_ERR_OTHER,
    }
    public enum PP_FORMAT
    {
        PPFMT_ACCEPTED = 0,
        PPFMT_ERR_PERMISSION,
        PPFMT_ERR_LENGTH,
        PPFMT_ERR_OVERFLOW,
        PPFMT_ERR_PPID_NOTFOUND,
        PPFMT_ERR_MODE_UNSUPPORTED,
        PPFMT_ERR_SIGNAL_TIMEOVE,
        PPFMT_ERR_OTHER,
    }
    public enum PROCESSING_STATE
    {
        None = -1,
        SYSTEMPOWERUP = 1,
        EMPTY,
        IDLE,
        STANDBY,
        PROCESSING,
        HOLDPROCESSING
    };
    public enum PR_JOBSTATE
    {
        PJ_NOSTATE = -1,
        PJ_JOBQUEUED = 0,
        PJ_SETTINGUP,
        PJ_WAINTINGFORSTART,
        PJ_PROCESSING,
        PJ_PROCESSCOMPLETE,
        PJ_RESERVED,
        PJ_PAUSING,
        PJ_PAUSED,
        PJ_STOPPING,
        PJ_ABORTING,
        PJ_STOPPED,
        PJ_ABORTED,
        PJ_JOBCANCELED,
        PJ_JOBACTIVE,
        PJ_NOTPAUSED,
        PJ_NOTSTOPPING,
        PJ_NOTABROTING,
        PJ_JOBCOMPLETE,
    };
    public enum XGEM_EVENT_RESULT
    {
        NONE = -1,
        ACK = 0,
        NCK = 1,
        WAIT = 2,
    }
    #endregion ENUM
    //--------------------------------------------------------------------------
    public class C_SecsGemMsgBase
    {
        public List<string> m_Time = new List<string>();
        public List<string> m_Msg = new List<string>();
        //--------------------------------------------------------------------------
        public int m_iList = 0;
        //--------------------------------------------------------------------------
        public C_SecsGemMsgBase(int iList = 2)
        {
            m_iList = iList;
        }
        //--------------------------------------------------------------------------
        public void ClearList()
        {
            m_Time.Clear();
            m_Msg.Clear();
        }
        //--------------------------------------------------------------------------
        public void RemoveData(int iIndex)
        {
            if (m_Time.Count <= iIndex) return;
            if (m_Msg.Count <= iIndex) return;
            m_Time.RemoveAt(iIndex);
            m_Msg.RemoveAt(iIndex);
        }
        //--------------------------------------------------------------------------
        public void AddMsg(string MSG)
        {
            if (m_Msg.Count >= m_iList && m_Msg.Count > 0) RemoveData(0);
            int Year = DateTime.Now.Year;
            int Month = DateTime.Now.Month;
            int Day = DateTime.Now.Day;
            int HH = DateTime.Now.Hour;
            int MM = DateTime.Now.Minute;
            int SS = DateTime.Now.Second;

            string DT = string.Format("{0:00}-{1:00}-{2:00} {3:00}:{4:00}:{5:00}", Year, Month, Day, HH, MM, SS);
            m_Time.Add(DT);
            m_Msg.Add(MSG);
        }
        //--------------------------------------------------------------------------
    }
    //--------------------------------------------------------------------------
    public class C_VIDInfo
    {
        //--------------------------------------------------------------------------
        private string p_Name;
        public string Name { get { return p_Name; } }
        //--------------------------------------------------------------------------
        private int p_Id;
        public int ID
        {
            get { return p_Id; }
        }
        //--------------------------------------------------------------------------
        private string p_Value;
        public string VALUE { get { return p_Value; } }
        //--------------------------------------------------------------------------
        public C_VIDInfo(string Name)
        {
            p_Name = Name;
            Clear();
        }
        //--------------------------------------------------------------------------
        public void SetID(int ID)
        {
            p_Id = ID;
        }
        //--------------------------------------------------------------------------
        public void Clear()
        {
            p_Value = "";
        }
        //--------------------------------------------------------------------------
        public void SetValue(string Data)
        {
            p_Value = Data;
        }
        //--------------------------------------------------------------------------
    }
    //--------------------------------------------------------------------------
    public class C_CEIDInfo
    {
        //--------------------------------------------------------------------------
        public delegate bool EventHandlerSendMessage(int ID);
        public event EventHandlerSendMessage OnSendMessage;
        //--------------------------------------------------------------------------
        private string p_Name;
        public string Name { get { return p_Name; } }
        //--------------------------------------------------------------------------
        private int p_Id;
        public int ID { get { return p_Id; } }
        //--------------------------------------------------------------------------
        private List<C_VIDInfo> p_VID = new List<C_VIDInfo>();
        //--------------------------------------------------------------------------
        private bool p_SendMessage;
        public bool SendMessage { get { return p_SendMessage; } }
        //--------------------------------------------------------------------------
        private XGEM_EVENT_RESULT p_Result;
        public XGEM_EVENT_RESULT Result { get { return p_Result; } }
        //--------------------------------------------------------------------------
        public C_CEIDInfo(string Name)
        {
            p_Name = Name;
            Clear();
        }
        //--------------------------------------------------------------------------
        public void Clear()
        {
            p_Id = 0;
            p_VID.Clear();
            p_SendMessage = false;
            p_Result = XGEM_EVENT_RESULT.NONE;
        }
        //--------------------------------------------------------------------------
        public void SetID(int id)
        {
            p_Id = id;
        }
        //--------------------------------------------------------------------------
        public void SetSendMessage(bool Send)
        {
            p_SendMessage = Send;
        }
        //--------------------------------------------------------------------------
        public void AddVID(C_VIDInfo VIDInfo)
        {
            C_VIDInfo Temp = new C_VIDInfo(VIDInfo.Name);
            Temp.SetID(VIDInfo.ID);
            p_VID.Add(Temp);
        }
        //--------------------------------------------------------------------------
        public C_VIDInfo GetVID(int id)
        {
            if (id >= p_VID.Count) return null;
            return p_VID[id];
        }
        //--------------------------------------------------------------------------
        public void SetVIDValue(int index, /*VID id,*/ string value)
        {
            if (index >= p_VID.Count) return;
            p_VID[index].SetValue(value);
        }
        //--------------------------------------------------------------------------
        public int GetVIDCount()
        {
            return p_VID.Count;
        }
        //--------------------------------------------------------------------------
        public XGEM_EVENT_RESULT GetResult()
        {
            return p_Result;
        }
        //--------------------------------------------------------------------------
        public bool Send()
        {
            if (OnSendMessage == null) return false;
            if (p_SendMessage == true) return false;
            p_SendMessage = true;

            if (!OnSendMessage(p_Id)) return false;

            p_SendMessage = false;
            return true;
        }
        //--------------------------------------------------------------------------
    }
    //--------------------------------------------------------------------------
    public class C_XComPro300
    {
        //--------------------------------------------------------------------------
        private C_CEIDInfo[] p_CEID = new C_CEIDInfo[(int)CEID.Num];
        private C_VIDInfo[] p_VID = new C_VIDInfo[(int)VID.Num];
        //--------------------------------------------------------------------------
        private List<CEID> p_SendList = new List<CEID>();
        //--------------------------------------------------------------------------
        private CONNECTION_MODE p_CONNECTION = CONNECTION_MODE.OFFLINE_EQP;
        public CONNECTION_MODE CONNECTION { get { return p_CONNECTION; } }
        public bool GemStart = false;
        //--------------------------------------------------------------------------
        private XGem300ProNet m_XGem = null;
        PROCESSING_STATE m_ProcessingState;
        //--------------------------------------------------------------------------
        private Timer p_Timer = new Timer();

        public GemStatus Status = new GemStatus();
        public SEQTrace m_stTrace;
        ProcessMain _procMain;
        //--------------------------------------------------------------------------
        public C_XComPro300(ProcessMain procMain)
        {
            _procMain = procMain;
            //VID 우선 생성 필수 
            CreateVID();
            CreateCEID();

            this.m_stTrace = new SEQTrace("XComPro300", "\\XComPro300", true);
            this.m_XGem = new XGem300ProNet();

            #region Link Message
            // Link XGemEventHandler...
            this.m_XGem.OnSECSMessageReceived += new OnSECSMessageReceived(OnSECSMessageReceived);
            this.m_XGem.OnGEMCommStateChanged += new OnGEMCommStateChanged(OnGEMCommStateChanged);
            this.m_XGem.OnGEMControlStateChanged += new OnGEMControlStateChanged(OnGEMControlStateChanged);
            this.m_XGem.OnGEMReqChangeECV += new OnGEMReqChangeECV(OnGEMReqChangeECV);
            this.m_XGem.OnGEMECVChanged += new OnGEMECVChanged(OnGEMECVChanged);
            this.m_XGem.OnGEMReqGetDateTime += new OnGEMReqGetDateTime(OnGEMReqGetDateTime);
            this.m_XGem.OnGEMRspGetDateTime += new OnGEMRspGetDateTime(OnGEMRspGetDateTime);
            this.m_XGem.OnGEMReqDateTime += new OnGEMReqDateTime(OnGEMReqDateTime);
            this.m_XGem.OnGEMErrorEvent += new OnGEMErrorEvent(m_XGem_OnGEMErrorEvent);
            this.m_XGem.OnGEMReqRemoteCommand += new OnGEMReqRemoteCommand(m_XGem_OnGEMReqRemoteCommand);
            this.m_XGem.OnGEMReqPPLoadInquire += new OnGEMReqPPLoadInquire(OnGEMReqPPLoadInquire);
            this.m_XGem.OnGEMRspPPLoadInquire += new OnGEMRspPPLoadInquire(OnGEMRspPPLoadInquire);
            this.m_XGem.OnGEMReqPPSend += new OnGEMReqPPSend(OnGEMReqPPSend);
            this.m_XGem.OnGEMRspPPSend += new OnGEMRspPPSend(OnGEMRspPPSend);
            this.m_XGem.OnGEMReqPP += new OnGEMReqPP(OnGEMReqPP);
            this.m_XGem.OnGEMRspPP += new OnGEMRspPP(m_XGem_OnGEMRspPP);

            this.m_XGem.OnGEMReqPPDelete += new OnGEMReqPPDelete(OnGEMReqPPDelete);
            this.m_XGem.OnGEMReqPPList += new OnGEMReqPPList(OnGEMReqPPList);
            this.m_XGem.OnGEMReqPPFmtSend += new OnGEMReqPPFmtSend(OnGEMReqPPFmtSend);
            this.m_XGem.OnGEMRspPPFmtSend += new OnGEMRspPPFmtSend(OnGEMRspPPFmtSend);
            this.m_XGem.OnGEMReqPPFmt += new OnGEMReqPPFmt(OnGEMReqPPFmt);
            this.m_XGem.OnGEMRspPPFmt += new OnGEMRspPPFmt(OnGEMRspPPFmt);
            this.m_XGem.OnGEMRspPPFmtVerification += new OnGEMRspPPFmtVerification(OnGEMRspPPFmtVerification);
            this.m_XGem.OnGEMTerminalMessage += new OnGEMTerminalMessage(OnGEMTerminalMessage);
            this.m_XGem.OnGEMTerminalMultiMessage += new OnGEMTerminalMultiMessage(OnGEMTerminalMultiMessage);
            this.m_XGem.OnGEMSpoolStateChanged += new OnGEMSpoolStateChanged(OnGEMSpoolStateChanged);
            this.m_XGem.OnXGEMStateEvent += new OnXGEMStateEvent(OnXGEMStateEvent);
            this.m_XGem.OnGEMRspAllECInfo += new OnGEMRspAllECInfo(OnGEMRspAllECInfo);

            this.m_XGem.OnGEMReqOffline += new OnGEMReqOffline(m_XGem_OnGEMReqOffline);
            this.m_XGem.OnGEMReqOnline += new OnGEMReqOnline(m_XGem_OnGEMReqOnline);
            this.m_XGem.OnGEMSecondaryMsgReceived += new OnGEMSecondaryMsgReceived(m_XGem_OnGEMSecondaryMsgReceived);
            this.m_XGem.OnGEMRspPPSendEx += new OnGEMRspPPSendEx(m_XGem_OnGEMRspPPSendEx);
            this.m_XGem.OnGEMRspPPEx += new OnGEMRspPPEx(m_XGem_OnGEMRspPPEx);

            this.m_XGem.OnGEMRspLoopback += new OnGEMRspLoopback(m_XGem_OnGEMRspLoopback);
            this.m_XGem.OnGEMReqPPSendEx += new OnGEMReqPPSendEx(m_XGem_OnGEMReqPPSendEx);
            this.m_XGem.OnGEMReqPPEx += new OnGEMReqPPEx(m_XGem_OnGEMReqPPEx);
            this.m_XGem.OnGEMReqDateTime += new GEM_XGem300Pro.OnGEMReqDateTime(m_XGem_OnGEMReqDateTime);

            //CJ 
            this.m_XGem.OnCJRspCommand += new OnCJRspCommand(m_XGem_OnCJRspCommand);
            this.m_XGem.OnCJRspGetJob += new OnCJRspGetJob(m_XGem_OnCJRspGetJob);
            this.m_XGem.OnCJRspGetAllJobID += new OnCJRspGetAllJobID(m_XGem_OnCJRspGetAllJobID);
            this.m_XGem.OnCJRspCreate += new OnCJRspCreate(m_XGem_OnCJRspCreate);
            this.m_XGem.OnCJCreated += new OnCJCreated(m_XGem_OnCJCreated);
            this.m_XGem.OnCJStateChanged += new OnCJStateChanged(m_XGem_OnCJStateChanged);
            this.m_XGem.OnCJManualStartDisplay += new OnCJManualStartDisplay(m_XGem_OnCJManualStartDisplay);
            this.m_XGem.OnCJRspSelect += new OnCJRspSelect(m_XGem_OnCJRspSelect);
            this.m_XGem.OnCJDeleted += new OnCJDeleted(m_XGem_OnCJDeleted);
            this.m_XGem.OnCJRspHOQJob += new OnCJRspHOQJob(m_XGem_OnCJRspHOQJob);
            this.m_XGem.OnCJGetHOQJob += new OnCJGetHOQJob(m_XGem_OnCJGetHOQJob);
            this.m_XGem.OnCJHOQJobChanged += new OnCJHOQJobChanged(m_XGem_OnCJHOQJobChanged);
            this.m_XGem.OnCJReqVerify += new OnCJReqVerify(m_XGem_OnCJReqVerify);


            //PJ
            this.m_XGem.OnPJRspCommand += new OnPJRspCommand(m_XGem_OnPJRspCommand);
            this.m_XGem.OnPJRspGetJob += new OnPJRspGetJob(m_XGem_OnPJRspGetJob);
            this.m_XGem.OnPJRspGetAllJobID += new OnPJRspGetAllJobID(m_XGem_OnPJRspGetAllJobID);
            this.m_XGem.OnPJRspCreate += new OnPJRspCreate(m_XGem_OnPJRspCreate);
            this.m_XGem.OnPJReqVerify += new OnPJReqVerify(m_XGem_OnPJReqVerify);
            this.m_XGem.OnPJCreated += new OnPJCreated(m_XGem_OnPJCreated);
            this.m_XGem.OnPJStateChanged += new OnPJStateChanged(m_XGem_OnPJStateChanged);
            this.m_XGem.OnPJReqCommand += new OnPJReqCommand(m_XGem_OnPJReqCommand);
            this.m_XGem.OnPJManualStartDisplay += new OnPJManualStartDisplay(m_XGem_OnPJManualStartDisplay);
            this.m_XGem.OnPJSettingUpStart += new OnPJSettingUpStart(m_XGem_OnPJSettingUpStart);
            this.m_XGem.OnPJDeleted += new OnPJDeleted(m_XGem_OnPJDeleted);
            this.m_XGem.OnPJReqSetRecipeVariable += new OnPJReqSetRecipeVariable(m_XGem_OnPJReqSetRecipeVariable);
            this.m_XGem.OnPJReqSetStartMethod += new OnPJReqSetStartMethod(m_XGem_OnPJReqSetStartMethod);
            this.m_XGem.OnPJReqSetMtrlOrder += new OnPJReqSetMtrlOrder(m_XGem_OnPJReqSetMtrlOrder);

            //Additional
            this.m_XGem.GEMReqHostOffline();

            //CMS
            this.m_XGem.OnCMSServiceReceived += new OnCMSServiceReceived(m_XGem_OnCMSServiceReceived);
            this.m_XGem.OnCMSCancelAllCarrierOut += new OnCMSCancelAllCarrierOut(m_XGem_OnCMSCancelAllCarrierOut);
            // CMSReqCancelCarrierOut Event             
            this.m_XGem.OnCMSUsageChanged += new OnCMSUsageChanged(m_XGem_OnCMSUsageChanged);
            this.m_XGem.OnCMSSubstrateCountChanged += new OnCMSSubstrateCountChanged(m_XGem_OnCMSSubstrateCountChanged);
            this.m_XGem.OnCMSReqCarrierIn += new OnCMSReqCarrierIn(m_XGem_OnCMSReqCarrierIn);
            this.m_XGem.OnCMSReqCarrierRelease += new OnCMSReqCarrierRelease(m_XGem_OnCMSReqCarrierRelease);
            this.m_XGem.OnCMSReqCarrierTagWriteData += new OnCMSReqCarrierTagWriteData(m_XGem_OnCMSReqCarrierTagWriteData);
            this.m_XGem.OnCMSReqCarrierTagReadData += new OnCMSReqCarrierTagReadData(m_XGem_OnCMSReqCarrierTagReadData);
            this.m_XGem.OnCMSRspCarrierReCreate += new OnCMSRspCarrierReCreate(m_XGem_OnCMSRspCarrierReCreate);
            this.m_XGem.OnCMSAccessModeStateChanged += new OnCMSAccessModeStateChanged(m_XGem_OnCMSAccessModeStateChanged);
            this.m_XGem.OnCMSReqChangeServiceStatus += new OnCMSReqChangeServiceStatus(m_XGem_OnCMSReqChangeServiceStatus);
            this.m_XGem.OnCMSReqChangeAccess += new OnCMSReqChangeAccess(m_XGem_OnCMSReqChangeAccess);
            this.m_XGem.OnCMSRspChangeAccess += new OnCMSRspChangeAccess(m_XGem_OnCMSRspChangeAccess);
            this.m_XGem.OnCMSCarrierVerifyFailed += new OnCMSCarrierVerifyFailed(m_XGem_OnCMSCarrierVerifyFailed);
            this.m_XGem.OnCMSCarrierVerifySucceeded += new OnCMSCarrierVerifySucceeded(m_XGem_OnCMSCarrierVerifySucceeded);
            this.m_XGem.OnCMSRspCarrierOut += new OnCMSRspCarrierOut(m_XGem_OnCMSRspCarrierOut);
            this.m_XGem.OnCMSReqCarrierOut += new OnCMSReqCarrierOut(m_XGem_OnCMSReqCarrierOut);
            this.m_XGem.OnCMSRspChangeServiceStatus += new OnCMSRspChangeServiceStatus(m_XGem_OnCMSRspChangeServiceStatus);
            this.m_XGem.OnCMSRspProceedCarrier += new OnCMSRspProceedCarrier(m_XGem_OnCMSRspProceedCarrier);
            this.m_XGem.OnCMSRspCarrierIn += new OnCMSRspCarrierIn(m_XGem_OnCMSRspCarrierIn);
            this.m_XGem.OnCMSReqCancelCarrierAtPort += new OnCMSReqCancelCarrierAtPort(m_XGem_OnCMSReqCancelCarrierAtPort);
            this.m_XGem.OnCMSReqCancelCarrier += new OnCMSReqCancelCarrier(m_XGem_OnCMSReqCancelCarrier);
            this.m_XGem.OnCMSRspCancelBind += new OnCMSRspCancelBind(m_XGem_OnCMSRspCancelBind);
            this.m_XGem.OnCMSRspBind += new OnCMSRspBind(m_XGem_OnCMSRspBind);
            this.m_XGem.OnCMSSlotMapVerifyDisplay += new OnCMSSlotMapVerifyDisplay(m_XGem_OnCMSSlotMapVerifyDisplay);
            this.m_XGem.OnCMSCarrierAccessStatusChanged += new OnCMSCarrierAccessStatusChanged(m_XGem_OnCMSCarrierAccessStatusChanged);
            this.m_XGem.OnCMSSlotMapStatusChanged += new OnCMSSlotMapStatusChanged(m_XGem_OnCMSSlotMapStatusChanged);
            this.m_XGem.OnCMSCarrierIDVerifyDisplay += new OnCMSCarrierIDVerifyDisplay(m_XGem_OnCMSCarrierIDVerifyDisplay);
            this.m_XGem.OnCMSCarrierIDStatusChanged += new OnCMSCarrierIDStatusChanged(m_XGem_OnCMSCarrierIDStatusChanged);
            this.m_XGem.OnCMSAssociationStateChanged += new OnCMSAssociationStateChanged(m_XGem_OnCMSAssociationStateChanged);
            this.m_XGem.OnCMSReservationStateChanged += new OnCMSReservationStateChanged(m_XGem_OnCMSReservationStateChanged);
            this.m_XGem.OnCMSCarrierInStart += new OnCMSCarrierInStart(m_XGem_OnCMSCarrierInStart);
            this.m_XGem.OnCMSCarrierDeleted += new OnCMSCarrierDeleted(m_XGem_OnCMSCarrierDeleted);
            this.m_XGem.OnCMSTransferStateChanged += new OnCMSTransferStateChanged(m_XGem_OnCMSTransferStateChanged);
            this.m_XGem.OnCMSRspCancelCarrier += new OnCMSRspCancelCarrier(m_XGem_OnCMSRspCancelCarrier);
            this.m_XGem.OnCMSCarrierReCreated += new OnCMSCarrierReCreated(m_XGem_OnCMSCarrierReCreated);
            this.m_XGem.OnCMSReqCancelCarrierOut += new OnCMSReqCancelCarrierOut(m_XGem_OnCMSReqCancelCarrierOut);

            //STS
            this.m_XGem.OnSTSConfirmDisplay += new OnSTSConfirmDisplay(m_XGem_OnSTSConfirmDisplay);
            this.m_XGem.OnSTSConfirmFailed += new OnSTSConfirmFailed(m_XGem_OnSTSConfirmFailed);
            this.m_XGem.OnSTSConfirmSucceeded += new OnSTSConfirmSucceeded(m_XGem_OnSTSConfirmSucceeded);
            this.m_XGem.OnSTSSubstrateDeleted += new OnSTSSubstrateDeleted(m_XGem_OnSTSSubstrateDeleted);
            this.m_XGem.OnSTSSubstrateCreated += new OnSTSSubstrateCreated(m_XGem_OnSTSSubstrateCreated);
            this.m_XGem.OnSTSRspDeleteSubstrate += new OnSTSRspDeleteSubstrate(m_XGem_OnSTSRspDeleteSubstrate);
            this.m_XGem.OnSTSReqDeleteSubstrate += new OnSTSReqDeleteSubstrate(m_XGem_OnSTSReqDeleteSubstrate);
            this.m_XGem.OnSTSReqUpdateSubstrate += new OnSTSReqUpdateSubstrate(m_XGem_OnSTSReqUpdateSubstrate);
            this.m_XGem.OnSTSRspCancelSubstrate += new OnSTSRspCancelSubstrate(m_XGem_OnSTSRspCancelSubstrate);
            this.m_XGem.OnSTSReqCancelSubstrate += new OnSTSReqCancelSubstrate(m_XGem_OnSTSReqCancelSubstrate);
            this.m_XGem.OnSTSRspCreateSubstrate += new OnSTSRspCreateSubstrate(m_XGem_OnSTSRspCreateSubstrate);
            this.m_XGem.OnSTSReqCreateSubstrate += new OnSTSReqCreateSubstrate(m_XGem_OnSTSReqCreateSubstrate);
            this.m_XGem.OnSTSProcessingChanged += new OnSTSProcessingChanged(m_XGem_OnSTSProcessingChanged);
            this.m_XGem.OnSTSTransportChanged += new OnSTSTransportChanged(m_XGem_OnSTSTransportChanged);
            this.m_XGem.OnSTSBatchLocStateChanged += new OnSTSBatchLocStateChanged(m_XGem_OnSTSBatchLocStateChanged);
            this.m_XGem.OnSTSSubstLocStateChanged += new OnSTSSubstLocStateChanged(m_XGem_OnSTSSubstLocStateChanged);
            this.m_XGem.OnSTSReadingChanged += new OnSTSReadingChanged(m_XGem_OnSTSReadingChanged);
            #endregion Link Message


            p_Timer.Tick += new EventHandler(DoProcess);
            p_Timer.Interval += 1;
            p_Timer.Start();

        }
        //---------------------------------------------------------------------------
        private void DoProcess(object sender, EventArgs e)
        {
            p_Timer.Enabled = false;

            //상시 업데이트 필요한 변수들 셋팅 
            #region 상시 업데이트 부분 
            //long nCount = 7;

            //long[] naVid = new long[nCount];
            //string[] saValue = new string[nCount];


            //m_sDVVAL[D_GEM.VID_RECIPEID] = DEV.GetDeviceName();
            //m_sDVVAL[D_GEM.VID_OPERID] = "AUTO";
            //m_sDVVAL[D_GEM.VID_WORK_STEP] = DEV.m_sWorkSeqStep;

            //if (DEF.LOT_END != LOT_END_MODE.NONE && DEF.LOT_END != LOT_END_MODE.LOT_END)
            //{
            //    m_sDVVAL[D_GEM.VID_LOTID] = DEF.m_sWORKING_LOTID;
            //    m_sDVVAL[D_GEM.VID_PARTID] = DEF.m_sWORKING_PARTID;
            //    m_sDVVAL[D_GEM.VID_STEPSEQ] = DEF.m_sWORKING_STEPSEQ;
            //    m_sDVVAL[D_GEM.VID_LOTTYPE] = DEF.m_sWORKING_LOTTYPE;
            //}
            //else
            //{
            //    m_sDVVAL[D_GEM.VID_LOTID] = "";
            //    m_sDVVAL[D_GEM.VID_PARTID] = "";
            //    m_sDVVAL[D_GEM.VID_STEPSEQ] = "";
            //    m_sDVVAL[D_GEM.VID_LOTTYPE] = "";
            //}


            //naVid[0] = D_GEM.VID_RECIPEID; saValue[0] = m_sDVVAL[D_GEM.VID_RECIPEID];
            //naVid[1] = D_GEM.VID_LOTID; saValue[1] = m_sDVVAL[D_GEM.VID_LOTID];
            //naVid[2] = D_GEM.VID_PARTID; saValue[2] = m_sDVVAL[D_GEM.VID_PARTID];
            //naVid[3] = D_GEM.VID_STEPSEQ; saValue[3] = m_sDVVAL[D_GEM.VID_STEPSEQ];
            //naVid[4] = D_GEM.VID_LOTTYPE; saValue[4] = m_sDVVAL[D_GEM.VID_LOTTYPE];
            //naVid[5] = D_GEM.VID_OPERID; saValue[5] = m_sDVVAL[D_GEM.VID_OPERID];
            //naVid[6] = D_GEM.VID_WORK_STEP; saValue[6] = m_sDVVAL[D_GEM.VID_WORK_STEP];
            //long nReturn = m_XGem.GEMSetVariable(nCount, naVid, saValue);

            #endregion


            if (p_SendList.Count > 0)
            {
                if (p_CEID[(int)p_SendList[0]].Send())
                {
                    p_SendList.RemoveAt(0);
                }
            }

            //program 종료 시 멈추는 부분 
            //if (!DEF.FLAG.PROGRAM_CLOSE)
            //{
            p_Timer.Enabled = true;

            //}

        }

        public void FDCUpdateSVID(FDCTraceSVID FDCTraceSvid)
        {
            long nCount = FDCTraceSvid.dbTotalCount + FDCTraceSvid.strTotalCount + FDCTraceSvid.iTotalCount;

            long[] naVid = new long[nCount];
            string[] saValue = new string[nCount];

            for (int i = 0; i < nCount; i++)
            {
                long vid = 0;
                string Value = string.Empty;

                switch (i)
                {
                    case 0: vid = p_VID[(int)VID.WBS1_Peltier_Current_1].ID; Value = FDCTraceSvid.WBS1_Peltier_Current_1.ToString(); break;
                    case 1: vid = p_VID[(int)VID.WBS1_Peltier_Current_2].ID; Value = FDCTraceSvid.WBS1_Peltier_Current_2.ToString(); break;
                    case 2: vid = p_VID[(int)VID.WBS1_Peltier_Current_3].ID; Value = FDCTraceSvid.WBS1_Peltier_Current_3.ToString(); break;
                    case 3: vid = p_VID[(int)VID.WBS1_Peltier_Current_4].ID; Value = FDCTraceSvid.WBS1_Peltier_Current_4.ToString(); break;
                    case 4: vid = p_VID[(int)VID.WBS1_Peltier_Temperature_1].ID; Value = FDCTraceSvid.WBS1_Peltier_Temperature_1.ToString(); break;
                    case 5: vid = p_VID[(int)VID.WBS1_Peltier_Temperature_2].ID; Value = FDCTraceSvid.WBS1_Peltier_Temperature_2.ToString(); break;
                    case 6: vid = p_VID[(int)VID.WBS1_Peltier_Temperature_3].ID; Value = FDCTraceSvid.WBS1_Peltier_Temperature_3.ToString(); break;
                    case 7: vid = p_VID[(int)VID.WBS1_Peltier_Temperature_4].ID; Value = FDCTraceSvid.WBS1_Peltier_Temperature_4.ToString(); break;
                    case 8: vid = p_VID[(int)VID.MLC_Loadcell_Value].ID; Value = FDCTraceSvid.MLC_Loadcell_Value.ToString(); break;
                    case 9: vid = p_VID[(int)VID.MLC_Pressure_Value].ID; Value = FDCTraceSvid.MLC_Pressure_Value.ToString(); break;
                    case 10: vid = p_VID[(int)VID.MLC_Temperature_Value].ID; Value = FDCTraceSvid.MLC_Temperature_Value.ToString(); break;
                    case 11: vid = p_VID[(int)VID.MLC_Humidity_Value].ID; Value = FDCTraceSvid.MLC_Humidity_Value.ToString(); break;
                    case 12: vid = p_VID[(int)VID.FFU_Fan1_RPM].ID; Value = FDCTraceSvid.FFU_Fan1_RPM.ToString(); break;
                    case 13: vid = p_VID[(int)VID.FFU_Fan1_Pressure].ID; Value = FDCTraceSvid.FFU_Fan1_Pressure.ToString(); break;
                    case 14: vid = p_VID[(int)VID.FFU_Fan2_RPM].ID; Value = FDCTraceSvid.FFU_Fan2_RPM.ToString(); break;
                    case 15: vid = p_VID[(int)VID.FFU_Fan2_Pressure].ID; Value = FDCTraceSvid.FFU_Fan2_Pressure.ToString(); break;
                    case 16: vid = p_VID[(int)VID.Main_PC_CPU_Temperature].ID; Value = FDCTraceSvid.Main_PC_CPU_Temperature.ToString(); break;
                    case 17: vid = p_VID[(int)VID.Main_PC_Memory].ID; Value = FDCTraceSvid.Main_PC_Memory.ToString(); break;
                    case 18: vid = p_VID[(int)VID.Main_PC_C_Drive_Volume].ID; Value = FDCTraceSvid.Main_PC_C_Drive_Volume.ToString(); break;
                    case 19: vid = p_VID[(int)VID.Main_PC_D_Drive_Volume].ID; Value = FDCTraceSvid.Main_PC_D_Drive_Volume.ToString(); break;

                    case 20: vid = p_VID[(int)VID.MLC_Centering_X1_Motor_Position_Value].ID; Value = FDCTraceSvid.MLC_Centering_X1_Motor_Position_Value.ToString(); break;
                    case 21: vid = p_VID[(int)VID.MLC_Centering_X2_Motor_Position_Value].ID; Value = FDCTraceSvid.MLC_Centering_X2_Motor_Position_Value.ToString(); break;
                    case 22: vid = p_VID[(int)VID.MLC_Cap_OpenClose_Motor_Position_Value].ID; Value = FDCTraceSvid.MLC_Cap_OpenClose_Motor_Position_Value.ToString(); break;

                    case 23: vid = p_VID[(int)VID.Left_Foup_ID].ID; Value = FDCTraceSvid.Left_Foup_ID; break;
                    case 24: vid = p_VID[(int)VID.Left_Foup_Lot_ID].ID; Value = FDCTraceSvid.Left_Foup_Lot_ID; break;
                    case 25: vid = p_VID[(int)VID.Left_Foup_Recipe_Name].ID; Value = FDCTraceSvid.Left_Foup_Recipe_Name; break;
                    case 26: vid = p_VID[(int)VID.Right_Foup_ID].ID; Value = FDCTraceSvid.Right_Foup_ID; break;
                    case 27: vid = p_VID[(int)VID.Right_Foup_Lot_ID].ID; Value = FDCTraceSvid.Right_Foup_Lot_ID; break;
                    case 28: vid = p_VID[(int)VID.Right_Foup_Recipe_Name].ID; Value = FDCTraceSvid.Right_Foup_Recipe_Name; break;

                    case 29: vid = p_VID[(int)VID.Measurement_Wafer_ID].ID; Value = FDCTraceSvid.Measurement_Wafer_ID; break;
                    case 30: vid = p_VID[(int)VID.Robot_Arm_Up_Wafer_ID].ID; Value = FDCTraceSvid.Robot_Arm_Up_Wafer_ID; break;
                    case 31: vid = p_VID[(int)VID.Robot_Arm_Down_Wafer_ID].ID; Value = FDCTraceSvid.Robot_Arm_Down_Wafer_ID; break;
                    case 32: vid = p_VID[(int)VID.WBS1_Wafer_ID].ID; Value = FDCTraceSvid.WBS1_Wafer_ID; break;
                    case 33: vid = p_VID[(int)VID.MSC_Wafer_ID].ID; Value = FDCTraceSvid.MSC_Wafer_ID; break;
                    case 34: vid = p_VID[(int)VID.WBS2_Wafer_ID].ID; Value = FDCTraceSvid.WBS2_Wafer_ID; break;
                    case 35: vid = p_VID[(int)VID.MLC_Wafer_ID].ID; Value = FDCTraceSvid.MLC_Wafer_ID; break;

                    case 36: vid = p_VID[(int)VID.MES_MLC_LOT].ID; Value = FDCTraceSvid.MES_MLC_LOT; break;
                    case 37: vid = p_VID[(int)VID.MES_MLC_RECIPE].ID; Value = FDCTraceSvid.MES_MLC_RECIPE; break;
                    case 38: vid = p_VID[(int)VID.MES_MLC_SLOT].ID; Value = FDCTraceSvid.MES_MLC_SLOT; break;

                    case 39: vid = p_VID[(int)VID.LpmLeftLoadingTime].ID; Value = FDCTraceSvid.LpmLeftLoadingTime.ToString(); break;
                    case 40: vid = p_VID[(int)VID.LpmLeftUnLoadingTime].ID; Value = FDCTraceSvid.LpmLeftUnLoadingTime.ToString(); break;
                    case 41: vid = p_VID[(int)VID.LpmRightLoadingTime].ID; Value = FDCTraceSvid.LpmRightLoadingTime.ToString(); break;
                    case 42: vid = p_VID[(int)VID.LpmRightUnLoadingTime].ID; Value = FDCTraceSvid.LpmRightUnLoadingTime.ToString(); break;
                    case 43: vid = p_VID[(int)VID.ArmLpmLeftGetTime].ID; Value = FDCTraceSvid.ArmLpmLeftGetTime.ToString(); break;
                    case 44: vid = p_VID[(int)VID.ArmLpmLeftPutTime].ID; Value = FDCTraceSvid.ArmLpmLeftPutTime.ToString(); break;
                    case 45: vid = p_VID[(int)VID.ArmLpmRightGetTime].ID; Value = FDCTraceSvid.ArmLpmRightGetTime.ToString(); break;
                    case 46: vid = p_VID[(int)VID.ArmLpmRigntPutTime].ID; Value = FDCTraceSvid.ArmLpmRigntPutTime.ToString(); break;
                    case 47: vid = p_VID[(int)VID.ArmWbs1GetTime].ID; Value = FDCTraceSvid.ArmWbs1GetTime.ToString(); break;
                    case 48: vid = p_VID[(int)VID.ArmWbs1PutTime].ID; Value = FDCTraceSvid.ArmWbs1PutTime.ToString(); break;
                    case 49: vid = p_VID[(int)VID.ArmMscGetTime].ID; Value = FDCTraceSvid.ArmMscGetTime.ToString(); break;
                    case 50: vid = p_VID[(int)VID.ArmMscPutTime].ID; Value = FDCTraceSvid.ArmMscPutTime.ToString(); break;
                    case 51: vid = p_VID[(int)VID.ArmWbs2GetTime].ID; Value = FDCTraceSvid.ArmWbs2GetTime.ToString(); break;
                    case 52: vid = p_VID[(int)VID.ArmWbs2PutTime].ID; Value = FDCTraceSvid.ArmWbs2PutTime.ToString(); break;
                    case 53: vid = p_VID[(int)VID.ArmMlcGetTime].ID; Value = FDCTraceSvid.ArmMlcGetTime.ToString(); break;
                    case 54: vid = p_VID[(int)VID.ArmMlcPutTime].ID; Value = FDCTraceSvid.ArmMlcPutTime.ToString(); break;
                    case 55: vid = p_VID[(int)VID.Wbs1ProcessTime].ID; Value = FDCTraceSvid.Wbs1ProcessTime.ToString(); break;
                    case 56: vid = p_VID[(int)VID.Wbs2ProcessTime].ID; Value = FDCTraceSvid.Wbs2ProcessTime.ToString(); break;
                    case 57: vid = p_VID[(int)VID.MlcProcessTime].ID; Value = FDCTraceSvid.MlcProcessTime.ToString(); break;
                    case 58: vid = p_VID[(int)VID.MlcCalibrationTime].ID; Value = FDCTraceSvid.MlcCalibrationTime.ToString(); break;
                    case 59: vid = p_VID[(int)VID.MlcZeroSetTime].ID; Value = FDCTraceSvid.MlcZeroSetTime.ToString(); break;
                    case 60: vid = p_VID[(int)VID.MlcGetBalanceTime].ID; Value = FDCTraceSvid.MlcGetBalanceTime.ToString(); break;

                    case 61: vid = p_VID[(int)VID.WBS1_Average_Temperature].ID; Value = FDCTraceSvid.WBS1_Average_Temperature.ToString(); break;
                    case 62: vid = p_VID[(int)VID.MLC_Average_Pressure_Value].ID; Value = FDCTraceSvid.MLC_Average_Pressure_Value.ToString(); break;
                    case 63: vid = p_VID[(int)VID.MLC_Average_Temperature_Value].ID; Value = FDCTraceSvid.MLC_Average_Temperature_Value.ToString(); break;
                    case 64: vid = p_VID[(int)VID.MLC_Average_Humidity_Value].ID; Value = FDCTraceSvid.MLC_Average_Humidity_Value.ToString(); break;
                    case 65: vid = p_VID[(int)VID.DI_Reset_SW].ID; Value = FDCTraceSvid.DI_Reset_SW.ToString(); break;
                    case 66: vid = p_VID[(int)VID.DI_EMG_Left_SW].ID; Value = FDCTraceSvid.DI_EMG_Left_SW.ToString(); break;
                    case 67: vid = p_VID[(int)VID.DI_EMG_Right_SW].ID; Value = FDCTraceSvid.DI_EMG_Right_SW.ToString(); break;
                    case 68: vid = p_VID[(int)VID.DI_By_Pass_SW].ID; Value = FDCTraceSvid.DI_By_Pass_SW.ToString(); break;
                    case 69: vid = p_VID[(int)VID.DI_Light_Curtain_Sensing_On_1].ID; Value = FDCTraceSvid.DI_Light_Curtain_Sensing_On_1.ToString(); break;
                    case 70: vid = p_VID[(int)VID.DI_Light_Curtain_Sensing_On_2].ID; Value = FDCTraceSvid.DI_Light_Curtain_Sensing_On_2.ToString(); break;
                    case 71: vid = p_VID[(int)VID.DI_Door_Safety_On].ID; Value = FDCTraceSvid.DI_Door_Safety_On.ToString(); break;
                    case 72: vid = p_VID[(int)VID.DI_Smog_Sensor_On].ID; Value = FDCTraceSvid.DI_Smog_Sensor_On.ToString(); break;
                    case 73: vid = p_VID[(int)VID.DI_Panel_Inner_Temp_Alarm].ID; Value = FDCTraceSvid.DI_Panel_Inner_Temp_Alarm.ToString(); break;
                    case 74: vid = p_VID[(int)VID.DI_Main_Air_Alarm].ID; Value = FDCTraceSvid.DI_Main_Air_Alarm.ToString(); break;
                    case 75: vid = p_VID[(int)VID.DI_Main_Vacuum_Air_Alarm].ID; Value = FDCTraceSvid.DI_Main_Vacuum_Air_Alarm.ToString(); break;
                    case 76: vid = p_VID[(int)VID.DI_Main_N2_Alarm].ID; Value = FDCTraceSvid.DI_Main_N2_Alarm.ToString(); break;
                    case 77: vid = p_VID[(int)VID.DI_PIO1_Valid].ID; Value = FDCTraceSvid.DI_PIO1_Valid.ToString(); break;
                    case 78: vid = p_VID[(int)VID.DI_PIO1_CS0].ID; Value = FDCTraceSvid.DI_PIO1_CS0.ToString(); break;
                    case 79: vid = p_VID[(int)VID.DI_PIO1_CS1].ID; Value = FDCTraceSvid.DI_PIO1_CS1.ToString(); break;
                    case 80: vid = p_VID[(int)VID.DI_PIO1_Am_AVBL].ID; Value = FDCTraceSvid.DI_PIO1_Am_AVBL.ToString(); break;
                    case 81: vid = p_VID[(int)VID.DI_PIO1_TR_REQ].ID; Value = FDCTraceSvid.DI_PIO1_TR_REQ.ToString(); break;
                    case 82: vid = p_VID[(int)VID.DI_PIO1_Busy].ID; Value = FDCTraceSvid.DI_PIO1_Busy.ToString(); break;
                    case 83: vid = p_VID[(int)VID.DI_PIO1_Compt].ID; Value = FDCTraceSvid.DI_PIO1_Compt.ToString(); break;
                    case 84: vid = p_VID[(int)VID.DI_PIO1_Cont].ID; Value = FDCTraceSvid.DI_PIO1_Cont.ToString(); break;
                    case 85: vid = p_VID[(int)VID.DI_PIO2_Valid].ID; Value = FDCTraceSvid.DI_PIO2_Valid.ToString(); break;
                    case 86: vid = p_VID[(int)VID.DI_PIO2_CS0].ID; Value = FDCTraceSvid.DI_PIO2_CS0.ToString(); break;
                    case 87: vid = p_VID[(int)VID.DI_PIO2_CS1].ID; Value = FDCTraceSvid.DI_PIO2_CS1.ToString(); break;
                    case 88: vid = p_VID[(int)VID.DI_PIO2_Am_AVBL].ID; Value = FDCTraceSvid.DI_PIO2_Am_AVBL.ToString(); break;
                    case 89: vid = p_VID[(int)VID.DI_PIO2_TR_REQ].ID; Value = FDCTraceSvid.DI_PIO2_TR_REQ.ToString(); break;
                    case 90: vid = p_VID[(int)VID.DI_PIO2_Busy].ID; Value = FDCTraceSvid.DI_PIO2_Busy.ToString(); break;
                    case 91: vid = p_VID[(int)VID.DI_PIO2_Compt].ID; Value = FDCTraceSvid.DI_PIO2_Compt.ToString(); break;
                    case 92: vid = p_VID[(int)VID.DI_PIO2_Cont].ID; Value = FDCTraceSvid.DI_PIO2_Cont.ToString(); break;
                    case 93: vid = p_VID[(int)VID.DI_WBS1_Chamber_Wafer_Vacuum_OK].ID; Value = FDCTraceSvid.DI_WBS1_Chamber_Wafer_Vacuum_OK.ToString(); break;
                    case 94: vid = p_VID[(int)VID.DI_MSC_Chamber_Wafer_In].ID; Value = FDCTraceSvid.DI_MSC_Chamber_Wafer_In.ToString(); break;
                    case 95: vid = p_VID[(int)VID.DI_WBS1_Chamber_Wafer_In].ID; Value = FDCTraceSvid.DI_WBS1_Chamber_Wafer_In.ToString(); break;
                    case 96: vid = p_VID[(int)VID.DI_WBS2_Chamber_Wafer_Vacuum_OK].ID; Value = FDCTraceSvid.DI_WBS2_Chamber_Wafer_Vacuum_OK.ToString(); break;
                    case 97: vid = p_VID[(int)VID.DI_WBS2_Chamber_Wafer_In].ID; Value = FDCTraceSvid.DI_WBS2_Chamber_Wafer_In.ToString(); break;
                    case 98: vid = p_VID[(int)VID.DI_Ionizer1_Run_Stop_State].ID; Value = FDCTraceSvid.DI_Ionizer1_Run_Stop_State.ToString(); break;
                    case 99: vid = p_VID[(int)VID.DI_Ionizer1_Alarm].ID; Value = FDCTraceSvid.DI_Ionizer1_Alarm.ToString(); break;
                    case 100: vid = p_VID[(int)VID.DI_Ionizer2_Run_Stop_State].ID; Value = FDCTraceSvid.DI_Ionizer2_Run_Stop_State.ToString(); break;
                    case 101: vid = p_VID[(int)VID.DI_Ionizer2_Alarm].ID; Value = FDCTraceSvid.DI_Ionizer2_Alarm.ToString(); break;
                    case 102: vid = p_VID[(int)VID.DI_LoadPort_Left_N2_Out].ID; Value = FDCTraceSvid.DI_LoadPort_Left_N2_Out.ToString(); break;
                    case 103: vid = p_VID[(int)VID.DI_LoadPort_Right_N2_Out].ID; Value = FDCTraceSvid.DI_LoadPort_Right_N2_Out.ToString(); break;
                    case 104: vid = p_VID[(int)VID.DI_CDA_Flow_Alarm].ID; Value = FDCTraceSvid.DI_CDA_Flow_Alarm.ToString(); break;
                    case 105: vid = p_VID[(int)VID.DI_Vacuum_Flow_Alarm].ID; Value = FDCTraceSvid.DI_Vacuum_Flow_Alarm.ToString(); break;
                    case 106: vid = p_VID[(int)VID.DI_N2_Flow_Alarm].ID; Value = FDCTraceSvid.DI_N2_Flow_Alarm.ToString(); break;
                    case 107: vid = p_VID[(int)VID.DI_Door1_Open_SW].ID; Value = FDCTraceSvid.DI_Door1_Open_SW.ToString(); break;
                    case 108: vid = p_VID[(int)VID.DI_Door2_Open_SW].ID; Value = FDCTraceSvid.DI_Door2_Open_SW.ToString(); break;
                    case 109: vid = p_VID[(int)VID.DI_MLC_Chamber_Wafer_In].ID; Value = FDCTraceSvid.DI_MLC_Chamber_Wafer_In.ToString(); break;
                    case 110: vid = p_VID[(int)VID.DI_MLC_Chamber_Cap_Up].ID; Value = FDCTraceSvid.DI_MLC_Chamber_Cap_Up.ToString(); break;
                    case 111: vid = p_VID[(int)VID.DI_MLC_Chamber_Cap_Down].ID; Value = FDCTraceSvid.DI_MLC_Chamber_Cap_Down.ToString(); break;
                    case 112: vid = p_VID[(int)VID.DI_Peltier_1_Fan_Alarm].ID; Value = FDCTraceSvid.DI_Peltier_1_Fan_Alarm.ToString(); break;
                    case 113: vid = p_VID[(int)VID.DI_Peltier_2_Fan_Alarm].ID; Value = FDCTraceSvid.DI_Peltier_2_Fan_Alarm.ToString(); break;
                    case 114: vid = p_VID[(int)VID.DI_Peltier_3_Fan_Alarm].ID; Value = FDCTraceSvid.DI_Peltier_3_Fan_Alarm.ToString(); break;
                    case 115: vid = p_VID[(int)VID.DI_Peltier_4_Fan_Alarm].ID; Value = FDCTraceSvid.DI_Peltier_4_Fan_Alarm.ToString(); break;
                    case 116: vid = p_VID[(int)VID.DI_Peltier_5_Fan_Alarm].ID; Value = FDCTraceSvid.DI_Peltier_5_Fan_Alarm.ToString(); break;
                    case 117: vid = p_VID[(int)VID.DI_Peltier_6_Fan_Alarm].ID; Value = FDCTraceSvid.DI_Peltier_6_Fan_Alarm.ToString(); break;
                    case 118: vid = p_VID[(int)VID.DI_Peltier_7_Fan_Alarm].ID; Value = FDCTraceSvid.DI_Peltier_7_Fan_Alarm.ToString(); break;
                    case 119: vid = p_VID[(int)VID.DI_Peltier_8_Fan_Alarm].ID; Value = FDCTraceSvid.DI_Peltier_8_Fan_Alarm.ToString(); break;
                    case 120: vid = p_VID[(int)VID.DI_Peltier_9_Fan_Alarm].ID; Value = FDCTraceSvid.DI_Peltier_9_Fan_Alarm.ToString(); break;
                    case 121: vid = p_VID[(int)VID.DI_Peltier_10_Fan_Alarm].ID; Value = FDCTraceSvid.DI_Peltier_10_Fan_Alarm.ToString(); break;
                    case 122: vid = p_VID[(int)VID.DI_Peltier_11_Fan_Alarm].ID; Value = FDCTraceSvid.DI_Peltier_11_Fan_Alarm.ToString(); break;
                    case 123: vid = p_VID[(int)VID.DI_Peltier_12_Fan_Alarm].ID; Value = FDCTraceSvid.DI_Peltier_12_Fan_Alarm.ToString(); break;
                    case 124: vid = p_VID[(int)VID.DO_Main_N2_Sol_On].ID; Value = FDCTraceSvid.DO_Main_N2_Sol_On.ToString(); break;
                    case 125: vid = p_VID[(int)VID.DO_Door_Lock_Open].ID; Value = FDCTraceSvid.DO_Door_Lock_Open.ToString(); break;
                    case 126: vid = p_VID[(int)VID.DO_Chamber_Fan_On].ID; Value = FDCTraceSvid.DO_Chamber_Fan_On.ToString(); break;
                    case 127: vid = p_VID[(int)VID.DO_Reset_SW_Lamp].ID; Value = FDCTraceSvid.DO_Reset_SW_Lamp.ToString(); break;
                    case 128: vid = p_VID[(int)VID.DO_Tower_Lamp_Red].ID; Value = FDCTraceSvid.DO_Tower_Lamp_Red.ToString(); break;
                    case 129: vid = p_VID[(int)VID.DO_Tower_Lamp_Green].ID; Value = FDCTraceSvid.DO_Tower_Lamp_Green.ToString(); break;
                    case 130: vid = p_VID[(int)VID.DO_Tower_Lamp_Blue].ID; Value = FDCTraceSvid.DO_Tower_Lamp_Blue.ToString(); break;
                    case 131: vid = p_VID[(int)VID.DO_Tower_Lamp_Yellow].ID; Value = FDCTraceSvid.DO_Tower_Lamp_Yellow.ToString(); break;
                    case 132: vid = p_VID[(int)VID.DO_Tower_Lamp_Buzzer].ID; Value = FDCTraceSvid.DO_Tower_Lamp_Buzzer.ToString(); break;
                    case 133: vid = p_VID[(int)VID.DO_PIO1_Mode_Signal].ID; Value = FDCTraceSvid.DO_PIO1_Mode_Signal.ToString(); break;
                    case 134: vid = p_VID[(int)VID.DO_PIO1_Select_Signal].ID; Value = FDCTraceSvid.DO_PIO1_Select_Signal.ToString(); break;
                    case 135: vid = p_VID[(int)VID.DO_PIO1_Go_Signal].ID; Value = FDCTraceSvid.DO_PIO1_Go_Signal.ToString(); break;
                    case 136: vid = p_VID[(int)VID.DO_PIO2_Mode_Signal].ID; Value = FDCTraceSvid.DO_PIO2_Mode_Signal.ToString(); break;
                    case 137: vid = p_VID[(int)VID.DO_PIO2_Select_Signal].ID; Value = FDCTraceSvid.DO_PIO2_Select_Signal.ToString(); break;
                    case 138: vid = p_VID[(int)VID.DO_PIO2_Go_Signal].ID; Value = FDCTraceSvid.DO_PIO2_Go_Signal.ToString(); break;
                    case 139: vid = p_VID[(int)VID.DO_Peltier_1_MC_ON].ID; Value = FDCTraceSvid.DO_Peltier_1_MC_ON.ToString(); break;
                    case 140: vid = p_VID[(int)VID.DO_Peltier_2_MC_ON].ID; Value = FDCTraceSvid.DO_Peltier_2_MC_ON.ToString(); break;
                    case 141: vid = p_VID[(int)VID.DO_WBS1_Chamber_Wafer_Vacuum].ID; Value = FDCTraceSvid.DO_WBS1_Chamber_Wafer_Vacuum.ToString(); break;
                    case 142: vid = p_VID[(int)VID.DO_WBS2_Chamber_Wafer_Vacuum].ID; Value = FDCTraceSvid.DO_WBS2_Chamber_Wafer_Vacuum.ToString(); break;
                    case 143: vid = p_VID[(int)VID.DO_Ionizer_On_Off_Sol].ID; Value = FDCTraceSvid.DO_Ionizer_On_Off_Sol.ToString(); break;
                    case 144: vid = p_VID[(int)VID.DO_Ionizer_Power].ID; Value = FDCTraceSvid.DO_Ionizer_Power.ToString(); break;
                    case 145: vid = p_VID[(int)VID.DO_Ionizer1_Remote].ID; Value = FDCTraceSvid.DO_Ionizer1_Remote.ToString(); break;
                    case 146: vid = p_VID[(int)VID.DO_Ionizer2_Remote].ID; Value = FDCTraceSvid.DO_Ionizer2_Remote.ToString(); break;
                    case 147: vid = p_VID[(int)VID.DO_PIO1_L_REQ].ID; Value = FDCTraceSvid.DO_PIO1_L_REQ.ToString(); break;
                    case 148: vid = p_VID[(int)VID.DO_PIO1_U_REQ].ID; Value = FDCTraceSvid.DO_PIO1_U_REQ.ToString(); break;
                    case 149: vid = p_VID[(int)VID.DO_PIO1_VA].ID; Value = FDCTraceSvid.DO_PIO1_VA.ToString(); break;
                    case 150: vid = p_VID[(int)VID.DO_PIO1_Ready].ID; Value = FDCTraceSvid.DO_PIO1_Ready.ToString(); break;
                    case 151: vid = p_VID[(int)VID.DO_PIO1_VS_0].ID; Value = FDCTraceSvid.DO_PIO1_VS_0.ToString(); break;
                    case 152: vid = p_VID[(int)VID.DO_PIO1_VS_1].ID; Value = FDCTraceSvid.DO_PIO1_VS_1.ToString(); break;
                    case 153: vid = p_VID[(int)VID.DO_PIO1_HO_Avaiable].ID; Value = FDCTraceSvid.DO_PIO1_HO_Avaiable.ToString(); break;
                    case 154: vid = p_VID[(int)VID.DO_PIO1_ES].ID; Value = FDCTraceSvid.DO_PIO1_ES.ToString(); break;
                    case 155: vid = p_VID[(int)VID.DO_PIO2_L_REQ].ID; Value = FDCTraceSvid.DO_PIO2_L_REQ.ToString(); break;
                    case 156: vid = p_VID[(int)VID.DO_PIO2_U_REQ].ID; Value = FDCTraceSvid.DO_PIO2_U_REQ.ToString(); break;
                    case 157: vid = p_VID[(int)VID.DO_PIO2_VA].ID; Value = FDCTraceSvid.DO_PIO2_VA.ToString(); break;
                    case 158: vid = p_VID[(int)VID.DO_PIO2_Ready].ID; Value = FDCTraceSvid.DO_PIO2_Ready.ToString(); break;
                    case 159: vid = p_VID[(int)VID.DO_PIO2_VS_0].ID; Value = FDCTraceSvid.DO_PIO2_VS_0.ToString(); break;
                    case 160: vid = p_VID[(int)VID.DO_PIO2_VS_1].ID; Value = FDCTraceSvid.DO_PIO2_VS_1.ToString(); break;
                    case 161: vid = p_VID[(int)VID.DO_PIO2_HO_Avaiable].ID; Value = FDCTraceSvid.DO_PIO2_HO_Avaiable.ToString(); break;
                    case 162: vid = p_VID[(int)VID.DO_PIO2_ES].ID; Value = FDCTraceSvid.DO_PIO2_ES.ToString(); break;

                    //추가
                    case 163: vid = p_VID[(int)VID.O2_Sensor].ID; Value = FDCTraceSvid.O2_Sensor.ToString(); break;
                    case 164: vid = p_VID[(int)VID.LpmFrontN2Left_Value].ID; Value = FDCTraceSvid.LpmFrontN2Left_Value.ToString(); break;
                    case 165: vid = p_VID[(int)VID.LpmRearN2Left_Value].ID; Value = FDCTraceSvid.LpmRearN2Left_Value.ToString(); break;
                    case 166: vid = p_VID[(int)VID.LpmFrontN2Right_Value].ID; Value = FDCTraceSvid.LpmFrontN2Right_Value.ToString(); break;
                    case 167: vid = p_VID[(int)VID.LpmRearN2Right_Value].ID; Value = FDCTraceSvid.LpmRearN2Right_Value.ToString(); break;
                    case 168: vid = p_VID[(int)VID.LpmN2PurgePressureLeft].ID; Value = FDCTraceSvid.LpmN2PurgePressureLeft.ToString(); break;
                    case 169: vid = p_VID[(int)VID.LpmN2ExhaustPressureLeft].ID; Value = FDCTraceSvid.LpmN2ExhaustPressureLeft.ToString(); break;
                    case 170: vid = p_VID[(int)VID.LpmN2PurgePressureRight].ID; Value = FDCTraceSvid.LpmN2PurgePressureRight.ToString(); break;
                    case 171: vid = p_VID[(int)VID.LpmN2ExhaustPressureRight].ID; Value = FDCTraceSvid.LpmN2ExhaustPressureRight.ToString(); break;

                    //IO 추가
                    case 172: vid = p_VID[(int)VID.DI_Door3_Open_SW].ID; Value = FDCTraceSvid.DI_Door3_Open_SW.ToString(); break;
                }
                naVid[i] = vid;
                saValue[i] = Value;
            }

            long nReturn = m_XGem.GEMSetVariable(nCount, naVid, saValue);
        }

        //---------------------------------------------------------------------------
        #region Create Info
        private void CreateCEID()
        {
            foreach (CEID id in Enum.GetValues(typeof(CEID)))
            {
                if (id != CEID.Num)
                {
                    p_CEID[(int)id] = new C_CEIDInfo(id.ToString());
                    p_CEID[(int)id].OnSendMessage += OnSendMessage;
                    switch (id)
                    {
                        case CEID.Offline:
                            p_CEID[(int)id].SetID(1);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.ControlState]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PreviousControlState]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Clock]);
                            break;

                        case CEID.Local:
                            p_CEID[(int)id].SetID(2);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.ControlState]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PreviousControlState]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Clock]);
                            break;

                        case CEID.Remote:
                            p_CEID[(int)id].SetID(3);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.ControlState]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PreviousControlState]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Clock]);
                            break;

                        case CEID.OperatorCommand:
                            p_CEID[(int)id].SetID(4);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.ControlState]);
                            break;

                        case CEID.EquipmentConstantChanged:
                            p_CEID[(int)id].SetID(8);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.ChangedECID]);
                            break;

                        case CEID.ProcessProgramChanged:
                            p_CEID[(int)id].SetID(9);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PPChangeName]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PPChangeStatus]);
                            break;

                        case CEID.ProcessRecipeSeleted:
                            p_CEID[(int)id].SetID(10);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.PPChangeName]);
                            break;

                        case CEID.MaterialReceived:
                            p_CEID[(int)id].SetID(11);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            break;

                        case CEID.MaterialRemoved:
                            p_CEID[(int)id].SetID(12);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            break;

                        case CEID.SpoolActivated:
                            p_CEID[(int)id].SetID(13);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SpoolStatus]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SpoolStartTime]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SpoolCountActual]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SpoolCountTotal]);
                            break;

                        case CEID.SpoolDeactivated:
                            p_CEID[(int)id].SetID(14);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SpoolCountTotal]);
                            break;

                        case CEID.SpoolTransmitFailure:
                            p_CEID[(int)id].SetID(15);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SpoolStatus]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SpoolStartTime]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SpoolFullTime]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SpoolCountActual]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SpoolCountTotal]);
                            break;

                        case CEID.MessageRecognition:
                            p_CEID[(int)id].SetID(16);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Clock]);
                            break;

                        case CEID.PJ_NoStateToQueued:
                            p_CEID[(int)id].SetID(4001);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobState]);
                            break;

                        case CEID.PJ_QueuedToSettingUp:
                            p_CEID[(int)id].SetID(4002);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobState]);
                            break;

                        case CEID.PJ_SettingUpToWaitingForStart:
                            p_CEID[(int)id].SetID(4003);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobState]);
                            break;

                        case CEID.PJ_SettingUpToProcessing:
                            p_CEID[(int)id].SetID(4004);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobState]);
                            break;

                        case CEID.PJ_WaitingForStartToProcessing:
                            p_CEID[(int)id].SetID(4005);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobState]);
                            break;

                        case CEID.PJ_ProcessingToProcessComplete:
                            p_CEID[(int)id].SetID(4006);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobID]);
                            break;

                        case CEID.PJ_ProcessCompleteToComplete:
                            p_CEID[(int)id].SetID(4007);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobID]);
                            break;

                        case CEID.PJ_AbortedToComplete:
                            p_CEID[(int)id].SetID(4008);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobID]);
                            break;

                        case CEID.PJ_StoppedToComplete:
                            p_CEID[(int)id].SetID(4009);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobID]);
                            break;

                        case CEID.PJ_AnyPostActiveToComplete:
                            p_CEID[(int)id].SetID(4010);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobID]);
                            break;

                        case CEID.PJ_ExecutingToPausing:
                            p_CEID[(int)id].SetID(4011);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobState]);
                            break;

                        case CEID.PJ_PausingToPaused:
                            p_CEID[(int)id].SetID(4012);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobState]);
                            break;

                        case CEID.PJ_PauseToExecuting:
                            p_CEID[(int)id].SetID(4013);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobState]);
                            break;

                        case CEID.PJ_ExecutingToStopping:
                            p_CEID[(int)id].SetID(4014);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobState]);
                            break;

                        case CEID.PJ_PauseToStopping:
                            p_CEID[(int)id].SetID(4015);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobState]);
                            break;

                        case CEID.PJ_ExecutingToAborting:
                            p_CEID[(int)id].SetID(4016);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobState]);
                            break;

                        case CEID.PJ_StoppingToAborting:
                            p_CEID[(int)id].SetID(4017);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobState]);
                            break;

                        case CEID.PJ_PauseToAborting:
                            p_CEID[(int)id].SetID(4018);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobState]);
                            break;

                        case CEID.PJ_AbortingToAborted:
                            p_CEID[(int)id].SetID(4019);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobState]);
                            break;

                        case CEID.PJ_StoppingToStopped:
                            p_CEID[(int)id].SetID(4020);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobState]);
                            break;

                        case CEID.PJ_QueuedToNoState:
                            p_CEID[(int)id].SetID(4021);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobID]);
                            break;

                        case CEID.Carrier_NoStateToIDNotRead:
                            p_CEID[(int)id].SetID(5001);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierIDStatus]);
                            break;

                        case CEID.Carrier_NoStateToWaitingForHost:
                            p_CEID[(int)id].SetID(5002);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierIDStatus]);
                            break;

                        case CEID.Carrier_NoStateToIDVerificationOK:
                            p_CEID[(int)id].SetID(5003);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierIDStatus]);
                            break;

                        case CEID.Carrier_NoStateToIDVerificationFail:
                            p_CEID[(int)id].SetID(5004);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierIDStatus]);
                            break;

                        case CEID.Carrier_IDNotReadToIdVerificationOK:
                            p_CEID[(int)id].SetID(5005);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierIDStatus]);
                            break;

                        case CEID.Carrier_WaitingForHostToIDVerificationOK:
                            p_CEID[(int)id].SetID(5006);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierIDStatus]);
                            break;

                        case CEID.Carrier_WaitingForHostToIDVerificationFail:
                            p_CEID[(int)id].SetID(5007);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierIDStatus]);
                            break;

                        case CEID.Carrier_IDNotReadToWaitingForHost:
                            p_CEID[(int)id].SetID(5008);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierIDStatus]);
                            break;

                        case CEID.Carrier_IDNotReadToIDVerificationOK_IDReaderNotInService:
                            p_CEID[(int)id].SetID(5009);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierIDStatus]);
                            break;

                        case CEID.Carrier_IDNotReadToWaitingForHost_IDReaderNotInService:
                            p_CEID[(int)id].SetID(5010);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierIDStatus]);
                            break;

                        case CEID.Carrier_SlotMapNotReadToSlotMapVerificationOK:
                            p_CEID[(int)id].SetID(5011);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierAccessingStatus]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SlotMapStatus]);
                            break;

                        case CEID.Carrier_SlotMapNotReadToWaitingForHost:
                            p_CEID[(int)id].SetID(5012);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SlotMap]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Reason]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SlotMapStatus]);
                            break;

                        case CEID.Carrier_WaitingForHostToSlotMapVerificationOK:
                            p_CEID[(int)id].SetID(5013);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SlotMapStatus]);
                            break;

                        case CEID.Carrier_WaitingForHostToSlotMapVerificationFail:
                            p_CEID[(int)id].SetID(5014);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SlotMapStatus]);
                            break;

                        case CEID.Carrier_NotAccessedToInAccess:
                            p_CEID[(int)id].SetID(5015);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierAccessingStatus]);
                            break;

                        case CEID.Carrier_InAccessToCarrierComplete:
                            p_CEID[(int)id].SetID(5016);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierAccessingStatus]);
                            break;

                        case CEID.Carrier_InAccessToCarrierStopped:
                            p_CEID[(int)id].SetID(5017);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierAccessingStatus]);
                            break;

                        case CEID.Carrier_IDReadFailed:
                            p_CEID[(int)id].SetID(5018);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            break;

                        case CEID.Carrier_IDDeleted:
                            p_CEID[(int)id].SetID(5019);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            break;

                        case CEID.Carrier_IDUnknown:
                            p_CEID[(int)id].SetID(5020);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            break;

                        case CEID.Carrier_LocationChanged:
                            p_CEID[(int)id].SetID(5021);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierLocationMatrix]);
                            break;

                        case CEID.Carrier_BufferCapacityChanged:
                            p_CEID[(int)id].SetID(5022);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.BufferPartitionInfo]);
                            break;

                        case CEID.LoadPort_NoStateToOutOfService:
                            p_CEID[(int)id].SetID(5023);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortTransferState]);
                            break;

                        case CEID.LoadPort_NoStateToInService:
                            p_CEID[(int)id].SetID(5024);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortTransferState]);
                            break;

                        case CEID.LoadPort_NoStateToNotReserved:
                            p_CEID[(int)id].SetID(5025);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortTransferState]);
                            break;

                        case CEID.LoadPort_OutOfServiceToInService:
                            p_CEID[(int)id].SetID(5026);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortTransferState]);
                            break;

                        case CEID.LoadPort_InServiceToOutOfService:
                            p_CEID[(int)id].SetID(5027);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortTransferState]);
                            break;

                        case CEID.LoadPort_InServiceToTransferReady:
                            p_CEID[(int)id].SetID(5028);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortTransferState]);
                            break;

                        case CEID.LoadPort_InServiceToTransferBlocked:
                            p_CEID[(int)id].SetID(5029);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortTransferState]);
                            break;

                        case CEID.LoadPort_TransferReadyToReadyToLoad:
                            p_CEID[(int)id].SetID(5030);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortTransferState]);
                            break;

                        case CEID.LoadPort_TransferReadyToReadyToUnload:
                            p_CEID[(int)id].SetID(5031);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortTransferState]);
                            break;

                        case CEID.LoadPort_ReadyToLoadToTransferBlocked:
                            p_CEID[(int)id].SetID(5032);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortTransferState]);
                            break;

                        case CEID.LoadPort_ReadyToUnloadToTransferBlocked:
                            p_CEID[(int)id].SetID(5033);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortTransferState]);
                            break;

                        case CEID.LoadPort_TransferBlockedToReadyToLoad:
                            p_CEID[(int)id].SetID(5034);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortTransferState]);
                            break;

                        case CEID.LoadPort_TransferBlockedToReadyToUnload:
                            p_CEID[(int)id].SetID(5035);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortTransferState]);
                            break;

                        case CEID.LoadPort_TransferBlockedToTransferReady:
                            p_CEID[(int)id].SetID(5036);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortTransferState]);
                            break;

                        case CEID.LoadPort_NoStateToManual:
                            p_CEID[(int)id].SetID(5037);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.AccessMode]);
                            break;

                        case CEID.LoadPort_NoStateToAuto:
                            p_CEID[(int)id].SetID(5038);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.AccessMode]);
                            break;

                        case CEID.LoadPort_ManualToAuto:
                            p_CEID[(int)id].SetID(5039);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.AccessMode]);
                            break;

                        case CEID.LoadPort_AutoToManual:
                            p_CEID[(int)id].SetID(5040);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.AccessMode]);
                            break;

                        case CEID.LoadPortCarrier_NotAssociatedToAssociated:
                            p_CEID[(int)id].SetID(5041);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortAssociationState]);
                            break;

                        case CEID.LoadPortCarrier_AssociatedToNotAssociated:
                            p_CEID[(int)id].SetID(5042);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortAssociationState]);
                            break;

                        case CEID.LoadPortCarrier_AssociatedToAssociated:
                            p_CEID[(int)id].SetID(5043);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortAssociationState]);
                            break;

                        case CEID.LoadPort_NotReservedToReserved:
                            p_CEID[(int)id].SetID(5044);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortAssociationState]);
                            break;

                        case CEID.LoadPort_ReservedToNotReserved:
                            p_CEID[(int)id].SetID(5045);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortAssociationState]);
                            break;

                        case CEID.STS_Transport_NoStateToAtSource:
                            p_CEID[(int)id].SetID(6001);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.BatchLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstPosInBatch]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstState]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstHistory]);
                            break;

                        case CEID.STS_Transport_AtSourceToAtWork:
                            p_CEID[(int)id].SetID(6002);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.BatchLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstPosInBatch]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstState]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstHistory]);
                            break;

                        case CEID.STS_Transport_AtWorkToAtSource:
                            p_CEID[(int)id].SetID(6003);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.BatchLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstPosInBatch]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstState]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstHistory]);
                            break;

                        case CEID.STS_Transport_AtWorkToAtWork:
                            p_CEID[(int)id].SetID(6004);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.BatchLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstPosInBatch]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstState]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstHistory]);
                            break;

                        case CEID.STS_Transport_AtWorkToAtDestination:
                            p_CEID[(int)id].SetID(6005);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.BatchLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstPosInBatch]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstState]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstHistory]);
                            break;

                        case CEID.STS_Transport_AtDestinationToAtWork:
                            p_CEID[(int)id].SetID(6006);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.BatchLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstPosInBatch]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstState]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstHistory]);
                            break;

                        case CEID.STS_Transport_AtDestinationToNoState:
                            p_CEID[(int)id].SetID(6007);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            break;

                        case CEID.STS_Transport_AtDestinationToAtSource:
                            p_CEID[(int)id].SetID(6008);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            break;

                        case CEID.STS_AnySubstrateStateToNoState:
                            p_CEID[(int)id].SetID(6009);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            break;

                        case CEID.STS_Processing_NoStateToNeedProcessing:
                            p_CEID[(int)id].SetID(6010);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.BatchLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstPosInBatch]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstProcState]);
                            break;

                        case CEID.STS_Processing_NeedProcessingToInProcess:
                            p_CEID[(int)id].SetID(6011);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.BatchLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstPosInBatch]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstProcState]);
                            break;

                        case CEID.STS_Processing_InProcessToProcessed:
                            p_CEID[(int)id].SetID(6012);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.BatchLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstPosInBatch]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstProcState]);
                            break;

                        case CEID.STS_Processing_InProcessToRejected:
                            p_CEID[(int)id].SetID(6013);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.BatchLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstPosInBatch]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstProcState]);
                            break;

                        case CEID.STS_Processing_InProcessToStopped:
                            p_CEID[(int)id].SetID(6014);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.BatchLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstPosInBatch]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstProcState]);
                            break;

                        case CEID.STS_Processing_InProcessToAborted:
                            p_CEID[(int)id].SetID(6015);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.BatchLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstPosInBatch]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstProcState]);
                            break;

                        case CEID.STS_Processing_InProcessToLost:
                            p_CEID[(int)id].SetID(6016);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.BatchLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstPosInBatch]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstProcState]);
                            break;

                        case CEID.STS_Processing_InProcessToSkipped:
                            p_CEID[(int)id].SetID(6017);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.BatchLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstPosInBatch]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstProcState]);
                            break;

                        case CEID.STS_Processing_InProcessToProcessingComplete:
                            p_CEID[(int)id].SetID(6018);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.BatchLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstPosInBatch]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstProcState]);
                            break;

                        case CEID.STS_Processing_InProcessToNeedProcessing:
                            p_CEID[(int)id].SetID(6019);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.BatchLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstPosInBatch]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstProcState]);
                            break;

                        case CEID.STS_Processing_NeedProcessingToProcessed:
                            p_CEID[(int)id].SetID(6020);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.BatchLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstPosInBatch]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstProcState]);
                            break;

                        case CEID.STS_Processing_NeedProcessingToRejected:
                            p_CEID[(int)id].SetID(6021);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.BatchLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstPosInBatch]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstProcState]);
                            break;

                        case CEID.STS_Processing_NeedProcessingToStopped:
                            p_CEID[(int)id].SetID(6022);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.BatchLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstPosInBatch]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstProcState]);
                            break;

                        case CEID.STS_Processing_NeedProcessingToAborted:
                            p_CEID[(int)id].SetID(6023);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.BatchLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstPosInBatch]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstProcState]);
                            break;

                        case CEID.STS_Processing_NeedProcessingToLost:
                            p_CEID[(int)id].SetID(6024);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.BatchLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstPosInBatch]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstProcState]);
                            break;

                        case CEID.STS_Processing_NeedProcessingToSkipped:
                            p_CEID[(int)id].SetID(6025);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.BatchLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstPosInBatch]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstProcState]);
                            break;

                        case CEID.STS_Processing_NeedProcessingToProcessingComplete:
                            p_CEID[(int)id].SetID(6026);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.BatchLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstPosInBatch]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstProcState]);
                            break;

                        case CEID.STS_Reading_NotConfirmedToConfirmed:
                            p_CEID[(int)id].SetID(6027);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.AcquiredID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstIDStatus]);
                            break;

                        case CEID.STS_Reading_NotConfirmedToWaitingForHost_ReadFailed:
                            p_CEID[(int)id].SetID(6028);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.AcquiredID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstIDStatus]);
                            break;

                        case CEID.STS_Reading_NotConfirmedToWaitingForHost:
                            p_CEID[(int)id].SetID(6029);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.AcquiredID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstIDStatus]);
                            break;

                        case CEID.STS_Reading_WaitingForHostToConfirmed:
                            p_CEID[(int)id].SetID(6030);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.AcquiredID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstIDStatus]);
                            break;

                        case CEID.STS_Reading_WaitingForHostToConfirmationFailed:
                            p_CEID[(int)id].SetID(6031);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.AcquiredID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstIDStatus]);
                            break;

                        case CEID.STS_SubstLoc_Occupied:
                            p_CEID[(int)id].SetID(6032);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocState]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstHistory]);
                            break;

                        case CEID.STS_SubstLoc_UnOccupied:
                            p_CEID[(int)id].SetID(6033);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocState]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstHistory]);
                            break;

                        case CEID.STS_BatchLoc_Occupied:
                            p_CEID[(int)id].SetID(6034);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.BatchLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.BatchLocState]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstPosInBatch]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstHistory]);
                            break;

                        case CEID.STS_BatchLoc_UnOccupied:
                            p_CEID[(int)id].SetID(6035);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.BatchLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.BatchLocState]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstPosInBatch]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstHistory]);
                            break;

                        case CEID.CJ_NoStateToQueued:
                            p_CEID[(int)id].SetID(7001);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CtrlJobID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CtrlJobState]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.QueueAvailableSpace]);
                            break;

                        case CEID.CJ_QueuedToNoState:
                            p_CEID[(int)id].SetID(7002);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CtrlJobID]);
                            break;

                        case CEID.CJ_QueuedToSelected:
                            p_CEID[(int)id].SetID(7003);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CtrlJobID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CtrlJobState]);
                            break;

                        case CEID.CJ_SelectedToQueued:
                            p_CEID[(int)id].SetID(7004);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CtrlJobID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CtrlJobState]);
                            break;

                        case CEID.CJ_SelectedToExecuting:
                            p_CEID[(int)id].SetID(7005);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CtrlJobID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CtrlJobState]);
                            break;

                        case CEID.CJ_SelectedToWaitingForStart:
                            p_CEID[(int)id].SetID(7006);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CtrlJobID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CtrlJobState]);
                            break;

                        case CEID.CJ_WaitingForStartToExecuting:
                            p_CEID[(int)id].SetID(7007);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CtrlJobID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CtrlJobState]);
                            break;

                        case CEID.CJ_ExecutingToPaused:
                            p_CEID[(int)id].SetID(7008);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CtrlJobID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CtrlJobState]);
                            break;

                        case CEID.CJ_PausedToExecuting:
                            p_CEID[(int)id].SetID(7009);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CtrlJobID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CtrlJobState]);
                            break;

                        case CEID.CJ_ExecutingToCompleted:
                            p_CEID[(int)id].SetID(7010);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CtrlJobID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CtrlJobState]);
                            break;

                        case CEID.CJ_ActiveToStopped:
                            p_CEID[(int)id].SetID(7011);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CtrlJobID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CtrlJobState]);
                            break;

                        case CEID.CJ_ActiveToAborted:
                            p_CEID[(int)id].SetID(7012);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CtrlJobID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CtrlJobState]);
                            break;

                        case CEID.CJ_CompletedToNoState:
                            p_CEID[(int)id].SetID(7013);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CtrlJobID]);
                            break;

                        case CEID.AlarmSet:
                            p_CEID[(int)id].SetID(10000);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.AlarmID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.ProcessState]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.ALCD]);
                            break;

                        case CEID.AlarmClear:
                            p_CEID[(int)id].SetID(20000);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.AlarmID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.ProcessState]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.ALCD]);
                            break;

                        case CEID.EventLimit:
                            p_CEID[(int)id].SetID(30000);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.EventLimit]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LimitVariable]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.TransitionType]);
                            break;

                        case CEID.CONTROL_STATE_CHANGED_Off_Line:
                            p_CEID[(int)id].SetID(1001);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.ControlState]);
                            break;

                        case CEID.CONTROL_STATE_CHANGED_Local:
                            p_CEID[(int)id].SetID(1002);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.ControlState]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_Insert_Mode]);
                            break;

                        case CEID.CONTROL_STATE_CHANGED_Remote:
                            p_CEID[(int)id].SetID(1003);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.ControlState]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_Insert_Mode]);
                            break;

                        case CEID.EQUIPMENT_PROCESS_STATE_CHANGED_INIT_TO_IDLE:
                            p_CEID[(int)id].SetID(1101);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.ProcessState]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PreviousProcessState]);
                            break;

                        case CEID.EQUIPMENT_PROCESS_STATE_CHANGED_IDLE_TO_RUN:
                            p_CEID[(int)id].SetID(1102);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.ProcessState]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PreviousProcessState]);
                            break;

                        case CEID.EQUIPMENT_PROCESS_STATE_CHANGED_RUN_TO_IDLE:
                            p_CEID[(int)id].SetID(1103);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.ProcessState]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PreviousProcessState]);
                            break;

                        case CEID.FOUP_READY_TO_LOAD:
                            p_CEID[(int)id].SetID(2001);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_Status]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            break;

                        case CEID.FOUP_ARRIVED:
                            p_CEID[(int)id].SetID(2002);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_Status]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            break;

                        case CEID.FOUP_READY_TO_UNLOAD:
                            p_CEID[(int)id].SetID(2003);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            break;

                        case CEID.FOUP_REMOVED:
                            p_CEID[(int)id].SetID(2004);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_Status]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            break;

                        case CEID.FOUP_ID_READ:
                            p_CEID[(int)id].SetID(2101);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_Status]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            break;

                        case CEID.FOUP_ID_READ_FAILED:
                            p_CEID[(int)id].SetID(2102);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_Status]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            break;

                        case CEID.FOUP_ID_VERIFIED:
                            p_CEID[(int)id].SetID(2103);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_Status]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            break;

                        case CEID.FOUP_SLOTMAP_READ:
                            p_CEID[(int)id].SetID(2201);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SlotMap]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            break;

                        case CEID.FOUP_SLOTMAP_READ_FAILED:
                            p_CEID[(int)id].SetID(2202);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SlotMap]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            break;

                        case CEID.FOUP_DATA_COLLECT:
                            p_CEID[(int)id].SetID(2203);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_Status]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PP_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_Data]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_Process_Time]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            break;

                        case CEID.PROCESSING_SETUP:
                            p_CEID[(int)id].SetID(2301);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_Status]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PP_ID]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_PP_ID]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_Type]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_Wafer_Qty]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_TPWC]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            break;

                        case CEID.PROCESSING_START:
                            p_CEID[(int)id].SetID(2302);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_Status]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PP_ID]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_PP_ID]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_Type]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_Wafer_Qty]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_TPWC]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            break;

                        case CEID.PROCESSING_END:
                            p_CEID[(int)id].SetID(2303);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_Status]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PP_ID]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_PP_ID]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_Type]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_Wafer_Qty]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_TPWC]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            break;

                        case CEID.PROCESSING_ABORT:
                            p_CEID[(int)id].SetID(2304);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_Status]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PP_ID]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_PP_ID]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_Type]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_Wafer_Qty]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_TPWC]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            break;

                        case CEID.PROCESSING_PAUSE:
                            p_CEID[(int)id].SetID(2305);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_Status]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PP_ID]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_PP_ID]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_Type]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_Wafer_Qty]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_TPWC]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            break;

                        case CEID.PROCESSING_RESUME:
                            p_CEID[(int)id].SetID(2306);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_Status]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PP_ID]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_PP_ID]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_Type]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_Wafer_Qty]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_TPWC]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            break;

                        case CEID.PROCESSING_STOP:
                            p_CEID[(int)id].SetID(2307);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_Status]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PP_ID]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_PP_ID]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_Type]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_Wafer_Qty]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_TPWC]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            break;

                        case CEID.PROCESSING_CANCEL:
                            p_CEID[(int)id].SetID(2308);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_Status]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PP_ID]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_PP_ID]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_Type]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_Wafer_Qty]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_TPWC]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            break;

                        case CEID.WAFER_PROCESS_END:
                            p_CEID[(int)id].SetID(2401);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Wafer_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Wafer_Status]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Slot_Number]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PP_ID]);
                            break;

                        case CEID.WAFER_PROCESS_START:
                            p_CEID[(int)id].SetID(2402);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Wafer_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Wafer_Status]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Slot_Number]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PP_ID]);
                            break;

                        case CEID.WAFER_DATA_COLLECT:
                            p_CEID[(int)id].SetID(2403);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Wafer_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Wafer_Status]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Data_WaferMass]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Data_WaferWeight]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Data_Temperature]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Data_TempTrend]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Data_Pressure]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Data_Humidity]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Slot_Number]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Measurement_Loadcell_Value]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Measurement_Pressure_Value]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Measurement_Temperature_Value]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Measurement_Humidity_Value]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PRJobID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PP_ID]);
                            break;

                        case CEID.CHECK_WAFER_DATA_COLLECT:
                            p_CEID[(int)id].SetID(2404);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Check_Data_WaferMass]);
                            //p_CEID[(int)id].AddVID(p_VID[(int)VID.Data_WaferWeight]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Check_Data_Temperature]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Check_Data_Pressure]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Check_Data_Humidity]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Measurement_Loadcell_Value]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Measurement_Pressure_Value]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Measurement_Temperature_Value]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Measurement_Humidity_Value]);

                            break;

                        case CEID.WAFER_PROCESS_PART_TIME:
                            p_CEID[(int)id].SetID(2405);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Wafer_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Slot_Number]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.ActionList]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLotID]);
                            break;

                        //case CEID.WAFER_NG:                           
                        //    p_CEID[(int)id].SetID(2402);
                        //    p_CEID[(int)id].AddVID(p_VID[(int)VID.Wafer_ID]);
                        //    p_CEID[(int)id].AddVID(p_VID[(int)VID.Wafer_Status]);
                        //    break;
                        //case CEID.WAFERID_READ:                         
                        //    p_CEID[(int)id].SetID(2403);
                        //    p_CEID[(int)id].AddVID(p_VID[(int)VID.Wafer_ID]);
                        //    p_CEID[(int)id].AddVID(p_VID[(int)VID.Wafer_Status]);
                        //    break;

                        case CEID.WAFER_IN_TO_FOUP:
                            p_CEID[(int)id].SetID(2501);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Wafer_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Wafer_Status]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Slot_Number]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLotID]);
                            break;

                        case CEID.WAFER_OUT_OF_FOUP:
                            p_CEID[(int)id].SetID(2502);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Wafer_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Wafer_Status]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Slot_Number]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLotID]);
                            break;

                        case CEID.MODULE_WAFER_RECEIVED:
                            p_CEID[(int)id].SetID(2601);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Module_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Wafer_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Wafer_Status]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Slot_Number]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLotID]);
                            break;

                        case CEID.MODULE_WAFER_PROCESS_START:
                            p_CEID[(int)id].SetID(2602);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Module_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Wafer_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Wafer_Status]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Slot_Number]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLotID]);
                            break;

                        case CEID.MODULE_WAFER_PROCESS_END:
                            p_CEID[(int)id].SetID(2603);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Module_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Wafer_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Wafer_Status]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Slot_Number]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLotID]);
                            break;

                        case CEID.MODULE_WAFER_REMOVED:
                            p_CEID[(int)id].SetID(2604);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Port_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Foup_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Lot_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Module_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Wafer_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Wafer_Status]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.Slot_Number]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PortID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.LocationID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.CarrierID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLocID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.SubstLotID]);
                            break;

                        case CEID.PPID_CHANGE:
                            p_CEID[(int)id].SetID(2701);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PP_BODY]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PP_Change_Status]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PP_Change_Name]);
                            break;

                        case CEID.PPID_SELECT:
                            p_CEID[(int)id].SetID(2702);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PP_ID]);
                            break;

                        case CEID.PPBODY_DOWNLOAD:
                            p_CEID[(int)id].SetID(2703);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PP_ID]);
                            break;

                        case CEID.PPBODY_UPLOAD:
                            p_CEID[(int)id].SetID(2704);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PP_ID]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.PP_BODY]);
                            break;

                        case CEID.WBS1_REVISE_VALUE:
                            p_CEID[(int)id].SetID(2802);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.WBS1_Revise_X_Value]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.WBS1_Revise_Y_Value]);
                            break;

                        case CEID.MLC_REVISE_VALUE:
                            p_CEID[(int)id].SetID(2803);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.MLC_Revise_X_Value]);
                            p_CEID[(int)id].AddVID(p_VID[(int)VID.MLC_Revise_Y_Value]);
                            break;
                    }
                }

            }
        }
        //---------------------------------------------------------------------------
        public void CreateVID()
        {
            foreach (VID id in Enum.GetValues(typeof(VID)))
            {
                if (id == VID.Num) break;
                p_VID[(int)id] = new C_VIDInfo(id.ToString());
                switch (id)
                {
                    case VID.Clock: p_VID[(int)id].SetID(1); break;
                    case VID.ALCD: p_VID[(int)id].SetID(2); break;
                    case VID.AlarmSet: p_VID[(int)id].SetID(3); break;
                    case VID.ControlState: p_VID[(int)id].SetID(4); break;
                    case VID.EventsEnabled: p_VID[(int)id].SetID(5); break;
                    case VID.ProcessState: p_VID[(int)id].SetID(6); break;
                    case VID.PreviousProcessState: p_VID[(int)id].SetID(7); break;
                    case VID.AlarmsEnabled: p_VID[(int)id].SetID(8); break;
                    case VID.SpoolCountActual: p_VID[(int)id].SetID(11); break;
                    case VID.SpoolCountTotal: p_VID[(int)id].SetID(12); break;
                    case VID.SpoolFullTime: p_VID[(int)id].SetID(13); break;
                    case VID.MDLN: p_VID[(int)id].SetID(14); break;
                    case VID.SOFTREV: p_VID[(int)id].SetID(15); break;
                    case VID.SpoolStartTime: p_VID[(int)id].SetID(16); break;
                    case VID.SpoolStatus: p_VID[(int)id].SetID(17); break;
                    case VID.SpoolFull: p_VID[(int)id].SetID(18); break;
                    case VID.AlarmID: p_VID[(int)id].SetID(24); break;
                    case VID.ChangedECID: p_VID[(int)id].SetID(25); break;
                    case VID.EventLimit: p_VID[(int)id].SetID(26); break;
                    case VID.LimitVariable: p_VID[(int)id].SetID(27); break;
                    case VID.OperatorCommand: p_VID[(int)id].SetID(28); break;
                    case VID.PPChangeName: p_VID[(int)id].SetID(29); break;
                    case VID.PPChangeStatus: p_VID[(int)id].SetID(30); break;
                    case VID.PPError: p_VID[(int)id].SetID(31); break;
                    case VID.TransitionType: p_VID[(int)id].SetID(32); break;
                    case VID.PortID: p_VID[(int)id].SetID(33); break;
                    case VID.PreviousControlState: p_VID[(int)id].SetID(34); break;
                    case VID.CommState: p_VID[(int)id].SetID(35); break;
                    case VID.PreviousCommState: p_VID[(int)id].SetID(36); break;
                    case VID.PJ_EventName: p_VID[(int)id].SetID(4001); break;
                    case VID.PJ_PauseEvent: p_VID[(int)id].SetID(4002); break;
                    case VID.PJQueueMaxSpace: p_VID[(int)id].SetID(4003); break;
                    case VID.PRJobID: p_VID[(int)id].SetID(4004); break;
                    case VID.PRJobIDList: p_VID[(int)id].SetID(4005); break;
                    case VID.PRJobList: p_VID[(int)id].SetID(4006); break;
                    case VID.PRJobPreviousState: p_VID[(int)id].SetID(4007); break;
                    case VID.PRJobSpace: p_VID[(int)id].SetID(4008); break;
                    case VID.PRJobState: p_VID[(int)id].SetID(4009); break;
                    case VID.PRMtlNameList: p_VID[(int)id].SetID(4010); break;
                    case VID.PRMtlType: p_VID[(int)id].SetID(4011); break;
                    case VID.PRProcessStart: p_VID[(int)id].SetID(4012); break;
                    case VID.PRRecipeMethod: p_VID[(int)id].SetID(4013); break;
                    case VID.RecID: p_VID[(int)id].SetID(4014); break;
                    case VID.RecVariableList: p_VID[(int)id].SetID(4015); break;
                    case VID.AccessMode: p_VID[(int)id].SetID(5001); break;
                    case VID.AvailPartitionCapacity: p_VID[(int)id].SetID(5002); break;
                    case VID.BufferCapacityList: p_VID[(int)id].SetID(5003); break;
                    case VID.BufferPartitionInfo: p_VID[(int)id].SetID(5004); break;
                    case VID.CarrierAccessingStatus: p_VID[(int)id].SetID(5005); break;
                    case VID.CarrierID: p_VID[(int)id].SetID(5006); break;
                    case VID.CarrierIDStatus: p_VID[(int)id].SetID(5007); break;
                    case VID.CarrierLocationMatrix: p_VID[(int)id].SetID(5008); break;
                    case VID.CMS_EventName: p_VID[(int)id].SetID(5009); break;
                    case VID.LoadPortReservationState: p_VID[(int)id].SetID(5010); break;
                    case VID.LoadPortReservationStateList: p_VID[(int)id].SetID(5011); break;
                    case VID.LocationID: p_VID[(int)id].SetID(5012); break;
                    case VID.PartitionCapacity: p_VID[(int)id].SetID(5013); break;
                    case VID.PartitionID: p_VID[(int)id].SetID(5014); break;
                    case VID.PartitionType: p_VID[(int)id].SetID(5015); break;
                    case VID.PortAssociationState: p_VID[(int)id].SetID(5016); break;
                    case VID.PortAssociationStateList: p_VID[(int)id].SetID(5017); break;
                    case VID.PortStateInfo: p_VID[(int)id].SetID(5018); break;
                    case VID.PortStateInfoList: p_VID[(int)id].SetID(5019); break;
                    case VID.PortTransferState: p_VID[(int)id].SetID(5020); break;
                    case VID.PortTransferStateList: p_VID[(int)id].SetID(5021); break;
                    case VID.Reason: p_VID[(int)id].SetID(5022); break;
                    case VID.SlotMap: p_VID[(int)id].SetID(5023); break;
                    case VID.SlotMapStatus: p_VID[(int)id].SetID(5024); break;
                    case VID.UnAllocatedPartitionCapacity: p_VID[(int)id].SetID(5025); break;
                    case VID.AccessMode1: p_VID[(int)id].SetID(5201); break;
                    case VID.CarrierID1: p_VID[(int)id].SetID(5202); break;
                    case VID.LoadPortReservationState1: p_VID[(int)id].SetID(5204); break;
                    case VID.LocationID1: p_VID[(int)id].SetID(5205); break;
                    case VID.PortAssociationState1: p_VID[(int)id].SetID(5206); break;
                    case VID.PortID1: p_VID[(int)id].SetID(5207); break;
                    case VID.PortStateInfo1: p_VID[(int)id].SetID(5208); break;
                    case VID.PortTransferState1: p_VID[(int)id].SetID(5209); break;
                    case VID.AccessMode2: p_VID[(int)id].SetID(5211); break;
                    case VID.CarrierID2: p_VID[(int)id].SetID(5212); break;
                    case VID.LoadPortReservationState2: p_VID[(int)id].SetID(5214); break;
                    case VID.LocationID2: p_VID[(int)id].SetID(5215); break;
                    case VID.PortAssociationState2: p_VID[(int)id].SetID(5216); break;
                    case VID.PortID2: p_VID[(int)id].SetID(5217); break;
                    case VID.PortStateInfo2: p_VID[(int)id].SetID(5218); break;
                    case VID.PortTransferState2: p_VID[(int)id].SetID(5219); break;
                    case VID.BatchLocID: p_VID[(int)id].SetID(6001); break;
                    case VID.BatchLocState: p_VID[(int)id].SetID(6002); break;
                    case VID.BatchSubstIDMap: p_VID[(int)id].SetID(6003); break;
                    case VID.STS_EventName: p_VID[(int)id].SetID(6004); break;
                    case VID.SubstBatchLocID: p_VID[(int)id].SetID(6005); break;
                    case VID.SubstDestination: p_VID[(int)id].SetID(6006); break;
                    case VID.SubstHistory: p_VID[(int)id].SetID(6007); break;
                    case VID.SubstID: p_VID[(int)id].SetID(6008); break;
                    case VID.SubstIDStatus: p_VID[(int)id].SetID(6009); break;
                    case VID.SubstLocID: p_VID[(int)id].SetID(6010); break;
                    case VID.SubstLocState: p_VID[(int)id].SetID(6011); break;
                    case VID.SubstLocSubstID: p_VID[(int)id].SetID(6012); break;
                    case VID.SubstLotID: p_VID[(int)id].SetID(6013); break;
                    case VID.SubstMtrlStatus: p_VID[(int)id].SetID(6014); break;
                    case VID.SubstPosInBatch: p_VID[(int)id].SetID(6015); break;
                    case VID.SubstProcState: p_VID[(int)id].SetID(6016); break;
                    case VID.SubstSource: p_VID[(int)id].SetID(6017); break;
                    case VID.SubstState: p_VID[(int)id].SetID(6018); break;
                    case VID.SubstSubstLocID: p_VID[(int)id].SetID(6019); break;
                    case VID.SubstType: p_VID[(int)id].SetID(6020); break;
                    case VID.SubstUsage: p_VID[(int)id].SetID(6021); break;
                    case VID.AcquiredID: p_VID[(int)id].SetID(6022); break;
                    case VID.AcquiredIDList: p_VID[(int)id].SetID(6023); break;
                    case VID.SubstIDList: p_VID[(int)id].SetID(6024); break;
                    case VID.SubstIDStatusList: p_VID[(int)id].SetID(6025); break;
                    case VID.SubstLotIDList: p_VID[(int)id].SetID(6026); break;
                    case VID.SubstMtrlStatusList: p_VID[(int)id].SetID(6027); break;
                    case VID.SubstSourceList: p_VID[(int)id].SetID(6028); break;
                    case VID.SubstDestinationList: p_VID[(int)id].SetID(6029); break;
                    case VID.SubstTypeList: p_VID[(int)id].SetID(6030); break;
                    case VID.SubstUsageList: p_VID[(int)id].SetID(6031); break;
                    case VID.SubstStateList: p_VID[(int)id].SetID(6032); break;
                    case VID.SubstProcStateList: p_VID[(int)id].SetID(6033); break;
                    case VID.SubstHistoryList: p_VID[(int)id].SetID(6034); break;
                    case VID.SubsBatchLocIDList: p_VID[(int)id].SetID(6035); break;
                    case VID.SubstPosInBatchList: p_VID[(int)id].SetID(6036); break;
                    case VID.SubstSubstLocIDList: p_VID[(int)id].SetID(6037); break;
                    case VID.SubstLocID1: p_VID[(int)id].SetID(6201); break;
                    case VID.SubstLocState1: p_VID[(int)id].SetID(6202); break;
                    case VID.SubstLocSubstID1: p_VID[(int)id].SetID(6203); break;
                    case VID.SubstLocID2: p_VID[(int)id].SetID(6211); break;
                    case VID.SubstLocState2: p_VID[(int)id].SetID(6212); break;
                    case VID.SubstLocSubstID2: p_VID[(int)id].SetID(6213); break;
                    case VID.SubstLocID3: p_VID[(int)id].SetID(6221); break;
                    case VID.SubstLocState3: p_VID[(int)id].SetID(6222); break;
                    case VID.SubstLocSubstID3: p_VID[(int)id].SetID(6223); break;
                    case VID.SubstLocID4: p_VID[(int)id].SetID(6231); break;
                    case VID.SubstLocState4: p_VID[(int)id].SetID(6232); break;
                    case VID.SubstLocSubstID4: p_VID[(int)id].SetID(6233); break;
                    case VID.SubstLocID5: p_VID[(int)id].SetID(6241); break;
                    case VID.SubstLocState5: p_VID[(int)id].SetID(6242); break;
                    case VID.SubstLocSubstID5: p_VID[(int)id].SetID(6243); break;
                    case VID.SubstLocID6: p_VID[(int)id].SetID(6251); break;
                    case VID.SubstLocState6: p_VID[(int)id].SetID(6252); break;
                    case VID.SubstLocSubstID6: p_VID[(int)id].SetID(6253); break;
                    case VID.CarrierInputSpec: p_VID[(int)id].SetID(7001); break;
                    case VID.CJ_EventName: p_VID[(int)id].SetID(7002); break;
                    case VID.CJPauseEvent: p_VID[(int)id].SetID(7003); break;
                    case VID.CtrlJobID: p_VID[(int)id].SetID(7004); break;
                    case VID.CtrlJobState: p_VID[(int)id].SetID(7005); break;
                    case VID.CurrentPRJob: p_VID[(int)id].SetID(7006); break;
                    case VID.DataCollectionPlan: p_VID[(int)id].SetID(7007); break;
                    case VID.MtrlOutByStatus: p_VID[(int)id].SetID(7008); break;
                    case VID.MtrlOutSpec: p_VID[(int)id].SetID(7009); break;
                    case VID.PRJobStatusList: p_VID[(int)id].SetID(7010); break;
                    case VID.ProcessingCtrlSpec: p_VID[(int)id].SetID(7011); break;
                    case VID.ProcessOrderMgmt: p_VID[(int)id].SetID(7012); break;
                    case VID.QueueAvailableSpace: p_VID[(int)id].SetID(7013); break;
                    case VID.QueuedCJobs: p_VID[(int)id].SetID(7014); break;
                    case VID.StartMethod: p_VID[(int)id].SetID(7015); break;

                    case VID.PP_ID: p_VID[(int)id].SetID(10001); break;
                    case VID.PP_BODY: p_VID[(int)id].SetID(10002); break;
                    case VID.PP_Change_Status: p_VID[(int)id].SetID(10003); break;
                    case VID.PP_Change_Name: p_VID[(int)id].SetID(10004); break;
                    case VID.Foup_ID: p_VID[(int)id].SetID(10011); break;
                    case VID.Foup_Status: p_VID[(int)id].SetID(10012); break;
                    case VID.Port_ID: p_VID[(int)id].SetID(10021); break;
                    case VID.Port_Status: p_VID[(int)id].SetID(10022); break;
                    case VID.Lot_ID: p_VID[(int)id].SetID(10051); break;
                    case VID.Lot_Status: p_VID[(int)id].SetID(10052); break;
                    case VID.Lot_PP_ID: p_VID[(int)id].SetID(10053); break;
                    case VID.Lot_Type: p_VID[(int)id].SetID(10054); break;
                    case VID.Lot_Wafer_Qty: p_VID[(int)id].SetID(10055); break;
                    case VID.Lot_TPWC: p_VID[(int)id].SetID(10056); break;
                    case VID.Lot_Data: p_VID[(int)id].SetID(10057); break;
                    case VID.Lot_Process_Time: p_VID[(int)id].SetID(10058); break;
                    case VID.Slot_Number: p_VID[(int)id].SetID(10071); break;
                    case VID.Slot_Map_Data: p_VID[(int)id].SetID(10072); break;
                    case VID.Wafer_ID: p_VID[(int)id].SetID(10081); break;
                    case VID.Wafer_Status: p_VID[(int)id].SetID(10082); break;
                    case VID.Wafer_Data: p_VID[(int)id].SetID(10083); break;
                    case VID.Data_WaferMass: p_VID[(int)id].SetID(10084); break;
                    case VID.Data_WaferWeight: p_VID[(int)id].SetID(10085); break;
                    case VID.Data_Temperature: p_VID[(int)id].SetID(10086); break;
                    case VID.Data_TempTrend: p_VID[(int)id].SetID(10087); break;
                    case VID.Data_Pressure: p_VID[(int)id].SetID(10088); break;
                    case VID.Data_Humidity: p_VID[(int)id].SetID(10089); break;
                    case VID.Module_ID: p_VID[(int)id].SetID(10091); break;
                    case VID.Module_Status: p_VID[(int)id].SetID(10092); break;
                    case VID.Foup_Insert_Mode: p_VID[(int)id].SetID(10101); break;
                    case VID.Check_Data_WaferMass: p_VID[(int)id].SetID(10111); break;
                    case VID.Check_Data_Temperature: p_VID[(int)id].SetID(10112); break;
                    case VID.Check_Data_Pressure: p_VID[(int)id].SetID(10113); break;
                    case VID.Check_Data_Humidity: p_VID[(int)id].SetID(10114); break;

                    case VID.WBS1_Peltier_Current_1: p_VID[(int)id].SetID(11001); break;
                    case VID.WBS1_Peltier_Current_2: p_VID[(int)id].SetID(11002); break;
                    case VID.WBS1_Peltier_Current_3: p_VID[(int)id].SetID(11003); break;
                    case VID.WBS1_Peltier_Current_4: p_VID[(int)id].SetID(11004); break;
                    case VID.WBS1_Peltier_Temperature_1: p_VID[(int)id].SetID(11020); break;
                    case VID.WBS1_Peltier_Temperature_2: p_VID[(int)id].SetID(11021); break;
                    case VID.WBS1_Peltier_Temperature_3: p_VID[(int)id].SetID(11022); break;
                    case VID.WBS1_Peltier_Temperature_4: p_VID[(int)id].SetID(11023); break;
                    case VID.MLC_Loadcell_Value: p_VID[(int)id].SetID(11030); break;
                    case VID.MLC_Pressure_Value: p_VID[(int)id].SetID(11031); break;
                    case VID.MLC_Temperature_Value: p_VID[(int)id].SetID(11032); break;
                    case VID.MLC_Humidity_Value: p_VID[(int)id].SetID(11033); break;
                    case VID.FFU_Fan1_RPM: p_VID[(int)id].SetID(11034); break;
                    case VID.FFU_Fan1_Pressure: p_VID[(int)id].SetID(11035); break;
                    case VID.FFU_Fan2_RPM: p_VID[(int)id].SetID(11036); break;
                    case VID.FFU_Fan2_Pressure: p_VID[(int)id].SetID(11037); break;
                    case VID.Main_PC_CPU_Temperature: p_VID[(int)id].SetID(11041); break;
                    case VID.Main_PC_Memory: p_VID[(int)id].SetID(11042); break;
                    case VID.Main_PC_C_Drive_Volume: p_VID[(int)id].SetID(11043); break;
                    case VID.Main_PC_D_Drive_Volume: p_VID[(int)id].SetID(11044); break;
                    case VID.MLC_Centering_X1_Motor_Position_Value: p_VID[(int)id].SetID(11046); break;
                    case VID.MLC_Centering_X2_Motor_Position_Value: p_VID[(int)id].SetID(11047); break;
                    case VID.MLC_Cap_OpenClose_Motor_Position_Value: p_VID[(int)id].SetID(11048); break;
                    case VID.Left_Foup_ID: p_VID[(int)id].SetID(11049); break;
                    case VID.Left_Foup_Lot_ID: p_VID[(int)id].SetID(11050); break;
                    case VID.Left_Foup_Recipe_Name: p_VID[(int)id].SetID(11051); break;
                    case VID.Right_Foup_ID: p_VID[(int)id].SetID(11052); break;
                    case VID.Right_Foup_Lot_ID: p_VID[(int)id].SetID(11053); break;
                    case VID.Right_Foup_Recipe_Name: p_VID[(int)id].SetID(11054); break;
                    case VID.Measurement_Loadcell_Value: p_VID[(int)id].SetID(11055); break;
                    case VID.Measurement_Pressure_Value: p_VID[(int)id].SetID(11056); break;
                    case VID.Measurement_Temperature_Value: p_VID[(int)id].SetID(11057); break;
                    case VID.Measurement_Humidity_Value: p_VID[(int)id].SetID(11058); break;
                    case VID.Measurement_Wafer_ID: p_VID[(int)id].SetID(11059); break;
                    case VID.Robot_Arm_Up_Wafer_ID: p_VID[(int)id].SetID(11060); break;
                    case VID.Robot_Arm_Down_Wafer_ID: p_VID[(int)id].SetID(11061); break;
                    case VID.WBS1_Wafer_ID: p_VID[(int)id].SetID(11062); break;
                    case VID.MSC_Wafer_ID: p_VID[(int)id].SetID(11063); break;
                    case VID.WBS2_Wafer_ID: p_VID[(int)id].SetID(11064); break;
                    case VID.MLC_Wafer_ID: p_VID[(int)id].SetID(11065); break;
                    case VID.WBS1_Average_Temperature: p_VID[(int)id].SetID(11066); break;
                    case VID.MLC_Average_Pressure_Value: p_VID[(int)id].SetID(11069); break;
                    case VID.MLC_Average_Temperature_Value: p_VID[(int)id].SetID(11070); break;
                    case VID.MLC_Average_Humidity_Value: p_VID[(int)id].SetID(11071); break;
                    case VID.MES_MLC_LOT: p_VID[(int)id].SetID(11072); break;
                    case VID.MES_MLC_RECIPE: p_VID[(int)id].SetID(11073); break;
                    case VID.MES_MLC_SLOT: p_VID[(int)id].SetID(11074); break;
                    case VID.DI_Reset_SW: p_VID[(int)id].SetID(11100); break;
                    case VID.DI_EMG_Left_SW: p_VID[(int)id].SetID(11101); break;
                    case VID.DI_EMG_Right_SW: p_VID[(int)id].SetID(11102); break;
                    case VID.DI_By_Pass_SW: p_VID[(int)id].SetID(11103); break;
                    case VID.DI_Light_Curtain_Sensing_On_1: p_VID[(int)id].SetID(11104); break;
                    case VID.DI_Light_Curtain_Sensing_On_2: p_VID[(int)id].SetID(11105); break;
                    case VID.DI_Door_Safety_On: p_VID[(int)id].SetID(11106); break;
                    case VID.DI_Smog_Sensor_On: p_VID[(int)id].SetID(11107); break;
                    case VID.DI_Panel_Inner_Temp_Alarm: p_VID[(int)id].SetID(11108); break;
                    case VID.DI_Main_Air_Alarm: p_VID[(int)id].SetID(11109); break;
                    case VID.DI_Main_Vacuum_Air_Alarm: p_VID[(int)id].SetID(11110); break;
                    case VID.DI_Main_N2_Alarm: p_VID[(int)id].SetID(11111); break;
                    case VID.DI_PIO1_Valid: p_VID[(int)id].SetID(11112); break;
                    case VID.DI_PIO1_CS0: p_VID[(int)id].SetID(11113); break;
                    case VID.DI_PIO1_CS1: p_VID[(int)id].SetID(11114); break;
                    case VID.DI_PIO1_Am_AVBL: p_VID[(int)id].SetID(11115); break;
                    case VID.DI_PIO1_TR_REQ: p_VID[(int)id].SetID(11116); break;
                    case VID.DI_PIO1_Busy: p_VID[(int)id].SetID(11117); break;
                    case VID.DI_PIO1_Compt: p_VID[(int)id].SetID(11118); break;
                    case VID.DI_PIO1_Cont: p_VID[(int)id].SetID(11119); break;
                    case VID.DI_PIO2_Valid: p_VID[(int)id].SetID(11120); break;
                    case VID.DI_PIO2_CS0: p_VID[(int)id].SetID(11121); break;
                    case VID.DI_PIO2_CS1: p_VID[(int)id].SetID(11122); break;
                    case VID.DI_PIO2_Am_AVBL: p_VID[(int)id].SetID(11123); break;
                    case VID.DI_PIO2_TR_REQ: p_VID[(int)id].SetID(11124); break;
                    case VID.DI_PIO2_Busy: p_VID[(int)id].SetID(11125); break;
                    case VID.DI_PIO2_Compt: p_VID[(int)id].SetID(11126); break;
                    case VID.DI_PIO2_Cont: p_VID[(int)id].SetID(11127); break;
                    case VID.DI_WBS1_Chamber_Wafer_Vacuum_OK: p_VID[(int)id].SetID(11128); break;
                    case VID.DI_MSC_Chamber_Wafer_In: p_VID[(int)id].SetID(11129); break;
                    case VID.DI_WBS1_Chamber_Wafer_In: p_VID[(int)id].SetID(11130); break;
                    case VID.DI_WBS2_Chamber_Wafer_Vacuum_OK: p_VID[(int)id].SetID(11131); break;
                    case VID.DI_WBS2_Chamber_Wafer_In: p_VID[(int)id].SetID(11132); break;
                    case VID.DI_Ionizer1_Run_Stop_State: p_VID[(int)id].SetID(11133); break;
                    case VID.DI_Ionizer1_Alarm: p_VID[(int)id].SetID(11134); break;
                    case VID.DI_Ionizer2_Run_Stop_State: p_VID[(int)id].SetID(11135); break;
                    case VID.DI_Ionizer2_Alarm: p_VID[(int)id].SetID(11136); break;
                    case VID.DI_LoadPort_Left_N2_Out: p_VID[(int)id].SetID(11137); break;
                    case VID.DI_LoadPort_Right_N2_Out: p_VID[(int)id].SetID(11138); break;
                    case VID.DI_CDA_Flow_Alarm: p_VID[(int)id].SetID(11139); break;
                    case VID.DI_Vacuum_Flow_Alarm: p_VID[(int)id].SetID(11140); break;
                    case VID.DI_N2_Flow_Alarm: p_VID[(int)id].SetID(11141); break;
                    case VID.DI_Door1_Open_SW: p_VID[(int)id].SetID(11142); break;
                    case VID.DI_Door2_Open_SW: p_VID[(int)id].SetID(11143); break;
                    case VID.DI_MLC_Chamber_Wafer_In: p_VID[(int)id].SetID(11144); break;
                    case VID.DI_MLC_Chamber_Cap_Up: p_VID[(int)id].SetID(11145); break;
                    case VID.DI_MLC_Chamber_Cap_Down: p_VID[(int)id].SetID(11146); break;
                    case VID.DI_Peltier_1_Fan_Alarm: p_VID[(int)id].SetID(11147); break;
                    case VID.DI_Peltier_2_Fan_Alarm: p_VID[(int)id].SetID(11148); break;
                    case VID.DI_Peltier_3_Fan_Alarm: p_VID[(int)id].SetID(11149); break;
                    case VID.DI_Peltier_4_Fan_Alarm: p_VID[(int)id].SetID(11150); break;
                    case VID.DI_Peltier_5_Fan_Alarm: p_VID[(int)id].SetID(11151); break;
                    case VID.DI_Peltier_6_Fan_Alarm: p_VID[(int)id].SetID(11152); break;
                    case VID.DI_Peltier_7_Fan_Alarm: p_VID[(int)id].SetID(11153); break;
                    case VID.DI_Peltier_8_Fan_Alarm: p_VID[(int)id].SetID(11154); break;
                    case VID.DI_Peltier_9_Fan_Alarm: p_VID[(int)id].SetID(11155); break;
                    case VID.DI_Peltier_10_Fan_Alarm: p_VID[(int)id].SetID(11156); break;
                    case VID.DI_Peltier_11_Fan_Alarm: p_VID[(int)id].SetID(11157); break;
                    case VID.DI_Peltier_12_Fan_Alarm: p_VID[(int)id].SetID(11158); break;
                    case VID.DO_Main_N2_Sol_On: p_VID[(int)id].SetID(11161); break;
                    case VID.DO_Door_Lock_Open: p_VID[(int)id].SetID(11162); break;
                    case VID.DO_Chamber_Fan_On: p_VID[(int)id].SetID(11163); break;
                    case VID.DO_Reset_SW_Lamp: p_VID[(int)id].SetID(11164); break;
                    case VID.DO_Tower_Lamp_Red: p_VID[(int)id].SetID(11165); break;
                    case VID.DO_Tower_Lamp_Green: p_VID[(int)id].SetID(11166); break;
                    case VID.DO_Tower_Lamp_Blue: p_VID[(int)id].SetID(11167); break;
                    case VID.DO_Tower_Lamp_Yellow: p_VID[(int)id].SetID(11168); break;
                    case VID.DO_Tower_Lamp_Buzzer: p_VID[(int)id].SetID(11169); break;
                    case VID.DO_PIO1_Mode_Signal: p_VID[(int)id].SetID(11170); break;
                    case VID.DO_PIO1_Select_Signal: p_VID[(int)id].SetID(11171); break;
                    case VID.DO_PIO1_Go_Signal: p_VID[(int)id].SetID(11172); break;
                    case VID.DO_PIO2_Mode_Signal: p_VID[(int)id].SetID(11173); break;
                    case VID.DO_PIO2_Select_Signal: p_VID[(int)id].SetID(11174); break;
                    case VID.DO_PIO2_Go_Signal: p_VID[(int)id].SetID(11175); break;
                    case VID.DO_Peltier_1_MC_ON: p_VID[(int)id].SetID(11176); break;
                    case VID.DO_Peltier_2_MC_ON: p_VID[(int)id].SetID(11177); break;
                    case VID.DO_WBS1_Chamber_Wafer_Vacuum: p_VID[(int)id].SetID(11182); break;
                    case VID.DO_WBS2_Chamber_Wafer_Vacuum: p_VID[(int)id].SetID(11183); break;
                    case VID.DO_Ionizer_On_Off_Sol: p_VID[(int)id].SetID(11185); break;
                    case VID.DO_Ionizer_Power: p_VID[(int)id].SetID(11186); break;
                    case VID.DO_Ionizer1_Remote: p_VID[(int)id].SetID(11187); break;
                    case VID.DO_Ionizer2_Remote: p_VID[(int)id].SetID(11188); break;
                    case VID.DO_PIO1_L_REQ: p_VID[(int)id].SetID(11189); break;
                    case VID.DO_PIO1_U_REQ: p_VID[(int)id].SetID(11190); break;
                    case VID.DO_PIO1_VA: p_VID[(int)id].SetID(11191); break;
                    case VID.DO_PIO1_Ready: p_VID[(int)id].SetID(11192); break;
                    case VID.DO_PIO1_VS_0: p_VID[(int)id].SetID(11193); break;
                    case VID.DO_PIO1_VS_1: p_VID[(int)id].SetID(11194); break;
                    case VID.DO_PIO1_HO_Avaiable: p_VID[(int)id].SetID(11195); break;
                    case VID.DO_PIO1_ES: p_VID[(int)id].SetID(11196); break;
                    case VID.DO_PIO2_L_REQ: p_VID[(int)id].SetID(11197); break;
                    case VID.DO_PIO2_U_REQ: p_VID[(int)id].SetID(11198); break;
                    case VID.DO_PIO2_VA: p_VID[(int)id].SetID(11199); break;
                    case VID.DO_PIO2_Ready: p_VID[(int)id].SetID(11200); break;
                    case VID.DO_PIO2_VS_0: p_VID[(int)id].SetID(11201); break;
                    case VID.DO_PIO2_VS_1: p_VID[(int)id].SetID(11202); break;
                    case VID.DO_PIO2_HO_Avaiable: p_VID[(int)id].SetID(11203); break;
                    case VID.DO_PIO2_ES: p_VID[(int)id].SetID(11204); break;
                    case VID.LpmLeftLoadingTime: p_VID[(int)id].SetID(11205); break;
                    case VID.LpmLeftUnLoadingTime: p_VID[(int)id].SetID(11206); break;
                    case VID.LpmRightLoadingTime: p_VID[(int)id].SetID(11207); break;
                    case VID.LpmRightUnLoadingTime: p_VID[(int)id].SetID(11208); break;
                    case VID.ArmLpmLeftGetTime: p_VID[(int)id].SetID(11209); break;
                    case VID.ArmLpmLeftPutTime: p_VID[(int)id].SetID(11210); break;
                    case VID.ArmLpmRightGetTime: p_VID[(int)id].SetID(11211); break;
                    case VID.ArmLpmRigntPutTime: p_VID[(int)id].SetID(11212); break;
                    case VID.ArmWbs1GetTime: p_VID[(int)id].SetID(11213); break;
                    case VID.ArmWbs1PutTime: p_VID[(int)id].SetID(11214); break;
                    case VID.ArmMscGetTime: p_VID[(int)id].SetID(11215); break;
                    case VID.ArmMscPutTime: p_VID[(int)id].SetID(11216); break;
                    case VID.ArmWbs2GetTime: p_VID[(int)id].SetID(11217); break;
                    case VID.ArmWbs2PutTime: p_VID[(int)id].SetID(11218); break;
                    case VID.ArmMlcGetTime: p_VID[(int)id].SetID(11219); break;
                    case VID.ArmMlcPutTime: p_VID[(int)id].SetID(11220); break;
                    case VID.Wbs1ProcessTime: p_VID[(int)id].SetID(11221); break;
                    case VID.Wbs2ProcessTime: p_VID[(int)id].SetID(11222); break;
                    case VID.MlcProcessTime: p_VID[(int)id].SetID(11223); break;
                    case VID.MlcCalibrationTime: p_VID[(int)id].SetID(11224); break;
                    case VID.MlcZeroSetTime: p_VID[(int)id].SetID(11225); break;
                    case VID.MlcGetBalanceTime: p_VID[(int)id].SetID(11226); break;

                    case VID.ActionList: p_VID[(int)id].SetID(11300); break;

                    case VID.LpmToRobot_MoveStartTime: p_VID[(int)id].SetID(11301); break;
                    case VID.LpmToRobot_MoveFinishTime: p_VID[(int)id].SetID(11302); break;
                    case VID.RobotToWBS1_MoveStartTime: p_VID[(int)id].SetID(11303); break;
                    case VID.RobotToWBS1_MoveFinishTime: p_VID[(int)id].SetID(11304); break;
                    case VID.WBS1ToRobot_MoveStartTime: p_VID[(int)id].SetID(11305); break;
                    case VID.WBS1ToRobot_MoveFinishTime: p_VID[(int)id].SetID(11306); break;
                    case VID.RobotToWBS2_MoveStartTime: p_VID[(int)id].SetID(11307); break;
                    case VID.RobotToWBS2_MoveFinishTime: p_VID[(int)id].SetID(11308); break;
                    case VID.WBS2ToRobot_MoveStartTime: p_VID[(int)id].SetID(11309); break;
                    case VID.WBS2ToRobot_MoveFinishTime: p_VID[(int)id].SetID(11310); break;
                    case VID.RobotToMLC_MoveStartTime: p_VID[(int)id].SetID(11311); break;
                    case VID.RobotToMLC_MoveFinishTime: p_VID[(int)id].SetID(11312); break;
                    case VID.MLCToRobot_MoveStartTime: p_VID[(int)id].SetID(11313); break;
                    case VID.MLCToRobot_MoveFinishTime: p_VID[(int)id].SetID(11314); break;
                    case VID.RobotToLpm_MoveStartTime: p_VID[(int)id].SetID(11315); break;
                    case VID.RobotToLpm_MoveFinishTime: p_VID[(int)id].SetID(11316); break;
                    case VID.WBS1_ProcessStartTime: p_VID[(int)id].SetID(11317); break;
                    case VID.WBS1_ProcessFinishTime: p_VID[(int)id].SetID(11318); break;
                    case VID.WBS2_ProcessStartTime: p_VID[(int)id].SetID(11319); break;
                    case VID.WBS2_ProcessFinishTime: p_VID[(int)id].SetID(11320); break;
                    case VID.MLC_ProcessStartTime: p_VID[(int)id].SetID(11321); break;
                    case VID.MLC_ProcessFinishTime: p_VID[(int)id].SetID(11322); break;

                    case VID.WBS1_Revise_X_Value: p_VID[(int)id].SetID(11401); break;
                    case VID.WBS1_Revise_Y_Value: p_VID[(int)id].SetID(11402); break;
                    case VID.MLC_Revise_X_Value: p_VID[(int)id].SetID(11403); break;
                    case VID.MLC_Revise_Y_Value: p_VID[(int)id].SetID(11404); break;

                    //추가
                    case VID.O2_Sensor: p_VID[(int)id].SetID(11227); break;
                    case VID.LpmFrontN2Left_Value: p_VID[(int)id].SetID(11405); break;
                    case VID.LpmRearN2Left_Value: p_VID[(int)id].SetID(11406); break;
                    case VID.LpmFrontN2Right_Value: p_VID[(int)id].SetID(11407); break;
                    case VID.LpmRearN2Right_Value: p_VID[(int)id].SetID(11408); break;
                    case VID.LpmN2PurgePressureLeft: p_VID[(int)id].SetID(11409); break;
                    case VID.LpmN2ExhaustPressureLeft: p_VID[(int)id].SetID(11410); break;
                    case VID.LpmN2PurgePressureRight: p_VID[(int)id].SetID(11411); break;
                    case VID.LpmN2ExhaustPressureRight: p_VID[(int)id].SetID(11412); break;

                    //IO 추가
                    case VID.DI_Door3_Open_SW: p_VID[(int)id].SetID(11413); break;
                }
            }
        }
        #endregion
        //---------------------------------------------------------------------------
        private bool OnSendMessage(int ID)
        {
            int ceID = -1;
            for (int i = 0; i < p_CEID.Length; i++)
            {
                if (p_CEID[i].ID == ID)
                {
                    ceID = i;
                    break;
                }
            }

            long nReturn = 0;

            long nCount = p_CEID[ceID].GetVIDCount();

            long[] naVid = new long[nCount];
            string[] saValue = new string[nCount];

            for (int i = 0; i < nCount; i++)
            {
                naVid[i] = p_CEID[ceID].GetVID(i).ID;
                saValue[i] = p_CEID[ceID].GetVID(i).VALUE;
            }

            nReturn = m_XGem.GEMSetVariable(nCount, naVid, saValue);

            nReturn = m_XGem.GEMSetEvent(p_CEID[ceID].ID);

            return true;
        }
        public void updateTest(string[] test)
        {
            int nCount = 3;
            long[] naVid = new long[nCount];
            string[] saValue = new string[nCount];
            naVid[0] = 10001;
            naVid[1] = 10011;
            naVid[2] = 10021;
            saValue = test;

            m_XGem.GEMSetVariable(nCount, naVid, saValue);
        }

        //---------------------------------------------------------------------------
        public void SendS6F11_CONTROL_STATE_CHANGED_Off_Line()
        {
            int ID = (int)CEID.CONTROL_STATE_CHANGED_Off_Line;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)CONNECTION_MODE.OFFLINE_EQP));

            //p_SendList.Add((CEID)ID);

            GEMOffline();
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_CONTROL_STATE_CHANGED_Local()
        {
            int ID = (int)CEID.CONTROL_STATE_CHANGED_Local;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)CONNECTION_MODE.ONLINE));

            //p_SendList.Add((CEID)ID);

            GEMLocal();
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_CONTROL_STATE_CHANGED_Remote()
        {
            int ID = (int)CEID.CONTROL_STATE_CHANGED_Remote;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)CONNECTION_MODE.REMOTE));

            //p_SendList.Add((CEID)ID);

            GEMRemote();
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_EQUIPMENT_PROCESS_STATE_CHANGED_INIT_TO_IDLE()
        {
            int ID = (int)CEID.EQUIPMENT_PROCESS_STATE_CHANGED_INIT_TO_IDLE;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PROCESSING_STATE.IDLE));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", (int)PROCESSING_STATE.EMPTY));

            p_SendList.Add((CEID)ID);

            ProcessingState(((int)PROCESSING_STATE.IDLE).ToString());
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_EQUIPMENT_PROCESS_STATE_CHANGED_IDLE_TO_RUN()
        {
            int ID = (int)CEID.EQUIPMENT_PROCESS_STATE_CHANGED_IDLE_TO_RUN;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PROCESSING_STATE.PROCESSING));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", (int)PROCESSING_STATE.IDLE));

            p_SendList.Add((CEID)ID);

            ProcessingState(((int)PROCESSING_STATE.PROCESSING).ToString());
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_EQUIPMENT_PROCESS_STATE_CHANGED_RUN_TO_IDLE()
        {
            int ID = (int)CEID.EQUIPMENT_PROCESS_STATE_CHANGED_RUN_TO_IDLE;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PROCESSING_STATE.IDLE));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", (int)PROCESSING_STATE.PROCESSING));

            p_SendList.Add((CEID)ID);

            ProcessingState(((int)PROCESSING_STATE.IDLE).ToString());
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_FOUP_READY_TO_LOAD(LOADPORT_ID PortID)
        {
            int ID = (int)CEID.FOUP_READY_TO_LOAD;

            if ((Status.CMSStatus._TransferStateChanged.LP1_State == (int)PORT_STATE.PORT_READY_TO_LOAD && PortID == LOADPORT_ID.LEFT) ||
                (Status.CMSStatus._TransferStateChanged.LP2_State == (int)PORT_STATE.PORT_READY_TO_LOAD && PortID == LOADPORT_ID.RIGHT)) return;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", (int)PORT_STATE.PORT_READY_TO_LOAD));
            p_CEID[ID].SetVIDValue(2, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(3, PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");

            p_SendList.Add((CEID)ID);

            CMSSetReadyToLoad(PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_FOUP_ARRIVED(LOADPORT_ID PortID)
        {
            int ID = (int)CEID.FOUP_ARRIVED;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", (int)PORT_STATE.PORT_ARRIVED));
            p_CEID[ID].SetVIDValue(2, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(3, PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");

            p_SendList.Add((CEID)ID);
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_FOUP_READY_TO_UNLOAD(LOADPORT_ID PortID, string FoupID)
        {
            int ID = (int)CEID.FOUP_READY_TO_UNLOAD;

            if ((Status.CMSStatus._TransferStateChanged.LP1_State == (int)PORT_STATE.PORT_READY_TO_UNLOAD && PortID == LOADPORT_ID.LEFT) ||
                (Status.CMSStatus._TransferStateChanged.LP2_State == (int)PORT_STATE.PORT_READY_TO_UNLOAD && PortID == LOADPORT_ID.RIGHT)) return;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", FoupID));
            p_CEID[ID].SetVIDValue(2, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(3, PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");
            p_CEID[ID].SetVIDValue(4, FoupID);

            p_SendList.Add((CEID)ID);

            CMSSetReadyToUnload(PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_FOUP_REMOVED(LOADPORT_ID PortID, string FoupID)
        {
            int ID = (int)CEID.FOUP_REMOVED;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", FoupID));
            p_CEID[ID].SetVIDValue(2, string.Format("{0}", (int)PORT_STATE.PORT_REMOVE));
            p_CEID[ID].SetVIDValue(3, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(4, PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");
            p_CEID[ID].SetVIDValue(5, FoupID);

            p_SendList.Add((CEID)ID);

            CMSDeleteCarrierInfo(FoupID);
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_FOUP_ID_READ(LOADPORT_ID PortID, string FoupID)
        {
            int ID = (int)CEID.FOUP_ID_READ;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", FoupID));
            p_CEID[ID].SetVIDValue(2, string.Format("{0}", (int)FOUP_STATUS.READ));
            p_CEID[ID].SetVIDValue(3, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(4, PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");
            p_CEID[ID].SetVIDValue(5, FoupID);

            p_SendList.Add((CEID)ID);

            CMSSetCarrierID(PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2", FoupID, 0);
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_FOUP_ID_READ_FAILED(LOADPORT_ID PortID, string FoupID)
        {
            int ID = (int)CEID.FOUP_ID_READ_FAILED;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", FoupID));
            p_CEID[ID].SetVIDValue(2, string.Format("{0}", (int)FOUP_STATUS.READING_FAIL));
            p_CEID[ID].SetVIDValue(3, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(4, PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");
            p_CEID[ID].SetVIDValue(5, FoupID);

            p_SendList.Add((CEID)ID);

            CMSSetCarrierID(PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2", FoupID, 0);
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_FOUP_ID_VERIFIED(LOADPORT_ID PortID, string FoupID)
        {
            int ID = (int)CEID.FOUP_ID_VERIFIED;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", FoupID));
            p_CEID[ID].SetVIDValue(2, string.Format("{0}", (int)FOUP_STATUS.VERIFIED));
            p_CEID[ID].SetVIDValue(3, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(4, PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");
            p_CEID[ID].SetVIDValue(5, FoupID);

            p_SendList.Add((CEID)ID);

            CMSSetCarrierID(PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2", FoupID, 0);
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_FOUP_SLOTMAP_READ(LOADPORT_ID PortID, string FoupID, string Slot_Map_Data)
        {
            int ID = (int)CEID.FOUP_SLOTMAP_READ;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", FoupID));
            SetSlotMap(Slot_Map_Data);
            p_CEID[ID].SetVIDValue(3, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(4, PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");
            p_CEID[ID].SetVIDValue(5, FoupID);

            p_SendList.Add((CEID)ID);

            CMSSlotMap(PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2", Slot_Map_Data, FoupID, 0);
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_FOUP_SLOTMAP_READ_FAILED(LOADPORT_ID PortID, string FoupID, string Slot_Map_Data)
        {
            int ID = (int)CEID.FOUP_SLOTMAP_READ_FAILED;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", FoupID));
            SetSlotMap(Slot_Map_Data);
            p_CEID[ID].SetVIDValue(3, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(4, PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");
            p_CEID[ID].SetVIDValue(5, FoupID);

            p_SendList.Add((CEID)ID);

            CMSSlotMap(PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2", Slot_Map_Data, FoupID, 1);
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_FOUP_DATA_COLLECT(LOADPORT_ID PortID, string FoupID, string LotID, string LotPPID, byte[] DataArray, DateTime LotProcessTime)
        {
            int ID = (int)CEID.FOUP_DATA_COLLECT;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", FoupID));
            p_CEID[ID].SetVIDValue(2, string.Format("{0}", LotID));
            p_CEID[ID].SetVIDValue(3, string.Format("{0}", LOT_STATUS.PROCESSING_COMPLETED));
            p_CEID[ID].SetVIDValue(4, string.Format("{0}", LotPPID));
            p_CEID[ID].SetVIDValue(5, string.Format("{0}", DataArray));
            //p_CEID[ID].SetVIDValue(VID.Lot_Data, string.Format("{0}", Encoding.Default.GetString(DataArray)));
            p_CEID[ID].SetVIDValue(6, string.Format("{0}", LotProcessTime));
            p_CEID[ID].SetVIDValue(7, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(8, PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");
            p_CEID[ID].SetVIDValue(9, FoupID);

            p_SendList.Add((CEID)ID);
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_PROCESSING_SETUP(LOADPORT_ID PortID, string FoupID, string LotID, string LotPPID/*, LOT_TYPE Lot_Type, int Lot_Wafer_Qty, int Lot_TPWC*/)
        {
            int ID = (int)CEID.PROCESSING_SETUP;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", FoupID));
            p_CEID[ID].SetVIDValue(2, string.Format("{0}", LotID));
            p_CEID[ID].SetVIDValue(3, string.Format("{0}", (int)LOT_STATUS.SETUP));
            p_CEID[ID].SetVIDValue(4, string.Format("{0}", LotPPID));
            //p_CEID[ID].SetVIDValue(VID.Lot_Type, string.Format("{0}", (int)Lot_Type));
            //p_CEID[ID].SetVIDValue(VID.Lot_Wafer_Qty, string.Format("{0}", Lot_Wafer_Qty));
            //p_CEID[ID].SetVIDValue(VID.Lot_TPWC, string.Format("{0}", Lot_TPWC));
            p_CEID[ID].SetVIDValue(5, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(6, PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");
            p_CEID[ID].SetVIDValue(7, FoupID);

            p_SendList.Add((CEID)ID);
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_PROCESSING_START(LOADPORT_ID PortID, string FoupID, string LotID, string LotPPID/*, LOT_TYPE Lot_Type, int Lot_Wafer_Qty, int Lot_TPWC*/)
        {
            int ID = (int)CEID.PROCESSING_START;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", FoupID));
            p_CEID[ID].SetVIDValue(2, string.Format("{0}", LotID));
            p_CEID[ID].SetVIDValue(3, string.Format("{0}", (int)LOT_STATUS.PROCESSING_START));
            p_CEID[ID].SetVIDValue(4, string.Format("{0}", LotPPID));
            //p_CEID[ID].SetVIDValue(VID.Lot_Type, string.Format("{0}", (int)Lot_Type));
            //p_CEID[ID].SetVIDValue(VID.Lot_Wafer_Qty, string.Format("{0}", Lot_Wafer_Qty));
            //p_CEID[ID].SetVIDValue(VID.Lot_TPWC, string.Format("{0}", Lot_TPWC));
            p_CEID[ID].SetVIDValue(5, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(6, PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");
            p_CEID[ID].SetVIDValue(7, FoupID);

            p_SendList.Add((CEID)ID);
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_PROCESSING_END(/*LOADPORT_ID PortID, string FoupID, string LotID, string LotPPID, LOT_TYPE Lot_Type, int Lot_Wafer_Qty, int Lot_TPWC*/)
        {
            int ID = (int)CEID.PROCESSING_END;

            //p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PortID));
            //p_CEID[ID].SetVIDValue(1, string.Format("{0}", FoupID));
            //p_CEID[ID].SetVIDValue(2, string.Format("{0}", LotID));
            //p_CEID[ID].SetVIDValue(3, string.Format("{0}", (int)LOT_STATUS.PROCESSING_COMPLETED));
            //p_CEID[ID].SetVIDValue(4, string.Format("{0}", LotPPID));
            ////p_CEID[ID].SetVIDValue(VID.Lot_Type, string.Format("{0}", (int)Lot_Type));
            ////p_CEID[ID].SetVIDValue(VID.Lot_Wafer_Qty, string.Format("{0}", Lot_Wafer_Qty));
            ////p_CEID[ID].SetVIDValue(VID.Lot_TPWC, string.Format("{0}", Lot_TPWC));
            //p_CEID[ID].SetVIDValue(5, string.Format("{0}", (int)PortID));
            //p_CEID[ID].SetVIDValue(6, PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");
            //p_CEID[ID].SetVIDValue(7, FoupID);

            p_SendList.Add((CEID)ID);
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_PROCESSING_ABORT(LOADPORT_ID PortID, string FoupID, string LotID, string LotPPID/*, LOT_TYPE Lot_Type, int Lot_Wafer_Qty, int Lot_TPWC*/)
        {
            int ID = (int)CEID.PROCESSING_ABORT;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", FoupID));
            p_CEID[ID].SetVIDValue(2, string.Format("{0}", LotID));
            p_CEID[ID].SetVIDValue(3, string.Format("{0}", (int)LOT_STATUS.ABORTED));
            p_CEID[ID].SetVIDValue(4, string.Format("{0}", LotPPID));
            //p_CEID[ID].SetVIDValue(VID.Lot_Type, string.Format("{0}", (int)Lot_Type));
            //p_CEID[ID].SetVIDValue(VID.Lot_Wafer_Qty, string.Format("{0}", Lot_Wafer_Qty));
            //p_CEID[ID].SetVIDValue(VID.Lot_TPWC, string.Format("{0}", Lot_TPWC));
            p_CEID[ID].SetVIDValue(5, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(6, PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");
            p_CEID[ID].SetVIDValue(7, FoupID);

            p_SendList.Add((CEID)ID);
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_PROCESSING_PAUSE(LOADPORT_ID PortID, string FoupID, string LotID, string LotPPID/*, LOT_TYPE Lot_Type, int Lot_Wafer_Qty, int Lot_TPWC*/)
        {
            int ID = (int)CEID.PROCESSING_PAUSE;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", FoupID));
            p_CEID[ID].SetVIDValue(2, string.Format("{0}", LotID));
            p_CEID[ID].SetVIDValue(3, string.Format("{0}", (int)LOT_STATUS.STOPPED));
            p_CEID[ID].SetVIDValue(4, string.Format("{0}", LotPPID));
            //p_CEID[ID].SetVIDValue(VID.Lot_Type, string.Format("{0}", (int)Lot_Type));
            //p_CEID[ID].SetVIDValue(VID.Lot_Wafer_Qty, string.Format("{0}", Lot_Wafer_Qty));
            //p_CEID[ID].SetVIDValue(VID.Lot_TPWC, string.Format("{0}", Lot_TPWC));
            p_CEID[ID].SetVIDValue(5, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(6, PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");
            p_CEID[ID].SetVIDValue(7, FoupID);

            p_SendList.Add((CEID)ID);
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_PROCESSING_RESUME(LOADPORT_ID PortID, string FoupID, string LotID, string LotPPID/*, LOT_TYPE Lot_Type, int Lot_Wafer_Qty, int Lot_TPWC*/)
        {
            int ID = (int)CEID.PROCESSING_RESUME;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", FoupID));
            p_CEID[ID].SetVIDValue(2, string.Format("{0}", LotID));
            p_CEID[ID].SetVIDValue(3, string.Format("{0}", (int)LOT_STATUS.READY_TO_PROCESSING));
            p_CEID[ID].SetVIDValue(4, string.Format("{0}", LotPPID));
            //p_CEID[ID].SetVIDValue(VID.Lot_Type, string.Format("{0}", (int)Lot_Type));
            //p_CEID[ID].SetVIDValue(VID.Lot_Wafer_Qty, string.Format("{0}", Lot_Wafer_Qty));
            //p_CEID[ID].SetVIDValue(VID.Lot_TPWC, string.Format("{0}", Lot_TPWC));
            p_CEID[ID].SetVIDValue(5, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(6, PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");
            p_CEID[ID].SetVIDValue(7, FoupID);

            p_SendList.Add((CEID)ID);
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_PROCESSING_STOP(LOADPORT_ID PortID, string FoupID, string LotID, string LotPPID/*, LOT_TYPE Lot_Type, int Lot_Wafer_Qty, int Lot_TPWC*/)
        {
            int ID = (int)CEID.PROCESSING_STOP;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", FoupID));
            p_CEID[ID].SetVIDValue(2, string.Format("{0}", LotID));
            p_CEID[ID].SetVIDValue(3, string.Format("{0}", (int)LOT_STATUS.STOPPED));
            p_CEID[ID].SetVIDValue(4, string.Format("{0}", LotPPID));
            //p_CEID[ID].SetVIDValue(VID.Lot_Type, string.Format("{0}", (int)Lot_Type));
            //p_CEID[ID].SetVIDValue(VID.Lot_Wafer_Qty, string.Format("{0}", Lot_Wafer_Qty));
            //p_CEID[ID].SetVIDValue(VID.Lot_TPWC, string.Format("{0}", Lot_TPWC));
            p_CEID[ID].SetVIDValue(5, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(6, PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");
            p_CEID[ID].SetVIDValue(7, FoupID);

            p_SendList.Add((CEID)ID);
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_PROCESSING_CANCEL(LOADPORT_ID PortID, string FoupID, string LotID, string LotPPID/*, LOT_TYPE Lot_Type, int Lot_Wafer_Qty, int Lot_TPWC*/)
        {
            int ID = (int)CEID.PROCESSING_CANCEL;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", FoupID));
            p_CEID[ID].SetVIDValue(2, string.Format("{0}", LotID));
            p_CEID[ID].SetVIDValue(3, string.Format("{0}", (int)LOT_STATUS.CANCELED));
            p_CEID[ID].SetVIDValue(4, string.Format("{0}", LotPPID));
            //p_CEID[ID].SetVIDValue(VID.Lot_Type, string.Format("{0}", (int)Lot_Type));
            //p_CEID[ID].SetVIDValue(VID.Lot_Wafer_Qty, string.Format("{0}", Lot_Wafer_Qty));
            //p_CEID[ID].SetVIDValue(VID.Lot_TPWC, string.Format("{0}", Lot_TPWC));
            p_CEID[ID].SetVIDValue(5, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(6, PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");
            p_CEID[ID].SetVIDValue(7, FoupID);

            p_SendList.Add((CEID)ID);
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_WAFER_PROCESS_START(LOADPORT_ID PortID, string FoupID, string LotID, string Wafer_ID, int slotNum)
        {
            int ID = (int)CEID.WAFER_PROCESS_START;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", FoupID));
            p_CEID[ID].SetVIDValue(2, string.Format("{0}", LotID));
            p_CEID[ID].SetVIDValue(3, string.Format("{0}", Wafer_ID));
            p_CEID[ID].SetVIDValue(4, string.Format("{0}", (int)WAFER_STATUS.START));
            p_CEID[ID].SetVIDValue(5, string.Format("{0}", slotNum));
            p_CEID[ID].SetVIDValue(6, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(7, PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");
            p_CEID[ID].SetVIDValue(8, FoupID);
            p_CEID[ID].SetVIDValue(9, string.Format("{0}", GetPJobIDSmilar(LotID)));
            p_CEID[ID].SetVIDValue(10, string.Format("{0}", GetRecipe(PortID, FoupID, LotID)));
            p_SendList.Add((CEID)ID);
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_WAFER_PROCESS_END(LOADPORT_ID PortID, string FoupID, string LotID, string Wafer_ID, int slotNum)
        {
            int ID = (int)CEID.WAFER_PROCESS_END;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", FoupID));
            p_CEID[ID].SetVIDValue(2, string.Format("{0}", LotID));
            p_CEID[ID].SetVIDValue(3, string.Format("{0}", Wafer_ID));
            p_CEID[ID].SetVIDValue(4, string.Format("{0}", (int)WAFER_STATUS.END));
            p_CEID[ID].SetVIDValue(5, string.Format("{0}", slotNum));
            p_CEID[ID].SetVIDValue(6, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(7, PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");
            p_CEID[ID].SetVIDValue(8, FoupID);
            p_CEID[ID].SetVIDValue(9, string.Format("{0}", GetPJobIDSmilar(LotID)));
            p_CEID[ID].SetVIDValue(10, string.Format("{0}", GetRecipe(PortID, FoupID, LotID)));
            p_CEID[ID].Send();
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_WAFER_DATA_COLLECT(LOADPORT_ID PortID, string FoupID, string LotID, string Wafer_ID, MeasureData data, int slotNum)
        {
            int ID = (int)CEID.WAFER_DATA_COLLECT;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", FoupID));
            p_CEID[ID].SetVIDValue(2, string.Format("{0}", LotID));
            p_CEID[ID].SetVIDValue(3, string.Format("{0}", Wafer_ID));
            p_CEID[ID].SetVIDValue(4, string.Format("{0}", (int)WAFER_STATUS.END));
            p_CEID[ID].SetVIDValue(5, string.Format("{0}", data.Mass));
            p_CEID[ID].SetVIDValue(6, string.Format("{0}", data.BalanceLC));
            p_CEID[ID].SetVIDValue(7, string.Format("{0}", data.Temp));
            p_CEID[ID].SetVIDValue(8, string.Format("{0}", 0));                     //보류
            p_CEID[ID].SetVIDValue(9, string.Format("{0}", data.Pressure));
            p_CEID[ID].SetVIDValue(10, string.Format("{0}", data.Humid));
            p_CEID[ID].SetVIDValue(11, string.Format("{0}", slotNum));
            p_CEID[ID].SetVIDValue(12, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(13, PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");
            p_CEID[ID].SetVIDValue(14, FoupID);
            p_CEID[ID].SetVIDValue(15, string.Format("{0}", data.BalanceLC));
            p_CEID[ID].SetVIDValue(16, string.Format("{0}", data.Pressure));
            p_CEID[ID].SetVIDValue(17, string.Format("{0}", data.Temp));
            p_CEID[ID].SetVIDValue(18, string.Format("{0}", data.Humid));
            if (PortID != LOADPORT_ID.NONE)
            {
                p_CEID[ID].SetVIDValue(19, string.Format("{0}", GetPJobIDSmilar(LotID)));
                p_CEID[ID].SetVIDValue(20, string.Format("{0}", GetRecipe(PortID, FoupID, LotID)));
            }

            p_CEID[ID].Send();
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_CHECK_WAFER_DATA_COLLECT(MeasureData data)
        {
            int ID = (int)CEID.CHECK_WAFER_DATA_COLLECT;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", data.Mass));
            //p_CEID[ID].SetVIDValue(6, string.Format("{0}", data.BalanceLC));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", data.Temp));
            p_CEID[ID].SetVIDValue(2, string.Format("{0}", data.Pressure));
            p_CEID[ID].SetVIDValue(3, string.Format("{0}", data.Humid));
            p_CEID[ID].SetVIDValue(4, string.Format("{0}", data.BalanceLC));
            p_CEID[ID].SetVIDValue(5, string.Format("{0}", data.Pressure));
            p_CEID[ID].SetVIDValue(6, string.Format("{0}", data.Temp));
            p_CEID[ID].SetVIDValue(7, string.Format("{0}", data.Humid));

            p_SendList.Add((CEID)ID);
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_WAFER_PROCESS_PART_TIME(LOADPORT_ID PortID, string FoupID, string LotID, string Wafer_ID, int slotNum, ProcessTime Time)
        {
            int ID = (int)CEID.WAFER_PROCESS_PART_TIME;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", FoupID));
            p_CEID[ID].SetVIDValue(2, string.Format("{0}", LotID));
            p_CEID[ID].SetVIDValue(3, string.Format("{0}", Wafer_ID));
            p_CEID[ID].SetVIDValue(4, string.Format("{0}", slotNum));
            p_CEID[ID].SetVIDValue(5, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(6, PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");
            p_CEID[ID].SetVIDValue(7, FoupID);
            p_CEID[ID].SetVIDValue(8, string.Format("{0}", LotID));

            SetActionList(Time);

            p_SendList.Add((CEID)ID);
        }

        public void SetSlotMap(string Map)
        {
            long nObjId = 0;

            m_XGem.MakeObject(ref nObjId);
            m_XGem.SetListItem(nObjId, 25);
            for (int i = 0; i < Map.Length; i++)
            {
                m_XGem.SetUint1Item(nObjId, Convert.ToByte(Map[i]));
            }
        }

        public void SetActionList(ProcessTime Time)
        {
            long nObjId = 0;

            m_XGem.MakeObject(ref nObjId);
            m_XGem.SetListItem(nObjId, 20);
            m_XGem.SetListItem(nObjId, 3); m_XGem.SetStringItem(nObjId, "LOADPORT_PIOAndClamp"); m_XGem.SetStringItem(nObjId, Time.LOADPORT_PIOAndClamp_StartTime); m_XGem.SetStringItem(nObjId, Time.LOADPORT_PIOAndClamp_EndTime);
            m_XGem.SetListItem(nObjId, 3); m_XGem.SetStringItem(nObjId, "LOADPORT_DockingAndLatch"); m_XGem.SetStringItem(nObjId, Time.LOADPORT_DockingAndLatch_StartTime); m_XGem.SetStringItem(nObjId, Time.LOADPORT_DockingAndLatch_EndTime);
            m_XGem.SetListItem(nObjId, 3); m_XGem.SetStringItem(nObjId, "LOADPORT_DoorOpenAndMapping"); m_XGem.SetStringItem(nObjId, Time.LOADPORT_DoorOpenAndMapping_StartTime); m_XGem.SetStringItem(nObjId, Time.LOADPORT_DoorOpenAndMapping_EndTime);

            m_XGem.SetListItem(nObjId, 3); m_XGem.SetStringItem(nObjId, "ARM_LpmToRobot_Move"); m_XGem.SetStringItem(nObjId, Time.ARM_LpmToRobot_Move_StartTime); m_XGem.SetStringItem(nObjId, Time.ARM_LpmToRobot_Move_EndTime);
            m_XGem.SetListItem(nObjId, 3); m_XGem.SetStringItem(nObjId, "ARM_RobotToWBS1_Move"); m_XGem.SetStringItem(nObjId, Time.ARM_RobotToWBS1_Move_StartTime); m_XGem.SetStringItem(nObjId, Time.ARM_RobotToWBS1_Move_EndTime);

            m_XGem.SetListItem(nObjId, 3); m_XGem.SetStringItem(nObjId, "WBS1_ProcessReady"); m_XGem.SetStringItem(nObjId, Time.WBS1_ProcessReady_StartTime); m_XGem.SetStringItem(nObjId, Time.WBS1_ProcessReady_EndTime);
            m_XGem.SetListItem(nObjId, 3); m_XGem.SetStringItem(nObjId, "WBS1_Process"); m_XGem.SetStringItem(nObjId, Time.WBS1_Process_StartTime); m_XGem.SetStringItem(nObjId, Time.WBS1_Process_EndTime);

            m_XGem.SetListItem(nObjId, 3); m_XGem.SetStringItem(nObjId, "ARM_WBS1ToRobot_Move"); m_XGem.SetStringItem(nObjId, Time.ARM_WBS1ToRobot_Move_StartTime); m_XGem.SetStringItem(nObjId, Time.ARM_WBS1ToRobot_Move_EndTime);
            m_XGem.SetListItem(nObjId, 3); m_XGem.SetStringItem(nObjId, "ARM_RobotToWBS2_Move"); m_XGem.SetStringItem(nObjId, Time.ARM_RobotToWBS2_Move_StartTime); m_XGem.SetStringItem(nObjId, Time.ARM_RobotToWBS2_Move_EndTime);

            m_XGem.SetListItem(nObjId, 3); m_XGem.SetStringItem(nObjId, "WBS2_Process"); m_XGem.SetStringItem(nObjId, Time.WBS2_Process_StartTime); m_XGem.SetStringItem(nObjId, Time.WBS2_Process_EndTime);

            m_XGem.SetListItem(nObjId, 3); m_XGem.SetStringItem(nObjId, "ARM_WBS2ToRobot_Move"); m_XGem.SetStringItem(nObjId, Time.ARM_WBS2ToRobot_Move_StartTime); m_XGem.SetStringItem(nObjId, Time.ARM_WBS2ToRobot_Move_EndTime);
            m_XGem.SetListItem(nObjId, 3); m_XGem.SetStringItem(nObjId, "ARM_RobotToMLC_Move"); m_XGem.SetStringItem(nObjId, Time.ARM_RobotToMLC_Move_StartTime); m_XGem.SetStringItem(nObjId, Time.ARM_RobotToMLC_Move_EndTime);

            m_XGem.SetListItem(nObjId, 3); m_XGem.SetStringItem(nObjId, "MLC_CenteringClose"); m_XGem.SetStringItem(nObjId, Time.MLC_CenteringClose_StartTime); m_XGem.SetStringItem(nObjId, Time.MLC_CenteringClose_EndTime);
            m_XGem.SetListItem(nObjId, 3); m_XGem.SetStringItem(nObjId, "MLC_CenteringOpen"); m_XGem.SetStringItem(nObjId, Time.MLC_CenteringOpen_StartTime); m_XGem.SetStringItem(nObjId, Time.MLC_CenteringOpen_EndTime);
            m_XGem.SetListItem(nObjId, 3); m_XGem.SetStringItem(nObjId, "MLC_CloseZ"); m_XGem.SetStringItem(nObjId, Time.MLC_CloseZ_StartTime); m_XGem.SetStringItem(nObjId, Time.MLC_CloseZ_EndTime);
            m_XGem.SetListItem(nObjId, 3); m_XGem.SetStringItem(nObjId, "MLC_Process"); m_XGem.SetStringItem(nObjId, Time.MLC_Process_StartTime); m_XGem.SetStringItem(nObjId, Time.MLC_Process_EndTime);
            m_XGem.SetListItem(nObjId, 3); m_XGem.SetStringItem(nObjId, "MLC_Measure"); m_XGem.SetStringItem(nObjId, Time.MLC_Measure_StartTime); m_XGem.SetStringItem(nObjId, Time.MLC_Measure_EndTime);
            m_XGem.SetListItem(nObjId, 3); m_XGem.SetStringItem(nObjId, "MLC_OpenZ"); m_XGem.SetStringItem(nObjId, Time.MLC_OpenZ_StartTime); m_XGem.SetStringItem(nObjId, Time.MLC_OpenZ_EndTime);

            m_XGem.SetListItem(nObjId, 3); m_XGem.SetStringItem(nObjId, "ARM_MLCToRobot_Move"); m_XGem.SetStringItem(nObjId, Time.ARM_MLCToRobot_Move_StartTime); m_XGem.SetStringItem(nObjId, Time.ARM_MLCToRobot_Move_EndTime);
            m_XGem.SetListItem(nObjId, 3); m_XGem.SetStringItem(nObjId, "ARM_RobotToLpm_Move"); m_XGem.SetStringItem(nObjId, Time.ARM_RobotToLpm_Move_StartTime); m_XGem.SetStringItem(nObjId, Time.ARM_RobotToLpm_Move_EndTime);

            long resutl = m_XGem.GEMSetVariables(nObjId, p_VID[(int)VID.ActionList].ID);
        }
        //---------------------------------------------------------------------------
        //public void SendS6F11_WAFER_NG(string Wafer_ID)
        //{
        //    int ID = (int)CEID.WAFER_NG;

        //    p_CEID[ID].SetVIDValue(VID.Wafer_ID, string.Format("{0}", Wafer_ID));
        //    p_CEID[ID].SetVIDValue(VID.Wafer_Status, string.Format("{0}", (int)WAFER_STATUS.NG));

        //    p_SendList.Add((CEID)ID);
        //}
        ////---------------------------------------------------------------------------
        //public void SendS6F11_WAFERID_READ(string Wafer_ID)
        //{
        //    int ID = (int)CEID.WAFERID_READ;

        //    p_CEID[ID].SetVIDValue(VID.Wafer_ID, string.Format("{0}", Wafer_ID));
        //    p_CEID[ID].SetVIDValue(VID.Wafer_Status, string.Format("{0}", (int)WAFER_STATUS.READ));

        //    p_SendList.Add((CEID)ID);
        //}
        //---------------------------------------------------------------------------
        public void SendS6F11_WAFER_IN_TO_FOUP(LOADPORT_ID PortID, string FoupID, string LotID, string Wafer_ID, int Slot_Number)
        {
            int ID = (int)CEID.WAFER_IN_TO_FOUP;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", FoupID));
            p_CEID[ID].SetVIDValue(2, string.Format("{0}", LotID));
            p_CEID[ID].SetVIDValue(3, string.Format("{0}", Wafer_ID));
            p_CEID[ID].SetVIDValue(4, string.Format("{0}", (int)WAFER_STATUS.END));
            p_CEID[ID].SetVIDValue(5, string.Format("{0}", Slot_Number));
            p_CEID[ID].SetVIDValue(6, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(7, PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");
            p_CEID[ID].SetVIDValue(8, FoupID);
            p_CEID[ID].SetVIDValue(9, string.Format("{0}", LotID));

            p_SendList.Add((CEID)ID);
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_WAFER_OUT_OF_FOUP(LOADPORT_ID PortID, string FoupID, string LotID, string Wafer_ID, int Slot_Number)
        {
            int ID = (int)CEID.WAFER_OUT_OF_FOUP;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", FoupID));
            p_CEID[ID].SetVIDValue(2, string.Format("{0}", LotID));
            p_CEID[ID].SetVIDValue(3, string.Format("{0}", Wafer_ID));
            p_CEID[ID].SetVIDValue(4, string.Format("{0}", (int)WAFER_STATUS.END));
            p_CEID[ID].SetVIDValue(5, string.Format("{0}", Slot_Number));
            p_CEID[ID].SetVIDValue(6, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(7, PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");
            p_CEID[ID].SetVIDValue(8, FoupID);
            p_CEID[ID].SetVIDValue(9, string.Format("{0}", LotID));

            p_SendList.Add((CEID)ID);
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_MODULE_WAFER_RECEIVED(LOADPORT_ID PortID, string FoupID, string LotID, MOVE_MODULE_ID ModuleID, string Wafer_ID, int Slot_Number)
        {
            int ID = (int)CEID.MODULE_WAFER_RECEIVED;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", FoupID));
            p_CEID[ID].SetVIDValue(2, string.Format("{0}", LotID));
            p_CEID[ID].SetVIDValue(3, string.Format("{0}", ModuleID.ToString()));
            //p_CEID[ID].SetVIDValue(VID.Module_Status, string.Format("{0}", (int)MODULE_STATE.RECEIVED));
            p_CEID[ID].SetVIDValue(4, string.Format("{0}", Wafer_ID));
            p_CEID[ID].SetVIDValue(5, string.Format("{0}", (int)WAFER_STATUS.END));
            p_CEID[ID].SetVIDValue(6, string.Format("{0}", Slot_Number));
            p_CEID[ID].SetVIDValue(7, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(8, PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");
            p_CEID[ID].SetVIDValue(9, FoupID);
            p_CEID[ID].SetVIDValue(10, string.Format("SUBLOC{0}", (int)ModuleID));
            p_CEID[ID].SetVIDValue(11, string.Format("{0}", LotID));

            p_SendList.Add((CEID)ID);
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_MODULE_WAFER_PROCESS_START(LOADPORT_ID PortID, string FoupID, string LotID, MOVE_MODULE_ID ModuleID, string Wafer_ID, int Slot_Number)
        {
            int ID = (int)CEID.MODULE_WAFER_PROCESS_START;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", FoupID));
            p_CEID[ID].SetVIDValue(2, string.Format("{0}", LotID));
            p_CEID[ID].SetVIDValue(3, string.Format("{0}", ModuleID.ToString()));
            //p_CEID[ID].SetVIDValue(VID.Module_Status, string.Format("{0}", (int)MODULE_STATE.START));
            p_CEID[ID].SetVIDValue(4, string.Format("{0}", Wafer_ID));
            p_CEID[ID].SetVIDValue(5, string.Format("{0}", (int)WAFER_STATUS.END));
            p_CEID[ID].SetVIDValue(6, string.Format("{0}", Slot_Number));
            p_CEID[ID].SetVIDValue(7, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(8, PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");
            p_CEID[ID].SetVIDValue(9, FoupID);
            p_CEID[ID].SetVIDValue(10, string.Format("SUBLOC{0}", (int)ModuleID));
            p_CEID[ID].SetVIDValue(11, string.Format("{0}", LotID));

            p_SendList.Add((CEID)ID);
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_MODULE_WAFER_PROCESS_END(LOADPORT_ID PortID, string FoupID, string LotID, MOVE_MODULE_ID ModuleID, string Wafer_ID, int Slot_Number)
        {
            int ID = (int)CEID.MODULE_WAFER_PROCESS_END;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", FoupID));
            p_CEID[ID].SetVIDValue(2, string.Format("{0}", LotID));
            p_CEID[ID].SetVIDValue(3, string.Format("{0}", ModuleID.ToString()));
            //p_CEID[ID].SetVIDValue(VID.Module_Status, string.Format("{0}", (int)MODULE_STATE.END));
            p_CEID[ID].SetVIDValue(4, string.Format("{0}", Wafer_ID));
            p_CEID[ID].SetVIDValue(5, string.Format("{0}", (int)WAFER_STATUS.END));
            p_CEID[ID].SetVIDValue(6, string.Format("{0}", Slot_Number));
            p_CEID[ID].SetVIDValue(7, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(8, PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");
            p_CEID[ID].SetVIDValue(9, FoupID);
            p_CEID[ID].SetVIDValue(10, string.Format("SUBLOC{0}", (int)ModuleID));
            p_CEID[ID].SetVIDValue(11, string.Format("{0}", LotID));

            p_SendList.Add((CEID)ID);
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_MODULE_WAFER_REMOVED(LOADPORT_ID PortID, string FoupID, string LotID, MOVE_MODULE_ID ModuleID, string Wafer_ID, int Slot_Number)
        {
            int ID = (int)CEID.MODULE_WAFER_REMOVED;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", FoupID));
            p_CEID[ID].SetVIDValue(2, string.Format("{0}", LotID));
            p_CEID[ID].SetVIDValue(3, string.Format("{0}", ModuleID.ToString()));
            //p_CEID[ID].SetVIDValue(VID.Module_Status, string.Format("{0}", (int)MODULE_STATE.REMOVE));
            p_CEID[ID].SetVIDValue(4, string.Format("{0}", Wafer_ID));
            p_CEID[ID].SetVIDValue(5, string.Format("{0}", (int)WAFER_STATUS.END));
            p_CEID[ID].SetVIDValue(6, string.Format("{0}", Slot_Number));
            p_CEID[ID].SetVIDValue(7, string.Format("{0}", (int)PortID));
            p_CEID[ID].SetVIDValue(8, PortID == LOADPORT_ID.LEFT ? "LP1" : "LP2");
            p_CEID[ID].SetVIDValue(9, FoupID);
            p_CEID[ID].SetVIDValue(10, string.Format("SUBLOC{0}", (int)ModuleID));
            p_CEID[ID].SetVIDValue(11, string.Format("{0}", LotID));

            p_SendList.Add((CEID)ID);
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_PPID_CHANGE(string PP_Changed_Name, byte[] PP_Body/*, string PP_ID*/)
        {
            int ID = (int)CEID.PPID_CHANGE;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", PP_Body));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", (int)PP_CHANGE_STATUS.EDIT));
            p_CEID[ID].SetVIDValue(2, string.Format("{0}", PP_Changed_Name));
            //p_CEID[ID].SetVIDValue(VID.PP_ID, string.Format("{0}", PP_ID));

            p_SendList.Add((CEID)ID);
        }

        public void SendS6F11_PPID_ADD(string PP_Changed_Name, string PP_Body/*, string PP_ID*/)
        {
            int ID = (int)CEID.PPID_CHANGE;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", PP_Body));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", (int)PP_CHANGE_STATUS.CREATE));
            p_CEID[ID].SetVIDValue(2, string.Format("{0}", PP_Changed_Name));
            //p_CEID[ID].SetVIDValue(VID.PP_ID, string.Format("{0}", PP_ID));

            p_SendList.Add((CEID)ID);
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_PPID_SELECT(string PP_ID)
        {
            int ID = (int)CEID.PPID_SELECT;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", PP_ID));

            p_SendList.Add((CEID)ID);
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_PPBODY_DOWNLOAD(string PP_ID)
        {
            int ID = (int)CEID.PPBODY_DOWNLOAD;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", PP_ID));

            p_SendList.Add((CEID)ID);
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_PPBODY_UPLOAD(byte[] PP_Body, string PP_ID)
        {
            int ID = (int)CEID.PPBODY_UPLOAD;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", PP_ID));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", PP_Body));

            p_SendList.Add((CEID)ID);
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_FDC_WBS1_REVISE_VALUE(double X_Value, double Y_Value)
        {
            int ID = (int)CEID.WBS1_REVISE_VALUE;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", X_Value));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", Y_Value));

            p_SendList.Add((CEID)ID);
        }
        //---------------------------------------------------------------------------
        public void SendS6F11_FDC_MLC_REVISE_VALUE(double X_Value, double Y_Value)
        {
            int ID = (int)CEID.MLC_REVISE_VALUE;

            p_CEID[ID].SetVIDValue(0, string.Format("{0}", X_Value));
            p_CEID[ID].SetVIDValue(1, string.Format("{0}", Y_Value));

            p_SendList.Add((CEID)ID);
        }

        //---------------------------------------------------------------------------
        #region "Main"
        #region DEFAULT
        void m_XGem_OnGEMReqDateTime(long nMsgId, string sSystemTime)
        {
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMReqDateTime : MsgID({0}), sSystemTime({1}))", nMsgId, sSystemTime));
        }
        /// <summary>
        /// S7F4 (H->E) Process Program Send(PPS)
        /// </summary>
        /// <param name="nMsgId"></param>
        /// <param name="sPpid"></param>
        /// <param name="sRecipePath"></param>
        public void m_XGem_OnGEMReqPPEx(long nMsgId, string sPpid, string sRecipePath)
        {
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMReqPPEx : MsgID({0}), PPID({1}), Path({2})  )", nMsgId, sPpid, sRecipePath));

            //Delete
            var strCurDir = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_MEASURE_RECIPE_FOLDER + DEF_MACHINE._FILE_NORMALRECIPE_FOLDER;

            sPpid = DeleteCRLF(sPpid);
            var recipe = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_MEASURE_RECIPE_FOLDER + DEF_MACHINE._FILE_NORMALRECIPE_FOLDER + sPpid + ".ini";
            if (!File.Exists(recipe))
            {
                m_XGem.GEMRspPP(nMsgId, sPpid, ASCIIEncoding.ASCII.GetBytes(""));
                AddMessage(String.Format("[EQ ==> XGEM] GEMRspPP : Ppid({0})", sPpid));
                return;
            }

            //convert ini -> xml
            ConvertIniToXml(recipe);
            recipe = recipe.Replace(".ini", ".rcp");

            File.Copy(recipe, @"D:\CXMT\CXMT\XWork\Recipe\" + sPpid, true);


            //20240409 TODO .rcp Delte
            if (Directory.Exists(strCurDir) && File.Exists(strCurDir + sPpid + ".rcp"))
                File.Delete(strCurDir + sPpid + ".rcp");

            this.m_XGem.GEMRspPPEx(nMsgId, sPpid, sRecipePath);
            AddMessage(String.Format("[EQ ==> XGEM] GEMRspPPEx : Ppid({0}), Path({1})", sPpid, sRecipePath));
        }

        public void m_XGem_OnGEMReqPPSendEx(long nMsgId, string sPpid, string sRecipePath)
        {
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMReqPPSendEx : MsgID({0}), PPID({1}), Path({2})  )", nMsgId, sPpid, sRecipePath));

            try
            {
                //bin file
                var strCurDir = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_MEASURE_RECIPE_FOLDER + DEF_MACHINE._FILE_NORMALRECIPE_FOLDER;

                var recipe = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_MEASURE_RECIPE_FOLDER + DEF_MACHINE._FILE_NORMALRECIPE_FOLDER + sPpid + ".rcp";

                File.Copy(@"D:\CXMT\CXMT\XWork\Recipe\" + sPpid, recipe, true);

                //convert xml -> ini
                ConvertXmlToIni(recipe);

                _procMain.FormRecipe.AddRecipe(sPpid);

                //20240409 TODO .rcp Delte
                if (Directory.Exists(strCurDir) && File.Exists(strCurDir + sPpid + ".rcp"))
                    File.Delete(strCurDir + sPpid + ".rcp");
            }
            catch (System.Exception e)
            {
                MessageBox.Show(e.ToString() + "WRITE DEVICE Fail.");
            }

            this.m_XGem.GEMRspPPSendEx(nMsgId, sPpid, sRecipePath, 0);
            AddMessage(String.Format("[EQ ==> XGEM] GEMRspPPSendEx : Ppid({0}), Path({1}), Result({2}) ", sPpid, sRecipePath, 0));
        }

        void m_XGem_OnGEMRspLoopback(long nCount, long[] pnAbs)
        {
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMRspLoopback : Count({0})  )", nCount));
            for (int i = 0; i < nCount; i++)
            {
                AddMessage(String.Format("                             Abs({0})", pnAbs[i]));
            }
        }

        void m_XGem_OnGEMRspPP(string sPpid, byte[] baBody)
        {
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMRspPP : PPID[{0}] ({1}) )", sPpid, ASCIIEncoding.ASCII.GetString(baBody)));
        }

        void m_XGem_OnGEMRspPPEx(string sPpid, string sRecipePath)
        {
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMRspPPEx : PPID[{0}], Path[{1}] )", sPpid, sRecipePath));
        }

        void m_XGem_OnGEMRspPPSendEx(string sPpid, string sRecipePath, long nResult)
        {
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMRspPPSendEx : PPID({0}), Path({1}) ({2}) )", sPpid, sRecipePath, nResult));
        }

        void m_XGem_OnGEMErrorEvent(string sInterfaceName, long nErrorCode)
        {
            //throw new Exception("The method or operation is not implemented.");
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMErrorEvent : ErrorCode({0})", nErrorCode));
        }

        void m_XGem_OnGEMReqRemoteCommand(long nMsgId, string sRcmd, long nCount, string[] psNames, string[] psVals)
        {
            AddMessage(String.Format("[XGEM ==> EQ] Received MsgId = {0}, Rcmd = {1}, Count = {2}", nMsgId, sRcmd, nCount));

            long nReturn = 0;
            string sName, sValue;
            long nHCAck = 1;
            long[] pnResult = null;
            int portID = 0;
            FoupInfo foupInfo = null;
            if (sRcmd == "GoRemote")
            {
                _procMain.FormJobs._frmJobsMain.SetRemoteControl();
                nHCAck = 0;
            }
            else if (sRcmd == "GoLocal")
                _procMain.FormJobs._frmJobsMain.SetLocalControl();
            else if (sRcmd == "Lp1 Auto")
                _procMain.FormJobs._frmJobsMain.SetAutoControl("LEFT");
            else if (sRcmd == "Lp1 Manual")
                _procMain.FormJobs._frmJobsMain.SetManualControl("LEFT");
            else if (sRcmd == "Lp2 Auto")
                _procMain.FormJobs._frmJobsMain.SetAutoControl("RIGHT");
            else if (sRcmd == "Lp2 Manual")
                _procMain.FormJobs._frmJobsMain.SetManualControl("RIGHT");

            //for (int i = 0; i < nCount; i++)
            //{
            //    sName = psNames[i];
            //    sValue = psVals[i];
            //    AddMessage(String.Format("           Name: {0}, Value: {1}", sName, sValue));
            //    if (sRcmd == "GoRemote")
            //    {
            //        _procMain.FormJobs._frmJobsMain.SetRemoteControl();
            //        nHCAck = 0;
            //    }
            //    //if(sRcmd == "N2Purge")
            //    //{
            //    //    if(sName == "Port")
            //    //    {
            //    //        foupInfo = sName == "1" ? _procMain.ProcJobs._procLoadport._LeftFoupInfo : _procMain.ProcJobs._procLoadport._RightFoupInfo;

            //    //        if (foupInfo == null)
            //    //        {
            //    //            nHCAck = 1;
            //    //            break;
            //    //        }
            //    //        portID = Convert.ToInt32(sValue);
            //    //    }
            //    //    else if(sName == "N2Recipe")
            //    //    {
            //    //        foupInfo.N2RecipeName = sName;
            //    //        foupInfo.N2Purge = true;

            //    //        if (portID == 1) _procMain.FormJobs._frmJobsMain.SetLeftN2Recipe(sValue);
            //    //        else if (portID == 2) _procMain.FormJobs._frmJobsMain.SetRightN2Recipe(sValue);

            //    //        nHCAck = 0;
            //    //    }
            //    //}
            //}

            //nHCAck = 0;
            pnResult = new long[nCount];
            for (int i = 0; i < nCount; i++)
            {
                pnResult[i] = 0;
            }

            nReturn = m_XGem.GEMRspRemoteCommand(nMsgId, sRcmd, nHCAck, nCount, psNames, pnResult);
            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] Send GEMRspRemoteCommand successfully"));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to GEMRspRemoteCommand {0}", nReturn));
            }
        }

        void m_XGem_OnGEMSecondaryMsgReceived(long nS, long nF, long nSysbyte, string sParam1, string sParam2, string sParam3)
        {
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMSecondaryMsgReceived"));

            AddMessage(String.Format("               stream:{0}, function:{1}, sysbyte:{2}, Param1:{3}, Param2:{4}, Param3:{5}", nS, nF, nSysbyte, sParam1, sParam2, sParam3));
        }

        void m_XGem_OnGEMReqOnline(long nMsgId, long nFromState, long nToState)
        {
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMReqOnline"));

            AddMessage(String.Format("               nMsgId:{0}, nFromState:{1}, nToState:{2}", nMsgId, nFromState, nToState));

            this.m_XGem.GEMRspOnline(nMsgId, 0);
            AddMessage(String.Format("[EQ ==> XGEM] GEMRspOnline => nMsgId:{0}, nAck:{1}", nMsgId, 0));
        }

        void m_XGem_OnGEMReqOffline(long nMsgId, long nFromState, long nToState)
        {
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMReqOffline"));

            AddMessage(String.Format("               nMsgId:{0}, nFromState:{1}, nToState:{2}", nMsgId, nFromState, nToState));

            this.m_XGem.GEMRspOffline(nMsgId, 0);
            AddMessage(String.Format("[EQ ==> XGEM] GEMRsqOffline => nMsgId:{0}, nAck:{1}", nMsgId, 0));
        }

        #endregion

        #region XGemEventHandler 멤버

        public void OnSECSMessageReceived(long nObjectID, long nStream, long nFunction, long nSysbyte)
        {
            //throw new Exception("The method or operation is not implemented.");
            string sValue = "";
            sValue = String.Format("[XGEM ==> EQ] OnSECSMessageReceived : ObjectID({0}), S{1},F{2}, Sysbyte({3})",
                                        nObjectID, nStream, nFunction, nSysbyte);
            AddMessage(sValue);

            if ((nStream == 14) && (nFunction == 1))
            {
                USER_OnReceiveS14F1(nObjectID, nSysbyte);
            }

            if ((nStream == 14) && (nFunction == 2))
            {
                USER_OnReceiveS14F2(nObjectID, nSysbyte);
            }

            if ((nStream == 14) && (nFunction == 3))
            {
                USER_OnReceiveS14F3(nObjectID, nSysbyte);
            }

            if ((nStream == 14) && (nFunction == 4))
            {
                USER_OnReceiveS14F4(nObjectID, nSysbyte);
            }
        }

        #region USER_MESSAGE 
        //---------------------------------------------------------------------------
        public void USER_OnReceiveS14F1(long iObjectID, long iSysByte)
        {

        }
        //---------------------------------------------------------------------------
        public void USER_OnReceiveS14F2(long iObjectID, long iSysByte)
        {
            //long nResult = 0;
            //long nItems = 0;
            //string CarrierID = "";
            //string WaferInfoExsit_N = "";
            //string WaferInfoExsit_D = "";
            //string WorkType_N = "";
            //string WorkType_D = "";
            //string WorkWaferSlotInfo_N = "";
            //string WorkWaferSlotInfo_D = "";
            //string FTPIP_N = "";
            //string FTPIP_D = "";
            //string FTPPort_N = "";
            //string FTPPort_D = "";
            //string FTPID_N = "";
            //string FTPID_D = "";
            //string FTPPW_N = "";
            //string FTPPW_D = "";
            //string FTPPath_N = "";
            //string FTPPath_D = "";

            //byte[] ACK = new byte[1];
            //UInt32[] ERR_CODE = new UInt32[1];
            //string ERR_MSG = "";

            //nResult = m_GEM.m_XGem.GetListItem(iObjectID, ref nItems);
            //m_GEM.AddMessage(string.Format("LIST {0} [{1}]", nItems, nResult));
            //nResult = m_GEM.m_XGem.GetListItem(iObjectID, ref nItems);
            //m_GEM.AddMessage(string.Format("\tLIST {0} [{1}]", nItems, nResult));
            //nResult = m_GEM.m_XGem.GetStringItem(iObjectID, ref CarrierID);
            //m_GEM.AddMessage(string.Format("\t\tA {0} [{1}]", CarrierID, nResult));
            //nResult = m_GEM.m_XGem.GetListItem(iObjectID, ref nItems);
            //m_GEM.AddMessage(string.Format("\tLIST {0} [{1}]", nItems, nResult));
            //if (nItems == 8)
            //{
            //    nResult = m_GEM.m_XGem.GetListItem(iObjectID, ref nItems);
            //    m_GEM.AddMessage(string.Format("\t\tLIST {0} [{1}]", nItems, nResult));
            //    nResult = m_GEM.m_XGem.GetStringItem(iObjectID, ref WaferInfoExsit_N);
            //    m_GEM.AddMessage(string.Format("\t\t\tA {0} [{1}]", WaferInfoExsit_N, nResult));
            //    nResult = m_GEM.m_XGem.GetStringItem(iObjectID, ref WaferInfoExsit_D);
            //    m_GEM.AddMessage(string.Format("\t\t\tA {0} [{1}]", WaferInfoExsit_D, nResult));
            //    nResult = m_GEM.m_XGem.GetListItem(iObjectID, ref nItems);
            //    m_GEM.AddMessage(string.Format("\t\tLIST {0} [{1}]", nItems, nResult));
            //    nResult = m_GEM.m_XGem.GetStringItem(iObjectID, ref WorkType_N);
            //    m_GEM.AddMessage(string.Format("\t\t\tA {0} [{1}]", WorkType_N, nResult));
            //    nResult = m_GEM.m_XGem.GetStringItem(iObjectID, ref WorkType_D);
            //    m_GEM.AddMessage(string.Format("\t\t\tA {0} [{1}]", WorkType_D, nResult));
            //    nResult = m_GEM.m_XGem.GetListItem(iObjectID, ref nItems);
            //    m_GEM.AddMessage(string.Format("\t\tLIST {0} [{1}]", nItems, nResult));
            //    nResult = m_GEM.m_XGem.GetStringItem(iObjectID, ref WorkWaferSlotInfo_N);
            //    m_GEM.AddMessage(string.Format("\t\t\tA {0} [{1}]", WorkWaferSlotInfo_N, nResult));
            //    nResult = m_GEM.m_XGem.GetStringItem(iObjectID, ref WorkWaferSlotInfo_D);
            //    m_GEM.AddMessage(string.Format("\t\t\tA {0} [{1}]", WorkWaferSlotInfo_D, nResult));
            //    nResult = m_GEM.m_XGem.GetListItem(iObjectID, ref nItems);
            //    m_GEM.AddMessage(string.Format("\t\tLIST {0} [{1}]", nItems, nResult));
            //    nResult = m_GEM.m_XGem.GetStringItem(iObjectID, ref FTPIP_N);
            //    m_GEM.AddMessage(string.Format("\t\t\tA {0} [{1}]", FTPIP_N, nResult));
            //    nResult = m_GEM.m_XGem.GetStringItem(iObjectID, ref FTPIP_D);
            //    m_GEM.AddMessage(string.Format("\t\t\tA {0} [{1}]", FTPIP_D, nResult));
            //    nResult = m_GEM.m_XGem.GetListItem(iObjectID, ref nItems);
            //    m_GEM.AddMessage(string.Format("\t\tLIST {0} [{1}]", nItems, nResult));
            //    nResult = m_GEM.m_XGem.GetStringItem(iObjectID, ref FTPPort_N);
            //    m_GEM.AddMessage(string.Format("\t\t\tA {0} [{1}]", FTPPort_N, nResult));
            //    nResult = m_GEM.m_XGem.GetStringItem(iObjectID, ref FTPPort_D);
            //    m_GEM.AddMessage(string.Format("\t\t\tA {0} [{1}]", FTPPort_D, nResult));
            //    nResult = m_GEM.m_XGem.GetListItem(iObjectID, ref nItems);
            //    m_GEM.AddMessage(string.Format("\t\tLIST {0} [{1}]", nItems, nResult));
            //    nResult = m_GEM.m_XGem.GetStringItem(iObjectID, ref FTPID_N);
            //    m_GEM.AddMessage(string.Format("\t\t\tA {0} [{1}]", FTPID_N, nResult));
            //    nResult = m_GEM.m_XGem.GetStringItem(iObjectID, ref FTPID_D);
            //    m_GEM.AddMessage(string.Format("\t\t\tA {0} [{1}]", FTPID_D, nResult));
            //    nResult = m_GEM.m_XGem.GetListItem(iObjectID, ref nItems);
            //    m_GEM.AddMessage(string.Format("\t\tLIST {0} [{1}]", nItems, nResult));
            //    nResult = m_GEM.m_XGem.GetStringItem(iObjectID, ref FTPPW_N);
            //    m_GEM.AddMessage(string.Format("\t\t\tA {0} [{1}]", FTPPW_N, nResult));
            //    nResult = m_GEM.m_XGem.GetStringItem(iObjectID, ref FTPPW_D);
            //    m_GEM.AddMessage(string.Format("\t\t\tA {0} [{1}]", FTPPW_D, nResult));
            //    nResult = m_GEM.m_XGem.GetListItem(iObjectID, ref nItems);
            //    m_GEM.AddMessage(string.Format("\t\tLIST {0} [{1}]", nItems, nResult));
            //    nResult = m_GEM.m_XGem.GetStringItem(iObjectID, ref FTPPath_N);
            //    m_GEM.AddMessage(string.Format("\t\t\tA {0} [{1}]", FTPPath_N, nResult));
            //    nResult = m_GEM.m_XGem.GetStringItem(iObjectID, ref FTPPath_D);
            //    m_GEM.AddMessage(string.Format("\t\t\tA {0} [{1}]", FTPPath_D, nResult));

            //}
            //nResult = m_GEM.m_XGem.GetListItem(iObjectID, ref nItems);
            //m_GEM.AddMessage(string.Format("\tLIST {0} [{1}]", nItems, nResult));
            //nResult = m_GEM.m_XGem.GetUint1Item(iObjectID, ref ACK);
            //m_GEM.AddMessage(string.Format("\t\tU1 {0} [{1}]", ACK[0], nResult));
            //nResult = m_GEM.m_XGem.GetListItem(iObjectID, ref nItems);
            //m_GEM.AddMessage(string.Format("\t\tLIST {0} [{1}]", nItems, nResult));
            //if (nItems == 1)
            //{
            //    nResult = m_GEM.m_XGem.GetListItem(iObjectID, ref nItems);
            //    m_GEM.AddMessage(string.Format("\t\t\tLIST {0} [{1}]", nItems, nResult));
            //    nResult = m_GEM.m_XGem.GetUint4Item(iObjectID, ref ERR_CODE);
            //    m_GEM.AddMessage(string.Format("\t\t\t\tU4 {0} [{1}]", ERR_CODE[0], nResult));
            //    nResult = m_GEM.m_XGem.GetStringItem(iObjectID, ref ERR_MSG);
            //    m_GEM.AddMessage(string.Format("\t\t\t\tA {0} [{1}]", ERR_MSG, nResult));
            //    FormGemBox dlg = new FormGemBox();
            //    dlg.SetDisplayType("(" + ERR_CODE.ToString() + ")  " + ERR_MSG);
            //}
        }
        //---------------------------------------------------------------------------
        public void USER_SendS14F3()
        {
            //long nReturn = 0;
            //long nObjectID = 0;
            //long nStream = 14;
            //long nFunction = 3;
            //long nSysbyte = 0;

            //m_GEM.m_XGem.MakeObject(ref nObjectID);

            //m_GEM.m_XGem.SetListItem(nObjectID, 4);
            //m_GEM.AddMessage(string.Format("LIST 4"));
            //m_GEM.m_XGem.SetStringItem(nObjectID, "CARRIERTXN");
            //m_GEM.AddMessage(string.Format("\tA {0}", "CARRIERTXN"));
            //m_GEM.m_XGem.SetStringItem(nObjectID, "CREATECONTENTMAP");
            //m_GEM.AddMessage(string.Format("\tA {0}", "CREATECONTENTMAP"));
            //m_GEM.m_XGem.SetListItem(nObjectID, 1);
            //m_GEM.AddMessage(string.Format("\tLIST 1"));
            //m_GEM.m_XGem.SetStringItem(nObjectID, CLS_LOT.GetLotName());
            //m_GEM.AddMessage(string.Format("\t\tA {0}", CLS_LOT.GetLotName()));
            //m_GEM.m_XGem.SetListItem(nObjectID, 3);
            //m_GEM.AddMessage(string.Format("\tLIST 3"));
            //m_GEM.m_XGem.SetListItem(nObjectID, 2);
            //m_GEM.AddMessage(string.Format("\t\tLIST 2"));
            //m_GEM.m_XGem.SetStringItem(nObjectID, "AO_Lot_No");
            //m_GEM.AddMessage(string.Format("\t\t\tA {0}", "AO_Lot_No"));
            //m_GEM.m_XGem.SetStringItem(nObjectID, "TEST");
            //m_GEM.AddMessage(string.Format("\t\t\tA {0}", "TEST"));
            ////FOSB Scan LOTID
            ////m_GEM.m_XGem.SetStringItem(nObjectID, "AO_Lot_No");
            ////m_GEM.AddMessage(string.Format("\t\t\tA {0}", "AO_Lot_No"));
            //m_GEM.m_XGem.SetListItem(nObjectID, 2);
            //m_GEM.AddMessage(string.Format("\t\tLIST 2"));
            //m_GEM.m_XGem.SetStringItem(nObjectID, "Capacity");
            //m_GEM.AddMessage(string.Format("\t\t\tA {0}", "Capacity"));
            //m_GEM.m_XGem.SetStringItem(nObjectID, CLS_DEF.Dev.iUDWaferCnt.ToString());
            //m_GEM.AddMessage(string.Format("\t\t\tA {0}", CLS_DEF.Dev.iUDWaferCnt.ToString()));
            //m_GEM.m_XGem.SetListItem(nObjectID, 2);
            //m_GEM.AddMessage(string.Format("\t\tLIST 2"));
            //m_GEM.m_XGem.SetListItem(nObjectID, 2);
            //m_GEM.AddMessage(string.Format("\t\t\tLIST 2"));
            //m_GEM.m_XGem.SetStringItem(nObjectID, "SlotMap");
            //m_GEM.AddMessage(string.Format("\t\t\t\tA {0}", "SlotMap"));
            //m_GEM.m_XGem.SetListItem(nObjectID, CLS_DEF.Dev.iUDWaferCnt);
            //m_GEM.AddMessage(string.Format("\t\t\t\tLIST {0}", CLS_DEF.Dev.iUDWaferCnt.ToString()));
            //for (int i = 0; i < CLS_DEF.Dev.iUDWaferCnt; i++)
            //{
            //    m_GEM.m_XGem.SetStringItem(nObjectID, "U " + mData.GetData(0, i, CLS_DEF.tiWFUnLoad).ToString());
            //    m_GEM.AddMessage(string.Format("\t\t\t\t\tU {0}", mData.GetData(0, i, CLS_DEF.tiWFUnLoad).ToString()));
            //}
            //m_GEM.m_XGem.SetListItem(nObjectID, 2);
            //m_GEM.AddMessage(string.Format("\t\t\tLIST 2"));
            //m_GEM.m_XGem.SetStringItem(nObjectID, "ContentMap");
            //m_GEM.AddMessage(string.Format("\t\t\t\tA {0}", "ContentMap"));
            //m_GEM.m_XGem.SetListItem(nObjectID, CLS_DEF.Dev.iUDWaferCnt);
            //m_GEM.AddMessage(string.Format("\t\t\t\tLIST {0}", CLS_DEF.Dev.iUDWaferCnt.ToString()));
            //for (int i = 0; i < CLS_DEF.Dev.iUDWaferCnt; i++)
            //{
            //    m_GEM.m_XGem.SetListItem(nObjectID, 2);
            //    m_GEM.AddMessage(string.Format("\t\t\t\t\tLIST 2"));
            //    m_GEM.m_XGem.SetStringItem(nObjectID, CLS_LOT.GetLotName());
            //    m_GEM.AddMessage(string.Format("\t\t\t\t\t\tA {0}", CLS_LOT.GetLotName()));
            //    m_GEM.m_XGem.SetStringItem(nObjectID, "A " + mData.IsWAFERID_C(CLS_DEF.tiDUDPT, i));
            //    m_GEM.AddMessage(string.Format("\t\t\t\t\t\tA {0}", mData.IsWAFERID_C(CLS_DEF.tiDUDPT, i)));
            //}

            //nReturn = m_GEM.m_XGem.SendSECSMessage(nObjectID, nStream, nFunction, nSysbyte);
            //if (nReturn == 0)
            //{
            //    m_GEM.AddMessage(string.Format("[EQ ==> XGEM] S{0}F{1} successfully ({2})", nStream, nFunction, nReturn));
            //}
            //else
            //{
            //    m_GEM.AddMessage(string.Format("[EQ ==> XGEM] Fail to S{0}F{1} ({2})", nStream, nFunction, nReturn));
            //}
        }
        //---------------------------------------------------------------------------
        public void USER_OnReceiveS14F3(long iObjectID, long iSysByte)
        {

        }
        //---------------------------------------------------------------------------
        public void USER_OnReceiveS14F4(long iObjectID, long iSysByte)
        {
            //long nResult = 0;
            //long nItems = 0;
            //string CarrierID = "";

            //byte[] ACK = new byte[1];
            //UInt32[] ERR_CODE = new UInt32[1];
            //string ERR_MSG = "";

            //nResult = m_GEM.m_XGem.GetListItem(iObjectID, ref nItems);
            //m_GEM.AddMessage(string.Format("LIST {0} [{1}]", nItems, nResult));
            //nResult = m_GEM.m_XGem.GetListItem(iObjectID, ref nItems);
            //m_GEM.AddMessage(string.Format("\tLIST {0} [{1}]", nItems, nResult));
            //nResult = m_GEM.m_XGem.GetListItem(iObjectID, ref nItems);
            //m_GEM.AddMessage(string.Format("\t\tLIST {0} [{1}]", nItems, nResult));
            //nResult = m_GEM.m_XGem.GetStringItem(iObjectID, ref CarrierID);
            //m_GEM.AddMessage(string.Format("\t\t\tA {0} [{1}]", CarrierID, nResult));
            //nResult = m_GEM.m_XGem.GetListItem(iObjectID, ref nItems);
            //m_GEM.AddMessage(string.Format("\t\t\tLIST {0} [{1}]", nItems, nResult));
            //nResult = m_GEM.m_XGem.GetListItem(iObjectID, ref nItems);
            //m_GEM.AddMessage(string.Format("\tLIST {0} [{1}]", nItems, nResult));
            //nResult = m_GEM.m_XGem.GetUint1Item(iObjectID, ref ACK);
            //m_GEM.AddMessage(string.Format("\t\tU1 {0} [{1}]", ACK[0], nResult));
            //nResult = m_GEM.m_XGem.GetListItem(iObjectID, ref nItems);
            //m_GEM.AddMessage(string.Format("\t\tLIST {0} [{1}]", nItems, nResult));
            //if (nItems == 1)
            //{
            //    nResult = m_GEM.m_XGem.GetListItem(iObjectID, ref nItems);
            //    m_GEM.AddMessage(string.Format("\t\t\tLIST {0} [{1}]", nItems, nResult));
            //    nResult = m_GEM.m_XGem.GetUint4Item(iObjectID, ref ERR_CODE);
            //    m_GEM.AddMessage(string.Format("\t\t\t\tU4 {0} [{1}]", ERR_CODE[0], nResult));
            //    nResult = m_GEM.m_XGem.GetStringItem(iObjectID, ref ERR_MSG);
            //    m_GEM.AddMessage(string.Format("\t\t\t\tA {0} [{1}]", ERR_MSG, nResult));
            //    FormGemBox dlg = new FormGemBox();
            //    dlg.SetDisplayType("(" + ERR_CODE.ToString() + ")  " + ERR_MSG);
            //}
        }
        //---------------------------------------------------------------------------
        #endregion
        public void OnGEMCommStateChanged(long nState)
        {
            //throw new Exception("The method or operation is not implemented.");

            string szState = null;

            if (nState == 1) { szState = "Comm Disabled"; }
            else if (nState == 2) { szState = "WaitCRFromHost"; }
            else if (nState == 3) { szState = "WaitDelay"; }
            else if (nState == 4) { szState = "WaitCRA"; }
            else if (nState == 5) { szState = "Communicating"; }
            else { szState = "Comm Disabled"; }

            //this.SetControlText(this.m_txtCommState, szState);

            AddMessage(String.Format("[XGEM ==> EQ] OnGEMCommStateChanged:{0}", szState));
        }

        public void OnGEMControlStateChanged(long nState)
        {
            switch (nState)
            {
                case 1: p_CONNECTION = CONNECTION_MODE.OFFLINE_EQP; break; //OffLine       
                case 2: p_CONNECTION = CONNECTION_MODE.OFFLINE_ATTEMPT; break; //Attempt OnLine
                case 3: p_CONNECTION = CONNECTION_MODE.OFFLINE_HOST; break; //Host OffLine  
                case 4: p_CONNECTION = CONNECTION_MODE.ONLINE; break; //Online-Local  
                case 5: p_CONNECTION = CONNECTION_MODE.REMOTE; break; //Online-Remote 
                default: p_CONNECTION = CONNECTION_MODE.OFFLINE_EQP; break; //OffLine        
            }
        }

        public void OnGEMReqChangeECV(long nMsgId, long nCount, long[] pnEcids, string[] psVals)
        {
            //throw new Exception("The method or operation is not implemented.");
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMReqChangeECV"));

            var configMachine = _procMain.ProcSetup.GetMachineConfig();
            var setupComPort = _procMain.ProcSetup.GetModelComPortsConfigs();
            var setupEthernet = _procMain.ProcSetup.GetModelEthernetConfigs();

            for (int i = 0; i < nCount; i++)
            {
                switch (pnEcids[i])
                {
                    ////////////////////////////////////////////////////////////////////////////////////////////////
                    // version(변경 없음)
                    case 12000: break;

                    ////////////////////////////////////////////////////////////////////////////////////////////////
                    //Setup_Connect
                    //Comport
                    case 12101: setupComPort[(int)COM_DEVICE_ID.LOADPORT_LEFT].ComPortName = psVals[i]; break;
                    case 12102: setupComPort[(int)COM_DEVICE_ID.LOADPORT_LEFT].ComBaudRate = Convert.ToInt32(psVals[i]); break;
                    case 12103: setupComPort[(int)COM_DEVICE_ID.LOADPORT_RIGHT].ComPortName = psVals[i]; break;
                    case 12104: setupComPort[(int)COM_DEVICE_ID.LOADPORT_RIGHT].ComBaudRate = Convert.ToInt32(psVals[i]); break;
                    case 12105: setupComPort[(int)COM_DEVICE_ID.LOADCELL].ComPortName = psVals[i]; break;
                    case 12106: setupComPort[(int)COM_DEVICE_ID.LOADCELL].ComBaudRate = Convert.ToInt32(psVals[i]); break;
                    case 12107: setupComPort[(int)COM_DEVICE_ID.FFU].ComPortName = psVals[i]; break;
                    case 12108: setupComPort[(int)COM_DEVICE_ID.FFU].ComBaudRate = Convert.ToInt32(psVals[i]); break;
                    case 12109: setupComPort[(int)COM_DEVICE_ID.WBS1_TEMPERATURE].ComPortName = psVals[i]; break;
                    case 12110: setupComPort[(int)COM_DEVICE_ID.WBS1_TEMPERATURE].ComBaudRate = Convert.ToInt32(psVals[i]); break;
                    case 12111: setupComPort[(int)COM_DEVICE_ID.WBS1_PELTIER_1].ComPortName = psVals[i]; break;
                    case 12112: setupComPort[(int)COM_DEVICE_ID.WBS1_PELTIER_1].ComBaudRate = Convert.ToInt32(psVals[i]); break;
                    case 12113: setupComPort[(int)COM_DEVICE_ID.WBS1_PELTIER_2].ComPortName = psVals[i]; break;
                    case 12114: setupComPort[(int)COM_DEVICE_ID.WBS1_PELTIER_2].ComBaudRate = Convert.ToInt32(psVals[i]); break;

                    //Ethernet
                    case 12115: setupEthernet[(int)ETHERNET.ROBOT_ARM].IpAddress = psVals[i]; break;
                    case 12116: setupEthernet[(int)ETHERNET.ROBOT_ARM].PortNo = Convert.ToInt32(psVals[i]); break;
                    case 12117: setupEthernet[(int)ETHERNET.RFID].IpAddress = psVals[i]; break;
                    case 12118: setupEthernet[(int)ETHERNET.RFID].PortNo = Convert.ToInt32(psVals[i]); break;

                    //N2용
                    case 12119: setupComPort[(int)COM_DEVICE_ID.O2_SENSOR].ComPortName = psVals[i]; break;
                    case 12120: setupComPort[(int)COM_DEVICE_ID.O2_SENSOR].ComBaudRate = Convert.ToInt32(psVals[i]); break;
                    case 12121: setupComPort[(int)COM_DEVICE_ID.LPM_N2_LEFT_FRONT].ComPortName = psVals[i]; break;
                    case 12122: setupComPort[(int)COM_DEVICE_ID.LPM_N2_LEFT_FRONT].ComBaudRate = Convert.ToInt32(psVals[i]); break;
                    case 12123: setupComPort[(int)COM_DEVICE_ID.LPM_N2_LEFT_REAR].ComPortName = psVals[i]; break;
                    case 12124: setupComPort[(int)COM_DEVICE_ID.LPM_N2_LEFT_REAR].ComBaudRate = Convert.ToInt32(psVals[i]); break;
                    case 12125: setupComPort[(int)COM_DEVICE_ID.LPM_N2_RIGHT_FRONT].ComPortName = psVals[i]; break;
                    case 12126: setupComPort[(int)COM_DEVICE_ID.LPM_N2_RIGHT_FRONT].ComBaudRate = Convert.ToInt32(psVals[i]); break;
                    case 12127: setupComPort[(int)COM_DEVICE_ID.LPM_N2_RIGHT_REAR].ComPortName = psVals[i]; break;
                    case 12128: setupComPort[(int)COM_DEVICE_ID.LPM_N2_RIGHT_REAR].ComBaudRate = Convert.ToInt32(psVals[i]); break;

                    ////////////////////////////////////////////////////////////////////////////////////////////////
                    //Setup Motion pos
                    case 12141: configMachine.MotionMlcCapOpenPos = Convert.ToDouble(psVals[i]); break;
                    case 12142: configMachine.MotionMlcCapOpenSpeed = Convert.ToDouble(psVals[i]); break;
                    case 12143: configMachine.MotionMlcCapOpenAcc = Convert.ToDouble(psVals[i]); break;
                    case 12144: configMachine.MotionMlcCapOpenDec = Convert.ToDouble(psVals[i]); break;
                    case 12145: configMachine.MotionMlcCapOpenTimeout = Convert.ToInt32(psVals[i]); break;
                    case 12146: configMachine.MotionMlcCapClosePos = Convert.ToDouble(psVals[i]); break;
                    case 12147: configMachine.MotionMlcCapCloseSpeed = Convert.ToDouble(psVals[i]); break;
                    case 12148: configMachine.MotionMlcCapCloseAcc = Convert.ToDouble(psVals[i]); break;
                    case 12149: configMachine.MotionMlcCapCloseDec = Convert.ToDouble(psVals[i]); break;
                    case 12150: configMachine.MotionMlcCapCloseTimeout = Convert.ToInt32(psVals[i]); break;
                    case 12151: configMachine.MotionMlcCenteringCloseX1Pos = Convert.ToDouble(psVals[i]); break;
                    case 12152: configMachine.MotionMlcCenteringCloseX1Speed = Convert.ToDouble(psVals[i]); break;
                    case 12153: configMachine.MotionMlcCenteringCloseX1Acc = Convert.ToDouble(psVals[i]); break;
                    case 12154: configMachine.MotionMlcCenteringCloseX1Dec = Convert.ToDouble(psVals[i]); break;
                    case 12155: configMachine.MotionMlcCenteringCloseX1Timeout = Convert.ToInt32(psVals[i]); break;
                    case 12156: configMachine.MotionMlcCenteringOpenX1Pos = Convert.ToDouble(psVals[i]); break;
                    case 12157: configMachine.MotionMlcCenteringOpenX1Speed = Convert.ToDouble(psVals[i]); break;
                    case 12158: configMachine.MotionMlcCenteringOpenX1Acc = Convert.ToDouble(psVals[i]); break;
                    case 12159: configMachine.MotionMlcCenteringOpenX1Dec = Convert.ToDouble(psVals[i]); break;
                    case 12160: configMachine.MotionMlcCenteringOpenX1Timeout = Convert.ToInt32(psVals[i]); break;
                    case 12161: configMachine.MotionMlcCenteringCloseX2Pos = Convert.ToDouble(psVals[i]); break;
                    case 12162: configMachine.MotionMlcCenteringCloseX2Speed = Convert.ToDouble(psVals[i]); break;
                    case 12163: configMachine.MotionMlcCenteringCloseX2Acc = Convert.ToDouble(psVals[i]); break;
                    case 12164: configMachine.MotionMlcCenteringCloseX2Dec = Convert.ToDouble(psVals[i]); break;
                    case 12165: configMachine.MotionMlcCenteringCloseX2Timeout = Convert.ToInt32(psVals[i]); break;
                    case 12166: configMachine.MotionMlcCenteringOpenX2Pos = Convert.ToDouble(psVals[i]); break;
                    case 12167: configMachine.MotionMlcCenteringOpenX2Speed = Convert.ToDouble(psVals[i]); break;
                    case 12168: configMachine.MotionMlcCenteringOpenX2Acc = Convert.ToDouble(psVals[i]); break;
                    case 12169: configMachine.MotionMlcCenteringOpenX2Dec = Convert.ToDouble(psVals[i]); break;
                    case 12170: configMachine.MotionMlcCenteringOpenX2Timeout = Convert.ToInt32(psVals[i]); break;

                    ////////////////////////////////////////////////////////////////////////////////////////////////
                    //Setup Setting
                    case 12171: configMachine.MoveSpeed = (ROBOT_ARM_SPEED)System.Enum.Parse(typeof(ROBOT_ARM_SPEED), psVals[i]); break;
                    case 12172: configMachine.AwcSpeed = (ROBOT_ARM_SPEED)System.Enum.Parse(typeof(ROBOT_ARM_SPEED), psVals[i]); break;
                    case 12173: configMachine.OhtTp1Timeout = Convert.ToInt32(psVals[i]); break;
                    case 12174: configMachine.OhtTp2Timeout = Convert.ToInt32(psVals[i]); break;
                    case 12175: configMachine.OhtTp3Timeout = Convert.ToInt32(psVals[i]); break;
                    case 12176: configMachine.OhtTp4Timeout = Convert.ToInt32(psVals[i]); break;
                    case 12177: configMachine.DataDeleteCycle = Convert.ToInt32(psVals[i]); break;
                    case 12178: configMachine.CheckWaferDeleteCycle = Convert.ToInt32(psVals[i]); break;
                    case 12179: configMachine.LogDeleteCycle = Convert.ToInt32(psVals[i]); break;
                    case 12180: configMachine.DataViewSpaceMass = Convert.ToDecimal(psVals[i]); break;
                    case 12181: configMachine.DataViewSpacePressure = Convert.ToDecimal(psVals[i]); break;
                    case 12182: configMachine.DataViewSpaceTemp = Convert.ToDecimal(psVals[i]); break;
                    case 12183: configMachine.DataViewSpaceHumidity = Convert.ToDecimal(psVals[i]); break;
                    case 12184: configMachine.CalTimeOut = Convert.ToInt32(psVals[i]); break;
                    case 12185: configMachine.CalRetry = Convert.ToInt32(psVals[i]); break;
                    case 12186: configMachine.CalStableTime = Convert.ToDouble(psVals[i]); break;
                    case 12187: configMachine.CalWaitTime = Convert.ToDouble(psVals[i]); break;
                    case 12188: configMachine.ZeroTimeOut = Convert.ToInt32(psVals[i]); break;
                    case 12189: configMachine.ZeroRetry = Convert.ToInt32(psVals[i]); break;
                    case 12190: configMachine.ZeroStableTime = Convert.ToDouble(psVals[i]); break;
                    case 12191: configMachine.ZeroWaitTime = Convert.ToDouble(psVals[i]); break;

                    //N2용
                    case 12192: configMachine.N2RemoteMode = (LPM_N2_REMOTE_MODE)System.Enum.Parse(typeof(LPM_N2_REMOTE_MODE), psVals[i]); break;
                    case 12193: configMachine.N2SensorMode = (LPM_N2_SENSOR_MODE)System.Enum.Parse(typeof(LPM_N2_SENSOR_MODE), psVals[i]); break;

                    case 12194: configMachine.Wbs1Use = Convert.ToBoolean(Convert.ToInt32(psVals[i])); break;
                    case 12195: configMachine.Wbs1InWaferUse = Convert.ToBoolean(Convert.ToInt32(psVals[i])); break;
                    case 12296: configMachine.IonUse = Convert.ToBoolean(Convert.ToInt32(psVals[i])); break;
                    case 12197: configMachine.MscInWaferUse = Convert.ToBoolean(Convert.ToInt32(psVals[i])); break;
                    case 12198: configMachine.Wbs2Use = Convert.ToBoolean(Convert.ToInt32(psVals[i])); break;
                    case 12199: configMachine.Wbs2InWaferUse = Convert.ToBoolean(Convert.ToInt32(psVals[i])); break;
                    case 12200: configMachine.MlcInWaferUse = Convert.ToBoolean(Convert.ToInt32(psVals[i])); break;
                    case 12201: configMachine.UnloadMappingUse = Convert.ToBoolean(Convert.ToInt32(psVals[i])); break;
                    case 12202: configMachine.LoadPortUse = (LPM_USE_MODE)System.Enum.Parse(typeof(LPM_USE_MODE), psVals[i]); break;
                    case 12203: configMachine.WaitNextFoup = Convert.ToBoolean(Convert.ToInt32(psVals[i])); break;
                    case 12204: configMachine.FfuPressure = Convert.ToDouble(psVals[i]); break;
                    case 12205: configMachine.MassOffset = Convert.ToDecimal(psVals[i]); break;
                    case 12206: configMachine.MeasureBase = (MEASUREMENT_BASE)System.Enum.Parse(typeof(MEASUREMENT_BASE), psVals[i]); break;
                    case 12207: configMachine.ArmUse = (ARM_USE_MODE)System.Enum.Parse(typeof(ARM_USE_MODE), psVals[i]); break;

                    case 12208: configMachine.O2LowLimit = Convert.ToDouble(psVals[i]); break;

                    case 12209: configMachine.MeasureRetryUse = Convert.ToBoolean(Convert.ToInt32(psVals[i])); break;
                    case 12210: configMachine.MeasureRetryCount = Convert.ToInt32(psVals[i]); break;
                    case 12211: configMachine.MapErrorUse = Convert.ToBoolean(Convert.ToInt32(psVals[i])); break;

                    case 12212:
                        string strDate = string.Format("{0}:{1}", Convert.ToInt32(psVals[i]).ToString("D2"), configMachine.CheckWaferCycle.Minute.ToString("D2"));
                        configMachine.CheckWaferCycle = Convert.ToDateTime(strDate); break;
                    case 12213:
                        strDate = string.Format("{0}:{1}", configMachine.CheckWaferCycle.Hour.ToString("D2"), Convert.ToInt32(psVals[i]).ToString("D2"));
                        configMachine.CheckWaferCycle = Convert.ToDateTime(strDate); break;
                    case 12214: configMachine.LimitLSL = Convert.ToDouble(psVals[i]); break;
                    case 12215: configMachine.LimitUSL = Convert.ToDouble(psVals[i]); break;
                    case 12216: configMachine.RobotTimeOut = Convert.ToInt32(psVals[i]); break;

                    ////////////////////////////////////////////////////////////////////////////////////////////////
                    //Service Para
                    // Axis-MLC_Z
                    case 12311: _procMain.ProcDevice.Motion.m_MotionParam[0].fCommandUnit = Convert.ToDouble(psVals[i]); break;
                    case 12312: _procMain.ProcDevice.Motion.m_MotionParam[0].fPositionSpeed = Convert.ToDouble(psVals[i]); break;
                    case 12313: _procMain.ProcDevice.Motion.m_MotionParam[0].fJogSpeed = Convert.ToDouble(psVals[i]); break;
                    case 12314: _procMain.ProcDevice.Motion.m_MotionParam[0].fHomeSpeed = Convert.ToDouble(psVals[i]); break;
                    case 12315: _procMain.ProcDevice.Motion.m_MotionParam[0].fHomeOffset = Convert.ToDouble(psVals[i]); break;
                    case 12316: _procMain.ProcDevice.Motion.m_MotionParam[0].fPositiveLimit = Convert.ToDouble(psVals[i]); break;
                    case 12317: _procMain.ProcDevice.Motion.m_MotionParam[0].fNegativeLimit = Convert.ToDouble(psVals[i]); break;

                    // Axis-MLC_C1
                    case 12321: _procMain.ProcDevice.Motion.m_MotionParam[1].fCommandUnit = Convert.ToDouble(psVals[i]); break;
                    case 12322: _procMain.ProcDevice.Motion.m_MotionParam[1].fPositionSpeed = Convert.ToDouble(psVals[i]); break;
                    case 12323: _procMain.ProcDevice.Motion.m_MotionParam[1].fJogSpeed = Convert.ToDouble(psVals[i]); break;
                    case 12324: _procMain.ProcDevice.Motion.m_MotionParam[1].fHomeSpeed = Convert.ToDouble(psVals[i]); break;
                    case 12325: _procMain.ProcDevice.Motion.m_MotionParam[1].fHomeOffset = Convert.ToDouble(psVals[i]); break;
                    case 12326: _procMain.ProcDevice.Motion.m_MotionParam[1].fPositiveLimit = Convert.ToDouble(psVals[i]); break;
                    case 12327: _procMain.ProcDevice.Motion.m_MotionParam[1].fNegativeLimit = Convert.ToDouble(psVals[i]); break;

                    // Axis-MLC_C2
                    case 12331: _procMain.ProcDevice.Motion.m_MotionParam[2].fCommandUnit = Convert.ToDouble(psVals[i]); break;
                    case 12332: _procMain.ProcDevice.Motion.m_MotionParam[2].fPositionSpeed = Convert.ToDouble(psVals[i]); break;
                    case 12333: _procMain.ProcDevice.Motion.m_MotionParam[2].fJogSpeed = Convert.ToDouble(psVals[i]); break;
                    case 12334: _procMain.ProcDevice.Motion.m_MotionParam[2].fHomeSpeed = Convert.ToDouble(psVals[i]); break;
                    case 12335: _procMain.ProcDevice.Motion.m_MotionParam[2].fHomeOffset = Convert.ToDouble(psVals[i]); break;
                    case 12336: _procMain.ProcDevice.Motion.m_MotionParam[2].fPositiveLimit = Convert.ToDouble(psVals[i]); break;
                    case 12337: _procMain.ProcDevice.Motion.m_MotionParam[2].fNegativeLimit = Convert.ToDouble(psVals[i]); break;
                }

                AddMessage(String.Format("     Ecid:{0}, Value:{1}", pnEcids[i], psVals[i]));
            }

            _procMain.FormSetup.FormSetupSetting.DisplayMachineConfigToUI(configMachine);
            _procMain.FormSetup.FormSetupConnect.DisplayConnectionConfigToUI(setupComPort, setupEthernet);

            _procMain.ProcSetup.UpdateMachineConfig(configMachine);
            _procMain.ProcSetup.UpdateConnectionConfig(setupComPort, setupEthernet);
            _procMain.ProcSetup.SaveCfg();

            _procMain.ProcDevice.Motion.SaveMotorParam();

            for (int i = 0; i < (int)AXIS.MAX; i++)
                _procMain.FormService.FormServiceMotion._formMotion[i].DataRefresh();

            this.m_XGem.GEMRspChangeECV(nMsgId, 0);
            AddMessage(String.Format("[EQ ==> XGEM] GEMRspChangeECV"));
        }

        public void OnGEMECVChanged(long nCount, long[] pnEcids, string[] psVals)
        {
            //throw new Exception("The method or operation is not implemented.");
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMECVChanged"));

            for (int i = 0; i < nCount; i++)
            {
                AddMessage(String.Format("               Ecid:{0}, Value:{1}", pnEcids[i], psVals[i]));
            }
        }

        public void OnGEMReqGetDateTime(long nMsgId)
        {
            //throw new Exception("The method or operation is not implemented.");
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMReqGetDateTime"));

            string sSystemTime = DateTime.Now.ToString("yyyyMMddHHmmss");
            this.m_XGem.GEMRspGetDateTime(nMsgId, sSystemTime);
            AddMessage(String.Format("[EQ ==> XGEM] GEMRspGetDateTime:{0}", sSystemTime));
        }

        public void OnGEMRspGetDateTime(string sSystemTime)
        {
            //throw new Exception("The method or operation is not implemented.");
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMRspGetDateTime : systemtime({0})", sSystemTime));
        }

        public void OnGEMReqDateTime(long nMsgId, string sSystemTime)
        {
            //throw new Exception("The method or operation is not implemented.");
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMReqDateTime : systemtime({0})", sSystemTime));

            this.m_XGem.GEMRspDateTime(nMsgId, 0);
            AddMessage(String.Format("[EQ ==> XGEM] GEMRspDateTime"));
        }

        //public void OnGEMReqRemoteCommand(long nMsgId, string sRcmd, long nCount, string[] psNames, string[] psVals)
        //{
        //    //throw new Exception("The method or operation is not implemented.");
        //    AddMessage(String.Format("[XGEM ==> EQ] OnGEMReqRemoteCommand : Remote Command({0}), ", sRcmd);

        //    for (int i = 0; i < nCount; i++)
        //    {
        //        AddMessage(String.Format("               Name: {0}, Value: {1}", psNames[i], psVals[i]);
        //    }

        //    long[] nResult = new long[1];

        //    this.m_XGem.GEMRspRemoteCommand(nMsgId, sRcmd, 0, 1, nResult);
        //    AddMessage(String.Format("[EQ ==> XGEM] GEMRspRemoteCommand");
        //}
        /// <summary>
        /// S7F1(H->E) Process Program Load Inquire(PPI)
        /// </summary>
        /// <param name="nMsgId"></param>
        /// <param name="sPpid"></param>
        /// <param name="nLength"></param>
        public void OnGEMReqPPLoadInquire(long nMsgId, string sPpid, long nLength)
        {
            //throw new Exception("The method or operation is not implemented.");
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMReqPPLoadInquire : Ppid({0}), Length({1}) ", sPpid, nLength));

            //예외처리
            //if (!Directory.Exists(CLS_DEF.gPathDev + sPPID)) return; 

            int iResult = 0;

            sPpid = DeleteCRLF(sPpid);

            this.m_XGem.GEMRspPPLoadInquire(nMsgId, sPpid, iResult);
            AddMessage(String.Format("[EQ ==> XGEM] GEMRspPPLoadInquire : Ppid({0}), ", sPpid));
        }
        /// <summary>
        /// S7F2 H->E Process Program Load Grant (PPG)
        /// </summary>
        /// <param name="sPpid"></param>
        /// <param name="nResult"></param>
        public void OnGEMRspPPLoadInquire(string sPpid, long nResult)
        {
            //throw new Exception("The method or operation is not implemented.");
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMRspPPLoadInquire : Ppid({0}), Result({1})", sPpid, nResult));
        }


        /// <summary>
        /// S7F3 Host에서 받은 PPBODY를 로컬폴더에 저장한다.
        /// </summary>
        /// <param name="nMsgId"></param>
        /// <param name="sPPID"></param>
        /// <param name="baBody"></param>
        public void OnGEMReqPPSend(long nMsgId, string sPPID, byte[] baBody)
        {

            AddMessage(String.Format("[XGEM ==> EQ] OnGEMReqPPSend : Ppid({0}), Body({1})", sPPID, ASCIIEncoding.ASCII.GetString(baBody)));

            int iResult = 0;

            // sPPID = DeleteCRLF(sPPID);

            //TEST
            //string sPath = "NORMALRECIPE\\TEST.xml";
            //FileStream fs1 = new FileStream(sPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            //baBody = new byte[fs1.Length];
            //fs1.Read(baBody, 0, (int)fs1.Length); // 파일의 내용을 바이트 배열로
            //fs1.Close();

            try
            {
                //bin file
                var recipe = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_MEASURE_RECIPE_FOLDER + DEF_MACHINE._FILE_NORMALRECIPE_FOLDER + sPPID + ".xml";

                FileStream fs = new FileStream(recipe, FileMode.Create, FileAccess.Write, FileShare.Write);
                fs.Write(baBody, 0, (int)baBody.Length);
                fs.Close();

                //if (!File.Exists(recipe))
                {

                }

                //convert bin -> xml
                //ConvertHexstringFileToByteFile(recipe);

                //convert xml -> ini
                ConvertXmlToIni(recipe);

                _procMain.FormRecipe.AddRecipe(sPPID);
                //delete check 
                //if (Directory.Exists(strCurDir) && File.Exists(strCurDir + sPpid + ".rcp"))
                //    File.Delete(strCurDir + sPpid + ".rcp");
            }
            catch (System.Exception e)
            {
                MessageBox.Show(e.ToString() + "WRITE DEVICE Fail.");
            }

            this.m_XGem.GEMRspPPSend(nMsgId, sPPID, iResult);
            AddMessage(String.Format("[EQ ==> XGEM] GEMRspPPSend : Ppid({0}), ", sPPID));
        }

        public void OnGEMRspPPSend(string sPpid, long nResult)
        {
            //throw new Exception("The method or operation is not implemented.");
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMRspPPSend : Ppid({0}), Result({1})", sPpid, nResult));
        }
        /// <summary>
        /// S7F5 (Process Program Request(PPR))
        /// </summary>
        /// <param name="nMsgId"></param>
        /// <param name="sPpid"></param>
        public void OnGEMReqPP(long nMsgId, string sPpid)
        {
            //throw new Exception("The method or operation is not implemented.");
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMReqPP : Ppid({0})", sPpid));

            sPpid = DeleteCRLF(sPpid);
            var recipe = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_MEASURE_RECIPE_FOLDER + DEF_MACHINE._FILE_NORMALRECIPE_FOLDER + sPpid + ".ini";
            if (!File.Exists(recipe))
            {
                m_XGem.GEMRspPP(nMsgId, sPpid, ASCIIEncoding.ASCII.GetBytes(""));
                AddMessage(String.Format("[EQ ==> XGEM] GEMRspPP : Ppid({0})", sPpid));
                return;
            }

            // string recipeName = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_MEASURE_RECIPE_FOLDER + DEF_MACHINE._FILE_NORMALRECIPE_FOLDER + sPpid + ".ini";
            //String FileName = sWorkPath + sPpid + ".zip";

            //if (File.Exists(FileName))
            //{
            //    File.Delete(FileName);
            //}
            // ZIP(CLS_DEF.gPathDev + sPpid, CLS_DEF.gPathDev, sPpid);

            //convert ini -> xml
            ConvertIniToXml(recipe);
            recipe = recipe.Replace(".ini", ".xml");

            //convert xml -> bin
            //ConvertByteFileToHexstringFile(recipe);
            //recipe = recipe.Replace(".xml", ".bin");

            FileStream fs = new FileStream(recipe, FileMode.Open, FileAccess.Read, FileShare.Read);

            byte[] bArray = new byte[fs.Length];

            fs.Read(bArray, 0, (int)fs.Length); // 파일의 내용을 바이트 배열로

            fs.Close();

            m_XGem.GEMRspPP(nMsgId, sPpid, bArray);
            //m_XGem.GEMRspPPEx(nMsgId, sPpid + ".zip", CLS_DEF.gPathDev);

            //File.Delete(FileName);
            AddMessage(String.Format("[EQ ==> XGEM] GEMRspPP : Ppid({0})", sPpid));
        }

        public void OnGEMRspPP(string sPpid, string sBody)
        {
            //throw new Exception("The method or operation is not implemented.");
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMRspPP : Ppid({0}), Body({1})", sPpid, sBody));
        }
        /// <summary>
        /// S7F17 Delete Process Program Send
        /// </summary>
        /// <param name="nMsgId"></param>
        /// <param name="nCount"></param>
        /// <param name="psPpid"></param>
        public void OnGEMReqPPDelete(long nMsgId, long nCount, string[] psPpid)
        {
            //throw new Exception("The method or operation is not implemented.");
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMReqPPDelete"));

            int iResult = -1;
            string[] psTemp = new string[nCount];
            var strMsg = String.Empty;
            string[] pRcpID = Status.PJStatus._ReqVerify.pRcpID;

            for (int i = 0; i < psPpid.Length; i++)
            {
                //if Pjob using recipe

                if (!pRcpID.Contains(psPpid[i]))
                {
                    //False > True로 변경 yuntest
                    if (_procMain.ProcRecipe.DeleteMeasureRecipe(psPpid[i]) != _TRUE)
                    {
                        strMsg = "Deleting a Measurement recipe is failed";
                        WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                    }
                    else
                    {
                        //delete
                        _procMain.FormRecipe.RefreshRecipe(psPpid[i]);
                        //response
                        iResult = 0;
                        m_XGem.GEMRspPPDelete(nMsgId, nCount, psPpid, iResult);
                        //ppchange Event
                        GEMSetPPChanged(3, psPpid[i], "");
                        AddMessage(String.Format("[EQ ==> XGEM] GEMRspPPDelete"));
                        strMsg = "A Measurement recipe is deleted";
                        WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WORK, SHOW_MSB._TRUE);
                    }
                }
                else
                {
                    strMsg = "Deleting a Measurement recipe is failed";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                }


            }

        }
        /// <summary>
        /// Recipe List 
        /// </summary>
        /// <param name="nMsgId"></param>
        public void OnGEMReqPPList(long nMsgId)
        {
            //throw new Exception("The method or operation is not implemented.");
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMReqPPList"));

            long nCount = 0;

            var recipeNames = new List<string>();
            var strCurDir = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_MEASURE_RECIPE_FOLDER + DEF_MACHINE._FILE_NORMALRECIPE_FOLDER;
            //create recipe path info.
            var recipeDirInfo = new DirectoryInfo(strCurDir);
            //check dir.
            if (!recipeDirInfo.Exists)
                //Create dir.
                recipeDirInfo.Create();

            DirectoryInfo di = new DirectoryInfo(strCurDir);
            foreach (FileInfo file in di.GetFiles())
            {
                string strFileName = Path.GetFileNameWithoutExtension(file.Name);
                if (strFileName == "DEFAULT") continue;
                //Get Name
                recipeNames.Add(strFileName);
            }

            string[] saPpids = new string[recipeNames.Count];
            for (int i = 0; i < recipeNames.Count; i++)
            {
                saPpids[i] = recipeNames[i];
                nCount++;
            }

            this.m_XGem.GEMRspPPList(nMsgId, nCount, saPpids);

            AddMessage(String.Format("[EQ ==> XGEM] GEMRspPPList"));
        }

        /// <summary>
        /// S7F23 (H->E) Formatted Process Program Send(FPS)
        /// </summary>
        /// <param name="nMsgId"></param>
        /// <param name="sPpid"></param>
        /// <param name="sMdln"></param>
        /// <param name="sSoftRev"></param>
        /// <param name="nCount"></param>
        /// <param name="psCCode"></param>
        /// <param name="pnParamCount"></param>
        /// <param name="psParamNames"></param>
        public void OnGEMReqPPFmtSend(long nMsgId, string sPpid, string sMdln, string sSoftRev, long nCount, string[] psCCode, long[] pnParamCount, string[] psParamNames)
        {

            //if (CLS_FILE.bit.AUTORUN) return CLS_XComPro300.XCOM_PPFMT_ERR_PERMISSION;
            //if (CLS_DEF.bit.MANRUN) return CLS_XComPro300.XCOM_PPFMT_ERR_PERMISSION;
            //if (slList == null) return CLS_XComPro300.XCOM_PPFMT_ERR_OTHER;

            //string[] sArray = slList.GetString(0).Split(':');
            //string sPpid = sArray[1];

            //sPpid = m_GEM.DeleteCRLF(sPpid);

            ////String FileName = CLS_DEF.gPathDev + "\\" + sPpid + ".zip";

            //try
            //{
            //    // if (!File.Exists(FileName))              { return CLS_XComPro300.XCOM_PPFMT_ERR_PPID_NOTFOUND; }

            //    if (!Directory.Exists(CLS_DEF.gPathDev + "\\" + sPpid)) Directory.CreateDirectory(CLS_DEF.gPathDev + "\\" + sPpid);
            //    byte[] bArray = Encoding.UTF8.GetBytes(slList.GetString(4));


            //    //FileStream file = new FileStream(CLS_DEF.gPathDev + "\\" + sPpid + "\\" + sPpid + ".zip", FileMode.Create);
            //    FileStream file = new FileStream(CLS_DEF.gPathDev + "\\" + sPpid + "\\" + sPpid, FileMode.Create);
            //    file.Write(bArray, 0, bArray.Length);
            //    file.Close();

            //    //UNZIP(CLS_DEF.gPathDev + "\\" + sPpid, sPpid + ".zip", CLS_DEF.gPathDev + "\\" + sPpid);

            //    //StreamWriter writeFile = new StreamWriter(FileName, false, System.Text.Encoding.Default);

            //    //do
            //    //{
            //    //    string[] saTmp = slList.GetString(iListIndex).Split(':');
            //    //
            //    //    switch (iListIndex)
            //    //    {
            //    //        case 1:  sMdln    = saTmp[1];           break;
            //    //        case 2:  sSoftRev = saTmp[1];           break;
            //    //        case 3:                                 break; //Code 부분
            //    //        default: writeFile.WriteLine(saTmp[1]); break;
            //    //    }
            //    //    iListIndex++;
            //    //    if (slList.Count <= iListIndex) break;
            //    //} while (true);

            //    //writeFile.Close();
            //}
            //catch (System.Exception e)
            //{
            //    MessageBox.Show(e.ToString() + "WRITE DEVICE Fail.");
            //    return CLS_XComPro300.XCOM_PPFMT_ERR_OTHER;
            //}

            ////if (CLS_DEF.gLastDev == sPpid)
            ////{
            ////    FrmDevice.m_bReflash = true;
            ////    CLS_FILE.READ_DEVICE(CLS_DEF.m_sLastDev);
            ////}

            //return CLS_XComPro300.XCOM_PPFMT_ACCEPTED;

            //CStringList slPPFmtlist = new CStringList();
            ////throw new Exception("The method or operation is not implemented.");
            //AddMessage(String.Format("[XGEM ==> EQ] OnGEMReqPPFmtSend "));
            //AddMessage(String.Format("\tPpid:{0}, Mdln:{1}, SoftRev:{2}", sPpid, sMdln, sSoftRev));

            //slPPFmtlist.Add("sPpid:" + sPpid);
            //slPPFmtlist.Add("sMdln:" + sMdln);
            //slPPFmtlist.Add("sSoftRev:" + sSoftRev);

            //int iResult = 0;
            //int iBeforeCount = 0;
            //for (int i = 0; i < nCount; i++)
            //{
            //    AddMessage(String.Format("\tCCode:{0}", psCCode[i]));
            //    //slPPFmtlist.Add("psCCode:" + psCCode[i].ToString());
            //    for (int j = 0; j < pnParamCount[i]; j++)
            //    {
            //        AddMessage(String.Format("\tParam:{0}", psParamNames[iBeforeCount]));
            //        slPPFmtlist.Add("psParamNames:" + psParamNames[iBeforeCount]);
            //        iBeforeCount++;
            //    }
            //}

            //if (m_USER_OnGEMReqPPFmtSend != null) { iResult = m_USER_OnGEMReqPPFmtSend(slPPFmtlist); }
            //else { AddMessage(String.Format("\t[ USER_OnGemPPFmtSend Funtion NOT FOUNT ]")); }

            //switch (iResult)
            //{
            //    case XCOM_PPFMT_ERR_PERMISSION: AddMessage(String.Format("\t[ ID : {0}, PPFmt FAIl XCOM_PPFMT_ERR_PERMISSION       ]", sPpid)); break;
            //    case XCOM_PPFMT_ERR_LENGTH: AddMessage(String.Format("\t[ ID : {0}, PPFmt FAIl XCOM_PPFMT_ERR_LENGTH           ]", sPpid)); break;
            //    case XCOM_PPFMT_ERR_OVERFLOW: AddMessage(String.Format("\t[ ID : {0}, PPFmt FAIl XCOM_PPFMT_ERR_OVERFLOW         ]", sPpid)); break;
            //    case XCOM_PPFMT_ERR_PPID_NOTFOUND: AddMessage(String.Format("\t[ ID : {0}, PPFmt FAIl XCOM_PPFMT_ERR_PPID_NOTFOUND    ]", sPpid)); break;
            //    case XCOM_PPFMT_ERR_MODE_UNSUPPORTED: AddMessage(String.Format("\t[ ID : {0}, PPFmt FAIl XCOM_PPFMT_ERR_MODE_UNSUPPORTED ]", sPpid)); break;
            //    case XCOM_PPFMT_ERR_SIGNAL_TIMEOVE: AddMessage(String.Format("\t[ ID : {0}, PPFmt FAIl XCOM_PPFMT_ERR_SIGNAL_TIMEOVE   ]", sPpid)); break;
            //    case XCOM_PPFMT_ERR_OTHER: AddMessage(String.Format("\t[ ID : {0}, PPFmt FAIl XCOM_PPFMT_ERR_OTHER            ]", sPpid)); break;
            //}

            //m_USER_OnGEMPPFmt_R(slPPFmtlist);

            //this.m_XGem.GEMRspPPFmtSend(nMsgId, sPpid, iResult);
            AddMessage(String.Format("[EQ ==> XGEM] GEMRspPPFmtSend"));
        }

        public void OnGEMRspPPFmtSend(string sPpid, long nResult)
        {
            //throw new Exception("The method or operation is not implemented.");
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMRspPPFmtSend : Ppid({0}), Result({1})", sPpid, nResult));
        }

        public void OnGEMReqPPFmt(long nMsgId, string sPpid)
        {
            //throw new Exception("The method or operation is not implemented.");
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMReqPPFmt : Ppid({0})", sPpid));

            //CStringList slList = new CStringList();
            //int MAX_DEVICE_CNT = 19;
            //int MAX_OCR_SET_CNT = 11;
            //int MAX_COM_DEL_CNT = 4;
            //int MAX_OPTION_CNT = 12;
            //int MAX_MT_POS_CNT = 17;
            //slList.Add("Mdln"); //Module Number (상위에서 주는것?)
            //slList.Add("001");  //Vision
            //slList.Add("5");    //CCODE 수

            //slList.Add((MAX_DEVICE_CNT + MAX_OCR_SET_CNT + MAX_COM_DEL_CNT + MAX_OPTION_CNT + MAX_MT_POS_CNT).ToString());  //PARAM 수

            ////CCODE
            //slList.Add("0");    //DEVICE
            ////PARAMs
            //slList.Add(CLS_DEF.Dev.iVisionInspCnt.ToString());
            //slList.Add(CLS_DEF.Dev.bWaferInch.ToString());
            //slList.Add(CLS_DEF.Dev.iLDWaferCnt.ToString());
            //slList.Add(CLS_DEF.Dev.iUDWaferCnt.ToString());
            //slList.Add(CLS_DEF.Dev.iW_Row.ToString());
            //slList.Add(CLS_DEF.Dev.iW_Col.ToString());
            //slList.Add(CLS_DEF.Dev.iW_OCRReadDegree.ToString());
            //slList.Add(CLS_DEF.Dev.iW_AlignDegree.ToString());
            //slList.Add(CLS_DEF.Dev.iW_Thickness.ToString());
            //slList.Add(CLS_DEF.Dev.iOCR_RETRY_CNT.ToString());
            //slList.Add(CLS_DEF.Dev.bLDPT_SCAN.ToString());
            //slList.Add(CLS_DEF.Dev.bUDPT_SCAN.ToString());
            //slList.Add(CLS_DEF.Dev.bLDPT_AUTO_OPEN.ToString());
            //slList.Add(CLS_DEF.Dev.bUDPT_AUTO_OPEN.ToString());
            //slList.Add(CLS_DEF.Dev.iLDPT_WTR_STAGE.ToString());
            //slList.Add(CLS_DEF.Dev.iUDPT_WTR_STAGE.ToString());
            //slList.Add(CLS_DEF.Dev.iPA_WTR_STAGE.ToString());
            //slList.Add(CLS_DEF.Dev.iWIT_WTR_STAGE.ToString());
            //slList.Add(CLS_DEF.Dev.iWIT_BTM_STAGE.ToString());

            //slList.Add("1");   //OCR SETTING                     
            //slList.Add(CLS_DEF.Dev.sOCR_Resion_Row.ToString());
            //slList.Add(CLS_DEF.Dev.sOCR_Resion_Col.ToString());
            //slList.Add(CLS_DEF.Dev.sOCR_Resion_High.ToString());
            //slList.Add(CLS_DEF.Dev.sOCR_Resion_Wide.ToString());
            //slList.Add(CLS_DEF.Dev.sOCR_Char_High.ToString());
            //slList.Add(CLS_DEF.Dev.sOCR_Char_Wide.ToString());
            //slList.Add(CLS_DEF.Dev.sOCR_Thresh_Hold.ToString());
            //slList.Add(CLS_DEF.Dev.sOCR_Field_String.ToString());
            //slList.Add(CLS_DEF.Dev.sOCR_LOGGIN_IP_Adress.ToString());
            //slList.Add(CLS_DEF.Dev.sOCR_LOGGIN_ID.ToString());
            //slList.Add(CLS_DEF.Dev.sOCR_LOGGIN_PW.ToString());

            //slList.Add("2");    //COMMUNICATION DELAY                       
            //slList.Add(CLS_DEF.giLDPT_COM_DELAY.ToString());
            //slList.Add(CLS_DEF.giUDPT_COM_DELAY.ToString());
            //slList.Add(CLS_DEF.giPA_COM_DELAY.ToString());
            //slList.Add(CLS_DEF.giWTR_COM_DELAY.ToString());

            //slList.Add("3");    //OPTION USE/SKIP
            //slList.Add(CLS_DEF.gbUSE[CLS_DEF.USE_AUTORUN].ToString());
            //slList.Add(CLS_DEF.gbUSE[CLS_DEF.USE_DOOR].ToString());
            //slList.Add(CLS_DEF.gbUSE[CLS_DEF.USE_BUZZER].ToString());
            //slList.Add(CLS_DEF.gbUSE[CLS_DEF.USE_LD_RFID].ToString());
            //slList.Add(CLS_DEF.gbUSE[CLS_DEF.USE_UD_RFID].ToString());
            //slList.Add(CLS_DEF.gbUSE[CLS_DEF.USE_LD_AGV_IN].ToString());
            //slList.Add(CLS_DEF.gbUSE[CLS_DEF.USE_LD_AGV_OUT].ToString());
            //slList.Add(CLS_DEF.gbUSE[CLS_DEF.USE_UD_AGV_IN].ToString());
            //slList.Add(CLS_DEF.gbUSE[CLS_DEF.USE_UD_AGV_OUT].ToString());
            //slList.Add(CLS_DEF.gbUSE[CLS_DEF.USE_OCR].ToString());
            //slList.Add(CLS_DEF.gbUSE[CLS_DEF.USE_WTR_SCAN].ToString());
            //slList.Add(CLS_DEF.gbUSE[CLS_DEF.USE_GEM].ToString());

            //slList.Add("4");    //MOTOR POSITION
            //slList.Add(USER_OnGEMPPFmt_S_MT(CLS_DEF.mVT_X, CLS_DEF.VT_X_ALIGN_CHECK1));
            //slList.Add(USER_OnGEMPPFmt_S_MT(CLS_DEF.mVT_X, CLS_DEF.VT_X_ALIGN_CHECK2));
            //slList.Add(USER_OnGEMPPFmt_S_MT(CLS_DEF.mVT_X, CLS_DEF.VT_X_INSP_START));
            //slList.Add(USER_OnGEMPPFmt_S_MT(CLS_DEF.mVT_X, CLS_DEF.VT_X_INSP_PITCH));
            //slList.Add(USER_OnGEMPPFmt_S_MT(CLS_DEF.mTT_Y, CLS_DEF.TT_Y_LOAD));
            //slList.Add(USER_OnGEMPPFmt_S_MT(CLS_DEF.mTT_Y, CLS_DEF.TT_Y_UNLOAD));
            //slList.Add(USER_OnGEMPPFmt_S_MT(CLS_DEF.mTT_Y, CLS_DEF.TT_Y_ALIGN_CHECK1));
            //slList.Add(USER_OnGEMPPFmt_S_MT(CLS_DEF.mTT_Y, CLS_DEF.TT_Y_ALIGN_CHECK2));
            //slList.Add(USER_OnGEMPPFmt_S_MT(CLS_DEF.mTT_Y, CLS_DEF.TT_Y_INSP_START));
            //slList.Add(USER_OnGEMPPFmt_S_MT(CLS_DEF.mTT_Y, CLS_DEF.TT_Y_INSP_TRIG_START));
            //slList.Add(USER_OnGEMPPFmt_S_MT(CLS_DEF.mTT_Y, CLS_DEF.TT_Y_INSP_END));
            //slList.Add(USER_OnGEMPPFmt_S_MT(CLS_DEF.mWIRT, CLS_DEF.WIRT_READ));
            //slList.Add(USER_OnGEMPPFmt_S_MT(CLS_DEF.mCPL, CLS_DEF.CPL_LOAD));
            //slList.Add(USER_OnGEMPPFmt_S_MT(CLS_DEF.mWL, CLS_DEF.WL_LOAD));
            //slList.Add(USER_OnGEMPPFmt_S_MT(CLS_DEF.mWL, CLS_DEF.WL_UNLOAD));
            //slList.Add(USER_OnGEMPPFmt_S_MT(CLS_DEF.mVT_Z, CLS_DEF.VT_Z_ALIGN));
            //slList.Add(USER_OnGEMPPFmt_S_MT(CLS_DEF.mVT_Z, CLS_DEF.VT_Z_INSP));

            ////함수 링크 
            //CStringList slList = new CStringList();

            //slList = m_USER_OnGEMPPFmt_S(sPpid);

            //int iListIndex = 0;                                                         //
            //int iPNamesIndex = 0;
            //string sMdln = slList.GetString(iListIndex++);                              //MDLN
            //string sSoftRev = slList.GetString(iListIndex++);                           //Version
            //long nCount = Convert.ToUInt32(slList.GetString(iListIndex++));             //CCODE 수
            //long nTotalPCount = Convert.ToUInt32(slList.GetString(iListIndex++)); ;     //PARAM 수
            //long[] naPCount = new long[nCount];
            //string[] saPNames = new string[nTotalPCount];
            //string[] saCCodes = new string[nCount];

            //for (int i = 0; i < nCount; i++)
            //{
            //    saCCodes[i] = slList.GetString(iListIndex++);
            //    naPCount[i] = Convert.ToInt32(slList.GetString(iListIndex++));
            //    for (int j = 0; j < naPCount[i]; j++)
            //    {
            //        saPNames[iPNamesIndex++] = slList.GetString(iListIndex++);
            //    }
            //}

            //this.m_XGem.GEMRspPPFmt(nMsgId, sPpid, sMdln, sSoftRev, nCount, saCCodes, naPCount, saPNames);
            AddMessage(String.Format("[EQ ==> XGEM] GEMRspPPFmt"));
        }
        /// <summary>
        /// S7F26 H->E Formatted Process Program Data
        /// </summary>
        /// <param name="sPpid"></param>
        /// <param name="sMdln"></param>
        /// <param name="sSoftRev"></param>
        /// <param name="nCount"></param>
        /// <param name="psCCode"></param>
        /// <param name="pnParamCount"></param>
        /// <param name="psParamNames"></param>
        public void OnGEMRspPPFmt(string sPpid, string sMdln, string sSoftRev, long nCount, string[] psCCode, long[] pnParamCount, string[] psParamNames)
        {
            CStringList slList = new CStringList();

            //throw new Exception("The method or operation is not implemented.");
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMRspPPFmt : Ppid({0})", sPpid));
            slList.Add("sPpid:" + sPpid);
            AddMessage(String.Format("\t: Mdln({0})", sMdln));
            slList.Add("sMdln:" + sMdln);
            AddMessage(String.Format("\t: SoftRev({0})", sSoftRev));
            slList.Add("sSoftRev:" + sSoftRev);
            AddMessage(String.Format("\t: Count({0})", nCount));
            slList.Add("nCount:" + nCount);

            for (int i = 0; i < nCount; i++)
            {
                AddMessage(String.Format("\t: CCode({0})", psCCode[i]));
                slList.Add("psCCode" + i.ToString() + ":" + psCCode[i]);
                AddMessage(String.Format("\t: ParamCount({0})", pnParamCount[i]));
                slList.Add("ParamCount" + i.ToString() + ":" + pnParamCount[i]);
                for (int j = 0; j < psParamNames.Length; j++)
                {
                    AddMessage(String.Format("\t: ParamNames({0})", psParamNames[j]));
                    slList.Add("psParamNames:" + psParamNames[j]);
                }
            }
            //m_USER_OnGEMPPFmt_R(slList);
        }

        public void OnGEMRspPPFmtVerification(string sPpid, long nResult)
        {
            //throw new Exception("The method or operation is not implemented.");
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMRspPPFmtVerification : Result({0})", nResult));
        }

        public void OnGEMTerminalMessage(long nTid, string sMsg)
        {
            var popupMsg = new POPUP_GEM_MESSAGE_BOX();
            popupMsg.SetWorkText("MESSAGE from SERVER : \n" + sMsg, true, true);
            popupMsg.Dispose();

            //throw new Exception("The method or operation is not implemented.");
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMTerminalMessage : Tid({0}), Msg({1})", nTid, sMsg));
        }

        public void OnGEMTerminalMultiMessage(long nTid, long nCount, string[] psMsg)
        {
            var popupMsg = new POPUP_GEM_MESSAGE_BOX();
            string sMSG = "MESSAGE from SERVER : \n";
            for (int i = 0; i < nCount; i++)
            {
                sMSG += psMsg[i] + "\n";
            }
            popupMsg.SetWorkText(sMSG, true, true);
            popupMsg.Dispose();

            if (psMsg[0].Equals("*****[JOB PREP CANCEL]*****"))
            {
                var portid = psMsg[1].Split(':');
                if (portid[1].Trim().Substring(0, 1) == "1")
                {
                    SendS6F11_FOUP_REMOVED(LOADPORT_ID.LEFT, portid[2].Trim());

                    Status.Job_Prep[0].CJ_Name = "";
                    Status.Job_Prep[0].PJ_Name = "";
                    Status.Job_Prep[0].Recipe_Name = "";
                    Status.Job_Prep[0].FoupID = "";
                    Status.Job_Prep[0].LotID = "";
                    Status.Job_Prep[0].WaferCount = 0;
                }
                else if (portid[1].Trim().Substring(0, 1) == "2")
                {
                    SendS6F11_FOUP_REMOVED(LOADPORT_ID.RIGHT, portid[2].Trim());

                    Status.Job_Prep[1].CJ_Name = "";
                    Status.Job_Prep[1].PJ_Name = "";
                    Status.Job_Prep[1].Recipe_Name = "";
                    Status.Job_Prep[1].FoupID = "";
                    Status.Job_Prep[1].LotID = "";
                    Status.Job_Prep[1].WaferCount = 0;
                }
            }
            else if (psMsg[0].Equals("*****[JOB PREP]*****"))
            {
                var portid = psMsg[4].Split(':');
                if (portid[1].Trim().Substring(0, 1) == "1")
                {
                    Status.Job_Prep[0].CJ_Name = psMsg[1].Split(':')[1].Trim();
                    Status.Job_Prep[0].PJ_Name = psMsg[2].Split(':')[1].Trim();
                    Status.Job_Prep[0].Recipe_Name = psMsg[3].Split(':')[1].Trim();
                    Status.Job_Prep[0].FoupID = portid[2].Trim();
                    Status.Job_Prep[0].LotID = psMsg[5].Split(':')[1].Trim();
                    Status.Job_Prep[0].WaferCount = Convert.ToInt32(psMsg[5].Split(':')[1].Split('(')[1].Split(')')[0]);

                    _procMain.FormJobs._frmJobsMain.SetLeftMeasureRecipe(Status.Job_Prep[0].Recipe_Name);
                }
                else if (portid[1].Trim().Substring(0, 1) == "2")
                {
                    Status.Job_Prep[1].CJ_Name = psMsg[1].Split(':')[1].Trim();
                    Status.Job_Prep[1].PJ_Name = psMsg[2].Split(':')[1].Trim();
                    Status.Job_Prep[1].Recipe_Name = psMsg[3].Split(':')[1].Trim();
                    Status.Job_Prep[1].FoupID = portid[2].Trim();
                    Status.Job_Prep[1].LotID = psMsg[5].Split(':')[1].Trim();
                    Status.Job_Prep[1].WaferCount = Convert.ToInt32(psMsg[5].Split(':')[1].Split('(')[1].Split(')')[0]);

                    _procMain.FormJobs._frmJobsMain.SetRightMeasureRecipe(Status.Job_Prep[1].Recipe_Name);
                }
            }
            else if (psMsg[0].Equals("*****[JOB FAIL]*****"))
            {
                var portid = psMsg[1].Split(':');
                if (portid[1].Trim().Substring(0, 1) == "1")
                {
                    SendS6F11_FOUP_REMOVED(LOADPORT_ID.LEFT, portid[2].Trim());

                    Status.Job_Prep[0].CJ_Name = "";
                    Status.Job_Prep[0].PJ_Name = "";
                    Status.Job_Prep[0].Recipe_Name = "";
                    Status.Job_Prep[0].FoupID = "";
                    Status.Job_Prep[0].LotID = "";
                    Status.Job_Prep[0].WaferCount = 0;
                }
                else if (portid[1].Trim().Substring(0, 1) == "2")
                {
                    SendS6F11_FOUP_REMOVED(LOADPORT_ID.RIGHT, portid[2].Trim());

                    Status.Job_Prep[1].CJ_Name = "";
                    Status.Job_Prep[1].PJ_Name = "";
                    Status.Job_Prep[1].Recipe_Name = "";
                    Status.Job_Prep[1].FoupID = "";
                    Status.Job_Prep[1].LotID = "";
                    Status.Job_Prep[1].WaferCount = 0;
                }
            }
            else if (psMsg[0].Equals("*****[FoupID/PortID FAIL]*****"))
            {
                var portid = psMsg[1].Split(':');
                if (portid[1].Trim().Substring(0, 1) == "1")
                {
                    SendS6F11_FOUP_REMOVED(LOADPORT_ID.LEFT, portid[2].Trim());

                    Status.Job_Prep[0].CJ_Name = "";
                    Status.Job_Prep[0].PJ_Name = "";
                    Status.Job_Prep[0].Recipe_Name = "";
                    Status.Job_Prep[0].FoupID = "";
                    Status.Job_Prep[0].LotID = "";
                    Status.Job_Prep[0].WaferCount = 0;
                }
                else if (portid[1].Trim().Substring(0, 1) == "2")
                {
                    SendS6F11_FOUP_REMOVED(LOADPORT_ID.RIGHT, portid[2].Trim());

                    Status.Job_Prep[0].CJ_Name = "";
                    Status.Job_Prep[0].PJ_Name = "";
                    Status.Job_Prep[0].Recipe_Name = "";
                    Status.Job_Prep[0].FoupID = "";
                    Status.Job_Prep[0].LotID = "";
                    Status.Job_Prep[0].WaferCount = 0;
                }
            }
            else
            {

            }

            //throw new Exception("The method or operation is not implemented.");
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMTerminalMultiMessage : Tid({0}), ", nTid));

            for (int i = 0; i < nCount; i++)
            {
                AddMessage(String.Format("               B: {0}", psMsg[i]));
            }

        }

        public void OnGEMSpoolStateChanged(long nState, long nLoadState, long nUnloadState, string sFullTime, long nMaxTransmit, long nMsgNum, long nTotalNum, long nTransmitFail)
        {
            //throw new Exception("The method or operation is not implemented.");
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMSpoolStateChanged => State:{0}, LoadState:{1}, UnloadState:{2}, FullTime:{3}, MaxTransmit:{4}, MsgNum:{5}, TotalNum:{6}, TransmitFail:{7}",
                            nState, nLoadState, nUnloadState, sFullTime, nMaxTransmit, nMsgNum, nTotalNum, nTransmitFail));
        }

        public void OnXGEMStateEvent(long nState)
        {
            //throw new Exception("The method or operation is not implemented.");

            string szState = null;

            if (nState == -1) { szState = "Unknown"; }
            else if (nState == 0) { szState = "Init"; }
            else if (nState == 1) { szState = "Idle"; }
            else if (nState == 2) { szState = "Setup"; }
            else if (nState == 3) { szState = "Ready"; }
            else if (nState == 4) { szState = "Execute"; }
            else { szState = "Unknown"; }

            AddMessage(String.Format("[XGEM ==> EQ] OnXGEMStateEvent:{0}", szState));

            if (nState == 4)
            {
                this.m_XGem.GEMSetEstablish(1);
                AddMessage(String.Format("[EQ ==> XGEM] GEMSetEstablish"));
            }
        }

        public void OnGEMRspAllECInfo(long lCount, long[] plVid, string[] psName, string[] psValue, string[] psDefault, string[] psMin, string[] psMax, string[] psUnit)
        {
            AddMessage(String.Format("[XGEM ==> EQ] OnGEMRspAllECInfo"));

            for (int i = 0; i < lCount; i++)
            {
                AddMessage(String.Format(
                            "               Vid:{0}, Name:{1}, Value:{2}, Default:{3}, Min:{4}, Max:{5}, Unit:{6},",
                                plVid[i], psName[i], psValue[i], psDefault[i], psMin[i], psMax[i], psUnit[i]));
            }
        }

        #endregion

        #region 1. Initialize and Start...
        public void GEMInitialize(string sPath)
        {
            long nReturn = 0;
            string sCfg;

            sCfg = sPath;
            if ((nReturn = m_XGem.Initialize(sCfg)) == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] XGem initialized successfully ({0})", nReturn));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to initialize XGem ({0})", nReturn));
            }
        }

        public void GEMStart()
        {
            long nReturn = 0;

            if ((nReturn = m_XGem.Start()) == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] XGem started successfully ({0})", nReturn));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to start XGem ({0})", nReturn));
            }
        }

        public void GEMStop()
        {
            long nReturn = 0;

            if ((nReturn = m_XGem.Stop()) == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] XGem stopped successfully ({0})", nReturn));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to stop XGem ({0})", nReturn));
            }
        }

        public void GEMClose()
        {
            long nReturn = 0;

            if ((nReturn = m_XGem.Close()) == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] XGem closed successfully ({0})", nReturn));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to close XGem ({0})", nReturn));
            }
        }

        #endregion

        #region 2. Communication State...
        public void CommunicationEnable(int iEnable)
        {
            long nReturn = 0;

            //Argument : bState value(0: disable, 1: enable)
            nReturn = m_XGem.GEMSetEstablish(iEnable);
            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] GEMSetEstablish successfully ({0})", nReturn));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to GEMSetEstablish ({0})", nReturn));
            }
        }
        #endregion

        #region 3. Control State...
        public void GEMOffline()
        {
            long nReturn = 0;

            //Argument : None
            nReturn = m_XGem.GEMReqOffline();
            //Gem Online 구분 있는지 확인 필요 

            if (nReturn == 0)
            {

                p_CONNECTION = CONNECTION_MODE.ONLINE;
                AddMessage(string.Format("[EQ ==> XGEM] GEMReqOffline successfully ({0})", nReturn));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to GEMReqOffline ({0})", nReturn));
            }
        }

        public void GEMLocal()
        {
            long nReturn = 0;

            //Argument : None
            nReturn = m_XGem.GEMReqLocal();

            if (nReturn == 0)
            {
                p_CONNECTION = CONNECTION_MODE.ONLINE;
                AddMessage(string.Format("[EQ ==> XGEM] GEMReqLocal successfully ({0})", nReturn));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to GEMReqLocal ({0})", nReturn));
            }
        }

        public void GEMRemote()
        {
            long nReturn = 0;

            //Argument : None
            nReturn = m_XGem.GEMReqRemote();

            if (nReturn == 0)
            {
                p_CONNECTION = CONNECTION_MODE.REMOTE;
                AddMessage(string.Format("[EQ ==> XGEM] GEMReqRemote successfully ({0})", nReturn));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to GEMReqRemote ({0})", nReturn));
            }
        }

        public void GEMHostOffline()
        {
            long nReturn = 0;

            //Argument : None
            nReturn = m_XGem.GEMReqHostOffline();
            if (nReturn == 0)
            {
                p_CONNECTION = CONNECTION_MODE.OFFLINE_EQP;
                AddMessage(string.Format("[EQ ==> XGEM] Send GEMReqHostOffline successfully"));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to GEMReqHostOffline ({0})", nReturn));
            }
        }
        #endregion

        #region 4. Processing State...
        public void ProcessingState(string sState)
        {
            long nState = 0;
            string szState;

            szState = sState;

            //sState확인 해야할 것 같음 
            //szState = szState.Substring(0, szState.IndexOf("-") - 1);
            long.TryParse(szState, out nState);
            SetProcessingState((PROCESSING_STATE)nState);

        }
        #endregion

        #region 7. Process Program...
        public void GEMSetPPChanged(int iMode, string sPPID, string sBody)
        {
            // Description: Unformatted Process Program이 생성, 수정, 삭제되었을 경우 사용함.
            long nReturn = 0;

            long nSize = 0;

            byte[] arBody = ASCIIEncoding.ASCII.GetBytes(sBody);
            nSize = arBody.Length;

            //iMode : 1(Created), 2(Edited), 3(Deleted)
            nReturn = m_XGem.GEMSetPPChanged(iMode, sPPID, nSize, arBody);
            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] GEMSetPPChanged successfully"));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to GEMSetPPChanged ({0})", nReturn));
            }
        }

        public void GEMSetPPFmtChanged()
        {
            //사용시 내용 구성해줘야함. 

            // Description: Formatted Process Program이 생성, 수정, 삭제되었을 경우 사용함.
            // 주의 사항 : psParamNames는 2차원 배열 형태 정보를 1차원 배열로 나열한 것입니다.
            // nCount만큼 할당되어야 하는 인자 : psCCode, pnParamCount
            // pnParamCount 배열 값을 모두 더한 만큼 할당되어야 하는 인자 : psParamNames
            long nReturn = 0;
            long nMode = 0;
            string sPpid = "";
            string sMdln = "";
            string sSoftRev = "";
            long nCount = 0;
            string[] saCCodes = new string[2];
            long[] naPCount = new long[2];
            string[] saPNames = new string[10];


            nMode = 1;
            sPpid = "PPID001";
            sMdln = "Mdln";
            sSoftRev = "Rev001";
            nCount = 2;
            saCCodes[0] = "1";
            naPCount[0] = 5;
            saPNames[0] = "Param001";
            saPNames[1] = "Param002";
            saPNames[2] = "Param003";
            saPNames[3] = "Param004";
            saPNames[4] = "Param005";

            saCCodes[1] = "2";
            naPCount[1] = 5;
            saPNames[5] = "Param006";
            saPNames[6] = "Param007";
            saPNames[7] = "Param008";
            saPNames[8] = "Param009";
            saPNames[9] = "Param010";

            //nMode : 1(Created), 2(Edited), 3(Deleted)
            nReturn = m_XGem.GEMSetPPFmtChanged(nMode, sPpid, sMdln, sSoftRev, nCount, saCCodes, naPCount, saPNames);
            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] GEMSetPPFmtChanged successfully"));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to GEMSetPPFmtChanged ({0})", nReturn));
            }
        }

        public void GEMReqPPLoadInquireS7F1(string sPPID, int iLength)
        {
            long nReturn = 0;

            nReturn = m_XGem.GEMReqPPLoadInquire(sPPID, iLength);
            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] GEMReqPPLoadInquire successfully"));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to GEMReqPPLoadInquire ({0})", nReturn));
            }
        }

        public void GEMReqPPSendS7F3(string sPPID, string sBody)
        {
            long nReturn = 0;

            nReturn = m_XGem.GEMReqPPSend(sPPID, ASCIIEncoding.ASCII.GetBytes(sBody));
            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] GEMReqPPSend successfully"));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to GEMReqPPSend ({0})", nReturn));
            }
        }

        public void GEMReqPPS7F5(string sPPID)
        {
            long nReturn = 0;

            nReturn = m_XGem.GEMReqPP(sPPID);
            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] GEMReqPP successfully"));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to GEMReqPP ({0})", nReturn));
            }
        }

        public void GEMReqPPFmtSendS7F23()
        {
            //사용시 내용 구성해줘야함. 

            // Description: Formatted Process Program이 생성, 수정, 삭제되었을 경우 사용함.
            // 주의 사항 : psParamNames는 2차원 배열 형태 정보를 1차원 배열로 나열한 것입니다.
            // nCount만큼 할당되어야 하는 인자 : psCCode, pnParamCount
            // pnParamCount 배열 값을 모두 더한 만큼 할당되어야 하는 인자 : psParamNames
            long nReturn = 0;
            string sPpid = "";
            string sMdln = "";
            string sSoftRev = "";
            long nCount = 0;
            string[] saCCodes = new string[2];
            long[] naPCount = new long[2];
            string[] saPNames = new string[10];

            sPpid = "PPID001";
            sMdln = "Mdln";
            sSoftRev = "Rev001";
            nCount = 2;
            saCCodes[0] = "1";
            naPCount[0] = 5;
            saPNames[0] = "Param001";
            saPNames[1] = "Param002";
            saPNames[2] = "Param003";
            saPNames[3] = "Param004";
            saPNames[4] = "Param005";

            saCCodes[1] = "2";
            naPCount[1] = 5;
            saPNames[5] = "Param006";
            saPNames[6] = "Param007";
            saPNames[7] = "Param008";
            saPNames[8] = "Param009";
            saPNames[9] = "Param010";

            nReturn = m_XGem.GEMReqPPFmtSend(sPpid, sMdln, sSoftRev, nCount, saCCodes, naPCount, saPNames);
            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] GEMReqPPFmtSend successfully"));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to GEMReqPPFmtSend ({0})", nReturn));
            }
        }

        public void GEMReqPPFmtS7F25(string sPPID)
        {
            long nReturn = 0;

            nReturn = m_XGem.GEMReqPPFmt(sPPID);
            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] GEMReqPPFmt successfully"));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to GEMReqPPFmt ({0})", nReturn));
            }
        }

        public void GEMReqPPFmtVerificationS7F27()
        {
            //배열변수 정리해줘야함 
            long nReturn = 0;
            string sPpid = "";
            long nCount = 0;
            long[] naAck = new long[2];
            string[] saSeqNo = new string[2];
            string[] saError = new string[2];

            sPpid = "PPID001";
            nCount = 2;
            naAck[0] = 10; naAck[1] = 11;
            saSeqNo[0] = "1000"; saSeqNo[1] = "1001";
            saError[0] = "error1"; saError[1] = "error2";

            nReturn = m_XGem.GEMReqPPFmtVerification(sPpid, nCount, naAck, saSeqNo, saError);
            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] GEMReqPPFmtVerification successfully"));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to GEMReqPPFmtVerification ({0})", nReturn));
            }
        }
        #endregion

        #region 14. Alarm Management...
        public void GEMSetAlarm(int iMode, int iAlarmID)
        {
            long nReturn = 0;

            //0 : Alarm Clear, 1: Set Alarm 
            nReturn = this.m_XGem.GEMSetAlarm(iAlarmID, iMode);
            AddMessage(String.Format("[EQ ==> XGEM] GEMSetAlarm => ID:{0}, State:{1} ({2})", iAlarmID, 1, nReturn));
        }
        #endregion



        #region 16. Equipment Constants...
        public void GEMSetECVChanged(List<ECID_DATA> ECIDList)
        {
            long nReturn = 0;
            long nCount = 1;
            long[] naEcid = new long[1];
            string[] saVals = new string[1];

            for (int i = 0; i < ECIDList.Count; i++)
            {
                naEcid[0] = ECIDList[i].ECID_No;
                saVals[0] = ECIDList[i].Value;

                nReturn = this.m_XGem.GEMSetECVChanged(nCount, naEcid, saVals);
                AddMessage(String.Format("[EQ ==> XGEM] GEMSetECVChanged => Ecid:{0}, Val:{1} ({2})", naEcid[0], saVals[0], nReturn));
            }
        }

        public void GEMReqAllECInfo()
        {
            long nReturn = 0;
            nReturn = this.m_XGem.GEMReqAllECInfo();
            AddMessage(String.Format("[EQ ==> XGEM] GEMReqAllECInfo ({0})", nReturn));
        }
        #endregion

        #region 18. Terminal Services...
        public void TerminalMessage(short iTID, string sMsg)
        {
            long nReturn = 0;

            nReturn = this.m_XGem.GEMSetTerminalMessage(iTID, sMsg);
            AddMessage(String.Format("[EQ ==> XGEM] GEMSetTerminalMessage => Tid:{0}, Msg:{1} ({2})", iTID, sMsg, nReturn));
        }
        #endregion

        #region 20. Clock...
        public void GEMReqGetDateTime()
        {
            long nReturn = 0;
            nReturn = this.m_XGem.GEMReqGetDateTime();
            AddMessage(String.Format("[EQ ==> XGEM] GEMReqGetDateTime ({0})", nReturn));
        }
        #endregion

        #region User defined message ...
        //User Define 여기다 함수 추가
        public void UserDefinedMsg()
        {
            //    long nReturn = 0;
            //    string szTemp;
            //    short nIndex = 0;
            //    bool nBool;
            //    byte nBinary;
            //    sbyte nI1 = 0;
            //    short nI2;
            //    int nI4, nI8;
            //    byte nU1;
            //    ushort lU2;
            //    uint nU4;
            //    uint nU8;
            //    float rF4;
            //    double rF8;
            //    string sAscii;

            //    long nObjId = 0;
            //    long nS = 0;
            //    long nF = 0;
            //    long nSysbyte = 0;



            //    nIndex = (short)m_cmbUserDefinedMsg.SelectedIndex;
            //    if (nIndex == -1) { return; }

            //    szTemp = m_cmbUserDefinedMsg.Text;

            //    if (szTemp == "S101F101")
            //    {
            //        m_XGem.MakeObject(ref nObjId);
            //        // Setting values
            //        m_XGem.SetListItem(nObjId, 2);
            //        m_XGem.SetListItem(nObjId, 10);   //  L 10
            //        nI1 = VALUE_I1; m_XGem.SetInt1Item(nObjId, nI1);
            //        nI2 = VALUE_I2; m_XGem.SetInt2Item(nObjId, nI2);
            //        nI4 = VALUE_I4; m_XGem.SetInt4Item(nObjId, nI4);
            //        nI8 = VALUE_I8; m_XGem.SetInt4Item(nObjId, nI8);
            //        nU1 = VALUE_U1; m_XGem.SetUint1Item(nObjId, nU1);
            //        lU2 = VALUE_U2; m_XGem.SetUint2Item(nObjId, lU2);
            //        nU4 = VALUE_U4; m_XGem.SetUint4Item(nObjId, nU4);
            //        nU8 = VALUE_U8; m_XGem.SetUint4Item(nObjId, nU8);
            //        rF4 = VALUE_F4; m_XGem.SetFloat4Item(nObjId, rF4);
            //        rF8 = VALUE_F8; m_XGem.SetFloat8Item(nObjId, rF8);
            //        m_XGem.SetListItem(nObjId, 3);    //  L 4
            //        sAscii = VALUE_STRING;
            //        m_XGem.SetStringItem(nObjId, sAscii);
            //        nBinary = VALUE_BINARY; m_XGem.SetBinaryItem(nObjId, nBinary);
            //        nBool = VALUE_BOOL; m_XGem.SetBoolItem(nObjId, nBool);

            //        nS = 101; nF = 101; nSysbyte = 0;
            //        nReturn = m_XGem.SendSECSMessage(nObjId, nS, nF, nSysbyte);
            //        if (nReturn == 0)
            //        {
            //            AddMessage("[EQ ==> XGEM] S101F101 successfully ({0})", nReturn);
            //        }
            //        else
            //        {
            //            AddMessage("[EQ ==> XGEM] Fail to S101F101 ({0})", nReturn);
            //        }
            //    }
            //    else if (szTemp == "S101F103")
            //    {
            //        m_XGem.MakeObject(ref nObjId);
            //        // Setting values
            //        m_XGem.SetListItem(nObjId, 13);
            //        m_XGem.SetBoolItem(nObjId, VALUE_BOOL_ARR);
            //        m_XGem.SetBinaryItem(nObjId, VALUE_BINARY_ARR);
            //        m_XGem.SetUint1Item(nObjId, VALUE_U1_ARR);
            //        m_XGem.SetUint2Item(nObjId, VALUE_U2_ARR);
            //        m_XGem.SetUint4Item(nObjId, VALUE_U4_ARR);
            //        m_XGem.SetUint4Item(nObjId, VALUE_U8_ARR);
            //        m_XGem.SetInt1Item(nObjId, VALUE_I1_ARR);
            //        m_XGem.SetInt2Item(nObjId, VALUE_I2_ARR);
            //        m_XGem.SetInt4Item(nObjId, VALUE_I4_ARR);
            //        m_XGem.SetInt4Item(nObjId, VALUE_I8_ARR);
            //        m_XGem.SetFloat4Item(nObjId, VALUE_F4_ARR);
            //        m_XGem.SetFloat8Item(nObjId, VALUE_F8_ARR);
            //        m_XGem.SetStringItem(nObjId, VALUE_STRING);

            //        nS = 101; nF = 103; nSysbyte = 0;
            //        nReturn = m_XGem.SendSECSMessage(nObjId, nS, nF, nSysbyte);
            //        if (nReturn == 0)
            //        {
            //            AddMessage("[EQ ==> XGEM] S101F103 successfully ({0})", nReturn);
            //        }
            //        else
            //        {
            //            AddMessage("[EQ ==> XGEM] Fail to S101F103 ({0})", nReturn);
            //        }
            //    }
        }
        #endregion

        #region Etc...
        delegate void SetControlTextCallback(Control control, string text);
        public void SetControlText(Control control, string text)
        {
            if (control.InvokeRequired)
            {
                SetControlTextCallback d = new SetControlTextCallback(SetControlText);
                control.BeginInvoke(d, new object[] { control, text });
            }
            else
            {
                control.Text = text;
            }
        }

        delegate void AAddMessageCallBack(string format, params object[] args);
        public void AddMessage(string sTrace)
        {
            //WriteLog(sTrace, TYPE.AUTO, MSG_TYPE.WORK, SHOW_MSB._TRUE);

            m_stTrace.Trace(sTrace);
            //if (this.m_lstMsg.InvokeRequired)
            //{
            //    AAddMessageCallBack d = new AAddMessageCallBack(AddMessage);
            //    this.BeginInvoke(d, new object[] { format, args });
            //}
            //else
            //{
            //    string strMsg = DateTime.Now.ToString("[HH:mm:ss fff] ") + String.Format(format, args);

            //    m_lstMsg.Items.Add(strMsg);
            //    if (m_lstMsg.Items.Count > 100)
            //    {
            //        m_lstMsg.Items.RemoveAt(0);
            //    }
            //}
        }

        void SetProcessingState(PROCESSING_STATE eState)
        {
            long nReturn = 0;
            long nCeid = 0;
            long[] naVid = new long[1];
            string[] saValue = new string[1];


            if (m_ProcessingState == eState) { return; }

            // 1. setting status variable.
            // ProcessingState와 PreviousProcessingState 이외에도 이 이벤트에 필요한 Variable을 설정할 수 있으며
            // Event 보내기 전에 Setting을 먼저 하도록 한다.
            // Processing State
            naVid[0] = 6; saValue[0] = String.Format("{0}", (int)eState);

            nReturn = m_XGem.GEMSetVariable(1, naVid, saValue);
            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] GEMSetVariable successfully ({0})", nReturn));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to GEMSetVariable ({0})", nReturn));
            }


            // 2. send event for transition.
            //State Transition 1

            switch (m_ProcessingState)
            {
                case PROCESSING_STATE.SYSTEMPOWERUP:
                    switch (eState)
                    {
                        case PROCESSING_STATE.EMPTY:
                            //해당 Ceid 기록
                            //nCeid = 0; 
                            break;
                    }
                    break;
                case PROCESSING_STATE.EMPTY:
                    switch (eState)
                    {
                        case PROCESSING_STATE.IDLE:
                            break;
                    }
                    break;
                case PROCESSING_STATE.IDLE:
                    switch (eState)
                    {
                        case PROCESSING_STATE.STANDBY:
                            break;
                    }
                    break;
                case PROCESSING_STATE.STANDBY:
                    switch (eState)
                    {
                        case PROCESSING_STATE.IDLE:
                            break;
                        case PROCESSING_STATE.PROCESSING:
                            break;
                    }
                    break;
                case PROCESSING_STATE.PROCESSING:
                    switch (eState)
                    {
                        case PROCESSING_STATE.IDLE:
                            break;
                        case PROCESSING_STATE.STANDBY:
                            break;
                        case PROCESSING_STATE.HOLDPROCESSING:
                            break;
                    }
                    break;
                case PROCESSING_STATE.HOLDPROCESSING:
                    switch (eState)
                    {
                        case PROCESSING_STATE.IDLE:
                            break;
                        case PROCESSING_STATE.STANDBY:
                            break;
                        case PROCESSING_STATE.PROCESSING:
                            break;
                    }
                    break;
            }

            m_ProcessingState = eState;

            nReturn = m_XGem.GEMSetEvent(nCeid);
            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] GEMSetEvent successfully ({0})", nReturn));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to GEMSetEvent ({0})", nReturn));
            }
        }
        #endregion

        #endregion

        #region "CJ"
        #region DEFAULT
        void m_XGem_OnCJHOQJobChanged(string sCJobID)
        {
            Status.CJStatus._HOQJobChanged.CJobID = sCJobID;

            AddMessage(string.Format("Recieved CJHOQJobChanged CJobID = {0}", sCJobID));
        }

        void m_XGem_OnCJGetHOQJob(string sCJobID)
        {
            Status.CJStatus._GetHOQJob.CJobID = sCJobID;

            AddMessage(string.Format("Recieved CJGetHOQJob CJobID = {0}", sCJobID));
        }

        void m_XGem_OnCJRspHOQJob(string sCJobID, long nResult)
        {
            Status.CJStatus._RspHOQJob.CJobID = sCJobID;
            Status.CJStatus._RspHOQJob.Result = nResult;

            AddMessage(string.Format("Recieved CJRspHOQJob CJobID = {0}, Result = {1}", sCJobID, nResult));
        }

        void m_XGem_OnCJDeleted(string sCJobID)
        {
            Status.CJStatus._Deleted.CJobID = sCJobID;

            AddMessage(string.Format("Recieved CJDeleted CJobID = {0}", sCJobID));
        }

        void m_XGem_OnCJRspSelect(string sCJobID, long nResult)
        {
            Status.CJStatus._RspSelect.CJobID = sCJobID;
            Status.CJStatus._RspSelect.Result = nResult;

            AddMessage(string.Format("Recieved CJRspSelect CJobID = {0}, Result = {1}", sCJobID, nResult));
        }

        void m_XGem_OnCJManualStartDisplay(string sCJobID)
        {
            Status.CJStatus._ManualStartDisplay.CJobID = sCJobID;

            AddMessage(string.Format("Recieved CJManualStartDsp CJobID = {0}", sCJobID));
        }

        void m_XGem_OnCJStateChanged(string sCJobID, long nState)
        {
            Status.CJStatus._StateChanged.CJobID = sCJobID;
            Status.CJStatus._StateChanged.State = nState;

            if (nState == 0) CJReqSelect(sCJobID);

            AddMessage(string.Format("Recieved CJStateChanged CJobID = {0}, nState = {1}", sCJobID, nState));

            //m_USER_OnCJStateChanged(sCJobID, nState);
        }

        void m_XGem_OnCJCreated(string sCJobID, long nStartMethod, long nCountPRJob, string[] psPRJobID)
        {
            Status.CJStatus._Created.CJobID = sCJobID;
            Status.CJStatus._Created.StartMethod = nStartMethod;
            Status.CJStatus._Created.CountPRJob = nCountPRJob;
            Status.CJStatus._Created.pPRJobID = psPRJobID;

            ControlJobInformation CJobInfo = new ControlJobInformation();
            CJobInfo.ID = sCJobID;
            CJobInfo.AutoStart = nStartMethod == 1 ? true : false;

            AddMessage(string.Format("Recieved CJCreated CJobID = {0}, nStartMethod = {1}, nCountPRJob = {2}",
                sCJobID, nStartMethod, nCountPRJob));

            string[] psRecvPRJobID = null;
            int nCnt = (int)nCountPRJob;
            if (nCnt > 0)
            {
                psRecvPRJobID = new string[nCnt];
                CJobInfo.ProcessJobID = new string[nCnt];
                for (int i = 0; i < nCnt; i++)
                {
                    CJobInfo.ProcessJobID[i] = psRecvPRJobID[i] = psPRJobID[i];
                    AddMessage(string.Format("PRJobID PRJobID = {0}", psRecvPRJobID[i]));
                }
            }

            if (_procMain.ProcJobs._procLoadport._LeftFoupInfo != null && _procMain.ProcJobs._procLoadport._LeftFoupInfo.PJobList?.Count > 0
                        && _procMain.ProcJobs._procLoadport._LeftFoupInfo.PJobList[0].ID == CJobInfo.ProcessJobID[0])
            {
                _procMain.ProcJobs._procLoadport._LeftFoupInfo.CJobInfo = CJobInfo;
            }
            else if (_procMain.ProcJobs._procLoadport._RightFoupInfo != null && _procMain.ProcJobs._procLoadport._RightFoupInfo.PJobList?.Count > 0
                        && _procMain.ProcJobs._procLoadport._RightFoupInfo.PJobList[0].ID == CJobInfo.ProcessJobID[0])
            {
                _procMain.ProcJobs._procLoadport._RightFoupInfo.CJobInfo = CJobInfo;
            }
            else
            {
                AddMessage(string.Format("m_XGem_OnCJCreated error"));
                //var popupMsg = new POPUP_MESSAGE_BOX();
                //popupMsg.SetWorkText("Double Process Job Create Error. Please Check!!", false, false);

                //_procMain.SendGemError("Double Process Job Create Error. Please Check!!", 868);
            }
        }

        void m_XGem_OnCJRspCreate(string sCJobID, long nResult)
        {
            Status.CJStatus._RspCreate.CJobID = sCJobID;
            Status.CJStatus._RspCreate.Result = nResult;

            AddMessage(string.Format("Recieved CJRspCreate CJobID = {0}, nResult = {1}", sCJobID, nResult));
        }

        void m_XGem_OnCJRspGetAllJobID(long nCountCJob, string[] psCJobID)
        {
            Status.CJStatus._RspGetAllJobID.CountCJob = nCountCJob;
            Status.CJStatus._RspGetAllJobID.pCJobID = psCJobID;

            AddMessage(string.Format("Recieved CJRspGetAllJobID CJob count = {0}", nCountCJob));

            if (nCountCJob > 0)
            {
                string[] psRecvCJobID = new string[nCountCJob];

                for (int i = 0; i < nCountCJob; i++)
                {
                    psRecvCJobID[i] = psCJobID[i];
                    AddMessage(string.Format("CJobID={0}", psRecvCJobID[i]));
                }
            }
        }

        void m_XGem_OnCJRspGetJob(string sCJobID, long nStartMethod, long nCountPRJob, string[] psPRJobID, long nResult)
        {
            Status.CJStatus._RspGetJob.CJobID = sCJobID;
            Status.CJStatus._RspGetJob.StartMethod = nStartMethod;
            Status.CJStatus._RspGetJob.CountPRJob = nCountPRJob;
            Status.CJStatus._RspGetJob.pPRJobID = psPRJobID;
            Status.CJStatus._RspGetJob.Result = nResult;

            string sPRJobID = "";

            AddMessage(string.Format("Recieved CJRspGetJob sCJobID = {0}, nStartMethod = {1}, nCountPRJob = {2}, result = {3}",
                sCJobID, nStartMethod, nCountPRJob, nResult));

            if (nCountPRJob > 0)
            {
                for (int i = 0; i < nCountPRJob; i++)
                {
                    sPRJobID = psPRJobID[i];
                    AddMessage(string.Format("PRJobID = {0}", psPRJobID[i]));
                }
            }
        }

        void m_XGem_OnCJRspCommand(string sCJobID, long nCommand, long nResult)
        {
            Status.CJStatus._RspCommand.CJobID = sCJobID;
            Status.CJStatus._RspCommand.Command = nCommand;
            Status.CJStatus._RspCommand.Result = nResult;

            AddMessage(string.Format("Recieved CJRspCommand sCJobID = {0}, lCommand = {1}, result = {2}", sCJobID, nCommand, nResult));
        }

        void m_XGem_OnCJReqVerify(long nMsgId, string sCJobID, long nCarrierCount, string[] psCarrId, long nCountPRJob, string[] psPRJobID, long nProcessOrderMgmt, long nStartMethod)
        {
            Status.CJStatus._ReqVerify.MsgId = nMsgId;
            Status.CJStatus._ReqVerify.CJobID = sCJobID;
            Status.CJStatus._ReqVerify.CarrierCount = nCarrierCount;
            Status.CJStatus._ReqVerify.pCarrId = psCarrId;
            Status.CJStatus._ReqVerify.CountPRJob = nCountPRJob;
            Status.CJStatus._ReqVerify.pPRJobID = psPRJobID;
            Status.CJStatus._ReqVerify.ProcessOrderMgmt = nProcessOrderMgmt;
            Status.CJStatus._ReqVerify.StartMethod = nStartMethod;

            AddMessage(string.Format("Recieved CJReqVerify "));

            long lResult = 0;
            long lErrCnt = 0;
            long[] plErrorCode = null;
            string[] psErrText = null;

            CJRspVerify(nMsgId, sCJobID, lResult, lErrCnt, plErrorCode, psErrText);

            ControlJobInformation CJobInfo = new ControlJobInformation();

            CJobInfo.ID = sCJobID;
            CJobInfo.HOQState = "NOT HOQ State";
            CJobInfo.DataCollectionPlan = "NONE";
            CJobInfo.PrcsOrderMgmt = (PROCESS_ORDER_MGMT)nProcessOrderMgmt;
            CJobInfo.AutoStart = nStartMethod == 1 ? true : false;
            CJobInfo.CarrierID = psCarrId[0];

            CJobInfo.CurrentPRJob = string.Empty;
            CJobInfo.MtrlOutByStatus = string.Empty;
            CJobInfo.MtrlOutSpec = string.Empty;
            CJobInfo.PauseEvent = string.Empty;

            CJobInfo.ProcessJobID = new string[nCountPRJob];

            for (int i = 0; i < nCountPRJob; i++)
            {
                CJobInfo.ProcessJobID[i] = psPRJobID[i];
                CJobInfo.ProcessJobCtrlRule[i] = "";
                CJobInfo.ProcessJobOutputRule[i] = "";
                CJobInfo.ProcessJobStatus[i] = "";
            }

            if (_procMain.ProcJobs._procLoadport._LeftFoupInfo != null && _procMain.ProcJobs._procLoadport._LeftFoupInfo.FoupID == CJobInfo.CarrierID)
            {
                _procMain.ProcJobs._procLoadport._LeftFoupInfo.CJobInfo = CJobInfo;
            }
            else if (_procMain.ProcJobs._procLoadport._RightFoupInfo != null && _procMain.ProcJobs._procLoadport._RightFoupInfo.FoupID == CJobInfo.CarrierID)
            {
                _procMain.ProcJobs._procLoadport._RightFoupInfo.CJobInfo = CJobInfo;
            }

        }
        #endregion

        #region 1. create controljob.
        //==================================================================================================================================
        // 1. create controljob.
        //==================================================================================================================================
        public void CJReqCreate()
        {
            //배열 관리 해야함
            long nReturn = 0;
            string sCJobID = "";
            long nStartMethod = 0;
            long nPRJobCount = 0;
            string[] saPRJobID = new string[1];

            //sCJobID = txtControlJobID1.Text;
            //if (cmbStartMethod1.SelectedIndex == 0)
            //{
            //    nStartMethod = 0;
            //}
            //else
            //{
            //    nStartMethod = 1;
            //}

            nPRJobCount = 1;
            //saPRJobID[0] = txtProcessJobID1.Text;

            nReturn = m_XGem.CJReqCreate(sCJobID, nStartMethod, nPRJobCount, saPRJobID);

            if (nReturn == 0)
            {
                AddMessage(String.Format("[EQ ==> XGEM] Send CJReqCreate successfully"));
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to CJReqCreate (0)", nReturn));
            }
        }
        #endregion

        #region 2. select controljob.
        //==================================================================================================================================
        // 2. select controljob.
        //==================================================================================================================================
        public void CJReqSelect(string sCJobID)
        {
            long nReturn = 0;

            nReturn = m_XGem.CJReqSelect(sCJobID);

            if (nReturn == 0)
            {
                AddMessage(String.Format("[EQ ==> XGEM] Send CJReqSelect successfully"));
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to CJReqSelect (0)", nReturn));
            }
        }
        #endregion

        #region 4. set head of queue.
        //==================================================================================================================================
        // 4. set head of queue.
        //==================================================================================================================================
        public void CJReqHOQJob(string sCJobID)
        {
            long nReturn = 0;

            nReturn = m_XGem.CJReqHOQJob(sCJobID);

            if (nReturn == 0)
            {
                AddMessage(String.Format("[EQ ==> XGEM] Send CJReqHOQJob successfully"));
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to CJReqHOQJob (0)", nReturn));
            }
        }
        #endregion

        #region 5. request get job.
        //==================================================================================================================================
        // 5. request get job.
        //==================================================================================================================================
        public void CJReqGetJob(string sCJobID)
        {
            long nReturn = 0;

            nReturn = m_XGem.CJReqGetJob(sCJobID);

            if (nReturn == 0)
            {
                AddMessage(String.Format("[EQ ==> XGEM] Send CJReqCreate successfully"));
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to CJReqCreate (0)", nReturn));
            }
        }
        #endregion

        #region 7. delete job information.
        //==================================================================================================================================
        // 7. delete job information.
        //==================================================================================================================================
        public void CJDelJobInfo(string sCJobID)
        {
            long nReturn = 0;

            nReturn = m_XGem.CJDelJobInfo(sCJobID);
            if (nReturn == 0)
            {
                AddMessage(String.Format("[EQ ==> XGEM] Send CJDelJobInfo successfully"));
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to CJDelJobInfo (0)", nReturn));
            }
        }
        #endregion

        #region 8. other operation.
        //==================================================================================================================================
        // 8. other operation.
        //==================================================================================================================================
        public void CJGetHOQJob()
        {
            long nReturn = 0;

            nReturn = m_XGem.CJGetHOQJob();
            if (nReturn == 0)
            {
                AddMessage(String.Format("[EQ ==> XGEM] Send CJGetHOQJob successfully"));
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to CJGetHOQJob (0)", nReturn));
            }
        }

        public void CJGetAllJobInfo()
        {
            //변수 관리 해야함. 
            long nReturn = 0;
            long nObjID = 0;
            long nCJobCount = 0;

            string sCJobID = "";
            long nState = 0;
            long nAutoStart = 0;
            long nPRJobCount = 0;

            nReturn = m_XGem.CJGetAllJobInfo(ref nObjID, ref nCJobCount);
            if (nReturn == 0)
            {
                AddMessage("[EQ ==> XGEM] Send CJGetAllJobInfo successfully");

                for (int i = 0; i < nCJobCount; i++)
                {
                    nReturn = m_XGem.GetCtrlJobID(nObjID, i, ref sCJobID);
                    if (nReturn == 0)
                    {
                        AddMessage(String.Format("Send GetCtrlJobID successfully CJobID={0}", sCJobID));
                    }
                    else
                    {
                        AddMessage(String.Format("Fail to GetCtrlJobID ({0})", nReturn));
                    }

                    nReturn = m_XGem.GetCtrlJobState(nObjID, i, ref nState);
                    if (nReturn == 0)
                    {
                        AddMessage(String.Format("Send GetCtrlJobState successfully State={0}", nState));
                    }
                    else
                    {
                        AddMessage(String.Format("Fail to GetCtrlJobState ({0})", nReturn));
                    }

                    nReturn = m_XGem.GetCtrlJobStartMethod(nObjID, i, ref nAutoStart);
                    if (nReturn == 0)
                    {
                        AddMessage(String.Format("Send GetCtrlJobStartMethod successfully AutoStart={0}", nAutoStart));
                    }
                    else
                    {
                        AddMessage(String.Format("Fail to GetCtrlJobStartMethod ({0})", nReturn));
                    }

                    nReturn = m_XGem.GetCtrlJobPRJobCount(nObjID, i, ref nPRJobCount);
                    if (nReturn == 0)
                    {
                        AddMessage(String.Format("Send GetCtrlJobPRJobCount successfully PRJobCount={0}", nPRJobCount));
                    }
                    else
                    {
                        AddMessage(String.Format("Fail to GetCtrlJobPRJobCount ({0})", nReturn));
                    }

                    string[] saPRJobID = new string[nPRJobCount];
                    nReturn = m_XGem.GetCtrlJobPRJobIDs(nObjID, i, nPRJobCount, ref saPRJobID);
                    if (nReturn == 0)
                    {
                        AddMessage(String.Format("Send GetCtrlJobPRJobIDs successfully PRJobCount={0}", nPRJobCount));

                        for (int j = 0; j < nPRJobCount; j++)
                        {
                            AddMessage(String.Format("PRJobID={0}", saPRJobID[j]));
                        }
                    }
                    else
                    {
                        AddMessage(String.Format("Fail to GetCtrlJobPRJobIDs ({0})", nReturn));
                    }

                }
                m_XGem.GetCtrlJobClose(nObjID);
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to CJGetHOQJob ({0})", nReturn));
            }
        }

        public void CJReqGetAllJobID()
        {
            long nReturn = 0;

            nReturn = m_XGem.CJReqGetAllJobID();
            if (nReturn == 0)
            {
                AddMessage(String.Format("[EQ ==> XGEM] Send CJReqGetAllJobID successfully"));
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to CJReqGetAllJobID (0)", nReturn));
            }
        }

        public void CJDelAllJobInfo()
        {
            long nReturn = 0;

            nReturn = m_XGem.CJDelAllJobInfo();
            if (nReturn == 0)
            {
                AddMessage(String.Format("[EQ ==> XGEM] Send CJDelAllJobInfo successfully"));
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to CJDelAllJobInfo (0)", nReturn));
            }
        }

        public void CJRspVerify(long nMsgId, string sCJobID, long nResult, long nErrCount, long[] pnErrCode, string[] psErrText)
        {
            long nReturn = 0;

            nReturn = m_XGem.CJRspVerify(nMsgId, sCJobID, nResult, nErrCount, pnErrCode, psErrText);
            if (nReturn == 0)
            {
                AddMessage(String.Format("[EQ ==> XGEM] Send CJRspVerify successfully"));
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to CJRspVerify (0)", nReturn));
            }
        }
        #endregion

        #region 3. request command.
        //==================================================================================================================================
        // 3. request command.
        //==================================================================================================================================
        public void CJReqCommand(string sCJobID, long iCommand, string sPName, string sPValue)
        {
            long nReturn = 0;

            nReturn = m_XGem.CJReqCommand(sCJobID, iCommand, sPName, sPValue);

            if (nReturn == 0)
            {
                AddMessage(String.Format("[EQ ==> XGEM] Send CJReqCommand successfully"));
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to CJReqCommand (0)", nReturn));
            }
        }
        #endregion

        #region 6. set controljob information.
        //==================================================================================================================================
        // 6. set controljob information.
        //==================================================================================================================================
        public void CJSetJobInfo()
        {
            //변수 관리 해야함 
            long nReturn = 0;

            string sCJobID = "";
            long nState = 0;
            long nStartMethod = 0;
            long nPRJobCount = 0;
            string[] saPJobID = new string[1];

            nReturn = m_XGem.CJSetJobInfo(sCJobID, nState, nStartMethod, nPRJobCount, saPJobID);

            if (nReturn == 0)
            {
                AddMessage(String.Format("[EQ ==> XGEM] Send CJSetJobInfo successfully"));
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to CJSetJobInfo (0)", nReturn));
            }
        }

        public void CJGetAttribute()
        {
            ////변수 관리해야함. 
            //long nRet = 0;
            //long lMsgId = 0;
            //long lAttrId = 0;
            //short nValue = 0;
            //long lCount = 0;
            //long lItem0 = 0, lItem1 = 0, lItem2 = 0, lItem3 = 0, lItem4 = 0;
            //double dValue = 0;
            //// CString sValue = "";
            //string sValue = "";

            //byte[] pnaValue;
            //uint[] pndValue;

            //// nRet = m_XGem.OpenGEMObject(ref lMsgId, "ControlJob", txtCtrolJob.Text);
            //if (nRet >= 0)
            //{
            //    m_XGem.GetAttrData(ref lAttrId, lMsgId, "CurrentPRJob");
            //    m_XGem.GetListItem(lAttrId, ref lCount);
            //    for (int i = 0; i < lCount; i++)
            //    {
            //        m_XGem.GetStringItem(lAttrId, ref sValue);
            //        AddMessage(string.Format("PRJobID : {0}", sValue));
            //    }

            //    m_XGem.GetAttrData(ref lAttrId, lMsgId, "DataCollectionPlan");
            //    m_XGem.GetStringItem(lAttrId, ref sValue);
            //    AddMessage(string.Format("DataCollectionPlan : {0}", sValue));

            //    m_XGem.GetAttrData(ref lAttrId, lMsgId, "CarrierInputSpec");
            //    m_XGem.GetListItem(lAttrId, ref lCount);
            //    for (int i = 0; i < lCount; i++)
            //    {
            //        m_XGem.GetStringItem(lAttrId, ref sValue);
            //        AddMessage(string.Format("Carrier ID : {0}", sValue));
            //    }

            //    m_XGem.GetAttrData(ref lAttrId, lMsgId, "MtrlOutSpec");
            //    m_XGem.GetListItem(lAttrId, ref lCount);
            //    for (int i = 0; i < lCount; i++)
            //    {
            //        m_XGem.GetListItem(lAttrId, ref lItem0);
            //        m_XGem.GetListItem(lAttrId, ref lItem1);
            //        m_XGem.GetStringItem(lAttrId, ref sValue);
            //        m_XGem.GetListItem(lAttrId, ref lItem2);

            //        pnaValue = new byte[lItem2];
            //        for (int j = 0; j < lItem2; j++)
            //        {
            //            m_XGem.GetUint1Item(lAttrId, ref pnaValue);
            //            AddMessage(string.Format("\tsrc SlotNO : {0}\n", pnaValue[j]));
            //        }

            //        m_XGem.GetListItem(lAttrId, ref lItem1);
            //        m_XGem.GetStringItem(lAttrId, ref sValue);
            //        m_XGem.GetListItem(lAttrId, ref lItem2);
            //        pnaValue = new byte[lItem2];
            //        for (int j = 0; j < lItem2; j++)
            //        {
            //            m_XGem.GetUint1Item(lAttrId, ref pnaValue);
            //            AddMessage(string.Format("\tdest SlotNO : {0}\n", pnaValue[j]));
            //        }
            //    }

            //    m_XGem.GetAttrData(ref lAttrId, lMsgId, "MtrlOutByStatus");
            //    m_XGem.GetListItem(lAttrId, ref lCount);
            //    pnaValue = new byte[lCount];
            //    for (int i = 0; i < lCount; i++)
            //    {
            //        m_XGem.GetListItem(lAttrId, ref lItem0);
            //        m_XGem.GetUint1Item(lAttrId, ref pnaValue);
            //        AddMessage(string.Format("\tMaterial Status : {0}\n", pnaValue[i]));

            //        m_XGem.GetListItem(lAttrId, ref lItem1);
            //        m_XGem.GetStringItem(lAttrId, ref sValue);
            //        m_XGem.GetListItem(lAttrId, ref lItem2);
            //        pnaValue = new byte[lItem2];
            //        for (int j = 0; j < lItem2; j++)
            //        {
            //            m_XGem.GetUint1Item(lAttrId, ref pnaValue);
            //            AddMessage(string.Format("\tSlotNO  : {0}\n", pnaValue[j]));
            //        }
            //    }

            //    m_XGem.GetAttrData(ref lAttrId, lMsgId, "PauseEvent");
            //    m_XGem.GetListItem(lAttrId, ref lCount);
            //    pndValue = new uint[lCount];
            //    for (int i = 0; i < lCount; i++)
            //    {
            //        m_XGem.GetUint4Item(lAttrId, ref pndValue);
            //        AddMessage(string.Format("\tEventID  : {0}\n", pndValue[i]));
            //    }

            //    m_XGem.GetAttrData(ref lAttrId, lMsgId, "PRJobStatusList");
            //    m_XGem.GetListItem(lAttrId, ref lCount);
            //    pnaValue = new byte[lCount];
            //    for (int i = 0; i < lCount; i++)
            //    {
            //        m_XGem.GetListItem(lAttrId, ref lItem0);
            //        m_XGem.GetStringItem(lAttrId, ref sValue);
            //        AddMessage(string.Format("PRJobID  : {0}\n", sValue));
            //        m_XGem.GetUint1Item(lAttrId, ref pnaValue);
            //        AddMessage(string.Format("PRJobState  : {0}\n", pnaValue[i]));
            //    }

            //    m_XGem.GetAttrData(ref lAttrId, lMsgId, "ProcessingCtrlSpec");
            //    m_XGem.GetListItem(lAttrId, ref lCount);
            //    for (int i = 0; i < lCount; i++)
            //    {
            //        m_XGem.GetListItem(lAttrId, ref lItem0);
            //        m_XGem.GetStringItem(lAttrId, ref sValue);
            //        AddMessage(string.Format("\tPRJobID  : {0}\n", sValue));
            //        m_XGem.GetListItem(lAttrId, ref lItem1);
            //        for (int j = 0; j < lItem1; j++)
            //        {
            //            m_XGem.GetListItem(lAttrId, ref lItem2);
            //            m_XGem.GetStringItem(lAttrId, ref sValue);
            //            AddMessage(string.Format("\tRuleName  : {0}\n", sValue));
            //            m_XGem.GetStringItem(lAttrId, ref sValue);
            //            AddMessage(string.Format("\tRuleValue  : {0}\n", sValue));
            //        }

            //        m_XGem.GetListItem(lAttrId, ref lItem1);
            //        pnaValue = new byte[lItem1];
            //        for (int j = 0; j < lItem1; j++)
            //        {
            //            m_XGem.GetListItem(lAttrId, ref lItem2);
            //            m_XGem.GetUint1Item(lAttrId, ref pnaValue);
            //            AddMessage(string.Format("\tOutputRuleStatus  : {0}\n", pnaValue[j]));
            //            m_XGem.GetStringItem(lAttrId, ref sValue);
            //            AddMessage(string.Format("\tOutputRuleValue  : {0}\n", sValue));
            //        }
            //    }

            //    m_XGem.GetAttrData(ref lAttrId, lMsgId, "ProcessOrderMgmt");

            //    pnaValue = new byte[1];
            //    m_XGem.GetUint1Item(lAttrId, ref pnaValue);
            //    AddMessage(string.Format("ProcessOrderMgmt  : {0}\n", pnaValue[0]));

            //    m_XGem.GetAttrData(ref lAttrId, lMsgId, "StartMethod");
            //    m_XGem.GetUint1Item(lAttrId, ref pnaValue);
            //    AddMessage(string.Format("StartMethod  : {0}\n", pnaValue[0]));

            //    m_XGem.GetAttrData(ref lAttrId, lMsgId, "State");
            //    m_XGem.GetUint1Item(lAttrId, ref pnaValue);
            //    AddMessage(string.Format("State  : {0}\n", pnaValue[0]));
            //}
            //m_XGem.CloseGEMObject(lMsgId);
        }
        #endregion

        #endregion

        #region "PJ"
        #region DEFAULT
        void m_XGem_OnPJReqSetMtrlOrder(long nMsgID, long nMtrlOrder)
        {
            Status.PJStatus._ReqSetMtrlOrder.MsgID = nMsgID;
            Status.PJStatus._ReqSetMtrlOrder.MtrlOrder = nMtrlOrder;

            AddMessage(string.Format("Recieved {0} nMtrlOrder = {1}", "PJReqSetMtrlOrder", nMtrlOrder));
            m_XGem.PJRspSetMtrlOrder(nMsgID, nMtrlOrder);

            AddMessage(string.Format("Send {0} Result = {1}", "PJRspSetMtrlOrder", nMtrlOrder));
        }

        void m_XGem_OnPJReqSetStartMethod(long nMsgID, long nPJobCount, string[] psPJobID, long nProcessStart)
        {
            Status.PJStatus._ReqSetStartMethod.MsgID = nMsgID;
            Status.PJStatus._ReqSetStartMethod.PJobCount = nPJobCount;
            Status.PJStatus._ReqSetStartMethod.pPJobID = psPJobID;
            Status.PJStatus._ReqSetStartMethod.ProcessStart = nProcessStart;

            AddMessage(string.Format("Recieved {0} nProcessStart = {1}", "PJReqSetStartMethod", nProcessStart));

            long[] plErrCode = new long[0];
            string[] psErrText = new string[0];

            m_XGem.PJRspSetStartMethod(nMsgID,
                                        nPJobCount,
                                        psPJobID,
                                        1, // result
                                        0, // err count
                                        plErrCode,
                                        psErrText);

            AddMessage(string.Format("Send {0} Result = {1}", "PJRspSetStartMethod", 1));
        }

        void m_XGem_OnPJReqSetRecipeVariable(long nMsgID, string sPJobID, long nRcpCount, string[] psRcpParName, string[] psRcpParValue)
        {
            Status.PJStatus._ReqSetRecipeVariable.MsgID = nMsgID;
            Status.PJStatus._ReqSetRecipeVariable.PJobID = sPJobID;
            Status.PJStatus._ReqSetRecipeVariable.RcpCount = nRcpCount;
            Status.PJStatus._ReqSetRecipeVariable.pRcpParName = psRcpParName;
            Status.PJStatus._ReqSetRecipeVariable.pRcpParValue = psRcpParValue;

            AddMessage(string.Format("Recieved {0} sPJobID = {1}", "PJReqSetRecipeVariable", sPJobID));

            long[] plErrCode = new long[0];
            string[] psErrText = new string[0];

            m_XGem.PJRspSetRcpVariable(nMsgID,
                                        sPJobID,
                                        1, // Result
                                        0, //ErrCount
                                        plErrCode,
                                        psErrText);

            AddMessage(string.Format("Send {0} sPJobID = {1}", "PJRspSetRcpVariable", sPJobID));
        }

        void m_XGem_OnPJDeleted(string sPJobID)
        {
            Status.PJStatus._Deleted.PJobID = sPJobID;

            AddMessage(string.Format("Recieved {0} sPJobID = {1}", "PJDeleted", sPJobID));
        }

        void m_XGem_OnPJSettingUpStart(string sPJobID)
        {
            Status.PJStatus._SettingUpStart.PJobID = sPJobID;

            AddMessage(string.Format("Recieved {0} sPJobID = {1}", "PJSettingUpStart", sPJobID));

            m_XGem.PJSettingUpStart(sPJobID);
            AddMessage(string.Format("Send {0} sPJobID = {1}", "PJSettingUpStart", sPJobID));
        }

        void m_XGem_OnPJManualStartDisplay(string sPJobID)
        {
            Status.PJStatus._ManualStartDisplay.PJobID = sPJobID;

            AddMessage(string.Format("Recieved {0} sPJobID = {1}", "PJManualStartDisplay", sPJobID));
            string sMsg = "";
            sMsg = string.Format("Do you want process job ({0})s manual start?", sPJobID);

            if (DialogResult.OK == MessageBox.Show(sMsg))
            {
                //F_GemBox dlg = new F_GemBox();
                //dlg.SetDisplayType(sMsg);
                //dlg.ShowDialog();

                //if (dlg.bReulst == true)
                //{
                //    m_XGem.PJReqCommand(1, sPJobID);
                //    AddMessage(string.Format("Send Manual start ok, {0} sPJobID = {1}, command = {2}", "PJReqCommand", sPJobID, 1));
                //}
                //else
                //{
                //    m_XGem.PJReqCommand(6, sPJobID);
                //    AddMessage(string.Format("Send Manual start cancel, {0} sPJobID = {1}, command = {2}", "PJReqCommand", sPJobID, 6));
                //}
            }
        }

        void m_XGem_OnPJReqCommand(long nMsgID, string sPJobID, long nCommand)
        {
            Status.PJStatus._ReqCommand.MsgID = nMsgID;
            Status.PJStatus._ReqCommand.PJobID = sPJobID;
            Status.PJStatus._ReqCommand.Command = nCommand;

            short nResult = 0;
            long lResult = 0;
            long lErrCount = 0;
            long[] plErrCode = null;
            string[] psErrText = null;

            AddMessage(string.Format("Recieved {0} sPJobID = {1}, nCommand = {2}", "PJReqCommand", sPJobID, nCommand));
            nResult = 0;

            if (nResult == 0)
            {
                lResult = 1;
                m_XGem.PJRspCommand(nMsgID, nCommand, sPJobID, lResult, lErrCount, plErrCode, psErrText);
                AddMessage(String.Format("[EQ ==> XGEM] Send PJRspCommand successfully"));

                if (nCommand == 1) // START
                {
                    m_XGem.PJSetState(sPJobID, 3/*(long)PRJobState.Pj_Processing*/);
                    AddMessage(String.Format("[EQ ==> XGEM] Send PJSetState (Start) successfully"));
                }
                else if (nCommand == 2)	// pause
                {
                    m_XGem.PJSetState(sPJobID, 6/*(long)_ePRJobState.Pj_Pausing*/);
                    m_XGem.PJSetState(sPJobID, 7/*(long)_ePRJobState.Pj_Paused*/);
                    AddMessage(String.Format("[EQ ==> XGEM] Send PJSetState (Pause) successfully"));
                }
                else if (nCommand == 3)	// resume
                {
                    m_XGem.PJSetState(sPJobID, 3/*(long)_ePRJobState.Pj_Processing*/);
                    AddMessage(String.Format("[EQ ==> XGEM] Send PJSetState (Resume) successfully"));
                }
                else if (nCommand == 4)	// stop
                {
                    m_XGem.PJSetState(sPJobID, 8/*(long)_ePRJobState.Pj_Stopping*/);
                    m_XGem.PJSetState(sPJobID, 10/*(long)_ePRJobState.Pj_Stopped*/);
                    AddMessage(String.Format("[EQ ==> XGEM] Send PJSetState (Stop) successfully"));
                }
                else if (nCommand == 5)	// abort
                {
                    m_XGem.PJSetState(sPJobID, 9/*(long)_ePRJobState.Pj_Aborting*/);
                    m_XGem.PJSetState(sPJobID, 11/*(long)_ePRJobState.Pj_Aborted*/);
                    AddMessage(String.Format("[EQ ==> XGEM] Send PJSetState (Abort) successfully"));
                }
                else if (nCommand == 6)	// cancel
                {
                    m_XGem.PJSetState(sPJobID, 12/*(long)_ePRJobState.Pj_JobCanceled*/); // State 확인 필요.
                    AddMessage(String.Format("[EQ ==> XGEM] Send PJSetState (Cancel) successfully"));
                }
            }
        }

        void m_XGem_OnPJStateChanged(string sPJobID, long nState)
        {
            Status.PJStatus._StateChanged.PJobID = sPJobID;
            Status.PJStatus._StateChanged.State = nState;

            AddMessage(string.Format("Recieved {0} sPJobID = {1}, nState = {2}", "PJStateChanged", sPJobID, nState));

            if (nState == 1/*(long)_ePRJobState.Pj_SettingUp*/)
            {
                bool bSettingComp = false;

                if (_procMain.ProcJobs._procLoadport._LeftFoupInfo != null && _procMain.ProcJobs._procLoadport._LeftFoupInfo.PJobList?.Count != 0)
                {
                    for (int i = 0; i < _procMain.ProcJobs._procLoadport._LeftFoupInfo.PJobList.Count; i++)
                    {
                        if (_procMain.ProcJobs._procLoadport._LeftFoupInfo.PJobList[i].ID == sPJobID)
                        {
                            _procMain.FormJobs._frmJobsMain.SetLeftGridViewCheck(_procMain.ProcJobs._procLoadport._LeftFoupInfo.PJobList[i].MeterialInfo.RunSlotNo);
                            m_XGem.PJSettingUpCompt(sPJobID);
                            bSettingComp = true;
                            break;
                        }
                    }
                }
                if (_procMain.ProcJobs._procLoadport._RightFoupInfo != null && _procMain.ProcJobs._procLoadport._RightFoupInfo.PJobList?.Count != 0)
                {
                    for (int i = 0; i < _procMain.ProcJobs._procLoadport._RightFoupInfo.PJobList.Count; i++)
                    {
                        if (_procMain.ProcJobs._procLoadport._RightFoupInfo.PJobList[i].ID == sPJobID)
                        {
                            _procMain.FormJobs._frmJobsMain.SetRightGridViewCheck(_procMain.ProcJobs._procLoadport._RightFoupInfo.PJobList[i].MeterialInfo.RunSlotNo);
                            m_XGem.PJSettingUpCompt(sPJobID);
                            bSettingComp = true;
                            break;
                        }
                    }
                }
                if (!bSettingComp)
                {

                }
            }
            else if (nState == 3)
            {
                if (_procMain.ProcJobs._procLoadport._LeftFoupInfo != null && _procMain.ProcJobs._procLoadport._LeftFoupInfo.PJobList?.Count != 0)
                {
                    for (int i = 0; i < _procMain.ProcJobs._procLoadport._LeftFoupInfo.PJobList.Count; i++)
                    {
                        if (_procMain.ProcJobs._procLoadport._LeftFoupInfo.PJobList[i].ID == sPJobID)
                        {
                            CMSSetCarrierAccessing("LP1", 1, _procMain.ProcJobs._procLoadport._LeftFoupInfo.FoupID);
                            _procMain.ProcJobs._procLoadport._LeftFoupInfo.RunPJobID.Add(sPJobID);
                            break;
                        }
                    }
                }
                if (_procMain.ProcJobs._procLoadport._RightFoupInfo != null && _procMain.ProcJobs._procLoadport._RightFoupInfo.PJobList?.Count != 0)
                {
                    for (int i = 0; i < _procMain.ProcJobs._procLoadport._RightFoupInfo.PJobList.Count; i++)
                    {
                        if (_procMain.ProcJobs._procLoadport._RightFoupInfo.PJobList[i].ID == sPJobID)
                        {
                            CMSSetCarrierAccessing("LP2", 1, _procMain.ProcJobs._procLoadport._RightFoupInfo.FoupID);
                            _procMain.ProcJobs._procLoadport._RightFoupInfo.RunPJobID.Add(sPJobID);
                            break;
                        }
                    }
                }
            }
            //m_USER_OnPJStateChanged(nState);
        }

        void m_XGem_OnPJCreated(string sPJobID, long nMtrlFormat, long nAutoStart, long nMtrlOrder, long nMtrlCount, string[] psMtrlID, string[] psSlotInfo, long nRcpMethod, string sRcpID, long nRcpParCount, string[] psRcpParName, string[] psRcpParValue)
        {
            Status.PJStatus._Created.PJobID = sPJobID;
            Status.PJStatus._Created.MtrlFormat = nMtrlFormat;
            Status.PJStatus._Created.AutoStart = nAutoStart;
            Status.PJStatus._Created.MtrlOrder = nMtrlOrder;
            Status.PJStatus._Created.MtrlCount = nMtrlCount;
            Status.PJStatus._Created.pMtrlID = psMtrlID;
            Status.PJStatus._Created.pSlotInfo = psSlotInfo;
            Status.PJStatus._Created.RcpMethod = nRcpMethod;
            Status.PJStatus._Created.RcpID = sRcpID;
            Status.PJStatus._Created.RcpParCount = nRcpParCount;
            Status.PJStatus._Created.pRcpParName = psRcpParName;
            Status.PJStatus._Created.pRcpParValue = psRcpParValue;

            AddMessage(string.Format("Recieved {0}", "PJCreated"));
            AddMessage(string.Format("PRJobID = {0}", sPJobID));
            AddMessage(string.Format("nMtrlFormat = {0}", nMtrlFormat));
            AddMessage(string.Format("nAutoStart = {0}", nAutoStart));
            AddMessage(string.Format("nMtrlOrder = {0}", nMtrlOrder));
            AddMessage(string.Format("nMtrlCount = {0}", nMtrlCount));

            for (int i = 0; i < nRcpParCount; i++)
            {
                AddMessage(string.Format("psRcpParName = {0}", psRcpParName[i]));
                AddMessage(string.Format("psRcpParValue = {0}", psRcpParValue[i]));
            }
        }

        void m_XGem_OnPJReqVerify(long nMsgID, long nPJobCount, string[] psPJobID, long[] pnMtrlFormat, long[] pnAutoStart, long[] pnMtrlOrder, long[] pnMtrlCount, string[] psMtrlID, string[] psSlotInfo, long[] pnRcpMethod, string[] psRcpID, long[] pnRcpParCount, string[] psRcpParName, string[] psRcpParValue)
        {
            Status.PJStatus._ReqVerify.MsgID = nMsgID;
            Status.PJStatus._ReqVerify.PJobCount = nPJobCount;
            Status.PJStatus._ReqVerify.pPJobID = psPJobID;
            Status.PJStatus._ReqVerify.pMtrlFormat = pnMtrlFormat;
            Status.PJStatus._ReqVerify.pAutoStart = pnAutoStart;
            Status.PJStatus._ReqVerify.pMtrlOrder = pnMtrlOrder;
            Status.PJStatus._ReqVerify.pMtrlCount = pnMtrlCount;
            Status.PJStatus._ReqVerify.pMtrlID = psMtrlID;
            Status.PJStatus._ReqVerify.pSlotInfo = psSlotInfo;
            Status.PJStatus._ReqVerify.pRcpMethod = pnRcpMethod;
            Status.PJStatus._ReqVerify.pRcpID = psRcpID;
            Status.PJStatus._ReqVerify.pRcpParCount = pnRcpParCount;
            Status.PJStatus._ReqVerify.pRcpParName = psRcpParName;
            Status.PJStatus._ReqVerify.pRcpParValue = psRcpParValue;

            int nMtrlCnt = 0, nRcpParCnt = 0;
            int nIndex1 = 0, nIndex2 = 0;
            bool bIsAddPJob = false;

            for (int i = 0; i < nPJobCount; i++)
            {
                var PJobInfo = new ProcessJobInformation();

                AddMessage(string.Format("PRJobID = {0}", psPJobID[i]));
                AddMessage(string.Format("MtrlFormat = {0}", pnMtrlFormat[i]));
                AddMessage(string.Format("AutoStart = {0}", pnAutoStart[i]));
                AddMessage(string.Format("MtrlOrder = {0}", pnMtrlOrder[i]));
                AddMessage(string.Format("MtrlCount = {0}", pnMtrlCount[i]));

                PJobInfo.ID = psPJobID[i];
                PJobInfo.InitiatingState = "";
                PJobInfo.MeterialFormat = (int)pnMtrlFormat[i];
                PJobInfo.RcpMethod = (int)pnRcpMethod[i];
                PJobInfo.RcpID = psRcpID[i];
                PJobInfo.AutoStart = pnAutoStart[i] == 1 ? true : false;
                PJobInfo.MeterialOrder = (int)pnMtrlOrder[i];

                nMtrlCnt = (int)pnMtrlCount[i];
                string sCarrierID = "";
                string sSlotInfo = "";

                for (int j = 0; j < nMtrlCnt; j++)
                {
                    sCarrierID = psMtrlID[nIndex1];
                    sSlotInfo = psSlotInfo[nIndex1];
                    //"3311111111111111111111113"
                    AddMessage(string.Format("CarrierID = {0}", sCarrierID));
                    AddMessage(string.Format("SlotInfo = {0}", sSlotInfo));

                    PJobInfo.MeterialInfo.CarrierID = psMtrlID[nIndex1];
                    PJobInfo.MeterialInfo.SlotInfo = psSlotInfo[nIndex1];
                    for (int k = 0; k < sSlotInfo.Length; k++)
                    {
                        if (sSlotInfo[k] == '3')
                            PJobInfo.MeterialInfo.RunSlotNo.Add(k + 1);
                    }

                    nIndex1++;
                }

                AddMessage(string.Format("RcpMethod = {0}", pnRcpMethod[i]));

                nRcpParCnt = (int)pnRcpParCount[i];
                string sParname = "";
                string sParValue = "";

                for (int k = 0; k < nRcpParCnt; k++)
                {
                    sParname = psRcpParName[nIndex2];
                    sParValue = psRcpParValue[nIndex2];

                    AddMessage(string.Format("Parname = {0}", sParname));
                    AddMessage(string.Format("ParValue = {0}", sParValue));

                    nIndex2++;
                }

                if (_procMain.ProcJobs._procLoadport._LeftFoupInfo != null && _procMain.ProcJobs._procLoadport._LeftFoupInfo.FoupID == psMtrlID[0])
                {
                    if (i == 0)
                    {
                        _procMain.FormJobs._frmJobsMain.ClearLeftGridViewCheck();
                        _procMain.FormJobs._frmJobsMain.SetLeftMeasureRecipe(PJobInfo.RcpID);
                    }


                    _procMain.ProcJobs._procLoadport._LeftFoupInfo.PJobList.Add(PJobInfo);

                    bIsAddPJob = true;

                }
                else if (_procMain.ProcJobs._procLoadport._RightFoupInfo != null && _procMain.ProcJobs._procLoadport._RightFoupInfo.FoupID == psMtrlID[0])
                {
                    if (i == 0)
                    {
                        _procMain.FormJobs._frmJobsMain.ClearRightGridViewCheck();
                        _procMain.FormJobs._frmJobsMain.SetRightMeasureRecipe(PJobInfo.RcpID);

                    }


                    _procMain.ProcJobs._procLoadport._RightFoupInfo.PJobList.Add(PJobInfo);

                    bIsAddPJob = true;
                }
            }

            long lResult = 0;
            long lErrCnt = 0;
            long[] plErrorCode = null;
            string[] psErrText = null;

            if (!bIsAddPJob)
            {
                lResult = 1;
                AddMessage(string.Format("m_XGem_OnPJReqVerify error !!"));
            }

            AddMessage(string.Format("Recieved {0}", "PJReqVerify"));
            m_XGem.PJRspVerify(nMsgID, nPJobCount, psPJobID, lResult, lErrCnt, plErrorCode, psErrText);
        }

        void m_XGem_OnPJRspCreate(string sPJobID, long nResult)
        {
            Status.PJStatus._RspCreate.PJobID = sPJobID;
            Status.PJStatus._RspCreate.Result = nResult;

            AddMessage(string.Format("Recieved {0}, Prjod id = {1}, Result = {2}", "PJRspCreate", sPJobID, nResult));
        }

        void m_XGem_OnPJRspGetAllJobID(long nPJobCount, string[] psPJobID)
        {
            Status.PJStatus._RspGetAllJobID.PJobCount = nPJobCount;
            Status.PJStatus._RspGetAllJobID.pPJobID = psPJobID;

            string sPRJobID = "";
            AddMessage(string.Format("Recieved {0}, count = {1}", "PJRspGetAllJobID", nPJobCount));

            for (int i = 0; i < nPJobCount; i++)
            {
                sPRJobID = psPJobID[i];
                AddMessage(string.Format("PRJobID = {0}", sPRJobID));
            }
        }

        void m_XGem_OnPJRspGetJob(string sPJobID, long nMtrlFormat, long nAutoStart, long nMtrlOrder, long nMtrlCount, string[] psMtrlID, string[] psSlotInfo, long nRcpMethod, string sRcpID, long nRcpParCount, string[] psRcpParName, string[] psRcpParValue)
        {
            Status.PJStatus._RspGetJob.PJobID = sPJobID;
            Status.PJStatus._RspGetJob.MtrlFormat = nMtrlFormat;
            Status.PJStatus._RspGetJob.AutoStart = nAutoStart;
            Status.PJStatus._RspGetJob.MtrlOrder = nMtrlOrder;
            Status.PJStatus._RspGetJob.MtrlCount = nMtrlCount;
            Status.PJStatus._RspGetJob.pMtrlID = psMtrlID;
            Status.PJStatus._RspGetJob.pSlotInfo = psSlotInfo;
            Status.PJStatus._RspGetJob.RcpMethod = nRcpMethod;
            Status.PJStatus._RspGetJob.RcpID = sRcpID;
            Status.PJStatus._RspGetJob.RcpParCount = nRcpParCount;
            Status.PJStatus._RspGetJob.pRcpParName = psRcpParName;
            Status.PJStatus._RspGetJob.pRcpParValue = psRcpParValue;

            AddMessage(string.Format("Recieved PJRspGetJob {0}", sPJobID));
            AddMessage(string.Format("         PRJobID = {0}", sPJobID));
            AddMessage(string.Format("         AutoStart = {0}", nAutoStart));
            AddMessage(string.Format("         MtrlOrder = {0}", nMtrlOrder));
            AddMessage(string.Format("         CarrierCount = {0}", nMtrlCount));

            string[] psCarrierID = new string[nMtrlCount];
            string[] psSlotMap = new string[nMtrlCount];

            for (int i = 0; i < nMtrlCount; i++)
            {
                psCarrierID[i] = psMtrlID[i];
                psSlotMap[i] = psSlotInfo[i];
                AddMessage(string.Format("CarrierID = {0}, Slotmap = {1}", psCarrierID[i], psSlotMap[i]));
            }

            AddMessage(string.Format("RECIPEID = {0}", sRcpID));

            string[] psRcpParamName = new string[nRcpParCount];
            string[] psRcpParamValue = new string[nRcpParCount];

            for (int i = 0; i < nRcpParCount; i++)
            {
                psRcpParamName[i] = psRcpParName[i];
                psRcpParamValue[i] = psRcpParValue[i];
                AddMessage(string.Format("RcpParamName = {0}, RcpParamValue = {1}", psRcpParamName[i], psRcpParamValue[i]));
            }
        }

        void m_XGem_OnPJRspCommand(string sPJobID, long nCommand, long nResult)
        {
            Status.PJStatus._RspCommand.PJobID = sPJobID;
            Status.PJStatus._RspCommand.Command = nCommand;
            Status.PJStatus._RspCommand.Result = nResult;

            AddMessage(string.Format("Recieved PJRspCommand PJobID = {0}, command = {1}, result = {2}", sPJobID, nCommand, nResult));
        }
        #endregion

        #region 1. Create ProcessJob
        //==================================================================================================================================
        // 1. create processjob.
        //==================================================================================================================================
        public void PJReqCreate(string sPRJobID, long nMtrlFormat, long nAutoStart, long nMtrlOrder, long nMtrlCount,
                                string[] saCarrierID, string[] saSlotInfo,
                                long nRecipeMethod, string sRcpID, long nRcpCount, string[] saRcpName, string[] saRcpVal)
        {
            long nReturn = 0;

            nReturn = m_XGem.PJReqCreate(sPRJobID, nMtrlFormat, nAutoStart, nMtrlOrder, nMtrlCount,
                                         saCarrierID, saSlotInfo,
                                         nRecipeMethod, sRcpID, nRcpCount, saRcpName, saRcpVal);
            if (nReturn == 0)
            {
                AddMessage("[EQ ==> XGEM] Send PJReqCreate successfully");
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to PJReqCreate ({0})", nReturn));
            }
        }
        #endregion

        #region 2. Req CMD
        //==================================================================================================================================
        // 2. Request command.
        //==================================================================================================================================
        public void PJReqCommand(string sPJobID, long iCommandValue)
        {
            long nReturn = 0;

            nReturn = m_XGem.PJReqCommand(iCommandValue, sPJobID);
            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] Send PJReqCommand successfully"));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to PJReqCommand ({0})", nReturn));
            }
        }
        #endregion

        #region 3. PJ Start Setup
        //==================================================================================================================================
        // 3. processjob start settingup.
        //==================================================================================================================================
        public void PJSettingUpStart(string sPJobID)
        {
            long nReturn = 0;

            nReturn = m_XGem.PJSettingUpStart(sPJobID);
            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] Send PJSettingUpStart successfully"));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to PJSettingUpStart ({0})", nReturn));
            }
        }
        #endregion

        #region 4. PJ CMPT Setup
        //==================================================================================================================================
        // 4. processjob complete settingup.
        //==================================================================================================================================
        public void PJSettingUpCompt(string sPJobID)
        {
            long nReturn = 0;

            nReturn = m_XGem.PJSettingUpCompt(sPJobID);
            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] Send PJSettingUpCompt successfully"));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to PJSettingUpCompt ({0}", nReturn));
            }
        }
        #endregion

        #region 5. PJ Set State
        //==================================================================================================================================
        // 5. processjob set state.
        //==================================================================================================================================
        public void PJSetState(string sPJobID, long iState)
        {
            long nReturn = 0;

            nReturn = m_XGem.PJSetState(sPJobID, iState);
            if (nReturn == 0)
            {
                AddMessage(String.Format("[EQ ==> XGEM] Send PJSetState successfully"));
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to PJSetState ({0})", nReturn));
            }
        }
        #endregion

        #region 6. Set PJ Info
        //==================================================================================================================================
        // 6. set processjob information.
        //==================================================================================================================================
        public void PJSetJobInfo()
        {
            //변수 관리 필요함
            //long nReturn = 0;

            //string sPRJobID = "";
            //long nMtrlFormat = 0;
            //long nAutoStart = 0;
            //long nMtrlOrder = 0;
            //long nMtrlCount = 0;
            //string[] saCarrierID = new string[1];
            //string[] saSlotInfo = new string[1];
            //long nRecipeMethod = 0;
            //string sRcpID = "";
            //long nRcpCount = 0;
            //string[] saRcpName = new string[1];
            //string[] saRcpVal = new string[1];

            //sTemp = cmbMaterialFormat6.Text;
            //if(sTemp != "")
            //{
            //    nMtrlFormat = Convert.ToInt32(sTemp);
            //}
            //nAutoStart = cmbAutoStart6.SelectedIndex;
            //nMtrlOrder = cmbMaterialOrder6.SelectedIndex + 1;

            //nMtrlCount = 1;
            //saCarrierID[0] = txtCarrierID6.Text;
            //saSlotInfo[0] = txtSlotInfo6.Text;
            //sTemp = txtRecipeMethod6.Text;
            //if(sTemp != "")
            //{
            //    nRecipeMethod = Convert.ToInt32(sTemp);
            //}
            //sRcpID = txtRecipeID6.Text;
            //nRcpCount = 1;
            //saRcpName[0] = txtParamName6.Text;
            //saRcpVal[0] = txtParamValue6.Text;

            //nReturn = m_XGem.PJSetJobInfo(sPRJobID, nMtrlFormat, nAutoStart, nMtrlOrder, nMtrlCount, saCarrierID, saSlotInfo,
            //                                        nRecipeMethod, sRcpID, nRcpCount, saRcpName, saRcpVal);
            //if (nReturn == 0)
            //{
            //    AddMessage(string.Format("[EQ ==> XGEM] Send PJReqCreate successfully"));
            //}
            //else
            //{
            //    AddMessage(string.Format("[EQ ==> XGEM] Fail to PJReqCreate ({0})", nReturn));
            //}
        }
        #endregion

        #region 7. Req Get PJ
        //==================================================================================================================================
        // 7. request get process job.
        //==================================================================================================================================
        public void PJReqGetJob(string sPJobID)
        {
            long nReturn = 0;

            nReturn = m_XGem.PJReqGetJob(sPJobID);
            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] Send PJReqGetJob successfully"));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to PJReqGetJob ({0})", nReturn));
            }
        }
        #endregion

        #region 8. Del PJ
        //==================================================================================================================================
        // 8. delete process job.
        //==================================================================================================================================
        public void PJDelJobInfo(string sPJobID)
        {
            long nReturn = 0;

            nReturn = m_XGem.PJDelJobInfo(sPJobID);
            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] Send PJDelJobInfo successfully"));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to PJDelJobInfo ({0})", nReturn));
            }
        }

        public void PJDelAllJobInfo()
        {
            long nReturn = 0;

            nReturn = m_XGem.PJDelAllJobInfo();

            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] Send PJDelAllJobInfo successfully"));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to PJDelAllJobInfo ({0})", nReturn));
            }
        }
        #endregion

        #region 9. Get PJ Info
        //==================================================================================================================================
        // 9. Get process job Information.
        //==================================================================================================================================
        public void PJReqGetAllJobID()
        {
            long nReturn = 0;
            nReturn = m_XGem.PJReqGetAllJobID();
            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] Send PJReqGetAllJobID successfully"));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to PJReqGetAllJobID ({0})", nReturn));
            }
        }

        public void PJGetAllJobInfo()
        {
            //변수 관리 해야함. 
            long nReturn = 0;

            long nObjID = 0;
            long nPJobCount = 0;

            string sPRJobID = "";
            long nPRJobState = 0;
            long nAutoStart = 0;
            long nMtrlFormat = 0;
            long nMtrlOrder = 0;
            long nCarrierCount = 0;
            string[] saMaterialID = new string[25];
            string[] saSlotInfo = new string[25];
            string sRecipeID = "";
            long nRcpParamCount = 0;
            string[] saRecipeParamName = new string[25];
            string[] saRecipeParamValue = new string[25];

            nReturn = m_XGem.PJGetAllJobInfo(ref nObjID, ref nPJobCount);
            if (nReturn == 0)
            {
                AddMessage(string.Format("PJ Count by PJGetAllJobInfo:[{0}]", nPJobCount));

                for (int i = 0; i < nPJobCount; i++)
                {
                    m_XGem.GetPRJobID(nObjID, i, ref sPRJobID);
                    AddMessage(string.Format("      GetPRJobID[{0}]", sPRJobID));

                    m_XGem.GetPRJobState(nObjID, i, ref nPRJobState);
                    AddMessage(string.Format("      GetPRJobState[{0}]", nPRJobState));

                    m_XGem.GetPRJobAutoStart(nObjID, i, ref nAutoStart);
                    AddMessage(string.Format("      GetAutoStart[{0}]", nAutoStart));

                    m_XGem.GetPRJobMtrlFormat(nObjID, i, ref nMtrlFormat);
                    AddMessage(string.Format("      GetMtrlFormat[{0}]", nMtrlFormat));

                    m_XGem.GetPRJobMtrlOrder(nObjID, i, ref nMtrlOrder);
                    AddMessage(string.Format("      GetMtrlOrder[{0}]", nMtrlOrder));

                    m_XGem.GetPRJobCarrierCount(nObjID, i, ref nCarrierCount);
                    AddMessage(string.Format("      GetCarrierCount[{0}]", nCarrierCount));

                    m_XGem.GetPRJobCarrier(nObjID, i, nCarrierCount, ref saMaterialID, ref saSlotInfo);
                    for (int k = 0; k < nCarrierCount; k++)
                    {
                        AddMessage(string.Format("          Carrier[{0}] [{1}]", k + 1, saMaterialID[k]));
                        AddMessage(string.Format("          SlotInfo[{0}] [{1}]", k + 1, saSlotInfo[k]));
                    }

                    m_XGem.GetPRJobRcpID(nObjID, i, ref sRecipeID);
                    AddMessage(string.Format("      GetRecipeID[{0}]", sRecipeID));

                    m_XGem.GetPRJobRcpParamCount(nObjID, i, ref nRcpParamCount);
                    AddMessage(string.Format("      GetRcpParamCount[{0}]", nRcpParamCount));

                    m_XGem.GetPRJobRcpParam(nObjID, i, nRcpParamCount, ref saRecipeParamName, ref saRecipeParamValue);
                    for (int k = 0; k < nRcpParamCount; k++)
                    {
                        AddMessage(string.Format("          GetRecipeParamName[{0}] [{1}]", k + 1, saRecipeParamName[k]));
                        AddMessage(string.Format("          GetRecipeParamValue[{0}] [{1}]", k + 1, saRecipeParamValue[k]));
                    }
                }

                m_XGem.GetPRJobClose(nObjID);
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to PJGetAllJobInfo ({0})", nReturn));
            }
        }
        private string GetRecipe(LOADPORT_ID loadport, string foupID, string lotID)
        {
            string ret = "";

            if (loadport == LOADPORT_ID.LEFT)
            {
                for (int n = 0; n < _procMain.ProcJobs._procLoadport._LeftFoupInfo.PJobList.Count; n++)
                {
                    if (_procMain.ProcJobs._procLoadport._LeftFoupInfo.PJobList[n].MeterialInfo.CarrierID == foupID && _procMain.ProcJobs._procLoadport._LeftFoupInfo.PJobList[n].ID.Contains(lotID))
                    {
                        ret = _procMain.ProcJobs._procLoadport._LeftFoupInfo.PJobList[n].RcpID;
                        break;
                    }
                }
            }
            else if (loadport == LOADPORT_ID.RIGHT)
            {
                for (int n = 0; n < _procMain.ProcJobs._procLoadport._RightFoupInfo.PJobList.Count; n++)
                {
                    if (_procMain.ProcJobs._procLoadport._RightFoupInfo.PJobList[n].MeterialInfo.CarrierID == foupID && _procMain.ProcJobs._procLoadport._RightFoupInfo.PJobList[n].ID.Contains(lotID))
                    {
                        ret = _procMain.ProcJobs._procLoadport._RightFoupInfo.PJobList[n].RcpID;
                        break;
                    }
                }
            }
            return ret;
        }
        private string GetPJobIDSmilar(string sPJobID)
        {
            string ret = "";

            if (_procMain.ProcJobs._procLoadport._LeftFoupInfo != null && _procMain.ProcJobs._procLoadport._LeftFoupInfo.PJobList.Count != 0)
            {
                for (int i = 0; i < _procMain.ProcJobs._procLoadport._LeftFoupInfo.PJobList.Count; i++)
                {
                    if (_procMain.ProcJobs._procLoadport._LeftFoupInfo.PJobList[i].ID.Contains(sPJobID))
                    {
                        ret = _procMain.ProcJobs._procLoadport._LeftFoupInfo.PJobList[i].ID;
                        break;
                    }
                }
            }
            if (_procMain.ProcJobs._procLoadport._RightFoupInfo != null && _procMain.ProcJobs._procLoadport._RightFoupInfo.PJobList.Count != 0)
            {
                for (int i = 0; i < _procMain.ProcJobs._procLoadport._RightFoupInfo.PJobList.Count; i++)
                {
                    if (_procMain.ProcJobs._procLoadport._RightFoupInfo.PJobList[i].ID.Contains(sPJobID))
                    {
                        ret = _procMain.ProcJobs._procLoadport._RightFoupInfo.PJobList[i].ID;
                        break;
                    }
                }
            }

            return ret;
        }

        public void GetPJAttribute()
        {
            //배열 관리 해야함. 
            //long nRet = 0;
            //long lMsgId = 0;
            //long lAttrId = 0;
            //short nValue = 0;
            //long lCount = 0;
            //long lItem2 = 0, lItem3 = 0;
            //string sValue = "";

            //byte[] pnaValue = new byte[1];
            //uint[] pndValue;

            //nRet = m_XGem.OpenGEMObject(ref lMsgId, "ProcessJob", txtProcessJobID.Text);
            //if (nRet >= 0)
            //{
            //    m_XGem.GetAttrData(ref lAttrId, lMsgId, "PauseEvent");
            //    m_XGem.GetListItem(lAttrId, ref lCount);
            //    pndValue = new uint[lCount];
            //    for (int i = 0; i < lCount; i++)
            //    {
            //        m_XGem.GetUint4Item(lAttrId, ref pndValue);
            //        AddMessage("\tEventID : {0}", pndValue[i]);
            //    }

            //    m_XGem.GetAttrData(ref lAttrId, lMsgId, "PRJobState");
            //    m_XGem.GetUint1Item(lAttrId, ref pnaValue);
            //    AddMessage("PRJobState : {0}", pnaValue[0]);

            //    m_XGem.GetAttrData(ref lAttrId, lMsgId, "PRMtlNameList");
            //    m_XGem.GetListItem(lAttrId, ref lCount);
            //    for (int i = 0; i < lCount; i++)
            //    {
            //        m_XGem.GetListItem(lAttrId, ref lItem2);
            //        m_XGem.GetStringItem(lAttrId, ref sValue); AddMessage("MaterialID : {0}", sValue); 
            //        m_XGem.GetListItem(lAttrId, ref lItem2);
            //        pnaValue = new byte[lItem2];
            //        for (int j = 0; j < lItem2; j++)
            //        {
            //            m_XGem.GetUint1Item(lAttrId, ref pnaValue); AddMessage("\tSlotNO : {0}", pnaValue[0]); 
            //        }
            //    }

            //    m_XGem.GetAttrData(ref lAttrId, lMsgId, "PRMtlType");
            //    pnaValue = new byte[1];
            //    m_XGem.GetUint1Item(lAttrId, ref pnaValue);
            //    AddMessage("PRMtlType : {0}", pnaValue[0]); 

            //    m_XGem.GetAttrData(ref lAttrId, lMsgId, "PRProcessStart");
            //    m_XGem.GetUint1Item(lAttrId, ref pnaValue);
            //    AddMessage("PRProcessStart : {0}", pnaValue[0]); 

            //    m_XGem.GetAttrData(ref lAttrId, lMsgId, "PRRecipeMethod");
            //    m_XGem.GetUint1Item(lAttrId, ref pnaValue);
            //    AddMessage("PRRecipeMethod : {0}", pnaValue[0]); 

            //    m_XGem.GetAttrData(ref lAttrId, lMsgId, "RecID");
            //    m_XGem.GetStringItem(lAttrId, ref sValue);
            //    AddMessage("RecID : {0}", sValue); 

            //    m_XGem.GetAttrData(ref lAttrId, lMsgId, "RecVariableList");
            //    m_XGem.GetListItem(lAttrId, ref lCount);
            //    for (int i = 0; i < lCount; i++)
            //    {
            //        m_XGem.GetListItem(lAttrId, ref lItem2);
            //        AddMessage("List : {0}", 2);
            //        m_XGem.GetStringItem(lAttrId, ref sValue); AddMessage("tName : {0}", sValue); 
            //        m_XGem.GetStringItem(lAttrId, ref sValue); AddMessage("tValue : {0}", sValue); 
            //    }
            //}
            //m_XGem.CloseGEMObject(lMsgId);
        }
        #endregion

        #endregion

        #region "CMS"
        #region Default
        void m_XGem_OnCMSReqCancelCarrierOut(long nMsgId, string sCarrierId)
        {
            Status.CMSStatus._ReqCancelCarrierOut.CarrierID = sCarrierId;

            AddMessage(string.Format("Recieved {0}, MsgId = {1}, CarrierID = {2}", "CMSReqCancelCarrierOut", nMsgId, sCarrierId));
        }
        void m_XGem_OnCMSCarrierReCreated(string sLocID, string sCarrierID)
        {
            Status.CMSStatus._CarrierReCreated.LocID = sLocID;
            Status.CMSStatus._CarrierReCreated.CarrierID = sCarrierID;

            AddMessage(string.Format("Recieved {0}, LocId = {1}, CarrierID = {2}", "CMSCarrierReCreated", sLocID, sCarrierID));
        }

        void m_XGem_OnCMSRspCancelCarrier(string sLocID, string sCarrierID, long nResult)
        {
            Status.CMSStatus._RspCancelCarrier.LocID = sLocID;
            Status.CMSStatus._RspCancelCarrier.CarrierID = sCarrierID;
            Status.CMSStatus._RspCancelCarrier.Result = nResult;

            AddMessage(string.Format("Recieved {0}, LocId = {1}, CarrierID = {2}, Result = {3}",
                                    "CMSRspCancelCarrier", sLocID, sCarrierID, nResult));
        }

        void m_XGem_OnCMSTransferStateChanged(string sLocID, long nState)
        {
            if (sLocID == "LP1")
                Status.CMSStatus._TransferStateChanged.LP1_State = nState;
            else if (sLocID == "LP2")
                Status.CMSStatus._TransferStateChanged.LP2_State = nState;

            AddMessage(string.Format("Recieved {0}, LocId = {1}, State = {2}", "CMSTransferStateChanged", sLocID, nState));
        }

        void m_XGem_OnCMSCarrierDeleted(string sCarrierID)
        {
            Status.CMSStatus._CarrierDeleted.CarrierID = sCarrierID;

            AddMessage(string.Format("Recieved {0}, CarrierID = {1}", "CMSCarrierDeleted", sCarrierID));
        }

        void m_XGem_OnCMSCarrierInStart(string sLocID, string sCarrierID)
        {
            Status.CMSStatus._CarrierInStart.LocID = sLocID;
            Status.CMSStatus._CarrierInStart.CarrierID = sCarrierID;

            AddMessage(string.Format("Recieved {0}, LocId = {1}, CarrierID = {2}", "CMSCarrierInStart", sLocID, sCarrierID));
        }

        void m_XGem_OnCMSReservationStateChanged(string sLocID, long nState)
        {
            Status.CMSStatus._ReservationStateChanged.LocID = sLocID;
            Status.CMSStatus._ReservationStateChanged.State = nState;

            AddMessage(string.Format("Recieved {0}, LocId = {1}, State= {2}", "CMSReservationStateChanged", sLocID, nState));
        }

        void m_XGem_OnCMSAssociationStateChanged(string sLocID, long nState)
        {
            Status.CMSStatus._AssociationStateChanged.LocID = sLocID;
            Status.CMSStatus._AssociationStateChanged.State = nState;

            //if (sLocID == "LP1")
            //{
            //    if(_procMain.ProcJobs._procLoadport._LeftFoupInfo != null)
            //    {
            //        _procMain.ProcJobs._procLoadport._LeftFoupInfo.CarrierInfo.PrevCarrierAccessingStatus = _procMain.ProcJobs._procLoadport._LeftFoupInfo.CarrierInfo.CarrierAccessingStatus;
            //        _procMain.ProcJobs._procLoadport._LeftFoupInfo.CarrierInfo.CarrierAccessingStatus = (CARRIER_ACCESSING_STATUS)nState;
            //    }
            //}
            //else if (sLocID == "LP2")
            //{
            //    if (_procMain.ProcJobs._procLoadport._RightFoupInfo != null)
            //    {
            //        _procMain.ProcJobs._procLoadport._RightFoupInfo.CarrierInfo.PrevCarrierAccessingStatus = _procMain.ProcJobs._procLoadport._RightFoupInfo.CarrierInfo.CarrierAccessingStatus;
            //        _procMain.ProcJobs._procLoadport._RightFoupInfo.CarrierInfo.CarrierAccessingStatus = (CARRIER_ACCESSING_STATUS)nState;
            //    }
            //}

            AddMessage(string.Format("Recieved {0}, LocId = {1}, State= {2}", "CMSAssociationStateChanged", sLocID, nState));
        }

        void m_XGem_OnCMSCarrierIDStatusChanged(string sLocID, long nState, string sCarrierID)
        {
            Status.CMSStatus._CarrierIDStatusChanged.LocID = sLocID;
            Status.CMSStatus._CarrierIDStatusChanged.State = nState;
            Status.CMSStatus._CarrierIDStatusChanged.CarrierID = sCarrierID;

            if (sLocID == "LP1")
            {
                _procMain.ProcJobs._procLoadport._LeftFoupInfo.CarrierInfo.PrevCarrierIDStatus = _procMain.ProcJobs._procLoadport._LeftFoupInfo.CarrierInfo.CarrierIDStatus;
                _procMain.ProcJobs._procLoadport._LeftFoupInfo.CarrierInfo.CarrierIDStatus = (CARRIER_ID_STATUS)nState;
                if (_procMain.ProcJobs._procLoadport._LeftFoupInfo.CarrierInfo.LocationID == "")
                    _procMain.ProcJobs._procLoadport._LeftFoupInfo.CarrierInfo.LocationID = "LP1";
            }
            else if (sLocID == "LP2")
            {
                _procMain.ProcJobs._procLoadport._RightFoupInfo.CarrierInfo.PrevCarrierIDStatus = _procMain.ProcJobs._procLoadport._RightFoupInfo.CarrierInfo.CarrierIDStatus;
                _procMain.ProcJobs._procLoadport._RightFoupInfo.CarrierInfo.CarrierIDStatus = (CARRIER_ID_STATUS)nState;
                if (_procMain.ProcJobs._procLoadport._RightFoupInfo.CarrierInfo.LocationID == "")
                    _procMain.ProcJobs._procLoadport._RightFoupInfo.CarrierInfo.LocationID = "LP2";
            }

            AddMessage(string.Format("Recieved {0}, LocId = {1}, State= {2}, CarrierID = {3}", "CMSCarrierIDStatusChanged",
                            sLocID, nState, sCarrierID));
        }

        void m_XGem_OnCMSSlotMapVerifyDisplay(string sLocID, string sCarrierID, long nType, string sSlotMap, string sRealMap, long nResult)
        {
            Status.CMSStatus._SlotMapVerifyDisplay.LocID = sLocID;
            Status.CMSStatus._SlotMapVerifyDisplay.CarrierID = sCarrierID;
            Status.CMSStatus._SlotMapVerifyDisplay.Type = nType;
            Status.CMSStatus._SlotMapVerifyDisplay.SlotMap = sSlotMap;
            Status.CMSStatus._SlotMapVerifyDisplay.RealMap = sRealMap;
            Status.CMSStatus._SlotMapVerifyDisplay.Result = nResult;

            AddMessage(string.Format("Recieved {0}, LocId = {1}, CarrierID = {2}, Type = {3}, SlotMap = {4}, RealMap = {5}, Result = {6}",
                            "CMSSlotMapVerifyDisplay", sLocID, sCarrierID, nType, sSlotMap, sRealMap, nResult));

            AddMessage(string.Format("Execute CMSReqProceedCarrier() or CMSReqCancelCarrier"));

            //DlgValid dlg = new DlgValid();
            //dlg.m_sLoadport = sLocID;
            //dlg.m_sCarrierId = sCarrierID;
            //dlg.m_sSlotMap = sRealMap;
            //dlg.ShowDialog();
            //if (dlg.bResult == true)
            //{
            //    if (dlg.m_eCommand == (int)_eValidationCommand.ValidationCommand_ProceedWithCarrier)
            //    {
            //        m_XGem.CMSReqProceedCarrier(sLocID, dlg.m_sCarrierId, dlg.m_sSlotMap, 0, null, null, "PRODUCT");
            //    }
            //    else if (dlg.m_eCommand == (int)_eValidationCommand.ValidationCommand_CancelCarrier)
            //    {
            //        m_XGem.CMSReqCancelCarrier(sLocID, dlg.m_sCarrierId);
            //    }
            //}
        }

        void m_XGem_OnCMSSlotMapStatusChanged(string sLocID, long nState, string sCarrierID)
        {
            Status.CMSStatus._SlotMapStatusChanged.LocID = sLocID;
            Status.CMSStatus._SlotMapStatusChanged.State = nState;
            Status.CMSStatus._SlotMapStatusChanged.CarrierID = sCarrierID;

            if (sLocID == "LP1")
            {
                _procMain.ProcJobs._procLoadport._LeftFoupInfo.CarrierInfo.PrevCarrierSlotMapStatus = _procMain.ProcJobs._procLoadport._LeftFoupInfo.CarrierInfo.CarrierSlotMapStatus;
                _procMain.ProcJobs._procLoadport._LeftFoupInfo.CarrierInfo.CarrierSlotMapStatus = (CARRIER_SLOTMAP_STATUS)nState;
                if (_procMain.ProcJobs._procLoadport._LeftFoupInfo.CarrierInfo.LocationID == "")
                    _procMain.ProcJobs._procLoadport._LeftFoupInfo.CarrierInfo.LocationID = "LP1";
            }
            else if (sLocID == "LP2")
            {
                _procMain.ProcJobs._procLoadport._RightFoupInfo.CarrierInfo.PrevCarrierSlotMapStatus = _procMain.ProcJobs._procLoadport._RightFoupInfo.CarrierInfo.CarrierSlotMapStatus;
                _procMain.ProcJobs._procLoadport._RightFoupInfo.CarrierInfo.CarrierSlotMapStatus = (CARRIER_SLOTMAP_STATUS)nState;
                if (_procMain.ProcJobs._procLoadport._RightFoupInfo.CarrierInfo.LocationID == "")
                    _procMain.ProcJobs._procLoadport._RightFoupInfo.CarrierInfo.LocationID = "LP2";
            }
            //_procMain.FormJobs._frmJobsMain.FoupLoading(sLocID);

            AddMessage(string.Format("Recieved {0}, LocId = {1}, State= {2}, CarrierID = {3}", "CMSSlotMapStatusChanged", sLocID, nState, sCarrierID));
        }

        void m_XGem_OnCMSCarrierAccessStatusChanged(string sLocID, long nState, string sCarrierID)
        {
            Status.CMSStatus._CarrierAccessStatusChanged.LocID = sLocID;
            Status.CMSStatus._CarrierAccessStatusChanged.State = nState;
            Status.CMSStatus._CarrierAccessStatusChanged.CarrierID = sCarrierID;

            if (sLocID == "LP1")
            {
                if (_procMain.ProcJobs._procLoadport._LeftFoupInfo != null)
                {
                    _procMain.ProcJobs._procLoadport._LeftFoupInfo.CarrierInfo.PrevCarrierAccessingStatus = _procMain.ProcJobs._procLoadport._LeftFoupInfo.CarrierInfo.CarrierAccessingStatus;
                    _procMain.ProcJobs._procLoadport._LeftFoupInfo.CarrierInfo.CarrierAccessingStatus = (CARRIER_ACCESSING_STATUS)nState;
                }
            }
            else if (sLocID == "LP2")
            {
                if (_procMain.ProcJobs._procLoadport._RightFoupInfo != null)
                {
                    _procMain.ProcJobs._procLoadport._RightFoupInfo.CarrierInfo.PrevCarrierAccessingStatus = _procMain.ProcJobs._procLoadport._RightFoupInfo.CarrierInfo.CarrierAccessingStatus;
                    _procMain.ProcJobs._procLoadport._RightFoupInfo.CarrierInfo.CarrierAccessingStatus = (CARRIER_ACCESSING_STATUS)nState;
                }
            }

            if (nState == 1)
                if (_procMain.ProcJobs.IsRunningAutorun() == RETURN_CODE._FALSE)
                    _procMain.FormJobs._frmJobsMain.processStart();

            AddMessage(string.Format("Recieved {0}, LocId = {1}, State= {2}, CarrierID = {3}", "CMSCarrierAccessStatusChanged", sLocID, nState, sCarrierID));
        }

        void m_XGem_OnCMSCarrierIDVerifyDisplay(string sLocID, string sCarrierID, long nType, long nResult)
        {
            Status.CMSStatus._CarrierIDVerifyDisplay.LocID = sLocID;
            Status.CMSStatus._CarrierIDVerifyDisplay.CarrierID = sCarrierID;
            Status.CMSStatus._CarrierIDVerifyDisplay.Type = nType;
            Status.CMSStatus._CarrierIDVerifyDisplay.Result = nResult;

            AddMessage(string.Format("Recieved {0}, LocId = {1}, CarrierID = {2}, Type = {3}, Result = {4}",
                                    "CMSCarrierIDVerifyDisplay", sLocID, sCarrierID, nType, nResult));

            AddMessage(string.Format("Execute CMSReqProceedCarrier() or CMSReqCancelCarrier"));

            //DlgValid dlg = new DlgValid();
            //dlg.m_sLoadport = sLocID;
            //dlg.m_sCarrierId = sCarrierID;
            //dlg.ShowDialog();
            //if (dlg.bResult == true)
            //{
            //    if (dlg.m_eCommand == (int)_eValidationCommand.ValidationCommand_ProceedWithCarrier)
            //    {
            //        m_XGem.CMSReqProceedCarrier(sLocID, dlg.m_sCarrierId, dlg.m_sSlotMap, 0, null, null, "PRODUCT");
            //    }
            //    else if (dlg.m_eCommand == (int)_eValidationCommand.ValidationCommand_CancelCarrier)
            //    {
            //        m_XGem.CMSReqCancelCarrier(sLocID, dlg.m_sCarrierId);
            //    }
            //}
        }

        void m_XGem_OnCMSRspBind(string sLocID, string sCarrierID, long nResult)
        {
            Status.CMSStatus._RspBind.LocID = sLocID;
            Status.CMSStatus._RspBind.CarrierID = sCarrierID;
            Status.CMSStatus._RspBind.Result = nResult;

            AddMessage(string.Format("Recieved {0}, LocId = {1}, CarrierID = {2}, Result = {3}",
                                    "CMSRspBind", sLocID, sCarrierID, nResult));
        }

        void m_XGem_OnCMSRspCancelBind(string sLocID, string sCarrierID, long nResult)
        {
            Status.CMSStatus._RspCancelBind.LocID = sLocID;
            Status.CMSStatus._RspCancelBind.CarrierID = sCarrierID;
            Status.CMSStatus._RspCancelBind.Result = nResult;

            AddMessage(string.Format("Recieved {0}, LocId = {1}, CarrierID = {2}, Result = {3}",
                                    "CMSRspCancelBind", sLocID, sCarrierID, nResult));
        }

        void m_XGem_OnCMSReqCancelCarrier(long nMsgId, string sLocID, string sCarrierID)
        {
            Status.CMSStatus._ReqCancelCarrier.MsgId = nMsgId;
            Status.CMSStatus._ReqCancelCarrier.LocID = sLocID;
            Status.CMSStatus._ReqCancelCarrier.CarrierID = sCarrierID;

            long nReturn = 0;
            AddMessage(string.Format("Recieved {0}, LocId = {1}, CarrierID = {2}", "CMSReqCancelCarrier", sLocID, sCarrierID));

            long nResult = 0;
            long nErrCount = 2;
            long[] naErrCode = new long[2];
            string[] saErrText = new string[2];

            naErrCode[0] = 10; saErrText[0] = "this is error 1";
            naErrCode[1] = 20; saErrText[1] = "this is error 2";

            if (sLocID == "LP1" && _procMain.ProcJobs._procLoadport._LeftFoupInfo.FoupID.Equals(sCarrierID))
            {
                _procMain.ProcJobs._procLoadport._LeftFoupInfo.CarrierInfo.CarrierCancel = true;
            }
            else if (sLocID == "LP2" && _procMain.ProcJobs._procLoadport._RightFoupInfo.FoupID.Equals(sCarrierID))
            {
                _procMain.ProcJobs._procLoadport._RightFoupInfo.CarrierInfo.CarrierCancel = true;
            }

            //Send Response Message : S3F18
            nReturn = m_XGem.CMSRspCancelCarrier(nMsgId, sLocID, sCarrierID, nResult, nErrCount, naErrCode, saErrText);
            if (nReturn == 0)
            {
                AddMessage(string.Format("Send CMSRspCancelCarrier successfully"));
            }
            else
            {
                AddMessage(string.Format("Fail to CMSRspCancelCarrier ({0})", nReturn));
            }
        }

        void m_XGem_OnCMSReqCancelCarrierAtPort(long nMsgId, string sLocID)
        {
            Status.CMSStatus._ReqCancelCarrierAtPort.MsgId = nMsgId;
            Status.CMSStatus._ReqCancelCarrierAtPort.LocID = sLocID;

            long nReturn = 0;

            AddMessage(string.Format("Recieved {0}, LocId = {1}", "CMSReqCancelCarrierAtPort", sLocID));

            long nResult = 0;
            long nErrCount = 2;
            long[] naErrCode = new long[2];
            string[] saErrText = new string[2];

            naErrCode[0] = 10; saErrText[0] = "this is error 1";
            naErrCode[1] = 20; saErrText[1] = "this is error 2";

            //Send Response Message : S3F18
            nReturn = m_XGem.CMSRspCancelCarrierAtPort(nMsgId, sLocID, nResult, nErrCount, naErrCode, saErrText);
            if (nReturn == 0)
            {
                AddMessage(string.Format("Send CMSRspCancelCarrierAtPort successfully"));
            }
            else
            {
                AddMessage(string.Format("Fail to CMSRspCancelCarrierAtPort ({0})", nReturn));
            }
        }

        void m_XGem_OnCMSRspCarrierIn(string sLocID, string sCarrierID, long nResult)
        {
            Status.CMSStatus._RspCarrierIn.LocID = sLocID;
            Status.CMSStatus._RspCarrierIn.CarrierID = sCarrierID;
            Status.CMSStatus._RspCarrierIn.Result = nResult;

            AddMessage(string.Format("Recieved {0}, LocId = {1}, CarrierID = {2}, Result = {3}",
                                    "CMSRspCarrierIn", sLocID, sCarrierID, nResult));
        }

        void m_XGem_OnCMSRspProceedCarrier(string sLocID, string sCarrierID, long nCount, string[] psLotID, string[] psSubstrateID, string sUsage, long nResult)
        {
            Status.CMSStatus._RspProceedCarrier.LocID = sLocID;
            Status.CMSStatus._RspProceedCarrier.CarrierID = sCarrierID;
            Status.CMSStatus._RspProceedCarrier.Count = nCount;
            Status.CMSStatus._RspProceedCarrier.pLotID = psLotID;
            Status.CMSStatus._RspProceedCarrier.pSubstrateID = psSubstrateID;
            Status.CMSStatus._RspProceedCarrier.Usage = sUsage;
            Status.CMSStatus._RspProceedCarrier.Result = nResult;

            string sTemp1 = "";
            string sTemp2 = "";

            AddMessage(string.Format("Recieved {0}, LocID = {1}, CarrierID = {2}, Count = {3}, Usage = {4}, Result = {5}",
                "CMSRspProceedCarrier", sLocID, sCarrierID, nCount, sUsage, nResult));

            for (int i = 0; i < nCount; i++)
            {
                sTemp1 = psLotID[i];
                sTemp2 = psSubstrateID[i];
                AddMessage(string.Format("LotID = {0}, SubstrateID = {1}", sTemp1, sTemp2));
            }
        }

        void m_XGem_OnCMSRspChangeServiceStatus(string sLocID, long nState, long nResult)
        {
            Status.CMSStatus._RspChangeServiceStatus.LocID = sLocID;
            Status.CMSStatus._RspChangeServiceStatus.State = nState;
            Status.CMSStatus._RspChangeServiceStatus.Result = nResult;

            AddMessage(string.Format("Recieved {0}, LocId = {1}, State = {2}, Result = {3}",
                "CMSRspChangeServiceStatus", sLocID, nState, nResult));
        }

        void m_XGem_OnCMSRspCarrierOut(string sLocID, string sCarrierID, long nResult)
        {
            Status.CMSStatus._RspCarrierOut.LocID = sLocID;
            Status.CMSStatus._RspCarrierOut.CarrierID = sCarrierID;
            Status.CMSStatus._RspCarrierOut.Result = nResult;

            AddMessage(string.Format("Recieved {0}, LocId = {1}, CarrierID = {2}, Result = {3}",
                "CMSRspCarrierOut", sLocID, sCarrierID, nResult));
        }

        void m_XGem_OnCMSCarrierVerifySucceeded(long nVerifyType, string sLocID, string sCarrierID, string sSlotMap, long nCount, string[] psLotID, string[] psSubstrateID, string sUsage)
        {
            Status.CMSStatus._CarrierVerifySucceeded.VerifyType = nVerifyType;
            Status.CMSStatus._CarrierVerifySucceeded.LocID = sLocID;
            Status.CMSStatus._CarrierVerifySucceeded.CarrierID = sCarrierID;
            Status.CMSStatus._CarrierVerifySucceeded.SlotMap = sSlotMap;
            Status.CMSStatus._CarrierVerifySucceeded.Count = nCount;
            Status.CMSStatus._CarrierVerifySucceeded.pLotID = psLotID;
            Status.CMSStatus._CarrierVerifySucceeded.pSubstrateID = psSubstrateID;
            Status.CMSStatus._CarrierVerifySucceeded.Usage = sUsage;

            if (nVerifyType == 0)
            {
                _procMain.FormJobs._frmJobsMain.FoupLoading(sLocID);    //Foup Loading
            }
            else if (nVerifyType == 1)
            {
                if (sLocID == "LP1")
                {
                    _procMain.ProcJobs._procLoadport._LeftFoupInfo.CarrierInfo.SlotMap = sSlotMap;

                    for (int i = 0; i < nCount; i++)
                    {
                        _procMain.ProcJobs._procLoadport._LeftFoupInfo.CarrierInfo.SlotInfo[i].SlotNo = i + 1;
                        _procMain.ProcJobs._procLoadport._LeftFoupInfo.CarrierInfo.SlotInfo[i].SlotType = 0;
                        _procMain.ProcJobs._procLoadport._LeftFoupInfo.CarrierInfo.SlotInfo[i].LotID = psLotID[i];
                        _procMain.ProcJobs._procLoadport._LeftFoupInfo.CarrierInfo.SlotInfo[i].SubstrateID = psSubstrateID[i];
                    }
                    _procMain.ProcJobs._procLoadport._LeftFoupInfo.CarrierInfo.CarrierVerifySucceed = (int)nVerifyType;
                }
                else if (sLocID == "LP2")
                {
                    _procMain.ProcJobs._procLoadport._RightFoupInfo.CarrierInfo.SlotMap = sSlotMap;

                    for (int i = 0; i < nCount; i++)
                    {
                        _procMain.ProcJobs._procLoadport._RightFoupInfo.CarrierInfo.SlotInfo[i].SlotNo = i + 1;
                        _procMain.ProcJobs._procLoadport._RightFoupInfo.CarrierInfo.SlotInfo[i].SlotType = 0;
                        _procMain.ProcJobs._procLoadport._RightFoupInfo.CarrierInfo.SlotInfo[i].LotID = psLotID[i];
                        _procMain.ProcJobs._procLoadport._RightFoupInfo.CarrierInfo.SlotInfo[i].SubstrateID = psSubstrateID[i];
                    }
                    _procMain.ProcJobs._procLoadport._RightFoupInfo.CarrierInfo.CarrierVerifySucceed = (int)nVerifyType;
                }
            }

            string sTemp1 = "";
            string sTemp2 = "";

            AddMessage(string.Format("Recieved {0}, VerifyType = {1}, LocID = {2}, CarrierID = {3}, SlotMap = {4}, Count = {5}, Usage = {6}",
                "CMSCarrierVerifySucceeded", nVerifyType, sLocID, sCarrierID, sSlotMap, nCount, sUsage));

            for (int i = 0; i < nCount; i++)
            {
                sTemp1 = psLotID[i];
                sTemp2 = psSubstrateID[i];
                AddMessage(string.Format("    LotID = {0}, SubstrateID = {1}", sTemp1, sTemp2));
            }
        }

        void m_XGem_OnCMSCarrierVerifyFailed(long nVerifyType, string sLocID, string sCarrierID, long nFailReason)
        {
            Status.CMSStatus._CarrierVerifyFailed.VerifyType = nVerifyType;
            Status.CMSStatus._CarrierVerifyFailed.LocID = sLocID;
            Status.CMSStatus._CarrierVerifyFailed.CarrierID = sCarrierID;
            Status.CMSStatus._CarrierVerifyFailed.FailReason = nFailReason;

            AddMessage(string.Format("Recieved {0}, VerifyType = {1}, LocId = {2}, CarrierID = {3}, FailReason = {4}",
                                    "CMSCarrierVerifyFailed", nVerifyType, sLocID, sCarrierID, nFailReason));
        }

        void m_XGem_OnCMSRspChangeAccess(long nMode, string sLocID, long nResult)
        {
            Status.CMSStatus._RspChangeAccess.LocID = sLocID;
            Status.CMSStatus._RspChangeAccess.Result = nResult;

            AddMessage(string.Format("Recieved {0}, Mode = {1}, LocId = {2}, Result = {3}",
                                    "CMSRspChangeAccess", nMode, sLocID, nResult));
        }

        void m_XGem_OnCMSReqChangeAccess(long nMsgId, long nMode, long nCount, string[] psLocID)
        {
            Status.CMSStatus._ReqChangeAccess.MsgId = nMsgId;
            Status.CMSStatus._ReqChangeAccess.Mode = nMode;
            Status.CMSStatus._ReqChangeAccess.Count = nCount;
            Status.CMSStatus._ReqChangeAccess.pLocID = psLocID;

            long nReturn = 0;
            string sTemp = "";
            long nResult = 0;
            string[] saLocID = new string[10];
            long[] naErrCode = new long[10];
            string[] saErrText = new string[10];

            AddMessage(string.Format("Recieved {0}, Mode = {1}, Count = {2}", "CMSReqChangeAccess", nMode, nCount));

            for (int i = 0; i < nCount; i++)
            {
                sTemp = psLocID[i];
                AddMessage(string.Format(" LocID = {0}", sTemp));
                saLocID[i] = sTemp;
                naErrCode[i] = i + 1;
                saErrText[i] = "this is error";
            }

            nResult = 0;

            //Send Response Message : S3F28
            nReturn = m_XGem.CMSRspChangeAccess(nMsgId, nMode, nResult, nCount, saLocID, naErrCode, saErrText);
            if (nReturn == 0)
            {
                AddMessage(string.Format("Send CMSRspChangeAccess successfully"));
            }
            else
            {
                AddMessage(string.Format("Fail to CMSRspChangeAccess ({0})", nReturn));
            }
        }

        void m_XGem_OnCMSReqChangeServiceStatus(long nMsgId, string sLocID, long nState)
        {
            Status.CMSStatus._ReqChangeServiceStatus.MsgId = nMsgId;
            Status.CMSStatus._ReqChangeServiceStatus.LocID = sLocID;
            Status.CMSStatus._ReqChangeServiceStatus.State = nState;

            long nReturn = 0;
            long nOutState = 0;

            AddMessage(string.Format("Recieved {0}, LocId = {1}, State = {2}", "CMSReqChangeServiceStatus", sLocID, nState));

            if (nState == 0)
            {//outofservice
                nOutState = 0;
            }
            else if (nState == 1)
            {//inservice
                nOutState = 2;
            }

            long nResult = 0;
            long nErrCount = 2;
            long[] naErrCode = new long[2];
            string[] saErrText = new string[2];

            naErrCode[0] = 10; saErrText[0] = "this is error 1";
            naErrCode[1] = 20; saErrText[1] = "this is error 2";

            //Send Response Message : S3F26
            nReturn = m_XGem.CMSRspChangeServiceStatus(nMsgId, sLocID, nOutState, nResult, nErrCount, naErrCode, saErrText);
            if (nReturn == 0)
            {
                AddMessage(string.Format("Send Response Change Service Status successfully"));
            }
            else
            {
                AddMessage(string.Format("Fail to Response Change Service Status ({0})", nReturn));
            }
        }

        void m_XGem_OnCMSAccessModeStateChanged(string sLocID, long nState)
        {
            Status.CMSStatus._AccessModeStateChanged.LocID = sLocID;
            Status.CMSStatus._AccessModeStateChanged.State = nState;

            AddMessage(string.Format("Recieved {0}, LocId = {1}, State = {2}", "CMSAccessModeStateChanged", sLocID, nState));
        }

        void m_XGem_OnCMSRspCarrierReCreate(string sLocID, string sCarrierID, long nResult)
        {
            Status.CMSStatus._RspCarrierReCreate.LocID = sLocID;
            Status.CMSStatus._RspCarrierReCreate.CarrierID = sCarrierID;
            Status.CMSStatus._RspCarrierReCreate.Result = nResult;

            AddMessage(string.Format("Recieved {0}, LocId = {1}, CarrierID = {2}, Result = {3}",
                "CMSRspCarrierReCreate", sLocID, sCarrierID, nResult));
        }

        void m_XGem_OnCMSReqCarrierTagReadData(long nMsgId, string sLocID, string sCarrierID, string sDataSeg, long nLength)
        {
            Status.CMSStatus._ReqCarrierTagReadData.MsgId = nMsgId;
            Status.CMSStatus._ReqCarrierTagReadData.LocID = sLocID;
            Status.CMSStatus._ReqCarrierTagReadData.CarrierID = sCarrierID;
            Status.CMSStatus._ReqCarrierTagReadData.DataSeg = sDataSeg;
            Status.CMSStatus._ReqCarrierTagReadData.Length = nLength;

            long nReturn = 0;

            AddMessage(string.Format("Recieved {0}, LocId = {1}, CarrierID = {2}, DataSeg = {3}, Length = {4}",
                "CMSReqCarrierTagReadData", sLocID, sCarrierID, sDataSeg, nLength));

            //Send Response Message : S3F30
            nReturn = m_XGem.CMSRspCarrierTagReadData(nMsgId, sLocID, sCarrierID, "CARRIER01", 0, 0, null, null);
            if (nReturn == 0)
            {
                AddMessage(string.Format("Send Response Carrier Tag ReadData successfully"));
            }
            else
            {
                AddMessage(string.Format("Fail to Response Carrier Tag ReadData ({0})", nReturn));
            }
        }

        void m_XGem_OnCMSReqCarrierTagWriteData(long nMsgId, string sLocID, string sCarrierID, string sDataSeg, long nLength, string sData)
        {
            Status.CMSStatus._ReqCarrierTagWriteData.MsgId = nMsgId;
            Status.CMSStatus._ReqCarrierTagWriteData.LocID = sLocID;
            Status.CMSStatus._ReqCarrierTagWriteData.CarrierID = sCarrierID;
            Status.CMSStatus._ReqCarrierTagWriteData.DataSeg = sDataSeg;
            Status.CMSStatus._ReqCarrierTagWriteData.Length = nLength;
            Status.CMSStatus._ReqCarrierTagWriteData.Data = sData;

            long nReturn = 0;

            AddMessage(string.Format("Recieved {0}, LocId = {1}, CarrierID = {2}, DataSeg = {3}, Length = {4}, Data = {5}",
                "CMSReqCarrierTagWriteData", sLocID, sCarrierID, sDataSeg, nLength, sData));

            //Send Response Message : S3F32
            nReturn = m_XGem.CMSRspCarrierTagWriteData(nMsgId, sLocID, sCarrierID, 0, 0, null, null);
            if (nReturn == 0)
            {
                AddMessage(string.Format("Send Response Carrier Tag WriteData successfully"));
            }
            else
            {
                AddMessage(string.Format("Fail to Response Carrier Tag WriteData ({0})", nReturn));

            }
        }

        void m_XGem_OnCMSReqCarrierRelease(long nMsgId, string sLocID, string sCarrierID)
        {
            Status.CMSStatus._ReqCarrierRelease.MsgId = nMsgId;
            Status.CMSStatus._ReqCarrierRelease.LocID = sLocID;
            Status.CMSStatus._ReqCarrierRelease.CarrierID = sCarrierID;

            long nReturn = 0;

            AddMessage(string.Format("Recieved {0}, LocId = {1}, CarrierID = {2}", "CMSReqCarrierRelease", sLocID, sCarrierID));

            //Send Response Message : S3F18
            nReturn = m_XGem.CMSRspCarrierRelease(nMsgId, sLocID, sCarrierID, 0, 0, null, null);
            if (nReturn == 0)
            {
                AddMessage(string.Format("Send Response Carrier Release successfully"));
            }
            else
            {
                AddMessage(string.Format("Fail to Response Carrier Release ({0})", nReturn));
            }
        }

        void m_XGem_OnCMSReqCarrierIn(long nMsgId, string sLocID, string sCarrierID)
        {
            Status.CMSStatus._ReqCarrierIn.MsgId = nMsgId;
            Status.CMSStatus._ReqCarrierIn.LocID = sLocID;
            Status.CMSStatus._ReqCarrierIn.CarrierID = sCarrierID;

            long nReturn = 0;

            AddMessage(string.Format("Recieved {0}, LocId = {1}, CarrierID = {2}", "CMSReqCarrierIn", sLocID, sCarrierID));

            //Send Response Message : S3F18
            nReturn = m_XGem.CMSRspCarrierIn(nMsgId, sLocID, sCarrierID, 0, 0, null, null);
            if (nReturn == 0)
            {
                AddMessage(string.Format("Send Response Carrier In successfully"));
            }
            else
            {
                AddMessage(string.Format("Fail to Response Carrier In ({0})", nReturn));
            }
        }

        void m_XGem_OnCMSSubstrateCountChanged(string sCarrierID, long nSubstCount)
        {
            Status.CMSStatus._SubstrateCountChanged.CarrierID = sCarrierID;
            Status.CMSStatus._SubstrateCountChanged.SubstCount = nSubstCount;

            AddMessage(string.Format("Recieved {0}, CarrierID = {1}, SubstCount = {2}",
                "CMSSubstrateCountChanged", sCarrierID, nSubstCount));
        }

        void m_XGem_OnCMSUsageChanged(string sCarrierID, string sUsage)
        {
            Status.CMSStatus._UsageChanged.CarrierID = sCarrierID;
            Status.CMSStatus._UsageChanged.Usage = sUsage;

            AddMessage(string.Format("Recieved {0}, CarrierID = {1}, Usage = {2}", "CMSUsageChanged", sCarrierID, sUsage));
        }

        void m_XGem_OnCMSReqCarrierOut(long nMsgId, string sLocID, string sCarrierID)
        {
            Status.CMSStatus._ReqCarrierOut.MsgId = nMsgId;
            Status.CMSStatus._ReqCarrierOut.LocID = sLocID;
            Status.CMSStatus._ReqCarrierOut.CarrierID = sCarrierID;

            long nReturn = 0;

            AddMessage(string.Format("Recieved {0}, LocId = {1}, CarrierID = {2}", "CMSReqCarrierOut", sLocID, sCarrierID));

            long nResult = 0;
            long nErrCount = 2;
            long[] naErrCode = new long[2];
            string[] saErrText = new string[2];

            naErrCode[0] = 10; saErrText[0] = "this is error 1";
            naErrCode[1] = 20; saErrText[1] = "this is error 2";

            //Send Response Message : S3F18
            nReturn = m_XGem.CMSRspCarrierOut(nMsgId, sLocID, sCarrierID, nResult, nErrCount, naErrCode, saErrText);
            if (nReturn == 0)
            {
                AddMessage(string.Format("Send CMSRspCarrierOut successfully"));
            }
            else
            {
                AddMessage(string.Format("Fail to CMSRspCarrierOut ({0})", nReturn));
            }
        }

        void m_XGem_OnCMSCancelAllCarrierOut()
        {
            Status.CMSStatus._CancelAllCarrierOut.CarrierOut = true;

            AddMessage(string.Format("Recieved {0}", "CMSCancelAllCarrierOut"));
        }

        void m_XGem_OnCMSServiceReceived(long nService, string sLocID, string sCarrierID, string sSlotMap, long nCount, string[] psLotID, string[] psSubstrateID, string sUsage)
        {
            Status.CMSStatus._ServiceReceived.Service = nService;
            Status.CMSStatus._ServiceReceived.LocID = sLocID;
            Status.CMSStatus._ServiceReceived.CarrierID = sCarrierID;
            Status.CMSStatus._ServiceReceived.SlotMap = sSlotMap;
            Status.CMSStatus._ServiceReceived.Count = nCount;
            Status.CMSStatus._ServiceReceived.pLotID = psLotID;
            Status.CMSStatus._ServiceReceived.pSubstrateID = psSubstrateID;
            Status.CMSStatus._ServiceReceived.Usage = sUsage;

            AddMessage(string.Format("Recieved {0}, Service={1}, LocID={2}, CarrierID={3}, SlotMap={4}, Count={5}, Usage={6} ", "CMSServiceReceived",
                nService, sLocID, sCarrierID, sSlotMap, nCount, sUsage));

            for (int i = 0; i < nCount; i++)
            {
                AddMessage(string.Format("LotID {0}", psLotID[i]));
                AddMessage(string.Format("SubstrateID {0}", psSubstrateID[i]));
            }
        }
        #endregion

        #region 1. SetPortState
        //==================================================================================================================================
        // 1. Set LoadPort and Carrier Location Information.
        //==================================================================================================================================
        public void CMSSetLPInfo(string sLocID, long iTransferState, long iAccessMode, long iReservationState, long iAssociationState, string sCarrierID)
        {
            long nReturn = 0;

            nReturn = m_XGem.CMSSetLPInfo(sLocID, iTransferState, iAccessMode, iReservationState, iAssociationState, sCarrierID);
            if (nReturn == 0)
            {
                AddMessage("[EQ ==> XGEM] Send Set Loadport Info successfully");
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to Set Loadport Info ({0})", nReturn));
            }
        }

        public void CMSSetCarrierLocationInfo(string sLocID, string sCarrierID)
        {
            long nReturn = 0;

            nReturn = m_XGem.CMSSetCarrierLocationInfo(sLocID, sCarrierID);
            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] Send Set Carrier Location Info successfully Loc={0}, CarrierID={1}", sLocID, sCarrierID));
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to Set Carrier Location Info ({0})", nReturn));
            }
        }

        public void CMSRequestCancelBind(string sLocID, string sCarrierID)
        {
            long nReturn = 0;

            nReturn = m_XGem.CMSReqCancelBind(sLocID, sCarrierID);
            if (nReturn == 0)
            {
                AddMessage(String.Format("[EQ ==> XGEM] Send Request Cancel Bind successfully.LocID={0},CarrierID={1}", sLocID, sCarrierID));
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to Request Cancel Bind ({0})", nReturn));
            }
        }

        public void CMSGetSlotMap()
        {
            //변수 관리 해야함 
            //long nReturn = 0;
            //string sTemp = "";

            //long nObjID = 0;
            //long nCount = 0;
            //long nCarrIndex = 0;
            //string sSlotMap = "";

            //sTemp = txtCarrierIndex.Text;
            //if (sTemp != "")
            //{
            //    nCarrIndex = Convert.ToInt32(sTemp);
            //}
            //nReturn = m_XGem.CMSGetAllCarrierInfo(ref nObjID, ref nCount);
            //if (nReturn == 0)
            //{
            //    if (nCarrIndex < nCount)
            //    {
            //        nReturn = m_XGem.GetCarrierSlotMap(nObjID, nCarrIndex, ref sSlotMap);
            //        if (nReturn == 0)
            //        {
            //            AddMessage(String.Format("GetCarrierSlotMap Successfully (Index :{0} SlotMap:{1})({2}) ", nCarrIndex, sSlotMap, nReturn));
            //        }
            //        else
            //        {
            //            AddMessage(String.Format("Fail to GetCarrierSlotMap (Index : {0} )({1}) ", nCarrIndex, nReturn));
            //        }
            //        m_XGem.GetCarrierClose(nObjID);
            //    }
            //}
            //else
            //{
            //    AddMessage("[EQ ==> XGEM] Fail to Get All Carrier Information");
            //}
        }

        public void CMSGetCMSAttribute()
        {
            //변수 관리 필요 
            //long nRet = 0;
            //long lMsgId = 0;
            //long lAttrId = 0;
            //short nValue = 0;
            //long lCount = 0;
            //long lItem2 = 0;
            //string sValue = "";

            //byte[] pnaValue = new byte[1];
            //uint[] pndValue;

            //nRet = m_XGem.OpenGEMObject(ref lMsgId, "Carrier", txtCarrierID.Text);
            //if (nRet >= 0)
            //{
            //    m_XGem.GetAttrData(ref lAttrId, lMsgId, "Capacity");
            //    m_XGem.GetUint1Item(lAttrId, ref pnaValue);
            //    AddMessage(string.Format("Capacity : {0}", pnaValue[0]));

            //    m_XGem.GetAttrData(ref lAttrId, lMsgId, "CarrierIDStatus");
            //    m_XGem.GetUint1Item(lAttrId, ref pnaValue);
            //    AddMessage(string.Format("CarrierIDStatus : {0}", pnaValue[0]));

            //    m_XGem.GetAttrData(ref lAttrId, lMsgId, "CarrierAccessingStatus");
            //    m_XGem.GetUint1Item(lAttrId, ref pnaValue);
            //    AddMessage(string.Format("CarrierAccessingStatus : {0}", pnaValue[0]));

            //    m_XGem.GetAttrData(ref lAttrId, lMsgId, "ContentMap");
            //    m_XGem.GetListItem(lAttrId, ref lCount);
            //    for (int i = 0; i < lCount; i++)
            //    {
            //        m_XGem.GetListItem(lAttrId, ref lItem2);
            //        AddMessage(string.Format("List : {0}", 2));
            //        m_XGem.GetStringItem(lAttrId, ref sValue); AddMessage(string.Format("\tLotID : {0}", sValue));
            //        m_XGem.GetStringItem(lAttrId, ref sValue); AddMessage(string.Format("\tSubstrateID : {0}", sValue));
            //    }

            //    m_XGem.GetAttrData(ref lAttrId, lMsgId, "LocationID");
            //    m_XGem.GetStringItem(lAttrId, ref sValue); AddMessage(string.Format("LocationID : {0}", sValue));

            //    m_XGem.GetAttrData(ref lAttrId, lMsgId, "SlotMap");
            //    m_XGem.GetListItem(lAttrId, ref lCount);
            //    pnaValue = new byte[1];
            //    for (int i = 0; i < lCount; i++)
            //    {
            //        m_XGem.GetUint1Item(lAttrId, ref pnaValue);
            //        AddMessage(string.Format("SlotMap : {0}", pnaValue[0]));
            //    }

            //    m_XGem.GetAttrData(ref lAttrId, lMsgId, "SlotMapStatus");
            //    pnaValue = new byte[1];
            //    m_XGem.GetUint1Item(lAttrId, ref pnaValue);
            //    AddMessage(string.Format("SlotMapStatus : {0}", pnaValue[0]));

            //    m_XGem.GetAttrData(ref lAttrId, lMsgId, "SubstrateCount");
            //    m_XGem.GetUint1Item(lAttrId, ref pnaValue);
            //    AddMessage(string.Format("SubstrateCount : {0}", pnaValue[0]));

            //    m_XGem.GetAttrData(ref lAttrId, lMsgId, "Usage");
            //    m_XGem.GetStringItem(lAttrId, ref sValue);
            //    AddMessage(string.Format("Usage : {0}", sValue));
            //}
            //m_XGem.CloseGEMObject(lMsgId);
        }

        public void CMSSetPresenceSensor(string sLocID, long iState)
        {
            long nReturn = 0;
            //iState : 0(Off), 1(On)
            nReturn = m_XGem.CMSSetPresenceSensor(sLocID, iState);
            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] Send Set Presence Sensor successfully. Loc:{0}, State:{1}", sLocID, iState));
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to Set Presence Sensor ({0})", nReturn));
            }
        }

        public void CMSSetCarrierOnOff(string sLocID, long iState)
        {
            long nReturn = 0;
            //iState : 0(Off), 1(On)
            nReturn = m_XGem.CMSSetCarrierOnOff(sLocID, iState);
            if (nReturn == 0)
            {
                AddMessage(String.Format("[EQ ==> XGEM] Send Set Carrier OnOff successfully LocID={0}, State={1}", sLocID, iState));
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to Set Carrier OnOff ({0})", nReturn));
            }
        }

        public void CMSSetPIOSignalState(string sLocID, long iSignal, long iState)
        {
            long nReturn = 0;
            //iSignal : 1(Valid), 2(CS_0), 3(CS_1), 4(TR_SEQ), 5(L_REQ), 6(U_REQ_, 7(READY), 8(BUSY), 9(COMPT), 10(CONT), 11(H0_AVBL), 12(ES)
            //iState : 0(Off), 1(On)
            nReturn = m_XGem.CMSSetPIOSignalState(sLocID, iSignal, iState);
            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] Send Set PIO Signal State successfully", sLocID, iSignal, iState));
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to Set PIO Signal State ({0})", nReturn));
            }
        }
        #endregion

        #region 4. Ready to Load/Unload
        //==================================================================================================================================
        // 4. Ready To Load / Unload
        //==================================================================================================================================
        public void CMSSetReadyToLoad(string sLocID)
        {
            long nReturn = 0;

            nReturn = m_XGem.CMSSetReadyToLoad(sLocID);
            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] Send Set Ready To Load successfully. ({0})", sLocID));
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to Set Ready To Load ({0})", nReturn));
            }
        }

        public void CMSSetReadyToUnload(string sLocID)
        {
            long nReturn = 0;

            nReturn = m_XGem.CMSSetReadyToUnload(sLocID);
            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] Send Set Ready To Unload successfully {0}", sLocID));
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to Set Ready To Unload ({0})", nReturn));
            }
        }

        public void CMSSetCarrierAccessing(string sLocID, long iState, string sCarrierID)
        {
            long nReturn = 0;

            nReturn = m_XGem.CMSSetCarrierAccessing(sLocID, iState, sCarrierID);
            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] Send Set Carrier Accessing successfully. LocID={0},State={1},CarrierID={2}", sLocID, iState, sCarrierID));
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to et Carrier Accessing ({0})", nReturn));
            }
        }

        public void CMSSetCarrierID(string sLocID, string sCarrierID, long iResult)
        {
            long nReturn = 0;

            nReturn = m_XGem.CMSSetCarrierID(sLocID, sCarrierID, iResult);
            if (nReturn == 0)
            {
                AddMessage(String.Format("[EQ ==> XGEM] Send Set Carrier ID successfully. LocID={0}, CarrierID={1}, Result={2}", sLocID, sCarrierID, iResult));
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to Set Carrier ID ({0})", nReturn));
            }
        }

        public void CMSSlotMap(string sLocID, string sSlotMap, string sCarrierID, long iResult)
        {
            long nReturn = 0;

            nReturn = m_XGem.CMSSetSlotMap(sLocID, sSlotMap, sCarrierID, iResult);
            if (nReturn == 0)
            {
                AddMessage(String.Format("[EQ ==> XGEM] Send Set SlotMap successfully. LocID={0},SlotMap={1},CarrierID={2},Result={3}", sLocID, sSlotMap, sCarrierID, iResult));
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to Set SlotMap ({0})", nReturn));
            }
        }
        #endregion

        #region 7. Req bind/cancel
        //==================================================================================================================================
        // 7. request bind/cancel bind
        //==================================================================================================================================
        public void CMSRequestBind(string sLocID, string sCarrierID, string sSlotMap)
        {
            long nReturn = 0;

            nReturn = m_XGem.CMSReqBind(sLocID, sCarrierID, sSlotMap);
            if (nReturn == 0)
            {
                AddMessage(String.Format("[EQ ==> XGEM] Send Request Bind successfully. LocID={0}, CarrierID={1}, SlotMap={2}", sLocID, sCarrierID, sSlotMap));
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to Request Bind ({0})", nReturn));
            }
        }

        public void CMSRequestProceedCarrier()
        {
            //배열 관리해야함. 
            long nReturn = 0;

            string sLocID = "";
            string sCarrierID = "";
            string sSlotMap = "";
            long nCount = 0;
            string[] saLotID = new string[3];
            string[] saSubstID = new string[3];
            string sUsage = "";

            //nCount = 3;
            //saLotID[0] = "Lot01";
            //saLotID[1] = "Lot02";
            //saLotID[2] = "Lot03";
            //saSubstID[0] = "Substrate01";
            //saSubstID[1] = "Substrate02";
            //saSubstID[2] = "Substrate03";
            //sUsage = "SampleTest";

            nReturn = m_XGem.CMSReqProceedCarrier(sLocID, sCarrierID, sSlotMap, nCount, saLotID, saSubstID, sUsage);
            if (nReturn == 0)
            {
                AddMessage(String.Format("[EQ ==> XGEM] Send Request Proceed Carrier successfully.{0},{1}", sLocID, sCarrierID));
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to Request Proceed Carrier ({0})", nReturn));
            }
        }

        public void CMSRequestCancelCarrier(string sLocID, string sCarrierID)
        {
            long nReturn = 0;
            nReturn = m_XGem.CMSReqCancelCarrier(sLocID, sCarrierID);
            if (nReturn == 0)
            {
                AddMessage("[EQ ==> XGEM] Send Request Cancel Carrier successfully");
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to Request Cancel Carrier ({0})", nReturn));
            }
        }
        #endregion

        #region 9. Req change service status
        //==================================================================================================================================
        // 9. request change service status.
        //==================================================================================================================================
        public void CMSReqChangeServiceStatus(string sLocID, long iState)
        {
            long nReturn = 0;

            nReturn = m_XGem.CMSReqChangeServiceStatus(sLocID, iState);
            if (nReturn == 0)
            {
                AddMessage(String.Format("[EQ ==> XGEM] Send Request Change Service Status successfully.{0}{1}", sLocID, iState));
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to Request Change Service Status ({0})", nReturn));
            }
        }
        #endregion

        #region 10. req change access mode
        //==================================================================================================================================
        // 10. request change access mode.
        //==================================================================================================================================
        public void CMSRequestChangeAccess(long iMode, string sLocID)
        {
            long nReturn = 0;

            nReturn = m_XGem.CMSReqChangeAccess(iMode, sLocID);
            if (nReturn == 0)
            {
                AddMessage(String.Format("[EQ ==> XGEM] Send Request Change Access successfully.Mode={0},LocID={1}", iMode, sLocID));
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to Request Change Access ({0})", nReturn));
            }
        }
        #endregion

        #region 11. delete carrier information or delete all carrier information.
        //==================================================================================================================================
        // 11. delete carrier information or delete all carrier information.
        //==================================================================================================================================
        public void CMSDeleteCarrierInfo(string sCarrierID)
        {
            long nReturn = 0;

            nReturn = m_XGem.CMSDelCarrierInfo(sCarrierID);
            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] Send Delete Carrier Info successfully. CarrierID={0}", sCarrierID));
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to Delete Carrier Info ({0})", nReturn));
            }
        }

        public void CMSDeleteAllCarrierInfo()
        {
            long nReturn = 0;

            nReturn = m_XGem.CMSDelAllCarrierInfo();
            if (nReturn == 0)
            {
                AddMessage("[EQ ==> XGEM] Send Delete All Carrier Info successfully");
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to Delete All Carrier Info ({0})", nReturn));
            }
        }
        #endregion

        #region 12.set carrier information
        //==================================================================================================================================
        // 12. set carrier information.
        //==================================================================================================================================
        public void CMSSetCarrierInfo()
        {
            //변수 관리 필요 
            long nReturn = 0;

            string sLocID = "";
            string sCarrierID = "";
            long nIdStatus = 0;
            long nSlotMapStatus = 0;
            long nAccessingStatus = 0;
            string sSlotMap = "";
            long nCount = 0;
            string[] saLotID = new string[25];
            string[] saSubstID = new string[25];
            string sUsage = "";

            //sLocID = cmbLocID12.Text;
            //sCarrierID = cmbCarrierID12.Text;
            //nIdStatus = 0;
            //nSlotMapStatus = 0;
            //nAccessingStatus = 0;
            //sSlotMap = "3333333333333333333333333";
            //nCount = 25;

            //for (int i = 0; i <= 24; i++)
            //{
            //    saLotID[i] = "Lot" + string.Format("{0}", i + 1);
            //    saSubstID[i] = sCarrierID + string.Format("{0}", i + 1);
            //}

            nReturn = m_XGem.CMSSetCarrierInfo(sCarrierID, sLocID, nIdStatus, nSlotMapStatus, nAccessingStatus, sSlotMap, nCount, saLotID, saSubstID, sUsage);
            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] Set Carrier Info successfully.CarrierID={0},LocID={1}", sCarrierID, sLocID));
            }
            else
            {
                AddMessage(String.Format("[EQ ==> XGEM] Fail to Set Carrier Info ({0})", nReturn));
            }
        }
        #endregion

        #region 13. get carrier information.(carrierid, locId, IdStatus, SlotMapStatus, ContentsMap etc.
        //==================================================================================================================================
        // 13. get carrier information.(carrierid, locId, IdStatus, SlotMapStatus, ContentsMap etc.
        //==================================================================================================================================
        public void CMSGetCarrierID()
        {
            //정리 필요
            long nReturn = 0;

            long nObjID = 0;
            long nCount = 0;
            long nCarrIndex = 0;
            string sCarrierID = "";

            nReturn = m_XGem.CMSGetAllCarrierInfo(ref nObjID, ref nCount);
            if (nReturn == 0)
            {
                if (nCarrIndex < nCount)
                {
                    nReturn = m_XGem.GetCarrierID(nObjID, nCarrIndex, ref sCarrierID);
                    if (nReturn == 0)
                    {
                        AddMessage(String.Format("Get Carrier ID Successfully (Index :{0} CarrierID:{1})({2}) ", nCarrIndex, sCarrierID, nReturn));
                    }
                    else
                    {
                        AddMessage(String.Format("Fail to Get Carrier ID  (Index :{0})({1}) ", nCarrIndex, nReturn));
                    }
                    m_XGem.GetCarrierClose(nObjID);
                }
            }
            else
            {
                AddMessage("[EQ ==> XGEM] Fail to Get All Carrier Information");
            }
        }

        public void CMSGetCarrierLocID()
        {
            ////변수 관리 필요
            //long nReturn = 0;
            //string sTemp = "";

            //long nObjID = 0;
            //long nCount = 0;
            //long nCarrIndex = 0;
            //string sLocID = "";

            //nReturn = m_XGem.CMSGetAllCarrierInfo(ref nObjID, ref nCount);
            //if (nReturn == 0)
            //{
            //    if (nCarrIndex < nCount)
            //    {
            //        nReturn = m_XGem.GetCarrierLocID(nObjID, nCarrIndex, ref sLocID);
            //        if (nReturn == 0)
            //        {
            //            AddMessage(String.Format("Get Carrier LocID Successfully (Index :{0} LocID:{1})({2}) ", nCarrIndex, sLocID, nReturn));
            //        }
            //        else
            //        {
            //            AddMessage(String.Format("Fail to Get Carrier LocID  (Index : {0} )({1}) ", nCarrIndex, nReturn));
            //        }
            //        m_XGem.GetCarrierClose(nObjID);
            //    }
            //}
            //else
            //{
            //    AddMessage("[EQ ==> XGEM] Fail to Get All Carrier Information");
            //}
        }

        public void CMSGetCarrierIDState(long lCarrierIndex)
        {
            //변수 관리 필요 
            long nReturn = 0;

            long nObjID = 0;
            long nCount = 0;
            long nCarrIndex = lCarrierIndex;
            long nState = 0;

            nReturn = m_XGem.CMSGetAllCarrierInfo(ref nObjID, ref nCount);
            if (nReturn == 0)
            {
                if (nCarrIndex < nCount)
                {
                    nReturn = m_XGem.GetCarrierIDStatus(nObjID, nCarrIndex, ref nState);
                    if (nReturn == 0)
                    {
                        AddMessage(String.Format("Get Carrier ID State Successfully (Index :{0} nState:{1})({2}) ", nCarrIndex, nState, nReturn));
                        //if (nCarrIndex == 0) CLS_DEF.lLDCST_IDState = nState;
                        //if (nCarrIndex == 1) CLS_DEF.lUDCST_IDState = nState;
                    }
                    else
                    {
                        AddMessage(String.Format("Fail to Get Carrier ID State (Index : {0} )({1}) ", nCarrIndex, nReturn));
                    }
                    m_XGem.GetCarrierClose(nObjID);
                }
            }
            else
            {
                AddMessage("[EQ ==> XGEM] Fail to Get All Carrier Information");
            }
        }

        public void CMSGetSlotMapStatus()
        {
            //long nReturn = 0;
            //string sTemp = "";

            //long nObjID = 0;
            //long nCount = 0;
            //long nCarrIndex = 0;
            //long nState = 0;

            //sTemp = txtCarrierIndex.Text;
            //if (sTemp != "")
            //{
            //    nCarrIndex = Convert.ToInt32(sTemp);
            //}
            //nReturn = m_XGem.CMSGetAllCarrierInfo(ref nObjID, ref nCount);
            //if (nReturn == 0)
            //{
            //    if (nCarrIndex < nCount)
            //    {
            //        nReturn = m_XGem.GetCarrierSlotMapStatus(nObjID, nCarrIndex, ref nState);
            //        if (nReturn == 0)
            //        {
            //            AddMessage(String.Format("Get Carrier SlotMap State Successfully (Index :{0} nState:{1})({2}) ", nCarrIndex, nState, nReturn));
            //        }
            //        else
            //        {
            //            AddMessage(String.Format("Fail to Get Carrier ID State (Index : {0} )({1}) ", nCarrIndex, nReturn));
            //        }
            //        m_XGem.GetCarrierClose(nObjID);
            //    }
            //}
            //else
            //{
            //    AddMessage("[EQ ==> XGEM] Fail to Get All Carrier Information");
            //}
        }

        public void CMSGetAccessingStatus()
        {
            //변수 관리 필요 
            //long nReturn = 0;
            //string sTemp = "";

            //long nObjID = 0;
            //long nCount = 0;
            //long nCarrIndex = 0;
            //long nState = 0;

            //sTemp = txtCarrierIndex.Text;
            //if (sTemp != "")
            //{
            //    nCarrIndex = Convert.ToInt32(sTemp);
            //}
            //nReturn = m_XGem.CMSGetAllCarrierInfo(ref nObjID, ref nCount);
            //if (nReturn == 0)
            //{
            //    if (nCarrIndex < nCount)
            //    {
            //        nReturn = m_XGem.GetCarrierAccessingStatus(nObjID, nCarrIndex, ref nState);
            //        if (nReturn == 0)
            //        {
            //            AddMessage(String.Format("Get Carrier Accessing State Successfully (Index :{0} nState:{1})({2}) ", nCarrIndex, nState, nReturn));
            //        }
            //        else
            //        {
            //            AddMessage(String.Format("Fail to Get Carrier Accessing State (Index : {0} )({1}) ", nCarrIndex, nReturn));
            //        }
            //        m_XGem.GetCarrierClose(nObjID);
            //    }
            //}
            //else
            //{
            //    AddMessage("[EQ ==> XGEM] Fail to Get All Carrier Information");
            //}
        }

        public void GetContentsMap()
        {
            //변수 관리 필요
            //long nReturn = 0;
            //string sTemp = "";

            //long nObjID = 0;
            //long nCount = 0;
            //long nCarrIndex = 0;
            //long nCarrContentsMapCnt = 0;
            //string[] saLocID = null;
            //string[] saSubstID = null;

            //sTemp = txtCarrierIndex.Text;
            //if (sTemp != "")
            //{
            //    nCarrIndex = Convert.ToInt32(sTemp);
            //}
            //nReturn = m_XGem.CMSGetAllCarrierInfo(ref nObjID, ref nCount);
            //if (nReturn == 0)
            //{
            //    if (nCarrIndex < nCount)
            //    {
            //        nReturn = m_XGem.GetCarrierContentsMapCount(nObjID, nCarrIndex, ref nCarrContentsMapCnt);
            //        AddMessage(String.Format("GetCarrierContentsMapCount Successfully  ({0}) ", nCarrContentsMapCnt));
            //        if (nReturn == 0)
            //        {
            //            if (nCarrContentsMapCnt > 0)
            //            {
            //                saLocID = new string[nCarrContentsMapCnt];
            //                saSubstID = new string[nCarrContentsMapCnt];
            //            }

            //            nReturn = m_XGem.GetCarrierContentsMap(nObjID, nCarrIndex, nCarrContentsMapCnt, ref saLocID, ref saSubstID);
            //            if (nReturn == 0)
            //            {
            //                AddMessage(String.Format("GetCarrierContentsMap Successfully  (Index :{0} CarrContentsMapCnt:{1})({2}) ", nCarrIndex, nCarrContentsMapCnt, nReturn));
            //                for (int i = 0; i < nCarrContentsMapCnt; i++)
            //                {
            //                    AddMessage(String.Format("LocID:{0}, SubstID:{1} ", saLocID[i], saSubstID[i]));
            //                }
            //            }
            //            else
            //            {
            //                string AddMessage(String.Format("Fail to GetCarrierContentsMap (Index : {0} )({1}) ", nCarrIndex, nReturn);
            //            }
            //        }
            //        else
            //        {
            //            AddMessage("Fail to GetCarrierContentsMap Count");
            //        }
            //        m_XGem.GetCarrierClose(nObjID);
            //    }
            //}
            //else
            //{
            //    AddMessage("[EQ ==> XGEM] Fail to Get All Carrier Information");
            //}
        }

        public void CMSGetUsage()
        {
            //변수 관리 필요
            //long nReturn = 0;
            //string sTemp = "";

            //long nObjID = 0;
            //long nCount = 0;
            //long nCarrIndex = 0;
            //string sUsage = "";

            //sTemp = txtCarrierIndex.Text;
            //if (sTemp != "")
            //{
            //    nCarrIndex = Convert.ToInt32(sTemp);
            //}
            //nReturn = m_XGem.CMSGetAllCarrierInfo(ref nObjID, ref nCount);
            //if (nReturn == 0)
            //{
            //    if (nCarrIndex < nCount)
            //    {
            //        nReturn = m_XGem.GetCarrierUsage(nObjID, nCarrIndex, ref sUsage);
            //        if (nReturn == 0)
            //        {
            //            AddMessage(String.Format("Get Carrier Usage Successfully (Index :{0} Usage:{1})({2}) ", nCarrIndex, sUsage, nReturn));
            //        }
            //        else
            //        {
            //            AddMessage(String.Format("Fail to Get Carrier Usage (Index : {0} )({1}) ", nCarrIndex, nReturn));
            //        }
            //        m_XGem.GetCarrierClose(nObjID);
            //    }
            //}
            //else
            //{
            //    AddMessage("[EQ ==> XGEM] Fail to Get All Carrier Information");
            //}
        }
        #endregion

        #region 14. set substrate count
        //==================================================================================================================================
        // 14. set substrate count
        //==================================================================================================================================
        public void CMSSetSubstrateCount(string sCarrierID, long iSubstCount)
        {
            long nReturn = 0;

            nReturn = m_XGem.CMSSetSubstrateCount(sCarrierID, iSubstCount);
            if (nReturn == 0)
            {
                AddMessage("[EQ ==> XGEM] Send Set Carrier Substrate Count successfully");
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to Set Carrier Substrate Count ({0})", nReturn));
            }
        }
        #endregion

        #region 15. set usage
        //==================================================================================================================================
        // 15. set usage
        //==================================================================================================================================
        public void CMSSetUsage(string sCarrierID, string sUsage)
        {
            long nReturn = 0;

            nReturn = m_XGem.CMSSetUsage(sCarrierID, sUsage);
            if (nReturn == 0)
            {
                AddMessage("[EQ ==> XGEM] Send Set Usage successfully");
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to Set Usage ({0})", nReturn));
            }
        }
        #endregion

        #region 16. request carrier recreate.
        //==================================================================================================================================
        // 16. request carrier recreate.
        //==================================================================================================================================
        public void CMSRequestCarrierRecreate(string sLocID, string sCarrierID)
        {
            long nReturn = 0;

            nReturn = m_XGem.CMSReqCarrierReCreate(sLocID, sCarrierID);
            if (nReturn == 0)
            {
                AddMessage("[EQ ==> XGEM] Send Request Carrier Recreate successfully");
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to Request Carrier Recreate ({0})", nReturn));
            }
        }
        #endregion

        #region 17. set material arrived.
        //==================================================================================================================================
        // 17. set material arrived.
        //==================================================================================================================================
        public void CMSSetMaterialArrived(string sMaterialID)
        {
            long nReturn = 0;

            nReturn = m_XGem.CMSSetMaterialArrived(sMaterialID);
            if (nReturn == 0)
            {
                AddMessage("[EQ ==> XGEM] Send Set Material Arrived successfully");
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to Set Material Arrived ({0})", nReturn));
            }
        }
        #endregion

        #region 18. set carrier id status.
        //==================================================================================================================================
        // 18. set carrier id status.
        //==================================================================================================================================
        public void CMSSetCarrierIDStatus(string sCarrierID, long iState)
        {
            long nReturn = 0;

            nReturn = m_XGem.CMSSetCarrierIDStatus(sCarrierID, iState);
            if (nReturn == 0)
            {
                AddMessage("[EQ ==> XGEM] Send Set Carrier ID Status successfully");
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to Set Carrier ID Status ({0})", nReturn));
            }
        }

        public void CMSSetSlotMapStatus(string sCarrierID, long iState)
        {
            long nReturn = 0;

            nReturn = m_XGem.CMSSetSlotMapStatus(sCarrierID, iState);
            if (nReturn == 0)
            {
                AddMessage("[EQ ==> XGEM] Send Set Slot Map Status successfully");
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to Set Slot Map Status ({0})", nReturn));
            }
        }
        #endregion

        #region 19. set carrier movement.
        //==================================================================================================================================
        // Internal Buffer Type API
        // 19. set carrier movement.
        //==================================================================================================================================
        public void CMSSetCarrierMovement(string sLocID, string sCarrierID)
        {
            long nReturn = 0;

            nReturn = m_XGem.CMSSetCarrierMovement(sLocID, sCarrierID);
            if (nReturn == 0)
            {
                AddMessage("[EQ ==> XGEM] Send Set Carrier Movement successfully");
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to Set Carrier Movement ({0})", nReturn));
            }
        }

        public void CMSSetCarrierOutStart(string sLocID, string sCarrierID)
        {
            long nReturn = 0;

            nReturn = m_XGem.CMSSetCarrierOutStart(sLocID, sCarrierID);
            if (nReturn == 0)
            {
                AddMessage("[EQ ==> XGEM] Send Set Carrier out start successfully");
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to Set Carrier out start ({0})", nReturn));
            }
        }

        public void CMSRequestCarrierIn(string sLocID, string sCarrierID)
        {
            long nReturn = 0;

            nReturn = m_XGem.CMSReqCarrierIn(sLocID, sCarrierID);
            if (nReturn == 0)
            {
                AddMessage("[EQ ==> XGEM] Send Request Carrier In successfully");
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to Request Carrier In ({0})", nReturn));
            }
        }

        public void CMSSetBufferCapacityChanged(string sPartID, string sPartType, long iAPPCapacity, long iPCapacity, long iUnPCapacity)
        {
            long nReturn = 0;

            nReturn = m_XGem.CMSSetBufferCapacityChanged(sPartID, sPartType, iAPPCapacity, iPCapacity, iUnPCapacity);
            if (nReturn == 0)
            {
                AddMessage("[EQ ==> XGEM] Send Set Buffer Capacity Changed successfully");
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to Set Buffer Capacity Changed ({0})", nReturn));
            }
        }
        #endregion

        #endregion

        #region "STS"
        #region DEFAULT
        void m_XGem_OnSTSReadingChanged(string sSubstLocID, string sSubstrateID, long nState)
        {
            Status.STSStatus._ReadingChanged.SubstLocID = sSubstLocID;
            Status.STSStatus._ReadingChanged.SubstrateID = sSubstrateID;
            Status.STSStatus._ReadingChanged.State = nState;

            AddMessage(string.Format("Recieved {0}, SubstLocId = {1}, SubstrateId = {2}, State = {3}", "STSReadingChanged", sSubstLocID, sSubstrateID, nState));
        }

        void m_XGem_OnSTSSubstLocStateChanged(string sSubstLocID, long nState)
        {
            Status.STSStatus._SubstLocStateChanged.SubstLocID = sSubstLocID;
            Status.STSStatus._SubstLocStateChanged.State = nState;

            AddMessage(string.Format("Recieved {0}, SubstLocId = {1}, State = {2}", "STSSubstLocStateChanged", sSubstLocID, nState));
        }

        void m_XGem_OnSTSBatchLocStateChanged(string sBatchLocID, long nState)
        {
            Status.STSStatus._BatchLocStateChanged.BatchLocID = sBatchLocID;
            Status.STSStatus._BatchLocStateChanged.State = nState;

            AddMessage(string.Format("Recieved {0}, BatchLocID = {1}, State = {2}", "STSBatchLocStateChanged", sBatchLocID, nState));
        }

        void m_XGem_OnSTSTransportChanged(string sSubstLocID, string sSubstrateID, long nState)
        {
            Status.STSStatus._TransportChanged.SubstLocID = sSubstLocID;
            Status.STSStatus._TransportChanged.SubstrateID = sSubstrateID;
            Status.STSStatus._TransportChanged.State = nState;

            AddMessage(string.Format("Recieved {0}, SubstLocId = {1}, SubstrateId = {2}, State = {3}", "STSTransportChanged", sSubstLocID, sSubstrateID, nState));
        }

        void m_XGem_OnSTSProcessingChanged(string sSubstLocID, string sSubstrateID, long nState)
        {
            Status.STSStatus._ProcessingChanged.SubstLocID = sSubstLocID;
            Status.STSStatus._ProcessingChanged.SubstrateID = sSubstrateID;
            Status.STSStatus._ProcessingChanged.State = nState;

            AddMessage(string.Format("Recieved {0}, SubstLocId = {1}, SubstId = {2}, State = {3}", "STSProcessingChanged", sSubstLocID, sSubstrateID, nState));
        }

        void m_XGem_OnSTSReqCreateSubstrate(long nMsgID, string sSubstLocID, string sSubstrateID)
        {
            Status.STSStatus._ReqCreateSubstrate.MsgID = nMsgID;
            Status.STSStatus._ReqCreateSubstrate.SubstLocID = sSubstLocID;
            Status.STSStatus._ReqCreateSubstrate.SubstrateID = sSubstrateID;

            AddMessage(string.Format("Recieved {0}, MsgId= {1}, SubstLocId = {2}, SubstId = {3}", "STSReqCreateSubstrate", nMsgID, sSubstLocID, sSubstrateID));

            long nResult = 0;
            long nErrCount = 2;
            long[] naCode = new long[2];
            string[] saText = new string[2];

            naCode[0] = 100; saText[0] = "this is text";
            naCode[1] = 101; saText[1] = "this is text2";
            m_XGem.STSRspCreateSubstrate(nMsgID, sSubstLocID, sSubstrateID, nResult, nErrCount, naCode, saText);
            AddMessage(string.Format("Send {0}, MsgId= {1}, SubstLocId = {2}, SubstId = {3}", "STSReqCreateSubstrate", nMsgID, sSubstLocID, sSubstrateID));
            for (int i = 0; i < nErrCount; i++)
            {
                AddMessage(string.Format("      Code {0}, Text= {1}", naCode[i], saText[i]));
            }
        }

        void m_XGem_OnSTSRspCreateSubstrate(string sSubstLocID, string sSubstrateID, long nResult)
        {
            Status.STSStatus._RspCreateSubstrate.SubstLocID = sSubstLocID;
            Status.STSStatus._RspCreateSubstrate.SubstrateID = sSubstrateID;
            Status.STSStatus._RspCreateSubstrate.Result = nResult;

            AddMessage(string.Format("Recieved {0}, SubstLocId = {1}, SubstrateID = {2}, Result = {3}", "STSRspCreateSubstrate", sSubstLocID, sSubstrateID, nResult));
        }

        void m_XGem_OnSTSReqCancelSubstrate(long nMsgID, string sSubstLocID, string sSubstrateID)
        {
            Status.STSStatus._ReqCancelSubstrate.MsgID = nMsgID;
            Status.STSStatus._ReqCancelSubstrate.SubstLocID = sSubstLocID;
            Status.STSStatus._ReqCancelSubstrate.SubstrateID = sSubstrateID;

            AddMessage(string.Format("Recieved {0}, MsgId = {1}, SubstLocId = {2}, SubstID = {3}", "STSReqCancelSubstrate", nMsgID, sSubstLocID, sSubstrateID));

            long nResult = 0;
            m_XGem.STSRspCancelSubstrate(nMsgID, sSubstLocID, sSubstrateID, nResult, 0, null, null);
            AddMessage(string.Format("Send {0}, MsgId = {1}, SubstLocId = {2}, SubstID = {3}", "STSRspCancelSubstrate", nMsgID, sSubstLocID, sSubstrateID));
        }

        void m_XGem_OnSTSRspCancelSubstrate(string sSubstLocID, string sSubstrateID, long nResult)
        {
            Status.STSStatus._RspCancelSubstrate.SubstLocID = sSubstLocID;
            Status.STSStatus._RspCancelSubstrate.SubstrateID = sSubstrateID;
            Status.STSStatus._RspCancelSubstrate.Result = nResult;

            AddMessage(string.Format("Recieved {0}, SubstLocID = {1}, SubstID = {2}, Result = {3}", "STSRspCancelSubstrate", sSubstLocID, sSubstrateID, nResult));
        }

        void m_XGem_OnSTSReqUpdateSubstrate(long nMsgID, string sSubstLocID, string sSubstrateID, long nSubstType, long nTransportState, long nProcessingState)
        {
            Status.STSStatus._ReqUpdateSubstrate.MsgID = nMsgID;
            Status.STSStatus._ReqUpdateSubstrate.SubstLocID = sSubstLocID;
            Status.STSStatus._ReqUpdateSubstrate.SubstrateID = sSubstrateID;
            Status.STSStatus._ReqUpdateSubstrate.SubstType = nSubstType;
            Status.STSStatus._ReqUpdateSubstrate.TransportState = nTransportState;
            Status.STSStatus._ReqUpdateSubstrate.ProcessingState = nProcessingState;

            AddMessage(string.Format("Recieved {0}, MsgId = {1}, SubstLocId = {2}, SubstID = {3}, SubstType = {4}, Transport = {5}, ProcessingState = {6}",
                                "STSReqUpdateSubstrate", nMsgID, sSubstLocID, sSubstrateID, nSubstType, nTransportState, nProcessingState));

            long nResult = 0;
            m_XGem.STSRspUpdateSubstrate(nMsgID, sSubstLocID, sSubstrateID, nResult, 0, null, null);
            AddMessage(string.Format("Send {0}, MsgId = {1}, SubstLocId = {2}, SubstId = {3}", "STSRspUpdateSubstrate", nMsgID, sSubstLocID, sSubstrateID));
        }

        void m_XGem_OnSTSReqDeleteSubstrate(long nMsgID, string sSubstLocID, string sSubstrateID)
        {
            Status.STSStatus._ReqDeleteSubstrate.MsgID = nMsgID;
            Status.STSStatus._ReqDeleteSubstrate.SubstLocID = sSubstLocID;
            Status.STSStatus._ReqDeleteSubstrate.SubstrateID = sSubstrateID;

            AddMessage(string.Format("Recieved {0}, MsgId = {1}, SubstLocId = {2}, SubstId = {3}", "STSReqDeleteSubstrate", nMsgID, sSubstLocID, sSubstrateID));

            long nResult = 0;
            m_XGem.STSRspDeleteSubstrate(nMsgID, sSubstLocID, sSubstrateID, nResult, 0, null, null);
            AddMessage(string.Format("Send {0}, MsgId= {1}, SubstLocId = {2}, SubstId = {3}", "STSRspDeleteSubstrate", nMsgID, sSubstLocID, sSubstrateID));
        }

        void m_XGem_OnSTSRspDeleteSubstrate(string sSubstLocID, string sSubstrateID, long nResult)
        {
            Status.STSStatus._RspDeleteSubstrate.SubstLocID = sSubstLocID;
            Status.STSStatus._RspDeleteSubstrate.SubstrateID = sSubstrateID;
            Status.STSStatus._RspDeleteSubstrate.Result = nResult;

            AddMessage(string.Format("Recieved {0}, SubstLocId = {1}, SubstId = {2}, Result = {3}", "STSRspDeleteSubstrate", sSubstLocID, sSubstrateID, nResult));
        }

        void m_XGem_OnSTSSubstrateCreated(string sSubstLocID, string sSubstrateID, long nSubstType, long nTransportState, long nProcessingState)
        {
            Status.STSStatus._SubstrateCreated.SubstLocID = sSubstLocID;
            Status.STSStatus._SubstrateCreated.SubstrateID = sSubstrateID;
            Status.STSStatus._SubstrateCreated.SubstType = nSubstType;
            Status.STSStatus._SubstrateCreated.TransportState = nTransportState;
            Status.STSStatus._SubstrateCreated.ProcessingState = nProcessingState;

            AddMessage(string.Format("Recieved {0}, SubstLocID = {1}, SubstrateID= {2}, SubstType = {3}, TransportState = {4}, ProcessingState = {5}",
                        "STSSubstrateCreated", sSubstLocID, sSubstrateID, nSubstType, nTransportState, nProcessingState));
        }

        void m_XGem_OnSTSSubstrateDeleted(string sSubstrateID)
        {
            Status.STSStatus._SubstrateDeleted.SubstrateID = sSubstrateID;

            AddMessage(string.Format("Recieved {0}, SubstrateID = {1}", "STSSubstrateDeleted", sSubstrateID));
        }

        void m_XGem_OnSTSConfirmSucceeded(string sSubstLocID, string sSubstrateID, string sReadSubstID)
        {
            Status.STSStatus._ConfirmSucceeded.SubstLocID = sSubstLocID;
            Status.STSStatus._ConfirmSucceeded.SubstrateID = sSubstrateID;
            Status.STSStatus._ConfirmSucceeded.ReadSubstID = sReadSubstID;

            AddMessage(string.Format("Recieved {0}, SubstLocId = {1}, SubstId= {2}, SubstReadId = {3}", "STSConfirmSucceeded", sSubstLocID, sSubstrateID, sReadSubstID));
        }

        void m_XGem_OnSTSConfirmFailed(string sSubstLocID, string sSubstrateID)
        {
            Status.STSStatus._ConfirmFailed.SubstLocID = sSubstLocID;
            Status.STSStatus._ConfirmFailed.SubstrateID = sSubstrateID;

            AddMessage(string.Format("Recieved {0}, SubstLocId = {1}, SubstId = {2}", "STSConfirmFailed", sSubstLocID, sSubstrateID));
        }

        void m_XGem_OnSTSConfirmDisplay(string sSubstLocID, string sSubstrateID, string sReadSubstID)
        {
            Status.STSStatus._ConfirmDisplay.SubstLocID = sSubstLocID;
            Status.STSStatus._ConfirmDisplay.SubstrateID = sSubstrateID;
            Status.STSStatus._ConfirmDisplay.ReadSubstID = sReadSubstID;

            AddMessage(string.Format("Recieved {0}, SubstLocId = {1}, SubstId = {2}, SubstReadId = {3}", "STSConfirmDisplay", sSubstLocID, sSubstrateID, sReadSubstID));
        }
        #endregion

        #region 1. Set Substrate Location.
        //==================================================================================================================================
        // 1. Set Substrate Location.
        //==================================================================================================================================
        public void STSSetSubstrateLocInfo(string sSubstLocID, string sSubstID)
        {
            long nReturn = 0;
            nReturn = m_XGem.STSSetSubstLocationInfo(sSubstLocID, sSubstID);
            if (nReturn == 0)
            {
                AddMessage("[EQ ==> XGEM] Send STSSetSubstLocationInfo successfully.");
                AddMessage(string.Format("          SubstLocID={0}, SubstID={1}", sSubstLocID, sSubstID));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to STSSetSubstLocationInfo ({0})", nReturn));
            }
        }

        public void STSSetBatchLocInfo(string sBatchLocID, string sSubstID)
        {
            long nReturn = 0;

            nReturn = m_XGem.STSSetBatchLocationInfo(sBatchLocID, sSubstID);
            if (nReturn == 0)
            {
                AddMessage("[EQ ==> XGEM] Send STSSetBatchLocationInfo successfully.");
                AddMessage(string.Format("          BatchLocID={0}, SubstID={1}", sBatchLocID, sSubstID));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to STSSetBatchLocationInfo ({0})", nReturn));
            }
        }
        #endregion

        #region 2. Set Transport State.
        //==================================================================================================================================
        // 2. Set Transport State.
        //==================================================================================================================================
        public void STSSetTransportState(string sSubstLocID, string sSubstID, long nState)
        {
            long nReturn = 0;

            nReturn = m_XGem.STSSetTransport(sSubstLocID, sSubstID, nState);
            if (nReturn == 0)
            {
                AddMessage("[EQ ==> XGEM] Send STSSetTransport successfully.");
                AddMessage(string.Format("          SubstLocID={0}, SubstID={1}, State={2}", sSubstLocID, sSubstID, nState));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to STSSetTransport ({0})", nReturn));
            }
        }

        public void STSSetBatchTransportState(long nState)
        {
            long nReturn = 0;
            long nCount = 0;
            string[] saSubstLocID = new string[2];
            string[] saSubstID = new string[2];

            nCount = 2;
            saSubstLocID[0] = "SUBLOC1"; saSubstID[0] = "SUBSTID.01";
            saSubstLocID[1] = "SUBLOC2"; saSubstID[1] = "SUBSTID.02";

            nReturn = m_XGem.STSSetBatchTransport(nCount, saSubstLocID, saSubstID, nState);

            if (nReturn == 0)
            {
                AddMessage("[EQ ==> XGEM] Send STSSetBatchTransport successfully");
                AddMessage(string.Format("          Count={0}, State={1}", nCount, nState));
                for (int i = 0; i < nCount; i++)
                {
                    AddMessage(string.Format("          SubstLocID={0}, SubstID={1}", saSubstLocID[i], saSubstID[i]));
                }
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to STSSetBatchTransport ({0})", nReturn));
            }
        }
        #endregion

        #region 3. Set Processing State.
        //==================================================================================================================================
        // 3. Set Processing State.
        //==================================================================================================================================
        public void STSSetProcessingState(string sSubstLocID, string sSubstID, long nState)
        {
            long nReturn = 0;

            nReturn = m_XGem.STSSetProcessing(sSubstLocID, sSubstID, nState);
            if (nReturn == 0)
            {
                AddMessage("[EQ ==> XGEM] Send STSSetProcessing successfully");
                AddMessage(string.Format("          SubstLocID={0}, SubstID={1}, State={2}", sSubstLocID, sSubstID, nState));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to STSSetProcessing ({0})", nReturn));
            }
        }

        public void STSSetBatchProcessingState(long nState)
        {
            long nReturn = 0;

            long nCount = 0;
            string[] saSubstLocID = new string[2];
            string[] saSubstID = new string[2];

            nCount = 2;
            saSubstLocID[0] = "SUBLOC1"; saSubstID[0] = "SUBSTID.01";
            saSubstLocID[1] = "SUBLOC2"; saSubstID[1] = "SUBSTID.02";

            nReturn = m_XGem.STSSetBatchProcessing(nCount, saSubstLocID, saSubstID, nState);
            if (nReturn == 0)
            {
                AddMessage("[EQ ==> XGEM] Send STSSetBatchProcessing successfully. ");
                AddMessage(string.Format("          Count={0}, State={1}", nCount, nState));
                for (int i = 0; i < nCount; i++)
                {
                    AddMessage(string.Format("          SubstLocID={0}, SubstID={1}", saSubstLocID[i], saSubstID[i]));
                }
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to Set Batch Processing State ({0})", nReturn));
            }
        }
        #endregion

        #region 4. Delete Substrate
        //==================================================================================================================================
        // 4. Delete Substrate
        //==================================================================================================================================
        public void STSDeleteAllSubstrateInfo()
        {
            long nReturn = 0;
            nReturn = m_XGem.STSDelAllSubstrateInfo();
            if (nReturn == 0)
            {
                AddMessage("[EQ ==> XGEM] Send STSDelAllSubstrateInfo successfully");
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to STSDelAllSubstrateInfo ({0})", nReturn));
            }
        }

        public void STSDeleteSubstrateInfo(string sSubstID)
        {
            long nReturn = 0;

            nReturn = m_XGem.STSDelSubstrateInfo(sSubstID);
            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] Send STSDelSubstrateInfo successfully. SubstID={0}", sSubstID));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to STSDelSubstrateInfo ({0})", nReturn));
            }
        }
        #endregion

        #region 5. Set Substrate
        //==================================================================================================================================
        // 5. Set Substrate
        //==================================================================================================================================
        public void STSSetSubstrateInfo(string sSubstLocID, string sSubstID, long nTransportState, long nProcessingState, long nReadingState)
        {
            long nReturn = 0;

            nReturn = m_XGem.STSSetSubstrateInfo(sSubstLocID, sSubstID, nTransportState, nProcessingState, nReadingState);
            if (nReturn == 0)
            {
                AddMessage("[EQ ==> XGEM] Send STSSetSubstrateInfo successfully");
                AddMessage(string.Format("          SubstLocID={0}, SubstID={1}, TransportState={2}, ProcessingState={3}, ReadingState={4}", sSubstLocID, sSubstID, nTransportState, nProcessingState, nReadingState));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to STSSetSubstrateInfo ({0})", nReturn));
            }
        }
        #endregion

        #region 6. Set Material Arrived
        //==================================================================================================================================
        // 6. Set Material Arrived
        //==================================================================================================================================
        public void STSSetMaterialArrived(string sSubstID)
        {
            long nReturn = 0;

            nReturn = m_XGem.STSSetMaterialArrived(sSubstID);
            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] Send STSSetMaterialArrived successfully. SbustID={0}", sSubstID));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to STSSetMaterialArrived ({0})", nReturn));
            }
        }
        #endregion

        #region 7. Request Create Substrate.
        //==================================================================================================================================
        // 7. Request Create Substrate.
        //==================================================================================================================================
        public void STSRequestCreateSubstrate(string sSubstLocID, string sSubstID)
        {
            long nReturn = 0;

            nReturn = m_XGem.STSReqCreateSubstrate(sSubstLocID, sSubstID);
            if (nReturn == 0)
            {
                AddMessage("[EQ ==> XGEM] Send STSReqCreateSubstrate successfully.");
                AddMessage(string.Format("          SubstLocID={0}, SubstID={1}", sSubstLocID, sSubstID));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to STSReqCreateSubstrate ({0})", nReturn));
            }
        }
        #endregion

        #region 8. Request Cancel Substrate.
        //==================================================================================================================================
        // 8. Request Cancel Substrate.
        //==================================================================================================================================
        public void STSRequestCancelSubstrate(string sSubstLocID, string sSubstID)
        {
            long nReturn = 0;

            nReturn = m_XGem.STSReqCancelSubstrate(sSubstLocID, sSubstID);
            if (nReturn == 0)
            {
                AddMessage(string.Format("[EQ ==> XGEM] Send STSReqCancelSubstrate successfully. SubstLocID={0}, SubstID{1}", sSubstLocID, sSubstID));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to STSReqCancelSubstrate ({0})", nReturn));
            }
        }
        #endregion

        #region 9. Request Proceed Substrate.
        //==================================================================================================================================
        // 9. Request Proceed Substrate.
        //==================================================================================================================================
        public void STSRequestProceedSubstrate(string sSubstLocID, string sSubstID, string sReadSubstID)
        {
            long nReturn = 0;

            nReturn = m_XGem.STSReqProceedSubstrate(sSubstLocID, sSubstID, sReadSubstID);
            if (nReturn == 0)
            {
                AddMessage("[EQ ==> XGEM] Send STSReqProceedSubstrate successfully. ");
                AddMessage(string.Format("          SubstLocID={0}, SubstID={1}, ReadSubstID={2}", sSubstLocID, sSubstID, sReadSubstID));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to STSReqProceedSubstrate ({0})", nReturn));
            }
        }
        #endregion

        #region 10. Request Delete Substrate.
        //==================================================================================================================================
        // 10. Request Delete Substrate.
        //==================================================================================================================================
        public void STSRequestDeleteSubstrate(string sSubstLocID, string sSubstID)
        {
            long nReturn = 0;

            nReturn = m_XGem.STSReqDeleteSubstrate(sSubstLocID, sSubstID);
            if (nReturn == 0)
            {
                AddMessage("[EQ ==> XGEM] Send STSReqDeleteSubstrate successfully. ");
                AddMessage(string.Format("          SubstLocID={0}, SubstID={1}", sSubstLocID, sSubstID));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to STSReqDeleteSubstrate ({0})", nReturn));
            }
        }
        #endregion

        #region 11. Set Substrate ID.
        //==================================================================================================================================
        // 11. Set Substrate ID.
        //==================================================================================================================================
        public void STSSetSubstrateID(string sSubstLocID, string sSubstID, string sReadSubstID, long nResult)
        {
            long nReturn = 0;

            nReturn = m_XGem.STSSetSubstrateID(sSubstLocID, sSubstID, sReadSubstID, nResult);
            if (nReturn == 0)
            {
                AddMessage("[EQ ==> XGEM] Send STSSetSubstrateID successfully. ");
                AddMessage(string.Format("          SubstLocID={0}, SubstID={1}, ReadSubstID={2}, Result={3}", sSubstLocID, sSubstID, sReadSubstID, nResult));
            }
            else
            {
                AddMessage(string.Format("[EQ ==> XGEM] Fail to STSSetSubstrateID ({0})", nReturn));
            }
        }

        public void STSGetAllSubstrateInfo()
        {
            long nReturn = 0;
            long nObjId = 0;
            long nCount = 0;

            nReturn = m_XGem.STSGetAllSubstrateInfo(ref nObjId, ref nCount);
            AddMessage(string.Format(" STSGetAllSubstrateInfo Successfully Substrate Count({0}).", nCount));

            if (nReturn == 0)
            {
                m_XGem.GetSubstrateClose(nObjId);
            }
            else
            {
                AddMessage("Fail to Get All Substrate Information");
            }
        }

        public void STSGetSubstrateID()
        {
            long nReturn = 0;
            long nObjId = 0;
            long nCount = 0;

            string sSubstrateID = "";

            nReturn = m_XGem.STSGetAllSubstrateInfo(ref nObjId, ref nCount);
            AddMessage(string.Format(" STSGetAllSubstrateInfo Successfully. Count({0})", nCount));

            if (nReturn == 0)
            {
                for (int i = 0; i < nCount; i++)
                {
                    nReturn = m_XGem.GetSubstrateID(nObjId, i, ref sSubstrateID);
                    if (nReturn == 0)
                    {
                        AddMessage(string.Format("GetSubstrateID Successfully (Index : {0}) ({1})", i, nReturn));
                        AddMessage(string.Format(" Substrate ID : {0}", sSubstrateID));
                    }
                    else
                    {
                        AddMessage(string.Format("Fail to GetSubstrateID (Index : {0}) ({1})", i, nReturn));
                    }


                }

                m_XGem.GetSubstrateClose(nObjId);
            }
            else
            {
                AddMessage("Fail to Get All Substrate Information");
            }
        }

        public void STSGetSubstrateLocID()
        {
            long nReturn = 0;
            long nObjId = 0;
            long nCount = 0;

            string sSubstLocID = "";

            nReturn = m_XGem.STSGetAllSubstrateInfo(ref nObjId, ref nCount);
            AddMessage(string.Format(" STSGetAllSubstrateInfo Successfully Substrate Count({0}).", nCount));

            if (nReturn == 0)
            {
                for (int i = 0; i < nCount; i++)
                {
                    nReturn = m_XGem.GetSubstrateLocID(nObjId, i, ref sSubstLocID);
                    if (nReturn == 0)
                    {
                        AddMessage(string.Format("GetSubstrateLocID Successfully (Index : {0}) ({1})", i, nReturn));
                        AddMessage(string.Format(" Substrate LocID : {0}", sSubstLocID));
                    }
                    else
                    {
                        AddMessage(string.Format("Fail to GetSubstrateLocID (Index : {0}) ({1})", i, nReturn));
                    }
                }
                m_XGem.GetSubstrateClose(nObjId);
            }
            else
            {
                AddMessage("Fail to Get All Substrate Information");
            }
        }

        public void STSGetSubstrateState()
        {
            long nReturn = 0;
            long nObjId = 0;
            long nCount = 0;

            long nTransportState = 0;
            long nProcessingState = 0;
            long nReadingState = 0;

            nReturn = m_XGem.STSGetAllSubstrateInfo(ref nObjId, ref nCount);
            AddMessage(string.Format(" STSGetAllSubstrateInfo Successfully Substrate Count({0}).", nCount));

            if (nReturn == 0)
            {
                for (int i = 0; i < nCount; i++)
                {

                    nReturn = m_XGem.GetSubstrateState(nObjId, i, ref nTransportState, ref nProcessingState, ref nReadingState);
                    if (nReturn == 0)
                    {
                        AddMessage(string.Format("GetSubstrateState Successfully (Index : {0}) ({1})", i, nReturn));
                        AddMessage(string.Format(" Substrate TransportState:{0}, ProcessingState:{1}, ReadingState:{2}", nTransportState, nProcessingState, nReadingState));
                    }
                    else
                    {
                        AddMessage(string.Format("Fail to GetSubstrateState (Index : {0}) ({1})", i, nReturn));
                    }
                }

                m_XGem.GetSubstrateClose(nObjId);
            }
            else
            {
                AddMessage("Fail to Get All Substrate Information");
            }
        }

        public void STSGetSTSAttibute(string sSubstID)
        {
            // TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
            long nRet = 0;
            long lMsgId = 0;
            long lAttrId = 0;
            long lCount = 0;
            long lItem2 = 0;
            string sValue = "";

            byte[] pnaValue = new byte[1];

            nRet = m_XGem.OpenGEMObject(ref lMsgId, "Substrate", sSubstID);
            if (nRet >= 0)
            {
                m_XGem.GetAttrData(ref lAttrId, lMsgId, "AcquiredID");
                m_XGem.GetStringItem(lAttrId, ref sValue);
                AddMessage(string.Format("AcquiredID : {0}", sValue));

                m_XGem.GetAttrData(ref lAttrId, lMsgId, "BatchLocID");
                m_XGem.GetStringItem(lAttrId, ref sValue);
                AddMessage(string.Format("BatchLocID : {0}", sValue));

                m_XGem.GetAttrData(ref lAttrId, lMsgId, "LotID");
                m_XGem.GetStringItem(lAttrId, ref sValue);
                AddMessage(string.Format("LotID : {0}", sValue));

                m_XGem.GetAttrData(ref lAttrId, lMsgId, "MaterialStatus");
                m_XGem.GetUint1Item(lAttrId, ref pnaValue);
                AddMessage(string.Format("MaterialStatus : {0}", pnaValue[0]));

                m_XGem.GetAttrData(ref lAttrId, lMsgId, "SubstDestination");
                m_XGem.GetStringItem(lAttrId, ref sValue);
                AddMessage(string.Format("SubstDestination : {0}", sValue));

                m_XGem.GetAttrData(ref lAttrId, lMsgId, "SubstHistory");
                AddMessage("SubstHistory : ...");

                m_XGem.GetListItem(lAttrId, ref lCount);
                for (int i = 0; i < lCount; i++)
                {
                    m_XGem.GetListItem(lAttrId, ref lItem2);
                    AddMessage(string.Format("List : {0}\n", 3));

                    m_XGem.GetStringItem(lAttrId, ref sValue); AddMessage(string.Format("\tLocID : {0}", sValue));
                    m_XGem.GetStringItem(lAttrId, ref sValue); AddMessage(string.Format("\tTimeIn : {0}", sValue));
                    m_XGem.GetStringItem(lAttrId, ref sValue); AddMessage(string.Format("\tTimeOut : {0}", sValue));
                }

                pnaValue = new byte[1];
                m_XGem.GetAttrData(ref lAttrId, lMsgId, "SubstIDStatus");
                m_XGem.GetUint1Item(lAttrId, ref pnaValue);
                AddMessage(string.Format("SubstIDStatus : {0}", pnaValue[0]));

                m_XGem.GetAttrData(ref lAttrId, lMsgId, "SubstLocID");
                m_XGem.GetStringItem(lAttrId, ref sValue);
                AddMessage(string.Format("SubstLocID : {0}", sValue));

                m_XGem.GetAttrData(ref lAttrId, lMsgId, "SubstPosInBatch");
                m_XGem.GetUint1Item(lAttrId, ref pnaValue);
                AddMessage(string.Format("SubstPosInBatch : {0}", pnaValue[0]));

                m_XGem.GetAttrData(ref lAttrId, lMsgId, "SubstProcState");
                m_XGem.GetUint1Item(lAttrId, ref pnaValue);
                AddMessage(string.Format("SubstProcState : {0}", pnaValue[0]));

                m_XGem.GetAttrData(ref lAttrId, lMsgId, "SubstSource");
                m_XGem.GetStringItem(lAttrId, ref sValue);
                AddMessage(string.Format("SubstSource : {0}", sValue));

                m_XGem.GetAttrData(ref lAttrId, lMsgId, "SubstState");
                m_XGem.GetUint1Item(lAttrId, ref pnaValue);
                AddMessage(string.Format("SubstState : {0}", pnaValue[0]));

                m_XGem.GetAttrData(ref lAttrId, lMsgId, "SubstType");
                m_XGem.GetUint1Item(lAttrId, ref pnaValue);
                AddMessage(string.Format("SubstType : {0}", pnaValue[0]));

                m_XGem.GetAttrData(ref lAttrId, lMsgId, "SubstUsage");
                m_XGem.GetUint1Item(lAttrId, ref pnaValue);
                AddMessage(string.Format("SubstUsage : {0}", pnaValue[0]));
            }
            m_XGem.CloseGEMObject(lMsgId);
        }

        #endregion

        #endregion

        #region "기타 서포트 함수"
        public string DeleteCRLF(string sMsg)
        {
            byte bCR = 0x0d;
            byte bLF = 0x0a;
            string sMask = "";
            sMask += (char)bCR;
            sMask += (char)bLF;

            string[] strArray = sMsg.Split(new string[] { sMask }, StringSplitOptions.None);
            return strArray[0];
        }
        /// <summary>
        /// Recipe Nmae => PPBody
        /// </summary>
        /// <param name="PPName"></param>
        /// <returns></returns>
        public string PPBodyConvert(string PPName)
        {
            var strFilePath = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_MEASURE_RECIPE_FOLDER + DEF_MACHINE._FILE_NORMALRECIPE_FOLDER + PPName + ".ini";

            FileStream fs = new FileStream(strFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);

            byte[] bArray = new byte[fs.Length];

            fs.Read(bArray, 0, (int)fs.Length); // 파일의 내용을 바이트 배열로

            fs.Close();

            //Byte -> string 형변환시 깨지는지 확인해야함. 
            return Encoding.Default.GetString(bArray);
        }

        public byte[] SaveFileToBinary(string strFileName)
        {
            var strFilePath = DEF_MACHINE._FILE_ROOT + "\\TEMP\\" + strFileName + ".csv";
            FileStream fs = new FileStream(strFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);

            byte[] bArray = new byte[fs.Length];

            fs.Read(bArray, 0, (int)fs.Length); // 파일의 내용을 바이트 배열로

            fs.Close();

            //Byte -> string 형변환시 깨지는지 확인해야함. 
            return bArray;
        }
        public string SaveFileToString(string strFileName)
        {
            var strFilePath = DEF_MACHINE._FILE_ROOT + "\\TEMP\\" + strFileName + ".ini";
            FileStream fs = new FileStream(strFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);

            byte[] bArray = new byte[fs.Length];

            fs.Read(bArray, 0, (int)fs.Length); // 파일의 내용을 바이트 배열로

            fs.Close();

            //Byte -> string 형변환시 깨지는지 확인해야함. 
            return Encoding.Default.GetString(bArray);
        }

        private void ConvertIniToXml(string sIniPath)
        {
            try
            {
                string fileName = sIniPath;

                if (!File.Exists(fileName)) return;
                StreamReader ReadFile = new StreamReader(fileName);

                string sDsp = string.Empty;

                XmlDocument xdoc = new XmlDocument();
                XmlNode root = null;

                while (ReadFile.Peek() != -1)
                {
                    string str = ReadFile.ReadLine();

                    var datas = str.Split('[');

                    if (datas.Length > 1)
                    {
                        datas[1] = datas[1].Replace("]", "");
                        sDsp += datas[1] + "\r\n";
                        root = xdoc.CreateElement(datas[1]);

                        var pi = xdoc.CreateProcessingInstruction("xml", "version=\"1.0\" encoding=\"UTF-8\"");
                        xdoc.InsertBefore(pi, xdoc.FirstChild);

                        xdoc.AppendChild(root);
                        continue;
                    }

                    var datas2 = str.Split('=');

                    if (datas2.Length > 1)
                    {
                        sDsp += datas2[0] + "," + datas2[1] + "\r\n";
                        XmlNode type1 = xdoc.CreateElement(datas2[0]);
                        type1.InnerText = datas2[1];
                        root?.AppendChild(type1);
                    }
                }
                xdoc.Save(sIniPath.Replace(".ini", ".rcp"));

                ReadFile.Close();
            }
            catch
            {
                AddMessage(string.Format("[ConvertIniToXml] ini to xml conversion failed!"));
            }

        }

        private void ConvertXmlToIni(string sXmlPath)
        {
            try
            {
                XmlDocument xdoc = new XmlDocument();
                xdoc.Load(sXmlPath);

                StreamWriter writeFile = new StreamWriter(sXmlPath.Replace(".rcp", ".ini"), false, System.Text.Encoding.Default);

                string sDsp = string.Empty;

                XmlNodeList nodes = xdoc.SelectNodes("RECIPE");
                sDsp += "[RECIPE]" + "\r\n";
                writeFile.WriteLine("[RECIPE]");

                foreach (XmlNode node in nodes)
                {
                    var chNodes = node.ChildNodes;

                    foreach (XmlNode chNode in chNodes)
                    {
                        string col = chNode.Name;
                        string val = node.SelectSingleNode(col).InnerText;
                        sDsp += col + "=" + val + "\r\n";
                        writeFile.WriteLine(col + "=" + val);
                    }
                }

                writeFile.Close();
            }
            catch
            {
                AddMessage(string.Format("[ConvertXmlToIni] xml to ini conversion failed!"));
            }

        }

        #endregion
    }

    public class GemStatus
    {
        public JOB_PREP[] Job_Prep = new JOB_PREP[2];
        public CJ_Status CJStatus = new CJ_Status();
        public PJ_Status PJStatus = new PJ_Status();
        public CMS_Status CMSStatus = new CMS_Status();
        public STS_Status STSStatus = new STS_Status();

        public GemStatus()
        {
            for (int i = 0; i < 2; i++)
            {
                Job_Prep[i] = new JOB_PREP(i);
            }
        }
    }

    public class JOB_PREP
    {
        public string CJ_Name;
        public string PJ_Name;
        public string Recipe_Name;
        public int PortID;
        public string FoupID;
        public string LotID;
        public int WaferCount;

        public JOB_PREP(int portid)
        {
            CJ_Name = string.Empty;
            PJ_Name = string.Empty;
            Recipe_Name = string.Empty;
            PortID = portid + 1;
            FoupID = string.Empty;
            LotID = string.Empty;
            WaferCount = 0;
        }
    }

    public class CJ_Status
    {
        public CJHOQJobChanged _HOQJobChanged = new CJHOQJobChanged();
        public CJGetHOQJob _GetHOQJob = new CJGetHOQJob();
        public CJRspHOQJob _RspHOQJob = new CJRspHOQJob();
        public CJDeleted _Deleted = new CJDeleted();
        public CJRspSelect _RspSelect = new CJRspSelect();
        public CJManualStartDisplay _ManualStartDisplay = new CJManualStartDisplay();
        public CJStateChanged _StateChanged = new CJStateChanged();
        public CJCreated _Created = new CJCreated();
        public CJRspCreate _RspCreate = new CJRspCreate();
        public CJRspGetAllJobID _RspGetAllJobID = new CJRspGetAllJobID();
        public CJRspGetJob _RspGetJob = new CJRspGetJob();
        public CJRspCommand _RspCommand = new CJRspCommand();
        public CJReqVerify _ReqVerify = new CJReqVerify();
    }

    public class CJHOQJobChanged
    {
        public string CJobID = string.Empty;
    }
    public class CJGetHOQJob
    {
        public string CJobID = string.Empty;
    }
    public class CJRspHOQJob
    {
        public string CJobID = string.Empty;
        public long Result = 0;
    }
    public class CJDeleted
    {
        public string CJobID = string.Empty;
    }
    public class CJRspSelect
    {
        public string CJobID = string.Empty;
        public long Result = 0;
    }
    public class CJManualStartDisplay
    {
        public string CJobID = string.Empty;
    }
    public class CJStateChanged
    {
        public string CJobID = string.Empty;
        public long State = 0;
    }
    public class CJCreated
    {
        public string CJobID = string.Empty;
        public long StartMethod = 0;
        public long CountPRJob = 0;
        public string[] pPRJobID = new string[100];
    }
    public class CJRspCreate
    {
        public string CJobID = string.Empty;
        public long Result = 0;
    }
    public class CJRspGetAllJobID
    {
        public long CountCJob = 0;
        public string[] pCJobID = new string[100];
    }
    public class CJRspGetJob
    {
        public string CJobID = string.Empty;
        public long StartMethod = 0;
        public long CountPRJob = 0;
        public string[] pPRJobID = new string[100];
        public long Result = 0;
    }
    public class CJRspCommand
    {
        public string CJobID = string.Empty;
        public long Command = 0;
        public long Result = 0;
    }
    public class CJReqVerify
    {
        public long MsgId = 0;
        public string CJobID = string.Empty;
        public long CarrierCount = 0;
        public string[] pCarrId = new string[100];
        public long CountPRJob = 0;
        public string[] pPRJobID = new string[100];
        public long ProcessOrderMgmt = 0;
        public long StartMethod = 0;
    }

    public class PJ_Status
    {
        public PJReqSetMtrlOrder _ReqSetMtrlOrder = new PJReqSetMtrlOrder();
        public PJReqSetStartMethod _ReqSetStartMethod = new PJReqSetStartMethod();
        public PJReqSetRecipeVariable _ReqSetRecipeVariable = new PJReqSetRecipeVariable();
        public PJDeleted _Deleted = new PJDeleted();
        public PJSettingUpStart _SettingUpStart = new PJSettingUpStart();
        public PJManualStartDisplay _ManualStartDisplay = new PJManualStartDisplay();
        public PJReqCommand _ReqCommand = new PJReqCommand();
        public PJStateChanged _StateChanged = new PJStateChanged();
        public PJCreated _Created = new PJCreated();
        public PJReqVerify _ReqVerify = new PJReqVerify();
        public PJRspCreate _RspCreate = new PJRspCreate();
        public PJRspGetAllJobID _RspGetAllJobID = new PJRspGetAllJobID();
        public PJRspGetJob _RspGetJob = new PJRspGetJob();
        public PJRspCommand _RspCommand = new PJRspCommand();


    }

    public class PJReqSetMtrlOrder
    {
        public long MsgID = 0;
        public long MtrlOrder = 0;
    }
    public class PJReqSetStartMethod
    {
        public long MsgID = 0;
        public long PJobCount = 0;
        public string[] pPJobID = new string[100];
        public long ProcessStart = 0;
    }
    public class PJReqSetRecipeVariable
    {
        public long MsgID = 0;
        public string PJobID = string.Empty;
        public long RcpCount = 0;
        public string[] pRcpParName = new string[100];
        public string[] pRcpParValue = new string[100];
    }
    public class PJDeleted
    {
        public string PJobID = string.Empty;
    }
    public class PJSettingUpStart
    {
        public string PJobID = string.Empty;
    }
    public class PJManualStartDisplay
    {
        public string PJobID = string.Empty;
    }
    public class PJReqCommand
    {
        public long MsgID = 0;
        public string PJobID = string.Empty;
        public long Command = 0;
    }
    public class PJStateChanged
    {
        public string PJobID = string.Empty;
        public long State = 0;
    }
    public class PJCreated
    {
        public string PJobID = string.Empty;
        public long MtrlFormat = 0;
        public long AutoStart = 0;
        public long MtrlOrder = 0;
        public long MtrlCount = 0;
        public string[] pMtrlID = new string[100];
        public string[] pSlotInfo = new string[100];
        public long RcpMethod = 0;
        public string RcpID = string.Empty;
        public long RcpParCount = 0;
        public string[] pRcpParName = new string[100];
        public string[] pRcpParValue = new string[100];
    }
    public class PJReqVerify
    {
        public long MsgID = 0;
        public long PJobCount = 0;
        public string[] pPJobID = new string[100];
        public long[] pMtrlFormat = new long[100];
        public long[] pAutoStart = new long[100];
        public long[] pMtrlOrder = new long[100];
        public long[] pMtrlCount = new long[100];
        public string[] pMtrlID = new string[100];
        public string[] pSlotInfo = new string[100];
        public long[] pRcpMethod = new long[100];
        public string[] pRcpID = new string[100];
        public long[] pRcpParCount = new long[100];
        public string[] pRcpParName = new string[100];
        public string[] pRcpParValue = new string[100];
    }
    public class PJRspCreate
    {
        public string PJobID = string.Empty;
        public long Result = 0;
    }
    public class PJRspGetAllJobID
    {
        public long PJobCount = 0;
        public string[] pPJobID = new string[100];
    }
    public class PJRspGetJob
    {
        public string PJobID = string.Empty;
        public long MtrlFormat = 0;
        public long AutoStart = 0;
        public long MtrlOrder = 0;
        public long MtrlCount = 0;
        public string[] pMtrlID = new string[100];
        public string[] pSlotInfo = new string[100];
        public long RcpMethod = 0;
        public string RcpID = string.Empty;
        public long RcpParCount = 0;
        public string[] pRcpParName = new string[100];
        public string[] pRcpParValue = new string[100];
    }
    public class PJRspCommand
    {
        public string PJobID = string.Empty;
        public long Command = 0;
        public long Result = 0;
    }


    public class CMS_Status
    {
        public CMSReqCancelCarrierOut _ReqCancelCarrierOut = new CMSReqCancelCarrierOut();
        public CMSCarrierReCreated _CarrierReCreated = new CMSCarrierReCreated();
        public CMSRspCancelCarrier _RspCancelCarrier = new CMSRspCancelCarrier();
        public CMSTransferStateChanged _TransferStateChanged = new CMSTransferStateChanged();
        public CMSCarrierDeleted _CarrierDeleted = new CMSCarrierDeleted();
        public CMSCarrierInStart _CarrierInStart = new CMSCarrierInStart();
        public CMSReservationStateChanged _ReservationStateChanged = new CMSReservationStateChanged();
        public CMSAssociationStateChanged _AssociationStateChanged = new CMSAssociationStateChanged();
        public CMSCarrierIDStatusChanged _CarrierIDStatusChanged = new CMSCarrierIDStatusChanged();
        public CMSSlotMapVerifyDisplay _SlotMapVerifyDisplay = new CMSSlotMapVerifyDisplay();
        public CMSSlotMapStatusChanged _SlotMapStatusChanged = new CMSSlotMapStatusChanged();
        public CMSCarrierAccessStatusChanged _CarrierAccessStatusChanged = new CMSCarrierAccessStatusChanged();
        public CMSCarrierIDVerifyDisplay _CarrierIDVerifyDisplay = new CMSCarrierIDVerifyDisplay();
        public CMSRspBind _RspBind = new CMSRspBind();
        public CMSRspCancelBind _RspCancelBind = new CMSRspCancelBind();
        public CMSReqCancelCarrier _ReqCancelCarrier = new CMSReqCancelCarrier();
        public CMSReqCancelCarrierAtPort _ReqCancelCarrierAtPort = new CMSReqCancelCarrierAtPort();
        public CMSRspCarrierIn _RspCarrierIn = new CMSRspCarrierIn();
        public CMSRspProceedCarrier _RspProceedCarrier = new CMSRspProceedCarrier();
        public CMSRspChangeServiceStatus _RspChangeServiceStatus = new CMSRspChangeServiceStatus();
        public CMSRspCarrierOut _RspCarrierOut = new CMSRspCarrierOut();
        public CMSCarrierVerifySucceeded _CarrierVerifySucceeded = new CMSCarrierVerifySucceeded();
        public CMSCarrierVerifyFailed _CarrierVerifyFailed = new CMSCarrierVerifyFailed();
        public CMSRspChangeAccess _RspChangeAccess = new CMSRspChangeAccess();
        public CMSReqChangeAccess _ReqChangeAccess = new CMSReqChangeAccess();
        public CMSReqChangeServiceStatus _ReqChangeServiceStatus = new CMSReqChangeServiceStatus();
        public CMSAccessModeStateChanged _AccessModeStateChanged = new CMSAccessModeStateChanged();
        public CMSRspCarrierReCreate _RspCarrierReCreate = new CMSRspCarrierReCreate();
        public CMSReqCarrierTagReadData _ReqCarrierTagReadData = new CMSReqCarrierTagReadData();
        public CMSReqCarrierTagWriteData _ReqCarrierTagWriteData = new CMSReqCarrierTagWriteData();
        public CMSReqCarrierRelease _ReqCarrierRelease = new CMSReqCarrierRelease();
        public CMSReqCarrierIn _ReqCarrierIn = new CMSReqCarrierIn();
        public CMSSubstrateCountChanged _SubstrateCountChanged = new CMSSubstrateCountChanged();
        public CMSUsageChanged _UsageChanged = new CMSUsageChanged();
        public CMSReqCarrierOut _ReqCarrierOut = new CMSReqCarrierOut();
        public CMSCancelAllCarrierOut _CancelAllCarrierOut = new CMSCancelAllCarrierOut();
        public CMSServiceReceived _ServiceReceived = new CMSServiceReceived();
    }

    public class CMSReqCancelCarrierOut
    {
        public long MsgId = 0;
        public string CarrierID = string.Empty;
    }
    public class CMSCarrierReCreated
    {
        public string LocID = string.Empty;
        public string CarrierID = string.Empty;
    }
    public class CMSRspCancelCarrier
    {
        public string LocID = string.Empty;
        public string CarrierID = string.Empty;
        public long Result = 0;
    }
    public class CMSTransferStateChanged
    {
        public long LP1_State = 0;
        public long LP2_State = 0;
    }
    public class CMSCarrierDeleted
    {
        public string CarrierID = string.Empty;
    }
    public class CMSCarrierInStart
    {
        public string LocID = string.Empty;
        public string CarrierID = string.Empty;
    }
    public class CMSReservationStateChanged
    {
        public string LocID = string.Empty;
        public long State = 0;
    }
    public class CMSAssociationStateChanged
    {
        public string LocID = string.Empty;
        public long State = 0;
    }
    public class CMSCarrierIDStatusChanged
    {
        public string LocID = string.Empty;
        public long State = 0;
        public string CarrierID = string.Empty;
    }
    public class CMSSlotMapVerifyDisplay
    {
        public string LocID = string.Empty;
        public string CarrierID = string.Empty;
        public long Type = 0;
        public string SlotMap = string.Empty;
        public string RealMap = string.Empty;
        public long Result = 0;
    }
    public class CMSSlotMapStatusChanged
    {
        public string LocID = string.Empty;
        public long State = 0;
        public string CarrierID = string.Empty;
    }
    public class CMSCarrierAccessStatusChanged
    {
        public string LocID = string.Empty;
        public long State = 0;
        public string CarrierID = string.Empty;
    }
    public class CMSCarrierIDVerifyDisplay
    {
        public string LocID = string.Empty;
        public string CarrierID = string.Empty;
        public long Type = 0;
        public long Result = 0;
    }
    public class CMSRspBind
    {
        public string LocID = string.Empty;
        public string CarrierID = string.Empty;
        public long Result = 0;
    }
    public class CMSRspCancelBind
    {
        public string LocID = string.Empty;
        public string CarrierID = string.Empty;
        public long Result = 0;
    }
    public class CMSReqCancelCarrier
    {
        public long MsgId = 0;
        public string LocID = string.Empty;
        public string CarrierID = string.Empty;
    }
    public class CMSReqCancelCarrierAtPort
    {
        public long MsgId = 0;
        public string LocID = string.Empty;
    }
    public class CMSRspCarrierIn
    {
        public string LocID = string.Empty;
        public string CarrierID = string.Empty;
        public long Result = 0;
    }
    public class CMSRspProceedCarrier
    {
        public string LocID = string.Empty;
        public string CarrierID = string.Empty;
        public long Count = 0;
        public string[] pLotID = new string[100];
        public string[] pSubstrateID = new string[100];
        public string Usage = string.Empty;
        public long Result = 0;
    }
    public class CMSRspChangeServiceStatus
    {
        public string LocID = string.Empty;
        public long State = 0;
        public long Result = 0;
    }
    public class CMSRspCarrierOut
    {
        public string LocID = string.Empty;
        public string CarrierID = string.Empty;
        public long Result = 0;
    }
    public class CMSCarrierVerifySucceeded
    {
        public long VerifyType = 0;
        public string LocID = string.Empty;
        public string CarrierID = string.Empty;
        public string SlotMap = string.Empty;
        public long Count = 0;
        public string[] pLotID = new string[100];
        public string[] pSubstrateID = new string[100];
        public string Usage = string.Empty;
    }
    public class CMSCarrierVerifyFailed
    {
        public long VerifyType = 0;
        public string LocID = string.Empty;
        public string CarrierID = string.Empty;
        public long FailReason = 0;
    }
    public class CMSRspChangeAccess
    {
        public long Mode = 0;
        public string LocID = string.Empty;
        public long Result = 0;
    }
    public class CMSReqChangeAccess
    {
        public long MsgId = 0;
        public long Mode = 0;
        public long Count = 0;
        public string[] pLocID = new string[100];
    }
    public class CMSReqChangeServiceStatus
    {
        public long MsgId = 0;
        public string LocID = string.Empty;
        public long State = 0;
    }
    public class CMSAccessModeStateChanged
    {
        public string LocID = string.Empty;
        public long State = 0;
    }
    public class CMSRspCarrierReCreate
    {
        public string LocID = string.Empty;
        public string CarrierID = string.Empty;
        public long Result = 0;
    }
    public class CMSReqCarrierTagReadData
    {
        public long MsgId = 0;
        public string LocID = string.Empty;
        public string CarrierID = string.Empty;
        public string DataSeg = string.Empty;
        public long Length = 0;
    }
    public class CMSReqCarrierTagWriteData
    {
        public long MsgId = 0;
        public string LocID = string.Empty;
        public string CarrierID = string.Empty;
        public string DataSeg = string.Empty;
        public long Length = 0;
        public string Data = string.Empty;
    }
    public class CMSReqCarrierRelease
    {
        public long MsgId = 0;
        public string LocID = string.Empty;
        public string CarrierID = string.Empty;
    }
    public class CMSReqCarrierIn
    {
        public long MsgId = 0;
        public string LocID = string.Empty;
        public string CarrierID = string.Empty;
    }
    public class CMSSubstrateCountChanged
    {
        public string CarrierID = string.Empty;
        public long SubstCount = 0;
    }
    public class CMSUsageChanged
    {
        public string CarrierID = string.Empty;
        public string Usage = string.Empty;
    }
    public class CMSReqCarrierOut
    {
        public long MsgId = 0;
        public string LocID = string.Empty;
        public string CarrierID = string.Empty;
    }
    public class CMSCancelAllCarrierOut
    {
        public bool CarrierOut = false;
    }
    public class CMSServiceReceived
    {
        public long Service = 0;
        public string LocID = string.Empty;
        public string CarrierID = string.Empty;
        public string SlotMap = string.Empty;
        public long Count = 0;
        public string[] pLotID = new string[100];
        public string[] pSubstrateID = new string[100];
        public string Usage = string.Empty;
    }

    public class STS_Status
    {
        public STSReadingChanged _ReadingChanged = new STSReadingChanged();
        public STSSubstLocStateChanged _SubstLocStateChanged = new STSSubstLocStateChanged();
        public STSBatchLocStateChanged _BatchLocStateChanged = new STSBatchLocStateChanged();
        public STSTransportChanged _TransportChanged = new STSTransportChanged();
        public STSProcessingChanged _ProcessingChanged = new STSProcessingChanged();
        public STSReqCreateSubstrate _ReqCreateSubstrate = new STSReqCreateSubstrate();
        public STSRspCreateSubstrate _RspCreateSubstrate = new STSRspCreateSubstrate();
        public STSReqCancelSubstrate _ReqCancelSubstrate = new STSReqCancelSubstrate();
        public STSRspCancelSubstrate _RspCancelSubstrate = new STSRspCancelSubstrate();
        public STSReqUpdateSubstrate _ReqUpdateSubstrate = new STSReqUpdateSubstrate();
        public STSReqDeleteSubstrate _ReqDeleteSubstrate = new STSReqDeleteSubstrate();
        public STSRspDeleteSubstrate _RspDeleteSubstrate = new STSRspDeleteSubstrate();
        public STSSubstrateCreated _SubstrateCreated = new STSSubstrateCreated();
        public STSSubstrateDeleted _SubstrateDeleted = new STSSubstrateDeleted();
        public STSConfirmSucceeded _ConfirmSucceeded = new STSConfirmSucceeded();
        public STSConfirmFailed _ConfirmFailed = new STSConfirmFailed();
        public STSConfirmDisplay _ConfirmDisplay = new STSConfirmDisplay();
    }

    public class STSReadingChanged
    {
        public string SubstLocID = string.Empty;
        public string SubstrateID = string.Empty;
        public long State = 0;
    }
    public class STSSubstLocStateChanged
    {
        public string SubstLocID = string.Empty;
        public long State = 0;
    }
    public class STSBatchLocStateChanged
    {
        public string BatchLocID = string.Empty;
        public long State = 0;
    }
    public class STSTransportChanged
    {
        public string SubstLocID = string.Empty;
        public string SubstrateID = string.Empty;
        public long State = 0;
    }
    public class STSProcessingChanged
    {
        public string SubstLocID = string.Empty;
        public string SubstrateID = string.Empty;
        public long State = 0;
    }
    public class STSReqCreateSubstrate
    {
        public long MsgID = 0;
        public string SubstLocID = string.Empty;
        public string SubstrateID = string.Empty;
    }
    public class STSRspCreateSubstrate
    {
        public string SubstLocID = string.Empty;
        public string SubstrateID = string.Empty;
        public long Result = 0;
    }
    public class STSReqCancelSubstrate
    {
        public long MsgID = 0;
        public string SubstLocID = string.Empty;
        public string SubstrateID = string.Empty;
    }
    public class STSRspCancelSubstrate
    {
        public string SubstLocID = string.Empty;
        public string SubstrateID = string.Empty;
        public long Result = 0;
    }
    public class STSReqUpdateSubstrate
    {
        public long MsgID = 0;
        public string SubstLocID = string.Empty;
        public string SubstrateID = string.Empty;
        public long SubstType = 0;
        public long TransportState = 0;
        public long ProcessingState = 0;
    }
    public class STSReqDeleteSubstrate
    {
        public long MsgID = 0;
        public string SubstLocID = string.Empty;
        public string SubstrateID = string.Empty;
    }
    public class STSRspDeleteSubstrate
    {
        public string SubstLocID = string.Empty;
        public string SubstrateID = string.Empty;
        public long Result = 0;
    }
    public class STSSubstrateCreated
    {
        public string SubstLocID = string.Empty;
        public string SubstrateID = string.Empty;
        public long SubstType = 0;
        public long TransportState = 0;
        public long ProcessingState = 0;
    }
    public class STSSubstrateDeleted
    {
        public string SubstrateID = string.Empty;
    }
    public class STSConfirmSucceeded
    {
        public string SubstLocID = string.Empty;
        public string SubstrateID = string.Empty;
        public string ReadSubstID = string.Empty;
    }
    public class STSConfirmFailed
    {
        public string SubstLocID = string.Empty;
        public string SubstrateID = string.Empty;
    }
    public class STSConfirmDisplay
    {
        public string SubstLocID = string.Empty;
        public string SubstrateID = string.Empty;
        public string ReadSubstID = string.Empty;
    }

    public class FDCTraceSVID
    {
        public int dbTotalCount;

        public double WBS1_Peltier_Current_1;
        public double WBS1_Peltier_Current_2;
        public double WBS1_Peltier_Current_3;
        public double WBS1_Peltier_Current_4;
        public double WBS1_Peltier_Temperature_1;
        public double WBS1_Peltier_Temperature_2;
        public double WBS1_Peltier_Temperature_3;
        public double WBS1_Peltier_Temperature_4;
        public double MLC_Loadcell_Value;
        public double MLC_Pressure_Value;
        public double MLC_Temperature_Value;
        public double MLC_Humidity_Value;
        public double FFU_Fan1_RPM;
        public double FFU_Fan1_Pressure;
        public double FFU_Fan2_RPM;
        public double FFU_Fan2_Pressure;
        public double Main_PC_CPU_Temperature;
        public double Main_PC_Memory;
        public double Main_PC_C_Drive_Volume;
        public double Main_PC_D_Drive_Volume;
        public double MLC_Centering_X1_Motor_Position_Value;
        public double MLC_Centering_X2_Motor_Position_Value;
        public double MLC_Cap_OpenClose_Motor_Position_Value;
        public double WBS1_Average_Temperature;
        public double MLC_Average_Pressure_Value;
        public double MLC_Average_Temperature_Value;
        public double MLC_Average_Humidity_Value;

        //추가
        public double LpmFrontN2Left_Value;
        public double LpmRearN2Left_Value;
        public double LpmFrontN2Right_Value;
        public double LpmRearN2Right_Value;
        public double LpmN2PurgePressureLeft;
        public double LpmN2ExhaustPressureLeft;
        public double LpmN2PurgePressureRight;
        public double LpmN2ExhaustPressureRight;
        public double O2_Sensor;

        public int strTotalCount;
        public string Left_Foup_ID;
        public string Left_Foup_Lot_ID;
        public string Left_Foup_Recipe_Name;
        public string Right_Foup_ID;
        public string Right_Foup_Lot_ID;
        public string Right_Foup_Recipe_Name;
        public string Measurement_Wafer_ID;
        public string Robot_Arm_Up_Wafer_ID;
        public string Robot_Arm_Down_Wafer_ID;
        public string WBS1_Wafer_ID;
        public string MSC_Wafer_ID;
        public string WBS2_Wafer_ID;
        public string MLC_Wafer_ID;
        public string MES_MLC_LOT;
        public string MES_MLC_RECIPE;
        public string MES_MLC_SLOT;

        public int LpmLeftLoadingTime;
        public int LpmLeftUnLoadingTime;
        public int LpmRightLoadingTime;
        public int LpmRightUnLoadingTime;
        public int ArmLpmLeftGetTime;
        public int ArmLpmLeftPutTime;
        public int ArmLpmRightGetTime;
        public int ArmLpmRigntPutTime;
        public int ArmWbs1GetTime;
        public int ArmWbs1PutTime;
        public int ArmMscGetTime;
        public int ArmMscPutTime;
        public int ArmWbs2GetTime;
        public int ArmWbs2PutTime;
        public int ArmMlcGetTime;
        public int ArmMlcPutTime;
        public int Wbs1ProcessTime;
        public int Wbs2ProcessTime;
        public int MlcProcessTime;
        public int MlcCalibrationTime;
        public int MlcZeroSetTime;
        public int MlcGetBalanceTime;

        public int iTotalCount;
        public int DI_Reset_SW;
        public int DI_EMG_Left_SW;
        public int DI_EMG_Right_SW;
        public int DI_By_Pass_SW;
        public int DI_Light_Curtain_Sensing_On_1;
        public int DI_Light_Curtain_Sensing_On_2;
        public int DI_Door_Safety_On;
        public int DI_Smog_Sensor_On;
        public int DI_Panel_Inner_Temp_Alarm;
        public int DI_Main_Air_Alarm;
        public int DI_Main_Vacuum_Air_Alarm;
        public int DI_Main_N2_Alarm;
        public int DI_PIO1_Valid;
        public int DI_PIO1_CS0;
        public int DI_PIO1_CS1;
        public int DI_PIO1_Am_AVBL;
        public int DI_PIO1_TR_REQ;
        public int DI_PIO1_Busy;
        public int DI_PIO1_Compt;
        public int DI_PIO1_Cont;
        public int DI_PIO2_Valid;
        public int DI_PIO2_CS0;
        public int DI_PIO2_CS1;
        public int DI_PIO2_Am_AVBL;
        public int DI_PIO2_TR_REQ;
        public int DI_PIO2_Busy;
        public int DI_PIO2_Compt;
        public int DI_PIO2_Cont;
        public int DI_WBS1_Chamber_Wafer_Vacuum_OK;
        public int DI_MSC_Chamber_Wafer_In;
        public int DI_WBS1_Chamber_Wafer_In;
        public int DI_WBS2_Chamber_Wafer_Vacuum_OK;
        public int DI_WBS2_Chamber_Wafer_In;
        public int DI_Ionizer1_Run_Stop_State;
        public int DI_Ionizer1_Alarm;
        public int DI_Ionizer2_Run_Stop_State;
        public int DI_Ionizer2_Alarm;
        public int DI_LoadPort_Left_N2_Out;
        public int DI_LoadPort_Right_N2_Out;
        public int DI_CDA_Flow_Alarm;
        public int DI_Vacuum_Flow_Alarm;
        public int DI_N2_Flow_Alarm;
        public int DI_Door1_Open_SW;
        public int DI_Door2_Open_SW;
        public int DI_Door3_Open_SW;
        public int DI_MLC_Chamber_Wafer_In;
        public int DI_MLC_Chamber_Cap_Up;
        public int DI_MLC_Chamber_Cap_Down;
        public int DI_Peltier_1_Fan_Alarm;
        public int DI_Peltier_2_Fan_Alarm;
        public int DI_Peltier_3_Fan_Alarm;
        public int DI_Peltier_4_Fan_Alarm;
        public int DI_Peltier_5_Fan_Alarm;
        public int DI_Peltier_6_Fan_Alarm;
        public int DI_Peltier_7_Fan_Alarm;
        public int DI_Peltier_8_Fan_Alarm;
        public int DI_Peltier_9_Fan_Alarm;
        public int DI_Peltier_10_Fan_Alarm;
        public int DI_Peltier_11_Fan_Alarm;
        public int DI_Peltier_12_Fan_Alarm;
        public int DO_Main_N2_Sol_On;
        public int DO_Door_Lock_Open;
        public int DO_Chamber_Fan_On;
        public int DO_Reset_SW_Lamp;
        public int DO_Tower_Lamp_Red;
        public int DO_Tower_Lamp_Green;
        public int DO_Tower_Lamp_Blue;
        public int DO_Tower_Lamp_Yellow;
        public int DO_Tower_Lamp_Buzzer;
        public int DO_PIO1_Mode_Signal;
        public int DO_PIO1_Select_Signal;
        public int DO_PIO1_Go_Signal;
        public int DO_PIO2_Mode_Signal;
        public int DO_PIO2_Select_Signal;
        public int DO_PIO2_Go_Signal;
        public int DO_Peltier_1_MC_ON;
        public int DO_Peltier_2_MC_ON;
        public int DO_WBS1_Chamber_Wafer_Vacuum;
        public int DO_WBS2_Chamber_Wafer_Vacuum;
        public int DO_Ionizer_On_Off_Sol;
        public int DO_Ionizer_Power;
        public int DO_Ionizer1_Remote;
        public int DO_Ionizer2_Remote;
        public int DO_PIO1_L_REQ;
        public int DO_PIO1_U_REQ;
        public int DO_PIO1_VA;
        public int DO_PIO1_Ready;
        public int DO_PIO1_VS_0;
        public int DO_PIO1_VS_1;
        public int DO_PIO1_HO_Avaiable;
        public int DO_PIO1_ES;
        public int DO_PIO2_L_REQ;
        public int DO_PIO2_U_REQ;
        public int DO_PIO2_VA;
        public int DO_PIO2_Ready;
        public int DO_PIO2_VS_0;
        public int DO_PIO2_VS_1;
        public int DO_PIO2_HO_Avaiable;
        public int DO_PIO2_ES;

        public FDCTraceSVID()
        {
            dbTotalCount = 36;

            WBS1_Peltier_Current_1 = 0;
            WBS1_Peltier_Current_2 = 0;
            WBS1_Peltier_Current_3 = 0;
            WBS1_Peltier_Current_4 = 0;

            WBS1_Peltier_Temperature_1 = 0;
            WBS1_Peltier_Temperature_2 = 0;
            WBS1_Peltier_Temperature_3 = 0;
            WBS1_Peltier_Temperature_4 = 0;

            MLC_Loadcell_Value = 0;
            MLC_Pressure_Value = 0;
            MLC_Temperature_Value = 0;
            MLC_Humidity_Value = 0;

            FFU_Fan1_RPM = 0;
            FFU_Fan1_Pressure = 0;
            FFU_Fan2_RPM = 0;
            FFU_Fan2_Pressure = 0;

            Main_PC_CPU_Temperature = 0;
            Main_PC_Memory = 0;
            Main_PC_C_Drive_Volume = 0;
            Main_PC_D_Drive_Volume = 0;

            MLC_Centering_X1_Motor_Position_Value = 0;
            MLC_Centering_X2_Motor_Position_Value = 0;
            MLC_Cap_OpenClose_Motor_Position_Value = 0;

            WBS1_Average_Temperature = 0;
            MLC_Average_Pressure_Value = 0;
            MLC_Average_Temperature_Value = 0;
            MLC_Average_Humidity_Value = 0;

            //추가
            LpmFrontN2Left_Value = 0;
            LpmRearN2Left_Value = 0;
            LpmFrontN2Right_Value = 0;
            LpmRearN2Right_Value = 0;
            LpmN2PurgePressureLeft = 0;
            LpmN2ExhaustPressureLeft = 0;
            LpmN2PurgePressureRight = 0;
            LpmN2ExhaustPressureRight = 0;
            O2_Sensor = 0;

            strTotalCount = 16;

            Left_Foup_ID = string.Empty;
            Left_Foup_Lot_ID = string.Empty;
            Left_Foup_Recipe_Name = string.Empty;
            Right_Foup_ID = string.Empty;
            Right_Foup_Lot_ID = string.Empty;
            Right_Foup_Recipe_Name = string.Empty;
            Measurement_Wafer_ID = string.Empty;
            Robot_Arm_Up_Wafer_ID = string.Empty;
            Robot_Arm_Down_Wafer_ID = string.Empty;
            WBS1_Wafer_ID = string.Empty;
            MSC_Wafer_ID = string.Empty;
            WBS2_Wafer_ID = string.Empty;
            MLC_Wafer_ID = string.Empty;
            MES_MLC_LOT = string.Empty;
            MES_MLC_RECIPE = string.Empty;
            MES_MLC_SLOT = string.Empty;

            iTotalCount = 130;

            LpmLeftLoadingTime = 0;
            LpmLeftUnLoadingTime = 0;
            LpmRightLoadingTime = 0;
            LpmRightUnLoadingTime = 0;
            ArmLpmLeftGetTime = 0;
            ArmLpmLeftPutTime = 0;
            ArmLpmRightGetTime = 0;
            ArmLpmRigntPutTime = 0;
            ArmWbs1GetTime = 0;
            ArmWbs1PutTime = 0;
            ArmMscGetTime = 0;
            ArmMscPutTime = 0;
            ArmWbs2GetTime = 0;
            ArmWbs2PutTime = 0;
            ArmMlcGetTime = 0;
            ArmMlcPutTime = 0;
            Wbs1ProcessTime = 0;
            Wbs2ProcessTime = 0;
            MlcProcessTime = 0;
            MlcCalibrationTime = 0;
            MlcZeroSetTime = 0;
            MlcGetBalanceTime = 0;

            DI_Reset_SW = 0;
            DI_EMG_Left_SW = 0;
            DI_EMG_Right_SW = 0;
            DI_By_Pass_SW = 0;
            DI_Light_Curtain_Sensing_On_1 = 0;
            DI_Light_Curtain_Sensing_On_2 = 0;
            DI_Door_Safety_On = 0;
            DI_Smog_Sensor_On = 0;
            DI_Panel_Inner_Temp_Alarm = 0;
            DI_Main_Air_Alarm = 0;
            DI_Main_Vacuum_Air_Alarm = 0;
            DI_Main_N2_Alarm = 0;
            DI_PIO1_Valid = 0;
            DI_PIO1_CS0 = 0;
            DI_PIO1_CS1 = 0;
            DI_PIO1_Am_AVBL = 0;
            DI_PIO1_TR_REQ = 0;
            DI_PIO1_Busy = 0;
            DI_PIO1_Compt = 0;
            DI_PIO1_Cont = 0;
            DI_PIO2_Valid = 0;
            DI_PIO2_CS0 = 0;
            DI_PIO2_CS1 = 0;
            DI_PIO2_Am_AVBL = 0;
            DI_PIO2_TR_REQ = 0;
            DI_PIO2_Busy = 0;
            DI_PIO2_Compt = 0;
            DI_PIO2_Cont = 0;
            DI_WBS1_Chamber_Wafer_Vacuum_OK = 0;
            DI_MSC_Chamber_Wafer_In = 0;
            DI_WBS1_Chamber_Wafer_In = 0;
            DI_WBS2_Chamber_Wafer_Vacuum_OK = 0;
            DI_WBS2_Chamber_Wafer_In = 0;
            DI_Ionizer1_Run_Stop_State = 0;
            DI_Ionizer1_Alarm = 0;
            DI_Ionizer2_Run_Stop_State = 0;
            DI_Ionizer2_Alarm = 0;
            DI_LoadPort_Left_N2_Out = 0;
            DI_LoadPort_Right_N2_Out = 0;
            DI_CDA_Flow_Alarm = 0;
            DI_Vacuum_Flow_Alarm = 0;
            DI_N2_Flow_Alarm = 0;
            DI_Door1_Open_SW = 0;
            DI_Door2_Open_SW = 0;
            DI_Door3_Open_SW = 0;
            DI_MLC_Chamber_Wafer_In = 0;
            DI_MLC_Chamber_Cap_Up = 0;
            DI_MLC_Chamber_Cap_Down = 0;
            DI_Peltier_1_Fan_Alarm = 0;
            DI_Peltier_2_Fan_Alarm = 0;
            DI_Peltier_3_Fan_Alarm = 0;
            DI_Peltier_4_Fan_Alarm = 0;
            DI_Peltier_5_Fan_Alarm = 0;
            DI_Peltier_6_Fan_Alarm = 0;
            DI_Peltier_7_Fan_Alarm = 0;
            DI_Peltier_8_Fan_Alarm = 0;
            DI_Peltier_9_Fan_Alarm = 0;
            DI_Peltier_10_Fan_Alarm = 0;
            DI_Peltier_11_Fan_Alarm = 0;
            DI_Peltier_12_Fan_Alarm = 0;

            DO_Main_N2_Sol_On = 0;
            DO_Door_Lock_Open = 0;
            DO_Chamber_Fan_On = 0;
            DO_Reset_SW_Lamp = 0;
            DO_Tower_Lamp_Red = 0;
            DO_Tower_Lamp_Green = 0;
            DO_Tower_Lamp_Blue = 0;
            DO_Tower_Lamp_Yellow = 0;
            DO_Tower_Lamp_Buzzer = 0;
            DO_PIO1_Mode_Signal = 0;
            DO_PIO1_Select_Signal = 0;
            DO_PIO1_Go_Signal = 0;
            DO_PIO2_Mode_Signal = 0;
            DO_PIO2_Select_Signal = 0;
            DO_PIO2_Go_Signal = 0;
            DO_Peltier_1_MC_ON = 0;
            DO_Peltier_2_MC_ON = 0;
            DO_WBS1_Chamber_Wafer_Vacuum = 0;
            DO_WBS2_Chamber_Wafer_Vacuum = 0;
            DO_Ionizer_On_Off_Sol = 0;
            DO_Ionizer_Power = 0;
            DO_Ionizer1_Remote = 0;
            DO_Ionizer2_Remote = 0;
            DO_PIO1_L_REQ = 0;
            DO_PIO1_U_REQ = 0;
            DO_PIO1_VA = 0;
            DO_PIO1_Ready = 0;
            DO_PIO1_VS_0 = 0;
            DO_PIO1_VS_1 = 0;
            DO_PIO1_HO_Avaiable = 0;
            DO_PIO1_ES = 0;
            DO_PIO2_L_REQ = 0;
            DO_PIO2_U_REQ = 0;
            DO_PIO2_VA = 0;
            DO_PIO2_Ready = 0;
            DO_PIO2_VS_0 = 0;
            DO_PIO2_VS_1 = 0;
            DO_PIO2_HO_Avaiable = 0;
            DO_PIO2_ES = 0;
        }
    }

    public struct ECID_DATA
    {
        public int ECID_No;
        public string Value;
    }

    /*
     
    1. DVID 등록 
    2. CEID 등록 
    3. S6F11 이벤트 작성 
    4. PP 함수 확인 

    5. 시퀀스 메인 변경 PRun PStop PErr 추가 
    6. 메인 메모리 작성 
    7. 실린더 추가 
     */
}
