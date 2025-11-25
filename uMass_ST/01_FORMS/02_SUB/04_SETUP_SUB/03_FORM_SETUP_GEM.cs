using System;
using System.Windows.Forms;

using uMass_ST.Definitions;
using uMass_ST.Processes;

namespace uMass_ST.Forms
{
    public partial class FORM_SETUP_GEM : Form
    {
        #region <Properties>
        private ProcessDevice _procDevice;
        #endregion </Properties>

        public FORM_SETUP_GEM(ProcessMain procMain)
        {
            InitializeComponent();

            _procDevice = procMain.ProcDevice;

            InitUI();
        }

        private void InitUI()
        {
            cbOHTModeLeft.Items.Add("MANUAL");
            cbOHTModeLeft.Items.Add("AUTO");
            cbOHTModeLeft.SelectedIndex = 0;

            cbOHTModeRight.Items.Add("MANUAL");
            cbOHTModeRight.Items.Add("AUTO");
            cbOHTModeRight.SelectedIndex = 0;

            cbPortId.Items.Add("LEFT");
            cbPortId.Items.Add("RIGHT");
            cbPortId.SelectedIndex = 0;

            cbModuleId.Items.Add("ARM_UP");
            cbModuleId.Items.Add("ARM_DOWN");
            cbModuleId.Items.Add("WBS1");
            cbModuleId.Items.Add("MSC");
            cbModuleId.Items.Add("WBS2");
            cbModuleId.Items.Add("MLC");
            cbModuleId.SelectedIndex = 0;
        }

        #region <Winform events>
        private void btnGemOffLine_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_CONTROL_STATE_CHANGED_Off_Line();
        }

        private void btnGemLocal_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_CONTROL_STATE_CHANGED_Local();
        }

        private void btnGemRemote_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_CONTROL_STATE_CHANGED_Remote();
        }

        private void btnGemInitToIdle_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_EQUIPMENT_PROCESS_STATE_CHANGED_INIT_TO_IDLE();
        }

        private void btnGemIdleToRun_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_EQUIPMENT_PROCESS_STATE_CHANGED_IDLE_TO_RUN();
        }

        private void btnGemRunToIdle_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_EQUIPMENT_PROCESS_STATE_CHANGED_RUN_TO_IDLE();
        }

        private void btnFoupReadyToLoad_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_FOUP_READY_TO_LOAD((LOADPORT_ID)(cbPortId.SelectedIndex + 1));
        }

        private void btnFoupArrived_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_FOUP_ARRIVED((LOADPORT_ID)(cbPortId.SelectedIndex + 1));
        }

        private void btnFoupReadyToUnload_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_FOUP_READY_TO_UNLOAD((LOADPORT_ID)(cbPortId.SelectedIndex + 1), txtFoupId.Text);
        }

        private void btnFoupRemoved_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_FOUP_REMOVED((LOADPORT_ID)(cbPortId.SelectedIndex + 1), txtFoupId.Text);
        }

        private void btnFoupIdRead_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_FOUP_ID_READ((LOADPORT_ID)(cbPortId.SelectedIndex + 1), txtFoupId.Text);
        }

        private void btnFoupIdReadFailed_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_FOUP_ID_READ_FAILED((LOADPORT_ID)(cbPortId.SelectedIndex + 1), txtFoupId.Text);
        }

        private void btnFoupIdVerified_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_FOUP_ID_VERIFIED((LOADPORT_ID)(cbPortId.SelectedIndex + 1), txtFoupId.Text);
        }

        private void btnFoupSlotmapRead_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_FOUP_SLOTMAP_READ((LOADPORT_ID)(cbPortId.SelectedIndex + 1), txtFoupId.Text, txtSlotMap.Text);
        }

        private void btnFoupSlotmapReadFailed_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_FOUP_SLOTMAP_READ_FAILED((LOADPORT_ID)(cbPortId.SelectedIndex + 1), txtFoupId.Text, txtSlotMap.Text);
        }

        private void btnFoupDataCollect_Click(object sender, EventArgs e)
        {
            byte[] temp = new byte[1024];
            _procDevice.Gem.SendS6F11_FOUP_DATA_COLLECT((LOADPORT_ID)(cbPortId.SelectedIndex + 1), txtFoupId.Text, txtLotId.Text, txtPPId.Text, temp, DateTime.Now);
        }

        private void btnProcessingSetup_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_PROCESSING_SETUP((LOADPORT_ID)(cbPortId.SelectedIndex + 1), txtFoupId.Text, txtLotId.Text, txtPPId.Text);
        }

        private void btnProcessingStart_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_PROCESSING_START((LOADPORT_ID)(cbPortId.SelectedIndex + 1), txtFoupId.Text, txtLotId.Text, txtPPId.Text);
        }

        private void btnProcessingEnd_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_PROCESSING_END(/*(LOADPORT_ID)(cbPortId.SelectedIndex + 1), txtFoupId.Text, txtLotId.Text, txtPPId.Text*/);
        }

        private void btnProcessingAbort_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_PROCESSING_ABORT((LOADPORT_ID)(cbPortId.SelectedIndex + 1), txtFoupId.Text, txtLotId.Text, txtPPId.Text);
        }

        private void btnProcessingPause_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_PROCESSING_PAUSE((LOADPORT_ID)(cbPortId.SelectedIndex + 1), txtFoupId.Text, txtLotId.Text, txtPPId.Text);
        }

        private void btnProcessingResume_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_PROCESSING_RESUME((LOADPORT_ID)(cbPortId.SelectedIndex + 1), txtFoupId.Text, txtLotId.Text, txtPPId.Text);
        }

        private void btnProcessingStop_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_PROCESSING_STOP((LOADPORT_ID)(cbPortId.SelectedIndex + 1), txtFoupId.Text, txtLotId.Text, txtPPId.Text);
        }

        private void btnProcessingCancel_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_PROCESSING_CANCEL((LOADPORT_ID)(cbPortId.SelectedIndex + 1), txtFoupId.Text, txtLotId.Text, txtPPId.Text);
        }

        private void btnWaferProcessStart_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_WAFER_PROCESS_START((LOADPORT_ID)(cbPortId.SelectedIndex + 1), txtFoupId.Text, txtLotId.Text, txtWaferId.Text, Convert.ToInt32(txtSlotNumber.Text));
        }

        private void btnWaferProcessEnd_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_WAFER_PROCESS_END((LOADPORT_ID)(cbPortId.SelectedIndex + 1), txtFoupId.Text, txtLotId.Text, txtWaferId.Text, Convert.ToInt32(txtSlotNumber.Text));
        }

        private void btnWaferDataCollect_Click(object sender, EventArgs e)
        {
            //byte[] temp = new byte[1024];
            MeasureData temp = new MeasureData();
            _procDevice.Gem.SendS6F11_WAFER_DATA_COLLECT((LOADPORT_ID)(cbPortId.SelectedIndex + 1), txtFoupId.Text, txtLotId.Text, txtWaferId.Text, temp, Convert.ToInt32(txtSlotNumber.Text));
        }

        private void btnWaferInToFoup_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_WAFER_IN_TO_FOUP((LOADPORT_ID)(cbPortId.SelectedIndex + 1), txtFoupId.Text, txtLotId.Text, txtWaferId.Text, Convert.ToInt32(txtSlotNumber.Text));
        }

        private void btnWaferOutOfFoup_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_WAFER_OUT_OF_FOUP((LOADPORT_ID)(cbPortId.SelectedIndex + 1), txtFoupId.Text, txtLotId.Text, txtWaferId.Text, Convert.ToInt32(txtSlotNumber.Text));
        }

        private void btnModuleWaferReceived_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_MODULE_WAFER_RECEIVED((LOADPORT_ID)(cbPortId.SelectedIndex + 1), txtFoupId.Text, txtLotId.Text, (MOVE_MODULE_ID)(cbModuleId.SelectedIndex + 1), txtWaferId.Text, Convert.ToInt32(txtSlotNumber.Text));
        }

        private void btnModuleWaferPorcessStart_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_MODULE_WAFER_PROCESS_START((LOADPORT_ID)(cbPortId.SelectedIndex + 1), txtFoupId.Text, txtLotId.Text, (MOVE_MODULE_ID)(cbModuleId.SelectedIndex + 1), txtWaferId.Text, Convert.ToInt32(txtSlotNumber.Text));
        }

        private void btnModuleWaferPorcessEnd_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_MODULE_WAFER_PROCESS_END((LOADPORT_ID)(cbPortId.SelectedIndex + 1), txtFoupId.Text, txtLotId.Text, (MOVE_MODULE_ID)(cbModuleId.SelectedIndex + 1), txtWaferId.Text, Convert.ToInt32(txtSlotNumber.Text));
        }

        private void btnModuleWaferRemoved_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_MODULE_WAFER_REMOVED((LOADPORT_ID)(cbPortId.SelectedIndex + 1), txtFoupId.Text, txtLotId.Text, (MOVE_MODULE_ID)(cbModuleId.SelectedIndex + 1), txtWaferId.Text, Convert.ToInt32(txtSlotNumber.Text));
        }

        private void btnPPIdChange_Click(object sender, EventArgs e)
        {
            byte[] PP_Body = new byte[1024];
            _procDevice.Gem.SendS6F11_PPID_CHANGE(txtPPId.Text, PP_Body);
        }

        private void btnPPIdSelect_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_PPID_SELECT(txtPPId.Text);
        }

        private void btnPPBodyDownload_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.SendS6F11_PPBODY_DOWNLOAD(txtPPId.Text);
        }

        private void btnPPBodyUpload_Click(object sender, EventArgs e)
        {
            byte[] PP_Body = new byte[1024];
            _procDevice.Gem.SendS6F11_PPBODY_UPLOAD(PP_Body, txtPPId.Text);
        }

        private void radButton3_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.GEMStart();
        }

        private void radButton4_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.GEMStop();
        }

        private void btnPJobDel_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.PJDelJobInfo(txtPJobID.Text);
        }

        private void btnCJobDel_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.CJDelJobInfo(txtCJobID.Text);
        }

        #endregion </Winform events>
    }
}
