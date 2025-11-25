using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Telerik.WinControls.UI;

using uMass_ST.Processes;

using Arction.LightningChartUltimate;
using Arction.LightningChartUltimate.Axes;
using Arction.LightningChartUltimate.SeriesXY;
using Arction.LightningChartUltimate.EventMarkers;
using Arction.LightningChartUltimate.Views.ViewXY;

namespace uMass_ST.Libraries
{
    public partial class RealChart : UserControl
    {
        private LightningChartUltimate m_chart;
        
        int nGraphCnt = 5;
        
        public const string LicenseKeys = "CETEK CO., LTD/Developer/LightningChartUltimate/T2VDJREKFPHMA922EN2S4TGJYV2KDRZXWUTV";

        public RealChart()
        {
            InitializeComponent();

            m_chart = null;

            CreateChart();
        }
        
        public void SetName(string name)
        {
            if (m_chart == null)
                return;

            m_chart.Title.Text = name;
        }

        public void SetRangeX(DateTime min, DateTime max)
        {
            if (m_chart == null)
                return;
            
            m_chart.ViewXY.XAxes[0].SetRange(m_chart.ViewXY.XAxes[0].DateTimeToAxisValue(min), m_chart.ViewXY.XAxes[0].DateTimeToAxisValue(max));
        }

        public void SetRangeY(MachineConfigModel configMachine, RadGridView Data, int[] CheckData, bool Type)
        {
            if (m_chart == null)
                return;

            m_chart.ViewXY.FreeformPointLineSeries.Clear();

            double[] dMass = new double[Data.Rows.Count];
            double[] dLoadcell = new double[Data.Rows.Count];
            double[] dPressure = new double[Data.Rows.Count];
            double[] dTemperature = new double[Data.Rows.Count];
            double[] dHumidity = new double[Data.Rows.Count];

            int nStart;

            if (Type)
                nStart = 7;
            else
                nStart = 3;

            for (int i = 0; i < Data.Rows.Count; i++)
            {
                dMass[i] = Convert.ToDouble(Data.Rows[i].Cells[nStart].Value);
                dLoadcell[i] = Convert.ToDouble(Data.Rows[i].Cells[nStart + 1].Value);
                dPressure[i] = Convert.ToDouble(Data.Rows[i].Cells[nStart + 4].Value);
                dTemperature[i] = Convert.ToDouble(Data.Rows[i].Cells[nStart + 5].Value);
                dHumidity[i] = Convert.ToDouble(Data.Rows[i].Cells[nStart + 6].Value);
            }

            double fMassMin = dMass.Min() - Convert.ToDouble(configMachine.DataViewSpaceMass);
            double fMassMax = dMass.Max() + Convert.ToDouble(configMachine.DataViewSpaceMass);
            double fLoadcellMin = dLoadcell.Min() - Convert.ToDouble(configMachine.DataViewSpaceMass);
            double fLoadcellMax = dLoadcell.Max() + Convert.ToDouble(configMachine.DataViewSpaceMass);
            double fPressureMin = dPressure.Min() - Convert.ToDouble(configMachine.DataViewSpacePressure);
            double fPressureMax = dPressure.Max() + Convert.ToDouble(configMachine.DataViewSpacePressure);
            double fTemperatureMin = dTemperature.Min() - Convert.ToDouble(configMachine.DataViewSpaceTemp);
            double fTemperatureMax = dTemperature.Max() + Convert.ToDouble(configMachine.DataViewSpaceTemp);
            double fHumidityMin = dHumidity.Min() - Convert.ToDouble(configMachine.DataViewSpaceHumidity);
            double fHumidityMax = dHumidity.Max() + Convert.ToDouble(configMachine.DataViewSpaceHumidity);

            m_chart.ViewXY.YAxes[0].SetRange(fMassMin, fMassMax);
            m_chart.ViewXY.YAxes[0].Title.Text = "Mass";
            m_chart.ViewXY.YAxes[0].Title.Color = Color.RoyalBlue;

            m_chart.ViewXY.YAxes[1].SetRange(fLoadcellMin, fLoadcellMax);
            m_chart.ViewXY.YAxes[1].Title.Text = "Loadcell";
            m_chart.ViewXY.YAxes[1].Title.Color = Color.LawnGreen;

            m_chart.ViewXY.YAxes[2].SetRange(fPressureMin, fPressureMax);
            m_chart.ViewXY.YAxes[2].Title.Text = "Pressure";
            m_chart.ViewXY.YAxes[2].Title.Color = Color.Yellow;

            m_chart.ViewXY.YAxes[3].SetRange(fTemperatureMin, fTemperatureMax);
            m_chart.ViewXY.YAxes[3].Title.Text = "Temperature";
            m_chart.ViewXY.YAxes[3].Title.Color = Color.Red;

            m_chart.ViewXY.YAxes[4].SetRange(fHumidityMin, fHumidityMax);
            m_chart.ViewXY.YAxes[4].Title.Text = "Humidity";
            m_chart.ViewXY.YAxes[4].Title.Color = Color.Pink;

            for (int i = 0; i < nGraphCnt; i++)
            {
                if (CheckData[i] == 1)
                {
                    m_chart.ViewXY.YAxes[i].Position = 0;
                    m_chart.ViewXY.YAxes[i].Title.Visible = true;
                    m_chart.ViewXY.YAxes[i].LabelsVisible = true;
                    m_chart.ViewXY.YAxes[i].MajorGrid.Visible = true;
                    m_chart.ViewXY.YAxes[i].MajorDivTickStyle.Visible = true;
                    m_chart.ViewXY.YAxes[i].MinorDivTickStyle.Visible = true;
                    m_chart.ViewXY.YAxes[i].MajorDivTickStyle.Alignment = Alignment.Near;
                    m_chart.ViewXY.YAxes[i].MinorDivTickStyle.Alignment = Alignment.Near;
                }
                else if (CheckData[i] == 2)
                {
                    m_chart.ViewXY.YAxes[i].Position = 100;
                    m_chart.ViewXY.YAxes[i].Title.Visible = true;
                    m_chart.ViewXY.YAxes[i].LabelsVisible = true;
                    m_chart.ViewXY.YAxes[i].MajorGrid.Visible = false;
                    m_chart.ViewXY.YAxes[i].MajorDivTickStyle.Visible = true;
                    m_chart.ViewXY.YAxes[i].MinorDivTickStyle.Visible = true;
                    m_chart.ViewXY.YAxes[i].MajorDivTickStyle.Alignment = Alignment.Far;
                    m_chart.ViewXY.YAxes[i].MinorDivTickStyle.Alignment = Alignment.Far;
                }
                else
                {
                    m_chart.ViewXY.YAxes[i].Title.Visible = false;
                    m_chart.ViewXY.YAxes[i].LabelsVisible = false;
                    m_chart.ViewXY.YAxes[i].MajorGrid.Visible = false;
                    m_chart.ViewXY.YAxes[i].MajorDivTickStyle.Visible = false;
                    m_chart.ViewXY.YAxes[i].MinorDivTickStyle.Visible = false;
                }
            }
        }

        public void UpdateChart(RadGridView Data, int[] CheckData, bool Type)
        {
            if (m_chart == null)
                return;

            //Disable updates, to prevent several extra refreshes
            m_chart.BeginUpdate();

            //create point lines
            SeriesPoint[] pMass = new SeriesPoint[Data.Rows.Count];
            //create point lines
            SeriesPoint[] pLoadcell = new SeriesPoint[Data.Rows.Count];
            //create point lines
            SeriesPoint[] pPressure = new SeriesPoint[Data.Rows.Count];
            //create point lines
            SeriesPoint[] pTemperature = new SeriesPoint[Data.Rows.Count];
            //create point lines
            SeriesPoint[] pHumidity = new SeriesPoint[Data.Rows.Count];

            FreeformPointLineSeries fpls1 = new FreeformPointLineSeries(m_chart.ViewXY, m_chart.ViewXY.XAxes[0], m_chart.ViewXY.YAxes[0]);
            fpls1.MouseInteraction = false;
            FreeformPointLineSeries fpls2 = new FreeformPointLineSeries(m_chart.ViewXY, m_chart.ViewXY.XAxes[0], m_chart.ViewXY.YAxes[1]);
            fpls2.MouseInteraction = false;
            FreeformPointLineSeries fpls3 = new FreeformPointLineSeries(m_chart.ViewXY, m_chart.ViewXY.XAxes[0], m_chart.ViewXY.YAxes[2]);
            fpls3.MouseInteraction = false;
            FreeformPointLineSeries fpls4 = new FreeformPointLineSeries(m_chart.ViewXY, m_chart.ViewXY.XAxes[0], m_chart.ViewXY.YAxes[3]);
            fpls4.MouseInteraction = false;
            FreeformPointLineSeries fpls5 = new FreeformPointLineSeries(m_chart.ViewXY, m_chart.ViewXY.XAxes[0], m_chart.ViewXY.YAxes[4]);
            fpls5.MouseInteraction = false;

            int nStart;

            if (Type)
                nStart = 7;
            else
                nStart = 3;

            double fMassAvg = (m_chart.ViewXY.YAxes[0].Maximum + m_chart.ViewXY.YAxes[0].Minimum) / 2;
            double fLoadcellAvg = (m_chart.ViewXY.YAxes[1].Maximum + m_chart.ViewXY.YAxes[1].Minimum) / 2;
            double fPressureAvg = (m_chart.ViewXY.YAxes[2].Maximum + m_chart.ViewXY.YAxes[2].Minimum) / 2;
            double fTemperatureAvg = (m_chart.ViewXY.YAxes[3].Maximum + m_chart.ViewXY.YAxes[3].Minimum) / 2;
            double fHumidityAvg = (m_chart.ViewXY.YAxes[4].Maximum + m_chart.ViewXY.YAxes[4].Minimum) / 2;

            for (int i = 0; i < Data.Rows.Count; i++)
            {
                //Store the X value
                pMass[i].X = m_chart.ViewXY.XAxes[0].DateTimeToAxisValue(DateTime.Parse(Data.Rows[i].Cells[1].Value.ToString()));
                pLoadcell[i].X = m_chart.ViewXY.XAxes[0].DateTimeToAxisValue(DateTime.Parse(Data.Rows[i].Cells[1].Value.ToString()));
                pPressure[i].X = m_chart.ViewXY.XAxes[0].DateTimeToAxisValue(DateTime.Parse(Data.Rows[i].Cells[1].Value.ToString()));
                pTemperature[i].X = m_chart.ViewXY.XAxes[0].DateTimeToAxisValue(DateTime.Parse(Data.Rows[i].Cells[1].Value.ToString()));
                pHumidity[i].X = m_chart.ViewXY.XAxes[0].DateTimeToAxisValue(DateTime.Parse(Data.Rows[i].Cells[1].Value.ToString()));

                //store Y value 
                pMass[i].Y = Convert.ToDouble(Data.Rows[i].Cells[nStart].Value);
                pLoadcell[i].Y = Convert.ToDouble(Data.Rows[i].Cells[nStart + 1].Value);
                pPressure[i].Y = Convert.ToDouble(Data.Rows[i].Cells[nStart + 4].Value);
                pTemperature[i].Y = Convert.ToDouble(Data.Rows[i].Cells[nStart + 5].Value);
                pHumidity[i].Y = Convert.ToDouble(Data.Rows[i].Cells[nStart + 6].Value);

                string strLabel = Data.Rows[i].Cells[1].Value.ToString();
                if (CheckData[0] != 0)
                    strLabel += "\n" + "Mass : " + pMass[i].Y;

                if (CheckData[1] != 0)
                    strLabel += "\n" + "Loadcell : " + pLoadcell[i].Y;

                if (CheckData[2] != 0)
                    strLabel += "\n" + "Pressure : " + pPressure[i].Y;

                if (CheckData[3] != 0)
                    strLabel += "\n" + "Temperature : " + pTemperature[i].Y;

                if (CheckData[4] != 0)
                    strLabel += "\n" + "Humidity : " + pHumidity[i].Y;

                SeriesEventMarker marker1 = new SeriesEventMarker();
                marker1.XValue = pMass[i].X;
                marker1.YValue = pMass[i].Y;
                marker1.Label.Text = strLabel;
                marker1.Label.HorizontalAlign = AlignmentHorizontal.Center;
                marker1.Label.Font = new Font(FontFamily.GenericSansSerif, 11f, FontStyle.Bold);
                marker1.Label.Shadow.Style = TextShadowStyle.HighContrast;
                marker1.Label.Shadow.ContrastColor = Color.Black;
                
                if(fMassAvg >= pMass[i].Y)
                    marker1.Label.VerticalAlign = AlignmentVertical.Top;
                else
                    marker1.Label.VerticalAlign = AlignmentVertical.Bottom;

                marker1.Label.Visible = false;
                marker1.Symbol.GradientFill = GradientFillPoint.Edge;
                marker1.Symbol.Color1 = Color.RoyalBlue;
                marker1.Symbol.Color2 = Color.RoyalBlue;
                marker1.Symbol.Color3 = Color.RoyalBlue;
                marker1.Symbol.Width = 10;
                marker1.Symbol.Height = 10;
                marker1.Symbol.Shape = Shape.Circle;
                marker1.VerticalPosition = SeriesEventMarkerVerticalPosition.AtYValue;
                marker1.MoveByMouse = false;
                marker1.MouseOverOn += new MouseEventHandler(marker_MouseOverOn);
                marker1.MouseOverOff += new MouseEventHandler(marker_MouseOverOff);
                fpls1.SeriesEventMarkers.Add(marker1);

                SeriesEventMarker marker2 = new SeriesEventMarker();
                marker2.XValue = pLoadcell[i].X;
                marker2.YValue = pLoadcell[i].Y;
                marker2.Label.Text = strLabel;
                marker2.Label.HorizontalAlign = AlignmentHorizontal.Center;
                marker2.Label.Font = new Font(FontFamily.GenericSansSerif, 11f, FontStyle.Bold);
                marker2.Label.Shadow.Style = TextShadowStyle.HighContrast;
                marker2.Label.Shadow.ContrastColor = Color.Black;

                if (fLoadcellAvg >= pLoadcell[i].Y)
                    marker2.Label.VerticalAlign = AlignmentVertical.Top;
                else
                    marker2.Label.VerticalAlign = AlignmentVertical.Bottom;
                
                marker2.Label.Visible = false;
                marker2.Symbol.GradientFill = GradientFillPoint.Edge;
                marker2.Symbol.Color1 = Color.LawnGreen;
                marker2.Symbol.Color2 = Color.LawnGreen;
                marker2.Symbol.Color3 = Color.LawnGreen;
                marker2.Symbol.Width = 10;
                marker2.Symbol.Height = 10;
                marker2.Symbol.Shape = Shape.Circle;
                marker2.VerticalPosition = SeriesEventMarkerVerticalPosition.AtYValue;
                marker2.MoveByMouse = false;
                marker2.MouseOverOn += new MouseEventHandler(marker_MouseOverOn);
                marker2.MouseOverOff += new MouseEventHandler(marker_MouseOverOff);
                fpls2.SeriesEventMarkers.Add(marker2);

                SeriesEventMarker marker3 = new SeriesEventMarker();
                marker3.XValue = pPressure[i].X;
                marker3.YValue = pPressure[i].Y;
                marker3.Label.Text = strLabel;
                marker3.Label.HorizontalAlign = AlignmentHorizontal.Center;
                marker3.Label.Font = new Font(FontFamily.GenericSansSerif, 11f, FontStyle.Bold);
                marker3.Label.Shadow.Style = TextShadowStyle.HighContrast;
                marker3.Label.Shadow.ContrastColor = Color.Black;

                if (fPressureAvg >= pPressure[i].Y)
                    marker3.Label.VerticalAlign = AlignmentVertical.Top;
                else
                    marker3.Label.VerticalAlign = AlignmentVertical.Bottom;
                
                marker3.Label.Visible = false;
                marker3.Symbol.GradientFill = GradientFillPoint.Edge;
                marker3.Symbol.Color1 = Color.Yellow;
                marker3.Symbol.Color2 = Color.Yellow;
                marker3.Symbol.Color3 = Color.Yellow;
                marker3.Symbol.Width = 10;
                marker3.Symbol.Height = 10;
                marker3.Symbol.Shape = Shape.Circle;
                marker3.VerticalPosition = SeriesEventMarkerVerticalPosition.AtYValue;
                marker3.MoveByMouse = false;
                marker3.MouseOverOn += new MouseEventHandler(marker_MouseOverOn);
                marker3.MouseOverOff += new MouseEventHandler(marker_MouseOverOff);
                fpls3.SeriesEventMarkers.Add(marker3);

                SeriesEventMarker marker4 = new SeriesEventMarker();
                marker4.XValue = pTemperature[i].X;
                marker4.YValue = pTemperature[i].Y;
                marker4.Label.Text = strLabel;
                marker4.Label.HorizontalAlign = AlignmentHorizontal.Center;
                marker4.Label.Font = new Font(FontFamily.GenericSansSerif, 11f, FontStyle.Bold);
                marker4.Label.Shadow.Style = TextShadowStyle.HighContrast;
                marker4.Label.Shadow.ContrastColor = Color.Black;

                if (fTemperatureAvg >= pTemperature[i].Y)
                    marker4.Label.VerticalAlign = AlignmentVertical.Top;
                else
                    marker4.Label.VerticalAlign = AlignmentVertical.Bottom;
                
                marker4.Label.Visible = false;
                marker4.Symbol.GradientFill = GradientFillPoint.Edge;
                marker4.Symbol.Color1 = Color.Red;
                marker4.Symbol.Color2 = Color.Red;
                marker4.Symbol.Color3 = Color.Red;
                marker4.Symbol.Width = 10;
                marker4.Symbol.Height = 10;
                marker4.Symbol.Shape = Shape.Circle;
                marker4.VerticalPosition = SeriesEventMarkerVerticalPosition.AtYValue;
                marker4.MoveByMouse = false;
                marker4.MouseOverOn += new MouseEventHandler(marker_MouseOverOn);
                marker4.MouseOverOff += new MouseEventHandler(marker_MouseOverOff);
                fpls4.SeriesEventMarkers.Add(marker4);

                SeriesEventMarker marker5 = new SeriesEventMarker();
                marker5.XValue = pHumidity[i].X;
                marker5.YValue = pHumidity[i].Y;
                marker5.Label.Text = strLabel;
                marker5.Label.HorizontalAlign = AlignmentHorizontal.Center;
                marker5.Label.Font = new Font(FontFamily.GenericSansSerif, 11f, FontStyle.Bold);
                marker5.Label.Shadow.Style = TextShadowStyle.HighContrast;
                marker5.Label.Shadow.ContrastColor = Color.Black;

                if (fHumidityAvg >= pHumidity[i].Y)
                    marker5.Label.VerticalAlign = AlignmentVertical.Top;
                else
                    marker5.Label.VerticalAlign = AlignmentVertical.Bottom;
                
                marker5.Label.Visible = false;
                marker5.Symbol.GradientFill = GradientFillPoint.Edge;
                marker5.Symbol.Color1 = Color.Pink;
                marker5.Symbol.Color2 = Color.Pink;
                marker5.Symbol.Color3 = Color.Pink;
                marker5.Symbol.Width = 10;
                marker5.Symbol.Height = 10;
                marker5.Symbol.Shape = Shape.Circle;
                marker5.VerticalPosition = SeriesEventMarkerVerticalPosition.AtYValue;
                marker5.MoveByMouse = false;
                marker5.MouseOverOn += new MouseEventHandler(marker_MouseOverOn);
                marker5.MouseOverOff += new MouseEventHandler(marker_MouseOverOff);
                fpls5.SeriesEventMarkers.Add(marker5);
            }

            fpls1.Points = pMass;
            fpls2.Points = pLoadcell;
            fpls3.Points = pPressure;
            fpls4.Points = pTemperature;
            fpls5.Points = pHumidity;

            //Add the new point into end of first PointLineSeries
            if (CheckData[0] != 0)
                m_chart.ViewXY.FreeformPointLineSeries.Add(fpls1);

            if (CheckData[1] != 0)
                m_chart.ViewXY.FreeformPointLineSeries.Add(fpls2);

            if (CheckData[2] != 0)
                m_chart.ViewXY.FreeformPointLineSeries.Add(fpls3);

            if (CheckData[3] != 0)
                m_chart.ViewXY.FreeformPointLineSeries.Add(fpls4);

            if (CheckData[4] != 0)
                m_chart.ViewXY.FreeformPointLineSeries.Add(fpls5);

            for (int i = 0; i < m_chart.ViewXY.FreeformPointLineSeries.Count; i++)
                m_chart.ViewXY.FreeformPointLineSeries[i].LineVisible = false;

            //Set real-time monitoring scroll position, to latest X point. 
            //ScrollPosition indicates the position where monitoring is currently progressing. 
            m_chart.ViewXY.XAxes[0].ScrollPosition = m_chart.ViewXY.XAxes[0].DateTimeToAxisValue(DateTime.Parse(Data.Rows[Data.Rows.Count - 1].Cells[1].Value.ToString()));

            //Allow updates again, and update
            m_chart.EndUpdate();
        }

        void marker_MouseOverOff(object sender, MouseEventArgs e)
        {
            m_chart.BeginUpdate();
            m_chart.ViewXY.LineSeriesCursors.Clear();
            m_chart.EndUpdate();
            ((SeriesEventMarker)sender).Label.Visible = false;
        }

        void marker_MouseOverOn(object sender, MouseEventArgs e)
        {
            m_chart.BeginUpdate();
            double f = e.X;
            LineSeriesCursor cursor = new LineSeriesCursor(m_chart.ViewXY, m_chart.ViewXY.XAxes[0]);
            cursor.LineStyle.Color = Color.WhiteSmoke;
            cursor.LineStyle.Width = 1;
            cursor.LineStyle.Pattern = LinePattern.Dot;
            cursor.ValueAtXAxis = ((SeriesEventMarker)sender).XValue;
            cursor.SnapToPoints = true;
            cursor.MoveByMouse = false;
            m_chart.ViewXY.LineSeriesCursors.Add(cursor);
            m_chart.EndUpdate();
            //m_chart.ViewXY.
            ((SeriesEventMarker)sender).Label.Visible = true;
        }

        protected override void OnTextChanged(EventArgs e)
        {

        }
        
        protected override void OnSizeChanged(EventArgs e)
        {
            if (m_chart == null)
                return;

            m_chart.Height = this.Height;
        }

        private void CreateChart()
        {
            //Create new chart
            m_chart = new LightningChartUltimate(LicenseKeys);

            //Disable rendering, strongly recommended before updating chart properties
            m_chart.BeginUpdate();

            //Reduce memory usage and increase performance. Destroys out-scrolled data. 
            m_chart.ViewXY.DropOldSeriesData = true;
            //Chart parent must be set
            m_chart.Parent = this;
            //Chart name
            m_chart.Title.Text = this.Name;
            //Fill parent area with chart
            m_chart.Dock = DockStyle.Fill;
            //m_chart.Height = this.Height;
            m_chart.Title.Visible = true;
            //Set margins
            m_chart.ViewXY.Margins = new Padding(90, 30, 90, 130);

            //set XAxis
            m_chart.ViewXY.XAxes[0].ValueType = AxisValueType.DateTime;
            m_chart.ViewXY.XAxes[0].Title.Visible = true;
            m_chart.ViewXY.XAxes[0].Title.Text = "Time";
            m_chart.ViewXY.XAxes[0].LabelsTimeFormat = "yyyy-MM-dd\nHH:mm:ss";
            m_chart.ViewXY.XAxes[0].AutoFormatLabels = false;
            m_chart.ViewXY.XAxes[0].MajorGrid.Color = Color.FromArgb(50, Color.White);

            //Set graph background gradient type to Linear with direction to down
            //Set gradient start color to DimGray and gradient end color to Black
            m_chart.ViewXY.GraphBackground.Color = Color.DimGray;
            m_chart.ViewXY.GraphBackground.GradientColor = Color.Black;
            m_chart.ViewXY.GraphBackground.GradientDirection = 270;
            m_chart.ViewXY.GraphBackground.GradientFill = GradientFill.Linear;
            
            for (int i = 0; i < nGraphCnt - 1; i++)
            {
                //set force Y axis
                AxisY yAxis = new AxisY(m_chart.ViewXY);

                //Add Axis
                m_chart.ViewXY.YAxes.Add(yAxis);

                m_chart.ViewXY.YAxes[i].ValueType = AxisValueType.Number;
            }
            //Align Y Axis
            m_chart.ViewXY.AxisLayout.YAxisAutoPlacement = YAxisAutoPlacement.Off;

            //Don't show legendbox
            m_chart.ViewXY.LegendBox.Visible = false;

            //Allow chart rendering
            m_chart.EndUpdate();
        }
    }
}
