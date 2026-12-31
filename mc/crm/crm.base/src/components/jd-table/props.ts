import type { PropType } from 'vue';
import type { BasicColumns } from './types/table';
import type { FormProps } from '../jd-form/types/form';

export const basicProps = {
  // form search 相关属性
  formConfig: {
    type: Object as PropType<FormProps>,
    default: () => ({}),
  },

  // table属性
  columns: {
    type: Array as PropType<BasicColumns[]>,
    default: () => [],
  },

  data: {
    type: Array as PropType<Recordable[]>,
    default: () => [],
  },

  // 查询接口处理
  api: {
    type: Function,
    default: null,
  },

  showForm: {
    type: Boolean,
    default: true,
  },

  // 控制是否立即请求列表内容, 解决动态参数的问题
  immediate: {
    type: Boolean,
    default: true,
  },

  beforeFetch: {
    type: Function,
    default: null,
  },

  afterFetch: {
    type: Function,
    default: null,
  },

  showPagination: {
    type: Boolean,
    default: true,
  },
};
