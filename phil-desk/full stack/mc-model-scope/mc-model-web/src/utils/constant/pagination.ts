/*
 * @Author: phil
 * @Date: 2026-07-14 19:52:43
 */
/**
 * el-pagination 分页组件默认配置
 * @description 提供统一的分页默认值，便于在表格列表中复用
 */
const DEFAULT_PAGE_SIZES = [10, 20, 30];
const DEFAULT_PAGE_SIZE = DEFAULT_PAGE_SIZES[0] ?? 10;

export const DEFAULT_PAGINATION = {
  /** 当前页码 */
  page: 1,
  /** 每页条数 */
  pageSize: DEFAULT_PAGE_SIZE,
  /** 总条数 */
  total: 0,
  /** 每页显示条数选项 */
  pageSizes: DEFAULT_PAGE_SIZES,
  /** 布局 */
  layout: 'total, sizes, prev, pager, next, jumper',
  /** 背景色 */
  background: true,
  /** 是否自动滚动到顶部 */
  autoScroll: true,
  /** 是否隐藏当只有一页时 */
  hideOnSinglePage: false,
  /** 小型分页 */
  small: false,
} as const;

/**
 * 分页相关快捷常量
 */
export const PAGE = {
  /** 默认页码 */
  DEFAULT_PAGE: DEFAULT_PAGINATION.page,
  /** 默认每页条数 */
  DEFAULT_PAGE_SIZE: DEFAULT_PAGINATION.pageSize,
} as const;
