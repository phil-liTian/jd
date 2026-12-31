/*
 * @Author: phil
 * @Date: 2025-05-23 10:15:38
 */
import type { TableColumnCtx } from 'element-plus'

export interface BasicCulumn extends TableColumnCtx<string> {
  // TODO
  type: string // 列类型 可以是slot、text,image,button等等 后续可拓展
}
