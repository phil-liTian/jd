/*
 * @Author: phil
 * @Date: 2025-06-11 17:02:54
 */
export const formatWeatherData = (weatherList: any, realtime: any) => {
	console.log('realtime', realtime);

	return (weatherList || []).reduce((pre, cur) => {
		if (cur) {
			// if (!cur.district) return pre;
			const matchRealtimeItem = realtime?.find((v) => v.adcode === cur.adcode);

			let _weather = '';
			const twoDaysInfos = cur.infos.slice(0, 2).map((item, index) => {
				let { temperature, weather, humidity, windPower, windDirection } =
					item.day || {};
				let temperatureRange = `${item.night?.temperature}-${temperature}`;
				// 最外层使用今天的天气
				// 如果是今天，则使用实时天气 (2025-06-13)
				if (index === 0) {
					_weather = matchRealtimeItem?.infos?.weather || weather;
					weather = matchRealtimeItem?.infos?.weather || weather;
					temperature = matchRealtimeItem?.infos?.temperature || temperature;
					temperatureRange = temperature;
					humidity = matchRealtimeItem?.infos?.humidity || humidity;
					windPower = matchRealtimeItem?.infos?.windPower || windPower;
					windDirection =
						matchRealtimeItem?.infos?.windDirection || windDirection;
				}

				return {
					...item,
					temperature: temperature,
					weather: weather,
					humidity: humidity,
					windPower: windPower,
					temperatureRange,
					windDirection
				};
			});
			const item = {
				...cur,
				infos: twoDaysInfos,
				_weather
			};
			pre.push(item);
		}

		return pre;
	}, []);
};
