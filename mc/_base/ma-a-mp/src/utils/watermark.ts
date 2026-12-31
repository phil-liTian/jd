/**
 * 设置水印
 * @param watermarkText 水印文本
 */
const setWatermark = (watermarkText: any) => {
  // 检查是否已经存在水印或水印文本为空
  if (document.getElementById('IMS_GLOBAL_WATERMARK') !== null || ['', null, undefined].includes(watermarkText)) return

  // 创建一个画布
  const canvas = document.createElement('canvas')
  const ctx = canvas.getContext('2d')

  // 设置画布的长宽
  canvas.width = 281
  canvas.height = 281

  // 设置画布中心点为旋转中心
  ctx.translate(canvas.width / 2, canvas.height / 2)
  // 旋转角度
  ctx.rotate((-15 * Math.PI) / 180)
  // 设置字体样式
  ctx.font = '14px -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, Helvetica, PingFang SC, Hiragino Sans GB, Microsoft YaHei, Arial, sans-serif'
  // 设置填充颜色
  ctx.fillStyle = 'rgba(0, 0, 0, 0.12)'
  // 设置文本对齐方式
  ctx.textAlign = 'center'
  // 设置文本基线
  ctx.textBaseline = 'middle'
  // 绘制文本
  ctx.fillText(watermarkText, 0, 0)

  // 创建一个div元素用于显示水印
  const watermarkDiv = document.createElement('div')
  watermarkDiv.id = 'IMS_GLOBAL_WATERMARK'
  watermarkDiv.style.pointerEvents = 'none'
  watermarkDiv.style.top = '30px'
  watermarkDiv.style.left = '0px'
  watermarkDiv.style.position = 'fixed'
  watermarkDiv.style.zIndex = '10000'
  watermarkDiv.style.width = '100%'
  watermarkDiv.style.height = '100%'
  watermarkDiv.style.background = `url(${canvas.toDataURL('image/png')}) left top repeat`

  // 将水印div添加到body中
  document.body.appendChild(watermarkDiv)
}

export default {
  setWatermark,
}
