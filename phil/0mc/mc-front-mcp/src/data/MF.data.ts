export const MFConfig = {
  // 列举formConfig常见配置
  formConfig: {
    type: "search",
    baseColProps: { span: 6 },
    actionColOptions: { span: 24, style: { textAlign: "left" } },
    showResetButton: false,
    showSubmitButton: false,
    schemas: [
      {
        label: "名称",
        prop: "name",
        component: "input",
      },
      {
        label: "租户",
        prop: "name",
        component: "select",
      },
    ],
  },

  tableColumns: [
    {
      prop: "id",
      label: "ID",
      width: 80,
    },
    {
      prop: "name",
      label: "名称",
      width: 120,
    },
    {
      prop: "type",
      label: "类型",
      width: 100,
    },
    {
      prop: "connectionInfo",
      label: "连接信息",
      width: 150,
    },
    {
      prop: "tenant",
      label: "租户",
      width: 100,
    },
    {
      prop: "application",
      label: "应用",
      width: 100,
    },
    {
      prop: "receive",
      label: "领取",
      width: 80,
    },
    {
      prop: "sort",
      label: "排序",
      width: 80,
    },
    {
      prop: "description",
      label: "描述",
      width: 200,
    },
    {
      prop: "creator",
      label: "创建人",
      width: 100,
    },
    {
      prop: "lastUpdateTime",
      label: "最近更新时间",
    },
    {
      prop: "action",
      label: "操作",
      list: [
        { label: "编辑", type: "primary", key: "edit" },
        { label: "删除", type: "danger", key: "delete" },
      ],
    },
  ],
};
