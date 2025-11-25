using System;
using System.Windows.Forms;
using Telerik.WinControls.UI;

using uMass_ST.Libraries;
using uMass_ST.Processes;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Forms
{
    /// <summary>
    /// Graph extend class
    /// </summary>
    public partial class FORM_GRAPH : RadForm
    {
        private ProcessMain _procMain;
        RealChart lpl;
        RadGridView ResultData;
        int[] nChkData = new int[5];
        int nChkCnt = 0;
        bool isType = false;

        /// <summary>
        /// class 생성자
        /// </summary>
        public FORM_GRAPH(ProcessMain procMain, RadGridView RadData, bool Type)
        {
            InitializeComponent();

            _procMain = procMain;
            ResultData = RadData;
            isType = Type;
        }

        private void FORM_GRAPH_Load(object sender, EventArgs e)
        {
            lpl = new RealChart();

            lpl.SetName("Result");
            lpl.SetRangeX(DateTime.Parse(ResultData.Rows[0].Cells[1].Value.ToString()), DateTime.Parse(ResultData.Rows[ResultData.Rows.Count - 1].Cells[1].Value.ToString()));
            
            lpl.Dock = DockStyle.Fill;

            panel1.Controls.Add(lpl);

            chkMass.Checked = true;
            chkPressure.Checked = true;
            chkBalance.Checked = true;

            nChkData[0] = 1;
            nChkData[1] = 3;
            nChkData[2] = 2;
            nChkCnt = 3;
            ViewData(nChkData);
        }

        private void ViewData(int[] CheckData)
        {
            var configMachine = _procMain.ProcSetup.GetMachineConfig();

            lpl.SetRangeY(configMachine, ResultData, CheckData, isType);
            lpl.UpdateChart(ResultData, CheckData, isType);
        }

        private void chk_CheckedChanged(object sender, EventArgs e)
        {
            var btn = (CheckBox)sender;

            var strMsg = string.Empty;
            strMsg = "Graph Checked Changed";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            if (btn.Checked)
            {
                nChkCnt++;
                nChkData[Convert.ToInt32(btn.Tag)] = nChkCnt;
            }
            else
            {
                nChkCnt--;
                for(int i = 0; i < nChkData.Length; i++)
                {
                    if (nChkData[i] > nChkData[Convert.ToInt32(btn.Tag)])
                    {
                        if (nChkData[i] != 0)
                            nChkData[i]--;
                    }
                }
                nChkData[Convert.ToInt32(btn.Tag)] = 0;
            }

            ViewData(nChkData);
        }
    }
    // End class /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
}
