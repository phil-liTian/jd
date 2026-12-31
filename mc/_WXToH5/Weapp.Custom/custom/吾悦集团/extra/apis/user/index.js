import instance from '../instance'

const uris = {
  getAvailablePrivileges: 'api/memberight/user/getAvailablePrivileges',
  getForMemberCard: 'api/user/mallcardsetting/GetForMemberCard',
}

/**
 * @describe: 通过后台配置的key获取配置 http://custom.mp-t.mallcoo.cn/MallExtentionConfig/Edit?mallID=10653
 * @user: holmes
 * @date: 2021/9/18
 * @params:
 * @return:
 */

export const getAvailablePrivileges =  (data) => instance(uris.getAvailablePrivileges, data)
export const getForMemberCard =  (data) => instance(uris.getForMemberCard, data)
export const getMemberCardConfigsAndPrivilegeStyle =  (data) => instance('api/memberight/user/getMemberCardConfigsAndPrivilegeStyle', data)

/**
 * @describe: 获取会卡等级
 * @user: holmes
 * @date: 2023/4/26
 * @params:
 * @return:
 */
export const getMemberCardConfig =  (data) => instance('api/custom/common/GetMemberCardConfig', data)
/* 获取小程序openId */
export const getWxMiniOpenID =  (data) => instance('a/liteapp/api/identitys/GetWxMiniOpenID', data)
/* 同步微信小程序openid  */
export const syncWyUser =  (data) => instance('api/customv3/WuYue/syncWyUser', data, false, {
  mallIdKey: 'MallID',
})
