export function pickImage (item) {
  return (
    item.imageUrl ||
    item.PhotoDefault ||
    item.MainPic ||
    item.Picture ||
    (Array.isArray(item.Pictures) && item.Pictures[0]) ||
    item.Image ||
    item.MainPicture ||
    item.Photo ||
    item.PhotoSmall ||
    item.HeadImage ||
    ''
  )
}

export function formatDateRange (item) {
  if (item.dateRange) return item.dateRange
  const fmt = ts => {
    if (!ts) return ''
    let t = ts
    if (typeof ts === 'string') {
      const m = new RegExp('\\/Date\\((\\d+)\\/').exec(ts)
      if (m) t = +m[1]
      else t = new Date(ts).getTime()
    }
    if (!t || isNaN(t)) return ''
    const d = new Date(t)
    const pad = n => (n < 10 ? `0${n}` : `${n}`)
    return `${d.getFullYear()}.${pad(d.getMonth() + 1)}.${pad(d.getDate())}`
  }
  const start = fmt(item.StartTime || item.startTime)
  const end = fmt(item.EndTime || item.endTime)
  return start && end ? `${start}-${end}` : start || end || ''
}

// ==================== 瀑布流高度估算 ====================

// 卡片内容区宽度（rpx）：left/right 宽 331 - bottom padding 24*2
const CARD_CONTENT_WIDTH = 283
// 图片渲染宽度（rpx）
const CARD_IMG_WIDTH = 331

/**
 * 估算文本占用的总高度（rpx）
 * @param {string} text - 文本内容
 * @param {number} fontSize - 字号 rpx
 * @returns {number} 总高度 rpx
 */
function estimateTextHeight (text, fontSize) {
  if (!text) return 0
  // 每行可容纳的中文字符数（中文宽度≈fontSize，英文≈0.5*fontSize，取中文字符计算偏保守）
  const charsPerLine = Math.floor(CARD_CONTENT_WIDTH / fontSize)
  if (charsPerLine <= 0) return fontSize
  const lines = Math.ceil(text.length / charsPerLine)
  return lines * fontSize
}

/**
 * 估算单个 article 卡片的总高度（rpx），用于瀑布流最短列优先分配
 * 包含：图片渲染高度 + 文字区域（标题/副标题/作者/icon）+ padding/margin/border
 * @param {Object} item - normalize 后的 article item
 * @param {number} imgRatio - 图片高宽比（height/width），未知时传 0
 * @returns {number} 卡片总高度 rpx
 */
export function estimateArticleCardHeight (item, imgRatio) {
  // 图片渲染高度：高宽比 * 渲染宽度
  const imgH = imgRatio > 0 ? imgRatio * CARD_IMG_WIDTH : 200

  // bottom padding 上下各 24rpx
  let h = imgH + 24 * 2
  // border 1rpx * 2
  h += 2
  // list margin-bottom
  h += 24

  // 标题：28rpx 字号，line-height 28rpx，margin-bottom 12rpx
  if (item.title) {
    h += estimateTextHeight(item.title, 28) + 12
  }
  // 副标题：24rpx 字号，line-height 24rpx，margin-bottom 16rpx
  if (item.subtitle) {
    h += estimateTextHeight(item.subtitle, 24) + 16
  }
  // 作者：20rpx 字号，padding 10rpx*2，inline-block → 约 40rpx
  if (item.author) {
    h += 40
  }
  // icon 区：margin-top 25rpx + image 24rpx → 约 49rpx
  const hasIcon =
    (item.readCount || item.likeCount || item.readCount === 0 || item.likeCount === 0) &&
    !item.isOutLink &&
    !item.isSndb &&
    item.videoType !== 2
  if (hasIcon) {
    h += 49
  }

  return Math.round(h)
}