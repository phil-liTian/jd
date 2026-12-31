/**
 * 商场配置工具
 * 用于判断是否为指定项目，控制特定功能的显示
 */

/**
 * 需要去掉会员章程的项目ID列表
 * 12068 - 荟聚
 * 12170 - 福州荟聚
 * 12481 - 昆明荟聚
 */
const HIDE_MEMBER_AGREEMENT_MALL_IDS = [12068, 12170, 12481]

/**
 * 判断当前项目是否需要隐藏会员章程
 * @param {number} mallId - 商场ID
 * @returns {boolean} 是否需要隐藏会员章程
 */
function shouldHideMemberAgreement(mallId) {
  if (!mallId) return false
  return HIDE_MEMBER_AGREEMENT_MALL_IDS.includes(mallId)
}

module.exports = {
  shouldHideMemberAgreement
}