if (!Array.prototype.at) {
  Object.defineProperty(Array.prototype, 'at', {
    value: function (index) {
      // 如果 index 是负数，则将其转换为数组长度加上该数
      index = Math.trunc(index) || 0
      if (index < 0) index += this.length
      // 如果 index 在数组长度内，则返回该元素，否则返回 undefined
      return (index >= 0 && index < this.length) ? this[index] : undefined
    },
    writable: true,
    enumerable: false,
    configurable: true,
  })
}


if (!String.prototype.at) {
  Object.defineProperty(String.prototype, 'at', {
    value: function (index) {
      // 如果 index 是负数，则将其转换为数组长度加上该数
      index = Math.trunc(index) || 0
      if (index < 0) index += this.length
      // 如果 index 在数组长度内，则返回该元素，否则返回 undefined
      return (index >= 0 && index < this.length) ? this[index] : undefined
    },
    writable: true,
    enumerable: false,
    configurable: true,
  })
}


if (!Array.prototype.flatMap) {
  Object.defineProperty(Array.prototype, 'flatMap', {
    value: function (callback, thisArg) {
      if (this === null) {
        throw new TypeError('this is null or not defined')
      }
      if (typeof callback !== 'function') {
        throw new TypeError(`${callback} is not a function`)
      }
      var mapResult = Array.prototype.map.call(this, callback, thisArg)
      return Array.prototype.concat.apply([], mapResult)
    },
    writable: true,
    configurable: true,
  })
}
