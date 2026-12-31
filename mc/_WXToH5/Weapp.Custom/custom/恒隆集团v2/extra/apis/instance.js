const common = require('../../utils/common.js');
const apiPromises = {};
const instance = function (api, postData = {}, noShowError, options) {
    const { domain: baseUrl, mallId } = getApp().globalData;
    if (options === null || options === void 0 ? void 0 : options.apiName) {
        options.apiName = `${options.apiName}_${mallId}`;
    }
    const promise = (options === null || options === void 0 ? void 0 : options.apiName) && options.isSavePromise && apiPromises[`${options.apiName}${mallId}`]
        ? apiPromises[`${options.apiName}${mallId}`]
        : new Promise(function (resolve, reject) {
            common.invokeAPI(`${baseUrl}${api}`, Object.assign({ [(options === null || options === void 0 ? void 0 : options.mallIdKey) || 'mallId']: mallId }, postData), {
                isShowLoading: typeof (options === null || options === void 0 ? void 0 : options.isShowLoading) === 'boolean' ? options === null || options === void 0 ? void 0 : options.isShowLoading : false,
                successCallback: (res) => {
                    resolve(res);
                },
                errorCallback: (err) => {
                    reject(err);
                    !noShowError && common.showToast(err.e || '网络异常,请重试');
                },
            });
        });
    if (options && options.isSavePromise && options.apiName) {
        const { apiName } = options;
        apiPromises[`${apiName}${mallId}`] = promise;
        //   /* 5000ms后清除 */
        apiPromises[`${apiName}${mallId}timer`] && clearTimeout(apiPromises[`${options.apiName}timer`]);
        apiPromises[`${apiName}${mallId}timer`] = setTimeout(function () {
            apiPromises[`${apiName}${mallId}`] = null;
        }, 2000);
    }
    return promise;
};
export default instance;
