export interface IApiConfig {
  author: string
  url: string
  method: 'get' | 'post'
}
export interface PagerParams  {
  lastId?: number
  prePageIndex?: number
  pageIndex: number
  pageSize: number
  usePage: boolean
}

export type BizResult<T> = T

export interface PagerResult<T>  {
  data: T[],
  pageIndex: number,
  pageSize: number,
  totalCount: number,
}

export type ErrorResult = {
  d: {
    bizCode: number
    msg: string
  }
}
