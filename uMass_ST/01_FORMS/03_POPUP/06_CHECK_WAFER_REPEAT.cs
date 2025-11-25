using System;
using System.Windows.Forms;

using uMass_ST.Processes;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Forms
{
    public partial class POPUP_CHECK_WAFER_REPEAT : Form
    {
        private ProcessDevice _procDevice;
        private ProcessMain _procMain;

        public POPUP_CHECK_WAFER_REPEAT(ProcessMain procMain)
        {
            InitializeComponent();

            _procMain = procMain;
            _procDevice = procMain.ProcDevice;

            this.Text = uMass_ST.Definitions.DEF_MACHINE._MACHINE_NAME;
            InitControl();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.ShowDialog();
        }

        private void InitControl()
        {
            if (this.InvokeRequired) // If cross-thread 
            {
                this.BeginInvoke(new MethodInvoker(delegate
                {
                    numRepeatNum.Minimum = 1;
                    numRepeatNum.Maximum = 100000;
                    numRepeatNum.Value = _procDevice._nMscTotalCount;
                }));
            }
            else
            {
                numRepeatNum.Minimum = 1;
                numRepeatNum.Maximum = 100000;
                numRepeatNum.Value = _procDevice._nMscTotalCount;
            }
            _timerClock.Enabled = true;
        }

        private void timer_Clock_Tick(object sender, EventArgs e)
        {
            if (this.InvokeRequired) // If cross-thread 
            {
                this.BeginInvoke(new MethodInvoker(delegate
                {
                    lblRepeatCount.Text = _procDevice._nMscNowCount.ToString() + " / " + _procDevice._nMscTotalCount.ToString();
                }));
            }
            else
                lblRepeatCount.Text = _procDevice._nMscNowCount.ToString() + " / " + _procDevice._nMscTotalCount.ToString();
        }

        /// <summary>
        /// button start click event function
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnStart_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            strMsg = "Check Wafer Repeat Start Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);
            
            try
            {
                if (this.InvokeRequired) // If cross-thread 
                {
                    this.BeginInvoke(new MethodInvoker(delegate
                    {
                        _procDevice._nMscTotalCount = Convert.ToInt32(numRepeatNum.Value);
                        _procDevice._MscRun = true;
                        _procDevice._MscRepeat = true;
                        //set dialog result
                        DialogResult = DialogResult.Yes;
                        _procMain.FormJobs._frmJobsMain.groupChangeEnable(false);
                        this.Hide();
                    }));
                }
                else
                {
                    _procDevice._nMscTotalCount = Convert.ToInt32(numRepeatNum.Value);
                    _procDevice._MscRun = true;
                    _procDevice._MscRepeat = true;
                    _procMain.FormJobs._frmJobsMain.groupChangeEnable(false);
                    //set dialog result
                    DialogResult = DialogResult.Yes;
                    this.Hide();
                }
            }
            catch
            {
                strMsg = "Check Wafer Repeat Start Click Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
        }

        /// <summary>
        /// button cancle click event function
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnCancle_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            strMsg = "Check Wafer Repeat Cancle Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            try
            {
                if (this.InvokeRequired) // If cross-thread 
                {
                    this.BeginInvoke(new MethodInvoker(delegate
                    {
                        //set dialog result
                        DialogResult = DialogResult.No;
                        this.Hide();
                    }));
                }
                else
                {
                    //set dialog result
                    DialogResult = DialogResult.No;
                    this.Hide();
                }
            }
            catch
            {
                strMsg = "Check Wafer Repeat Cancle Click Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
        }

        /// <summary>
        /// button stop click event function
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnStop_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            strMsg = "Check Wafer Repeat Stop Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            try
            {
                if (this.InvokeRequired) // If cross-thread 
                {
                    this.BeginInvoke(new MethodInvoker(delegate
                    {
                        _procDevice._nMscTotalCount = 1;
                        _procDevice._MscRun = false;
                        //set dialog result
                        DialogResult = DialogResult.No;
                        this.Hide();
                    }));
                }
                else
                {
                    _procDevice._nMscTotalCount = 1;
                    _procDevice._MscRun = false;
                    //set dialog result
                    DialogResult = DialogResult.No;
                    this.Hide();
                }
            }
            catch
            {
                strMsg = "Check Wafer Repeat Stop Click Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
        }
        private void POPUP_CHECK_WAFER_REPEAT_Load(object sender, EventArgs e)
        {
            if (_procDevice._MscRun)
                btnStart.Enabled = false;
            else
                btnStart.Enabled = true;
        }
    }
}
