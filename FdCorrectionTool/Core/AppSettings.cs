// Portions of this file are ported from leveal/FD-Editor
// (https://github.com/leveal/FD-Editor), used under the terms
// of that project. Attribution: leveal/FD-Editor contributors.
using System;
using System.Collections.Generic;

namespace FdCorrectionTool
{
    public enum CoPayMethods
    {
        CO_PAY_CASH = 0,
        CO_PAY_ECASH = 1,
        CO_PAY_PREPAID = 2,
        CO_PAY_CREDIT = 3,
        CO_PAY_PROVISION = 4,
        CO_PAY_OFF = 5
    }

    public static class AppSettings
    {
        // JSON / Headers
        private static List<string> _jsonHeaders = new List<string>();
        public static List<string> JsonHeaders { get => _jsonHeaders; }
        public static bool jsonAvailable = true;
        public static bool JsonAvailable { get => jsonAvailable; set => jsonAvailable = value; }

        // ATOL
        public static bool AtolAbility = true;
        private static int _atolFontForPrinting = 1;
        public static int AtolFontForPrinting
        {
            get => _atolFontForPrinting;
            set => _atolFontForPrinting = value;
        }
        private static bool _atolFillItemsPaymentTypeDefault4 = true;
        public static bool AtolFillItemsPaymentTypeDefault
        {
            get => _atolFillItemsPaymentTypeDefault4;
            set => _atolFillItemsPaymentTypeDefault4 = value;
        }
        private static bool _atolUseCorrectionDescriber = false;
        public static bool AtolUseCorrectionDescriber
        {
            get => _atolUseCorrectionDescriber;
            set => _atolUseCorrectionDescriber = value;
        }
        private static bool _atolUsePropertyData = true;
        public static bool AtolUsePropertyData
        {
            get => _atolUsePropertyData;
            set => _atolUsePropertyData = value;
        }
        private static bool _autoUnit120SetZero = true;
        public static bool AutoUnit120SetZero
        {
            get => _autoUnit120SetZero;
            set => _autoUnit120SetZero = value;
        }

        // Shtrih
        private static int _shtrihFontForPrinting = 1;
        public static int ShtrihFontForPrinting
        {
            get => _shtrihFontForPrinting;
            set => _shtrihFontForPrinting = value;
        }
        private static bool _shtrihPrintPropertyData = false;
        public static bool ShtrihPrintPropertyData { get => _shtrihPrintPropertyData; set => _shtrihPrintPropertyData = value; }
        private static int _shtrihRegisterItemMethod = 0;
        public static int ShtrihRegisterItemMethod { get => _shtrihRegisterItemMethod; set => _shtrihRegisterItemMethod = value; }
        private static bool _shtrihIgnoreOldDriver = false;
        public static bool ShtrihIgnoreOldDriver { get => _shtrihIgnoreOldDriver; set => _shtrihIgnoreOldDriver = value; }
        private static int _shtrihCloseCheckMethod = 0;
        public static int ShtrihCloseCheckMethod { get => _shtrihCloseCheckMethod; set => _shtrihCloseCheckMethod = value; }

        // Terminal FN
        private static int _terminalPreferPort = 0;
        public static int TerminalPreferPort
        {
            get => _terminalPreferPort;
            set => _terminalPreferPort = value;
        }
        private static int _terminalFnTag1115Filling = 1;
        public static int TFNFillTagNdsAmountsMethod
        {
            get => _terminalFnTag1115Filling;
            set => _terminalFnTag1115Filling = value;
        }
        private static bool _tfnSkipItemsInCorrectionFfd2 = true;
        public static bool TFN_SkipItemsInCoorectionFfd2
        {
            get => _tfnSkipItemsInCorrectionFfd2;
            set => _tfnSkipItemsInCorrectionFfd2 = value;
        }
        private static int _terminalFnLogLevel = 0;
        private static int _terminalFnLogFormat = 1;
        public static int TerminalFnLogLevel
        {
            get => _terminalFnLogLevel;
            set => _terminalFnLogLevel = value;
        }
        public static int TerminalFnLogFormat
        {
            get => _terminalFnLogFormat;
            set => _terminalFnLogFormat = value;
        }

        private static DateTime _minAvailableFdTime = new DateTime(2024, 01, 01);
        public static DateTime MinAvailableFdTimeFn { get => _minAvailableFdTime; }

        // Correction order
        private static int _correctionOrderExistance = 1;
        public static int CorrectionOrderExistance
        {
            get => _correctionOrderExistance;
            set => _correctionOrderExistance = value;
        }

        // Buyer doc data
        private static bool _alwaysSendBuyerDocData = false;
        public static bool AlwaysSendBuyerDocData
        {
            get => _alwaysSendBuyerDocData;
            set => _alwaysSendBuyerDocData = value;
        }

        // Extended info
        private static int _extendedInfoTopOffset = 0;
        private static int _extendedInfoBottomOffset = 0;
        public static int ExtendedInfoTopOffset { get => _extendedInfoTopOffset; set => _extendedInfoTopOffset = value; }
        public static int ExtendedInfoBottomOffset { get => _extendedInfoBottomOffset; set => _extendedInfoBottomOffset = value; }
        private static bool _extendedInfoCleanAfterPrint = true;
        public static bool ExtendedInfoCleanAfterPrint { get => _extendedInfoCleanAfterPrint; set => _extendedInfoCleanAfterPrint = value; }
        private static bool _printExtendedTextInfo = true;
        public static bool PrintExtendedTextInfo { get => _printExtendedTextInfo; set => _printExtendedTextInfo = value; }

        // Fiscal sign as property data
        private static bool _appendFiscalSignAsPropertyData = false;
        public static bool AppendFiscalSignAsPropertyData
        {
            get => _appendFiscalSignAsPropertyData;
            set => _appendFiscalSignAsPropertyData = value;
        }
        private static bool _overridePropertyData = false;
        public static bool OverridePropertyData
        {
            get => _overridePropertyData;
            set => _overridePropertyData = value;
        }

        // Correction document date override
        private static bool _overrideCorrectionDocumentDate = false;
        public static bool OverrideCorrectionDocumentDate
        {
            get => _overrideCorrectionDocumentDate;
            set => _overrideCorrectionDocumentDate = value;
        }

        // Correction order number
        private static string _correctionOrderNumberDefault = "";
        public static string CorrectionOrderNumberDefault
        {
            get => _correctionOrderNumberDefault;
            set => _correctionOrderNumberDefault = value;
        }
        private static bool _overrideCorrectionOrderNumber = false;
        public static bool OverrideCorrectionOrderNumber
        {
            get => _overrideCorrectionOrderNumber;
            set => _overrideCorrectionOrderNumber = value;
        }

        // Cashier defaults
        private static string _cashierDefault = "";
        public static string CashierDefault { get => _cashierDefault; set => _cashierDefault = value; }
        private static string _cashierInnDefault = "";
        public static string CashierInnDefault { get => _cashierInnDefault; set => _cashierInnDefault = value; }

        // Custom SNO
        private static bool _usingCustomSno = true;
        public static bool UsingCustomSno
        {
            get => _usingCustomSno;
            set => _usingCustomSno = value;
        }

        // Retail address/place override
        private static bool _overideRetailAddress = false;
        public static bool OverrideRetailAddress
        {
            get => _overideRetailAddress;
            set => _overideRetailAddress = value;
        }
        private static string _retailAddress = "";
        public static string RetailAddress { get => _retailAddress; set => _retailAddress = value; }

        private static bool _overideRetailPlace = false;
        public static bool OverrideRetailPlace
        {
            get => _overideRetailPlace;
            set => _overideRetailPlace = value;
        }
        private static string _retailPlace = "";
        public static string RetailPlace { get => _retailPlace; set => _retailPlace = value; }

        // Item defaults
        private static int _itemProductType = 1;
        public static int ItemProductType
        {
            get => _itemProductType;
            set => _itemProductType = value;
        }
        private static int _itemPaymentType = 4;
        public static int ItemPaymentType
        {
            get => _itemPaymentType;
            set => _itemPaymentType = value;
        }
        private static int _itemTaxRate = 6;
        public static int ItemTaxRate
        {
            get => _itemTaxRate;
            set => _itemTaxRate = value;
        }
        private static string _itemName = null;
        public static string ItemName
        {
            get => _itemName;
            set => _itemName = value;
        }
        private static double _itemPrice = -1;
        public static double ItemPrice
        {
            get => _itemPrice;
            set => _itemPrice = value;
        }
        private static double _itemQuantity = -1;
        public static double ItemQuantity
        {
            get => _itemQuantity;
            set => _itemQuantity = value;
        }

        // CoPay
        public static CoPayMethods CoPayInterfaceDoc = CoPayMethods.CO_PAY_CASH;

        // Connection params
        private static string _comPort = "COM1";
        public static string ComPort { get => _comPort; set => _comPort = value; }
        private static string _ipAddress = "192.168.1.100";
        public static string IpAddress { get => _ipAddress; set => _ipAddress = value; }
        private static int _ipPort = 7779;
        public static int IpPort { get => _ipPort; set => _ipPort = value; }
        private static int _devicePassword = 30;
        public static int DevicePassword { get => _devicePassword; set => _devicePassword = value; }
        private static int _userPassword = 1;
        public static int UserPassword { get => _userPassword; set => _userPassword = value; }
        private static int _sysAdminPassword = 30;
        public static int SysAdminPassword { get => _sysAdminPassword; set => _sysAdminPassword = value; }

        // Extended text info (for FiscalPrinter.ExtendedTextInfo)
        public static List<string> ExtendedTextInfo(FiscalPrinter.FnReadedDocument fd)
        {
            return new List<string>();
        }

        public static void LoadSettings() { }
        public static void SaveSettings() { }
    }
}
