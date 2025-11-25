using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

using uMass_ST.Processes;
using uMass_ST.Utilities;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Forms
{
    /// <summary>
    /// System initialization form class
    /// </summary>
    public partial class FORM_INIT_MACHINE : Form
    {
        #region <Defines>
        //Message callback
        private delegate void RunTimeMsgCallBack(string sMsg, Color fcolor);

        private const int TOGGLE_VIEW_DELAY = 500; //ms
       
        
        #endregion </Defines>
        /// <summary>
        /// Object of FormMain for show form when init finish
        /// </summary>
        private FORM_MAIN _frmMain;
        private FORM_RECOVERY _frmRecovery;
        private ProcessInitMachine _procInit;
        

        private uint _countMonitorTick = 0;
        /// <summary>
        /// LED Toggle view flag
        /// </summary>
        private bool _isToggleViewer = false;

        private ProcessMain _procMain;
        public bool testc = false;

        public FORM_INIT_MACHINE(bool testc)
        {
            this.testc = testc;
        }

        /// <summary>
        /// 생성자
        /// </summary>
        public FORM_INIT_MACHINE(FORM_MAIN frmMain, FORM_RECOVERY frmRecovery, ProcessInitMachine procInit)
        {
            InitializeComponent();
            lblAppTitle.Text = Definitions.DEF_MACHINE._MACHINE_NAME;

            _frmMain = frmMain;
            _frmRecovery = frmRecovery;
            _procInit = procInit;
        }
    

        private void FORM_INIT_MACHINE_Load(object sender, EventArgs e)
        {
            if (_procInit.IsError == true)
            {
                btnStart.Enabled = false;
                btnRecovery.Enabled = false;
            }
        }

        private void MonitorTick()
        {
            if (Win32.GetTickCount() - _countMonitorTick > TOGGLE_VIEW_DELAY)
            {
                _countMonitorTick = Win32.GetTickCount();
                _isToggleViewer = !_isToggleViewer;
            }

            if (_isToggleViewer)
                lblMessage.ForeColor = Color.White;
            else
                lblMessage.ForeColor = Color.DarkGray;
        }

        /// <summary>
        /// Run time message function
        /// </summary>
        /// <param name="sMsg">string message</param>
        public void SetRunTimeMsg(string sMsg, Color fcolor)
        {
            //check invoke
            if (lblMessage.InvokeRequired)
            {
                //create delegate
                var dFunc = new RunTimeMsgCallBack(SetRunTimeMsg);

                //add items
                try
                {
                    //Invoke
                    if (this != null)
                        lblMessage.Invoke(dFunc, sMsg, fcolor);
                }
                catch
                {
                }
            }
            else
            {
                //add items
                try
                {
                    //set label message
                    if (!lblMessage.IsDisposed)
                    {
                        lblMessage.Text = sMsg;
                        lblMessage.ForeColor = fcolor;
                    }

                    if (!lstBxJigRunMsg.IsDisposed)
                        lstBxJigRunMsg?.Items?.Add(sMsg);
                }
                catch
                {
                }
            }

            //try
            //{
            //    if (lblMessage.InvokeRequired)
            //    {
            //        lblMessage.BeginInvoke(new MethodInvoker(delegate
            //        {
            //            //set label message
            //            if (!lblMessage.IsDisposed)
            //            {
            //                lblMessage.Text = sMsg;
            //                lblMessage.ForeColor = fcolor;
            //            }

            //            if (!lstBxJigRunMsg.IsDisposed)
            //                lstBxJigRunMsg?.Items?.Add(sMsg);
            //        }));
            //    }
            //    else
            //    {
            //        //set label message
            //        if (!lblMessage.IsDisposed)
            //        {
            //            lblMessage.Text = sMsg;
            //            lblMessage.ForeColor = fcolor;
            //        }

            //        if (!lstBxJigRunMsg.IsDisposed)
            //            lstBxJigRunMsg?.Items?.Add(sMsg);
            //    }
            //}
            //catch
            //{ }
        }

        /// <summary>
        /// Form start function
        /// </summary>
        public void Start()
        {
            //set interval
            _tmrMonitor.Interval = 100;
            _tmrMonitor.Tick += TimerMonitor_Tick;
            _tmrMonitor.Start();
            //start timer
            _tmrMonitor.Enabled = false;

            lstBxJigRunMsg.Items.Clear();
        }

        private void TimerMonitor_Tick(object sender, EventArgs e)
        {
            _tmrMonitor.Enabled = false;

            MonitorTick();

            _tmrMonitor.Enabled = true;
        }

        /// <summary>
        /// Form stop function
        /// </summary>
        public void Stop()
        {
            //stop timer
            _tmrMonitor.Enabled = false;
        }

        public void btnStart_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Init Start Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);
            _procInit.AssignInitFormInstance(this);

            //Disable buttons
            btnStart.Enabled = false;
            btnRecovery.Enabled = false;
            btnShortcuts.Enabled = false;
            _tmrMonitor.Enabled = true;
            testc = true;
            //Start thread
            _procInit.StartRunInitializeMachine();

            if (_procInit.IsMachineInitialized)
            {
                Thread.Sleep(100);
                this.Hide();

                _frmMain.StartPosition = FormStartPosition.CenterScreen;
                _frmMain.WindowState = FormWindowState.Maximized;
            }

            _tmrMonitor.Enabled = false;
            btnRecovery.Enabled = true;
            btnShortcuts.Enabled = true;


        }

        private void btnRecovery_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
           
            strMsg = "Recovery Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            _procInit.AssignInitFormInstance(this);

            //Disable buttons
            btnStart.Enabled = false;
            btnRecovery.Enabled = false;
            btnShortcuts.Enabled = false;

            _tmrMonitor.Enabled = true;
            testc = false;
            //Start thread
            _procInit.StartRunInitializeMachine();

            if (_procInit.IsMachineInitialized)
            {
                Thread.Sleep(100);
                this.Hide();

                RunFormRecovery();
            }
           
            _tmrMonitor.Enabled = false;
            btnRecovery.Enabled = true;
            btnShortcuts.Enabled = true;
            //_procMain.FormManual.BtnMlcCalibration_Click(null, null);
        }

        /// <summary>
        /// button hide click event function
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnShortcuts_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Init Shortcuts Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            _procInit.AssignInitFormInstance(this);

            this.Hide();

            _frmMain.StartPosition = FormStartPosition.CenterScreen;
            _frmMain.WindowState = FormWindowState.Maximized;
        }

        /// <summary>
        /// button Close click event function
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Init Cancel Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            ////Form main close
            _procInit.StopInitializeMachine();
            _frmMain.Close();
            this.Close();
        }

        private void lblAppTitle_DoubleClick(object sender, EventArgs e)
        {
            _frmMain.GetMainProc().FormJobs._frmJobsMain.SetDryRun(!_frmMain.GetMainProc().ProcJobs.bDryRun);
        }

        private void radLabel5_DoubleClick(object sender, EventArgs e)
        {
            _frmMain.GetMainProc().ProcJobs.bGemPass = true;
        }

        private void RunFormRecovery()
        {
            //set startup position
            _frmRecovery.StartPosition = FormStartPosition.Manual;

            //set position
            _frmRecovery.StartPosition = FormStartPosition.CenterScreen;

            //set top most
            // later set optmost = true
            _frmRecovery.TopMost = false;

            //start from
            _frmRecovery.Start();

            //show form
            _frmRecovery.ShowDialog();

            ////stop form
            //_frmRecovery.Stop();

            //close
            _frmRecovery.Close();
            _frmRecovery = null;
            //_procMain.FormManual.BtnMlcCalibration_Click(null, null);
        }

    }
    // End Class //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
}
