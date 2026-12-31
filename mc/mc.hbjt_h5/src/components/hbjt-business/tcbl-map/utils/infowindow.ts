/*
 * @Author: phil
 * @Date: 2025-05-12 19:44:02
 */

export enum IInfoWindowType {
	SERVICE = 'service', // 服务区
	TOLLBOOTH = 'tollbooth', // 收费站
	GASSTATION = 'gasstation', // 加油站
	CHARGINGSTATION = 'chargingstation', // 充电站
	WEATHER = 'weather', // 省内天气
	SCENICSPOTS = 'scenicpots', // 省内景区
	RESTAURANT = 'restaurant', // 餐饮
	HOTEL = 'hotel', // 住宿
	SUPERMARKET = 'supermarket' // 商超
}

export type IInfoWindowMap = {
	[K in IInfoWindowType]: number;
};

type ITollboothType = '1' | '2'; // 1 入口 2 出口
const createServiceTemplate = ({
	serviceAreaSimpleName,
	hasOilStation, // 加油
	hasChargePile, // 充电
	hasWc, // 卫生间
	hasCatering // 餐饮
}) => `<div class='custom-info-window'>
	<div class="left green">
		<svg class="icon" aria-hidden="true">
			<use xlink:href="#icon-fuwuqu" color='#fff'></use>
		</svg>
	</div>
	<div class="right">
		<div class="title">${serviceAreaSimpleName}</div>
		${
			hasChargePile || hasCatering || hasWc || hasCatering
				? `<div class='tag tag-green'>
			${
				hasOilStation
					? '<svg class="icon" aria-hidden="true"><use xlink:href="#icon-jiayou"></use></svg>'
					: ''
			}
			${
				hasChargePile
					? '<svg class="icon" aria-hidden="true"><use xlink:href="#icon-chongdian"></use></svg>'
					: ''
			}
			${
				hasWc
					? '<svg class="icon" aria-hidden="true"><use xlink:href="#icon-shiwu"></use></svg>'
					: ''
			}
			${
				hasCatering
					? '<svg class="icon" aria-hidden="true"><use xlink:href="#icon-shiweishengjian"></use></svg>'
					: ''
			}
		</div>`
				: ''
		}
	</div>
</div>`;

const createTollboothTemplate = (
	type: ITollboothType
) => `<div class='custom-info-window'>
  <div class="left orange">
		<svg class="icon" aria-hidden="true">
			<use xlink:href="#icon-shoufeizhan" color='#fff'></use>
		</svg>
	</div>
	<div class="right">
		<div class="title">龚家岭收费站</div>
		<div class="tag ${type === '1' ? 'enter' : 'out'}">
			${type === '1' ? '入口' : '出口'}
		</div>
	</div>
</div>`;

const createGasStationTemplate = () => `<div class='custom-info-window'>
  <div class="left green">
		<svg class="icon" aria-hidden="true">
			<use xlink:href="#icon-jiayou" color='#fff'></use>
		</svg>
	</div>
	<div class="right">
		<div class="title">龚家岭收费站</div>
		<div class="tag gasstion-tag">
			加油站
		</div>
	</div>
</div>`;

const createChargingStationTemplate = () => `<div class='custom-info-window'>
	<div class="left green">
		<svg class="icon" aria-hidden="true">
			<use xlink:href="#icon-chongdian" color='#fff'></use>
		</svg>
	</div>
	<div class="right">
		<div class="title">理想汽车超级充电站黄冈高速长兴服务区武汉方向</div>
		<div class="tag gasstion-tag">
			充电站
		</div>
	</div>
</div>`;

// 天气
const createWeatherTemplate = ({
	district,
	city,
	weather,
	temperature
}) => `<div class='custom-info-window'>
  <div class='left weather-left'>
		<svg class="icon" aria-hidden="true">
			<use xlink:href="#icon-a-10zhenyu" color='#FFD111'></use>
		</svg>
	</div>

	<div class='right weather-right'>
		<span>${district || city}</span>
		<span>${weather}・${temperature}℃</span>
	</div>
</div>`;

const createScenicSpotsTemplate = () => `<div class='custom-info-window'>
	<div class="left brown">
		<svg class="icon" aria-hidden="true">
			<use xlink:href="#icon-jingqu" color='#fff'></use>
		</svg>
	</div>
  <div class='scenic-name'>东坡赤壁</div>
</div>`;

// 途经点
export const createWayPointTemplate = (
	index: number,
	infos: any
) => `<div data-info='${JSON.stringify(
	infos
)}' class='way-point way-point__${index}' > 
	<span class="badge-text" data-type="infoWindow" data-sign=${index}>途径${index}</span>
</div>`;

export const createInfoWindow = (type: IInfoWindowType, data: any) => {
	switch (type) {
		case IInfoWindowType.SERVICE:
			return createServiceTemplate(data);

		case IInfoWindowType.TOLLBOOTH:
			return createTollboothTemplate('2');

		case IInfoWindowType.GASSTATION:
			return createGasStationTemplate();

		case IInfoWindowType.CHARGINGSTATION:
			return createChargingStationTemplate();

		case IInfoWindowType.WEATHER:
			return createWeatherTemplate(data);

		case IInfoWindowType.SCENICSPOTS:
			return createScenicSpotsTemplate();
	}
};
