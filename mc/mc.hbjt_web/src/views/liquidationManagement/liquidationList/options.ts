import type { LementUnitParams } from '@/api/types/liquidation.ts'

export const useSearchFormItems = (shopOptions,options) => [
  {
    label: '商户',
    prop: 'shopId',
    type: 'select',
    options: shopOptions,
    labelWidth: '100',
    componentProps: {
      filterable: true,
    },
  },
  {
    label: '清算主体',
    prop: 'unitName',
    type: 'select',
    options,
    labelWidth: '100',
    componentProps: {
      maxlength: 10,
    },
  },
]

export const initColumns = () => [
  {
    label: 'ID',
    prop: 'id',
  },
  {
    label: '清算主体',
    prop: 'unitName',
  },
  {
    label: '关联商户',
    prop: 'shops',
    type: 'slot',
  },
  {
    label: '清算日',
    prop: 'settlementDay',
  },
  {
    label: '创建时间',
    prop: 'createTime',
    width: 160,
  },
  {
    label: '最后更新人',
    prop: 'updater',
  },
  {
    label: '最后修改时间',
    prop: 'updateTime',
    width: 160,
  },
  {
    label: '操作',
    prop: 'operate',
    width: 120,
    btnList: [
      {
        type: 'primary',
        label: '编辑',
        code: 'update',
        authCode: 'SettlementUnitUpdate',
      },
      {
        type: 'primary',
        label: '删除',
        code: 'del',
        authCode: 'SettlementUnitDelete',
      },
    ],
  },
]

export type DataType = Omit<LementUnitParams, 'groupId' | 'projectId'> & Partial<Pick<LementUnitParams, 'groupId' | 'projectId'>>
