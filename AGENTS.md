# AGENTS.md

This file provides guidance to Codex (claude.ai/code) when working with code in this repository.

## Overview

QuanLySanBong (football-pitch management) is a .NET 10 Windows Forms desktop app used for booking pitches, ordering services, invoicing and reports. It runs against an **Azure SQL Database** that the whole team shares. Code, identifiers, comments and UI text are all in Vietnamese. New code should be in Vietnamese too and follow the existing naming (`LayDanhSach...`, `ThemSan`, `MaSan`, `TenKH`, ...).

## Commands

```bash
dotnet build QuanLySanBong.slnx                                   # build everything
dotnet run --project QuanLySanBong.GUI/QuanLySanBong.GUI.csproj   # run the app (Windows only)
```

- There are no test projects and no linter.
- The `.slnx` solution format needs a recent SDK or VS.
- Edit `*.Designer.cs` files in the VS designer only.
- Most layout and styling is applied at runtime in each screen's code-behind (see GUI below), not in the Designer.

## Architecture

The layers are **GUI → BUS → DAL → DTO**. GUI references only BUS and never sends SQL directly.

- **DTO.** Plain data classes. `HangSoVaPhien.cs` holds two things:
  - `HangSo`: every status string stored in the DB (`Trống`, `Đang sử dụng`, `Bảo trì`, `Đã đặt`, `Đã hủy`, `Hoàn thành`, `Chưa thanh toán`, `Đã thanh toán`, roles `Admin` and `NhanVien`). Always pass these as SQL parameters and never inline the literals.
  - `PhienDangNhap`: the logged-in user (`MaTK`, `HoTen`, `VaiTro`, `LaAdmin`), set by `TaiKhoanBUS.DangNhap`.
- **DAL.**
  - `DataProvider.Instance` exposes `ExecuteQuery`, `ExecuteNonQuery` and `ExecuteScalar`. Every call opens and closes its own pooled connection, with a retry provider for Azure serverless auto-pause (error 40613) and a 30 s command timeout.
  - All SQL is inline and parameterized.
  - Operations that touch several tables are written as **a single T-SQL batch** using `SET XACT_ABORT ON; BEGIN TRANSACTION ... COMMIT` (see `DatSanDAL.ThemPhieu`, `DichVuDAL.ThemMon/GiamMon`, `HoaDonDAL.ThanhToan`, `SanBongDAL.ThemSanKemKhungGio/XoaKhungGio`).
  - Early-exit branches use `COMMIT`, not `ROLLBACK`, because nothing has been written yet. A mid-batch `ROLLBACK` breaks callers that wrap the batch in an outer transaction.
- **BUS.** Validation and business rules. Errors reach the GUI in one of two ways:
  - a `bool X(..., out string loi)` return, or
  - `ArgumentException` (invalid input) / `InvalidOperationException` (state conflict). The GUI shows these as warnings.
- **GUI.**
  - `Program` → `FormDangNhap` → `Form_Main`, which shows a sidebar and swaps UserControls into `pnlContent`. Each UserControl is created lazily the first time its button is clicked, then cached.
  - Screens reload their data on `ParentChanged` when shown again.
  - Shared helpers live in `GiaoDien.cs`:
    - `GiaoDien.ApDung(this)` themes a whole screen (colors, buttons by name, grids).
    - `GiaoDien.TaoThe/DatGiaTriThe` draw stat cards.
    - `GiaoDien.TaiAsync(control, () => bus.X())` runs DB work off the UI thread and shows a "Đang tải..." overlay.
    - `ThongBao.*` provides standard message boxes and turns `SqlException` into a friendly message.
  - `InHoaDon` handles invoice print preview and the payment summary text.

## Business rules worth knowing

- **Time zone:** Azure SQL runs in **UTC**. Never use `GETDATE()` in SQL. Pass `DateTime.Now` from C# as `@Now` instead. Old invoices (MaHD ≤ 12) have `GioVao` values in UTC.
- **Booking (`PHIEUDATSAN`):**
  - The booking map only shows slots a pitch actually has in `SanBong_KhungGio`.
  - Duplicate bookings are blocked with `UPDLOCK, HOLDLOCK` inside the insert transaction. The DB has no unique constraint for this.
  - Slots never overlap, so bookings are matched on `GioBatDau` alone.
- **Services:**
  - Viewing a pitch never creates an invoice.
  - The first item ordered opens a `HoaDon` (and pulls `MaKH` from the booking that is in progress, if any) and sets the pitch to `Đang sử dụng`.
  - Stock is decremented atomically with `WHERE SoLuongTon > 0`.
- **Payment:** `HoaDonBUS.TinhTien` computes the total without saving, then `ThanhToan(hd)` saves it.
  - **Pitch fee:**
    - If a booking matches (same pitch, same date, `Đã đặt`, start time within ±2 h of `GioVao`), the fee is the booking's `DonGia` and the deposit (`TienCoc`) is subtracted.
    - Otherwise (walk-in), the fee is hours × `LoaiSan.DonGiaGio`.
  - Walk-in invoices open longer than 12 h trigger a warning.
  - On payment the pitch goes back to `Trống` and the booking becomes `Hoàn thành`.
- **Pitch management (`FormThemSan`):**
  - Admin only.
  - Slot deletion uses `SanBong_KhungGio.MaID`, not `MaKhungGio`.
  - Removing the last slot deletes the pitch only if it has no bookings or invoices.

## Database

- The connection string is hardcoded in `QuanLySanBong.DAL/DataProvider.cs`.
- The `QuanLySanBong.DataBase/*.sql` scripts are **empty**, so the live DB is the only source of the schema. Tables:
  - `TaiKhoan` (plain-text passwords)
  - `KhachHang`
  - `LoaiSan`
  - `SanBong`
  - `KhungGio`
  - `SanBong_KhungGio` (unique on `MaSan, MaKhungGio`)
  - `PHIEUDATSAN`
  - `HoaDon` (no link to `PHIEUDATSAN`)
  - `ChiTietDichVu` (PK `MaHD, MaDV`)
  - `DichVu`
  - `DatSan` (legacy, unused by code; do not touch)
- All foreign keys are `NO ACTION`.
- `QuanLyDanBong.Database/` (a C++ stub) and `QuanLySanBong.DataBase/*.csproj` are not part of the solution.
