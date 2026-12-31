import { ObservableValue } from "../types/observablevalue"

/**
 * observable - 创建可观察对象
 * 对应源码: source/mobx/src/api/observable.ts
 *
 * 使用 Proxy 代理对象属性的 get/set，
 * 每个属性对应一个 ObservableValue 实例
 */
export function observable<T extends object>(target: T): T {
  const observableValues = new Map<PropertyKey, ObservableValue<any>>()

  // 初始化所有属性为 ObservableValue
  for (const key of Object.keys(target)) {
    const value = (target as any)[key]
    // 如果值是对象，递归 observable 化
    if (value !== null && typeof value === "object" && !Array.isArray(value)) {
      observableValues.set(key, new ObservableValue(observable(value)))
    } else {
      observableValues.set(key, new ObservableValue(value))
    }
  }

  return new Proxy(target, {
    get(_, prop) {
      const obsValue = observableValues.get(prop)
      if (obsValue) {
        return obsValue.get()
      }
      return (target as any)[prop]
    },
    set(_, prop, value) {
      let obsValue = observableValues.get(prop)
      if (obsValue) {
        obsValue.set(value)
      } else {
        // 新属性
        obsValue = new ObservableValue(value)
        observableValues.set(prop, obsValue)
      }
      return true
    },
  })
}

/**
 * observable.box - 创建可观察的单值包装
 * 对应源码: source/mobx/src/api/observable.ts - observableFactories.box
 */
observable.box = function <T>(value: T) {
  const obs = new ObservableValue(value)
  return {
    get: () => obs.get(),
    set: (newValue: T) => obs.set(newValue),
  }
}