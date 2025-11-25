using System;
using System.Windows.Forms;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Forms
{
    public partial class POPUP_INPUT_WAFER_DATA : Form
    {
        public POPUP_INPUT_WAFER_DATA()
        {
            InitializeComponent();
            
            this.Text = uMass_ST.Definitions.DEF_MACHINE._MACHINE_NAME;
            InitControl();
        }

        private void InitControl()
        {
            cmbWaferPos.Items.Add("NO_WAFER");
            cmbWaferPos.Items.Add("CHECK_WAFER");
            cmbWaferPos.Items.Add("LOADPORT_LEFT");
            cmbWaferPos.Items.Add("LOADPORT_RIGHT");
            cmbWaferPos.SelectedIndex = 0;
            numSlotNum.Minimum = 1;
            numSlotNum.Maximum = 25;
            numSlotNum.Enabled = false;
        }

        public void SetControl(int nNo, int nSlot)
        {
            cmbWaferPos.SelectedIndex = nNo;
            numSlotNum.Value = nSlot;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ShowDialog();
        }

        public string GetControl()
        {
            string strText = string.Empty;

            if (cmbWaferPos.Text == "NO_WAFER" || cmbWaferPos.Text == "CHECK_WAFER")
                strText = cmbWaferPos.Text;
            else
            {
                string[] strSplit = cmbWaferPos.Text.Split('_');
                strText = strSplit[1] + "_" + numSlotNum.Value.ToString();
            }
            return strText;
        }

        /// <summary>
        /// button yes click event function
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnYes_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            strMsg = "Input Wafer Data Yes Button Click";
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
                strMsg = "Input Wafer Data Yes Click Error.";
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
            strMsg = "Input Wafer Data No Button Click";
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
                strMsg = "Input Wafer Data No Click Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
        }

        private void cmbWaferPos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cmbWaferPos.SelectedIndex > 1)
                numSlotNum.Enabled = true;
            else
                numSlotNum.Enabled = false;
        }
    }
}
