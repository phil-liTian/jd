/**
 * 渲染进度环
 * @param {Object} options - 渲染选项
 * @param {CanvasRenderingContext2D} options.ctx - 画布上下文
 * @param {number} options.process - 进度
 * @param {number} options.ratio - 比例
 * @param {number} [options.r=28] - 半径
 * @param {number} [options.center=30] - 中心
 * @param {string} options.outerColor - 外环颜色
 * @param {string} options.innerColor1 - 内环颜色1
 * @param {string} options.innerColor2 - 内环颜色2
 * @param {number} [options.outLineWidth=4] - 外环宽度
 * @param {number} [options.innerLineWidth=2] - 内环宽度
 * @param {number} [options.start=Math.PI/2] - 起始角度
 * @param {number} [options.end=Math.PI/2+Math.PI*2] - 结束角度
 */
export function render ({ process, ctx, ratio, r = 28, center = 30, outerColor, 
  innerColor1,
  innerColor2,
   outLineWidth = 4, innerLineWidth = 2, start = Math.PI / 2, end = Math.PI / 2 + Math.PI * 2 }) {
  const processPI = (end - start) * process
  const lineWidth = innerLineWidth * ratio
  const lineWidth2 = outLineWidth * ratio
  r = r * ratio
  center = center * ratio
  ctx.save()
  ctx.beginPath()
  ctx.lineWidth = lineWidth
  ctx.lineCap = 'round'
  ctx.strokeStyle = outerColor
  ctx.arc(center, center, r - lineWidth / 2, start, end)
  ctx.stroke()
  ctx.restore()

  ctx.save()
  ctx.beginPath()
  ctx.lineWidth = lineWidth2
  ctx.lineCap = 'round'
  const r2 = r - lineWidth2 / 2 + (lineWidth2 - lineWidth) / 2
  // 创建径向渐变对象
  var ring = ctx.createLinearGradient(center, center, center, 0)
  ring.addColorStop(0, innerColor1)
  ring.addColorStop(1, innerColor2)

  // 设置描边样式为渐变对象
  ctx.strokeStyle = ring
  ctx.arc(center, center, r2, start, start + processPI)
  ctx.stroke()
  ctx.restore()
  ctx.save()
}

/**
 * 初始化并渲染函数
 * @param {string} id - 元素ID
 * @param {number} oWidth - 外部宽度
 * @param {Array} renderList - 渲染列表
 * @param {number} renderList.process - 进度 0-1
 * @param {string} renderList.outerColor - 外部颜色
 * @param {string} renderList.inner1Color - 内部颜色
 * @param {string} renderList.inner2Color - 内部颜色
 * @param {number} renderList.r - 半径
 * @param {number} renderList.outLineWidth - 外部线宽
 * @param {number} renderList.innerLineWidth - 内部线宽
 * @param {number} [renderList.start] - 起始角度
 * @param {number} [renderList.end] - 结束角度
 */
export function initAndRender ({
  id,
  oWidth,
  renderList,
}) {

  if (this.data.ctx) {
    renderList.forEach(n => {
      render.call(this, {
        ctx: this.data.ctx,
        ratio: this.data.ratio,
        center: oWidth / 2,
        ...n,
      })
    })

    return
  }
  wx.createSelectorQuery()
    .in(this)
    .select(id)
    .fields({ node: true, size: true }, res => {
      const { width, height, node: canvas } = res || {}
      if (!canvas) {
        return
      }
      const ctx = canvas.getContext('2d')
      const dpr = wx.getSystemInfoSync().pixelRatio
      canvas.width = width * dpr
      canvas.height = height * dpr
      ctx.scale(dpr, dpr)
      this.data.ctx = ctx
      this.data.ratio = width / oWidth
      renderList.forEach(n => {
        render.call(this, {
          ctx: this.data.ctx,
          ratio: this.data.ratio,
          center: oWidth / 2,
          ...n,
        })
      })

    })
    .exec()
}
