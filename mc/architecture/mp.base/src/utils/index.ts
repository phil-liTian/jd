/*
 * @Author: phil
 * @Date: 2025-07-15 11:47:09
 */
/*
 * @Author: phil
 * @Date: 2025-07-15 11:47:09
 */

import { baseUrl, reservedPotsArr } from './const';
export * from './local';
export * from './permission';
export * from './script';

export const injectChildAppData = () => {
	return new Promise((resolve) => {
		window.addEventListener('jd-micro-app-event', (e: any) => {
			resolve(e.detail);
		});
	});
};

export const sendEvent = (data: any) => {
	const customEvent = new CustomEvent('jd-micro-app-event', { detail: data });
	window.dispatchEvent(customEvent);
};

export const transformUrl = (url: string): string => {
	if (!url) return '';

	for (let i = 0; i < reservedPotsArr.length; i++) {
		const potName = reservedPotsArr[i];
		if (url.includes(potName)) {
			//TODO
		}
	}

	return url.replace(/\/a\//, `/${baseUrl}/`);
};
