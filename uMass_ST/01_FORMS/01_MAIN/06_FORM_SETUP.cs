using System;
using System.Windows.Forms;

using uMass_ST.Definitions;
using uMass_ST.Processes;
using uMass_ST.Utilities;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Forms
{
    public partial class FORM_SETUP : Form
    {
        #region <Properties>
        private ProcessMain _procMain;
        private ProcessSetup _procSetup;

        public FORM_SETUP_SETTING FormSetupSetting;
        public FORM_SETUP_CONNECT FormSetupConnect;
        public FORM_SETUP_GEM FormSetupGem;
        #endregion </Properties>

        public FORM_SETUP(ProcessMain procMain)
        {
            InitializeComponent();

            _procMain = procMain;
            _procSetup = procMain.ProcSetup;

            InitUI();
            LoadInitMachineConfigurations();
        }

        private void InitUI()
        {
            FormSetupSetting = new FORM_SETUP_SETTING(_procMain);
            FormSetupConnect = new FORM_SETUP_CONNECT(_procMain);
            FormSetupGem = new FORM_SETUP_GEM(_procMain);

            WinFormUtils.CreateMainWindow(panelSetting, FormSetupSetting, WinFormUtils.SHOW_FORM._TRUE);
            WinFormUtils.CreateMainWindow(panelConnect, FormSetupConnect, WinFormUtils.SHOW_FORM._TRUE);
            WinFormUtils.CreateMainWindow(panelGem, FormSetupGem, WinFormUtils.SHOW_FORM._TRUE);

            radPageView.SelectedPage = radPageView.Pages[0];
        }

        private void LoadInitMachineConfigurations()
        {
            var configMachine = _procSetup.GetMachineConfig();
            var comPortsConns = new ComConnectInfo[(int)COM_DEVICE_ID.MAX];
            var ethernetConns = new EthernetConnectInfo[(int)ETHERNET.MAX];

            _procSetup.LoadCfg(ref configMachine);
            _procSetup.LoadConnectionConfig(ref comPortsConns, ref ethernetConns);

            FormSetupSetting.DisplayMachineConfigToUI(configMachine);
            FormSetupConnect.DisplayConnectionConfigToUI(comPortsConns, ethernetConns);
        }

        #region <Winform events>
        private void btnSave_Click(object sender, EventArgs e)
        {
            var configMachineBefore = _procSetup.GetMachineConfig();
            //Offset Log 추가
            var BeforeOffset = configMachineBefore.MassOffset;
            var strMsg = string.Empty;
            var configMachine = new MachineConfigModel();
            var comInfoConns = new ComConnectInfo[(int)COM_DEVICE_ID.MAX];
            var ethernetConns = new EthernetConnectInfo[(int)ETHERNET.MAX];

            strMsg = "Setup Save Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            try
            {
                if (!FormSetupSetting.CheckWaferCycleCheck())
                {
                    strMsg = "Check Wafer Cycle Error! Please Cycle!";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                    return;
                }

                strMsg = FormSetupSetting.CheckWaferSpecCheck();
                if (strMsg != string.Empty)
                {
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                    return;
                }

                FormSetupSetting.UpdateMachineConfigFromUI(ref configMachine);
                FormSetupConnect.UpdateConnectionConfigFromUI(ref comInfoConns, ref ethernetConns);

                if (!FormSetupSetting.FfuRpmLimitCheck())
                {
                    strMsg = "Please Check FFU Rpm Limit Value, Limit Range is 400 ~ 3200 Rpm";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                    return;
                }

                //FormSetupSetting.UpdateMachineConfigFromUI(ref configMachine);
                //FormSetupConnect.UpdateConnectionConfigFromUI(ref comInfoConns, ref ethernetConns);

                if (!configMachine.Wbs1Use && !configMachine.Wbs2Use)
                {
                    strMsg = "Wbs1, Wbs2 Disable all! Please Check!";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                    return;
                }

                _procSetup.UpdateMachineConfig(configMachine);
                if (!_procSetup.UpdateConnectionConfig(comInfoConns, ethernetConns))
                {
                    strMsg = "Update Connection Config Error!";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                    return;
                }

                //Offset Log 추가
                if (BeforeOffset != configMachine.MassOffset) WriteOffsetLog(configMachine.MassOffset);

                strMsg = _procSetup.SaveCfg();
                if (strMsg != string.Empty)
                {
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                    return;
                }

                if (!_procSetup.SaveConnectionConfig(comInfoConns, ethernetConns))
                {
                    strMsg = "Save Connection Config Error!";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                    return;
                }

                _procMain.FormManual.UpdateFromUI(configMachine);
                _procMain.FormJobs._frmJobsMain.UpdateFromUI(configMachine);

                _procMain.ProcDevice.UpdateECID();

                strMsg = "Machine Setting is saved";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WORK, SHOW_MSB._TRUE);
            }
            catch
            {
                strMsg = "Machine Setting is saved Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var configMachine = _procSetup.GetMachineConfig();
            var comPortsConns = new ComConnectInfo[(int)COM_DEVICE_ID.MAX];
            var ethernetConns = new EthernetConnectInfo[(int)ETHERNET.MAX];

            strMsg = "Setup Cancel Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            _procSetup.LoadConnectionConfig(ref comPortsConns, ref ethernetConns);
            FormSetupSetting.DisplayMachineConfigToUI(configMachine);
            FormSetupConnect.DisplayConnectionConfigToUI(comPortsConns, ethernetConns);
        }

        private void radPageView_SelectedPageChanged(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Setup Page View Selected Page Changed";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            if (radPageView.SelectedPage == radPageView.Pages[1])
                FormSetupConnect.UpdateUIControl();
        }
        #endregion </Winform events>
        private void FORM_SETUP_VisibleChanged(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var configMachine = _procSetup.GetMachineConfig();
            var comPortsConns = new ComConnectInfo[(int)COM_DEVICE_ID.MAX];
            var ethernetConns = new EthernetConnectInfo[(int)ETHERNET.MAX];

            _procSetup.LoadConnectionConfig(ref comPortsConns, ref ethernetConns);
            FormSetupSetting.DisplayMachineConfigToUI(configMachine);
            FormSetupConnect.DisplayConnectionConfigToUI(comPortsConns, ethernetConns);

            if (_procMain.ProcJobs._isReadOnly) btnSave.Enabled = false;
            else btnSave.Enabled = true;
        }
    }
}
