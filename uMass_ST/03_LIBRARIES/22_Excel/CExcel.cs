using System;
using System.IO;
using System.Windows.Forms;
using System.Runtime.InteropServices;

using Telerik.WinControls.UI;

using Excel = Microsoft.Office.Interop.Excel;

using uMass_ST.Definitions;

namespace uMass_ST.Libraries
{
    public class CExcel
    {
        Excel.Application excelApp;
        Excel.Workbook wb;
        Excel.Worksheet ws;

        object[,] data;
        string m_strFileName;
        public string[,] strRefData;
        public string[,] strRefResultData;

        public CExcel()
        {
            excelApp = null;
            //excelApp.DisplayAlerts = true;
            wb = null;
            ws = null;
        }

        ~CExcel()
        {
            Close();
        }

        private void Close()
        {
            try
            {
                if (wb != null)
                    wb.Close(true);

                if (excelApp != null)
                    excelApp.Quit();
            }
            catch { }
            finally
            {
                ReleaseExcelObject(ws);
                ReleaseExcelObject(wb);
                ReleaseExcelObject(excelApp);
            }
        }

        private bool Open(string strFileName, int nSheetNo)
        {
            try
            {
                excelApp = new Excel.Application();
                wb = excelApp.Workbooks.Open(strFileName);
                m_strFileName = strFileName;

                return SetSheet(nSheetNo);
            }
            catch
            {
                ReleaseExcelObject(wb);
                return false;
            }
        }

        private bool SetSheet(int nSheetNo)
        {
            if (wb == null)
                return false;
            try
            {
                ws = wb.Worksheets.get_Item(nSheetNo) as Excel.Worksheet;
                Excel.Range rng = ws.UsedRange;
                data = rng.Value;
            }
            catch
            {
                ReleaseExcelObject(wb);
                ReleaseExcelObject(ws);
                return false;
            }
            return true;
        }

        private void WriteCell(int nRow, int nCell, string strValue)
        {
            if (nRow > 0 && nCell > 0)
            {
                try
                {
                    ws.Cells[nRow, nCell] = strValue;
                }
                catch { }
            }
        }

        public string ReadLine(int nRow)
        {
            if (data == null && nRow > 0 && nRow < data.GetLength(1))
                return "";

            string str = "";

            for (int c = 1; c <= data.GetLength(1); c++)
            {
                str += Convert.ToString(data[nRow, c]) + ",";
            }

            return str;
        }

        private void SaveFile()
        {
            try
            {
                wb.Save();
                wb.Close(true);
                excelApp.Quit();
            }
            catch { }
        }

        private void SaveAsFile(string strFileName)
        {
            try
            {
                wb.SaveAs(strFileName, Excel.XlFileFormat.xlWorkbookNormal);
                wb.Close(true);
                excelApp.Quit();
            }
            catch { }
        }

        static void ReleaseExcelObject(object obj)
        {
            try
            {
                if (obj != null)
                {
                    Marshal.ReleaseComObject(obj);
                    obj = null;
                }
            }
            catch (Exception ex)
            {
                obj = null;
                throw ex;
            }
            finally
            {
                GC.Collect();
            }
        }

        public bool LoadExcelFile()
        {
            try
            {
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.Filter = "Excel 97 - 2003 통합 문서|*.xls";
                dialog.InitialDirectory = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_DATA_FOLDER;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    Open(dialog.FileName, 1);

                    if (data == null)
                        return false;

                    strRefData = new string[data.GetLength(0) - 7, 7];
                    strRefResultData = new string[5, 7];
                    int nCount = 0;

                    for (int i = 3; i < data.GetLength(0) - 4; i++)
                    {
                        var strLine = ReadLine(i);
                        var lines = strLine.Split(',');
                        double dTemp = 0;
                        decimal dMass = 0;
                        decimal dLoadcell = 0;
                        decimal dOffset = 0;
                        decimal dPressure = 0;
                        decimal dTemperature = 0;
                        decimal dHumidity = 0;

                        if (lines[2] != "")
                        {
                            dTemp = Convert.ToDouble(lines[2]);
                            dMass = Convert.ToDecimal(dTemp);
                        }

                        if (lines[3] != "")
                        {
                            dTemp = Convert.ToDouble(lines[3]);
                            dLoadcell = Convert.ToDecimal(dTemp);
                        }

                        if (lines[4] != "")
                        {
                            dTemp = Convert.ToDouble(lines[4]);
                            dOffset = Convert.ToDecimal(dTemp);
                        }

                        if (lines[5] != "")
                        {
                            dTemp = Convert.ToDouble(lines[5]);
                            dPressure = Convert.ToDecimal(dTemp);
                        }

                        if (lines[6] != "")
                        {
                            dTemp = Convert.ToDouble(lines[6]);
                            dTemperature = Convert.ToDecimal(dTemp);
                        }

                        if (lines[7] != "")
                        {
                            dTemp = Convert.ToDouble(lines[7]);
                            dHumidity = Convert.ToDecimal(dTemp);
                        }

                        strRefData[i - 3, 0] = lines[0];
                        strRefData[i - 3, 1] = dMass.ToString();
                        strRefData[i - 3, 2] = dLoadcell.ToString();
                        strRefData[i - 3, 3] = dOffset.ToString();
                        strRefData[i - 3, 4] = dPressure.ToString();
                        strRefData[i - 3, 5] = dTemperature.ToString();
                        strRefData[i - 3, 6] = dHumidity.ToString();
                    }

                    for (int i = data.GetLength(0) - 4; i <= data.GetLength(0); i++)
                    {
                        var strLine = ReadLine(i);
                        var lines = strLine.Split(',');
                        string sName = "";
                        double dTemp = 0;
                        decimal dMass = 0;
                        decimal dLoadcell = 0;
                        decimal dOffset = 0;
                        decimal dPressure = 0;
                        decimal dTemperature = 0;
                        decimal dHumidity = 0;

                        if (lines[0] != "")
                            sName = lines[0];

                        if (lines[2] != "")
                        {
                            dTemp = Convert.ToDouble(lines[2]);
                            dMass = Convert.ToDecimal(dTemp);
                        }

                        if (lines[3] != "")
                        {
                            dTemp = Convert.ToDouble(lines[3]);
                            dLoadcell = Convert.ToDecimal(dTemp);
                        }

                        if (lines[4] != "")
                        {
                            dTemp = Convert.ToDouble(lines[4]);
                            dOffset = Convert.ToDecimal(dTemp);
                        }

                        if (lines[5] != "")
                        {
                            dTemp = Convert.ToDouble(lines[5]);
                            dPressure = Convert.ToDecimal(dTemp);
                        }

                        if (lines[6] != "")
                        {
                            dTemp = Convert.ToDouble(lines[6]);
                            dTemperature = Convert.ToDecimal(dTemp);
                        }

                        if (lines[7] != "")
                        {
                            dTemp = Convert.ToDouble(lines[7]);
                            dHumidity = Convert.ToDecimal(dTemp);
                        }

                        strRefResultData[nCount, 0] = sName;
                        strRefResultData[nCount, 1] = dMass.ToString();
                        strRefResultData[nCount, 2] = dLoadcell.ToString();
                        strRefResultData[nCount, 3] = dOffset.ToString();
                        strRefResultData[nCount, 4] = dPressure.ToString();
                        strRefResultData[nCount, 5] = dTemperature.ToString();
                        strRefResultData[nCount, 6] = dHumidity.ToString();
                        nCount++;
                    }

                    Close();
                    return true;
                }
                else
                    return false;
            }
            catch
            {
                Close();
                return false;
            }
        }

        public bool OpenExcelFile(DirectoryInfo di, string FileName)
        {
            try
            {
                Open(di + FileName + ".xls", 1);

                if (data == null)
                    return false;

                strRefData = new string[data.GetLength(0) - 7, 7];
                strRefResultData = new string[5, 7];
                int nCount = 0;

                for (int i = 3; i < data.GetLength(0) - 4; i++)
                {
                    var strLine = ReadLine(i);
                    var lines = strLine.Split(',');
                    double dTemp = 0;
                    decimal dMass = 0;
                    decimal dLoadcell = 0;
                    decimal dOffset = 0;
                    decimal dPressure = 0;
                    decimal dTemperature = 0;
                    decimal dHumidity = 0;

                    if (lines[2] != "")
                    {
                        dTemp = Convert.ToDouble(lines[2]);
                        dMass = Convert.ToDecimal(dTemp);
                    }

                    if (lines[3] != "")
                    {
                        dTemp = Convert.ToDouble(lines[3]);
                        dLoadcell = Convert.ToDecimal(dTemp);
                    }

                    if (lines[4] != "")
                    {
                        dTemp = Convert.ToDouble(lines[4]);
                        dOffset = Convert.ToDecimal(dTemp);
                    }

                    if (lines[5] != "")
                    {
                        dTemp = Convert.ToDouble(lines[5]);
                        dPressure = Convert.ToDecimal(dTemp);
                    }

                    if (lines[6] != "")
                    {
                        dTemp = Convert.ToDouble(lines[6]);
                        dTemperature = Convert.ToDecimal(dTemp);
                    }

                    if (lines[7] != "")
                    {
                        dTemp = Convert.ToDouble(lines[7]);
                        dHumidity = Convert.ToDecimal(dTemp);
                    }

                    strRefData[i - 3, 0] = lines[0];
                    strRefData[i - 3, 1] = dMass.ToString();
                    strRefData[i - 3, 2] = dLoadcell.ToString();
                    strRefData[i - 3, 3] = dOffset.ToString();
                    strRefData[i - 3, 4] = dPressure.ToString();
                    strRefData[i - 3, 5] = dTemperature.ToString();
                    strRefData[i - 3, 6] = dHumidity.ToString();
                }

                for (int i = data.GetLength(0) - 4; i <= data.GetLength(0); i++)
                {
                    var strLine = ReadLine(i);
                    var lines = strLine.Split(',');
                    string sName = "";
                    double dTemp = 0;
                    decimal dMass = 0;
                    decimal dLoadcell = 0;
                    decimal dOffset = 0;
                    decimal dPressure = 0;
                    decimal dTemperature = 0;
                    decimal dHumidity = 0;

                    if (lines[0] != "")
                        sName = lines[0];

                    if (lines[2] != "")
                    {
                        dTemp = Convert.ToDouble(lines[2]);
                        dMass = Convert.ToDecimal(dTemp);
                    }

                    if (lines[3] != "")
                    {
                        dTemp = Convert.ToDouble(lines[3]);
                        dLoadcell = Convert.ToDecimal(dTemp);
                    }

                    if (lines[4] != "")
                    {
                        dTemp = Convert.ToDouble(lines[4]);
                        dOffset = Convert.ToDecimal(dTemp);
                    }

                    if (lines[5] != "")
                    {
                        dTemp = Convert.ToDouble(lines[5]);
                        dPressure = Convert.ToDecimal(dTemp);
                    }

                    if (lines[6] != "")
                    {
                        dTemp = Convert.ToDouble(lines[6]);
                        dTemperature = Convert.ToDecimal(dTemp);
                    }

                    if (lines[7] != "")
                    {
                        dTemp = Convert.ToDouble(lines[7]);
                        dHumidity = Convert.ToDecimal(dTemp);
                    }

                    strRefResultData[nCount, 0] = sName;
                    strRefResultData[nCount, 1] = dMass.ToString();
                    strRefResultData[nCount, 2] = dLoadcell.ToString();
                    strRefResultData[nCount, 3] = dOffset.ToString();
                    strRefResultData[nCount, 4] = dPressure.ToString();
                    strRefResultData[nCount, 5] = dTemperature.ToString();
                    strRefResultData[nCount, 6] = dHumidity.ToString();
                    nCount++;
                }

                Close();
                return true;
            }
            catch
            {
                Close();
                return false;
            }
        }

        public bool WriteReportInfoExcel(RadGridView RadData, RadGridView RadResult)
        {
            try
            {
                Open(DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_MACHINE_FOLDER + DEF_MACHINE._FILE_BASE_FOLDER + "MassBase.xls", 1);

                for (int i = 0; i < RadData.Rows.Count; i++)
                {
                    decimal fMass = Convert.ToDecimal(RadData.Rows[i].Cells[2].Value);
                    decimal fBalance = Convert.ToDecimal(RadData.Rows[i].Cells[3].Value);
                    WriteCell(i + 3, 1, RadData.Rows[i].Cells[1].Value.ToString());
                    WriteCell(i + 3, 2, RadData.Rows[i].Cells[0].Value.ToString());
                    WriteCell(i + 3, 3, RadData.Rows[i].Cells[2].Value.ToString());
                    WriteCell(i + 3, 4, RadData.Rows[i].Cells[3].Value.ToString());
                    WriteCell(i + 3, 5, (Math.Round(fMass - fBalance, 7)).ToString());
                    WriteCell(i + 3, 6, RadData.Rows[i].Cells[4].Value.ToString());
                    WriteCell(i + 3, 7, RadData.Rows[i].Cells[5].Value.ToString());
                    WriteCell(i + 3, 8, RadData.Rows[i].Cells[6].Value.ToString());
                }

                WriteCell(RadData.Rows.Count + 3, 1, "MIN");
                WriteCell(RadData.Rows.Count + 4, 1, "MAX");
                WriteCell(RadData.Rows.Count + 5, 1, "RNG");
                WriteCell(RadData.Rows.Count + 6, 1, "AVG");
                WriteCell(RadData.Rows.Count + 7, 1, "STD");

                for (int i = 0; i < RadResult.Rows.Count; i++)
                {
                    decimal fMass = Convert.ToDecimal(RadResult.Rows[i].Cells[1].Value);
                    decimal fBalance = Convert.ToDecimal(RadResult.Rows[i].Cells[2].Value);
                    WriteCell(RadData.Rows.Count + i + 3, 3, RadResult.Rows[i].Cells[1].Value.ToString());
                    WriteCell(RadData.Rows.Count + i + 3, 4, RadResult.Rows[i].Cells[2].Value.ToString());
                    WriteCell(RadData.Rows.Count + i + 3, 5, (Math.Round(fMass - fBalance, 7)).ToString());
                    WriteCell(RadData.Rows.Count + i + 3, 6, RadResult.Rows[i].Cells[3].Value.ToString());
                    WriteCell(RadData.Rows.Count + i + 3, 7, RadResult.Rows[i].Cells[4].Value.ToString());
                    WriteCell(RadData.Rows.Count + i + 3, 8, RadResult.Rows[i].Cells[5].Value.ToString());
                }
            }
            catch
            {
                Close();
            }
            return true;
        }

        public bool SaveExcelFile()
        {
            try
            {
                SaveFileDialog dialog = new SaveFileDialog();
                dialog.Filter = "Excel 97 - 2003 통합 문서|*.xls";
                dialog.InitialDirectory = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_DATA_FOLDER;

                if (dialog.ShowDialog() == DialogResult.OK)
                    SaveAsFile(dialog.FileName);

                Close();
            }
            catch
            {
                Close();
            }
            return true;
        }

        public bool AutoSaveExcelFile(string FileName)
        {
            try
            {
                string sYear = FileName.Substring(0, 4);
                string sMonth = FileName.Substring(4, 2);
                string sDay = FileName.Substring(6, 2);
                SaveAsFile(DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_DATA_FOLDER + sYear + "\\" + sMonth + "\\" + sDay + "\\" + FileName + ".xls");

                Close();
            }
            catch
            {
                Close();
            }
            return true;
        }
    }
}
