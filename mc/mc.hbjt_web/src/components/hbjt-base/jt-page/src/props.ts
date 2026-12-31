/*
 * @Author: phil
 * @Date: 2025-05-23 10:15:38
 */
import type { PropType } from 'vue'

export const basicProps = {
  pageType: {
    type: String as PropType<'navPage' | 'subPage'>,
    default: 'navPage',
    validator: (value: string) => {
      return ['navPage', 'subPage'].includes(value)
    },
  },
  title: {
    type: String,
    default: '',
  },
}
