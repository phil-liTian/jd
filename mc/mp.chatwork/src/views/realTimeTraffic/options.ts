import { FormItemType, type FormItem } from '@/components/formItem/types'
import { createFormItem } from '@/components/formItem/utils'
import type { TableColumn } from '@/types/table'
import type { RealTimeTrafficDto } from '@/api/realTimeTraffic'

export const tabList = [
  {
    label: '高速',
    value: 1,
  },
  {
    label: '收费站',
    value: 2,
  },
  {
    label: '服务区',
    value: 3,
  },
]

export const formItemListBase: FormItem[] = [
  createFormItem({
    label: '高速公路',
    type: FormItemType.Input,
    key: 'roadName',
    placeholder: '请输入关键字',
  }),
]

const roadConditionTypeOptions = [
  { label: '全部', value: '' },
  { label: '事故', value: 1 },
  { label: '管制', value: 2 },
  { label: '养护', value: 3 },
  { label: '其他', value: 4 },
  { label: '正常', value: 5 },
  { label: '关闭', value: 6 },
]
export const directionOptions = [
  { label: '出口', value: 1 },
  { label: '入口', value: 2 },
  { label: '出入口', value: 3 },
]

const createRoadConditionTypeFormItem = (options: { label: string; value: string | number }[]): FormItem =>
  createFormItem({
    label: '路况类型',
    type: FormItemType.Select,
    key: 'roadConditionType',
    options,
  })

export const formItemList1: FormItem[] = [
  createRoadConditionTypeFormItem([
    { label: '全部', value: '' },
    { label: '事故', value: 1 },
    { label: '管制', value: 2 },
    { label: '养护', value: 3 },
    { label: '其他', value: 4 },
  ]),
  createFormItem({
    label: '发布状态',
    type: FormItemType.Select,
    key: 'publishStatus',
    options: [
      { label: '全部', value: '' },
      { label: '已上线', value: '1' },
      { label: '已下线', value: '2' },
    ],
  }),
]

export const formItemList2: FormItem[] = [
  createFormItem({
    label: '收费站',
    type: FormItemType.Input,
    key: 'tollStation',
    placeholder: '请输入关键字',
  }),
  createRoadConditionTypeFormItem([
    { label: '全部', value: '' },
    { label: '正常', value: 5 },
    { label: '管制', value: 2 },
    { label: '关闭', value: 6 },
    { label: '其他', value: 4 },
  ]),
]

export const formItemList3: FormItem[] = [
  createFormItem({
    label: '服务区',
    type: FormItemType.Input,
    key: 'serviceStation',
    placeholder: '请输入关键字',
  }),
  createRoadConditionTypeFormItem([
    { label: '全部', value: '' },
    { label: '正常', value: 5 },
    { label: '关闭', value: 6 },
    { label: '管制', value: 2 },
  ]),
]

const roadConditionTypeItem = {
  key: 'roadConditionType',
  label: '路况类型',
  formatter: (row: RealTimeTrafficDto) => {
    const option = roadConditionTypeOptions.find((opt) => opt.value === row.roadConditionType)
    return option ? option.label : '未知'
  },
}

export const table1Columns: TableColumn<RealTimeTrafficDto>[] = [
  roadConditionTypeItem,
  { key: 'expresswayName', label: '所属高速' },
  { key: 'expresswaySection', label: '高速路段' },
  { key: 'destination', label: '方向' },
  { key: 'roadConditionDetails', label: '详情信息' },
  { key: 'createTime', label: '发布时间' },
  // {
  //   key: 'maintainTimeStart',
  //   label: '养护时段',
  //   formatter: (row: RealTimeTrafficDto) => {
  //     if (row.maintainTimeStart && row.maintainTimeEnd) {
  //       return `${new Date(row.maintainTimeStart).toLocaleString()} - ${new Date(row.maintainTimeEnd).toLocaleString()}`
  //     }
  //     return '-'
  //   },
  // },
  {
    key: 'releaseStatus',
    label: '显示状态',
    formatter: (row: RealTimeTrafficDto) => (row.releaseStatus === 1 ? '已上线' : '已下线'),
  },
]

export const table2Columns: TableColumn<RealTimeTrafficDto>[] = [
  roadConditionTypeItem,
  { key: 'expresswayName', label: '所属高速' },
  // { key: 'expresswaySection', label: '高速路段' },
  { key: 'serviceAreaName', label: '收费站(方向）', formatter: (row: RealTimeTrafficDto) => `${row.serviceAreaName}(${directionOptions.find((opt) => opt.value === row.direction)?.label || ''})` },
  { key: 'roadConditionDetails', label: '详情信息' },
  { key: 'createTime', label: '发布时间' },
  {
    key: 'releaseStatus',
    label: '显示状态',
    formatter: (row: RealTimeTrafficDto) => (row.releaseStatus === 1 ? '已上线' : '已下线'),
  },
]

export const table3Columns: TableColumn<RealTimeTrafficDto>[] = [
  roadConditionTypeItem,
  { key: 'expresswayName', label: '所属高速' },
  { key: 'serviceAreaName', label: '服务区' },
  { key: 'roadConditionDetails', label: '详情信息' },
  { key: 'createTime', label: '发布时间' },
  {
    key: 'releaseStatus',
    label: '显示状态',
    formatter: (row: RealTimeTrafficDto) => (row.releaseStatus === 1 ? '已上线' : '已下线'),
  },
]
