using System;
using System.Drawing;
using System.Windows.Forms;

using Telerik.WinControls.UI;

using uMass_ST.Libraries;
using uMass_ST.Processes;
using uMass_ST.Utilities;

namespace uMass_ST.Forms
{
    public partial class FORM_SERVICE_MOTION : Form
    {
        #region <Properties>
        public FORM_SERVO[] _formMotion;
        private ProcessMain _procMain;

        private Timer _timerMonitor;
        private uint _tickCount;

        private bool _isErrVwToggle = false;
        #endregion </Properties>

        public FORM_SERVICE_MOTION(ProcessMain procMain)
        {
            InitializeComponent();

            _procMain = procMain;

            InitializeProperties();

            InitUI();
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

        private void InitUI()
        {
            // Motion Forms
            _formMotion = new FORM_SERVO[(int)AXIS.MAX];
            for (int i = 0; i < (int)AXIS.MAX; i++)
            {
                RadGroupBox box = this.FindComponent<RadGroupBox>("grpAxis" + (i + 1).ToString());

                if (box != null)
                {
                    _formMotion[i] = new FORM_SERVO(_procMain);
                    _formMotion[i].SetParent(box);
                    _formMotion[i].Show();
                    _formMotion[i].m_nAxisNo = (AXIS)i;
                    _formMotion[i].Location = new Point(2, 30);
                    _formMotion[i].Refresh();
                }
            }
        }

        private void OnMotionRefresh()
        {
            for (int i = 0; i < (int)AXIS.MAX; i++)
            {
                if (_formMotion[i] != null)
                    _formMotion[i].GetStatusCheck();
            }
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

            // Motion
            OnMotionRefresh();

            //Enable timer
            _timerMonitor.Enabled = true;
        }
        #endregion </Winform events>        
    }
}
