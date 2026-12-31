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
//判断是否为空字符或null
export function isNullOrEmpty(value: any) {
  if (value == null || value == undefined || String.prototype.trim.call(value) === '' || (typeof value === 'string' && (value.toLowerCase() === 'undefined' || value.toLowerCase() === 'null'))) {
    return true
  } else {
    return false
  }
}
//useModel
const cacheMap = new WeakMap()
export function useVModel(props: any, propName: any, emit: any) {
  return computed({
    get() {
      const propValue = props[propName]
      if (typeof propValue === 'object' && propValue !== null) {
        if (cacheMap.has(propValue)) {
          return cacheMap.get(propValue)
        }
        const proxy = new Proxy(propValue, {
          get(target, key) {
            return Reflect.get(target, key)
          },
          set(target, key, value) {
            emit('update:' + propName, {
              ...target,
              [key]: value,
            })
            return true
          },
        })
        cacheMap.set(propValue, proxy)
        return proxy
      } else {
        return propValue
      }
    },
    set(val) {
      emit('update:' + propName, val)
    },
  })
}
