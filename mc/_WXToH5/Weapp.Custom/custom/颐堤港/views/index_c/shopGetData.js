import {
  getCustomShopList,
  getCustomShopListPage,
  getShopListByIds,
  getCustomProductList,
  getProductByShopIds,
  getNewProductByIds,
  getHotProductByIds,
  getExpandForList
} from './api'
import common from '../../utils/common'


/**
 * @describe 获取定制后台配置的店铺数据
 * @user holmes
 * @date 2023/6/15
 * @return { Promise<void> }
 * @param { object } params 请求参数
 * @param { boolean } clearList 是否清除列表数据
 */
export async function getShopList (params, clearList, source) {
  const api = params.resource === 'in' ? getCustomShopListPage : getCustomShopList
  // 发送请求，获取后台商铺数据列表
  const res = await api({
    ...params,
  })
  // 判断bizCode是否存在，是则返回空列表
  if (!res.d.bizCode) {
    return []
  }
  // 获取商铺总数和商铺列表
  const {totalCount, data: l} = res.d.data

  // 如果不清除原始列表数据，则将新内容追加到原始列表后
  // 如果清除后，则只显示新的内容
  const currentList = clearList ? [] : this.data.list

  // 将数据属性加上列表索引
  // 需要遍历数据，返回一个新地列表，其中listIndex为该项在总列表中的位置
  const {mallId, domain} = getApp().globalData
  const list = l?.map((n, i) => ({
    ...n,
    listIndex: i + currentList.length,
    moreData: {},
    url: `${domain}a/shopping/${mallId}/product/list?parentName=${n.shopName}&shopID=${n.shopID}`,
  }))
  // 将新的数据列表合并到原始列表之后，并更新对应的isAll属性
  const resList = currentList.concat(list)
  this.setData({
    list: resList,
    isAll: resList.length === totalCount,
  })

  // 获取更多的商铺数据
  if (list.length > 0) getMoreShopData.call(this, list, params.type, source)
}

/**
 * @describe 获取更多商店的数据
 * @param list {Array} 参数中的需要查询的商店 ID 列表
 * @param type {Number} 需要查询的对象类型（1 表示商店，2 表示商品）
 * @return void
 * @user holmes
 * @date 2023/6/15
 */
function getMoreShopData (list, type, source) {
  const api = (type === 1 || source === 'selectShop') ? getShopListByIds : getProductByShopIds
  api({
    ShopIDList: list.map((n) => n.shopID),
  }).then((res) => {
    if (!res.d) {
      return
    }
    let data = {}
    const {mallId, domain} = getApp().globalData
    res.d?.forEach((n, i) => {
      n.ProductList?.forEach(item => {
        item.url = `${domain}a/shopping/${mallId}/product/detail?id=${item.ProductID}`
      })
      const listIndex = list[i].listIndex
      data[`list[${listIndex}].moreData`] = n
    })
    this.setData(data)
  })
}


/**
 * 获取产品列表
 * @async
 * @function getProductList
 * @param {Object} params - 参数对象
 * @param {string} params.type - 产品类型
 * @returns {Array} - 产品列表
 */
export async function getProductList ({type, pageSize}) {
  const res = await getCustomProductList({
    type,
    pageIndex: 1,
    pageSize: pageSize,
  })
  if (!res.d.bizCode) {
    return []
  }
  const {data: list} = res.d.data

  getMoreProductData.call(this, list, {type, pageSize})
}

/**
 * @describe: 获取标准的数据
 * @user: holmes
 * @date: `2023/6/15`
 * @return:
 * @param list [Array]
 * @param type [Number]
 */

function getMoreProductData (list, {type, pageSize}) {
  const api = type === 1 ? getHotProductByIds : getNewProductByIds
  api({
    ProductIDList: list.map(n => n.productID),
    pageSize,
  }).then(res => {
    if (!res.d) {
      return
    }
    const {mallId, domain} = getApp().globalData
    this.setData({
      list: res.d?.map((n, i) => ({
        ...n,
        ...list[i],
        SellingPoints: n.SellingPoints ? n.SellingPoints : '',
        url: `${domain}a/shopping/${mallId}/product/detail?id=${n.ProductID}&sid=${n.ShopID}`,
      })),
    })
    getDiscountInfo.call(this, this.data.list)
  })
}

function getDiscountInfo (list) {
  getExpandForList({ProductIds: list.map(n => n.ProductID)}).then(res => {
    if (!res.d) {
      return
    }
    const {ProductLabelList, ProductPreSaleList, ProductPriceList, ProductStoreList} = res.d
    // let data = list
    /* 标签 */
    ProductLabelList.forEach(n => {
      const labelUrl = common.formatImgUrl(n.LabelUrl, undefined, undefined, 0, 100, 'png')
      const fundIndex = list.findIndex(m => m.ProductID === n.ItemID)
      if (fundIndex !== -1) {
        list[fundIndex].goodsLable = labelUrl
      }
    })
    /* 预售 */
    ProductPreSaleList.forEach(n => {
      const fundIndex = list.findIndex(m => m.ProductID === n.ItemID)
      if (fundIndex !== -1) {
        list[fundIndex].showExtantLabel = true
      }
    })
    /* 价格 */
    ProductPriceList.forEach(n => {
      list.forEach((m) => {
        if (m.ProductID === n.ProductId) {
          m.PromotionTypeList = n.PromotionTypeList?.map(n => n.PromotionName)
          if (n.ActivityPrice) {
            m.Price = n.ActivityPrice?.Price
            m.Points = n.ActivityPrice?.Points
          }
        }
      })

    })
    /* 有无库存 */
    ProductStoreList.forEach(n => {
      const fundIndex = list.findIndex(m => m.ProductID === n.ItemID)
      if (fundIndex !== -1) {
        list[fundIndex].showExtSaleOut = n.HaveStore
      }
    })
    this.setData({list: list})
  })
}
