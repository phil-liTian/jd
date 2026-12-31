export interface HighwayInfoDTO {
  creatorId: number
  creator: string
  updatorId: number
  updator: string
  createTime: string
  updateTime: string
  id: number
  highWayCode: string
  highWaySimpleName: string
  highwayClassification: number
  bizStatus: number
}

export interface HighwayDTO {
  highWayCode: string
  highWaySimpleName: string
}

export interface CreateSaveHighwayRequest {
  id?: number
  highwayClassification?: number 
  bizStatus?: number
  highWayCode?: string
  highWaySimpleName?: string
}

export interface CreateSaveHighwayResponse {
  success: boolean
}
