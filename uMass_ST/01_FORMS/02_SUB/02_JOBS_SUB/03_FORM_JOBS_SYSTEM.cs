using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using OpenHardwareMonitor.Hardware;

using uMass_ST.Definitions;
using uMass_ST.Processes;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Forms
{
    public partial class FORM_JOBS_SYSTEM : Form
    {
        #region <Properties>
        private ProcessMain _procMain;
        Computer cp;
        Bitmap[] bit;
        #endregion </Properties>

        public FORM_JOBS_SYSTEM(ProcessMain procMain)
        {
            InitializeComponent();

            _procMain = procMain;

            cp = new Computer() { CPUEnabled = true, RAMEnabled = true };
            cp.Open();

            bit = new Bitmap[2];
        }

        #region <Display>
        protected override void OnLoad(EventArgs e)
        {
            bit[0] = new Bitmap(DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_MACHINE_FOLDER + DEF_MACHINE._FILE_SETUP_FOLDER + "fan_on.gif");
            bit[1] = new Bitmap(DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_MACHINE_FOLDER + DEF_MACHINE._FILE_SETUP_FOLDER + "fan_stop.gif");
            ImageAnimator.Animate(bit[0], new EventHandler(this.OnFrameChanged));

            base.OnLoad(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            ImageAnimator.UpdateFrames();
            Graphics g1 = picFan1.CreateGraphics();
            Graphics g2 = picFan2.CreateGraphics();
            if (_procMain.ProcDevice.Ffu.IsDeviceOpened)
            {
                g1.DrawImage(this.bit[0], new Point(0, 0));                
                g2.DrawImage(this.bit[0], new Point(0, 0));
            }
            else
            {
                g1.DrawImage(this.bit[1], new Point(0, 0));
                g2.DrawImage(this.bit[1], new Point(0, 0));
            }
            base.OnPaint(e);
        }

        private void OnFrameChanged(object sender, EventArgs e)
        {
            this.Invalidate();
        }

        public void DisplayPCInformation()
        {
            var strMsg = string.Empty;
            double fUseMemory = 0.0;
            double fAvailableMemory = 0.0;

            try
            {
                foreach (var hardwareItem in cp.Hardware)
                {
                    hardwareItem.Update();
                    foreach (IHardware subHardware in hardwareItem.SubHardware)
                        subHardware.Update();

                    if (hardwareItem.HardwareType == HardwareType.CPU)
                    {
                        foreach (var sensor in hardwareItem.Sensors)
                        {
                            if (sensor.SensorType == SensorType.Temperature)
                            {
                                if (sensor.Value != 0)
                                {
                                    lblCpuTemp.Text = sensor.Value.ToString();
                                    _procMain.ProcDevice.Main_PC_CPU_Temperature = Convert.ToDouble(sensor.Value);
                                }
                            }
                        }
                    }

                    if (hardwareItem.HardwareType == HardwareType.RAM)
                    {
                        foreach (var sensor in hardwareItem.Sensors)
                        {
                            if (sensor.SensorType == SensorType.Data)
                            {
                                if (sensor.Name == "Used Memory")
                                    fUseMemory = Math.Round(Convert.ToDouble(sensor.Value), 1);
                                else
                                    fAvailableMemory = Math.Round(Convert.ToDouble(sensor.Value), 1);
                            }
                        }

                        lblMemory.Text = fUseMemory.ToString() + " / " + (fUseMemory + fAvailableMemory).ToString();
                        _procMain.ProcDevice.Main_PC_Memory = fUseMemory;
                    }
                }

                string strDriveName = string.Empty;
                string strTotal = string.Empty;
                string strFree = string.Empty;
                string strUsage = string.Empty;

                DriveInfo[] drives = DriveInfo.GetDrives();

                foreach (DriveInfo drive in drives)
                {
                    if (drive.DriveType == DriveType.Fixed)
                    {
                        if (drive.Name.Contains("C"))
                        {
                            strDriveName = drive.Name.Substring(0, 1).ToString();
                            strTotal = Convert.ToInt32(drive.TotalSize / 1024 / 1024 / 1024).ToString();
                            strFree = Convert.ToInt32(drive.AvailableFreeSpace / 1024 / 1024 / 1024).ToString();
                            strUsage = (Convert.ToInt32(strTotal) - Convert.ToInt32(strFree)).ToString();

                            progressBarC.Maximum = Convert.ToInt32(strTotal);
                            progressBarC.Value = Convert.ToInt32(strUsage);
                            lblDiskNameC.Text = string.Format("Disk ({0}:)", strDriveName);
                            lblDiskValueC.Text = string.Format("{0}GB of {1}GB available.", strTotal, strFree);
                            _procMain.ProcDevice.Main_PC_C_Drive_Volume = Convert.ToDouble(strFree);
                        }
                        else if (drive.Name.Contains("D"))
                        {
                            strDriveName = drive.Name.Substring(0, 1).ToString();
                            strTotal = Convert.ToInt32(drive.TotalSize / 1024 / 1024 / 1024).ToString();
                            strFree = Convert.ToInt32(drive.AvailableFreeSpace / 1024 / 1024 / 1024).ToString();
                            strUsage = (Convert.ToInt32(strTotal) - Convert.ToInt32(strFree)).ToString();
                            
                            progressBarD.Maximum = Convert.ToInt32(strTotal);
                            progressBarD.Value = Convert.ToInt32(strUsage);
                            lblDiskNameD.Text = string.Format("Disk ({0}:)", strDriveName);
                            lblDiskValueD.Text = string.Format("{0}GB of {1}GB available.", strTotal, strFree);
                            _procMain.ProcDevice.Main_PC_D_Drive_Volume = Convert.ToDouble(strFree);
                        }
                    }
                }
            }
            catch
            {
                strMsg = "Jobs System Display PC Information Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
            }
        }

        public void DisplayStatusMainSystem(SystemPartStatus systemStt)
        {
            var strMsg = string.Empty;

            try
            {
                // Display Status to UI
                SetLEDColorWorking(lblStatusReset, systemStt.Reset);
                SetLEDColorWorking(lblStatusEMOLeft, systemStt.EMG_Left);
                SetLEDColorWorking(lblStatusEMORight, systemStt.EMG_Right);
                SetLEDColorWorking(lblStatusByPass, systemStt.By_Pass);
                SetLEDColorWorking(lblStatusCurtain1, systemStt.Light_Curtain_1);
                SetLEDColorWorking(lblStatusCurtain2, systemStt.Light_Curtain_2);
                SetLEDColorWorking(lblStatusDoorSafety, systemStt.Door_Safety);
                SetLEDColorWorking(lblStatusSmog, systemStt.Smog);
                SetLEDColorWorking(lblStatusPanelTemp, systemStt.Panel_Temp);
                SetLEDColorWorking(lblStatusAir, systemStt.Air);
                SetLEDColorWorking(lblStatusVacuum, systemStt.Vacuum);
                SetLEDColorWorking(lblStatusN2, systemStt.N2);
                SetLEDColorWorking(lblStatusDoorOpen1, systemStt.Door1_Open);
                SetLEDColorWorking(lblStatusDoorOpen2, systemStt.Door2_Open);
                SetLEDColorWorking(lblStatusDoorOpen3, systemStt.Door3_Open);
                SetLEDColorWorking(lblStatusIonizer1, systemStt.Ionizer1_Run);
                SetLEDColorWorking(lblStatusIonizer2, systemStt.Ionizer2_Run);
            }
            catch
            {
                strMsg = "Jobs System Display Status MainSystem Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
            }
        }

        public void DisplayStatusInputPIO(InputPIOStatus inputPIOStt)
        {
            var strMsg = string.Empty;

            try
            {
                // Display Status to UI
                SetLEDColorWorking(lblPIO1Valid, inputPIOStt.PIO01_Valid);
                SetLEDColorWorking(lblPIO1CS0, inputPIOStt.PIO01_CS_0);
                SetLEDColorWorking(lblPIO1CS1, inputPIOStt.PIO01_CS_1);
                SetLEDColorWorking(lblPIO1AmAVBL, inputPIOStt.PIO01_Am_AVBL);
                SetLEDColorWorking(lblPIO1TRREQ, inputPIOStt.PIO01_TR_REQ);
                SetLEDColorWorking(lblPIO1Busy, inputPIOStt.PIO01_Busy);
                SetLEDColorWorking(lblPIO1Compt, inputPIOStt.PIO01_Compt);
                SetLEDColorWorking(lblPIO1Cont, inputPIOStt.PIO01_Cont);
                SetLEDColorWorking(lblPIO2Valid, inputPIOStt.PIO02_Valid);
                SetLEDColorWorking(lblPIO2CS0, inputPIOStt.PIO02_CS_0);
                SetLEDColorWorking(lblPIO2CS1, inputPIOStt.PIO02_CS_1);
                SetLEDColorWorking(lblPIO2AmAVBL, inputPIOStt.PIO02_Am_AVBL);
                SetLEDColorWorking(lblPIO2TRREQ, inputPIOStt.PIO02_TR_REQ);
                SetLEDColorWorking(lblPIO2Busy, inputPIOStt.PIO02_Busy);
                SetLEDColorWorking(lblPIO2Compt, inputPIOStt.PIO02_Compt);
                SetLEDColorWorking(lblPIO2Cont, inputPIOStt.PIO02_Cont);
            }
            catch
            {
                strMsg = "Jobs System Display Status Input PIO Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
            }
        }

        public void DisplayStatusOutputPIO(OutputPIOStatus outputPIOStt)
        {
            var strMsg = string.Empty;

            try
            {
                // Display Status to UI
                SetLEDColorWorking(lblPIO1LREQ, outputPIOStt.PIO01_L_REQ);
                SetLEDColorWorking(lblPIO1UREQ, outputPIOStt.PIO01_U_REQ);
                SetLEDColorWorking(lblPIO1VA, outputPIOStt.PIO01_VA);
                SetLEDColorWorking(lblPIO1Ready, outputPIOStt.PIO01_Ready);
                SetLEDColorWorking(lblPIO1VS0, outputPIOStt.PIO01_VS_0);
                SetLEDColorWorking(lblPIO1VS1, outputPIOStt.PIO01_VS_1);
                SetLEDColorWorking(lblPIO1HOAvaiable, outputPIOStt.PIO01_HO_Avaiable);
                SetLEDColorWorking(lblPIO1ES, outputPIOStt.PIO01_ES);
                SetLEDColorWorking(lblPIO2LREQ, outputPIOStt.PIO02_L_REQ);
                SetLEDColorWorking(lblPIO2UREQ, outputPIOStt.PIO02_U_REQ);
                SetLEDColorWorking(lblPIO2VA, outputPIOStt.PIO02_VA);
                SetLEDColorWorking(lblPIO2Ready, outputPIOStt.PIO02_Ready);
                SetLEDColorWorking(lblPIO2VS0, outputPIOStt.PIO02_VS_0);
                SetLEDColorWorking(lblPIO2VS1, outputPIOStt.PIO02_VS_1);
                SetLEDColorWorking(lblPIO2HOAvaiable, outputPIOStt.PIO02_HO_Avaiable);
                SetLEDColorWorking(lblPIO2ES, outputPIOStt.PIO02_ES);
            }
            catch
            {
                strMsg = "Jobs System Display Status Output PIO Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
            }
        }

        public void DisplayLpmN2FlowLeftFront()
        {
            var strMsg = string.Empty;

            try
            {
                if (_procMain.ProcDevice.LpmN2LeftFront.IsDeviceOpened)
                {
                    this.Invoke(new EventHandler(delegate
                    {
                        txtFrontN2FlowLeft.Text = _procMain.ProcDevice.LpmN2LeftFront.Value.ToString();
                    }));
                }
            }
            catch
            {
                strMsg = "Jobs System Display Lpm N2 Left Front Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
            }
        }

        public void DisplayLpmN2FlowLeftRear()
        {
            var strMsg = string.Empty;

            try
            {
                if (_procMain.ProcDevice.LpmN2LeftRear.IsDeviceOpened)
                {
                    this.Invoke(new EventHandler(delegate
                    {
                        txtRearN2FlowLeft.Text = _procMain.ProcDevice.LpmN2LeftRear.Value.ToString();
                    }));
                }
            }
            catch
            {
                strMsg = "Jobs System Display Lpm N2 Left Rear Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
            }
        }

        public void DisplayLpmN2FlowRightFront()
        {
            var strMsg = string.Empty;

            try
            {
                if (_procMain.ProcDevice.LpmN2RightFront.IsDeviceOpened)
                {
                    this.Invoke(new EventHandler(delegate
                    {
                        txtFrontN2FlowRight.Text = _procMain.ProcDevice.LpmN2RightFront.Value.ToString();
                    }));
                }
            }
            catch
            {
                strMsg = "Jobs System Display Lpm N2 Right Front Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
            }
        }

        public void DisplayLpmN2FlowRightRear()
        {
            var strMsg = string.Empty;

            try
            {
                if (_procMain.ProcDevice.LpmN2RightRear.IsDeviceOpened)
                {
                    this.Invoke(new EventHandler(delegate
                    {
                        txtRearN2FlowRight.Text = _procMain.ProcDevice.LpmN2RightRear.Value.ToString();
                    }));
                }
            }
            catch
            {
                strMsg = "Jobs System Display Lpm N2 Right Rear Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
            }
        }

        public void DisplayN2Pressure(decimal[] dCurData)
        {
            var strMsg = string.Empty;

            try
            {
                if (this.InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(() =>
                    {
                        if (dCurData[3] != 0)
                            txtN2PurgePressureLeft.Text = dCurData[3].ToString();

                        if (dCurData[4] != 0)
                            txtN2ExhaustPressureLeft.Text = dCurData[4].ToString();

                        if (dCurData[5] != 0)
                            txtN2PurgePressureRight.Text = dCurData[5].ToString();

                        if (dCurData[6] != 0)
                            txtN2ExhaustPressureRight.Text = dCurData[6].ToString();
                    }));
                }
                else
                {
                    if (dCurData[3] != 0)
                        txtN2PurgePressureLeft.Text = dCurData[3].ToString();

                    if (dCurData[4] != 0)
                        txtN2ExhaustPressureLeft.Text = dCurData[4].ToString();

                    if (dCurData[5] != 0)
                        txtN2PurgePressureRight.Text = dCurData[5].ToString();

                    if (dCurData[6] != 0)
                        txtN2ExhaustPressureRight.Text = dCurData[6].ToString();
                }
            }
            catch
            {
                strMsg = "Jobs System Display Lpm N2 Pressure Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
            }
        }

        public void DisplayO2Sensor()
        {
            var strMsg = string.Empty;

            try
            {
                if (_procMain.ProcDevice.O2Sensor.IsDeviceOpened)
                {
                    this.Invoke(new EventHandler(delegate
                    {
                        txtO2Sensor.Text = _procMain.ProcDevice.O2Sensor.Value.ToString();
                    }));
                }
            }
            catch
            {
                strMsg = "Jobs System Display O2 Sensor Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
            }
        }

        public void DisplayStatusFfu()
        {
            var strMsg = string.Empty;

            try
            {
                if (_procMain.ProcDevice.Ffu.IsDeviceOpened)
                {
                    this.Invoke(new EventHandler(delegate
                    {
                        txtFFURpm1.Text = ((double)_procMain.ProcDevice.Ffu.m_FanRPM[0]).ToString();
                        txtFFURpm2.Text = ((double)_procMain.ProcDevice.Ffu.m_FanRPM[1]).ToString();
                        txtFFUPressure1.Text = ((double)_procMain.ProcDevice.Ffu.m_Pa[0] / 10).ToString();
                        txtFFUPressure2.Text = ((double)_procMain.ProcDevice.Ffu.m_Pa[1] / 10).ToString();
                    }));
                }
            }
            catch
            {
                strMsg = "Jobs System Display Status Ffu Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
            }
        }

        private void SetLEDColorErr(object sender, bool isOnOff)
        {
            //send object
            var tmplbl = sender as Label;

            if (isOnOff)
                tmplbl.ImageIndex = (int)LED_COLOR.RED;
            else
                tmplbl.ImageIndex = (int)LED_COLOR.GRAY;
        }

        private void SetLEDColorWorking(object sender, bool isOnOff)
        {
            //send object
            var tmplbl = sender as Label;

            if (isOnOff)
                tmplbl.ImageIndex = (int)LED_COLOR.GREEN;
            else
                tmplbl.ImageIndex = (int)LED_COLOR.GRAY;
        }
        #endregion </Display>

        private void btnSoundStop_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Jobs System Sound Stop Button Click.";
            WriteLog(strMsg, TYPE.AUTO, MSG_TYPE.EVENT);

            //if (_procMain.SystemOperatingState == SYSTEM_OPERATION.AUTORUN)
            //    return;

            // Display Light and buzz off
            _procMain.ProcJobs.BuzzerOff();
        }
    }
}
