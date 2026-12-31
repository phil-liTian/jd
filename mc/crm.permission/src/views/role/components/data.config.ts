/*
 * @Author: phil
 * @Date: 2025-12-09 13:51:30
 */
export const initFormItems = (code, roleInfo: any = {}) => [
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
    defaultValue: roleInfo.code || code,
    componentProps: {
      placeholder: '若不填写系统自动生成',
      disabled: !!roleInfo.id,
    },
  },
  {
    prop: 'desc',
    label: '角色描述',
  },
];
