using System;

using uMass_ST.Libraries.Motion;
using uMass_ST.Libraries;

class CAXT : iMotion
{
    bool bConnected;

    public bool IsOpen{ get { return bConnected;}}

    public int Abort(int nAxisNo)
    {
        Stop(nAxisNo);
        return ServoOFF(nAxisNo);
    }

    public int AlarmReset(int nAxisNo)
    {
        CAXM.AxmSignalServoAlarmReset(nAxisNo, (uint)AXT_BOOLEAN.TRUE);
	    System.Threading.Thread.Sleep(50);
        return (int)CAXM.AxmSignalServoAlarmReset(nAxisNo, (uint)AXT_BOOLEAN.FALSE);
    }

    public int ClearPosition(int nAxisNo, double fPos)
    {
        CAXM.AxmStatusSetActPos(nAxisNo, fPos);
        return (int) CAXM.AxmStatusSetCmdPos(nAxisNo, fPos);
    }

    public void Close()
    {
        CAXL.AxlClose();
    }

    public int EStop(int nAxisNo)
    {
        return (int)CAXM.AxmMoveEStop(nAxisNo);
    }

    public double GetActPosition(int nAxisNo)
    {
        double fPos = 0;
        CAXM.AxmStatusGetActPos(nAxisNo, ref fPos);

        return fPos;
    }
    
    public double GetCmdPosition(int nAxisNo)
    {
        double fPos = 0;
        CAXM.AxmStatusGetCmdPos(nAxisNo, ref fPos);

        return fPos;
    }
    
    public MOTION_STATUS GetMotorStatus(int nAxisNo)
    {
        MOTION_STATUS status = new MOTION_STATUS();
	    status.bError = true;

        status.bConnected = IsOpen;

        if (!IsOpen)
            return status;

        uint nRtn;

	    uint dwStatus1 = 0;
        uint dwStatus2 = 0;

	    status.nRtn = 0;

        nRtn = CAXM.AxmSignalReadInpos(nAxisNo, ref dwStatus1);
        status.bInPosition = nRtn == (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS ? Convert.ToBoolean(dwStatus1) : false;

        nRtn = CAXM.AxmHomeReadSignal(nAxisNo, ref dwStatus1);
        status.bOriginSensor = nRtn == (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS ? Convert.ToBoolean(dwStatus1) : false;

        nRtn = CAXM.AxmSignalReadLimit(nAxisNo, ref dwStatus1, ref dwStatus2);
        status.bPositiveLimit = nRtn == (uint)(uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS ? Convert.ToBoolean(dwStatus1) : true;
        status.bNegativeLimit = nRtn == (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS ? Convert.ToBoolean(dwStatus2) : true;

        nRtn = CAXM.AxmSignalReadServoAlarm(nAxisNo, ref dwStatus1);
        status.bError = nRtn == (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS ? Convert.ToBoolean(dwStatus1) : true;

        nRtn = CAXM.AxmStatusReadInMotion(nAxisNo, ref dwStatus1);
        status.bMoving = nRtn == (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS ? Convert.ToBoolean(dwStatus1) : false;
	    //status.bMoving			= !status.bInPosition;

        nRtn = CAXM.AxmSignalIsServoOn(nAxisNo, ref dwStatus1);
        status.bServoOn = nRtn == (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS ? Convert.ToBoolean(dwStatus1) : false;

        CAXM.AxmHomeGetResult(nAxisNo, ref dwStatus1);
        status.bReturning = dwStatus1 == (uint)AXT_MOTION_HOME_RESULT.HOME_SEARCHING;
        status.bReturningOk = dwStatus1 == (uint)AXT_MOTION_HOME_RESULT.HOME_SUCCESS;

	    return status;
    }

    public int Homming(int nAxisNo, double fHomeSpeed, double fOffset)
    {
        int nHmDir              = (int)AXT_MOTION_MOVE_DIR.DIR_CCW;
        uint dwHomeSignal       = (uint)AXT_MOTION_HOME_DETECT.NegEndLimit;
        //int     nHmDir          = nAxisNo != (int)AXIS.THETA ? (int)AXT_MOTION_MOVE_DIR.DIR_CCW : (int)AXT_MOTION_MOVE_DIR.DIR_CW;
        //uint    dwHomeSignal    = nAxisNo != (int)AXIS.THETA ? (uint)AXT_MOTION_HOME_DETECT.NegEndLimit : (uint)AXT_MOTION_HOME_DETECT.HomeSensor;
        uint dwZphas            = (uint)AXT_USE.DISABLE;
	    double	fHomeClrTime	= 1000;
	    double	fHomeOffset		= fOffset;

	    CAXM.AxmHomeSetMethod(nAxisNo, nHmDir, dwHomeSignal, dwZphas, fHomeClrTime, fHomeOffset);

	    double	fVelFirst		= fHomeSpeed;
	    double	fVelSencond		= fVelFirst / 5;
	    double	fVelThird		= fVelFirst / 20;
	    double	fVelLast		= fVelFirst / 50;

	    double	fAccFirst		= fVelFirst * 4;
	    double	fAccSencond		= fVelSencond * 2;

        CAXM.AxmHomeSetVel(nAxisNo, fVelFirst, fVelSencond, fVelThird, fVelLast, fAccFirst, fAccSencond);
        return (int)CAXM.AxmHomeSetStart(nAxisNo);
    }

    public int Init()
    {
        uint nRet = 0;
        bConnected = false;

        nRet = CAXL.AxlOpen(7);

        // 아진엑스텍 초기화
        if (nRet != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            return (int)nRet;

        int nAxisCount = 0;
        nRet = CAXM.AxmInfoGetAxisCount(ref nAxisCount);
        if (nAxisCount <= 0)
            return -1;

        for (int i = 0; i < nAxisCount; i++)
        {
            CAXM.AxmSignalSetServoOnLevel(i, (uint)AXT_MOTION_LEVEL_MODE.LOW);

            CAXM.AxmSignalSetServoAlarm(i, (uint)AXT_MOTION_LEVEL_MODE.LOW);

            // E-Stop Level
            CAXM.AxmSignalSetStop(i, (uint)AXT_MOTION_STOPMODE.EMERGENCY_STOP, (uint)AXT_MOTION_LEVEL_MODE.HIGH);

            // +,- Limit Level, Stop
            CAXM.AxmSignalSetLimit(i, (uint)AXT_MOTION_STOPMODE.EMERGENCY_STOP, (uint)AXT_MOTION_LEVEL_MODE.LOW, (uint)AXT_MOTION_LEVEL_MODE.LOW);

            // Home
            if (i == 0)
                CAXM.AxmHomeSetSignalLevel(i, (uint)AXT_MOTION_LEVEL_MODE.LOW);
            else
                CAXM.AxmHomeSetSignalLevel(i, (uint)AXT_MOTION_LEVEL_MODE.HIGH);

            // InPosition Level
            CAXM.AxmSignalSetInpos(i, (uint)AXT_MOTION_LEVEL_MODE.HIGH);

            // Speed Command unit Setting
            if (i == 0)
                CAXM.AxmMotSetMoveUnitPerPulse(i, 0.066, 1);
            else
                CAXM.AxmMotSetMoveUnitPerPulse(i, 0.25, 1);

            CAXM.AxmMotSetMinVel(i, 1);
            CAXM.AxmMotSetMaxVel(i, 1000000);

            // Encoder Setting
            if (i != 0)
                CAXM.AxmMotSetPulseOutMethod(i, (uint)AXT_MOTION_PULSE_OUTPUT.TwoCcwCwHigh);
            else
                CAXM.AxmMotSetPulseOutMethod(i, (uint)AXT_MOTION_PULSE_OUTPUT.TwoCwCcwHigh);

            if (i != 0)
                CAXM.AxmMotSetEncInputMethod(i, (uint)AXT_MOTION_EXTERNAL_COUNTER_INPUT.ReverseSqr4Mode);
            else
                CAXM.AxmMotSetEncInputMethod(i, (uint)AXT_MOTION_EXTERNAL_COUNTER_INPUT.ObverseSqr4Mode);

            // motion profile mode setting
            CAXM.AxmMotSetProfileMode(i, (uint)AXT_MOTION_PROFILE_MODE.SYM_S_CURVE_MODE);
        }
        bConnected = true;

        return 0;
    }

    public int Jog(int nAxisNo, double dVel, double dAccel, double dDecel)
    {
        return (int)CAXM.AxmMoveVel(nAxisNo, dVel, dAccel, dDecel);
    }

    public int Move(int nAxisNo, double fPos, double fVelocity, double fAcceleration, double fDeceleration)
    {
        return (int)CAXM.AxmMoveStartPos(nAxisNo, fPos, fVelocity, fAcceleration, fDeceleration);
    }

    public int MoveREL(int nAxisNo, double fPos, double fVelocity, double fAcceleration, double fDeceleration)
    {
        throw new NotImplementedException();
    }

    public int ServoOFF(int nAxisNo)
    {
        return  (int)CAXM.AxmSignalServoOn(nAxisNo, 0);
    }

    public int ServoON(int nAxisNo)
    { 
        int nRet = (int)CAXM.AxmSignalServoOn(nAxisNo, 1);

        System.Threading.Thread.Sleep(50);
        double fPos = GetActPosition(nAxisNo);

        CAXM.AxmStatusSetCmdPos(nAxisNo, fPos);
        return nRet;
    }

    public int Stop(int nAxisNo)
    {
        return (int)CAXM.AxmMoveSStop(nAxisNo);
    }
}
