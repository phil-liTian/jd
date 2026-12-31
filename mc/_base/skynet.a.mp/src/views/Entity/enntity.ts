import dataType from '@/scripts/dataType'

// 实体属性
const entityattrdata = [
  {
    code: 'id',
    label: 'ID',
    type: 'input',
    ismust: true,
    disabled: true,
    default: '',
  },
  {
    code: 'entity',
    label: '所属实体',
    type: 'select',
    ismust: true,
    default: '',
    options: [],
  },
  {
    code: 'bizField',
    label: 'BI显示字段',
    type: 'select',
    ismust: true,
    default: '',
    options: [],
  },
  {
    code: 'dbField',
    label: 'DB存储字段',
    type: 'select',
    ismust: true,
    default: '',
    options: [],
  },
  {
    code: 'nameZh',
    label: '中文描述',
    type: 'input',
    ismust: true,
    default: '',
  },
  {
    code: 'nameEn',
    label: '英文描述',
    type: 'input',
    ismust: true,
    default: '',
  },
  {
    code: 'partitionType',
    label: '分区类型',
    type: 'select',
    ismust: true,
    default: '',
    options: [
      {
        label: '不是分区字段',
        value: 0,
      },
      {
        label: '项目分区',
        value: 1,
      },
      {
        label: 'Mall分区',
        value: 2,
      },
      {
        label: '集团分区',
        value: 3,
      },
      {
        label: '组织架构分区',
        value: 4,
      },
    ],
  },
  {
    code: 'biType',
    label: 'BI显示字段类型',
    type: 'select',
    ismust: true,
    default: '',
    options: dataType.typesList.filter((x) => x.usein.includes('biType')),
  },
  {
    code: 'bizType',
    label: 'BI业务字段类型',
    type: 'select',
    ismust: true,
    default: '',
    options: dataType.typesList.filter((x) => x.usein.includes('bizType')),
  },
  {
    code: 'dbType',
    label: 'DB存储字段类型',
    type: 'select',
    ismust: true,
    default: '',
    options: dataType.typesList.filter((x) => x.usein.includes('dbType')),
  },
  // 1，单位（中文）2，单位（英文） 3，显示百分比 只有int、double类型的字段配置项才可见
  {
    code: 'unitZh',
    label: '单位（中文）',
    type: 'input',
    ismust: false,
    default: '',
    dependency: (listcode: any) => {
      const code = 'dbType'
      if (listcode[code] || listcode[code] === 0) {
        return [0, 2].includes(listcode[code])
      }
    },
  },
  {
    code: 'unitEn',
    label: '单位（英文）',
    type: 'input',
    ismust: false,
    default: '',
    dependency: (listcode: any) => {
      const code = 'dbType'
      if (listcode[code] || listcode[code] === 0) {
        return [0, 2].includes(listcode[code])
      }
    },
  },
  {
    code: 'position',
    label: '显示顺序',
    type: 'input',
    ismust: true,
    default: 0,
  },
  {
    code: 'displayType',
    label: '显示百分比',
    type: 'select',
    ismust: false,
    default: '',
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
    dependency: (listcode: any) => {
      const code = 'dbType'
      if (listcode[code] || listcode[code] === 0) {
        return [0, 2].includes(listcode[code])
      }
    },
  },

  {
    code: 'defaultZh',
    label: '缺省值(中文)',
    type: 'input',
    ismust: false,
    default: '',
  },
  {
    code: 'joinKey',
    label: '关联字段',
    type: 'input',
    ismust: false,
    default: '',
  },
  {
    code: 'usageList',
    label: '字段用途',
    type: 'checkbox',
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
    code: 'isVisible',
    label: '是否可见',
    type: 'select',
    ismust: true,
    default: '',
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
    ismust: true,
    default: '',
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
    code: 'description',
    label: '备注',
    type: 'textarea',
    ismust: false,
    placeholder: '100字以内',
    default: '',
  },
  {
    code: 'aiAddonType',
    label: 'AI补充信息',
    type: 'select',
    ismust: true,
    default: 0,
    options: [
      {
        label: '无',
        value: 0,
      },
      {
        label: '枚举字段',
        value: 1,
      },
      {
        label: '联想字段',
        value: 2,
      },
      {
        label: '关键字',
        value: 3,
      },
    ],
  },
]

// 实体属性字典
const partitionDictionary = {
  0: '不是分区字段',
  1: '项目分区',
  2: 'Mall分区',
  3: '集团分区',
}

export default {
  entityattrdata,
  partitionDictionary,
}
