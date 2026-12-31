const common = require('../../utils/common.js');
const apiPromises = {};
const instance = function (api, postData = {}, noShowError, options) {
    const { domain: baseUrl, mallId } = getApp().globalData;
    const promise = (options === null || options === void 0 ? void 0 : options.apiName) && options.isSavePromise && apiPromises[options.apiName]
        ? apiPromises[options.apiName]
        : new Promise(function (resolve, reject) {
            common.invokeAPI(`${baseUrl}${api}`, Object.assign({ [(options === null || options === void 0 ? void 0 : options.mallIdKey) || 'mallId']: mallId }, postData), {
                isShowLoading: true,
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
        apiPromises[apiName] = promise;
        //   /* 5000ms后清除 */
        apiPromises[`${apiName}timer`] && clearTimeout(apiPromises[`${options.apiName}timer`]);
        apiPromises[`${apiName}timer`] = setTimeout(function () {
            apiPromises[apiName] = null;
        }, 5000);
    }
    return promise;
};
export default instance;
