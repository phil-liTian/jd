import store from '@/store'

/**
 * 支付方式配置
 */
export interface PayTypeOption {
  value: number
  label: string
}

/**
 * 获取支付方式列表
 * @param mallId 商场ID，可选，默认为当前商场ID
 * @returns 支付方式列表
 */
export function getPayTypeOptions(mallId?: number): PayTypeOption[] {
  const currentMallId = mallId ?? store.getters.mallId ?? 0
  const list: PayTypeOption[] = [
    { value: 1, label: '支付宝' },
    { value: 2, label: '微信' },
    { value: 3, label: '银联全渠道' },
    { value: 4, label: '平安付' },
    { value: 5, label: '会员积分' },
    { value: 6, label: '钱+积分混合' },
    { value: 7, label: '微信电商收付通' },
  ]

  // 星河的商场展示星河提货卡（与后端 OrderHelper.OwnPayType 顺序一致）
  if (currentMallId === 10307 || currentMallId === 12706 || currentMallId === 12666 || currentMallId === 0) {
    list.push({ value: 8, label: '星河提货卡' })
  }

  // 抖音支付（无条件添加，与后端顺序一致）
  list.push({ value: 9, label: '抖音支付' })

  // 卓悦汇商场展示小程序钱包支付
  if (currentMallId === 11958 || currentMallId === 10365 || currentMallId === 0) {
    list.push({ value: 10, label: '卓悦汇小程序钱包支付' })
  }

  return list
}