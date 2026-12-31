/*
 * @Author: phil
 * @Date: 2025-08-27 17:07:20
 */
import orderReq from '@/api/order.ts';
let cache = false;
const stack: Array<(time: number) => void> = [];
export const getServeTime = async () => {
	return new Promise((resolve: (value: number) => void) => {
		if (!cache) {
			cache = true;
			orderReq.requestPostServerTime({ param: true }).then(({ timestamp }) => {
				stack.forEach((cb) => cb(timestamp));
				stack.length = 0;
				cache = false;
			});
		}
		stack.push((time) => resolve(time));
	});
};
