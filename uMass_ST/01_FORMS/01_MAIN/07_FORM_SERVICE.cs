using System;
using System.Windows.Forms;

using uMass_ST.Processes;
using uMass_ST.Utilities;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Forms
{
    public partial class FORM_SERVICE : Form
    {
        #region <Properties>
        private ProcessMain _procMain;

        public FORM_SERVICE_MOTION FormServiceMotion;
        public FORM_SERVICE_IO FormServiceIO;
        #endregion </Properties>

        public FORM_SERVICE(ProcessMain procMain)
        {
            InitializeComponent();

            _procMain = procMain;

            InitUI();
        }

        public void InitUI()
        {
            FormServiceMotion = new FORM_SERVICE_MOTION(_procMain);
            FormServiceIO = new FORM_SERVICE_IO(_procMain);

            WinFormUtils.CreateMainWindow(panelMachine, FormServiceMotion, WinFormUtils.SHOW_FORM._TRUE);
            WinFormUtils.CreateMainWindow(panelIO, FormServiceIO, WinFormUtils.SHOW_FORM._TRUE);

            radPageView.SelectedPage = radPageView.Pages[0];
        }

        public void Stop()
        {
            FormServiceMotion?.Dispose();
            FormServiceIO?.Dispose();
        }

        private void radPageView_SelectedPageChanged(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Service Page View Selected Page Changed";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);
        }
    }
}
