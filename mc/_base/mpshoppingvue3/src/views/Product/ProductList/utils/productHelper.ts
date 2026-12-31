import type { ProductInfo, ProductSpecInfo, ProductSpecExpenses } from '../etypes'

/**
 * 获取该商品的默认sku的售价的中文描述
 * 参考C# ProductHelperCore.GetPriceDesc方法
 * @param product 商品实体
 * @param specDescList 该商品拥有的所有sku
 * @param specExpenList 该商品拥有的所有sku的所有价格
 * @param showSumPrice 是否显示总价
 * @returns 价格描述字符串
 */
export function GetPriceDesc(
  product: ProductInfo,
  specDescList: ProductSpecInfo[],
  specExpenList: ProductSpecExpenses[],
  showSumPrice = false
): string {
  const specExten = GetDefault(product, specDescList, specExpenList)
  if (!specExten) {
    return ''
  }

  if (showSumPrice) {
    return formatPrice(specExten.SumPrice || 0, 0)
  } else {
    return formatPrice(specExten.Price, specExten.Points || 0)
  }
}

/**
 * 获取默认规格的售价
 * 参考C# ProductHelperCore.GetDefault方法
 * @param product 商品实体
 * @param specDescList 规格集合
 * @param specExpenList 规格对应的价格集合
 * @returns 默认规格的价格信息
 */
export function GetDefault(
  product: ProductInfo,
  specDescList: ProductSpecInfo[],
  specExpenList: ProductSpecExpenses[]
): ProductSpecExpenses | null {
  if (!product || !specDescList || specDescList.length === 0 || !specExpenList || specExpenList.length === 0) {
    return null
  }

  // 查找标记为默认的规格
  const specDefault = specDescList.find((x) => x.IsDefault) || specDescList[0]
  
  // 查找对应的价格信息
  const specExten = specExpenList.find(
    (x) => x.ProductID === product.ID && x.ProductSpecID === specDefault.ID
  )

  return specExten || null
}

/**
 * 获取该商品的默认sku的成本价
 * 参考C# ProductHelperCore.GetCostPriceDesc方法
 * @param product 商品实体
 * @param specDescList 该商品拥有的所有sku
 * @param specExpenList 该商品拥有的所有sku的所有价格
 * @returns 成本价描述字符串
 */
export function GetCostPriceDesc(
  product: ProductInfo,
  specDescList: ProductSpecInfo[],
  specExpenList: ProductSpecExpenses[]
): string {
  const specExten = GetDefault(product, specDescList, specExpenList)
  if (!specExten) {
    return '--'
  }

  return specExten.CostPrice?.toString() || '--'
}

/**
 * 格式化价格显示
 * 参考C# ProductHelper.GetPriceDesc方法
 * @param price 价格
 * @param points 积分
 * @returns 格式化后的价格字符串
 */
function formatPrice(price: number, points: number = 0): string {
  const priceStr = price > 0 ? `¥${price.toFixed(2)}` : ''
  const pointsStr = points > 0 ? `${points}积分` : ''

  if (priceStr && pointsStr) {
    return `${priceStr}+${pointsStr}`
  } else if (priceStr) {
    return priceStr
  } else if (pointsStr) {
    return pointsStr
  }

  return ''
}