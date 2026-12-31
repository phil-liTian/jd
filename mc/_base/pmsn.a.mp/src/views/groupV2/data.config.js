export const groupTableColumns = [
  { prop: 'name', label: '项目组名称', minWidth: 160, align: 'left' },
  { prop: 'code', label: '项目组编码', width: 120, align: 'left' },
  {
    prop: 'relatedProjectNameList',
    label: '关联项目',
    minWidth: 160,
    align: 'left',
    formatter: row => (row.relatedProjectNameList || []).join(',') || '-',
  },
  { prop: 'usage', label: '使用情况', width: 100, align: 'center', slotName: 'usage' },
  { prop: 'action', label: '操作', width: 120, align: 'center', fixed: 'right', slotName: 'action' },
]
