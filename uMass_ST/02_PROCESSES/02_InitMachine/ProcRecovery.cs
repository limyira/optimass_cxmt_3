using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

using uMass_ST.Forms;
using uMass_ST.Definitions;
using uMass_ST.Utilities;

using static uMass_ST.Utilities.Log;
using static uMass_ST.Definitions.RETURN_CODE;

namespace uMass_ST.Processes
{
    public class ProcessRecovery
    {
        #region <Defines>
        /// <summary>
        /// Recovery Sequence
        /// </summary>
        private enum RECOVERY_SEQUENCE : int
        {
            N000_Ready = 0,
            N000_Ready_Completed,
            N000_Ready_Failed,

            N050_Loadport_Left_Open = 50,
            N050_Loadport_Left_Open_Completed,
            N050_Loadport_Left_Open_Failed,

            N060_Loadport_Right_Open = 60,
            N060_Loadport_Right_Open_Completed,
            N060_Loadport_Right_Open_Failed,

            N070_Set_Robot_Speed = 70,
            N070_Set_Robot_Speed_Completed,
            N070_Set_Robot_Speed_Failed,

            N100_ArmUp_Put_Wafer = 100,
            N100_ArmUp_Put_Wafer_Completed,
            N100_ArmUp_Put_Wafer_Failed,

            N110_ArmDown_Put_Wafer = 110,
            N110_ArmDown_Put_Wafer_Completed,
            N110_ArmDown_Put_Wafer_Failed,

            N120_Mlc_Put_Wafer = 120,
            N120_Mlc_Put_Wafer_Completed,
            N120_Mlc_Put_Wafer_Failed,

            N130_Wbs1_Put_Wafer = 130,
            N130_Wbs1_Put_Wafer_Completed,
            N130_Wbs1_Put_Wafer_Failed,

            N140_Wbs2_Put_Wafer = 140,
            N140_Wbs2_Put_Wafer_Completed,
            N140_Wbs2_Put_Wafer_Failed,

            N200_Loadport_Left_Close = 200,
            N200_Loadport_Left_Close_Completed,
            N200_Loadport_Left_Close_Failed,

            N210_Loadport_Right_Close = 210,
            N210_Loadport_Right_Close_Completed,
            N210_Loadport_Right_Close_Failed,

            N220_Set_Robot_Speed = 220,
            N220_Set_Robot_Speed_Completed,
            N220_Set_Robot_Speed_Failed,

            N230_Mlc_Close_Cap = 230,
            N230_Mlc_Close_Cap_Completed,
            N230_Mlc_Close_Cap_Failed,

            N900_Recovery_Complete = 900,
            N990_Recovery_Error = 990,
            Nxx_Max,
        }
        #endregion </Defines>

        private ProcessMain _procMain;
        private ProcessDevice _procDevice;
        private FORM_RECOVERY _frmRecovery; // To display status in Form

        private Thread _threadRecovery;
        private RECOVERY_SEQUENCE _currRecoveryState;

        private string _strRecoveryMsg;
        private string[] _strMsgs;

        public bool IsMachineRecovery;
        private bool _isStopRecoveryThr;

        public ProcessRecovery(ProcessMain procMain)
        {
            _procMain = procMain;
            _procDevice = procMain.ProcDevice;

            InitializeProperties();
            InitializeMessages();
        }

        private void InitializeProperties()
        {
            _currRecoveryState = RECOVERY_SEQUENCE.N000_Ready;
            IsMachineRecovery = false;
            _strRecoveryMsg = string.Empty;
            _isStopRecoveryThr = true;
        }

        public void AssignRecoveryFormInstance(FORM_RECOVERY formRecovery)
        {
            _frmRecovery = formRecovery;
        }

        private void InitializeMessages()
        {
            _strMsgs = new string[(int)RECOVERY_SEQUENCE.Nxx_Max];

            _strMsgs[(int)RECOVERY_SEQUENCE.N000_Ready] = "Initializing object....";
            _strMsgs[(int)RECOVERY_SEQUENCE.N000_Ready_Completed] = "Init object completed.";
            _strMsgs[(int)RECOVERY_SEQUENCE.N000_Ready_Failed] = "Initialize is failed.";

            _strMsgs[(int)RECOVERY_SEQUENCE.N050_Loadport_Left_Open] = "Loadport Left Open ....";
            _strMsgs[(int)RECOVERY_SEQUENCE.N050_Loadport_Left_Open_Completed] = "Loadport Left Open  is completed.";
            _strMsgs[(int)RECOVERY_SEQUENCE.N050_Loadport_Left_Open_Failed] = "Loadport Left Open  is failed.";

            _strMsgs[(int)RECOVERY_SEQUENCE.N060_Loadport_Right_Open] = "Loadport Right Open  ....";
            _strMsgs[(int)RECOVERY_SEQUENCE.N060_Loadport_Right_Open_Completed] = "Loadport Right Open is completed.";
            _strMsgs[(int)RECOVERY_SEQUENCE.N060_Loadport_Right_Open_Failed] = "Loadport Right Open is failed.";

            _strMsgs[(int)RECOVERY_SEQUENCE.N070_Set_Robot_Speed] = "Set Robot Speed  ....";
            _strMsgs[(int)RECOVERY_SEQUENCE.N070_Set_Robot_Speed_Completed] = "Set Robot Speed is completed.";
            _strMsgs[(int)RECOVERY_SEQUENCE.N070_Set_Robot_Speed_Failed] = "Set Robot Speed is failed.";

            _strMsgs[(int)RECOVERY_SEQUENCE.N100_ArmUp_Put_Wafer] = "Arm Up Put Wafer ....";
            _strMsgs[(int)RECOVERY_SEQUENCE.N100_ArmUp_Put_Wafer_Completed] = "Arm Up Put Wafer is completed.";
            _strMsgs[(int)RECOVERY_SEQUENCE.N100_ArmUp_Put_Wafer_Failed] = "Arm Up Put Wafer is failed.";

            _strMsgs[(int)RECOVERY_SEQUENCE.N110_ArmDown_Put_Wafer] = "Arm Down Put Wafer ....";
            _strMsgs[(int)RECOVERY_SEQUENCE.N110_ArmDown_Put_Wafer_Completed] = "Arm Down Put Wafer is completed.";
            _strMsgs[(int)RECOVERY_SEQUENCE.N110_ArmDown_Put_Wafer_Failed] = "Arm Down Put Wafer is failed.";

            _strMsgs[(int)RECOVERY_SEQUENCE.N120_Mlc_Put_Wafer] = "MLC Put Wafer ....";
            _strMsgs[(int)RECOVERY_SEQUENCE.N120_Mlc_Put_Wafer_Completed] = "MLC Put Wafer is completed.";
            _strMsgs[(int)RECOVERY_SEQUENCE.N120_Mlc_Put_Wafer_Failed] = "MLC Put Wafer is failed.";

            _strMsgs[(int)RECOVERY_SEQUENCE.N130_Wbs1_Put_Wafer] = "WBS1 Put Wafer ....";
            _strMsgs[(int)RECOVERY_SEQUENCE.N130_Wbs1_Put_Wafer_Completed] = "WBS1 Put Wafer is completed.";
            _strMsgs[(int)RECOVERY_SEQUENCE.N130_Wbs1_Put_Wafer_Failed] = "WBS1 Put Wafer is failed.";

            _strMsgs[(int)RECOVERY_SEQUENCE.N140_Wbs2_Put_Wafer] = "WBS2 Put Wafer ....";
            _strMsgs[(int)RECOVERY_SEQUENCE.N140_Wbs2_Put_Wafer_Completed] = "WBS2 Put Wafer is completed.";
            _strMsgs[(int)RECOVERY_SEQUENCE.N140_Wbs2_Put_Wafer_Failed] = "WBS2 Put Wafer is failed.";

            _strMsgs[(int)RECOVERY_SEQUENCE.N200_Loadport_Left_Close] = "Loadport Left Close ....";
            _strMsgs[(int)RECOVERY_SEQUENCE.N200_Loadport_Left_Close_Completed] = "Loadport Left Close  is completed.";
            _strMsgs[(int)RECOVERY_SEQUENCE.N200_Loadport_Left_Close_Failed] = "Loadport Left Close  is failed.";

            _strMsgs[(int)RECOVERY_SEQUENCE.N210_Loadport_Right_Close] = "Loadport Right Close  ....";
            _strMsgs[(int)RECOVERY_SEQUENCE.N210_Loadport_Right_Close_Completed] = "Loadport Right Close is completed.";
            _strMsgs[(int)RECOVERY_SEQUENCE.N210_Loadport_Right_Close_Failed] = "Loadport Right Close is failed.";

            _strMsgs[(int)RECOVERY_SEQUENCE.N220_Set_Robot_Speed] = "Set Robot Speed  ....";
            _strMsgs[(int)RECOVERY_SEQUENCE.N220_Set_Robot_Speed_Completed] = "Set Robot Speed is completed.";
            _strMsgs[(int)RECOVERY_SEQUENCE.N220_Set_Robot_Speed_Failed] = "Set Robot Speed is failed.";

            _strMsgs[(int)RECOVERY_SEQUENCE.N230_Mlc_Close_Cap] = "Mlc Close Cap  ....";
            _strMsgs[(int)RECOVERY_SEQUENCE.N230_Mlc_Close_Cap_Completed] = "Mlc Close Cap is completed.";
            _strMsgs[(int)RECOVERY_SEQUENCE.N230_Mlc_Close_Cap_Failed] = "Mlc Close Cap is failed.";

            _strMsgs[(int)RECOVERY_SEQUENCE.N900_Recovery_Complete] = "Recovery Process is completed.";
            _strMsgs[(int)RECOVERY_SEQUENCE.N990_Recovery_Error] = "Recovery Process is failed";
        }

        private void WriteSeqMsg(RECOVERY_SEQUENCE recoveryState, IS_ERROR isErr)
        {
            if (isErr == IS_ERROR.TRUE)
            {
                WriteLog(_strMsgs[(int)recoveryState], TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                _frmRecovery.SetRunTimeMsg(_strMsgs[(int)recoveryState], Color.Red);
            }
            else
            {
                WriteLog(_strMsgs[(int)recoveryState], TYPE.SYSTEM, MSG_TYPE.WORK);
                _frmRecovery.SetRunTimeMsg(_strMsgs[(int)recoveryState], Color.Silver);
            }
        }

        private void WriteSeqMsg(string strMsg, IS_ERROR isErr)
        {
            if (isErr == IS_ERROR.TRUE)
            {
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                _frmRecovery.SetRunTimeMsg(strMsg, Color.Red);
            }
            else
            {
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WORK);
                _frmRecovery.SetRunTimeMsg(strMsg, Color.Silver);
            }
        }

        public void StartRunRecoveryMachine()
        {
            _threadRecovery = new Thread(new ThreadStart(ThreadRecoveryJob));
            _threadRecovery.Start();
            _threadRecovery.Name = "Recovery Thread";
            Thread.Sleep(100);

            var uiTick = Win32.GetTickCount();
            var TIME_OUT_SEND = 300000; // 300sec =  min 

            while (true)
            {
                if (Win32.GetTickCount() - uiTick > TIME_OUT_SEND)
                {
                    //set time out flag
                    var strMsg = "Timeout of Recovery Machine. Please restart machine!";
                    _frmRecovery.SetRunTimeMsg(strMsg, Color.Red);
                    WriteSeqMsg(strMsg, IS_ERROR.TRUE);
                    _currRecoveryState = RECOVERY_SEQUENCE.N990_Recovery_Error;
                    IsMachineRecovery = false;
                }

                if (_currRecoveryState == RECOVERY_SEQUENCE.N900_Recovery_Complete)
                {
                    IsMachineRecovery = true;
                    break;
                }

                if (_currRecoveryState == RECOVERY_SEQUENCE.N990_Recovery_Error)
                {
                    IsMachineRecovery = false;
                    break;
                }

                Thread.Sleep(10);
                Application.DoEvents();
            }
        }

        private void ThreadRecoveryJob()
        {
            var strMsg = string.Empty;
            _isStopRecoveryThr = false;
            var machineConfig = _procMain.ProcSetup.GetMachineConfig();

            while (!_isStopRecoveryThr)
            {
                Thread.Sleep(100);
                WriteSeqMsg(_currRecoveryState, IS_ERROR.FALSE);

                switch (_currRecoveryState)
                {
                    case RECOVERY_SEQUENCE.N000_Ready:
                        if (_procDevice.IsInitializedObjects)
                        {
                            WriteSeqMsg(RECOVERY_SEQUENCE.N000_Ready_Completed, IS_ERROR.FALSE);
                            _currRecoveryState = RECOVERY_SEQUENCE.N050_Loadport_Left_Open;
                        }
                        else
                        {
                            WriteSeqMsg(RECOVERY_SEQUENCE.N000_Ready_Failed, IS_ERROR.TRUE);
                            _currRecoveryState = RECOVERY_SEQUENCE.N990_Recovery_Error;
                        }
                        break;

                    case RECOVERY_SEQUENCE.N050_Loadport_Left_Open:
                        if (LoadportOpen(LOADPORT_ID.LEFT) == string.Empty)
                        {
                            WriteSeqMsg(RECOVERY_SEQUENCE.N050_Loadport_Left_Open_Completed, IS_ERROR.FALSE);
                            _currRecoveryState = RECOVERY_SEQUENCE.N060_Loadport_Right_Open;
                        }
                        else
                        {
                            WriteSeqMsg(RECOVERY_SEQUENCE.N050_Loadport_Left_Open_Failed, IS_ERROR.TRUE);
                            _currRecoveryState = RECOVERY_SEQUENCE.N990_Recovery_Error;
                        }
                        break;

                    case RECOVERY_SEQUENCE.N060_Loadport_Right_Open:
                        if (LoadportOpen(LOADPORT_ID.RIGHT) == string.Empty)
                        {
                            WriteSeqMsg(RECOVERY_SEQUENCE.N060_Loadport_Right_Open_Completed, IS_ERROR.FALSE);
                            _currRecoveryState = RECOVERY_SEQUENCE.N070_Set_Robot_Speed;
                        }
                        else
                        {
                            WriteSeqMsg(RECOVERY_SEQUENCE.N060_Loadport_Right_Open_Failed, IS_ERROR.TRUE);
                            _currRecoveryState = RECOVERY_SEQUENCE.N990_Recovery_Error;
                        }
                        break;

                    case RECOVERY_SEQUENCE.N070_Set_Robot_Speed:
                        if (_procDevice.SetSpeed((int)Enum.Parse(typeof(ROBOT_ARM_SPEED), _frmRecovery.strArmSpeed), (int)machineConfig.AwcSpeed) == _TRUE)
                        {
                            WriteSeqMsg(RECOVERY_SEQUENCE.N070_Set_Robot_Speed_Completed, IS_ERROR.FALSE);
                            _currRecoveryState = RECOVERY_SEQUENCE.N100_ArmUp_Put_Wafer;
                        }
                        else
                        {
                            WriteSeqMsg(_procDevice.ErrorDescription, IS_ERROR.TRUE);
                            WriteSeqMsg(RECOVERY_SEQUENCE.N070_Set_Robot_Speed_Failed, IS_ERROR.TRUE);
                            _currRecoveryState = RECOVERY_SEQUENCE.N990_Recovery_Error;
                        }
                        break;

                    case RECOVERY_SEQUENCE.N100_ArmUp_Put_Wafer:
                        if (ArmUpPutWafer() == string.Empty)
                        {
                            _frmRecovery.SetModuleInfo(MOVE_MODULE_ID.ARM_UP, true);
                            _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_UP, "NO_WAFER");
                            WriteSeqMsg(RECOVERY_SEQUENCE.N100_ArmUp_Put_Wafer_Completed, IS_ERROR.FALSE);
                            _currRecoveryState = RECOVERY_SEQUENCE.N110_ArmDown_Put_Wafer;
                        }
                        else
                        {
                            WriteSeqMsg(RECOVERY_SEQUENCE.N100_ArmUp_Put_Wafer_Failed, IS_ERROR.TRUE);
                            _currRecoveryState = RECOVERY_SEQUENCE.N990_Recovery_Error;
                        }
                        break;

                    case RECOVERY_SEQUENCE.N110_ArmDown_Put_Wafer:
                        if (ArmDownPutWafer() == string.Empty)
                        {
                            _frmRecovery.SetModuleInfo(MOVE_MODULE_ID.ARM_DOWN, true);
                            _procDevice.WriteRecovery(MOVE_MODULE_ID.ARM_DOWN, "NO_WAFER");
                            WriteSeqMsg(RECOVERY_SEQUENCE.N110_ArmDown_Put_Wafer_Completed, IS_ERROR.FALSE);
                            _currRecoveryState = RECOVERY_SEQUENCE.N120_Mlc_Put_Wafer;
                        }
                        else
                        {
                            WriteSeqMsg(RECOVERY_SEQUENCE.N110_ArmDown_Put_Wafer_Failed, IS_ERROR.TRUE);
                            _currRecoveryState = RECOVERY_SEQUENCE.N990_Recovery_Error;
                        }
                        break;

                    case RECOVERY_SEQUENCE.N120_Mlc_Put_Wafer:
                        if (MlcPutWafer() == string.Empty)
                        {
                            _frmRecovery.SetModuleInfo(MOVE_MODULE_ID.MLC, true);
                            _procDevice.WriteRecovery(MOVE_MODULE_ID.MLC, "NO_WAFER");
                            WriteSeqMsg(RECOVERY_SEQUENCE.N120_Mlc_Put_Wafer_Completed, IS_ERROR.FALSE);
                            _currRecoveryState = RECOVERY_SEQUENCE.N130_Wbs1_Put_Wafer;
                        }
                        else
                        {
                            WriteSeqMsg(RECOVERY_SEQUENCE.N120_Mlc_Put_Wafer_Failed, IS_ERROR.TRUE);
                            _currRecoveryState = RECOVERY_SEQUENCE.N990_Recovery_Error;
                        }
                        break;

                    case RECOVERY_SEQUENCE.N130_Wbs1_Put_Wafer:
                        if (Wbs1PutWafer() == string.Empty)
                        {
                            _frmRecovery.SetModuleInfo(MOVE_MODULE_ID.WBS1, true);
                            _procDevice.WriteRecovery(MOVE_MODULE_ID.WBS1, "NO_WAFER");
                            WriteSeqMsg(RECOVERY_SEQUENCE.N130_Wbs1_Put_Wafer_Completed, IS_ERROR.FALSE);
                            _currRecoveryState = RECOVERY_SEQUENCE.N140_Wbs2_Put_Wafer;
                        }
                        else
                        {
                            WriteSeqMsg(RECOVERY_SEQUENCE.N130_Wbs1_Put_Wafer_Failed, IS_ERROR.TRUE);
                            _currRecoveryState = RECOVERY_SEQUENCE.N990_Recovery_Error;
                        }
                        break;

                    case RECOVERY_SEQUENCE.N140_Wbs2_Put_Wafer:
                        if (Wbs2PutWafer() == string.Empty)
                        {
                            _frmRecovery.SetModuleInfo(MOVE_MODULE_ID.WBS2, true);
                            _procDevice.WriteRecovery(MOVE_MODULE_ID.WBS2, "NO_WAFER");
                            WriteSeqMsg(RECOVERY_SEQUENCE.N140_Wbs2_Put_Wafer_Completed, IS_ERROR.FALSE);
                            _currRecoveryState = RECOVERY_SEQUENCE.N200_Loadport_Left_Close;
                        }
                        else
                        {
                            WriteSeqMsg(RECOVERY_SEQUENCE.N140_Wbs2_Put_Wafer_Failed, IS_ERROR.TRUE);
                            _currRecoveryState = RECOVERY_SEQUENCE.N990_Recovery_Error;
                        }
                        break;

                    case RECOVERY_SEQUENCE.N200_Loadport_Left_Close:
                        if (LoadportClose(LOADPORT_ID.LEFT) == string.Empty)
                        {
                            WriteSeqMsg(RECOVERY_SEQUENCE.N200_Loadport_Left_Close_Completed, IS_ERROR.FALSE);
                            _currRecoveryState = RECOVERY_SEQUENCE.N210_Loadport_Right_Close;
                        }
                        else
                        {
                            WriteSeqMsg(RECOVERY_SEQUENCE.N200_Loadport_Left_Close_Failed, IS_ERROR.TRUE);
                            _currRecoveryState = RECOVERY_SEQUENCE.N990_Recovery_Error;
                        }
                        break;

                    case RECOVERY_SEQUENCE.N210_Loadport_Right_Close:
                        if (LoadportClose(LOADPORT_ID.RIGHT) == string.Empty)
                        {
                            WriteSeqMsg(RECOVERY_SEQUENCE.N210_Loadport_Right_Close_Completed, IS_ERROR.FALSE);
                            _currRecoveryState = RECOVERY_SEQUENCE.N220_Set_Robot_Speed;
                        }
                        else
                        {
                            WriteSeqMsg(RECOVERY_SEQUENCE.N210_Loadport_Right_Close_Failed, IS_ERROR.TRUE);
                            _currRecoveryState = RECOVERY_SEQUENCE.N990_Recovery_Error;
                        }
                        break;

                    case RECOVERY_SEQUENCE.N220_Set_Robot_Speed:
                        if (_procDevice.SetSpeed((int)machineConfig.MoveSpeed, (int)machineConfig.AwcSpeed) == _TRUE)
                        {
                            WriteSeqMsg(RECOVERY_SEQUENCE.N220_Set_Robot_Speed_Completed, IS_ERROR.FALSE);
                            _currRecoveryState = RECOVERY_SEQUENCE.N230_Mlc_Close_Cap;
                        }
                        else
                        {
                            WriteSeqMsg(_procDevice.ErrorDescription, IS_ERROR.TRUE);
                            WriteSeqMsg(RECOVERY_SEQUENCE.N220_Set_Robot_Speed_Failed, IS_ERROR.TRUE);
                            _currRecoveryState = RECOVERY_SEQUENCE.N990_Recovery_Error;
                        }
                        break;

                    case RECOVERY_SEQUENCE.N230_Mlc_Close_Cap:
                        if (_procDevice.MoveMlcCloseZ(machineConfig.MotionMlcCapClosePos, machineConfig.MotionMlcCapCloseSpeed, machineConfig.MotionMlcCapCloseAcc,
                                              machineConfig.MotionMlcCapCloseDec, machineConfig.MotionMlcCapCloseTimeout) == _TRUE)
                        {
                            WriteSeqMsg(RECOVERY_SEQUENCE.N230_Mlc_Close_Cap_Completed, IS_ERROR.FALSE);
                            _currRecoveryState = RECOVERY_SEQUENCE.N900_Recovery_Complete;
                        }
                        else
                        {
                            WriteSeqMsg(_procDevice.ErrorDescription, IS_ERROR.TRUE);
                            WriteSeqMsg(RECOVERY_SEQUENCE.N230_Mlc_Close_Cap_Failed, IS_ERROR.TRUE);
                            _currRecoveryState = RECOVERY_SEQUENCE.N990_Recovery_Error;
                        }
                        break;

                    case RECOVERY_SEQUENCE.N900_Recovery_Complete:
                        WriteSeqMsg(RECOVERY_SEQUENCE.N900_Recovery_Complete, IS_ERROR.FALSE);
                        _isStopRecoveryThr = true;
                        //_procMain.FormManual.BtnMlcCalibration_Click(null, null);
                        break;

                    case RECOVERY_SEQUENCE.N990_Recovery_Error:
                        WriteSeqMsg(RECOVERY_SEQUENCE.N990_Recovery_Error, IS_ERROR.TRUE);
                        _isStopRecoveryThr = true;
                        break;

                    case RECOVERY_SEQUENCE.Nxx_Max:
                        _isStopRecoveryThr = true;
                        break;
                }
            }
        }

        /// <summary>
        /// Recovery. stop funtion
        /// </summary>
        public void StopRecoveryMachine()
        {
            _isStopRecoveryThr = true;
            Thread.Sleep(10);

            try
            {
                //check thread
                if (_threadRecovery != null)
                    //stop old thread
                    _threadRecovery.Abort();
            }
            catch { }

            //clear resource
            _threadRecovery = null;
            //clear run flag

            //clear init. state
            _currRecoveryState = RECOVERY_SEQUENCE.N990_Recovery_Error;
            IsMachineRecovery = false;
        }

        private string LoadportOpen(LOADPORT_ID loadPortID)
        {
            string strMsg = string.Empty;

            if (loadPortID == LOADPORT_ID.LEFT)
            {
                for (int i = 0; i < _frmRecovery.strModuleText.Length; i++)
                {
                    string[] strSplit = _frmRecovery.strModuleText[i].Split('_');
                    if (strSplit[0] == "LEFT")
                    {
                        if (!_procDevice.LoadPortLeft.IsInititalized)
                        {
                            strMsg = "Please do initialize LoadPortLeft first.";
                            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                            return strMsg;
                        }

                        if (_procDevice.GetLeftLoadportStates() == LOADPORT_POS_STATES.LOADED)
                        {
                            strMsg = "Left Loadports are in Semi-Auto mode. Please do Unload first!";
                            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                            return strMsg;
                        }

                        if (_procDevice.DoLoadLpm(LOADPORT_ID.LEFT) == _FALSE || _procDevice.IsError)
                        {
                            WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                            return _procDevice.ErrorDescription;
                        }

                        return strMsg;
                    }
                }
            }
            else
            {
                for (int i = 0; i < _frmRecovery.strModuleText.Length; i++)
                {
                    string[] strSplit = _frmRecovery.strModuleText[i].Split('_');
                    if (strSplit[0] == "RIGHT")
                    {
                        if (!_procDevice.LoadPortRight.IsInititalized)
                        {
                            strMsg = "Please do initialize LoadPortRight first.";
                            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                            return strMsg;
                        }

                        if (_procDevice.GetRightLoadportStates() == LOADPORT_POS_STATES.LOADED)
                        {
                            strMsg = "Right Loadports are in Semi-Auto mode. Please do Unload first!";
                            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                            return strMsg;
                        }

                        if (_procDevice.DoLoadLpm(LOADPORT_ID.RIGHT) == _FALSE || _procDevice.IsError)
                        {
                            WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                            return _procDevice.ErrorDescription;
                        }

                        return strMsg;
                    }
                }
            }
            return strMsg;
        }

        private string LoadportClose(LOADPORT_ID loadPortID)
        {
            string strMsg = string.Empty;

            if (loadPortID == LOADPORT_ID.LEFT)
            {
                if (!_procDevice.LoadPortLeft.IsInititalized)
                {
                    strMsg = "Please do initialize LoadPortLeft first.";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                    return strMsg;
                }

                if (_procDevice.GetLeftLoadportStates() == LOADPORT_POS_STATES.LOADED)
                {
                    if (_procDevice.DoUnloadLpm(LOADPORT_ID.LEFT) == _FALSE || _procDevice.IsError)
                        return _procDevice.ErrorDescription;
                }

                return strMsg;
            }
            else
            {
                if (!_procDevice.LoadPortRight.IsInititalized)
                {
                    strMsg = "Please do initialize LoadPortRight first.";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                    return strMsg;
                }

                if (_procDevice.GetRightLoadportStates() == LOADPORT_POS_STATES.LOADED)
                {
                    if (_procDevice.DoUnloadLpm(LOADPORT_ID.RIGHT) == _FALSE || _procDevice.IsError)
                        return _procDevice.ErrorDescription;
                }

                return strMsg;
            }
        }

        private string ArmUpPutWafer()
        {
            string strMsg = string.Empty;

            if (!_procDevice.CheckOpenedADevice(DEVICE_MODULE_ID.ROBOT_ARM))
            {
                strMsg = "Robot arm comport is closed.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                WriteSeqMsg(RECOVERY_SEQUENCE.N100_ArmUp_Put_Wafer_Failed, IS_ERROR.TRUE);
                _currRecoveryState = RECOVERY_SEQUENCE.N990_Recovery_Error;
                return strMsg;
            }

            if (!_procDevice.RobotArm.IsInitialized)
            {
                strMsg = "Please do initialize Robot first.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                WriteSeqMsg(RECOVERY_SEQUENCE.N100_ArmUp_Put_Wafer_Failed, IS_ERROR.TRUE);
                _currRecoveryState = RECOVERY_SEQUENCE.N990_Recovery_Error;
                return strMsg;
            }

            string[] strSplit = _frmRecovery.strModuleText[0].Split('_');
            if (strSplit[0] == "LEFT")
            {
                if (_procDevice.GetLeftLoadportStates() != LOADPORT_POS_STATES.LOADED)
                {
                    strMsg = "Left Loadports are in Semi-Auto mode. Please do Load first!";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                    return strMsg;
                }

                if (CheckWaferInSlot(LOADPORT_ID.LEFT, Convert.ToInt32(strSplit[1])) == _FALSE)
                {
                    strMsg = "There is a wafer in slot: " + strSplit[1];
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                    return strMsg;
                }

                strMsg = "Robot arm is moving to Put Wafer to Loadport Left -Slot: " + strSplit[1].ToString();
                WriteLog(strMsg, TYPE.SYSTEM);
                strMsg = string.Empty;

                //Move robot command
                if (_procDevice.PutWaferToADest(ROBOT_STAGES_NAME.LOADPORT_LEFT, Convert.ToInt32(strSplit[1]), ROBOT_ARM_ID.UP, true) == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return _procDevice.ErrorDescription;
                }
            }
            else if (strSplit[0] == "RIGHT")
            {
                if (_procDevice.GetRightLoadportStates() != LOADPORT_POS_STATES.LOADED)
                {
                    strMsg = "Right Loadports are in Semi-Auto mode. Please do Load first!";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                    return strMsg;
                }

                if (CheckWaferInSlot(LOADPORT_ID.RIGHT, Convert.ToInt32(strSplit[1])) == _FALSE)
                {
                    strMsg = "There is a wafer in slot: " + strSplit[1];
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                    return strMsg;
                }

                strMsg = "Robot arm is moving to Put Wafer to Loadport Right -Slot: " + strSplit[1].ToString();
                WriteLog(strMsg, TYPE.SYSTEM);
                strMsg = string.Empty;

                //Move robot command
                if (_procDevice.PutWaferToADest(ROBOT_STAGES_NAME.LOADPORT_RIGHT, Convert.ToInt32(strSplit[1]), ROBOT_ARM_ID.UP, true) == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return _procDevice.ErrorDescription;
                }
            }
            else if (strSplit[0] == "CHECK")
            {
                if (_procDevice.MscGetReady() == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return _procDevice.ErrorDescription;
                }

                strMsg = "Robot arm is moving to Put Wafer to Msc";
                WriteLog(strMsg, TYPE.SYSTEM);
                strMsg = string.Empty;

                //Move robot command
                if (_procDevice.PutWaferToADest(ROBOT_STAGES_NAME.MEASUREMENT_MSC, 1, ROBOT_ARM_ID.UP, true) == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return _procDevice.ErrorDescription;
                }
                _frmRecovery.SetModuleInfo(MOVE_MODULE_ID.MSC, false);
                _procDevice.WriteRecovery(MOVE_MODULE_ID.MSC, "CHECK_WAFER");
            }
            return strMsg;
        }

        private string ArmDownPutWafer()
        {
            string strMsg = string.Empty;

            if (!_procDevice.CheckOpenedADevice(DEVICE_MODULE_ID.ROBOT_ARM))
            {
                strMsg = "Robot arm comport is closed.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                return strMsg;
            }

            if (!_procDevice.RobotArm.IsInitialized)
            {
                strMsg = "Please do initialize Robot first.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                return strMsg;
            }

            string[] strSplit = _frmRecovery.strModuleText[1].Split('_');
            if (strSplit[0] == "LEFT")
            {
                if (_procDevice.GetLeftLoadportStates() != LOADPORT_POS_STATES.LOADED)
                {
                    strMsg = "Left Loadports are in Semi-Auto mode. Please do Load first!";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                    return strMsg;
                }

                if (CheckWaferInSlot(LOADPORT_ID.LEFT, Convert.ToInt32(strSplit[1])) == _FALSE)
                {
                    strMsg = "There is a wafer in slot: " + strSplit[1];
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                    return strMsg;
                }

                strMsg = "Robot arm is moving to Put Wafer to Loadport Left -Slot: " + strSplit[1].ToString();
                WriteLog(strMsg, TYPE.SYSTEM);
                strMsg = string.Empty;

                //Move robot command
                if (_procDevice.PutWaferToADest(ROBOT_STAGES_NAME.LOADPORT_LEFT, Convert.ToInt32(strSplit[1]), ROBOT_ARM_ID.DOWN, true) == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return _procDevice.ErrorDescription;
                }
            }
            else if (strSplit[0] == "RIGHT")
            {
                if (_procDevice.GetRightLoadportStates() != LOADPORT_POS_STATES.LOADED)
                {
                    strMsg = "Right Loadports are in Semi-Auto mode. Please do Load first!";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                    return strMsg;
                }

                if (CheckWaferInSlot(LOADPORT_ID.RIGHT, Convert.ToInt32(strSplit[1])) == _FALSE)
                {
                    strMsg = "There is a wafer in slot: " + strSplit[1];
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                    return strMsg;
                }

                strMsg = "Robot arm is moving to Put Wafer to Loadport Right -Slot: " + strSplit[1].ToString();
                WriteLog(strMsg, TYPE.SYSTEM);
                strMsg = string.Empty;

                //Move robot command
                if (_procDevice.PutWaferToADest(ROBOT_STAGES_NAME.LOADPORT_RIGHT, Convert.ToInt32(strSplit[1]), ROBOT_ARM_ID.DOWN, true) == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return _procDevice.ErrorDescription;
                }
            }
            else if (strSplit[0] == "CHECK")
            {
                if (_procDevice.MscGetReady() == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return _procDevice.ErrorDescription;
                }

                strMsg = "Robot arm is moving to Put Wafer to Msc";
                WriteLog(strMsg, TYPE.SYSTEM);
                strMsg = string.Empty;

                //Move robot command
                if (_procDevice.PutWaferToADest(ROBOT_STAGES_NAME.MEASUREMENT_MSC, 1, ROBOT_ARM_ID.DOWN, true) == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return _procDevice.ErrorDescription;
                }
                _frmRecovery.SetModuleInfo(MOVE_MODULE_ID.MSC, false);
                _procDevice.WriteRecovery(MOVE_MODULE_ID.MSC, "CHECK_WAFER");
            }
            return strMsg;
        }

        private string Wbs1PutWafer()
        {
            string strMsg = string.Empty;
            var configMachine = _procMain.ProcSetup.GetMachineConfig();

            if (!_procDevice.CheckOpenedADevice(DEVICE_MODULE_ID.ROBOT_ARM))
            {
                strMsg = "Robot arm comport is closed.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                return strMsg;
            }

            if (!_procDevice.RobotArm.IsInitialized)
            {
                strMsg = "Please do initialize Robot first.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                return strMsg;
            }

            string[] strSplit = _frmRecovery.strModuleText[2].Split('_');

            if (strSplit[0] == "NO" || strSplit[0] == "")
                return strMsg;

            if (_procDevice.Wbs1PutReady() == _FALSE || _procDevice.IsError)
            {
                WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                return _procDevice.ErrorDescription;
            }

            if (_procDevice.MlcGetReady() == _FALSE || _procDevice.IsError)
            {
                WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                return _procDevice.ErrorDescription;
            }

            if (_procDevice.TakeWaferFromASrc(ROBOT_STAGES_NAME.MEASUREMENT_WBS1, 1, ROBOT_ARM_ID.DOWN, true) == _FALSE || _procDevice.IsError)
            {
                WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                return _procDevice.ErrorDescription;
            }

            if ((int)Enum.Parse(typeof(ROBOT_ARM_SPEED), _frmRecovery.strArmSpeed) != (int)configMachine.AwcSpeed)
            {

                if (_procDevice.SetSpeed((int)configMachine.AwcSpeed, (int)configMachine.AwcSpeed) == _FALSE)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return _procDevice.ErrorDescription;
                }
            }

            if (_procDevice.PutWaferToADest(ROBOT_STAGES_NAME.MEASUREMENT_MLC, 1, ROBOT_ARM_ID.DOWN, true) == _FALSE || _procDevice.IsError)
            {
                WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                return _procDevice.ErrorDescription;
            }

            if (_procDevice.TakeWaferFromASrc(ROBOT_STAGES_NAME.MEASUREMENT_MLC, 1, ROBOT_ARM_ID.DOWN, true) == _FALSE || _procDevice.IsError)
            {
                WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                return _procDevice.ErrorDescription;
            }

            if (_procDevice.SetSpeed((int)Enum.Parse(typeof(ROBOT_ARM_SPEED), _frmRecovery.strArmSpeed), (int)configMachine.AwcSpeed) == _FALSE)
            {
                WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                return _procDevice.ErrorDescription;
            }

            if (strSplit[0] == "LEFT")
            {
                if (_procDevice.GetLeftLoadportStates() != LOADPORT_POS_STATES.LOADED)
                {
                    strMsg = "Left Loadports are in Semi-Auto mode. Please do Load first!";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                    return strMsg;
                }

                if (CheckWaferInSlot(LOADPORT_ID.LEFT, Convert.ToInt32(strSplit[1])) == _FALSE)
                {
                    strMsg = "There is a wafer in slot: " + strSplit[1];
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                    return strMsg;
                }

                strMsg = "Robot arm is moving to Put Wafer to Loadport Left -Slot: " + strSplit[1].ToString();
                WriteLog(strMsg, TYPE.SYSTEM);
                strMsg = string.Empty;

                //Move robot command
                if (_procDevice.PutWaferToADest(ROBOT_STAGES_NAME.LOADPORT_LEFT, Convert.ToInt32(strSplit[1]), ROBOT_ARM_ID.DOWN, true) == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return _procDevice.ErrorDescription;
                }
            }
            else if (strSplit[0] == "RIGHT")
            {
                if (_procDevice.GetRightLoadportStates() != LOADPORT_POS_STATES.LOADED)
                {
                    strMsg = "Right Loadports are in Semi-Auto mode. Please do Load first!";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                    return strMsg;
                }

                if (CheckWaferInSlot(LOADPORT_ID.RIGHT, Convert.ToInt32(strSplit[1])) == _FALSE)
                {
                    strMsg = "There is a wafer in slot: " + strSplit[1];
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                    return strMsg;
                }

                strMsg = "Robot arm is moving to Put Wafer to Loadport Right -Slot: " + strSplit[1].ToString();
                WriteLog(strMsg, TYPE.SYSTEM);
                strMsg = string.Empty;

                //Move robot command
                if (_procDevice.PutWaferToADest(ROBOT_STAGES_NAME.LOADPORT_RIGHT, Convert.ToInt32(strSplit[1]), ROBOT_ARM_ID.DOWN, true) == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return _procDevice.ErrorDescription;
                }
            }
            else if (strSplit[0] == "CHECK")
            {
                if (_procDevice.MscGetReady() == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return _procDevice.ErrorDescription;
                }

                strMsg = "Robot arm is moving to Put Wafer to Msc";
                WriteLog(strMsg, TYPE.SYSTEM);
                strMsg = string.Empty;

                //Move robot command
                if (_procDevice.PutWaferToADest(ROBOT_STAGES_NAME.MEASUREMENT_MSC, 1, ROBOT_ARM_ID.DOWN, true) == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return _procDevice.ErrorDescription;
                }
                _frmRecovery.SetModuleInfo(MOVE_MODULE_ID.MSC, false);
                _procDevice.WriteRecovery(MOVE_MODULE_ID.MSC, "CHECK_WAFER");
            }
            return strMsg;
        }

        private string Wbs2PutWafer()
        {
            string strMsg = string.Empty;
            var configMachine = _procMain.ProcSetup.GetMachineConfig();

            if (!_procDevice.CheckOpenedADevice(DEVICE_MODULE_ID.ROBOT_ARM))
            {
                strMsg = "Robot arm comport is closed.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                return strMsg;
            }

            if (!_procDevice.RobotArm.IsInitialized)
            {
                strMsg = "Please do initialize Robot first.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                return strMsg;
            }

            string[] strSplit = _frmRecovery.strModuleText[4].Split('_');

            if (strSplit[0] == "NO" || strSplit[0] == "")
                return strMsg;

            if (_procDevice.Wbs2PutReady() == _FALSE || _procDevice.IsError)
            {
                WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                return _procDevice.ErrorDescription;
            }

            if (_procDevice.MlcGetReady() == _FALSE || _procDevice.IsError)
            {
                WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                return _procDevice.ErrorDescription;
            }

            if (_procDevice.TakeWaferFromASrc(ROBOT_STAGES_NAME.MEASUREMENT_WBS2, 1, ROBOT_ARM_ID.DOWN, true) == _FALSE || _procDevice.IsError)
            {
                WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                return _procDevice.ErrorDescription;
            }

            if ((int)Enum.Parse(typeof(ROBOT_ARM_SPEED), _frmRecovery.strArmSpeed) != (int)configMachine.AwcSpeed)
            {

                if (_procDevice.SetSpeed((int)configMachine.AwcSpeed, (int)configMachine.AwcSpeed) == _FALSE)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return _procDevice.ErrorDescription;
                }
            }

            if (_procDevice.PutWaferToADest(ROBOT_STAGES_NAME.MEASUREMENT_MLC, 1, ROBOT_ARM_ID.DOWN, true) == _FALSE || _procDevice.IsError)
            {
                WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                return _procDevice.ErrorDescription;
            }

            if (_procDevice.TakeWaferFromASrc(ROBOT_STAGES_NAME.MEASUREMENT_MLC, 1, ROBOT_ARM_ID.DOWN, true) == _FALSE || _procDevice.IsError)
            {
                WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                return _procDevice.ErrorDescription;
            }

            if (_procDevice.SetSpeed((int)Enum.Parse(typeof(ROBOT_ARM_SPEED), _frmRecovery.strArmSpeed), (int)configMachine.AwcSpeed) == _FALSE)
            {
                WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                return _procDevice.ErrorDescription;
            }

            if (strSplit[0] == "LEFT")
            {
                if (_procDevice.GetLeftLoadportStates() != LOADPORT_POS_STATES.LOADED)
                {
                    strMsg = "Left Loadports are in Semi-Auto mode. Please do Load first!";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                    return strMsg;
                }

                if (CheckWaferInSlot(LOADPORT_ID.LEFT, Convert.ToInt32(strSplit[1])) == _FALSE)
                {
                    strMsg = "There is a wafer in slot: " + strSplit[1];
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                    return strMsg;
                }

                strMsg = "Robot arm is moving to Put Wafer to Loadport Left -Slot: " + strSplit[1].ToString();
                WriteLog(strMsg, TYPE.SYSTEM);
                strMsg = string.Empty;

                //Move robot command
                if (_procDevice.PutWaferToADest(ROBOT_STAGES_NAME.LOADPORT_LEFT, Convert.ToInt32(strSplit[1]), ROBOT_ARM_ID.DOWN, true) == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return _procDevice.ErrorDescription;
                }
            }
            else if (strSplit[0] == "RIGHT")
            {
                if (_procDevice.GetRightLoadportStates() != LOADPORT_POS_STATES.LOADED)
                {
                    strMsg = "Right Loadports are in Semi-Auto mode. Please do Load first!";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                    return strMsg;
                }

                if (CheckWaferInSlot(LOADPORT_ID.RIGHT, Convert.ToInt32(strSplit[1])) == _FALSE)
                {
                    strMsg = "There is a wafer in slot: " + strSplit[1];
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                    return strMsg;
                }

                strMsg = "Robot arm is moving to Put Wafer to Loadport Right -Slot: " + strSplit[1].ToString();
                WriteLog(strMsg, TYPE.SYSTEM);
                strMsg = string.Empty;

                //Move robot command
                if (_procDevice.PutWaferToADest(ROBOT_STAGES_NAME.LOADPORT_RIGHT, Convert.ToInt32(strSplit[1]), ROBOT_ARM_ID.DOWN, true) == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return _procDevice.ErrorDescription;
                }
            }
            else if (strSplit[0] == "CHECK")
            {
                if (_procDevice.MscGetReady() == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return _procDevice.ErrorDescription;
                }

                strMsg = "Robot arm is moving to Put Wafer to Msc";
                WriteLog(strMsg, TYPE.SYSTEM);
                strMsg = string.Empty;

                //Move robot command
                if (_procDevice.PutWaferToADest(ROBOT_STAGES_NAME.MEASUREMENT_MSC, 1, ROBOT_ARM_ID.DOWN, true) == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return _procDevice.ErrorDescription;
                }
                _frmRecovery.SetModuleInfo(MOVE_MODULE_ID.MSC, false);
                _procDevice.WriteRecovery(MOVE_MODULE_ID.MSC, "CHECK_WAFER");
            }
            return strMsg;
        }

        private string MlcPutWafer()
        {
            string strMsg = string.Empty;
            var configMachine = _procMain.ProcSetup.GetMachineConfig();

            if (!_procDevice.CheckOpenedADevice(DEVICE_MODULE_ID.ROBOT_ARM))
            {
                strMsg = "Robot arm comport is closed.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                return strMsg;
            }

            if (!_procDevice.RobotArm.IsInitialized)
            {
                strMsg = "Please do initialize Robot first.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                return strMsg;
            }

            string[] strSplit = _frmRecovery.strModuleText[5].Split('_');

            if (strSplit[0] == "NO" || strSplit[0] == "")
                return strMsg;

            if (_procDevice.MlcPutReady() == _FALSE || _procDevice.IsError)
            {
                WriteLog(_procDevice.ErrorDescription, TYPE.MANUAL, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                return _procDevice.ErrorDescription;
            }

            if ((int)Enum.Parse(typeof(ROBOT_ARM_SPEED), _frmRecovery.strArmSpeed) != (int)configMachine.AwcSpeed)
            {

                if (_procDevice.SetSpeed((int)configMachine.AwcSpeed, (int)configMachine.AwcSpeed) == _FALSE)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return _procDevice.ErrorDescription;
                }
            }

            if (_procDevice.TakeWaferFromASrc(ROBOT_STAGES_NAME.MEASUREMENT_MLC, 1, ROBOT_ARM_ID.DOWN, true) == _FALSE || _procDevice.IsError)
            {
                WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                return _procDevice.ErrorDescription;
            }

            if (_procDevice.SetSpeed((int)Enum.Parse(typeof(ROBOT_ARM_SPEED), _frmRecovery.strArmSpeed), (int)configMachine.AwcSpeed) == _FALSE)
            {
                WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                return _procDevice.ErrorDescription;
            }

            if (strSplit[0] == "LEFT")
            {
                if (_procDevice.GetLeftLoadportStates() != LOADPORT_POS_STATES.LOADED)
                {
                    strMsg = "Left Loadports are in Semi-Auto mode. Please do Load first!";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                    return strMsg;
                }

                if (CheckWaferInSlot(LOADPORT_ID.LEFT, Convert.ToInt32(strSplit[1])) == _FALSE)
                {
                    strMsg = "There is a wafer in slot: " + strSplit[1];
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                    return strMsg;
                }

                strMsg = "Robot arm is moving to Put Wafer to Loadport Left -Slot: " + strSplit[1].ToString();
                WriteLog(strMsg, TYPE.SYSTEM);
                strMsg = string.Empty;

                //Move robot command
                if (_procDevice.PutWaferToADest(ROBOT_STAGES_NAME.LOADPORT_LEFT, Convert.ToInt32(strSplit[1]), ROBOT_ARM_ID.DOWN, true) == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return _procDevice.ErrorDescription;
                }
            }
            else if (strSplit[0] == "RIGHT")
            {
                if (_procDevice.GetRightLoadportStates() != LOADPORT_POS_STATES.LOADED)
                {
                    strMsg = "Right Loadports are in Semi-Auto mode. Please do Load first!";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                    return strMsg;
                }

                if (CheckWaferInSlot(LOADPORT_ID.RIGHT, Convert.ToInt32(strSplit[1])) == _FALSE)
                {
                    strMsg = "There is a wafer in slot: " + strSplit[1];
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
                    return strMsg;
                }

                strMsg = "Robot arm is moving to Put Wafer to Loadport Right -Slot: " + strSplit[1].ToString();
                WriteLog(strMsg, TYPE.SYSTEM);
                strMsg = string.Empty;

                //Move robot command
                if (_procDevice.PutWaferToADest(ROBOT_STAGES_NAME.LOADPORT_RIGHT, Convert.ToInt32(strSplit[1]), ROBOT_ARM_ID.DOWN, true) == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return _procDevice.ErrorDescription;
                }
            }
            else if (strSplit[0] == "CHECK")
            {
                if (_procDevice.MscGetReady() == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return _procDevice.ErrorDescription;
                }

                strMsg = "Robot arm is moving to Put Wafer to Msc";
                WriteLog(strMsg, TYPE.SYSTEM);
                strMsg = string.Empty;

                //Move robot command
                if (_procDevice.PutWaferToADest(ROBOT_STAGES_NAME.MEASUREMENT_MSC, 1, ROBOT_ARM_ID.DOWN, true) == _FALSE || _procDevice.IsError)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return _procDevice.ErrorDescription;
                }
                _frmRecovery.SetModuleInfo(MOVE_MODULE_ID.MSC, false);
                _procDevice.WriteRecovery(MOVE_MODULE_ID.MSC, "CHECK_WAFER");
            }
            return strMsg;
        }

        private RETURN_CODE CheckWaferInSlot(LOADPORT_ID loadportID, int slotId)
        {
            SLOT_STATUS[] waferMap;

            waferMap = _procDevice.GetLoadportMapFromLpm(loadportID);

            if (waferMap[slotId - 1] != SLOT_STATUS.NO_WAFER)
                return _FALSE;

            return _TRUE;
        }
    }
}
