using System;

namespace uMass_ST.Libraries.YaskawaRobot
{
    /// <summary>
    /// RobotArm command define class
    /// </summary>
    internal static class RobotArmCom
    {
        #region <Default Commands>
        /// <summary>
        /// Start mark
        /// </summary>
        public static string START = "$";
        /// <summary>
        /// Delimiter mark
        /// </summary>
        public static char DELIMITER = Convert.ToChar(0x2C);
        /// <summary>
        /// Unit number
        /// </summary>
        public static string UNO = "1";
        /// <summary>
        /// Carridge return
        /// </summary>
        public static char CR = Convert.ToChar(0x0d);
        /// <summary>
        /// Response Check
        /// </summary>
        public static string RESPONSE = "$";
        /// <summary>
        /// End Of Execution Check
        /// </summary>
        public static string END_OF_EXECUTION = "!";
        #endregion </Default Commands>

        #region <Commands>
        /// Action Commands
        /// <summary>
        /// Initializes specified unit
        /// </summary>
        public static string INIT = "INIT";
        /// <summary>
        /// Performs wafer transfer operation (Get operations/Put operations/Exchange operations)
        /// </summary>
        public static string MTRS = "MTRS";
        /// <summary>
        /// Moves to the specified transfer point
        /// </summary>
        public static string MPNT = "MPNT";
        /// <summary>
        /// Continued wafer transfer operation + Transfer operation
        /// </summary>
        public static string MCTR = "MCTR";
        /// <summary>
        /// Moves to the specified position (registered position/ready position)
        /// </summary>
        public static string MTCH = "MTCH";
        /// <summary>
        /// Moves the specified axis to a specified coordinate position
        /// </summary>
        public static string MABS = "MABS";
        /// <summary>
        /// Moves the specified axis to the specified relative position
        /// </summary>
        public static string MREL = "MREL";
        /// <summary>
        /// Performs the wafer mapping
        /// </summary>
        public static string MMAP = "MMAP";
        /// <summary>
        /// Performs the mapping calibration
        /// </summary>
        public static string MMCA = "MMCA";
        /// <summary>
        /// Aligns the wafer on the pre-aligner
        /// </summary>
        public static string MALN = "MALN";
        /// <summary>
        /// Performs alignment calibration operation
        /// </summary>
        public static string MACA = "MACA";
        /// <summary>
        /// Performs Auto Teaching operation
        /// </summary>
        public static string MATC = "MATC";
        /// <summary>
        /// Performs the end effector alignment operation
        /// </summary>
        public static string MHAL = "MHAL";

        /// Control Commands
        /// <summary>
        /// Applies deceleration/emergency stop to stop the motion
        /// </summary>
        public static string CSTP = "CSTP";
        /// <summary>
        /// Restarts the motion interrupted by deceleration stop
        /// </summary>
        public static string CRSM = "CRSM";
        /// <summary>
        /// Turns ON/OFF the servo power
        /// </summary>
        public static string CSRV = "CSRV";
        /// <summary>
        /// Clears the current error or error history
        /// </summary>
        public static string CCLR = "CCLR";
        /// <summary>
        /// Performs solenoid operation
        /// </summary>
        public static string CSOL = "CSOL";

        /// Setting Commands
        /// <summary>
        /// Sets the motion speed
        /// </summary>
        public static string SSPD = "SSPD";
        /// <summary>
        /// Selects the transfer speed level
        /// </summary>
        public static string SSLV = "SSLV";
        /// <summary>
        /// Registers the current position as the specified transfer station
        /// </summary>
        public static string SPOS = "SPOS";
        /// <summary>
        /// Registers the specified coordinate position as the specified transfer station
        /// </summary>
        public static string SABS = "SABS";
        /// <summary>
        /// Modifies the specified transfer station's registered position by the adjustment offset
        /// </summary>
        public static string SAPS = "SAPS";
        /// <summary>
        /// Deletes the specified transfer station's registered position
        /// </summary>
        public static string SPDL = "SPDL";
        /// <summary>
        /// Registers the position data in the volatile memory to the non-volatile memory
        /// </summary>
        public static string SPSV = "SPSV";
        /// <summary>
        /// Reads the position data in the non-volatile memory into the volatile memory
        /// </summary>
        public static string SPLD = "SPLD";
        /// <summary>
        /// Sets the station's information parameters
        /// </summary>
        public static string SSTR = "SSTR";
        /// <summary>
        /// Changes the parameter values
        /// </summary>
        public static string SPRM = "SPRM";
        /// <summary>
        /// Enables or disables the interlock monitoring function
        /// </summary>
        public static string SMSK = "SMSK";
        /// <summary>
        /// Registers the current position as the manipulator coordinate's reference position
        /// </summary>
        public static string SSTD = "SSTD";
        /// <summary>
        /// Set various transport modes
        /// </summary>
        public static string STRM = "STRM";

        /// Reference Commands
        /// <summary>
        /// References the motion speed
        /// </summary>
        public static string RSPD = "RSPD";
        /// <summary>
        /// References the current transfer speed level
        /// </summary>
        public static string RSLV = "RSLV";
        /// <summary>
        /// References the current position
        /// </summary>
        public static string RPOS = "RPOS";
        /// <summary>
        /// References the registered position
        /// </summary>
        public static string RSTP = "RSTP";
        /// <summary>
        /// References the station information
        /// </summary>
        public static string RSTR = "RSTR";
        /// <summary>
        /// References the parameter value
        /// </summary>
        public static string RPRM = "RPRM";
        /// <summary>
        /// References the unit's statuses
        /// </summary>
        public static string RSTS = "RSTS";
        /// <summary>
        /// References the error history
        /// </summary>
        public static string RERR = "RERR";
        /// <summary>
        /// References the current interlock monitor settings
        /// </summary>
        public static string RMSK = "RMSK";
        /// <summary>
        /// References the software version
        /// </summary>
        public static string RVER = "RVER";
        /// <summary>
        /// References the specified transfer station's mapping results
        /// </summary>
        public static string RMAP = "RMAP";
        /// <summary>
        /// References the mapping data (elevation axis coordinates during sensor edge rising/falling)
        /// </summary>
        public static string RMPD = "RMPD";
        /// <summary>
        /// References the mapping calibration result
        /// </summary>
        public static string RMCA = "RMCA";
        /// <summary>
        /// References the alignment result
        /// </summary>
        public static string RALN = "RALN";
        /// <summary>
        /// References the calibration results for alignment
        /// </summary>
        public static string RACA = "RACA";
        /// <summary>
        /// References the pre-aligner's light amount and Linesensor data.
        /// </summary>
        public static string RCCD = "RCCD";
        /// <summary>
        /// References various transport modes
        /// </summary>
        public static string RTRM = "RTRM";
        /// <summary>
        /// References the detection result when the AWC function is enabled
        /// </summary>
        public static string RAWC = "RAWC";
        /// <summary>
        /// References the log data
        /// </summary>
        public static string RLOG = "RLOG";
        /// <summary>
        /// References the Auto Teaching result
        /// </summary>
        public static string RATC = "RATC";
        /// <summary>
        /// References the end effector alignment result
        /// </summary>
        public static string RHAL = "RHAL";

        //End-f-Execution Confirmation Notification Commands
        /// <summary>
        /// An acknowledgement from the host indicating the reception of an end-ofexecution message from the controller
        /// </summary>
        public static string ACKN = "ACKN";

        #region <Error Messages>
        /// <summary>
        /// Max error code
        /// </summary>
        private const int MAX_ERROR_CODE = 0xFFF;

        /// <summary>
        /// Error message array
        /// </summary>
        static string[] ErrorMessages = new string[MAX_ERROR_CODE];

        /// <summary>
        /// Max Servo error code
        /// </summary>
        private const int MAX_SERVO_ERROR_CODE = 0xFFF;

        /// <summary>
        /// Servo Error message array
        /// </summary>
        static string[] ServoErrorMessages = new string[MAX_SERVO_ERROR_CODE];

        /// <summary>
        /// Init. Error message function
        /// </summary>
        public static void InitErrMsg()
        {
            //Operation error
            ErrorMessages[0x000] = "NO ERROR";
            ErrorMessages[0x020] = "[Error] Secondary power offf";
            ErrorMessages[0x021] = "[Error] Secondary power on";
            ErrorMessages[0x040] = "[Error] In TEACH Mode";
            ErrorMessages[0x050] = "[Error] Unit is in motion";
            ErrorMessages[0x051] = "[Error] Unable to set pitch between slots";
            ErrorMessages[0x052] = "[Error] Unable to restart motion";
            ErrorMessages[0x053] = "[Error] Ready position move incomplete";
            ErrorMessages[0x054] = "[Error] Alignment Ready position move incomplete";
            ErrorMessages[0x055] = "[Error] Improper station type";
            ErrorMessages[0x058] = "[Error] Command not supported 1-1";
            ErrorMessages[0x059] = "[Error] Invalid transfer point";
            ErrorMessages[0x05A] = "[Error] Linear motion failed";
            ErrorMessages[0x05C] = "[Error] Unable to reference wafer alignment result";
            ErrorMessages[0x05d] = "[Error] Unable to perform arm calibration";
            ErrorMessages[0x05E] = "[Error] Unable to read mapping data";
            ErrorMessages[0x05F] = "[Error] Data Upload/Download in progress";
            ErrorMessages[0x061] = "[Error] Unable to motion";
            ErrorMessages[0x064] = "[Error] Lifter interference error";
            ErrorMessages[0x070] = "[Error] Bottom slot position record incomplete";
            ErrorMessages[0x071] = "[Error] Top slot position record incomplete";
            ErrorMessages[0x088] = "[Error] Position generating error 1";
            ErrorMessages[0x089] = "[Error] Position generating error 2";
            ErrorMessages[0x08A] = "[Error] Position generating error 3";
            ErrorMessages[0x08b] = "[Error] Position generating error 4";
            ErrorMessages[0x08C] = "[Error] Position generating error 5";
            ErrorMessages[0x08d] = "[Error] Position generating error 6";
            ErrorMessages[0x090] = "[Error] Host parameter out of range";
            ErrorMessages[0x0A0] = "[Error] Alignment motion error";
            ErrorMessages[0x0E0] = "[Error] Teach position adjustment offset amount limit error";
            ErrorMessages[0x0F0] = "[Error] Voltage drop warning";
            ErrorMessages[0x900] = "[Error] Character Interval Timeout";
            ErrorMessages[0x910] = "[Error] Received Data Checksum Error";
            ErrorMessages[0x920] = "[Error] Unit Number Error";
            ErrorMessages[0x930] = "[Error] Undefined Command Received";
            ErrorMessages[0x940] = "[Error] Message Parameter Error";
            ErrorMessages[0x950] = "[Error] Receiving Time-out Error for Confirmation of Execution Completion";
            ErrorMessages[0x960] = "[Error] Incorrect sequence number";
            ErrorMessages[0x961] = "[Error] Duplicated message";
            ErrorMessages[0x970] = "[Error] Delimiter error";
            ErrorMessages[0x9A1] = "[Error] Message buffer overflow";
            ErrorMessages[0x9C0] = "[Error] LAN device setting error";
            ErrorMessages[0x9C1] = "[Error] IP address error";
            ErrorMessages[0x9C2] = "[Error] Subnet mask error";
            ErrorMessages[0x9C3] = "[Error] Default gateway error";
            ErrorMessages[0x9d0] = "[Error] Ethernet receive error";
            ErrorMessages[0x9E0] = "[Error] During operation the maintenance tool";
            ErrorMessages[0x9E1] = "[Error] The data abnormal";
            ErrorMessages[0xA01] = "[Error] Re-detection of a power Supply voltage fall";
            ErrorMessages[0xA10] = "[Error] External emergency stop";
            ErrorMessages[0xA20] = "[Error] T.P emergency stop";
            ErrorMessages[0xA30] = "[Error] Emergency stop";
            ErrorMessages[0xA45] = "[Error] Unit fan 1 error";
            ErrorMessages[0xA46] = "[Error] Unit fan 2 error";
            ErrorMessages[0xA4F] = "[Error] Controller Battery Alarm";
            ErrorMessages[0xAC0] = "[Error] Safety fence signal detection";
            ErrorMessages[0xAC9] = "[Error] Protection stop signal";
            ErrorMessages[0xAE0] = "[Error] HOST Mode Switching error";
            ErrorMessages[0xAE1] = "[Error] TEACH Mode Switching";
            ErrorMessages[0xAE8] = "[Error] Deadman switch error";
            ErrorMessages[0xAF0] = "[Error] Interlock board failure 1";
            ErrorMessages[0xAF1] = "[Error] Interlock board failure 2";
            ErrorMessages[0xAF2] = "[Error] Interlock board failure 3";
            ErrorMessages[0xAF3] = "[Error] Interlock board failure 4";
            ErrorMessages[0xAF4] = "[Error] Interlock board failure 5";
            ErrorMessages[0xAF5] = "[Error] Interlock board failure 6";
            ErrorMessages[0xAF6] = "[Error] Interlock board failure 7";
            ErrorMessages[0xAF8] = "[Error] Input compare error 1";
            ErrorMessages[0xAF9] = "[Error] Input compare error 2";
            ErrorMessages[0xAFA] = "[Error] Input compare error 3";
            ErrorMessages[0xAFb] = "[Error] Input compare error 4";
            ErrorMessages[0xAFC] = "[Error] Input compare error 5";
            ErrorMessages[0xAFd] = "[Error] Input compare error 6";
            ErrorMessages[0xAFE] = "[Error] Input compare error 7";
            ErrorMessages[0xAFF] = "[Error] Input compare error 8";
            ErrorMessages[0xb10] = "[Error] Axis-1 Speed Limit Detection";
            ErrorMessages[0xb11] = "[Error] Axis-2 Speed Limit Detection";
            ErrorMessages[0xb12] = "[Error] Axis-3 Speed Limit Detection";
            ErrorMessages[0xb13] = "[Error] Axis-4 Speed Limit Detection";
            ErrorMessages[0xb14] = "[Error] Axis-5 Speed Limit Detection";
            ErrorMessages[0xb20] = "[Error] Axis-1 Positive (+) Direction Software - limit Detection 1";
            ErrorMessages[0xb21] = "[Error] Axis-2 Positive (+) Direction Software - limit Detection 1";
            ErrorMessages[0xb22] = "[Error] Axis-3 Positive (+) Direction Software - limit Detection 1";
            ErrorMessages[0xb23] = "[Error] Axis-4 Positive (+) Direction Software - limit Detection 1";
            ErrorMessages[0xb24] = "[Error] Axis-5 Positive (+) Direction Software - limit Detection 1";
            ErrorMessages[0xb28] = "[Error] Axis-1 Positive (+) Direction Software - limit Detection 2";
            ErrorMessages[0xb29] = "[Error] Axis-2 Positive (+) Direction Software - limit Detection 2";
            ErrorMessages[0xb2A] = "[Error] Axis-3 Positive (+) Direction Software - limit Detection 2";
            ErrorMessages[0xb2b] = "[Error] Axis-4 Positive (+) Direction Software - limit Detection 2";
            ErrorMessages[0xb2C] = "[Error] Axis-5 Positive (+) Direction Software - limit Detection 2";
            ErrorMessages[0xb30] = "[Error] Axis-1 Positive (-) Direction Software - limit Detection 1";
            ErrorMessages[0xb31] = "[Error] Axis-2 Positive (-) Direction Software - limit Detection 1";
            ErrorMessages[0xb32] = "[Error] Axis-3 Positive (-) Direction Software - limit Detection 1";
            ErrorMessages[0xb33] = "[Error] Axis-4 Positive (-) Direction Software - limit Detection 1";
            ErrorMessages[0xb34] = "[Error] Axis-5 Positive (-) Direction Software - limit Detection 1";
            ErrorMessages[0xb38] = "[Error] Axis-1 Positive (-) Direction Software - limit Detection 2";
            ErrorMessages[0xb39] = "[Error] Axis-2 Positive (-) Direction Software - limit Detection 2";
            ErrorMessages[0xb3A] = "[Error] Axis-3 Positive (-) Direction Software - limit Detection 2";
            ErrorMessages[0xb3b] = "[Error] Axis-4 Positive (-) Direction Software - limit Detection 2";
            ErrorMessages[0xb3C] = "[Error] Axis-5 Positive (-) Direction Software - limit Detection 2";
            ErrorMessages[0xb40] = "[Error] Access Permission Signal 1 Time -out Error";
            ErrorMessages[0xb41] = "[Error] Access Permission Signal 2 Time -out Error";
            ErrorMessages[0xb42] = "[Error] Access Permission Signal 3 Time -out Error";
            ErrorMessages[0xb43] = "[Error] Access Permission Signal 4 Time -out Error";
            ErrorMessages[0xb44] = "[Error] Access Permission Signal 5 Time -out Error";
            ErrorMessages[0xb45] = "[Error] Access Permission Signal 6 Time -out Error";
            ErrorMessages[0xb46] = "[Error] Access Permission Signal 7 Time -out Error";
            ErrorMessages[0xb47] = "[Error] Access Permission Signal 8 Time -out Error";
            ErrorMessages[0xb48] = "[Error] Access Permission Signal 9 Time -out Error";
            ErrorMessages[0xb49] = "[Error] Access Permission Signal 10 Time -out Error";
            ErrorMessages[0xb4A] = "[Error] Access Permission Signal 11 Time -out Error";
            ErrorMessages[0xb4b] = "[Error] Access Permission Signal 12 Time -out Error";
            ErrorMessages[0xB4C] = "[Error] Access Permission Signal 13 Time -out Error";
            ErrorMessages[0xb4d] = "[Error] Access Permission Signal 14 Time -out Error";
            ErrorMessages[0xb4E] = "[Error] Access Permission Signal 15 Time -out Error";
            ErrorMessages[0xb4F] = "[Error] Access Permission Signal 16 Time -out Error";
            ErrorMessages[0xb60] = "[Error] Access Permission to P/A Stage Time-out Error 1";
            ErrorMessages[0xb61] = "[Error] Access Permission to P/A Stage Time-out Error 2";
            ErrorMessages[0xb62] = "[Error] Access Permission to P/A Stage Time-out Error 3";
            ErrorMessages[0xb63] = "[Error] Access Permission to P/A Stage Time-out Error 4";
            ErrorMessages[0xb64] = "[Error] Access Permission to P/A Stage Time-out Error 5";
            ErrorMessages[0xb65] = "[Error] Access Permission to P/A Stage Time-out Error 6";
            ErrorMessages[0xb66] = "[Error] Access Permission to P/A Stage Time-out Error 7";
            ErrorMessages[0xb68] = "[Error] P/A motion permission timeout error";
            ErrorMessages[0xb70] = "[Error] SS signal detection";
            ErrorMessages[0xb80] = "[Error] Fork 1/Pre-aligner: Wafer Presence Confirmation Timeout Error 1";
            ErrorMessages[0xb81] = "[Error] Fork 1/Pre-aligner: Wafer Absence Confirmation Timeout Error 1";
            ErrorMessages[0xb82] = "[Error] Fork 1/Pre-aligner: Wafer Presence Confirmation Timeout Error 2";
            ErrorMessages[0xb83] = "[Error] Fork 1/Pre-aligner: Wafer Absence Confirmation Timeout Error 2";
            ErrorMessages[0xb88] = "[Error] Grip sensor Time-out Error 1";
            ErrorMessages[0xb89] = "[Error] Grip sensor Time-out Error 2";
            ErrorMessages[0xb8A] = "[Error] UnGrip sensor Time-out Error 1";
            ErrorMessages[0xb8b] = "[Error] UnGrip sensor Time-out Error 2";
            ErrorMessages[0xb8F] = "[Error] Fork 1: Plunger non-operation error";
            ErrorMessages[0xb90] = "[Error] Fork 2: Wafer Presence Confirmation Time-out Error";
            ErrorMessages[0xb91] = "[Error] Fork 2: Wafer Absence Confirmation Time-out Error";
            ErrorMessages[0xb92] = "[Error] Fork 2: Wafer Presence Confirmation Time-out Error";
            ErrorMessages[0xb93] = "[Error] Fork 2: Wafer Absence Confirmation Time-out Error";
            ErrorMessages[0xb98] = "[Error] Lifter up sensor Time-out Error 1";
            ErrorMessages[0xb99] = "[Error] Lifter up sensor Time-out Error 2";
            ErrorMessages[0xb9A] = "[Error] Lifter down sensor Time-out Error 1";
            ErrorMessages[0xb9b] = "[Error] Lifter down sensor Time-out Error 2";
            ErrorMessages[0xb9F] = "[Error] Fork 2: Plunger non-operation error";
            ErrorMessages[0xbA0] = "[Error] Fork 1/Pre-aligner: Wafer Absence Error";
            ErrorMessages[0xbA1] = "[Error] Fork 1: Sensor Status Mismatch";
            ErrorMessages[0xbA8] = "[Error] Grip sensor status Error 1";
            ErrorMessages[0xbA9] = "[Error] Grip sensor status Error 2";
            ErrorMessages[0xbAA] = "[Error] Ungrip sensor status Error 1";
            ErrorMessages[0xbAb] = "[Error] Ungrip sensor status Error 2";
            ErrorMessages[0xbAC] = "[Error] Grip sensor status mismatch";
            ErrorMessages[0xbAd] = "[Error] Lifter/Grip sensor status mismatch";
            ErrorMessages[0xbb0] = "[Error] Fork 2: Wafer Absence Error";
            ErrorMessages[0xbb1] = "[Error] Fork 2: Sensor Status Mismatch";
            ErrorMessages[0xbb8] = "[Error] Lifter up sensor status Error 1";
            ErrorMessages[0xbb9] = "[Error] Lifter up sensor status Error 2";
            ErrorMessages[0xbbA] = "[Error] Lifter down sensor status Error 1";
            ErrorMessages[0xbbb] = "[Error] Lifter down sensor status Error 2";
            ErrorMessages[0xbbC] = "[Error] Lifter sensor status mismatch";
            ErrorMessages[0xbF0] = "[Error] Stopped by HOLD signal";
            ErrorMessages[0xC40] = "[Error] Communication Error (internal controller) 3-1";
            ErrorMessages[0xC41] = "[Error] Communication Error (internal controller) 3-2";
            ErrorMessages[0xC42] = "[Error] Command not supported 3-1";
            ErrorMessages[0xC43] = "[Error] Data buffer full";
            ErrorMessages[0xC44] = "[Error] Command not supported 3-2";
            ErrorMessages[0xC45] = "[Error] Encoder data error 3-1";
            ErrorMessages[0xC46] = "[Error] Command not supported 3-3";
            ErrorMessages[0xC4E] = "[Error] Communication Error (internal controller) 1-2";
            ErrorMessages[0xC4F] = "[Error] Communication Error (internal controller) 1-3";
            ErrorMessages[0xC50] = "[Error] Line sensor abnormal 1";
            ErrorMessages[0xC54] = "[Error] Line sensor abnormal 2";
            ErrorMessages[0xC55] = "[Error] Line sensor abnormal 3";
            ErrorMessages[0xC60] = "[Error] PAIF board Failure 1";
            ErrorMessages[0xC61] = "[Error] PAIF board Failure 2";
            ErrorMessages[0xC62] = "[Error] PAIF board Failure 3";
            ErrorMessages[0xC63] = "[Error] Line sensor abnormal 4";
            ErrorMessages[0xC6F] = "[Error] PAIF board disconnected";
            ErrorMessages[0xC70] = "[Error] PAIF board Failure 4";
            ErrorMessages[0xC71] = "[Error] PAIF board Failure 5";
            ErrorMessages[0xC80] = "[Error] The alignment data error";
            ErrorMessages[0xC90] = "[Error] Notch/Orientation flat position analysis error 1";
            ErrorMessages[0xCA0] = "[Error] Center position detection";
            ErrorMessages[0xCb0] = "[Error] Excessive wafer eccentric amount";
            ErrorMessages[0xCC0] = "[Error] Notch/Orientation flat position analysis error 2";
            ErrorMessages[0xCd0] = "[Error] Excessive arm correction amount";
            ErrorMessages[0xCE0] = "[Error] Robot pre-aligner distance calculation error";
            ErrorMessages[0xd00] = "[Error] Mapping sensor error";
            ErrorMessages[0xd10] = "[Error] Mapping calibration error";
            ErrorMessages[0xd20] = "[Error] Mapping calibration";
            ErrorMessages[0xd30] = "[Error] Mapping sampling data error";
            ErrorMessages[0xd40] = "[Error] Protruded wafer detection";
            ErrorMessages[0xd50] = "[Error] Mapping data chattering detected";
            ErrorMessages[0xd60] = "[Error] Mapping motion failed";
            ErrorMessages[0xE11] = "[Error] After command is transmitted, the axis positioning cannot be";
            ErrorMessages[0xE21] = "[Error] After command is transmitted, the axis positioning cannot be";
            ErrorMessages[0xE31] = "[Error] After command is transmitted, the axis positioning cannot be";
            ErrorMessages[0xE41] = "[Error] After command is transmitted, the axis positioning cannot be";
            ErrorMessages[0xE51] = "[Error] After command is transmitted, the axis positioning cannot be";
            ErrorMessages[0xE1E] = "[Error] Communication error between the main control board and the servo control board happened";
            ErrorMessages[0xE2E] = "[Error] Communication error between the main control board and the servo control board happened";
            ErrorMessages[0xE3E] = "[Error] Communication error between the main control board and the servo control board happened";
            ErrorMessages[0xE4E] = "[Error] Communication error between the main control board and the servo control board happened";
            ErrorMessages[0xE5E] = "[Error] Communication error between the main control board and the servo control board happened";
            ErrorMessages[0xE1F] = "[Error] No response is returned from the SERVOPACK.";
            ErrorMessages[0xE2F] = "[Error] No response is returned from the SERVOPACK.";
            ErrorMessages[0xE3F] = "[Error] No response is returned from the SERVOPACK.";
            ErrorMessages[0xE4F] = "[Error] No response is returned from the SERVOPACK.";
            ErrorMessages[0xE5F] = "[Error] No response is returned from the SERVOPACK.";
            ErrorMessages[0xE90] = "[Error] Parameter set value abnormal 1-0";
            ErrorMessages[0xE91] = "[Error] Parameter set value abnormal 1-1";
            ErrorMessages[0xEA0] = "[Error] Parameter set value abnormal 2-0";
            ErrorMessages[0xEA1] = "[Error] Parameter set value abnormal 2-1";
            ErrorMessages[0xEA4] = "[Error] Parameter set value abnormal 2-4";
            ErrorMessages[0xEA5] = "[Error] Parameter set value abnormal 2-5";
            ErrorMessages[0xEb0] = "[Error] Parameter set value abnormal 3-0";
            ErrorMessages[0xEb1] = "[Error] Parameter set value abnormal 3-1";
            ErrorMessages[0xEb4] = "[Error] Parameter set value abnormal 3-04";
            ErrorMessages[0xEb5] = "[Error] Parameter set value abnormal 3-5";
            ErrorMessages[0xEC0] = "[Error] Parameter set value abnormal 4-0";
            ErrorMessages[0xEd0] = "[Error] Memory operation error 0";
            ErrorMessages[0xEd1] = "[Error] Memory operation error 1";
            ErrorMessages[0xEE0] = "[Error] File operation error 0";
            ErrorMessages[0xEE1] = "[Error] File operation error 1";
            ErrorMessages[0xEE2] = "[Error] File operation error 2";
            ErrorMessages[0xEE3] = "[Error] File operation error 3";
            ErrorMessages[0xEE4] = "[Error] File operation error 4";
            ErrorMessages[0xEE5] = "[Error] File operation error 5";
            ErrorMessages[0xEE8] = "[Error] File operation error 8";
            ErrorMessages[0xEF0] = "[Error] Invalid data in file 0";
            ErrorMessages[0xEF1] = "[Error] Invalid data in file 1";
            ErrorMessages[0xEF2] = "[Error] Invalid data in file 2";
            ErrorMessages[0xEF3] = "[Error] Invalid data in file 3";
            ErrorMessages[0xEF4] = "[Error] Invalid data in file 4";
            ErrorMessages[0xEF5] = "[Error] Invalid data in file 5";
            ErrorMessages[0xEF8] = "[Error] Invalid data in file 8";
            ErrorMessages[0xEF9] = "[Error] Invalid data in file 9";
            ErrorMessages[0xEFA] = "[Error] Invalid data in file 10";
            ErrorMessages[0xEFE] = "[Error] Invalid data in file 14";
            ErrorMessages[0xEFF] = "[Error] Invalid data in file 15";
            ErrorMessages[0xF10] = "[Error] System error 1-0";
            ErrorMessages[0xF11] = "[Error] System error 1-1";
            ErrorMessages[0xF12] = "[Error] System error 1-2";
            ErrorMessages[0xF14] = "[Error] System error 1-4";
            ErrorMessages[0xF20] = "[Error] System error 2-0";
            ErrorMessages[0xF21] = "[Error] System error 2-1";
            ErrorMessages[0xF22] = "[Error] System error 2-2";
            ErrorMessages[0xF50] = "[Error] System error 5-0";
            ErrorMessages[0xF51] = "[Error] System error 5-1";
            ErrorMessages[0xF61] = "[Error] System error 6-1";
            ErrorMessages[0xF62] = "[Error] System error 6-2";
            ErrorMessages[0xF70] = "[Error] System error 7-0";
            ErrorMessages[0xF82] = "[Error] System error 8-2";
            ErrorMessages[0xF83] = "[Error] System error 8-3";
            ErrorMessages[0xF84] = "[Error] System error 8-4";
            ErrorMessages[0xF86] = "[Error] System error 8-6";
            ErrorMessages[0xF88] = "[Error] System error 8-8";
            ErrorMessages[0xF90] = "[Error] System error 9-0";
            ErrorMessages[0xF91] = "[Error] System error 9-1";
            ErrorMessages[0xF92] = "[Error] System error 9-2";
            ErrorMessages[0xF93] = "[Error] System error 9-3";
            ErrorMessages[0xF94] = "[Error] System error 9-4";
            ErrorMessages[0xF95] = "[Error] System error 9-5";
            ErrorMessages[0xF98] = "[Error] System error 9-8";
            ErrorMessages[0xF99] = "[Error] System error 9-9";
            ErrorMessages[0xF9A] = "[Error] System error 9-10";
            ErrorMessages[0xF9b] = "[Error] System error 9-11";
            ErrorMessages[0xF9C] = "[Error] System error 9-12";
            ErrorMessages[0xF9d] = "[Error] System error 9-13";
            ErrorMessages[0xFA0] = "[Error] System error A-0";
            ErrorMessages[0xFA1] = "[Error] System error A-1";
            ErrorMessages[0xFA2] = "[Error] System error A-2";
            ErrorMessages[0xFA3] = "[Error] System error A-3";
            ErrorMessages[0xFA4] = "[Error] System error A-4";
            ErrorMessages[0xFA8] = "[Error] System error A-8";
            ErrorMessages[0xFA9] = "[Error] System error A-9";
            ErrorMessages[0xFAA] = "[Error] System error A-10";
            ErrorMessages[0xFAb] = "[Error] System error A-11";
            ErrorMessages[0xFb0] = "[Error] System error b-0";
            ErrorMessages[0xFb1] = "[Error] System error b-1";
            ErrorMessages[0xFb8] = "[Error] System error b-8";
            ErrorMessages[0xFb9] = "[Error] System error b-9";
            ErrorMessages[0xFC0] = "[Error] System error C-0";
            ErrorMessages[0xFC4] = "[Error] System error C-4";
            ErrorMessages[0xFC5] = "[Error] System error C-5";
            ErrorMessages[0xFC8] = "[Error] System error C-8";
            ErrorMessages[0xFCC] = "[Error] System error C-12";
            ErrorMessages[0xFd0] = "[Error] System error d-0";
            ErrorMessages[0xFd1] = "[Error] System error d-1";
            ErrorMessages[0xFd2] = "[Error] System error d-2";
            ErrorMessages[0xFd3] = "[Error] System error d-3";
            ErrorMessages[0xFd4] = "[Error] System error d-4";
            ErrorMessages[0xFd5] = "[Error] System error d-5";
            ErrorMessages[0xFd6] = "[Error] System error d-6";
            ErrorMessages[0xFd7] = "[Error] System error d-7";
            ErrorMessages[0xFd8] = "[Error] System error d-8";
            ErrorMessages[0xFd9] = "[Error] System error d-9";
            ErrorMessages[0xFdA] = "[Error] System error d-10";
            ErrorMessages[0xFdb] = "[Error] System error d-11";
            ErrorMessages[0xFdC] = "[Error] System error d-12";
            ErrorMessages[0xFdd] = "[Error] System error d-13";
            ErrorMessages[0xFdE] = "[Error] System error d-14";
            ErrorMessages[0xFdF] = "[Error] System error d-15";
            ErrorMessages[0xFE0] = "[Error] System error E-0";
            ErrorMessages[0xFE2] = "[Error] System error E-2";
            ErrorMessages[0xFE4] = "[Error] System error E-4";
            ErrorMessages[0xFE6] = "[Error] System error E-6";
            ErrorMessages[0xFE8] = "[Error] System error E-8";
            ErrorMessages[0xFEA] = "[Error] System error E-10";
            ErrorMessages[0xFEC] = "[Error] System error E-12";
        }

        public static void InitServoErrMsg()
        {
            //Operation error
            ServoErrorMessages[0x00] = "NO ERROR";
            ServoErrorMessages[0x02] = "[Servo Error] There is an error in the parameter in the SERVOPACK.";
            ServoErrorMessages[0x03] = "[Servo Error] There is an error in the detection data for the main circuit.";
            ServoErrorMessages[0x04] = "[Servo Error] The servo parameter is an abnormal value.";
            ServoErrorMessages[0x05] = "[Servo Error] An unsupported device was connected.";
            ServoErrorMessages[0x07] = "[Servo Error] The connected motor is a different type of motor.";
            ServoErrorMessages[0x08] = "[Servo Error] The servo parameter is an abnormal value.";
            ServoErrorMessages[0x10] = "[Servo Error] Overflow current has run.";
            ServoErrorMessages[0x30] = "[Servo Error] The regenerative circuit error is detected.";
            ServoErrorMessages[0x32] = "[Servo Error] A regenerative overload occurred.";
            ServoErrorMessages[0x33] = "[Servo Error] The power supply wiring is not correct.";
            ServoErrorMessages[0x40] = "[Servo Error] Converter voltage is abnormally high.";
            ServoErrorMessages[0x41] = "[Servo Error] Converter voltage is low.";
            ServoErrorMessages[0x51] = "[Servo Error] Motor speed is excessively high.";
            ServoErrorMessages[0x52] = "[Servo Error] Abnormal oscillation was detected in the motor speed.";
            ServoErrorMessages[0x55] = "[Servo Error] The servo parameter is an abnormal value.";
            ServoErrorMessages[0x71] = "[Servo Error] A torque that exceeds largely the rated value is applied for several or several tens of seconds.";
            ServoErrorMessages[0x72] = "[Servo Error] A torque that largely exceeds the rated value is applied continuously.";
            ServoErrorMessages[0x73] = "[Servo Error] Exceeded the capacity of the dynamic brake resistor.";
            ServoErrorMessages[0x74] = "[Servo Error] The main circuit power supply was frequently turned ON and OFF.";
            ServoErrorMessages[0x7A] = "[Servo Error] The fan of the controller has stopped.";
            ServoErrorMessages[0x7b] = "[Servo Error] An error occurred in the temperature sensor circuit.";
            ServoErrorMessages[0x81] = "[Servo Error] All power for the absolute encoder is down, and position data was cleared.";
            ServoErrorMessages[0x82] = "[Servo Error] There is an error in the checksum results for encoder memory.";
            ServoErrorMessages[0x83] = "[Servo Error] The absolute value encoder’s backup battery’s voltage is low.";
            ServoErrorMessages[0x84] = "[Servo Error] Internal data error of the encoder.";
            ServoErrorMessages[0x85] = "[Servo Error] Encoder was rotating at high speed during powering-up.";
            ServoErrorMessages[0x86] = "[Servo Error] Over-heat of any type of encoder.";
            ServoErrorMessages[0x89] = "[Servo Error] An error occurred in the linear encoder.";
            ServoErrorMessages[0xb3] = "[Servo Error] An error occurred in the current detection circuit.";
            ServoErrorMessages[0xb6] = "[Servo Error] An error occurred in MECHATROLINK communications.";
            ServoErrorMessages[0xbF] = "[Servo Error] Internal program error occurred in the SERVOPACK.";
            ServoErrorMessages[0xC1] = "[Servo Error] Servo motor ran out of control.";
            ServoErrorMessages[0xC2] = "[Servo Error] The phase information does not match.";
            ServoErrorMessages[0xC5] = "[Servo Error] Polarity detection error occurred.";
            ServoErrorMessages[0xC8] = "[Servo Error] The multiturn data was not correctly cleared or set.";
            ServoErrorMessages[0xC9] = "[Servo Error] Communication error between encoder and servo control board.";
            ServoErrorMessages[0xCA] = "[Servo Error] The parameters in the encoder are corrupted.";
            ServoErrorMessages[0xCb] = "[Servo Error] The contents of communications with the encoder are incorrect.";
            ServoErrorMessages[0xCC] = "[Servo Error] Different multiturn data have been set in the encoder and the SERVOPACK.";
            ServoErrorMessages[0xd0] = "[Servo Error] The position deviation pulse has exceeded the set value.";
            ServoErrorMessages[0xd3] = "[Servo Error] The position feedback data exceeded ±1,879,048,192.";
            ServoErrorMessages[0xd8] = "[Servo Error] Abnormal torque detection";
            ServoErrorMessages[0xE0] = "[Servo Error] A synchronization error occurred during MECHATROLINK communications with the SERVOPACK.";
            ServoErrorMessages[0xE4] = "[Servo Error] The setting of the MECHATROLINK communications is not correct.";
            ServoErrorMessages[0xE5] = "[Servo Error] A synchronization error occurred during MECHATROLINK communications with the SERVOPACK.";
            ServoErrorMessages[0xE6] = "[Servo Error] An error occurred in MECHATROLINK communications.";
            ServoErrorMessages[0xEd] = "[Servo Error] An error occurred in MECHATROLINK communications.";
            ServoErrorMessages[0xF1] = "[Servo Error] Phase loss (converter)";
        }

        /// <summary>
        /// Get error message function
        /// </summary>
        /// <param name="nErrCode">integer error code</param>
        /// <returns></returns>
        public static string GetErrMsg(int nErrCode)
        {
            string sReval = "";

            //check error code
            if (nErrCode > 0)
            {
                //set default
                sReval = string.Format("Undefined error code : {0}", nErrCode);

                //check max
                if (nErrCode < MAX_ERROR_CODE)
                {
                    //check empty string
                    if (ErrorMessages[nErrCode] != "")
                        sReval = "ROBOT" + ErrorMessages[nErrCode];
                }
            }

            return sReval;
        }

        /// <summary>
        /// Get Servo error message function
        /// </summary>
        /// <param name="nErrCode">integer error code</param>
        /// <returns></returns>
        public static string GetServoErrMsg(int nErrCode)
        {
            string sReval = "";

            //check error code
            if (nErrCode > 0)
            {
                //set default
                sReval = string.Format("Undefined error code : {0}", nErrCode);

                //check max
                if (nErrCode < MAX_SERVO_ERROR_CODE)
                {
                    //check empty string
                    if (ServoErrorMessages[nErrCode] != "")
                        sReval = "ROBOT SERVO" + ServoErrorMessages[nErrCode];
                }
            }

            return sReval;
        }
        #endregion </Error Messages>
        #endregion </Commands>
    }
}
