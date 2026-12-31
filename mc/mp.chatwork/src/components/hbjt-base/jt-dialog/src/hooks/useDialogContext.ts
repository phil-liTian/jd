/*
 * @Author: phil
 * @Date: 2025-05-26 17:40:29
 */
import { createContext, useContext } from '@/hooks/core/useContext.ts'
import type { InjectionKey } from 'vue'

export interface FormContextProps {
  submitAction: () => Promise<void>
  cancelAction: () => Promise<void>
}

const key: InjectionKey<FormContextProps> = Symbol()

export function createDialogContext (context: FormContextProps) {
  createContext(context, key)
}

export function useDialogContext () {
  return useContext(key)
}
