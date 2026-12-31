/*
 * @Author: phil
 * @Date: 2025-05-20 15:45:11
 */
import { http } from '.';
import {
	routePlan,
	getWeather,
	getServiceList,
	getHighwayList,
	getAreaList,
	suggestion,
	getDetail,
	getCityList,
	getByServiceList,
	getSwitchArea,
	getStationsInfoPage,
	getPartnerInfo,
	getShopInfo
} from './config/routePlan';
import type { RoutePlanParams, WeatherParams } from './types/routePlan';

// 获取路径规划信息
const requestGetRoutePlan = (params: RoutePlanParams) => {
	return http[routePlan.method]({
		url: routePlan.url,
		params
	});
};

// 获取天气信息
export const requestGetWeather = (params: WeatherParams) => {
	return http[getWeather.method]({
		url: getWeather.url,
		params
	});
};

// 获取服务区列表数据
export const requestGetServiceList = (params) => {
	return http[getServiceList.method]({
		url: getServiceList.url,
		params
	});
};

export const requestGetHighwayList = (params) => {
	return http[getHighwayList.method]({
		url: getHighwayList.url,
		params
	});
};

// 获取收费站和景区列表数据
export const requestGetAreaList = (params) => {
	return http[getAreaList.method]({
		url: getAreaList.url,
		params
	});
};

// 搜索服务区数据
export const requestGetSuggestionList = (params) => {
	return http[suggestion.method]({
		url: suggestion.url,
		params
	});
};

// 查询地点详情
export const requestGetDetail = (params) => {
	return http[getDetail.method]({
		url: getDetail.url,
		params
	});
};

// 获取城市列表
export const requestGetCityList = (params) => {
	return http[getCityList.method]({
		url: getCityList.url,
		params
	});
};

// 获取商户列表
export const requestPostShopList = (params) => {
	return http[getByServiceList.method]({
		url: getByServiceList.url,
		params
	});
};
// 获取商户详情
export const requestPostGetShopInfo = (params) => {
	return http[getShopInfo.method]({
		url: getShopInfo.url,
		params
	});
};
// 获取反向服务区地点详情
export const requestPostSwitchArea = (params) => {
	return http[getSwitchArea.method]({
		url: getSwitchArea.url,
		params
	});
};

// 获取充电站信息
export const requestPostStationsInfo = (params) => {
	return http[getStationsInfoPage.method]({
		url: getStationsInfoPage.url,
		params
	});
};
// 获取加油站信息
export const requestPostPartnerInfo = (params) => {
	return http[getPartnerInfo.method]({
		url: getPartnerInfo.url,
		params
	});
};
// 获取行政区列表

// 路线规划
export default {
	name: 'lbsRequest',
	requestGetRoutePlan,
	requestGetWeather,
	requestGetServiceList,
	requestGetHighwayList,
	requestGetAreaList,
	requestGetSuggestionList,
	requestGetDetail,
	requestGetCityList,
	requestPostShopList,
	requestPostSwitchArea,
	requestPostStationsInfo,
	requestPostPartnerInfo,
	requestPostGetShopInfo
};
