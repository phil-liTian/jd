/**
 * 社区身份认证 - 状态常量与工具函数
 *
 * 卡片列表和楼宇数据改为后端配置（getConfigList / getBuildingList），
 * 本文件仅保留认证状态相关的常量与文案映射。
 */

// 认证状态值
// 0=未认证 1=认证中(审核中) 2=已认证(通过) 3=已驳回
const AUTH_STATUS = {
  NONE: 0,
  REVIEWING: 1,
  APPROVED: 2,
  REJECTED: 3,
}

// 认证状态文案映射（用于主页顶部状态栏）
const statusTextMap = {
  [AUTH_STATUS.NONE]: '',
  [AUTH_STATUS.REVIEWING]: '正在认证中',
  [AUTH_STATUS.APPROVED]: '已认证',
  [AUTH_STATUS.REJECTED]: '被驳回',
}

// 历史记录状态文案
const historyStatusText = {
  [AUTH_STATUS.REVIEWING]: '审核中',
  [AUTH_STATUS.APPROVED]: '通过',
  [AUTH_STATUS.REJECTED]: '驳回',
}

// 历史记录状态颜色
const historyStatusColor = {
  [AUTH_STATUS.REVIEWING]: '#979797',
  [AUTH_STATUS.APPROVED]: '#8B634A',
  [AUTH_STATUS.REJECTED]: '#D52A2A',
}

// 弹窗状态文案（与列表简短文案不同，通过用"认证通过"而非"通过"）
const popupStatusText = {
  [AUTH_STATUS.REVIEWING]: '审核中',
  [AUTH_STATUS.APPROVED]: '认证通过',
  [AUTH_STATUS.REJECTED]: '驳回',
}

// 历史记录列表副标题（点击查看详情提示）
const historySubtitle = {
  [AUTH_STATUS.REVIEWING]: '查看已提交信息',
  [AUTH_STATUS.APPROVED]: '查看已认证信息',
  [AUTH_STATUS.REJECTED]: '查看待修改信息',
}

// 认证类型配置：type 与后端 AuthType 一致；title 为短称（不含"认证"），
// 配合表单页标题 "{{authTitle}}认证" 使用，避免出现"周边办公认证认证"。
// history 页用的是带"认证"的全称，故两者各自维护、不要混用。
const authTypes = [
  { type: 'nearbyOffice', title: '周边办公' },
  { type: 'ruianOffice', title: '瑞安办公' },
  { type: 'ruianOwner', title: '瑞安业主' },
]

// 按字母分组
function groupByLetter (list) {
  const map = {}
  list.forEach(item => {
    const letter = item.letter || '#'
    if (!map[letter]) {
      map[letter] = []
    }
    map[letter].push(item)
  })
  return Object.keys(map)
    .sort()
    .map(letter => ({
      letter,
      items: map[letter],
    }))
}

module.exports = {
  AUTH_STATUS,
  statusTextMap,
  historyStatusText,
  historyStatusColor,
  popupStatusText,
  historySubtitle,
  authTypes,
  groupByLetter,
}
