/**
 * 评论模块类型定义
 */

/**
 * 评论项
 */
export interface CommentItem {
  ID: number
  RefName: string
  OrderNo: string
  OrderID: number
  NickName: string
  Content: string
  Score: number
  CommentTime: string
  ShopID: number
  MallID: number
  Images?: string[]
}

/**
 * 评论搜索表单
 */
export interface CommentSearchForm {
  ProductName?: string
  OrderNo?: string
  Content?: string
  StartTime?: string
  EndTime?: string
  PageIndex?: number
  PageSize?: number
  MallID?: number
  ShopID?: number
}

/**
 * 评论配置表单
 */
export interface CommentConfigForm {
  IsHideCommont: boolean
  mallId?: number
}

/**
 * 评论列表响应
 */
export interface CommentListResponse {
  Comments: CommentItem[]
  Count: number
  Page?: string
  DictImg?: Record<number, string[]>
}

/**
 * 评论列表请求参数
 */
export interface CommentSearchRequest {
  ProductName?: string
  OrderNo?: string
  Content?: string
  StartTime?: string
  EndTime?: string
  PageIndex: number
  PageSize: number
  MallID: number
  ShopID?: number
}