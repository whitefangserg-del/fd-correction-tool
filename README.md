# FD Correction Tool

Windows WinForms application for reading receipts from fiscal drives (FN/KKT)
and generating + batch fiscalising **correction receipts**.

---

## Attribution

Core fiscal-printer logic (adapters, fiscal models, tag generation) is ported
from **[leveal/FD-Editor](https://github.com/leveal/FD-Editor)**.
Attribution: leveal/FD-Editor contributors.  
The original source is used under the terms of that project.

---

## Features

- **Mixed FFD support**: 1.05 / 1.1 / 1.2
- **All receipt types**: sale, return sale, expense, return expense
- **Correction types** (tag 1173): self-made or by-order
- **All overrides**: header (cashier, INN, SNO, email/phone, correction base)
  and per-item (name, price, quantity, VAT rate, product type, payment type)
- **Two reading channels**:
  - ATOL driver (`Atol.Drivers10.Fptr.dll`)
  - Shtrikh driver (`DrvFR.dll`)
  - Direct UART FN exchange
- **Batch processing** with Dry-Run mode
- **Persistent jobs**: SQLite database in `%APPDATA%\FdCorrectionTool\jobs.db`

---

## Requirements

| Component | Version |
|---|---|
| Windows | 10 / 11 (x86 or x64) |
| .NET Runtime | 8.0 (Windows Desktop) |
| ATOL driver *(optional)* | 10.10.x – copy `Atol.Drivers10.Fptr.dll` next to the exe |
| Shtrikh driver *(optional)* | any – register `DrvFR.dll` COM server |

---

## Build

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022 **or** the `dotnet` CLI

### From command line

```bash
git clone https://github.com/whitefangserg-del/fd-correction-tool.git
cd fd-correction-tool
dotnet build FdCorrectionTool/FdCorrectionTool.csproj -c Release
```

The output executable is placed at:

```
FdCorrectionTool/bin/Release/net8.0-windows/FdCorrectionTool.exe
```

### From Visual Studio

1. Open `FdCorrectionTool.sln`
2. Set `FdCorrectionTool` as the start-up project
3. Build → **Build Solution** (`Ctrl+Shift+B`)
4. Run with `F5`

---

## Optional: ATOL driver

1. Download the full ATOL driver archive from `fs.atol.ru`
2. Copy `10.10.x.0\wrappers\csharp\Atol.Drivers10.Fptr.dll` into the
   same directory as `FdCorrectionTool.exe`
3. Restart the application — ATOL channel will be enabled automatically

Without the DLL the application starts normally; the ATOL source type will be
greyed out / skipped.

---

## Usage

1. **Источник** tab — choose source type (ATOL / Штрих / UART), fill in
   connection settings, click **Подключить**.
2. **Чтение ФД** tab — enter the FD number range, click **Читать**. The grid
   shows all receipts read from the fiscal drive.
3. **Редактор коррекций** tab — enable/edit header and per-item overrides,
   then click **Создать задание**.
4. **Задания** tab — select a saved job, optionally run **Dry Run** to
   validate, then click **Запустить** for batch fiscalisation. Progress and
   per-document logs are shown in real time.

---

## Project structure

```
FdCorrectionTool/
├── FR/                     # Ported from FD-Editor (fiscal models & adapters)
│   ├── FiscalPrinter.cs    # Abstract base + all FFD constants
│   ├── FiscalCheque.cs     # Fiscal receipt model
│   ├── ConsumptionItem.cs  # Receipt item model
│   ├── FTag.cs             # Fiscal tag builder
│   ├── AtolAdapter.cs      # ATOL KKT driver adapter
│   ├── ShtrihAdapter.cs    # Shtrikh driver adapter
│   ├── TerminalFnExchange.cs  # Direct UART FN exchange
│   └── JsonChequeConstructor.cs
├── Models/                 # New domain models
│   ├── Override.cs         # Override<T>
│   ├── CorrectionJob.cs    # Batch job
│   ├── CorrectionJobItem.cs
│   ├── ReceiptOverrides.cs # Header + item overrides container
│   └── SourceSettings.cs   # Connection settings
├── Data/                   # SQLite persistence
│   ├── AppDatabase.cs
│   └── JobRepository.cs
├── Core/
│   ├── AppSettings.cs      # Static application settings
│   ├── LogHandle.cs        # File + console logger
│   └── CorrectionPipeline.cs  # Batch execution engine
└── Forms/                  # WinForms UI (4 screens)
    ├── MainForm.*
    ├── SourceForm.*
    ├── ReadReceiptsForm.*
    ├── CorrectionEditorForm.*
    └── JobsForm.*
```
