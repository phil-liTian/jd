/*
 * @Author: phil
 * @Date: 2025-12-10 17:57:38
 */
/**
 * 数据权限 MF 表单配置
 * 包含应用名称、数据表名称、更新人、更新时间、创建人、创建时间等字段
 */

export const initDataPermissionFormConfig = appList => {
  return {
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
        label: '应用名称',
        prop: 'appType',
        component: 'select',
        componentProps: {
          size: 'large',
          placeholder: '请输入应用名称',
          options: [{ label: '全部', value: 'ALL' }].concat(
            (appList?.value || []).map(item => {
              return {
                label: item.appName,
                value: item.appCode,
              };
            })
          ),
        },
      },
      // {
      //   label: '数据表名称',
      //   prop: 'tableName',
      //   component: 'input',
      //   componentProps: {
      //     size: 'large',
      //     placeholder: '请输入数据表名称',
      //   },
      // },
      {
        label: '更新人',
        prop: 'updater',
        component: 'input',
        componentProps: {
          size: 'large',
          placeholder: '请输入更新人姓名',
        },
      },
      {
        label: '更新时间',
        prop: 'updateTime',
        component: 'date-picker',
        componentProps: {
          size: 'large',
          type: 'datetimerange',
          startPlaceholder: '开始日期',
          endPlaceholder: '结束日期',
          format: 'YYYY-MM-DD hh:mm:ss',
          valueFormat: 'YYYY-MM-DD hh:mm:ss',
          startKey: 'updateTimeStart',
          endKey: 'updateTimeEnd',
        },
      },
      {
        label: '创建人',
        prop: 'creator',
        component: 'input',
        componentProps: {
          size: 'large',
          placeholder: '请输入创建人姓名',
        },
      },
      {
        label: '创建时间',
        prop: 'createTime',
        component: 'date-picker',
        componentProps: {
          size: 'large',
          type: 'datetimerange',
          startPlaceholder: '开始日期',
          endPlaceholder: '结束日期',
          format: 'YYYY-MM-DD hh:mm:ss',
          valueFormat: 'YYYY-MM-DD hh:mm:ss',
          startKey: 'createTimeStart',
          endKey: 'createTimeEnd',
        },
      },
    ],
  };
};

/**
 * 数据权限表格列配置
 */
export const dataPermissionTableColumns = [
  {
    prop: 'appName',
    label: '应用名称',
    minWidth: 120,
    formatter: (row: any) => {
      return row.appType === 1 ? 'CRM' : 'BI';
    },
  },
  // {
  //   prop: 'tableName',
  //   label: '数据表名称',
  //   minWidth: 120,
  // },
  {
    prop: 'updater',
    label: '更新人',
    minWidth: 100,
  },
  {
    prop: 'updateTime',
    label: '更新时间',
    minWidth: 160,
    // formatter: (row: any) => {
    //   return row.openTime ? new Date(row.openTime).toLocaleString() : '';
    // },
  },
  {
    prop: 'creator',
    label: '创建人',
    minWidth: 100,
  },
  {
    prop: 'updateTime',
    label: 'createTime',
    minWidth: 160,
    // formatter: (row: any) => {
    //   return row.openTime ? new Date(row.openTime).toLocaleString() : '';
    // },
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

export const tableColumns = [
  { label: '字段名称', key: 'marketing' },
  { label: '允许查看', key: 'allowView' },
  { label: '允许编辑', key: 'allowEdit' },
  { label: '需要脱敏', key: 'needDesensitize' },
];
