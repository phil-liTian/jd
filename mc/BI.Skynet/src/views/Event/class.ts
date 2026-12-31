import { ElLoading } from 'element-plus'
/**组合事件 */
export interface CondEventSimple {
  id?: number
  name: string
  nameZh: string
  nameEn?: string
  category?: number
  isVisible: boolean
  projectIDs?: number[]
  isRealtime: boolean
  storageEvents: string[]
  isDetail: boolean
}

/**事件字段关系 */
export interface EventFieldRelation {
  condbizfield: number
  condEventField?: CondEventField
  storageEventFields: StorageEventField[]
  isVisible: boolean
  isCommon: boolean
  position: number
}

export interface CondEventField {
  condbizfield?: number
  fieldId: number
  field: string
  nameZh?: string
  nameEn?: string
  dataType: number
  projectIDs: number[]
  groupIDs: number[]
  usage: string
}

export interface BaseEventField {
  baseEvent?: number
  bizdbfield?: number
  fieldId: number
  field: string
  nameZh?: string
  nameEn?: string
  dataType: number
  isExpression: boolean
}

export interface ApiEventField {
  apiEvent?: number
  apidbfield?: number
  fieldId: number
  field: string
  nameZh?: string
  nameEn?: string
  dataType: number
  required: boolean
}

export interface StorageEventField {
  dbEventField?: BaseEventField
  apiEventField?: ApiEventField
}

/**字典 */
export interface ApibaseeventList {
  [k: number]: number
}

/**DB事件 */
export interface BaseEvent {
  originId?: number
  baseEvent?: any
  condEvent?: number
  name: string
  nameZh: string
  nameEn: string
  table: string
  tables?: any
  invalidEventTable: string
  realtimeTable: string
  isRealtime: boolean
  filter: any
  disabled?: boolean
  tableId?: any
  tableSource?: any
  dataSource?: number
}

/**DB事件通用字段 */
export interface EventdbField {
  id: number
  field: string
  type: number
  isPartition: boolean
  disabled: boolean
}

/**API事件 */
export interface APIEvent {
  originId?: number
  apiEvent?: number | string | undefined
  baseEvent: number
  name: string
  nameZh: string
  nameEn: string
  identifier: string
  identifierPriorities: string
  useims: boolean
  visible: boolean
  description: string
  realtimeMode: number
  malls: number[]
}

/**组合事件 */
export interface CondEvent {
  originId?: any
  condEvent?: any
  name: string
  nameZh: string
  nameEn: string
  category?: number
  visible: boolean
  scope: string
  projectIDs: number[]
  groupIDs: number[]
  usage: string
  projects?: string
  description: string
  position?: any
  eventDataType?: number
  isDetail: boolean
  aiDescription?: string
}

/**组合事件字段 */
export interface CondEventBizField {
  id?: any
  condEvent: number
  bizField?: number
  nameZh: string
  nameEn: string
  unitZh: string
  unitEn: string
  displayType?: any
  defaultZh: string
  defaultEn: string
  position: any
  usages?: number
  usageList: number[]
  isVisible: boolean
  isCommon: boolean
  description: string
  dataType: number
  isPercent: boolean
  projectIDs: number[]
  groupIDs: number[]
  usage: string
}

/**表达式字段 */
export interface BizdbExpressionfield {
  bizdbfield?: number
  field: string
  expressionfieldsbiz: string
  dataType?: number
  fieldId?: number
}

export interface Enum {
  id: number
  code: string
  name: string
  disabled?: boolean
}

export interface SelectItem {
  id: number
  name: string
  desc?: string
  disabled?: boolean
  dataType?: number
}

export interface Eventbizfield {
  nameZh: string
  disabled: boolean
  field: string
  id: number
  proxy: string
  type: number
}

export interface Apibizfield {
  apiEvent: number
  apiField: number
  type: number
  dataType: string
  nameZh: string
  nameEn: string
  field: string
  disabled: boolean
  position: number | string | undefined
  id: any
  isVisible: boolean
  needCheck: boolean
}

export interface Eventapifield {
  nameZh: string
  disabled: boolean
  field: string
  id: number
  proxy?: string
  type: number
}
