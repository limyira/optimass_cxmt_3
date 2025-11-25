namespace uMass_ST.Libraries.Motion
{
    interface iMotion
    {
        bool IsOpen { get; }

        void Close();
        int ServoON(int nAxisNo);
        int ServoOFF(int nAxisNo);
        int AlarmReset(int nAxisNo);
        int ClearPosition(int nAxisNo, double fPos);
        double GetActPosition(int nAxisNo);
        double GetCmdPosition(int nAxisNo);

        MOTION_STATUS GetMotorStatus(int nAxisNo);

        int Stop(int nAxisNo);
        int Abort(int nAxisNo);

        int EStop(int nAxisNo);

        int Homming(int nAxisNo, double fHomeSpeed, double fOffset);

        int Move(int nAxisNo, double fPos, double fVelocity, double fAcceleration, double fDeceleration);

        int Jog(int nAxisNo, double dVel, double dAccel, double dDecel);

        int MoveREL(int nAxisNo, double fPos, double fVelocity, double fAcceleration, double fDeceleration);
    }

    public enum ErrCodeMotion
    {
        NONE,

        MOTION_NOT_READY = 10,
        SERVO_NOT_READY_MLC_Z,
        SERVO_NOT_READY_MLC_C1,
        SERVO_NOT_READY_MLC_C2,

        HOMMING_TIMEOUT_SERVO = 20,
        HOMMING_TIMEOUT_SERVO_MLC_Z,
        HOMMING_TIMEOUT_SERVO_MLC_C1,
        HOMMING_TIMEOUT_SERVO_MLC_C2,

        SERVO_ALARM = 30,
        SERVO_ALARM_MLC_Z,
        SERVO_ALARM_MLC_C1,
        SERVO_ALARM_MLC_C2,

        SERVO_MOVE_TIMEOUT = 40,
        SERVO_MOVE_TIMEOUT_MLC_Z,
        SERVO_MOVE_TIMEOUT_MLC_C1,
        SERVO_MOVE_TIMEOUT_MLC_C2,
        
        SERVO_POSITION_ALARM_MLC_Z = 50,
        SERVO_POSITION_ALARM_MLC_C1,
        SERVO_POSITION_ALARM_MLC_C2,

        ERROR_MAX = 100,
    }

    public class ERROR
    {
        public static string[] SYS_ENG = new string[(int)ErrCodeMotion.ERROR_MAX];

        static ERROR()
        {
            SYS_ENG[(int)ErrCodeMotion.MOTION_NOT_READY]                = "MOTION READY STATUS ERROR.";
            SYS_ENG[(int)ErrCodeMotion.SERVO_NOT_READY_MLC_Z]           = "SERVO MLC Z READY STATUS ERROR.";
            SYS_ENG[(int)ErrCodeMotion.SERVO_NOT_READY_MLC_C1]          = "SERVO MLC CENTERING 1 READY STATUS ERROR.";
            SYS_ENG[(int)ErrCodeMotion.SERVO_NOT_READY_MLC_C2]          = "SERVO MLC CENTERING 2 READY STATUS ERROR.";

            SYS_ENG[(int)ErrCodeMotion.HOMMING_TIMEOUT_SERVO]           = "SERVO HOME TIME OUT";
            SYS_ENG[(int)ErrCodeMotion.HOMMING_TIMEOUT_SERVO_MLC_Z]     = "SERVO MLC Z HOME TIME OUT";
            SYS_ENG[(int)ErrCodeMotion.HOMMING_TIMEOUT_SERVO_MLC_C1]    = "SERVO MLC CENTERING 1 HOME TIME OUT";
            SYS_ENG[(int)ErrCodeMotion.HOMMING_TIMEOUT_SERVO_MLC_C2]    = "SERVO MLC CENTERING 2 HOME TIME OUT";

            SYS_ENG[(int)ErrCodeMotion.SERVO_ALARM]                     = "SERVO ALARM";
            SYS_ENG[(int)ErrCodeMotion.SERVO_ALARM_MLC_Z]               = "SERVO MLC Z ALARM";
            SYS_ENG[(int)ErrCodeMotion.SERVO_ALARM_MLC_C1]              = "SERVO MLC CENTERING 1 ALARM";
            SYS_ENG[(int)ErrCodeMotion.SERVO_ALARM_MLC_C2]              = "SERVO MLC CENTERING 2 ALARM";

            SYS_ENG[(int)ErrCodeMotion.SERVO_MOVE_TIMEOUT]              = "SERVO MOVE TIME OUT";
            SYS_ENG[(int)ErrCodeMotion.SERVO_MOVE_TIMEOUT_MLC_Z]        = "SERVO MLC Z MOVE TIME OUT";
            SYS_ENG[(int)ErrCodeMotion.SERVO_MOVE_TIMEOUT_MLC_C1]       = "SERVO MLC CENTERING 1 MOVE TIME OUT";
            SYS_ENG[(int)ErrCodeMotion.SERVO_MOVE_TIMEOUT_MLC_C2]       = "SERVO MLC CENTERING 2 MOVE TIME OUT";
            
            SYS_ENG[(int)ErrCodeMotion.SERVO_POSITION_ALARM_MLC_Z]      = "SERVO MLC Z POSITION ERROR";
            SYS_ENG[(int)ErrCodeMotion.SERVO_POSITION_ALARM_MLC_C1]     = "SERVO MLC CENTERING 1 POSITION ERROR";
            SYS_ENG[(int)ErrCodeMotion.SERVO_POSITION_ALARM_MLC_C2]     = "SERVO MLC CENTERING 2 POSITION ERROR";
        }

        public static string GetString(ErrCodeMotion nErrorCode)
        {
            var str = "";

            try
            {
                str = SYS_ENG[(int)nErrorCode];
            }
            catch { }

            finally
            {
                if (str == "")
                    str = "NO MESSAGE";
            }

            return string.Format("Code {0} : {1}", nErrorCode, str);
        }
    }
}