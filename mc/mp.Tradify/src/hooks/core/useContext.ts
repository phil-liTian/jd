/*
 * @Author: phil
 * @Date: 2025-08-13 16:32:47
 */
import { inject, type InjectionKey, readonly as defineReadonly, provide, reactive } from 'vue';

interface CreateContextOptions {
	readonly?: boolean;
	native?: boolean;
}

export function createContext<T>(context: any, key: InjectionKey<T> = Symbol(), options: CreateContextOptions = {}) {
	const state = reactive(context);
	// 增加native属性，标识是否直接使用context
	const { readonly = true, native = false } = options;

	const provideData = readonly ? defineReadonly(state) : state;
	provide(key, native ? context : provideData);

	return {
		state
	};
}

export function useContext<T>(key: InjectionKey<T> = Symbol(), defaultValue?: any) {
	return inject(key, defaultValue || {});
}
