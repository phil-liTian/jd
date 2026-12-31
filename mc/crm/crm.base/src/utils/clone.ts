/**
 * 深度克隆工具函数
 * 支持克隆对象、数组、Date、RegExp、Map、Set等复杂数据类型
 * 处理循环引用，避免无限递归
 */

/**
 * 深度克隆任意值
 * @param value 要克隆的值
 * @returns 克隆后的值
 */
export function deepClone<T>(value: T): T {
  // 处理 null 和 undefined
  if (value === null || value === undefined) {
    return value;
  }

  // 处理基本类型（string, number, boolean, symbol, bigint）
  if (typeof value !== 'object') {
    return value;
  }

  // 处理 Date
  if (value instanceof Date) {
    return new Date(value.getTime()) as unknown as T;
  }

  // 处理 RegExp
  if (value instanceof RegExp) {
    return new RegExp(value.source, value.flags) as unknown as T;
  }

  // 处理 Map
  if (value instanceof Map) {
    const clonedMap = new Map();
    value.forEach((val, key) => {
      clonedMap.set(deepClone(key), deepClone(val));
    });
    return clonedMap as unknown as T;
  }

  // 处理 Set
  if (value instanceof Set) {
    const clonedSet = new Set();
    value.forEach(val => {
      clonedSet.add(deepClone(val));
    });
    return clonedSet as unknown as T;
  }

  // 处理 Array
  if (Array.isArray(value)) {
    return value.map(item => deepClone(item)) as unknown as T;
  }

  // 处理普通对象
  const clonedObj = {} as T;
  
  // 获取对象的所有属性，包括不可枚举的属性
  const allPropertyNames = Object.getOwnPropertyNames(value);
  const allSymbols = Object.getOwnPropertySymbols(value);
  
  // 克隆所有属性
  allPropertyNames.forEach(key => {
    const descriptor = Object.getOwnPropertyDescriptor(value, key);
    if (descriptor) {
      // 如果属性是访问器属性（getter/setter），直接复制描述符
      if (descriptor.get || descriptor.set) {
        Object.defineProperty(clonedObj, key, descriptor);
      } else {
        // 否则深度克隆属性值
        (clonedObj as any)[key] = deepClone((value as any)[key]);
      }
    }
  });
  
  // 克隆所有 Symbol 属性
  allSymbols.forEach(symbol => {
    const descriptor = Object.getOwnPropertyDescriptor(value, symbol);
    if (descriptor) {
      if (descriptor.get || descriptor.set) {
        Object.defineProperty(clonedObj, symbol, descriptor);
      } else {
        (clonedObj as any)[symbol] = deepClone((value as any)[symbol]);
      }
    }
  });
  
  // 保持原型链
  Object.setPrototypeOf(clonedObj, Object.getPrototypeOf(value));
  
  return clonedObj;
}

/**
 * 带循环引用处理的深度克隆
 * @param value 要克隆的值
 * @param visited 用于检测循环引用的 WeakMap
 * @returns 克隆后的值
 */
export function deepCloneWithCircular<T>(value: T, visited = new WeakMap()): T {
  // 处理 null 和 undefined
  if (value === null || value === undefined) {
    return value;
  }

  // 处理基本类型
  if (typeof value !== 'object') {
    return value;
  }

  // 检查循环引用
  if (visited.has(value as any)) {
    return visited.get(value as any);
  }

  // 处理 Date
  if (value instanceof Date) {
    const clonedDate = new Date(value.getTime());
    visited.set(value as any, clonedDate as any);
    return clonedDate as unknown as T;
  }

  // 处理 RegExp
  if (value instanceof RegExp) {
    const clonedRegExp = new RegExp(value.source, value.flags);
    visited.set(value as any, clonedRegExp as any);
    return clonedRegExp as unknown as T;
  }

  // 处理 Map
  if (value instanceof Map) {
    const clonedMap = new Map();
    visited.set(value as any, clonedMap as any);
    
    value.forEach((val, key) => {
      clonedMap.set(
        deepCloneWithCircular(key, visited),
        deepCloneWithCircular(val, visited)
      );
    });
    
    return clonedMap as unknown as T;
  }

  // 处理 Set
  if (value instanceof Set) {
    const clonedSet = new Set();
    visited.set(value as any, clonedSet as any);
    
    value.forEach(val => {
      clonedSet.add(deepCloneWithCircular(val, visited));
    });
    
    return clonedSet as unknown as T;
  }

  // 处理 Array
  if (Array.isArray(value)) {
    const clonedArray = new Array(value.length);
    visited.set(value as any, clonedArray as any);
    
    for (let i = 0; i < value.length; i++) {
      clonedArray[i] = deepCloneWithCircular(value[i], visited);
    }
    
    return clonedArray as unknown as T;
  }

  // 处理普通对象
  const clonedObj = {} as T;
  visited.set(value as any, clonedObj as any);
  
  // 获取对象的所有属性
  const allPropertyNames = Object.getOwnPropertyNames(value);
  const allSymbols = Object.getOwnPropertySymbols(value);
  
  // 克隆所有属性
  allPropertyNames.forEach(key => {
    const descriptor = Object.getOwnPropertyDescriptor(value, key);
    if (descriptor) {
      if (descriptor.get || descriptor.set) {
        Object.defineProperty(clonedObj, key, descriptor);
      } else {
        (clonedObj as any)[key] = deepCloneWithCircular((value as any)[key], visited);
      }
    }
  });
  
  // 克隆所有 Symbol 属性
  allSymbols.forEach(symbol => {
    const descriptor = Object.getOwnPropertyDescriptor(value, symbol);
    if (descriptor) {
      if (descriptor.get || descriptor.set) {
        Object.defineProperty(clonedObj, symbol, descriptor);
      } else {
        (clonedObj as any)[symbol] = deepCloneWithCircular((value as any)[symbol], visited);
      }
    }
  });
  
  // 保持原型链
  Object.setPrototypeOf(clonedObj, Object.getPrototypeOf(value));
  
  return clonedObj;
}

/**
 * 快速深度克隆（适用于大多数场景）
 * 使用 JSON 方法实现，但不支持函数、undefined、Symbol、循环引用等
 * @param value 要克隆的值
 * @returns 克隆后的值
 */
export function fastDeepClone<T>(value: T): T {
  if (value === null || value === undefined || typeof value !== 'object') {
    return value;
  }
  
  try {
    return JSON.parse(JSON.stringify(value));
  } catch (error) {
    console.warn('Fast deep clone failed, falling back to full deep clone:', error);
    return deepCloneWithCircular(value);
  }
}

// 默认导出深度克隆函数（带循环引用处理）
export default deepCloneWithCircular;