/*
 * @Author: phil
 * @Date: 2025-06-10 20:55:31
 */
import { useRoute } from '@h/web/usePage';
import { useAppStoreWithOut } from '@s/modules/app';
import weatherRequest from '@a/weatherQuery';
import { JTOverlay } from '../utils/customDomOverlay';
import { formatWeatherData } from '../utils/formatWeatherData';
import { watch } from 'vue';

let overlayList: any[] = [];
export const useWeatherMarker = async (TMap, map, { adCode, weatherList }) => {
	const { getRouteQuery } = useRoute();
	const { getLocation: storeGetLocation } = useAppStoreWithOut();
	const getLocation = getRouteQuery()?.lat ? getRouteQuery() : storeGetLocation;

	Reflect.deleteProperty(getLocation, 'mallId');
	// 区域列表
	const districtList = await weatherRequest.requestGetDistrictList();

	if (getLocation.lat && getLocation.lng) {
		const adInfo = await weatherRequest.requestGetAdcodeByLatlng(getLocation);

		const _adCode = adInfo.cityCode?.slice(3);
		if (districtList.find((item) => item.code === _adCode)) {
			adCode.value = _adCode;
		}
	}

	watch(
		() => adCode.value,
		() => {
			fetchWeatherList();
		},
		{
			immediate: true
		}
	);

	async function fetchWeatherList() {
		if (overlayList.length) {
			overlayList.forEach((item) => {
				item.destroy();
			});
			overlayList = [];
		}

		// 地图显示实时天气realtime
		const res = await weatherRequest.requestGetCityWeather({
			adCode: adCode.value,
			// queryType: 1,
			forecastDays: 0
		});

		if (!res) return;
		for (let i = 0; i < res.realtime.length; i++) {
			const showWeather = res.realtime[i];
			if (showWeather) {
				if (!showWeather.point) continue;
				const { lat, lng } = showWeather.point;

				const overlay = new JTOverlay({
					map,
					type: 'weather-icon',
					position: new TMap.LatLng(lat, lng),
					infos: Object.assign(showWeather.infos || {}, {
						id: i,
						adcode: showWeather.adcode
					}),
					collisionOptions: {
						sameSource: true,
						crossSource: true,
						vectorBaseMapSource: true
					}
				});
				overlayList.push(overlay);
			}
		}

		if (res.forecast?.length) {
			weatherList.value = formatWeatherData(res.forecast, res.realtime);
		}
	}

	return { districtList };
};
