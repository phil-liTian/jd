export function render (progress, ctx, ratio, r = 28, center = 30, {
  outerColor,
  innerColor,
} = {}) {
  const { colors: { color4, textGreen: color1 } } = this.data.themeConfig
  const lineWidth = 2 * ratio
  const lineWidth2 = 4 * ratio
  r = r * ratio
  center = center * ratio
  ctx.save()
  ctx.beginPath()
  ctx.lineWidth = lineWidth
  ctx.lineCap = 'round'
  ctx.strokeStyle = outerColor || color4
  ctx.arc(center, center, r - lineWidth / 2, 0, Math.PI * 2)
  ctx.stroke()
  ctx.restore()
  ctx.beginPath()
  ctx.lineWidth = lineWidth2
  ctx.lineCap = 'round'
  ctx.strokeStyle = innerColor || color1
  ctx.arc(center, center, r - lineWidth2 / 2 + ratio / 2, Math.PI / 2, Math.PI / 2 + Math.PI * 2 * progress)
  ctx.stroke()
}

export function renderLevelGuide (process, ctx, ratio, {
  outerColor,
  innerColor, 
  isMax,
} = {}){
  const { colors: { color4, textGreen: color1 } } = this.data.themeConfig
  const lineWidth = 8 * ratio
  ctx.save()
  ctx.beginPath()
  ctx.lineWidth = lineWidth
  ctx.lineCap = 'round'
  ctx.strokeStyle = outerColor || color4
  let end = 0
  let start = Math.PI * (23 / 18 - 1 / 72)
  if (!isMax) {
    end = Math.PI * (31 / 18 + 1 / 72)
  } else { 
    end =  Math.PI * (28 / 18 + 1 / 72)
  }
  ctx.arc(375 * ratio, 720 * ratio, 435 * ratio, start, end)

  ctx.stroke()
  ctx.restore()
  ctx.beginPath()
  ctx.lineWidth = lineWidth
  ctx.lineCap = 'round'
  ctx.strokeStyle = innerColor || color1
  ctx.arc(375*ratio, 720*ratio, 435 * ratio, Math.PI * (23/18 - 1/72) , isMax ? end : start + (end-start) * process)
  ctx.stroke()
}
