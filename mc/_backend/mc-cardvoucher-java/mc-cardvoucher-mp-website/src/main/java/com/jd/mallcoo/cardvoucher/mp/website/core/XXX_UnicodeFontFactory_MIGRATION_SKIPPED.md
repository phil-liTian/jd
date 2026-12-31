# XXX.UnicodeFontFactory.cs 迁移说明

## 源文件信息
- **文件路径**: `Mc.CardVoucher.MP.WebSite/Core/XXX.UnicodeFontFactory.cs`
- **文件大小**: 22 行
- **状态**: ⚠️ 全部代码被注释

## 迁移结论
**跳过迁移**

## 原因
1. 该文件所有代码均被注释掉（使用 `//` 注释）
2. 文件以 `XXX.` 开头，表示这是一个临时/废弃文件
3. 原代码依赖 `iTextSharp` 库用于 PDF 字体处理，但在当前项目中未使用

## 原代码功能（已废弃）
该文件原本用于：
- 提供 Unicode 字体工厂类
- 支持 PDF 导出时的中文字体显示
- 使用 iTextSharp 库

## Java 替代方案（如需要）
如果后续需要 PDF 导出功能，建议使用：
1. **iText 7** (Java 版本) - 原 iTextSharp 的 Java 版本
2. **Apache PDFBox** - 开源 PDF 库
3. **OpenPDF** - iText 的分支，完全开源

## 迁移状态
- ✅ 确认无需迁移
- ✅ 已记录说明
- ✅ 不影响项目编译和运行

---
迁移时间: 2026-03-07
迁移批次: Batch 4
