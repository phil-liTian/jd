/*
 * @Author: phil
 * @Date: 2025-05-23 10:15:38
 */
import { basicProps } from '../props'
type BasicProps = typeof basicProps

export const useColcumns = (props: BasicProps, emits) => {
  // 按钮点击事件
  const handleBtnClick = (item, row) => {
    emits('btnClick', { item, row })
  }

  return {
    handleBtnClick,
  }
}
