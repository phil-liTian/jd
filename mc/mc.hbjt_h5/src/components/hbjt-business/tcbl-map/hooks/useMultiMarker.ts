/*
 * @Author: phil
 * @Date: 2025-05-12 20:35:38
 */
import { IInfoWindowType } from '../utils/infowindow';
import { useAppStoreWithOut } from '@s/modules/app';
import lbsRequest from '@a/routePlan';
import { JTOverlay } from '../utils/customDomOverlay';
import { HB_ADCODE } from '@/utils/const';

let overlayList: any[] = [];

const cachePool = new Map();

// 创建覆盖物, 例如服务区、加油站、省内天气等等
export const useMultiMarker = async (
	TMap: any,
	map: any,
	activeCode: IInfoWindowType,
	updateFlag,
	eventType: 'zoomstart' | 'zoomend' | '' = ''
) => {
	const { getValidWayPoint } = useAppStoreWithOut();

	const container = document.querySelector('#container');
	// 没使用导航 才走当前逻辑 湖北省内渲染区域内 服务区/收费站/天气/景区等

	if (updateFlag && cachePool.get(activeCode)) {
		if (eventType === 'zoomstart') {
			if (overlayList.length) {
				overlayList.forEach((item) => {
					item.setMap(null);
				});
				overlayList = [];
			}
			return;
		}
		cachePool.get(activeCode).forEach((item) => {
			const overlay = new JTOverlay({
				map,
				type: [
					IInfoWindowType.GASSTATION,
					IInfoWindowType.CHARGINGSTATION
				].includes(activeCode)
					? IInfoWindowType.SERVICE
					: activeCode,
				position: item.position,
				infos: Object.assign(item.infos || item || {}, {
					_type: activeCode
				}),
				collisionOptions: {
					sameSource: true,
					crossSource: true,
					vectorBaseMapSource: true
				}
			});
			overlayList.push(overlay);
		});
		return;
	}

	if (overlayList.length) {
		overlayList.forEach((item) => {
			item.setMap(null);
		});
		overlayList = [];
	}

	if (!container || getValidWayPoint.length > 1) return;

	// 天气
	if (activeCode === IInfoWindowType.WEATHER && !cachePool.get(activeCode)) {
		const data = await lbsRequest.requestGetWeather({
			adCodes: [HB_ADCODE],
			queryType: 1
		});

		const weatherList = (data || []).reduce((pre, cur, index) => {
			if (cur.realtime?.length) {
				const firstRealTime = cur.realtime[0];

				const { point, infos, ...res } = firstRealTime;
				pre.push({
					position: new TMap.LatLng(point.lat, point.lng),
					infos: Object.assign(infos, res, { id: index })
				});
			}

			return pre;
		}, []);

		cachePool.set(activeCode, weatherList);
	}

	// 服务区
	if (activeCode === IInfoWindowType.SERVICE && !cachePool.get(activeCode)) {
		const res = await lbsRequest.requestGetServiceList({
			usePage: false,
			pageIndex: 1,
			hasWeather: false
		});
		const serviceList = (res.data || []).reduce((pre, cur) => {
			const lat = Number(cur.latitude);
			const lng = Number(cur.longitude);
			// 纬度需要在[-90, 90]范围内
			// 经度需要在[-180, 180]范围内
			if (isValidLatLng(lat, lng)) {
				pre.push({
					...cur,
					position: new TMap.LatLng(lat, lng),
					infos: cur
				});
			}

			return pre;
		}, []);

		cachePool.set(activeCode, serviceList);
	}

	// 加油站
	if (
		activeCode === IInfoWindowType.GASSTATION &&
		cachePool.get(IInfoWindowType.SERVICE) &&
		!cachePool.get(activeCode)
	) {
		// 获取所有的服务区
		const serviceList = cachePool.get(IInfoWindowType.SERVICE);
		const oilStationList = serviceList.filter((item) => item.hasOilStation);
		cachePool.set(activeCode, oilStationList);
	}

	// 充电站
	if (
		activeCode === IInfoWindowType.CHARGINGSTATION &&
		cachePool.get(IInfoWindowType.SERVICE) &&
		!cachePool.get(activeCode)
	) {
		// 获取所有的服务区
		const serviceList = cachePool.get(IInfoWindowType.SERVICE);
		const chargePileList = serviceList.filter((item) => item.hasChargePile);
		cachePool.set(activeCode, chargePileList);
	}

	// 景区
	if (
		[IInfoWindowType.SCENICSPOTS, IInfoWindowType.TOLLBOOTH].includes(
			activeCode
		) &&
		!cachePool.get(activeCode)
	) {
		// 处理景区3、收费站2列表
		const res = await lbsRequest.requestGetAreaList({
			usePage: false,
			pageIndex: 1,
			hasWeather: false,
			areaType: activeCode === IInfoWindowType.SCENICSPOTS ? 3 : 2
		});

		(res.data || []).forEach((item, index) => {
			item.position = new TMap.LatLng(
				Number(item.latitude),
				Number(item.longitude)
			);

			item.id = item.id || index;
		});

		cachePool.set(activeCode, res?.data || []);
	}

	if (!cachePool.get(activeCode)) return;
	cachePool.get(activeCode).forEach((item) => {
		const overlay = new JTOverlay({
			map,
			type: [
				IInfoWindowType.GASSTATION,
				IInfoWindowType.CHARGINGSTATION
			].includes(activeCode)
				? IInfoWindowType.SERVICE
				: activeCode,
			position: item.position,
			infos: Object.assign(item.infos || item || {}, { _type: activeCode }),
			collisionOptions: {
				sameSource: true,
				crossSource: true,
				vectorBaseMapSource: true
			}
		});

		overlayList.push(overlay);
	});
};

function isValidLatLng(lat, lng) {
	return (
		!isNaN(lat) &&
		lat <= 90 &&
		lat >= -90 &&
		!isNaN(lng) &&
		lng <= 180 &&
		lng >= -180
	);
}
