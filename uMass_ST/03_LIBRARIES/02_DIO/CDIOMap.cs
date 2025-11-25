using System;

using uMass_ST.Definitions;

using static uMass_ST.Utilities.Log;
using static uMass_ST.Definitions.RETURN_CODE;

namespace uMass_ST.Libraries
{
    public class CDIOMap
    {
        #region <Defines>

        #endregion </Defines>

        #region <Properties>
        public bool IsDeviceOpened { set; get; }
        public bool IsError { set; get; }
        public string ErrorDescription { set; get; }

        public double[] m_values = new double[8];
        #endregion </Properties>

        public CDIOMap()
        {
            IsDeviceOpened = false;
            ClsErr();
        }

        /// <summary>
        /// Input list to array
        /// </summary>
        private void InititializeIOList()
        {
            DioDefines.DefineIOsMap();
        }

        /// <summary>
        /// set error function
        /// </summary>
        /// <param name="sErrMsg">string error message</param>
        private void SetErr(string sErrMsg)
        {
            //set error message
            ErrorDescription = sErrMsg;
            IsError = true;
        }

        /// <summary>
        /// clear error 
        /// </summary>
        private void ClsErr()
        {
            //clear error message
            ErrorDescription = "";
            IsError = false;
        }

        /// <summary>
        /// Initialization function
        /// </summary>
        public bool OpenDevice()
        {
            var retVal = false;
            //clear open flag
            IsDeviceOpened = false;

            //set input list array
            InititializeIOList();

            //error clear
            ClsErr();

            try
            {
                //check opened
                if (CAXL.AxlIsOpened() == (int)AXT_BOOLEAN.FALSE)
                {
                    //open board
                    if (CAXL.AxlOpen(7) != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                    {
                        //set error message
                        SetErr("I/O Board Open error.");
                        return retVal;
                    }
                }

                uint nstate = 0;
                //get dio module state
                if (CAXD.AxdInfoIsDIOModule(ref nstate) != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                {
                    //set error message
                    // SetErr("I/O Module의 상태를 읽을 수 없습니다.");
                    SetErr("The status of the I/O Module can not be read.");
                    return retVal;
                }

                //check state
                if ((AXT_EXISTENCE)nstate != AXT_EXISTENCE.STATUS_EXIST)
                {
                    //set error message
                    //SetErr("I/O Module의 상태를 확인 할 수 없습니다.");
                    SetErr("I/O Module status can not be verified.");
                    return retVal;
                }

                var moduleCnt = 0;
                //Get module count
                if (CAXD.AxdInfoGetModuleCount(ref moduleCnt) != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                {
                    //set error message
                    //SetErr("I/O Module의 개수를 확인 할 수 없습니다.");
                    SetErr("Can not check the number of I / O modules");
                    return retVal;
                }

                //check module count
                if (moduleCnt <= 0)
                {
                    //set error message
                    //SetErr("I/O Module를 인식 할 수 없습니다. Module의 수를 확인하여 주십시오.");
                    SetErr("I/O Module is not recognized. Please check the number of modules.");
                    return retVal;
                }

                //Write analog data
                CAXA.AxaoSetRange(0, -10, 10);
                CAXA.AxaoWriteVoltage(0, 10);

                //set open flag
                IsDeviceOpened = true;
                retVal = true;
            }
            catch
            {
                SetErr("I/O OpenDevice Error.");
            }
            return retVal;
        }

        public void Close()
        {
            int outputCnt = DioDefines.GetOutputCnt();

            for (int i = 0; i < outputCnt; i++)
            {
                int index = i / (int)DIO_OUTPUT_B1_1.MAX;
                switch (index)
                {
                    case 0:
                        WriteOutBit((DIO_OUTPUT_B1_1)i, (uint)AXT_BOOLEAN.FALSE);
                        break;
                    case 1:
                        WriteOutBit((DIO_OUTPUT_B1_2)i, (uint)AXT_BOOLEAN.FALSE);
                        break;
                    case 2:
                        WriteOutBit((DIO_OUTPUT_B1_3)i, (uint)AXT_BOOLEAN.FALSE);
                        break;
                    case 3:
                        WriteOutBit((DIO_OUTPUT_B1_4)i, (uint)AXT_BOOLEAN.FALSE);
                        break;
                }
                
            }
        }

        public string[] GetPortNames(Type boardName)
        {
            string[] retVal = null;
            try
            {
                if (boardName == typeof(DIO_INPUT_B1_1))
                {
                    retVal = new string[(int)DIO_INPUT_B1_1.MAX];
                    for (int i = 0; i < (int)DIO_INPUT_B1_1.MAX; i++)
                        retVal[i] = DioDefines.GetPortName((DIO_INPUT_B1_1)i);
                }
                if (boardName == typeof(DIO_INPUT_B1_2))
                {
                    retVal = new string[(int)DIO_INPUT_B1_2.MAX];
                    for (int i = 0; i < (int)DIO_INPUT_B1_2.MAX; i++)
                        retVal[i] = DioDefines.GetPortName((DIO_INPUT_B1_2)i);
                }
                if (boardName == typeof(DIO_INPUT_B1_3))
                {
                    retVal = new string[(int)DIO_INPUT_B1_3.MAX];
                    for (int i = 0; i < (int)DIO_INPUT_B1_3.MAX; i++)
                        retVal[i] = DioDefines.GetPortName((DIO_INPUT_B1_3)i);
                }
                if (boardName == typeof(DIO_INPUT_B1_4))
                {
                    retVal = new string[(int)DIO_INPUT_B1_4.MAX];
                    for (int i = 0; i < (int)DIO_INPUT_B1_4.MAX; i++)
                        retVal[i] = DioDefines.GetPortName((DIO_INPUT_B1_4)i);
                }
                if (boardName == typeof(DIO_INPUT_B2_1))
                {
                    retVal = new string[(int)DIO_INPUT_B2_1.MAX];
                    for (int i = 0; i < (int)DIO_INPUT_B2_1.MAX; i++)
                        retVal[i] = DioDefines.GetPortName((DIO_INPUT_B2_1)i);
                }
                else if (boardName == typeof(DIO_OUTPUT_B1_1))
                {
                    retVal = new string[(int)DIO_OUTPUT_B1_1.MAX];
                    for (int i = 0; i < (int)DIO_OUTPUT_B1_1.MAX; i++)
                        retVal[i] = DioDefines.GetPortName((DIO_OUTPUT_B1_1)i);
                }
                else if (boardName == typeof(DIO_OUTPUT_B1_1))
                {
                    retVal = new string[(int)DIO_OUTPUT_B1_1.MAX];
                    for (int i = 0; i < (int)DIO_OUTPUT_B1_1.MAX; i++)
                        retVal[i] = DioDefines.GetPortName((DIO_OUTPUT_B1_1)i);
                }
                else if (boardName == typeof(DIO_OUTPUT_B1_2))
                {
                    retVal = new string[(int)DIO_OUTPUT_B1_2.MAX];
                    for (int i = 0; i < (int)DIO_OUTPUT_B1_2.MAX; i++)
                        retVal[i] = DioDefines.GetPortName((DIO_OUTPUT_B1_2)i);
                }
                else if (boardName == typeof(DIO_OUTPUT_B1_3))
                {
                    retVal = new string[(int)DIO_OUTPUT_B1_3.MAX];
                    for (int i = 0; i < (int)DIO_OUTPUT_B1_3.MAX; i++)
                        retVal[i] = DioDefines.GetPortName((DIO_OUTPUT_B1_3)i);
                }
                else if (boardName == typeof(DIO_OUTPUT_B1_4))
                {
                    retVal = new string[(int)DIO_OUTPUT_B1_4.MAX];
                    for (int i = 0; i < (int)DIO_OUTPUT_B1_4.MAX; i++)
                        retVal[i] = DioDefines.GetPortName((DIO_OUTPUT_B1_4)i);
                }
            }
            catch
            {
                SetErr("I/O GetPortNames Error.");
            }
            return retVal;
        }

        #region <Old Code>
        [Obsolete("This function is no longer in use", true)]
        /// <summary>
        /// Read input port bit
        /// </summary>
        /// <param name="nMID">integer module index</param>
        /// <param name="nOffset">integer bit offset</param>
        /// <param name="reval">unsigned int return value</param>
        private void ReadInBit(int nMID, int nOffset, ref uint reval)
        {
            //input port bit
            CAXD.AxdiReadInportBit(nMID, nOffset, ref reval);
        }

        [Obsolete("This function is no longer in use", true)]
        /// <summary>
        /// Read input port bit
        /// </summary>
        /// <param name="nOffset">integer bit offset</param>
        /// <returns></returns>
        private bool ReadInBit(int nOffset)
        {
            bool IsReval = false;
            uint nRefVal = 0;

            //read bit
            ReadInBit(DioDefines.MID_INPUT, nOffset, ref nRefVal);

            //check reference val
            IsReval = Convert.ToBoolean(nRefVal);

            return IsReval;
        }

        [Obsolete("This function is no longer in use", true)]
        /// <summary>
        /// Read output port bit
        /// </summary>
        /// <param name="nMID">integer module index</param>
        /// <param name="nOffset">integer bit offset</param>
        /// <param name="reval">unsigned int return value</param>
        private void ReadOutBit(int nMID, int nOffset, ref uint reval)
        {
            //Read outport bit
            CAXD.AxdoReadOutportBit(nMID, nOffset, ref reval);
        }

        [Obsolete("This function is no longer in use", true)]
        /// <summary>
        /// Read output bit
        /// </summary>
        /// <param name="nOffset"></param>
        /// <param name="reval"></param>
        private void ReadOutBit(int nOffset, ref uint reval)
        {
            //Read outport bit
            CAXD.AxdoReadOutportBit(DioDefines.MID_OUTPUT, nOffset, ref reval);
        }

        [Obsolete("This function is no longer in use", true)]
        /// <summary>
        /// Write output port bit
        /// </summary>
        /// <param name="nMID">integer module index</param>
        /// <param name="nOffset">integer bit offset</param>
        /// <param name="val">unsigned int return value</param>
        private void WriteOutBit(int nMID, int nOffset, uint val)
        {
            //Outport bit
            CAXD.AxdoWriteOutportBit(nMID, nOffset, val);
        }
        #endregion </Old Code>

        /// <summary>
        /// Read input port bit
        /// </summary>
        /// <param name="inputID">integer bit offset</param>
        /// <param name="isOnOff">unsigned int return value</param>
        public void ReadInBit(DIO_INPUT_B1_1 inputID, ref AXT_BOOLEAN isOnOff)
        {
            //int boardID = 0;
            int boardID = 2;
            //input port bit
            uint retVal = 0;

            CAXD.AxdiReadInportBit(boardID, (int)inputID, ref retVal);
            isOnOff = (AXT_BOOLEAN)retVal;
        }

        public void ReadInBit(DIO_INPUT_B1_2 inputID, ref AXT_BOOLEAN isOnOff)
        {
            //int boardID = 0;
            int boardID = 2;
            //input port bit
            uint retVal = 0;

            CAXD.AxdiReadInportBit(boardID, (int)inputID + 16, ref retVal);
            isOnOff = (AXT_BOOLEAN)retVal;
        }

        public void ReadInBit(DIO_INPUT_B1_3 inputID, ref AXT_BOOLEAN isOnOff)
        {
            //int boardID = 1;
            int boardID = 3;
            //input port bit
            uint retVal = 0;

            CAXD.AxdiReadInportBit(boardID, (int)inputID, ref retVal);
            isOnOff = (AXT_BOOLEAN)retVal;
        }

        public void ReadInBit(DIO_INPUT_B1_4 inputID, ref AXT_BOOLEAN isOnOff)
        {
            //int boardID = 1;
            int boardID = 3;
            //input port bit
            uint retVal = 0;

            CAXD.AxdiReadInportBit(boardID, (int)inputID + 16, ref retVal);
            isOnOff = (AXT_BOOLEAN)retVal;
        }

        public void ReadInBit(DIO_INPUT_B2_1 inputID, ref AXT_BOOLEAN isOnOff)
        {
            int boardID = 4;
            //input port bit
            uint retVal = 0;

            CAXD.AxdiReadInportBit(boardID, (int)inputID, ref retVal);
            isOnOff = (AXT_BOOLEAN)retVal;
        }

        public void ReadOutBit(DIO_OUTPUT_B1_1 outputID, ref AXT_BOOLEAN isOnOff)
        {
            //int boardID = 2;
            int boardID = 0;
            //Read outport bit
            uint retVal = 0;
            //outputID += 16;
            CAXD.AxdoReadOutportBit(boardID, (int)outputID, ref retVal);
            isOnOff = (AXT_BOOLEAN)retVal;
        }

        public void ReadOutBit(DIO_OUTPUT_B1_2 outputID, ref AXT_BOOLEAN isOnOff)
        {
            //int boardID = 2;
            int boardID = 0;
            //Read outport bit
            uint retVal = 0;
            outputID += 16;
            CAXD.AxdoReadOutportBit(boardID, (int)outputID, ref retVal);
            isOnOff = (AXT_BOOLEAN)retVal;
        }

        public void ReadOutBit(DIO_OUTPUT_B1_3 outputID, ref AXT_BOOLEAN isOnOff)
        {
            //int boardID = 3;
            int boardID = 1;
            //Read outport bit
            uint retVal = 0;
            //outputID += 16;
            CAXD.AxdoReadOutportBit(boardID, (int)outputID, ref retVal);
            isOnOff = (AXT_BOOLEAN)retVal;
        }

        public void ReadOutBit(DIO_OUTPUT_B1_4 outputID, ref AXT_BOOLEAN isOnOff)
        {
            //int boardID = 3;
            int boardID = 1;
            //Read outport bit
            uint retVal = 0;
            outputID += 16;
            CAXD.AxdoReadOutportBit(boardID, (int)outputID, ref retVal);
            isOnOff = (AXT_BOOLEAN)retVal;
        }

        /// <summary>
        /// Out port bit
        /// </summary>
        /// <param name="outputID">output bit offset</param>
        /// <param name="isOnOff">boolean on, off</param>
        public void WriteOutBit(DIO_OUTPUT_B1_1 outputID, AXT_BOOLEAN isOnOff)
        {
            //int boardID = 2;
            int boardID = 0;
            //Outport bit
            CAXD.AxdoWriteOutportBit(boardID, (int)outputID, (uint)isOnOff);
            //Outport bit
        }

        public void WriteOutBit(DIO_OUTPUT_B1_2 outputID, AXT_BOOLEAN isOnOff)
        {
            //int boardID = 2;
            int boardID = 0;
            //Outport bit
            CAXD.AxdoWriteOutportBit(boardID, (int)outputID + 16, (uint)isOnOff);
            //Outport bit
        }

        public RETURN_CODE WriteOutBit(DIO_OUTPUT_B1_3 outputID, AXT_BOOLEAN isOnOff)
        {
            try
            {
                //int boardID = 3;
                int boardID = 1;
                //Outport bit
                CAXD.AxdoWriteOutportBit(boardID, (int)outputID, (uint)isOnOff);
                //Outport bit
                return _TRUE;
            }
            catch
            {
                return _FALSE;
            }
        }

        public void WriteOutBit(DIO_OUTPUT_B1_4 outputID, AXT_BOOLEAN isOnOff)
        {
            //int boardID = 3;
            int boardID = 1;
            //Outport bit
            CAXD.AxdoWriteOutportBit(boardID, (int)outputID + 16, (uint)isOnOff);
            //Outport bit
        }

        public AXT_BOOLEAN BoolToAXT(bool inVal)
        {
            var retVal = AXT_BOOLEAN.FALSE;
            if (!inVal)
                return retVal;
            else // trueI/O OpenDevice Error.
                return AXT_BOOLEAN.TRUE;
        }

        /// <summary>
        /// Get voltage function
        /// </summary>
        /// <returns></returns>
        public void GetVoltage()
        {
            double dReval = -1;

            try
            {
                //read data
                //check device open
                if (IsDeviceOpened)
                {
                    for (int i = 0; i < m_values.Length; i++)
                    {
                        //Read analog data
                        CAXA.AxaiSwReadVoltage(i, ref dReval);
                        //Ampletude
                        m_values[i] = dReval * 10000;
                    }
                }
            }
            catch {}
        }
    }
    // End class ////////////////////////////////////////////////////////////////////////////////
}