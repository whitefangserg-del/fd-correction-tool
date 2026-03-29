// Stub implementation for DrvFRLib — replaces the proprietary Shtrih-M driver DLL
// so the project compiles without the actual driver binaries installed.
using System;

namespace DrvFRLib
{
    public class DrvFR
    {
        // Version
        public string DriverVersion { get; set; } = "stub";

        // Connection params
        public int ComNumber { get; set; }
        public int BaudRate { get; set; }
        public string IPAddress { get; set; } = "";
        public int TCPPort { get; set; }
        public int ConnectionType { get; set; }
        public int Password { get; set; }

        // Result / error
        public int ResultCode { get; set; }
        public string ResultCodeDescription { get; set; } = "";
        public string ErrorDescription { get; set; } = "";

        // ECR state
        public int ECRMode { get; set; }
        public DateTime ECRDate { get; set; }
        public DateTime ECRTime { get; set; }
        public string ECRSoftVersion { get; set; } = "";
        public DateTime ECRSoftDate { get; set; }
        public bool IsFM { get; set; }
        public bool IsFM24HoursOver { get; set; }
        public string UDescription { get; set; } = "";
        public string SerialNumber { get; set; } = "";

        // FN
        public int FNSessionState { get; set; }
        public int DocumentNumber { get; set; }
        public int DocumentType { get; set; }
        public string FiscalSignAsString { get; set; } = "";
        public int FNFindDocument() => 0;
        public string TLVData { get; set; } = "";
        public int FNGetDocumentAsString() => 0;
        public string FNGetDocumentAsStringResult { get; set; } = "";
        public int DataLength { get; set; }

        // Table access
        public int TableNumber { get; set; }
        public int RowNumber { get; set; }
        public int FieldNumber { get; set; }
        public int ValueOfFieldInteger { get; set; }
        public string ValueOfFieldString { get; set; } = "";

        // Check/receipt params
        public int CheckType { get; set; }
        public int Department { get; set; }
        public decimal Price { get; set; }
        public double Quantity { get; set; }
        public int Tax { get; set; }
        public int TaxType { get; set; }
        public double TaxValue { get; set; }
        public string StringForPrinting { get; set; } = "";
        public int StringQuantity { get; set; }
        public double Summ { get; set; }
        public double DiscountOnCheck { get; set; }
        public double RoundingSumm { get; set; }
        public int CorrectionType { get; set; }
        public int CalculationSign { get; set; }
        public int PaymentTypeSign { get; set; }
        public int PaymentItemSign { get; set; }
        public bool UseReceiptRibbon { get; set; }
        public int FontType { get; set; }

        // Tags
        public int TagID { get; set; }
        public int TagNumber { get; set; }
        public int TagType { get; set; }
        public string TagValueStr { get; set; } = "";
        public int TagValueInt { get; set; }
        public byte[] TagValueBin { get; set; } = Array.Empty<byte>();
        public DateTime TagValueDateTime { get; set; }
        public bool ShowTagNumber { get; set; }

        // Item attributes
        public int MeasureUnit { get; set; }
        public int MarkingType { get; set; }
        public string MarkingTypeStr { get; set; } = "";

        // Additional numeric properties used by old driver protocol
        public decimal Summ1 { get; set; }
        public decimal Summ2 { get; set; }
        public decimal Summ3 { get; set; }
        public decimal Summ4 { get; set; }
        public decimal Summ5 { get; set; }
        public decimal Summ6 { get; set; }
        public decimal Summ7 { get; set; }
        public decimal Summ8 { get; set; }
        public decimal Summ9 { get; set; }
        public decimal Summ10 { get; set; }
        public decimal Summ11 { get; set; }
        public decimal Summ12 { get; set; }
        public decimal Summ13 { get; set; }
        public decimal Summ14 { get; set; }
        public decimal Summ15 { get; set; }
        public decimal Summ16 { get; set; }
        public decimal Summ17 { get; set; }
        public decimal Summ18 { get; set; }
        public bool Summ1Enabled { get; set; }
        public int Tax1 { get; set; }
        public int Tax2 { get; set; }
        public int Tax3 { get; set; }
        public int Tax4 { get; set; }
        public decimal TaxValue1 { get; set; }
        public decimal TaxValue2 { get; set; }
        public decimal TaxValue3 { get; set; }
        public decimal TaxValue4 { get; set; }
        public decimal TaxValue5 { get; set; }
        public decimal TaxValue6 { get; set; }
        public decimal TaxValue7 { get; set; }
        public decimal TaxValue8 { get; set; }
        public decimal TaxValue9 { get; set; }
        public decimal TaxValue10 { get; set; }
        public decimal TaxValue11 { get; set; }
        public decimal TaxValue12 { get; set; }

        public int WaitForPrinting() => 0;
        public int FNBuildCorrectionReceipt2() => 0;
        public int FNBuildCorrectionReceipt3() => 0;
        public int FNBuildCorrectionReceipt4() => 0;
        public int FNCloseCheckEx3() => 0;
        public int FNCloseCheckEx4() => 0;
        public string BarCode { get; set; } = "";

        // Date/time
        public DateTime Date { get; set; }
        public DateTime Time { get; set; }

        // Methods
        public int GetECRStatus() => 0;
        public int CheckConnection() => 0;
        public int Disconnect() => 0;
        public int GetDeviceMetrics() => 0;
        public int ReadSerialNumber() => 0;
        public int FNGetStatus() => 0;
        public int ReadTable() => 0;
        public int WriteTable() => 0;
        public int OpenCheck() => 0;
        public int Sale() => 0;
        public int ReturnSale() => 0;
        public int Buy() => 0;
        public int ReturnBuy() => 0;
        public int CheckSubTotal() => 0;
        public int CloseCheck() => 0;
        public int CashIncome() => 0;
        public int CashOutcome() => 0;
        public int ContinuePrint() => 0;
        public int FeedDocument() => 0;
        public int PrintStringWithFont() => 0;
        public int BeginDocument() => 0;
        public int EndDocument() => 0;
        public int FNOpenSession() => 0;
        public int FNBeginOpenSession() => 0;
        public int FNCloseSession() => 0;
        public int FNBeginCloseSession() => 0;
        public int FNOpenCheckCorrection() => 0;
        public int FNBeginCorrectionReceipt() => 0;
        public int FNBuildCorrectionReceipt() => 0;
        public int FNCancelDocument() => 0;
        public int FNCloseCheckEx() => 0;
        public int FNOperation() => 0;
        public int FNSendTag() => 0;
        public int FNSendTagOperation() => 0;
        public int FNAddTag() => 0;
        public int FNBeginSTLVTag() => 0;
        public int FNSendSTLVTag() => 0;
        public int FNSendSTLVTagOperation() => 0;
        public int FNSendItemCodeData() => 0;
        public int FNReadFiscalDocumentTLV() => 0;
        public int FNRequestFiscalDocumentTLV() => 0;
        public int RequestDocumentType { get; set; }
        public int ShowProperties() => 0;
        public int SetDate() => 0;
        public int SetTime() => 0;
        public int ConfirmDate() => 0;
        public int SysAdminCancelCheck() => 0;
    }
}
