// 引入工具类
import { request } from './request'

// 登录
export function loginByWeixin(data) {
    return request({
        url: 'auth/login_by_weixin',
        data: data
    })
}

//注册
export function regist(data) {
    return request({
        url: 'auth/regist',
        data: data
    })
}

//获取用户信息
export function getUserInfo(data) {
    return request({
        url: 'user/getUserInfo',
        data: data,
        method: 'GET'
    })
}

//获取待使用卡券数量
export function getReadyForUseCount(data) {
    return request({
        url: 'coupon/readyForUseCount',
        data: data,
        method: 'GET'
    })
}

//完善信息
export function finshUserInfo(data) {
    return request({
        url: 'auth/finshUserInfo',
        data: data,
    })
}

//取消订单
export function cancelOrder(data) {
    return request({
        url: 'order/cancelOrder',
        data: data
    })
}

//退款
export function orderRefund(data) {
    return request({
        url: 'order/refund',
        data: data
    })
}

// 首页频道
export function getChannelList(data) {
    return request({
        url: 'indexChannel/getAdvertising',
        data: data,
        method: 'GET'
    })
}

//资讯列表
export function manageNewsInfoList(data) {
    return request({
        url: 'apiManage/manageNewsInfoList',
        data: data
    })
}

//获取服务区详情
export function serviceArea_detail(data) {
    return request({
        url: 'serviceArea/detail',
        data: data,
        method: 'POST'
    })
}

export function serviceArea_serviceTypeList(data) {
    return request({
        url: 'serviceArea/serviceTypeList',
        data: data
    })
}

//获取服务区对应服务项列表
export function serviceArea_serviceShopList(data) {
    return request({
        url: 'serviceArea/mainServiceShopList',
        data: data,
    })
}

//订单列表
export function orderList(data) {
    return request({
        url: 'order/list',
        data: data
    })
}

//订单详情
export function orderDetail(data) {
    return request({
        url: 'order/detail',
        method: 'GET',
        data: data
    })
}

//轮播图
export function getAdvertising(data) {
    return request({
        url: 'advertising/getAdvertising',
        data: data,
        method: 'GET'
    })
}

//广告埋点
export function adAddLog(data) {
    return request({
        url: 'elementClickLog/addLog',
        data: data,
    })
}

//首页服务区列表
export function serviceAreaList(data) {
    return request({
        url: 'serviceArea/list',
        data: data
    })
}

//获取服务下拉列表
export function serviceArea_allServiceTypeList(data) {
    return request({
        url: 'serviceArea/allServiceTypeList',
        method: 'GET',
        data: data
    })
}

//收藏服务区
export function addCollect(data) {
    return request({
        url: 'myCollect/addCollect',
        method: 'POST',
        data: data
    })
}

//获取城市列表
export function allCityList(data) {
    return request({
        url: 'serviceArea/allCityList',
        method: 'GET',
        data: data
    })
}

//所有服务区列表
export function getAllServiceAreaList(data) {
    return request({
        url: 'serviceArea/getAllList',
        method: 'GET',
        data: data
    })
}

//附近/途径服务区
export function getNearOrPassList(data) {
    return request({
        url: 'serviceArea/nearOrPassList',
        data: data
    })
}





//服务区分类数量
export function serviceTypeListSize(data) {
    return request({
        url: 'serviceArea/serviceTypeListSize',
        method: 'GET',
        data: data
    })
}

//取消收藏服务区
export function cancelCollect(data) {
    return request({
        url: 'myCollect/cancelCollect',
        method: 'GET',
        data: data
    })
}

//资讯列表
export function getInformationList(data) {
    return request({
        url: 'informationManage/getInformationList',
        method: 'POST',
        data: data
    })
}

//资讯列表
export function saveOrUpdateMyLoveCar(data) {
    return request({
        url: 'myLoveCar/saveOrUpdateMyLoveCar',
        data: data
    })
}

//我的爱车列表
export function getMyLoveCar(data) {
    return request({
        url: 'myLoveCar/getMyLoveCar',
        method: 'GET',
        data: data
    })
}

//删除爱车
export function delMyLoveCar(data) {
    return request({
        url: 'myLoveCar/delMyLoveCar',
        method: 'GET',
        data: data
    })
}

//爱车详情
export function getMyLoveCarById(data) {
    return request({
        url: 'myLoveCar/getMyLoveCarById',
        method: 'GET',
        data: data
    })
}

//收藏列表
export function listByType(data) {
    return request({
        url: 'myCollect/listByType',
        method: 'POST',
        data: data
    })
}

//资讯列表
export function getOneInformation(data) {
    return request({
        url: 'informationManage/getOneInformation',
        method: 'GET',
        data: data
    })
}

//自定义页面
export function getDiyPageInfo(data) {
    return request({
        url: 'indexChannel/getDiyPageInfo',
        method: 'GET',
        data: data
    })
}

//新增意见反馈
export function feedbackAdd(data) {
    return request({
        url: 'opinionFeedback/add',
        data: data
    })
}

//关于我们、隐私协议
export function getSelectInfo(data) {
    return request({
        url: 'config/getSelectInfo',
        method: 'GET',
        data: data
    })
}

//关于我们、隐私协议
export function getGoodsDetail(data) {
    return request({
        url: 'goods/getGoodsDetail',
        method: 'GET',
        data: data
    })
}

//商城列表
export function shopList(data) {
    return request({
        url: 'serviceAreaShop/shopList',
        method: 'POST',
        data: data
    })
}

//店铺搜索
export function searchGoodsList(data) {
    return request({
        url: 'serviceAreaShop/searchGoodsList',
        method: 'POST',
        data: data
    })
}

//支付
export function orderpay(data) {
    return request({
        url: 'order/pay',
        data: data
    })
}

//下单
export function creatOrder(data) {
    return request({
        url: 'order/creatOrder',
        data: data
    })
}

//商品分类
export function getGoodsClassify(data) {
    return request({
        url: 'goods/getGoodsClassify',
        method: 'GET',
        data: data
    })
}

//商品列表
export function getGoodsList(data) {
    return request({
        url: 'goods/getPageGoodsList',
        method: 'GET',
        data: data
    })
}

//店铺内搜索
export function getGoodsByName(data) {
    return request({
        url: 'goods/getGoodsByName',
        method: 'GET',
        data: data
    })
}

//购物车列表
export function shopCartList(data) {
    return request({
        url: 'goodsShoppingCart/getShoppingCartList',
        method: 'GET',
        data: data
    })
}

//购物车更新商品
export function cartUpdateGoods(data) {
    return request({
        url: 'goodsShoppingCart/addOrUpdateGoods',
        data: data
    })
}

//购物车删除商品
export function deleteGoods(data) {
    return request({
        url: 'goodsShoppingCart/deleteGoods',
        data: data
    })
}

//获取优惠券列表
export function getCouponList(data) {
    return request({
        url: 'coupon/getCouponList',
        method: 'GET',
        data: data
    })
}

//获取当前服务区优惠券
export function getCouponByService(data) {
    return request({
        url: 'coupon/getCouponByService',
        method: 'GET',
        data: data
    })
}

//待领取优惠券数量
export function getCouponCount(data) {
    return request({
        url: 'coupon/getCouponCount',
        method: 'GET',
        data: data
    })
}

//领取优惠券
export function receiveCoupon(data) {
    return request({
        url: 'coupon/receiveCoupon',
        method: 'GET',
        data: data
    })
}

//优惠券详情
export function getWaitingGetDetail(data) {
    return request({
        url: 'coupon/getWaitingGetDetail',
        method: 'GET',
        data: data
    })
}

//优惠券详情未使用
export function getWaitingUseDetail(data) {
    return request({
        url: 'coupon/getWaitingUseDetail',
        method: 'GET',
        data: data
    })
}

//获取当前店铺优惠券
export function getCouponByShop(data) {
    return request({
        url: 'coupon/getCouponByShop',
        method: 'GET',
        data: data
    })
}

//高速列表
export function allExpresswayList(data) {
    return request({
        url: 'serviceArea/allExpresswayList',
        method: 'GET',
        data: data
    })
}


//新增理赔
export function applyClaims(data) {
    return request({
        url: 'applyClaims/add',
        data: data
    })
}

//新增失物
export function lostFoundAdd(data) {
    return request({
        url: 'lostFound/add',
        data: data
    })
}

//失物招领列表
export function lostFoundSelect(data) {
    return request({
        url: 'lostFound/select',
        data: data
    })
}

// 获取头条信息
export function getHighwayConditionsList(data) {
    return request({
        url: 'informationManage/getTrafficInformationList',
        method: 'POST',
        data: data
    })
}
// 景区推荐、住宿餐饮
export function getScenicSpotInformationList(data) {
    return request({
        url: 'informationManage/getScenicSpotInformationList',
        method: 'POST',
        data: data
    })
}

// 获取交投专区列表
export function getTrafficInformationList(data) {
    return request({
        url: 'informationManage/getTrafficInformationList',
        method: 'POST',
        data: data
    })
}

// 获取活动专区列表
export function getActivityList(data) {
    return request({
        url: 'informationManage/activityZoneList',
        method: 'POST',
        data: data
    })
}
// 获取积分列表
export function getMemberScoreDetail(data) {
    return request({
        url: 'user/getMemberScoreDetail',
        method: 'POST',
        data: data
    })
}
