using System;
using System.Drawing;
using System.Windows.Forms;

using Arction.LightningChartUltimate;
using Arction.LightningChartUltimate.Axes;
using Arction.LightningChartUltimate.SeriesXY;

namespace uMass_ST.Libraries
{
    public partial class LineChart : UserControl
    {
        private LightningChartUltimate m_chart = null;

        private double m_dLatestX = 0;
        
        public const string LicenseKeys = "CETEK CO., LTD/Developer/LightningChartUltimate/T2VDJREKFPHMA922EN2S4TGJYV2KDRZXWUTV";

        public LineChart()
        {
            InitializeComponent();

            m_chart = new LightningChartUltimate();

            CreateChart();
        }
        
        public void SetName(string name)
        {
            if (m_chart == null)
                return;

            m_chart.Title.Text = name;
        }
        
        public void SetRange(double min, double max)
        {
            if (m_chart == null)
                return;
            
            m_chart.ViewXY.YAxes[0].SetRange(min, max);
        }

        public void SetTitle(string name)
        {
            if (m_chart == null)
                return;

            m_chart.ViewXY.YAxes[0].Title.Text = name;
        }
        
        public void UpdateChart(double Value)
        {
            if (m_chart == null)
                return;

            //Disable updates, to prevent several extra refreshes
            m_chart.BeginUpdate();

            //Array for 1 point
            SeriesPoint[] points = new SeriesPoint[1];

            //Convert 'Now' to X value 
            m_dLatestX = m_chart.ViewXY.XAxes[0].DateTimeToAxisValue(DateTime.Now);
            
            //Store the X value
            points[0].X = m_dLatestX;

            //Randomize and store Y value 
            points[0].Y = Value;

            //Add the new point into end of first PointLineSeries
            m_chart.ViewXY.PointLineSeries[0].AddPoints(points, false);

            //Set real-time monitoring scroll position, to latest X point. 
            //ScrollPosition indicates the position where monitoring is currently progressing. 
            m_chart.ViewXY.XAxes[0].ScrollPosition = m_dLatestX;

            //Allow updates again, and update
            m_chart.EndUpdate();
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
            LightningChartUltimate chart = new LightningChartUltimate(LicenseKeys);
                
            //Assign to member
            m_chart = chart;

            //Disable rendering, strongly recommended before updating chart properties
            chart.BeginUpdate();

            //Reduce memory usage and increase performance. Destroys out-scrolled data. 
            chart.ViewXY.DropOldSeriesData = true;

            //Chart parent must be set
            chart.Parent = this;

            //Chart name
            chart.Title.Text = this.Name;

            //Fill parent area with chart
            chart.Dock = DockStyle.Top;
            chart.Height = this.Height / 5;

            chart.Title.Visible = true;

            //Set up x-axis properties
            AxisX xAxis = chart.ViewXY.XAxes[0];
            xAxis.ValueType = AxisValueType.DateTime;

            DateTime now = DateTime.Now;
            double dMinX = xAxis.DateTimeToAxisValue(now);
            double dMaxX = xAxis.DateTimeToAxisValue(now) + 15;
            xAxis.SetRange(dMinX, dMaxX);

            xAxis.Title.Visible = false;
            xAxis.Title.Text = "Time";
            xAxis.AutoFormatLabels = false;
            xAxis.LabelsVisible = false;
            xAxis.LabelsTimeFormat = "HH:mm.ss";

            xAxis.MajorGrid.Color = Color.FromArgb(50, Color.White);

            //Set graph background gradient type to Linear with direction to down
            //Set gradient start color to DimGray and gradient end color to Black
            chart.ViewXY.GraphBackground.Color = Color.DimGray;
            chart.ViewXY.GraphBackground.GradientColor = Color.Black;
            chart.ViewXY.GraphBackground.GradientDirection = 270;
            chart.ViewXY.GraphBackground.GradientFill = GradientFill.Linear;

            //Use the default Y axis
            //Set title and major grid 
            AxisY yAxis = chart.ViewXY.YAxes[0];
            yAxis.Title.Text = "Value";
            yAxis.MajorGrid.Visible = false;

            //Set range
            yAxis.SetRange(0, 100);
                
            //Add a PointLineSeries. PointLineSeries is performance optimized 
            //measurement data series where X interval varies. 
            PointLineSeries series = new PointLineSeries(chart.ViewXY, xAxis, yAxis);
            series.LineStyle.Color = Color.Yellow;
            series.MouseInteraction = false;

            //Add series to ViewXY's collection
            chart.ViewXY.PointLineSeries.Add(series);

            //Don't show legendbox
            chart.ViewXY.LegendBox.Visible = false;
            chart.MouseInteraction = false;

            //Show Y axis grid strips 
            chart.ViewXY.AxisLayout.AxisGridStrips = XYAxisGridStrips.Y;

            //Allow chart rendering
            chart.EndUpdate();
        }
    }
}
