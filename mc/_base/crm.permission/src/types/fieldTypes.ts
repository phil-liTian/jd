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

/**
 * 字段类型映射
 * 将字段类型枚举值映射到详细信息
 */
export const FIELD_TYPE_MAP: Record<FieldTypeEnum, FieldTypeInfo> = {
  [FieldTypeEnum.STRING]: {
    value: FieldTypeEnum.STRING,
    name: 'STRING',
    description: '字符串',
    options: [
      { label: '等于', value: 'eq' },
      { label: '不等于', value: 'ne' },
      { label: '包含', value: 'like' },
      { label: '不包含', value: 'notLike' },
      { label: '为空', value: 'isNull' },
      { label: '不为空', value: 'isNotNull' },
    ],
  },
  [FieldTypeEnum.INTEGER]: {
    value: FieldTypeEnum.INTEGER,
    name: 'INTEGER',
    description: '整数',
    options: [
      { label: '等于', value: 'eq' },
      { label: '不等于', value: 'ne' },
      { label: '大于', value: 'gt' },
      { label: '大于等于', value: 'ge' },
      { label: '小于', value: 'lt' },
      { label: '小于等于', value: 'le' },
      { label: '为空', value: 'isNull' },
      { label: '不为空', value: 'isNotNull' },
    ],
  },
  [FieldTypeEnum.DATE]: {
    value: FieldTypeEnum.DATE,
    name: 'DATE',
    description: '日期',
    options: [
      { label: '等于', value: 'eq' },
      { label: '不等于', value: 'ne' },
      { label: '大于', value: 'gt' },
      { label: '大于等于', value: 'ge' },
      { label: '小于', value: 'lt' },
      { label: '小于等于', value: 'le' },
      { label: '为空', value: 'isNull' },
      { label: '不为空', value: 'isNotNull' },
    ],
  },
  [FieldTypeEnum.DATETIME]: {
    value: FieldTypeEnum.DATETIME,
    name: 'DATETIME',
    description: '日期时间',
    options: [
      { label: '等于', value: 'eq' },
      { label: '不等于', value: 'ne' },
      { label: '大于', value: 'gt' },
      { label: '大于等于', value: 'ge' },
      { label: '小于', value: 'lt' },
      { label: '小于等于', value: 'le' },
      { label: '为空', value: 'isNull' },
      { label: '不为空', value: 'isNotNull' },
    ],
  },
  [FieldTypeEnum.TIME]: {
    value: FieldTypeEnum.TIME,
    name: 'TIME',
    description: '时间',
    options: [
      { label: '等于', value: 'eq' },
      { label: '不等于', value: 'ne' },
      { label: '大于', value: 'gt' },
      { label: '大于等于', value: 'ge' },
      { label: '小于', value: 'lt' },
      { label: '小于等于', value: 'le' },
      { label: '为空', value: 'isNull' },
      { label: '不为空', value: 'isNotNull' },
    ],
  },
  [FieldTypeEnum.BIGINT]: {
    value: FieldTypeEnum.BIGINT,
    name: 'BIGINT',
    description: '大整数',
    options: [
      { label: '等于', value: 'eq' },
      { label: '不等于', value: 'ne' },
      { label: '大于', value: 'gt' },
      { label: '大于等于', value: 'ge' },
      { label: '小于', value: 'lt' },
      { label: '小于等于', value: 'le' },
      { label: '为空', value: 'isNull' },
      { label: '不为空', value: 'isNotNull' },
    ],
  },
  [FieldTypeEnum.BIG_DECIMAL]: {
    value: FieldTypeEnum.BIG_DECIMAL,
    name: 'BIG_DECIMAL',
    description: '小数',
    options: [
      { label: '等于', value: 'eq' },
      { label: '不等于', value: 'ne' },
      { label: '大于', value: 'gt' },
      { label: '大于等于', value: 'ge' },
      { label: '小于', value: 'lt' },
      { label: '小于等于', value: 'le' },
      { label: '为空', value: 'isNull' },
      { label: '不为空', value: 'isNotNull' },
    ],
  },
  [FieldTypeEnum.TEXT]: {
    value: FieldTypeEnum.TEXT,
    name: 'TEXT',
    description: '文本',
    options: [
      { label: '等于', value: 'eq' },
      { label: '不等于', value: 'ne' },
      { label: '包含', value: 'like' },
      { label: '不包含', value: 'notLike' },
      { label: '为空', value: 'isNull' },
      { label: '不为空', value: 'isNotNull' },
    ],
  },
  [FieldTypeEnum.LONGTEXT]: {
    value: FieldTypeEnum.LONGTEXT,
    name: 'LONGTEXT',
    description: '大文本',
    options: [
      { label: '等于', value: 'eq' },
      { label: '不等于', value: 'ne' },
      { label: '包含', value: 'like' },
      { label: '不包含', value: 'notLike' },
      { label: '为空', value: 'isNull' },
      { label: '不为空', value: 'isNotNull' },
    ],
  },
  [FieldTypeEnum.ENUM]: {
    value: FieldTypeEnum.ENUM,
    name: 'ENUM',
    description: '枚举',
    options: [
      { label: '等于', value: 'eq' },
      { label: '不等于', value: 'ne' },
      { label: '为空', value: 'isNull' },
      { label: '不为空', value: 'isNotNull' },
    ],
  },
  [FieldTypeEnum.BOOLEAN]: {
    value: FieldTypeEnum.BOOLEAN,
    name: 'BOOLEAN',
    description: '布尔',
    options: [
      { label: '等于', value: 'eq' },
      { label: '为空', value: 'isNull' },
      { label: '不为空', value: 'isNotNull' },
    ],
  },
};
