using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Collections.Generic;

using uMass_ST.Definitions;
using uMass_ST.Processes;
using uMass_ST.Utilities;

using static uMass_ST.Utilities.Log;

namespace uMass_ST.Forms
{
    public partial class FORM_LOGIN : Form
    {
        private ProcessMain _procMain;

        public const string _LogIn_FILE_Name = "Password.ini";
        public const string _LogIn_FILE_Name2 = "Password2.ini";
        private int _TRUE = 1;
        private int _FALSE = 0;

        private List<string> _passwordList;
        private IniFile _iniFile;

        public FORM_LOGIN(ProcessMain procMain)
        {
            InitializeComponent();

            _procMain = procMain;
            _passwordList = new List<string>(3);
            for (int i = 0; i < 3; i++)
                _passwordList.Add(string.Empty);

            InitUI();
            InitializeIni();
            LoadUserPasswords();

            txtPassword.KeyPress += new KeyPressEventHandler(CheckEnter);
            this.ActiveControl = txtPassword;
        }

        private void InitUI()
        {
            var myEnumMemberCount = Enum.GetNames(typeof(USER_MODE)).Length;
            for (int i = 0; i < myEnumMemberCount; i++)
            {
                var item = Enum.GetName(typeof(USER_MODE), i);
                cmbUserList.Items.Add(item);
            }
            cmbUserList.SelectedIndex = (int)USER_MODE.USER;

            txtPassword.Text = "";
#if DEBUG
            cmbUserList.SelectedIndex = (int)USER_MODE.ADMIN;
            txtPassword.Text = "2214";
#endif
            btnLogin.MouseDown += new MouseEventHandler(btnLogin_MoveBtn_MouseDown);
        }

        private void InitializeIni()
        {
            var sfile = DEF_MACHINE._FILE_ROOT + DEF_MACHINE._FILE_MACHINE_FOLDER + DEF_MACHINE._FILE_SETUP_FOLDER + "UserList.ini";

            if (File.Exists(sfile))
                _iniFile = new IniFile(sfile);
            else
            {
                _iniFile = new IniFile(sfile);
                SaveUserPasswords();
            }
        }

        private void LoadUserPasswords()
        {
            var strMsg = string.Empty;

            try
            {
                _passwordList[(int)USER_MODE.USER] = _iniFile.ReadValue("USER_LIST", USER_MODE.USER.ToString(), "");
                _passwordList[(int)USER_MODE.ENGINEER] = _iniFile.ReadValue("USER_LIST", USER_MODE.ENGINEER.ToString(), "1234");
                _passwordList[(int)USER_MODE.ADMIN] = _iniFile.ReadValue("USER_LIST", USER_MODE.ADMIN.ToString(), "2214");
            }
            catch
            {
                strMsg = "Login LoadUserPasswords Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
            }
        }

        public RETURN_CODE SaveUserPasswords()
        {
            var strMsg = string.Empty;

            try
            {
                _iniFile.WriteValue("USER_LIST", USER_MODE.USER.ToString(), _passwordList[(int)USER_MODE.USER]);
                _iniFile.WriteValue("USER_LIST", USER_MODE.ENGINEER.ToString(), _passwordList[(int)USER_MODE.ENGINEER]);
                _iniFile.WriteValue("USER_LIST", USER_MODE.ADMIN.ToString(), _passwordList[(int)USER_MODE.ADMIN]);

                return RETURN_CODE._TRUE;
            }
            catch
            {
                strMsg = "Login SaveUserPasswords Error.";
                WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.WARNING, SHOW_MSB._TRUE);
                return RETURN_CODE._FALSE;
            }
        }

        public void SetAdminMode(USER_MODE userMode)
        {
            _procMain.FormMain.SetLabelUser(userMode);
        }

        public int CheckPassword(USER_MODE userMode, string strPassword)
        {
            if (strPassword == _passwordList[(int)userMode])
                return _TRUE;
            else
                return _FALSE;
        }

        #region <Winform events>
        private void btnLogin_MoveBtn_MouseDown(object sender, MouseEventArgs e)
        {
            var strMsg = string.Empty;
            strMsg = "Login Move Button MouseDown";
            WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            var userId = WinFormUtils.ComboBoxGetAdminMode(cmbUserList);

            if (userId == USER_MODE.USER)
            {
                txtPassword.Text = "";
                SetAdminMode(USER_MODE.USER);
                m_PassError.Visible = false;
                txtPassword.Text = string.Empty;
                _procMain.FormMain.cmdBarBtn_User_Off();
                this.Hide();
            }

            if (CheckPassword(userId, txtPassword.Text) == _TRUE)
            {
                if (userId == USER_MODE.ENGINEER)
                {
                    m_PassError.Visible = false;
                    txtPassword.BackColor = Color.White;
                    SetAdminMode(USER_MODE.ENGINEER);
                    txtPassword.Text = string.Empty;
                    _procMain.FormMain.cmdBarBtn_User_Off();
                    this.Hide();
                }
                else if (userId == USER_MODE.ADMIN)
                {
                    m_PassError.Visible = false;
                    txtPassword.BackColor = Color.White;
                    SetAdminMode(USER_MODE.ADMIN);
                    txtPassword.Text = string.Empty;
                    _procMain.FormMain.cmdBarBtn_User_Off();
                    this.Hide();
                }
            }
            else
            {
                m_PassError.Visible = true;
                txtPassword.BringToFront();
                txtPassword.BackColor = Color.FromArgb(252, 237, 237);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            var strMsg = string.Empty;
            strMsg = "Login Cancel Button Click";
            //WriteLog(strMsg, TYPE.SYSTEM, MSG_TYPE.EVENT);

            txtPassword.Text = string.Empty;
            _procMain.FormMain.cmdBarBtn_User_Off();
            this.Hide();
        }

        private void CheckEnter(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                var userId = WinFormUtils.ComboBoxGetAdminMode(cmbUserList);

                if (userId == USER_MODE.USER)
                {
                    txtPassword.Text = "";
                    SetAdminMode(USER_MODE.USER);
                    m_PassError.Visible = false;
                    txtPassword.Text = string.Empty;
                    _procMain.FormMain.cmdBarBtn_User_Off();
                    this.Hide();
                }

                if (CheckPassword(userId, txtPassword.Text) == _TRUE)
                {
                    if (userId == USER_MODE.ENGINEER)
                    {
                        m_PassError.Visible = false;
                        txtPassword.BackColor = Color.White;
                        SetAdminMode(USER_MODE.ENGINEER);
                        txtPassword.Text = string.Empty;
                        _procMain.FormMain.cmdBarBtn_User_Off();
                        this.Hide();
                    }
                    else if (userId == USER_MODE.ADMIN)
                    {
                        m_PassError.Visible = false;
                        txtPassword.BackColor = Color.White;
                        SetAdminMode(USER_MODE.ADMIN);
                        txtPassword.Text = string.Empty;
                        _procMain.FormMain.cmdBarBtn_User_Off();
                        this.Hide();
                    }
                }
                else
                {
                    m_PassError.Visible = true;
                    txtPassword.BringToFront();
                    txtPassword.BackColor = Color.FromArgb(252, 237, 237);
                }
            }
        }
        #endregion </Winform events>

        #region Temp not programed yet
        public int WriteLogInData(string strDir, string strFileName)
        {
            string CHPassword;
            try
            {
                if (!Directory.Exists(strDir))
                    Directory.CreateDirectory(strDir);

                CHPassword = strFileName;
                if (_procMain.UserMode == USER_MODE.ENGINEER)
                {
                    if (CheckAdminMode() == (int)USER_MODE.ENGINEER)
                        strFileName = strDir + _LogIn_FILE_Name;
                }
                else if (_procMain.UserMode == USER_MODE.ADMIN)
                {
                    if (CheckAdminMode2() == (int)USER_MODE.ADMIN)
                        strFileName = strDir + _LogIn_FILE_Name2;
                }

                FileStream fp = new FileStream(strFileName, FileMode.Create, FileAccess.Write);
                StreamWriter fw = new StreamWriter(fp);

                fw.WriteLine(CHPassword);

                fw.Close();
                fp.Close();
            }
            catch
            {
                return _FALSE;
            }

            return _TRUE;
        }

        public int OnMessageDlg(string strMsg, int nType)
        {
            return _TRUE;
        }

        public int CheckAdminMode()
        {

            if (_procMain.UserMode == (int)USER_MODE.USER)
            {
                OnMessageDlg(Lang.Language.Msg_No_Permission, (int)WARNING_TYPE.CAUTION);
                //Logging.WriteLogFile(Lang.Language.Msg_No_Permission, (int)LogData.MSG_TYPE.MESSAGE_ERROR); // temp remove
                return (int)USER_MODE.USER;
            }

            return (int)USER_MODE.ADMIN;
        }

        public int CheckAdminMode2()
        {

            if (_procMain.UserMode == USER_MODE.ENGINEER)
            {
                OnMessageDlg(Lang.Language.Msg_No_Permission, (int)WARNING_TYPE.CAUTION);
                //WriteLogFile(Lang.Language.Msg_No_Permission, (int)LogData.MSG_TYPE.MESSAGE_ERROR);
                return (int)USER_MODE.ENGINEER;
            }
            else if (_procMain.UserMode == (int)USER_MODE.USER)
            {
                OnMessageDlg(Lang.Language.Msg_No_Permission, (int)WARNING_TYPE.CAUTION);
                //WriteLogFile(Lang.Language.Msg_No_Permission, (int)LogData.MSG_TYPE.MESSAGE_ERROR);
                return (int)USER_MODE.USER;
            }
            return (int)USER_MODE.ADMIN;
        }
        #endregion Temp not programed yet        
    }
}
