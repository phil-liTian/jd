// 报修页只接受约定的测试／正式 H5 地址。
const isRepairLink = link => typeof link === 'string' &&
  /^https:\/\/(?:testmomp|momp)\.cqringpark\.com\/repair\/#\/pages\/auth\/auth(?:\?|$)/i.test(link)

function withEmployeeId (link, employeeId) {
  if (!isRepairLink(link) || typeof employeeId !== 'string' || !employeeId.trim()) {
    throw new Error('报修链接或员工信息异常，请重试')
  }
  // 参数属于 # 后的 H5 路由；移除已有值／占位符和重复参数后写入当前员工 ID。
  const queryIndex = link.indexOf('?')
  const base = queryIndex === -1 ? link : link.slice(0, queryIndex)
  const params = queryIndex === -1 ? [] : link.slice(queryIndex + 1).split('&')
  const retained = params.filter(param => param && !/^EmployeeID(?:=|$)/i.test(param))
  retained.push(`EmployeeID=${encodeURIComponent(employeeId)}`)
  return `${base}?${retained.join('&')}`
}

module.exports = { isRepairLink, withEmployeeId }
