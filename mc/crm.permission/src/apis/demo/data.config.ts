/**
 * 演示数据 MF 表单配置
 * 包含搜索表单字段配置
 */

export const demoFormConfig = {
  type: 'search',
  baseColProps: {
    span: 8,
  },
  actionColOptions: {
    span: 24,
    style: {
      textAlign: 'left',
      paddingLeft: '100px',
    },
  },
  showResetButton: false,
  showSubmitButton: false,
  schemas: [
    {
      label: '名称',
      prop: 'name',
      component: 'input',
      componentProps: {
        size: 'large',
        placeholder: '请输入名称',
      },
    },
    {
      label: '状态',
      prop: 'status',
      component: 'select',
      componentProps: {
        size: 'large',
        placeholder: '请选择状态',
        defaultValue: '',
        options: [
          { label: '全部', value: '' },
          { label: '启用', value: 'active' },
          { label: '禁用', value: 'inactive' },
        ],
      },
    },
    {
      label: '创建时间',
      prop: 'createTime',
      component: 'date-picker',
      componentProps: {
        size: 'large',
        type: 'daterange',
        startPlaceholder: '开始日期',
        endPlaceholder: '结束日期',
        format: 'YYYY-MM-DD',
        valueFormat: 'YYYY-MM-DD',
        startKey: 'createTimeStart',
        endKey: 'createTimeEnd',
      },
    },
  ],
};

/**
 * 演示表格列配置
 */
export const demoTableColumns = [
  {
    prop: 'id',
    label: 'ID',
    width: 80,
  },
  {
    prop: 'name',
    label: '名称',
    minWidth: 120,
  },
  {
    prop: 'email',
    label: '邮箱',
    minWidth: 180,
    showOverflowTooltip: true,
  },
  {
    prop: 'status',
    label: '状态',
    width: 100,
    formatter: (row) => {
      const statusMap = {
        active: '启用',
        inactive: '禁用',
      };
      return statusMap[row.status] || row.status;
    },
  },
  {
    prop: 'createTime',
    label: '创建时间',
    minWidth: 160,
    formatter: (row) => {
      return row.createTime ? new Date(row.createTime).toLocaleString() : '';
    },
  },
  {
    prop: 'updateTime',
    label: '更新时间',
    minWidth: 160,
    formatter: (row) => {
      return row.updateTime ? new Date(row.updateTime).toLocaleString() : '';
    },
  },
  {
    label: '操作',
    prop: 'action',
    width: 200,
    list: [
      { label: '查看', type: 'primary', key: 'view' },
      { label: '编辑', type: 'success', key: 'edit' },
      { label: '删除', type: 'danger', key: 'delete' },
    ],
  },
];