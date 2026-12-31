import dataType from '@/scripts/dataType'
//事件属性
const listdata = [
  {
    code: 'field',
    label: '字段名称',
    type: 'fieldSelect',
    ismust: true,
    default: '',
    list: [],
    isGetApi: true,
    tableWidth: 200,
  },
  {
    code: 'nameZh',
    label: '中文描述',
    ismust: true,
    type: 'input',
    default: '',
    tableWidth: 200,
  },
  {
    code: 'nameEn',
    label: '英文描述',
    type: 'input',
    default: '',
    tableWidth: 200,
  },
  {
    code: 'type',
    label: '字段类型',
    type: 'spanbox',
    default: '',
    options: dataType.typesList.filter((x) => x.usein.includes('conditionType')),
    tableWidth: 150,
  },
  {
    code: 'defaultZh',
    label: '缺省值（中文）',
    type: 'input',
    default: '-',
    tableWidth: 130,
  },
  {
    code: 'defaultEn',
    label: '缺省值(英文)',
    type: 'input',
    default: '',
    tableWidth: 130,
  },
  {
    code: 'isVisible',
    label: '是否可见',
    type: 'select',
    default: true,
    tableWidth: 100,
    options: [
      {
        label: '是',
        value: true,
      },
      {
        label: '否',
        value: false,
      },
    ],
  },
  {
    code: 'isCommon',
    label: '是否常用字段',
    type: 'select',
    default: true,
    tableWidth: 120,
    options: [
      {
        label: '是',
        value: true,
      },
      {
        label: '否',
        value: false,
      },
    ],
  },
  {
    code: 'position',
    label: '显示顺序',
    type: 'numberinput',
    ismust: true,
    default: 0,
    tableWidth: 100,
  },
  {
    code: 'usages',
    label: '字段用途',
    type: 'checkbox',
    ismust: true,
    default: [4, 2, 1],
    tableWidth: 240,
    options: [
      {
        label: '指标',
        value: 4,
      },
      {
        label: '分组',
        value: 2,
      },
      {
        label: '筛选',
        value: 1,
      },
    ],
  },
  {
    code: 'description',
    label: '备注',
    type: 'input',
    default: '',
    tableWidth: 200,
  },
]

// 新增BI显示字段
const addfield = [
  {
    code: 'id',
    label: 'ID',
    type: 'input',
    ismust: true,
    disabled: true,
    default: '',
  },
  {
    code: 'field',
    label: '字段名称',
    type: 'input',
    ismust: true,
    default: '',
  },
  {
    code: 'nameZh',
    label: '中文描述',
    type: 'input',
    ismust: true,
    default: '',
  },
  {
    code: 'type',
    label: '字段类型',
    type: 'select',
    ismust: true,
    default: '',
    options: dataType.typesList.filter((x) => x.usein.includes('conditionType')),
  },
  {
    code: 'proxy',
    label: '关联实体',
    type: 'input',
    ismust: false,
    default: '',
  },
]

export default {
  listdata,
  addfield,
}
