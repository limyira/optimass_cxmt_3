namespace uMass_ST.Libraries
{
    public enum DIO_BOARDS : int
    {
        Board_01 = 0,   //Input
        Board_02 = 1,   //Input
        Board_03 = 2,   //Output
    }

    public enum DIO_INPUT_B1_1 : int
    {
        DI_RESET_SW                     = 0x00,
        DI_EMG_LEFT_SW                  = 0x01,
        DI_EMG_RIGHT_SW                 = 0x02,
        //DI_SPARE                      = 0x03,
        //DI_SPARE                      = 0x04,
        DI_BY_PASS_SW                   = 0x05,
        DI_LIGHT_CURTAIN_SENSING_ON_1   = 0x06,
        DI_LIGHT_CURTAIN_SENSING_ON_2   = 0x07,
        DI_DOOR_SAFETY_ON               = 0x08,
        //DI_SPARE                      = 0x09,
        //DI_SPARE                      = 0x0A,
        DI_SMOG_SENSOR_ON               = 0x0B,
        DI_PANEL_INNER_TEMP_ALARM       = 0x0C,
        DI_MAIN_AIR_ALARM               = 0x0D,
        DI_MAIN_VACUUM_AIR_ALARM        = 0x0E,
        DI_MAIN_N2_ALARM                = 0x0F,
        MAX
    }

    public enum DIO_INPUT_B1_2 : int
    {
        DI_PIO1_VALID                   = 0x00,
        DI_PIO1_CS_0                    = 0x01,
        DI_PIO1_CS_1                    = 0x02,
        DI_PIO1_AM_AVBL                 = 0x03,
        DI_PIO1_TR_REQ                  = 0x04,
        DI_PIO1_BUSY                    = 0x05,
        DI_PIO1_COMPT                   = 0x06,
        DI_PIO1_CONT                    = 0x07,
        DI_PIO2_VALID                   = 0x08,
        DI_PIO2_CS_0                    = 0x09,
        DI_PIO2_CS_1                    = 0x0A,
        DI_PIO2_AM_AVBL                 = 0x0B,
        DI_PIO2_TR_REQ                  = 0x0C,
        DI_PIO2_BUSY                    = 0x0D,
        DI_PIO2_COMPT                   = 0x0E,
        DI_PIO2_CONT                    = 0x0F,
        MAX
    }

    public enum DIO_INPUT_B1_3 : int
    {
        DI_WBS1_CHAMBER_WAFER_VACUUM_OK = 0x00,
        //DI_SPARE                      = 0x01,
        DI_MSC_CHAMBER_WAFER_IN         = 0x02,
        DI_WBS1_CHAMBER_WAFER_IN_B      = 0x03,
        DI_WBS2_CHAMBER_WAFER_VACUUM_OK = 0x04,
        DI_WBS2_CHAMBER_WAFER_IN        = 0x05,
        //DI_SPARE                      = 0x06,
        //DI_SPARE                      = 0x07,
        //DI_SPARE                      = 0x08,
        //DI_SPARE                      = 0x09,
        //DI_SPARE                      = 0x0A,
        //DI_SPARE                      = 0x0B,
        DI_IONIZER1_RUN_STATE           = 0x0C,
        DI_IONIZER1_ALARM               = 0x0D,
        DI_IONIZER2_RUN_STATE           = 0x0E,
        DI_IONIZER2_ALARM               = 0x0F,
        MAX
    }

    public enum DIO_INPUT_B1_4 : int
    {
        DI_CDA_ALARM_FLOW               = 0x00,
        DI_VACUUM_ALARM_FLOW            = 0x01,
        DI_N2_ALARM_FLOW                = 0x02,
        DI_DOOR1_OPEN_SW                = 0x03,
        DI_DOOR2_OPEN_SW                = 0x04,
        DI_DOOR3_OPEN_SW                = 0x05,
        //DI_SPARE                      = 0x06,
        //DI_SPARE                      = 0x07,
        //DI_SPARE                      = 0x08,
        DI_MLC_CHAMBER_WAFER_IN         = 0x09,
        DI_MLC_CHAMBER_CAP_UP           = 0x0A,
        DI_MLC_CHAMBER_CAP_DOWN         = 0x0B,
        //DI_SPARE                      = 0x0C,
        //DI_SPARE                      = 0x0D,
        LOAD_PORT_LEFT_N2_OUT           = 0x0E,
        LOAD_PORT_RIGHT_N2_OUT          = 0x0F,
        MAX
    }
    
    public enum DIO_INPUT_B2_1 : int
    {
        DI_PELTIER1_FAN_ALARM           = 0x00,
        DI_PELTIER2_FAN_ALARM           = 0x01,
        DI_PELTIER3_FAN_ALARM           = 0x02,
        DI_PELTIER4_FAN_ALARM           = 0x03,
        DI_PELTIER5_FAN_ALARM           = 0x04,
        DI_PELTIER6_FAN_ALARM           = 0x05,
        DI_PELTIER7_FAN_ALARM           = 0x06,
        DI_PELTIER8_FAN_ALARM           = 0x07,
        DI_PELTIER9_FAN_ALARM           = 0x08,
        DI_PELTIER10_FAN_ALARM          = 0x09,
        DI_PELTIER11_FAN_ALARM          = 0x0A,
        DI_PELTIER12_FAN_ALARM          = 0x0B,
        //DI_SPARE                      = 0x0C,
        //DI_SPARE                      = 0x0D,
        //DI_SPARE                      = 0x0E,
        DI_SPARE                        = 0x0F,
        MAX
    }

    public enum DIO_OUTPUT_B1_1 : int
    {
        DO_MAIN_AIR_SOL_ON              = 0x00,
        DO_MAIN_VACUUM_SOL_ON           = 0x01,
        DO_MAIN_N2_SOL_ON               = 0x02,
        //DO_SPARE                      = 0x03,
        DO_DOOR_LOCK_OPEN               = 0x04,
        DO_CHAMBER_FAN_ON               = 0x05,
        //DO_SPARE                      = 0x06,
        //DO_SPARE                      = 0x07,
        //DO_SPARE                      = 0x08,
        DO_RESET_SW_LAMP                = 0x09,
        DO_TOWER_LAMP_RED               = 0x0A,
        DO_TOWER_LAMP_YELLOW            = 0x0B,
        DO_TOWER_LAMP_GREEN             = 0x0C,
        DO_TOWER_LAMP_BLUE              = 0x0D,
        DO_TOWER_LAMP_BUZZER            = 0x0E,
        DO_SPARE                        = 0x0F,
        MAX
    }

    public enum DIO_OUTPUT_B1_2 : int
    {
        DO_PIO1_MODE_SIGNAL             = 0x00,
        DO_PIO1_SELECT_SIGNAL           = 0x01,
        DO_PIO1_GO_SIGNAL               = 0x02,
        DO_PIO2_MODE_SIGNAL             = 0x03,
        DO_PIO2_SELECT_SIGNAL           = 0x04,
        DO_PIO2_GO_SIGNAL               = 0x05,
        DO_PELTIER_1_MC_ON              = 0x06,
        DO_PELTIER_2_MC_ON              = 0x07,
        //DO_SPARE                      = 0x08,
        //DO_SPARE                      = 0x09,
        //DO_SPARE                      = 0x0A,
        //DO_SPARE                      = 0x0B,
        //DO_SPARE                      = 0x0C,
        //DO_SPARE                      = 0x0D,
        //DO_SPARE                      = 0x0E,
        DO_SPARE = 0x0F,
        MAX
    }

    public enum DIO_OUTPUT_B1_3 : int
    {
        //DI_SPARE                      = 0x00,
        DO_WBS1_CHAMBER_WAFER_VACUUM    = 0x01,
        DO_WBS2_CHAMBER_WAFER_VACUUM    = 0x02,
        //DI_SPARE                      = 0x03,
        //DI_SPARE                      = 0x04,
        //DI_SPARE                      = 0x05,
        DO_IONIZER_SOL_ON               = 0x06,
        //DI_SPARE                      = 0x07,
        //DI_SPARE                      = 0x08,
        //DO_SPARE                      = 0x09,
        //DI_SPARE                      = 0x0A,
        //DO_SPARE                      = 0x0B,
        //DO_SPARE                      = 0x0C,
        DO_IONIZER_POWER = 0x0D,
        DO_IONIZER1_REMOTE              = 0x0E,
        DO_IONIZER2_REMOTE              = 0x0F,
        MAX
    }

    public enum DIO_OUTPUT_B1_4 : int
    {
        DO_PIO1_L_REQ                   = 0x00,
        DO_PIO1_U_REQ                   = 0x01,
        DO_PIO1_VA                      = 0x02,
        DO_PIO1_READY                   = 0x03,
        DO_PIO1_VS_0                    = 0x04,
        DO_PIO1_VS_1                    = 0x05,
        DO_PIO1_HO_AVAIABLE             = 0x06,
        DO_PIO1_ES                      = 0x07,
        DO_PIO2_L_REQ                   = 0x08,
        DO_PIO2_U_REQ                   = 0x09,
        DO_PIO2_VA                      = 0x0A,
        DO_PIO2_READY                   = 0x0B,
        DO_PIO2_VS_0                    = 0x0C,
        DO_PIO2_VS_1                    = 0x0D,
        DO_PIO2_HO_AVAIABLE             = 0x0E,
        DO_PIO2_ES                      = 0x0F,
        MAX
    }

    public class DioDefines
    {
        #region <Defines>
        private static int _inputMax = 64;
        private static int _outputMax = 64;

        public static int MID_INPUT = 0;
        public static int MID_OUTPUT = 1;
        #endregion </Defines>

        #region <Properties>
        /// <summary>
        /// Input list array
        /// </summary>
        internal static string[] InputsNames = null;
        /// <summary>
        /// Output bit list array
        /// </summary>
        internal static string[] OutputsNames = null;
        #endregion </Properties>

        internal static void DefineIOsMap()
        {
            //set input max
            _inputMax = (int)DIO_INPUT_B1_1.MAX + (int)DIO_INPUT_B1_2.MAX + (int)DIO_INPUT_B1_3.MAX + (int)DIO_INPUT_B1_4.MAX +
                        (int)DIO_INPUT_B2_1.MAX;
            //set output max
            _outputMax = (int)DIO_OUTPUT_B1_1.MAX + (int)DIO_OUTPUT_B1_2.MAX + (int)DIO_OUTPUT_B1_3.MAX + (int)DIO_OUTPUT_B1_4.MAX;

            //check array null
            if (InputsNames != null)
                InputsNames = null;

            // Create IO value
            InputsNames = new string[_inputMax];
            for (int i = 0; i < InputsNames.Length; i++)
            {
                int index = i / (int)DIO_INPUT_B1_1.MAX;

                switch(index)
                {
                    case 0:
                        InputsNames[i] = GetPortName((DIO_INPUT_B1_1)i);
                        break;
                    case 1:
                        InputsNames[i] = GetPortName((DIO_INPUT_B1_2)i);
                        break;
                    case 2:
                        InputsNames[i] = GetPortName((DIO_INPUT_B1_2)i);
                        break;
                    case 3:
                        InputsNames[i] = GetPortName((DIO_INPUT_B1_2)i);
                        break;
                    case 4:
                        InputsNames[i] = GetPortName((DIO_INPUT_B2_1)i);
                        break;
                }
            }

            OutputsNames = new string[_outputMax];
            for (int i = 0; i < OutputsNames.Length; i++)
            {
                int index = i / (int)DIO_OUTPUT_B1_1.MAX;

                switch (index)
                {
                    case 0:
                        OutputsNames[i] = GetPortName((DIO_OUTPUT_B1_1)i);
                        break;
                    case 1:
                        OutputsNames[i] = GetPortName((DIO_OUTPUT_B1_2)i);
                        break;
                    case 2:
                        OutputsNames[i] = GetPortName((DIO_OUTPUT_B1_3)i);
                        break;
                    case 3:
                        OutputsNames[i] = GetPortName((DIO_OUTPUT_B1_4)i);
                        break;
                }
            }
        }

        internal static string GetPortName(DIO_INPUT_B1_1 inputID)
        {
            string retVal = string.Empty;

            switch (inputID)
            {
                case DIO_INPUT_B1_1.DI_RESET_SW:
                    retVal = "RESET SW";
                    break;
                case DIO_INPUT_B1_1.DI_EMG_LEFT_SW:
                    retVal = "EMG LEFT SW";
                    break;
                case DIO_INPUT_B1_1.DI_EMG_RIGHT_SW:
                    retVal = "EMG RIGHT SW";
                    break;
                case DIO_INPUT_B1_1.DI_BY_PASS_SW:
                    retVal = "BY PASS SW";
                    break;
                case DIO_INPUT_B1_1.DI_LIGHT_CURTAIN_SENSING_ON_1:
                    retVal = "LIGHT CURTAIN SENSING 1 ON";
                    break;
                case DIO_INPUT_B1_1.DI_LIGHT_CURTAIN_SENSING_ON_2:
                    retVal = "LIGHT CURTAIN SENSING 2 ON";
                    break;
                case DIO_INPUT_B1_1.DI_DOOR_SAFETY_ON:
                    retVal = "DOOR SAFETY ON";
                    break;                
                case DIO_INPUT_B1_1.DI_SMOG_SENSOR_ON:
                    retVal = "SMOG SENSOR ON";
                    break;
                case DIO_INPUT_B1_1.DI_PANEL_INNER_TEMP_ALARM:
                    retVal = "PANEL INNER TEMP ALARM";
                    break;
                case DIO_INPUT_B1_1.DI_MAIN_AIR_ALARM:
                    retVal = "MAIN AIR ALARM";
                    break;
                case DIO_INPUT_B1_1.DI_MAIN_VACUUM_AIR_ALARM:
                    retVal = "MAIN VACUUM AIR ALARM";
                    break;
                case DIO_INPUT_B1_1.DI_MAIN_N2_ALARM:
                    retVal = "MAIN N2 ALARM";
                    break;
                default:
                    retVal = "SPARE";
                    break;
            }

            return retVal;
        }

        internal static string GetPortName(DIO_INPUT_B1_2 inputID)
        {
            string retVal = string.Empty;

            switch (inputID)
            {
                case DIO_INPUT_B1_2.DI_PIO1_VALID:
                    retVal = "PIO1 VALID";
                    break;
                case DIO_INPUT_B1_2.DI_PIO1_CS_0:
                    retVal = "PIO1 CS 0";
                    break;
                case DIO_INPUT_B1_2.DI_PIO1_CS_1:
                    retVal = "PIO1 CS 1";
                    break;
                case DIO_INPUT_B1_2.DI_PIO1_AM_AVBL:
                    retVal = "PIO1 AM AVBL";
                    break;
                case DIO_INPUT_B1_2.DI_PIO1_TR_REQ:
                    retVal = "PIO1 TR REQ";
                    break;
                case DIO_INPUT_B1_2.DI_PIO1_BUSY:
                    retVal = "PIO1 BUSY";
                    break;
                case DIO_INPUT_B1_2.DI_PIO1_COMPT:
                    retVal = "PIO1 COMPT";
                    break;
                case DIO_INPUT_B1_2.DI_PIO1_CONT:
                    retVal = "PIO1 CONT";
                    break;
                case DIO_INPUT_B1_2.DI_PIO2_VALID:
                    retVal = "PIO2 VALID";
                    break;
                case DIO_INPUT_B1_2.DI_PIO2_CS_0:
                    retVal = "PIO2 CS 0";
                    break;
                case DIO_INPUT_B1_2.DI_PIO2_CS_1:
                    retVal = "PIO2 CS 1";
                    break;
                case DIO_INPUT_B1_2.DI_PIO2_AM_AVBL:
                    retVal = "PIO2 AM AVBL";
                    break;
                case DIO_INPUT_B1_2.DI_PIO2_TR_REQ:
                    retVal = "PIO2 TR REQ";
                    break;
                case DIO_INPUT_B1_2.DI_PIO2_BUSY:
                    retVal = "PIO2 BUSY";
                    break;
                case DIO_INPUT_B1_2.DI_PIO2_COMPT:
                    retVal = "PIO2 COMPT";
                    break;
                case DIO_INPUT_B1_2.DI_PIO2_CONT:
                    retVal = "PIO2 CONT";
                    break;
                default:
                    retVal = "SPARE";
                    break;
            }

            return retVal;
        }

        internal static string GetPortName(DIO_INPUT_B1_3 inputID)
        {
            string retVal = string.Empty;

            switch (inputID)
            {
                case DIO_INPUT_B1_3.DI_WBS1_CHAMBER_WAFER_VACUUM_OK:
                    retVal = "WBS1 CHAMBER WAFER VACUUM OK";
                    break;
                case DIO_INPUT_B1_3.DI_MSC_CHAMBER_WAFER_IN:
                    retVal = "MSC CHAMBER WAFER IN";
                    break;
                case DIO_INPUT_B1_3.DI_WBS1_CHAMBER_WAFER_IN_B:
                    retVal = "WBS1 CHAMBER WAFER IN";
                    break;
                case DIO_INPUT_B1_3.DI_WBS2_CHAMBER_WAFER_VACUUM_OK:
                    retVal = "WBS2 CHAMBER WAFER VACUUM OK";
                    break;
                case DIO_INPUT_B1_3.DI_WBS2_CHAMBER_WAFER_IN:
                    retVal = "WBS2 CHAMBER WAFER IN";
                    break;
                case DIO_INPUT_B1_3.DI_IONIZER1_RUN_STATE:
                    retVal = "IONIZER1 RUN STATE";
                    break;
                case DIO_INPUT_B1_3.DI_IONIZER1_ALARM:
                    retVal = "IONIZER1 HIGHT VOLTAGE ABNOMAL";
                    break;
                case DIO_INPUT_B1_3.DI_IONIZER2_RUN_STATE:
                    retVal = "IONIZER2 RUN STATE";
                    break;
                case DIO_INPUT_B1_3.DI_IONIZER2_ALARM:
                    retVal = "IONIZER2 HIGHT VOLTAGE ABNOMAL";
                    break;
                default:
                    retVal = "SPARE";
                    break;
            }

            return retVal;
        }

        internal static string GetPortName(DIO_INPUT_B1_4 inputID)
        {
            string retVal = string.Empty;

            switch (inputID)
            {
                case DIO_INPUT_B1_4.DI_CDA_ALARM_FLOW:
                    retVal = "CDA FLOW ALARM";
                    break;
                case DIO_INPUT_B1_4.DI_VACUUM_ALARM_FLOW:
                    retVal = "VACUUM FLOW ALARM";
                    break;
                case DIO_INPUT_B1_4.DI_N2_ALARM_FLOW:
                    retVal = "N2 FLOW ALARM";
                    break;
                case DIO_INPUT_B1_4.DI_DOOR1_OPEN_SW:
                    retVal = "DOOR 1 OPEN S/W";
                    break;
                case DIO_INPUT_B1_4.DI_DOOR2_OPEN_SW:
                    retVal = "DOOR 2 OPEN S/W";
                    break;
                case DIO_INPUT_B1_4.DI_DOOR3_OPEN_SW:
                    retVal = "DOOR 3 OPEN S/W";
                    break;
                case DIO_INPUT_B1_4.DI_MLC_CHAMBER_WAFER_IN:
                    retVal = "MLC CHAMBER WAFER IN";
                    break;
                case DIO_INPUT_B1_4.DI_MLC_CHAMBER_CAP_UP:
                    retVal = "MLC CHAMBER CAP UP";
                    break;
                case DIO_INPUT_B1_4.LOAD_PORT_LEFT_N2_OUT:
                    retVal = "LOAD PORT LEFT N2 OUT";
                    break;
                case DIO_INPUT_B1_4.LOAD_PORT_RIGHT_N2_OUT:
                    retVal = "LOAD PORT RIGHT N2 OUT";
                    break;
                default:
                    retVal = "SPARE";
                    break;
            }

            return retVal;
        }

        internal static string GetPortName(DIO_INPUT_B2_1 inputID)
        {
            string retVal = string.Empty;

            switch (inputID)
            {
                case DIO_INPUT_B2_1.DI_PELTIER1_FAN_ALARM:
                    retVal = "PELTIER 1 FAN ALARM";
                    break;
                case DIO_INPUT_B2_1.DI_PELTIER2_FAN_ALARM:
                    retVal = "PELTIER 2 FAN ALARM";
                    break;
                case DIO_INPUT_B2_1.DI_PELTIER3_FAN_ALARM:
                    retVal = "PELTIER 3 FAN ALARM";
                    break;
                case DIO_INPUT_B2_1.DI_PELTIER4_FAN_ALARM:
                    retVal = "PELTIER 4 FAN ALARM";
                    break;
                case DIO_INPUT_B2_1.DI_PELTIER5_FAN_ALARM:
                    retVal = "PELTIER 5 FAN ALARM";
                    break;
                case DIO_INPUT_B2_1.DI_PELTIER6_FAN_ALARM:
                    retVal = "PELTIER 6 FAN ALARM";
                    break;
                case DIO_INPUT_B2_1.DI_PELTIER7_FAN_ALARM:
                    retVal = "PELTIER 7 FAN ALARM";
                    break;
                case DIO_INPUT_B2_1.DI_PELTIER8_FAN_ALARM:
                    retVal = "PELTIER 8 FAN ALARM";
                    break;
                case DIO_INPUT_B2_1.DI_PELTIER9_FAN_ALARM:
                    retVal = "PELTIER 9 FAN ALARM";
                    break;
                case DIO_INPUT_B2_1.DI_PELTIER10_FAN_ALARM:
                    retVal = "PELTIER 10 FAN ALARM";
                    break;
                case DIO_INPUT_B2_1.DI_PELTIER11_FAN_ALARM:
                    retVal = "PELTIER 11 FAN ALARM";
                    break;
                case DIO_INPUT_B2_1.DI_PELTIER12_FAN_ALARM:
                    retVal = "PELTIER 12 FAN ALARM";
                    break;
                default:
                    retVal = "SPARE";
                    break;
            }

            return retVal;
        }
        /// <summary>
        /// Get port name function
        /// </summary>
        /// <param name="outputID">Bit offset</param>
        /// <returns></returns>
        internal static string GetPortName(DIO_OUTPUT_B1_1 outputID)
        {
            string retVal = string.Empty;

            switch (outputID)
            {
                case DIO_OUTPUT_B1_1.DO_MAIN_AIR_SOL_ON:
                    retVal = "MAIN AIR SOL ON";
                    break;
                case DIO_OUTPUT_B1_1.DO_MAIN_VACUUM_SOL_ON:
                    retVal = "MAIN VACUUM SOL ON";
                    break;
                case DIO_OUTPUT_B1_1.DO_MAIN_N2_SOL_ON:
                    retVal = "MAIN N2 SOL ON";
                    break;
                case DIO_OUTPUT_B1_1.DO_DOOR_LOCK_OPEN:
                    retVal = "DOOR LOCK OPEN";
                    break;
                case DIO_OUTPUT_B1_1.DO_CHAMBER_FAN_ON:
                    retVal = "CHAMBER FAN ON";
                    break;
                case DIO_OUTPUT_B1_1.DO_RESET_SW_LAMP:
                    retVal = "RESET SW LAMP";
                    break;
                case DIO_OUTPUT_B1_1.DO_TOWER_LAMP_RED:
                    retVal = "TOWER LAMP RED";
                    break;
                case DIO_OUTPUT_B1_1.DO_TOWER_LAMP_YELLOW:
                    retVal = "TOWER LAMP YELLOW";
                    break;
                case DIO_OUTPUT_B1_1.DO_TOWER_LAMP_GREEN:
                    retVal = "TOWER LAMP GREEN";
                    break;
                case DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BLUE:
                    retVal = "TOWER LAMP BLUE";
                    break;
                case DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BUZZER:
                    retVal = "TOWER LAMP BUZZER";
                    break;
                default:
                    retVal = "SPARE";
                    break;
            }

            return retVal;
        }

        internal static string GetPortName(DIO_OUTPUT_B1_2 outputID)
        {
            string retVal = string.Empty;

            switch (outputID)
            {
                case DIO_OUTPUT_B1_2.DO_PIO1_MODE_SIGNAL:
                    retVal = "PIO1 MODE SIGNAL";
                    break;
                case DIO_OUTPUT_B1_2.DO_PIO1_SELECT_SIGNAL:
                    retVal = "PIO1 SELECT SIGNAL";
                    break;
                case DIO_OUTPUT_B1_2.DO_PIO1_GO_SIGNAL:
                    retVal = "PIO1 GO SIGNAL";
                    break;
                case DIO_OUTPUT_B1_2.DO_PIO2_MODE_SIGNAL:
                    retVal = "PIO2 MODE SIGNAL";
                    break;
                case DIO_OUTPUT_B1_2.DO_PIO2_SELECT_SIGNAL:
                    retVal = "PIO2 SELECT SIGNAL";
                    break;
                case DIO_OUTPUT_B1_2.DO_PIO2_GO_SIGNAL:
                    retVal = "PIO2 GO SIGNAL";
                    break;
                case DIO_OUTPUT_B1_2.DO_PELTIER_1_MC_ON:
                    retVal = "PELTIER 1 MC ON";
                    break;
                case DIO_OUTPUT_B1_2.DO_PELTIER_2_MC_ON:
                    retVal = "PELTIER 2 MC ON";
                    break;
                default:
                    retVal = "SPARE";
                    break;
            }

            return retVal;
        }

        internal static string GetPortName(DIO_OUTPUT_B1_3 outputID)
        {
            string retVal = string.Empty;

            switch (outputID)
            {
                case DIO_OUTPUT_B1_3.DO_WBS1_CHAMBER_WAFER_VACUUM:
                    retVal = "WBS1 CHAMBER WAFER VACUUM";
                    break;
                case DIO_OUTPUT_B1_3.DO_WBS2_CHAMBER_WAFER_VACUUM:
                    retVal = "WBS2 CHAMBER WAFER VACUUM";
                    break;
                case DIO_OUTPUT_B1_3.DO_IONIZER_SOL_ON:
                    retVal = "IONIZER SOL ON";
                    break;
                case DIO_OUTPUT_B1_3.DO_IONIZER_POWER:
                    retVal = "IONIZER POWER";
                    break;
                case DIO_OUTPUT_B1_3.DO_IONIZER1_REMOTE:
                    retVal = "IONIZER1 REMOTE";
                    break;
                case DIO_OUTPUT_B1_3.DO_IONIZER2_REMOTE:
                    retVal = "IONIZER2 REMOTE";
                    break;
                default:
                    retVal = "SPARE";
                    break;
            }

            return retVal;
        }

        internal static string GetPortName(DIO_OUTPUT_B1_4 outputID)
        {
            string retVal = string.Empty;

            switch (outputID)
            {
                case DIO_OUTPUT_B1_4.DO_PIO1_L_REQ:
                    retVal = "PIO1 L REQ";
                    break;
                case DIO_OUTPUT_B1_4.DO_PIO1_U_REQ:
                    retVal = "PIO1 U REQ";
                    break;
                case DIO_OUTPUT_B1_4.DO_PIO1_VA:
                    retVal = "PIO1 VA";
                    break;
                case DIO_OUTPUT_B1_4.DO_PIO1_READY:
                    retVal = "PIO1 READY";
                    break;
                case DIO_OUTPUT_B1_4.DO_PIO1_VS_0:
                    retVal = "PIO1 VS 0";
                    break;
                case DIO_OUTPUT_B1_4.DO_PIO1_VS_1:
                    retVal = "PIO1 VS 1";
                    break;
                case DIO_OUTPUT_B1_4.DO_PIO1_HO_AVAIABLE:
                    retVal = "PIO1 HO AVAIABLE";
                    break;
                case DIO_OUTPUT_B1_4.DO_PIO1_ES:
                    retVal = "PIO1 ES";
                    break;
                case DIO_OUTPUT_B1_4.DO_PIO2_L_REQ:
                    retVal = "PIO2 L REQ";
                    break;
                case DIO_OUTPUT_B1_4.DO_PIO2_U_REQ:
                    retVal = "PIO2 U REQ";
                    break;
                case DIO_OUTPUT_B1_4.DO_PIO2_VA:
                    retVal = "PIO2 VA";
                    break;
                case DIO_OUTPUT_B1_4.DO_PIO2_READY:
                    retVal = "PIO2 READY";
                    break;
                case DIO_OUTPUT_B1_4.DO_PIO2_VS_0:
                    retVal = "PIO2 VS 0";
                    break;
                case DIO_OUTPUT_B1_4.DO_PIO2_VS_1:
                    retVal = "PIO2 VS 1";
                    break;
                case DIO_OUTPUT_B1_4.DO_PIO2_HO_AVAIABLE:
                    retVal = "PIO2 HO AVAIABLE";
                    break;
                case DIO_OUTPUT_B1_4.DO_PIO2_ES:
                    retVal = "PIO2 ES";
                    break;
                default:
                    retVal = "SPARE";
                    break;
            }

            return retVal;
        }

        /// <summary>
        /// Input port count
        /// </summary>
        /// <returns></returns>
        internal static int GetInputCnt()
        {
            return _inputMax;
        }

        /// <summary>
        /// Output port count
        /// </summary>
        /// <returns></returns>
        internal static int GetOutputCnt()
        {
            return _outputMax;
        }
    }
}