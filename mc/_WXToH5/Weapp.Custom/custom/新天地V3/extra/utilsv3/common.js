// custom/新天地V3/extra/utils/common.js
// 新天地V3 定制公共工具方法

// 命中特殊前缀的标签图标映射(业主/办公/黑金/白金/金卡)
var LABEL_ICON_MAP = {
  '业主': 'https://i1.mallcoo.cn/sp_mall/81c4h0d6-e54e-4670-a698-03c4acb34ed6.png',
  '办公': 'https://i1.mallcoo.cn/sp_mall/84c0hca3-9446-4300-ac2e-6e958af48a9c.png',
  '黑金': 'https://i1.mallcoo.cn/sp_mall/8ac9h4b5-f6f1-4fc9-b5a0-c2de91a3ec08.png',
  '白金': 'https://i1.mallcoo.cn/sp_mall/87c2h5c2-6d80-4773-85db-15ae213a6e7d.png',
  '金卡': 'https://i1.mallcoo.cn/sp_mall/88c0h865-aa71-47e2-b772-726d18edb847.png',
}

var TAG_COLOR_COUNT = 3

/**
 * 格式化标签(活动列表 / 积分列表 / 积分详情通用)
 * 命中特殊前缀(业主/办公/黑金/白金/金卡)的标签显示对应图标,不参与 3 色循环;
 * 其余普通标签按从左到右的顺序独立做 3 色循环(F7BF89 / F7D0A9 / FEE8D3)
 * @param {Array<string>} labels 原始标签数组
 * @returns {Array<{text:string, icon:string, typeIndex:number}>}
 */
function formatLabels(labels) {
  if (!labels || !Array.isArray(labels) || labels.length === 0) return []
  var colorIndex = 0 // 普通标签独立计数器(命中图标的不占用)
  return labels.map(function (label) {
    var text = String(label || '').trim()
    var icon = LABEL_ICON_MAP[text.substring(0, 2)] || ''
    if (icon) {
      return { text: text, icon: icon, typeIndex: -1 }
    }
    var typeIndex = colorIndex % TAG_COLOR_COUNT
    colorIndex++
    return { text: text, icon: '', typeIndex: typeIndex }
  })
}

module.exports = {
  LABEL_ICON_MAP: LABEL_ICON_MAP,
  TAG_COLOR_COUNT: TAG_COLOR_COUNT,
  formatLabels: formatLabels,
}