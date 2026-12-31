import { customRef } from 'vue'
// input时候值直接使用 text = debouncedRef('',1000)
export function useDebouncedRef<T>(value: T, delay: number) {
  let timeout: ReturnType<typeof setTimeout>

  return customRef<T>((track, trigger) => {
    return {
      get() {
        track()
        return value
      },
      set(newValue: T) {
        clearTimeout(timeout)
        timeout = setTimeout(() => {
          value = newValue
          trigger()
        }, delay)
      },
    }
  })
}
export function useDebounce<T = unknown>(fn: (...args: any[]) => T, delay = 500) {
  const timerId = ref<any>(null)

  return (...args: any[]) => {
    if (timerId.value) {
      clearTimeout(timerId.value)
    }
    timerId.value = setTimeout(() => {
      fn(...args)
      timerId.value = null
    }, delay)
  }
}
