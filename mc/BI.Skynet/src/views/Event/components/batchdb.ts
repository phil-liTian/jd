import dataType from '@/scripts/dataType'
//事件属性
const listdata = [
  {
    code: 'field',
    label: '字段名称',
    type: 'dbselect',
    default: '',
    list: [],
    isGetApi: true,
  },
  {
    code: 'nameZh',
    label: '中文描述',
    type: 'input',
    default: '',
  },
  {
    code: 'type',
    label: '字段类型',
    type: 'spanbox',
    default: '',
    options: dataType.typesList.filter((x) => x.usein.includes('baseType')),
  },
  {
    code: 'isPartition',
    label: '是否分区字段',
    type: 'select',
    default: false,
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
]

// 新增DB显示字段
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
    code: 'type',
    label: '字段类型',
    type: 'select',
    ismust: true,
    default: '',
    options: dataType.typesList.filter((x) => x.usein.includes('baseType')),
  },
  {
    code: 'isPartition',
    label: '是否分区字段',
    type: 'select',
    default: false,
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
]

export default {
  listdata,
  addfield,
}
