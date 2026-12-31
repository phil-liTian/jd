/*
 * @Author: phil
 * @Date: 2026-02-25
 * 活动列表 - 搜索表单配置 & 表格列配置
 */
import { ElTag } from 'element-plus'

// 表格列配置
export const tableColumns = [
  { prop: 'ID', label: '活动ID', width: 100 },
  { prop: 'Name', label: '活动名称', minWidth: 150 },
  { prop: 'CategoryName', label: '一级分类', width: 120 },
  { prop: 'SubCategoryName', label: '二级分类', width: 120 },
  { prop: 'NotShowInListText', label: '列表展示', width: 100 },
  { prop: 'PlaneText', label: '活动阶段', width: 100 },
  { prop: 'Rank', label: '排序权重', width: 100 },
  { prop: 'TimeRange', label: '活动时间', width: 180 },
  { prop: 'DisplayTime', label: '展示时间', width: 180 },
  { prop: 'NeedSignupText', label: '需报名', width: 80 },
  { prop: 'SessionTypeText', label: '场次类型', width: 100 },
  { prop: 'NeedAuditText', label: '需审核', width: 80 },
  { prop: 'UpdateTime', label: '最后修改', width: 160 },
  { prop: 'StatusText', fixed: 'right', label: '状态', width: 80,
    formatter: (row: any) => {
      return <ElTag type='primary' style={{cursor: 'pointer'}}>{row.StatusText}</ElTag>
    }
   },
  { prop: 'action', label: '操作', fixed: 'right', width: 350,
    list: [
      { label: '编辑', type: 'primary', link: true, key: 'edit' },
      { label: '复制活动', type: 'primary', link: true, key: 'copy' },
      { label: '查看订单', type: 'primary', link: true, key: 'viewOrders' },
      { label: '修改权重', type: 'primary', link: true, key: 'editRank' },
      { label: '删除', type: 'primary', link: true, key: 'delete', danger: true },
    ]
   },
];

// 搜索表单配置
export const formConfig = {
  type: 'search',
  showResetButton: false,
  showSubmitButton: false,
  baseColProps: {
    span: 6,
  },
  schemas: [
    {
      label: '一级分类',
      prop: 'categoryID',
      component: 'select',
      componentProps: {
        placeholder: '请选择',
        options: [],
      },
    },
    {
      label: '二级分类',
      prop: 'subCategoryID',
      component: 'select',
      componentProps: {
        placeholder: '请选择',
        options: [],
      },
    },
    {
      label: '列表展示',
      prop: 'notShowInList',
      component: 'select',
      componentProps: {
        placeholder: '全部',
        options: [
          { label: '全部', value: '' },
          { label: '展示', value: 'false' },
          { label: '隐藏', value: 'true' },
        ],
      },
    },
    {
      label: '活动时间',
      prop: 'timeRange',
      component: 'date-picker',
      componentProps: {
        type: 'daterange',
        rangeSeparator: '至',
        startPlaceholder: '开始日期',
        endPlaceholder: '结束日期',
        valueFormat: 'YYYY-MM-DD HH:mm:ss',
      },
    },
    {
      label: '活动名称',
      prop: 'name',
      component: 'input',
      componentProps: {
        placeholder: '请输入活动名称',
      },
    },
    {
      label: '活动ID',
      prop: 'id',
      component: 'input',
      componentProps: {
        placeholder: '请输入活动ID',
      },
    },
    {
      label: '状态',
      prop: 'status',
      component: 'select',
      componentProps: {
        placeholder: '全部',
        options: [
          { label: '全部', value: '' },
          { label: '正常', value: '1' },
          { label: '禁用', value: '2' },
          { label: '删除', value: '3' },
          { label: '草稿', value: '0' },
        ],
      },
    },
    {
      label: '活动阶段',
      prop: 'plane',
      component: 'select',
      componentProps: {
        placeholder: '请选择',
        options: [
          { label: '请选择', value: '' },
          { label: '即将开始', value: '0' },
          { label: '进行中', value: '1' },
          { label: '已结束', value: '2' },
        ],
      },
    },
    {
      label: '场次类型',
      prop: 'sessionType',
      component: 'select',
      componentProps: {
        placeholder: '请选择',
        options: [
          { label: '请选择', value: '' },
          { label: '周期场次', value: '3' },
          { label: '单场次', value: '1' },
          { label: '多场次', value: '2' },
        ],
      },
    },
  ],
};

// 表格操作按钮配置
export const tableOperationButtons = [
  {
    key: 'toggleStatus',
    label: (row: any) => row.Status === 1 ? '禁用' : '启用',
    type: 'text',
    size: 'small',
    permission: 'promotion:activity:status',
    handler: 'handleToggleStatus'
  },
  {
    key: 'edit',
    label: '编辑',
    type: 'text',
    size: 'small',
    permission: 'promotion:activity:edit',
    handler: 'handleEdit'
  },
  {
    key: 'copy',
    label: '复制记录',
    type: 'text',
    size: 'small',
    permission: 'promotion:activity:copy',
    handler: 'handleCopyActivity'
  },
  {
    key: 'viewOrders',
    label: '查看订单',
    type: 'text',
    size: 'small',
    permission: 'promotion:activity:orders',
    handler: 'handleViewOrders'
  },
  {
    key: 'editRank',
    label: '修改权重',
    type: 'text',
    size: 'small',
    permission: 'promotion:activity:rank',
    handler: 'handleEditRank'
  },
  {
    key: 'delete',
    label: '删除',
    type: 'text',
    size: 'small',
    permission: 'promotion:activity:delete',
    handler: 'handleDelete',
    danger: true
  }
];

// 操作按钮组配置
export const operationConfig = {
  width: 350,
  fixed: 'right',
  buttons: tableOperationButtons
};
