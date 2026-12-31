export interface WeChatActSearch {
  MallID?: number
  ShopID?: number
  PageIndex: number
  PageSize: number
  Keyword?: string
  StartTime?: string
  EndTime?: string
}

export interface WeChatActDomain {
  WeChatActs?: any[]
  Count?: number
}

export interface ImportExcelRequest {
  MallID: number
  ShopID?: number
  cusFile: File
  name: string
}

export interface File {
  name: string
  content: File
}
