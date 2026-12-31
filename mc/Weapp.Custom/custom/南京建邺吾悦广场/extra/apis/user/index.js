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
