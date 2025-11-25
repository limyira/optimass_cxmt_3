using System;
using System.Drawing;
using System.Windows.Forms;
using Telerik.WinControls.UI;

using uMass_ST.Libraries;
using uMass_ST.Processes;
using uMass_ST.Utilities;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Forms
{
    enum STATE_IMG_ID { Disable, normal, Error }

    public partial class FORM_SERVICE_IO : Form
    {
        #region <Properties>
        private CDIOMap _dioMap;
        private ProcessDevice _procDevice;

        private Timer _timerMonitor;
        private uint _tickCount;

        private bool _isErrVwToggle = false;
        #endregion </Properties>

        public FORM_SERVICE_IO(ProcessMain procMain)
        {
            InitializeComponent();

            _procDevice = procMain.ProcDevice;

            if (_procDevice.DioMapCtrl != null)
                _dioMap = _procDevice.DioMapCtrl;

            InitializeInTables(grdInputBoard1_1, typeof(DIO_INPUT_B1_1));
            InitializeInTables(grdInputBoard1_2, typeof(DIO_INPUT_B1_2));
            InitializeInTables(grdInputBoard1_3, typeof(DIO_INPUT_B1_3));
            InitializeInTables(grdInputBoard1_4, typeof(DIO_INPUT_B1_4));
            InitializeInTables(grdInputBoard2_1, typeof(DIO_INPUT_B2_1));

            InitializeOutTable(grdOutputBoard1_1, typeof(DIO_OUTPUT_B1_1));
            InitializeOutTable(grdOutputBoard1_2, typeof(DIO_OUTPUT_B1_2));
            InitializeOutTable(grdOutputBoard1_3, typeof(DIO_OUTPUT_B1_3));
            InitializeOutTable(grdOutputBoard1_4, typeof(DIO_OUTPUT_B1_4));

            InitializeProperties();
        }

        private void FORM_SERVICE_IO_Load(object sender, EventArgs e)
        {
            pageInput.SelectedPage = pageInput.Pages[0];
        }

        private void InitializeProperties()
        {
            _timerMonitor = new Timer();
            _timerMonitor.Tick += new EventHandler(TimerMonitor_Tick);
            _timerMonitor.Enabled = true;
            _timerMonitor.Interval = 100;

            _tickCount = Win32.GetTickCount();

            _isErrVwToggle = false;
        }

        private void InitializeInTables(RadGridView gridView, Type inBoardType)
        {
            //update grid
            gridView.BeginUpdate();

            //clear old rows, cols
            gridView.ClsGridData();

            //init. gird
            gridView.InitRadGrid(false, true, false);

            //add columns
            gridView.AppendNewColumn("Text", "ctrSlotNo", "No.", "CENTER", true, 30, null);
            gridView.AppendNewColumn("Text", "ctrlName", "Name", "LEFT", true, 253, null);
            gridView.AppendNewColumn("Image", "ctrlChkbox", "Input", "CENTER", true, 50, null);

            //set row height
            gridView.TableElement.RowHeight = 22;

            //create item object
            object[] oItems = new object[3];
            string[] inputNames = _dioMap.GetPortNames(inBoardType);
            string sPname, sPno;
            int countRow = 0;
            //Add Data grid
            for (int ir = 0; ir < 16; ir++)
            {
                if (inputNames[ir] == string.Empty)
                    continue;
                //set clear
                oItems[0] = "";
                oItems[1] = "";
                oItems[2] = null;

                //add data
                gridView.Rows.Add(oItems);
                //get port name
                sPname = " " + inputNames[ir];
                //get port number
                sPno = ir.ToString();

                //set init. data
                gridView.TextBoxCell(countRow, 0, (countRow + 1).ToString(), Color.Black, Color.FromArgb(224, 224, 224));
                gridView.TextBoxCell(countRow, 1, sPname, Color.Black, Color.White);
                gridView.DgvImgCell(imgLstIOEx, countRow, 2, (int)STATE_IMG_ID.Disable, Color.White);
                countRow++;

            }
            //update end
            gridView.EndUpdate();
        }

        private void InitializeOutTable(RadGridView gridView, Type outBoardType)
        {
            gridView.BeginUpdate();

            //clear old rows, cols
            gridView.ClsGridData();

            //init. gird
            gridView.InitRadGrid(false, true, false);

            //add columns
            gridView.AppendNewColumn("Text", "ctrSlotNo", "No.", "CENTER", true, 30, null);
            gridView.AppendNewColumn("Text", "ctrlName", "Name", "LEFT", true, 253, null);
            gridView.AppendNewColumn("CheckBox", "ctrlChkbox", "Output", "CENTER", false, 50, null);

            //set row height
            gridView.TableElement.RowHeight = 22;

            var listOutput = _dioMap.GetPortNames(outBoardType);
            //default add row
            gridView.DefaultAddRow(listOutput, 2);

            //update end
            gridView.EndUpdate();
        }

        private void ErrMonitorTick()
        {

            //check tick
            if (Win32.GetTickCount() - _tickCount > 500)
            {
                //set tick
                _tickCount = Win32.GetTickCount();

                //set toggle flag
                _isErrVwToggle = !_isErrVwToggle;
            }
        }

        /// <summary>
        /// Display I/O State
        /// </summary>
        private void UpdateAndDisplayInputStates(Type inBoardType)
        {
            var gridView = grdInputBoard1_1;
            int maxPorts = 16;

            if (inBoardType == typeof(DIO_INPUT_B1_1))
            {
                gridView = grdInputBoard1_1;
                maxPorts = (int)DIO_INPUT_B1_1.MAX;
            }
            else if (inBoardType == typeof(DIO_INPUT_B1_2))
            {
                gridView = grdInputBoard1_2;
                maxPorts = (int)DIO_INPUT_B1_2.MAX;
            }
            else if (inBoardType == typeof(DIO_INPUT_B1_3))
            {
                gridView = grdInputBoard1_3;
                maxPorts = (int)DIO_INPUT_B1_3.MAX;
            }
            else if (inBoardType == typeof(DIO_INPUT_B1_4))
            {
                gridView = grdInputBoard1_4;
                maxPorts = (int)DIO_INPUT_B1_4.MAX;
            }
            else if (inBoardType == typeof(DIO_INPUT_B2_1))
            {
                gridView = grdInputBoard2_1;
                maxPorts = (int)DIO_INPUT_B2_1.MAX;
            }

            //machine type check end if
            var inStatus = AXT_BOOLEAN.FALSE;

            if (gridView.RowCount <= 0)
                return;

            for (int i = 0; i < maxPorts; i++)
            {
                if (inBoardType == typeof(DIO_INPUT_B1_1)) _dioMap.ReadInBit((DIO_INPUT_B1_1)i, ref inStatus);
                else if (inBoardType == typeof(DIO_INPUT_B1_2)) _dioMap.ReadInBit((DIO_INPUT_B1_2)i, ref inStatus);
                else if (inBoardType == typeof(DIO_INPUT_B1_3)) _dioMap.ReadInBit((DIO_INPUT_B1_3)i, ref inStatus);
                else if (inBoardType == typeof(DIO_INPUT_B1_4)) _dioMap.ReadInBit((DIO_INPUT_B1_4)i, ref inStatus);
                else if (inBoardType == typeof(DIO_INPUT_B2_1)) _dioMap.ReadInBit((DIO_INPUT_B2_1)i, ref inStatus);

                if (inStatus == AXT_BOOLEAN.TRUE) WinFormUtils.DgvImgCell(gridView, imgLstIOEx, i, 2, (int)STATE_IMG_ID.normal, Color.White);
                else WinFormUtils.DgvImgCell(gridView, imgLstIOEx, i, 2, (int)STATE_IMG_ID.Disable, Color.White);
            }
        }

        private void UpdateAndDisplayOutputStates(Type inBoardType)
        {
            var gridView = grdOutputBoard1_1;
            int maxPorts = 16;

            if (inBoardType == typeof(DIO_OUTPUT_B1_1))
            {
                gridView = grdOutputBoard1_1;
                maxPorts = (int)DIO_OUTPUT_B1_1.MAX;
            }
            else if (inBoardType == typeof(DIO_OUTPUT_B1_2))
            {
                gridView = grdOutputBoard1_2;
                maxPorts = (int)DIO_OUTPUT_B1_2.MAX;
            }
            else if (inBoardType == typeof(DIO_OUTPUT_B1_3))
            {
                gridView = grdOutputBoard1_3;
                maxPorts = (int)DIO_OUTPUT_B1_3.MAX;
            }
            else if (inBoardType == typeof(DIO_OUTPUT_B1_4))
            {
                gridView = grdOutputBoard1_4;
                maxPorts = (int)DIO_OUTPUT_B1_4.MAX;
            }

            //machine type check end if
            var outStatus = AXT_BOOLEAN.FALSE;
            if (gridView.RowCount <= 0)
                return;

            for (int i = 0; i < maxPorts; i++)
            {
                if (inBoardType == typeof(DIO_OUTPUT_B1_1)) _dioMap.ReadOutBit((DIO_OUTPUT_B1_1)i, ref outStatus);
                else if (inBoardType == typeof(DIO_OUTPUT_B1_2)) _dioMap.ReadOutBit((DIO_OUTPUT_B1_2)i, ref outStatus);
                else if (inBoardType == typeof(DIO_OUTPUT_B1_3)) _dioMap.ReadOutBit((DIO_OUTPUT_B1_3)i, ref outStatus);
                else if (inBoardType == typeof(DIO_OUTPUT_B1_4)) _dioMap.ReadOutBit((DIO_OUTPUT_B1_4)i, ref outStatus);

                WinFormUtils.DgvChkBoxCell(gridView, i, 2, Convert.ToBoolean(outStatus));
            }
            //check machine type
        }

        #region <Winform events>
        /// <summary>
        /// Monitor timer tick event function
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TimerMonitor_Tick(object sender, EventArgs e)
        {
            if (!this.CanFocus)
                return;

            //Disable timer
            _timerMonitor.Enabled = false;
            //_timerMonitor.Interval = 1000;
            _timerMonitor.Interval = 200;
            ErrMonitorTick();
            if (this.IsDisposed)
            {
                _timerMonitor.Enabled = false;
                return;
            }

            //I/O State
            UpdateAndDisplayInputStates(typeof(DIO_INPUT_B1_1));
            UpdateAndDisplayInputStates(typeof(DIO_INPUT_B1_2));
            UpdateAndDisplayInputStates(typeof(DIO_INPUT_B1_3));
            UpdateAndDisplayInputStates(typeof(DIO_INPUT_B1_4));
            UpdateAndDisplayInputStates(typeof(DIO_INPUT_B2_1));

            UpdateAndDisplayOutputStates(typeof(DIO_OUTPUT_B1_1));
            UpdateAndDisplayOutputStates(typeof(DIO_OUTPUT_B1_2));
            UpdateAndDisplayOutputStates(typeof(DIO_OUTPUT_B1_3));
            UpdateAndDisplayOutputStates(typeof(DIO_OUTPUT_B1_4));

            //Enable timer
            _timerMonitor.Enabled = true;
        }

        private void grdOutputBoard1_1_CellClick(object sender, GridViewCellEventArgs e)
        {
            //check row
            if ((e.RowIndex < 0) || (e.RowIndex > grdOutputBoard1_1.Rows.Count - 1))
                return;
            //check col
            if (e.ColumnIndex != 2)
                return;

            _timerMonitor.Enabled = false;

            var ir = e.RowIndex;
            var nSetOutBit = AXT_BOOLEAN.FALSE;

            //get current checked
            var isChk = grdOutputBoard1_1.IsCheckedCell(ir, 2);

            //check current state
            if (!isChk)
                nSetOutBit = AXT_BOOLEAN.TRUE;

            _dioMap.WriteOutBit((DIO_OUTPUT_B1_1)ir, nSetOutBit);

            var strMsg = string.Empty;
            strMsg = Enum.GetName(typeof(DIO_OUTPUT_B1_1), (DIO_OUTPUT_B1_1)ir) + " " + Enum.GetName(typeof(AXT_BOOLEAN), (AXT_BOOLEAN)(uint)nSetOutBit) + " Click.";
            WriteLog(strMsg);

            _timerMonitor.Enabled = true;
        }

        private void grdOutputBoard1_2_CellClick(object sender, GridViewCellEventArgs e)
        {
            //check row
            if ((e.RowIndex < 0) || (e.RowIndex > grdOutputBoard1_2.Rows.Count - 1))
                return;
            //check col
            if (e.ColumnIndex != 2)
                return;

            _timerMonitor.Enabled = false;

            var ir = e.RowIndex;
            var nSetOutBit = AXT_BOOLEAN.FALSE;

            //get current checked
            var isChk = grdOutputBoard1_2.IsCheckedCell(ir, 2);

            //check current state
            if (!isChk)
                nSetOutBit = AXT_BOOLEAN.TRUE;

            _dioMap.WriteOutBit((DIO_OUTPUT_B1_2)ir, nSetOutBit);

            var strMsg = string.Empty;
            strMsg = Enum.GetName(typeof(DIO_OUTPUT_B1_2), (DIO_OUTPUT_B1_2)ir) + " " + Enum.GetName(typeof(AXT_BOOLEAN), (AXT_BOOLEAN)(uint)nSetOutBit) + " Click.";
            WriteLog(strMsg);

            _timerMonitor.Enabled = true;
        }

        private void grdOutputBoard1_3_CellClick(object sender, GridViewCellEventArgs e)
        {
            //check row
            if ((e.RowIndex < 0) || (e.RowIndex > grdOutputBoard1_3.Rows.Count - 1))
                return;
            //check col
            if (e.ColumnIndex != 2)
                return;

            _timerMonitor.Enabled = false;

            var ir = e.RowIndex;
            var nSetOutBit = AXT_BOOLEAN.FALSE;

            //get current checked
            var isChk = grdOutputBoard1_3.IsCheckedCell(ir, 2);

            //check current state
            if (!isChk)
                nSetOutBit = AXT_BOOLEAN.TRUE;

            _dioMap.WriteOutBit((DIO_OUTPUT_B1_3)ir, nSetOutBit);

            var strMsg = string.Empty;
            strMsg = Enum.GetName(typeof(DIO_OUTPUT_B1_3), (DIO_OUTPUT_B1_3)ir) + " " + Enum.GetName(typeof(AXT_BOOLEAN), (AXT_BOOLEAN)(uint)nSetOutBit) + " Click.";
            WriteLog(strMsg);

            _timerMonitor.Enabled = true;
        }

        private void grdOutputBoard1_4_CellClick(object sender, GridViewCellEventArgs e)
        {
            //check row
            if ((e.RowIndex < 0) || (e.RowIndex > grdOutputBoard1_4.Rows.Count - 1))
                return;
            //check col
            if (e.ColumnIndex != 2)
                return;

            _timerMonitor.Enabled = false;

            var ir = e.RowIndex;
            var nSetOutBit = AXT_BOOLEAN.FALSE;

            //get current checked
            var isChk = grdOutputBoard1_4.IsCheckedCell(ir, 2);

            //check current state
            if (!isChk)
                nSetOutBit = AXT_BOOLEAN.TRUE;

            _dioMap.WriteOutBit((DIO_OUTPUT_B1_4)ir, nSetOutBit);

            var strMsg = string.Empty;
            strMsg = Enum.GetName(typeof(DIO_OUTPUT_B1_4), (DIO_OUTPUT_B1_4)ir) + " " + Enum.GetName(typeof(AXT_BOOLEAN), (AXT_BOOLEAN)(uint)nSetOutBit) + " Click.";
            WriteLog(strMsg);

            _timerMonitor.Enabled = true;
        }
        #endregion </Winform events>
    }
}
