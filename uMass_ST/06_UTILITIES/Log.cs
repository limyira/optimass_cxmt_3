using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

using uMass_ST.Definitions;
using uMass_ST.Forms;

namespace uMass_ST.Utilities
{
    public sealed class Log
    {
        #region  <Definitions>

        public const string FILE_LOG_TYPE = ".log";

        public enum MSG_TYPE
        {
            WORK = MessageBoxIcon.Information,
            ERROR = MessageBoxIcon.Error,
            EVENT = MessageBoxIcon.None,
            WARNING = MessageBoxIcon.Warning,
        }

        public enum WRITE_FILE
        {
            _TRUE = 1,
            _FALSE = 0
        }

        public enum SHOW_MSB
        {
            _TRUE = 1,
            _FALSE = 0
        }

        public enum TYPE
        {
            /// <summary>
            /// Auto-run
            /// </summary>
            NONE,
            MANUAL,
            AUTO,
            SYSTEM,
        }
        #endregion </Definitions>

        #region <Properties>
        private static FORM_LOG _frmLog;

        private static string _pathLogging;// = DEF_PATHS._FILE_ROOT + DEF_PATHS._FILE_LOG_FOLDER;
        private static string _strLastLogDate;

        private static readonly object _thisLock = new object();
        #endregion </Properties>

        public static void AssignLogFormAndPath(FORM_LOG frmLog, string logPath)
        {
            _frmLog = frmLog;
            _pathLogging = logPath;
        }

        public static void WriteLog(string strMsg, TYPE nType = TYPE.SYSTEM, MSG_TYPE nMsgType = MSG_TYPE.WORK, SHOW_MSB isShowErrMsgBox = SHOW_MSB._FALSE)
        {
            var strFileDir = "";
            var strFileName = "";

            var strCurTime = "";
            var strType = "";
            var strLogMsg = "";

            //날짜 시간 얻기
            var strYear = $"{DateTime.Now.Year:0000}";
            var strMonth = $"{DateTime.Now.Month:00}";
            var strDay = $"{DateTime.Now.Day:00}";

            var strHour = $"{DateTime.Now.Hour:00}";
            var strMinute = $"{DateTime.Now.Minute:00}";
            var strSecond = $"{DateTime.Now.Second:00}";
            var strmilliSecond = $"{DateTime.Now.Millisecond:000}";

            strFileDir += _pathLogging;

            if (!Directory.Exists(strFileDir))
                Directory.CreateDirectory(strFileDir);

            strFileDir += strYear + "\\" + strMonth + "\\" + strDay + "\\";
            if (!Directory.Exists(strFileDir))
                Directory.CreateDirectory(strFileDir);

            strFileName = Enum.GetName(typeof(TYPE), nType) + FILE_LOG_TYPE;

            strFileName = strFileDir + strFileName;

            //메세지 제작
            strCurTime = "[" + strHour + ":" + strMinute + ":" + strSecond + "." + strmilliSecond + "]";

            switch (nType)
            {
                case TYPE.AUTO:
                    strType = "[AUTO]";
                    break;
                case TYPE.MANUAL:
                    strType = "[MANUAL]";
                    break;
                case TYPE.SYSTEM:
                    strType = "[SYSTEM]";
                    break;
                default:
                    strType = "[SYSTEM]";
                    break;
            }

            switch (nMsgType)
            {
                case MSG_TYPE.WORK:
                    strType += "[WORK]";
                    break;
                case MSG_TYPE.ERROR:
                    strType += "[ERROR]";
                    break;
                case MSG_TYPE.EVENT:
                    strType += "[EVENT]";
                    break;
                case MSG_TYPE.WARNING:
                    strType += "[WARNING]";
                    break;
                default:
                    strType += "[WORK]";
                    break;
            }

            strLogMsg = strCurTime + strType + strMsg;
            
            WriteMsgToFile(strLogMsg, strFileName);

            if (isShowErrMsgBox == SHOW_MSB._TRUE)
            {
                var popupMsg = new POPUP_MESSAGE_BOX();

                if (nMsgType == MSG_TYPE.ERROR)
                    popupMsg.SetWorkText(strMsg, false, true);
                else if (nMsgType == MSG_TYPE.WARNING)
                    popupMsg.SetWorkText(strMsg, false, false);
            }

            try
            {
                _frmLog.WriteLogs(strLogMsg);
                _frmLog.WriteLogToStatusbar(strLogMsg, (int)nMsgType);
            }
            catch (Exception ex)
            {
                // WriteLog(ex.Message, MSG_TYPE.WORK, ERROR_TYPE.ERR04, isWriteToFile);
                Console.WriteLine(ex.Message);
            }
        }

        public static void WriteOffsetLog(decimal offset)
        {
            var strFileDir = "";
            var strFileName = "";

            var strCurTime = "";
            var strType = "";
            var strLogMsg = "";

            //날짜 시간 얻기
            var strYear = $"{DateTime.Now.Year:0000}";
            var strMonth = $"{DateTime.Now.Month:00}";
            var strDay = $"{DateTime.Now.Day:00}";

            var strHour = $"{DateTime.Now.Hour:00}";
            var strMinute = $"{DateTime.Now.Minute:00}";
            var strSecond = $"{DateTime.Now.Second:00}";
            var strmilliSecond = $"{DateTime.Now.Millisecond:000}";

            strFileDir += _pathLogging;

            if (!Directory.Exists(strFileDir))
                Directory.CreateDirectory(strFileDir);

            strFileDir += strYear + "\\" + strMonth + "\\" + strDay + "\\";
            if (!Directory.Exists(strFileDir))
                Directory.CreateDirectory(strFileDir);

            strFileName = "OFFSET" + FILE_LOG_TYPE;

            strFileName = strFileDir + strFileName;

            //메세지 제작
            strCurTime = "[" + strHour + ":" + strMinute + ":" + strSecond + "." + strmilliSecond + "]";
            strLogMsg = strCurTime + strType + " " + offset.ToString();

            WriteMsgToFile(strLogMsg, strFileName);
        }

        public static void WriteWaferTempLog(string waferTemp, string foupId, WaferInfo waferInfo)
        {
            var strFileDir = "";
            var strFileName = "";

            var strCurTime = "";
            var strType = "";
            var strLogMsg = "";

            //날짜 시간 얻기
            var strYear = $"{DateTime.Now.Year:0000}";
            var strMonth = $"{DateTime.Now.Month:00}";
            var strDay = $"{DateTime.Now.Day:00}";

            var strHour = $"{DateTime.Now.Hour:00}";
            var strMinute = $"{DateTime.Now.Minute:00}";
            var strSecond = $"{DateTime.Now.Second:00}";
            var strmilliSecond = $"{DateTime.Now.Millisecond:000}";

            strFileDir += _pathLogging;

            if (!Directory.Exists(strFileDir))
                Directory.CreateDirectory(strFileDir);

            strFileDir += strYear + "\\" + strMonth + "\\" + strDay + "\\";
            if (!Directory.Exists(strFileDir))
                Directory.CreateDirectory(strFileDir);

            strFileName = "WAFER_TEMP" + FILE_LOG_TYPE;

            strFileName = strFileDir + strFileName;

            //메세지 제작
            strCurTime = "[" + strHour + ":" + strMinute + ":" + strSecond + "." + strmilliSecond + "]";
            strLogMsg = strCurTime + strType + " " + waferTemp + " C, " + " FoupInfo : " + foupId + ", " + "WaferInfo : " + waferInfo.WaferID;

            WriteMsgToFile(strLogMsg, strFileName);
        }

        public static void WriteLogModule(DEVICE_MODULE_ID devID, string strMsg, MSG_TYPE nMsgType = MSG_TYPE.WORK)
        {
            var strFileDir = "";
            var strFileName = "";

            var strCurTime = "";
            var strType = "";
            var strLogMsg = "";

            //날짜 시간 얻기
            var strYear = $"{DateTime.Now.Year:0000}";
            var strMonth = $"{DateTime.Now.Month:00}";
            var strDay = $"{DateTime.Now.Day:00}";

            var strHour = $"{DateTime.Now.Hour:00}";
            var strMinute = $"{DateTime.Now.Minute:00}";
            var strSecond = $"{DateTime.Now.Second:00}";
            var strmilliSecond = $"{DateTime.Now.Millisecond:000}";

            strFileDir += _pathLogging;

            if (!Directory.Exists(strFileDir))
                Directory.CreateDirectory(strFileDir);

            strFileDir += strYear + "\\" + strMonth + "\\" + strDay + "\\DEVICE\\";
            if (!Directory.Exists(strFileDir))
                Directory.CreateDirectory(strFileDir);

            strFileName = Enum.GetName(typeof(DEVICE_MODULE_ID), devID) + FILE_LOG_TYPE;

            strFileName = strFileDir + strFileName;

            //메세지 제작
            strCurTime = "[" + strHour + ":" + strMinute + ":" + strSecond + "." + strmilliSecond + "]";

            switch (nMsgType)
            {
                case MSG_TYPE.WORK:
                    strType += "[WORK]";
                    break;
                case MSG_TYPE.ERROR:
                    strType += "[ERROR]";
                    break;
                case MSG_TYPE.EVENT:
                    strType += "[EVENT]";
                    break;
                case MSG_TYPE.WARNING:
                    strType += "[WARNING]";
                    break;
                default:
                    strType += "[WORK]";
                    break;
            }

            strLogMsg = strCurTime + strType + strMsg;
            
            WriteMsgToFile(strLogMsg, strFileName);
        }

        public static void WriteLogAwc(MEASUREMENT_ID measureID, string strMsg)
        {
            var strFileDir = "";
            var strFileName = "";

            var strCurTime = "";
            var strType = "";
            var strLogMsg = "";

            //날짜 시간 얻기
            var strYear = $"{DateTime.Now.Year:0000}";
            var strMonth = $"{DateTime.Now.Month:00}";
            var strDay = $"{DateTime.Now.Day:00}";

            var strHour = $"{DateTime.Now.Hour:00}";
            var strMinute = $"{DateTime.Now.Minute:00}";
            var strSecond = $"{DateTime.Now.Second:00}";
            var strmilliSecond = $"{DateTime.Now.Millisecond:000}";

            strFileDir += _pathLogging;

            if (!Directory.Exists(strFileDir))
                Directory.CreateDirectory(strFileDir);

            strFileDir += strYear + "\\" + strMonth + "\\" + strDay + "\\AWC\\";
            if (!Directory.Exists(strFileDir))
                Directory.CreateDirectory(strFileDir);

            strFileName = Enum.GetName(typeof(MEASUREMENT_ID), measureID) + FILE_LOG_TYPE;

            strFileName = strFileDir + strFileName;

            //메세지 제작
            strCurTime = "[" + strHour + ":" + strMinute + ":" + strSecond + "." + strmilliSecond + "]";

            strLogMsg = strCurTime + strType + strMsg;

            WriteMsgToFile(strLogMsg, strFileName);
        }

        private static void WriteMsgToFile(string strLogMsg, string strFileName)
        {
            lock (_thisLock)
            {
                try
                {
                    var fp = new FileStream(strFileName, FileMode.Append, FileAccess.Write);
                    var fw = new StreamWriter(fp);

                    fw.WriteLine(strLogMsg);

                    fw.Close();
                }
                catch
                {
                }
            }
        }

        [Obsolete("This fucntion is no longer in use.", true)]
        private static bool LoadLastLog()
        {
            var strDir = _pathLogging;
            if (Directory.Exists(strDir) == false)
                Directory.CreateDirectory(strDir);

            var strFile = strDir + "LastLog.ini";

            var fs = new FileStream(strFile, FileMode.OpenOrCreate, FileAccess.Read);
            var sr = new StreamReader(fs, System.Text.Encoding.UTF8);
            sr.BaseStream.Seek(0, SeekOrigin.Begin);

            var strBuffer = "";
            var strRemove = "";
            var strTemp = "";

            try
            {
                while (sr.Peek() > -1)
                {
                    strBuffer = sr.ReadLine();
                    strRemove = "[LAST LOG] : ";
                    if (strBuffer.Contains(strRemove) == true)
                    {
                        strTemp = strBuffer.Remove(0, strRemove.Length);
                        if (strTemp != string.Empty)
                            _strLastLogDate = strTemp;
                    }
                }
                sr.Close();
            }
            catch (FileNotFoundException ex)
            {
                MessageBox.Show(ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        [Obsolete("This function is no longer in use.")]
        private static void SaveLastLog()
        {
            var strDir = _pathLogging;
            if (Directory.Exists(strDir) == false)
                Directory.CreateDirectory(strDir);

            var strFile = strDir + "LastLog.ini";

            var sw = new StreamWriter(strFile, false);
            sw.BaseStream.Seek(0, SeekOrigin.Begin);

            var strBuffer = "[LAST LOG] : " + _strLastLogDate;
            sw.WriteLine(strBuffer);

            sw.Close();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string GetMethodName(int stackID = 1)
        {
            // current method : stackID = 1
            // Previous method :stack ID = 2
            var st = new StackTrace();
            var sf = st.GetFrame(stackID);
            return "\t\t\t" + sf.GetMethod().Name + "()\n\t\t\t";
        }
    }
}