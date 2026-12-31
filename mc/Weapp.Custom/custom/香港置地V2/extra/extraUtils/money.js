// 后端金额最多两位小数；只格式化展示，不参与金额计算。
// 0（含 -0、小于 0.005 的值）统一展示 0.00；'' / null / 非数值原样返回。
function formatMoney (value) {
  if (value === '' || value === null) return value
  const num = Number(value)
  if (num !== num) return value
  if (num === 0) return '0.00'
  return (Math.round(num * 100) / 100).toFixed(2)
}

// 兼容已有调用方的别名：零值同样返回 0.00，口径与 formatMoney 一致。
// 返回值只用于展示；是否为零的判断请用格式化前的原始值（如 xxxOrg）。
function formatNonZeroMoney (value) {
  return formatMoney(value)
}

module.exports = {
  formatMoney,
  formatNonZeroMoney,
}
