/**
 * 账号配置模型
 */
export interface MallAccountConfigModel {
  ID: number
  MallID: number
  Account: string
  AccountUserID: number
  Mobile: string
  Name: string
  Type: number // 1:按楼层 2:按商铺
  BusinessModule: number[] // 10:商户管理 20:商品管理 30:订单管理
  BusinessModuleList?: string[]
  FloorList?: Array<{ ID: number; Name: string }>
  FloorIDList?: number[]
  ShopList?: string[]
  ShopIDList?: number[]
  Status: number // 0:禁用 1:启用
  UpdateTime: string
  Updator: string
}

/**
 * 楼层模型
 */
export interface FloorModel {
  ID: number
  Name: string
}

/**
 * 商场账号模型
 */
export interface ShopCMSUserModel {
  ID: number
  Name: string
  Mobile?: string
  NickName?: string
}

/**
 * 楼层店铺模型
 */
export interface FloorShopModel {
  ID: number
  Name: string
  FloorID?: number
  FloorName?: string
}

/**
 * 商铺项
 */
export interface ShopItem {
  ShopID: number
  Name: string
}

/**
 * 楼层商铺列表项
 */
export interface FloorShopListItem {
  ID: number
  Name: string
  ShopList: ShopItem[]
}