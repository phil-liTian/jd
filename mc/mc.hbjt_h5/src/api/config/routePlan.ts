/*
 * @Author: phil
 * @Date: 2025-05-20 15:46:34
 */
// 路径规划
export const routePlan = {
	url: '/lbs/map/route/plan',
	method: 'post',
	author: 'penghaiqing3'
};

// 获取天气
export const getWeather = {
	url: '/lbs/weather/query',
	method: 'post',
	author: 'penghaiqing3'
};

// 获取服务区列表
export const getServiceList = {
	url: '/area/getServiceAreaPage',
	method: 'post',
	author: 'liupeng335'
};

// 获取湖北省全部高速列表
export const getHighwayList = {
	url: '/area/getHighwayList',
	method: 'post',
	author: 'liupeng335'
};

// 获取景区和服务区列表数据
export const getAreaList = {
	url: '/area/getAreaPage',
	method: 'post',
	author: 'liupeng335'
};

// 搜索服务区数据
export const suggestion = {
	url: '/lbs/map/suggestion',
	method: 'post',
	author: 'liupeng335'
};

// 查询地点详情
export const getDetail = {
	url: '/area/getDetail',
	method: 'post',
	author: 'liupeng335'
};

// 获取城市列表
export const getCityList = {
	url: '/area/getCityList',
	method: 'post',
	author: 'liupeng335'
};

// 获取商户列表
export const getByServiceList = {
	url: '/shop/getByServiceId',
	method: 'post',
	author: 'wanxuefeng'
};
// 获取反向服务区地点详情
export const getSwitchArea = {
	url: '/area/switchArea ',
	method: 'post',
	author: 'liupeng'
};
// 获取充电站信息
export const getStationsInfoPage = {
	url: '/area/getStationsInfoPage ',
	method: 'post',
	author: 'dongshiyou'
};

// 获取加油站信息
export const getPartnerInfo = {
	url: '/area/queryPartnerStationInfo',
	method: 'post',
	author: 'liupeng'
};

export const getWxConfig = {
	url: 'api/home/MP/GetWxConfig',
	method: 'post',
	author: 'qubo16'
};
//店铺详情
export const getShopInfo = {
	url: '/shop/getShopInfo',
	method: 'post',
	author: 'wanxuefeng'
};
