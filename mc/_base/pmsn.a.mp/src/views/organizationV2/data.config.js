export const memberTableColumns = [
  { prop: 'nickName', label: '昵称', width: 120, align: 'left' },
  { prop: 'accountNo', label: '账号', width: 140, align: 'left' },
  {
    prop: 'manageableOrganizationList',
    label: '管理组织',
    minWidth: 160,
    align: 'left',
    formatter: row => (row.manageableOrganizationList || []).join(',') || '-',
  },
  {
    prop: 'roleNameList',
    label: '角色',
    width: 160,
    align: 'left',
    formatter: row => (row.roleNameList || []).join(',') || '-',
  },
  { prop: 'action', label: '操作', width: 120, align: 'center', fixed: 'right' },
]
