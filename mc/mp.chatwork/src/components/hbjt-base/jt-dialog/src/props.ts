/*
 * @Author: phil
 * @Date: 2025-05-26 17:23:06
 */
import { propTypes } from '@/utils/propTypes'

export const dialogFooter = {
  okText: propTypes.string.def('确定'),
  cancelText: propTypes.string.def('取消'),
  okBtnProps: propTypes.object.def({}),
  cancelBtnProps: propTypes.object.def({}),
  okType: propTypes.string.def('primary'),
  cancelType: propTypes.string.def('default'),
  showOkBtn: propTypes.bool.def(true),
  showCancelBtn: propTypes.bool.def(true),
}

export const dialogProps = {
  ...dialogFooter,
  value: propTypes.bool.def(true),
  title: propTypes.string.def(''),
}
