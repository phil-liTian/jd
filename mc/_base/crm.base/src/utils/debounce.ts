/*
 * @Author: phil
 * @Date: 2026-01-21 18:00:00
 */

/**
 * 防抖函数 - 延迟执行函数，在指定时间内多次调用只执行最后一次
 * @param fn - 需要防抖的函数
 * @param delay - 延迟时间（毫秒），默认300ms
 * @returns 返回防抖后的函数
 * 
 * @example
 * const debouncedSearch = debounce((searchTerm) => {
 *   console.log('搜索:', searchTerm);
 * }, 500);
 * 
 * // 在输入框事件中使用
 * input.addEventListener('input', (e) => {
 *   debouncedSearch(e.target.value);
 * });
 */
export function debounce<T extends (...args: any[]) => any>(
  fn: T,
  delay: number = 300
): (...args: Parameters<T>) => void {
  let timer: ReturnType<typeof setTimeout> | null = null;

  return function (...args: Parameters<T>): void {
    if (timer) {
      clearTimeout(timer);
    }
    
    timer = setTimeout(() => {
      fn(...args);
      timer = null;
    }, delay);
  };
}

/**
 * 立即执行的防抖函数 - 第一次立即执行，后续延迟执行
 * @param fn - 需要防抖的函数
 * @param delay - 延迟时间（毫秒），默认300ms
 * @param immediate - 是否立即执行，默认true
 * @returns 返回防抖后的函数
 * 
 * @example
 * const debouncedSave = debounceImmediate((data) => {
 *   console.log('保存数据:', data);
 * }, 1000);
 */
export function debounceImmediate<T extends (...args: any[]) => any>(
  fn: T,
  delay: number = 300,
  immediate: boolean = true
): (...args: Parameters<T>) => void {
  let timer: ReturnType<typeof setTimeout> | null = null;

  return function (...args: Parameters<T>): void {
    const callNow = immediate && !timer;
    
    if (timer) {
      clearTimeout(timer);
    }
    
    timer = setTimeout(() => {
      if (!immediate) {
        fn(...args);
      }
      timer = null;
    }, delay);
    
    if (callNow) {
      fn(...args);
    }
  };
}

/**
 * 带取消功能的防抖函数
 * @param fn - 需要防抖的函数
 * @param delay - 延迟时间（毫秒），默认300ms
 * @returns 返回包含防抖函数和取消方法的对象
 * 
 * @example
 * const { debouncedFn, cancel } = debounceWithCancel((query) => {
 *   console.log('查询:', query);
 * }, 500);
 * 
 * // 使用防抖函数
 * debouncedFn('搜索关键词');
 * 
 * // 取消执行
 * cancel();
 */
export function debounceWithCancel<T extends (...args: any[]) => any>(
  fn: T,
  delay: number = 300
): {
  debouncedFn: (...args: Parameters<T>) => void;
  cancel: () => void;
} {
  let timer: ReturnType<typeof setTimeout> | null = null;

  const debouncedFn = function (...args: Parameters<T>): void {
    if (timer) {
      clearTimeout(timer);
    }
    
    timer = setTimeout(() => {
      fn(...args);
      timer = null;
    }, delay);
  };

  const cancel = (): void => {
    if (timer) {
      clearTimeout(timer);
      timer = null;
    }
  };

  return { debouncedFn, cancel };
}