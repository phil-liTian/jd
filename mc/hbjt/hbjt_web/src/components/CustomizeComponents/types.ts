import type { TableColumnCtx } from 'element-plus';

export type TypeProps = 'index' | 'selection' | 'radio' | 'expand'

export interface ColumnProps<T = any>
  extends Partial<Omit<TableColumnCtx<T>, 'type' | 'children' | 'renderCell' | 'renderHeader'>> {
  type?: TypeProps; // 列类型
  headerSlotName?: string; // 自定义表头
}

export interface IPageInfo {
  pageNum: number;
  pageSize: number;
  total: number;
}
