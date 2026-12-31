import instance from "./instance"
const uris = {
  getMallExtentionConfig:
    "api/custom/MallExtentionConfig/GetMallExtentionConfig",
  getUserAndMallCard: "api/custom/Common/GetUserAndMallCard",
  getUserAndMallCard2: "api/user/user/GetUserAndMallCard",
  getFocusPhotos: "api/custom/YDYun/GetFocusPhotos",
  getModulsByName: "api/paas-custom/CustomPage/getModulsByName",
  getMallCardInfo: "api/user/user/GetMallCardInfo",
  getUserMallCardUpCondition: "api/user/User/GetMallCardUpCondition",
  getChosenProductList: "api/shopping/Chosen/GetChosenProductList",
  getChoseCategory: "api/shopping/Chosen/GetChoseCategory",
  getExpandForList: "api/shopping/product/GetExpandForList",
  getUserBalance: "api/user/LT/Customer/GetBalanceYch", // 员工余额
  getUserAuthcode: "api/user/LT/Customer/GetAuthcodeYch", // 员工二维码
  getMyCouponCount: "api/user/Coupon/GetMyCouponCount", // 优惠券数量
  getGrowthValueList: "api/user/User/GetGrowthValueHistory", // 成长值明细列表
  getGrowthValueCondition: "api/user/User/GetGrowthValueCondition", // 成长值等级
  getWeatherInfo: "api/msg2/lbs/map/city/adCode", // 天气信息
}
/**
 * @describe: 通过后台配置的key获取配置 http://custom.mp-t.mallcoo.cn/MallExtentionConfig/Edit?mallID=10653
 * @user: holmes
 * @date: 2021/9/18
 * @params:
 * @return:
 */
export const getMallExtentionConfig = (data, config = {}) => {
  return instance(uris.getMallExtentionConfig, data, true, config)
}
/**
 * @describe: 获取user信息
 * @user: holmes
 * @date: 2021/12/7
 * @params:
 * @return:
 */
export const getUserAndMallCard = (data, config = {}) =>
  instance(
    uris.getUserAndMallCard,
    data,
    false,
    Object.assign(
      {
        apiName: "getUserAndMallCard",
        isSavePromise: true,
        noShowLoading:
          (data === null || data === void 0 ? void 0 : data.noShowLoading) ||
          (config === null || config === void 0
            ? void 0
            : config.noShowLoading),
      },
      config,
    ),
  )
export const getUserAndMallCard2 = (data, config = {}) =>
  instance(
    uris.getUserAndMallCard2,
    data,
    false,
    Object.assign(
      {
        apiName: "getUserAndMallCard2",
        noShowLoading:
          (data === null || data === void 0 ? void 0 : data.noShowLoading) ||
          (config === null || config === void 0
            ? void 0
            : config.noShowLoading),
        isSavePromise: true,
      },
      config,
    ),
  )
export const getMallCardInfo = (data, config = {}) =>
  instance(
    uris.getMallCardInfo,
    data,
    false,
    Object.assign(
      {
        apiName: "getMallCardInfo",
        noShowLoading:
          (data === null || data === void 0 ? void 0 : data.noShowLoading) ||
          (config === null || config === void 0
            ? void 0
            : config.noShowLoading),
        isSavePromise: true,
      },
      config,
    ),
  )
export const getUserMallCardUpCondition = data => {
  return instance(uris.getUserMallCardUpCondition, data)
}

// 精品推荐产品列表
export const getChosenProductList = (data, config = {}) =>
  instance(
    uris.getChosenProductList,
    data,
    false,
    Object.assign(
      {
        apiName: "getChosenProductList",
        isSavePromise: true,
        noShowLoading:
          (data === null || data === void 0 ? void 0 : data.noShowLoading) ||
          (config === null || config === void 0
            ? void 0
            : config.noShowLoading),
      },
      config,
    ),
  )

// 精品推荐产品列表-详情
export const getExpandForList = (data, config = {}) =>
  instance(
    uris.getExpandForList,
    data,
    false,
    Object.assign(
      {
        apiName: "getExpandForList",
        isSavePromise: true,
        noShowLoading:
          (data === null || data === void 0 ? void 0 : data.noShowLoading) ||
          (config === null || config === void 0
            ? void 0
            : config.noShowLoading),
      },
      config,
    ),
  )

// 精品推荐产品列表-分类
export const getChoseCategory = (data, config = {}) =>
  instance(
    uris.getChoseCategory + `?mallId=${data.MallId}`,
    {},
    false,
    Object.assign(
      {
        apiName: "getChoseCategory",
        isSavePromise: true,
        noShowLoading:
          (data === null || data === void 0 ? void 0 : data.noShowLoading) ||
          (config === null || config === void 0
            ? void 0
            : config.noShowLoading),
      },
      config,
    ),
  )

// 成长值等级
export const getGrowthValueCondition = (data, config = {}) =>
  instance(
    uris.getGrowthValueCondition,
    data,
    false,
    Object.assign(
      {
        apiName: "getGrowthValueCondition",
        isSavePromise: false,
        noShowLoading:
          (data === null || data === void 0 ? void 0 : data.noShowLoading) ||
          (config === null || config === void 0
            ? void 0
            : config.noShowLoading),
      },
      config,
    ),
  )

// 成长值明细列表
export const getGrowthValueList = (data, config = {}) =>
  instance(
    uris.getGrowthValueList,
    data,
    false,
    Object.assign(
      {
        apiName: "getGrowthValueList",
        isSavePromise: false,
        noShowLoading:
          (data === null || data === void 0 ? void 0 : data.noShowLoading) ||
          (config === null || config === void 0
            ? void 0
            : config.noShowLoading),
      },
      config,
    ),
  )

// 员工余额
export const getUserBalance = (data, config = {}) =>
  instance(
    uris.getUserBalance,
    data,
    false,
    Object.assign(
      {
        apiName: "getUserBalance",
        isSavePromise: true,
        noShowLoading:
          (data === null || data === void 0 ? void 0 : data.noShowLoading) ||
          (config === null || config === void 0
            ? void 0
            : config.noShowLoading),
      },
      config,
    ),
  )

// 员工二维码
export const getUserAuthcode = (data, config = {}) =>
  instance(
    uris.getUserAuthcode,
    data,
    false,
    Object.assign(
      {
        apiName: "getUserAuthcode",
        isSavePromise: false,
        noShowLoading:
          (data === null || data === void 0 ? void 0 : data.noShowLoading) ||
          (config === null || config === void 0
            ? void 0
            : config.noShowLoading),
      },
      config,
    ),
  )

// 获取优惠券数量
export const getMyCouponCount = (data, config = {}) =>
  instance(
    uris.getMyCouponCount,
    data,
    false,
    Object.assign(
      {
        apiName: "getMyCouponCount",
        isSavePromise: true,
        noShowLoading:
          (data === null || data === void 0 ? void 0 : data.noShowLoading) ||
          (config === null || config === void 0
            ? void 0
            : config.noShowLoading),
      },
      config,
    ),
  )

/**
 * @describe: 获取定制功能轮播图管理
 * @user: holmes
 * @date: 2022/6/8
 * @params:
 * @return:
 */
export const getFocusPhotos = function(data) {
  return instance(uris.getFocusPhotos, data, true, { mallIdKey: "MallID" })
}

/**
 * @describe: 获取天气信息
 * @user: weather
 * @date: 2026/1/20
 * @params:
 * @return:
 */
export const getWeatherInfo = (data, config = {}) =>
  instance(
    uris.getWeatherInfo,
    data,
    false,
    Object.assign(
      {
        apiName: "getWeatherInfo",
        isSavePromise: true,
        noShowLoading: true,
      },
      config,
    ),
  )

/**
 * @describe:
 * @user: holmes 自定义素材
 * @date: 2022/11/14
 * @return:
 * @param { Object } data
 */
export const getModulesByName = (data, config = {}) =>
  instance(
    uris.getModulsByName,
    data,
    true,
    Object.assign(
      {
        mallIdKey: "MallID",
        isSavePromise: true,
        apiName: `getModulesByName_${data.templateName}_${data.configNo}`,
      },
      config,
    ),
  )
