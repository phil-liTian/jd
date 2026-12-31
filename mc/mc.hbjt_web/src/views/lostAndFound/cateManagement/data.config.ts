/*
 * @Author: phil
 * @Date: 2025-05-28 10:29:17
 */
export const initCateColumns = () => [
  {
    label: '分类编号',
    prop: 'id',
    align: 'center',
  },
  {
    label: '分类名称',
    prop: 'name',
    align: 'center',
  },
  {
    label: '分类权重',
    prop: 'weight',
    align: 'center',
  },
  {
    label: '分类状态',
    prop: 'classifyStatusStr',
    align: 'center',
  },
  {
    label: '更新人',
    prop: 'updator',
    align: 'center',
  },
  {
    label: '更新时间',
    prop: 'updateTime',
    align: 'center',
  },
  {
    label: '操作',
    prop: 'operate',
    fixed: 'right',
    width: '180',
    btnList: [
      {
        label: '编辑',
        code: 'edit',
        authCode: 'ct_edit',
      },
      {
        label: '启用',
        code: 'enable',
        authCode: 'ct_toggle',
      },
      {
        label: '禁用',
        code: 'disable',
        authCode: 'ct_toggle',
      },
      {
        label: '删除',
        code: 'delete',
        authCode: 'ct_del',
      },
    ],
  },
]

export const cateSearchFormItems = [
  { label: '物品分类', prop: 'name', options: [] },
  {
    label: '分类状态',
    prop: 'classifyStatus',
    type: 'select',
    options: [
      { label: '全部', value: '' },
      { label: '启用', value: '1' },
      { label: '停用', value: '2' },
    ],
  },
]

export const toolBarBtnList = [
  {
    label: '新增',
    code: 'add',
  },
]
