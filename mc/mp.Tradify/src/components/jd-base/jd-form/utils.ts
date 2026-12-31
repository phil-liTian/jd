import type { ComponentKey } from './componentMap.ts';

export const createPlaceholder = (component: ComponentKey) => {
	switch (component) {
		case 'rangePicker':
			return ['开始日期', '结束日期'];
		case 'select':
			return '请选择';
		default:
			return '请输入';
	}
};
