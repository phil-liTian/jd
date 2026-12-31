# 定制 银泰电商 项目
* 定制积分商城小程序，小程序首页改为积分商城首页

## 银泰电商小程序 app.json 释放 shopping 分包；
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

## 银泰电商小程序 app.js 文件 写死 homepageurl 

    this.globalData.callbackurl1 = domain + 'a/shopping/' + _mallid //默认成功跳转地址
    this.globalData.homePageUrl = domain + 'a/shopping/' + _mallid
    
## 银泰电商 商城数据

{"citys":[{"city":"哈尔滨","malls":[{"mallName":"哈尔滨银泰城","mallId":11198,"Location":{"longitude":126.545546,"latitude":45.746955}}]},  {"city":"淄博","malls":[{"mallName":"淄博银泰城","mallId":11194,"Location":{"longitude":118.039506,"latitude":36.854802}}]},  {"city":"杭州","malls":[{"mallName":"临平银泰城","mallId":11115,"Location":{"longitude":120.309035,"latitude":30.41109}}]},  {"city":"杭州","malls":[{"mallName":"西溪银泰城","mallId":11117,"Location":{"longitude":120.082261,"latitude":30.299161}}]},  {"city":"温州","malls":[{"mallName":"苍南银泰城","mallId":11202,"Location":{"longitude":120.433029,"latitude":27.515015}}]},   {"city":"温州","malls":[{"mallName":"平阳银泰城","mallId":11204,"Location":{"longitude":120.573291,"latitude":27.608373}}]}, {"city":"宁波","malls":[{"mallName":"奉化银泰城","mallId":11213,"Location":{"longitude":121.419208,"latitude":29.669669}}]},  {"city":"宁波","malls":[{"mallName":"北仑银泰城","mallId":11196,"Location":{"longitude":121.83809,"latitude":29.901815}}]},  {"city":"宁波","malls":[{"mallName":"宁波东银泰城","mallId":11209,"Location":{"longitude":121.6273,"latitude":29.859818}}]}, {"city":"昆明","malls":[{"mallName":"云南茶马花街","mallId":11263,"Location":{"longitude":102.625048,"latitude":24.99046}}]},  {"city":"台州","malls":[{"mallName":"台州银泰城","mallId":10863,"Location":{"longitude":121.148054,"latitude":28.861107}}]}],  "count":11}
