using System;
using System.Windows.Forms;
using System.Linq;
using System.IO;
using System.Collections.Generic;

using Telerik.WinControls.UI;

using uMass_ST.Processes;
using uMass_ST.Definitions;
using uMass_ST.Utilities;
using uMass_ST.Libraries;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Forms
{
    public partial class FORM_DATA : Form
    {
        #region <Defines>

        #endregion </Defines>

        #region <Properties>
        private ProcessMain _procMain;
        private CDataBase _dataBase;
        private string strDefault;
        private string strTableName = "DATA";
        private string strModeName = "SAVE_TIME";
        private string strReqName = "";
        #endregion </Properties>

        public FORM_DATA(ProcessMain procMain)
        {
            InitializeComponent();

            _procMain = procMain;
            _dataBase = procMain.ProcDevice.DataBase;
            InitDataGrid();
            InitResultGrid();

            InitUI();

            strDefault = string.Format("Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0}{1}.accdb", DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_DATABASE_FOLDER, "DATA");
        }

        #region <Init form>
        private void InitDataGrid()
        {
            var strMsg = string.Empty;

            grdData.BeginUpdate();

            try
            {
                //clear old data
                grdData.ClsGridData();

                //Init. rad grid
                grdData.InitRadGrid(false, true, false);

                //set row height
                grdData.TableElement.RowHeight = 31;

                //Append columns
                if (strTableName == "DATA")
                {
                    grdData.AppendNewColumn("NumericText", "c01", "No.", "CENTER", true, 20, null);
                    grdData.AppendNewColumn("NumericText", "c02", "Time", "CENTER", true, 90, null);
                    grdData.AppendNewColumn("NumericText", "c02", "Recipe", "CENTER", true, 60, null);
                    grdData.AppendNewColumn("NumericText", "c03", "FoupID", "CENTER", true, 60, null);
                    grdData.AppendNewColumn("NumericText", "c04", "LotID", "CENTER", true, 60, null);
                    grdData.AppendNewColumn("NumericText", "c05", "WaferID", "CENTER", true, 80, null);
                    grdData.AppendNewColumn("NumericText", "c06", "FoupInfo", "CENTER", true, 40, null);
                    grdData.AppendNewColumn("NumericText", "c07", "Mass", "CENTER", true, 60, null);
                    grdData.AppendNewColumn("NumericText", "c08", "Balance LC", "CENTER", true, 50, null);
                    grdData.AppendNewColumn("NumericText", "c09", "Correction", "CENTER", true, 50, null);
                    grdData.AppendNewColumn("NumericText", "c10", "Offset", "CENTER", true, 50, null);
                    grdData.AppendNewColumn("NumericText", "c11", "Pressure", "CENTER", true, 40, null);
                    grdData.AppendNewColumn("NumericText", "c12", "Temp'", "CENTER", true, 30, null);
                    grdData.AppendNewColumn("NumericText", "c13", "Humid'", "CENTER", true, 30, null);
                }
                else
                {
                    grdData.AppendNewColumn("NumericText", "c01", "No.", "CENTER", true, 30, null);
                    grdData.AppendNewColumn("NumericText", "c02", "Time", "CENTER", true, 110, null);
                    grdData.AppendNewColumn("NumericText", "c03", "FoupInfo", "CENTER", true, 40, null);
                    grdData.AppendNewColumn("NumericText", "c04", "Mass", "CENTER", true, 60, null);
                    grdData.AppendNewColumn("NumericText", "c05", "Balance LC", "CENTER", true, 60, null);
                    grdData.AppendNewColumn("NumericText", "c06", "Correction", "CENTER", true, 60, null);
                    grdData.AppendNewColumn("NumericText", "c07", "Offset", "CENTER", true, 60, null);
                    grdData.AppendNewColumn("NumericText", "c08", "Pressure", "CENTER", true, 50, null);
                    grdData.AppendNewColumn("NumericText", "c09", "Temp'", "CENTER", true, 40, null);
                    grdData.AppendNewColumn("NumericText", "c10", "Humid'", "CENTER", true, 40, null);
                }
            }
            catch
            {
                strMsg = "Data Init Data Grid Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }

            ///WIRE FULL DEFAULT
            grdData.EndUpdate();
        }

        /// <summary>
        /// Init. result grid
        /// </summary>
        void InitResultGrid()
        {
            var strMsg = string.Empty;

            //begin update
            grdResult.BeginUpdate();

            try
            {
                //clear old data
                grdResult.ClsGridData();

                //Init. rad grid
                grdResult.InitRadGrid(false, true, false);

                //set row height
                grdResult.TableElement.RowHeight = 31;

                //Append columns
                grdResult.AppendNewColumn("NumericText", "c01", "", "CENTER", true, 30, null);
                grdResult.AppendNewColumn("NumericText", "c02", "Mass", "CENTER", true, 50, null);
                grdResult.AppendNewColumn("NumericText", "c03", "Balance LC", "CENTER", true, 50, null);
                grdResult.AppendNewColumn("NumericText", "c04", "Correction", "CENTER", true, 60, null);
                grdResult.AppendNewColumn("NumericText", "c05", "Offset", "CENTER", true, 60, null);
                grdResult.AppendNewColumn("NumericText", "c06", "Pressure", "CENTER", true, 50, null);
                grdResult.AppendNewColumn("NumericText", "c07", "Temp'", "CENTER", true, 50, null);
                grdResult.AppendNewColumn("NumericText", "c08", "Humid'", "CENTER", true, 50, null);

                for (int i = 0; i < 5; i++)
                {
                    string[] strData = new string[8];

                    grdResult.Rows.Add(strData);
                }
                grdResult.Rows[0].Cells[0].Value = "MIN";
                grdResult.Rows[1].Cells[0].Value = "MAX";
                grdResult.Rows[2].Cells[0].Value = "RNG";
                grdResult.Rows[3].Cells[0].Value = "AVG";
                grdResult.Rows[4].Cells[0].Value = "STD";
            }
            catch
            {
                strMsg = "Data Init Result Grid Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }

            //End update
            grdResult.EndUpdate();
        }

        private void InitUI()
        {
            DateEnabled(true);
            txtRecipe.Enabled = false;
            txtFoupID.Enabled = false;
            txtLotID.Enabled = false;
            txtWaferID.Enabled = false;

            DateTime dt = DateTime.Now;
            dateTimePickerMin.Value = dt;
            dateTimePickerMax.Value = dt;
            numMinHour.Minimum = 0;
            numMinHour.Maximum = 23;
            numMinMinute.Maximum = 0;
            numMinMinute.Maximum = 59;
            numMaxHour.Minimum = 0;
            numMaxHour.Maximum = 23;
            numMaxMinute.Maximum = 0;
            numMaxMinute.Maximum = 59;
            numMinHour.Value = 0;
            numMinMinute.Value = 0;
            numMaxHour.Value = 23;
            numMaxMinute.Value = 59;

            btnDelete.Enabled = false;
        }

        public static Control[] GetAllControls(Control parentControl)
        {
            System.Collections.ArrayList allControls = new System.Collections.ArrayList();
            System.Collections.Queue queue = new System.Collections.Queue();
            queue.Enqueue(parentControl.Controls);

            while (queue.Count > 0)
            {
                Control.ControlCollection controls
                    = (Control.ControlCollection)queue.Dequeue();
                if (controls == null || controls.Count == 0) continue;

                foreach (Control control in controls)
                {
                    allControls.Add(control);
                    queue.Enqueue(control.Controls);
                }
            }

            return (Control[])allControls.ToArray(typeof(Control));
        }
        #endregion

        private List<string> GetListFile(string fileDir)
        {
            var listDataFiles = new List<string>();

            try
            {
                //create recipe path info.
                var dataDirInfo = new DirectoryInfo(fileDir);
                //check dir.
                if (!dataDirInfo.Exists)
                    //Create dir.
                    dataDirInfo.Create();

                //Get files
                string[] files = Directory.GetFiles(fileDir, "*.ini", SearchOption.AllDirectories);
                //check array
                if (files.Length > 0)
                {
                    //get data
                    for (int i = 0; i < files.Length; i++)
                        //Get Name
                        listDataFiles.Add(files[i]);
                }

                return listDataFiles;
            }
            catch
            {
                return null;
            }
        }

        #region <Winform events>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            try
            {
                strMsg = "Data Search Button Click";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

                InitDataGrid();
                InitResultGrid();
                
                if (!_dataBase.SearchData(strTableName, MakeSQL()))
                    return;

                if (_dataBase.CountData < 1)
                    return;

                grdData.BeginUpdate();
                grdData.AutoSizeColumnsMode = GridViewAutoSizeColumnsMode.None;

                double[] dMass = new double[_dataBase.CountData];
                double[] dLoadcell = new double[_dataBase.CountData];
                double[] dOffset = new double[_dataBase.CountData];
                double[] dCorrection = new double[_dataBase.CountData];
                double[] dPressure = new double[_dataBase.CountData];
                double[] dTemperature = new double[_dataBase.CountData];
                double[] dHumidity = new double[_dataBase.CountData];
                
                for (int i = 0; i < _dataBase.CountData; i++)
                {
                    DataParameter data = _dataBase.GetItemData(i);
                    if (strTableName == "DATA")
                    {
                        object[] obj = new object[14];
                        obj[0] = i + 1;
                        obj[1] = data.SaveTime;
                        obj[2] = data.RecipeName;
                        obj[3] = data.FoupID;
                        obj[4] = data.LotID;
                        obj[5] = data.WaferID;
                        obj[6] = data.FoupInfo;
                        obj[7] = dMass[i] = data.Mass;
                        obj[8] = dLoadcell[i] = data.Loadcell;
                        dCorrection[i] = data.Mass - (data.Loadcell + data.Offset);
                        obj[9] = Convert.ToDecimal(Math.Round(dCorrection[i], 7));
                        obj[10] = Convert.ToDecimal(dOffset[i] = data.Offset);
                        obj[11] = dPressure[i] = data.Pressure;
                        obj[12] = dTemperature[i] = data.Temperature;
                        obj[13] = dHumidity[i] = data.Humidity;
                        grdData.Rows.Add(obj);
                    }
                    else
                    {
                        object[] obj = new object[10];
                        obj[0] = i + 1;
                        obj[1] = data.SaveTime;
                        obj[2] = data.FoupInfo;
                        obj[3] = dMass[i] = data.Mass;
                        obj[4] = dLoadcell[i] = data.Loadcell;
                        dCorrection[i] = data.Mass - (data.Loadcell + data.Offset);
                        obj[5] = Convert.ToDecimal(Math.Round(dCorrection[i], 7));
                        obj[6] = Convert.ToDecimal(dOffset[i] = data.Offset);
                        obj[7] = dPressure[i] = data.Pressure;
                        obj[8] = dTemperature[i] = data.Temperature;
                        obj[9] = dHumidity[i] = data.Humidity;
                        grdData.Rows.Add(obj);
                    }                        
                }

                grdData.AutoSizeColumnsMode = GridViewAutoSizeColumnsMode.Fill;
                grdData.EndUpdate();

                grdResult.BeginUpdate();

                grdResult.Rows[0].Cells[1].Value = Convert.ToDecimal(Math.Round(dMass.Min(), 7));
                grdResult.Rows[1].Cells[1].Value = Convert.ToDecimal(Math.Round(dMass.Max(), 7));
                grdResult.Rows[2].Cells[1].Value = Convert.ToDecimal(Math.Round(dMass.Max() - dMass.Min(), 7));
                grdResult.Rows[3].Cells[1].Value = Convert.ToDecimal(Math.Round(dMass.Average(), 7));
                grdResult.Rows[4].Cells[1].Value = Math.Round(StdDev(dMass), 7);

                grdResult.Rows[0].Cells[2].Value = Convert.ToDecimal(Math.Round(dLoadcell.Min(), 6));
                grdResult.Rows[1].Cells[2].Value = Convert.ToDecimal(Math.Round(dLoadcell.Max(), 6));
                grdResult.Rows[2].Cells[2].Value = Convert.ToDecimal(Math.Round(dLoadcell.Max() - dLoadcell.Min(), 6));
                grdResult.Rows[3].Cells[2].Value = Convert.ToDecimal(Math.Round(dLoadcell.Average(), 6));
                grdResult.Rows[4].Cells[2].Value = Math.Round(StdDev(dLoadcell), 6);

                grdResult.Rows[0].Cells[3].Value = Convert.ToDecimal(Math.Round(dCorrection.Min(), 7));
                grdResult.Rows[1].Cells[3].Value = Convert.ToDecimal(Math.Round(dCorrection.Max(), 7));
                grdResult.Rows[2].Cells[3].Value = Convert.ToDecimal(Math.Round(dCorrection.Max() - dCorrection.Min(), 7));
                grdResult.Rows[3].Cells[3].Value = Convert.ToDecimal(Math.Round(dCorrection.Average(), 7));
                grdResult.Rows[4].Cells[3].Value = Math.Round(StdDev(dCorrection), 7);

                grdResult.Rows[0].Cells[4].Value = Convert.ToDecimal(Math.Round(dOffset.Min(), 7));
                grdResult.Rows[1].Cells[4].Value = Convert.ToDecimal(Math.Round(dOffset.Max(), 7));
                grdResult.Rows[2].Cells[4].Value = Convert.ToDecimal(Math.Round(dOffset.Max() - dOffset.Min(), 7));
                grdResult.Rows[3].Cells[4].Value = Convert.ToDecimal(Math.Round(dOffset.Average(), 7));
                grdResult.Rows[4].Cells[4].Value = Math.Round(StdDev(dOffset), 7);

                grdResult.Rows[0].Cells[5].Value = Convert.ToDecimal(Math.Round(dPressure.Min(), 3));
                grdResult.Rows[1].Cells[5].Value = Convert.ToDecimal(Math.Round(dPressure.Max(), 3));
                grdResult.Rows[2].Cells[5].Value = Convert.ToDecimal(Math.Round(dPressure.Max() - dPressure.Min(), 3));
                grdResult.Rows[3].Cells[5].Value = Convert.ToDecimal(Math.Round(dPressure.Average(), 3));
                grdResult.Rows[4].Cells[5].Value = Math.Round(StdDev(dPressure), 3);

                grdResult.Rows[0].Cells[6].Value = Convert.ToDecimal(Math.Round(dTemperature.Min(), 2));
                grdResult.Rows[1].Cells[6].Value = Convert.ToDecimal(Math.Round(dTemperature.Max(), 2));
                grdResult.Rows[2].Cells[6].Value = Convert.ToDecimal(Math.Round(dTemperature.Max() - dTemperature.Min(), 2));
                grdResult.Rows[3].Cells[6].Value = Convert.ToDecimal(Math.Round(dTemperature.Average(), 2));
                grdResult.Rows[4].Cells[6].Value = Math.Round(StdDev(dTemperature), 2);

                grdResult.Rows[0].Cells[7].Value = Convert.ToDecimal(Math.Round(dHumidity.Min(), 2));
                grdResult.Rows[1].Cells[7].Value = Convert.ToDecimal(Math.Round(dHumidity.Max(), 2));
                grdResult.Rows[2].Cells[7].Value = Convert.ToDecimal(Math.Round(dHumidity.Max() - dHumidity.Min(), 2));
                grdResult.Rows[3].Cells[7].Value = Convert.ToDecimal(Math.Round(dHumidity.Average(), 2));
                grdResult.Rows[4].Cells[7].Value = Math.Round(StdDev(dHumidity), 2);


                grdResult.EndUpdate();

                btnDelete.Enabled = true;

                //DirectoryInfo di = new DirectoryInfo(DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_DATA_FOLDER);
                //string[] files = Directory.GetFiles(di.FullName, "*.xls", SearchOption.AllDirectories);

                //int nCount = 0;

                //if (rdoAll.Checked)
                //{
                //    for (int i = 0; i < files.Length; i++)
                //    {
                //        string filesName = Path.GetFileNameWithoutExtension(files[i]);
                //        object[] obj = new object[2];
                //        obj[0] = nCount + 1;
                //        obj[1] = filesName;
                //        grdDataFiles.Rows.Add(obj);
                //        nCount++;
                //    }
                //}
                //else
                //{
                //    double MinTime = Convert.ToDouble(string.Format("{0:yyyyMMdd}", dateTimePickerMin.Value));
                //    double MaxTime = Convert.ToDouble(string.Format("{0:yyyyMMdd}", dateTimePickerMax.Value));

                //    for (int i = 0; i < files.Length; i++)
                //    {
                //        string filesName = Path.GetFileNameWithoutExtension(files[i]);
                //        string[] filesLine = filesName.Split('-');
                //        double InfoFiles = Convert.ToDouble(filesLine[0]);

                //        if (InfoFiles >= MinTime && InfoFiles <= MaxTime)
                //        {
                //            object[] obj = new object[2];
                //            obj[0] = nCount + 1;
                //            obj[1] = filesName;
                //            grdDataFiles.Rows.Add(obj);
                //            nCount++;
                //        }                   
                //    }
                //}

            }
            catch
            {
                strMsg = "Data Search Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Data Clear Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            InitDataGrid();
            InitResultGrid();

            btnDelete.Enabled = false;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Data Delete Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            if (grdData.SelectedRows.Count < 1)
                return;

            if (grdData.SelectedRows.Count < 1)
                return;

            try
            {
                if (grdData.SelectedRows[0].Cells[1].Value == null)
                    return;

                string strDate = grdData.SelectedRows[0].Cells[1].Value.ToString();
                var strSQL = string.Format("DELETE FROM {0} WHERE SAVE_TIME='{1}'", strTableName, strDate);
                if(_dataBase.DeleteData(strSQL))
                    btnSearch.PerformClick();

                //var fileName = string.Empty;
                //string FileName = grdData.SelectedRows[0].Cells[1].Value.ToString();
                //DirectoryInfo di = new DirectoryInfo(DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_DATA_FOLDER);
                //string[] files = Directory.GetFiles(di.FullName, "*.xls", SearchOption.AllDirectories);

                //if (files.Length == 0)
                //    return;

                //for (int i = 0; i < files.Length; i++)
                //{
                //    string InfoFiles = Path.GetFileNameWithoutExtension(files[i]);

                //    if (InfoFiles == FileName)
                //    {
                //        File.Delete(files[i]);
                //        break;
                //    }
                //}
            }
            catch
            {
                strMsg = "Data Data Delete Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
            btnSearch.PerformClick();
        }

        private void btnGraph_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Data Graph Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            if (grdData.Rows.Count < 1)
                return;

            _procMain.FormGraph = new FORM_GRAPH(_procMain, this.grdData, rdoNormal.IsChecked);
            //front form
            _procMain.FormGraph.BringToFront();
            //show form
            _procMain.FormGraph.Show();
            //set position
            _procMain.FormGraph.StartPosition = FormStartPosition.CenterParent;
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            strMsg = "Data Load Button Click";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            try
            {
                InitDataGrid();
                InitResultGrid();
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.Filter = "csv (*.csv)|*.csv";
                dialog.InitialDirectory = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_DATA_FOLDER;
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    using (FileStream fs = new FileStream(dialog.FileName, FileMode.Open))
                    {
                        using (StreamReader file = new StreamReader(fs, System.Text.Encoding.UTF8, false))
                        {
                            string lines = null;
                            string[] values = null;

                            grdData.BeginUpdate();
                            grdResult.BeginUpdate();

                            while ((lines = file.ReadLine()) != null)
                            {
                                if (string.IsNullOrEmpty(lines)) return;

                                values = lines.Split(',');
                                if (values[0] == "No")
                                    continue;

                                if (values[0] == "")
                                    continue;

                                if (values[0] == "MIN")
                                {
                                    for (int i = 1; i < values.Length; i++)
                                        grdResult.Rows[0].Cells[i].Value = values[i];

                                    continue;
                                }
                                else if (values[0] == "MAX")
                                {
                                    for (int i = 1; i < values.Length; i++)
                                        grdResult.Rows[1].Cells[i].Value = values[i];

                                    continue;
                                }
                                else if (values[0] == "RANGE")
                                {
                                    for (int i = 1; i < values.Length; i++)
                                        grdResult.Rows[2].Cells[i].Value = values[i];

                                    continue;
                                }
                                else if (values[0] == "AVERAGE")
                                {
                                    for (int i = 1; i < values.Length; i++)
                                        grdResult.Rows[3].Cells[i].Value = values[i];

                                    continue;
                                }
                                else if (values[0] == "STD")
                                {
                                    for (int i = 1; i < values.Length; i++)
                                        grdResult.Rows[4].Cells[i].Value = values[i];

                                    break;
                                }

                                grdData.Rows.Add(values);
                            }
                            grdData.EndUpdate();
                            grdResult.EndUpdate();
                            btnDelete.Enabled = false;
                        }
                    }
                }
            }
            catch
            {
                strMsg = "The file format does not match.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
        }

        private void btnSaveFile_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;

            try
            {
                strMsg = "Data SaveFile Button Click";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

                if (grdData.Rows.Count < 1)
                    return;

                SaveFileDialog dialog = new SaveFileDialog();
                dialog.Filter = "csv (*.csv)|*.csv";
                dialog.InitialDirectory = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_DATA_FOLDER;
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    FileStream fs = new FileStream(dialog.FileName, FileMode.Append, FileAccess.Write);
                    StreamWriter file = new StreamWriter(fs, System.Text.Encoding.UTF8);

                    if (strTableName == "DATA")
                    {
                        file.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13}", "No", "Time", "Recipe", "FoupID",
                                       "LotID", "WaferID", "FoupInfo", "Mass", "Balance LC", "Correction", "Offset", "Pressure", "Temperature", "Humidity");

                        for (int i = 0; i < grdData.Rows.Count; i++)
                        {
                            string strData = "";
                            for (int j = 0; j < grdData.Rows[0].Cells.Count; j++)
                            {
                                strData += grdData.Rows[i].Cells[j].Value.ToString();

                                if (j == grdData.Rows[0].Cells.Count - 1)
                                {
                                    file.WriteLine(strData);
                                    break;
                                }

                                strData += ",";
                            }
                        }
                    }
                    else
                    {
                        file.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9}", "No", "Time", "FoupInfo", "Mass", "Balance LC","Correction",
                                       "Offset", "Pressure", "Temperature", "Humidity");

                        for (int i = 0; i < grdData.Rows.Count; i++)
                        {
                            string strData = "";
                            for (int j = 0; j < grdData.Rows[0].Cells.Count; j++)
                            {
                                strData += grdData.Rows[i].Cells[j].Value.ToString();

                                if (j == grdData.Rows[0].Cells.Count - 1)
                                {
                                    file.WriteLine(strData);
                                    break;
                                }

                                strData += ",";
                            }
                        }
                    }

                    file.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7}", "", "Mass", "Balance LC", "Correction", "Offset", "Pressure", "Temperature", "Humidity");

                    for (int i = 0; i < grdResult.Rows.Count; i++)
                    {
                        string strData = "";
                        switch (i)
                        {
                            case 0:
                                strData = "MIN,";
                                break;

                            case 1:
                                strData = "MAX,";
                                break;

                            case 2:
                                strData = "RANGE,";
                                break;

                            case 3:
                                strData = "AVERAGE,";
                                break;
                            case 4:
                                strData = "STD,";
                                break;
                        }

                        for (int j = 1; j < grdResult.Rows[0].Cells.Count; j++)
                        {
                            strData += grdResult.Rows[i].Cells[j].Value.ToString();

                            if (j == grdResult.Rows[0].Cells.Count - 1)
                            {
                                file.WriteLine(strData);
                                break;
                            }

                            strData += ",";
                        }
                    }
                    file.Close();
                    fs.Close();
                }
            }
            catch
            {
                strMsg = "Data Dave File Fail.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
            //WaferInfo wi = new WaferInfo();
            //wi.RecipeName = "123123";
            //wi.FoupID = "321321";
            //wi.LotID = "asd #1";
            //wi.MSC_Wafer = false;
            //wi.Data.SaveTime = DateTime.Now;
            //wi.Data.Mass = 123.2456422;
            //wi.Data.BalanceLC = 321.654589;
            //wi.Data.Pressure = 545.55;
            //wi.Data.Temp = 28.23;
            //wi.Data.Humid = 43.45;

            //_dataBase.InsertData(wi);
        }

        private void rdoWaferType_ToggleStateChanged(object sender, StateChangedEventArgs args)
        {
            var strMsg = string.Empty;

            strMsg = "Data Wafer Type Checked Changed";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            if (rdoNormal.IsChecked)
            {
                grpRequirement.Enabled = true;
                strTableName = "DATA";
            }
            else
            {
                grpRequirement.Enabled = false;
                strTableName = "CHECK_WAFER";
            }
            InitDataGrid();
            TextClear();
        }

        private void rdoSearchMode_ToggleStateChanged(object sender, StateChangedEventArgs args)
        {
            var strMsg = string.Empty;

            strMsg = "Data Search Mode Checked Changed";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            if (rdoAll.IsChecked)
            {
                DateEnabled(false);
                txtRecipe.Enabled = false;
                txtFoupID.Enabled = false;
                txtLotID.Enabled = false;
                txtWaferID.Enabled = false;
                strModeName = "";
            }
            else if (rdoDate.IsChecked)
            {
                DateEnabled(true);
                txtRecipe.Enabled = false;
                txtFoupID.Enabled = false;
                txtLotID.Enabled = false;
                txtWaferID.Enabled = false;
                strModeName = "SAVE_TIME";
            }
            TextClear();
        }

        private void rdoReq_ToggleStateChanged(object sender, StateChangedEventArgs args)
        {
            var strMsg = string.Empty;

            strMsg = "Data Search Requirement Checked Changed";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            if (rdoRecipe.IsChecked)
            {
                txtRecipe.Enabled = true;
                txtFoupID.Enabled = false;
                txtLotID.Enabled = false;
                txtWaferID.Enabled = false;
                strReqName = "RECIPE";
            }
            else if (rdoFoupID.IsChecked)
            {
                txtRecipe.Enabled = false;
                txtFoupID.Enabled = true;
                txtLotID.Enabled = false;
                txtWaferID.Enabled = false;
                strReqName = "FOUPID";
            }
            else if (rdoLotID.IsChecked)
            {
                txtRecipe.Enabled = false;
                txtFoupID.Enabled = false;
                txtLotID.Enabled = true;
                txtWaferID.Enabled = false;
                strReqName = "LOTID";
            }
            else
            {
                txtRecipe.Enabled = false;
                txtFoupID.Enabled = false;
                txtLotID.Enabled = false;
                txtWaferID.Enabled = true;
                strReqName = "WAFERID";
            }
            TextClear();
        }

        private void DateEnabled(bool isEnabled)
        {
            radLabel1.Enabled = isEnabled;
            dateTimePickerMin.Enabled = isEnabled;
            dateTimePickerMax.Enabled = isEnabled;
            radLabel2.Enabled = isEnabled;
            radLabel3.Enabled = isEnabled;
            radLabel4.Enabled = isEnabled;
            radLabel5.Enabled = isEnabled;
            numMinHour.Enabled = isEnabled;
            numMinMinute.Enabled = isEnabled;
            numMaxHour.Enabled = isEnabled;
            numMaxMinute.Enabled = isEnabled;
        }

        private void TextClear()
        {
            txtRecipe.Text = "";
            txtFoupID.Text = "";
            txtLotID.Text = "";
            txtWaferID.Text = "";
        }
        #endregion </Winform events>

        private string MakeSQL()
        {
            string strSQL = "SELECT * FROM " + strTableName;

            if (rdoAll.IsChecked && rdoNormal.IsChecked)
            {
                if (!rdoReqAll.IsChecked)
                    strSQL += " WHERE ";

                if (rdoNormal.IsChecked && rdoRecipe.IsChecked && txtRecipe.Text != "")
                    strSQL += strReqName + " LIKE '%" + txtRecipe.Text + "%'";
                else if (rdoNormal.IsChecked && rdoFoupID.IsChecked && txtFoupID.Text != "")
                    strSQL += strReqName + " LIKE '%" + txtFoupID.Text + "%'";
                else if (rdoNormal.IsChecked && rdoLotID.IsChecked && txtLotID.Text != "")
                    strSQL += strReqName + " LIKE '%" + txtLotID.Text + "%'";
                else if (rdoNormal.IsChecked && rdoWaferID.IsChecked && txtWaferID.Text != "")
                    strSQL += strReqName + " LIKE '%" + txtWaferID.Text + "%'";
            }
            else if (rdoDate.IsChecked)
            {
                strSQL += " WHERE " + strModeName + " >= '" + dateTimePickerMin.Value.ToShortDateString() + " " + string.Format("{0:00}", numMinHour.Value) + ":" + string.Format("{0:00}", numMinMinute.Value) + ":00' "
                    + "AND " + strModeName + " < '" + dateTimePickerMax.Value.ToShortDateString() + " " + string.Format("{0:00}", numMaxHour.Value) + ":" + string.Format("{0:00}", numMaxMinute.Value) + ":00'";

                if (!rdoReqAll.IsChecked && rdoNormal.IsChecked)
                {
                    if (rdoNormal.IsChecked && rdoRecipe.IsChecked && txtRecipe.Text != "")
                        strSQL += " AND " + strReqName + " LIKE '%" + txtRecipe.Text + "%'";
                    else if (rdoNormal.IsChecked && rdoFoupID.IsChecked && txtFoupID.Text != "")
                        strSQL += " AND " + strReqName + " LIKE '%" + txtFoupID.Text + "%'";
                    else if (rdoNormal.IsChecked && rdoLotID.IsChecked && txtLotID.Text != "")
                        strSQL += " AND " + strReqName + " LIKE '%" + txtLotID.Text + "%'";
                    else if (rdoNormal.IsChecked && rdoWaferID.IsChecked && txtWaferID.Text != "")
                        strSQL += " AND " + strReqName + " LIKE '%" + txtWaferID.Text + "%'";
                }
            }

            //strSQL += " ORDER BY SAVE_TIME DESC";
            strSQL += " ORDER BY SAVE_TIME ASC";

            return strSQL;
        }

        private decimal StdDev(IEnumerable<double> values)
        {
            var strMsg = string.Empty;
            double temp = 0;
            decimal dResult = 0;

            try
            {
                if (values.Count() > 1)
                {
                    double mean = values.Average();
                    double sum = values.Sum(d => Math.Pow(d - mean, 2));
                    temp = Math.Sqrt((sum) / (values.Count() - 1));
                    dResult = Convert.ToDecimal(temp);
                }
            }
            catch
            {
                strMsg = "Get Std Value Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return dResult;
            }

            return dResult;
        }
    }
}
