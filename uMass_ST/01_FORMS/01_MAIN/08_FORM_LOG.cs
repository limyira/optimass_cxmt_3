using System;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Forms
{
    public partial class FORM_LOG : Form
    {
        #region <Properties>
        private delegate void SetTextCallback(string strMsg);
        public delegate void SetTextCallbackOption(string text, bool option);
        
        private FORM_MAIN _frmMain;
        private string _logPath;
        #endregion </Properties>

        public FORM_LOG(FORM_MAIN frmMain, string logPath)
        {
            InitializeComponent();
            _frmMain = frmMain;
            _logPath = logPath;

            AssignLogFormAndPath(this, logPath);

            SetListBoxMultiLine(listBox_Logging);
        }

        private void SetLogEnd(string strLog, bool log = true)
        {
            if (this.listBox_Logging.InvokeRequired)
            {
                SetTextCallbackOption delega = new SetTextCallbackOption(SetLogEnd);
                this.BeginInvoke(delega, new object[] { strLog, log });
            }

            if (this.listBox_Logging.Items.Count > 500)
                this.listBox_Logging.Items.RemoveAt(0);

            int nEnd_list = listBox_Logging.Items.Count - 1;
            listBox_Logging.SelectedIndex = nEnd_list;
        }

        public void WriteLogs(string strMsg)
        {
            if (this.listBox_Logging.InvokeRequired)
            {
                this.BeginInvoke(new SetTextCallback(WriteLogData), new object[] { strMsg });
            }
            else
                WriteLogData(strMsg);
        }

        private void WriteLogData(string strMsg)
        {
            listBox_Logging.Items.Add(strMsg);

            SetLogEnd(strMsg);
        }

        public void WriteLogToStatusbar(string strLogMsg, int nMsgType)
        {
            if (_frmMain == null)
                return;

            //if (_frmMain.Visible == false)
            //    return;

            if (_frmMain.InvokeRequired) // If cross-thread 
            {
                _frmMain.BeginInvoke(new MethodInvoker(delegate
                {
                    _frmMain.SetLabelStatus(strLogMsg, nMsgType);
                }));
            }
            else
                _frmMain.SetLabelStatus(strLogMsg, nMsgType);
        }

        #region <ListBox Multi Lines>
        private static void SetListBoxMultiLine(ListBox lst)
        {
            lst.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            lst.MeasureItem += lst_MeasureItem;
            lst.DrawItem += lst_DrawItem;
        }

        private static void lst_MeasureItem(object sender, MeasureItemEventArgs e)
        {
            ListBox lst = sender as ListBox;
            e.ItemHeight = (int)e.Graphics.MeasureString(lst.Items[e.Index].ToString(), lst.Font, lst.Width).Height;
        }

        private static void lst_DrawItem(object sender, DrawItemEventArgs e)
        {
            try
            {
                ListBox lst = sender as ListBox;
                e.DrawBackground();
                e.DrawFocusRectangle();
                if (e.Index != -1)
                    e.Graphics.DrawString(lst.Items[e.Index].ToString(), e.Font, new SolidBrush(e.ForeColor), e.Bounds);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        #endregion </ListBox MultiLines>

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string strappname = Application.StartupPath + "\\LogView.exe";

            foreach (Process process in Process.GetProcesses())
            {
                if (process.ProcessName == "LogView")
                {
                    process.Kill();
                    Process.Start(strappname);
                    return;
                }
            }
            Process.Start(strappname);
        }
    }
}
