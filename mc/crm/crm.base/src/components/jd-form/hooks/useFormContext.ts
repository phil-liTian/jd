import { createContext, useContext } from '@hooks/core/useContext';
import type { InjectionKey } from 'vue';

export interface FormContextProps {
  resetAction: () => Promise<void>;
  submitAction: (e?: Event) => Promise<void>;
  searchAction: (e?: Event) => Promise<void>;
}

const key: InjectionKey<FormContextProps> = Symbol();

export function createFormContext(context: FormContextProps) {
  return createContext<FormContextProps>(context, key);
}

export function useFormContext() {
  return useContext<FormContextProps>(key);
}
