export const PrivacyType = {
  1: '平台模板',
  2: '自定义',
}

export const MiniAppType = {
  1: '微信小程序',
  2: '支付宝小程序',
  3: '云闪付小程序',
}

export const ConcatOptions = [
  { value: 1, name: '邮箱' },
  { value: 2, name: '手机号' },
  { value: 3, name: 'QQ号' },
  { value: 4, name: '微信号' },
]

export const mSysfunction = {
  //使用已有项目隐私协议
  customPrivacyType: 2,
}

export function to(promise: Promise<any>): Promise<any> {
  return promise
    .then((data) => {
      return [null, data]
    })
    .catch((err) => [err])
}
import { ref } from 'vue'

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
