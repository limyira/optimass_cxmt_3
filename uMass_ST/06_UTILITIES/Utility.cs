using System;
using System.Windows.Forms;

namespace uMass_ST.Utilities
{
    class Utility
    {
        /// <summary> HEX(16진수) -> DEC(16진수)
        /// </summary>
        /// <param name="HEX">16진수문자열</param>
        /// <returns>10진수값</returns>
        public static int HexToDec(string Hex)
        {
            return Convert.ToInt32(Hex, 16);
        }

        /// <summary> DEC(10진수) -> HEX(16진수)
        /// </summary>
        /// <param name="Dec">10진수값</param>
        /// <returns>16진수값</returns>
        public static string DecToHex(int Dec)
        {
            return Convert.ToString(Dec, 16);
        }

        /// <summary> HEX(16진수) -> BIN(2진수)
        /// </summary>
        /// <param name="Hex">16진수문자열</param>
        /// <returns>2진수</returns>
        public static bool HexToBin(string Hex)
        {
            int Data = HexToDec(Hex);
            return Convert.ToBoolean(Data);
        }

        public static string FloatToString(double fVal)
        {
            return string.Format("{0:F3}", fVal);
        }

        public static string FloatToLongString(double fVal)
        {
            return string.Format("{0:F4}", fVal);
        }
    }

    public static class Utility2
    {
        public static T FindComponent<T>(this string name, object targetClass) where T : class
        {
            try
            {
                System.Reflection.FieldInfo fi = targetClass.GetType().GetField(name, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                return fi.GetValue(targetClass) as T;
            }
            catch
            {
                return null;
            }
        }

        public static T FindComponent<T>(this object targetClass, string name) where T : class
        {
            try
            {
                System.Reflection.FieldInfo fi = targetClass.GetType().GetField(name, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                if (fi != null)
                    return fi.GetValue(targetClass) as T;
                return null;
            }
            catch
            {
                return null;
            }
        }

        public static void SetParent(this Form frm, object obj)
        {
            if (frm == null)
                return;

            Control pnl = obj as Control;
            if (pnl == null)
                return;

            frm.TopLevel = false;

            frm.FormBorderStyle = FormBorderStyle.None;
            frm.StartPosition = FormStartPosition.Manual;
            frm.Location = new System.Drawing.Point(0, 0);

            // 요 부분이 핵심.
            frm.Parent = pnl;
            frm.TopMost = true;
        }
    }
}
