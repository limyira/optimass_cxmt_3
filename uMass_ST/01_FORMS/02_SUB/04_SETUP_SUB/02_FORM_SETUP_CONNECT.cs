using System;
using System.Windows.Forms;
using System.Drawing;
using System.IO.Ports;
using System.Threading;

using uMass_ST.Definitions;
using uMass_ST.Processes;

using Telerik.WinControls.UI;

using static uMass_ST.Utilities.Log;
using static uMass_ST.Definitions.RETURN_CODE;

namespace uMass_ST.Forms
{
    public partial class FORM_SETUP_CONNECT : Form
    {
        #region <Properties>
        private ProcessDevice _procDevice;
        private ProcessSetup _procSetup;
        #endregion </Properties>

        public FORM_SETUP_CONNECT(ProcessMain procMain)
        {
            InitializeComponent();
            
            _procDevice = procMain.ProcDevice;
            _procSetup = procMain.ProcSetup;

            InitUICom();
        }

        private void InitUICom()
        {
            cmbLpmLeftPort.Items.Clear();
            cmbLpmLeftPort.Items.AddRange(SerialPort.GetPortNames());

            cmbLpmLeftBaudRate.Items.Clear();
            cmbLpmLeftBaudRate.Items.Add(9600);
            cmbLpmLeftBaudRate.Items.Add(19200);
            cmbLpmLeftBaudRate.Items.Add(38400);
            cmbLpmLeftBaudRate.Items.Add(57600);
            cmbLpmLeftBaudRate.Items.Add(115200);

            cmbLpmRightPort.Items.Clear();
            cmbLpmRightPort.Items.AddRange(SerialPort.GetPortNames());

            cmbLpmRightBaudRate.Items.Clear();
            cmbLpmRightBaudRate.Items.Add(9600);
            cmbLpmRightBaudRate.Items.Add(19200);
            cmbLpmRightBaudRate.Items.Add(38400);
            cmbLpmRightBaudRate.Items.Add(57600);
            cmbLpmRightBaudRate.Items.Add(115200);

            cmbLoadcellPort.Items.Clear();
            cmbLoadcellPort.Items.AddRange(SerialPort.GetPortNames());

            cmbLoadcellBaudRate.Items.Clear();
            cmbLoadcellBaudRate.Items.Add(9600);
            cmbLoadcellBaudRate.Items.Add(19200);
            cmbLoadcellBaudRate.Items.Add(38400);
            cmbLoadcellBaudRate.Items.Add(57600);
            cmbLoadcellBaudRate.Items.Add(115200);

            cmbWbs1TemperaturePort.Items.Clear();
            cmbWbs1TemperaturePort.Items.AddRange(SerialPort.GetPortNames());

            cmbWbs1TemperatureBaudRate.Items.Clear();
            cmbWbs1TemperatureBaudRate.Items.Add(9600);
            cmbWbs1TemperatureBaudRate.Items.Add(19200);
            cmbWbs1TemperatureBaudRate.Items.Add(38400);
            cmbWbs1TemperatureBaudRate.Items.Add(57600);
            cmbWbs1TemperatureBaudRate.Items.Add(115200);

            cmbWbs1PeltierPort1.Items.Clear();
            cmbWbs1PeltierPort1.Items.AddRange(SerialPort.GetPortNames());

            cmbWbs1PeltierBaudRate1.Items.Clear();
            cmbWbs1PeltierBaudRate1.Items.Add(9600);
            cmbWbs1PeltierBaudRate1.Items.Add(19200);
            cmbWbs1PeltierBaudRate1.Items.Add(38400);
            cmbWbs1PeltierBaudRate1.Items.Add(57600);
            cmbWbs1PeltierBaudRate1.Items.Add(115200);

            cmbWbs1PeltierPort2.Items.Clear();
            cmbWbs1PeltierPort2.Items.AddRange(SerialPort.GetPortNames());

            cmbWbs1PeltierBaudRate2.Items.Clear();
            cmbWbs1PeltierBaudRate2.Items.Add(9600);
            cmbWbs1PeltierBaudRate2.Items.Add(19200);
            cmbWbs1PeltierBaudRate2.Items.Add(38400);
            cmbWbs1PeltierBaudRate2.Items.Add(57600);
            cmbWbs1PeltierBaudRate2.Items.Add(115200);

            cmbFfuPort.Items.Clear();
            cmbFfuPort.Items.AddRange(SerialPort.GetPortNames());

            cmbFfuBaudRate.Items.Clear();
            cmbFfuBaudRate.Items.Add(9600);
            cmbFfuBaudRate.Items.Add(19200);
            cmbFfuBaudRate.Items.Add(38400);
            cmbFfuBaudRate.Items.Add(57600);
            cmbFfuBaudRate.Items.Add(115200);

            cmbLpmN2LeftFrontPort.Items.Clear();
            cmbLpmN2LeftFrontPort.Items.AddRange(SerialPort.GetPortNames());

            cmbLpmN2LeftFrontBaudRate.Items.Clear();
            cmbLpmN2LeftFrontBaudRate.Items.Add(9600);
            cmbLpmN2LeftFrontBaudRate.Items.Add(19200);
            cmbLpmN2LeftFrontBaudRate.Items.Add(38400);
            cmbLpmN2LeftFrontBaudRate.Items.Add(57600);
            cmbLpmN2LeftFrontBaudRate.Items.Add(115200);

            cmbLpmN2LeftRearPort.Items.Clear();
            cmbLpmN2LeftRearPort.Items.AddRange(SerialPort.GetPortNames());

            cmbLpmN2LeftRearBaudRate.Items.Clear();
            cmbLpmN2LeftRearBaudRate.Items.Add(9600);
            cmbLpmN2LeftRearBaudRate.Items.Add(19200);
            cmbLpmN2LeftRearBaudRate.Items.Add(38400);
            cmbLpmN2LeftRearBaudRate.Items.Add(57600);
            cmbLpmN2LeftRearBaudRate.Items.Add(115200);

            cmbLpmN2RightFrontPort.Items.Clear();
            cmbLpmN2RightFrontPort.Items.AddRange(SerialPort.GetPortNames());

            cmbLpmN2RightFrontBaudRate.Items.Clear();
            cmbLpmN2RightFrontBaudRate.Items.Add(9600);
            cmbLpmN2RightFrontBaudRate.Items.Add(19200);
            cmbLpmN2RightFrontBaudRate.Items.Add(38400);
            cmbLpmN2RightFrontBaudRate.Items.Add(57600);
            cmbLpmN2RightFrontBaudRate.Items.Add(115200);

            cmbLpmN2RightRearPort.Items.Clear();
            cmbLpmN2RightRearPort.Items.AddRange(SerialPort.GetPortNames());

            cmbLpmN2RightRearBaudRate.Items.Clear();
            cmbLpmN2RightRearBaudRate.Items.Add(9600);
            cmbLpmN2RightRearBaudRate.Items.Add(19200);
            cmbLpmN2RightRearBaudRate.Items.Add(38400);
            cmbLpmN2RightRearBaudRate.Items.Add(57600);
            cmbLpmN2RightRearBaudRate.Items.Add(115200);

            cmbO2Port.Items.Clear();
            cmbO2Port.Items.AddRange(SerialPort.GetPortNames());

            cmbO2BaudRate.Items.Clear();
            cmbO2BaudRate.Items.Add(9600);
            cmbO2BaudRate.Items.Add(19200);
            cmbO2BaudRate.Items.Add(38400);
            cmbO2BaudRate.Items.Add(57600);
            cmbO2BaudRate.Items.Add(115200);
        }

        public void DisplayConnectionConfigToUI(ComConnectInfo[] comPortsConns, EthernetConnectInfo[] ethernetConns)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new EventHandler(delegate
                {
                    //Loadport left
                    cmbLpmLeftPort.Text = comPortsConns[(int)COM_DEVICE_ID.LOADPORT_LEFT].ComPortName;
                    cmbLpmLeftBaudRate.Text = comPortsConns[(int)COM_DEVICE_ID.LOADPORT_LEFT].ComBaudRate.ToString();

                    //LoadPort right
                    cmbLpmRightPort.Text = comPortsConns[(int)COM_DEVICE_ID.LOADPORT_RIGHT].ComPortName;
                    cmbLpmRightBaudRate.Text = comPortsConns[(int)COM_DEVICE_ID.LOADPORT_RIGHT].ComBaudRate.ToString();

                    //Loadcell
                    cmbLoadcellPort.Text = comPortsConns[(int)COM_DEVICE_ID.LOADCELL].ComPortName;
                    cmbLoadcellBaudRate.Text = comPortsConns[(int)COM_DEVICE_ID.LOADCELL].ComBaudRate.ToString();

                    //Wbs1Temperature
                    cmbWbs1TemperaturePort.Text = comPortsConns[(int)COM_DEVICE_ID.WBS1_TEMPERATURE].ComPortName;
                    cmbWbs1TemperatureBaudRate.Text = comPortsConns[(int)COM_DEVICE_ID.WBS1_TEMPERATURE].ComBaudRate.ToString();

                    //Wbs1 Peltier
                    cmbWbs1PeltierPort1.Text = comPortsConns[(int)COM_DEVICE_ID.WBS1_PELTIER_1].ComPortName;
                    cmbWbs1PeltierBaudRate1.Text = comPortsConns[(int)COM_DEVICE_ID.WBS1_PELTIER_1].ComBaudRate.ToString();
                    cmbWbs1PeltierPort2.Text = comPortsConns[(int)COM_DEVICE_ID.WBS1_PELTIER_2].ComPortName;
                    cmbWbs1PeltierBaudRate2.Text = comPortsConns[(int)COM_DEVICE_ID.WBS1_PELTIER_2].ComBaudRate.ToString();

                    //FFU
                    cmbFfuPort.Text = comPortsConns[(int)COM_DEVICE_ID.FFU].ComPortName;
                    cmbFfuBaudRate.Text = comPortsConns[(int)COM_DEVICE_ID.FFU].ComBaudRate.ToString();

                    //Lpm N2 Left Front
                    cmbLpmN2LeftFrontPort.Text = comPortsConns[(int)COM_DEVICE_ID.LPM_N2_LEFT_FRONT].ComPortName;
                    cmbLpmN2LeftFrontBaudRate.Text = comPortsConns[(int)COM_DEVICE_ID.LPM_N2_LEFT_FRONT].ComBaudRate.ToString();

                    //Lpm N2 Left Rear
                    cmbLpmN2LeftRearPort.Text = comPortsConns[(int)COM_DEVICE_ID.LPM_N2_LEFT_REAR].ComPortName;
                    cmbLpmN2LeftRearBaudRate.Text = comPortsConns[(int)COM_DEVICE_ID.LPM_N2_LEFT_REAR].ComBaudRate.ToString();

                    //Lpm N2 Right Front
                    cmbLpmN2RightFrontPort.Text = comPortsConns[(int)COM_DEVICE_ID.LPM_N2_RIGHT_FRONT].ComPortName;
                    cmbLpmN2RightFrontBaudRate.Text = comPortsConns[(int)COM_DEVICE_ID.LPM_N2_RIGHT_FRONT].ComBaudRate.ToString();

                    //Lpm N2 Right Rear
                    cmbLpmN2RightRearPort.Text = comPortsConns[(int)COM_DEVICE_ID.LPM_N2_RIGHT_REAR].ComPortName;
                    cmbLpmN2RightRearBaudRate.Text = comPortsConns[(int)COM_DEVICE_ID.LPM_N2_RIGHT_REAR].ComBaudRate.ToString();

                    //O2Sensor
                    cmbO2Port.Text = comPortsConns[(int)COM_DEVICE_ID.O2_SENSOR].ComPortName;
                    cmbO2BaudRate.Text = comPortsConns[(int)COM_DEVICE_ID.O2_SENSOR].ComBaudRate.ToString();

                    //RobotArm
                    txtRobotIpAddress.Text = ethernetConns[(int)ETHERNET.ROBOT_ARM].IpAddress;
                    txtRobotPort.Text = ethernetConns[(int)ETHERNET.ROBOT_ARM].PortNo.ToString();

                    //RFID loadport
                    txtRfidIpAddress.Text = ethernetConns[(int)ETHERNET.RFID].IpAddress;
                    txtRfidPort.Text = ethernetConns[(int)ETHERNET.RFID].PortNo.ToString();
                }));
            }
            else
            {
                //Loadport left
                cmbLpmLeftPort.Text = comPortsConns[(int)COM_DEVICE_ID.LOADPORT_LEFT].ComPortName;
                cmbLpmLeftBaudRate.Text = comPortsConns[(int)COM_DEVICE_ID.LOADPORT_LEFT].ComBaudRate.ToString();

                //LoadPort right
                cmbLpmRightPort.Text = comPortsConns[(int)COM_DEVICE_ID.LOADPORT_RIGHT].ComPortName;
                cmbLpmRightBaudRate.Text = comPortsConns[(int)COM_DEVICE_ID.LOADPORT_RIGHT].ComBaudRate.ToString();

                //Loadcell
                cmbLoadcellPort.Text = comPortsConns[(int)COM_DEVICE_ID.LOADCELL].ComPortName;
                cmbLoadcellBaudRate.Text = comPortsConns[(int)COM_DEVICE_ID.LOADCELL].ComBaudRate.ToString();

                //Wbs1Temperature
                cmbWbs1TemperaturePort.Text = comPortsConns[(int)COM_DEVICE_ID.WBS1_TEMPERATURE].ComPortName;
                cmbWbs1TemperatureBaudRate.Text = comPortsConns[(int)COM_DEVICE_ID.WBS1_TEMPERATURE].ComBaudRate.ToString();

                //Wbs1 Peltier
                cmbWbs1PeltierPort1.Text = comPortsConns[(int)COM_DEVICE_ID.WBS1_PELTIER_1].ComPortName;
                cmbWbs1PeltierBaudRate1.Text = comPortsConns[(int)COM_DEVICE_ID.WBS1_PELTIER_1].ComBaudRate.ToString();
                cmbWbs1PeltierPort2.Text = comPortsConns[(int)COM_DEVICE_ID.WBS1_PELTIER_2].ComPortName;
                cmbWbs1PeltierBaudRate2.Text = comPortsConns[(int)COM_DEVICE_ID.WBS1_PELTIER_2].ComBaudRate.ToString();

                //FFU
                cmbFfuPort.Text = comPortsConns[(int)COM_DEVICE_ID.FFU].ComPortName;
                cmbFfuBaudRate.Text = comPortsConns[(int)COM_DEVICE_ID.FFU].ComBaudRate.ToString();

                //Lpm N2 Left Front
                cmbLpmN2LeftFrontPort.Text = comPortsConns[(int)COM_DEVICE_ID.LPM_N2_LEFT_FRONT].ComPortName;
                cmbLpmN2LeftFrontBaudRate.Text = comPortsConns[(int)COM_DEVICE_ID.LPM_N2_LEFT_FRONT].ComBaudRate.ToString();

                //Lpm N2 Left Rear
                cmbLpmN2LeftRearPort.Text = comPortsConns[(int)COM_DEVICE_ID.LPM_N2_LEFT_REAR].ComPortName;
                cmbLpmN2LeftRearBaudRate.Text = comPortsConns[(int)COM_DEVICE_ID.LPM_N2_LEFT_REAR].ComBaudRate.ToString();

                //Lpm N2 Right Front
                cmbLpmN2RightFrontPort.Text = comPortsConns[(int)COM_DEVICE_ID.LPM_N2_RIGHT_FRONT].ComPortName;
                cmbLpmN2RightFrontBaudRate.Text = comPortsConns[(int)COM_DEVICE_ID.LPM_N2_RIGHT_FRONT].ComBaudRate.ToString();

                //Lpm N2 Right Rear
                cmbLpmN2RightRearPort.Text = comPortsConns[(int)COM_DEVICE_ID.LPM_N2_RIGHT_REAR].ComPortName;
                cmbLpmN2RightRearBaudRate.Text = comPortsConns[(int)COM_DEVICE_ID.LPM_N2_RIGHT_REAR].ComBaudRate.ToString();

                //O2Sensor
                cmbO2Port.Text = comPortsConns[(int)COM_DEVICE_ID.O2_SENSOR].ComPortName;
                cmbO2BaudRate.Text = comPortsConns[(int)COM_DEVICE_ID.O2_SENSOR].ComBaudRate.ToString();

                //RobotArm
                txtRobotIpAddress.Text = ethernetConns[(int)ETHERNET.ROBOT_ARM].IpAddress;
                txtRobotPort.Text = ethernetConns[(int)ETHERNET.ROBOT_ARM].PortNo.ToString();

                //RFID loadport
                txtRfidIpAddress.Text = ethernetConns[(int)ETHERNET.RFID].IpAddress;
                txtRfidPort.Text = ethernetConns[(int)ETHERNET.RFID].PortNo.ToString();
            }
        }

        public void UpdateConnectionConfigFromUI(ref ComConnectInfo[] comPortsConns, ref EthernetConnectInfo[] ethernetConn)
        {
            //Loadport left
            var name = cmbLpmLeftPort.Text;
            var baudrate = Convert.ToInt32(cmbLpmLeftBaudRate.Text);
            comPortsConns[(int)COM_DEVICE_ID.LOADPORT_LEFT] = _procSetup.CreateAComInfo(name, baudrate);

            //LoadPort right
            name = cmbLpmRightPort.Text;
            baudrate = Convert.ToInt32(cmbLpmRightBaudRate.Text);
            comPortsConns[(int)COM_DEVICE_ID.LOADPORT_RIGHT] = _procSetup.CreateAComInfo(name, baudrate);
            
            //Loadcell
            name = cmbLoadcellPort.Text;
            baudrate = Convert.ToInt32(cmbLoadcellBaudRate.Text);
            comPortsConns[(int)COM_DEVICE_ID.LOADCELL] = _procSetup.CreateAComInfo(name, baudrate);

            //Wbs1Temperature
            name = cmbWbs1TemperaturePort.Text;
            baudrate = Convert.ToInt32(cmbWbs1TemperatureBaudRate.Text);
            comPortsConns[(int)COM_DEVICE_ID.WBS1_TEMPERATURE] = _procSetup.CreateAComInfo(name, baudrate);

            //Wbs1 Peltier
            name = cmbWbs1PeltierPort1.Text;
            baudrate = Convert.ToInt32(cmbWbs1PeltierBaudRate1.Text);
            comPortsConns[(int)COM_DEVICE_ID.WBS1_PELTIER_1] = _procSetup.CreateAComInfo(name, baudrate);
            name = cmbWbs1PeltierPort2.Text;
            baudrate = Convert.ToInt32(cmbWbs1PeltierBaudRate2.Text);
            comPortsConns[(int)COM_DEVICE_ID.WBS1_PELTIER_2] = _procSetup.CreateAComInfo(name, baudrate);

            //FFU
            name = cmbFfuPort.Text;
            baudrate = Convert.ToInt32(cmbFfuBaudRate.Text);
            comPortsConns[(int)COM_DEVICE_ID.FFU] = _procSetup.CreateAComInfo(name, baudrate);

            //Lpm N2 Left Front
            name = cmbLpmN2LeftFrontPort.Text;
            baudrate = Convert.ToInt32(cmbLpmN2LeftFrontBaudRate.Text);
            comPortsConns[(int)COM_DEVICE_ID.LPM_N2_LEFT_FRONT] = _procSetup.CreateAComInfo(name, baudrate);

            //Lpm N2 Left Rear
            name = cmbLpmN2LeftRearPort.Text;
            baudrate = Convert.ToInt32(cmbLpmN2LeftRearBaudRate.Text);
            comPortsConns[(int)COM_DEVICE_ID.LPM_N2_LEFT_REAR] = _procSetup.CreateAComInfo(name, baudrate);

            //Lpm N2 Right Front
            name = cmbLpmN2RightFrontPort.Text;
            baudrate = Convert.ToInt32(cmbLpmN2RightFrontBaudRate.Text);
            comPortsConns[(int)COM_DEVICE_ID.LPM_N2_RIGHT_FRONT] = _procSetup.CreateAComInfo(name, baudrate);

            //Lpm N2 Right Rear
            name = cmbLpmN2RightRearPort.Text;
            baudrate = Convert.ToInt32(cmbLpmN2RightRearBaudRate.Text);
            comPortsConns[(int)COM_DEVICE_ID.LPM_N2_RIGHT_REAR] = _procSetup.CreateAComInfo(name, baudrate);

            //O2 Sensor
            name = cmbO2Port.Text;
            baudrate = Convert.ToInt32(cmbO2BaudRate.Text);
            comPortsConns[(int)COM_DEVICE_ID.O2_SENSOR] = _procSetup.CreateAComInfo(name, baudrate);

            //RobotArm
            var ipAddress = txtRobotIpAddress.Text;
            var port = Convert.ToInt32(txtRobotPort.Text);
            ethernetConn[(int)ETHERNET.ROBOT_ARM] = _procSetup.CreateAEthernetInfo(ipAddress, port);

            //Rfid
            ipAddress = txtRfidIpAddress.Text;
            port = Convert.ToInt32(txtRfidPort.Text);
            ethernetConn[(int)ETHERNET.RFID] = _procSetup.CreateAEthernetInfo(ipAddress, port);
        }

        public void UpdateUIControl()
        {
            EnableComportUI(COM_DEVICE_ID.LOADPORT_LEFT, _procDevice.LoadPortLeft.IsDeviceOpened);
            EnableComportUI(COM_DEVICE_ID.LOADPORT_RIGHT, _procDevice.LoadPortRight.IsDeviceOpened);
            EnableComportUI(COM_DEVICE_ID.LOADCELL, _procDevice.Loadcell.IsOpen);
            EnableComportUI(COM_DEVICE_ID.WBS1_TEMPERATURE, _procDevice.Wbs1Temperature.IsDeviceOpened);
            EnableComportUI(COM_DEVICE_ID.WBS1_PELTIER_1, _procDevice.Wbs1Peltier[0].IsDeviceOpened);
            EnableComportUI(COM_DEVICE_ID.WBS1_PELTIER_2, _procDevice.Wbs1Peltier[1].IsDeviceOpened);
            EnableComportUI(COM_DEVICE_ID.FFU, _procDevice.Ffu.IsDeviceOpened);
            EnableComportUI(COM_DEVICE_ID.LPM_N2_LEFT_FRONT, _procDevice.LpmN2LeftFront.IsDeviceOpened);
            EnableComportUI(COM_DEVICE_ID.LPM_N2_LEFT_REAR, _procDevice.LpmN2LeftRear.IsDeviceOpened);
            EnableComportUI(COM_DEVICE_ID.LPM_N2_RIGHT_FRONT, _procDevice.LpmN2RightFront.IsDeviceOpened);
            EnableComportUI(COM_DEVICE_ID.LPM_N2_RIGHT_REAR, _procDevice.LpmN2RightRear.IsDeviceOpened);
            EnableComportUI(COM_DEVICE_ID.O2_SENSOR, _procDevice.O2Sensor.IsDeviceOpened);
            EnableEthernetUI(ETHERNET.ROBOT_ARM, _procDevice.RobotArm.IsDeviceOpened);
            EnableEthernetUI(ETHERNET.RFID, _procDevice.Rfid.IsDeviceOpened);
        }

        public void EnableComportUI(COM_DEVICE_ID comdevID, bool IsEnable)
        {
            switch (comdevID)
            {
                case COM_DEVICE_ID.LOADPORT_LEFT:
                    btnLpmLeftOpen.Enabled = !IsEnable;
                    btnLpmLeftClose.Enabled = IsEnable;
                    btnLpmLeftInit.Enabled = IsEnable;
                    if (IsEnable)
                    {
                        lblLpmLeftStatus.Text = "CONNECT";
                        lblLpmLeftStatus.BackColor = Color.Lime;
                    }
                    else
                    {
                        lblLpmLeftStatus.Text = "DISCONNECT";
                        lblLpmLeftStatus.BackColor = Color.Red;
                    }
                    break;

                case COM_DEVICE_ID.LOADPORT_RIGHT:
                    btnLpmRightOpen.Enabled = !IsEnable;
                    btnLpmRightClose.Enabled = IsEnable;
                    btnLpmRightInit.Enabled = IsEnable;
                    if (IsEnable)
                    {
                        lblLpmRightStatus.Text = "CONNECT";
                        lblLpmRightStatus.BackColor = Color.Lime;
                    }
                    else
                    {
                        lblLpmRightStatus.Text = "DISCONNECT";
                        lblLpmRightStatus.BackColor = Color.Red;
                    }
                    break;
                    
                case COM_DEVICE_ID.LOADCELL:
                    btnLoadcellOpen.Enabled = !IsEnable;
                    btnLoadcellClose.Enabled = IsEnable;
                    if (IsEnable)
                    {
                        lblLoadcellStatus.Text = "CONNECT";
                        lblLoadcellStatus.BackColor = Color.Lime;
                    }
                    else
                    {
                        lblLoadcellStatus.Text = "DISCONNECT";
                        lblLoadcellStatus.BackColor = Color.Red;
                    }
                    break;

                case COM_DEVICE_ID.FFU:
                    btnFfuOpen.Enabled = !IsEnable;
                    btnFfuClose.Enabled = IsEnable;
                    if (IsEnable)
                    {
                        lblFfuStatus.Text = "CONNECT";
                        lblFfuStatus.BackColor = Color.Lime;
                    }
                    else
                    {
                        lblFfuStatus.Text = "DISCONNECT";
                        lblFfuStatus.BackColor = Color.Red;
                    }
                    break;

                case COM_DEVICE_ID.WBS1_TEMPERATURE:
                    btnWbs1TemperatureOpen.Enabled = !IsEnable;
                    btnWbs1TemperatureClose.Enabled = IsEnable;
                    if (IsEnable)
                    {
                        lblWbs1TemperatureStatus.Text = "CONNECT";
                        lblWbs1TemperatureStatus.BackColor = Color.Lime;
                    }
                    else
                    {
                        lblWbs1TemperatureStatus.Text = "DISCONNECT";
                        lblWbs1TemperatureStatus.BackColor = Color.Red;
                    }
                    break;

                case COM_DEVICE_ID.WBS1_PELTIER_1:
                    btnWbs1PeltierOpen1.Enabled = !IsEnable;
                    btnWbs1PeltierClose1.Enabled = IsEnable;
                    if (IsEnable)
                    {
                        lblWbs1PeltierStatus1.Text = "CONNECT";
                        lblWbs1PeltierStatus1.BackColor = Color.Lime;
                    }
                    else
                    {
                        lblWbs1PeltierStatus1.Text = "DISCONNECT";
                        lblWbs1PeltierStatus1.BackColor = Color.Red;
                    }
                    break;

                case COM_DEVICE_ID.WBS1_PELTIER_2:
                    btnWbs1PeltierOpen2.Enabled = !IsEnable;
                    btnWbs1PeltierClose2.Enabled = IsEnable;
                    if (IsEnable)
                    {
                        lblWbs1PeltierStatus2.Text = "CONNECT";
                        lblWbs1PeltierStatus2.BackColor = Color.Lime;
                    }
                    else
                    {
                        lblWbs1PeltierStatus2.Text = "DISCONNECT";
                        lblWbs1PeltierStatus2.BackColor = Color.Red;
                    }
                    break;

                case COM_DEVICE_ID.LPM_N2_LEFT_FRONT:
                    btnLpmN2LeftFrontOpen.Enabled = !IsEnable;
                    btnLpmN2LeftFrontClose.Enabled = IsEnable;
                    if (IsEnable)
                    {
                        lblLpmN2LeftFrontStatus.Text = "CONNECT";
                        lblLpmN2LeftFrontStatus.BackColor = Color.Lime;
                    }
                    else
                    {
                        lblLpmN2LeftFrontStatus.Text = "DISCONNECT";
                        lblLpmN2LeftFrontStatus.BackColor = Color.Red;
                    }
                    break;

                case COM_DEVICE_ID.LPM_N2_LEFT_REAR:
                    btnLpmN2LeftRearOpen.Enabled = !IsEnable;
                    btnLpmN2LeftRearClose.Enabled = IsEnable;
                    if (IsEnable)
                    {
                        lblLpmN2LeftRearStatus.Text = "CONNECT";
                        lblLpmN2LeftRearStatus.BackColor = Color.Lime;
                    }
                    else
                    {
                        lblLpmN2LeftRearStatus.Text = "DISCONNECT";
                        lblLpmN2LeftRearStatus.BackColor = Color.Red;
                    }
                    break;

                case COM_DEVICE_ID.LPM_N2_RIGHT_FRONT:
                    btnLpmN2RightFrontOpen.Enabled = !IsEnable;
                    btnLpmN2RightFrontClose.Enabled = IsEnable;
                    if (IsEnable)
                    {
                        lblLpmN2RightFrontStatus.Text = "CONNECT";
                        lblLpmN2RightFrontStatus.BackColor = Color.Lime;
                    }
                    else
                    {
                        lblLpmN2RightFrontStatus.Text = "DISCONNECT";
                        lblLpmN2RightFrontStatus.BackColor = Color.Red;
                    }
                    break;

                case COM_DEVICE_ID.LPM_N2_RIGHT_REAR:
                    btnLpmN2RightRearOpen.Enabled = !IsEnable;
                    btnLpmN2RightRearClose.Enabled = IsEnable;
                    if (IsEnable)
                    {
                        lblLpmN2RightRearStatus.Text = "CONNECT";
                        lblLpmN2RightRearStatus.BackColor = Color.Lime;
                    }
                    else
                    {
                        lblLpmN2RightRearStatus.Text = "DISCONNECT";
                        lblLpmN2RightRearStatus.BackColor = Color.Red;
                    }
                    break;

                case COM_DEVICE_ID.O2_SENSOR:
                    btnO2Open.Enabled = !IsEnable;
                    btnO2Close.Enabled = IsEnable;
                    if (IsEnable)
                    {
                        lblO2Status.Text = "CONNECT";
                        lblO2Status.BackColor = Color.Lime;
                    }
                    else
                    {
                        lblO2Status.Text = "DISCONNECT";
                        lblO2Status.BackColor = Color.Red;
                    }
                    break;
            }
        }

        public void EnableEthernetUI(ETHERNET etherdevID, bool IsEnable)
        {
            switch (etherdevID)
            {
                case ETHERNET.ROBOT_ARM:
                    btnRobotOpen.Enabled = !IsEnable;
                    btnRobotClose.Enabled = IsEnable;
                    btnRobotInit.Enabled = IsEnable;
                    if (IsEnable)
                    {
                        lblRobotStatus.Text = "CONNECT";
                        lblRobotStatus.BackColor = Color.Lime;
                    }
                    else
                    {
                        lblRobotStatus.Text = "DISCONNECT";
                        lblRobotStatus.BackColor = Color.Red;
                    }
                    break;

                case ETHERNET.RFID:
                    btnRfidOpen.Enabled = !IsEnable;
                    btnRfidClose.Enabled = IsEnable;
                    btnRfidLeftRead.Enabled = IsEnable;
                    btnRfidRightRead.Enabled = IsEnable;
                    if (IsEnable)
                    {
                        lblRfidStatus.Text = "CONNECT";
                        lblRfidStatus.BackColor = Color.Lime;
                    }
                    else
                    {
                        lblRfidStatus.Text = "DISCONNECT";
                        lblRfidStatus.BackColor = Color.Red;
                    }
                    break;
            }
        }

        public void DisplayLoadcell()
        {
            var strMsg = string.Empty;

            try
            {
                this.Invoke(new EventHandler(delegate
                {
                    lblLoadcellData.Text = string.Format("{0:F6}", Convert.ToDecimal(Math.Round(_procDevice.Loadcell.Value, 6))); ;
                }));
            }
            catch
            {
                strMsg = "Setup Connect Display Loadcell Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
        }

        public void DisplayWbs1Temperature()
        {
            var strMsg = string.Empty;

            try
            {
                this.Invoke(new EventHandler(delegate
                {
                    lblWbs1TemperatureData.Text = _procDevice.Wbs1Temperature.Value.ToString();
                }));
            }
            catch
            {
                strMsg = "Setup Connect Display Wbs1 Temperature Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING);
            }
        }
        #region <Winform events>
        private void PortOpen(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var btn = sender as RadButton;
            var tag = btn.Tag.ToString();

            try
            {
                strMsg = tag + " Port Open Button Click.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

                switch (tag)
                {
                    case "LPM LEFT":                        
                        string err = string.Empty;
                        grpConnect.Enabled = false;
                        _procDevice.LoadPortLeft.Open(LOADPORT_ID.LEFT, out err, false);
                        break;

                    case "LPM RIGHT":
                        err = string.Empty;
                        grpConnect.Enabled = false;
                        _procDevice.LoadPortRight.Open(LOADPORT_ID.RIGHT, out err, false);
                        break;

                    case "ROBOT":
                        grpConnect.Enabled = false;
                        _procDevice.RobotArm.ConnectDevice();
                        break;

                    case "LOADCELL":
                        grpConnect.Enabled = false;
                        _procDevice.Loadcell.Open();
                        break;

                    case "FFU":
                        grpConnect.Enabled = false;
                        _procDevice.Ffu.Open();
                        break;

                    case "WBS1 TEMPERATURE":
                        grpConnect.Enabled = false;
                        _procDevice.Wbs1Temperature.Open();
                        break;

                    case "WBS1 PELTIER 1":
                        grpConnect.Enabled = false;
                        _procDevice.Wbs1Peltier[0].Open(0);
                        break;

                    case "WBS1 PELTIER 2":
                        grpConnect.Enabled = false;
                        _procDevice.Wbs1Peltier[1].Open(1);
                        break;

                    case "LPM N2 LEFT FRONT":
                        grpConnect.Enabled = false;
                        _procDevice.LpmN2LeftFront.Open(DEVICE_MODULE_ID.LPM_N2_LEFT_FRONT);
                        break;

                    case "LPM N2 LEFT REAR":
                        grpConnect.Enabled = false;
                        _procDevice.LpmN2LeftRear.Open(DEVICE_MODULE_ID.LPM_N2_LEFT_REAR);
                        break;

                    case "LPM N2 RIGHT FRONT":
                        grpConnect.Enabled = false;
                        _procDevice.LpmN2RightFront.Open(DEVICE_MODULE_ID.LPM_N2_RIGHT_FRONT);
                        break;

                    case "LPM N2 RIGHT REAR":
                        grpConnect.Enabled = false;
                        _procDevice.LpmN2RightRear.Open(DEVICE_MODULE_ID.LPM_N2_RIGHT_REAR);
                        break;

                    case "O2 SENSOR":
                        grpConnect.Enabled = false;
                        _procDevice.O2Sensor.Open();
                        break;

                    case "RFID":
                        grpConnect.Enabled = false;
                        _procDevice.Rfid.ConnectDevice();
                        break;
                }
            }
            catch
            {
                strMsg = tag + " Port Open Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                UpdateUIControl();
                grpConnect.Enabled = true;
            }
        }

        private void PortClose(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var btn = sender as RadButton;
            var tag = btn.Tag.ToString();

            try
            {
                strMsg = tag + " Port Close Button Click.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);
                
                switch (tag)
                {
                    case "LPM LEFT":
                        grpConnect.Enabled = false;
                        _procDevice.LoadPortLeft.Close();
                        break;

                    case "LPM RIGHT":
                        grpConnect.Enabled = false;
                        _procDevice.LoadPortRight.Close();
                        break;

                    case "ROBOT":
                        grpConnect.Enabled = false;
                        _procDevice.RobotArm.CloseDevice();
                        break;

                    case "LOADCELL":
                        grpConnect.Enabled = false;
                        _procDevice.Loadcell.Close();
                        break;

                    case "FFU":
                        grpConnect.Enabled = false;
                        _procDevice.Ffu.Close();
                        break;

                    case "WBS1 TEMPERATURE":
                        grpConnect.Enabled = false;
                        _procDevice.Wbs1Temperature.Close();
                        break;

                    case "WBS1 PELTIER 1":
                        grpConnect.Enabled = false;
                        _procDevice.Wbs1Peltier[0].Close();
                        break;

                    case "WBS1 PELTIER 2":
                        grpConnect.Enabled = false;
                        _procDevice.Wbs1Peltier[1].Close();
                        break;

                    case "LPM N2 LEFT FRONT":
                        grpConnect.Enabled = false;
                        _procDevice.LpmN2LeftFront.Close();
                        break;

                    case "LPM N2 LEFT REAR":
                        grpConnect.Enabled = false;
                        _procDevice.LpmN2LeftRear.Close();
                        break;

                    case "LPM N2 RIGHT FRONT":
                        grpConnect.Enabled = false;
                        _procDevice.LpmN2RightFront.Close();
                        break;

                    case "LPM N2 RIGHT REAR":
                        grpConnect.Enabled = false;
                        _procDevice.LpmN2RightRear.Close();
                        break;

                    case "O2 SENSOR":
                        grpConnect.Enabled = false;
                        _procDevice.O2Sensor.Close();
                        break;

                    case "RFID":
                        grpConnect.Enabled = false;
                        _procDevice.Rfid.CloseDevice();
                        break;
                }
            }
            catch
            {
                strMsg = tag + " Port Close Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                UpdateUIControl();
                grpConnect.Enabled = true;
            }
        }

        private void btnInit(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var btn = sender as RadButton;
            var tag = btn.Tag.ToString();
            var popupMsg = new POPUP_MESSAGE_BOX();

            try
            {
                strMsg = tag + " Init Button Click.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

                _procDevice.ClsError();

                switch (tag)
                {
                    case "LPM LEFT":
                        if (!_procDevice.CheckOpenedADevice(DEVICE_MODULE_ID.LOADPORT_LEFT))
                        {
                            strMsg = tag + " Device port is closed.";
                            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                            return;
                        }

                        strMsg = "Do you want to initialize the Left Loadport?";
                        popupMsg.SetWorkText(strMsg, true, true);
                        if (popupMsg.DialogResult == DialogResult.No)
                            return;

                        grpConnect.Enabled = false;
                        Thread.Sleep(100);
                        // Do Initialize lom
                        if (_procDevice.InitializeLoadPort(LOADPORT_ID.LEFT) == _FALSE)
                        {
                            WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                            return;
                        }
                        else
                        {
                            strMsg = tag + " has completed the initialization.";
                            WriteLog(strMsg);
                        }

                        if (!_procDevice.CheckInitADevice(DEVICE_MODULE_ID.LOADPORT_LEFT))
                        {
                            WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                            return;
                        }
                        break;

                    case "LPM RIGHT":
                        if (!_procDevice.CheckOpenedADevice(DEVICE_MODULE_ID.LOADPORT_RIGHT))
                        {
                            strMsg = tag + " Device port is closed.";
                            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                            return;
                        }

                        strMsg = "Do you want to initialize the Right Loadport?";
                        popupMsg.SetWorkText(strMsg, true, true);
                        if (popupMsg.DialogResult == DialogResult.No)
                            return;

                        grpConnect.Enabled = false;
                        Thread.Sleep(100);
                        // Do Initialize lom
                        if(_procDevice.InitializeLoadPort(LOADPORT_ID.RIGHT) == _FALSE)
                        {
                            WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                            return;
                        }
                        else
                        {
                            strMsg = tag + " has completed the initialization.";
                            WriteLog(strMsg);
                        }

                        if (!_procDevice.CheckInitADevice(DEVICE_MODULE_ID.LOADPORT_RIGHT))
                        {
                            WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                            return;
                        }
                        break;

                    case "ROBOT":
                        if (!_procDevice.CheckOpenedADevice(DEVICE_MODULE_ID.ROBOT_ARM))
                        {
                            strMsg = tag + " Device port is closed.";
                            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                            return;
                        }

                        strMsg = "Start Initialize Robot arm.";
                        popupMsg.SetWorkText(strMsg, true, true);
                        if (popupMsg.DialogResult == DialogResult.No)
                            return;

                        grpConnect.Enabled = false;
                        Thread.Sleep(100);
                        // Do Initialize
                        if(_procDevice.InitializeRobotArm() == _FALSE)
                        {
                            WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                            return;
                        }
                        else
                        {
                            strMsg = tag + " has completed the initialization.";
                            WriteLog(strMsg);
                        }

                        if (!_procDevice.CheckInitADevice(DEVICE_MODULE_ID.ROBOT_ARM))
                        {
                            WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                            return;
                        }
                        break;
                }

                strMsg = tag + " Initialize Successfully!!";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WORK, SHOW_MSB._TRUE);
            }
            catch
            {
                strMsg = tag + " Init Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                grpConnect.Enabled = true;
                popupMsg.Dispose();
            }
        }

        private void btnRfidRead(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            var btn = sender as RadButton;
            var tag = btn.Tag.ToString();
            lblRfid.Text = string.Empty;

            try
            {
                strMsg = tag + " Read Button Click.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

                switch (tag)
                {
                    case "RFID LEFT":
                        string strRfid = string.Empty;
                        grpConnect.Enabled = false;
                        Thread.Sleep(100);
                        if (_procDevice.ReadRfidInfo(LOADPORT_ID.LEFT, ref strRfid) == RETURN_CODE._FALSE)
                        {
                            WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                            break;
                        }
                        lblRfid.Text = strRfid;
                        break;

                    case "RFID RIGHT":
                        strRfid = string.Empty;
                        grpConnect.Enabled = false;
                        Thread.Sleep(100);
                        if(_procDevice.ReadRfidInfo(LOADPORT_ID.RIGHT, ref strRfid) == RETURN_CODE._FALSE)
                        {
                            WriteLog(_procDevice.ErrorDescription, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
                            break;
                        }
                        lblRfid.Text = strRfid;
                        break;
                }
            }
            catch
            {
                strMsg = tag + " Read Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.ERROR, SHOW_MSB._TRUE);
            }
            finally
            {
                grpConnect.Enabled = true;
            }
        }
        #endregion </Winform events>
    }
}
