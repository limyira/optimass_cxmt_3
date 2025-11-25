using System;
using System.Windows.Forms;

namespace uMass_ST.Forms
{
    public partial class FORM_RECIPE_AUTO : Form
    {
        #region <Properties>
        #endregion </Properties>

        public FORM_RECIPE_AUTO()
        {
            InitializeComponent();

            InitUI();
        }

        private void InitUI()
        {
            numWbs1Temp.Minimum = 0;
            numWbs1Temp.Maximum = 100;
            numWbs1AutoTemp1.Minimum = 0;
            numWbs1AutoTemp1.Maximum = 100;
            numWbs1AutoTemp2.Minimum = 0;
            numWbs1AutoTemp2.Maximum = 100;
            numWbs1AutoTemp3.Minimum = 0;
            numWbs1AutoTemp3.Maximum = 100;

            numWbs1AutoTime1.Minimum = 0;
            numWbs1AutoTime1.Maximum = 1000;
            numWbs1AutoTime1.DecimalPlaces = 1;
            numWbs1AutoTime1.Increment = 0.1m;
            numWbs1AutoTime2.Minimum = 0;
            numWbs1AutoTime2.Maximum = 1000;
            numWbs1AutoTime2.DecimalPlaces = 1;
            numWbs1AutoTime2.Increment = 0.1m;
            numWbs1AutoTime3.Minimum = 0;
            numWbs1AutoTime3.Maximum = 1000;
            numWbs1AutoTime3.DecimalPlaces = 1;
            numWbs1AutoTime3.Increment = 0.1m;
            numWbs1AutoTime4.Minimum = 0;
            numWbs1AutoTime4.Maximum = 1000;
            numWbs1AutoTime4.DecimalPlaces = 1;
            numWbs1AutoTime4.Increment = 0.1m;
        }

        public void EnableUITemp(bool IsEnable)
        {
            numWbs1Temp.Enabled = IsEnable;
        }

        public void GetAutoTemp(ref int nAutoTemp, ref int nAutoTemp1, ref int nAutoTemp2, ref int nAutoTemp3)
        {
            nAutoTemp = Convert.ToInt32(numWbs1Temp.Value);
            nAutoTemp1 = Convert.ToInt32(numWbs1AutoTemp1.Value);
            nAutoTemp2 = Convert.ToInt32(numWbs1AutoTemp2.Value);
            nAutoTemp3 = Convert.ToInt32(numWbs1AutoTemp3.Value);
        }

        public void GetAutoTime(ref double fAutoTime1, ref double fAutoTime2, ref double fAutoTime3, ref double fAutoTime4)
        {
            fAutoTime1 = Convert.ToDouble(numWbs1AutoTime1.Value);
            fAutoTime2 = Convert.ToDouble(numWbs1AutoTime2.Value);
            fAutoTime3 = Convert.ToDouble(numWbs1AutoTime3.Value);
            fAutoTime4 = Convert.ToDouble(numWbs1AutoTime4.Value);
        }

        public void SetAutoTemp(decimal dTemp, decimal dTemp1, decimal dTemp2, decimal dTemp3)
        {
            numWbs1Temp.Value = dTemp;
            numWbs1AutoTemp1.Value = dTemp1;
            numWbs1AutoTemp2.Value = dTemp2;
            numWbs1AutoTemp3.Value = dTemp3;
        }

        public void SetAutoTime(decimal dTime1, decimal dTime2, decimal dTime3, decimal dTime4)
        {
            numWbs1AutoTime1.Value = dTime1;
            numWbs1AutoTime2.Value = dTime2;
            numWbs1AutoTime3.Value = dTime3;
            numWbs1AutoTime4.Value = dTime4;
        }
    }
}
