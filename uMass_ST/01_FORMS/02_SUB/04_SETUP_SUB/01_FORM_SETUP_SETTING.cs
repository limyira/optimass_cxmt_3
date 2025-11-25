using System;
using System.Windows.Forms;

using uMass_ST.Libraries;
using uMass_ST.Definitions;
using uMass_ST.Processes;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Forms
{
    public partial class FORM_SETUP_SETTING : Form
    {
        #region <Properties>
        private ProcessDevice _procDevice;
        private ProcessMain _procMain;
        #endregion </Properties>

        public FORM_SETUP_SETTING(ProcessMain procMain)
        {
            InitializeComponent();
            _procMain = procMain;
            _procDevice = procMain.ProcDevice;

            InitUI();
        }

        private void InitUI()
        {
            numCalibrationCycleHour.Minimum = 0;
            numCalibrationCycleHour.Maximum = 23;
            numCalibrationCycleMinute.Minimum = 0;
            numCalibrationCycleMinute.Maximum = 59;

            numMeasureCycleHour.Minimum = 0;
            numMeasureCycleHour.Maximum = 23;
            numMeasureCycleMinute.Minimum = 0;
            numMeasureCycleMinute.Maximum = 59;

            rdoBaseFoup.IsChecked = true;
            rdoWaitFoupUse.IsChecked = true;
            rdoUnloadMappingUse.IsChecked = true;

            numCalTimeOut.Minimum = 0;
            numCalTimeOut.Maximum = 1000;
            numZeroTimeOut.Minimum = 0;
            numZeroTimeOut.Maximum = 1000;
            numCalRetry.Minimum = 0;
            numCalRetry.Maximum = 100;
            numZeroRetry.Minimum = 0;
            numZeroRetry.Maximum = 100;
            numCalStableTime.Minimum = 0;
            numCalStableTime.Maximum = 1000;
            numCalStableTime.DecimalPlaces = 1;
            numCalStableTime.Increment = 0.1m;
            numZeroStableTime.Minimum = 0;
            numZeroStableTime.Maximum = 1000;
            numZeroStableTime.DecimalPlaces = 1;
            numZeroStableTime.Increment = 0.1m;
            numCalWaitTime.Minimum = 0;
            numCalWaitTime.Maximum = 1000;
            numCalWaitTime.DecimalPlaces = 1;
            numCalWaitTime.Increment = 0.1m;
            numZeroWaitTime.Minimum = 0;
            numZeroWaitTime.Maximum = 1000;
            numZeroWaitTime.DecimalPlaces = 1;
            numZeroWaitTime.Increment = 0.1m;

            rdoLpmAllUse.IsChecked = true;
            rdoWbs1Use.IsChecked = true;
            rdoWbs2Use.IsChecked = true;

            rdoIonizerUse.IsChecked = true;

            numFfuPressure.Minimum = 0;
            numFfuPressure.Maximum = 500;
            numFfuPressure.DecimalPlaces = 1;
            numFfuPressure.Increment = 0.1m;

            numO2LowLimit.Minimum = 0;
            numO2LowLimit.Maximum = 100;
            numO2LowLimit.DecimalPlaces = 1;
            rdoN2RemoteOff.IsChecked = true;
            rdoN2SensorAnd.IsChecked = true;

            rdoWbs1InWaferUse.IsChecked = true;
            rdoMscInWaferUse.IsChecked = true;
            rdoWbs2InWaferUse.IsChecked = true;
            rdoMlcInWaferUse.IsChecked = true;

            rdoMeasureRetryUse.IsChecked = true;
            numMeasureRetry.Minimum = 1;
            numMeasureRetry.Maximum = 10;

            rdoMapErrorUse.IsChecked = true;

            numRobotTimeOut.Minimum = 0;
            numRobotTimeOut.Maximum = 60;

            numOhtTp1Timeout.Minimum = 0;
            numOhtTp1Timeout.Maximum = 1000;
            numOhtTp2Timeout.Minimum = 0;
            numOhtTp2Timeout.Maximum = 1000;
            numOhtTp3Timeout.Minimum = 0;
            numOhtTp3Timeout.Maximum = 1000;
            numOhtTp4Timeout.Minimum = 0;
            numOhtTp4Timeout.Maximum = 1000;

            numDataDeleteCycle.Minimum = 0;
            numDataDeleteCycle.Maximum = 120;
            numCheckWaferDeleteCycle.Minimum = 0;
            numCheckWaferDeleteCycle.Maximum = 120;
            numLogDeleteCycle.Minimum = 0;
            numLogDeleteCycle.Maximum = 120;

            numMlcCapOpenTimeout.Minimum = 0;
            numMlcCapOpenTimeout.Maximum = 1000;
            numMlcCapCloseTimeout.Minimum = 0;
            numMlcCapCloseTimeout.Maximum = 1000;
            numMlcCenteringCloseX1Timeout.Minimum = 0;
            numMlcCenteringCloseX1Timeout.Maximum = 1000;
            numMlcCenteringOpenX1Timeout.Minimum = 0;
            numMlcCenteringOpenX1Timeout.Maximum = 1000;
            numMlcCenteringCloseX2Timeout.Minimum = 0;
            numMlcCenteringCloseX2Timeout.Maximum = 1000;
            numMlcCenteringOpenX2Timeout.Minimum = 0;
            numMlcCenteringOpenX2Timeout.Maximum = 1000;

            InitComboBoxesArmSpeed();
        }

        private void InitComboBoxesArmSpeed()
        {
            //clear old data
            cmbArmMoveSpeed.Items.Clear();
            cmbArmAwcSpeed.Items.Clear();

            //create items
            var itemNames = new string[(int)ROBOT_ARM_SPEED.LOW];

            for (int i = 0; i < (int)ROBOT_ARM_SPEED.MAX - 1; i++)
                itemNames[i] = Enum.GetName(typeof(ROBOT_ARM_SPEED), i + 1);

            cmbArmMoveSpeed.Items.AddRange(itemNames);
            cmbArmMoveSpeed.SelectedIndex = (int)ROBOT_ARM_SPEED.HIGH - 1;
            cmbArmAwcSpeed.Items.AddRange(itemNames);
            cmbArmAwcSpeed.SelectedIndex = (int)ROBOT_ARM_SPEED.HIGH - 1;
        }

        public void DisplayMachineConfigToUI(MachineConfigModel configMachine)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new EventHandler(delegate
                {
                    txtCheckWaferMass.Text = configMachine.CheckWaferMass.ToString();
                    numCalibrationCycleHour.Value = configMachine.CalibrationCycle.Hour;
                    numCalibrationCycleMinute.Value = configMachine.CalibrationCycle.Minute;
                    numMeasureCycleHour.Value = configMachine.CheckWaferCycle.Hour;
                    numMeasureCycleMinute.Value = configMachine.CheckWaferCycle.Minute;
                    txtLslLimit.Text = configMachine.LimitLSL.ToString();
                    txtUslLimit.Text = configMachine.LimitUSL.ToString();

                    if (configMachine.MeasureBase == MEASUREMENT_BASE.FOUP_BASE)
                        rdoBaseFoup.IsChecked = true;
                    else
                        rdoBaseSlot.IsChecked = true;

                    if (configMachine.WaitNextFoup)
                        rdoWaitFoupUse.IsChecked = true;
                    else
                        rdoWaitFoupUnUse.IsChecked = true;

                    if (configMachine.UnloadMappingUse)
                        rdoUnloadMappingUse.IsChecked = true;
                    else
                        rdoUnloadMappingUnUse.IsChecked = true;

                    numCalTimeOut.Value = configMachine.CalTimeOut;
                    numZeroTimeOut.Value = configMachine.ZeroTimeOut;
                    numCalRetry.Value = configMachine.CalRetry;
                    numZeroRetry.Value = configMachine.ZeroRetry;
                    numCalStableTime.Value = (decimal)configMachine.CalStableTime;
                    numZeroStableTime.Value = (decimal)configMachine.ZeroStableTime;
                    numCalWaitTime.Value = (decimal)configMachine.CalWaitTime;
                    numZeroWaitTime.Value = (decimal)configMachine.ZeroWaitTime;

                    if (configMachine.ArmUse == ARM_USE_MODE.ALL)
                        rdoArmAllUse.IsChecked = true;
                    else if (configMachine.ArmUse == ARM_USE_MODE.ARM_UP)
                        rdoArmUpUse.IsChecked = true;
                    else
                        rdoArmDownUse.IsChecked = true;

                    if (configMachine.LoadPortUse == LPM_USE_MODE.ALL)
                        rdoLpmAllUse.IsChecked = true;
                    else if (configMachine.LoadPortUse == LPM_USE_MODE.LPM_LEFT)
                        rdoLpmLeftUse.IsChecked = true;
                    else
                        rdoLpmRightUse.IsChecked = true;

                    if (configMachine.Wbs1Use)
                        rdoWbs1Use.IsChecked = true;
                    else
                        rdoWbs1UnUse.IsChecked = true;

                    if (configMachine.Wbs2Use)
                        rdoWbs2Use.IsChecked = true;
                    else
                        rdoWbs2UnUse.IsChecked = true;

                    if (configMachine.IonUse)
                        rdoIonizerUse.IsChecked = true;
                    else
                        rdoIonizerUnUse.IsChecked = true;

                    txtMassOffset.Text = configMachine.MassOffset.ToString();
                    numFfuPressure.Value = Convert.ToDecimal(configMachine.FfuPressure);
                    txtFfuRpmLimit.Text = configMachine.FfuRpmLimit.ToString();

                    numO2LowLimit.Value = (decimal)configMachine.O2LowLimit;

                    if (configMachine.N2RemoteMode == LPM_N2_REMOTE_MODE.ON)
                        rdoN2RemoteOn.IsChecked = true;
                    else
                        rdoN2RemoteOff.IsChecked = true;

                    if (configMachine.N2SensorMode == LPM_N2_SENSOR_MODE.AND)
                        rdoN2SensorAnd.IsChecked = true;
                    else if (configMachine.N2SensorMode == LPM_N2_SENSOR_MODE.OR)
                        rdoN2SensorOr.IsChecked = true;
                    else
                        rdoN2SensorNone.IsChecked = true;

                    rdoN2RemoteOff.IsChecked = true;
                    rdoN2SensorAnd.IsChecked = true;

                    if (configMachine.Wbs1InWaferUse)
                        rdoWbs1InWaferUse.IsChecked = true;
                    else
                        rdoWbs1InWaferUnUse.IsChecked = true;

                    if (configMachine.MscInWaferUse)
                        rdoMscInWaferUse.IsChecked = true;
                    else
                        rdoMscInWaferUnUse.IsChecked = true;

                    if (configMachine.Wbs2InWaferUse)
                        rdoWbs2InWaferUse.IsChecked = true;
                    else
                        rdoWbs2InWaferUnUse.IsChecked = true;

                    if (configMachine.MlcInWaferUse)
                        rdoMlcInWaferUse.IsChecked = true;
                    else
                        rdoMlcInWaferUnUse.IsChecked = true;

                    if (configMachine.MeasureRetryUse)
                        rdoMeasureRetryUse.IsChecked = true;
                    else
                        rdoMeasureRetryUnUse.IsChecked = true;

                    numMeasureRetry.Value = configMachine.MeasureRetryCount;

                    if (configMachine.MapErrorUse)
                        rdoMapErrorUse.IsChecked = true;
                    else
                        rdoMapErrorUnUse.IsChecked = true;

                    numRobotTimeOut.Value = configMachine.RobotTimeOut;

                    numOhtTp1Timeout.Value = configMachine.OhtTp1Timeout;
                    numOhtTp2Timeout.Value = configMachine.OhtTp2Timeout;
                    numOhtTp3Timeout.Value = configMachine.OhtTp3Timeout;
                    numOhtTp4Timeout.Value = configMachine.OhtTp4Timeout;

                    cmbArmMoveSpeed.Text = Enum.GetName(typeof(ROBOT_ARM_SPEED), configMachine.MoveSpeed);
                    cmbArmAwcSpeed.Text = Enum.GetName(typeof(ROBOT_ARM_SPEED), configMachine.AwcSpeed);
                    numDataDeleteCycle.Value = configMachine.DataDeleteCycle;
                    numCheckWaferDeleteCycle.Value = configMachine.CheckWaferDeleteCycle;
                    numLogDeleteCycle.Value = configMachine.LogDeleteCycle;

                    txtDataViewSpaceMass.Text = configMachine.DataViewSpaceMass.ToString();
                    txtDataViewSpacePressure.Text = configMachine.DataViewSpacePressure.ToString();
                    txtDataViewSpaceTemp.Text = configMachine.DataViewSpaceTemp.ToString();
                    txtDataViewSpaceHumidity.Text = configMachine.DataViewSpaceHumidity.ToString();

                    txtMlcCapOpenPosZ.Text = configMachine.MotionMlcCapOpenPos.ToString();
                    txtMlcCapClosePosZ.Text = configMachine.MotionMlcCapClosePos.ToString();
                    txtMlcCenteringCloseX1Pos.Text = configMachine.MotionMlcCenteringCloseX1Pos.ToString();
                    txtMlcCenteringOpenX1Pos.Text = configMachine.MotionMlcCenteringOpenX1Pos.ToString();
                    txtMlcCenteringCloseX2Pos.Text = configMachine.MotionMlcCenteringCloseX2Pos.ToString();
                    txtMlcCenteringOpenX2Pos.Text = configMachine.MotionMlcCenteringOpenX2Pos.ToString();

                    txtMlcCapOpenSpeed.Text = configMachine.MotionMlcCapOpenSpeed.ToString();
                    txtMlcCapCloseSpeed.Text = configMachine.MotionMlcCapCloseSpeed.ToString();
                    txtMlcCenteringCloseX1Speed.Text = configMachine.MotionMlcCenteringCloseX1Speed.ToString();
                    txtMlcCenteringOpenX1Speed.Text = configMachine.MotionMlcCenteringOpenX1Speed.ToString();
                    txtMlcCenteringCloseX2Speed.Text = configMachine.MotionMlcCenteringCloseX2Speed.ToString();
                    txtMlcCenteringOpenX2Speed.Text = configMachine.MotionMlcCenteringOpenX2Speed.ToString();

                    txtMlcCapOpenAcc.Text = configMachine.MotionMlcCapOpenAcc.ToString();
                    txtMlcCapCloseAcc.Text = configMachine.MotionMlcCapCloseAcc.ToString();
                    txtMlcCenteringCloseX1Acc.Text = configMachine.MotionMlcCenteringCloseX1Acc.ToString();
                    txtMlcCenteringOpenX1Acc.Text = configMachine.MotionMlcCenteringOpenX1Acc.ToString();
                    txtMlcCenteringCloseX2Acc.Text = configMachine.MotionMlcCenteringCloseX2Acc.ToString();
                    txtMlcCenteringOpenX2Acc.Text = configMachine.MotionMlcCenteringOpenX2Acc.ToString();

                    txtMlcCapOpenDec.Text = configMachine.MotionMlcCapOpenDec.ToString();
                    txtMlcCapCloseDec.Text = configMachine.MotionMlcCapCloseDec.ToString();
                    txtMlcCenteringCloseX1Dec.Text = configMachine.MotionMlcCenteringCloseX1Dec.ToString();
                    txtMlcCenteringOpenX1Dec.Text = configMachine.MotionMlcCenteringOpenX1Dec.ToString();
                    txtMlcCenteringCloseX2Dec.Text = configMachine.MotionMlcCenteringCloseX2Dec.ToString();
                    txtMlcCenteringOpenX2Dec.Text = configMachine.MotionMlcCenteringOpenX2Dec.ToString();

                    numMlcCapOpenTimeout.Value = configMachine.MotionMlcCapOpenTimeout;
                    numMlcCapCloseTimeout.Value = configMachine.MotionMlcCapCloseTimeout;
                    numMlcCenteringCloseX1Timeout.Value = configMachine.MotionMlcCenteringCloseX1Timeout;
                    numMlcCenteringOpenX1Timeout.Value = configMachine.MotionMlcCenteringOpenX1Timeout;
                    numMlcCenteringCloseX2Timeout.Value = configMachine.MotionMlcCenteringCloseX2Timeout;
                    numMlcCenteringOpenX2Timeout.Value = configMachine.MotionMlcCenteringOpenX2Timeout;

                    if (configMachine.CorrectionUse)
                    {
                        rdoAbaUsed.IsChecked = true;
                        grpAba.Enabled = true;
                        grpOrigin.Enabled = false;
                    }
                    else
                    {
                        rdoAbaUnUsed.IsChecked = true;
                        grpAba.Enabled = false;
                        grpOrigin.Enabled = true;
                    }
                }));
            }
            else
            {
                txtCheckWaferMass.Text = configMachine.CheckWaferMass.ToString();
                numCalibrationCycleHour.Value = configMachine.CalibrationCycle.Hour;
                numCalibrationCycleMinute.Value = configMachine.CalibrationCycle.Minute;
                numMeasureCycleHour.Value = configMachine.CheckWaferCycle.Hour;
                numMeasureCycleMinute.Value = configMachine.CheckWaferCycle.Minute;
                txtLslLimit.Text = configMachine.LimitLSL.ToString();
                txtUslLimit.Text = configMachine.LimitUSL.ToString();

                if (configMachine.MeasureBase == MEASUREMENT_BASE.FOUP_BASE)
                    rdoBaseFoup.IsChecked = true;
                else
                    rdoBaseSlot.IsChecked = true;

                if (configMachine.WaitNextFoup)
                    rdoWaitFoupUse.IsChecked = true;
                else
                    rdoWaitFoupUnUse.IsChecked = true;

                if (configMachine.UnloadMappingUse)
                    rdoUnloadMappingUse.IsChecked = true;
                else
                    rdoUnloadMappingUnUse.IsChecked = true;

                numCalTimeOut.Value = configMachine.CalTimeOut;
                numZeroTimeOut.Value = configMachine.ZeroTimeOut;
                numCalRetry.Value = configMachine.CalRetry;
                numZeroRetry.Value = configMachine.ZeroRetry;
                numCalStableTime.Value = (decimal)configMachine.CalStableTime;
                numZeroStableTime.Value = (decimal)configMachine.ZeroStableTime;
                numCalWaitTime.Value = (decimal)configMachine.CalWaitTime;
                numZeroWaitTime.Value = (decimal)configMachine.ZeroWaitTime;

                if (configMachine.ArmUse == ARM_USE_MODE.ALL)
                    rdoArmAllUse.IsChecked = true;
                else if (configMachine.ArmUse == ARM_USE_MODE.ARM_UP)
                    rdoArmUpUse.IsChecked = true;
                else
                    rdoArmDownUse.IsChecked = true;

                if (configMachine.LoadPortUse == LPM_USE_MODE.ALL)
                    rdoLpmAllUse.IsChecked = true;
                else if (configMachine.LoadPortUse == LPM_USE_MODE.LPM_LEFT)
                    rdoLpmLeftUse.IsChecked = true;
                else
                    rdoLpmRightUse.IsChecked = true;

                if (configMachine.Wbs1Use)
                    rdoWbs1Use.IsChecked = true;
                else
                    rdoWbs1UnUse.IsChecked = true;

                if (configMachine.Wbs2Use)
                    rdoWbs2Use.IsChecked = true;
                else
                    rdoWbs2UnUse.IsChecked = true;

                if (configMachine.IonUse)
                    rdoIonizerUse.IsChecked = true;
                else
                    rdoIonizerUnUse.IsChecked = true;

                txtMassOffset.Text = configMachine.MassOffset.ToString();
                numFfuPressure.Value = Convert.ToDecimal(configMachine.FfuPressure);
                txtFfuRpmLimit.Text = configMachine.FfuRpmLimit.ToString();

                numO2LowLimit.Value = (decimal)configMachine.O2LowLimit;

                if (configMachine.N2RemoteMode == LPM_N2_REMOTE_MODE.ON)
                    rdoN2RemoteOn.IsChecked = true;
                else
                    rdoN2RemoteOff.IsChecked = true;

                if (configMachine.N2SensorMode == LPM_N2_SENSOR_MODE.AND)
                    rdoN2SensorAnd.IsChecked = true;
                else if (configMachine.N2SensorMode == LPM_N2_SENSOR_MODE.OR)
                    rdoN2SensorOr.IsChecked = true;
                else
                    rdoN2SensorNone.IsChecked = true;

                rdoN2RemoteOff.IsChecked = true;
                rdoN2SensorAnd.IsChecked = true;

                if (configMachine.Wbs1InWaferUse)
                    rdoWbs1InWaferUse.IsChecked = true;
                else
                    rdoWbs1InWaferUnUse.IsChecked = true;

                if (configMachine.MscInWaferUse)
                    rdoMscInWaferUse.IsChecked = true;
                else
                    rdoMscInWaferUnUse.IsChecked = true;

                if (configMachine.Wbs2InWaferUse)
                    rdoWbs2InWaferUse.IsChecked = true;
                else
                    rdoWbs2InWaferUnUse.IsChecked = true;

                if (configMachine.MlcInWaferUse)
                    rdoMlcInWaferUse.IsChecked = true;
                else
                    rdoMlcInWaferUnUse.IsChecked = true;

                if (configMachine.MeasureRetryUse)
                    rdoMeasureRetryUse.IsChecked = true;
                else
                    rdoMeasureRetryUnUse.IsChecked = true;

                numMeasureRetry.Value = configMachine.MeasureRetryCount;

                if (configMachine.MapErrorUse)
                    rdoMapErrorUse.IsChecked = true;
                else
                    rdoMapErrorUnUse.IsChecked = true;

                numRobotTimeOut.Value = configMachine.RobotTimeOut;

                numOhtTp1Timeout.Value = configMachine.OhtTp1Timeout;
                numOhtTp2Timeout.Value = configMachine.OhtTp2Timeout;
                numOhtTp3Timeout.Value = configMachine.OhtTp3Timeout;
                numOhtTp4Timeout.Value = configMachine.OhtTp4Timeout;

                cmbArmMoveSpeed.Text = Enum.GetName(typeof(ROBOT_ARM_SPEED), configMachine.MoveSpeed);
                cmbArmAwcSpeed.Text = Enum.GetName(typeof(ROBOT_ARM_SPEED), configMachine.AwcSpeed);
                numDataDeleteCycle.Value = configMachine.DataDeleteCycle;
                numCheckWaferDeleteCycle.Value = configMachine.CheckWaferDeleteCycle;
                numLogDeleteCycle.Value = configMachine.LogDeleteCycle;

                txtDataViewSpaceMass.Text = configMachine.DataViewSpaceMass.ToString();
                txtDataViewSpacePressure.Text = configMachine.DataViewSpacePressure.ToString();
                txtDataViewSpaceTemp.Text = configMachine.DataViewSpaceTemp.ToString();
                txtDataViewSpaceHumidity.Text = configMachine.DataViewSpaceHumidity.ToString();

                txtMlcCapOpenPosZ.Text = configMachine.MotionMlcCapOpenPos.ToString();
                txtMlcCapClosePosZ.Text = configMachine.MotionMlcCapClosePos.ToString();
                txtMlcCenteringCloseX1Pos.Text = configMachine.MotionMlcCenteringCloseX1Pos.ToString();
                txtMlcCenteringOpenX1Pos.Text = configMachine.MotionMlcCenteringOpenX1Pos.ToString();
                txtMlcCenteringCloseX2Pos.Text = configMachine.MotionMlcCenteringCloseX2Pos.ToString();
                txtMlcCenteringOpenX2Pos.Text = configMachine.MotionMlcCenteringOpenX2Pos.ToString();

                txtMlcCapOpenSpeed.Text = configMachine.MotionMlcCapOpenSpeed.ToString();
                txtMlcCapCloseSpeed.Text = configMachine.MotionMlcCapCloseSpeed.ToString();
                txtMlcCenteringCloseX1Speed.Text = configMachine.MotionMlcCenteringCloseX1Speed.ToString();
                txtMlcCenteringOpenX1Speed.Text = configMachine.MotionMlcCenteringOpenX1Speed.ToString();
                txtMlcCenteringCloseX2Speed.Text = configMachine.MotionMlcCenteringCloseX2Speed.ToString();
                txtMlcCenteringOpenX2Speed.Text = configMachine.MotionMlcCenteringOpenX2Speed.ToString();

                txtMlcCapOpenAcc.Text = configMachine.MotionMlcCapOpenAcc.ToString();
                txtMlcCapCloseAcc.Text = configMachine.MotionMlcCapCloseAcc.ToString();
                txtMlcCenteringCloseX1Acc.Text = configMachine.MotionMlcCenteringCloseX1Acc.ToString();
                txtMlcCenteringOpenX1Acc.Text = configMachine.MotionMlcCenteringOpenX1Acc.ToString();
                txtMlcCenteringCloseX2Acc.Text = configMachine.MotionMlcCenteringCloseX2Acc.ToString();
                txtMlcCenteringOpenX2Acc.Text = configMachine.MotionMlcCenteringOpenX2Acc.ToString();

                txtMlcCapOpenDec.Text = configMachine.MotionMlcCapOpenDec.ToString();
                txtMlcCapCloseDec.Text = configMachine.MotionMlcCapCloseDec.ToString();
                txtMlcCenteringCloseX1Dec.Text = configMachine.MotionMlcCenteringCloseX1Dec.ToString();
                txtMlcCenteringOpenX1Dec.Text = configMachine.MotionMlcCenteringOpenX1Dec.ToString();
                txtMlcCenteringCloseX2Dec.Text = configMachine.MotionMlcCenteringCloseX2Dec.ToString();
                txtMlcCenteringOpenX2Dec.Text = configMachine.MotionMlcCenteringOpenX2Dec.ToString();

                numMlcCapOpenTimeout.Value = configMachine.MotionMlcCapOpenTimeout;
                numMlcCapCloseTimeout.Value = configMachine.MotionMlcCapCloseTimeout;
                numMlcCenteringCloseX1Timeout.Value = configMachine.MotionMlcCenteringCloseX1Timeout;
                numMlcCenteringOpenX1Timeout.Value = configMachine.MotionMlcCenteringOpenX1Timeout;
                numMlcCenteringCloseX2Timeout.Value = configMachine.MotionMlcCenteringCloseX2Timeout;
                numMlcCenteringOpenX2Timeout.Value = configMachine.MotionMlcCenteringOpenX2Timeout;

                if (configMachine.CorrectionUse)
                {
                    rdoAbaUsed.IsChecked = true;
                    grpAba.Enabled = true;
                    grpOrigin.Enabled = false;
                }
                else
                {
                    rdoAbaUnUsed.IsChecked = true;
                    grpAba.Enabled = false;
                    grpOrigin.Enabled = true;
                }
            }
        }

        public void UpdateMachineConfigFromUI(ref MachineConfigModel configMachine)
        {
            string strCwDate = string.Format("{0}:{1}", Convert.ToInt32(numMeasureCycleHour.Value).ToString("D2"),
                                                      Convert.ToInt32(numMeasureCycleMinute.Value).ToString("D2"));

            string strCalDate = string.Format("{0}:{1}", Convert.ToInt32(numCalibrationCycleHour.Value).ToString("D2"),
                                                        Convert.ToInt32(numCalibrationCycleMinute.Value).ToString("D2"));

            configMachine.CheckWaferMass = Convert.ToDouble(txtCheckWaferMass.Text);
            configMachine.CalibrationCycle = Convert.ToDateTime(strCalDate);
            configMachine.CheckWaferCycle = Convert.ToDateTime(strCwDate);
            configMachine.LimitLSL = Convert.ToDouble(txtLslLimit.Text);
            configMachine.LimitUSL = Convert.ToDouble(txtUslLimit.Text);

            if (rdoBaseFoup.IsChecked)
                configMachine.MeasureBase = MEASUREMENT_BASE.FOUP_BASE;
            else
                configMachine.MeasureBase = MEASUREMENT_BASE.SLOT_BASE;

            configMachine.WaitNextFoup = rdoWaitFoupUse.IsChecked;
            configMachine.UnloadMappingUse = rdoUnloadMappingUse.IsChecked;
            configMachine.CalTimeOut = Convert.ToInt32(numCalTimeOut.Value);
            configMachine.ZeroTimeOut = Convert.ToInt32(numZeroTimeOut.Value);
            configMachine.CalRetry = Convert.ToInt32(numCalRetry.Value);
            configMachine.ZeroRetry = Convert.ToInt32(numZeroRetry.Value);
            configMachine.CalStableTime = Convert.ToDouble(numCalStableTime.Value);
            configMachine.ZeroStableTime = Convert.ToDouble(numZeroStableTime.Value);
            configMachine.CalWaitTime = Convert.ToDouble(numCalWaitTime.Value);
            configMachine.ZeroWaitTime = Convert.ToDouble(numZeroWaitTime.Value);

            if (rdoArmAllUse.IsChecked)
                configMachine.ArmUse = ARM_USE_MODE.ALL;
            else if (rdoArmUpUse.IsChecked)
                configMachine.ArmUse = ARM_USE_MODE.ARM_UP;
            else
                configMachine.ArmUse = ARM_USE_MODE.ARM_DOWN;

            if (rdoLpmAllUse.IsChecked)
                configMachine.LoadPortUse = LPM_USE_MODE.ALL;
            else if (rdoLpmLeftUse.IsChecked)
                configMachine.LoadPortUse = LPM_USE_MODE.LPM_LEFT;
            else
                configMachine.LoadPortUse = LPM_USE_MODE.LPM_RIGHT;

            configMachine.Wbs1Use = rdoWbs1Use.IsChecked;
            configMachine.Wbs2Use = rdoWbs2Use.IsChecked;
            configMachine.IonUse = rdoIonizerUse.IsChecked;
            configMachine.MassOffset = Convert.ToDecimal(txtMassOffset.Text);
            configMachine.FfuPressure = Convert.ToDouble(numFfuPressure.Value);
            configMachine.FfuRpmLimit = Convert.ToInt32(txtFfuRpmLimit.Text);

            configMachine.O2LowLimit = Convert.ToDouble(numO2LowLimit.Value);

            if (rdoN2RemoteOn.IsChecked)
                configMachine.N2RemoteMode = LPM_N2_REMOTE_MODE.ON;
            else
                configMachine.N2RemoteMode = LPM_N2_REMOTE_MODE.OFF;

            if (rdoN2SensorAnd.IsChecked)
                configMachine.N2SensorMode = LPM_N2_SENSOR_MODE.AND;
            else if (rdoN2SensorOr.IsChecked)
                configMachine.N2SensorMode = LPM_N2_SENSOR_MODE.OR;
            else
                configMachine.N2SensorMode = LPM_N2_SENSOR_MODE.NONE;

            configMachine.Wbs1InWaferUse = rdoWbs1InWaferUse.IsChecked;
            configMachine.MscInWaferUse = rdoMscInWaferUse.IsChecked;
            configMachine.Wbs2InWaferUse = rdoWbs2InWaferUse.IsChecked;
            configMachine.MlcInWaferUse = rdoMlcInWaferUse.IsChecked;
            configMachine.MeasureRetryUse = rdoMeasureRetryUse.IsChecked;
            configMachine.MeasureRetryCount = Convert.ToInt32(numMeasureRetry.Value);
            configMachine.MapErrorUse = rdoMapErrorUse.IsChecked;
            configMachine.RobotTimeOut = Convert.ToInt32(numRobotTimeOut.Value);
            configMachine.OhtTp1Timeout = Convert.ToInt32(numOhtTp1Timeout.Value);
            configMachine.OhtTp2Timeout = Convert.ToInt32(numOhtTp2Timeout.Value);
            configMachine.OhtTp3Timeout = Convert.ToInt32(numOhtTp3Timeout.Value);
            configMachine.OhtTp4Timeout = Convert.ToInt32(numOhtTp4Timeout.Value);

            configMachine.MoveSpeed = (ROBOT_ARM_SPEED)(Enum.Parse(typeof(ROBOT_ARM_SPEED), cmbArmMoveSpeed.Text));
            configMachine.AwcSpeed = (ROBOT_ARM_SPEED)(Enum.Parse(typeof(ROBOT_ARM_SPEED), cmbArmAwcSpeed.Text));
            configMachine.DataDeleteCycle = Convert.ToInt32(numDataDeleteCycle.Value);
            configMachine.CheckWaferDeleteCycle = Convert.ToInt32(numCheckWaferDeleteCycle.Value);
            configMachine.LogDeleteCycle = Convert.ToInt32(numLogDeleteCycle.Value);
            configMachine.DataViewSpaceMass = Convert.ToDecimal(txtDataViewSpaceMass.Text);
            configMachine.DataViewSpacePressure = Convert.ToDecimal(txtDataViewSpacePressure.Text);
            configMachine.DataViewSpaceTemp = Convert.ToDecimal(txtDataViewSpaceTemp.Text);
            configMachine.DataViewSpaceHumidity = Convert.ToDecimal(txtDataViewSpaceHumidity.Text);

            configMachine.MotionMlcCapOpenPos = Convert.ToDouble(txtMlcCapOpenPosZ.Text);
            configMachine.MotionMlcCapClosePos = Convert.ToDouble(txtMlcCapClosePosZ.Text);
            configMachine.MotionMlcCenteringCloseX1Pos = Convert.ToDouble(txtMlcCenteringCloseX1Pos.Text);
            configMachine.MotionMlcCenteringOpenX1Pos = Convert.ToDouble(txtMlcCenteringOpenX1Pos.Text);
            configMachine.MotionMlcCenteringCloseX2Pos = Convert.ToDouble(txtMlcCenteringCloseX2Pos.Text);
            configMachine.MotionMlcCenteringOpenX2Pos = Convert.ToDouble(txtMlcCenteringOpenX2Pos.Text);

            configMachine.MotionMlcCapOpenSpeed = Convert.ToDouble(txtMlcCapOpenSpeed.Text);
            configMachine.MotionMlcCapCloseSpeed = Convert.ToDouble(txtMlcCapCloseSpeed.Text);
            configMachine.MotionMlcCenteringCloseX1Speed = Convert.ToDouble(txtMlcCenteringCloseX1Speed.Text);
            configMachine.MotionMlcCenteringOpenX1Speed = Convert.ToDouble(txtMlcCenteringOpenX1Speed.Text);
            configMachine.MotionMlcCenteringCloseX2Speed = Convert.ToDouble(txtMlcCenteringCloseX2Speed.Text);
            configMachine.MotionMlcCenteringOpenX2Speed = Convert.ToDouble(txtMlcCenteringOpenX2Speed.Text);

            configMachine.MotionMlcCapOpenAcc = Convert.ToDouble(txtMlcCapOpenAcc.Text);
            configMachine.MotionMlcCapCloseAcc = Convert.ToDouble(txtMlcCapCloseAcc.Text);
            configMachine.MotionMlcCenteringCloseX1Acc = Convert.ToDouble(txtMlcCenteringCloseX1Acc.Text);
            configMachine.MotionMlcCenteringOpenX1Acc = Convert.ToDouble(txtMlcCenteringOpenX1Acc.Text);
            configMachine.MotionMlcCenteringCloseX2Acc = Convert.ToDouble(txtMlcCenteringCloseX2Acc.Text);
            configMachine.MotionMlcCenteringOpenX2Acc = Convert.ToDouble(txtMlcCenteringOpenX2Acc.Text);

            configMachine.MotionMlcCapOpenDec = Convert.ToDouble(txtMlcCapOpenDec.Text);
            configMachine.MotionMlcCapCloseDec = Convert.ToDouble(txtMlcCapCloseDec.Text);
            configMachine.MotionMlcCenteringCloseX1Dec = Convert.ToDouble(txtMlcCenteringCloseX1Dec.Text);
            configMachine.MotionMlcCenteringOpenX1Dec = Convert.ToDouble(txtMlcCenteringOpenX1Dec.Text);
            configMachine.MotionMlcCenteringCloseX2Dec = Convert.ToDouble(txtMlcCenteringCloseX2Dec.Text);
            configMachine.MotionMlcCenteringOpenX2Dec = Convert.ToDouble(txtMlcCenteringOpenX2Dec.Text);

            configMachine.MotionMlcCapOpenTimeout = Convert.ToInt32(numMlcCapOpenTimeout.Value);
            configMachine.MotionMlcCapCloseTimeout = Convert.ToInt32(numMlcCapCloseTimeout.Value);
            configMachine.MotionMlcCenteringCloseX1Timeout = Convert.ToInt32(numMlcCenteringCloseX1Timeout.Value);
            configMachine.MotionMlcCenteringOpenX1Timeout = Convert.ToInt32(numMlcCenteringOpenX1Timeout.Value);
            configMachine.MotionMlcCenteringCloseX2Timeout = Convert.ToInt32(numMlcCenteringCloseX2Timeout.Value);
            configMachine.MotionMlcCenteringOpenX2Timeout = Convert.ToInt32(numMlcCenteringOpenX2Timeout.Value);

            if (rdoAbaUsed.IsChecked)
                configMachine.CorrectionUse = true;
            else
                configMachine.CorrectionUse = false;
        }
        public bool CheckWaferCycleCheck()
        {
            int nCycle = (Convert.ToInt32(numMeasureCycleHour.Value) * 60) + Convert.ToInt32(numMeasureCycleMinute.Value);

            if (nCycle == 0)
                return true;

            if (1440 % nCycle != 0)
                return false;

            return true;
        }


        public bool FfuRpmLimitCheck()
        {
            if (Convert.ToInt32(txtFfuRpmLimit.Text) < 400 || Convert.ToInt32(txtFfuRpmLimit.Text) > 3200)
            {
                if (Convert.ToInt32(txtFfuRpmLimit.Text) == 0) return true;
                else return false;
            }

            return true;
        }

        public string CheckWaferSpecCheck()
        {
            var strMsg = string.Empty;
            if (Convert.ToDouble(txtLslLimit.Text) != 0 && Convert.ToDouble(txtUslLimit.Text) != 0 && (Convert.ToDouble(txtLslLimit.Text) >= Convert.ToDouble(txtUslLimit.Text)))
            {
                strMsg = "Check Wafer Spec Error! LSL is Lower Than USL!";
                return strMsg;
            }

            if ((Convert.ToDouble(txtLslLimit.Text) == 0 && Convert.ToDouble(txtUslLimit.Text) != 0) || (Convert.ToDouble(txtLslLimit.Text) != 0 && Convert.ToDouble(txtUslLimit.Text) == 0))
            {
                strMsg = "LSL Value Or USL Value is 0! Please Check Value";
                return strMsg;
            }
            return strMsg;
        }


        #region <Winform events>

        private void btnMlcCapOpenZGetPos_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Mlc CapOpenZ Get Pos Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            txtMlcCapOpenPosZ.Text = _procDevice.Motion.GetActPosition(AXIS.MLC_Z).ToString();
        }

        private void btnMlcCapCloseZGetPos_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Mlc CapCloseZ Get Pos Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            txtMlcCapClosePosZ.Text = _procDevice.Motion.GetActPosition(AXIS.MLC_Z).ToString();
        }

        private void btnMlcCenteringCloseX1GetPos_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Mlc CenteringCloseX1 Get Pos Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            txtMlcCenteringCloseX1Pos.Text = _procDevice.Motion.GetActPosition(AXIS.MLC_C1).ToString();
        }

        private void btnMlcCenteringOpenX1GetPos_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Mlc CenteringOpenX1 Get Pos Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            txtMlcCenteringOpenX1Pos.Text = _procDevice.Motion.GetActPosition(AXIS.MLC_C1).ToString();
        }

        private void btnMlcCenteringCloseX2GetPos_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Mlc CenteringCloseX2 Get Pos Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            txtMlcCenteringCloseX2Pos.Text = _procDevice.Motion.GetActPosition(AXIS.MLC_C2).ToString();
        }

        private void btnMlcCenteringOpenX2GetPos_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Mlc CenteringOpenX2 Get Pos Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            txtMlcCenteringOpenX2Pos.Text = _procDevice.Motion.GetActPosition(AXIS.MLC_C2).ToString();
        }

        private void btnMlcCapOpenZMove_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Mlc CapOpenZ Move Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            var errMotion = _procDevice.Motion.MoveToMlcZ(Convert.ToDouble(txtMlcCapOpenPosZ.Text), Convert.ToDouble(txtMlcCapOpenSpeed.Text), Convert.ToDouble(txtMlcCapOpenAcc.Text),
                                                          Convert.ToDouble(txtMlcCapOpenDec.Text), Convert.ToInt32(numMlcCapOpenTimeout.Value));

            if (errMotion != Libraries.Motion.ErrCodeMotion.NONE)
                WriteLog(_procDevice.Motion.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
        }

        private void btnMlcCapCloseZMove_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Mlc CapCloseZ Move Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            var errMotion = _procDevice.Motion.MoveToMlcZ(Convert.ToDouble(txtMlcCapClosePosZ.Text), Convert.ToDouble(txtMlcCapCloseSpeed.Text), Convert.ToDouble(txtMlcCapCloseAcc.Text),
                                                          Convert.ToDouble(txtMlcCapCloseDec.Text), Convert.ToInt32(numMlcCapCloseTimeout.Value));

            if (errMotion != Libraries.Motion.ErrCodeMotion.NONE)
                WriteLog(_procDevice.Motion.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
        }

        private void btnMlcCenteringCloseX1Move_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Mlc CenteringCloseX1 Move Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            var errMotion = _procDevice.Motion.MoveToMlcCenteringX1(Convert.ToDouble(txtMlcCenteringCloseX1Pos.Text), Convert.ToDouble(txtMlcCenteringCloseX1Speed.Text),
                                                                    Convert.ToDouble(txtMlcCenteringCloseX1Acc.Text), Convert.ToDouble(txtMlcCenteringCloseX1Dec.Text),
                                                                    Convert.ToInt32(numMlcCenteringCloseX1Timeout.Value));

            if (errMotion != Libraries.Motion.ErrCodeMotion.NONE)
                WriteLog(_procDevice.Motion.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
        }

        private void btnMlcCenteringOpenX1Move_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Mlc CenteringOpenX1 Move Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            var errMotion = _procDevice.Motion.MoveToMlcCenteringX1(Convert.ToDouble(txtMlcCenteringOpenX1Pos.Text), Convert.ToDouble(txtMlcCenteringOpenX1Speed.Text),
                                                                    Convert.ToDouble(txtMlcCenteringOpenX1Acc.Text), Convert.ToDouble(txtMlcCenteringOpenX1Dec.Text),
                                                                    Convert.ToInt32(numMlcCenteringOpenX1Timeout.Value));

            if (errMotion != Libraries.Motion.ErrCodeMotion.NONE)
                WriteLog(_procDevice.Motion.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
        }

        private void btnMlcCenteringCloseX2Move_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Mlc CenteringCloseX2 Move Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            var errMotion = _procDevice.Motion.MoveToMlcCenteringX2(Convert.ToDouble(txtMlcCenteringCloseX2Pos.Text), Convert.ToDouble(txtMlcCenteringCloseX2Speed.Text),
                                                                    Convert.ToDouble(txtMlcCenteringCloseX2Acc.Text), Convert.ToDouble(txtMlcCenteringCloseX2Dec.Text),
                                                                    Convert.ToInt32(numMlcCenteringCloseX2Timeout.Value));

            if (errMotion != Libraries.Motion.ErrCodeMotion.NONE)
                WriteLog(_procDevice.Motion.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
        }

        private void btnMlcCenteringOpenX2Move_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Mlc CenteringOpenX2 Move Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            var errMotion = _procDevice.Motion.MoveToMlcCenteringX2(Convert.ToDouble(txtMlcCenteringOpenX2Pos.Text), Convert.ToDouble(txtMlcCenteringOpenX2Speed.Text),
                                                                    Convert.ToDouble(txtMlcCenteringOpenX2Acc.Text), Convert.ToDouble(txtMlcCenteringOpenX2Dec.Text),
                                                                    Convert.ToInt32(numMlcCenteringOpenX2Timeout.Value));

            if (errMotion != Libraries.Motion.ErrCodeMotion.NONE)
                WriteLog(_procDevice.Motion.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
        }

        private void btnRobotSpeedSet_Click(object sender, EventArgs e)
        {
            _procDevice.SetSpeed((int)Enum.Parse(typeof(ROBOT_ARM_SPEED), cmbArmMoveSpeed.Text), (int)Enum.Parse(typeof(ROBOT_ARM_SPEED), cmbArmAwcSpeed.Text));
        }

        private void btnFFUSet_Click(object sender, EventArgs e)
        {
            _procDevice.Ffu.SetValue((int)(numFfuPressure.Value * 10), (int)(numFfuPressure.Value * 10));
        }

        private void rdoMeasureRetry_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (rdoMeasureRetryUse.IsChecked)
                numMeasureRetry.Enabled = true;
            else
                numMeasureRetry.Enabled = false;
        }
        #endregion </Winform events>
        private void FORM_SETUP_SETTING_VisibleChanged(object sender, EventArgs e)
        {
            if (_procMain.ProcJobs._isReadOnly)
            {
                btnFFUSet.Enabled = false;
                btnRobotSpeedSet.Enabled = false;
                btnMlcCapOpenZGetPos.Enabled = false;
                btnMlcCapOpenZMove.Enabled = false;
                btnMlcCapCloseZGetPos.Enabled = false;
                btnMlcCapCloseZMove.Enabled = false;
                btnMlcCenteringCloseX1GetPos.Enabled = false;
                btnMlcCenteringCloseX1Move.Enabled = false;
                btnMlcCenteringOpenX1GetPos.Enabled = false;
                btnMlcCenteringOpenX1Move.Enabled = false;
                btnMlcCenteringCloseX2GetPos.Enabled = false;
                btnMlcCenteringCloseX2Move.Enabled = false;
                btnMlcCenteringOpenX2GetPos.Enabled = false;
                btnMlcCenteringOpenX2Move.Enabled = false;
            }
            else
            {
                btnFFUSet.Enabled = true;
                btnRobotSpeedSet.Enabled = true;
                btnMlcCapOpenZGetPos.Enabled = true;
                btnMlcCapOpenZMove.Enabled = true;
                btnMlcCapCloseZGetPos.Enabled = true;
                btnMlcCapCloseZMove.Enabled = true;
                btnMlcCenteringCloseX1GetPos.Enabled = true;
                btnMlcCenteringCloseX1Move.Enabled = true;
                btnMlcCenteringOpenX1GetPos.Enabled = true;
                btnMlcCenteringOpenX1Move.Enabled = true;
                btnMlcCenteringCloseX2GetPos.Enabled = true;
                btnMlcCenteringCloseX2Move.Enabled = true;
                btnMlcCenteringOpenX2GetPos.Enabled = true;
                btnMlcCenteringOpenX2Move.Enabled = true;
            }
        }

        private void rdoAbaUsed_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (rdoAbaUsed.IsChecked)
            {
                grpAba.Enabled = true;
                grpOrigin.Enabled = false;
            }
            else
            {
                grpAba.Enabled = false;
                grpOrigin.Enabled = true;
            }

        }
    }
}
