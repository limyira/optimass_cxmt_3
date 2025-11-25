using System;
using System.Windows.Forms;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Forms
{
    public partial class POPUP_INPUT_VALUE : Form
    {
        public POPUP_INPUT_VALUE(bool isUseCheckBox)
        {
            InitializeComponent();

            this.Text = uMass_ST.Definitions.DEF_MACHINE._MACHINE_NAME;

            if (isUseCheckBox)
            {
                chkEnable.Visible = true;
                chkEnable.Text = "Disable All";
            }
            else
                chkEnable.Visible = false;
        }

        /// <summary>
        /// button yes click event function
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnYes_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            strMsg = "Input Value Yes Button Click";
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
                strMsg = "Input Value Yes Click Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
        }

        /// <summary>
        /// button no click event function
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnNo_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            strMsg = "Input Value No Button Click";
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
                strMsg = "Input Value No Click Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
        }

        private void chkEnable_CheckedChanged(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            strMsg = "Input Value Checked Changed";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            if (chkEnable.Checked)
                chkEnable.Text = "Enable All";
            else
                chkEnable.Text = "Disable All";
        }

        public bool GetChecked()
        {
            return chkEnable.Checked;
        }

        public void SetMsgTextCheckWafer(bool isYesNo, bool isShowDlg)
        {
            var strMsg = string.Empty;

            try
            {
                if (this.InvokeRequired) // If cross-thread 
                {
                    this.BeginInvoke(new MethodInvoker(delegate
                    {
                        chkEnable.Text = "Disable All";
                        chkEnable.Checked = false;
                        this.StartPosition = FormStartPosition.CenterScreen;
                        if (isShowDlg)
                            this.ShowDialog();
                        else
                            this.Show();
                    }));
                }
                else
                {
                    chkEnable.Text = "Disable All";
                    chkEnable.Checked = false;
                    this.StartPosition = FormStartPosition.CenterScreen;
                    if (isShowDlg)
                        this.ShowDialog();
                    else
                        this.Show();
                }
            }
            catch
            {
                strMsg = "Input Value SetMsgTextCheckWafer Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
        }
    }
}
