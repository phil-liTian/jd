/**
 * 消息配置项
 */
export interface MessageConfigItem {
  /** 标题 */
  title: string
  /** 类型：1-带时间选择 2-固定前多少时间 */
  type: number
  /** 标签 */
  label: string
  /** 消息类型：14-提货到期 16-商品开售 17-自提到期 */
  MessageType: number
  /** 推送类型：1-提前X天Y点 2-前X小时/分钟 */
  PushType: number
  /** 天数 */
  Days: string
  /** 小时/分钟数 */
  Hours: string
  /** 时间 (HH:mm) */
  Time: string
}

/**
 * 获取消息配置响应
 */
export interface MessageConfigResponse {
  /** 配置列表 */
  Configs: MessageConfigItem[]
}

/**
 * 保存消息配置请求
 */
export interface SaveMessageConfigRequest {
  /** 商场ID */
  mallId: number
  /** 配置列表 */
  configs: MessageConfigItem[]
}

/**
 * 通用响应
 */
export interface Result<T = any> {
  /** 状态码 */
  Code: number
  /** 消息 */
  Message?: string
  /** 数据 */
  Data?: T
}