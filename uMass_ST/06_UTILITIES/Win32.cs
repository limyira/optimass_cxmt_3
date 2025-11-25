using System.Text;
using System.Runtime.InteropServices;
using System.IO;
using System.Text.RegularExpressions;

namespace uMass_ST.Utilities
{
    /// <summary>
    /// Window 32 bit library class
    /// </summary>
    public class Win32
    {
        //// INI Write를 위한 API 선언
        //[DllImport("kernel32.dll")]
        //public static extern int GetPrivateProfileString(String section, String key, String def, StringBuilder retVal, int size, String filePath);
        //// INI Write를 위한 API 선언
        //[DllImport("kernel32.dll")]
        //public static extern int WritePrivateProfileString(String section, String key, String val, String filePath);


        //[DllImport("kernel32")]
        //public static extern uint GetTickCount();

        ///// <summary>
        ///// Window message send function
        ///// </summary>
        ///// <param name="hWnd">Handle window</param>
        ///// <param name="Msg">window message</param>
        ///// <param name="wParam">Parameter pointer</param>
        ///// <param name="lParam">Parameter pointer</param>
        ///// <returns></returns>
        //[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = false)]
        //public static extern IntPtr SendMessage(IntPtr hWnd, Int32 Msg, IntPtr wParam, IntPtr lParam);
        
        public static bool PathIsValid(string inputPath)
        {
            try
            {
                Path.GetFullPath(inputPath);
                if (inputPath.Length > 247) // depend on directory also
                    return false;
            }
            catch
            {
                return false;
            }
            return true;
        }

        public static string RemoveIllegalFileNameChars(string input, string replacement = "_")
        {
            var regexSearch = new string(Path.GetInvalidFileNameChars()) + new string(Path.GetInvalidPathChars());
            var r = new Regex(string.Format("[{0}]", Regex.Escape(regexSearch)));
            return r.Replace(input, replacement);
        }

        public const uint MAX_PATH = 260;

        #region System - Kernel32.dll
        /// <summary>
        /// Window system time clock tick count
        /// </summary>
        /// <returns></returns>
        [DllImport("kernel32")]
        public static extern uint GetTickCount();

        /// <summary>
        /// Set string builder size (Default size : 1024)
        /// </summary>
        public static int m_nStrBuilderSize = 1024;

        [DllImport("kernel32")]
        public static extern long WritePrivateProfileString(string section, string key, string val, string filePath);

        [DllImport("kernel32")]
        public static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal,
            int size, string filePath);

        [DllImport("kernel32")]
        public static extern int GetPrivateProfileString(string section, int key, string defaultVal,
            [MarshalAs(UnmanagedType.LPArray)] byte[] Result, int size, string filePath);

        [DllImport("kernel32")]
        public static extern uint GetPrivateProfileSectionNames(byte[] ipSections, uint nSize, string ipFileName);

        [DllImport("kernel32.dll")]
        public static extern int GetPrivateProfileSection(string lpAppName, byte[] lpszReturnBuffer, int nSize,
            string lpFileName);
        
        #endregion
    }
}
