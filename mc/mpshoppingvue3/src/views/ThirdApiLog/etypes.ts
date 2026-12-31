// 接口类型枚举
export interface ApiTypeOption {
  label: string
  value: string
}

// 接口方法枚举
export interface ApiMethodOption {
  label: string
  value: string
}

// 搜索表单
export interface ThirdApiLogSearch {
  apiType: string
  searchID?: string
  method?: string
  traceID?: string
  code?: string
  isError?: string
  sTime?: string
  eTime?: string
  sDate: string
  eDate: string
  pageIndex: number
  pageSize: number
}

// 日志数据项
export interface ThirdApiLogItem {
  ID: string
  TraceID: string
  SearchID: string
  Url: string
  Method: string
  Request: string
  Response: string
  CreateTime: string
  MallID: string
  Time: number
  IsError: boolean
  Code: string
  Desc: string
}

// 表格数据
export interface TableData {
  data: ThirdApiLogItem[]
  total: number
  isLoad: boolean
}

// API 响应
export interface ThirdApiLogResponse {
  Data: ThirdApiLogItem[]
  Count: number
}
