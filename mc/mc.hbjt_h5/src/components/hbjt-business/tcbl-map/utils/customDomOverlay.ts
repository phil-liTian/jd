/*
 * @Author: phil
 * @Date: 2025-05-30 15:26:12
 */

import { weatherMap } from '@/utils/weatherMap';
import { IInfoWindowType } from './infowindow';
// import showToast from '@/hooks/components/JtToast/showToast';

const TMap = window.TMap;

// 自定义信息窗口 - 继承DOMOverlay
export class JTOverlay extends TMap.DOMOverlay {
	constructor(options) {
		super(options);
	}

	// 初始化
	onInit(options) {
		this.position = options.position;
		this.title = options.title;
		this.content = options.content;
		this.type = options.type;
		this.infos = options.infos || {};
	}

	// 销毁时需解绑事件监听
	onDestroy() {
		if (this.onClick) {
			this.dom.removeEventListener('click', this.onClick);
		}
	}

	// 创建DOM元素，返回一个DOMElement，使用this.dom可以获取到这个元素
	createDOM() {
		// 复制infoDom
		const infoDom: any = document.getElementById(this.type);
		if (!infoDom) return;

		const clonedInfoDom = infoDom.cloneNode(true);
		clonedInfoDom.classList.add(`${this.type}-${this.infos.id}`);
		clonedInfoDom.style.visibility = 'visible';

		// clonedInfoDom.children[0].textContent = this.title;
		// clonedInfoDom.children[1].innerText = this.content;
		// showToast('数据加载中...', { duration: 300 });

		setTimeout(() => {
			renderDomOverlay(this.type, this.infos);
		}, 300);
		return clonedInfoDom;
	}

	// 更新DOM元素，在地图移动/缩放后执行
	updateDOM() {
		if (!this.map) {
			return;
		}

		// 经纬度坐标转容器像素坐标
		const pixel = this.map.projectToContainer(this.position);
		// 调整覆盖物大小

		const width = this.dom.clientWidth;
		const height = this.dom.clientHeight;
		const left = pixel.getX() - width - 10 + 'px';
		const top = pixel.getY() - height - 10 + 'px';

		this.dom.style.transform = `translate(${left}, ${top}) `;

		// 使覆盖物中心点对齐经纬度坐标点，并应用缩放
	}
}

function renderDomOverlay(type, data) {
	switch (type) {
		case 'weather':
			const curWeather = getDom(`.weather-${data.id}`);
			const district = getDom(`.weather-${data.id} .district`);
			const weather = getDom(`.weather-${data.id} .weather`);
			const weatherImg = getDom(`.weather-${data.id} .weather-img`);
			if (!weatherImg) return;
			if (curWeather) {
				curWeather.classList.remove('def');
			}
			weatherImg.src = weatherMap[data.weather]?.url;
			setContent(district, data.district || data.city);
			setContent(weather, `${data.weather}・${data.temperature}℃`);
			break;
		case 'gasStation':
			// renderGasStationDomOverlay(data);
			break;
		case 'service':
			const curService = getDom(`.service-${data.id}`);

			if (
				curService &&
				!data?.drivingFlag &&
				(curService.style.visibility === 'hidden' ||
					!isElementInViewport(curService))
			) {
				curService.style.display = 'none';
				curService.parentNode.removeChild(curService);
				return;
			}

			if (data && curService) {
				curService.setAttribute('data-info', JSON.stringify(data));
			}

			if (curService) {
				curService.querySelector('#service-name').textContent =
					data.serviceAreaSimpleName || data.serviceAreaName;

				const dom = curService.querySelector(`#${data._type}-icon`);

				if (dom) {
					dom.style.display = 'block';
				}
				curService.classList.remove('def');
			}

			['hasOilStation', 'hasChargePile', 'hasCatering', 'hasWc'].map((item) => {
				if (curService) {
					if (data[item]) {
						curService.querySelector('#service-tag').style.display =
							'inline-block';
					}
					if (!data[item]) {
						curService.querySelector(`#${item}`).style.display = 'none';
					}
				}
			});
			break;

		case IInfoWindowType.SCENICSPOTS:
			const curScenicpots = getDom(`.scenicpots-${data.id}`);
			const scenicName = getDom(`.scenicpots-${data.id} .scenic-name`);
			const parentNode = scenicName.parentNode;
			const params = {
				areaNo: data.areaNo
			};
			if (curScenicpots) {
				curScenicpots.classList.remove('def');
			}

			parentNode.setAttribute('data-info', JSON.stringify(params));
			const scenicpotsImg = getDom(`.scenicpots-${data.id} .scenicpots-img`);
			setContent(scenicName, data.serviceAreaName);
			scenicpotsImg.src = data.mainPicture;
			break;

		case IInfoWindowType.TOLLBOOTH:
			const curTollbooth = getDom(`.tollbooth-${data.id}`);
			if (curTollbooth) {
				curTollbooth.classList.remove('def');
			}
			if (
				curTollbooth &&
				!data?.drivingFlag &&
				(curTollbooth.style.visibility === 'hidden' ||
					!isElementInViewport(curTollbooth))
			) {
				curTollbooth.style.display = 'none';
				curTollbooth.parentNode.removeChild(curTollbooth);
				return;
			}

			const tollboothName = getDom(`.tollbooth-${data.id} .tollbooth-name`);
			const inOutText = getDom(`.tollbooth-${data.id} .tag`);

			setContent(tollboothName, data.serviceAreaName);
			setContent(
				inOutText,
				{ 1: '出口', 2: '入口', 3: '出/入' }[data.inOutFlag]
			);

			break;
		case 'weather-icon':
			const weatherIcon = getDom(`.weather-icon-${data.id} .weather-img`);

			if (data && weatherIcon) {
				weatherIcon.setAttribute('data-info', JSON.stringify(data));
			}

			if (!weatherIcon) return;
			weatherIcon.src = weatherMap[data.weather]?.url1;
			break;
		default:
			break;
	}
}

function getDom(name) {
	return document.querySelector(name);
}

function setContent(dom, content) {
	if (!dom) return;
	dom.textContent = content;
}

/**
 * 判断元素是否在可视区域内
 * @param {HTMLElement} element - 要检查的DOM元素
 * @param {number} [threshold=0] - 阈值，表示元素进入视口多少像素才算可见（0表示完全可见）
 * @returns {boolean} - 返回元素是否在可视区域内
 */
function isElementInViewport(element, threshold = 0) {
	if (!element || !(element instanceof HTMLElement)) {
		console.warn('请传入有效的DOM元素');
		return false;
	}

	const rect = element.getBoundingClientRect();
	const windowHeight =
		window.innerHeight || document.documentElement.clientHeight;
	const windowWidth = window.innerWidth || document.documentElement.clientWidth;

	// 检查元素是否在视口内（考虑阈值）
	const verticalInView =
		rect.top + threshold <= windowHeight && rect.bottom - threshold >= 0;

	const horizontalInView =
		rect.left + threshold <= windowWidth && rect.right - threshold >= 0;

	return verticalInView && horizontalInView;
}
