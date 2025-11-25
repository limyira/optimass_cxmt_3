using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Threading;
using Telerik.WinControls.UI;
using System.Collections.Generic;

using uMass_ST.Definitions;
using uMass_ST.Processes;
using uMass_ST.Utilities;
using uMass_ST.Libraries.HirataLoadPort;

using static uMass_ST.Utilities.Log;
using static uMass_ST.Definitions.RETURN_CODE;

using Buoyancy;

namespace uMass_ST.Forms
{
    public partial class FORM_JOBS_MAIN : Form
    {
        #region <Defines>
        #endregion </Defines>

        #region <Properties>
        private ProcessMain _procMain;
        private ProcessJobs _procJobs;
        private ProcessRecipe _procRecipe;
        private ProcessDevice _procDevice;

        public FORM_MACHINE_STATE _frmStatus;
        public FORM_MEASURE_STATE _frmStatusMeasure;

        string strLoadcell = string.Empty;
        string strPressure = string.Empty;
        string strTemperature = string.Empty;
        string strHumidity = string.Empty;
        #endregion </Properties>

        public FORM_JOBS_MAIN(ProcessMain procMain)
        {
            InitializeComponent();

            _procMain = procMain;
            _procJobs = procMain.ProcJobs;
            _procRecipe = procMain.ProcRecipe;
            _procDevice = procMain.ProcDevice;

            _frmStatus = new FORM_MACHINE_STATE(_procMain);
            WinFormUtils.CreateMainWindow(pnlStateWnd, _frmStatus, WinFormUtils.SHOW_FORM._TRUE);

            _frmStatusMeasure = new FORM_MEASURE_STATE(_procMain);
            WinFormUtils.CreateMainWindow(pnlStateMeasure, _frmStatusMeasure, WinFormUtils.SHOW_FORM._TRUE);
        }

        private void FORM_JOBS_MAIN_Load(object sender, EventArgs e)
        {
            var configMachine = _procMain.ProcSetup.GetMachineConfig();
            InitUI();
            UpdateFromUI(configMachine);
        }

        private void FORM_JOBS_MAIN_FormClosing(object sender, FormClosingEventArgs e)
        {
            Stop();

            if (_procDevice.LoadPortLeft.IsDeviceOpened)
            {
                _procDevice.DoLpmLedOnOff(LOADPORT_ID.LEFT, LDP_ACT.Auto, LDP_LED_ONOFF.Off);
                _procDevice.DoLpmLedOnOff(LOADPORT_ID.LEFT, LDP_ACT.Manual, LDP_LED_ONOFF.Off);
            }

            if (_procDevice.LoadPortRight.IsDeviceOpened)
            {
                _procDevice.DoLpmLedOnOff(LOADPORT_ID.RIGHT, LDP_ACT.Auto, LDP_LED_ONOFF.Off);
                _procDevice.DoLpmLedOnOff(LOADPORT_ID.RIGHT, LDP_ACT.Manual, LDP_LED_ONOFF.Off);
            }
        }

        public void UpdateUIControl()
        {
            switch (_procJobs.IsRunningAutorun())
            {
                case _FALSE:
                    this.Invoke(new EventHandler(delegate
                    {
                        btnStart.Enabled = true;
                        btnStop.Enabled = false;
                        btnAbort.Enabled = false;
                    }));
                    break;

                case _TRUE:
                    this.Invoke(new EventHandler(delegate
                    {
                        btnStart.Enabled = false;
                        btnStop.Enabled = (_procJobs._doStopAutorunThr || _procJobs._doAbortAutorunThr) ? false : true;
                        btnAbort.Enabled = _procJobs._doAbortAutorunThr ? false : true;
                    }));
                    break;
            }
        }

        public void UpdateFromUI(MachineConfigModel configMachine)
        {
            if (configMachine.LoadPortUse == LPM_USE_MODE.ALL)
            {
                grpWfrMapLeft.Enabled = true;
                grpWfrMapRight.Enabled = true;
                btnFoupMapLeft.Enabled = true;
                btnFoupMapRight.Enabled = true;
            }
            else if (configMachine.LoadPortUse == LPM_USE_MODE.LPM_LEFT)
            {
                grpWfrMapRight.Enabled = false;
                btnFoupMapRight.Enabled = false;
            }
            else
            {
                grpWfrMapLeft.Enabled = false;
                btnFoupMapLeft.Enabled = false;
            }

            lblN2RemoteMode.Text = "MODE : ";
            lblN2SensorMode.Text = "MODE : ";

            lblN2RemoteMode.Text += Enum.GetName(typeof(LPM_N2_REMOTE_MODE), configMachine.N2RemoteMode);
            lblN2SensorMode.Text += Enum.GetName(typeof(LPM_N2_SENSOR_MODE), configMachine.N2SensorMode);
        }

        void InitUI()
        {
            InitDataGrid();
            InitResultGrid();
            InitDigital();
            WinFormUtils.CreateMapGridCheck(grdVwWfrMapLeft, 25, true);
            WinFormUtils.CreateMapGridCheck(grdVwWfrMapRight, 25, true);
            _procRecipe.ChangeMeasureReceipe("DEFAULT");
            _procRecipe.CheckWaferReceipe();
            _procRecipe.ChangeN2Receipe("DEFAULT");

            grpAutorunActions.Enabled = false;
            cmbMeasureRecipesLeft.Enabled = false;
            cmbMeasureRecipesRight.Enabled = false;
            cmbN2RecipesLeft.Enabled = false;
            cmbN2RecipesRight.Enabled = false;

            btnFoupMapLeft.Text = "LEFT\nLOAD";
            btnFoupMapRight.Text = "RIGHT\nLOAD";

            rdoOnLine.IsChecked = true;
            rdoLocal.IsChecked = true;
            rdoManualLeft.IsChecked = true;
            rdoManualRight.IsChecked = true;

            numRepeatLeft.Minimum = 1;
            numRepeatLeft.Maximum = 10000;
            numRepeatRight.Minimum = 1;
            numRepeatRight.Maximum = 10000;
        }

        /// <summary>
        /// Init. Data grid
        /// </summary>
        public void InitDataGrid()
        {
            var strMsg = string.Empty;
            
            try
            {
                this.Invoke(new EventHandler(delegate
                {
                    //begin update
                    grdData.BeginUpdate();

                    //clear old data
                    grdData.ClsGridData();

                    //Init. rad grid
                    grdData.InitRadGrid(false, true, false);

                    //Append columns
                    grdData.AppendNewColumn("Text", "c01", "No.", "CENTER", true, 30, null);
                    grdData.AppendNewColumn("Text", "c02", "Time", "CENTER", true, 100, null);
                    grdData.AppendNewColumn("Text", "c03", "WaferID", "CENTER", true, 70, null);
                    grdData.AppendNewColumn("Text", "c04", "Mass", "CENTER", true, 60, null);
                    grdData.AppendNewColumn("Text", "c05", "Balance LC", "CENTER", true, 60, null);
                    grdData.AppendNewColumn("Text", "c06", "Pressure", "CENTER", true, 50, null);
                    grdData.AppendNewColumn("Text", "c07", "Temp'", "CENTER", true, 40, null);
                    grdData.AppendNewColumn("Text", "c08", "Humid'", "CENTER", true, 40, null);

                    //End update
                    grdData.EndUpdate();
                }));
            }
            catch
            {
                strMsg = "Jobs Main Init Data Grid Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
        }

        /// <summary>
        /// Init. result grid
        /// </summary>
        public void InitResultGrid()
        {
            var strMsg = string.Empty;

            try
            {
                this.Invoke(new EventHandler(delegate
                {
                    //begin update
                    grdResult.BeginUpdate();

                    //clear old data
                    grdResult.ClsGridData();

                    //Init. rad grid
                    grdResult.InitRadGrid(false, true, false);

                    //Append columns
                    grdResult.AppendNewColumn("Text", "c01", "", "CENTER", true, 30, null);
                    grdResult.AppendNewColumn("Text", "c02", "Mass", "CENTER", true, 50, null);
                    grdResult.AppendNewColumn("Text", "c03", "Balance LC", "CENTER", true, 50, null);
                    grdResult.AppendNewColumn("Text", "c04", "Pressure", "CENTER", true, 50, null);
                    grdResult.AppendNewColumn("Text", "c05", "Temp'", "CENTER", true, 50, null);
                    grdResult.AppendNewColumn("Text", "c06", "Humid'", "CENTER", true, 50, null);

                    for (int i = 0; i < 5; i++)
                    {
                        string[] strData = new string[6];

                        grdResult.Rows.Add(strData);
                    }
                    grdResult.Rows[0].Cells[0].Value = "MIN";
                    grdResult.Rows[1].Cells[0].Value = "MAX";
                    grdResult.Rows[2].Cells[0].Value = "RNG";
                    grdResult.Rows[3].Cells[0].Value = "AVG";
                    grdResult.Rows[4].Cells[0].Value = "STD";

                    //End update
                    grdResult.EndUpdate();
                }));
            }
            catch
            {
                strMsg = "Jobs Main Init Result Grid Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
        }

        void InitDigital()
        {
            digitBalance.ColorBackground = Color.FromArgb(7, 8, 17);
            digitBalance.ColorDark = Color.FromArgb(25, 25, 25);
            digitBalance.ColorLight = Color.LawnGreen;
            digitBalance.Value = "0.000000";
        }

        void InitMeasureListView()
        {
            var recipes = _procRecipe.GetMeasureRecipeNames();
            string strBeforeNameLeft = cmbMeasureRecipesLeft.Text;
            string strBeforeNameRight = cmbMeasureRecipesRight.Text;

            cmbMeasureRecipesLeft.Items.Clear();
            cmbMeasureRecipesRight.Items.Clear();
            
            cmbMeasureRecipesLeft.Items.Add("");
            cmbMeasureRecipesRight.Items.Add("");
            for (int i = 0; i < recipes.Count; i++)
            {
                cmbMeasureRecipesLeft.Items.Add(recipes[i]);
                cmbMeasureRecipesRight.Items.Add(recipes[i]);
            }

            for (int i = 0; i < cmbMeasureRecipesLeft.Items.Count; i++)
            {
                if (cmbMeasureRecipesLeft.Items[i].ToString() == strBeforeNameLeft)
                {
                    cmbMeasureRecipesLeft.SelectedIndex = i;
                    break;
                }

                if (i == cmbMeasureRecipesLeft.Items.Count - 1)
                    cmbMeasureRecipesLeft.SelectedIndex = 0;
            }

            for (int i = 0; i < cmbMeasureRecipesRight.Items.Count; i++)
            {
                if (cmbMeasureRecipesRight.Items[i].ToString() == strBeforeNameRight)
                {
                    cmbMeasureRecipesRight.SelectedIndex = i;
                    break;
                }

                if (i == cmbMeasureRecipesRight.Items.Count - 1)
                    cmbMeasureRecipesRight.SelectedIndex = 0;
            }
        }

        void InitN2ListView()
        {
            var recipes = _procRecipe.GetN2RecipeNames();

            cmbN2RecipesLeft.Items.Clear();
            cmbN2RecipesRight.Items.Clear();
            
            for (int i = 0; i < recipes.Count; i++)
            {
                cmbN2RecipesLeft.Items.Add(recipes[i]);
                cmbN2RecipesRight.Items.Add(recipes[i]);
            }

            cmbN2RecipesLeft.SelectedIndex = 0;
            cmbN2RecipesRight.SelectedIndex = 0;
        }

        public void Stop()
        {
        }

        #region <Display>
        public void DisplayAnalogSensor(decimal[] dCurData)
        {
            var strMsg = string.Empty;

            try
            {
                if (this.InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(() =>
                    {
                        if (dCurData[0] != 0)
                        {
                            strPressure = dCurData[0].ToString();
                            lblPressure.Text = strPressure;
                        }

                        if (dCurData[1] != 0)
                        {
                            strTemperature = dCurData[1].ToString();
                            lblTemperature.Text = strTemperature;
                        }

                        if (dCurData[2] != 0)
                        {
                            strHumidity = dCurData[2].ToString();
                            lblHumidity.Text = strHumidity;
                        }
                        //if (dCurData[3] != 0)
                        //    lblWbs1Temp.Text = dCurData[3].ToString();
                        //if (dCurData[4] != 0)
                        //    lblWbs2Temp.Text = dCurData[4].ToString();
                    }));
                }
                else
                {
                    if (dCurData[0] != 0)
                    {
                        strPressure = dCurData[0].ToString();
                        lblPressure.Text = strPressure;
                    }

                    if (dCurData[1] != 0)
                    {
                        strTemperature = dCurData[1].ToString();
                        lblTemperature.Text = strTemperature;
                    }

                    if (dCurData[2] != 0)
                    {
                        strHumidity = dCurData[2].ToString();
                        lblHumidity.Text = strHumidity;
                    }
                    //if (dCurData[3] != 0)
                    //    lblWbs1Temp.Text = dCurData[3].ToString();
                    //if (dCurData[4] != 0)
                    //    lblWbs2Temp.Text = dCurData[4].ToString();
                }
            }
            catch
            {
                strMsg = "Jobs Main Display Analog Sensor Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
            }
        }

        public void DisplayLoadcell()
        {
            var strMsg = string.Empty;

            try
            {
                this.Invoke(new EventHandler(delegate
                {
                    strLoadcell = string.Format("{0:F6}", Convert.ToDecimal(Math.Round(_procDevice.Loadcell.Value, 6)));
                    digitBalance.Value = strLoadcell;
                }));
            }
            catch
            {
                strMsg = "Jobs Main Display Loadcell Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
            }
        }
        #endregion </Display>

        #region <Winform events>
        public string GetLeftMeasureRecipeName()
        {
            string leftMeasureRecipeName = string.Empty;

            this.Invoke(new EventHandler(delegate
            {
                leftMeasureRecipeName = cmbMeasureRecipesLeft.Text;
            }));

            return leftMeasureRecipeName;
        }

        public string GetRightMeasureRecipeName()
        {
            string rightMeasureRecipeName = string.Empty;

            this.Invoke(new EventHandler(delegate
            {
                rightMeasureRecipeName = cmbMeasureRecipesRight.Text;
            }));

            return rightMeasureRecipeName;
        }

        public string GetLeftN2RecipeName()
        {
            string leftN2RecipeName = string.Empty;

            this.Invoke(new EventHandler(delegate
            {
                leftN2RecipeName = cmbN2RecipesLeft.Text;
            }));

            return leftN2RecipeName;
        }

        public string GetRightN2RecipeName()
        {
            string rightN2RecipeName = string.Empty;

            this.Invoke(new EventHandler(delegate
            {
                rightN2RecipeName = cmbN2RecipesRight.Text;
            }));

            return rightN2RecipeName;
        }

        public void SetLeftMeasureRecipe(string strRecipeName)
        {
            this.Invoke(new EventHandler(delegate
            {
                for (int i = 0; i < cmbMeasureRecipesLeft.Items.Count; i++)
                {
                    if (cmbMeasureRecipesLeft.Items[i].ToString() == strRecipeName)
                    {
                        cmbMeasureRecipesLeft.SelectedIndex = i;
                        break;
                    }
                }
            }));
        }

        public void SetRightMeasureRecipe(string strRecipeName)
        {
            this.Invoke(new EventHandler(delegate
            {
                for (int i = 0; i < cmbMeasureRecipesRight.Items.Count; i++)
                {
                    if (cmbMeasureRecipesRight.Items[i].ToString() == strRecipeName)
                    {
                        cmbMeasureRecipesRight.SelectedIndex = i;
                        break;
                    }
                }
            }));
        }

        public void SetLeftN2Recipe(string strRecipeName)
        {
            this.Invoke(new EventHandler(delegate
            {
                for (int i = 0; i < cmbN2RecipesLeft.Items.Count; i++)
                {
                    if (cmbN2RecipesLeft.Items[i].ToString() == strRecipeName)
                    {
                        cmbN2RecipesLeft.SelectedIndex = i;
                        break;
                    }
                }
            }));
        }

        public void SetRightN2Recipe(string strRecipeName)
        {
            this.Invoke(new EventHandler(delegate
            {
                for (int i = 0; i < cmbN2RecipesRight.Items.Count; i++)
                {
                    if (cmbN2RecipesRight.Items[i].ToString() == strRecipeName)
                    {
                        cmbN2RecipesRight.SelectedIndex = i;
                        break;
                    }
                }
            }));
        }

        public int GetNumRepeatLeft()
        {
            return Convert.ToInt32(numRepeatLeft.Value);
        }

        public int GetNumRepeatRight()
        {
            return Convert.ToInt32(numRepeatRight.Value);
        }

        public void SetNumRepeatLeft()
        {
            this.Invoke(new EventHandler(delegate
            {
                numRepeatLeft.Value = 1;
            }));
        }

        public void SetNumRepeatRight()
        {
            this.Invoke(new EventHandler(delegate
            {
                numRepeatRight.Value = 1;
            }));
        }

        public void SetDryRun(bool dry)
        {
            groupBox1.Visible = dry;
            checkBox_DryRun.Checked = dry;
        }

        public void SetLeftLoading(string strbtn, bool enabled)
        {
            if (btnFoupMapLeft.InvokeRequired)
            {
                btnFoupMapLeft.BeginInvoke(new MethodInvoker(delegate
                {
                    btnFoupMapLeft.Enabled = enabled;
                    if (strbtn != null) btnFoupMapLeft.Text = strbtn;
                }));
            }
            else
            {
                btnFoupMapLeft.Enabled = enabled;
                if (strbtn != null) btnFoupMapLeft.Text = strbtn;
            }
        }

        public void SetRightLoading(string strbtn, bool enabled)
        {
            if (btnFoupMapRight.InvokeRequired)
            {
                btnFoupMapRight.BeginInvoke(new MethodInvoker(delegate
                {
                    btnFoupMapRight.Enabled = enabled;
                    if (strbtn != null) btnFoupMapRight.Text = strbtn;
                }));
            }
            else
            {
                btnFoupMapRight.Enabled = enabled;
                if (strbtn != null) btnFoupMapRight.Text = strbtn;
            }
        }

        public void processStart()
        {
            var strMsg = string.Empty;

            try
            {
                this.Invoke(new EventHandler(delegate
                {
                    grpAutorunActions.Enabled = false;
                    btnInitializeAll.Enabled = false;
                }));

                StartFullAutorunProcess();
            }
            catch
            {
                strMsg = "Jobs Main Start Button Click Error";
                WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
            finally
            {
                this.Invoke(new EventHandler(delegate
                {
                    if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE || _procJobs.bGemPass)
                        grpAutorunActions.Enabled = true;
                }));
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
                        
            try
            {
                strMsg = "Jobs Main Start Button Click";
                WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.EVENT);

                grpAutorunActions.Enabled = false;
                btnInitializeAll.Enabled = false;
                StartAutorunProcess();
            }
            catch
            {
                strMsg = "Jobs Main Start Button Click Error";
                WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
            finally
            {
                if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE || _procJobs.bGemPass)
                    grpAutorunActions.Enabled = true;
            }
        }

        private void btnAbort_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            var popupMsg = new POPUP_MESSAGE_BOX();

            strMsg = "Do you want to Abort? [WARNING] You Must Initialize All";
            popupMsg.SetWorkText(strMsg, true, true);
            if (popupMsg.DialogResult == DialogResult.No)
                return;

            try
            {
                strMsg = "Jobs Main Abort Button Click";
                WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.EVENT);

                grpAutorunActions.Enabled = false;
                btnInitializeAll.Enabled = false;
                btnFoupMapLeft.Enabled = false;
                btnFoupMapRight.Enabled = false;
                btnStop.Enabled = false;
                AbortAutorunProcess();
            }
            catch
            {
                strMsg = "Jobs Main Abort Button Click Error";
                WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
            finally
            {
                if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE || _procJobs.bGemPass)
                    grpAutorunActions.Enabled = true;
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            try
            {
                strMsg = "Jobs Main Stop Button Click";
                WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.EVENT);

                grpAutorunActions.Enabled = false;
                btnInitializeAll.Enabled = false;
                btnFoupMapLeft.Enabled = false;
                btnFoupMapRight.Enabled = false;
                StopAutorunProcess();
            }
            catch
            {
                strMsg = "Jobs Main Stop Button Click Error";
                WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
            finally
            {
                if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE || _procJobs.bGemPass)
                    grpAutorunActions.Enabled = true;
            }
        }

        private void btn_dry_LeftFoupOn_Click(object sender, EventArgs e)
        {
            if (_procJobs._procLoadport._LeftFoupInfo != null && _procJobs._procLoadport._LeftFoupInfo.FoupStatus == Definitions.FOUP_STATUS.LOAD) return;
            _procJobs.LeftFoupOn = !_procJobs.LeftFoupOn;
        }

        private void btn_dry_RightFoupOn_Click(object sender, EventArgs e)
        {
            if (_procJobs._procLoadport._RightFoupInfo != null && _procJobs._procLoadport._RightFoupInfo.FoupStatus == Definitions.FOUP_STATUS.LOAD) return;
            _procJobs.RightFoupOn = !_procJobs.RightFoupOn;
        }

        private void checkBox_DryRun_CheckedChanged(object sender, EventArgs e)
        {
            var btn = (CheckBox)sender;

            _procJobs.bDryRun = btn.Checked;
        }

        public void FoupLoading(string loadport)
        {
            if (loadport == "LP1")      btnFoupMap_Click(btnFoupMapLeft, null);
            else if (loadport == "LP2") btnFoupMap_Click(btnFoupMapRight, null); 
        }

        private void btnFoupMap_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            bool bUILock = false;
            var btn = sender as RadButton;
            var tag = btn.Tag.ToString();
            var configMachine = _procMain.ProcSetup.GetMachineConfig();
            var popupMsg = new POPUP_MESSAGE_BOX();

            try
            {
                strMsg = tag + " Foup Map Button Click.";
                WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.EVENT);

                // Check memory
                //long memory = GC.GetTotalMemory(true);
                //var strMsg = DateTime.Now.ToUniversalTime().ToString() + "Before Mapping memory----------------" + (memory / 1000).ToString();
                //WinFormUtils.SystemRunTimeLog(DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_LOG_FOLDER, strMsg);

                this.Invoke(new EventHandler(delegate
                {
                    grpAutorunActions.Enabled = false;
                    btnInitializeAll.Enabled = false;
                }));
                
                switch (tag)
                {
                    case "LEFT":
                        if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE && !_procJobs.LeftFoupLoading && GetLeftMeasureRecipeName() == string.Empty)
                        {
                            strMsg = "Left Recipe is Not Seleted!";
                            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                            return;
                        }

                        if (!_procJobs.LeftFoupLoading && GetLeftN2RecipeName() == string.Empty)
                        {
                            strMsg = "Left N2 Recipe is Not Seleted!";
                            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                            return;
                        }

                        if (!(_procJobs.bDryRun && _procJobs.LeftFoupOn) && !_procDevice.LoadPortLeft.IsFoupOn())
                        {
                            strMsg = "Left Foup is Not On!";
                            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                            return;
                        }

                        strMsg = _procJobs.LeftFoupLoading ? "Left Foup UnLoading?" : "Left Foup Loading?";

                        if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE)
                        {
                            popupMsg.SetWorkText(strMsg, true, true);
                            if (popupMsg.DialogResult == DialogResult.No)
                                return;
                        }

                        if (!_procJobs.LeftFoupLoading && ((_procJobs.bDryRun && _procJobs.LeftFoupOn) || _procDevice.LoadPortLeft.IsFoupOn()))
                        {
                            if (_procJobs._procLoadport._LeftFoupInfo.FoupStatus == FOUP_STATUS.UNLOAD)
                                _procJobs._procLoadport._LeftFoupInfo.FoupStatus = FOUP_STATUS.INPUT;

                            _procJobs.LeftFoupLoading = true;
                            
                            if (_procJobs.IsLoadedLeftModules() == _FALSE) bUILock = true;
                        }
                        else if (_procJobs.LeftFoupLoading && ((_procJobs.bDryRun && _procJobs.LeftFoupOn) || _procDevice.LoadPortLeft.IsFoupOn()))
                        {
                            _procJobs.LeftFoupLoading = false;

                            if (_procJobs.IsLoadedLeftModules() == _TRUE)
                                bUILock = true;
                        }
                        break;

                    case "RIGHT":
                        if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE && !_procJobs.RightFoupLoading && GetRightMeasureRecipeName() == string.Empty)
                        {
                            strMsg = "Right Recipe is Not Seleted!";
                            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                            return;
                        }

                        if (!_procJobs.RightFoupLoading && GetRightN2RecipeName() == string.Empty)
                        {
                            strMsg = "Right N2 Recipe is Not Seleted!";
                            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                            return;
                        }

                        if (!(_procJobs.bDryRun && _procJobs.RightFoupOn) && !_procDevice.LoadPortRight.IsFoupOn())
                        {
                            strMsg = "Right Foup is Not On!";
                            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                            return;
                        }

                        strMsg = _procJobs.RightFoupLoading ? "Right Foup UnLoading?" : "Right Foup Loading?";

                        if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE)
                        {
                            popupMsg.SetWorkText(strMsg, true, true);
                            if (popupMsg.DialogResult == DialogResult.No)
                                return;
                        }

                        if (!_procJobs.RightFoupLoading && ((_procJobs.bDryRun && _procJobs.RightFoupOn) || _procDevice.LoadPortRight.IsFoupOn()))
                        {
                            if (_procJobs._procLoadport._RightFoupInfo.FoupStatus == FOUP_STATUS.UNLOAD)
                                _procJobs._procLoadport._RightFoupInfo.FoupStatus = FOUP_STATUS.INPUT;

                            _procJobs.RightFoupLoading = true;

                            if (_procJobs.IsLoadedRightModules() == _FALSE) bUILock = true;
                        }
                        else if (_procJobs.RightFoupLoading && ((_procJobs.bDryRun && _procJobs.RightFoupOn) || _procDevice.LoadPortRight.IsFoupOn()))
                        {
                            _procJobs.RightFoupLoading = false;

                            if (_procJobs.IsLoadedRightModules() == _TRUE)
                                bUILock = true;
                        }
                        break;
                }
            }
            catch
            {
                strMsg = tag + " Foup Map Error.";
                WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                if (!bUILock)
                {
                    this.Invoke(new EventHandler(delegate
                    {
                        if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE || _procJobs.bGemPass)
                            grpAutorunActions.Enabled = true;

                        btnInitializeAll.Enabled = true;
                    }));
                }
            }
        }

        private void btnInitializeAll_Click(object sender, EventArgs e)
        {
            var configMachine = _procMain.ProcSetup.GetMachineConfig();
            string strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();

            try
            {
                if (_procMain.ProcJobs.IsCheckCheckWafer() == RETURN_CODE._TRUE)
                {
                    strMsg = "CheckWafer is running!";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                    return;
                }

                strMsg = "InitializeAll Button Click.";
                WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.EVENT);
                
                strMsg = "Do you want to perform Initialize All Modules ?";
                popupMsg.SetWorkText(strMsg, true, true);
                if (popupMsg.DialogResult == DialogResult.No)
                    return;

                _procDevice.runInitializing = true;
                btnInitializeAll.Enabled = false;
                GrpAutorunActions(false);

                if (_procDevice.DoInitializeAll() == _FALSE)
                {
                    WriteLog(_procDevice.ErrorDescription, TYPE.AUTO, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                    return;
                }
                
                _procDevice.SetSpeed((int)configMachine.MoveSpeed, (int)configMachine.AwcSpeed);

                //bthrLeftStopcheck = false;
                //bthrRightStopcheck = false;
                _procJobs._procLoadport._LeftLastCheck = false;
                _procJobs._procLoadport._RightLastCheck = false;
                _procJobs._procLoadport._LeftFirstCheck = false;
                _procJobs._procLoadport._RightFirstCheck = false;
                _procJobs._procLoadport._isLeftLast = false;
                _procJobs._procLoadport._isRightLast = false;
                _procJobs._procLoadport._currLeftSlot = -1;
                _procJobs._procLoadport._currRightSlot = -1;

                _procJobs._procMeasurement.CheckWaferFirst = false;
                _procJobs._procMeasurement.CheckWaferRunFinish = false;
                _procJobs._procMeasurement.CheckWaferFirstMass = 0.0;
                _procJobs._procMeasurement.CheckWaferLastMass = 0.0;


                _procJobs._procMeasurement.bCheckWaferRun = false;
                _procJobs._procMeasurement.bNgWafer = false;

                _procJobs._procArm.bLpmGetStart = false;

                _procDevice.ClearWaferPos();

                if (_procJobs._doAbortAutorunThr)
                    _procJobs._doAbortAutorunThr = false;

                _procJobs._procLoadport._currLeftSeq = (int)LOADPORT_SEQ.N501_RUN;
                _procJobs._procLoadport._currRightSeq = (int)LOADPORT_SEQ.N501_RUN;
                _procJobs._procArm._currArmSeq = (int)ARM_SEQ.N501_RUN;
                _procJobs._procMeasurement._currMeasurementWBS1Seq = (int)MEASUREMENT_WBS1_SEQ.N501_RUN;
                _procJobs._procMeasurement._currMeasurementMSCSeq = (int)MEASUREMENT_MSC_SEQ.N501_RUN;
                _procJobs._procMeasurement._currMeasurementWBS2Seq = (int)MEASUREMENT_WBS2_SEQ.N501_RUN;
                _procJobs._procMeasurement._currMeasurementMLCSeq = (int)MEASUREMENT_MLC_SEQ.N501_RUN;
                _procDevice.runInitializing = false;

                UpdateUIControl();
                strMsg = "Modules are Initialzied successfully!!";
                WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.WORK, SHOW_MSB._TRUE);
            }
            catch
            {
                strMsg = "InitializeAll is Error!";
                WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                btnInitializeAll.Enabled = true;

                if (_procMain.SystemOperatingState != SYSTEM_OPERATION.REMOTE || _procJobs.bGemPass)
                {
                    GrpAutorunActions(true);
                    btnCheckWaferSetting.Enabled = true;
                    grpCommunication.Enabled = true;
                    grpControl.Enabled = true;
                }

                popupMsg.Dispose();
            }
        }

        private void btnCheckWaferSetting_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            POPUP_CHECK_WAFER_REPEAT popUp = null;

            try
            {
                if ((_procJobs._procMeasurement._MeasurementWBS1_WaferInfo != null && _procJobs._procMeasurement._MeasurementWBS1_WaferInfo.MSC_Wafer) ||
                    (_procJobs._procMeasurement._MeasurementWBS2_WaferInfo != null && _procJobs._procMeasurement._MeasurementWBS2_WaferInfo.MSC_Wafer) ||
                    (_procJobs._procMeasurement._MeasurementMSC_WaferInfo != null && _procJobs._procMeasurement._MeasurementMSC_WaferInfo.MSC_Wafer) ||
                    (_procJobs._procMeasurement._MeasurementMLC_WaferInfo != null && _procJobs._procMeasurement._MeasurementMLC_WaferInfo.MSC_Wafer) ||
                    (_procJobs._procArm._ArmUpWaferInfo != null && _procJobs._procArm._ArmUpWaferInfo.MSC_Wafer) ||
                    (_procJobs._procArm._ArmDownWaferInfo != null && _procJobs._procArm._ArmDownWaferInfo.MSC_Wafer))
                {
                    popUp = new POPUP_CHECK_WAFER_REPEAT(_procMain);
                }
                else
                {
                    strMsg = "In CheckWafer Check!";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                }
            }
            catch
            {
                strMsg = "btnCheckWaferSetting Click Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
            finally
            {
                if (popUp != null) popUp.Dispose();
            }
        }

        public void GrpAutorunActions(bool bLock)
        {
            var strMsg = string.Empty;

            try
            {
                if (grpAutorunActions.InvokeRequired)
                {
                    grpAutorunActions.BeginInvoke(new MethodInvoker(delegate
                    {
                        grpAutorunActions.Enabled = bLock;
                        btnInitializeAll.Enabled = bLock;
                    }));
                }
                else
                {
                    grpAutorunActions.Enabled = bLock;
                    btnInitializeAll.Enabled = bLock;
                }
            }
            catch
            {
                strMsg = "Autorun Actions Error.";
                WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
        }

        private void rdoOnLine_ToggleStateChanged(object sender, StateChangedEventArgs args)
        {
            var strMsg = string.Empty;
            
            if (rdoOnLine.IsChecked)
            {
                if (_procJobs.IsLoadedLeftModules() == _TRUE || _procJobs.IsLoadedRightModules() == _TRUE || _procMain.ProcJobs.IsRunningAutorun() == _TRUE)
                {
                    rdoOffLine.IsChecked = true;
                    return;
                }

                strMsg = "OnLine Checked Changed.";
                WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.EVENT);

                grpControl.Enabled = true;
                grpLoadportLeft.Enabled = true;
                grpLoadportRight.Enabled = true;

                if (!rdoLocal.IsChecked)
                    rdoLocal.IsChecked = true;
                else
                    rdoLocal_ToggleStateChanged("", null);

                _procMain.SystemOperatingState = SYSTEM_OPERATION.LOCAL;
                _procMain._TowerState.Blue_State = SYSTEM_STATE_BLUE.LOCAL;
            }
        }
        
        private void rdoOffLine_ToggleStateChanged(object sender, StateChangedEventArgs args)
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();

            if (!rdoOffLine.IsChecked)
                return;

            if (_procJobs.IsLoadedLeftModules() == _TRUE || _procJobs.IsLoadedRightModules() == _TRUE || _procMain.ProcJobs.IsRunningAutorun() == _TRUE)
            {
                rdoOnLine.IsChecked = true;
                return;
            }

            if (_procJobs.IsLoadedLeftModules() == _TRUE || _procJobs.IsLoadedRightModules() == _TRUE || _procMain.ProcJobs.IsRunningAutorun() == _TRUE)
                return;

            _procMain._TowerState.Blue_State = SYSTEM_STATE_BLUE.OFFLINE;

            strMsg = "OffLine Checked Changed.";
            WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.EVENT);

            strMsg = "Do you want to Offline?";
            popupMsg.SetWorkText(strMsg, true, true);
            if (popupMsg.DialogResult == DialogResult.No)
            {
                rdoOnLine.IsChecked = true;
                return;
            }

            grpControl.Enabled = false;
            rdoManualLeft.IsChecked = true;
            rdoManualRight.IsChecked = true;
            grpLoadportLeft.Enabled = false;
            grpLoadportRight.Enabled = false;
            grpAutorunActions.Enabled = true;
            cmbMeasureRecipesLeft.Enabled = true;
            cmbMeasureRecipesRight.Enabled = true;
            cmbN2RecipesLeft.Enabled = true;
            cmbN2RecipesRight.Enabled = true;

            _procMain.SystemOperatingState = SYSTEM_OPERATION.OFFLINE;
            //Gem
            if (_procDevice.Gem.GemStart == true && !_procJobs.bGemPass)
            {
                _procDevice.Gem.SendS6F11_CONTROL_STATE_CHANGED_Off_Line();

                //if (_procJobs._procLoadport._LeftFoupInfo != null && _procJobs._procLoadport._LeftFoupInfo.FoupStatus != FOUP_STATUS.UNLOAD)
                //{
                //    if (_procDevice.DoUnloadLpm(LOADPORT_ID.LEFT) == _TRUE)
                //        _procJobs._procLoadport._LeftFoupInfo.FoupStatus = FOUP_STATUS.UNLOAD;
                //}
                //if (_procJobs._procLoadport._RightFoupInfo != null && _procJobs._procLoadport._RightFoupInfo.FoupStatus != FOUP_STATUS.UNLOAD)
                //{
                //    if (_procDevice.DoUnloadLpm(LOADPORT_ID.RIGHT) == _TRUE)
                //        _procJobs._procLoadport._RightFoupInfo.FoupStatus = FOUP_STATUS.UNLOAD;
                //}

                //_procJobs._procLoadport._LeftLastCheck = false;
                //_procJobs._procLoadport._RightLastCheck = false;
                //_procJobs._procLoadport._LeftFoupInfo = null;
                //_procJobs._procLoadport._RightFoupInfo = null;
                //_procJobs._procLoadport._LeftWaferInfo = null;
                //_procJobs._procLoadport._RightWaferInfo = null;
                //_procJobs._procLoadport._currLeftSlot = -1;
                //_procJobs._procLoadport._currRightSlot = -1;

                //_procJobs._procLoadport._currLeftSeq = (int)LOADPORT_SEQ.N501_RUN;
                //_procJobs._procLoadport._currRightSeq = (int)LOADPORT_SEQ.N501_RUN;
            }
        }
        
        public void SetRemoteControl()
        {
            this.Invoke(new EventHandler(delegate
            {
                if (!rdoRemote.IsChecked)
                    rdoRemote.IsChecked = true;
                else
                    rdoRemote_ToggleStateChanged("", null);
            }));
        }

        public void SetLocalControl()
        {
            this.Invoke(new EventHandler(delegate
            {
                if (!rdoLocal.IsChecked)
                    rdoLocal.IsChecked = true;
                else
                    rdoLocal_ToggleStateChanged("", null);
            }));
        }

        public void SetAutoControl(string strLoadportID)
        {
            this.Invoke(new EventHandler(delegate
            {
                if (strLoadportID == "LEFT")
                {
                    if (!rdoAutoLeft.IsChecked)
                        rdoAutoLeft.IsChecked = true;
                    else
                        rdoAuto_ToggleStateChanged(rdoAutoLeft, null);
                }
                else
                {
                    if (!rdoAutoRight.IsChecked)
                        rdoAutoRight.IsChecked = true;
                    else
                        rdoAuto_ToggleStateChanged(rdoAutoRight, null);
                }
            }));
        }

        public void SetManualControl(string strLoadportID)
        {
            this.Invoke(new EventHandler(delegate
            {
                if (strLoadportID == "LEFT")
                {
                    if (!rdoManualLeft.IsChecked)
                        rdoManualLeft.IsChecked = true;
                    else
                        rdoManual_ToggleStateChanged(rdoManualLeft, null);
                }
                else
                {
                    if (!rdoManualRight.IsChecked)
                        rdoManualRight.IsChecked = true;
                    else
                        rdoManual_ToggleStateChanged(rdoManualRight, null);
                }
            }));
        }

        private void rdoRemote_ToggleStateChanged(object sender, StateChangedEventArgs args)
        {
            var strMsg = string.Empty;

            if (rdoRemote.IsChecked)
            {
                //if (_procJobs.IsLoadedLeftModules() == _TRUE || _procJobs.IsLoadedRightModules() == _TRUE || _procMain.ProcJobs.IsRunningAutorun() == _TRUE)
                //{
                //    rdoLocal.IsChecked = true;
                //    return;
                //}

                //if (_procJobs.IsLoadedLeftModules() == _TRUE || _procJobs.IsLoadedRightModules() == _TRUE || _procMain.ProcJobs.IsRunningAutorun() == _TRUE)
                //    return;

                _procMain._TowerState.Blue_State = SYSTEM_STATE_BLUE.REMOTE;

                strMsg = "Remote Checked Changed.";
                WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.EVENT);
                
                grpAutorunActions.Enabled = false;
                cmbMeasureRecipesLeft.Enabled = false;
                cmbMeasureRecipesRight.Enabled = false;
                cmbN2RecipesLeft.Enabled = false;
                cmbN2RecipesRight.Enabled = false;

                _procMain.SystemOperatingState = SYSTEM_OPERATION.REMOTE;
                //Gem
                if (_procDevice.Gem.GemStart == true && !_procJobs.bGemPass)
                {
                    _procDevice.Gem.SendS6F11_CONTROL_STATE_CHANGED_Remote();

                    //if (_procJobs._procLoadport._LeftFoupInfo != null && _procJobs._procLoadport._LeftFoupInfo.FoupStatus != FOUP_STATUS.UNLOAD)
                    //{
                    //    if (_procDevice.DoUnloadLpm(LOADPORT_ID.LEFT) == _TRUE)
                    //        _procJobs._procLoadport._LeftFoupInfo.FoupStatus = FOUP_STATUS.UNLOAD;
                    //}
                    //if (_procJobs._procLoadport._RightFoupInfo != null && _procJobs._procLoadport._RightFoupInfo.FoupStatus != FOUP_STATUS.UNLOAD)
                    //{
                    //    if (_procDevice.DoUnloadLpm(LOADPORT_ID.RIGHT) == _TRUE)
                    //        _procJobs._procLoadport._RightFoupInfo.FoupStatus = FOUP_STATUS.UNLOAD;
                    //}

                    //_procJobs._procLoadport._LeftLastCheck = false;
                    //_procJobs._procLoadport._RightLastCheck = false;
                    //_procJobs._procLoadport._LeftFoupInfo = null;
                    //_procJobs._procLoadport._RightFoupInfo = null;
                    //_procJobs._procLoadport._LeftWaferInfo = null;
                    //_procJobs._procLoadport._RightWaferInfo = null;
                    //_procJobs._procLoadport._currLeftSlot = -1;
                    //_procJobs._procLoadport._currRightSlot = -1;

                    //_procJobs._procLoadport._currLeftSeq = (int)LOADPORT_SEQ.N501_RUN;
                    //_procJobs._procLoadport._currRightSeq = (int)LOADPORT_SEQ.N501_RUN;
                }
                btnCheckWaferSetting.Enabled = false;
                _procJobs._isLocalChecked = rdoLocal.IsChecked;
            }
        }
        
        private void rdoLocal_ToggleStateChanged(object sender, StateChangedEventArgs args)
        {
            var strMsg = string.Empty;

            //if (_procJobs.IsLoadedLeftModules() == _TRUE || _procJobs.IsLoadedRightModules() == _TRUE)
            //{
            //    if (rdoLocal.Checked) rdoRemote.Checked = true;
            //    return;
            //}

            if (rdoLocal.IsChecked)
            {
                //if (_procJobs.IsLoadedLeftModules() == _TRUE || _procJobs.IsLoadedRightModules() == _TRUE || _procMain.ProcJobs.IsRunningAutorun() == _TRUE)
                //{
                //    rdoRemote.IsChecked = true;
                //    return;
                //}

                //if (_procJobs.IsLoadedLeftModules() == _TRUE || _procJobs.IsLoadedRightModules() == _TRUE || _procMain.ProcJobs.IsRunningAutorun() == _TRUE)
                //    return;

                _procMain._TowerState.Blue_State = SYSTEM_STATE_BLUE.LOCAL;

                strMsg = "Local Checked Changed.";
                WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.EVENT);
                
                grpAutorunActions.Enabled = true;
                cmbMeasureRecipesLeft.Enabled = true;
                cmbMeasureRecipesRight.Enabled = true;
                cmbN2RecipesLeft.Enabled = true;
                cmbN2RecipesRight.Enabled = true;

                _procMain.SystemOperatingState = SYSTEM_OPERATION.LOCAL;
                //Gem
                if (_procDevice.Gem.GemStart == true && !_procJobs.bGemPass)
                {
                    _procDevice.Gem.SendS6F11_CONTROL_STATE_CHANGED_Local();

                    //if (_procJobs._procLoadport._LeftFoupInfo != null && _procJobs._procLoadport._LeftFoupInfo.FoupStatus != FOUP_STATUS.UNLOAD)
                    //{
                    //    if (_procDevice.DoUnloadLpm(LOADPORT_ID.LEFT) == _TRUE)
                    //        _procJobs._procLoadport._LeftFoupInfo.FoupStatus = FOUP_STATUS.UNLOAD;
                    //}
                    //if (_procJobs._procLoadport._RightFoupInfo != null && _procJobs._procLoadport._RightFoupInfo.FoupStatus != FOUP_STATUS.UNLOAD)
                    //{
                    //    if (_procDevice.DoUnloadLpm(LOADPORT_ID.RIGHT) == _TRUE)
                    //        _procJobs._procLoadport._RightFoupInfo.FoupStatus = FOUP_STATUS.UNLOAD;
                    //}

                    //_procJobs._procLoadport._LeftLastCheck = false;
                    //_procJobs._procLoadport._RightLastCheck = false;
                    //_procJobs._procLoadport._LeftFoupInfo = null;
                    //_procJobs._procLoadport._RightFoupInfo = null;
                    //_procJobs._procLoadport._LeftWaferInfo = null;
                    //_procJobs._procLoadport._RightWaferInfo = null;
                    //_procJobs._procLoadport._currLeftSlot = -1;
                    //_procJobs._procLoadport._currRightSlot = -1;

                    //if (_procJobs._doAbortAutorunThr)
                    //    _procJobs._doAbortAutorunThr = false;

                    //if (_procDevice.IsInitialized == true)
                    //{
                    //    _procJobs._procLoadport._currLeftSeq = (int)LOADPORT_SEQ.N501_RUN;
                    //    _procJobs._procLoadport._currRightSeq = (int)LOADPORT_SEQ.N501_RUN;
                    //}
                }
                btnCheckWaferSetting.Enabled = true;
                _procJobs._isLocalChecked = rdoLocal.IsChecked;
            }
        }

        private void rdoAuto_ToggleStateChanged(object sender, StateChangedEventArgs args)
        {
            var strMsg = string.Empty;
            var btn = sender as RadRadioButton;
            var tag = btn.Tag.ToString();

            strMsg = tag + " rdoAuto Checked Changed.";
            WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.EVENT);

            switch (tag)
            {
                case "LEFT":
                    if (rdoAutoLeft.IsChecked)
                    {
                        _procMain.SystemFoupLoadStateLeft = SYSTEM_FOUP_LOAD.AUTORUN;
                        if (_procDevice.LoadPortLeft.IsDeviceOpened)
                        {
                            _procDevice.DoLpmLedOnOff(LOADPORT_ID.LEFT, LDP_ACT.Manual, LDP_LED_ONOFF.Off);
                            _procDevice.DoLpmLedOnOff(LOADPORT_ID.LEFT, LDP_ACT.Auto, LDP_LED_ONOFF.On);
                        }

                        //Gem
                        if (_procDevice.Gem.GemStart == true && !_procJobs.bGemPass)
                        {
                            _procDevice.Gem.CMSSetLPInfo("LP1", 1, 1, 0, 0, "");

                            //if (_procJobs._procLoadport._LeftFoupInfo != null && _procJobs._procLoadport._LeftFoupInfo.FoupStatus != FOUP_STATUS.UNLOAD)
                            //{
                            //    if (_procDevice.DoUnloadLpm(LOADPORT_ID.LEFT) == _TRUE)
                            //        _procJobs._procLoadport._LeftFoupInfo.FoupStatus = FOUP_STATUS.UNLOAD;
                            //}

                            //_procJobs._procLoadport._LeftLastCheck = false;
                            //_procJobs._procLoadport._LeftFoupInfo = null;
                            //_procJobs._procLoadport._LeftWaferInfo = null;
                            //_procJobs._procLoadport._currLeftSlot = -1;

                            //_procJobs._procLoadport._currLeftSeq = (int)LOADPORT_SEQ.N501_RUN;
                        }
                        _procJobs._isLeftManualChecked = rdoManualLeft.IsChecked;
                    }
                    break;

                case "RIGHT":
                    if (rdoAutoRight.IsChecked)
                    {
                        _procMain.SystemFoupLoadStateRight = SYSTEM_FOUP_LOAD.AUTORUN;
                        if (_procDevice.LoadPortRight.IsDeviceOpened)
                        {
                            _procDevice.DoLpmLedOnOff(LOADPORT_ID.RIGHT, LDP_ACT.Manual, LDP_LED_ONOFF.Off);
                            _procDevice.DoLpmLedOnOff(LOADPORT_ID.RIGHT, LDP_ACT.Auto, LDP_LED_ONOFF.On);
                        }

                        //Gem
                        if (_procDevice.Gem.GemStart == true && !_procJobs.bGemPass)
                        {
                            if (_procDevice.Gem.GemStart == true && !_procJobs.bGemPass)
                            {
                                _procDevice.Gem.CMSSetLPInfo("LP2", 1, 1, 0, 0, "");

                                //if (_procJobs._procLoadport._RightFoupInfo != null && _procJobs._procLoadport._RightFoupInfo.FoupStatus != FOUP_STATUS.UNLOAD)
                                //{
                                //    if (_procDevice.DoUnloadLpm(LOADPORT_ID.RIGHT) == _TRUE)
                                //        _procJobs._procLoadport._RightFoupInfo.FoupStatus = FOUP_STATUS.UNLOAD;
                                //}

                                //_procJobs._procLoadport._RightLastCheck = false;
                                //_procJobs._procLoadport._RightFoupInfo = null;
                                //_procJobs._procLoadport._RightWaferInfo = null;
                                //_procJobs._procLoadport._currRightSlot = -1;

                                //_procJobs._procLoadport._currRightSeq = (int)LOADPORT_SEQ.N501_RUN;
                            }
                        }
                        _procJobs._isRightManualChecked = rdoManualRight.IsChecked;
                    }
                    break;
            }
        }

        private void rdoManual_ToggleStateChanged(object sender, StateChangedEventArgs args)
        {
            var strMsg = string.Empty;
            var btn = sender as RadRadioButton;
            var tag = btn.Tag.ToString();

            strMsg = tag + " rdoManual Checked Changed.";
            WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.EVENT);

            switch (tag)
            {
                case "LEFT":
                    if (rdoManualLeft.IsChecked)
                    {
                        _procMain.SystemFoupLoadStateLeft = SYSTEM_FOUP_LOAD.MANUAL;
                        if (_procDevice.LoadPortLeft.IsDeviceOpened)
                        {
                            _procDevice.DoLpmLedOnOff(LOADPORT_ID.LEFT, LDP_ACT.Auto, LDP_LED_ONOFF.Off);
                            _procDevice.DoLpmLedOnOff(LOADPORT_ID.LEFT, LDP_ACT.Manual, LDP_LED_ONOFF.On);
                        }

                        //Gem
                        if (_procDevice.Gem.GemStart == true && !_procJobs.bGemPass)
                        {
                            _procDevice.Gem.CMSSetLPInfo("LP1", 1, 0, 0, 0, "");

                            //if (_procJobs._procLoadport._LeftFoupInfo != null && _procJobs._procLoadport._LeftFoupInfo.FoupStatus != FOUP_STATUS.UNLOAD)
                            //{
                            //    if (_procDevice.DoUnloadLpm(LOADPORT_ID.LEFT) == _TRUE)
                            //        _procJobs._procLoadport._LeftFoupInfo.FoupStatus = FOUP_STATUS.UNLOAD;
                            //}

                            //_procJobs._procLoadport._LeftLastCheck = false;
                            //_procJobs._procLoadport._LeftFoupInfo = null;
                            //_procJobs._procLoadport._LeftWaferInfo = null;
                            //_procJobs._procLoadport._currLeftSlot = -1;

                            //if (_procJobs._doAbortAutorunThr)
                            //    _procJobs._doAbortAutorunThr = false;

                            //if (_procDevice.IsInitialized == true)
                            //    _procJobs._procLoadport._currLeftSeq = (int)LOADPORT_SEQ.N501_RUN;
                        }
                        _procJobs._isLeftManualChecked = rdoManualLeft.IsChecked;
                    }
                    break;

                case "RIGHT":
                    if (rdoManualRight.IsChecked)
                    {
                        _procMain.SystemFoupLoadStateRight = SYSTEM_FOUP_LOAD.MANUAL;
                        if (_procDevice.LoadPortRight.IsDeviceOpened)
                        {
                            _procDevice.DoLpmLedOnOff(LOADPORT_ID.RIGHT, LDP_ACT.Auto, LDP_LED_ONOFF.Off);
                            _procDevice.DoLpmLedOnOff(LOADPORT_ID.RIGHT, LDP_ACT.Manual, LDP_LED_ONOFF.On);
                        }

                        //Gem
                        if (_procDevice.Gem.GemStart == true && !_procJobs.bGemPass)
                        {
                            _procDevice.Gem.CMSSetLPInfo("LP2", 1, 0, 0, 0, "");

                            //if (_procJobs._procLoadport._RightFoupInfo != null && _procJobs._procLoadport._RightFoupInfo.FoupStatus != FOUP_STATUS.UNLOAD)
                            //{
                            //    if (_procDevice.DoUnloadLpm(LOADPORT_ID.RIGHT) == _TRUE)
                            //        _procJobs._procLoadport._RightFoupInfo.FoupStatus = FOUP_STATUS.UNLOAD;
                            //}

                            //_procJobs._procLoadport._RightLastCheck = false;
                            //_procJobs._procLoadport._RightFoupInfo = null;
                            //_procJobs._procLoadport._RightWaferInfo = null;
                            //_procJobs._procLoadport._currRightSlot = -1;

                            //if (_procJobs._doAbortAutorunThr)
                            //    _procJobs._doAbortAutorunThr = false;

                            //if (_procDevice.IsInitialized == true)
                            //    _procJobs._procLoadport._currRightSeq = (int)LOADPORT_SEQ.N501_RUN;
                        }
                        _procJobs._isRightManualChecked = rdoManualRight.IsChecked;
                    }
                    break;
            }
        }

        private void grdVwWfrMapLeft_CellClick(object sender, GridViewCellEventArgs e)
        {
            var strMsg = string.Empty;

            try
            {
                if (_procJobs.IsRunningAutorun() == _TRUE && _procJobs._procLoadport._nowRunPort == LOADPORT_ID.LEFT)
                    return;
                
                //check index
                if (e.RowIndex < 0 || e.RowIndex > (grdVwWfrMapLeft.Rows.Count - 1))
                    return;
            
                //send row & col. index
                int nRow = e.RowIndex;
                int nColCheck = (int)GRIDVIEW_COLS.CHECK;

                //check col
                if (e.ColumnIndex == nColCheck)
                {
                    //get check box
                    bool isChkbx = WinFormUtils.IsChkBoxCell(grdVwWfrMapLeft, nRow, nColCheck);
                    for (int i = 0; i < grdVwWfrMapLeft.SelectedRows.Count; i++)
                        WinFormUtils.DgvChkBoxCell(grdVwWfrMapLeft, grdVwWfrMapLeft.SelectedRows[i].Index, nColCheck, !isChkbx);
                }
            }
            catch
            {
                strMsg = "grdVwWfrMapLeft Map Cell Click Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
        }
        public void ClearLeftGridViewCheck()
        {
            try
            {
                int nColCheck = (int)GRIDVIEW_COLS.CHECK;
                for (int iRow = 0; iRow < grdVwWfrMapLeft.RowCount; iRow++)
                    WinFormUtils.DgvChkBoxCell(grdVwWfrMapLeft, iRow, nColCheck, false);
            }
            catch (Exception)
            {


            }

        }
        public void ClearRightGridViewCheck()
        {
            try
            {
                int nColCheck = (int)GRIDVIEW_COLS.CHECK;
                for (int iRow = 0; iRow < grdVwWfrMapRight.RowCount; iRow++)
                    WinFormUtils.DgvChkBoxCell(grdVwWfrMapRight, iRow, nColCheck, false);
            }
            catch (Exception)
            {


            }

        }
        public void SetLeftGridViewCheck(List<int> RunList)
        {
            try
            {
                int nColCheck = (int)GRIDVIEW_COLS.CHECK;
                //202401
                //for (int iRow = 0; iRow < grdVwWfrMapLeft.RowCount; iRow++)
                //    WinFormUtils.DgvChkBoxCellExceptChecked(grdVwWfrMapLeft, iRow, nColCheck, false);


                for (int i = 0; i < RunList.Count; i++)
                    WinFormUtils.DgvChkBoxCell(grdVwWfrMapLeft, 25 - RunList[i], nColCheck, true);
            }
            catch
            {
            }
        }

        public void SetRightGridViewCheck(List<int> RunList)
        {
            try
            {
                int nColCheck = (int)GRIDVIEW_COLS.CHECK;

                //for (int iRow = 0; iRow < grdVwWfrMapRight.RowCount; iRow++)
                //    WinFormUtils.DgvChkBoxCellExceptChecked(grdVwWfrMapRight, iRow, nColCheck, false);

                for (int i = 0; i < RunList.Count; i++)
                    WinFormUtils.DgvChkBoxCell(grdVwWfrMapRight, 25 - RunList[i], nColCheck, true);
            }
            catch
            {
            }
        }

        private void grdVwWfrMapRight_CellClick(object sender, GridViewCellEventArgs e)
        {
            var strMsg = string.Empty;

            try
            {
                if (_procJobs.IsRunningAutorun() == _TRUE && _procJobs._procLoadport._nowRunPort == LOADPORT_ID.RIGHT)
                    return;

                //check index
                if (e.RowIndex < 0 || e.RowIndex > (grdVwWfrMapRight.Rows.Count - 1))
                    return;

                //send row & col. index
                int nRow = e.RowIndex;
                int nColCheck = (int)GRIDVIEW_COLS.CHECK;

                //check col
                if (e.ColumnIndex == nColCheck)
                {
                    //get check box
                    bool isChkbx = WinFormUtils.IsChkBoxCell(grdVwWfrMapRight, nRow, nColCheck);
                    for (int i = 0; i < grdVwWfrMapRight.SelectedRows.Count; i++)
                        WinFormUtils.DgvChkBoxCell(grdVwWfrMapRight, grdVwWfrMapRight.SelectedRows[i].Index, nColCheck, !isChkbx);
                }
            }
            catch
            {
                strMsg = "grdVwWfrMapRight Map Cell Click Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
        }

        private void grdVwWfrMapLeft_CellDoubleClick(object sender, GridViewCellEventArgs e)
        {
            var strMsg = string.Empty;
            POPUP_INPUT_VALUE popUp = null;

            try
            {
                if (_procJobs.IsRunningAutorun() == _TRUE && _procJobs._procLoadport._nowRunPort == LOADPORT_ID.LEFT)
                    return;
                
                if (e.Row is GridViewTableHeaderRowInfo)  // Row Header Click
                {
                    int currCol = e.ColumnIndex;

                    if (currCol == (int)GRIDVIEW_COLS.CHECK)
                    {
                        popUp = new POPUP_INPUT_VALUE(true);
                        popUp.SetMsgTextCheckWafer(true, true);
                        if (popUp.DialogResult == DialogResult.Yes)
                        {
                            var isChecedAll = popUp.GetChecked();
                            for (int iRow = 0; iRow < grdVwWfrMapLeft.RowCount; iRow++)
                                WinFormUtils.DgvChkBoxCell(grdVwWfrMapLeft, iRow, currCol, isChecedAll);
                        }
                    }
                }
            }
            catch
            {
                strMsg = "grdVwWfrMapLeft Map Cell Double Click Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
            finally
            {
                if (popUp != null) popUp.Dispose();
            }
        }

        private void grdVwWfrMapRight_CellDoubleClick(object sender, GridViewCellEventArgs e)
        {
            var strMsg = string.Empty;
            POPUP_INPUT_VALUE popUp = null;

            try
            {
                if (_procJobs.IsRunningAutorun() == _TRUE && _procJobs._procLoadport._nowRunPort == LOADPORT_ID.RIGHT)
                    return;

                if (e.Row is GridViewTableHeaderRowInfo)  // Row Header Click
                {
                    int currCol = e.ColumnIndex;

                    if (currCol == (int)GRIDVIEW_COLS.CHECK)
                    {
                        popUp = new POPUP_INPUT_VALUE(true);
                        popUp.SetMsgTextCheckWafer(true, true);
                        if (popUp.DialogResult == DialogResult.Yes)
                        {
                            var isChecedAll = popUp.GetChecked();
                            for (int iRow = 0; iRow < grdVwWfrMapRight.RowCount; iRow++)
                                WinFormUtils.DgvChkBoxCell(grdVwWfrMapRight, iRow, currCol, isChecedAll);
                        }
                    }
                }
            }
            catch
            {
                strMsg = "grdVwWfrMapRight Map Cell Double Click Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
            finally
            {
                if (popUp != null) popUp.Dispose();
            }
        }

        private void btn_dry_DataClear_Click(object sender, EventArgs e)
        {
            InitDataGrid();
            InitResultGrid();
        }
        #endregion </Winform events>

        private bool CheckMeasureRecipeNameEmpty(string recipeName)
        {
            if (recipeName.Equals(string.Empty) || recipeName.Equals("DEFAULT"))
            {
                RETURN_MSG.LastRetCode = RECIPE_NAME_EMPTY;
                RETURN_MSG.WriteLogCode(TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return true;
            }
            else
                return false;
        }

        private bool CheckN2RecipeNameEmpty(string recipeName)
        {
            if (recipeName.Equals(string.Empty) || recipeName.Equals("DEFAULT"))
            {
                RETURN_MSG.LastRetCode = RECIPE_NAME_EMPTY;
                RETURN_MSG.WriteLogCode(TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return true;
            }
            else
                return false;
        }

        public void SetRepeatCountLeft(int repeatCountLeft)
        {
            this.Invoke(new EventHandler(delegate
            {
                lblRepeatCountLeft.Text = repeatCountLeft.ToString();
            }));
        }

        public void SetRepeatCountRight(int repeatCountRight)
        {
            this.Invoke(new EventHandler(delegate
            {
                lblRepeatCountRight.Text = repeatCountRight.ToString();
            }));
        }

        public bool UpdateDisplayMeasureReceipeParamsToUI()
        {
            var strMsg = string.Empty;

            try
            {
                InitMeasureListView();
                return true;
            }
            catch
            {
                strMsg = "Jobs Main Update Display Measurement Receipe Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return false;
            }
        }

        public bool UpdateDisplayN2ReceipeParamsToUI()
        {
            var strMsg = string.Empty;

            try
            {
                InitN2ListView();
                return true;
            }
            catch
            {
                strMsg = "Jobs Main Update Display N2 Receipe Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return false;
            }
        }

        public RETURN_CODE ViewData(WaferInfo waferInfo)
        {
            var configMachine = _procMain.ProcSetup.GetMachineConfig();
            DateTime NowTime = DateTime.Now;
            string[] strData = new string[8];
            decimal dLastData = 0;
            decimal dMass = 0;

            BuoyancyDll buoyancy_dll = new BuoyancyDll();

            if (_procJobs.bDryRun)
            {
                strPressure = "1";
                strTemperature = "1";
                strHumidity = "1";
                strLoadcell = "1";
            }

            try
            {
                dLastData = Convert.ToDecimal(_procDevice.Loadcell.Value) + configMachine.MassOffset;
                dMass = Math.Round(dLastData + buoyancy_dll.Buoyancy_Calculation(strPressure, strTemperature, strHumidity, dLastData), 7);
                strData[0] = (grdData.RowCount + 1).ToString();
                strData[1] = NowTime.ToString("yyyy-MM-dd HH:mm:ss");
                strData[2] = waferInfo.WaferID;
                if (!configMachine.CorrectionUse)
                    strData[3] = dMass.ToString();
                strData[4] = $"{dLastData:F6}";
                strData[5] = strPressure;
                strData[6] = strTemperature;
                strData[7] = strHumidity;

                waferInfo.Data.No = Convert.ToInt32(strData[0]);
                waferInfo.Data.SaveTime = NowTime.ToString("yyyy-MM-dd HH:mm:ss");
                waferInfo.Data.Mass = Convert.ToDouble(dMass);
                waferInfo.Data.BalanceLC = Convert.ToDouble(strData[4]);
                waferInfo.Data.Pressure = Convert.ToDouble(strData[5]);
                waferInfo.Data.Temp = Convert.ToDouble(strData[6]);
                waferInfo.Data.Humid = Convert.ToDouble(strData[7]);

                waferInfo.MeasureOK = 1;
                //if(Convert.ToDouble(waferInfo.Data.Mass) < waferInfo.ModelRecipe.LimitLSL || Convert.ToDouble(waferInfo.Data.Mass) > waferInfo.ModelRecipe.LimitUSL)
                //    waferInfo.MeasureOK = 2;
                //else
                //    waferInfo.MeasureOK = 1;
                waferInfo.WaferStatus = SLOT_STATUS.FINISH;

                if (!waferInfo.MSC_Wafer)
                {
                    this.Invoke(new EventHandler(delegate
                    {
                        grdData.Rows.Add(strData);

                        grdData.Rows[grdData.Rows.Count - 1].IsSelected = true;
                        grdData.Rows[grdData.Rows.Count - 1].IsCurrent = true;
                    }));
                }

                return _TRUE;
            }
            catch
            {
                return _FALSE;
            }
        }
       
        public RETURN_CODE ViewMassData(FoupInfo foupInfo, double checkWaferFirstMass, double checkWaferLastMass)
        {
            var configMachine = _procMain.ProcSetup.GetMachineConfig();
            //double dCheckWaferData = ((checkWaferFirstMass + checkWaferLastMass) / 2) - configMachine.CheckWaferMass; 기존
            double dCheckWaferData = configMachine.CheckWaferMass - ((checkWaferFirstMass + checkWaferLastMass) / 2);

            try
            {
                if (foupInfo != null)
                {
                    for (int i = 0; i < foupInfo.WaferList.Length; i++)
                    {
                        if (foupInfo.WaferList[i] != null && foupInfo.WaferList[i].MeasureOK == 1)
                        {
                            //foupInfo.WaferList[i].Data.Mass = Math.Round(foupInfo.WaferList[i].Data.Mass - dCheckWaferData, 7); 기존
                            foupInfo.WaferList[i].Data.Mass = Math.Round(foupInfo.WaferList[i].Data.Mass + dCheckWaferData, 7);
                        }
                    }

                    for (int i = 0; i < foupInfo.WaferList.Length; i++)
                    {
                        if (grdData.Rows.Count <= i)
                            break;
                        for (int j = 0; j < foupInfo.WaferList.Length; j++)
                        {
                            if (foupInfo.WaferList[j] != null && grdData.Rows[i].Cells[2].Value.ToString() == foupInfo.WaferList[j].WaferID)
                            {
                                grdData.Rows[i].Cells[3].Value = (foupInfo.WaferList[j].Data.Mass).ToString();
                                break;
                            }
                        }
                    }
                }
                return _TRUE;
            }
            catch (Exception ex)
            {
                return _FALSE;
            }
        }

        public void ViewResult()
        {
            if (grdData.Rows.Count == 0)
                return;

            double[] dMass = new double[grdData.Rows.Count];
            double[] dLoadcell = new double[grdData.Rows.Count];
            double[] dPressure = new double[grdData.Rows.Count];
            double[] dTemperature = new double[grdData.Rows.Count];
            double[] dHumidity = new double[grdData.Rows.Count];

            for (int i = 0; i < grdData.Rows.Count; i++)
            {
                dMass[i] = Convert.ToDouble(grdData.Rows[i].Cells[3].Value);
                dLoadcell[i] = Convert.ToDouble(grdData.Rows[i].Cells[4].Value);
                dPressure[i] = Convert.ToDouble(grdData.Rows[i].Cells[5].Value);
                dTemperature[i] = Convert.ToDouble(grdData.Rows[i].Cells[6].Value);
                dHumidity[i] = Convert.ToDouble(grdData.Rows[i].Cells[7].Value);
            }

            this.Invoke(new EventHandler(delegate
            {
                grdResult.Rows[0].Cells[1].Value = string.Format("{0:F7}", Convert.ToDecimal(dMass.Min()));
                grdResult.Rows[1].Cells[1].Value = string.Format("{0:F7}", Convert.ToDecimal(dMass.Max()));
                grdResult.Rows[2].Cells[1].Value = string.Format("{0:F7}", Convert.ToDecimal(dMass.Max() - dMass.Min()));
                grdResult.Rows[3].Cells[1].Value = string.Format("{0:F7}", Convert.ToDecimal(dMass.Average()));
                grdResult.Rows[4].Cells[1].Value = string.Format("{0:F7}", Math.Round(StdDev(dMass), 7));

                grdResult.Rows[0].Cells[2].Value = string.Format("{0:F6}", Convert.ToDecimal(dLoadcell.Min()));
                grdResult.Rows[1].Cells[2].Value = string.Format("{0:F6}", Convert.ToDecimal(dLoadcell.Max()));
                grdResult.Rows[2].Cells[2].Value = string.Format("{0:F6}", Convert.ToDecimal(dLoadcell.Max() - dLoadcell.Min()));
                grdResult.Rows[3].Cells[2].Value = string.Format("{0:F6}", Convert.ToDecimal(dLoadcell.Average()));
                grdResult.Rows[4].Cells[2].Value = string.Format("{0:F6}", Math.Round(StdDev(dLoadcell), 6));

                grdResult.Rows[0].Cells[3].Value = Convert.ToDecimal(Math.Round(dPressure.Min(), 3));
                grdResult.Rows[1].Cells[3].Value = Convert.ToDecimal(Math.Round(dPressure.Max(), 3));
                grdResult.Rows[2].Cells[3].Value = Convert.ToDecimal(Math.Round(dPressure.Max() - dPressure.Min(), 3));
                grdResult.Rows[3].Cells[3].Value = Convert.ToDecimal(Math.Round(dPressure.Average(), 3));
                grdResult.Rows[4].Cells[3].Value = Math.Round(StdDev(dPressure), 3);

                grdResult.Rows[0].Cells[4].Value = Convert.ToDecimal(Math.Round(dTemperature.Min(), 2));
                grdResult.Rows[1].Cells[4].Value = Convert.ToDecimal(Math.Round(dTemperature.Max(), 2));
                grdResult.Rows[2].Cells[4].Value = Convert.ToDecimal(Math.Round(dTemperature.Max() - dTemperature.Min(), 2));
                grdResult.Rows[3].Cells[4].Value = Convert.ToDecimal(Math.Round(dTemperature.Average(), 2));
                grdResult.Rows[4].Cells[4].Value = Math.Round(StdDev(dTemperature), 2);

                grdResult.Rows[0].Cells[5].Value = Convert.ToDecimal(Math.Round(dHumidity.Min(), 2));
                grdResult.Rows[1].Cells[5].Value = Convert.ToDecimal(Math.Round(dHumidity.Max(), 2));
                grdResult.Rows[2].Cells[5].Value = Convert.ToDecimal(Math.Round(dHumidity.Max() - dHumidity.Min(), 2));
                grdResult.Rows[3].Cells[5].Value = Convert.ToDecimal(Math.Round(dHumidity.Average(), 2));
                grdResult.Rows[4].Cells[5].Value = Math.Round(StdDev(dHumidity), 2);
            }));
        }

        private static decimal StdDev(IEnumerable<double> values)
        {
            double temp = 0;
            decimal dResult = 0;

            try
            {
                if (values.Count() > 1)
                {
                    double mean = values.Average();
                    double sum = values.Sum(d => Math.Pow(d - mean, 2));
                    temp = Math.Sqrt((sum) / (values.Count() - 1));
                    dResult = Convert.ToDecimal(temp);
                }
            }
            catch
            {
                return dResult;
            }

            return dResult;
        }

        public void SetRfid(LOADPORT_ID loadPortID, string strRfid)
        {
            var txtRfid = GetTextBoxRfidObject(loadPortID);

            try
            {
                if (txtRfid.InvokeRequired)
                {
                    txtRfid.BeginInvoke(new MethodInvoker(delegate
                    {
                        txtRfid.Text = strRfid;
                    }));
                }
                else
                    txtRfid.Text = strRfid;
            }
            catch
            {
            }
        }

        public TextBox GetTextBoxRfidObject(LOADPORT_ID loadPortID)
        {
            TextBox tempLabel = new TextBox();

            if (loadPortID == LOADPORT_ID.LEFT)
                tempLabel = txtRFIDLeft;
            else if (loadPortID == LOADPORT_ID.RIGHT)
                tempLabel = txtRFIDRight;

            return tempLabel;
        }

        public void SetLotId(LOADPORT_ID loadPortID, string strLotId)
        {
            var txtLotId = GetTextBoxLotIdObject(loadPortID);

            try
            {
                if (txtLotId.InvokeRequired)
                {
                    txtLotId.BeginInvoke(new MethodInvoker(delegate
                    {
                        txtLotId.Text = strLotId;
                    }));
                }
                else
                    txtLotId.Text = strLotId;
            }
            catch
            {
            }
        }

        public TextBox GetTextBoxLotIdObject(LOADPORT_ID loadPortID)
        {
            TextBox tempLabel = new TextBox();

            if (loadPortID == LOADPORT_ID.LEFT)
                tempLabel = txtLotIDLeft;
            else if (loadPortID == LOADPORT_ID.RIGHT)
                tempLabel = txtLotIDRight;

            return tempLabel;
        }

        public RadGridView GetGridViewObject(LOADPORT_ID loadPortID)
        {
            RadGridView tempGridView = null;

            if (loadPortID == LOADPORT_ID.LEFT)
                tempGridView = grdVwWfrMapLeft;
            else if (loadPortID == LOADPORT_ID.RIGHT)
                tempGridView = grdVwWfrMapRight;

            return tempGridView;
        }

        public void RedrawLpmMapGrid(LOADPORT_ID loadPortID, int numSlot, FoupInfo foupInfo)
        {
            var gridViewMapDataAutoLPM = GetGridViewObject(loadPortID);

            bool isReverseView = false;

            if (loadPortID == LOADPORT_ID.LEFT)
                isReverseView = false;
            else if (loadPortID == LOADPORT_ID.RIGHT)
                isReverseView = true;

            try
            {
                if (gridViewMapDataAutoLPM.InvokeRequired) // If cross-thread 
                {
                    gridViewMapDataAutoLPM.BeginInvoke(new MethodInvoker(delegate
                    {
                        WinFormUtils.ReDrawAutoMapData(gridViewMapDataAutoLPM, foupInfo);
                        Thread.Sleep(10);
                        WinFormUtils.ScrollToRow(gridViewMapDataAutoLPM, numSlot, isReverseView);
                    }));
                }
                else
                {
                    WinFormUtils.ReDrawAutoMapData(gridViewMapDataAutoLPM, foupInfo);
                    Thread.Sleep(10);
                    WinFormUtils.ScrollToRow(gridViewMapDataAutoLPM, numSlot, isReverseView);
                }
            }
            catch
            {
            }
        }

        private bool StartFullAutorunProcess()
        {
            UpdateUIControl();

            if (_procJobs.LeftFoupLoading) SetLeftLoading(null, false);
            else if (_procJobs.RightFoupLoading) SetRightLoading(null, false);

            InitDataGrid();
            InitResultGrid();

            _procJobs.StartAutorunThread();

            return true;
        }

        private bool StartAutorunProcess()
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();
            string measureRecipeLeft = cmbMeasureRecipesLeft.Text;
            string measureRecipeRight = cmbMeasureRecipesRight.Text;
            string n2RecipeLeft = cmbN2RecipesLeft.Text;
            string n2RecipeRight = cmbN2RecipesRight.Text;

            // Show message to start   
            if (_procMain._TowerState.Red_State == SYSTEM_STATE_RED.ERROR)
            {
                strMsg = "System is in error state. Please reset errors before autorun";
                WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return false;
            }

            if (_procJobs.IsRunningAutorun() == _TRUE)
            {
                strMsg = "System is already in Autorun state.";
                WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return false;
            }

            if (_procJobs.IsLoadedLeftModules() == _TRUE)
            {
                if (CheckMeasureRecipeNameEmpty(measureRecipeLeft))
                    return false;

                if (_procRecipe.MeasureRecipeNameCheck(measureRecipeLeft) == _FALSE)
                {
                    strMsg = "Left There are no Measurement Recipes!!!";
                    WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                    return false;
                }

                if (CheckN2RecipeNameEmpty(n2RecipeLeft))
                    return false;

                if (_procRecipe.N2RecipeNameCheck(n2RecipeLeft) == _FALSE)
                {
                    strMsg = "Left There are no N2 Recipes!!!";
                    WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                    return false;
                }
            }
            else if (_procJobs.IsLoadedRightModules() == _TRUE)
            {
                if (CheckMeasureRecipeNameEmpty(measureRecipeRight))
                    return false;

                if (_procRecipe.MeasureRecipeNameCheck(measureRecipeRight) == _FALSE)
                {
                    strMsg = "Right There are no Measurement Recipes!!!";
                    WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                    return false;
                }

                if (CheckN2RecipeNameEmpty(n2RecipeRight))
                    return false;

                if (_procRecipe.N2RecipeNameCheck(n2RecipeRight) == _FALSE)
                {
                    strMsg = "Right There are no N2 Recipes!!!";
                    WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                    return false;
                }
            }
            else
            {
                strMsg = "Not Loading!!!";
                WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return false;
            }

            // Check model selected
            if (_procDevice.IsError)
            {
                strMsg = "Device module is error.";
                WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                return false;
            }

            //if (_procJobs.CheckCurrentWaferPosBeforeAutorun() == _FALSE)
            //{
            //    strMsg = " There already have Wafer on Arm, Chamber. Please remove wafer and re-run Initalize All ";
            //    WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.ERROR, SHOW_MSB._TRUE, _procMain.nErrorNo);
            //    return false;
            //}

            if (!_procDevice.CheckIsInitialized())
            {
                strMsg = "Please do initialize all first.";
                WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return false;
            }

            strMsg = "Do you want to start autorun?";
            popupMsg.SetWorkText(strMsg, true, true);
            if (popupMsg.DialogResult == DialogResult.No)
                return false;

            //_procMain.SystemOperatingState = SYSTEM_OPERATION.AUTORUN;
            UpdateUIControl();

            if (_procJobs.LeftFoupLoading)  SetLeftLoading(null, false);
            else if (_procJobs.RightFoupLoading) SetRightLoading(null, false);

            InitDataGrid();
            InitResultGrid();

            //if (_procJobs._procLoadport._LeftFoupInfo != null)
            //    numRepeatLeft.Enabled = false;
            //else if (_procJobs._procLoadport._RightFoupInfo != null)
            //    numRepeatRight.Enabled = false;


            CWSettingChangeEnable(false);

            _procJobs.StartAutorunThread();

            return true;
        }

        private void AbortAutorunProcess()
        {
            // Check current ruuning mode
            if (_procJobs.IsRunningAutorun() == _FALSE)
                return;

            _procJobs.AbortAutorunThread();
        }

        private void StopAutorunProcess()
        {
            // Check current ruuning mode
            if (_procJobs.IsRunningAutorun() == _FALSE)
                return;

            _procJobs.StopAutorunThread();
        }

        public void SetButtenInit(bool bStatus)
        {
            this.Invoke(new EventHandler(delegate
            {
                btnInitializeAll.Enabled = bStatus;
            }));
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _procDevice.Gem.GEMSetAlarm(1, 10);
            //_procMain.SendGemError("Left Loadport test", 6);

            //string sSlotInfo = "3311111111311111111131113";
            //List<int> test = new List<int>();

            //for (int k = 0; k < sSlotInfo.Length; k++)
            //{
            //    if (sSlotInfo[k] == '3')
            //        test.Add(k + 1);
            //}

            //SetLeftGridViewCheck(test);
        }

        public void CalWaferPos(int Pos)
        {
            this.Invoke(new EventHandler(delegate
            {
                lbCalWaferPos.Text = Pos.ToString();
            }));
        }

        public void TowerRed(bool SetTower)
        {
            if (SetTower) lblTowerRed.ImageIndex = 1;
            else lblTowerRed.ImageIndex = 0;
        }
        public void TowerYellow(bool SetTower)
        {
            if (SetTower) lblTowerYellow.ImageIndex = 2;
            else lblTowerYellow.ImageIndex = 0;
        }
        public void TowerGreen(bool SetTower)
        {
            if (SetTower) lblTowerGreen.ImageIndex = 2;
            else lblTowerGreen.ImageIndex = 0;
        }
        public void TowerBlue(bool SetTower)
        {
            if (SetTower) lblTowerBlue.ImageIndex = 2;
            else lblTowerBlue.ImageIndex = 0;
        }
        public void TowerBuzzer(bool SetTower)
        {
            if (SetTower) lblTowerBuzzer.ImageIndex = 1;
            else lblTowerBuzzer.ImageIndex = 0;
        }

        public void CWSettingChangeEnable(bool enabled)
        {
            btnCheckWaferSetting.Enabled = enabled;
        }

        private void rdoRemote_ToggleStateChanging(object sender, StateChangingEventArgs args)
        {
            if (rdoRemote.IsChecked)
            {
                if (_procDevice._MscRun)
                {
                    var popupMsg = new POPUP_MESSAGE_BOX();
                    popupMsg.SetWorkText("[WARNING]Check Wafer is Running", false, true);
                    args.Cancel = true;
                }

                if (_procJobs.IsLoadedLeftModules() == _TRUE || _procJobs.IsLoadedRightModules() == _TRUE || _procJobs.IsRunningAutorun() == _TRUE)
                {
                    var popupMsg = new POPUP_MESSAGE_BOX();
                    if ((_procJobs.IsLoadedLeftModules() == _TRUE && cmbMeasureRecipesLeft.Text == string.Empty) || (_procJobs.IsLoadedRightModules() == _TRUE && cmbMeasureRecipesRight.Text == string.Empty))
                    {
                        popupMsg.SetWorkText("[WARNING]Recipe does not exist, Unable to change status", false, true);
                        args.Cancel = true;
                    }
                    else
                    {
                        popupMsg.SetWorkText("[WARNING]Do you want change Remote?, There is a possibility of an error", true, true);
                        if (popupMsg.DialogResult == DialogResult.No)
                        {
                            args.Cancel = true;
                        }
                    }
                }
            }
        }

        private void rdoLocal_ToggleStateChanging(object sender, StateChangingEventArgs args)
        {
            if (rdoLocal.IsChecked)
            {
                if (_procJobs.IsLoadedLeftModules() == _TRUE || _procJobs.IsLoadedRightModules() == _TRUE || _procJobs.IsRunningAutorun() == _TRUE)
                {
                    var popupMsg = new POPUP_MESSAGE_BOX();
                    if ((_procJobs.IsLoadedLeftModules() == _TRUE && cmbMeasureRecipesLeft.Text == string.Empty) || (_procJobs.IsLoadedRightModules() == _TRUE && cmbMeasureRecipesRight.Text == string.Empty))
                    {
                        popupMsg.SetWorkText("[WARNING]Recipe does not exist, Unable to change status", false, true);
                        args.Cancel = true;
                    }
                    else
                    {
                        popupMsg.SetWorkText("[WARNING]Do you want change Local?, There is a possibility of an error", true, true);
                        if (popupMsg.DialogResult == DialogResult.No)
                        {
                            args.Cancel = true;
                        }
                    }
                }
            }
        }
        public void groupChangeEnable(bool enabled)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new EventHandler(delegate
                {
                    grpAutorunActions.Enabled = enabled;
                    cmbN2RecipesLeft.Enabled = enabled;
                    cmbN2RecipesRight.Enabled = enabled;
                }));
            }
            else
            {
                grpAutorunActions.Enabled = enabled;
                cmbN2RecipesLeft.Enabled = enabled;
                cmbN2RecipesRight.Enabled = enabled;
            }
        }
    }
}