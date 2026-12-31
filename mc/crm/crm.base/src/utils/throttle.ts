/*
 * @Author: phil
 * @Date: 2026-01-21 17:48:26
 */
/**
 * 节流函数 - 在指定时间内只执行一次函数
 * @param fn - 需要节流的函数
 * @param delay - 节流时间（毫秒）
 * @returns 节流后的函数
 */
export function throttle<T extends (...args: any[]) => any>(fn: T, delay: number): (...args: Parameters<T>) => void {
  let timer: ReturnType<typeof setTimeout> | null = null;
  let lastExecTime = 0;

  return function (this: ThisParameterType<T>, ...args: Parameters<T>): void {
    const currentTime = Date.now();

    // 清除之前的定时器
    if (timer) {
      clearTimeout(timer);
      timer = null;
    }

    // 如果距离上次执行时间已经超过delay，立即执行
    if (currentTime - lastExecTime >= delay) {
      fn.apply(this, args);
      lastExecTime = currentTime;
    } else {
      // 否则，设置定时器在剩余时间后执行
      const remainingTime = delay - (currentTime - lastExecTime);
      timer = setTimeout(() => {
        fn.apply(this, args);
        lastExecTime = Date.now();
        timer = null;
      }, remainingTime);
    }
  };
}

/**
 * 立即执行的节流函数 - 第一次立即执行，后续按节流规则执行
 * @param fn - 需要节流的函数
 * @param delay - 节流时间（毫秒）
 * @returns 节流后的函数
 */
export function throttleImmediate<T extends (...args: any[]) => any>(fn: T, delay: number): (...args: Parameters<T>) => void {
  let timer: ReturnType<typeof setTimeout> | null = null;
  let lastExecTime = 0;
  let isFirstCall = true;

  return function (this: ThisParameterType<T>, ...args: Parameters<T>): void {
    const currentTime = Date.now();

    // 第一次调用立即执行
    if (isFirstCall) {
      fn.apply(this, args);
      lastExecTime = currentTime;
      isFirstCall = false;
      return;
    }

    // 清除之前的定时器
    if (timer) {
      clearTimeout(timer);
      timer = null;
    }

    // 如果距离上次执行时间已经超过delay，立即执行
    if (currentTime - lastExecTime >= delay) {
      fn.apply(this, args);
      lastExecTime = currentTime;
    } else {
      // 否则，设置定时器在剩余时间后执行
      const remainingTime = delay - (currentTime - lastExecTime);
      timer = setTimeout(() => {
        fn.apply(this, args);
        lastExecTime = Date.now();
        timer = null;
      }, remainingTime);
    }
  };
}

/**
 * 带取消功能的节流函数
 * @param fn - 需要节流的函数
 * @param delay - 节流时间（毫秒）
 * @returns 节流后的函数（包含 cancel 方法）
 */
export function throttleWithCancel<T extends (...args: any[]) => any>(
  fn: T,
  delay: number
): {
  (...args: Parameters<T>): void;
  cancel: () => void;
} {
  let timer: ReturnType<typeof setTimeout> | null = null;
  let lastExecTime = 0;

  const throttledFunction = function (this: ThisParameterType<T>, ...args: Parameters<T>): void {
    const currentTime = Date.now();

    // 清除之前的定时器
    if (timer) {
      clearTimeout(timer);
      timer = null;
    }

    // 如果距离上次执行时间已经超过delay，立即执行
    if (currentTime - lastExecTime >= delay) {
      fn.apply(this, args);
      lastExecTime = currentTime;
    } else {
      // 否则，设置定时器在剩余时间后执行
      const remainingTime = delay - (currentTime - lastExecTime);
      timer = setTimeout(() => {
        fn.apply(this, args);
        lastExecTime = Date.now();
        timer = null;
      }, remainingTime);
    }
  };

  // 添加取消方法
  throttledFunction.cancel = (): void => {
    if (timer) {
      clearTimeout(timer);
      timer = null;
    }
  };

  return throttledFunction;
}