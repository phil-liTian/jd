/*
 * @Author: phil
 * @Date: 2025-10-15 20:17:48
 */
import type { TableColumnCtx } from 'element-plus';

export interface FetchParams {
  searchInfo?: Recordable;
  page?: number;
  sortInfo?: Recordable;
  filterInfo?: Recordable;
}

export interface BasicColumns extends TableColumnCtx {
  list?: {
    key: string;
    label: string;
  }[];
}

export interface BasicTableProps {
  columns: BasicColumns[];
  dataSource: any[];
  api: (params?: any) => Promise<any>;
  beforeFetch?: (params?: any) => Promise<any>;
  afterFetch?: (params?: any) => Promise<any>;
  showPagination?: Boolean;
  immediate?: Boolean;
}
