import { ElTag } from 'element-plus';

export const tableColumns = [
  { prop: 'ID', label: '活动ID', width: 100 },
  { prop: 'Name', label: '活动名称', minWidth: 150 },
  { prop: 'ShopName', label: '商户名称', width: 150 },
  { prop: 'CategoryName', label: '一级分类', width: 120 },
  { prop: 'SubCategoryName', label: '二级分类', width: 120 },
  { prop: 'PlaneText', label: '活动阶段', width: 100 },
  { prop: 'SessionTypeText', label: '场次类型', width: 100 },
  { prop: 'TimeRange', label: '活动时间', width: 180 },
  {
    prop: 'ExamineStatusText',
    label: '审核状态',
    width: 100,
    formatter: (row: any) => {
      const statusMap: Record<
        number,
        { text: string; type: 'success' | 'warning' | 'danger' | 'info' }
      > = {
        0: { text: '待审核', type: 'info' },
        1: { text: '已通过', type: 'success' },
        2: { text: '已驳回', type: 'danger' },
      };
      const status = statusMap[row.ExamineStatus] || { text: '-', type: 'info' };
      return <ElTag type={status.type}>{status.text}</ElTag>;
    },
  },
  { prop: 'RejectReason', label: '驳回理由', minWidth: 150 },
  { prop: 'UpdateTime', label: '最后修改', width: 160 },
  {
    prop: 'action',
    label: '操作',
    fixed: 'right',
    width: 250,
    list: [
      { label: '审核通过', type: 'primary', link: true, key: 'approve' },
      { label: '驳回', type: 'primary', link: true, key: 'reject' },
      { label: '查看驳回理由', type: 'primary', link: true, key: 'viewRejectReason' },
    ],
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
      label: '商户名称',
      prop: 'shopName',
      component: 'input',
      componentProps: {
        placeholder: '请输入商户名称',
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
      prop: 'examineStatus',
      component: 'select',
      componentProps: {
        placeholder: '请选择',
        options: [
          { label: '待审核', value: 0 },
          { label: '已通过', value: 1 },
          { label: '已驳回', value: 2 },
        ],
      },
    },
    {
      label: '活动阶段',
      prop: 'actType',
      component: 'select',
      componentProps: {
        placeholder: '请选择',
        options: [
          { label: '请选择', value: '' },
          { label: '即将开始', value: 1 },
          { label: '进行中', value: 2 },
          { label: '已结束', value: 3 },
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
          { label: '请选择', value: 0 },
          { label: '周期场次', value: 3 },
          { label: '单场次', value: 1 },
          { label: '多场次', value: 2 },
        ],
      },
    },
  ],
};
