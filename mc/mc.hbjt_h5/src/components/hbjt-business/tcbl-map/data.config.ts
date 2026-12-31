/*
 * @Author: phil
 * @Date: 2025-05-13 21:01:39
 */

import { weatherMap } from '@/utils/weatherMap';
import { IInfoWindowType, type IInfoWindowMap } from './utils/infowindow';

export enum IFuncType {
	SERVICE = 'service',
	TOLLBOOTH = 'tollBooth',
	GASSTATION = 'gasStation',
	CHARGINGSTATION = 'chargingStation',
	EMERGENCY_RESCUE = 'emergencyRescue',
	CUSTOMER_SERVICE = 'customerService',
	WEATHER_QUERY = 'weatherQuery',
	TRAFFIC_INFO = 'trafficInfo',
	ETC_SERVICE = 'etcService'
}

interface SiderBarItem {
	name: string;
	code: IInfoWindowType;
	color: string;
	icon: string;
}

// 常用功能
interface CommItem {
	name: string;
	code: string;
	icon: string;
	color?: string;
}

// tab切换列表
interface TabItem {
	name: string;
	code: string;
}

export const ISearchTypeMap: IInfoWindowMap = {
	[IInfoWindowType.SERVICE]: 1,
	[IInfoWindowType.TOLLBOOTH]: 2,
	[IInfoWindowType.GASSTATION]: 3,
	[IInfoWindowType.CHARGINGSTATION]: 4,
	[IInfoWindowType.WEATHER]: 5,
	[IInfoWindowType.SCENICSPOTS]: 6,
	[IInfoWindowType.RESTAURANT]: 7,
	[IInfoWindowType.HOTEL]: 8,
	[IInfoWindowType.SUPERMARKET]: 9
};

// 侧边栏列表
export const SiderBarList: SiderBarItem[] = [
	{
		name: '服务区',
		code: IInfoWindowType.SERVICE,
		icon: 'icon-fuwuqu',
		color: '#1C58A2'
	},
	{
		name: '收费站',
		code: IInfoWindowType.TOLLBOOTH,
		color: '#FF661A',
		icon: 'icon-shoufeizhan'
	},
	{
		name: '加油站',
		code: IInfoWindowType.GASSTATION,
		color: '#0CA88D',
		icon: 'icon-jiayou'
	},
	{
		name: '充电站',
		code: IInfoWindowType.CHARGINGSTATION,
		color: '#0CA88D',
		icon: 'icon-chongdian'
	},
	{
		name: '天气',
		code: IInfoWindowType.WEATHER,
		color: '#3777DB',
		icon: 'icon-tianqi'
	},
	{
		name: '景区',
		code: IInfoWindowType.SCENICSPOTS,
		color: '#AA5A21',
		icon: 'icon-jingqu'
	}
];

// 常用功能
export const CommList: CommItem[] = [
	{
		name: '服务区',
		code: IFuncType.SERVICE,
		icon: 'icon-fuwuqu'
		// color: ''
	},
	{
		name: '应急救援',
		code: IFuncType.EMERGENCY_RESCUE,
		icon: 'icon-jiuyuan',
		color: '#d45e57'
	},
	{
		name: '客服服务',
		code: IFuncType.CUSTOMER_SERVICE,
		icon: 'icon-kefu'
	},
	{
		name: '天气查询',
		code: IFuncType.WEATHER_QUERY,
		icon: 'icon-tianqi',
		color: '#2e579d'
	},
	{
		name: '路况信息',
		code: IFuncType.TRAFFIC_INFO,
		icon: 'icon-xinhaodeng'
	},
	{
		name: 'ETC服务',
		code: IFuncType.ETC_SERVICE,
		icon: 'icon-ETC',
		color: '#f8d247'
	}
	// {
	// 	name: '高速加油',
	// 	code: IFuncType.GASSTATION,
	// 	icon: 'icon-jiayou'
	// },
	// {
	// 	name: '高速充电',
	// 	code: IFuncType.CHARGINGSTATION,
	// 	icon: 'icon-chongdian'
	// }
];

export const initTabList: (
	code: IInfoWindowType,
	dataList: any[]
) => TabItem[] = (code, dataList) => {
	let tabList: { name: string; code: string; type?: number }[] = [];
	const all = dataList.length;

	if (code === IInfoWindowType.WEATHER) {
		let badCount = 0;
		let sunnyCount = 0;
		let cloudyCount = 0;
		let overcastCount = 0;
		let snowCount = 0;
		let rainCount = 0;
		let otherCount = 0;
		if (all > 0) {
			dataList.forEach((item) => {
				console.log('item', item);
				if (weatherMap[item?.infos?.weather]?.isBad) {
					badCount++;
				}

				switch (weatherMap[item?.infos?.weather]?.type) {
					case 1:
						// 晴天
						sunnyCount++;
						break;
					case 2:
						// 多云
						cloudyCount++;
						break;
					case 3:
						// 阴
						overcastCount++;
						break;
					case 4:
						// 雨天
						rainCount++;
						break;
					case 5:
						// 雪天
						snowCount++;
						break;
					default:
						// 其他
						otherCount++;
						break;
				}
			});
		}

		tabList = [
			{
				name: getName(all, '全部'),
				code: 'all'
			},
			{
				name: getName(badCount, '恶劣天气'),
				code: 'bad'
			},
			{
				name: getName(sunnyCount, '晴天'),
				code: '1'
			},
			{
				name: getName(cloudyCount, '多云'),
				code: '2'
			},
			{
				name: getName(overcastCount, '阴'),
				code: '3'
			},
			{
				name: getName(rainCount, '雨天'),
				code: '4'
			},
			{
				name: getName(snowCount, '雪天'),
				code: '5'
			},
			{
				name: getName(otherCount, '其他'),
				code: '6'
			}
		];
	}

	if (code === IInfoWindowType.SERVICE) {
		let gasStationCount = 0;
		let chargingStationCount = 0;
		let restaurantCount = 0;
		let accommodationCount = 0;
		let supermarketCount = 0;
		if (all > 0) {
			dataList.forEach((item) => {
				if (item?.hasChargePile) {
					chargingStationCount++;
				}
				if (item?.hasOilStation) {
					gasStationCount++;
				}
				if (item?.hasCatering) {
					restaurantCount++;
				}
				if (item?.hasGuestRoom) {
					accommodationCount++;
				}
				if (item?.hasConvenienceStore) {
					supermarketCount++;
				}
			});
		}

		tabList = [
			{
				name: getName(all, '全部'),
				code: 'all'
			},
			{
				name: getName(gasStationCount, '加油站'),
				code: 'hasOilStation'
			},
			{
				name: getName(chargingStationCount, '充电桩'),
				code: 'hasChargePile'
			},
			{
				name: getName(restaurantCount, '餐饮'),
				code: 'hasCatering'
			},
			{
				name: getName(accommodationCount, '住宿'),
				code: 'hasGuestRoom'
			},
			{
				name: getName(supermarketCount, '超市'),
				code: 'hasConvenienceStore'
			}
		];
	}

	return tabList;
};

function getName(count, name) {
	return count ? `${name}(${count})` : name;
}

export const weatherTabList = [
	{ name: '全部', code: 'all' },
	{ name: '恶劣天气', code: 'bad' },
	{ name: '晴天', code: 1 },
	{ name: '多云', code: 2 },
	{ name: '阴天', code: 3 },
	{ name: '雨天', code: 4 },
	{ name: '雪天', code: 5 },
	{ name: '其他', code: 6 }
];
