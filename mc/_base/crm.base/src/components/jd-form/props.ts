/*
 * @Author: phil
 * @Date: 2025-10-16 10:15:34
 */
import type { CSSProperties, PropType } from 'vue';
import type { FormSchema } from './types/form';
import type { ButtonProps, ColProps, RowProps } from 'element-plus';
import { propTypes } from '@/utils/propTypes';

export const basicProps = {
  type: {
    type: String,
    default: 'default',
    validator: val => {
      return ['default', 'search'].includes(val);
    },
  },

  // 快捷给默认值
  formData: {
    type: Object,
    default: () => ({}),
  },

  schemas: {
    type: Array as PropType<FormSchema[]>,
    default: () => [],
  },

  compact: propTypes.bool.def(false),

  // 处理每个表单项的列属性
  baseColProps: {
    type: Object as PropType<Partial<ColProps>>,
    default: () => {},
  },
  baseRowStyle: {
    type: Object as PropType<CSSProperties>,
  },
  rowProps: {
    type: Object as PropType<Partial<RowProps>>,
    default: () => ({
      gutter: 12,
      // align: "middle",
    }),
  },
  // 是否自动设置placeholder
  autoSetPlaceHolder: {
    type: Boolean,
    default: true,
  },

  // formActions
  actionColOptions: {
    type: Object as PropType<ColProps>,
    default: () => {},
  },
  showActionButtonGroup: propTypes.bool.def(true),
  showResetButton: propTypes.bool.def(true),
  showSubmitButton: propTypes.bool.def(true),
  showSearchIcon: propTypes.bool.def(true),
  resetButtonTxt: propTypes.string.def('重置'),
  submitButtonTxt: propTypes.string.def('提交'),
  submitButtonOptions: {
    type: Object as PropType<ButtonProps>,
    default: () => ({
      type: 'primary',
    }),
  },
  resetButtonOptions: {
    type: Object as PropType<ButtonProps>,
    default: () => ({
      type: 'default',
    }),
  },

  colon: propTypes.bool.def(true),

  formSize: propTypes.oneOf(['large', 'small']).def('large'),
};
