export interface ResData {
  d: {
    bizCode: number
    data: any
    msg: string
  }
  e: string
  m: number
}

// 坐席信息接口
export interface Agent {
  id: number
  name: string
  tags: string[]
  status: number
  msg: string
  mpUserId: string
  mpUserName: string
  headImg: string
}

// 获取客服列表请求参数
export interface GetKfListParams {
  keyword: string
  mallId: string
  pageIndex: number
  pageSize: number
  scene: number
}

// 客服转接请求参数
export interface KfTransferParams {
  mallId: string
  targetId: string
  targetKfId: number
  memo: string
  kfId: number
}

// 转接组件Props
export interface TransferProps {
  userId: number | string
  show: boolean
  kfId?: number | string
}
