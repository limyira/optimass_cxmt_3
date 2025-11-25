using System;

namespace uMass_ST.Libraries.LpmN2
{
    /// <summary>
    /// LpmN2 command define class
    /// </summary>
    internal static class LpmN2Com
    {
        #region <Default Commands>
        /// <summary>
        /// Start mark
        /// </summary>
        public static char START = Convert.ToChar(0x3A);
        /// <summary>
        /// Carridge return
        /// </summary>
        public static char CR = Convert.ToChar(0x0d);
        #endregion </Default Commands>

        #region <Commands>
        /// Action Commands
        /// <summary>
        /// Write Set Point
        /// </summary>
        public static string DEVICE_ID = "00";
        /// <summary>
        /// Write Set Point
        /// </summary>
        public static string WRITE_SET_POINT = "01";
        /// <summary>
        /// Read Set Point
        /// </summary>
        public static string READ_SET_POINT = "02";
        /// <summary>
        /// Read Flow
        /// </summary>
        public static string READ_FLOW = "03";
        /// <summary>
        /// Read Reading Error
        /// </summary>
        public static string READ_READING_ERROR = "37";
        /// <summary>
        /// Write Reading Error
        /// </summary>
        public static string WRITE_READING_ERROR = "38";
        /// <summary>
        /// Read N2 Status
        /// </summary>
        public static string READ_N2_STATUS = "40";
        /// <summary>
        /// Write Device ID
        /// </summary>
        public static string WRITE_DEVICE_ID = "70";
        /// <summary>
        /// Read Device ID
        /// </summary>
        public static string READ_DEVICE_ID = "71";
        #endregion </Commands>

        #region <Response Commands>
        /// Response Commands
        /// <summary>
        /// Response Write Set Point
        /// </summary>
        public static string RES_WRITE_SET_POINT = "81";
        /// <summary>
        /// Response Read Set Point
        /// </summary>
        public static string RES_READ_SET_POINT = "82";
        /// <summary>
        /// Response Read Flow
        /// </summary>
        public static string RES_READ_FLOW = "83";
        /// <summary>
        /// Response Read Reading Error
        /// </summary>
        public static string RES_READ_READING_ERROR = "87";
        /// <summary>
        /// Response Write Reading Error
        /// </summary>
        public static string RES_WRITE_READING_ERROR = "88";
        /// <summary>
        /// Response Read N2 Status
        /// </summary>
        public static string RES_READ_N2_STATUS = "C0";
        /// <summary>
        /// Response Write Device ID
        /// </summary>
        public static string RES_WRITE_DEVICE_ID = "F0";
        /// <summary>
        /// Response Read Device ID
        /// </summary>
        public static string RES_READ_DEVICE_ID = "F1";
        #endregion </Response Commands>
    }
}
