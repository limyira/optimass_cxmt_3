using System;
using System.Drawing;
using System.Windows.Forms;

using uMass_ST.Libraries;
using uMass_ST.Utilities;
using uMass_ST.Processes;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Forms
{
    enum EDIT
    {
	    EDIT_CMD_UNIT,
	    EDIT_POS_SPEED,
	    EDIT_JOG_SPEED ,
	    EDIT_HOME_SPEED,
        EDIT_HOME_OFFSET,
        EDIT_P_SW_LIMIT,
	    EDIT_N_SW_LIMIT,
	    EDIT_ACTUAL_POS,

        EDIT_PARAM_MAX,
    };

    enum CHK
    {
	    CHK_UPDATE,
	    CHK_ERROR,
	    CHK_SERVO_ON,
	    CHK_HOME_SWITCH,
	    CHK_P_LIMIT,
	    CHK_N_LIMIT,
	    CHK_MOVING,
	    CHK_IN_POSITION,
	    CHK_HOME_COMPLETE,

	    CHK_PARAM_MAX,
    };

    public partial class FORM_SERVO : Form
    {
        const int BORDER_SIZE = 2;

        public AXIS m_nAxisNo;

        Telerik.WinControls.UI.RadMaskedEditBox[] EditParam;
        Telerik.WinControls.UI.RadCheckBox[] CheckParam;
        
        public CMotion Motion;
        ProcessMain _procMain;

        public FORM_SERVO(ProcessMain procMain)
        {
            InitializeComponent();
            
            Motion = procMain.ProcDevice.Motion;
            _procMain = procMain;

            InitializeModuleControlers();

            Motion.LoadMotorParam();

            EditParam = new Telerik.WinControls.UI.RadMaskedEditBox[(int)EDIT.EDIT_PARAM_MAX];
            CheckParam = new Telerik.WinControls.UI.RadCheckBox[(int)CHK.CHK_PARAM_MAX];

            for (int i = 0; i < (int)EDIT.EDIT_PARAM_MAX; i++)
                EditParam[i] = this.FindComponent<Telerik.WinControls.UI.RadMaskedEditBox>("editParam" + (i + 1).ToString()) as Telerik.WinControls.UI.RadMaskedEditBox;

            for (int i = 0; i < (int)CHK.CHK_PARAM_MAX; i++)
                CheckParam[i] = this.FindComponent<Telerik.WinControls.UI.RadCheckBox>("chkStatus_" + i.ToString()) as Telerik.WinControls.UI.RadCheckBox;

            this.Refresh();

            m_nAxisNo = 0;
        }

        private void InitializeModuleControlers()
        {
            if (Motion == null)
                Motion = new CMotion();
        }

        public void DataRefresh()
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new EventHandler(delegate
                {
                    EditParam[(int)EDIT.EDIT_CMD_UNIT].Text = Motion.m_MotionParam[(int)m_nAxisNo].fCommandUnit.ToString("F4");
                    EditParam[(int)EDIT.EDIT_POS_SPEED].Text = Utility.FloatToString(Motion.m_MotionParam[(int)m_nAxisNo].fPositionSpeed);
                    EditParam[(int)EDIT.EDIT_HOME_SPEED].Text = Utility.FloatToString(Motion.m_MotionParam[(int)m_nAxisNo].fHomeSpeed);
                    EditParam[(int)EDIT.EDIT_P_SW_LIMIT].Text = Utility.FloatToString(Motion.m_MotionParam[(int)m_nAxisNo].fPositiveLimit);
                    EditParam[(int)EDIT.EDIT_N_SW_LIMIT].Text = Utility.FloatToString(Motion.m_MotionParam[(int)m_nAxisNo].fNegativeLimit);
                    EditParam[(int)EDIT.EDIT_JOG_SPEED].Text = Utility.FloatToString(Motion.m_MotionParam[(int)m_nAxisNo].fJogSpeed);
                    EditParam[(int)EDIT.EDIT_HOME_OFFSET].Text = Utility.FloatToString(Motion.m_MotionParam[(int)m_nAxisNo].fHomeOffset);

                    EditParam[(int)EDIT.EDIT_CMD_UNIT].Enabled = false;
                    EditParam[(int)EDIT.EDIT_POS_SPEED].Enabled = false;
                    EditParam[(int)EDIT.EDIT_HOME_SPEED].Enabled = false;
                    EditParam[(int)EDIT.EDIT_P_SW_LIMIT].Enabled = false;
                    EditParam[(int)EDIT.EDIT_N_SW_LIMIT].Enabled = false;
                    EditParam[(int)EDIT.EDIT_JOG_SPEED].Enabled = false;
                    EditParam[(int)EDIT.EDIT_HOME_OFFSET].Enabled = false;

                    btnSave.Enabled = false;
                }));
            }
            else
            {
                EditParam[(int)EDIT.EDIT_CMD_UNIT].Text = Motion.m_MotionParam[(int)m_nAxisNo].fCommandUnit.ToString("F4");
                EditParam[(int)EDIT.EDIT_POS_SPEED].Text = Utility.FloatToString(Motion.m_MotionParam[(int)m_nAxisNo].fPositionSpeed);
                EditParam[(int)EDIT.EDIT_HOME_SPEED].Text = Utility.FloatToString(Motion.m_MotionParam[(int)m_nAxisNo].fHomeSpeed);
                EditParam[(int)EDIT.EDIT_P_SW_LIMIT].Text = Utility.FloatToString(Motion.m_MotionParam[(int)m_nAxisNo].fPositiveLimit);
                EditParam[(int)EDIT.EDIT_N_SW_LIMIT].Text = Utility.FloatToString(Motion.m_MotionParam[(int)m_nAxisNo].fNegativeLimit);
                EditParam[(int)EDIT.EDIT_JOG_SPEED].Text = Utility.FloatToString(Motion.m_MotionParam[(int)m_nAxisNo].fJogSpeed);
                EditParam[(int)EDIT.EDIT_HOME_OFFSET].Text = Utility.FloatToString(Motion.m_MotionParam[(int)m_nAxisNo].fHomeOffset);

                EditParam[(int)EDIT.EDIT_CMD_UNIT].Enabled = false;
                EditParam[(int)EDIT.EDIT_POS_SPEED].Enabled = false;
                EditParam[(int)EDIT.EDIT_HOME_SPEED].Enabled = false;
                EditParam[(int)EDIT.EDIT_P_SW_LIMIT].Enabled = false;
                EditParam[(int)EDIT.EDIT_N_SW_LIMIT].Enabled = false;
                EditParam[(int)EDIT.EDIT_JOG_SPEED].Enabled = false;
                EditParam[(int)EDIT.EDIT_HOME_OFFSET].Enabled = false;

                btnSave.Enabled = false;
            }
        }

        public void GetStatusCheck()
        {
            EditParam[(int)EDIT.EDIT_ACTUAL_POS].Text = Utility.FloatToLongString(Motion.GetActPosition(m_nAxisNo));

            MOTION_STATUS status = Motion.GetMotorStatus(m_nAxisNo);

            if (!CheckParam[(int)CHK.CHK_ERROR].Checked && status.bError)
                CheckParam[(int)CHK.CHK_ERROR].Checked = true;
            else if (CheckParam[(int)CHK.CHK_ERROR].Checked && !status.bError)
                CheckParam[(int)CHK.CHK_ERROR].Checked = false;

            if (!CheckParam[(int)CHK.CHK_SERVO_ON].Checked && status.bServoOn)
                CheckParam[(int)CHK.CHK_SERVO_ON].Checked = true;
            else if (CheckParam[(int)CHK.CHK_SERVO_ON].Checked && !status.bServoOn)
                CheckParam[(int)CHK.CHK_SERVO_ON].Checked = false;

            if (!CheckParam[(int)CHK.CHK_MOVING].Checked && status.bMoving)
                CheckParam[(int)CHK.CHK_MOVING].Checked = true;
            else if (CheckParam[(int)CHK.CHK_MOVING].Checked && !status.bMoving)
                CheckParam[(int)CHK.CHK_MOVING].Checked = false;

            if (!CheckParam[(int)CHK.CHK_IN_POSITION].Checked && status.bInPosition)
                CheckParam[(int)CHK.CHK_IN_POSITION].Checked = true;
            else if (CheckParam[(int)CHK.CHK_IN_POSITION].Checked && !status.bInPosition)
                CheckParam[(int)CHK.CHK_IN_POSITION].Checked = false;

            if (!CheckParam[(int)CHK.CHK_HOME_SWITCH].Checked && status.bOriginSensor)
                CheckParam[(int)CHK.CHK_HOME_SWITCH].Checked = true;
            else if (CheckParam[(int)CHK.CHK_HOME_SWITCH].Checked && !status.bOriginSensor)
                CheckParam[(int)CHK.CHK_HOME_SWITCH].Checked = false;

            if (!CheckParam[(int)CHK.CHK_HOME_COMPLETE].Checked && status.bReturningOk)
                CheckParam[(int)CHK.CHK_HOME_COMPLETE].Checked = true;
            else if (CheckParam[(int)CHK.CHK_HOME_COMPLETE].Checked && !status.bReturningOk)
                CheckParam[(int)CHK.CHK_HOME_COMPLETE].Checked = false;

            if (!CheckParam[(int)CHK.CHK_P_LIMIT].Checked && status.bPositiveLimit)
                CheckParam[(int)CHK.CHK_P_LIMIT].Checked = true;
            else if (CheckParam[(int)CHK.CHK_P_LIMIT].Checked && !status.bPositiveLimit)
                CheckParam[(int)CHK.CHK_P_LIMIT].Checked = false;

            if (!CheckParam[(int)CHK.CHK_N_LIMIT].Checked && status.bNegativeLimit)
                CheckParam[(int)CHK.CHK_N_LIMIT].Checked = true;
            else if (CheckParam[(int)CHK.CHK_N_LIMIT].Checked && !status.bNegativeLimit)
                CheckParam[(int)CHK.CHK_N_LIMIT].Checked = false;
        }

        #region <Winform events>
        private void FORM_SERVO_Load(object sender, EventArgs e)
        {
            editParam1.MaskedEditBoxElement.Fill.BackColor = Color.White;
            editParam1.MaskedEditBoxElement.TextBoxItem.BackColor = Color.White;
            editParam2.MaskedEditBoxElement.Fill.BackColor = Color.White;
            editParam2.MaskedEditBoxElement.TextBoxItem.BackColor = Color.White;
            editParam3.MaskedEditBoxElement.Fill.BackColor = Color.White;
            editParam3.MaskedEditBoxElement.TextBoxItem.BackColor = Color.White;
            editParam4.MaskedEditBoxElement.Fill.BackColor = Color.White;
            editParam4.MaskedEditBoxElement.TextBoxItem.BackColor = Color.White;
            editParam5.MaskedEditBoxElement.Fill.BackColor = Color.White;
            editParam5.MaskedEditBoxElement.TextBoxItem.BackColor = Color.White;
            editParam6.MaskedEditBoxElement.Fill.BackColor = Color.White;
            editParam6.MaskedEditBoxElement.TextBoxItem.BackColor = Color.White;
            editParam7.MaskedEditBoxElement.Fill.BackColor = Color.White;
            editParam7.MaskedEditBoxElement.TextBoxItem.BackColor = Color.White;
            editParam8.MaskedEditBoxElement.Fill.BackColor = Color.White;
            editParam8.MaskedEditBoxElement.TextBoxItem.BackColor = Color.White;

            chkStatus_1.ButtonElement.TextElement.ForeColor = Color.White;
            chkStatus_2.ButtonElement.TextElement.ForeColor = Color.White;
            chkStatus_3.ButtonElement.TextElement.ForeColor = Color.White;
            chkStatus_4.ButtonElement.TextElement.ForeColor = Color.White;
            chkStatus_5.ButtonElement.TextElement.ForeColor = Color.White;
            chkStatus_6.ButtonElement.TextElement.ForeColor = Color.White;
            chkStatus_7.ButtonElement.TextElement.ForeColor = Color.White;
            chkStatus_8.ButtonElement.TextElement.ForeColor = Color.White;

            Refresh();
            DataRefresh();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            strMsg = "Servo Save Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            Motion.m_MotionParam[(int)m_nAxisNo].fCommandUnit = Convert.ToDouble(EditParam[(int)EDIT.EDIT_CMD_UNIT].Text);
            Motion.m_MotionParam[(int)m_nAxisNo].fPositionSpeed = Convert.ToDouble(EditParam[(int)EDIT.EDIT_POS_SPEED].Text);
            Motion.m_MotionParam[(int)m_nAxisNo].fHomeSpeed = Convert.ToDouble(EditParam[(int)EDIT.EDIT_HOME_SPEED].Text);

            Motion.m_MotionParam[(int)m_nAxisNo].fPositiveLimit = Convert.ToDouble(EditParam[(int)EDIT.EDIT_P_SW_LIMIT].Text);
            Motion.m_MotionParam[(int)m_nAxisNo].fNegativeLimit = Convert.ToDouble(EditParam[(int)EDIT.EDIT_N_SW_LIMIT].Text);

            Motion.m_MotionParam[(int)m_nAxisNo].fJogSpeed = Convert.ToDouble(EditParam[(int)EDIT.EDIT_JOG_SPEED].Text);
            Motion.m_MotionParam[(int)m_nAxisNo].fHomeOffset = Convert.ToDouble(EditParam[(int)EDIT.EDIT_HOME_OFFSET].Text);

            Motion.SaveMotorParam();

            _procMain.ProcDevice.UpdateECID();
            DataRefresh();
        }

        private void btnServoOn_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            strMsg = "Servo ServoOn Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            MOTION_STATUS status = Motion.GetMotorStatus(m_nAxisNo);

            if ((int)m_nAxisNo > -1)
                Motion.ServoON(m_nAxisNo);
        }

        private void btnServoOff_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            strMsg = "Servo ServoOff Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            if ((int)m_nAxisNo > -1)
                Motion.ServoOFF(m_nAxisNo);
        }

        private void btnAlarmReset_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            strMsg = "Servo AlarmReset Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            if ((int)m_nAxisNo > -1)
                Motion.AlarmReset(m_nAxisNo);
        }

        private void btnHomming_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            strMsg = "Servo Homming Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            if ((int)m_nAxisNo != -1)
            {
                if (Motion.GetAxisReady(m_nAxisNo))
                    Motion.Homming(m_nAxisNo);
            }
        }

        private void btnJogNegativeMove_MouseDown(object sender, MouseEventArgs e)
        {
            if ((int)m_nAxisNo != -1)
            {
                if (Motion.GetAxisReady(m_nAxisNo))
                {
                    if (checkStep.Checked)
                        Motion.MoveREL(m_nAxisNo, -Convert.ToDouble(txtStepRange.Text));
                    else
                        Motion.Jog(m_nAxisNo, false, Motion.m_MotionParam[(int)m_nAxisNo].fJogSpeed);
                }
            }
        }

        private void btnJogPositiveMove_MouseDown(object sender, MouseEventArgs e)
        {
            if ((int)m_nAxisNo != -1)
            {
                if (Motion.GetAxisReady(m_nAxisNo))
                {
                    if (checkStep.Checked)
                        Motion.MoveREL(m_nAxisNo, Convert.ToDouble(txtStepRange.Text));
                    else
                        Motion.Jog(m_nAxisNo, true, Motion.m_MotionParam[(int)m_nAxisNo].fJogSpeed);
                }
            }
        }

        private void btnJogMove_MouseUp(object sender, MouseEventArgs e)
        {
            if ((int)m_nAxisNo != -1)
                if (!checkStep.Checked) Motion.Stop(m_nAxisNo);
        }

        private void btnStopAll_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            strMsg = "Servo StopAll Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            Motion.StopAll();
        }

        private void checkStep_CheckedChanged(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            strMsg = "Servo checkStep Checked Changed";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            if (checkStep.Checked) txtStepRange.Enabled = true;
            else txtStepRange.Enabled = false;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            strMsg = "Servo Edit Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            if (!btnSave.Enabled)
            {
                EditParam[(int)EDIT.EDIT_CMD_UNIT].Enabled = true;
                EditParam[(int)EDIT.EDIT_P_SW_LIMIT].Enabled = true;
                EditParam[(int)EDIT.EDIT_N_SW_LIMIT].Enabled = true;
                EditParam[(int)EDIT.EDIT_POS_SPEED].Enabled = true;
                EditParam[(int)EDIT.EDIT_HOME_SPEED].Enabled = true;
                EditParam[(int)EDIT.EDIT_JOG_SPEED].Enabled = true;
                EditParam[(int)EDIT.EDIT_HOME_OFFSET].Enabled = true;
                btnSave.Enabled = true;
            }
            else
            {
                btnSave.Enabled = false;
                DataRefresh();
            }
        }
        #endregion </Winform events>
    }
}
