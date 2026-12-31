/* CDN 图片尺寸缩放工具
 *
 * mallcoo CDN（i1.mallcoo.cn）支持通过 URL 后缀指定输出尺寸：
 *   {URL不含扩展名}_{宽}x{高}_{type}_{quality}_{shape}.{扩展名}
 * 详见 .joycode/memory/mallcoo-cdn-image-resize.md
 *
 * 本工具按设备 DPI 计算物理像素，给 https CDN 图拼后缀：
 *   - 高分屏（dpr=2/3）加载清晰图，不糊
 *   - 不加载原图，省带宽
 *   - i1-t 测试环境自动替换为正式 i1.mallcoo.cn
 *
 * 与 utils/common.js 的 formatImgUrl 区别：
 *   formatImgUrl 只对「相对路径」拼尺寸，https 链接原样返回；
 *   本工具专补 https CDN 链接的尺寸拼接缺口。
 */

let _sysInfo = null
function getSysInfo () {
  if (!_sysInfo) {
    _sysInfo = wx.getSystemInfoSync()
  }
  return _sysInfo
}

/**
 * 给 mallcoo CDN 图片 URL 拼接尺寸后缀。
 * @param {string} url  原始 CDN URL（https://i1.mallcoo.cn/.../xxx.png）
 * @param {number} rpxW 设计稿宽度（rpx，750 设计宽）
 * @param {number} rpxH 设计稿高度（rpx）
 * @param {object} [opts] 可选 { type=1, quality=0, shape=0 }
 *   - type: 0 等比缩放 / 1 裁剪 / 3 以宽为准等比（默认 1，适配方形小图标）
 *   - quality: 1-100（默认 0，CDN 默认）
 *   - shape: 0 默认
 * @returns {string} 带尺寸后缀的 URL；非 mallcoo CDN 图原样返回
 */
export function withCdnSize (url, rpxW, rpxH, opts = {}) {
  if (!url || typeof url !== 'string') return url
  // i1-t 测试环境统一替换为正式
  url = url.replace('i1-t.mallcoo.cn', 'i1.mallcoo.cn')
  // 仅处理 mallcoo CDN https 图，其他（wxfile/dataurl/外链）原样返回
  if (!/i1\.mallcoo\.cn\//.test(url)) return url
  // 已有尺寸后缀则不重复拼
  if (/_\d+x\d+_/.test(url)) return url
  const m = url.match(/^(.+?)(\.\w+)$/)
  if (!m) return url
  const { windowWidth, pixelRatio } = getSysInfo()
  const rpxToPx = windowWidth / 750
  const dpr = pixelRatio || 2
  const w = Math.max(1, Math.round(rpxW * rpxToPx * dpr))
  const h = Math.max(1, Math.round(rpxH * rpxToPx * dpr))
  const type = opts.type != null ? opts.type : 1
  const quality = opts.quality != null ? opts.quality : 0
  const shape = opts.shape != null ? opts.shape : 0
  return `${m[1]}_${w}x${h}_${type}_${quality}_${shape}${m[2]}`
}
