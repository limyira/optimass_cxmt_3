using System;
using System.Collections.Generic;
using System.IO;
using System.Data;
using System.Data.OleDb;
using ADOX;

using uMass_ST.Definitions;

namespace uMass_ST.Libraries
{
    public class DataParameter
    {
        public string SaveTime;
        public string RecipeName;
        public string FoupID;
        public string LotID;
        public string WaferID;
        public string FoupInfo;
        public double Mass;
        public double Loadcell;
        public double Offset;
        public double Pressure;
        public double Temperature;
        public double Humidity;

        public DataParameter()
        {
            SaveTime = string.Empty;
            RecipeName = string.Empty;
            FoupID = string.Empty;
            LotID = string.Empty;
            WaferID = string.Empty;
            FoupInfo = string.Empty;
            Mass = 0.0;
            Loadcell = 0.0;
            Offset = 0.0;
            Pressure = 0.0;
            Temperature = 0.0;
            Humidity = 0.0;
        }
    }

    public class CDataBase
    {
        public DataParameter GetItemData(int i)
        {
            return m_Data[i];
        }

        public int CountData { get { return m_Data.Count; } }

        private List<DataParameter> m_Data;
        OleDbConnection m_dbCONN = new OleDbConnection();
        private string strDefault;

        public CDataBase()
        {
            m_Data = new List<DataParameter>();
            strDefault = string.Format("Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0}{1}.accdb", DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_DATABASE_FOLDER, "DATA");
        }

        ~CDataBase()
        {
            Close();
        }

        private bool Open(string strDbConn)
        {
            try
            {
                if (m_dbCONN.State == ConnectionState.Open)
                    return true;

                m_dbCONN = new OleDbConnection(strDbConn);
                //m_dbCONN.ConnectionString = strDbConn;
                m_dbCONN.Open();
            }
            catch
            {
                return false;
            }
            return true;
        }

        public void Close()
        {
            if (m_dbCONN.State == ConnectionState.Open)
                m_dbCONN.Close();
        }

        private void CreateDynamicDB(string strDbConn)
        {
            var connectionString = strDbConn + "; ACE OLEDB:Engine Type=5";

            var catalog = new Catalog();
            catalog.Create(connectionString);
            catalog = null;
        }

        private bool TableExits(string strTableName)
        {
            bool bRet = false;
            DataTable schemaTable = m_dbCONN.GetOleDbSchemaTable(
                                    OleDbSchemaGuid.Tables,
                                    new object[] { null, null, null, "TABLE" });

            for (int i = 0; i < schemaTable.Rows.Count; i++)
            {
                if (schemaTable.Rows[i].ItemArray[2].ToString() == strTableName)
                {
                    bRet = true;
                    break;
                }
            }

            return bRet;
        }


        private OleDbDataReader Execute(string strSqlCommand)
        {
            OleDbDataReader dbRs;
            OleDbCommand dbCMD = new OleDbCommand();

            dbCMD.CommandType = CommandType.Text;
            dbCMD.CommandTimeout = 90;
            dbCMD.CommandText = strSqlCommand;
            dbCMD.Connection = m_dbCONN;

            try
            {
                dbRs = dbCMD.ExecuteReader();
            }
            catch (Exception)
            {
                m_dbCONN.Close();
                //db_Error_Message = ex.Message.ToString();
                return null;
            }

            return dbRs;
        }

        private int ExecuteNoQuery(string strSqlCommand)
        {
            OleDbCommand dbCMD = new OleDbCommand();

            dbCMD = new OleDbCommand();
            dbCMD.CommandType = CommandType.Text;
            dbCMD.CommandTimeout = 90;
            dbCMD.CommandText = strSqlCommand;
            dbCMD.Connection = m_dbCONN;

            try
            {
                return dbCMD.ExecuteNonQuery();
            }
            catch (Exception)
            {
                return -1;
            }
        }

        private int ExecuteScalar(string strSqlCommand)
        {
            OleDbCommand dbCMD = new OleDbCommand();

            dbCMD = new OleDbCommand();
            dbCMD.CommandType = CommandType.Text;
            dbCMD.CommandTimeout = 90;
            dbCMD.CommandText = strSqlCommand;
            dbCMD.Connection = m_dbCONN;

            try
            {
                return Convert.ToInt32(dbCMD.ExecuteScalar());
            }
            catch (Exception)
            {
                return -1;
            }
        }

        public bool OpenDB(string strDbConn)
        {
            var line1 = strDbConn.Split(';');
            var line2 = line1[1].Split('=');

            if (!File.Exists(line2[1]))
                CreateDynamicDB(strDbConn);

            return Open(strDbConn);
        }

        public bool SearchData(string strTableName, string strSQL)
        {
            if (!OpenDB(strDefault))
                return false;

            OleDbDataReader reader = Execute(strSQL);

            m_Data.Clear();

            if (reader == null) return false;

            while (reader.Read())
            {
                DataParameter param = new DataParameter();
                if (strTableName == "DATA")
                {
                    param.SaveTime = reader["SAVE_TIME"].ToString();
                    param.RecipeName = reader["RECIPE"].ToString();
                    param.FoupID = reader["FOUPID"].ToString();
                    param.LotID = reader["LOTID"].ToString();
                    param.WaferID = reader["WAFERID"].ToString();
                    param.FoupInfo = reader["FOUP_INFO"].ToString();
                    param.Mass = Convert.ToDouble(reader["MASS"].ToString());
                    param.Loadcell = Convert.ToDouble(reader["LOADCELL"].ToString());
                    param.Offset = Convert.ToDouble(reader["OFFSET"].ToString());
                    param.Pressure = Convert.ToDouble(reader["PRESSURE"].ToString());
                    param.Temperature = Convert.ToDouble(reader["TEMPERATURE"].ToString());
                    param.Humidity = Convert.ToDouble(reader["HUMIDITY"].ToString());
                }
                else
                {
                    param.SaveTime = reader["SAVE_TIME"].ToString();
                    param.FoupInfo = reader["FOUP_INFO"].ToString();
                    param.Mass = Convert.ToDouble(reader["MASS"].ToString());
                    param.Loadcell = Convert.ToDouble(reader["LOADCELL"].ToString());
                    param.Offset = Convert.ToDouble(reader["OFFSET"].ToString());
                    param.Pressure = Convert.ToDouble(reader["PRESSURE"].ToString());
                    param.Temperature = Convert.ToDouble(reader["TEMPERATURE"].ToString());
                    param.Humidity = Convert.ToDouble(reader["HUMIDITY"].ToString());
                }
                m_Data.Add(param);
            }
            //Close();

            return true;
        }

        public bool InsertData(WaferInfo param, double CheckWaferMass, double checkWaferFirstMass, double checkWaferLastMass)
        {
            if (!OpenDB(strDefault))
                return false;

            double dCheckWaferData = CheckWaferMass - (checkWaferFirstMass + checkWaferLastMass) / 2;
            string strSQL;

            if (!param.MSC_Wafer)
                strSQL = string.Format("INSERT INTO {0} (SAVE_TIME, RECIPE, FOUPID, LOTID, WAFERID, FOUP_INFO, MASS, LOADCELL, OFFSET, PRESSURE, TEMPERATURE, HUMIDITY) " +
                                        "VALUES ('{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}')",
                            "DATA",
                            param.Data.SaveTime,
                            param.RecipeName,
                            param.FoupID,
                            param.LotID,
                            param.WaferID,
                            param.FoupInfo,
                            param.Data.Mass,
                            param.Data.BalanceLC,
                            Math.Round(param.Data.Mass - (dCheckWaferData + param.Data.BalanceLC), 7),
                            param.Data.Pressure,
                            param.Data.Temp,
                            param.Data.Humid);
            else
                strSQL = string.Format("INSERT INTO {0} (SAVE_TIME, FOUP_INFO, MASS, LOADCELL, OFFSET, PRESSURE, TEMPERATURE, HUMIDITY) " +
                                        "VALUES ('{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}')",
                            "CHECK_WAFER",
                            param.Data.SaveTime,
                            param.FoupInfo,
                            param.Data.Mass,
                            param.Data.BalanceLC,
                            Math.Round(param.Data.Mass - (dCheckWaferData + param.Data.BalanceLC), 7),
                            param.Data.Pressure,
                            param.Data.Temp,
                            param.Data.Humid);

            ExecuteNoQuery(strSQL);

            //Close();

            return true;
        }

        public bool DeleteData(string strSQL)
        {
            if (!OpenDB(strDefault))
                return false;

            ExecuteNoQuery(strSQL);

            //Close();

            return true;
        }

        public bool UpdateValue(WaferInfo param)
        {
            if (!OpenDB(strDefault))
                return false;

            string strSQL;

            if (!param.MSC_Wafer)
                strSQL = string.Format("UPDATE {0} SET RECIPE= '{2}', FOUPID= '{3}', LOTID= '{4}', WAFERID= '{5}', FOUP_INFO= '{6}',MASS= '{7}', LOADCELL= '{8}', OFFSET= '{9}', PRESSURE= '{10}', TEMPERATURE= '{11}', HUMIDITY= '{12}' WHERE SAVE_TIME='{1}'",
                            "DATA",
                            param.Data.SaveTime,
                            param.RecipeName,
                            param.FoupID,
                            param.LotID,
                            param.WaferID,
                            param.FoupInfo,
                            param.Data.Mass,
                            param.Data.BalanceLC,
                            param.Data.Mass - param.Data.BalanceLC,
                            param.Data.Pressure,
                            param.Data.Temp,
                            param.Data.Humid);
            else
                strSQL = string.Format("UPDATE {0} SET FOUP_INFO= '{2}', MASS= '{3}', LOADCELL= '{4}', OFFSET= '{5}', PRESSURE= '{6}', TEMPERATURE= '{7}', HUMIDITY= '{8}' WHERE SAVE_TIME='{1}'",
                            "CHECK_WAFER",
                            param.Data.SaveTime,
                            param.FoupInfo,
                            param.Data.Mass,
                            param.Data.BalanceLC,
                            param.Data.Mass - param.Data.BalanceLC,
                            param.Data.Pressure,
                            param.Data.Temp,
                            param.Data.Humid);

            ExecuteNoQuery(strSQL);

            //Close();

            return true;
        }

        public bool CreateTable(string strTableName)
        {
            if (!OpenDB(strDefault))
                return false;

            var strSQL = "CREATE TABLE " + strTableName + "(" +
                                "ID counter," +
                                "SAVE_TIME text," +
                                "RECIPE text," +
                                "FOUPID text," +
                                "LOTID text," +
                                "WAFERID text," +
                                "FOUP_INFO text," +
                                "MASS double," +
                                "LOADCELL double," +
                                "OFFSET double," +
                                "PRESSURE double," +
                                "TEMPERATURE double," +
                                "HUMIDITY double," +
                                "CONSTRAINT " + strTableName + "_PrimaryKey PRIMARY KEY (ID))";

            ExecuteNoQuery(strSQL);

            //Close();

            return true;
        }
    }
}
