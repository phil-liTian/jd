import { type FormItem, FormItemType } from '@/components/formItem/types'
import type { TableColumn } from '@/types/table'
import type { HighwayInfoDTO } from '@/api/types/highway'

export const highwayClassificationOptions = [
  { label: '全部', value: '' },
  { label: '国家级（G）', value: 1 },
  { label: '省道（S）', value: 2 },
]
const bizStatusOptions = [
      { label: '全部', value: '' },
      { label: '开启', value: 1 },
      { label: '禁用', value: 2 },
    ]
export const formItemList: FormItem[] = [
  {
    key: 'highwayKey',
    label: '高速公路',
    placeholder: '高速编号、名称关键字',
    type: FormItemType.Input,
  },
  {
    key: 'highwayClassification',
    label: '公路等级',
    placeholder: '请选择',
    type: FormItemType.Select,
    options: highwayClassificationOptions,
  },
  {
    key: 'status',
    label: '状态',
    placeholder: '请选择',
    type: FormItemType.Select,
    options: bizStatusOptions,
  },
]

export const tableColumns: TableColumn<HighwayInfoDTO>[] = [
  { key: 'highWayCode', label: '高速编号',  },
  { key: 'highWaySimpleName', label: '高速名称',  },
  { 
    key: 'highwayClassification', 
    label: '公路等级', 
    formatter: (row: HighwayInfoDTO) => {
      const value = row.highwayClassification;
      return highwayClassificationOptions.find(n => n.value === value)?.label || '';
    }
  },
  { key: 'status', label: '状态', 
    formatter: (row: HighwayInfoDTO) => {
      const value = row.bizStatus;
      return bizStatusOptions.find(n => n.value === value)?.label || '';
    }
   },
  { key: 'creator', label: '创建人',  },
  { key: 'createTime', label: '创建时间',},
  { key: 'updator', label: '更新人', },
  { key: 'updateTime', label: '更新时间', },
]
