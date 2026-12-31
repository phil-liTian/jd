import { createContext, useContext } from '@/hooks/core/useContext.ts'
import type { InjectionKey } from 'vue'

export interface FormContextProps {
  submitAction: () => Promise<void>
  resetAction: () => Promise<void>
}

const key: InjectionKey<FormContextProps> = Symbol()

export function createFormContext (context: FormContextProps) {
  createContext(context, key)
}

export function useFormContext () {
  return useContext(key)
}
