// 字段类型：STRING(1, "字符串"),INTEGER(2, "整数"),DATE(3, "日期"),DATETIME(4, "日期时间"),TIME(5, "时间"),\n * BIGINT(6, "大整数"),BIG_DECIMAL(7, "小数"),TEXT(8, "文本"),LONGTEXT(9, "大文本")，ENUM(10,"枚举") 11（布尔）
/**
 * 字段类型枚举
 * 定义了系统中支持的各种数据字段类型
 */
export enum FieldTypeEnum {
  /** 字符串类型 */
  STRING = 1,
  /** 整数类型 */
  INTEGER = 2,
  /** 日期类型 */
  DATE = 3,
  /** 日期时间类型 */
  DATETIME = 4,
  /** 时间类型 */
  TIME = 5,
  /** 大整数类型 */
  BIGINT = 6,
  /** 小数类型 */
  BIG_DECIMAL = 7,
  /** 文本类型 */
  TEXT = 8,
  /** 大文本类型 */
  LONGTEXT = 9,
  /** 枚举类型 */
  ENUM = 10,
  /** 布尔类型 */
  BOOLEAN = 11,

  INT = 12,

  DOUBLE = 13,

  ID = 14,
}

// https://joyspace.jd.com/pages/aGMJ8OgGguESfNkMIwzw

/**
 * 字段类型选项接口
 * 用于表示字段类型的选项，包含标签和值
 */
export interface FieldTypeOption {
  /** 选项标签 */
  label: string;
  /** 选项值 */
  value: string;
}

/**
 * 字段类型信息接口
 * 包含字段类型的详细信息
 */
export interface FieldTypeInfo {
  /** 类型值 */
  value: FieldTypeEnum;
  /** 类型名称 */
  name: string;
  /** 类型描述 */
  description: string;
  /** 类型选项列表，每个选项包含label和value */
  options?: FieldTypeOption[];
}

// 整数、大整数、小数
const dataOptions = [
  { label: '等于', value: 'eq' },
  { label: '不等于', value: 'ne' },
  { label: '大于', value: 'gt' },
  { label: '大于等于', value: 'gte' },
  { label: '小于', value: 'lt' },
  { label: '小于等于', value: 'lte' },
  // { label: '介于', value: 'in', type: 'range' },
  // { label: '不介于', value: 'not in', type: 'range' },
  { label: '为空', value: 'is null', type: 'none' },
  { label: '不为空', value: 'is not null', type: 'none' },
];

// 字符串、文本、大文本
const stringOptions = [
  { label: '等于', value: 'eq' },
  // { label: '等于（忽略大小写）', value: 'eqIgnoreCase' },
  { label: '不等于', value: 'ne' },
  // { label: '不等于（忽略大小写）', value: 'neIgnoreCase' },
  { label: '包含', value: 'like' },
  // { label: '包含（忽略大小写）', value: 'likeIgnoreCase' },
  { label: '不包含', value: 'notLike' },
  // { label: '不包含（忽略大小写）', value: 'notLikeIgnoreCase' },
  { label: '属于', value: 'in' },
  // { label: '属于（忽略大小写）', value: 'inIgnoreCase' },
  { label: '不属于', value: 'not in' },
  // { label: '不属于（忽略大小写）', value: 'notInIgnoreCase' },
  { label: '正则匹配', value: 'regex' },
  { label: '正则不匹配', value: 'notRegex' },
  { label: '为空', value: 'is null', type: 'none' },
  { label: '不为空', value: 'is not null', type: 'none' },
];

// 枚举(单选)
const enumOptions = [
  { label: '等于', value: 'eq' },
  { label: '不等于', value: 'ne' },
  { label: '属于', value: 'in' },
  { label: '不属于', value: 'not in' },
  { label: '为空', value: 'is null', type: 'none' },
  { label: '不为空', value: 'is not null', type: 'none' },
];

// 枚举(多选)
// const enumMultiOptions = [
//   { label: '等于', value: 'eq' },
//   { label: '不等于', value: 'ne' },
//   { label: '包含', value: 'in' },
//   { label: '不包含', value: 'not in' },
//   { label: '包含（交集）', value: 'intersection' },
//   { label: '为空', value: 'is null' },
//   { label: '不为空', value: 'is not null' },
// ];

// 时间
const timeOptions = [
  { label: '早于', value: 'lt' },
  { label: '早于等于', value: 'lte' },
  { label: '晚于', value: 'gt' },
  { label: '晚于等于', value: 'gte' },
  { label: '为空', value: 'is null', type: 'none' },
  { label: '不为空', value: 'is not null', type: 'none' },
];

// 日期

const dateOptions = [
  { label: '等于', value: 'eq' },
  { label: '不等于', value: 'ne' },
  { label: '早于', value: 'lt' },
  { label: '早于等于', value: 'lte' },
  { label: '晚于', value: 'gt' },
  { label: '晚于等于', value: 'gte' },
  { label: '为空', value: 'is null', type: 'none' },
  { label: '不为空', value: 'is not null', type: 'none' },
];

// 日期、时间
const dateTimeOptions = [
  { label: '早于', value: 'lt' },
  { label: '早于等于', value: 'lte' },
  { label: '晚于', value: 'gt' },
  { label: '晚于等于', value: 'gte' },
  { label: '为空', value: 'is null', type: 'none' },
  { label: '不为空', value: 'is not null', type: 'none' },
];

/**
 * 字段类型映射
 * 将字段类型枚举值映射到详细信息
 */
export const FIELD_TYPE_MAP: Record<FieldTypeEnum, FieldTypeInfo> = {
  [FieldTypeEnum.STRING]: {
    value: FieldTypeEnum.STRING,
    name: 'STRING',
    description: '字符串',
    options: stringOptions,
  },
  [FieldTypeEnum.INTEGER]: {
    value: FieldTypeEnum.INTEGER,
    name: 'INTEGER',
    description: '整数',
    options: dataOptions,
  },
  [FieldTypeEnum.DATE]: {
    value: FieldTypeEnum.DATE,
    name: 'DATE',
    description: '日期',
    options: dateOptions.map(item => {
      return {
        type: 'date',
        ...(item as any),
      };
    }),
  },
  [FieldTypeEnum.DATETIME]: {
    value: FieldTypeEnum.DATETIME,
    name: 'DATETIME',
    description: '日期时间',
    options: dateTimeOptions.map(item => {
      return {
        type: 'datetime',
        ...(item as any),
      };
    }),
  },
  [FieldTypeEnum.TIME]: {
    value: FieldTypeEnum.TIME,
    name: 'TIME',
    description: '时间',
    options: timeOptions.map(item => {
      return {
        type: 'time',
        ...(item as any),
      };
    }),
  },
  [FieldTypeEnum.BIGINT]: {
    value: FieldTypeEnum.BIGINT,
    name: 'BIGINT',
    description: '大整数',
    options: dataOptions,
  },
  [FieldTypeEnum.BIG_DECIMAL]: {
    value: FieldTypeEnum.BIG_DECIMAL,
    name: 'BIG_DECIMAL',
    description: '小数',
    options: dataOptions,
  },
  [FieldTypeEnum.TEXT]: {
    value: FieldTypeEnum.TEXT,
    name: 'TEXT',
    description: '文本',
    options: stringOptions,
  },
  [FieldTypeEnum.LONGTEXT]: {
    value: FieldTypeEnum.LONGTEXT,
    name: 'LONGTEXT',
    description: '大文本',
    options: stringOptions,
  },
  [FieldTypeEnum.ENUM]: {
    value: FieldTypeEnum.ENUM,
    name: 'ENUM',
    description: '枚举',
    options: enumOptions,
  },
  [FieldTypeEnum.BOOLEAN]: {
    value: FieldTypeEnum.BOOLEAN,
    name: 'BOOLEAN',
    description: '布尔',
    options: [
      { label: '为真', value: 'true' },
      { label: '为假', value: 'false' },
    ],
  },
  [FieldTypeEnum.INT]: {
    value: FieldTypeEnum.INT,
    name: 'INT',
    description: '整数',
    options: dataOptions,
  },
  [FieldTypeEnum.DOUBLE]: {
    value: FieldTypeEnum.DOUBLE,
    name: 'DOUBLE',
    description: '小数',
    options: dataOptions,
  },
  [FieldTypeEnum.ID]: {
    value: FieldTypeEnum.ID,
    name: 'ID',
    description: 'ID',
    options: stringOptions,
  },
};
