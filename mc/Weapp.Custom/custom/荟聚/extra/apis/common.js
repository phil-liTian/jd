import instance from './instance';
import { customV3BaseUrl, customV3Options } from './apiConfig';
const uris = {
    getMallExtentionConfig: 'api/custom/MallExtentionConfig/GetMallExtentionConfig',
    getUserAndMallCard: 'api/user/user/GetUserAndMallCard',
    getFocusPhotos: 'api/custom/YDYun/GetFocusPhotos',
    getModulsByName: 'api/customv3/CustomPage/getModulsByName',
};
/**
 * @describe: 通过后台配置的key获取配置 http://custom.mp-t.mallcoo.cn/MallExtentionConfig/Edit?mallID=10653
 * @user: holmes
 * @date: 2021/9/18
 * @params:
 * @return:
 */
export const getMallExtentionConfig = data => {
    return instance(uris.getMallExtentionConfig, data, true);
};
/**
 * @describe: 获取user信息
 * @user: holmes
 * @date: 2021/12/7
 * @params:
 * @return:
 */
export const getUserAndMallCard = data => instance(uris.getUserAndMallCard, data);
/**
 * @describe: 获取定制功能轮播图管理
 * @user: holmes
 * @date: 2022/6/8
 * @params:
 * @return:
 */
export const getFocusPhotos = function (data) {
    return instance(uris.getFocusPhotos, data, true, { mallIdKey: 'MallID' });
};
/**
 * @describe:
 * @user: holmes 自定义素材
 * @date: 2022/11/14
 * @return:
 * @param { Object } data
 */
export const getModulesByName = (data) => instance(uris.getModulsByName, data, true, { mallIdKey: 'MallID', isSavePromise: true, apiName: `getModulesByName_${data.templateName}_${data.configNo}` });
export const getCustomConfig = (data, config = {}) => instance(`${customV3BaseUrl}/CustomPage/getConfig`, data, true, Object.assign(Object.assign(Object.assign({}, customV3Options), { isSavePromise: true, apiName: `getModulesByName_${data.key}` }), config));
export const getMall = data => instance('/api/home/Mall/Get', data, false, { mallIdKey: 'ID' });
