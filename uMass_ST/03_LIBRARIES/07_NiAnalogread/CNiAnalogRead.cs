 using NationalInstruments.DAQmx;

using System;
using System.Linq;
using System.Windows.Forms;
using NationalInstruments;
using uMass_ST.Processes;

namespace uMass_ST.Libraries
{
    public class CNiAnalogRead
    {
        private ProcessDevice _procDevice;

        Task m_niTask;

        private double[] m_values;

        public double[] CurData
        {
            get { return m_values; }
        }

        public bool IsDeviceOpened { set; get; }

        AnalogMultiChannelReader analogInReader;
        AsyncCallback m_Callback;
        int m_nSampleingCount;
        private AnalogWaveform<double>[] data;

        public CNiAnalogRead(ProcessDevice procDevice)
        {
            _procDevice = procDevice;

            IsDeviceOpened = false;
        }

        //All Sensor Read
        public void SensorReadStart(double rate, int Sampling, AITerminalConfiguration mode = (AITerminalConfiguration)(-1), params string[] ioNames)
        {
            try
            {
                if (m_niTask != null) return;
                if (analogInReader != null) analogInReader = null;
                if (m_Callback != null) m_Callback = null;

                m_niTask = new Task();

                m_values = new double[ioNames.Length];

                m_niTask.AIChannels.CreateCurrentChannel(ioNames[0], "", (AITerminalConfiguration)(-1), 0, 0.02, AICurrentUnits.Amps);

                for (int nCnt = 1; nCnt < 3; nCnt++)
                    m_niTask.AIChannels.CreateVoltageChannel(ioNames[nCnt], "", mode, 0, 10, AIVoltageUnits.Volts);

                for (int nCnt = 3; nCnt < ioNames.Length; nCnt++)
                    m_niTask.AIChannels.CreateThermocoupleChannel(ioNames[nCnt], "", 0, 100, AIThermocoupleType.K, AITemperatureUnits.DegreesC);

                m_niTask.Timing.ConfigureSampleClock("", rate, SampleClockActiveEdge.Rising, SampleQuantityMode.ContinuousSamples, 1000);

                m_niTask.Control(TaskAction.Verify);
                analogInReader = new AnalogMultiChannelReader(m_niTask.Stream);
                m_Callback = new AsyncCallback(AnalogInCallback);

                m_nSampleingCount = Sampling;
                analogInReader.SynchronizeCallbacks = true;
                analogInReader.BeginReadWaveform(m_nSampleingCount, m_Callback, m_niTask);
                IsDeviceOpened = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                Close();
            }
        }

        //전류 읽기
        public void CurrentReadStart(double min, double max, double rate, int Sampling, double resister = 0, params string[] ioNames)
        {
            try
            {
                if (m_niTask != null) return;
                if (analogInReader != null) analogInReader = null;
                if (m_Callback != null) m_Callback = null;

                m_niTask = new Task();

                m_values = new double[ioNames.Length];
                for (int nCnt = 0; nCnt < ioNames.Length; nCnt++)
                {
                    if (resister == 0)
                        m_niTask.AIChannels.CreateCurrentChannel(ioNames[nCnt], "", (AITerminalConfiguration)(-1), min, max, AICurrentUnits.Amps);
                    else
                        m_niTask.AIChannels.CreateCurrentChannel(ioNames[nCnt], "", (AITerminalConfiguration)(-1), min, max, resister, AICurrentUnits.Amps);
                }

                m_niTask.Timing.ConfigureSampleClock("", rate, SampleClockActiveEdge.Rising, SampleQuantityMode.ContinuousSamples, 1000);

                m_niTask.Control(TaskAction.Verify);
                analogInReader = new AnalogMultiChannelReader(m_niTask.Stream);
                m_Callback = new AsyncCallback(AnalogInCallback);

                m_nSampleingCount = Sampling;
                analogInReader.SynchronizeCallbacks = true;
                analogInReader.BeginReadWaveform(m_nSampleingCount, m_Callback, m_niTask);
                IsDeviceOpened = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                Close();
            }
        }

        //전압 읽기
        public void VoltReadStart(double min, double max, double rate, int Sampling, params string[] ioNames)
        {
            try
            {
                if (m_niTask != null) return;
                if (analogInReader != null) analogInReader = null;
                if (m_Callback != null) m_Callback = null;

                m_niTask = new Task();

                m_values = new double[ioNames.Length];
                for (int nCnt = 0; nCnt < ioNames.Length; nCnt++)
                    m_niTask.AIChannels.CreateVoltageChannel(ioNames[nCnt], "", (AITerminalConfiguration)(-1), min, max, AIVoltageUnits.Volts);

                m_niTask.Timing.ConfigureSampleClock("", rate, SampleClockActiveEdge.Rising, SampleQuantityMode.ContinuousSamples, 1000);

                m_niTask.Control(TaskAction.Verify);
                analogInReader = new AnalogMultiChannelReader(m_niTask.Stream);
                m_Callback = new AsyncCallback(AnalogInCallback);

                m_nSampleingCount = Sampling;
                analogInReader.SynchronizeCallbacks = true;
                analogInReader.BeginReadWaveform(m_nSampleingCount, m_Callback, m_niTask);
                IsDeviceOpened = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                Close();
            }
        }

        //전압 읽기
        public void VoltReadStart(double min, double max, double rate, int Sampling, AITerminalConfiguration mode = (AITerminalConfiguration)(-1), params string[] ioNames)
        {
            try
            {
                if (m_niTask != null) return;
                if (analogInReader != null) analogInReader = null;
                if (m_Callback != null) m_Callback = null;

                m_niTask = new Task();

                m_values = new double[ioNames.Length];

                for (int nCnt = 0; nCnt < ioNames.Length; nCnt++)
                    m_niTask.AIChannels.CreateVoltageChannel(ioNames[nCnt], "", mode, min, max, AIVoltageUnits.Volts);

                m_niTask.Timing.ConfigureSampleClock("", rate, SampleClockActiveEdge.Rising, SampleQuantityMode.ContinuousSamples, 1000);

                m_niTask.Control(TaskAction.Verify);
                analogInReader = new AnalogMultiChannelReader(m_niTask.Stream);
                m_Callback = new AsyncCallback(AnalogInCallback);

                m_nSampleingCount = Sampling;
                analogInReader.SynchronizeCallbacks = true;
                analogInReader.BeginReadWaveform(m_nSampleingCount, m_Callback, m_niTask);
                IsDeviceOpened = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                Close();
            }
        }

        //온도 읽기
        public void TemperatureReadStart(double min, double max, double rate, int Sampling, params string[] ioNames)
        {
            try
            {
                if (m_niTask != null) return;
                if (analogInReader != null) analogInReader = null;
                if (m_Callback != null) m_Callback = null;

                m_niTask = new Task();

                m_values = new double[ioNames.Length];

                for (int nCnt = 0; nCnt < ioNames.Length; nCnt++)
                    m_niTask.AIChannels.CreateThermocoupleChannel(ioNames[nCnt], "", min, max, AIThermocoupleType.K, AITemperatureUnits.DegreesC);


                m_niTask.Timing.ConfigureSampleClock("", rate, SampleClockActiveEdge.Rising, SampleQuantityMode.ContinuousSamples, 1000);

                m_niTask.Control(TaskAction.Verify);
                analogInReader = new AnalogMultiChannelReader(m_niTask.Stream);
                m_Callback = new AsyncCallback(AnalogInCallback);

                m_nSampleingCount = Sampling;
                analogInReader.SynchronizeCallbacks = true;
                analogInReader.BeginReadWaveform(m_nSampleingCount, m_Callback, m_niTask);
                IsDeviceOpened = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                Close();
            }
        }

        //값 들어오는 함수 콜백
        private void AnalogInCallback(IAsyncResult ar)
        {
            try
            {
                if (m_niTask != null && m_niTask == ar.AsyncState)
                {
                    // Read the available data from the channels
                    data = analogInReader.EndReadWaveform(ar);
                    double[] buffer = new double[m_values.Length];

                    for (int nCnt = 0; nCnt < data.Length; nCnt++)
                    {
                        for (int nCnt2 = 0; nCnt2 < data[nCnt].Samples.Count(); nCnt2++)
                            buffer[nCnt] += data[nCnt].Samples[nCnt2].Value;

                        CurData[nCnt] = buffer[nCnt] / data[nCnt].Samples.Count();
                    }

                    analogInReader.BeginMemoryOptimizedReadWaveform(m_nSampleingCount, m_Callback, m_niTask, data);
                }
            }
            catch
            {
                string[] strVirtualName = m_niTask.AIChannels.All.VirtualName.Split('/');

                m_niTask.Dispose();
                m_niTask = null;

                string[] names = new string[3];
                names[0] = "cDAQ9189-1F73C10Mod2/ai0";
                names[1] = "cDAQ9189-1F73C10Mod3/ai0";
                names[2] = "cDAQ9189-1F73C10Mod3/ai2";
                //names[3] = "cDAQ9189-1F73C10Mod4/ai0";
                //names[4] = "cDAQ9189-1F73C10Mod4/ai1";

                _procDevice.NiDigital.SensorReadStart(10000, 1000, NationalInstruments.DAQmx.AITerminalConfiguration.Rse, names);
            }
        }

        //정지
        public void Stop()
        {
            m_niTask.Dispose();
            m_niTask = null;
        }
        
        //포트 이름 가져오기
        public static string[] GetDeviceName()
        {
            return DaqSystem.Local.GetPhysicalChannels(PhysicalChannelTypes.AI, PhysicalChannelAccess.External);
        }
        
        //닫기
        public void Close()
        {
            if (m_niTask != null)
            {
                m_niTask.Dispose();
                 m_niTask = null;
            }

            if (analogInReader != null) analogInReader = null;
            if (m_Callback != null) m_Callback = null;
        }
    }
}
