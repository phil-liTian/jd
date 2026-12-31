/*
 * @Author: phil
 * @Date: 2025-06-11 18:17:40
 */
import {
	getCityWeather,
	getDictList,
	getLocation
} from './config/weatherQuery';
import { http } from '.';

// 查询地区列表
const requestGetDistrictList = () => {
	return http[getDictList.method]({
		url: getDictList.url
	});
};

const requestGetAdcodeByLatlng = (params) => {
	return http[getLocation.method]({
		url: getLocation.url,
		params
	});
};

const requestGetCityWeather = (params) => {
	return http[getCityWeather.method]({
		url: getCityWeather.url,
		params
	});
};

export default {
	name: 'weatherQuery',
	requestGetDistrictList,
	requestGetAdcodeByLatlng,
	requestGetCityWeather
};
