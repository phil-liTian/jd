/**
 * 价格计算工具类
 * 根据 priceUtil.js 中的 convertToBonus 方法移植而来
 */

// 全局配置:积分换算比例
let productMoney: number = 0 // 每xx元
let productBonus: number = 0 // 换算的xx积分

/**
 * 设置积分换算比例
 * @param money 每xx元
 * @param bonus 换算的xx积分
 */
export function setPointConfig(money: number, bonus: number) {
  productMoney = money
  productBonus = bonus
}

/**
 * 根据用户输入的总价和需支付金额，按照比例计算出需要扣除的积分
 * 对应原始 priceUtil.js 的 convertToBonus 逻辑
 * @param sumPrice 总价(销售价)
 * @param price 需支付金额
 * @returns 计算后的积分，-1 表示 price > sumPrice 验证失败
 */
export function convertToBonus(sumPrice: number, price: number): number {
  if (!productMoney || productMoney <= 0 || !productBonus || productBonus <= 0) {
    return 0
  }

  // 验证需支付金额不能大于销售价
  if (price > sumPrice) {
    return -1
  }

  // 重新设置需支付金额（处理小数对齐）
  price = setPrice(price, sumPrice)

  // (总价 - 需支付) / 每xx元 * 换算的xx积分，结果向上取整
  let point = accMul(accDiv(accSub(sumPrice, price), productMoney), productBonus)
  point = Math.ceil(point)

  return point
}

/**
 * 根据总价和需支付金额，同时返回调整后的需支付金额和积分
 * 解决 convertToBonus 内部调整了 price 但调用方无法拿到调整后值的问题
 * @param sumPrice 总价(销售价)
 * @param price 需支付金额
 * @returns { price: 调整后的需支付, points: 积分 } 或 null 表示验证失败(price > sumPrice)
 */
export function calcPriceAndBonus(
  sumPrice: number,
  price: number,
): { price: number; points: number } | null {
  if (!productMoney || productMoney <= 0 || !productBonus || productBonus <= 0) {
    // 无积分配置：需支付 = 销售价，积分 = 0
    return { price: sumPrice, points: 0 }
  }

  // 验证需支付金额不能大于销售价
  if (price > sumPrice) {
    return null
  }

  // 重新设置需支付金额（处理小数对齐）
  const adjustedPrice = setPrice(price, sumPrice)

  // (总价 - 需支付) / 每xx元 * 换算的xx积分，结果向上取整
  let point = accMul(accDiv(accSub(sumPrice, adjustedPrice), productMoney), productBonus)
  point = Math.ceil(point)

  return { price: adjustedPrice, points: point }
}

/**
 * 根据总价设置需支付的金额
 * 对应原始 setPrice 函数：保证需支付的小数部分与总价一致，确保积分是整数
 */
function setPrice(price: number, sumPrice: number): number {
  // 当输入需支付为0时，按照全积分计算
  if (price > 0) {
    // 当总价小于1时，不计算积分，全部用金额支付
    if (sumPrice < 1) {
      price = sumPrice
    }
    // 当总价大于等于1时，需支付金额必须包含总价的小数部分，保证积分为整数
    else {
      const sumPriceStr = sumPrice.toString()

      // 获取总价的小数部分
      let sumPriceDecimal = 0
      if (sumPriceStr.indexOf('.') >= 0) {
        sumPriceDecimal = parseFloat('0.' + sumPriceStr.split('.')[1])
      }

      // 如果总数有小数，则直接将小数放到需支付金额里面
      if (sumPriceDecimal > 0) {
        price = accAdd(Math.floor(price), sumPriceDecimal)
      }
      // 如果没有小数，则需支付也不能有小数
      else {
        price = Math.floor(price)
      }
    }
  }

  return price
}

/**
 * 精确加法
 */
function accAdd(arg1: number, arg2: number): number {
  let r1 = 0,
    r2 = 0
  try {
    r1 = arg1.toString().split('.')[1].length
  } catch (e) {
    r1 = 0
  }
  try {
    r2 = arg2.toString().split('.')[1].length
  } catch (e) {
    r2 = 0
  }
  const m = Math.pow(10, Math.max(r1, r2))
  return (Math.round(arg1 * m) + Math.round(arg2 * m)) / m
}

/**
 * 精确减法
 */
function accSub(arg1: number, arg2: number): number {
  let r1 = 0,
    r2 = 0,
    m = 0,
    n = 0
  try {
    r1 = arg1.toString().split('.')[1].length
  } catch (e) {
    r1 = 0
  }
  try {
    r2 = arg2.toString().split('.')[1].length
  } catch (e) {
    r2 = 0
  }
  m = Math.pow(10, Math.max(r1, r2))
  n = r1 >= r2 ? r1 : r2
  return Number(((arg1 * m - arg2 * m) / m).toFixed(n))
}

/**
 * 精确乘法
 */
function accMul(arg1: number, arg2: number): number {
  const s1 = arg1.toString()
  let ps = s1.split('.')
  const n1 = ps[1] ? ps[1].length : 0

  const s2 = arg2.toString()
  ps = s2.split('.')
  const n2 = ps[1] ? ps[1].length : 0

  const n = n1 + n2
  let s = Number(s1.replace('.', '')) * Number(s2.replace('.', ''))
  s = movePoint(s.toString(), -n)
  return Number(s)
}

/**
 * 精确除法
 */
function accDiv(arg1: number, arg2: number): number {
  const s1 = arg1.toString()
  let ps = s1.split('.')
  const n1 = ps[1] ? ps[1].length : 0

  const s2 = arg2.toString()
  ps = s2.split('.')
  const n2 = ps[1] ? ps[1].length : 0

  const n = n1 - n2
  let s = Number(s1.replace('.', '')) / Number(s2.replace('.', ''))
  s = movePoint(s.toString(), -n)
  return Number(s)
}

/**
 * 移动小数点位置
 * @param scale 要移位的刻度(正数表示向右移;负数表示向左移动;0返回原值)
 */
function movePoint(s: string, scale: number): string {
  if (scale >= 0) return movePointRight(s, scale)
  else return movePointLeft(s, -scale)
}

function movePointLeft(s: string, scale: number): string {
  let s1 = '',
    s2 = '',
    ch = '.'
  let sign = ''

  if (scale <= 0) return s
  const ps = s.split('.')
  s1 = ps[0] ? ps[0] : ''
  s2 = ps[1] ? ps[1] : ''
  if (s1.slice(0, 1) == '-') {
    s1 = s1.slice(1)
    sign = '-'
  }
  if (s1.length <= scale) {
    ch = '0.'
    s1 = s1.padStart(scale, '0')
  }
  return sign + s1.slice(0, -scale) + ch + s1.slice(-scale) + s2
}

function movePointRight(s: string, scale: number): string {
  let s1 = '',
    s2 = '',
    ch = '.'
  if (scale <= 0) return s
  const ps = s.split('.')
  s1 = ps[0] ? ps[0] : ''
  s2 = ps[1] ? ps[1] : ''
  if (s2.length <= scale) {
    ch = ''
    s2 = s2.padEnd(scale, '0')
  }
  return s1 + s2.slice(0, scale) + ch + s2.slice(scale, s2.length)
}