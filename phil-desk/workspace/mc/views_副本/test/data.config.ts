/*
 * @Author: phil
 * @Date: 2026-02-04 10:15:13
 */
// 表单配置
export const memberFormConfig = {
  search: [
    {
      key: 'nickname',
      label: '昵称',
      type: 'input',
      placeholder: '请输入昵称',
      span: 6,
    },
    {
      key: 'account',
      label: '账号',
      type: 'input',
      placeholder: '请输入账号',
      span: 6,
    },
  ],
  resetBtn: true,
  searchBtn: true,
};

// 表格列配置
export const memberTableColumns = [
  {
    title: '昵称',
    key: 'nickname',
    width: 120,
  },
  {
    title: '账号',
    key: 'account',
    width: 160,
  },
  {
    title: '管理组织',
    key: 'orgName',
    width: 200,
  },
  {
    title: '角色',
    key: 'roleName',
    width: 160,
  },
  {
    title: '操作',
    key: 'action',
    width: 180,
    fixed: 'right',
    btns: [
      {
        label: '查看',
        key: 'view',
        type: 'text',
      },
      {
        label: '移除成员',
        key: 'remove',
        type: 'text',
        danger: true,
      },
    ],
  },
];
