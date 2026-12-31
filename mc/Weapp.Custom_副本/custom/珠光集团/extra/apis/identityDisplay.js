import instance from './instance'

const customV3BaseUrl = 'api/customv3'

/**
 * 获取用户身份展示列表（C端）
 * 返回当前用户拥有的、且后台配置了展示的身份列表，按展示权重排序
 *
 * @returns {Promise<IdentityDisplayListRes>}
 *
 * @typedef {Object} IdentityDisplayListRes
 * @property {number} m - 消息码
 * @property {string} e - 错误信息
 * @property {IdentityDisplayItem[]} d - 身份展示列表
 *
 * @typedef {Object} IdentityDisplayItem
 * @property {string} identityTypeCode - 身份类型编码
 * @property {string} displayText - 展示文案（身份类型名称）
 * @property {string} jumpLink - 跳转链接（为空表示不可点击跳转）
 * @property {string} jumpSysId - 跳转链接系统ID
 * @property {string} icon - Icon图标路径
 * @property {number} displayWeight - 展示权重（数字越小越靠前）
 */
export const getIdentityDisplayList = () =>
  instance(`${customV3BaseUrl}/ZHGJT/GetIdentityDisplayList`, {}, true, {
    mallIdKey: 'MallID',
    noShowLoading: true,
    notShowError: true,
  })

export default {
  getIdentityDisplayList,
}
