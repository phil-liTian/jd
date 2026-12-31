import type { PropType } from 'vue'
import type { BasicCulumn } from './types/table'

export const basicProps = {
  api: {
    type: Function as PropType<(...args: any[]) => Promise<any>>,
    default: undefined,
  },

  columns: {
    type: Array as PropType<BasicCulumn[]>,
    default: () => [],
  },

  data: {
    type: Array as PropType<Record<string, any>[]>,
    default: () => [],
  },

  // 给api请求注册参数
  transformParams: {
    type: Function as PropType<(params) => any>,
    default: () => ({}),
  },

  transformDataSource: {
    type: Function as PropType<(datasource) => any>,
    default: undefined,
  },

  // page组件配置参数
  layout: {
    type: String,
    default: 'total, sizes, prev, pager, next, jumper',
  },

  pageSizes: {
    type: Array as PropType<number[]>,
    default: () => [10, 20, 30, 40, 50],
  },

  pageSize: {
    type: Number,
    default: 10,
  },

  total: {
    type: Number,
    default: 0,
  },

  current: {
    type: Number,
    default: 1,
  },
}
