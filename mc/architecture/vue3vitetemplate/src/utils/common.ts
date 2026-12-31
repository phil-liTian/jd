//判断是否为空字符或null
export function isNullOrEmpty(value: any) {
  if (
    value == null ||
    value == undefined ||
    String.prototype.trim.call(value) === '' ||
    (typeof value === 'string' && (value.toLowerCase() === 'undefined' || value.toLowerCase() === 'null'))
  ) {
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
