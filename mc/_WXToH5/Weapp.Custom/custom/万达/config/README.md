# 定制 万达 项目
* 定制积分商城小程序，小程序首页改为积分商城首页

## 万达测试小程序 app.json 释放 shopping 分包；
"views/shopping/home/index",
"views/shopping/user/shoppingcart/index",
"views/shopping/product/categorylist/index",
"views/shopping/product/detail/detail",
"views/shopping/product/list/list",
"views/shopping/chosen/list/list",
"views/shopping/order/confirm/index",
"views/shopping/order/list/index",
"views/shopping/order/detail/index",
"views/shopping/order/payresult/result",
"views/shopping/order/applyrefund/index",
"views/shopping/order/applyrefunddetail/index",
"views/shopping/order/logistics/index",
"views/shopping/address/add/index",
"views/shopping/address/manage/index",
"views/shopping/searchresult/list"

## 万达测试小程序 app.js 文件 写死 homepageurl 

    this.globalData.callbackurl1 = domain + 'a/shopping/' + _mallid //默认成功跳转地址
    this.globalData.homePageUrl = domain + 'a/shopping/' + _mallid
    
## 万达广场 商城数据

{"citys":[{"city":"上海","malls":[{"mallName":"万达广场（上海宝山店）","mallId":11421,"Location":{"longitude":121.453539,"latitude":31.330102}},{"mallName":"万达广场（上海宝山店）","mallId":11422,"Location":{"longitude":121.32986,"latitude":31.245854}}]}],"count":2}

## // 底部按钮 改成 3 个 shopping/home/index.wxss 打包后修改
.mallTabBar .tabs .tab-item {
  float: left;
  color: #666666;
  width: 33.3%;
  text-align: center; }