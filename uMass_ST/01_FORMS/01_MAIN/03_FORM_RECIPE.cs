using System;
using System.Windows.Forms;

using uMass_ST.Definitions;
using uMass_ST.Processes;
using uMass_ST.Utilities;

using static uMass_ST.Utilities.Log;
using static uMass_ST.Definitions.RETURN_CODE;
using System.Linq;

namespace uMass_ST.Forms
{
    public partial class FORM_RECIPE : Form
    {
        #region <Properties>
        private ProcessMain _procMain;
        private ProcessJobs _procJobs;
        private ProcessRecipe _procRecipe;
        private ProcessDevice _procDevice;
        public FORM_RECIPE_OTHER _frmRecipeOther;
        public FORM_RECIPE_AUTO _frmRecipeAuto;
        #endregion </Properties>

        public FORM_RECIPE(ProcessMain procMain)
        {
            InitializeComponent();
            _procMain = procMain;
            _procJobs = _procMain.ProcJobs;
            _procRecipe = procMain.ProcRecipe;
            _procDevice = procMain.ProcDevice;
            _frmRecipeOther = new FORM_RECIPE_OTHER();
            _frmRecipeAuto = new FORM_RECIPE_AUTO();

            InitControl();
        }
        /// <summary>
        /// delete
        /// </summary>
        /// <param name="recipe"></param>
        public void RefreshRecipe(string recipe)
        {
            int index = 0;
            var item = listViewMeasureRecipesName.Items.FirstOrDefault(x => x.Text == recipe);
            index = listViewMeasureRecipesName.Items.IndexOf(item);
            this.Invoke(new EventHandler(delegate
            {

                listViewMeasureRecipesName.Items.RemoveAt(index);
                listViewMeasureRecipesName?.Refresh();

            }));

        }
        /// <summary>
        /// add 
        /// </summary>
        /// <param name="recipe"></param>
        public void AddRecipe(string recipe)
        {


            this.Invoke(new EventHandler(delegate
            {
                listViewMeasureRecipesName.Items.Add(recipe);
                listViewMeasureRecipesName?.Refresh();

            }));

        }
        private void FORM_RECIPE_Load(object sender, EventArgs e)
        {
            InitMeasureListView("");
            InitN2ListView("");

            var configMachine = _procMain.ProcSetup.GetMachineConfig();

            WinFormUtils.CreateMainWindow(panelOption, _frmRecipeOther, WinFormUtils.SHOW_FORM._TRUE);

            listViewMeasureRecipesName.SelectedIndex = 0;
            if (listViewMeasureRecipesName.Items.Count > 0)
            {
                txtMeasureRecipeName.Text = listViewMeasureRecipesName.Items[listViewMeasureRecipesName.SelectedIndex].Text;

                var recipeName = txtMeasureRecipeName.Text;

                if (_procRecipe.ChangeMeasureReceipe(recipeName) == _FALSE)
                {
                    var strMsg = "Can not select Measurement recipe " + recipeName;
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                }
            }

            listViewN2RecipesName.SelectedIndex = 0;
            if (listViewN2RecipesName.Items.Count > 0)
            {
                txtN2RecipeName.Text = listViewN2RecipesName.Items[listViewN2RecipesName.SelectedIndex].Text;

                var recipeName = txtN2RecipeName.Text;

                if (_procRecipe.ChangeN2Receipe(recipeName) == _FALSE)
                {
                    var strMsg = "Can not select N2 recipe " + recipeName;
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                }
            }
            grpRecipeLcSetting.Enabled = !configMachine.CorrectionUse;
        }

        private void InitControl()
        {
            var myEnumSortType = Enum.GetNames(typeof(WAFER_SORT_TYPE)).Length;
            for (int i = 0; i < myEnumSortType; i++)
            {
                var item = Enum.GetName(typeof(WAFER_SORT_TYPE), i);
                cmbSortType.Items.Add(item);
            }

            var myEnumCalCycle = Enum.GetNames(typeof(CALIBRATION_CYCLE)).Length;
            for (int i = 0; i < myEnumCalCycle; i++)
            {
                var item = Enum.GetName(typeof(CALIBRATION_CYCLE), i);
                cmbCalCycle.Items.Add(item);
            }

            var myEnumZeroCycle = Enum.GetNames(typeof(ZERO_SET_CYCLE)).Length;
            for (int i = 0; i < myEnumZeroCycle; i++)
            {
                var item = Enum.GetName(typeof(ZERO_SET_CYCLE), i);
                cmbZeroCycle.Items.Add(item);
            }

            rdoWbs1AutoType1.IsChecked = true;

            numWbs2ProcessTime.Minimum = 0;
            numWbs2ProcessTime.Maximum = 1000;
            numWbs2ProcessTime.DecimalPlaces = 1;
            numWbs2ProcessTime.Increment = 0.1m;

            numLcStableTime.Minimum = 0;
            numLcStableTime.Maximum = 1000;
            numLcStableTime.DecimalPlaces = 1;
            numLcStableTime.Increment = 0.1m;
            numLCTimeOut.Minimum = 0;
            numLCTimeOut.Maximum = 1000;
            numLCRepeat.Minimum = 1;
            numLCRepeat.Maximum = 10000;

            var myEnumSequenceNo = Enum.GetNames(typeof(SEQUENCE_NO)).Length;
            for (int i = 0; i < myEnumSequenceNo; i++)
            {
                cmbWbs1SeqNo.Items.Add(i);
                cmbWbs2SeqNo.Items.Add(i);
            }

            var myEnumWateType = Enum.GetNames(typeof(WAIT_TYPE)).Length;
            for (int i = 0; i < myEnumWateType; i++)
            {
                var item = Enum.GetName(typeof(WAIT_TYPE), i);
                cmbWbs1WaitType.Items.Add(item);
            }

            cmbLcType.Items.Add("LC 'g'");
            cmbLcType.Items.Add("TIME");

            cmbSortType.SelectedItem = (int)WAFER_SORT_TYPE.DOWN_UP;

            cmbWbs1SeqNo.SelectedItem = 0;
            cmbWbs2SeqNo.SelectedItem = 0;

            cmbWbs1WaitType.SelectedItem = (int)WAIT_TYPE.TEMPERATURE;

            cmbLcType.SelectedItem = 0;

            rdoWbs1VacuumUse.IsChecked = true;
            rdoWbs2VacuumUse.IsChecked = true;
            rdoMlcCenterUse.IsChecked = true;

            grpRecipe.Enabled = true;

            chkN2FrontUseClose.Checked = false;
            chkN2RearUseClose.Checked = false;
            chkN2FrontUseOpen.Checked = false;
            chkN2RearUseOpen.Checked = false;
            numN2FrontCloseSml.Minimum = 0;
            numN2FrontCloseSml.Maximum = 100;
            numN2RearCloseSml.Minimum = 0;
            numN2RearCloseSml.Maximum = 100;
            numN2FrontOpenSml.Minimum = 0;
            numN2FrontOpenSml.Maximum = 100;
            numN2RearOpenSml.Minimum = 0;
            numN2RearOpenSml.Maximum = 100;
            numN2FrontCloseSml.Enabled = false;
            numN2RearCloseSml.Enabled = false;
            numN2FrontOpenSml.Enabled = false;
            numN2RearOpenSml.Enabled = false;
        }

        public void InitMeasureListView(string strMeasureRecipeName)
        {
            var recipes = _procRecipe.GetMeasureRecipeNames();

            listViewMeasureRecipesName.Items.Clear();

            for (int i = 0; i < recipes.Count; i++)
                listViewMeasureRecipesName.Items.Add(recipes[i]);

            bool bTemp = false;

            if (strMeasureRecipeName != "" && strMeasureRecipeName != "DEFAULT")
            {
                for (int i = 0; i < recipes.Count; i++)
                {
                    if (listViewMeasureRecipesName.Items[i].Text == strMeasureRecipeName)
                    {
                        listViewMeasureRecipesName.SelectedIndex = i;
                        bTemp = true;
                        break;
                    }
                }
            }

            if (listViewMeasureRecipesName.Items.Count > 0 && !bTemp)
                listViewMeasureRecipesName.SelectedIndex = 0;
        }

        public void InitN2ListView(string strN2RecipeName)
        {
            var recipes = _procRecipe.GetN2RecipeNames();

            listViewN2RecipesName.Items.Clear();

            for (int i = 0; i < recipes.Count; i++)
                listViewN2RecipesName.Items.Add(recipes[i]);

            bool bTemp = false;

            if (strN2RecipeName != "" && strN2RecipeName != "DEFAULT")
            {
                for (int i = 0; i < recipes.Count; i++)
                {
                    if (listViewN2RecipesName.Items[i].Text == strN2RecipeName)
                    {
                        listViewN2RecipesName.SelectedIndex = i;
                        bTemp = true;
                        break;
                    }
                }
            }

            if (listViewN2RecipesName.Items.Count > 0 && !bTemp)
                listViewN2RecipesName.SelectedIndex = 0;
        }

        public void MeasureRecipeTypeChange(bool bView)
        {
            grpMeasureRecipeType.Enabled = bView;
        }

        public void CheckWaferTypeReset()
        {
            rdoNormalRecipe.IsChecked = true;
        }

        private bool CheckMeasureRecipeNameEmpty(string recipeName)
        {
            var strMsg = string.Empty;

            if (recipeName.Equals(string.Empty))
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
            var strMsg = string.Empty;

            if (recipeName.Equals(string.Empty))
            {
                RETURN_MSG.LastRetCode = RECIPE_NAME_EMPTY;
                RETURN_MSG.WriteLogCode(TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return true;
            }
            else
                return false;
        }

        private bool CheckMeasureRecipeNameDefault(string recipeName)
        {
            var strMsg = string.Empty;

            if (recipeName.Equals(DEF_MACHINE._FILE_DEFAULT_RECIPE))
            {
                RETURN_MSG.LastRetCode = RECIPE_NAME_DEFAULT;
                RETURN_MSG.WriteLogCode(TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return true;
            }
            else
                return false;
        }

        private bool CheckN2RecipeNameDefault(string recipeName)
        {
            var strMsg = string.Empty;

            if (recipeName.Equals(DEF_MACHINE._FILE_DEFAULT_RECIPE))
            {
                RETURN_MSG.LastRetCode = RECIPE_NAME_DEFAULT;
                RETURN_MSG.WriteLogCode(TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return true;
            }
            else
                return false;
        }

        private bool IsAvaiableMeasureRecipe(string recipeName)
        {
            var retVal = false;

            foreach (var recipe in listViewMeasureRecipesName.Items)
            {
                if (string.Equals(recipe.Text, recipeName))
                    return true;
                else
                    retVal = false;
            }
            return retVal;
        }

        private bool IsAvaiableN2Recipe(string recipeName)
        {
            var retVal = false;

            foreach (var recipe in listViewN2RecipesName.Items)
            {
                if (string.Equals(recipe.Text, recipeName))
                    return true;
                else
                    retVal = false;
            }
            return retVal;
        }

        private bool UpdateMeasureRecipeParamsFromUIToModel()
        {
            var strMsg = string.Empty;

            try
            {
                // Create Recipe, save to folder
                var measureRecipe = new MeasureRecipe();
                if (MakeAMeasureRecipeParamsFromUI(ref measureRecipe) == false)
                {
                    strMsg = "Make Measurement Recipe is updated Fail.";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                    return false;
                }

                if (!CheckMeasureRecipeParams(measureRecipe))
                    return false;

                // Apply to Model database
                if (_procRecipe?.ApplyMeasureRecipeParams(measureRecipe) == _FALSE)
                    return false;

                strMsg = "Measurement Recipe is updated";
                WriteLog(strMsg);
                return true;
            }
            catch
            {
                strMsg = "Measurement Recipe is updated Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return false;
            }
        }

        private bool UpdateCheckWaferRecipeParamsFromUIToModel()
        {
            var strMsg = string.Empty;

            try
            {
                // Create Recipe, save to folder
                var measureRecipe = new MeasureRecipe();
                if (MakeAMeasureRecipeParamsFromUI(ref measureRecipe) == false)
                {
                    strMsg = "Check Wafer Make Recipe is updated Fail.";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                    return false;
                }

                if (!CheckMeasureRecipeParams(measureRecipe))
                    return false;

                // Apply to Model database
                if (_procRecipe?.ApplyCheckWaferRecipeParams(measureRecipe) == _FALSE)
                    return false;

                strMsg = "Check Wafer Recipe is updated";
                WriteLog(strMsg);
                return true;
            }
            catch
            {
                strMsg = "Check Wafer Recipe is updated Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return false;
            }
        }

        private bool UpdateN2RecipeParamsFromUIToModel()
        {
            var strMsg = string.Empty;

            try
            {
                // Create Recipe, save to folder
                var n2Recipe = new N2Recipe();
                if (MakeAN2RecipeParamsFromUI(ref n2Recipe) == false)
                {
                    strMsg = "Make N2 Recipe is updated Fail.";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                    return false;
                }

                // Apply to Model database
                if (_procRecipe?.ApplyN2RecipeParams(n2Recipe) == _FALSE)
                    return false;

                strMsg = "N2 Recipe is updated";
                WriteLog(strMsg);
                return true;
            }
            catch
            {
                strMsg = "N2 Recipe is updated Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return false;
            }
        }

        private bool MakeAMeasureRecipeParamsFromUI(ref MeasureRecipe measureRecipe)
        {
            try
            {
                int nTempMin = 0, nTempMax = 0;
                int nAutoTemp = 0, nAutoTemp1 = 0, nAutoTemp2 = 0, nAutoTemp3 = 0;
                double fAutoTime1 = 0.0, fAutoTime2 = 0.0, fAutoTime3 = 0.0, fAutoTime4 = 0.0;

                measureRecipe.RecipeName = txtMeasureRecipeName.Text;
                measureRecipe.SortType = (WAFER_SORT_TYPE)(Enum.Parse(typeof(WAFER_SORT_TYPE), cmbSortType.Text));
                measureRecipe.CalCycle = (CALIBRATION_CYCLE)(Enum.Parse(typeof(CALIBRATION_CYCLE), cmbCalCycle.Text));
                measureRecipe.ZeroCycle = (ZERO_SET_CYCLE)(Enum.Parse(typeof(ZERO_SET_CYCLE), cmbZeroCycle.Text));
                measureRecipe.Wbs1SeqNo = cmbWbs1SeqNo.SelectedIndex;
                measureRecipe.Wbs1WaitType = (WAIT_TYPE)(Enum.Parse(typeof(WAIT_TYPE), cmbWbs1WaitType.Text));
                measureRecipe.Wbs1AutoType = rdoWbs1AutoType1.IsChecked;
                _frmRecipeOther.GetTemp(ref nTempMin, ref nTempMax);
                measureRecipe.Wbs1TempMin = nTempMin;
                measureRecipe.Wbs1TempMax = nTempMax;
                measureRecipe.Wbs1MaxTime = _frmRecipeOther.GetMaxTime();
                measureRecipe.Wbs1ProcTime = _frmRecipeOther.GetProcessTime();
                _frmRecipeAuto.GetAutoTemp(ref nAutoTemp, ref nAutoTemp1, ref nAutoTemp2, ref nAutoTemp3);
                measureRecipe.Wbs1Temp = nAutoTemp;
                measureRecipe.Wbs1AutoTemp[0] = nAutoTemp1;
                measureRecipe.Wbs1AutoTemp[1] = nAutoTemp2;
                measureRecipe.Wbs1AutoTemp[2] = nAutoTemp3;
                _frmRecipeAuto.GetAutoTime(ref fAutoTime1, ref fAutoTime2, ref fAutoTime3, ref fAutoTime4);
                measureRecipe.Wbs1AutoTime[0] = fAutoTime1;
                measureRecipe.Wbs1AutoTime[1] = fAutoTime2;
                measureRecipe.Wbs1AutoTime[2] = fAutoTime3;
                measureRecipe.Wbs1AutoTime[3] = fAutoTime4;
                measureRecipe.Wbs1UseVacuum = rdoWbs1VacuumUse.IsChecked;
                measureRecipe.Wbs2SeqNo = cmbWbs2SeqNo.SelectedIndex;
                measureRecipe.Wbs2ProcTime = Convert.ToDouble(numWbs2ProcessTime.Value);
                measureRecipe.Wbs2UseVacuum = rdoWbs2VacuumUse.IsChecked;
                measureRecipe.GetLCType = cmbLcType.SelectedIndex;
                measureRecipe.LCStableTime = Convert.ToDouble(numLcStableTime.Value);
                measureRecipe.LCTimeOut = Convert.ToInt32(numLCTimeOut.Value);
                measureRecipe.LCRepeat = Convert.ToInt32(numLCRepeat.Value);
                measureRecipe.MlcUseCenter = rdoMlcCenterUse.IsChecked;
                return true;
            }
            catch
            {
                return false;
            }
        }

        private bool MakeAN2RecipeParamsFromUI(ref N2Recipe n2Recipe)
        {
            try
            {
                n2Recipe.RecipeName = txtN2RecipeName.Text;
                n2Recipe.N2FrontUseClose = chkN2FrontUseClose.Checked;
                n2Recipe.N2RearUseClose = chkN2RearUseClose.Checked;
                n2Recipe.N2FrontUseOpen = chkN2FrontUseOpen.Checked;
                n2Recipe.N2RearUseOpen = chkN2RearUseOpen.Checked;
                n2Recipe.N2FrontCloseSml = Convert.ToInt32(numN2FrontCloseSml.Value);
                n2Recipe.N2RearCloseSml = Convert.ToInt32(numN2RearCloseSml.Value);
                n2Recipe.N2FrontOpenSml = Convert.ToInt32(numN2FrontOpenSml.Value);
                n2Recipe.N2RearOpenSml = Convert.ToInt32(numN2RearOpenSml.Value);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private bool CheckMeasureRecipeParams(MeasureRecipe measureRecipe)
        {
            var strMsg = string.Empty;

            if (measureRecipe.Wbs1SeqNo != 0 && measureRecipe.Wbs2SeqNo != 0)
            {
                if (measureRecipe.Wbs1SeqNo == measureRecipe.Wbs2SeqNo)
                {
                    strMsg = "Plaese Check Sequence Number!!";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                    return false;
                }
            }
            return true;
        }

        public bool UpdateDisplayMeasureReceipeParamsToUI(string strMeasureRecipeName)
        {
            var strMsg = string.Empty;

            try
            {
                var measureRecipe = _procRecipe.GetMeasureRecipeModel();

                cmbSortType.SelectedIndex = (int)measureRecipe.SortType;

                cmbCalCycle.SelectedIndex = (int)measureRecipe.CalCycle;
                cmbZeroCycle.SelectedIndex = (int)measureRecipe.ZeroCycle;
                cmbWbs1SeqNo.SelectedIndex = measureRecipe.Wbs1SeqNo;
                cmbWbs1WaitType.SelectedIndex = (int)measureRecipe.Wbs1WaitType;
                _frmRecipeOther.SetTemp((decimal)measureRecipe.Wbs1TempMin, (decimal)measureRecipe.Wbs1TempMax);
                _frmRecipeOther.SetMaxTime((decimal)measureRecipe.Wbs1MaxTime);
                _frmRecipeOther.SetProcessTime((decimal)measureRecipe.Wbs1ProcTime);
                _frmRecipeAuto.SetAutoTemp((decimal)measureRecipe.Wbs1Temp, (decimal)measureRecipe.Wbs1AutoTemp[0], (decimal)measureRecipe.Wbs1AutoTemp[1], (decimal)measureRecipe.Wbs1AutoTemp[2]);
                _frmRecipeAuto.SetAutoTime((decimal)measureRecipe.Wbs1AutoTime[0], (decimal)measureRecipe.Wbs1AutoTime[1], (decimal)measureRecipe.Wbs1AutoTime[2], (decimal)measureRecipe.Wbs1AutoTime[3]);
                cmbWbs2SeqNo.SelectedIndex = measureRecipe.Wbs2SeqNo;
                numWbs2ProcessTime.Value = (decimal)measureRecipe.Wbs2ProcTime;
                cmbLcType.SelectedIndex = measureRecipe.GetLCType;
                numLcStableTime.Value = (decimal)measureRecipe.LCStableTime;
                numLCTimeOut.Value = measureRecipe.LCTimeOut;
                numLCRepeat.Value = measureRecipe.LCRepeat;

                if (measureRecipe.Wbs1UseVacuum)
                    rdoWbs1VacuumUse.IsChecked = true;
                else
                    rdoWbs1VacuumUnUse.IsChecked = true;

                if (measureRecipe.Wbs2UseVacuum)
                    rdoWbs2VacuumUse.IsChecked = true;
                else
                    rdoWbs2VacuumUnUse.IsChecked = true;

                if (measureRecipe.MlcUseCenter)
                    rdoMlcCenterUse.IsChecked = true;
                else
                    rdoMlcCenterUnUse.IsChecked = true;

                return true;
            }
            catch
            {
                strMsg = "Update Display Measurement Receipe Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return false;
            }
        }

        public void UpdateDisplayCheckWaferReceipeParamsToUI()
        {
            var strMsg = string.Empty;

            try
            {
                var modelRecipe = _procRecipe.GetCheckWaferRecipeModel();

                cmbSortType.SelectedIndex = (int)modelRecipe.SortType;

                cmbCalCycle.SelectedIndex = (int)modelRecipe.CalCycle;
                cmbZeroCycle.SelectedIndex = (int)modelRecipe.ZeroCycle;
                cmbWbs1SeqNo.SelectedIndex = modelRecipe.Wbs1SeqNo;
                cmbWbs1WaitType.SelectedIndex = (int)modelRecipe.Wbs1WaitType;
                _frmRecipeOther.SetTemp((decimal)modelRecipe.Wbs1TempMin, (decimal)modelRecipe.Wbs1TempMax);
                _frmRecipeOther.SetMaxTime((decimal)modelRecipe.Wbs1MaxTime);
                _frmRecipeOther.SetProcessTime((decimal)modelRecipe.Wbs1ProcTime);
                _frmRecipeAuto.SetAutoTemp((decimal)modelRecipe.Wbs1Temp, (decimal)modelRecipe.Wbs1AutoTemp[0], (decimal)modelRecipe.Wbs1AutoTemp[1], (decimal)modelRecipe.Wbs1AutoTemp[2]);
                _frmRecipeAuto.SetAutoTime((decimal)modelRecipe.Wbs1AutoTime[0], (decimal)modelRecipe.Wbs1AutoTime[1], (decimal)modelRecipe.Wbs1AutoTime[2], (decimal)modelRecipe.Wbs1AutoTime[3]);
                cmbWbs2SeqNo.SelectedIndex = modelRecipe.Wbs2SeqNo;
                numWbs2ProcessTime.Value = (decimal)modelRecipe.Wbs2ProcTime;
                cmbLcType.SelectedIndex = modelRecipe.GetLCType;
                numLcStableTime.Value = (decimal)modelRecipe.LCStableTime;
                numLCTimeOut.Value = modelRecipe.LCTimeOut;
                numLCRepeat.Value = modelRecipe.LCRepeat;

                if (modelRecipe.Wbs1UseVacuum)
                    rdoWbs1VacuumUse.IsChecked = true;
                else
                    rdoWbs1VacuumUnUse.IsChecked = true;

                if (modelRecipe.Wbs2UseVacuum)
                    rdoWbs2VacuumUse.IsChecked = true;
                else
                    rdoWbs2VacuumUnUse.IsChecked = true;

                if (modelRecipe.MlcUseCenter)
                    rdoMlcCenterUse.IsChecked = true;
                else
                    rdoMlcCenterUnUse.IsChecked = true;
            }
            catch
            {
                strMsg = "Update Display Check Wafer Receipe Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
        }

        public bool UpdateDisplayN2ReceipeParamsToUI(string strN2RecipeName)
        {
            var strMsg = string.Empty;

            try
            {
                var n2Recipe = _procRecipe.GetN2RecipeModel();

                chkN2FrontUseClose.Checked = n2Recipe.N2FrontUseClose;
                chkN2RearUseClose.Checked = n2Recipe.N2RearUseClose;
                chkN2FrontUseOpen.Checked = n2Recipe.N2FrontUseOpen;
                chkN2RearUseOpen.Checked = n2Recipe.N2RearUseOpen;
                numN2FrontCloseSml.Value = n2Recipe.N2FrontCloseSml;
                numN2RearCloseSml.Value = n2Recipe.N2RearCloseSml;
                numN2FrontOpenSml.Value = n2Recipe.N2FrontOpenSml;
                numN2RearOpenSml.Value = n2Recipe.N2RearOpenSml;

                return true;
            }
            catch
            {
                strMsg = "Update Display N2 Recipe Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return false;
            }
        }

        #region <Winform events>
        private void btnSave_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var recipe = GetSelectMeasureRecipe();
            var recipeName = txtMeasureRecipeName.Text;

            try
            {
                strMsg = "Recipe Save Button Click";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

                // Update new parameters to database
                if (_procRecipe.CheckWaferType)
                {
                    if (!UpdateCheckWaferRecipeParamsFromUIToModel())
                        return;
                }
                else
                {
                    if (CheckMeasureRecipeNameEmpty(recipeName))
                        return;
                    if (!UpdateMeasureRecipeParamsFromUIToModel())
                        return;
                }

                // Save to file
                _procRecipe.SaveMeasureRecipeParams();

                // Update new parameters to database
                if (!UpdateN2RecipeParamsFromUIToModel())
                    return;

                // Save to file
                _procRecipe.SaveN2RecipeParams();
                //gem
                _procDevice.Gem.GEMSetPPChanged(2, recipe, "");
                strMsg = "Recipe is saved";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WORK, SHOW_MSB._TRUE);
            }
            catch
            {
                strMsg = "Recipe is saved Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            try
            {
                strMsg = "Recipe cancel Button Click";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

                var measureRecipe = _procRecipe.GetMeasureRecipeModel();

                if (_procRecipe.CheckWaferType)
                    UpdateDisplayCheckWaferReceipeParamsToUI();
                else
                    UpdateDisplayMeasureReceipeParamsToUI(measureRecipe.RecipeName);

                var n2Recipe = _procRecipe.GetN2RecipeModel();

                UpdateDisplayN2ReceipeParamsToUI(n2Recipe.RecipeName);
            }
            catch
            {
                strMsg = "Recipe is cancel Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
        }

        private void btnMeasureRecipeAdd_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var recipeName = txtMeasureRecipeName.Text;

            strMsg = "Measurement Recipe Add Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            if (CheckMeasureRecipeNameEmpty(recipeName))
                return;

            if (IsAvaiableMeasureRecipe(recipeName))
                return;

            //_proRecipe.SetCurRecipeName(recipeName);
            var strNewRecipe = Utilities.Win32.RemoveIllegalFileNameChars(recipeName);
            var strCurDir = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_MEASURE_RECIPE_FOLDER + DEF_MACHINE._FILE_NORMALRECIPE_FOLDER;
            var measureRecipe = _procRecipe.GetMeasureRecipeModel();
            if (Utilities.Win32.PathIsValid(strCurDir) == false)
            {
                strMsg = "Please keep the recipe name under 112 chars or do not contain special character....";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return;
            }

            if (_procRecipe.CheckMeasureRecipeExist(strNewRecipe) == _FALSE)
            {
                strMsg = "Add a new Measurement recipe name is failed";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return;
            }
            else
            {
                listViewMeasureRecipesName.Items.Add(strNewRecipe);
                strMsg = "A new Measurement recipe: " + recipeName + " is added";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WORK, SHOW_MSB._TRUE);
                //gem
                _procDevice.Gem.GEMSetPPChanged(1, recipeName, "");
            }

            _procRecipe.UpdateMeasureRecipeForms(strNewRecipe);

            if (_procRecipe.ChangeMeasureReceipe(recipeName) == _FALSE)
            {
                strMsg = "Can not select Measurement recipe " + recipeName;
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return;
            }
        }

        private void btnMeasureRecipeDelete_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();
            var recipeName = txtMeasureRecipeName.Text;

            strMsg = "Measurement Recipe Delete Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            strMsg = "Do you want Delete?";
            popupMsg.SetWorkText(strMsg, true, true);
            if (popupMsg.DialogResult == DialogResult.No)
                return;

            if (CheckMeasureRecipeNameEmpty(recipeName))
                return;

            if (CheckMeasureRecipeNameDefault(recipeName))
            {
                RETURN_MSG.LastRetCode = RECIPE_NAME_DEFAULT;
                RETURN_MSG.WriteLogCode(TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return;
            }

            if (!IsAvaiableMeasureRecipe(recipeName))
                return;

            _procRecipe.SetCurMeasureRecipeName(recipeName);

            if (_procRecipe.DeleteMeasureRecipe(recipeName) == _FALSE)
            {
                strMsg = "Deleting a Measurement recipe is failed";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
            else
            {
                listViewMeasureRecipesName.Items.RemoveAt(listViewMeasureRecipesName.SelectedIndex);
                //gem
                _procDevice.Gem.GEMSetPPChanged(3, recipeName, " ");

                strMsg = "A Measurement recipe is deleted";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WORK, SHOW_MSB._TRUE);
            }

            _procRecipe.UpdateMeasureRecipeForms("DEFAULT");
        }

        private void btnN2RecipeAdd_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var recipeName = txtN2RecipeName.Text;

            strMsg = "N2 Recipe Add Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            if (CheckN2RecipeNameEmpty(recipeName))
                return;

            if (IsAvaiableN2Recipe(recipeName))
                return;

            //_proRecipe.SetCurRecipeName(recipeName);
            var strNewRecipe = Utilities.Win32.RemoveIllegalFileNameChars(recipeName);
            var strCurDir = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_N2_RECIPE_FOLDER;
            var n2Recipe = _procRecipe.GetN2RecipeModel();
            if (Utilities.Win32.PathIsValid(strCurDir) == false)
            {
                strMsg = "Please keep the recipe name under 112 chars or do not contain special character....";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return;
            }

            if (_procRecipe.CheckN2RecipeExist(strNewRecipe) == _FALSE)
            {
                strMsg = "Add a new Measurement N2 recipe name is failed";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return;
            }
            else
            {
                listViewN2RecipesName.Items.Add(strNewRecipe);
                strMsg = "A new N2 recipe: " + recipeName + " is added";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WORK, SHOW_MSB._TRUE);
            }

            _procRecipe.UpdateN2RecipeForms(strNewRecipe);

            if (_procRecipe.ChangeN2Receipe(recipeName) == _FALSE)
            {
                strMsg = "Can not select N2 recipe " + recipeName;
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return;
            }
        }

        private void btnN2RecipeDelete_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var popupMsg = new POPUP_MESSAGE_BOX();
            var recipeName = txtN2RecipeName.Text;

            strMsg = "N2 Recipe Delete Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            strMsg = "Do you want Delete?";
            popupMsg.SetWorkText(strMsg, true, true);
            if (popupMsg.DialogResult == DialogResult.No)
                return;

            if (CheckN2RecipeNameEmpty(recipeName))
                return;

            if (CheckN2RecipeNameDefault(recipeName))
            {
                RETURN_MSG.LastRetCode = RECIPE_NAME_DEFAULT;
                RETURN_MSG.WriteLogCode(TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return;
            }

            if (!IsAvaiableN2Recipe(recipeName))
                return;

            _procRecipe.SetCurN2RecipeName(recipeName);

            if (_procRecipe.DeleteN2Recipe(recipeName) == _FALSE)
            {
                strMsg = "Deleting a N2 recipe is failed";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
            else
            {
                listViewN2RecipesName.Items.RemoveAt(listViewN2RecipesName.SelectedIndex);
                strMsg = "A N2 recipe is deleted";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WORK, SHOW_MSB._TRUE);
            }

            _procRecipe.UpdateN2RecipeForms("DEFAULT");
        }

        public string GetSelectMeasureRecipe()
        {
            return txtMeasureRecipeName.Text;
        }

        public string GetSelectN2Recipe()
        {
            return txtN2RecipeName.Text;
        }

        private void listViewMeasureRecipesName_SelectedItemChanged(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Measurement Recipe Selected Item Changed";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            if (listViewMeasureRecipesName.SelectedIndex < 0)
                return;

            if (listViewMeasureRecipesName.Items.Count > 0)
            {
                txtMeasureRecipeName.Text = listViewMeasureRecipesName.Items[listViewMeasureRecipesName.SelectedIndex].Text;

                var recipeName = txtMeasureRecipeName.Text;

                if (CheckMeasureRecipeNameEmpty(recipeName))
                    return;

                if (_procRecipe.MeasureRecipeCheck(recipeName) == _FALSE)
                {
                    strMsg = "No Measurement Recipes Selected !!!";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                    return;
                }

                if (_procRecipe.ChangeMeasureReceipe(recipeName) == _FALSE)
                {
                    strMsg = "Can not select Measurement recipe " + recipeName;
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                }
            }
        }

        private void listViewN2RecipesName_SelectedItemChanged(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "N2 Recipe Selected Item Changed";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            if (listViewN2RecipesName.SelectedIndex < 0)
                return;

            if (listViewN2RecipesName.Items.Count > 0)
            {
                txtN2RecipeName.Text = listViewN2RecipesName.Items[listViewN2RecipesName.SelectedIndex].Text;

                var recipeName = txtN2RecipeName.Text;

                if (CheckN2RecipeNameEmpty(recipeName))
                    return;

                if (_procRecipe.N2RecipeCheck(recipeName) == _FALSE)
                {
                    strMsg = "No N2 Recipes Selected !!!";
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                    return;
                }

                if (_procRecipe.ChangeN2Receipe(recipeName) == _FALSE)
                {
                    strMsg = "Can not select N2 recipe " + recipeName;
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                }
            }
        }

        private void cmbWbs1WaitType_SelectedIndexChanged(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Wbs1 Wait Type Selected Index Changed";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            if (cmbWbs1WaitType.Text == Enum.GetName(typeof(WAIT_TYPE), 0))
            {
                grpType.Enabled = true;
                if (rdoWbs1AutoType1.IsChecked)
                    _frmRecipeOther.EnableUITemp(false);
                else
                    _frmRecipeOther.EnableUITemp(true);

                WinFormUtils.CreateMainWindow(panelOption, _frmRecipeAuto, WinFormUtils.SHOW_FORM._FALSE);
                WinFormUtils.CreateMainWindow(panelOption, _frmRecipeOther, WinFormUtils.SHOW_FORM._TRUE);

                _frmRecipeOther.EnableUI(true);
            }
            else if (cmbWbs1WaitType.Text == Enum.GetName(typeof(WAIT_TYPE), 1))
            {
                grpType.Enabled = false;
                _frmRecipeOther.EnableUITemp(false);
                WinFormUtils.CreateMainWindow(panelOption, _frmRecipeAuto, WinFormUtils.SHOW_FORM._FALSE);
                WinFormUtils.CreateMainWindow(panelOption, _frmRecipeOther, WinFormUtils.SHOW_FORM._TRUE);

                _frmRecipeOther.EnableUI(false);
            }
            else
            {
                grpType.Enabled = true;
                if (rdoWbs1AutoType1.IsChecked)
                    _frmRecipeAuto.EnableUITemp(false);
                else
                    _frmRecipeAuto.EnableUITemp(true);

                WinFormUtils.CreateMainWindow(panelOption, _frmRecipeOther, WinFormUtils.SHOW_FORM._FALSE);
                WinFormUtils.CreateMainWindow(panelOption, _frmRecipeAuto, WinFormUtils.SHOW_FORM._TRUE);
            }
        }

        private void rdoWbs1AutoType_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            var strMsg = string.Empty;

            strMsg = "Wbs1 Auto Type Checked Changed";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            if (rdoWbs1AutoType1.IsChecked)
            {
                _frmRecipeOther.EnableUITemp(false);
                _frmRecipeAuto.EnableUITemp(false);
            }
            else
            {
                _frmRecipeOther.EnableUITemp(true);
                _frmRecipeAuto.EnableUITemp(true);
            }
        }

        private void rdoRecipeType_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            var strMsg = string.Empty;
            var configMachine = _procMain.ProcSetup.GetMachineConfig();
            strMsg = "Recipe Type Checked Changed";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            if (rdoNormalRecipe.IsChecked)
            {
                grpRecipeLcSetting.Enabled = !configMachine.CorrectionUse;
                cmbCalCycle.Items.Clear();
                var myEnumCalCycle = Enum.GetNames(typeof(CALIBRATION_CYCLE)).Length;

                //recipe empty 1030
                var recipe = GetSelectMeasureRecipe();
                var recipeName = txtMeasureRecipeName.Text;


                for (int i = 0; i < myEnumCalCycle; i++)
                {
                    if (i > (int)CALIBRATION_CYCLE.FOUP)
                        break;

                    var item = Enum.GetName(typeof(CALIBRATION_CYCLE), i);
                    cmbCalCycle.Items.Add(item);
                }

                cmbZeroCycle.Items.Clear();
                var myEnumZeroCycle = Enum.GetNames(typeof(ZERO_SET_CYCLE)).Length;
                for (int i = 0; i < myEnumZeroCycle; i++)
                {
                    var item = Enum.GetName(typeof(ZERO_SET_CYCLE), i);
                    cmbZeroCycle.Items.Add(item);
                }

                _procRecipe.CheckWaferType = false;
                //recipe empty 1030
                grpRecipe.Enabled = true;
                if (CheckMeasureRecipeNameEmpty(recipeName))
                    return;

                _procRecipe.ChangeMeasureReceipe(txtMeasureRecipeName.Text);
                grpRecipe.Enabled = true;
            }
            else
            {
                grpRecipeLcSetting.Enabled = true;
                cmbCalCycle.Items.Clear();
                var myEnumCalCycle = Enum.GetNames(typeof(CALIBRATION_CYCLE)).Length;
                for (int i = 0; i < myEnumCalCycle; i++)
                {
                    var item = Enum.GetName(typeof(CALIBRATION_CYCLE), i);
                    cmbCalCycle.Items.Add(item);
                }

                cmbZeroCycle.Items.Clear();
                var myEnumZeroCycle = Enum.GetNames(typeof(ZERO_SET_CYCLE)).Length;
                for (int i = 0; i < myEnumZeroCycle; i++)
                {
                    var item = Enum.GetName(typeof(ZERO_SET_CYCLE), i);
                    cmbZeroCycle.Items.Add(item);
                }

                _procRecipe.CheckWaferType = true;
                _procRecipe.CheckWaferReceipe();
                grpRecipe.Enabled = false;
            }
        }

        private void chkN2FrontUseClose_CheckedChanged(object sender, EventArgs e)
        {
            if (chkN2FrontUseClose.Checked)
                numN2FrontCloseSml.Enabled = true;
            else
                numN2FrontCloseSml.Enabled = false;
        }

        private void chkN2RearUseClose_CheckedChanged(object sender, EventArgs e)
        {
            if (chkN2RearUseClose.Checked)
                numN2RearCloseSml.Enabled = true;
            else
                numN2RearCloseSml.Enabled = false;
        }

        private void chkN2FrontUseOpen_CheckedChanged(object sender, EventArgs e)
        {
            if (chkN2FrontUseOpen.Checked)
                numN2FrontOpenSml.Enabled = true;
            else
                numN2FrontOpenSml.Enabled = false;
        }

        private void chkN2RearUseOpen_CheckedChanged(object sender, EventArgs e)
        {
            if (chkN2RearUseOpen.Checked)
                numN2RearOpenSml.Enabled = true;
            else
                numN2RearOpenSml.Enabled = false;
        }
        private void FORM_RECIPE_VisibleChanged(object sender, EventArgs e)
        {
            var configMachine = _procMain.ProcSetup.GetMachineConfig();

            if (this.Visible)
            {
                rdoNormalRecipe.IsChecked = true;
                grpRecipeLcSetting.Enabled = !configMachine.CorrectionUse;
            }
            #endregion </Winform events>
        }
    }
}
