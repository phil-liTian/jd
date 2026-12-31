/*
 * @Author: phil
 * @Date: 2025-12-01 15:52:57
 */
import { propTypes } from '@/utils/propTypes';

export const basicFooterProps = {
  cancelButtonTxt: propTypes.string.def('取消'),
  confirmButtonTxt: propTypes.string.def('确认'),

  showCancelButton: propTypes.bool.def(true),
  showConfirmButton: propTypes.bool.def(true),
  cancelButtonOptions: {
    type: Object,
    default: () => ({
      type: 'default',
      size: 'default',
    }),
  },
  confirmButtonOptions: {
    type: Object,
    default: () => ({
      type: 'primary',
      size: 'default',
    }),
  },
};

export const basicProps = {
  show: propTypes.bool.def(false),
  showClose: Boolean,
  showFooter: propTypes.bool.def(true),

  // footer

  ...basicFooterProps,
};
