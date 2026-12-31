export interface ShopShowConfigSearch {
  PageIndex: number
  PageSize: number
  MallID?: number
  ShopName?: string
  Status?: number
  IsConsume?: number
  CanApproveReturn?: number
  Floor?: number
}

export interface ShopShowConfigDomain {
  ShopShowListModelList?: any[]
  Count?: number
  Page?: string
}

export interface UpdateShopShowRequest {
  ID?: number
  ShopShowModelID?: number
  [key: string]: any
}

export interface ShopConfigDomain {
  [key: string]: any
}
