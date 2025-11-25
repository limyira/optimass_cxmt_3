using System;
using uMass_ST.Definitions;
using uMass_ST.Libraries;
using System.Collections.Generic;

namespace uMass_ST.Processes
{
    public class MeasureRecipe
    {
        #region <Defines>
        #endregion </Defines>

        #region <Properties>
        internal string RecipeName;
        internal WAFER_SORT_TYPE SortType;
        internal CALIBRATION_CYCLE CalCycle;
        internal ZERO_SET_CYCLE ZeroCycle;
        internal int Wbs1SeqNo;
        internal WAIT_TYPE Wbs1WaitType;
        internal bool Wbs1AutoType;
        internal int Wbs1TempMin;
        internal int Wbs1TempMax;
        internal int Wbs1Temp;
        internal double Wbs1MaxTime;
        internal double Wbs1ProcTime;
        internal int[] Wbs1AutoTemp = new int[3];
        internal double[] Wbs1AutoTime = new double[4];
        internal bool Wbs1UseVacuum;
        internal int Wbs2SeqNo;
        internal double Wbs2ProcTime;
        internal bool Wbs2UseVacuum;
        internal int GetLCType;
        internal double LCStableTime;
        internal int LCTimeOut;
        internal int LCRepeat;
        internal bool MlcUseCenter;
        #endregion </Properties>

        internal MeasureRecipe()
        {
            // set default name recipe
            RecipeName      = DEF_MACHINE._FILE_DEFAULT_RECIPE;
            SortType        = WAFER_SORT_TYPE.DOWN_UP;
            CalCycle        = CALIBRATION_CYCLE.NONE;
            ZeroCycle       = ZERO_SET_CYCLE.NONE;
            LCTimeOut       = 0;
            Wbs1SeqNo       = 0;
            Wbs1WaitType    = WAIT_TYPE.TEMPERATURE;
            Wbs1AutoType    = true;
            Wbs1TempMin     = 0;
            Wbs1TempMax     = 0;
            Wbs1Temp        = 0;
            Wbs1MaxTime     = 0.0;
            Wbs1ProcTime    = 0.0;
            Wbs1AutoTemp[0] = 0;
            Wbs1AutoTemp[1] = 0;
            Wbs1AutoTemp[2] = 0;
            Wbs1AutoTime[0] = 0.0;
            Wbs1AutoTime[1] = 0.0;
            Wbs1AutoTime[2] = 0.0;
            Wbs1AutoTime[3] = 0.0;
            Wbs1UseVacuum   = false;
            Wbs2SeqNo       = 0;
            Wbs2ProcTime    = 0.0;
            Wbs2UseVacuum   = false;
            GetLCType       = 0;
            LCStableTime    = 0.0;
            LCTimeOut       = 0;
            LCRepeat        = 1;
            MlcUseCenter    = false;
        }

        internal void Copy(MeasureRecipe srcModel)
        {
            try
            {
                this.RecipeName         = srcModel.RecipeName;
                this.SortType           = srcModel.SortType;
                this.CalCycle           = srcModel.CalCycle;
                this.ZeroCycle          = srcModel.ZeroCycle;
                this.LCTimeOut          = srcModel.LCTimeOut;
                this.Wbs1SeqNo          = srcModel.Wbs1SeqNo;
                this.Wbs1WaitType       = srcModel.Wbs1WaitType;
                this.Wbs1AutoType       = srcModel.Wbs1AutoType;
                this.Wbs1TempMin        = srcModel.Wbs1TempMin;
                this.Wbs1TempMax        = srcModel.Wbs1TempMax;
                this.Wbs1Temp           = srcModel.Wbs1Temp;
                this.Wbs1MaxTime        = srcModel.Wbs1MaxTime;
                this.Wbs1ProcTime       = srcModel.Wbs1ProcTime;
                this.Wbs1AutoTemp       = srcModel.Wbs1AutoTemp;
                this.Wbs1AutoTime       = srcModel.Wbs1AutoTime;
                this.Wbs1UseVacuum      = srcModel.Wbs1UseVacuum;
                this.Wbs2SeqNo          = srcModel.Wbs2SeqNo;
                this.Wbs2ProcTime       = srcModel.Wbs2ProcTime;
                this.Wbs2UseVacuum      = srcModel.Wbs2UseVacuum;
                this.GetLCType          = srcModel.GetLCType;
                this.LCStableTime       = srcModel.LCStableTime;
                this.LCTimeOut          = srcModel.LCTimeOut;
                this.LCRepeat           = srcModel.LCRepeat;
                this.MlcUseCenter       = srcModel.MlcUseCenter;
            }
            catch
            {
            }
        }
    }

    public class N2Recipe
    {
        #region <Defines>
        #endregion </Defines>

        #region <Properties>
        internal string RecipeName;
        internal bool N2FrontUseClose;
        internal bool N2RearUseClose;
        internal bool N2FrontUseOpen;
        internal bool N2RearUseOpen;
        internal int N2FrontCloseSml;
        internal int N2RearCloseSml;
        internal int N2FrontOpenSml;
        internal int N2RearOpenSml;
        #endregion </Properties>

        internal N2Recipe()
        {
            // set default name recipe
            RecipeName = DEF_MACHINE._FILE_DEFAULT_RECIPE;
            N2FrontUseClose = false;
            N2RearUseClose = false;
            N2FrontUseOpen = false;
            N2RearUseOpen = false;
            N2FrontCloseSml = 0;
            N2RearCloseSml = 0;
            N2FrontOpenSml = 0;
            N2RearOpenSml = 0;
        }

        internal void Copy(N2Recipe srcModel)
        {
            try
            {
                this.RecipeName = srcModel.RecipeName;
                this.N2FrontUseClose = srcModel.N2FrontUseClose;
                this.N2RearUseClose = srcModel.N2RearUseClose;
                this.N2FrontUseOpen = srcModel.N2FrontUseOpen;
                this.N2RearUseOpen = srcModel.N2RearUseOpen;
                this.N2FrontCloseSml = srcModel.N2FrontCloseSml;
                this.N2RearCloseSml = srcModel.N2RearCloseSml;
                this.N2FrontOpenSml = srcModel.N2FrontOpenSml;
                this.N2RearOpenSml = srcModel.N2RearOpenSml;
            }
            catch
            {
            }
        }
    }
}
