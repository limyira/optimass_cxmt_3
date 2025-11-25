using System;
using System.Windows.Forms;

namespace uMass_ST.Forms
{
    public partial class FORM_RECIPE_OTHER : Form
    {
        #region <Properties>
        #endregion </Properties>

        public FORM_RECIPE_OTHER()
        {
            InitializeComponent();

            InitUI();
        }

        private void InitUI()
        {
            numWbs1TempMin.Minimum = 0;
            numWbs1TempMin.Maximum = 100;
            numWbs1TempMax.Minimum = 0;
            numWbs1TempMax.Maximum = 100;

            numWbs1MaxDelayTime.Minimum = 0;
            numWbs1MaxDelayTime.Maximum = 1000;
            numWbs1MaxDelayTime.DecimalPlaces = 1;
            numWbs1MaxDelayTime.Increment = 0.1m;

            numWbs1ProcessTime.Minimum = 0;
            numWbs1ProcessTime.Maximum = 1000;
            numWbs1ProcessTime.DecimalPlaces = 1;
            numWbs1ProcessTime.Increment = 0.1m;
        }

        public void EnableUI(bool IsEnable)
        {
            numWbs1MaxDelayTime.Enabled = IsEnable;
            numWbs1ProcessTime.Enabled = !IsEnable;
        }

        public void EnableUITemp(bool IsEnable)
        {
            numWbs1TempMin.Enabled = IsEnable;
            numWbs1TempMax.Enabled = IsEnable;
        }

        public void GetTemp(ref int nTempMin, ref int nTempMax)
        {
            nTempMin = Convert.ToInt32(numWbs1TempMin.Value);
            nTempMax = Convert.ToInt32(numWbs1TempMax.Value);
        }

        public double GetMaxTime()
        {
            return Convert.ToDouble(numWbs1MaxDelayTime.Value);
        }

        public double GetProcessTime()
        {
            return Convert.ToDouble(numWbs1ProcessTime.Value);
        }

        public void SetTemp(decimal dTempMin, decimal dTempMax)
        {
            numWbs1TempMin.Value = dTempMin;
            numWbs1TempMax.Value = dTempMax;
        }

        public void SetMaxTime(decimal dTime)
        {
            numWbs1MaxDelayTime.Value = dTime;
        }

        public void SetProcessTime(decimal dTime)
        {
            numWbs1ProcessTime.Value = dTime;
        }
    }
}
