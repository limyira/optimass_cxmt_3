using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

using uMass_ST.Processes;
using uMass_ST.Definitions;
using uMass_ST.Utilities;

using static uMass_ST.Utilities.Log;
using static uMass_ST.Definitions.RETURN_CODE;

namespace uMass_ST.Forms
{
    public partial class FORM_JOBS : Form
    {
        #region <Defines>
        private const int TOGGLE_VIEW_DELAY = 500;
        #endregion </Defines>

        #region <Properties>
        private ProcessMain _procMain;
        private ProcessJobs _procJobs;
        private ProcessDevice _procDevice;

        public FORM_JOBS_MAIN _frmJobsMain;
        public FORM_JOBS_MEASURE _frmJobsMeasure;
        public FORM_JOBS_SYSTEM _frmJobsSystem;

        private uint _countMonitorTick = 0;
        /// <summary>
        /// LED Toggle view flag
        /// </summary>
        private bool _isToggleViewer = false;
        private bool _isDataDelete = true;
        #endregion </Properties>

        public FORM_JOBS(ProcessMain procMain)
        {
            InitializeComponent();

            _procMain = procMain;
            _procJobs = procMain.ProcJobs;
            _procDevice = procMain.ProcDevice;
        }

        private void FORM_JOBS_Load(object sender, EventArgs e)
        {
            _frmJobsMain = new FORM_JOBS_MAIN(_procMain);
            _frmJobsMeasure = new FORM_JOBS_MEASURE(_procMain);
            _frmJobsSystem = new FORM_JOBS_SYSTEM(_procMain);
            
            WinFormUtils.CreateMainWindow(panelMain, _frmJobsMain, WinFormUtils.SHOW_FORM._TRUE);
            WinFormUtils.CreateMainWindow(panelMeasure, _frmJobsMeasure, WinFormUtils.SHOW_FORM._TRUE);
            WinFormUtils.CreateMainWindow(panelSystem, _frmJobsSystem, WinFormUtils.SHOW_FORM._TRUE);

            radPageView.SelectedPage = radPageView.Pages[0];

            _tmrMonitor.Enabled = true;
            _tmrMonitor.Interval = 100;
            _tmrWork.Enabled = true;
            _tmrWork.Interval = 100;
        }

        private void FORM_JOBS_FormClosing(object sender, FormClosingEventArgs e)
        {
            Stop();
        }

        private void UpdateUIControl(SYSTEM_OPERATION operationMode, SYSTEM_FOUP_LOAD foupLoadModeLeft, SYSTEM_FOUP_LOAD foupLoadModeRight)
        {
            _frmJobsMain.UpdateUIControl();

            switch (operationMode)
            {
                case SYSTEM_OPERATION.REMOTE:
                    lb_CurrSysMsglb.Text = operationMode.ToString() + " - " + foupLoadModeLeft.ToString() + " / " + foupLoadModeRight.ToString();

                    if (_isToggleViewer) lb_CurrSysMsglb.ForeColor = Color.GreenYellow;
                    else lb_CurrSysMsglb.ForeColor = Color.Gold;
                    break;
                case SYSTEM_OPERATION.LOCAL:
                    lb_CurrSysMsglb.Text = operationMode.ToString() + " - " + foupLoadModeLeft.ToString() + " / " + foupLoadModeRight.ToString();

                    if (_isToggleViewer) lb_CurrSysMsglb.ForeColor = Color.GreenYellow;
                    else lb_CurrSysMsglb.ForeColor = Color.Gold;
                    break;
                case SYSTEM_OPERATION.OFFLINE:
                    lb_CurrSysMsglb.Text = operationMode.ToString() + " - " + foupLoadModeLeft.ToString() + " / " + foupLoadModeRight.ToString();

                    if (_isToggleViewer) lb_CurrSysMsglb.ForeColor = Color.GreenYellow;
                    else lb_CurrSysMsglb.ForeColor = Color.Gold;
                    break;
            }
        }

        public void Stop()
        {
        }

        private void radPageView_SelectedPageChanged(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Jobs Page View Selected Page Changed";
            WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.EVENT);
        }

        #region <Timer Monitor>
        private void TimerMonitor_Tick(object sender, EventArgs e)
        {
            DeleteFile();
            
            // Check focus
            if (!this.CanFocus) return;

            if (_procDevice.IsOpenedDevices() == false) return;
            
            _tmrMonitor.Enabled = false;

            //_procMain.FormJobs._frmJobsMain._frmStatus.JobUpdate();
            //_procMain.FormJobs._frmJobsMain._frmStatusMeasure.JobUpdate();

            // Check autorun
            if (_procMain.ProcJobs.IsRunningAutorun() == _FALSE)
            {
                _tmrMonitor.Enabled = true;
                return;
            }
            else
            {
                if (_procJobs._procLoadport._currLeftSeq == (int)LOADPORT_SEQ.N000_END && _procJobs._procLoadport._currRightSeq == (int)LOADPORT_SEQ.N000_END && _procJobs._procArm._currArmSeq == (int)ARM_SEQ.N000_END &&
                    _procJobs._procMeasurement._currMeasurementWBS1Seq == (int)MEASUREMENT_WBS1_SEQ.N000_END && _procJobs._procMeasurement._currMeasurementMSCSeq == (int)MEASUREMENT_MSC_SEQ.N000_END &&
                    _procJobs._procMeasurement._currMeasurementWBS2Seq == (int)MEASUREMENT_WBS2_SEQ.N000_END && _procJobs._procMeasurement._currMeasurementMLCSeq == (int)MEASUREMENT_MLC_SEQ.N000_END)
                {
                    if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE || _procJobs.bGemPass)
                        _procMain.FormJobs._frmJobsMain.GrpAutorunActions(true);
                    //_procDevice.AuotJobStart();
                }
            }

            _tmrMonitor.Enabled = true;
        }

        private void TimerWork_Tick(object sender, EventArgs e)
        {
            _tmrWork.Enabled = false;

            UpdateUIControl(_procMain.SystemOperatingState, _procMain.SystemFoupLoadStateLeft, _procMain.SystemFoupLoadStateRight);
            //display output data
            DisplayStatusMainSystem();

            //Monitor tick check
            MonitorTick();

            _tmrWork.Enabled = true;
        }

        private void DisplayStatusMainSystem()
        {
            try
            {
                // Refresh Status from model (Buffer)
                var systemStt = _procJobs.GetMainSystemRunStatus();
                var inputPIOStt = _procJobs.GetInputPIOStatus();
                var outputPIOStt = _procJobs.GetOutputPIOStatus();

                _frmJobsSystem.DisplayStatusMainSystem(systemStt);
                _frmJobsSystem.DisplayStatusInputPIO(inputPIOStt);
                _frmJobsSystem.DisplayStatusOutputPIO(outputPIOStt);

                _frmJobsSystem.DisplayPCInformation();
            }
            catch
            {
                string strMsg = string.Empty;
                strMsg = "Display Status MainSystem Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.ERROR);
            }
        }

        private void MonitorTick()
        {
            if (Win32.GetTickCount() - _countMonitorTick > TOGGLE_VIEW_DELAY)
            {
                _countMonitorTick = Win32.GetTickCount();
                _isToggleViewer = !_isToggleViewer;
            }
        }

        private void DeleteFile()
        {
            try
            {
                string checkTime = DateTime.Now.ToString("hhmm");
                int nDate = Convert.ToInt32(checkTime);

                if (nDate < 1 && _isDataDelete)
                {
                    var configMachine = _procMain.ProcSetup.GetMachineConfig();

                    if (configMachine.DataDeleteCycle != 0)
                    {
                        string strDate = DateTime.Now.AddMonths(-configMachine.DataDeleteCycle).ToShortDateString();
                        var strSQL = string.Format("DELETE FROM {0} WHERE SAVE_TIME<'{1}'", "DATA", strDate);
                        _procDevice.DataBase.DeleteData(strSQL);
                    }

                    if (configMachine.CheckWaferDeleteCycle != 0)
                    {
                        string strDate = DateTime.Now.AddMonths(-configMachine.CheckWaferDeleteCycle).ToShortDateString();
                        var strSQL = string.Format("DELETE FROM {0} WHERE SAVE_TIME<'{1}'", "CHECK_WAFER", strDate);
                        _procDevice.DataBase.DeleteData(strSQL);
                    }

                    if (configMachine.LogDeleteCycle != 0)
                    {
                        DirectoryInfo diYear = new DirectoryInfo(DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_LOG_FOLDER);
                        string strYear = DateTime.Now.AddMonths(-configMachine.LogDeleteCycle).ToString("yyyy");
                        string strMonth = DateTime.Now.AddMonths(-configMachine.LogDeleteCycle).ToString("MM");
                        string strDay = DateTime.Now.AddMonths(-configMachine.LogDeleteCycle).ToString("dd");
                        if (diYear.Exists)
                        {
                            DirectoryInfo[] dirInfoYear = diYear.GetDirectories();

                            foreach(DirectoryInfo dirYear in dirInfoYear)
                            {
                                if (strYear.CompareTo(dirYear.Name) > 0)
                                {
                                    dirYear.Attributes = FileAttributes.Normal;
                                    dirYear.Delete(true);
                                }
                            }
                        }

                        DirectoryInfo diMonth = new DirectoryInfo(DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_LOG_FOLDER + strYear + "\\");
                        if (diMonth.Exists)
                        {
                            DirectoryInfo[] dirInfoMonth = diMonth.GetDirectories();

                            foreach (DirectoryInfo dirMonth in dirInfoMonth)
                            {
                                if (strMonth.CompareTo(dirMonth.Name) > 0)
                                {
                                    dirMonth.Attributes = FileAttributes.Normal;
                                    dirMonth.Delete(true);
                                }
                            }
                        }

                        DirectoryInfo diDay = new DirectoryInfo(DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_LOG_FOLDER + strYear + "\\" + strMonth + "\\");
                        if (diDay.Exists)
                        {
                            DirectoryInfo[] dirInfoDay = diDay.GetDirectories();

                            foreach (DirectoryInfo dirDay in dirInfoDay)
                            {
                                if (strDay.CompareTo(dirDay.Name) > 0)
                                {
                                    dirDay.Attributes = FileAttributes.Normal;
                                    dirDay.Delete(true);
                                }
                            }
                        }
                    }

                    //if (configMachine.DataDeleteCycle != 0)
                    //{
                    //    DirectoryInfo diYear = new DirectoryInfo(DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_DATA_FOLDER);
                    //    string Year = DateTime.Today.AddMonths(-configMachine.DataDeleteCycle).ToString("yyyy");
                    //    string Month = DateTime.Today.AddMonths(-configMachine.DataDeleteCycle).ToString("MM");
                    //    string Day = DateTime.Today.AddMonths(-configMachine.DataDeleteCycle).ToString("dd");
                    //    foreach (var itemYear in diYear.GetDirectories())
                    //    {
                    //        if (Year.CompareTo(itemYear.Name) > 0)
                    //        {
                    //            itemYear.Attributes = FileAttributes.Normal;
                    //            itemYear.Delete(true);
                    //        }
                    //        else if (Year.CompareTo(itemYear.Name) == 0)
                    //        {
                    //            DirectoryInfo diMonth = new DirectoryInfo(DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_DATA_FOLDER + Year + "\\");

                    //            foreach (var itemMonth in diMonth.GetDirectories())
                    //            {
                    //                if (Month.CompareTo(itemMonth.Name) > 0)
                    //                {
                    //                    itemMonth.Attributes = FileAttributes.Normal;
                    //                    itemMonth.Delete(true);
                    //                }
                    //                else if (Month.CompareTo(itemMonth.Name) == 0)
                    //                {
                    //                    DirectoryInfo diDay = new DirectoryInfo(DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_DATA_FOLDER + Year + "\\" + Month + "\\");

                    //                    foreach (var itemDay in diDay.GetDirectories())
                    //                    {
                    //                        if (Day.CompareTo(itemDay.Name) > 0)
                    //                        {
                    //                            itemDay.Attributes = FileAttributes.Normal;
                    //                            itemDay.Delete(true);
                    //                        }
                    //                    }
                    //                }
                    //            }
                    //        }
                    //    }
                    //}
                    _isDataDelete = false;
                }
                else if (nDate >= 1)
                    _isDataDelete = true;
            }
            catch { }         
        }
        #endregion </Timer Monitor>
    }
}
