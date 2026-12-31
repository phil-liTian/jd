import instance from '../instance'
const uri = {
  getListMallCategory: 'api/home/shop/GetListMallCategory',
}
/**
 * @describe: 获取店铺分类
 * @user: holmes
 * @date: 2022/4/22
 * @params:
 * @return:
 */

export const getListMallCategory = (data, config = {}) => instance(uri.getListMallCategory, data, false, {
  ...config,
  noShowLoading: true,
})
