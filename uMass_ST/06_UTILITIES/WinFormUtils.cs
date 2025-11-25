using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

using Telerik.WinControls.UI;

using uMass_ST.Definitions;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Utilities
{
    internal static class WinFormUtils
    {
        internal enum SHOW_FORM
        {
            _FALSE,
            _TRUE
        }

        private const int _TRUE = 1;
        private const int _FALSE = 0;

        public static void CreateMainWindow(Panel parent, Form child, SHOW_FORM nStateShow = _FALSE)
        {
            child.TopLevel = false;
            child.Visible = true;
            child.AutoScaleMode = AutoScaleMode.Dpi;
            child.Parent = parent;
            parent.Controls.Add(child);
            child.Text = "";
            child.ControlBox = false;
            child.FormBorderStyle = FormBorderStyle.None;
            // child.SetBounds(ProcessDefine.DLG_X_START, ProcessDefine.DLG_Y_START, ProcessDefine.DLG_X_SIZE, ProcessDefine.DLG_Y_SIZE);
            //   child.BackColor = Color.White;

            child.StartPosition = FormStartPosition.Manual;
            //child.Location = new Point(0, 0);
            if (nStateShow == SHOW_FORM._TRUE)
                child.Show();
            else
                child.Hide();

            child.BringToFront();
        }

        #region <Program Version>
        public static string GetProgramVer()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var fvi = FileVersionInfo.GetVersionInfo(assembly.Location);
            DateTime dateTime;
            dateTime = GetLinkerTime(assembly);
            string version = "Version: " + fvi.FileVersion;// + "- Built " + dateTime.ToShortDateString() + " " + dateTime.TimeOfDay;
            return version;
        }

        public static DateTime GetLinkerTime(this System.Reflection.Assembly assembly, TimeZoneInfo target = null)
        {
            var filePath = assembly.Location;
            const int c_PeHeaderOffset = 60;
            const int c_LinkerTimestampOffset = 8;

            var buffer = new byte[2048];

            using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                stream.Read(buffer, 0, 2048);

            var offset = BitConverter.ToInt32(buffer, c_PeHeaderOffset);
            var secondsSince1970 = BitConverter.ToInt32(buffer, offset + c_LinkerTimestampOffset);
            var epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            var linkTimeUtc = epoch.AddSeconds(secondsSince1970);

            var tz = target ?? TimeZoneInfo.Local;
            var localTime = TimeZoneInfo.ConvertTimeFromUtc(linkTimeUtc, tz);

            return localTime;
        }
        #endregion </Program Version>

        /// <summary>
        /// panel에 form 올릴시 사용 메뉴
        /// </summary>
        public static void FormShow(object sender, Panel pnl)
        {
            if (sender == null)
                return;

            //create form
            var frm = sender as Form;
            try
            {
                //hide
                frm.Visible = false;
                frm.TopLevel = false;

                frm.FormBorderStyle = FormBorderStyle.None;
                frm.StartPosition = FormStartPosition.Manual;
                frm.Location = new Point(0, 0);

                frm.Parent = pnl;

                frm.Width = pnl.Width;
                frm.Height = pnl.Height;

                frm.TopMost = true;
                //show form
                //frm.Show();
            }
            catch
            {
            }
        }

        #region <Data Grid View>
        public enum Telerik_ColumnType
        {
            TEXT,
            NUMBER_INT_TEXT,
            NUMBER_FLOAT_TEXT,

            DECIMAL,
            DATETIME,
            IMAGE,
            COMBOBOX,
            COMMAND,
            CHECKBOX,
        }

        public static void ClsGridData(this RadGridView objgrid)
        {
            try
            {
                if (objgrid.InvokeRequired)
                {
                    objgrid.Invoke(new EventHandler(delegate
                    {
                        objgrid.Rows.Clear();
                        objgrid.Columns.Clear();
                    }));
                }
                else
                {
                    objgrid.Rows.Clear();
                    objgrid.Columns.Clear();
                }
            }
            catch
            {

            }
        }

        public static void InitRadGrid(this RadGridView tmpRdgVw, bool IsEidtRow, bool IsSWcolHeader, bool IsSWrowHdr)
        {
            //check null
            try
            {
                if (tmpRdgVw.InvokeRequired)
                {
                    tmpRdgVw.Invoke(new EventHandler(delegate
                    {
                        //set master templete
                        tmpRdgVw.MasterTemplate.AutoSizeColumnsMode = GridViewAutoSizeColumnsMode.Fill;
                        tmpRdgVw.MasterTemplate.AllowAddNewRow = false;
                        tmpRdgVw.MasterTemplate.AllowEditRow = false;
                        tmpRdgVw.MasterTemplate.AllowDeleteRow = false;
                        tmpRdgVw.MasterTemplate.AllowRowReorder = false;
                        tmpRdgVw.MasterTemplate.EnableGrouping = false;
                        tmpRdgVw.MasterTemplate.EnableSorting = false;
                        tmpRdgVw.MasterTemplate.ShowColumnHeaders = IsSWcolHeader;
                        tmpRdgVw.MasterTemplate.AllowColumnReorder = false;
                        tmpRdgVw.MasterTemplate.AllowColumnHeaderContextMenu = false;
                        tmpRdgVw.MasterTemplate.ShowRowHeaderColumn = IsSWrowHdr;

                        //Resize set
                        tmpRdgVw.MasterTemplate.AllowRowResize = false;
                        tmpRdgVw.MasterTemplate.AllowColumnResize = true;

                        //set property
                        tmpRdgVw.AllowEditRow = IsEidtRow;
                        tmpRdgVw.AllowDeleteRow = false;
                        tmpRdgVw.ShowGroupPanel = false;
                        tmpRdgVw.EnableHotTracking = true;
                        tmpRdgVw.EnableSorting = false;
                    }));
                }
                else
                {
                    //set master templete
                    tmpRdgVw.MasterTemplate.AutoSizeColumnsMode = GridViewAutoSizeColumnsMode.Fill;
                    tmpRdgVw.MasterTemplate.AllowAddNewRow = false;
                    tmpRdgVw.MasterTemplate.AllowEditRow = false;
                    tmpRdgVw.MasterTemplate.AllowDeleteRow = false;
                    tmpRdgVw.MasterTemplate.AllowRowReorder = false;
                    tmpRdgVw.MasterTemplate.EnableGrouping = false;
                    tmpRdgVw.MasterTemplate.EnableSorting = false;
                    tmpRdgVw.MasterTemplate.ShowColumnHeaders = IsSWcolHeader;
                    tmpRdgVw.MasterTemplate.AllowColumnReorder = false;
                    tmpRdgVw.MasterTemplate.AllowColumnHeaderContextMenu = false;
                    tmpRdgVw.MasterTemplate.ShowRowHeaderColumn = IsSWrowHdr;

                    //Resize set
                    tmpRdgVw.MasterTemplate.AllowRowResize = false;
                    tmpRdgVw.MasterTemplate.AllowColumnResize = true;

                    //set property
                    tmpRdgVw.AllowEditRow = IsEidtRow;
                    tmpRdgVw.AllowDeleteRow = false;
                    tmpRdgVw.ShowGroupPanel = false;
                    tmpRdgVw.EnableHotTracking = true;
                    tmpRdgVw.EnableSorting = false;
                }
            }
            catch
            {
            }
        }
        /// <summary>
        /// Add default row function
        /// </summary>
        /// <param name="grid">Rad grid view</param>
        /// <param name="sHdr">string array header text</param>
        /// <param name="imglst">Image list</param>
        public static void DefaultAddRow(this RadGridView grid, string[] sHdr, int nChkBoxColID)
        {
            //check null
            if (grid != null)
            {
                int nCol = 0;
                int nColCount = grid.ColumnCount;

                //check cols
                if (nColCount > 0)
                {
                    //Rotator vacuum state
                    //create item object
                    object[] oItems = new object[nColCount];
                    //clear cols
                    for (nCol = 0; nCol < nColCount; nCol++)
                    {
                        //check image col index
                        if (nCol == nChkBoxColID)
                            oItems[nCol] = false;
                        else
                            oItems[nCol] = "";
                    }

                    //add row
                    if (sHdr != null)
                    {
                        //create add row
                        for (int ir = 0; ir < sHdr.Length; ir++)
                        {
                            //Add row
                            grid.Rows.Add(oItems);

                            //set cols
                            for (nCol = 0; nCol < nColCount; nCol++)
                            {
                                if (nCol == 0)
                                    grid.TextBoxCell(ir, nCol, (ir + 1).ToString(), Color.Black, Color.FromArgb(224, 224, 224));
                                else if (nCol == 1)
                                    grid.TextBoxCell(ir, nCol, sHdr[ir], Color.Black, Color.White);
                            }
                        }
                    }
                    //string array check end if
                }
                //cols check end if
            }
            // grid null check end if
        }

        /// <summary>
        /// Data grid view image cell
        /// </summary>
        /// <param name="objgrid">Rad data grid view</param>
        /// <param name="objImglst">Image list</param>
        /// <param name="iRow">integer row index</param>
        /// <param name="iCol">integer col index</param>
        /// <param name="iImgID">Image list index</param>
        /// <param name="bkcolor">Background color</param>
        public static void DgvImgCell(this RadGridView objgrid, ImageList objImglst, int iRow, int iCol, int iImgID, Color bkcolor)
        {
            try
            {
                if (objgrid.InvokeRequired)
                {
                    objgrid.Invoke(new EventHandler(delegate
                    {
                        if (iRow < objgrid.Rows.Count)
                        {
                            if (iCol < objgrid.ColumnCount)
                            {
                                objgrid.Rows[iRow].Cells[iCol].Style.CustomizeFill = true;
                                objgrid.Rows[iRow].Cells[iCol].Style.DrawFill = true;
                                objgrid.Rows[iRow].Cells[iCol].Style.BackColor = bkcolor;
                                objgrid.Rows[iRow].Cells[iCol].Value = objImglst.Images[iImgID];
                            }
                        }
                    }));
                }
                else
                {
                    if (iRow < objgrid.Rows.Count)
                    {
                        if (iCol < objgrid.ColumnCount)
                        {
                            objgrid.Rows[iRow].Cells[iCol].Style.CustomizeFill = true;
                            objgrid.Rows[iRow].Cells[iCol].Style.DrawFill = true;
                            objgrid.Rows[iRow].Cells[iCol].Style.BackColor = bkcolor;
                            objgrid.Rows[iRow].Cells[iCol].Value = objImglst.Images[iImgID];
                        }
                    }
                }
            }
            catch (Exception)
            {

            }
        }

        /// <summary>
        /// Data grid view check box cell
        /// </summary>
        /// <param name="objgrid">rad data grid view</param>
        /// <param name="iRow">integer row index</param>
        /// <param name="iCol">integer col index</param>
        /// <param name="bIsVal">boolean value</param>
        public static void DgvChkBoxCell(RadGridView objgrid, int iRow, int iCol, bool bIsVal)
        {
            try
            {
                if (objgrid.InvokeRequired)
                {
                    objgrid.Invoke(new EventHandler(delegate
                    {
                        if (iRow < objgrid.Rows.Count)
                        {
                            if (iCol < objgrid.ColumnCount)
                            {
                                objgrid.Rows[iRow].Cells[iCol].Style.CustomizeFill = true;
                                objgrid.Rows[iRow].Cells[iCol].Style.DrawFill = true;
                                objgrid.Rows[iRow].Cells[iCol].Style.BackColor = Color.White;
                                objgrid.Rows[iRow].Cells[iCol].Value = bIsVal;
                            }
                        }
                    }));
                }
                else
                {
                    if (iRow < objgrid.Rows.Count)
                    {
                        if (iCol < objgrid.ColumnCount)
                        {
                            objgrid.Rows[iRow].Cells[iCol].Style.CustomizeFill = true;
                            objgrid.Rows[iRow].Cells[iCol].Style.DrawFill = true;
                            objgrid.Rows[iRow].Cells[iCol].Style.BackColor = Color.White;
                            objgrid.Rows[iRow].Cells[iCol].Value = bIsVal;
                        }
                    }
                }
            }
            catch (Exception)
            {

            }
        }

        public static void DgvChkBoxCellExceptChecked(RadGridView objgrid, int iRow, int iCol, bool bIsVal)
        {
            try
            {
                if (objgrid.InvokeRequired)
                {
                    objgrid.Invoke(new EventHandler(delegate
                    {
                        if (iRow < objgrid.Rows.Count)
                        {
                            if (iCol < objgrid.ColumnCount)
                            {
                                objgrid.Rows[iRow].Cells[iCol].Style.CustomizeFill = true;
                                objgrid.Rows[iRow].Cells[iCol].Style.DrawFill = true;
                                objgrid.Rows[iRow].Cells[iCol].Style.BackColor = Color.White;
                                if ((bool)objgrid.Rows[iRow].Cells[iCol].Value != true )
                                    objgrid.Rows[iRow].Cells[iCol].Value = bIsVal;

                            }
                        }
                    }));
                }
                else
                {
                    if (iRow < objgrid.Rows.Count)
                    {
                        if (iCol < objgrid.ColumnCount)
                        {
                            objgrid.Rows[iRow].Cells[iCol].Style.CustomizeFill = true;
                            objgrid.Rows[iRow].Cells[iCol].Style.DrawFill = true;
                            objgrid.Rows[iRow].Cells[iCol].Style.BackColor = Color.White;
                            if ((bool)objgrid.Rows[iRow].Cells[iCol].Value != true)
                                objgrid.Rows[iRow].Cells[iCol].Value = bIsVal;
                        }
                    }
                }
            }
            catch (Exception)
            {

            }
        }
        /// <summary>
        /// Data grid view text box cell
        /// </summary>
        /// <param name="objgrid">object rad datagird view</param>
        /// <param name="iRow">integer row index</param>
        /// <param name="iCol">integer col index</param>
        /// <param name="sVal">string value</param>
        /// <param name="cColor">Fore color</param>
        /// <param name="bColor">back color</param>
        public static void DgvTextBoxCell(RadGridView objgrid, int iRow, int iCol, string sVal, Color cColor, Color bColor)
        {
            try
            {
                if (objgrid.InvokeRequired)
                {
                    objgrid.Invoke(new EventHandler(delegate
                    {
                        if (iRow < objgrid.Rows.Count)
                        {
                            if (iCol < objgrid.ColumnCount)
                            {
                                objgrid.Rows[iRow].Cells[iCol].Style.CustomizeFill = true;
                                objgrid.Rows[iRow].Cells[iCol].Style.DrawFill = true;
                                objgrid.Rows[iRow].Cells[iCol].Style.ForeColor = cColor;
                                objgrid.Rows[iRow].Cells[iCol].Style.BackColor = bColor;
                                objgrid.Rows[iRow].Cells[iCol].Value = sVal;
                            }
                        }
                    }));
                }
                else
                {
                    if (iRow < objgrid.Rows.Count)
                    {
                        if (iCol < objgrid.ColumnCount)
                        {
                            objgrid.Rows[iRow].Cells[iCol].Style.CustomizeFill = true;
                            objgrid.Rows[iRow].Cells[iCol].Style.DrawFill = true;
                            objgrid.Rows[iRow].Cells[iCol].Style.ForeColor = cColor;
                            objgrid.Rows[iRow].Cells[iCol].Style.BackColor = bColor;
                            objgrid.Rows[iRow].Cells[iCol].Value = sVal;
                        }
                    }
                }
            }
            catch (Exception)
            {

            }
        }

        /// <summary>
        /// Data grid view data read function
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="irow">Integer row</param>
        /// <param name="icol">Integer col</param>
        /// <returns></returns>
        public static string DgvGetVal(object sender, int iRow, int iCol)
        {
            try
            {
                string sReVal = string.Empty;

                //send data
                var objgrid = sender as RadGridView;

                //check row
                if (iRow < objgrid.Rows.Count)
                {
                    //check col range
                    if (iCol < objgrid.ColumnCount)
                    {
                        try
                        {
                            //set boolean
                            sReVal = Convert.ToString(objgrid.Rows[iRow].Cells[iCol].Value);
                        }
                        catch
                        {
                            sReVal = string.Empty;
                        }
                    }
                }

                return sReVal;
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }

        /// <summary>
        /// Data grid view Get check box cell
        /// </summary>
        /// <param name="objgrid"></param>
        /// <param name="iRow"></param>
        /// <param name="iCol"></param>
        /// <returns></returns>
        public static bool IsChkBoxCell(this RadGridView objgrid, int iRow, int iCol)
        {
            try
            {
                bool retVal = false;

                //check row
                if (iRow < objgrid.Rows.Count)
                {
                    //check col range
                    if (iCol < objgrid.ColumnCount)
                    {
                        try
                        {
                            //set boolean
                            retVal = Convert.ToBoolean(objgrid.Rows[iRow].Cells[iCol].Value);
                        }
                        catch
                        {
                            retVal = false;
                        }
                    }
                }

                return retVal;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// DATAGRIDVIEW 컬럼생성
        /// </summary>
        public static bool AppendNewColumn(this RadGridView grid, string columnType, string columnFieldName, string columnHeadText, string columnHeadAlign, bool bReadOnly, int columHeadWith, string[] comboItems)
        {
            GridViewDataColumn newColumn = null;

            try
            {
                switch (columnType)
                {
                    case "Text":
                        newColumn = new GridViewTextBoxColumn();
                        break;

                    case "NumericText":
                        newColumn = new GridViewMaskBoxColumn();
                        ((GridViewMaskBoxColumn)newColumn).Mask = "f";
                        break;

                    case "Decimal":
                        newColumn = new GridViewDecimalColumn();
                        break;

                    case "DataTime":
                        newColumn = new GridViewDateTimeColumn();
                        break;

                    case "Image":
                        newColumn = new GridViewImageColumn();
                        ((GridViewImageColumn)newColumn).ImageLayout = ImageLayout.Center;
                        break;

                    case "ComboBox":
                        newColumn = new GridViewComboBoxColumn();
                        ((GridViewComboBoxColumn)newColumn).DataSource = comboItems;
                        break;

                    case "Command":
                        newColumn = new GridViewCommandColumn();
                        break;

                    case "CheckBox":
                        newColumn = new GridViewCheckBoxColumn();
                        break;
                }

                switch (columnHeadAlign)
                {
                    case "LEFT":
                        newColumn.TextAlignment = ContentAlignment.MiddleLeft;
                        break;

                    case "CENTER":
                        newColumn.TextAlignment = ContentAlignment.MiddleCenter;
                        break;

                    case "RIGHT":
                        newColumn.TextAlignment = ContentAlignment.MiddleRight;
                        break;
                }
                newColumn.Width = columHeadWith;
                newColumn.FieldName = columnFieldName;
                newColumn.HeaderText = columnHeadText;
                newColumn.ReadOnly = bReadOnly;
            }
            catch
            {
                WriteLog("AppendNewColumn Error.", TYPE.SYSTEM, MSG_TYPE.ERROR);
            }

            if (newColumn != null)
            {
                grid.Columns.Add(newColumn);
                return true;
            }
            return false;
        }

        public static GridViewDataColumn AppendNewColumn(string columnType, string columnFieldName, string columnHeadText, string columnHeadAlign, int columHeadWith, string[] comboItems)
        {
            GridViewDataColumn newColumn = null;

            try
            {
                switch (columnType)
                {
                    case "Text":
                        newColumn = new GridViewTextBoxColumn();
                        break;

                    case "NumericText":
                        newColumn = new GridViewMaskBoxColumn();
                        ((GridViewMaskBoxColumn)newColumn).Mask = "f";
                        break;

                    case "Decimal":
                        newColumn = new GridViewDecimalColumn();
                        break;

                    case "DataTime":
                        newColumn = new GridViewDateTimeColumn();
                        break;

                    case "Image":
                        newColumn = new GridViewImageColumn();
                        ((GridViewImageColumn)newColumn).ImageLayout = ImageLayout.Center;
                        break;

                    case "ComboBox":
                        newColumn = new GridViewComboBoxColumn();
                        ((GridViewComboBoxColumn)newColumn).DataSource = comboItems;
                        break;

                    case "Command":
                        newColumn = new GridViewCommandColumn();
                        break;

                    case "CheckBox":
                        newColumn = new GridViewCheckBoxColumn();
                        break;
                }

                switch (columnHeadAlign)
                {
                    case "LEFT":
                        newColumn.TextAlignment = ContentAlignment.MiddleLeft;
                        break;

                    case "CENTER":
                        newColumn.TextAlignment = ContentAlignment.MiddleCenter;
                        break;

                    case "RIGHT":
                        newColumn.TextAlignment = ContentAlignment.MiddleRight;
                        break;
                }
                newColumn.Width = columHeadWith;
                newColumn.FieldName = columnFieldName;
                newColumn.HeaderText = columnHeadText;
            }
            catch
            {
                WriteLog("AppendNewColumn Error.", TYPE.SYSTEM, MSG_TYPE.ERROR);
            }

            return newColumn;
        }

        public static void TextBoxCell(this RadGridView objgrid, int iRow, int iCol, string sVal, Color cColor, Color bColor)
        {
            try
            {
                if (objgrid.InvokeRequired)
                {
                    objgrid.Invoke(new EventHandler(delegate
                    {
                        if (iRow < objgrid.Rows.Count)
                        {
                            if (iCol < objgrid.ColumnCount)
                            {
                                objgrid.Rows[iRow].Cells[iCol].Style.CustomizeFill = true;
                                objgrid.Rows[iRow].Cells[iCol].Style.DrawFill = true;
                                objgrid.Rows[iRow].Cells[iCol].Style.ForeColor = cColor;
                                objgrid.Rows[iRow].Cells[iCol].Style.BackColor = bColor;
                                objgrid.Rows[iRow].Cells[iCol].Value = sVal;
                            }
                        }
                    }));
                }
                else
                {
                    if (iRow < objgrid.Rows.Count)
                    {
                        if (iCol < objgrid.ColumnCount)
                        {
                            objgrid.Rows[iRow].Cells[iCol].Style.CustomizeFill = true;
                            objgrid.Rows[iRow].Cells[iCol].Style.DrawFill = true;
                            objgrid.Rows[iRow].Cells[iCol].Style.ForeColor = cColor;
                            objgrid.Rows[iRow].Cells[iCol].Style.BackColor = bColor;
                            objgrid.Rows[iRow].Cells[iCol].Value = sVal;
                        }
                    }
                }
            }
            catch (Exception)
            {

            }
        }

        /// <summary>
        /// Data grid view Get check box cell
        /// </summary>
        /// <param name="gridView"></param>
        /// <param name="iRow"></param>
        /// <param name="iCol"></param>
        /// <returns></returns>
        public static bool IsCheckedCell(this RadGridView gridView, int iRow, int iCol)
        {
            bool retVal = false;

            //check row
            if (iRow < gridView.Rows.Count)
            {
                //check col range
                if (iCol < gridView.ColumnCount)
                {
                    try
                    {
                        //set boolean
                        retVal = Convert.ToBoolean(gridView.Rows[iRow].Cells[iCol].Value);
                    }
                    catch
                    {
                        WriteLog("IsCheckedCell Error.", TYPE.SYSTEM, MSG_TYPE.ERROR);
                        retVal = false;
                    }
                }
            }

            return retVal;
        }

        public static void ScrollToRow(this RadGridView objgrid, int theRow, bool isReverseView)
        {
            var tableElement = objgrid.CurrentView as GridTableElement;
            int maxRow = objgrid.Rows.Count;
            if (theRow > maxRow || theRow < 1)
                return;

            var selectRow = maxRow - theRow - 4;
            if (selectRow < 0)
                selectRow = 0;

            if (objgrid.InvokeRequired)
            {
                objgrid.Invoke(new MethodInvoker(() =>
                {
                    if (tableElement != null)
                    {
                        if (!isReverseView)
                            tableElement.ScrollToRow(selectRow);
                        else
                            tableElement.ScrollToRow(selectRow);
                    }
                }));//or change here something in the underlay datasource
            }
            else
            {
                if (!isReverseView)
                    tableElement.ScrollToRow(selectRow);
                else
                    tableElement.ScrollToRow(selectRow);
            }
        }
        #endregion </Data Grid View>

        #region Display mapdata of To GridView
        /// <summary>
        /// Init Gridview which include Program, Pattern and Checkbox
        /// </summary>
        /// <param name="gridView"></param>
        /// <param name="numSlots"></param>
        /// <param name="isCheck">CheckBox of slot</param>
        private static void InitGridViewCheck(RadGridView gridView, int numSlots, bool isCheck)
        {
            if (numSlots <= 0)
                return;
            try
            {
                if (gridView.InvokeRequired)
                {
                    gridView.Invoke(new EventHandler(delegate
                    {
                        if (gridView.Rows.Count > 0)
                            gridView.Rows.Clear();

                        //create row item
                        object[] oItems = new object[gridView.Columns.Count];

                        //create row data
                        for (int icnt = 0; icnt < numSlots; icnt++)
                        {
                            //set items
                            oItems[0] = numSlots - icnt;
                            oItems[1] = "No Data";
                            if (isCheck)
                                oItems[2] = true;

                            //add items
                            gridView.Rows.Add(oItems);
                        }
                        Array.Clear(oItems, 0, oItems.Length);
                    }));
                }
                else
                {
                    if (gridView.Rows.Count > 0)
                        gridView.Rows.Clear();

                    //create row item
                    object[] oItems = new object[gridView.Columns.Count];

                    //create row data
                    for (int icnt = 0; icnt < numSlots; icnt++)
                    {
                        //set items
                        oItems[0] = numSlots - icnt;
                        oItems[1] = "No Data";
                        if (isCheck)
                            oItems[2] = true;

                        //add items
                        gridView.Rows.Add(oItems);
                    }
                    Array.Clear(oItems, 0, oItems.Length);
                }
            }
            catch
            {
                WriteLog("InitGridViewCheck Error.", TYPE.SYSTEM, MSG_TYPE.ERROR);
            }
        }

        public static void CreateMapGridCheck(RadGridView gridView, int numSlots, bool isCheck)
        {
            try
            {
                if (gridView.InvokeRequired)
                {
                    gridView.Invoke(new EventHandler(delegate
                    {
                        //begin update
                        gridView.BeginUpdate();

                        //Initilaize grid view
                        InitRadGrid(gridView, false, true, false);

                        gridView.VerticalScrollState = ScrollState.AlwaysHide;
                        //set row height
                        var gridviewHeight = gridView.Height;
                        gridView.TableElement.RowHeight = gridviewHeight / numSlots;

                        //Init. colums
                        gridView.Columns.Clear();
                        gridView.Columns.Add(AppendNewColumn("Text", "ctrSlotNo", "No.", "CENTER", 50, null));
                        gridView.Columns.Add(AppendNewColumn("Text", "ctrState", "State", "CENTER", 180, null));

                        if (isCheck)
                            gridView.Columns.Add(AppendNewColumn("CheckBox", "ctrCheck", "Check", "CENTER", 50, null));

                        //end update
                        gridView.EndUpdate();

                        //clear data
                        InitGridViewCheck(gridView, numSlots, isCheck);
                    }));
                }
                else
                {
                    //begin update
                    gridView.BeginUpdate();

                    //Initilaize grid view
                    InitRadGrid(gridView, false, true, false);

                    gridView.VerticalScrollState = ScrollState.AlwaysHide;
                    //set row height
                    var gridviewHeight = gridView.Height;
                    gridView.TableElement.RowHeight = gridviewHeight / numSlots;

                    //Init. colums
                    gridView.Columns.Clear();
                    gridView.Columns.Add(AppendNewColumn("Text", "ctrSlotNo", "No.", "CENTER", 50, null));
                    gridView.Columns.Add(AppendNewColumn("Text", "ctrState", "State", "CENTER", 180, null));

                    if (isCheck)
                        gridView.Columns.Add(AppendNewColumn("CheckBox", "ctrCheck", "Check", "CENTER", 50, null));

                    //end update
                    gridView.EndUpdate();

                    //clear data
                    InitGridViewCheck(gridView, numSlots, isCheck);
                }
            }
            catch (Exception ex)
            {
                WriteLog("CreateMapGridCheck Error.", TYPE.SYSTEM, MSG_TYPE.ERROR);
            }
        }

        public static void ReDrawAutoMapData(RadGridView gridView, FoupInfo foupInfo)
        {
            try
            {
                //check count
                if (gridView.Rows.Count != foupInfo.Mapdata.Length)
                    return;

                var sItem = string.Empty;
                var fcolor = Color.DimGray;
                var bcolor = Color.White;
                var waferStt = SLOT_STATUS.NO_WAFER;
                int iColWaferInfo = (int)GRIDVIEW_COLS.WAFER_INFO;
                //search map data
                for (int ir = (foupInfo.Mapdata.Length - 1); ir >= 0; ir--)
                {
                    waferStt = foupInfo.Mapdata[(foupInfo.Mapdata.Length - 1) - ir];

                    switch (waferStt)
                    {
                        case SLOT_STATUS.NO_WAFER:
                            sItem = "No Wafer";
                            fcolor = Color.Silver;
                            bcolor = Color.White;
                            break;

                        case SLOT_STATUS.IN_WAFER:
                            sItem = "In Wafer";
                            fcolor = Color.Orange;
                            bcolor = Color.White;
                            break;

                        case SLOT_STATUS.WAFER_CROSS:
                            sItem = "Cross Wafer";
                            fcolor = Color.Red;
                            bcolor = Color.White;
                            break;

                        case SLOT_STATUS.WAFER_DOUBLE:
                            sItem = "Double Wafer";
                            fcolor = Color.Red;
                            bcolor = Color.White;
                            break;

                        case SLOT_STATUS.WORKING:
                            sItem = "Working Wafer";
                            fcolor = Color.Lime;
                            bcolor = Color.White;
                            break;

                        case SLOT_STATUS.FINISH:
                            sItem = "Finish Wafer";
                            fcolor = Color.Black;
                            bcolor = Color.White;
                            break;

                        case SLOT_STATUS.NG:
                            sItem = "NG Wafer";
                            fcolor = Color.Red;
                            bcolor = Color.White;
                            break;

                        default:
                            break;
                    }
                    DgvTextBoxCell(gridView, ir, iColWaferInfo, sItem, fcolor, bcolor);
                }
            }
            catch
            {
                WriteLog("ReDrawAutoMapData Error.", TYPE.SYSTEM, MSG_TYPE.ERROR);
            }
        }

        public static void ReDrawAutoMapData(RadGridView gridView, int numSlots, WaferInfo waferInfo)
        {
            try
            {

                var strWaferStt = string.Empty;
                var fcolor = Color.DimGray;
                var bcolor = Color.White;
                int iColWaferInfo = (int)GRIDVIEW_COLS.WAFER_INFO;
                var iRow = gridView.RowCount - numSlots;
                if (iRow < 0 || iRow > gridView.RowCount)
                {
                    var strMsg = "Row Index is not correct!:" + iRow.ToString();
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.ERROR);
                    return;
                }

                switch (waferInfo.WaferStatus)
                {
                    case SLOT_STATUS.NO_WAFER:
                        strWaferStt = "No wafer";
                        fcolor = Color.Silver;
                        bcolor = Color.White;
                        break;

                    case SLOT_STATUS.IN_WAFER:
                        strWaferStt = "In wafer";
                        fcolor = Color.Orange;
                        bcolor = Color.White;
                        break;

                    case SLOT_STATUS.WAFER_CROSS:
                        strWaferStt = "Cross Wafer";
                        fcolor = Color.Red;
                        bcolor = Color.White;
                        break;

                    case SLOT_STATUS.WAFER_DOUBLE:
                        strWaferStt = "Double Wafer";
                        fcolor = Color.Red;
                        bcolor = Color.White;
                        break;

                    case SLOT_STATUS.WORKING:
                        strWaferStt = "Working Wafer";
                        fcolor = Color.Lime;
                        bcolor = Color.White;
                        break;

                    case SLOT_STATUS.FINISH:
                        strWaferStt = "Finish Wafer";
                        fcolor = Color.Blue;
                        bcolor = Color.White;
                        break;

                    case SLOT_STATUS.NG:
                        strWaferStt = "NG Wafer";
                        fcolor = Color.Red;
                        bcolor = Color.White;
                        break;

                    default:
                        break;
                }

                DgvTextBoxCell(gridView, iRow, iColWaferInfo, strWaferStt, fcolor, bcolor);
            }
            catch
            {
                WriteLog("ReDrawAutoMapData Error.", TYPE.SYSTEM, MSG_TYPE.ERROR);
            }
        }

        public static void ReDrawMapData(RadGridView gridView, int numSlots, SLOT_STATUS[] waferMap)
        {
            try
            {
                //check count
                if (gridView.Rows.Count != numSlots)
                    return;

                var sItem = string.Empty;
                var fcolor = Color.DimGray;
                var waferStt = SLOT_STATUS.NO_WAFER;
                int iColWaferInfo = (int)GRIDVIEW_COLS.WAFER_INFO;
                //search map data
                for (int ir = (numSlots - 1); ir >= 0; ir--)
                {
                    waferStt = waferMap[(numSlots - 1) - ir];

                    switch (waferStt)
                    {
                        case SLOT_STATUS.NO_WAFER:
                            sItem = "No wafer";
                            fcolor = Color.Silver;
                            break;

                        case SLOT_STATUS.IN_WAFER:
                            sItem = "In wafer";
                            fcolor = Color.Orange;
                            break;

                        case SLOT_STATUS.WAFER_CROSS:
                            sItem = "Cross Wafer";
                            fcolor = Color.Red;
                            break;

                        case SLOT_STATUS.WAFER_DOUBLE:
                            sItem = "Double Wafer";
                            fcolor = Color.Red;
                            break;

                        default:
                            break;
                    }
                    DgvTextBoxCell(gridView, ir, iColWaferInfo, sItem, fcolor, Color.White);
                }
            }
            catch
            {
                WriteLog("ReDrawMapData Error.", TYPE.SYSTEM, MSG_TYPE.ERROR);
            }
        }

        public static string ReDrawMapData(RadGridView gridView, int numSlots, SLOT_STATUS waferStt)
        {
            var strMsg = string.Empty;
            try
            {
                var strWaferStt = string.Empty;
                var fcolor = Color.DimGray;
                int iColWaferInfo = (int)GRIDVIEW_COLS.WAFER_INFO;
                var iRow = gridView.RowCount - numSlots;
                if (iRow < 0 || iRow > gridView.RowCount)
                {
                    strMsg = "Row Index is not correct!:" + iRow.ToString();
                    WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.ERROR);
                    return strMsg;
                }

                switch (waferStt)
                {
                    case SLOT_STATUS.NO_WAFER:
                        strWaferStt = "No wafer";
                        fcolor = Color.Silver;
                        break;

                    case SLOT_STATUS.IN_WAFER:
                        strWaferStt = "In wafer";
                        fcolor = Color.Orange;
                        break;

                    case SLOT_STATUS.WAFER_CROSS:
                        strWaferStt = "Cross Wafer";
                        fcolor = Color.Red;
                        break;

                    case SLOT_STATUS.WAFER_DOUBLE:
                        strWaferStt = "Double Wafer";
                        fcolor = Color.Red;
                        break;

                    default:
                        break;
                }
                DgvTextBoxCell(gridView, iRow, iColWaferInfo, strWaferStt, fcolor, Color.White);
                return strMsg;
            }
            catch
            {
                strMsg = "ReDraw Map Data Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.ERROR);                
                return strMsg;
            }
        }

        public static SLOT_STATUS[] GetWaferSlotStt(RadGridView gridView)
        {
            try
            {
                var numElements = gridView.RowCount;
                var slotStt = new SLOT_STATUS[numElements];

                var iColCheck = (int)GRIDVIEW_COLS.WAFER_INFO;

                for (var iRow = 0; iRow < numElements; iRow++)
                {
                    var strWaferStt = DgvGetVal(gridView, iRow, iColCheck);
                    var tempSlotStt = SLOT_STATUS.NO_WAFER;
                    switch (strWaferStt)
                    {
                        case "No wafer":
                            tempSlotStt = SLOT_STATUS.NO_WAFER;
                            break;

                        case "In wafer":
                            tempSlotStt = SLOT_STATUS.IN_WAFER;
                            break;

                        case "Cross Wafer":
                            tempSlotStt = SLOT_STATUS.WAFER_CROSS;
                            break;

                        case "Double Wafer":
                            tempSlotStt = SLOT_STATUS.WAFER_DOUBLE;
                            break;

                        default:
                            break;
                    }

                    slotStt[numElements - 1 - iRow] = tempSlotStt;
                }
                return slotStt;
            }
            catch
            {
                WriteLog("GetWaferSlotStt Error.", TYPE.SYSTEM, MSG_TYPE.ERROR);
                return null;
            }
        }
        #endregion <Display mapdata of To GridView>

        public static ROBOT_STAGES_NAME ComboBoxGetStageName(ComboBox comboBox)
        {
            return (ROBOT_STAGES_NAME)(Enum.Parse(typeof(ROBOT_STAGES_NAME), comboBox.Text));
        }

        public static USER_MODE ComboBoxGetAdminMode(ComboBox comboBox)
        {
            return (USER_MODE)(Enum.Parse(typeof(USER_MODE), comboBox.Text));
        }
    }
}