/**
 * 商户协议类型定义
 */
export interface MallAgreement {
  /** 协议ID */
  ID: number
  /** 商场ID */
  MallID: number
  /** 协议标题 */
  Title: string
  /** 协议内容 */
  Content: string
}