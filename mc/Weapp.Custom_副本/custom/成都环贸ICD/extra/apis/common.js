import instance from './instance';
const uris = {
    getMallExtentionConfig: 'api/custom/MallExtentionConfig/GetMallExtentionConfig',
    getUserAndMallCard: 'api/custom/Common/GetUserAndMallCard',
    getUserAndMallCard2: 'api/user/user/GetUserAndMallCard',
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
export const getMallExtentionConfig = (data) => {
    return instance(uris.getMallExtentionConfig, data);
};
/**
 * @describe: 获取user信息
 * @user: holmes
 * @date: 2021/12/7
 * @params:
 * @return:
 */
export const getUserAndMallCard = (data) => instance(uris.getUserAndMallCard, data);
/**
 * @describe: 获取user信息 (版本2)
 * @params: {Object} data - 请求参数
 * @params: {boolean} data.noShowLoading - 是否不显示加载状态
 * @return: {Promise} Promise<ApiRes<UserAndMallCard>>
 */
export const getUserAndMallCard2 = (data, config = {}) =>
    instance(uris.getUserAndMallCard2, data, false, {
        apiName: 'getUserAndMallCard2',
        noShowLoading: data?.noShowLoading || config?.noShowLoading,
        isSavePromise: true,
        ...config,
    });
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
export const getModulesByName = (data) => instance(uris.getModulsByName, data, true, { mallIdKey: 'MallID' });
