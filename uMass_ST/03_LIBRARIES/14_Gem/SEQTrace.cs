using System;
using System.Windows.Forms;
using System.IO;

namespace uMass_ST.Libraries
{
    public delegate void setTrace(Control ctr, string sTrace); 

    public class CStringList
    {
        public const int MAX_STRING_CNT = 20000;
        public int Count = 0;
        public string[] m_sItem = new string[MAX_STRING_CNT];

        public CStringList()
        {
            Clear();
        }

        public void Clear()
        {
            for (int i = 0; i < MAX_STRING_CNT; i++)
            {
                m_sItem[i] = "";
            }
            Count = 0;
        }
        public string GetString(int iIndex)
        {
            if (iIndex >= Count) return "";
            if (iIndex < 0) return "";

            return m_sItem[iIndex];
        }

        public bool Add(string sItem)
        {
            if (Count + 2 >= MAX_STRING_CNT) return false;
            m_sItem[Count] = sItem;
            Count++;
            return true;
        }

        public bool Delete(int iIndex)
        {
            if (Count <= 0) return false;

            for (int i = iIndex; i < Count; i++)
            {
                m_sItem[i] = m_sItem[i + 1];
                m_sItem[i + 1] = "";
            }
            Count--;
            return true;
        }

        public void LoadFromFile(string sPath)
        {
            Clear();

            string fileName = sPath;
            string mStr;
            try
            {
                if (!File.Exists(fileName)) return;
                StreamReader ReadFile = new StreamReader(fileName);
                while (ReadFile.Peek() != -1)
                {
                    mStr = ReadFile.ReadLine();
                    if (mStr == null)
                    {
                        ReadFile.Close();
                        return;
                    }
                    m_sItem[Count++] = mStr;
                    if (Count >= MAX_STRING_CNT)
                    {
                        ReadFile.Close();
                        return;
                    }
                }
                ReadFile.Close();
            }
            catch (System.Exception e)
            {
                MessageBox.Show(e.ToString() + "Load file fail.");
            }
        }

        public void SaveToFile(string sPath, string sFileName)
        {
            String FileName = sPath + "\\" + sFileName;
            try
            {
                if (!Directory.Exists(sPath)) Directory.CreateDirectory(sPath);
                StreamWriter writeFile = new StreamWriter(FileName, false, System.Text.Encoding.Default);

                for (int i = 0; i < Count; i++)
                {
                    writeFile.WriteLine(m_sItem[i]);
                }
                writeFile.Close();
            }
            catch (System.Exception e)
            {
                MessageBox.Show(e.ToString() + "Save file fail.");
            }
        }
    }

    public class SEQTrace
    {
        private string m_sBeforeData = ""; 
        //Thread m_thLog;
        private CStringList m_slTrace;
        private string m_sClassName;
        private string m_sDirectoryPath;
        private string m_sWorkingDays;
        private string m_sWriteDirectoryPaht;
        private int    m_iListBoxLine;
        private bool   m_bDisPlayLog = false;
        private bool   m_bSetListBox = false;
        public ListBox m_lbMain = null;
        
        public Timer m_tTimer = new Timer();
        public SEQTrace(string sClassName, string sDirectory = "\\SYSTEM\\TRACE", bool bDisPlayLog = false, int iListBoxLine = 200)
        {
            m_tTimer.Tick += new EventHandler(DoProcess);
            m_tTimer.Interval = 1;
            
            m_slTrace = new CStringList();
            
            m_sClassName = sClassName;
            m_iListBoxLine = iListBoxLine;
            
            m_sDirectoryPath = "D:\\Log" + sDirectory;
            if (!Directory.Exists(m_sDirectoryPath)) Directory.CreateDirectory(m_sDirectoryPath);
            m_sWriteDirectoryPaht = "";

            m_bDisPlayLog = bDisPlayLog; 

            m_tTimer.Start(); 
        }

        public void SetListBox(ListBox lbMain)
        {

            if (!m_bDisPlayLog) return;
            if (!m_bSetListBox)
            {
                m_lbMain = lbMain;
                m_bSetListBox = true;
            }
        }

        public void DoProcess(object sender, EventArgs e)
        {
            m_tTimer.Enabled = false;

            WriteLog(m_slTrace.GetString(0));
            m_slTrace.Delete(0);

            m_tTimer.Enabled = true;
        }

        public void Trace(string sTrace)
        {
            m_slTrace.Add(sTrace);
        }

        private void WriteLog(string sTrace)
        {
            try
            {
                if (sTrace == m_sBeforeData) return;
                if (sTrace == "")            return;
                m_sBeforeData = sTrace; 
                int ss = DateTime.Now.Second;
                int mm = DateTime.Now.Minute;
                int hh = DateTime.Now.Hour;
                int ms = DateTime.Now.Millisecond;
                string Date = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day;

                if (m_sWorkingDays != Date)
                {
                    m_sWorkingDays = Date;
                    m_sWriteDirectoryPaht = m_sDirectoryPath + "\\" + m_sWorkingDays;
                }

                string FileName = m_sWriteDirectoryPaht + "\\Trace_" + m_sWorkingDays + ".INI";

                if (!Directory.Exists(m_sWriteDirectoryPaht)) Directory.CreateDirectory(m_sWriteDirectoryPaht);
                StreamWriter writeFile = new StreamWriter(FileName, true, System.Text.Encoding.Default);

                string sWriteStr = string.Format("{0}  {1:00}:{2:00}:{3:00}:{4:000}\t{5}", Date, hh, mm, ss, ms, sTrace);

                sWriteStr = sWriteStr.Replace("\0", "");
                writeFile.WriteLine(sWriteStr);
                writeFile.Close();

                if (!m_bDisPlayLog) return;
                if (m_bSetListBox && m_lbMain != null)
                {
                    DisplayLog(m_lbMain, sWriteStr);
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.ToString());
            }
        }

        private void DisplayLog(Control ctr, string sTrace)
        {
            try
            {

                if (ctr.InvokeRequired)
                {
                    setTrace stLB = new setTrace(DisplayLog);
                    ctr.Invoke(stLB, ctr, sTrace);

                }
                else
                {
                    if (m_lbMain == null) return;
                    if (m_lbMain.Items.Count >= m_iListBoxLine && m_lbMain.Items.Count != 0) m_lbMain.Items.RemoveAt(0);
                    m_lbMain.Items.Add(sTrace);
                    m_lbMain.SelectedIndex = m_lbMain.Items.Count - 1;
                    m_lbMain.ClearSelected();
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.ToString());
            }
        }
    }

}
