import instance from './instance'

// 获取商品瀑布流列表
export const getProductList = data => {
  const { mallId } = getApp().globalData
  return instance(`api/shopping/Product/GetProductList?_mid=${mallId}`, data, false, {
    noShowLoading: true,
    mallIdKey: '_mid',
  })
}

// 获取商品积分/现金价格（活动价）
export const getPointsCash = data => {
  return instance('api/shopping/product/GetPointsCash', data, false, {
    noShowLoading: true,
    mallIdKey: 'mallId',
  })
}
