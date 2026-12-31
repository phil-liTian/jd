/*
 * @Author: phil
 * @Date: 2025-05-21 15:59:43
 */
export const initDrivingPlanStyles = (TMap, isActive: boolean) => {
	return {
		// 畅通 深绿色
		style_0: new TMap.PolylineStyle({
			color: isActive ? '#00825d' : '#65bea8',
			width: 8,
			lineCap: 'round'
		}),
		// 无路况 浅绿色
		style_3: new TMap.PolylineStyle({
			color: isActive ? '#00c366' : '#87d9c0',
			width: 8,
			lineCap: 'round'
		}),

		// 缓行 橙色
		style_1: new TMap.PolylineStyle({
			color: isActive ? '#fdcb31' : '#fdcfaf',
			width: 8,
			lineCap: 'round'
		}),

		// 拥堵 红色
		style_2: new TMap.PolylineStyle({
			color: isActive ? '#ff5a7b' : '#e0a9b7',
			width: 8,
			lineCap: 'round'
		}),

		// 严重拥堵 深红色
		style_4: new TMap.PolylineStyle({
			color: isActive ? '#f30c3b' : '#cc8c99',
			width: 8,
			lineCap: 'round'
		})
	};
};

interface IPoint {
	lat: number;
	lng: number;
	speed: number;
}

function groupByConsecutiveSpeedWithMinSize(data, minSize = 3) {
	if (data.length === 0) return [];

	const result: IPoint[][] = [];
	let currentGroup = [data[0]];
	let currentSpeed = data[0].speed;

	for (let i = 1; i < data.length; i++) {
		if (data[i].speed === currentSpeed) {
			currentGroup.push(data[i]);
		} else {
			// Only push groups that meet the minimum size requirement
			if (currentGroup.length >= minSize) {
				result.push(currentGroup);
			} else {
				// If group is too small, merge with previous group if possible
				if (result.length > 0) {
					result[result.length - 1] =
						result[result.length - 1].concat(currentGroup);
				} else {
					// If no previous group exists, keep it anyway (or discard if you prefer)
					result.push(currentGroup);
				}
			}
			currentGroup = [data[i]];
			currentSpeed = data[i].speed;
		}
	}

	// Handle the last group
	if (currentGroup.length >= minSize) {
		result.push(currentGroup);
	} else if (result.length > 0) {
		result[result.length - 1] = result[result.length - 1].concat(currentGroup);
	} else {
		result.push(currentGroup);
	}

	return result;
}

export const initDrivingPlanGeometries = (TMap, { points }) => {
	const list = groupByConsecutiveSpeedWithMinSize(points);
	const res = list.map((item, index) => {
		return {
			id: `pl_${index}`,
			styleId: `style_${item[0].speed}`,
			paths: item.map((item) => {
				return new TMap.LatLng(item.lat, item.lng);
			})
		};
	});

	return res;
};
