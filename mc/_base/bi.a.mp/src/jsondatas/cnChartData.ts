// 页面元素相关数据
export const pageElesArr = [
  {
    name: '复杂报表',
    type: 'cnchart',
    icon: 'iconbiaoge',
  },
  {
    name: '筛选器',
    type: 'filter',
    icon: 'iconshaixuan',
    elementSet: {},
  },
  {
    name: '文本',
    type: 'text',
    icon: 'iconwenben1',
    elementSet: { content: '' },
  },
]

export const pageElesJson = {}

// 页面元素设置
export const pageEleItemSets = [
  {
    name: '编辑',
    type: 'edit',
    icon: 'iconbianji1',
    point: 'DS_F0012',
  },
  {
    name: '联动',
    type: 'linkage',
    icon: 'iconliandong',
    usage: ['filter'],
    point: 'DS_F0012',
  },
  {
    name: '调整宽度',
    type: 'changewidth',
    icon: 'iconcolumn-width',
    usage: ['filter'],
  },
  {
    name: '刷新',
    type: 'refresh',
    icon: 'iconshuaxin',
    usage: ['complexreport'],
  },
  {
    name: '导出',
    type: 'export',
    icon: 'iconxiazai',
    usage: ['complexreport'],
    point: 'DS_F0014',
  },
  {
    name: '创建副本',
    type: 'copy',
    icon: 'iconmobanguanli',
    usage: ['complexreport'],
  },
  {
    name: '移至筛选栏',
    type: 'mototool',
    icon: 'iconpianyiweiyi',
    usage: ['filter'],
  },
  {
    name: '删除',
    type: 'delete',
    icon: 'iconshanchu',
    point: 'DS_F0013',
  },
  // {
  //   name: '锁定',
  //   type: 'lock',
  // icon:'iconsuoding'
  // },
]

// 页面元素工具栏设置
export const pageEleToolSets = [
  {
    name: '编辑',
    type: 'edit',
    icon: 'iconbianji1',
    point: 'DS_F0012',
  },
  {
    name: '联动',
    type: 'linkage',
    icon: 'iconliandong',
    point: 'DS_F0012',
  },
  {
    name: '调整宽度',
    type: 'changewidth',
    icon: 'iconcolumn-width',
  },
  {
    name: '移至画布',
    type: 'motopage',
    icon: 'iconpianyiweiyi',
  },
  {
    name: '删除',
    type: 'delete',
    icon: 'iconshanchu',
    point: 'DS_F0013',
  },
]

// 自定义函数列表
export const formulaList = [
  {
    type: 'LOOKUP',
    name: 'LOOKUP',
    content: '数值查询及聚合计算',
  },
  {
    type: 'SUBTOTAL',
    name: 'SUBTOTAL',
    content: '分组计算（小计）',
  },
  {
    type: 'GRANDTOTAL',
    name: 'GRAND/COLTOTAL',
    content: '行/列计算（总计）',
  },
  {
    type: 'CALCULATE',
    name: 'CELLCALC',
    content: 'Excel函数计算',
  },
]
// 页面元素相关数据
export const filterElesArr = [
  {
    name: '选择',
    type: 'select',
    icon: 'iconliebiao5',
  },
  {
    name: '日期',
    type: 'date',
    icon: 'iconcalendar',
    elementSet: {},
  },
  {
    name: '条件',
    type: 'condition',
    icon: 'iconi-chufatiaojian',
    elementSet: {},
  },
]
