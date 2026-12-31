// 满减活动
export interface MoneyOff {
  ID: number;
  Name: string;
  BeginTime: string;
  EndTime: string;
  OpenBudget: boolean;
  TotalBudget: number;
  RemainBudget: number;
  ShopeRemainBudget: number;
  IsOnline: boolean;
  MoneyOffType: number; // 1=满额立减, 2=满件立减
  MoneyOffDiscountList: MoneyOffDiscount[];
}

// 优惠规则
export interface MoneyOffDiscount {
  ID: number;
  JoinMode: number; // 1=按商户, 2=按商品
  JoinType: number; // 1=全部, 2=部分
  Items: MoneyOffDiscountItem[];
  DiscountRuleList: DiscountRule[];
  DiscountRuleType: number; // 1=满额立减, 2=满件立减
  IsCrossShop: boolean;
  MoneyOffBudgetList: MoneyOffBudget[];
}

// 优惠项
export interface MoneyOffDiscountItem {
  ID: number;
  ShopId: number;
  ShopName: string;
}

// 折扣规则
export interface DiscountRule {
  SatisfyAmount: number;
  Discount: number;
  DiscountType: number; // 1=减金额, 2=打折
  LimitAmount?: number;
}

// 商户预算
export interface MoneyOffBudget {
  ShopId: number;
  TotalBudget: number;
}

// 搜索参数
export interface SearchParams {
  Name: string;
  IsOnline: string;
  PageIndex: number;
  PageSize: number;
  MoneyOffType: number;
  mallId: number;
}

// 删除参数
export interface DeleteParams {
  ID: number;
  mallId: number;
}

// 上线/下线参数
export interface OnlineParams {
  ID: number;
  mallId: number;
}

// 列表响应
export interface ListResponse {
  Code: number;
  Data: MoneyOff[];
  Data2: number; // 总数
  Message: string;
}

// 通用响应
export interface BaseResponse {
  Code: number;
  Message: string;
  success?: boolean;
  err?: string;
}