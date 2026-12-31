import instance from './instance'

const urls = {
  getFirstCategoryList: 'Promotion/GetListIndex?_type=3',
  getProIndexList: 'Promotion/GetProIndexList?_type=3',
}

/**
 * @describe: 获取活动第一级分类
 * @user: holmes
 * @date: 2022/7/7
 * @params:
 * @return:
 */
export const getFirstCategoryList = data => instance(urls.getFirstCategoryList, data, false, {
  baseUrl: getApp().globalData.ApiRootUrl_Hui,
})
/**
 * @describe: 获取活动列表
 * @user: holmes
 * @date: 2022/7/7
 * @params:
 * @return:
 */
export const getProIndexList = data => instance(urls.getProIndexList, data, false, {
  baseUrl: getApp().globalData.ApiRootUrl_Hui,
})
