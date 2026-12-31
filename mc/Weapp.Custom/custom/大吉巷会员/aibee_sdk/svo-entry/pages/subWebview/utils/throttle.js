// 假设传入参数, 第一个参数为是否强制执行
export function throttle(fn, wait) {
  let timer = null;
  let first = true;
  return function (...args) {
    if (first) { 
      fn(...args)
      first = false;
      timer = setTimeout(() => {
        timer = null
      }, 3000)
      return
    }
    if (timer) {
      return
    }
    timer = setTimeout(() => {
      fn(...args);
      timer = null
    }, wait)
  }
}