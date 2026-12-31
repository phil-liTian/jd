export const GiftStatus = {
  Frozen: 0,
  Active: 1,
  Expired: 2,
} as const

export type GiftStatusType = (typeof GiftStatus)[keyof typeof GiftStatus]

export const GiftStatusOptions = [
  { label: '全部', value: '' },
  { label: '可兑换', value: GiftStatus.Active },
  { label: '冻结中', value: GiftStatus.Frozen },
  { label: '已过期', value: GiftStatus.Expired },
] as const

export const GiftPayType = {
  FullPoints: 10,
  Mixed: 1,
} as const

export const GiftPayTypeOptions = [
  { label: '全部', value: '' },
  { label: '全积分支付', value: GiftPayType.FullPoints },
  { label: '混合支付', value: GiftPayType.Mixed },
] as const

export const GiftType = {
  MallcooCrm: 1,
  ThirdPartyCrm: 2,
  SyncStock: 3,
} as const

export const GiftTypeOptions = [
  { label: '全部', value: '' },
  { label: 'Mallcoo CRM礼品', value: GiftType.MallcooCrm },
  { label: '第三方CRM礼品', value: GiftType.ThirdPartyCrm },
  { label: '同步库存礼品', value: GiftType.SyncStock },
] as const
