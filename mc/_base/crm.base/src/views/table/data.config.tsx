export const simpleColumns = [
  {
    prop: 'id',
    label: 'ID',
    width: 80,
  },
  {
    prop: 'name',
    label: '名称',
    width: 120,
  },
  {
    prop: 'type',
    label: '类型',
    width: 100,
  },
  {
    prop: 'connectionInfo',
    label: '连接信息',
    width: 150,
  },
  {
    prop: 'tenant',
    label: '租户',
    width: 100,
  },
  {
    prop: 'application',
    label: '应用',
    width: 100,
  },
  {
    prop: 'receive',
    label: '领取',
    width: 80,
  },
  {
    prop: 'sort',
    label: '排序',
    width: 80,
  },
  {
    prop: 'description',
    label: '描述',
    width: 200,
  },
  {
    prop: 'creator',
    label: '创建人',
    width: 100,
  },
  {
    prop: 'lastUpdateTime',
    label: '最近更新时间',
  },
  {
    prop: 'action',
    label: '操作',
    width: 200,
    list: [
      { label: '编辑', type: 'primary', key: 'edit' },
      { label: '删除', type: 'danger', key: 'delete' },
    ],
  },
];

export const simpleData = [
  {
    id: 1,
    name: '数据源1',
    type: 'MySQL',
    connectionInfo: 'localhost:3306',
    tenant: '租户A',
    application: '应用1',
    receive: '已领取',
    sort: 1,
    description: '这是第一个数据源的描述信息',
    creator: '张三',
    lastUpdateTime: '2024-01-15 10:30:00',
    action: '编辑 删除',
  },
  {
    id: 2,
    name: '数据源2',
    type: 'PostgreSQL',
    connectionInfo: 'localhost:5432',
    tenant: '租户B',
    application: '应用2',
    receive: '未领取',
    sort: 2,
    description: '这是第二个数据源的描述信息',
    creator: '李四',
    lastUpdateTime: '2024-01-14 14:20:00',
    action: '编辑 删除',
  },
];

export const formConfig = {
  type: 'search',
  baseColProps: { span: 6 },
  actionColOptions: { span: 24, style: { textAlign: 'left' } },
  showResetButton: false,
  showSubmitButton: false,
  formModel: { name: 'phil' },

  schemas: [
    {
      label: '名称',
      prop: 'name',
      component: 'input',
    },
    {
      label: '租户',
      prop: 'name',
      defaultValue: 2,
      component: 'select',
    },
    {
      label: '租户',
      prop: 'name2',
      component: 'date-picker',
      componentProps: {
        size: 'large',
        type: 'daterange',
        startPlaceholder: '开始日期',
        endPlaceholder: '结束日期',
        format: 'YYYY-MM-DD',
        valueFormat: 'YYYY-MM-DD',
        startKey: 'start',
        endKey: 'end',
      },
    },
  ],
};
