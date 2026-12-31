const common = require('../../utils/common.js');
const apiPromises = {};
function isCustomV3ApiRes(apiRes) {
    return typeof apiRes.d === 'object' && apiRes.d !== null && 'bizCode' in apiRes.d;
}
function getErrorMessage(apiRes) {
    if (isCustomV3ApiRes(apiRes)) {
        const customRes = apiRes;
        return customRes.d.msg;
    }
    else {
        return apiRes.e;
    }
}
const instance = function (api, postData = {}, noShowError, options) {
    const { domain: baseUrl, mallId } = getApp().globalData;
    const promise = (options === null || options === void 0 ? void 0 : options.apiName) && options.isSavePromise && apiPromises[options.apiName]
        ? apiPromises[options.apiName]
        : new Promise(function (resolve, reject) {
            common.invokeAPI(`${baseUrl}${api}`, Object.assign({ [(options === null || options === void 0 ? void 0 : options.mallIdKey) || 'mallId']: mallId }, postData), {
                isShowLoading: true,
                successCallback: (res) => {
                    resolve(res);
                    const error = getErrorMessage(res);
                    if (error) {
                        setTimeout(() => {
                            !noShowError && common.showToast(error || '网络异常,请重试');
                        }, 500);
                    }
                },
                errorCallback: (err) => {
                    reject(err);
                    setTimeout(() => {
                        !noShowError && common.showToast(err.e || '网络异常,请重试', false, 2500);
                    }, 500);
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
        }, 2000);
    }
    return promise;
};
export default instance;
