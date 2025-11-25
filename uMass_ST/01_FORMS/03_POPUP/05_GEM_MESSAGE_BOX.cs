using System;
using System.Windows.Forms;

using uMass_ST.Processes;
using uMass_ST.Libraries;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Forms
{
    /// <summary>
    /// Message box form class
    /// </summary>
    public partial class POPUP_GEM_MESSAGE_BOX : Form
    {
        int Count = 0;
        /// <summary>
        /// Message box form class
        /// </summary>
        public POPUP_GEM_MESSAGE_BOX()
        {
            InitializeComponent();
            this.Text = Definitions.DEF_MACHINE._MACHINE_NAME;
        }

        public void SetWorkText(string sMsg, bool isShowDlg, bool isAutoClose = false)
        {
            var strMsg = string.Empty;

            try
            {
                if (this.InvokeRequired) // If cross-thread 
                {
                    this.BeginInvoke(new MethodInvoker(delegate
                    {
                        mlblMsg.Text = sMsg;
                        this.StartPosition = FormStartPosition.CenterScreen;
                        this.TopMost = true;

                        if (isAutoClose)
                        {
                            timer1.Enabled = true;
                            Count = 0;
                        }

                        if (isShowDlg)
                            this.ShowDialog();
                        else
                            this.Show();
                    }));
                }
                else
                {
                    mlblMsg.Text = sMsg;
                    this.StartPosition = FormStartPosition.CenterScreen;
                    this.TopMost = true;

                    if (isAutoClose)
                    {
                        timer1.Enabled = true;
                        Count = 0;
                    }

                    if (isShowDlg)
                        this.ShowDialog();
                    else
                        this.Show();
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
                        this.Hide();
                    }));
                }
                else
                {
                    //set dialog result
                    DialogResult = DialogResult.Yes;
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

        public void AutoClose()
        {
            try
            {
                if (this.InvokeRequired) // If cross-thread 
                {
                    this.BeginInvoke(new MethodInvoker(delegate
                    {
                        //set dialog result
                        DialogResult = DialogResult.Yes;
                        this.Hide();
                    }));
                }
                else
                {
                    //set dialog result
                    DialogResult = DialogResult.Yes;
                    this.Hide();
                }
            }
            catch
            {
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if(Count >= 3)
            {
                AutoClose();
                timer1.Enabled = false;
            }
            Count++;
        }
    }
}
