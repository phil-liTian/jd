import type { InitFn } from '@/config/micro-app';

/*
 * @Author: phil
 * @Date: 2025-07-10 15:25:28
 */
export interface IMicroAppItem {
	name: string;
	entry: string;
	container: '#subapp-viewport';
	activeRule: string; // /a/home
	props: {
		initDefData: (init: InitFn) => void;
	};
}
