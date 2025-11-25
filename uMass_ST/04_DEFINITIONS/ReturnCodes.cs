using System.Collections.Generic;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Definitions
{
    /// <summary>
    /// Return code and value for error
    /// </summary>
    public enum RETURN_CODE : int
    {
        /// <summary>
        /// Error occur
        /// </summary>
        _FALSE = 0,
        /// <summary>
        /// Function is normal
        /// </summary>
        _TRUE = 1,
        /// <summary>
        /// Exception Occur
        /// </summary>
        _EXCEPTION = 2,

        _TIMEOUT = 5,

        PROGRAM_STARTED = 10,
        PROGRAM_CLOSING = 11,

        SOURCE_PATH_NOT_EXIST = 20,

        RECIPE_NAME_EMPTY = 100,
        Recipe_NAME_EXIST,
        RECIPE_NAME_DEFAULT,

        ERROR_MAX,
    }

    public class RETURN_MSG
    {
#if LANG_KR
        private static LANG _curLang = LANG.KR;
#else
        private static LANG _curLang = LANG.EN;
#endif

        private static List<RETURN_CODE> _retCodesList = new List<RETURN_CODE>();
        private static RETURN_CODE _lastRetCode;
        public static RETURN_CODE LastRetCode
        {
            set
            {
                _lastRetCode = value;
                _retCodesList.Add(LastRetCode);
            }
            get
            {
                return _lastRetCode;
            }
        }

        public static string[] MSG_KOR = new string[(int)RETURN_CODE.ERROR_MAX];
        public static string[] MSG_ENG = new string[(int)RETURN_CODE.ERROR_MAX];

        static RETURN_MSG()
        {
            MSG_ENG[(int)RETURN_CODE._FALSE] = "";
            MSG_KOR[(int)RETURN_CODE._FALSE] = "";

            MSG_ENG[(int)RETURN_CODE._TRUE] = "";
            MSG_KOR[(int)RETURN_CODE._TRUE] = "";

            MSG_ENG[(int)RETURN_CODE._EXCEPTION] = "";
            MSG_KOR[(int)RETURN_CODE._EXCEPTION] = "";

            MSG_ENG[(int)RETURN_CODE.PROGRAM_STARTED] = "Machine is started";
            MSG_KOR[(int)RETURN_CODE.PROGRAM_STARTED] = "Machine is started";

            MSG_ENG[(int)RETURN_CODE.PROGRAM_CLOSING] = "Machine is closing";
            MSG_KOR[(int)RETURN_CODE.PROGRAM_CLOSING] = "Machine is closing";

            MSG_ENG[(int)RETURN_CODE.SOURCE_PATH_NOT_EXIST] = "Source path does not exist!";
            MSG_KOR[(int)RETURN_CODE.SOURCE_PATH_NOT_EXIST] = "Source path does not exist!";

            #region Model 
            MSG_ENG[(int)RETURN_CODE.RECIPE_NAME_EMPTY] = "Recipe Name is Empty!";
            MSG_KOR[(int)RETURN_CODE.RECIPE_NAME_EMPTY] = "Recipe Name is Empty!";

            MSG_ENG[(int)RETURN_CODE.Recipe_NAME_EXIST] = "Recipe already exist!";
            MSG_KOR[(int)RETURN_CODE.Recipe_NAME_EXIST] = "Recipe already exist!";

            MSG_ENG[(int)RETURN_CODE.RECIPE_NAME_DEFAULT] = "Recipe is DEFAUTL Recipe, can not be deleted!";
            MSG_KOR[(int)RETURN_CODE.RECIPE_NAME_DEFAULT] = "Recipe is DEFAUTL peceipe, can not be deleted!";
            #endregion  
        }

        public static string GetCodeMsg()
        {
            string codeMsg = string.Empty;
            if (_curLang == LANG.EN)
                codeMsg = MSG_ENG[(int)_lastRetCode];
            else // Korean language
                codeMsg = MSG_KOR[(int)_lastRetCode];

            return codeMsg;
        }

        public static string GetCodeMsg(RETURN_CODE retCode)
        {
            string codeMsg = string.Empty;
            if (_curLang == LANG.EN)
                codeMsg = MSG_ENG[(int)retCode];
            else // Korean language
                codeMsg = MSG_KOR[(int)retCode];

            return codeMsg;
        }

        public static void WriteLogCode(TYPE type, MSG_TYPE msgType, SHOW_MSB showMsg = SHOW_MSB._FALSE)
        {
            WriteLog(GetCodeMsg(), type, msgType, showMsg);
        }

        public static void PrintAllRetCode()
        {
            if (_retCodesList == null || _retCodesList.Count <= 0)
            {
                foreach (var item in _retCodesList)
                {
                    WriteLog(GetCodeMsg(item));
                }
            }
        }
    }
}
