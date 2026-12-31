// 状态选项配置
export const STATUS_OPTIONS1 = [
  { label: '草稿', value: 0 },
  { label: '已上线', value: 1 },
  { label: '发布失败', value: 2 },
  { label: '待审核', value: 3 },
  { label: '审核中', value: 4 },
  { label: '审核成功', value: 5 },
  { label: '审核失败', value: 6 },
  { label: '已失效', value: 7 }
] as const

// 状态颜色映射（可选）
export const STATUS_TYPES = {
  0: 'info', // 草稿 - 灰色
  1: 'success', // 已上线 - 绿色
  2: 'danger', // 发布失败 - 红色
  3: 'warning', // 待审核 - 橙色
  4: '', // 审核中 - 蓝色
  5: '', // 审核成功 - 蓝色
  6: 'danger', // 审核失败 - 红色
  7: 'danger' // 已失效 - 红色
} as const

// 数据类型常量定义
export const DATA_TYPES = {
  1: 'String',
  2: 'Boolean',
  3: 'Integer',
  4: 'Long',
  5: 'Float',
  6: 'Double',
  7: 'Byte',
  8: 'Short',
  9: 'DateTime',
  10: 'Date',
  11: 'Decimal',
  12: 'Enum' // Enum 类型 比较特殊 传给接口改为 String
} as const
