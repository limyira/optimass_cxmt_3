using System;
using System.Windows.Forms;
using System.Threading;

using uMass_ST.Processes;
using uMass_ST.Libraries;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Forms
{
    /// <summary>
    /// Message box form class
    /// </summary>
    public partial class POPUP_MESSAGE_BOX : Form
    {
        Thread _thr;
        private ProcessMain _procMain;
        /// <summary>
        /// Message box form class
        /// </summary>
        public POPUP_MESSAGE_BOX(ProcessMain procMain = null)
        {
            InitializeComponent();
            this.Text = Definitions.DEF_MACHINE._MACHINE_NAME;

            _procMain = procMain;
        }

        public void SetWorkText(string sMsg, bool isYesNo, bool isShowDlg, bool isSensorCheck = false)
        {
            var strMsg = string.Empty;

            try
            {
                if (this.InvokeRequired) // If cross-thread 
                {
                    this.BeginInvoke(new MethodInvoker(delegate
                    {
                        mlblMsg.Text = sMsg;

                        if (isYesNo)
                        {
                            btn_No.Visible = true;
                            btn_Yes.Size = new System.Drawing.Size(200, 56);
                            btn_No.Size = new System.Drawing.Size(200, 56);
                            btn_Yes.Location = new System.Drawing.Point(187, 152);
                            btn_No.Location = new System.Drawing.Point(393, 152);
                            btn_Yes.Text = "Yes";
                        }
                        else // Only yes btn
                        {
                            btn_No.Visible = false;
                            btn_Yes.Size = new System.Drawing.Size(400, 56);
                            btn_Yes.Location = new System.Drawing.Point(200, 152);
                            btn_Yes.Text = "OK";
                        }

                        this.StartPosition = FormStartPosition.CenterScreen;
                        this.TopMost = true;

                        if (isSensorCheck)
                        {
                            _procMain.ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BUZZER, AXT_BOOLEAN.TRUE);
                            timer1.Enabled = true;
                        }

                        if (isShowDlg)
                            this.ShowDialog();
                        else
                        {
                            if (_thr != null)
                            {
                                _thr.Join();
                                Thread.Sleep(100);

                                _thr.Abort();
                                _thr = null;
                            }

                            _thr = new Thread(new ThreadStart(ThreadShow));
                            _thr.Start();
                        }
                    }));
                }
                else
                {
                    mlblMsg.Text = sMsg;

                    if (isYesNo)
                    {
                        btn_No.Visible = true;
                        btn_Yes.Size = new System.Drawing.Size(200, 56);
                        btn_No.Size = new System.Drawing.Size(200, 56);
                        btn_Yes.Location = new System.Drawing.Point(187, 152);
                        btn_No.Location = new System.Drawing.Point(393, 152);
                        btn_Yes.Text = "Yes";
                    }
                    else // Only yes btn
                    {
                        btn_No.Visible = false;
                        btn_Yes.Size = new System.Drawing.Size(400, 56);
                        btn_Yes.Location = new System.Drawing.Point(200, 152);
                        btn_Yes.Text = "OK";
                    }

                    this.StartPosition = FormStartPosition.CenterScreen;
                    this.TopMost = true;

                    if (isSensorCheck)
                    {
                        _procMain.ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BUZZER, AXT_BOOLEAN.TRUE);
                        timer1.Enabled = true;
                    }

                    if (isShowDlg)
                        this.ShowDialog();
                    else
                    {
                        if (_thr != null)
                        {
                            _thr.Join();
                            Thread.Sleep(100);

                            _thr.Abort();
                            _thr = null;
                        }

                        _thr = new Thread(new ThreadStart(ThreadShow));
                        _thr.Start();
                    }
                }
            }
            catch
            {
            }
        }

        /// <summary>
        /// button yes click event function
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void mbtnYes_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Message Box Yes Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            try
            {
                if (this.InvokeRequired) // If cross-thread 
                {
                    this.BeginInvoke(new MethodInvoker(delegate
                    {
                        //set dialog result
                        DialogResult = DialogResult.Yes;
                        if (_procMain != null)
                            _procMain.ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BUZZER, AXT_BOOLEAN.FALSE);

                        this.Hide();
                    }));
                }
                else
                {
                    //set dialog result
                    DialogResult = DialogResult.Yes;
                    if (_procMain != null)
                        _procMain.ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BUZZER, AXT_BOOLEAN.FALSE);

                    this.Hide();
                }
            }
            catch
            {
            }
        }

        /// <summary>
        /// button no click event function
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void mbtnNo_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Message Box No Button Click";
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
            }
        }

        private void ThreadShow()
        {
            this.Show();
            Application.Run();
        }

        public void AutoClose()
        {
            var strMsg = string.Empty;

            strMsg = "Message Box Close";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            try
            {
                if (this.InvokeRequired) // If cross-thread 
                {
                    this.BeginInvoke(new MethodInvoker(delegate
                    {
                        //set dialog result
                        DialogResult = DialogResult.Yes;
                        _procMain.ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BUZZER, AXT_BOOLEAN.FALSE);
                        this.Hide();
                    }));
                }
                else
                {
                    //set dialog result
                    DialogResult = DialogResult.Yes;
                    _procMain.ProcDevice?.DioMapCtrl?.WriteOutBit(DIO_OUTPUT_B1_1.DO_TOWER_LAMP_BUZZER, AXT_BOOLEAN.FALSE);
                    this.Hide();
                }
            }
            catch
            {
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (_procMain.ProcDevice.DioStates.D106_DI_Light_Curtain_Sensing_On_1 && _procMain.ProcDevice.DioStates.D107_DI_Light_Curtain_Sensing_On_2)
            {
                AutoClose();
                timer1.Enabled = false;
            }
        }
    }
}
