/*
 * @Author: phil
 * @Date: 2025-08-13 16:30:58
 */
import { createContext, useContext } from '@h/core/useContext.ts';
import { type InjectionKey } from 'vue';

export interface FormContextProps {
	submitAction: () => Promise<void>;
	resetAction: () => Promise<void>;
}

const key: InjectionKey<FormContextProps> = Symbol();

export function createFormContext(context: FormContextProps) {
	createContext(context, key);
}

export function useFormContext() {
	return useContext(key);
}
