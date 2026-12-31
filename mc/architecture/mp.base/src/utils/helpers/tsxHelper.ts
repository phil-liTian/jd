/*
 * @Author: phil
 * @Date: 2025-08-25 13:44:57
 */
import { isFunction } from '@vue/shared';
import type { Slots } from 'vue';

export function getSlot(slots: Slots, slot = 'default', data?: any, opts?: any) {
	if (!slots || !Reflect.has(slots, slot)) {
		return null;
	}
	if (!isFunction(slots[slot])) {
		return null;
	}
	const slotFn = slots[slot];
	if (!slotFn) return null;
	const params = { ...data, ...opts };
	return slotFn(params);
}
