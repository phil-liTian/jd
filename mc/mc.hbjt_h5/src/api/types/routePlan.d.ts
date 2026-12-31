/*
 * @Author: phil
 * @Date: 2025-05-21 13:14:17
 */
interface ILocation {
	lng: number;
	lat: number;
}

export interface RoutePlanParams {
	mallId?: string; // 商场id
	startLoc: ILocation; // 起点
	endLoc: ILocation; // 终点
	wayPoints?: ILocation[]; // 途经点
	searchType: number;
	// 1 | 2 | 3 | 4 | 5 | 6; // 1: 服务区 2: 收费站 3: 加油站 4: 充电站 5: 省内天气 6: 省内景区
}

export interface WeatherParams {
	mallId?: string; // 商场id
	adCodes: number[]; // 区域编码
	queryType: 1 | 2; // 1: 实时天气 2: 预报天气
	forecastDays?: number; // 预报天数
	weatherType?: 1 | 2 | 3 | 4; // 1：恶劣天气，2：雨天 3：大风 4：雾
}

