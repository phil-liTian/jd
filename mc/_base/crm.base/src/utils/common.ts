/*
 * @Author: phil
 * @Date: 2025-12-03 16:57:46
 */
import { ElMessage } from 'element-plus';
import useClipboard from 'vue-clipboard3';

const { toClipboard } = useClipboard();

/**
 * 复制文本到剪贴板（基于 vue-clipboard3，自带成功/失败 ElMessage 提示）
 *
 * Clipboard API 在非安全上下文（非 HTTPS / 非 localhost）不可用时，
 * 自动回退 `document.execCommand('copy')`，尽量保证复制可用。
 *
 * @param text 待复制的文本
 * @param successMsg 成功提示文案，默认「复制成功」
 * @param errorMsg 失败提示文案，默认「复制失败」
 * @returns 是否复制成功
 */
export async function copyText(
  text: string,
  successMsg = '复制成功',
  errorMsg = '复制失败',
): Promise<boolean> {
  if (!text) {
    ElMessage.warning('复制内容为空');
    return false;
  }
  try {
    await toClipboard(text);
    ElMessage.success(successMsg);
    return true;
  } catch (e) {
    // 兜底：Clipboard API 不可用时回退 execCommand
    const ta = document.createElement('textarea');
    ta.value = text;
    ta.style.position = 'fixed';
    ta.style.top = '-9999px';
    ta.style.opacity = '0';
    document.body.appendChild(ta);
    ta.focus();
    ta.select();
    let ok = false;
    try {
      ok = document.execCommand('copy');
    } catch (_) {
      ok = false;
    }
    document.body.removeChild(ta);
    if (ok) {
      ElMessage.success(successMsg);
      return true;
    }
    console.error('[copyText] 复制失败：', e);
    ElMessage.error(errorMsg);
    return false;
  }
}

/**
 * 格式化图片地址：拼接 CDN host + 尺寸 + 处理参数，输出 CDN 可识别的缩略图 URL
 *
 * 输出格式：`${VITE_APP_IMG_URL}/${pathNoExt}_${width}x${height}_${type}_0_${quality}.${folder}`
 * 示例：`formatImgUrl('Mall/00/00/wKgB91aB.png', 100, 100, 3)`
 *        → `https://i1-t.mallcoo.cn/Mall/00/00/wKgB91aB_100x100_3_0_100.png`
 *
 * CDN host 从 `import.meta.env.VITE_APP_IMG_URL` 自动取，缺省回退 `https://i1-t.mallcoo.cn`
 *
 * @param value 图片相对路径（含原后缀，不含 host），如 `Mall/00/00/wKgB91aB.png`
 * @param width 目标宽度，默认 100
 * @param height 目标高度，默认 100
 * @param type 缩放模式：0 等比缩放 / 1 裁剪 / 2 补白 / 3 以宽度为准等比 / 4 以高度为准等比，默认 0
 * @param quality 质量 1-100，默认 100（注意：传入 0 或 falsy 会被回退为 90）
 * @param folder 输出后缀控制：`'png'`（默认，强制 png）/ 其他非空字符串时强制为该值 / 不传时若原后缀是 png 则改 jpg，否则保留原后缀
 * @returns CDN 格式化后的完整图片 URL
 */
export function formatImgUrl(value: string, width?: number, height?: number, type?: number, quality: number = 100, folder: string = 'png') {
  const $DynamicImagePath = import.meta.env.VITE_APP_IMG_URL || 'https://i1-t.mallcoo.cn';

  type = type || 0;
  quality = quality || 90;
  width = width || 100;
  height = height || 100;

  let _imgUrl = '';
  const arr = (value && value.toString().split('/')) || ['.'];
  const folders = arr[arr.length - 1].split('.');
  let _folder = folders[folders.length - 1];

  if (folder === 'png') {
    _folder = 'png';
  } else if (!folder && _folder === 'png') {
    _folder = 'jpg';
  }
  folders.pop();
  arr[arr.length - 1] = folders.join('');

  for (let i = arr.length - 1; i >= 0; i--) {
    if (i >= arr.length - 4) {
      _imgUrl = arr[i] + _imgUrl;
    } else {
      _imgUrl = arr[i] + '/' + _imgUrl;
    }
  }
  _imgUrl = `${$DynamicImagePath}/${_imgUrl}_${width}x${height}_${type}_0_${quality}.${_folder}`;
  return _imgUrl;
}

export function isNullOrEmpty(value: any) {
  if (
    value == null ||
    value == undefined ||
    String.prototype.trim.call(value) === '' ||
    (typeof value === 'string' &&
      (value.toLowerCase() === 'undefined' || value.toLowerCase() === 'null'))
  ) {
    return true;
  } else {
    return false;
  }
}
