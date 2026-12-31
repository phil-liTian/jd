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
  },
  {
    code: 'nameZh',
    label: '中文描述',
    ismust: true,
    type: 'input',
    default: '',
  },
  {
    code: 'type',
    label: '字段类型',
    type: 'spanbox',
    ismust: true,
    default: '',
    options: dataType.typesList.filter((x) => x.usein.includes('apiType')),
  },
  // {
  //   code: 'proxy',
  //   label: '实体标识',
  //   type: 'select',
  //   default: false,
  //   options: [
  //     {
  //       label: '是',
  //       value: true,
  //     },
  //     {
  //       label: '否',
  //       value: false,
  //     },
  //   ],
  // },
  {
    code: 'position',
    label: '显示顺序',
    type: 'numberinput',
    default: 0,
  },
  {
    code: 'needCheck',
    label: '是否必填',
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
  {
    code: 'isVisible',
    label: '是否可见',
    type: 'select',
    default: true,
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

// 新增API显示字段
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
    options: dataType.typesList.filter((x) => x.usein.includes('apiType')),
  },
  {
    code: 'proxy',
    label: '实体标识',
    type: 'input',
    ismust: false,
    default: '',
  },
  {
    code: 'identifierPrefix',
    label: '实体标识前缀',
    type: 'input',
    ismust: false,
    default: '',
  },
  // {
  //   code: 'proxy',
  //   label: '实体标识',
  //   type: 'select',
  //   ismust: false,
  //   default: '',
  //   options: [
  //     {
  //       label: 'user',
  //       value: 'user',
  //     },
  //     {
  //       label: 'shop',
  //       value: 'shop',
  //     },
  //   ],
  // },
]

export default {
  listdata,
  addfield,
}
