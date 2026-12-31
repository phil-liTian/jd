/**
 * 生成二维码风格 SVG 图（纯装饰用，非真实二维码）
 * 可传入色号改变颜色
 *
 * 用法示例：
 *   const svg = generateQRCodeSVG({ color: '#1a7c3e', size: 200 })
 *   // 在 wxml 中使用：
 *   // <image src="{{svgDataUrl}}" />
 *   // 或 <view style="background-image: url({{svgDataUrl}})"></view>
 *
 * 也可以直接在 wxml 中使用内联 SVG（通过 rich-text 组件）
 */

/**
 * 生成装饰性二维码 SVG 字符串
 * @param {object} options
 * @param {string} options.color     - 前景色色号，默认 '#000000'
 * @param {string} options.bgColor   - 背景色色号，默认 'transparent'
 * @param {number} options.size      - 图片尺寸（宽高相等），默认 200
 * @param {number} options.modules   - 模块数（格子数），默认 21
 * @returns {string} SVG 字符串
 */
function generateQRCodeSVG (options) {
  options = options || {}
  var color = options.color || '#000000'
  var bgColor = options.bgColor || 'transparent'
  var size = options.size || 200
  var modules = options.modules || 21

  // 固定的二维码点阵（模拟真实二维码结构，7×7定位图案 + 随机数据区）
  var matrix = buildQRMatrix(modules)

  var cellSize = size / modules
  var rects = []

  for (var row = 0; row < modules; row++) {
    for (var col = 0; col < modules; col++) {
      if (matrix[row][col] === 1) {
        var x = (col * cellSize).toFixed(2)
        var y = (row * cellSize).toFixed(2)
        var w = (cellSize + 0.5).toFixed(2) // 略微重叠，防止缝隙
        rects.push(`<rect x="${x}" y="${y}" width="${w}" height="${w}" fill="${color}"/>`)
      }
    }
  }

  var bg = bgColor !== 'transparent'
    ? `<rect width="${size}" height="${size}" fill="${bgColor}"/>`
    : ''

  var svg = [
    '<?xml version="1.0" encoding="UTF-8"?>',
    '<svg xmlns="http://www.w3.org/2000/svg"',
    `  width="${size}" height="${size}"`,
    `  viewBox="0 0 ${size} ${size}"`,
    '>',
    bg,
    rects.join('\n'),
    '</svg>',
  ].join('\n')

  return svg
}

/**
 * 生成 SVG Data URL（可直接赋值给 image src 或 background-image）
 * @param {object} options - 同 generateQRCodeSVG
 * @returns {string} data:image/svg+xml;charset=utf-8,...
 */
function generateQRCodeDataURL (options) {
  var svg = generateQRCodeSVG(options)
  // 小程序环境下 btoa 不可用，使用 encodeURIComponent
  return `data:image/svg+xml;charset=utf-8,${encodeURIComponent(svg)}`
}

/**
 * 构建二维码点阵矩阵（模拟标准二维码结构）
 * @param {number} n - 模块数
 * @returns {number[][]} 0/1 矩阵
 */
function buildQRMatrix (n) {
  // 初始化全0矩阵
  var m = []
  var i, j
  for (i = 0; i < n; i++) {
    m[i] = []
    for (j = 0; j < n; j++) {
      m[i][j] = 0
    }
  }

  // 绘制三个定位图案（左上、右上、左下）
  drawFinder(m, 0, 0)
  drawFinder(m, 0, n - 7)
  drawFinder(m, n - 7, 0)

  // 绘制时序图案（横纵各一条交替黑白线）
  for (i = 8; i < n - 8; i++) {
    m[6][i] = (i % 2 === 0) ? 1 : 0
    m[i][6] = (i % 2 === 0) ? 1 : 0
  }

  // 格式信息区（定位图案周围强制置1模拟）
  // 左上角定位区外框
  for (i = 0; i <= 8; i++) {
    if (m[7][i] === 0) m[7][i] = (i % 3 === 0) ? 1 : 0
    if (m[i][7] === 0) m[i][7] = (i % 3 === 0) ? 1 : 0
  }

  // 用伪随机数据填充数据区（固定种子，保证每次一致）
  var seed = 42
  for (i = 0; i < n; i++) {
    for (j = 0; j < n; j++) {
      if (!isReserved(i, j, n) && m[i][j] === 0) {
        seed = (seed * 1664525 + 1013904223) & 0x7fffffff
        m[i][j] = (seed % 5 === 0) ? 1 : 0 // 约20%密度的随机点
      }
    }
  }

  return m
}

/**
 * 绘制 7×7 定位图案
 * @param {number[][]} m - 矩阵
 * @param {number} row   - 起始行
 * @param {number} col   - 起始列
 */
function drawFinder (m, row, col) {
  var pattern = [
    [1,1,1,1,1,1,1],
    [1,0,0,0,0,0,1],
    [1,0,1,1,1,0,1],
    [1,0,1,1,1,0,1],
    [1,0,1,1,1,0,1],
    [1,0,0,0,0,0,1],
    [1,1,1,1,1,1,1],
  ]
  for (var r = 0; r < 7; r++) {
    for (var c = 0; c < 7; c++) {
      m[row + r][col + c] = pattern[r][c]
    }
  }
}

/**
 * 判断是否为保留区域（定位图案 + 时序图案区域）
 */
function isReserved (row, col, n) {
  // 左上定位图案（含空白区）
  if (row < 9 && col < 9) return true
  // 右上定位图案
  if (row < 9 && col >= n - 8) return true
  // 左下定位图案
  if (row >= n - 8 && col < 9) return true
  // 时序图案
  if (row === 6 || col === 6) return true
  return false
}

module.exports = {
  generateQRCodeSVG: generateQRCodeSVG,
  generateQRCodeDataURL: generateQRCodeDataURL,
}