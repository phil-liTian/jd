/*
 * @Author: phil
 * @Date: 2025-05-06 14:12:27
 */
export {};
declare global {
	type Recordable<T = any> = Record<string, T>;

	interface Window {
		TMap: any;
	}
}
