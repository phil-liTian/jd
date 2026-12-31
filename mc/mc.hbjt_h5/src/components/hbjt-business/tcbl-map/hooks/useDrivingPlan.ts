/*
 * @Author: phil
 * @Date: 2025-05-12 20:39:43
 */

import type { Ref } from 'vue';
import { computed, watch } from 'vue';
import { useAppStoreWithOut, type WaypointItem } from '@s/modules/app';
import lbsRequest from '@a/routePlan';
import loading from '@h/loading/index';
import {
	createWayPointTemplate,
	IInfoWindowType
	// createInfoWindow,
	// IInfoWindowType
} from '../utils/infowindow';
import {
	initDrivingPlanGeometries,
	initDrivingPlanStyles
} from '../utils/drivingPlan';
import { JTOverlay } from '../utils/customDomOverlay';
import { ISearchTypeMap } from '../data.config';

let routePlanData: any;
let multiPolylineList: any = [],
	marker: any = null;
const infoWindows: any = [];

let overlayList: any[] = [];
// 驾车路线规划
export const useDrivingPlan = async ({
	TMap,
	map,
	planList,
	curPlan,
	activeSideCode,
	drivingPlanPool
}: {
	TMap: any;
	map: any;
	planList: Ref<Array<{ distance: string; duration: string }>>;
	curPlan: Ref<number>;
	activeSideCode: Ref<IInfoWindowType>;
	drivingPlanPool: Ref<Map<string, any>>;
}) => {
	const { getValidWayPoint } = useAppStoreWithOut();

	if (getValidWayPoint?.length <= 1) return; // 没有导航不涉及到路线规划
	const _start = getValidWayPoint[0] as WaypointItem;
	const _end = getValidWayPoint[getValidWayPoint.length - 1] as WaypointItem;
	const startPosition = new TMap.LatLng(_start.lat, _start.lng); // 路线规划起点
	const endPosition = new TMap.LatLng(_end.lat, _end.lng); // 路线规划终点
	const noRequest = computed(() => {
		return [
			IInfoWindowType.CHARGINGSTATION,
			IInfoWindowType.GASSTATION
		].includes(activeSideCode.value);
	});

	const wayPoints = (
		getValidWayPoint.slice(1, getValidWayPoint.length - 1) || []
	).map((item) => ({ lat: item.lat, lng: item.lng }));

	let returnWayPoints: any = [];
	await getRoutePlan();
	// 初始化路线规划数据
	// planChanged 是否切换导航方案
	async function getRoutePlan(planChanged?: boolean) {
		// 如果是切换加油站和充电站 则不需要重新请求数据, 请求的数据也不对, 因为点开底部内容的时候还是需要切换查看所有服务区的数据
		let weathers: any = [],
			scenicAreas: any = [],
			tollStationAreas: any = [],
			serviceAreas: any = [];
		if (overlayList.length) {
			overlayList.forEach((item) => {
				item.setMap(null);
			});
			overlayList = [];
		}

		if (!noRequest.value && !planChanged) {
			const data = await lbsRequest.requestGetRoutePlan({
				startLoc: { lat: _start.lat, lng: _start.lng },
				endLoc: { lat: _end.lat, lng: _end.lng },
				wayPoints,
				searchType: ISearchTypeMap[activeSideCode.value]
			});

			planList.value = data.map((item) => {
				return {
					distance: (item.distance / 1000).toFixed(2) + 'km',
					tagStr:
						item.tags?.filter((t) => !/.*[a-zA-Z]+.*/g.test(t)).join('、') ||
						'',
					duration:
						Math.ceil(item.duration / 60) +
						'小时' +
						(item.duration % 60) +
						'分钟',
					toll: item.toll
				};
			});
			routePlanData = data;
			// const curShowPlan = data[curPlan.value - 1];
			// returnWayPoints = curShowPlan?.waypoints || [];
			// // const { weathers = [], serviceAreas = [] } = curShowPlan;
			// weathers = curShowPlan?.weathers || [];
			// serviceAreas = curShowPlan?.serviceAreas || [];
			// scenicAreas = curShowPlan?.scenicAreas || [];
			// tollStationAreas = curShowPlan?.tollStationAreas || [];
		}

		if (planChanged || !noRequest.value) {
			const curShowPlan = routePlanData[curPlan.value - 1];
			returnWayPoints = curShowPlan?.waypoints || [];
			// const { weathers = [], serviceAreas = [] } = curShowPlan;
			weathers = curShowPlan?.weathers || [];
			serviceAreas = curShowPlan?.serviceAreas || [];
			scenicAreas = curShowPlan?.scenicAreas || [];
			tollStationAreas = curShowPlan?.tollStationAreas || [];
		}

		if (
			!drivingPlanPool.value.has(`${activeSideCode.value}-${curPlan.value}`)
		) {
			let dataList: any = [];

			// 天气
			if (activeSideCode.value === IInfoWindowType.WEATHER) {
				dataList = weathers.map((item) => {
					return {
						...item,
						...item.infos
					};
				});
			}

			// 服务区
			if (activeSideCode.value === IInfoWindowType.SERVICE) {
				dataList = serviceAreas?.map((item) => {
					return {
						...item,
						point: { lat: item.latitude, lng: item.longitude }
					};
				});
			}
			// 景区
			if (activeSideCode.value === IInfoWindowType.SCENICSPOTS) {
				dataList = scenicAreas?.map((item) => {
					return {
						...item,
						point: { lat: Number(item.latitude), lng: Number(item.longitude) }
					};
				});
			}

			if (activeSideCode.value === IInfoWindowType.TOLLBOOTH) {
				dataList = tollStationAreas.map((item) => {
					return {
						...item,
						point: { lat: Number(item.latitude), lng: Number(item.longitude) }
					};
				});
			}

			if (noRequest.value) {
				dataList =
					drivingPlanPool.value.get(
						`${IInfoWindowType.SERVICE}-${curPlan.value}`
					) || [];
			}

			drivingPlanPool.value.set(
				`${activeSideCode.value}-${curPlan.value}`,
				dataList || []
			);
		}

		// 已缓存下来的数据
		let list = drivingPlanPool.value.get(
			`${activeSideCode.value}-${curPlan.value}`
		);

		if (list) {
			// 如果有天气数据，直接使用缓存

			if (noRequest.value) {
				list = list.filter((item) => {
					return activeSideCode.value === IInfoWindowType.CHARGINGSTATION
						? item.hasChargePile
						: item.hasOilStation;
				});
			}

			list.forEach((item, index) => {
				const { lat, lng } = item.point;
				Object.assign(item.infos || {}, item, {
					id: item.id || index
				});

				const position = new TMap.LatLng(lat, lng);
				const overlay = new JTOverlay({
					map,
					type: [
						IInfoWindowType.GASSTATION,
						IInfoWindowType.CHARGINGSTATION
					].includes(activeSideCode.value)
						? IInfoWindowType.SERVICE
						: activeSideCode.value,
					position,
					infos: Object.assign(item.infos || item || {}, {
						_type: activeSideCode.value,
						drivingFlag: 1
					}),
					collisionOptions: {
						sameSource: true,
						crossSource: true,
						vectorBaseMapSource: true
					}
				});

				overlayList.push(overlay);
			});
		}
		loading.hide();
	}

	// 创建marker
	function createMarker() {
		if (marker) {
			marker.destroy();
			marker = null;
			infoWindows.forEach((infoWindow: any) => {
				infoWindow && infoWindow.close();
			});
		}
		marker = new TMap.MultiMarker({
			// 创造MultiMarker显示起终点标记
			id: 'marker-layer1',
			map: map,
			styles: {
				start: new TMap.MarkerStyle({
					width: 28,
					height: 35,
					anchor: { x: 16, y: 32 },
					src: 'https://i1.mallcoo.cn/sp_mall/7az1z3fe-45e1-407e-badc-083b1a01350a.png'
				}),
				end: new TMap.MarkerStyle({
					width: 28,
					height: 35,
					anchor: { x: 0, y: 0 },
					src: 'https://i1.mallcoo.cn/sp_mall/70z5z799-72a6-458b-bd39-12bc98bb30f3.png'
				}),
				point: new TMap.MarkerStyle({
					opacity: 0,
					anchor: { x: 16, y: 32 }
				}),
				weather: new TMap.MarkerStyle({
					opacity: 0,
					anchor: { x: 16, y: 32 }
				})
			},
			geometries: [
				// 起点
				{
					id: 'start',
					styleId: 'start',
					position: startPosition
				},
				// 终点
				{
					id: 'end',
					styleId: 'end',
					position: endPosition
				},
				// 途径点
				...returnWayPoints.map((item, index) => {
					const { lat, lng } = item.location || {};
					return {
						id: `point_${index}`,
						index: index + 1,
						styleId: 'point',
						position: new TMap.LatLng(lat, lng),
						infos: item
					};
				})

				// // 天气
				// ...(activeSideCode.value === IInfoWindowType.WEATHER
				// 	? weathers.map((item) => {
				// 			const { lat, lng } = item.point;
				// 			return {
				// 				id: `weather_${item.index}`,
				// 				styleId: 'weather',
				// 				position: new TMap.LatLng(lat, lng),
				// 				infos: Object.assign(item.infos || {}, {
				// 					district: item.district,
				// 					city: item.city
				// 				})
				// 			};
				// 	  })
				// 	: [])
			].filter(Boolean)
		});

		marker.geometries.forEach((item) => {
			// 处理途径点
			let infoWindow = null;

			if (item.id.startsWith('point')) {
				infoWindow = new TMap.InfoWindow({
					map,
					enableCustom: true,
					position: item.position,
					content: createWayPointTemplate(item.index, item.infos)
				});
			}
			// TODO: 景区、加油站、充电站、收费站、服务区
			// if (item.id.startsWith('weather')) {
			// 	infoWindow = new TMap.InfoWindow({
			// 		map,
			// 		enableCustom: true,
			// 		position: item.position,
			// 		content: createInfoWindow(IInfoWindowType.WEATHER, item.infos)
			// 	});
			// }
			infoWindows.push(infoWindow);
		});
	}

	// 画路线
	function displayPolyline(routes) {
		// 创建 MultiPolyline显示路径折线
		routes.map((route, index) => {
			const isActive = index + 1 === curPlan.value;
			const multiPolyline = new TMap.MultiPolyline({
				id: `polyline-layer_${index}`,
				map: map,
				styles: initDrivingPlanStyles(TMap, isActive),
				geometries: initDrivingPlanGeometries(TMap, {
					points: route.points
				})
			});
			// 用于切换方案移除
			multiPolylineList.push(multiPolyline);
			multiPolyline.setZIndex(isActive ? 2 : 1);
		});
	}

	// 监听切换方案 重新画线, 重新绘制marker
	watch(
		() => curPlan.value,
		(newValue, oldValue) => {
			if (newValue !== oldValue) {
				// 重新绘制marker
				createMarker();
				getRoutePlan(true);
				// 移除之前画的multiPolyline
				if (multiPolylineList.length) {
					multiPolylineList.forEach((item) => {
						item.destroy();
					});
					multiPolylineList = [];
				}
				// 切换方案重新画线
				displayPolyline(routePlanData);
			}
		},
		{
			immediate: true
		}
	);

	// 监听切换siderbar
	watch(
		() => activeSideCode.value,
		async (newValue, oldValue) => {
			if (newValue !== oldValue) {
				await getRoutePlan();
				// 重新绘制marker
				createMarker();
			}
		}
	);
};
