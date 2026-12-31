/**
 * vitest 桩：remoteApp/JDUtils
 * @description 与 src/types/remoteApp.d.ts 契约一致，避免 vitest 依赖真实联邦模块
 */
export interface ExportBizResult {
  bizCode?: number;
  msg?: string | null;
  data?: unknown;
  [key: string]: unknown;
}

export interface HandleExportOptions {
  downloadUrl?: string;
  successText?: string;
  failText?: string;
}

export async function handleExportResult(
  ..._args: [ExportBizResult | undefined | null, HandleExportOptions?]
): Promise<void> {
  void _args;
}

export async function copyText(..._args: [string, string?, string?]): Promise<boolean> {
  void _args;
  return true;
}

export function isNullOrEmpty(value: unknown): boolean {
  return value == null || value === '';
}
