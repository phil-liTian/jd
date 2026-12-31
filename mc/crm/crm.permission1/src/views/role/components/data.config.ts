export const formItems = [
  {
    prop: 'name',
    label: '角色名称',
    component: 'input',
    required: true,
  },
  {
    prop: 'code',
    label: '角色编码',
    required: true,
    componentProps: {
      placeholder: '若不填写系统自动生成',
    },
  },
  {
    prop: 'desc',
    label: '角色描述',
  },
];
