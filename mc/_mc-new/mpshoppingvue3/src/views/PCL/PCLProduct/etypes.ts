/**
 * 商品渠道
 */
export interface ProductChannel {
  /** ID */
  ID: number
  /** 渠道名称 */
  Name: string
  /** 来源类型 */
  SourceType: number
  /** 来源类型名称 */
  SourceTypeName?: string
}

/**
 * 商品搜索条件
 */
export interface ProductSearch {
  /** 页码 */
  PageIndex: number
  /** 页大小 */
  PageSize: number
  /** 是否上架状态 */
  OnSaleStatus: number
  /** 渠道ID */
  ChannelID: number
  /** 状态 */
  Status?: number
  /** 商品名称 */
  Name?: string
  /** 商品编码 */
  Code?: string
  /** 商品Sku编码 */
  SkuCode?: string
  /** 商品组ID */
  GroupID?: number
  /** 是否PCL商品 */
  IsPCL?: boolean
}

/**
 * 商品
 */
export interface Product {
  /** ID */
  ID: number
  /** 商品名称 */
  Name: string
  /** 商品编码 */
  Code: string
  /** 成本价 */
  CostPrice: number
  /** 市场价 */
  MarketPrice: number
  /** 售价 */
  Price: number
  /** 库存 */
  StoreCount: number
  /** 所属渠道名称 */
  ChannelName: string
  /** 创建时间 */
  CreateTime: string
  /** 状态名称 */
  StatusName: string
  /** 上架状态名称 */
  OnSaleStatusName: string
  /** 状态 */
  Status: number
  /** 上架状态 */
  OnSaleStatus: number
  /** 商品图片URL */
  PhotoUrl?: string
  /** 上架时间 */
  OnSaleTime?: string
  /** 商场ID */
  MallID?: number
  /** 商品组ID */
  GroupID?: number
  /** 规格描述 */
  Specs?: ProductSpec[]
}

/**
 * 商品规格
 */
export interface ProductSpec {
  /** 规格ID */
  ID: number
  /** 商品ID */
  ProductID: number
  /** 规格属性值名称 */
  PropertyValueNames: string
  /** 库存 */
  StoreCount: number
  /** 价格 */
  Price: number
  /** 成本价 */
  CostPrice: number
  /** 状态 */
  Status: number
  /** 销售数量 */
  SaleCount?: number
}

/**
 * 商品域模型
 */
export interface ProductDomain {
  /** 商品列表 */
  Products: Product[]
  /** 总数 */
  Total: number
  /** 商品渠道列表 */
  ProductChannels: ProductChannel[]
  /** 商品规格列表 */
  ProductSaleDescs: ProductSpec[]
  /** 商品渠道映射列表 */
  ProductChannelMapList: ProductChannelMap[]
  /** 商品图片URL列表 */
  PhotoUrls: ProductPhotoUrl[]
  /** 商场字典 */
  MallDict: Record<number, string>
  /** 商品扩展信息 */
  ProductExpands: ProductExpand[]
}

/**
 * 商品渠道映射
 */
export interface ProductChannelMap {
  /** 商品ID */
  ProductID: number
  /** 渠道信息 */
  ProductChannel: ProductChannel
  /** 其他字段 */
  [key: string]: any
}

/**
 * 商品图片URL
 */
export interface ProductPhotoUrl {
  /** 关联ID */
  RID: number
  /** 图片URL */
  Url: string
}

/**
 * 商品扩展信息
 */
export interface ProductExpand {
  /** 商品ID */
  ProductId: number
  /** 税率 */
  Tax: number
  /** 增值税税率 */
  VATTax: number
  /** 税率分类编码 */
  TaxCategoryCode: string
  /** 是否禁止开票 */
  BanTax: boolean
}

/**
 * 商品规格费用
 */
export interface ProductSpecExpense {
  /** 商品ID */
  ProductID: number
  /** 规格ID */
  SpecID: number
  /** 费用 */
  Expense: number
}

/**
 * 商品组
 */
export interface ProductGroup {
  /** ID */
  ID: number
  /** 商品组名称 */
  Name: string
  /** 创建时间 */
  CreateTime: string
}

/**
 * JD商品信息
 */
export interface JDProduct {
  /** 商品ID */
  ID: number
  /** 商品名称 */
  Name: string
  /** 商品编码 */
  Code: string
  /** 价格 */
  Price: number
  /** 库存 */
  StoreCount: number
  /** 规格列表 */
  Skus: JDSku[]
}

/**
 * 商场信息
 */
export interface Mall {
  /** 商场ID */
  MallID: number
  /** 商场名称 */
  MallName: string
  /** 主ID */
  MainID?: string
  /** 商场Logo */
  MallLogo?: string
  /** 楼层列表 */
  FloorList?: any[]
  /** 地址 */
  Address?: string
  /** 省份 */
  Province?: string
  /** 省份ID */
  ProvinceID?: number
  /** 城市 */
  City?: string
  /** 城市ID */
  CityID?: number
  /** 区县 */
  District?: string
  /** 区县ID */
  DistrictID?: number
  /** 电话 */
  Telphone?: string
  /** 排名 */
  Rank?: number
  /** 是否有地图导航 */
  IsHaveMapRoute?: boolean
  /** 是否支持网页导航 */
  IsSupWebNavi?: boolean
  /** 位置信息 */
  Location?: {
    longitude: number
    latitude: number
  }
}

/**
 * 商户信息
 */
export interface Shop {
  /** 楼层ID */
  FloorID: number
  /** 楼层名称 */
  FloorName?: string
  /** 商场ID */
  MallID: number
  /** 商场名称 */
  MallName?: string
  /** 商户ID */
  ShopID: number
  /** 商户名称 */
  ShopName: string
  /** 商户编码 */
  ShopCode?: string
  /** 副名称 */
  SecondaryName?: string
  /** 拼音 */
  PinYin?: string
  /** 商户类型 */
  ShopType?: number
  /** Logo */
  Logo?: string
  /** 照片 */
  Photo?: string
  /** 标签列表 */
  TagList?: any[]
  /** 业态分类ID */
  CommercialTypeID?: number
  /** 业态分类名称 */
  CommercialTypeName?: string
  /** 子业态分类ID */
  SubCommercialTypeID?: number
  /** 子业态分类名称 */
  SubCommercialTypeName?: string
  /** 分类颜色 */
  CategoryColor?: string
  /** 楼层ID */
  BlockID?: number
  /** 楼层名称 */
  BlockName?: string
  /** 商户楼层列表 */
  ShopFloorList?: any[]
  /** 是否有促销 */
  HasPromotion?: boolean
  /** 是否有活动 */
  HasActivity?: boolean
  /** 是否有团购 */
  HasGroupon?: boolean
  /** 促销名称 */
  PromotionName?: string
  /** 运营状态 */
  OpStatus?: number
  /** 营业时间 */
  BusinessHours?: string
  /** 面积 */
  Area?: number
  /** 状态 */
  Status?: number
  /** 门牌号 */
  DoorNo?: string
  /** 人均消费 */
  PerCost?: number
  /** 电话 */
  Phone?: string
  /** 电话列表 */
  TelphoneList?: string[]
  /** 描述 */
  Desc?: string
  /** 更新时间 */
  UpdateTime?: string
  /** 促销结束时间 */
  PromotionEndTime?: string
  /** 促销信息 */
  PromotionInfo?: string
  /** 商户模式 */
  ShopMode?: number
  /** 地址 */
  Address?: string
  /** 是否积分商户 */
  IsBonusShop?: boolean
  /** 主ID */
  MainID?: string
  /** 角标 */
  Corner?: string
}

/**
 * JD商品规格
 */
export interface JDSku {
  /** 规格ID */
  ID: number
  /** 规格编码 */
  SkuCode: string
  /** 规格属性值名称 */
  PropertyValueNames: string
  /** 价格 */
  Price: number
  /** 库存 */
  StoreCount: number
}

/**
 * 导入项目商品信息
 */
export interface GroupImportProduct {
  /** 商品ID */
  ProductID: number
  /** 商品编码 */
  ProductCode: string
  /** 商品名称 */
  ProductName: string
  /** 图片 */
  Photo: string
  /** 商户名称 */
  ShopName: string
  /** 规格属性值名称 */
  PropertyValueNames: string
  /** 库存 */
  StoreCount: number
  /** 价格 */
  SalePrice: number
  /** 上架状态 */
  OnSaleStatusDesc: string
  /** 一级分类名称 */
  Category1Name: string
  /** 二级分类名称 */
  Category2Name: string
  /** 商品组ID */
  GroupID: number
}

/**
 * 商品分类
 */
export interface CustomerCategory {
  /** 分类ID */
  ID: number
  /** 分类名称 */
  Name: string
  /** 父分类ID */
  ParentID: number
  /** 分类级别 */
  Level: number
  /** 子分类列表 */
  Children?: CustomerCategory[]
}