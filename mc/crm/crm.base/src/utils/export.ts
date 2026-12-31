/*
 * @Author: phil
 * @Date: 2026-07-29 10:00:00
 */
import { ElMessage, ElMessageBox } from 'element-plus';

/**
 * 导出接口返回的 BizResult 结构（供三方宿主应用统一处理）
 */
export interface ExportBizResult {
  /** 业务码：1=成功，2000=业务错误，其它=失败 */
  bizCode?: number;
  /** 业务提示信息 */
  msg?: string | null;
  /** 业务数据 */
  data?: unknown;
  [key: string]: unknown;
}

export interface HandleExportOptions {
  /** 任务生成成功后跳转的下载中心地址；缺省时仅提示，不跳转 */
  downloadUrl?: string;
  /** bizCode===1 时的成功提示文案 */
  successText?: string;
  /** bizCode 既非 1 也非 2000 时的失败提示文案 */
  failText?: string;
}

/**
 * 统一导出任务处理（供三方宿主应用复用）
 *
 * - 入参为导出接口返回的 BizResult（{ bizCode, msg, data }）
 * - bizCode===1：任务生成成功，弹窗询问是否前往下载中心，确认后跳转 {@link HandleExportOptions.downloadUrl}
 * - bizCode===2000：业务错误，弹窗按 msg 提示
 * - 其它：ElMessage 提示导出失败
 *
 * 用户取消弹窗时不抛错、不跳转。
 */
export async function handleExportResult(
  res: ExportBizResult | undefined | null,
  options: HandleExportOptions = {},
): Promise<void> {
  const {
    downloadUrl,
    successText = '任务生成成功, 是否前往下载中心?',
    failText = '导出失败，请重试！',
  } = options;

  if (!res || (res.bizCode !== 1 && res.bizCode !== 2000)) {
    ElMessage.error(res?.msg || failText);
    return;
  }

  const isError = res.bizCode === 2000;
  const message = res.msg || successText;

  try {
    await ElMessageBox({
      title: '提示',
      message,
      type: isError ? 'error' : 'success',
      showCancelButton: true,
      center: true,
    });
    if (downloadUrl) window.open(downloadUrl);
  } catch {
    /* 用户取消，不跳转 */
  }
}
