/**
 * 角色管理 MF 表单配置
 * 包含角色类型、创建时间、更新时间、关键字、创建人、更新人等字段
 */

export const roleFormConfig = {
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
      label: '角色类型',
      prop: 'roleType',
      component: 'select',
      componentProps: {
        placeholder: '请选择角色类型',
        options: [
          { label: '管理员', value: 'admin' },
          { label: '普通用户', value: 'user' },
          { label: '访客', value: 'guest' },
        ],
      },
    },
    {
      label: '创建时间',
      prop: 'createTime',
      component: 'date-picker',
      componentProps: {
        type: 'daterange',
        startPlaceholder: '开始日期',
        endPlaceholder: '结束日期',
        format: 'YYYY-MM-DD',
        valueFormat: 'YYYY-MM-DD',
      },
    },
    {
      label: '更新时间',
      prop: 'updateTime',
      component: 'date-picker',
      componentProps: {
        type: 'daterange',
        startPlaceholder: '开始日期',
        endPlaceholder: '结束日期',
        format: 'YYYY-MM-DD',
        valueFormat: 'YYYY-MM-DD',
      },
    },
    {
      label: '关键字',
      prop: 'keyword',
      component: 'input',
      componentProps: {
        placeholder: '请输入角色名称或描述关键字',
      },
    },
    {
      label: '创建人',
      prop: 'creator',
      component: 'input',
      componentProps: {
        placeholder: '请输入创建人姓名',
      },
    },
    {
      label: '更新人',
      prop: 'updater',
      component: 'input',
      componentProps: {
        placeholder: '请输入更新人姓名',
      },
    },
  ],
};

/**
 * 角色表格列配置
 */
export const roleTableColumns = [
  {
    prop: 'roleName',
    label: '角色名称',
    minWidth: 120,
  },
  {
    prop: 'roleType',
    label: '角色类型',
    minWidth: 100,
    formatter: (row: any) => {
      const typeMap = {
        admin: '管理员',
        user: '普通用户',
        guest: '访客',
      };
      return typeMap[row.roleType] || row.roleType;
    },
  },
  {
    prop: 'description',
    label: '角色描述',
    minWidth: 200,
    showOverflowTooltip: true,
  },
  {
    prop: 'creator',
    label: '创建人',
    minWidth: 100,
  },
  {
    prop: 'createTime',
    label: '创建时间',
    minWidth: 160,
    formatter: (row: any) => {
      return row.createTime ? new Date(row.createTime).toLocaleString() : '';
    },
  },
  {
    prop: 'updater',
    label: '更新人',
    minWidth: 100,
  },
  {
    prop: 'updateTime',
    label: '更新时间',
    minWidth: 160,
    formatter: (row: any) => {
      return row.updateTime ? new Date(row.updateTime).toLocaleString() : '';
    },
  },
  {
    prop: 'status',
    label: '状态',
    minWidth: 80,
    formatter: (row: any) => {
      return row.status === 1 ? '启用' : '禁用';
    },
  },
  {
    label: '操作',
    prop: 'action',
    minWidth: 120,
    list: [
      { label: '编辑', type: 'primary', key: 'edit' },
      { label: '删除', type: 'danger', key: 'delete' },
    ],
  },
];

/**
 * 角色表单验证规则
 */
export const roleFormRules = {
  roleName: [
    { required: true, message: '请输入角色名称', trigger: 'blur' },
    { min: 2, max: 20, message: '角色名称长度在 2 到 20 个字符', trigger: 'blur' },
  ],
  roleType: [{ required: true, message: '请选择角色类型', trigger: 'change' }],
  description: [{ max: 200, message: '角色描述不能超过200个字符', trigger: 'blur' }],
};

/**
 * 角色类型选项
 */
export const roleTypeOptions = [
  { label: '管理员', value: 'admin' },
  { label: '普通用户', value: 'user' },
  { label: '访客', value: 'guest' },
];

/**
 * 角色状态选项
 */
export const roleStatusOptions = [
  { label: '启用', value: 1 },
  { label: '禁用', value: 0 },
];
