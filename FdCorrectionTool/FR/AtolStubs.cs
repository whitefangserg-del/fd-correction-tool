// Stub implementations for Atol.Drivers10.Fptr — replaces the proprietary ATOL driver DLL
// so the project compiles without the actual driver binaries installed.
using System;

namespace Atol.Drivers10.Fptr
{
    public interface IFptr
    {
        string version();
        void destroy();
        int open();
        void close();
        bool isOpened();
        int setParam(int paramId, string value);
        int setParam(int paramId, int value);
        int setParam(int paramId, uint value);
        int setParam(int paramId, double value);
        int setParam(int paramId, bool value);
        int setParam(int paramId, byte[] value);
        int setParam(int paramId, DateTime value);
        int queryData();
        int fnQueryData();
        uint getParamInt(int paramId);
        string getParamString(int paramId);
        double getParamDouble(int paramId);
        bool getParamBool(int paramId);
        DateTime getParamDateTime(int paramId);
        byte[] getParamByteArray(int paramId);
        string errorDescription();
        int openShift();
        int closeShift();
        int openReceipt();
        int closeReceipt();
        int cancelReceipt();
        int registration();
        int receiptTax();
        int receiptTotal();
        int payment();
        int cashIncome();
        int cashOutcome();
        int report();
        int operatorLogin();
        int printText();
        int continuePrint();
        int writeDateTime();
        int showProperties(int paramId, IntPtr handle);
        string getSingleSetting(int settingId);
        int setSingleSetting(int settingId, string value);
        int beginReadRecords();
        int readNextRecord();
    }

    public class Fptr : IFptr
    {
        public string version() => "stub";
        public void destroy() { }
        public int open() => Constants.LIBFPTR_OK;
        public void close() { }
        public bool isOpened() => false;
        public int setParam(int p, string v) => 0;
        public int setParam(int p, int v) => 0;
        public int setParam(int p, uint v) => 0;
        public int setParam(int p, double v) => 0;
        public int setParam(int p, bool v) => 0;
        public int setParam(int p, byte[] v) => 0;
        public int setParam(int p, DateTime v) => 0;
        public int queryData() => 0;
        public int fnQueryData() => 0;
        public uint getParamInt(int p) => 0;
        public string getParamString(int p) => "";
        public double getParamDouble(int p) => 0;
        public bool getParamBool(int p) => false;
        public DateTime getParamDateTime(int p) => DateTime.MinValue;
        public byte[] getParamByteArray(int p) => Array.Empty<byte>();
        public string errorDescription() => "stub";
        public int openShift() => 0;
        public int closeShift() => 0;
        public int openReceipt() => 0;
        public int closeReceipt() => 0;
        public int cancelReceipt() => 0;
        public int registration() => 0;
        public int receiptTax() => 0;
        public int receiptTotal() => 0;
        public int payment() => 0;
        public int cashIncome() => 0;
        public int cashOutcome() => 0;
        public int report() => 0;
        public int operatorLogin() => 0;
        public int printText() => 0;
        public int continuePrint() => 0;
        public int writeDateTime() => 0;
        public int showProperties(int p, IntPtr h) => 0;
        public string getSingleSetting(int s) => "";
        public int setSingleSetting(int s, string v) => 0;
        public int beginReadRecords() => 0;
        public int readNextRecord() => Constants.LIBFPTR_OK + 1; // stub: returns non-OK to stop loops
    }

    public static class Constants
    {
        public const int LIBFPTR_OK = 0;

        // Data types
        public const int LIBFPTR_DT_STATUS            = 1;
        public const int LIBFPTR_DT_DATE_TIME         = 2;
        public const int LIBFPTR_DT_SERIAL_NUMBER     = 3;
        public const int LIBFPTR_DT_UNIT_VERSION      = 4;

        // FN data types
        public const int LIBFPTR_FNDT_REG_INFO           = 1;
        public const int LIBFPTR_FNDT_LAST_DOCUMENT      = 2;
        public const int LIBFPTR_FNDT_OFD_EXCHANGE_STATUS= 3;
        public const int LIBFPTR_FNDT_DOCUMENT_BY_NUMBER = 4;
        public const int LIBFPTR_FNDT_FN_INFO            = 5;

        // Shift states
        public const uint LIBFPTR_SS_CLOSED  = 0;
        public const uint LIBFPTR_SS_OPENED  = 1;
        public const uint LIBFPTR_SS_EXPIRED = 2;

        // FFD versions
        public const uint LIBFPTR_FFD_1_0_5 = 105;
        public const uint LIBFPTR_FFD_1_1   = 110;
        public const uint LIBFPTR_FFD_1_2   = 120;

        // Params
        public const int LIBFPTR_PARAM_DATA_TYPE            = 1;
        public const int LIBFPTR_PARAM_MODE                 = 2;
        public const int LIBFPTR_PARAM_SHIFT_STATE          = 3;
        public const int LIBFPTR_PARAM_DATE_TIME            = 4;
        public const int LIBFPTR_PARAM_MODEL_NAME           = 5;
        public const int LIBFPTR_PARAM_SERIAL_NUMBER        = 6;
        public const int LIBFPTR_PARAM_UNIT_TYPE            = 7;
        public const int LIBFPTR_PARAM_UNIT_VERSION         = 8;
        public const int LIBFPTR_PARAM_FN_DATA_TYPE         = 9;
        public const int LIBFPTR_PARAM_DOCUMENT_NUMBER      = 10;
        public const int LIBFPTR_PARAM_DOCUMENTS_COUNT      = 11;
        public const int LIBFPTR_PARAM_RECEIPT_TYPE         = 12;
        public const int LIBFPTR_PARAM_PAYMENT_TYPE         = 13;
        public const int LIBFPTR_PARAM_PAYMENT_SUM          = 14;
        public const int LIBFPTR_PARAM_PRICE                = 15;
        public const int LIBFPTR_PARAM_QUANTITY             = 16;
        public const int LIBFPTR_PARAM_POSITION_SUM         = 17;
        public const int LIBFPTR_PARAM_TAX_TYPE             = 18;
        public const int LIBFPTR_PARAM_TAX_SUM              = 19;
        public const int LIBFPTR_PARAM_SUM                  = 20;
        public const int LIBFPTR_PARAM_TEXT                 = 21;
        public const int LIBFPTR_PARAM_ALIGNMENT            = 22;
        public const int LIBFPTR_PARAM_FONT                 = 23;
        public const int LIBFPTR_PARAM_FONT_DOUBLE_HEIGHT   = 24;
        public const int LIBFPTR_PARAM_FONT_DOUBLE_WIDTH    = 25;
        public const int LIBFPTR_PARAM_COMMODITY_NAME       = 26;
        public const int LIBFPTR_PARAM_TAG_NUMBER           = 27;
        public const int LIBFPTR_PARAM_TAG_VALUE            = 28;
        public const int LIBFPTR_PARAM_TAG_TYPE             = 29;
        public const int LIBFPTR_PARAM_TAG_NAME             = 30;
        public const int LIBFPTR_PARAM_REPORT_TYPE          = 31;
        public const int LIBFPTR_PARAM_FN_DOCUMENT_TYPE     = 32;
        public const int LIBFPTR_PARAM_FISCAL_SIGN          = 33;
        public const int LIBFPTR_PARAM_DOCUMENT_ELECTRONICALLY  = 34;
        public const int LIBFPTR_PARAM_RECEIPT_ELECTRONICALLY   = 35;
        public const int LIBFPTR_PARAM_REPORT_ELECTRONICALLY    = 36;
        public const int LIBFPTR_PARAM_RECORDS_TYPE         = 37;
        public const int LIBFPTR_PARAM_RECORDS_ID           = 38;

        // Receipt types
        public const int LIBFPTR_RT_SELL            = 0;
        public const int LIBFPTR_RT_SELL_RETURN     = 1;
        public const int LIBFPTR_RT_BUY             = 2;
        public const int LIBFPTR_RT_BUY_RETURN      = 3;
        public const int LIBFPTR_RT_SELL_CORRECTION = 4;
        public const int LIBFPTR_RT_BUY_CORRECTION  = 5;
        public const int LIBFPTR_RT_SELL_RETURN_CORRECTION = 6;
        public const int LIBFPTR_RT_BUY_RETURN_CORRECTION  = 7;
        public const int LIBFPTR_RT_CLOSE_SHIFT     = 8;
        public const int LIBFPTR_RT_FN_DOCUMENT_TLVS    = 100;
        public const int LIBFPTR_RT_PARSE_COMPLEX_ATTR  = 101;

        // Payment types
        public const int LIBFPTR_PT_CASH    = 0;
        public const int LIBFPTR_PT_ELECTRONICALLY = 1;
        public const int LIBFPTR_PT_PREPAID = 2;
        public const int LIBFPTR_PT_CREDIT  = 3;
        public const int LIBFPTR_PT_OTHER   = 4;

        // Tax types
        public const int LIBFPTR_TAX_VAT0   = 0;
        public const int LIBFPTR_TAX_VAT10  = 1;
        public const int LIBFPTR_TAX_VAT20  = 2;
        public const int LIBFPTR_TAX_NO     = 3;
        public const int LIBFPTR_TAX_VAT110 = 4;
        public const int LIBFPTR_TAX_VAT120 = 5;
        public const int LIBFPTR_TAX_VAT5   = 6;
        public const int LIBFPTR_TAX_VAT7   = 7;
        public const int LIBFPTR_TAX_VAT105 = 8;
        public const int LIBFPTR_TAX_VAT107 = 9;
        public const int LIBFPTR_TAX_VAT22  = 10;
        public const int LIBFPTR_TAX_VAT122 = 11;

        // Taxation types bitmask
        public const uint LIBFPTR_TT_OSN                = 1;
        public const uint LIBFPTR_TT_USN_INCOME         = 2;
        public const uint LIBFPTR_TT_USN_INCOME_OUTCOME = 4;
        public const uint LIBFPTR_TT_ESN                = 8;
        public const uint LIBFPTR_TT_ENVD               = 16;
        public const uint LIBFPTR_TT_PATENT             = 32;

        // Tag types
        public const int LIBFPTR_TAG_TYPE_BYTE     = 0;
        public const int LIBFPTR_TAG_TYPE_UINT_16  = 1;
        public const int LIBFPTR_TAG_TYPE_UINT_32  = 2;
        public const int LIBFPTR_TAG_TYPE_VLN      = 3;
        public const int LIBFPTR_TAG_TYPE_FVLN     = 4;
        public const int LIBFPTR_TAG_TYPE_STRING   = 5;
        public const int LIBFPTR_TAG_TYPE_ARRAY    = 6;
        public const int LIBFPTR_TAG_TYPE_STLV     = 7;
        public const int LIBFPTR_TAG_TYPE_UNIX_TIME= 8;
        public const int LIBFPTR_TAG_TYPE_BITS     = 9;

        // Report types
        public const int LIBFPTR_RT_Z = 0;
        public const int LIBFPTR_RT_X = 1;

        // FN document types
        public const int LIBFPTR_FN_DOC_RECEIPT          = 3;
        public const int LIBFPTR_FN_DOC_CORRECTION        = 31;
        public const int LIBFPTR_FN_DOC_BSO               = 4;
        public const int LIBFPTR_FN_DOC_BSO_CORRECTION    = 41;

        // Alignment
        public const int LIBFPTR_ALIGNMENT_LEFT   = 0;
        public const int LIBFPTR_ALIGNMENT_CENTER = 1;
        public const int LIBFPTR_ALIGNMENT_RIGHT  = 2;

        // Unit types
        public const int LIBFPTR_UT_CONFIGURATION = 0;

        // GUI
        public const int LIBFPTR_GUI_PARENT_NATIVE = 0;

        // Port settings
        public const int LIBFPTR_PORT_USB   = 0;
        public const int LIBFPTR_PORT_COM   = 1;
        public const int LIBFPTR_PORT_TCPIP = 2;

        // Settings
        public const int LIBFPTR_SETTING_PORT       = 1;
        public const int LIBFPTR_SETTING_COM_FILE   = 2;
        public const int LIBFPTR_SETTING_BAUDRATE   = 3;
        public const int LIBFPTR_SETTING_IPADDRESS  = 4;
        public const int LIBFPTR_SETTING_IPPORT     = 5;
    }
}
