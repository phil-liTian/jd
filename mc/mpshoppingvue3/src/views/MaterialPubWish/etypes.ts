/**
 * 寄语数据项
 */
export interface WishItem {
  ID: number;
  Content: string;
  Sort: number;
  Type?: number;
  LabelBackID?: number;
}

/**
 * 分页查询参数
 */
export interface WishSearchParams {
  MallID: number;
  LabelBackID: number;
  TitleID: number;
  TemplateID: number;
  PageIndex: number;
  PageSize: number;
}

/**
 * 表单数据
 */
export interface WishFormData {
  ID: number;
  MallID: number;
  Type: number;
  LabelBackID: number;
  Content: string;
  Sort: number;
}

/**
 * 分页响应数据
 */
export interface WishPageResponse {
  Data: WishItem[];
  Count: number;
}

/**
 * 获取单个响应数据
 */
export interface WishDetailResponse {
  Data: WishItem;
}