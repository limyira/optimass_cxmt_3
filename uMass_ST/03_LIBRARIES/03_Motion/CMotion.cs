using System;
using System.Runtime.InteropServices;
using System.IO;
using System.Threading;

using uMass_ST.Definitions;
using uMass_ST.Utilities;
using uMass_ST.Libraries.Motion;

namespace uMass_ST.Libraries
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]

    public class MOTION_PARAM
    {
        public double fCommandUnit;
        public double fPositionSpeed;
        public double fJogSpeed;
        public double fHomeSpeed;
        public double fPositiveLimit;
        public double fNegativeLimit;
        public double fHomeOffset;
    }

    public struct MOTION_STATUS
    {
        public int nRtn;

        public bool bOriginSensor;
        public bool bPositiveLimit;
        public bool bNegativeLimit;

        public bool bError;
        public bool bServoOn;

        public bool bReturning;
        public bool bReturningOk;
        public bool bReturningError;

        public bool bMoving;
        public bool bInPosition;

        public bool bConnected;
    }

    public enum AXIS
    {
        MLC_Z,
        MLC_C1,
        MLC_C2,

        MAX,
    }

    public struct POSITION_MOTION
    {
        public double Mlc_Z;
        public double Mlc_C1;
        public double Mlc_C2;

        public POSITION_MOTION(double fMlcZ, double fMlc_C1, double fMlc_C2)
        {
            Mlc_Z = fMlcZ;
            Mlc_C1 = fMlc_C1;
            Mlc_C2 = fMlc_C2;

            Mlc_Z = Math.Round(fMlcZ, 4);
            Mlc_C1 = Math.Round(fMlc_C1, 4);
            Mlc_C2 = Math.Round(fMlc_C2, 4);
        }

        public POSITION_MOTION(string str)
        {
            Mlc_Z = Mlc_C1 = Mlc_C2 = 0;
            var line = str.Split(',');
            if (line.Length == 3)
            {
                Mlc_Z = Convert.ToDouble(line[1]);
                Mlc_C1 = Convert.ToDouble(line[2]);
                Mlc_C2 = Convert.ToDouble(line[3]);
            }
        }

        public override string ToString()
        {
            return string.Format("{0},{1},{2}", Mlc_Z, Mlc_C1, Mlc_C2);
        }

        public void Copy(POSITION_MOTION srcPos)
        {
            this.Mlc_Z = srcPos.Mlc_Z;
            this.Mlc_C1 = srcPos.Mlc_C1;
            this.Mlc_C2 = srcPos.Mlc_C2;
        }
    }

    public class CMotion
    {
        #region <Defines>
        #endregion </Defines>

        public MOTION_PARAM[] m_MotionParam { get; set; }

        public bool IsDeviceOpened { set; get; }

        public bool IsInitialized { set; get; }

        public string ErrorDescription { set; get; }

        public bool[] IsRunning { set; get; }

        iMotion m_iMotion;
        CAXT m_pAXT;

        string m_strParamName;

        public int HOMMING_TIMEOUT = 60000;
        public int POSITION_TIMEOUT = 3000;

        public CMotion()
        {
            IsDeviceOpened = false;
            IsInitialized = false;

            m_pAXT = new CAXT();

            m_MotionParam = new MOTION_PARAM[(int)AXIS.MAX];
            for (int i = 0; i < (int)AXIS.MAX; i++)
                m_MotionParam[i] = new MOTION_PARAM();

            InitializeIni();

            IsRunning = new bool[(int)MEASUREMENT_ID.MAX];
            ErrorDescription = "";
        }

        #region <Configuration file>
        private void InitializeIni()
        {
            m_strParamName = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_MACHINE_FOLDER + DEF_MACHINE._FILE_SETUP_FOLDER + "Motion.ini";
        }

        public void LoadMotorParam()
        {
            //m_strFileName = strFileName;
            if (!File.Exists(m_strParamName))
            {
                for (int i = 0; i < (int)AXIS.MAX; i++)
                {
                    m_MotionParam[i].fPositionSpeed = 50.0F;
                    m_MotionParam[i].fJogSpeed = 10.0F;
                    m_MotionParam[i].fHomeSpeed = 10.0F;
                    m_MotionParam[i].fHomeOffset = 0.0F;
                    m_MotionParam[i].fPositiveLimit = 100.0F;
                    m_MotionParam[i].fNegativeLimit = 0.0F;
                    CAXM.AxmSignalSetSoftLimit(i, 1, 0, 0, m_MotionParam[i].fPositiveLimit / m_MotionParam[i].fCommandUnit, m_MotionParam[i].fNegativeLimit / m_MotionParam[i].fCommandUnit);
                }
                SaveMotorParam();
            }
            else
            {
                int nServoNo = 0;

                using (FileStream fs = File.Open(m_strParamName, FileMode.Open, FileAccess.Read))
                {
                    byte[] buffer = new byte[Marshal.SizeOf(m_MotionParam[nServoNo])];

                    while (fs.Read(buffer, 0, buffer.Length) > 0)
                    {
                        MOTION_PARAM param = (MOTION_PARAM)ByteToStruct(buffer, typeof(MOTION_PARAM));
                        m_MotionParam[nServoNo] = param;
                        CAXM.AxmSignalSetSoftLimit(nServoNo, 1, 0, 0, m_MotionParam[nServoNo].fPositiveLimit / m_MotionParam[nServoNo].fCommandUnit, m_MotionParam[nServoNo].fNegativeLimit / m_MotionParam[nServoNo].fCommandUnit);
                        nServoNo++;
                        if ((int)AXIS.MAX == nServoNo)
                            break;
                    }
                    fs.Flush();
                    fs.Close();
                }
            }

            return;
        }

        // 서보 파라메타 값을 저장 한다.
        public void SaveMotorParam()
        {
            try
            {
                if (!File.Exists(m_strParamName))
                {
                    using (FileStream fs = File.Open(m_strParamName, FileMode.Create, FileAccess.Write, FileShare.None))
                    {
                        int nServoNo = 0;

                        for (int i = 0; i < (int)AXIS.MAX; i++)
                        {
                            byte[] buffer = StructToByte(m_MotionParam[nServoNo]);

                            fs.Write(buffer, 0, buffer.Length);
                            CAXM.AxmSignalSetSoftLimit(nServoNo, 1, 0, 0, m_MotionParam[nServoNo].fPositiveLimit / m_MotionParam[nServoNo].fCommandUnit, m_MotionParam[nServoNo].fNegativeLimit / m_MotionParam[nServoNo].fCommandUnit);
                            nServoNo++;
                        }
                        fs.Flush();
                        fs.Close();
                    }
                }
                else
                {
                    using (FileStream fs = File.Open(m_strParamName, FileMode.Open, FileAccess.Write, FileShare.None))
                    {
                        int nServoNo = 0;

                        for (int i = 0; i < (int)AXIS.MAX; i++)
                        {
                            byte[] buffer = StructToByte(m_MotionParam[nServoNo]);

                            fs.Write(buffer, 0, buffer.Length);
                            CAXM.AxmSignalSetSoftLimit(nServoNo, 1, 0, 0, m_MotionParam[nServoNo].fPositiveLimit / m_MotionParam[nServoNo].fCommandUnit, m_MotionParam[nServoNo].fNegativeLimit / m_MotionParam[nServoNo].fCommandUnit);
                            nServoNo++;
                        }
                        fs.Flush();
                        fs.Close();
                    }
                }
            }
            catch
            {
            }
        }
        #endregion </Configuration file>

        public int OpenController()
        {
            int nRet = 0;
            IsDeviceOpened = false;
            IsInitialized = false;

            for (int i = 0; i < (int)MEASUREMENT_ID.MAX; i++)
                IsRunning[i] = false;

            if (CAXL.AxlIsOpened() == (int)AXT_BOOLEAN.FALSE)
            {
                nRet = m_pAXT.Init();

                if (nRet != 0)
                    return nRet;
            }

            IsDeviceOpened = true;
            return 0;
        }

        public void Close()
        {
            m_pAXT.Close();
            CAXL.AxlOpen(7);
            IsDeviceOpened = false;
            IsInitialized = false;
        }

        void SetController(AXIS nAxisNo)
        {
            m_iMotion = m_pAXT;
        }

        public int ServoON(AXIS nAxisNo)
        {
            SetController(nAxisNo);
            return m_iMotion.ServoON((int)nAxisNo);
        }

        public int ServoOFF(AXIS nAxisNo)
        {
            SetController(nAxisNo);
            return m_iMotion.ServoOFF((int)nAxisNo);
        }

        public int AlarmReset(AXIS nAxisNo)
        {
            SetController(nAxisNo);
            return m_iMotion.AlarmReset((int)nAxisNo);
        }

        public double GetActPosition(AXIS nAxisNo)
        {
            SetController(nAxisNo);

            double fPos = m_iMotion.GetActPosition((int)nAxisNo);
            return fPos * m_MotionParam[(int)nAxisNo].fCommandUnit;
        }

        public double GetCmdPosition(AXIS nAxisNo)
        {
            SetController(nAxisNo);

            double fPos = m_iMotion.GetCmdPosition((int)nAxisNo);
            return fPos * m_MotionParam[(int)nAxisNo].fCommandUnit;
        }

        public int ClearPosition(AXIS nAxisNo, double fPosition)
        {
            SetController(nAxisNo);

            double fPos = fPosition * m_MotionParam[(int)nAxisNo].fCommandUnit;
            return m_iMotion.ClearPosition((int)nAxisNo, fPosition);
        }

        public MOTION_STATUS GetMotorStatus(AXIS nAxisNo)
        {
            SetController(nAxisNo);

            return m_iMotion.GetMotorStatus((int)nAxisNo);
        }

        public int Stop(AXIS nAxisNo)
        {
            SetController(nAxisNo);

            return m_iMotion.Stop((int)nAxisNo);
        }

        public int EStop(AXIS nAxisNo)
        {
            SetController(nAxisNo);

            return m_iMotion.EStop((int)nAxisNo);
        }

        public void StopAll()
        {
            for (AXIS i = 0; i < AXIS.MAX; i++)
                Stop(i);
        }

        public int Homming(AXIS nAxisNo)
        {
            double fHomeSpeed = m_MotionParam[(int)nAxisNo].fHomeSpeed / m_MotionParam[(int)nAxisNo].fCommandUnit;
            double fHomeOffet = m_MotionParam[(int)nAxisNo].fHomeOffset / m_MotionParam[(int)nAxisNo].fCommandUnit;

            SetController(nAxisNo);

            return m_iMotion.Homming((int)nAxisNo, fHomeSpeed, fHomeOffet);
        }

        private int Move(AXIS nAxisNo, double fPos, double fVel)
        {
            return Move(nAxisNo, fPos, fVel, 0, 0);
        }

        private int Move(AXIS nAxisNo, double fPos)
        {
            return Move(nAxisNo, fPos, 0, 0, 0);
        }

        private int Move(AXIS nAxisNo, double fPos, double fVel, double _fAcc, double _fDec)
        {
            if (m_MotionParam[(int)nAxisNo].fCommandUnit == 0)
                return -1;

            fVel = fVel == 0 ? m_MotionParam[(int)nAxisNo].fPositionSpeed : fVel;

            double fVelocity = fVel / m_MotionParam[(int)nAxisNo].fCommandUnit;
            double fPosition = fPos;

            if (fPosition > m_MotionParam[(int)nAxisNo].fPositiveLimit)
                return -2;
            if (fPosition < m_MotionParam[(int)nAxisNo].fNegativeLimit)
                return -3;

            fPos = fPosition / m_MotionParam[(int)nAxisNo].fCommandUnit;

            double fAcc = _fAcc / m_MotionParam[(int)nAxisNo].fCommandUnit;
            double fDec = _fDec / m_MotionParam[(int)nAxisNo].fCommandUnit;

            if (_fDec <= 0 || _fAcc < 0)
            {
                fAcc = fVelocity;
                fDec = fVelocity / 2;
            }

            SetController(nAxisNo);

            return m_iMotion.Move((int)nAxisNo, fPos, fVelocity, fAcc, fDec);
        }

        public int Jog(AXIS nAxisNo, bool bPositiveDir, double fVelocity)
        {
            double fVel;

            fVel = fVelocity <= 0 ? m_MotionParam[(int)nAxisNo].fJogSpeed / m_MotionParam[(int)nAxisNo].fCommandUnit : fVelocity / m_MotionParam[(int)nAxisNo].fCommandUnit;

            return m_iMotion.Jog((int)nAxisNo, bPositiveDir ? fVel : -fVel, fVel * 2, fVel * 2);
        }

        public int MoveREL(AXIS nAxisNo, double fPos)
        {
            if (m_MotionParam[(int)nAxisNo].fCommandUnit == 0)
                return -1;

            double fVel = m_MotionParam[(int)nAxisNo].fPositionSpeed;

            double fVelocity = fVel / m_MotionParam[(int)nAxisNo].fCommandUnit;
            double fPosition = GetActPosition(nAxisNo) + fPos;

            if (fPosition > m_MotionParam[(int)nAxisNo].fPositiveLimit)
                return -2;
            if (fPosition < m_MotionParam[(int)nAxisNo].fNegativeLimit)
                return -3;

            double fAcc = fVelocity;
            double fDec = fVelocity;

            SetController(nAxisNo);

            return m_iMotion.MoveREL((int)nAxisNo, fPos, fVelocity, fAcc, fDec);
        }

        //public bool GetMoveReady(AXIS nAxisNo)
        //{
        //    MOTION_STATUS status = GetMotorStatus(nAxisNo);
        //    return (status.bServoOn && !status.bError && !status.bMoving && status.bInPosition && status.bReturningOk);
        //}

        public bool GetAxisReady(AXIS nAxisNo)
        {
            MOTION_STATUS status = GetMotorStatus(nAxisNo);
            return (status.bServoOn && !status.bError && !status.bMoving && status.bInPosition);
        }

        public static object ByteToStruct(byte[] data, Type type)
        {
            var buff = Marshal.AllocHGlobal(data.Length); // 배열의 크기만큼 비관리 메모리 영역에 메모리를 할당한다.
            Marshal.Copy(data, 0, buff, data.Length); // 배열에 저장된 데이터를 위에서 할당한 메모리 영역에 복사한다.
            object obj = Marshal.PtrToStructure(buff, type); // 복사된 데이터를 구조체 객체로 변환한다.
            Marshal.FreeHGlobal(buff); // 비관리 메모리 영역에 할당했던 메모리를 해제함

            if (Marshal.SizeOf(obj) != data.Length)// (((PACKET_DATA)obj).TotalBytes != data.Length) // 구조체와 원래의 데이터의 크기 비교
                return null; // 크기가 다르면 null 리턴

            return obj; // 구조체 리턴
        }

        public static byte[] StructToByte(object obj)
        {
            int datasize = Marshal.SizeOf(obj);
            var ptr = Marshal.AllocHGlobal(datasize);
            Marshal.StructureToPtr(obj, ptr, false);

            byte[] buffer = new byte[datasize]; // 구조체가 복사될 배열

            Marshal.Copy(ptr, buffer, 0, datasize);
            Marshal.FreeHGlobal(ptr);

            return buffer;
        }

        public ErrCodeMotion Homming()
        {
            IsInitialized = false;

            for (int i = 0; i < (int)MEASUREMENT_ID.MAX; i++)
                IsRunning[i] = true;

            ErrCodeMotion nRet = 0;

            MOTION_STATUS status, status1, status2;

            for (AXIS i = 0; i < AXIS.MAX; i++)
            {
                ServoOFF(i);
                AlarmReset(i);
            }

            Thread.Sleep(100);

            for (AXIS i = 0; i < AXIS.MAX; i++)
            {
                ServoON(i);
            }

            var error = JogToLimit(AXIS.MLC_C1, false);
            if (error == ErrCodeMotion.NONE)
                Homming(AXIS.MLC_C1);

            Thread.Sleep(100);
            var error1 = JogToLimit(AXIS.MLC_C2, false);
            if (error1 == ErrCodeMotion.NONE)
                Homming(AXIS.MLC_C2);

            var uiTick = Win32.GetTickCount();

            while (true)
            {
                status = GetMotorStatus(AXIS.MLC_C1);
                status1 = GetMotorStatus(AXIS.MLC_C2);

                if (status.bError)
                {
                    Stop(AXIS.MLC_C1);
                    nRet = ErrCodeMotion.SERVO_ALARM_MLC_C1;
                    OnAlarm(nRet);
                    IsInitialized = false;
                    goto END;
                }
                else if (status1.bError)
                {
                    Stop(AXIS.MLC_C2);
                    nRet = ErrCodeMotion.SERVO_ALARM_MLC_C2;
                    OnAlarm(nRet);
                    IsInitialized = false;
                    goto END;
                }
                else if (status.bReturningOk && status1.bReturningOk)
                    break;
                else if (Win32.GetTickCount() - uiTick > HOMMING_TIMEOUT)
                {
                    Stop(AXIS.MLC_C1);
                    Stop(AXIS.MLC_C2);
                    nRet = ErrCodeMotion.HOMMING_TIMEOUT_SERVO;
                    OnAlarm(nRet);
                    IsInitialized = false;
                    goto END;
                }
            }
            var error2 = JogToLimit(AXIS.MLC_Z, false);
            if (error2 == ErrCodeMotion.NONE)
                Homming(AXIS.MLC_Z);

            uiTick = Win32.GetTickCount();

            while (true)
            {
                status2 = GetMotorStatus(AXIS.MLC_Z);

                if (status2.bError)
                {
                    Stop(AXIS.MLC_Z);
                    nRet = ErrCodeMotion.SERVO_ALARM_MLC_Z;
                    OnAlarm(nRet);
                    IsInitialized = false;
                    goto END;
                }
                else if (status2.bReturningOk)
                    break;
                else if (Win32.GetTickCount() - uiTick > HOMMING_TIMEOUT)
                {
                    Stop(AXIS.MLC_Z);
                    nRet = ErrCodeMotion.HOMMING_TIMEOUT_SERVO;
                    OnAlarm(nRet);
                    IsInitialized = false;
                    goto END;
                }
            }

            IsInitialized = true;

            END:
            for (int i = 0; i < (int)MEASUREMENT_ID.MAX; i++)
                IsRunning[i] = false;

            return nRet;
        }

        public ErrCodeMotion GetMoveReadyAll()
        {
            MOTION_STATUS status1, status2, status3;
            status1 = GetMotorStatus(AXIS.MLC_Z);
            status2 = GetMotorStatus(AXIS.MLC_C1);
            status3 = GetMotorStatus(AXIS.MLC_C2);

            if (status1.bInPosition && !status1.bMoving && status1.bServoOn && !status1.bError &&
                status2.bInPosition && !status2.bMoving && status2.bServoOn && !status2.bError &&
                status3.bInPosition && !status3.bMoving && status3.bServoOn && !status3.bError)
                return ErrCodeMotion.NONE;
            else if (status1.bError || status2.bError || status3.bError)
            {
                if (status1.bError)
                    return ErrCodeMotion.SERVO_ALARM_MLC_Z;

                if (status2.bError)
                    return ErrCodeMotion.SERVO_ALARM_MLC_C1;

                if (status3.bError)
                    return ErrCodeMotion.SERVO_ALARM_MLC_C2;
            }

            return ErrCodeMotion.MOTION_NOT_READY;
        }

        public ErrCodeMotion GetMoveReady(AXIS nAxisNo)
        {
            MOTION_STATUS status;
            status = GetMotorStatus(nAxisNo);

            if (status.bInPosition && !status.bMoving && status.bServoOn && !status.bError)
                return ErrCodeMotion.NONE;
            else if (status.bError)
            {
                if (nAxisNo == AXIS.MLC_Z)
                {
                    if (status.bError)
                        return ErrCodeMotion.SERVO_ALARM_MLC_Z;
                }

                if (nAxisNo == AXIS.MLC_C1)
                {
                    if (status.bError)
                        return ErrCodeMotion.SERVO_ALARM_MLC_C1;
                }

                if (nAxisNo == AXIS.MLC_C2)
                {
                    if (status.bError)
                        return ErrCodeMotion.SERVO_ALARM_MLC_C2;
                }
            }

            return ErrCodeMotion.MOTION_NOT_READY;
        }

        public ErrCodeMotion MovePositionCheck(AXIS nAxisNo, double fPos)
        {
            if (!IsInitialized)
                return ErrCodeMotion.MOTION_NOT_READY;

            ErrCodeMotion err;
            double fActPos = GetActPosition(nAxisNo);
            fActPos = Math.Round(fActPos, 1);
            fPos = Math.Round(fPos, 1);

            if (fPos != fActPos)
                MoveREL(nAxisNo, fPos - fActPos);
            else
                return ErrCodeMotion.NONE;

            var uiTick = Win32.GetTickCount();

            while (true)
            {
                err = GetMoveReadyAll();

                if (err == ErrCodeMotion.NONE)
                    break;
                else if (err != ErrCodeMotion.MOTION_NOT_READY)
                {
                    OnAlarm(err);
                    return err;
                }

                if (Win32.GetTickCount() - uiTick > POSITION_TIMEOUT)
                {
                    Stop(nAxisNo);
                    OnAlarm(ErrCodeMotion.SERVO_MOVE_TIMEOUT);
                    return ErrCodeMotion.SERVO_MOVE_TIMEOUT;
                }
            }

            Thread.Sleep(100);
            return ErrCodeMotion.MOTION_NOT_READY;
        }

        public ErrCodeMotion MoveToMlcZ(double posZ, double speed, double acc, double dec, int timeout)
        {
            IsRunning[(int)MEASUREMENT_ID.MLC] = true;

            if (!IsInitialized)
                return ErrCodeMotion.MOTION_NOT_READY;

            ErrCodeMotion err;

            var uiTick = Win32.GetTickCount();

            while (true)
            {
                err = GetMoveReady(AXIS.MLC_Z);

                if (err == ErrCodeMotion.NONE)
                    break;

                if (Win32.GetTickCount() - uiTick > (timeout * 1000))
                {
                    Stop(AXIS.MLC_Z);
                    OnAlarm(ErrCodeMotion.SERVO_NOT_READY_MLC_Z);
                    return ErrCodeMotion.SERVO_NOT_READY_MLC_Z;
                }
            }

            Move(AXIS.MLC_Z, posZ, speed, acc, dec);

            uiTick = Win32.GetTickCount();

            while (true)
            {
                err = GetMoveReady(AXIS.MLC_Z);

                if (err == ErrCodeMotion.NONE)
                    break;
                else if (err != ErrCodeMotion.MOTION_NOT_READY)
                {
                    OnAlarm(err);
                    return err;
                }

                if (Win32.GetTickCount() - uiTick > (timeout * 1000))
                {
                    Stop(AXIS.MLC_Z);
                    OnAlarm(ErrCodeMotion.SERVO_MOVE_TIMEOUT_MLC_Z);
                    return ErrCodeMotion.SERVO_MOVE_TIMEOUT_MLC_Z;
                }
            }

            IsRunning[(int)MEASUREMENT_ID.MLC] = false;

            return ErrCodeMotion.NONE;
        }
        public ErrCodeMotion JogToLimit(AXIS nAxisNo, bool dirPositive)
        {
            MOTION_STATUS status = new MOTION_STATUS();

            var uiTick = Win32.GetTickCount();

            while (true)
            {
                Jog(nAxisNo, dirPositive, m_MotionParam[0].fJogSpeed);
                uint nRtn;
                uint dwStatus1 = 0;
                uint dwStatus2 = 0;

                status.nRtn = 0;

                nRtn = CAXM.AxmSignalReadLimit((int)nAxisNo, ref dwStatus1, ref dwStatus2);

                status.bPositiveLimit = nRtn == (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS ? Convert.ToBoolean(dwStatus1) : true;
                status.bNegativeLimit = nRtn == (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS ? Convert.ToBoolean(dwStatus2) : true;

                if (Win32.GetTickCount() - uiTick > 30000)
                {
                    Stop(nAxisNo);
                    if (nAxisNo == AXIS.MLC_C1)
                    {
                        OnAlarm(ErrCodeMotion.SERVO_MOVE_TIMEOUT_MLC_C1);
                        return ErrCodeMotion.SERVO_MOVE_TIMEOUT_MLC_C1;
                    }
                    else if (nAxisNo == AXIS.MLC_C2)
                    {
                        OnAlarm(ErrCodeMotion.SERVO_MOVE_TIMEOUT_MLC_C2);
                        return ErrCodeMotion.SERVO_MOVE_TIMEOUT_MLC_C2;
                    }
                    else if (nAxisNo == AXIS.MLC_Z)
                    {
                        OnAlarm(ErrCodeMotion.SERVO_MOVE_TIMEOUT_MLC_Z);
                        return ErrCodeMotion.SERVO_MOVE_TIMEOUT_MLC_Z;
                    }
                }

                if (dirPositive && status.bPositiveLimit) break;
                else if (!dirPositive && status.bNegativeLimit) break;
            }
            return ErrCodeMotion.NONE;
        }


        public ErrCodeMotion MoveToMlcCenteringX1(double posX1, double speed, double acc, double dec, int timeout)
        {
            IsRunning[(int)MEASUREMENT_ID.MLC] = true;

            if (!IsInitialized)
                return ErrCodeMotion.MOTION_NOT_READY;

            ErrCodeMotion err;

            var uiTick = Win32.GetTickCount();

            while (true)
            {
                err = GetMoveReady(AXIS.MLC_C1);

                if (err == ErrCodeMotion.NONE)
                    break;
                else if (err != ErrCodeMotion.MOTION_NOT_READY)
                {
                    OnAlarm(err);
                    return err;
                }

                if (Win32.GetTickCount() - uiTick > (timeout * 1000))
                {
                    Stop(AXIS.MLC_C1);
                    OnAlarm(ErrCodeMotion.SERVO_NOT_READY_MLC_C1);
                    return ErrCodeMotion.SERVO_NOT_READY_MLC_C1;
                }
            }

            Move(AXIS.MLC_C1, posX1, speed, acc, dec);

            uiTick = Win32.GetTickCount();

            while (true)
            {
                err = GetMoveReady(AXIS.MLC_C1);

                if (err == ErrCodeMotion.NONE)
                    break;
                else if (err != ErrCodeMotion.MOTION_NOT_READY)
                {
                    OnAlarm(err);
                    return err;
                }

                if (Win32.GetTickCount() - uiTick > (timeout * 1000))
                {
                    Stop(AXIS.MLC_C1);
                    OnAlarm(ErrCodeMotion.SERVO_MOVE_TIMEOUT_MLC_C1);
                    return ErrCodeMotion.SERVO_MOVE_TIMEOUT_MLC_C1;
                }
            }

            IsRunning[(int)MEASUREMENT_ID.MLC] = false;

            return ErrCodeMotion.NONE;
        }

        public ErrCodeMotion MoveToMlcCenteringX2(double posX2, double speed, double acc, double dec, int timeout)
        {
            IsRunning[(int)MEASUREMENT_ID.MLC] = true;

            if (!IsInitialized)
                return ErrCodeMotion.MOTION_NOT_READY;

            ErrCodeMotion err;

            var uiTick = Win32.GetTickCount();

            while (true)
            {
                err = GetMoveReady(AXIS.MLC_C2);

                if (err == ErrCodeMotion.NONE)
                    break;
                else if (err != ErrCodeMotion.MOTION_NOT_READY)
                {
                    OnAlarm(err);
                    return err;
                }

                if (Win32.GetTickCount() - uiTick > (timeout * 1000))
                {
                    Stop(AXIS.MLC_C2);
                    OnAlarm(ErrCodeMotion.SERVO_NOT_READY_MLC_C2);
                    return ErrCodeMotion.SERVO_NOT_READY_MLC_C2;
                }
            }

            Move(AXIS.MLC_C2, posX2, speed, acc, dec);

            uiTick = Win32.GetTickCount();

            while (true)
            {
                err = GetMoveReady(AXIS.MLC_C2);

                if (err == ErrCodeMotion.NONE)
                    break;
                else if (err != ErrCodeMotion.MOTION_NOT_READY)
                {
                    OnAlarm(err);
                    return err;
                }

                if (Win32.GetTickCount() - uiTick > (timeout * 1000))
                {
                    Stop(AXIS.MLC_C2);
                    OnAlarm(ErrCodeMotion.SERVO_MOVE_TIMEOUT_MLC_C2);
                    return ErrCodeMotion.SERVO_MOVE_TIMEOUT_MLC_C2;
                }
            }

            IsRunning[(int)MEASUREMENT_ID.MLC] = false;

            return ErrCodeMotion.NONE;
        }

        public ErrCodeMotion MoveToMlcCentering(double posX1, double posX2, double speedX1, double speedX2,
                                                double accX1, double accX2, double decX1, double decX2, int timeoutX1, int timeoutX2)
        {
            IsRunning[(int)MEASUREMENT_ID.MLC] = true;

            if (!IsInitialized)
                return ErrCodeMotion.MOTION_NOT_READY;

            ErrCodeMotion err;

            var uiTick = Win32.GetTickCount();

            while (true)
            {
                err = GetMoveReady(AXIS.MLC_C1);

                if (err == ErrCodeMotion.NONE)
                    break;
                else if (err != ErrCodeMotion.MOTION_NOT_READY)
                {
                    OnAlarm(err);
                    return err;
                }

                if (Win32.GetTickCount() - uiTick > (timeoutX1 * 1000))
                {
                    Stop(AXIS.MLC_C1);
                    OnAlarm(ErrCodeMotion.SERVO_NOT_READY_MLC_C1);
                    return ErrCodeMotion.SERVO_NOT_READY_MLC_C1;
                }
            }

            uiTick = Win32.GetTickCount();

            while (true)
            {
                err = GetMoveReady(AXIS.MLC_C2);

                if (err == ErrCodeMotion.NONE)
                    break;
                else if (err != ErrCodeMotion.MOTION_NOT_READY)
                {
                    OnAlarm(err);
                    return err;
                }

                if (Win32.GetTickCount() - uiTick > (timeoutX2 * 1000))
                {
                    Stop(AXIS.MLC_C2);
                    OnAlarm(ErrCodeMotion.SERVO_NOT_READY_MLC_C2);
                    return ErrCodeMotion.SERVO_NOT_READY_MLC_C2;
                }
            }

            Move(AXIS.MLC_C1, posX1, speedX1, accX1, decX1);
            Move(AXIS.MLC_C2, posX2, speedX2, accX2, decX2);

            uiTick = Win32.GetTickCount();

            while (true)
            {
                err = GetMoveReady(AXIS.MLC_C1);

                if (err == ErrCodeMotion.NONE)
                    break;
                else if (err != ErrCodeMotion.MOTION_NOT_READY)
                {
                    OnAlarm(err);
                    return err;
                }

                if (Win32.GetTickCount() - uiTick > (timeoutX1 * 1000))
                {
                    Stop(AXIS.MLC_C1);
                    OnAlarm(ErrCodeMotion.SERVO_MOVE_TIMEOUT_MLC_C1);
                    return ErrCodeMotion.SERVO_MOVE_TIMEOUT_MLC_C1;
                }
            }

            uiTick = Win32.GetTickCount();

            while (true)
            {
                err = GetMoveReady(AXIS.MLC_C2);

                if (err == ErrCodeMotion.NONE)
                    break;
                else if (err != ErrCodeMotion.MOTION_NOT_READY)
                {
                    OnAlarm(err);
                    return err;
                }

                if (Win32.GetTickCount() - uiTick > (timeoutX1 * 1000))
                {
                    Stop(AXIS.MLC_C2);
                    OnAlarm(ErrCodeMotion.SERVO_MOVE_TIMEOUT_MLC_C2);
                    return ErrCodeMotion.SERVO_MOVE_TIMEOUT_MLC_C2;
                }
            }

            IsRunning[(int)MEASUREMENT_ID.MLC] = false;

            return ErrCodeMotion.NONE;
        }

        public void OnAlarm(ErrCodeMotion err)
        {
            string strMsg = ERROR.GetString(err);
            ErrorDescription = strMsg;
        }
    }
}
