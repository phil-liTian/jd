/**
 * 商户配置相关API接口定义
 * 该文件定义了shoplist.js中使用的所有API接口
 */

const ShopConfigAPI = {
  // 商户展示配置相关接口
  UpdateShopShowSetting: {
    url: '/ShopConfig/UpdateShopShowSetting',
    method: 'POST',
    apiUrl: 'MallConfig/UpdateShopShowSetting',
  },

  ShopListPage: {
    url: '/ShopConfig/ShopListPage',
    method: 'POST',
    apiUrl: 'ShopConfig/GetShowShopList',
  },

  UpdateShopShow: {
    url: '/ShopConfig/UpdateShopShow',
    method: 'POST',
    apiUrl: 'ShopConfig/AddOrUpdateShopShow',
  },

  UpdateMallBrokerageScale: {
    url: '/ShopConfig/UpdateMallBrokerageScale',
    method: 'POST',
    apiUrl: 'ShopConfig/UpdateMallBrokerageScale',
  },

  UpdProductChangeOnSale: {
    url: '/ShopConfig/UpdProductChangeOnSale',
    method: 'POST',
    apiUrl: 'ShopConfig/UpdProductChangeOnSale',
  },

  UpdQwKfStatus: {
    url: '/ShopConfig/UpdQwKfStatus',
    method: 'POST',
    apiUrl: 'ShopConfig/UpdQwKfStatus',
  },

  UpdQwKfID: {
    url: '/ShopConfig/UpdQwKfID',
    method: 'POST',
    apiUrl: 'ShopConfig/UpdQwKfID',
  },

  UpdWxExpressStatus: {
    url: '/ShopConfig/UpdWxExpressStatus',
    method: 'POST',
    apiUrl: 'ShopConfig/UpdWxExpressStatus',
  },

  UpdWxExpressConfig: {
    url: '/ShopConfig/UpdWxExpressConfig',
    method: 'POST',
    apiUrl: 'ShopConfig/UpdWxExpressConfig',
  },

  BatchUpdateSettings: {
    url: '/ShopConfig/BatchUpdateSettings',
    method: 'POST',
    apiUrl: 'ShopConfig/BatchUpdateSettings',
  },

  ExportShopList: {
    url: '/ShopConfig/ExportShopList',
    method: 'POST',
    apiUrl: 'ShopConfig/ExportShopList',
  },

  // 商户入驻相关接口
  ShopSettleIn: {
    url: '/MallShop/ShopSettleIn',
    method: 'POST',
    apiUrl: null, // 该接口在控制器中直接处理，未调用外部API
  },

  GetECShops: {
    url: '/MallShop/GetECShops',
    method: 'POST',
    apiUrl: 'MallShop/GetECShops?mallID={0}',
  },

  // 商场楼层相关接口
  GetMallFloors: {
    url: '/MallConfig/GetMallFloors',
    method: 'GET',
    apiUrl: 'MallConfig/GetMallFloors',
  },

  // 微信物流助手相关接口
  WxMiniExpressConfig_GetList: {
    url: '/WxMiniExpressConfig/GetList',
    method: 'POST',
    apiUrl: 'WxMiniExpressConfig/GetList',
  },
}
