/**
 * 商场数据字典项
 */
export interface MallDataDictItem {
  ID: number
  MallID: number
  DictType: string
  DictTypeDesc: string
  Content: string
  Status: number
  StatusDesc: string
  CreateTime: string
}

/**
 * 查询表单数据
 */
export interface MallDataDictFormData {
  mallId: number
  dictType: string
  pageIndex: number
  pageSize: number
}

/**
 * 保存表单数据
 */
export interface MallDataDictSaveForm {
  id: number
  mallId: number
  dictType: string
  content: string
}

/**
 * 表格数据
 */
export interface TableData {
  pageIndex: number
  pageSize: number
  total: number
  list: MallDataDictItem[]
}