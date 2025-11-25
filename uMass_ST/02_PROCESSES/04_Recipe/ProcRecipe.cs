using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

using uMass_ST.Definitions;
using uMass_ST.Utilities;
using uMass_ST.Libraries;

using static uMass_ST.Utilities.Log;
using static uMass_ST.Definitions.RETURN_CODE;

namespace uMass_ST.Processes
{
    [StructLayout(LayoutKind.Sequential)]
    public class ProcessRecipe
    {
        private ProcessMain _procMain;
        private MeasureRecipe _measureRecipe;
        private MeasureRecipe _CheckWaferRecipe;
        private N2Recipe _n2Recipe;
        private IniFile _iniMeasureFile;
        private IniFile _iniCheckFile;
        private IniFile _iniN2File;
        private IniFile _iniMeasureTempFile;
        private IniFile _iniN2TempFile;
        private IniFile _iniDataFile;

        public bool CheckWaferType; //false = normal, true = CheckWafer

        public ProcessRecipe(ProcessMain procMain)
        {
            _procMain = procMain;

            InitializeProperties();

            InitializeMeasureIni();
            InitializeCheckWaferRecipeIni();
            InitializeN2Ini();
        }

        private void InitializeProperties()
        {
            _measureRecipe = new MeasureRecipe();
            _CheckWaferRecipe = new MeasureRecipe();
            _n2Recipe = new N2Recipe();
            CheckWaferType = false;
        }

        private void InitializeMeasureIni()
        {
            var sfile = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_MEASURE_RECIPE_FOLDER + DEF_MACHINE._FILE_NORMALRECIPE_FOLDER + _measureRecipe.RecipeName + ".ini";

            if (File.Exists(sfile))
                _iniMeasureFile = new IniFile(sfile);

            else
            {
                _iniMeasureFile = new IniFile(sfile);
                SaveMeasureRecipeParams();
            }
        }

        private void InitializeCheckWaferRecipeIni()
        {
            var sfileCheck = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_MEASURE_RECIPE_FOLDER + DEF_MACHINE._FILE_CHECKRECIPE_FOLDER + "RECIPE.ini";

            if (File.Exists(sfileCheck))
                _iniCheckFile = new IniFile(sfileCheck);
            else
            {
                _iniCheckFile = new IniFile(sfileCheck);
                SaveMeasureRecipeParams();
            }
        }

        private void InitializeN2Ini()
        {
            var sfile = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_N2_RECIPE_FOLDER + _n2Recipe.RecipeName + ".ini";

            if (File.Exists(sfile))
                _iniN2File = new IniFile(sfile);

            else
            {
                _iniN2File = new IniFile(sfile);
                SaveN2RecipeParams();
            }
        }

        private void SetMeasureIni(string strMeasureRecipeName)
        {
            var sfile = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_MEASURE_RECIPE_FOLDER + DEF_MACHINE._FILE_NORMALRECIPE_FOLDER + strMeasureRecipeName + ".ini";

            if (File.Exists(sfile))
                _iniMeasureTempFile = new IniFile(sfile);
            else
            {
                _iniMeasureTempFile = new IniFile(sfile);
                SaveMeasureRecipeParams();
            }
        }

        private void SetN2Ini(string strN2RecipeName)
        {
            var sfile = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_N2_RECIPE_FOLDER + strN2RecipeName + ".ini";

            if (File.Exists(sfile))
                _iniN2TempFile = new IniFile(sfile);
            else
            {
                _iniN2TempFile = new IniFile(sfile);
                SaveN2RecipeParams();
            }
        }

        private bool MeasureRecipeIniCheck()
        {
            var sfile = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_MEASURE_RECIPE_FOLDER + DEF_MACHINE._FILE_NORMALRECIPE_FOLDER + _measureRecipe.RecipeName + ".ini";

            if (!File.Exists(sfile))
                return false;

            return true;
        }

        private bool N2RecipeIniCheck()
        {
            var sfile = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_N2_RECIPE_FOLDER + _n2Recipe.RecipeName + ".ini";

            if (!File.Exists(sfile))
                return false;

            return true;
        }

        private bool MeasureRecipeIniCheck(string strMeasureRecipeName)
        {
            var sfile = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_MEASURE_RECIPE_FOLDER + DEF_MACHINE._FILE_NORMALRECIPE_FOLDER + strMeasureRecipeName + ".ini";

            if (!File.Exists(sfile))
                return false;

            return true;
        }

        private bool N2RecipeIniCheck(string strN2RecipeName)
        {
            var sfile = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_N2_RECIPE_FOLDER + strN2RecipeName + ".ini";

            if (!File.Exists(sfile))
                return false;

            return true;
        }

        private bool LoadMeasureRecipeParams()
        {
            try
            {
                _measureRecipe.SortType = (WAFER_SORT_TYPE)_iniMeasureFile.ReadValue("RECIPE", "SORT_TYPE", 0);
                _measureRecipe.CalCycle = (CALIBRATION_CYCLE)_iniMeasureFile.ReadValue("RECIPE", "CAL_CYCLE", 0);
                _measureRecipe.ZeroCycle = (ZERO_SET_CYCLE)_iniMeasureFile.ReadValue("RECIPE", "ZERO_CYCLE", 0);
                _measureRecipe.Wbs1SeqNo = _iniMeasureFile.ReadValue("RECIPE", "WBS1_SEQ_NO", 0);
                _measureRecipe.Wbs1WaitType = (WAIT_TYPE)_iniMeasureFile.ReadValue("RECIPE", "WBS1_WAIT_TYPE", 0);
                _measureRecipe.Wbs1AutoType = Convert.ToBoolean(_iniMeasureFile.ReadValue("RECIPE", "WBS1_AUTO_TYPE", 0));
                _measureRecipe.Wbs1TempMin = _iniMeasureFile.ReadValue("RECIPE", "WBS1_TEMP_MIN", 0);
                _measureRecipe.Wbs1TempMax = _iniMeasureFile.ReadValue("RECIPE", "WBS1_TEMP_MAX", 0);
                _measureRecipe.Wbs1Temp = _iniMeasureFile.ReadValue("RECIPE", "WBS1_TEMP", 0);
                _measureRecipe.Wbs1MaxTime = _iniMeasureFile.ReadValue("RECIPE", "WBS1_MAX_TIME", 0.0);
                _measureRecipe.Wbs1ProcTime = _iniMeasureFile.ReadValue("RECIPE", "WBS1_PROC_TIME", 0.0);
                _measureRecipe.Wbs1AutoTemp[0] = _iniMeasureFile.ReadValue("RECIPE", "WBS1_AUTO_TEMP_1", 0);
                _measureRecipe.Wbs1AutoTemp[1] = _iniMeasureFile.ReadValue("RECIPE", "WBS1_AUTO_TEMP_2", 0);
                _measureRecipe.Wbs1AutoTemp[2] = _iniMeasureFile.ReadValue("RECIPE", "WBS1_AUTO_TEMP_3", 0);
                _measureRecipe.Wbs1AutoTime[0] = _iniMeasureFile.ReadValue("RECIPE", "WBS1_AUTO_TIME_1", 0.0);
                _measureRecipe.Wbs1AutoTime[1] = _iniMeasureFile.ReadValue("RECIPE", "WBS1_AUTO_TIME_2", 0.0);
                _measureRecipe.Wbs1AutoTime[2] = _iniMeasureFile.ReadValue("RECIPE", "WBS1_AUTO_TIME_3", 0.0);
                _measureRecipe.Wbs1AutoTime[3] = _iniMeasureFile.ReadValue("RECIPE", "WBS1_AUTO_TIME_4", 0.0);
                _measureRecipe.Wbs1UseVacuum = Convert.ToBoolean(_iniMeasureFile.ReadValue("RECIPE", "WBS1_USE_VACUUM", 0));
                _measureRecipe.Wbs2SeqNo = _iniMeasureFile.ReadValue("RECIPE", "WBS2_SEQ_NO", 0);
                _measureRecipe.Wbs2ProcTime = _iniMeasureFile.ReadValue("RECIPE", "WBS2_PROC_TIME", 0.0);
                _measureRecipe.Wbs2UseVacuum = Convert.ToBoolean(_iniMeasureFile.ReadValue("RECIPE", "WBS2_USE_VACUUM", 0));
                _measureRecipe.GetLCType = _iniMeasureFile.ReadValue("RECIPE", "GET_LC_TYPE", 0);
                _measureRecipe.LCStableTime = _iniMeasureFile.ReadValue("RECIPE", "LC_STABLE_TIME", 0.0);
                _measureRecipe.LCTimeOut = _iniMeasureFile.ReadValue("RECIPE", "LC_TIME_OUT", 0);
                _measureRecipe.LCRepeat = _iniMeasureFile.ReadValue("RECIPE", "LC_REPEAT", 1);
                _measureRecipe.MlcUseCenter = Convert.ToBoolean(_iniMeasureFile.ReadValue("RECIPE", "MLC_USE_CENTER", 0));
                return true;
            }
            catch
            {
                WriteLog("LoadMeasurementRecipeParams Error.", TYPE.SYSTEM, MSG_TYPE.WARNING);
                return false;
            }
        }

        private bool LoadCheckWaferRecipeParams()
        {
            try
            {
                _CheckWaferRecipe.RecipeName = "CheckWaferRecipe";
                _CheckWaferRecipe.SortType = (WAFER_SORT_TYPE)_iniCheckFile.ReadValue("RECIPE", "SORT_TYPE", 0);
                _CheckWaferRecipe.CalCycle = (CALIBRATION_CYCLE)_iniCheckFile.ReadValue("RECIPE", "CAL_CYCLE", 0);
                _CheckWaferRecipe.ZeroCycle = (ZERO_SET_CYCLE)_iniCheckFile.ReadValue("RECIPE", "ZERO_CYCLE", 0);
                _CheckWaferRecipe.Wbs1SeqNo = _iniCheckFile.ReadValue("RECIPE", "WBS1_SEQ_NO", 0);
                _CheckWaferRecipe.Wbs1WaitType = (WAIT_TYPE)_iniCheckFile.ReadValue("RECIPE", "WBS1_WAIT_TYPE", 0);
                _CheckWaferRecipe.Wbs1AutoType = Convert.ToBoolean(_iniCheckFile.ReadValue("RECIPE", "WBS1_AUTO_TYPE", 0));
                _CheckWaferRecipe.Wbs1TempMin = _iniCheckFile.ReadValue("RECIPE", "WBS1_TEMP_MIN", 0);
                _CheckWaferRecipe.Wbs1TempMax = _iniCheckFile.ReadValue("RECIPE", "WBS1_TEMP_MAX", 0);
                _CheckWaferRecipe.Wbs1Temp = _iniCheckFile.ReadValue("RECIPE", "WBS1_TEMP", 0);
                _CheckWaferRecipe.Wbs1MaxTime = _iniCheckFile.ReadValue("RECIPE", "WBS1_MAX_TIME", 0.0);
                _CheckWaferRecipe.Wbs1ProcTime = _iniCheckFile.ReadValue("RECIPE", "WBS1_PROC_TIME", 0.0);
                _CheckWaferRecipe.Wbs1AutoTemp[0] = _iniCheckFile.ReadValue("RECIPE", "WBS1_AUTO_TEMP_1", 0);
                _CheckWaferRecipe.Wbs1AutoTemp[1] = _iniCheckFile.ReadValue("RECIPE", "WBS1_AUTO_TEMP_2", 0);
                _CheckWaferRecipe.Wbs1AutoTemp[2] = _iniCheckFile.ReadValue("RECIPE", "WBS1_AUTO_TEMP_3", 0);
                _CheckWaferRecipe.Wbs1AutoTime[0] = _iniCheckFile.ReadValue("RECIPE", "WBS1_AUTO_TIME_1", 0.0);
                _CheckWaferRecipe.Wbs1AutoTime[1] = _iniCheckFile.ReadValue("RECIPE", "WBS1_AUTO_TIME_2", 0.0);
                _CheckWaferRecipe.Wbs1AutoTime[2] = _iniCheckFile.ReadValue("RECIPE", "WBS1_AUTO_TIME_3", 0.0);
                _CheckWaferRecipe.Wbs1AutoTime[3] = _iniCheckFile.ReadValue("RECIPE", "WBS1_AUTO_TIME_4", 0.0);
                _CheckWaferRecipe.Wbs1UseVacuum = Convert.ToBoolean(_iniCheckFile.ReadValue("RECIPE", "WBS1_USE_VACUUM", 0));
                _CheckWaferRecipe.Wbs2SeqNo = _iniCheckFile.ReadValue("RECIPE", "WBS2_SEQ_NO", 0);
                _CheckWaferRecipe.Wbs2ProcTime = _iniCheckFile.ReadValue("RECIPE", "WBS2_PROC_TIME", 0.0);
                _CheckWaferRecipe.Wbs2UseVacuum = Convert.ToBoolean(_iniCheckFile.ReadValue("RECIPE", "WBS2_USE_VACUUM", 0));
                _CheckWaferRecipe.GetLCType = _iniCheckFile.ReadValue("RECIPE", "GET_LC_TYPE", 0);
                _CheckWaferRecipe.LCStableTime = _iniCheckFile.ReadValue("RECIPE", "LC_STABLE_TIME", 0.0);
                _CheckWaferRecipe.LCTimeOut = _iniCheckFile.ReadValue("RECIPE", "LC_TIME_OUT", 0);
                _CheckWaferRecipe.LCRepeat = _iniCheckFile.ReadValue("RECIPE", "LC_REPEAT", 1);
                _CheckWaferRecipe.MlcUseCenter = Convert.ToBoolean(_iniCheckFile.ReadValue("RECIPE", "MLC_USE_CENTER", 0));
                return true;
            }
            catch
            {
                WriteLog("LoadCheckWaferRecipeParams Error.", TYPE.SYSTEM, MSG_TYPE.WARNING);
                return false;
            }
        }

        private bool LoadN2RecipeParams()
        {
            try
            {
                _n2Recipe.RecipeName = "CheckWaferRecipe";
                _n2Recipe.N2FrontUseClose = Convert.ToBoolean(_iniN2File.ReadValue("RECIPE", "N2_FRONT_USE_CLOSE", 0));
                _n2Recipe.N2RearUseClose = Convert.ToBoolean(_iniN2File.ReadValue("RECIPE", "N2_REAR_USE_CLOSE", 0));
                _n2Recipe.N2FrontUseOpen = Convert.ToBoolean(_iniN2File.ReadValue("RECIPE", "N2_FRONT_USE_OPEN", 0));
                _n2Recipe.N2RearUseOpen = Convert.ToBoolean(_iniN2File.ReadValue("RECIPE", "N2_REAR_USE_OPEN", 0));
                _n2Recipe.N2FrontCloseSml = _iniN2File.ReadValue("RECIPE", "N2_FRONT_CLOSE_SML", 0);
                _n2Recipe.N2RearCloseSml = _iniN2File.ReadValue("RECIPE", "N2_REAR_CLOSE_SML", 0);
                _n2Recipe.N2FrontOpenSml = _iniN2File.ReadValue("RECIPE", "N2_FRONT_OPEN_SML", 0);
                _n2Recipe.N2RearOpenSml = _iniN2File.ReadValue("RECIPE", "N2_REAR_OPEN_SML", 0);
                return true;
            }
            catch
            {
                WriteLog("LoadN2RecipeParams Error.", TYPE.SYSTEM, MSG_TYPE.WARNING);
                return false;
            }
        }

        private MeasureRecipe LoadTempMeasureRecipeParams(string strMeasureRecipeName)
        {
            try
            {
                MeasureRecipe measureRecipe = new MeasureRecipe();

                measureRecipe.RecipeName = strMeasureRecipeName;
                measureRecipe.SortType = (WAFER_SORT_TYPE)_iniMeasureTempFile.ReadValue("RECIPE", "SORT_TYPE", 0);
                measureRecipe.CalCycle = (CALIBRATION_CYCLE)_iniMeasureTempFile.ReadValue("RECIPE", "CAL_CYCLE", 0);
                measureRecipe.ZeroCycle = (ZERO_SET_CYCLE)_iniMeasureTempFile.ReadValue("RECIPE", "ZERO_CYCLE", 0);
                measureRecipe.Wbs1SeqNo = _iniMeasureTempFile.ReadValue("RECIPE", "WBS1_SEQ_NO", 0);
                measureRecipe.Wbs1WaitType = (WAIT_TYPE)_iniMeasureTempFile.ReadValue("RECIPE", "WBS1_WAIT_TYPE", 0);
                measureRecipe.Wbs1AutoType = Convert.ToBoolean(_iniMeasureTempFile.ReadValue("RECIPE", "WBS1_AUTO_TYPE", 0));
                measureRecipe.Wbs1TempMin = _iniMeasureTempFile.ReadValue("RECIPE", "WBS1_TEMP_MIN", 0);
                measureRecipe.Wbs1TempMax = _iniMeasureTempFile.ReadValue("RECIPE", "WBS1_TEMP_MAX", 0);
                measureRecipe.Wbs1Temp = _iniMeasureTempFile.ReadValue("RECIPE", "WBS1_TEMP", 0);
                measureRecipe.Wbs1MaxTime = _iniMeasureTempFile.ReadValue("RECIPE", "WBS1_MAX_TIME", 0.0);
                measureRecipe.Wbs1ProcTime = _iniMeasureTempFile.ReadValue("RECIPE", "WBS1_PROC_TIME", 0.0);
                measureRecipe.Wbs1AutoTemp[0] = _iniMeasureTempFile.ReadValue("RECIPE", "WBS1_AUTO_TEMP_1", 0);
                measureRecipe.Wbs1AutoTemp[1] = _iniMeasureTempFile.ReadValue("RECIPE", "WBS1_AUTO_TEMP_2", 0);
                measureRecipe.Wbs1AutoTemp[2] = _iniMeasureTempFile.ReadValue("RECIPE", "WBS1_AUTO_TEMP_3", 0);
                measureRecipe.Wbs1AutoTime[0] = _iniMeasureTempFile.ReadValue("RECIPE", "WBS1_AUTO_TIME_1", 0.0);
                measureRecipe.Wbs1AutoTime[1] = _iniMeasureTempFile.ReadValue("RECIPE", "WBS1_AUTO_TIME_2", 0.0);
                measureRecipe.Wbs1AutoTime[2] = _iniMeasureTempFile.ReadValue("RECIPE", "WBS1_AUTO_TIME_3", 0.0);
                measureRecipe.Wbs1AutoTime[3] = _iniMeasureTempFile.ReadValue("RECIPE", "WBS1_AUTO_TIME_4", 0.0);
                measureRecipe.Wbs1UseVacuum = Convert.ToBoolean(_iniMeasureTempFile.ReadValue("RECIPE", "WBS1_USE_VACUUM", 0));
                measureRecipe.Wbs2SeqNo = _iniMeasureTempFile.ReadValue("RECIPE", "WBS2_SEQ_NO", 0);
                measureRecipe.Wbs2ProcTime = _iniMeasureTempFile.ReadValue("RECIPE", "WBS2_PROC_TIME", 0.0);
                measureRecipe.Wbs2UseVacuum = Convert.ToBoolean(_iniMeasureTempFile.ReadValue("RECIPE", "WBS2_USE_VACUUM", 0));
                measureRecipe.GetLCType = _iniMeasureTempFile.ReadValue("RECIPE", "GET_LC_TYPE", 0);
                measureRecipe.LCStableTime = _iniMeasureTempFile.ReadValue("RECIPE", "LC_STABLE_TIME", 0.0);
                measureRecipe.LCTimeOut = _iniMeasureTempFile.ReadValue("RECIPE", "LC_TIME_OUT", 0);
                measureRecipe.LCRepeat = _iniMeasureTempFile.ReadValue("RECIPE", "LC_REPEAT", 1);
                measureRecipe.MlcUseCenter = Convert.ToBoolean(_iniMeasureTempFile.ReadValue("RECIPE", "MLC_USE_CENTER", 0));

                return measureRecipe;
            }
            catch
            {
                WriteLog("LoadTempMeasurementRecipeParams Error.", TYPE.SYSTEM, MSG_TYPE.WARNING);
                return null;
            }
        }

        private N2Recipe LoadTempN2RecipeParams(string strN2RecipeName)
        {
            try
            {
                N2Recipe n2Recipe = new N2Recipe();

                n2Recipe.RecipeName = strN2RecipeName;
                n2Recipe.N2FrontUseClose = Convert.ToBoolean(_iniN2TempFile.ReadValue("RECIPE", "N2_FRONT_USE_CLOSE", 0));
                n2Recipe.N2RearUseClose = Convert.ToBoolean(_iniN2TempFile.ReadValue("RECIPE", "N2_REAR_USE_CLOSE", 0));
                n2Recipe.N2FrontUseOpen = Convert.ToBoolean(_iniN2TempFile.ReadValue("RECIPE", "N2_FRONT_USE_OPEN", 0));
                n2Recipe.N2RearUseOpen = Convert.ToBoolean(_iniN2TempFile.ReadValue("RECIPE", "N2_REAR_USE_OPEN", 0));
                n2Recipe.N2FrontCloseSml = _iniN2TempFile.ReadValue("RECIPE", "N2_FRONT_CLOSE_SML", 0);
                n2Recipe.N2RearCloseSml = _iniN2TempFile.ReadValue("RECIPE", "N2_REAR_CLOSE_SML", 0);
                n2Recipe.N2FrontOpenSml = _iniN2TempFile.ReadValue("RECIPE", "N2_FRONT_OPEN_SML", 0);
                n2Recipe.N2RearOpenSml = _iniN2TempFile.ReadValue("RECIPE", "N2_REAR_OPEN_SML", 0);

                return n2Recipe;
            }
            catch
            {
                WriteLog("LoadTempN2RecipeParams Error.", TYPE.SYSTEM, MSG_TYPE.WARNING);
                return null;
            }
        }

        public RETURN_CODE SaveMeasureRecipeParams()
        {
            try
            {
                _iniMeasureFile.WriteValue("RECIPE", "SORT_TYPE", (int)_measureRecipe.SortType);
                _iniMeasureFile.WriteValue("RECIPE", "CAL_CYCLE", (int)_measureRecipe.CalCycle);
                _iniMeasureFile.WriteValue("RECIPE", "ZERO_CYCLE", (int)_measureRecipe.ZeroCycle);
                _iniMeasureFile.WriteValue("RECIPE", "WBS1_SEQ_NO", _measureRecipe.Wbs1SeqNo);
                _iniMeasureFile.WriteValue("RECIPE", "WBS1_WAIT_TYPE", (int)_measureRecipe.Wbs1WaitType);
                _iniMeasureFile.WriteValue("RECIPE", "WBS1_AUTO_TYPE", Convert.ToInt32(_measureRecipe.Wbs1AutoType));
                _iniMeasureFile.WriteValue("RECIPE", "WBS1_TEMP_MIN", _measureRecipe.Wbs1TempMin);
                _iniMeasureFile.WriteValue("RECIPE", "WBS1_TEMP_MAX", _measureRecipe.Wbs1TempMax);
                _iniMeasureFile.WriteValue("RECIPE", "WBS1_TEMP", _measureRecipe.Wbs1Temp);
                _iniMeasureFile.WriteValue("RECIPE", "WBS1_MAX_TIME", _measureRecipe.Wbs1MaxTime);
                _iniMeasureFile.WriteValue("RECIPE", "WBS1_PROC_TIME", _measureRecipe.Wbs1ProcTime);
                _iniMeasureFile.WriteValue("RECIPE", "WBS1_AUTO_TEMP_1", _measureRecipe.Wbs1AutoTemp[0]);
                _iniMeasureFile.WriteValue("RECIPE", "WBS1_AUTO_TEMP_2", _measureRecipe.Wbs1AutoTemp[1]);
                _iniMeasureFile.WriteValue("RECIPE", "WBS1_AUTO_TEMP_3", _measureRecipe.Wbs1AutoTemp[2]);
                _iniMeasureFile.WriteValue("RECIPE", "WBS1_AUTO_TIME_1", _measureRecipe.Wbs1AutoTime[0]);
                _iniMeasureFile.WriteValue("RECIPE", "WBS1_AUTO_TIME_2", _measureRecipe.Wbs1AutoTime[1]);
                _iniMeasureFile.WriteValue("RECIPE", "WBS1_AUTO_TIME_3", _measureRecipe.Wbs1AutoTime[2]);
                _iniMeasureFile.WriteValue("RECIPE", "WBS1_AUTO_TIME_4", _measureRecipe.Wbs1AutoTime[3]);
                _iniMeasureFile.WriteValue("RECIPE", "WBS1_USE_VACUUM", Convert.ToInt32(_measureRecipe.Wbs1UseVacuum));
                _iniMeasureFile.WriteValue("RECIPE", "WBS2_SEQ_NO", _measureRecipe.Wbs2SeqNo);
                _iniMeasureFile.WriteValue("RECIPE", "WBS2_PROC_TIME", _measureRecipe.Wbs2ProcTime);
                _iniMeasureFile.WriteValue("RECIPE", "WBS2_USE_VACUUM", Convert.ToInt32(_measureRecipe.Wbs2UseVacuum));
                _iniMeasureFile.WriteValue("RECIPE", "GET_LC_TYPE", _measureRecipe.GetLCType);
                _iniMeasureFile.WriteValue("RECIPE", "LC_STABLE_TIME", _measureRecipe.LCStableTime);
                _iniMeasureFile.WriteValue("RECIPE", "LC_TIME_OUT", _measureRecipe.LCTimeOut);
                _iniMeasureFile.WriteValue("RECIPE", "LC_REPEAT", _measureRecipe.LCRepeat);
                _iniMeasureFile.WriteValue("RECIPE", "MLC_USE_CENTER", Convert.ToInt32(_measureRecipe.MlcUseCenter));

                _iniCheckFile.WriteValue("RECIPE", "SORT_TYPE", (int)_CheckWaferRecipe.SortType);
                _iniCheckFile.WriteValue("RECIPE", "CAL_CYCLE", (int)_CheckWaferRecipe.CalCycle);
                _iniCheckFile.WriteValue("RECIPE", "ZERO_CYCLE", (int)_CheckWaferRecipe.ZeroCycle);
                _iniCheckFile.WriteValue("RECIPE", "WBS1_SEQ_NO", _CheckWaferRecipe.Wbs1SeqNo);
                _iniCheckFile.WriteValue("RECIPE", "WBS1_WAIT_TYPE", (int)_CheckWaferRecipe.Wbs1WaitType);
                _iniCheckFile.WriteValue("RECIPE", "WBS1_AUTO_TYPE", Convert.ToInt32(_CheckWaferRecipe.Wbs1AutoType));
                _iniCheckFile.WriteValue("RECIPE", "WBS1_TEMP_MIN", _CheckWaferRecipe.Wbs1TempMin);
                _iniCheckFile.WriteValue("RECIPE", "WBS1_TEMP_MAX", _CheckWaferRecipe.Wbs1TempMax);
                _iniCheckFile.WriteValue("RECIPE", "WBS1_TEMP", _CheckWaferRecipe.Wbs1Temp);
                _iniCheckFile.WriteValue("RECIPE", "WBS1_MAX_TIME", _CheckWaferRecipe.Wbs1MaxTime);
                _iniCheckFile.WriteValue("RECIPE", "WBS1_PROC_TIME", _CheckWaferRecipe.Wbs1ProcTime);
                _iniCheckFile.WriteValue("RECIPE", "WBS1_AUTO_TEMP_1", _CheckWaferRecipe.Wbs1AutoTemp[0]);
                _iniCheckFile.WriteValue("RECIPE", "WBS1_AUTO_TEMP_2", _CheckWaferRecipe.Wbs1AutoTemp[1]);
                _iniCheckFile.WriteValue("RECIPE", "WBS1_AUTO_TEMP_3", _CheckWaferRecipe.Wbs1AutoTemp[2]);
                _iniCheckFile.WriteValue("RECIPE", "WBS1_AUTO_TIME_1", _CheckWaferRecipe.Wbs1AutoTime[0]);
                _iniCheckFile.WriteValue("RECIPE", "WBS1_AUTO_TIME_2", _CheckWaferRecipe.Wbs1AutoTime[1]);
                _iniCheckFile.WriteValue("RECIPE", "WBS1_AUTO_TIME_3", _CheckWaferRecipe.Wbs1AutoTime[2]);
                _iniCheckFile.WriteValue("RECIPE", "WBS1_AUTO_TIME_4", _CheckWaferRecipe.Wbs1AutoTime[3]);
                _iniCheckFile.WriteValue("RECIPE", "WBS1_USE_VACUUM", Convert.ToInt32(_CheckWaferRecipe.Wbs1UseVacuum));
                _iniCheckFile.WriteValue("RECIPE", "WBS2_SEQ_NO", _CheckWaferRecipe.Wbs2SeqNo);
                _iniCheckFile.WriteValue("RECIPE", "WBS2_PROC_TIME", _CheckWaferRecipe.Wbs2ProcTime);
                _iniCheckFile.WriteValue("RECIPE", "WBS2_USE_VACUUM", Convert.ToInt32(_CheckWaferRecipe.Wbs2UseVacuum));
                _iniCheckFile.WriteValue("RECIPE", "GET_LC_TYPE", _CheckWaferRecipe.GetLCType);
                _iniCheckFile.WriteValue("RECIPE", "LC_STABLE_TIME", _CheckWaferRecipe.LCStableTime);
                _iniCheckFile.WriteValue("RECIPE", "LC_TIME_OUT", _CheckWaferRecipe.LCTimeOut);
                _iniCheckFile.WriteValue("RECIPE", "LC_REPEAT", _CheckWaferRecipe.LCRepeat);
                _iniCheckFile.WriteValue("RECIPE", "MLC_USE_CENTER", Convert.ToInt32(_CheckWaferRecipe.MlcUseCenter));

                return _TRUE;
            }
            catch
            {
                WriteLog("SaveMeasurementRecipeParams Error.", TYPE.SYSTEM, MSG_TYPE.WARNING);
                return _FALSE;
            }
        }

        public RETURN_CODE SaveN2RecipeParams()
        {
            try
            {
                _iniN2File.WriteValue("RECIPE", "N2_FRONT_USE_CLOSE", Convert.ToInt32(_n2Recipe.N2FrontUseClose));
                _iniN2File.WriteValue("RECIPE", "N2_REAR_USE_CLOSE", Convert.ToInt32(_n2Recipe.N2RearUseClose));
                _iniN2File.WriteValue("RECIPE", "N2_FRONT_USE_OPEN", Convert.ToInt32(_n2Recipe.N2FrontUseOpen));
                _iniN2File.WriteValue("RECIPE", "N2_REAR_USE_OPEN", Convert.ToInt32(_n2Recipe.N2RearUseOpen));
                _iniN2File.WriteValue("RECIPE", "N2_FRONT_CLOSE_SML", _n2Recipe.N2FrontCloseSml);
                _iniN2File.WriteValue("RECIPE", "N2_REAR_CLOSE_SML", _n2Recipe.N2RearCloseSml);
                _iniN2File.WriteValue("RECIPE", "N2_FRONT_OPEN_SML", _n2Recipe.N2FrontOpenSml);
                _iniN2File.WriteValue("RECIPE", "N2_REAR_OPEN_SML", _n2Recipe.N2RearOpenSml);

                return _TRUE;
            }
            catch
            {
                WriteLog("SaveN2RecipeParams Error.", TYPE.SYSTEM, MSG_TYPE.WARNING);
                return _FALSE;
            }
        }

        public void SaveDataFile(string strTime, MeasureRecipe measureRecipe)
        {
            try
            {
                var strYear = strTime.Substring(0, 4);
                var strMonth = strTime.Substring(5, 2);
                var strDay = strTime.Substring(8, 2);
                var strFileTime = strTime.Substring(11).Replace(":", "");

                var strFileDir = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_DATA_FOLDER + strYear + "\\" + strMonth + "\\" + strDay;
                var sfile = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_DATA_FOLDER + strYear + "\\" + strMonth + "\\" + strDay + "\\" + measureRecipe.RecipeName + "_" + strFileTime + ".csv";

                if (!Directory.Exists(strFileDir))
                    Directory.CreateDirectory(strFileDir);

                if (File.Exists(sfile))
                    File.Delete(sfile);

                _iniDataFile = new IniFile(sfile);

                //for (int i = 0; i < _procMain.FormJobs.mGrdData.Rows.Count; i++)
                //{
                //    _iniDataFile.WriteValue("MEASUREMENT_DATA", "WAFER POS X" + i.ToString(), _procMain.FormJobs.mGrdData.Rows[i].Cells[1].Value.ToString());
                //    _iniDataFile.WriteValue("MEASUREMENT_DATA", "WAFER POS Y" + i.ToString(), _procMain.FormJobs.mGrdData.Rows[i].Cells[2].Value.ToString());
                //    _iniDataFile.WriteValue("MEASUREMENT_DATA", "VALUE" + i.ToString(), _procMain.FormJobs.mGrdData.Rows[i].Cells[3].Value.ToString());
                //}

                //_iniDataFile.WriteValue("MEASUREMENT_RESULT", "MAX", _procMain.FormJobs.txtMax.Text);
                //_iniDataFile.WriteValue("MEASUREMENT_RESULT", "MIN", _procMain.FormJobs.txtMin.Text);
                //_iniDataFile.WriteValue("MEASUREMENT_RESULT", "RANGE", _procMain.FormJobs.txtRange.Text);
                //_iniDataFile.WriteValue("MEASUREMENT_RESULT", "AVG", _procMain.FormJobs.txtAvg.Text);
                //_iniDataFile.WriteValue("MEASUREMENT_RESULT", "STD", _procMain.FormJobs.txtStd.Text);
            }
            catch
            {
            }
        }

        public RETURN_CODE ApplyMeasureRecipeParams(MeasureRecipe measureRecipe)
        {
            if (measureRecipe != null)
                _measureRecipe.Copy(measureRecipe);

            // Update to forms
            return UpdateMeasureRecipeToAllForms(measureRecipe.RecipeName);
        }

        public RETURN_CODE ApplyCheckWaferRecipeParams(MeasureRecipe measureRecipe)
        {
            if (measureRecipe != null)
                _CheckWaferRecipe.Copy(measureRecipe);

            // Update to forms
            return UpdateCheckWaferRecipeToAllForms();
        }

        public RETURN_CODE ApplyN2RecipeParams(N2Recipe n2Recipe)
        {
            if (n2Recipe != null)
                _n2Recipe.Copy(n2Recipe);

            // Update to forms
            return UpdateN2RecipeToAllForms(n2Recipe.RecipeName);
        }

        public MeasureRecipe GetMeasureRecipeModel()
        {
            return _measureRecipe;
        }

        public MeasureRecipe GetCheckWaferRecipeModel()
        {
            return _CheckWaferRecipe;
        }

        public N2Recipe GetN2RecipeModel()
        {
            return _n2Recipe;
        }

        public MeasureRecipe GetMeasureRecipeModel(string strMeasureRecipeName)
        {
            if (MeasureRecipeNameCheck(strMeasureRecipeName) == _FALSE)
                return null;

            SetMeasureIni(strMeasureRecipeName);

            return LoadTempMeasureRecipeParams(strMeasureRecipeName);
        }

        public N2Recipe GetN2RecipeModel(string strN2RecipeName)
        {
            if (N2RecipeNameCheck(strN2RecipeName) == _FALSE)
                return null;

            SetN2Ini(strN2RecipeName);

            return LoadTempN2RecipeParams(strN2RecipeName);
        }

        public void SetCurMeasureRecipeName(string strMeasureRecipeName)
        {
            _measureRecipe.RecipeName = strMeasureRecipeName;
        }

        public void SetCurN2RecipeName(string strN2RecipeName)
        {
            _n2Recipe.RecipeName = strN2RecipeName;
        }

        public RETURN_CODE ChangeMeasureReceipe(string strMeasureRecipeName)
        {
            try
            {
                SetCurMeasureRecipeName(strMeasureRecipeName);

                InitializeMeasureIni();

                if (!LoadMeasureRecipeParams())
                    return _FALSE;

                // Update to forms
                return UpdateMeasureRecipeToAllForms(strMeasureRecipeName);
            }
            catch
            {
                return _FALSE;
            }
        }

        public RETURN_CODE CheckWaferReceipe()
        {
            try
            {
                InitializeCheckWaferRecipeIni();

                if (!LoadCheckWaferRecipeParams())
                    return _FALSE;

                // Update to forms
                return UpdateCheckWaferRecipeToAllForms();
            }
            catch
            {
                return _FALSE;
            }
        }

        public RETURN_CODE ChangeN2Receipe(string strN2RecipeName)
        {
            try
            {
                SetCurN2RecipeName(strN2RecipeName);

                InitializeN2Ini();

                if (!LoadN2RecipeParams())
                    return _FALSE;

                // Update to forms
                return UpdateN2RecipeToAllForms(strN2RecipeName);
            }
            catch
            {
                return _FALSE;
            }
        }

        public RETURN_CODE MeasureRecipeCheck(string strMeasureRecipeName)
        {
            try
            {
                SetCurMeasureRecipeName(strMeasureRecipeName);

                if (!MeasureRecipeIniCheck())
                    return _FALSE;

                return _TRUE;
            }
            catch
            {
                return _FALSE;
            }
        }

        public RETURN_CODE N2RecipeCheck(string strN2RecipeName)
        {
            try
            {
                SetCurN2RecipeName(strN2RecipeName);

                if (!N2RecipeIniCheck())
                    return _FALSE;

                return _TRUE;
            }
            catch
            {
                return _FALSE;
            }
        }

        public RETURN_CODE MeasureRecipeNameCheck(string strMeasureRecipeName)
        {
            try
            {
                if (!MeasureRecipeIniCheck(strMeasureRecipeName))
                    return _FALSE;

                return _TRUE;
            }
            catch
            {
                return _FALSE;
            }
        }

        public RETURN_CODE N2RecipeNameCheck(string strN2RecipeName)
        {
            try
            {
                if (!N2RecipeIniCheck(strN2RecipeName))
                    return _FALSE;

                return _TRUE;
            }
            catch
            {
                return _FALSE;
            }
        }

        public void UpdateMeasureRecipeForms(string strMeasureRecipeName)
        {
            _procMain.FormRecipe.InitMeasureListView(strMeasureRecipeName);

            UpdateMeasureRecipeToAllForms(strMeasureRecipeName);
        }

        public void UpdateN2RecipeForms(string strN2RecipeName)
        {
            _procMain.FormRecipe.InitN2ListView(strN2RecipeName);

            UpdateN2RecipeToAllForms(strN2RecipeName);
        }

        private RETURN_CODE UpdateMeasureRecipeToAllForms(string strMeasureRecipeName)
        {
            if (!_procMain.FormRecipe.UpdateDisplayMeasureReceipeParamsToUI(strMeasureRecipeName))
                return _FALSE;

            if (!_procMain.FormJobs._frmJobsMain.UpdateDisplayMeasureReceipeParamsToUI())
                return _FALSE;

            return _TRUE;
        }

        private RETURN_CODE UpdateCheckWaferRecipeToAllForms()
        {
            var popupMsg = new Forms.POPUP_MESSAGE_BOX();
            var strMsg = string.Empty;
            if (_procMain.ProcDevice.LoadPortLeft.IsLoaded || _procMain.ProcDevice.LoadPortRight.IsLoaded)
            {
                strMsg = "Loadports is opening. Please re-load loadport to update wafer map...";
                popupMsg.SetWorkText(strMsg, false, true);
                return _FALSE;
            }

            _procMain.FormRecipe.UpdateDisplayCheckWaferReceipeParamsToUI();

            return _TRUE;
        }

        private RETURN_CODE UpdateN2RecipeToAllForms(string strN2RecipeName)
        {
            if (!_procMain.FormRecipe.UpdateDisplayN2ReceipeParamsToUI(strN2RecipeName))
                return _FALSE;

            if (!_procMain.FormJobs._frmJobsMain.UpdateDisplayN2ReceipeParamsToUI())
                return _FALSE;

            return _TRUE;
        }

        #region <Recipe List manage>

        public List<string> GetMeasureRecipeNames()
        {
            var recipeNames = new List<string>();
            try
            {
                var strCurDir = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_MEASURE_RECIPE_FOLDER + DEF_MACHINE._FILE_NORMALRECIPE_FOLDER;
                //create recipe path info.
                var recipeDirInfo = new DirectoryInfo(strCurDir);
                //check dir.
                if (!recipeDirInfo.Exists)
                    //Create dir.
                    recipeDirInfo.Create();

                DirectoryInfo di = new DirectoryInfo(strCurDir);
                foreach (FileInfo file in di.GetFiles())
                {
                    string strFileName = Path.GetFileNameWithoutExtension(file.Name);
                    if (strFileName == "DEFAULT") continue;
                    //Get Name
                    recipeNames.Add(strFileName);
                }
                return recipeNames;
            }
            catch
            {
                return null;
            }
        }

        public List<string> GetN2RecipeNames()
        {
            var recipeNames = new List<string>();
            try
            {
                var strCurDir = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_N2_RECIPE_FOLDER;
                //create recipe path info.
                var recipeDirInfo = new DirectoryInfo(strCurDir);
                //check dir.
                if (!recipeDirInfo.Exists)
                    //Create dir.
                    recipeDirInfo.Create();

                DirectoryInfo di = new DirectoryInfo(strCurDir);
                foreach (FileInfo file in di.GetFiles())
                {
                    string strFileName = Path.GetFileNameWithoutExtension(file.Name);
                    if (strFileName == "DEFAULT") continue;
                    //Get Name
                    recipeNames.Add(strFileName);
                }
                return recipeNames;
            }
            catch
            {
                return null;
            }
        }

        public RETURN_CODE CheckMeasureRecipeExist(string strMeasureRecipeName)
        {
            var retCode = _TRUE;

            var strCurDir = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_MEASURE_RECIPE_FOLDER + DEF_MACHINE._FILE_NORMALRECIPE_FOLDER;
            if (!Directory.Exists(strCurDir))
            {
                Directory.CreateDirectory(strCurDir);
                retCode = SOURCE_PATH_NOT_EXIST;
                WriteLog(RETURN_MSG.MSG_KOR[(int)retCode], TYPE.SYSTEM, MSG_TYPE.ERROR);
            }

            SetCurMeasureRecipeName(strMeasureRecipeName);

            InitializeMeasureIni();

            return SaveMeasureRecipeParams();
        }

        public RETURN_CODE CheckN2RecipeExist(string strN2RecipeName)
        {
            var retCode = _TRUE;

            var strCurDir = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_N2_RECIPE_FOLDER;
            if (!Directory.Exists(strCurDir))
            {
                Directory.CreateDirectory(strCurDir);
                retCode = SOURCE_PATH_NOT_EXIST;
                WriteLog(RETURN_MSG.MSG_KOR[(int)retCode], TYPE.SYSTEM, MSG_TYPE.ERROR);
            }

            SetCurN2RecipeName(strN2RecipeName);

            InitializeN2Ini();

            return SaveN2RecipeParams();
        }

        public RETURN_CODE UpdateMeasureRecipeName(string newMeasureRecipeName)
        {
            try
            {
                var retCode = _TRUE;

                var strOldDir = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_MEASURE_RECIPE_FOLDER + DEF_MACHINE._FILE_NORMALRECIPE_FOLDER + _measureRecipe.RecipeName;
                var strNewDir = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_MEASURE_RECIPE_FOLDER + DEF_MACHINE._FILE_NORMALRECIPE_FOLDER + newMeasureRecipeName;
                if (Directory.Exists(strOldDir) == true)
                {
                    var fsrw = new FileStream(strOldDir, FileMode.Open, FileAccess.ReadWrite);
                    Directory.Move(strOldDir, strNewDir);
                    _measureRecipe.RecipeName = strNewDir;
                }
                else
                {
                    retCode = SOURCE_PATH_NOT_EXIST;
                    WriteLog(RETURN_MSG.MSG_KOR[(int)retCode], TYPE.SYSTEM, MSG_TYPE.ERROR);
                }
                return retCode;
            }
            catch
            {
                return _FALSE;
            }
        }

        public RETURN_CODE UpdateN2RecipeName(string newN2RecipeName)
        {
            try
            {
                var retCode = _TRUE;

                var strOldDir = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_N2_RECIPE_FOLDER + _n2Recipe.RecipeName;
                var strNewDir = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_N2_RECIPE_FOLDER + newN2RecipeName;
                if (Directory.Exists(strOldDir) == true)
                {
                    var fsrw = new FileStream(strOldDir, FileMode.Open, FileAccess.ReadWrite);
                    Directory.Move(strOldDir, strNewDir);
                    _n2Recipe.RecipeName = strNewDir;
                }
                else
                {
                    retCode = SOURCE_PATH_NOT_EXIST;
                    WriteLog(RETURN_MSG.MSG_KOR[(int)retCode], TYPE.SYSTEM, MSG_TYPE.ERROR);
                }
                return retCode;
            }
            catch
            {
                return _FALSE;
            }
        }

        public RETURN_CODE DeleteMeasureRecipe(string newMeasureRecipeName)
        {
            try
            {
                var strCurDir = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_MEASURE_RECIPE_FOLDER + DEF_MACHINE._FILE_NORMALRECIPE_FOLDER;

                if (Directory.Exists(strCurDir))
                    File.Delete(strCurDir + newMeasureRecipeName + ".ini");
                else
                {
                    var retCode = SOURCE_PATH_NOT_EXIST;
                    WriteLog(RETURN_MSG.MSG_KOR[(int)retCode], TYPE.SYSTEM, MSG_TYPE.ERROR);
                    return retCode;
                }
                return _TRUE;
            }
            catch
            {
                return _FALSE;
            }
        }

        public RETURN_CODE DeleteN2Recipe(string newN2RecipeName)
        {
            try
            {
                var strCurDir = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_RECIPE_FOLDER + DEF_MACHINE._FILE_N2_RECIPE_FOLDER;

                if (Directory.Exists(strCurDir))
                    File.Delete(strCurDir + newN2RecipeName + ".ini");
                else
                {
                    var retCode = SOURCE_PATH_NOT_EXIST;
                    WriteLog(RETURN_MSG.MSG_KOR[(int)retCode], TYPE.SYSTEM, MSG_TYPE.ERROR);
                    return retCode;
                }
                return _TRUE;
            }
            catch
            {
                return _FALSE;
            }
        }
        #endregion </Recipe List manage>
    }
}