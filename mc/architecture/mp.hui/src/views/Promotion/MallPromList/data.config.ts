/*
 * @Author: phil
 * @Date: 2026-02-25
 * 优惠列表 - 搜索表单配置
 */

export const formConfig = {
  type: 'search',
  showResetButton: false,
  showSubmitButton: false,
  baseColProps: {
    span: 8,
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
      label: '优惠时间',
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
      label: '优惠名称',
      prop: 'name',
      component: 'input',
      componentProps: {
        placeholder: '请输入优惠名称',
      },
    },
    {
      label: '优惠ID',
      prop: 'id',
      component: 'input',
      componentProps: {
        placeholder: '请输入优惠ID',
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
      label: '优惠阶段',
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
  ],
};
