import instance from '../instance'
import common from '../../../utils/common'
import { customV3BaseUrl, customV3Options } from '../../../extra/apis/apiConfig'

const getBaseParams = function () {
    return {
        uuid: common.getLigthUID(),
    }
}
const urls = {
    getForOpenCard: 'api/user/MallCardSetting/GetForOpenCard',
    isDoubleMember: 'api/custom/yjhj/IsDoubleMember',
    getMallCardInfo: 'api/user/user/GetMallCardInfo',
}
/**
 * @describe: 获取开卡信息
 * @user: holmes
 * @date: 2022/7/28
 * @return:
 * @param { Object } data requestBody
 */
export const getForOpenCard = function (data) {
    return instance(urls.getForOpenCard, data, false, { mallIdKey: 'MallID' })
}
export const getBaseUserInfo = (data) => instance('api/customv3/Common/GetBaseUserInfo', data, false, {
    'mallIdKey': 'mallID',
})
export const isDoubleMember = data => instance(urls.isDoubleMember, data, false, {
    noShowLoading: true,
})

export const getMallCardInfo = (data, config = {}) => instance(urls.getMallCardInfo, data, !!config.noShowError, {
    noShowLoading: !!config.noShowLoading,
})

export const getServiceOrderCount = data => instance(`${customV3BaseUrl}/HJ/ServiceOrderCount `, Object.assign({}, data, getBaseParams()), false, customV3Options)


export const orderCount = data => instance(`${customV3BaseUrl}/HJLease/OrderCount`, Object.assign({}, data, getBaseParams()), false, customV3Options)

export const bingYJMemberCard = data => instance('api/custom/yjhj/BingYJMemberCard', data, false, {
    noShowLoading: true,
})