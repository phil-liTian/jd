import instance from '../instance'
const uri = {
  getProductList: 'api/shopping/Product/GetProductList',
}
/**
 * @describe: 获取商品列表
 * @user: holmes
 * @date: 2022/6/13
 * @params:
 * @return:
 */
export const getProductList = data => {
  const { mallId } = getApp().globalData
  return instance(`${uri.getProductList}?_mid=${mallId}&pi=1&ps=2`, data)
}
