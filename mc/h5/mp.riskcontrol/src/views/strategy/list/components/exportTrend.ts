import type { DetailRow } from './useTrendData';

/** 导出表头，与 BI 明细文档保持一致 */
const HEADERS = ['事件发生时间', '规则名称', '用户命中策略规则的手机号的计数(不同)'] as const;

interface ExportMeta {
  /** 策略名称，用于文件名 */
  strategyName?: string;
  /** 筛选区间 [start, end]，用于文件名 */
  dateRange?: [string, string] | null;
}

/** 触发浏览器下载一个 Blob */
function saveBlob(blob: Blob, filename: string): void {
  const url = URL.createObjectURL(blob);
  const a = document.createElement('a');
  a.href = url;
  a.download = filename;
  document.body.appendChild(a);
  a.click();
  document.body.removeChild(a);
  // 释放对象 URL，避免内存泄漏
  setTimeout(() => URL.revokeObjectURL(url), 0);
}

/** 构造文件名：策略命中明细_策略名_起_止.xlsx（去除非法字符） */
function buildFilename(meta: ExportMeta): string {
  const parts = ['策略命中明细'];
  if (meta.strategyName) parts.push(meta.strategyName);
  if (meta.dateRange) parts.push(`${meta.dateRange[0]}_${meta.dateRange[1]}`);
  const base = parts.join('_').replace(/[\\/:*?"<>|]/g, '_');
  return `${base}.xlsx`;
}

/**
 * 将命中明细导出为 .xlsx 并触发下载。
 * <p>
 * exceljs 体积较大，这里动态 import，仅在用户点击下载时按需加载，不影响首屏。
 */
export async function exportTrendDetail(rows: DetailRow[], meta: ExportMeta = {}): Promise<void> {
  const { default: ExcelJS } = await import('exceljs');

  const workbook = new ExcelJS.Workbook();
  const sheet = workbook.addWorksheet('命中明细');

  sheet.columns = [
    { header: HEADERS[0], key: 'date', width: 18 },
    { header: HEADERS[1], key: 'ruleGroup', width: 32 },
    { header: HEADERS[2], key: 'hitCount', width: 30 },
  ];

  // 表头加粗 + 浅灰底，贴近文档样式
  const headerRow = sheet.getRow(1);
  headerRow.font = { bold: true };
  headerRow.eachCell((cell) => {
    cell.fill = { type: 'pattern', pattern: 'solid', fgColor: { argb: 'FFF0F2F5' } };
  });

  rows.forEach((r) => {
    sheet.addRow({ date: r.date, ruleGroup: r.ruleGroup, hitCount: r.hitCount });
  });

  const buffer = await workbook.xlsx.writeBuffer();
  const blob = new Blob([buffer], {
    type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
  });
  saveBlob(blob, buildFilename(meta));
}
