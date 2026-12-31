// 不同的表的字段类型不一样
// 事件字段（显示 condition event ）： INT STRING DOUBLE DATE BOOLEAN ID
// 事件字段（业务 api event ）： INT STRING DOUBLE DATE BOOLEAN
// 事件字段（存储 base event ）/ 表达式 ： INT STRING DOUBLE DATE BOOLEAN BIGINT
// 实体属性（显示 bi_type ）： INT STRING DOUBLE DATE BOOLEAN TAG GEO MEDAL TAGEX
// 实体属性（业务 biz_type ）： INT STRING DOUBLE DATE BOOLEAN BIGINT TAG_GROUP TAG_NAME TAG_TEMP ARRAY
// 实体属性（存储 db_type ）： INT STRING DOUBLE DATE BOOLEAN BIGINT
const typesList = [
  {
    label: 'INT',
    value: 0,
    usein: ['conditionType', 'apiType', 'baseType', 'biType', 'bizType', 'dbType'],
  },
  {
    label: 'STRING',
    value: 1,
    usein: ['conditionType', 'apiType', 'baseType', 'biType', 'bizType', 'dbType'],
  },
  {
    label: 'DOUBLE',
    value: 2,
    usein: ['conditionType', 'apiType', 'baseType', 'biType', 'bizType', 'dbType'],
  },
  {
    label: 'DATE',
    value: 3,
    usein: ['conditionType', 'apiType', 'baseType', 'biType', 'bizType', 'dbType'],
  },
  {
    label: 'BOOLEAN',
    value: 4,
    usein: ['conditionType', 'apiType', 'baseType', 'biType', 'bizType', 'dbType'],
  },
  {
    label: 'BIGINT',
    value: 5,
    usein: ['baseType', 'bizType', 'dbType', 'apiType'],
  },
  {
    label: 'TAG',
    value: 6,
    usein: ['biType'],
  },
  {
    label: 'GEO',
    value: 7,
    usein: ['biType'],
  },
  {
    label: 'ID',
    value: 8,
    usein: ['conditionType', 'bizType'],
  },
  {
    label: 'TAG_GROUP',
    value: 9,
    usein: ['bizType'],
  },
  {
    label: 'TAG_NAME',
    value: 10,
    usein: ['bizType'],
  },
  {
    label: 'TAG_TEMP',
    value: 11,
    usein: ['bizType'],
  },
  {
    label: 'ARRAY',
    value: 12,
    usein: ['bizType'],
  },
  {
    label: 'MEDAL',
    value: 13,
    usein: ['biType'],
  },
  {
    label: 'TAGEX',
    value: 14,
    usein: ['biType'],
  },
  {
    label: 'EVENT',
    value: 15,
    usein: ['conditionType'],
  },
  {
    label: 'SEGMENT',
    value: 16,
    usein: ['biType'],
  },
]
const dataTypes_color = [
  { id: 0, name: 'int', desc: '123', icon: 'icon-zhengshu', color: '#C280FF' },
  { id: 1, name: 'string', desc: 'Abc', icon: 'icon-zifuchuan', color: '#EC808D' },
  { id: 2, name: 'double', desc: '.00', icon: 'icon-xiaoshu', color: '#BB741A' },
  { id: 3, name: 'date', desc: 'Date', icon: 'icon-shijianriqi', color: '#70B603' },
  { id: 4, name: 'boolean', desc: '1/0', icon: 'icon-buer', color: '#02A7F0' },
  { id: 5, name: 'bigint', desc: '1234', icon: 'icon-changshuju', color: '#7F7F7F' },
  { id: 6, name: 'tag', desc: 'tag', icon: 'icon-biaoqian', color: '#FF8501' },
  { id: 7, name: 'geo', desc: 'geo', icon: 'icon-diliweizhi', color: '#8080FF' },
  { id: 8, name: 'id', desc: 'id', icon: 'icon-ID', color: '#A30014' },
  { id: 12, name: 'array', desc: '[]', icon: 'icon-jihe', color: '#555555' },
  { id: 13, name: 'medal', desc: 'xz', icon: 'icon-xunzhang', color: '#027DB4' },
  { id: 14, name: 'tagex', desc: 'tag', icon: 'icon-biaoqian', color: '#FF8501' },
  { id: 15, name: 'event', desc: '[]', icon: 'icon-jihe', color: '#555555' },
]
const typeDictionary = {
  0: 'INT',
  1: 'STRING',
  2: 'DOUBLE',
  3: 'DATE',
  4: 'BOOLEAN',
  5: 'BIGINT',
  6: 'TAG',
  7: 'GEO',
  8: 'ID',
  9: 'TAG_GROUP',
  10: 'TAG_NAME',
  11: 'TAG_TEMP',
  12: 'ARRAY',
  13: 'MEDAL',
  14: 'TAGEX',
  16: 'SEGMENT',
}
const typeToNumber = {
  int: 0,
  string: 1,
  double: 2,
  date: 3,
  boolean: 4,
  bigint: 5,
  tag: 6,
  geo: 7,
  id: 8,
  tag_group: 9,
  tag_name: 10,
  tag_temp: 11,
  array: 12,
  medal: 13,
  tagex: 14,

  Int: 0,
  String: 1,
  Double: 2,
  Date: 3,
  Boolean: 4,
  Bigint: 5,
  Tag: 6,
  Geo: 7,
  Id: 8,
  Tag_group: 9,
  Tag_name: 10,
  Tag_temp: 11,
  Array: 12,
  Medal: 13,
  Tagex: 14,
}

const bridgeImgs = [
  {
    name: '内部',
    join: 'inner',
    url: require('../assets/images/icon/combineinner.png'),
  },
  {
    name: '左侧',
    join: 'left',
    url: require('../assets/images/icon/combineleft.png'),
  },
  // {
  //   name: '右侧',
  //   join: 'right',
  //   url: require('../assets/images/icon/combineright.png'),
  // },
  // {
  //   name: '完全外部',
  //   join: 'full',
  //   url: require('../assets/images/icon/combinefull.png'),
  // },
]

const operatesList = [
  {
    code: '=',
    label: '等于',
  },
  {
    code: '<',
    label: '小于',
  },
  {
    code: '>',
    label: '大于',
  },
  {
    code: '!=',
    label: '不等于',
  },
  {
    code: '>=',
    label: '大于等于',
  },
  {
    code: '<=',
    label: '小于等于',
  },
  {
    code: 'in',
    label: '在...之间',
  },
  {
    code: 'not_in',
    label: '不在...之间',
  },
  {
    code: 'is_not_null',
    label: '有值',
  },
  {
    code: 'is_null',
    label: '无值',
  },
]

const datasetTypesList = [
  {
    label: 'INT',
    value: 0,
  },
  {
    label: 'STRING',
    value: 1,
  },
  {
    label: 'DOUBLE',
    value: 2,
  },
  {
    label: 'DATE',
    value: 3,
  },
  {
    label: 'BOOLEAN',
    value: 4,
  },
]

const operatorTypes = {
  0: 'Int',
  1: 'String',
  2: 'Double',
  3: 'Date',
  4: 'Boolean',
  5: 'Bigint',
  6: 'Tag',
  7: 'Geo',
  8: 'Id',
  9: 'Tag_group',
  10: 'Tag_name',
  11: 'Tag_temp',
  12: 'Array',
  13: 'Medal',
  14: 'Tagex',
}
export default {
  typesList,
  dataTypes_color,
  typeDictionary,
  datasetTypesList,
  typeToNumber,
  bridgeImgs,
  operatesList,
  operatorTypes,
}
