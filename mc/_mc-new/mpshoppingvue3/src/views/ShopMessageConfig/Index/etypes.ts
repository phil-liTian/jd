// 短信提醒配置
export interface ShopMessageConfig {
  ID?: number
  IsRemind?: boolean
  Phone?: string
  SmsTemplate?: string
  IsReturnRemind?: boolean
  ReturnRemindPhone?: string
  ReturnSmsTemplate?: string
  IsWaitSendRemind?: boolean
  WaitSendRemindPhone?: string
  WaitSendSmsTemplate?: string
}

// 获取配置请求参数
export interface GetShopMessageConfigParams {
  mallId?: number
  shopId?: number
}

// 保存配置请求参数
export interface SaveShopMessageConfigParams {
  id?: number
  isRemind?: boolean
  phone?: string
  smsTemplate?: string
  isReturnRemind?: boolean
  returnRemindPhone?: string
  returnSmsTemplate?: string
  isWaitSendRemind?: boolean
  waitSendRemindPhone?: string
  waitSendSmsTemplate?: string
}
