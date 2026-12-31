/*
 * @Author: phil
 * @Date: 2025-05-23 10:42:21
 */
import { propTypes } from '@/utils/propTypes'
import type { ButtonProps, FormItemProp, FormProps, RowProps } from 'element-plus'
import type { ColProps } from 'element-plus/lib/components/index.js'
import type { PropType } from 'vue'

export const formActionProps = {
  showActionButtonGroup: propTypes.bool.def(true),
  showConfirmBtn: propTypes.bool.def(true),
  showCancelBtn: propTypes.bool.def(true),
  actionColOptions: {
    type: Object as PropType<ColProps>,
    default: () => ({}),
  },
  confirmText: {
    type: String,
    default: '查询',
  },
  submitBtnOptions: {
    type: Object as PropType<ButtonProps>,
    default: () => ({}),
  },
  cancelText: {
    type: String,
    default: '取消',
  },
  cancelBtnOptions: {
    type: Object as PropType<ButtonProps>,
    default: () => ({}),
  },
}

export const basicProps = {
  value: {
    type: Object,
    default: () => ({}),
  },

  formConfig: {
    type: Object as PropType<FormProps>,
    default: () => ({}),
  },

  colon: {
    type: Boolean,
    default: true,
  },

  formItems: {
    type: Array as PropType<FormItemProp[]>,
    default: () => [],
  },

  // 每列的通用属性
  colProps: {
    type: Object as PropType<ColProps>,
    default: () => ({}),
  },

  // 每行的通用属性
  rowProps: {
    type: Object as PropType<RowProps>,
    default: () => ({ gutter: 10 }),
  },

  ...formActionProps,
}
