using System;
using System.Collections.Generic;
using System.Text;

namespace uMass_ST.Utilities
{
    public sealed class IniFile
    {
        #region <Defines> 
        #endregion </Defines>

        private readonly string _path;

        public IniFile(string iniPath)
        {
            _path = iniPath;
        }

        public void WriteValue(string section, string key, string value)
        {
            Win32.WritePrivateProfileString(section, key, value, _path);
        }

        public void WriteValue(string section, string key, int iValue)
        {
            var value = iValue.ToString();
            Win32.WritePrivateProfileString(section, key, value, _path);
        }

        public void WriteValue(string section, string key, double dValue)
        {
            var value = dValue.ToString();
            Win32.WritePrivateProfileString(section, key, value, _path);
        }

        public void WriteValue(string section, string key, decimal fValue)
        {
            var value = fValue.ToString();
            Win32.WritePrivateProfileString(section, key, value, _path);
        }

        public string ReadValue(string section, string key, string defaultVal)
        {
            var buffer = new StringBuilder(255);
            Win32.GetPrivateProfileString(section, key, defaultVal, buffer, 255, _path);

            return buffer.ToString();
        }

        public double ReadValue(string section, string key, double defaultVal)
        {
            var buffer = new StringBuilder(255);
            Win32.GetPrivateProfileString(section, key, defaultVal.ToString(), buffer, 255, _path);

            double dVal;
            double.TryParse(buffer.ToString(), out dVal);

            return dVal;
        }

        public decimal ReadValue(string section, string key, decimal defaultVal)
        {
            var buffer = new StringBuilder(255);
            Win32.GetPrivateProfileString(section, key, defaultVal.ToString(), buffer, 255, _path);

            decimal fVal;
            decimal.TryParse(buffer.ToString(), out fVal);

            return fVal;
        }

        public int ReadValue(string section, string key, int defaultVal)
        {
            var buffer = new StringBuilder(255);
            Win32.GetPrivateProfileString(section, key, defaultVal.ToString(), buffer, 255, _path);

            int iVal;
            int.TryParse(buffer.ToString(), out iVal);

            return iVal;
        }

        public string[] ReadValueAll(string section)
        {
            for(int maxsize = 500; true; maxsize *= 2)
            {
                byte[] bytes = new byte[maxsize];
                int size = Win32.GetPrivateProfileString(section, 0, "", bytes, maxsize, _path);
                if(size < maxsize - 2)
                {
                    string entries = Encoding.ASCII.GetString(bytes, 0, size - (size > 0 ? 1 : 0));
                    return entries.Split(new char[] { '\0' });
                }
            }
        }

        private string[] GetSectionNames()
        {
            var bSection = new byte[100];
            if (Win32.GetPrivateProfileSectionNames(bSection, 100, _path) <= 0)
                return null;

            return Encoding.Default.GetString(bSection).Split(new char[1] {'\0'}, StringSplitOptions.RemoveEmptyEntries);
        }

        // Get section or Sensor Name, return Dict of region Name and region type
        public Dictionary<string, string> GetSectionsDrawReg( /*string category*/)
        {
            var category = string.Empty;

            var buffer = new byte[2048];
            var result = new Dictionary<string, string>();

            if (Win32.GetPrivateProfileSectionNames(buffer, 2048, _path) <= 0)
                return null;

            var arrSecs = Encoding.Default.GetString(buffer)
                .Split(new char[1] {'\0'}, StringSplitOptions.RemoveEmptyEntries);
            foreach (var item in arrSecs)
            {
                var type = ReadValue(item, "Type", string.Empty);
                if (!string.Equals(type, string.Empty))
                    result.Add(item, type);
            }

            return result;
        }

        public string[] GetSectionsParamRegs( /*string category*/)
        {
            var category = string.Empty;

            var buffer = new byte[2048];
            var result = new Dictionary<string, string>();

            if (Win32.GetPrivateProfileSectionNames(buffer, 2048, _path) <= 0)
                return null;

            return Encoding.Default.GetString(buffer)
                .Split(new char[1] {'\0'}, StringSplitOptions.RemoveEmptyEntries);
        }

        public void EraseIni()
        {
            var sections = GetSectionNames();
            foreach (var section in sections)
            {
                Win32.WritePrivateProfileString(section, null, null, _path);
            }
        }
    }
}