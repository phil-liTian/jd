/*
 * 模型引擎 —— HTTP helper 与分页 composable
 *
 * 外层 {m,d,e} 由基座 defHttp 解包到 d（即 BizResult），
 * 内层 {bizCode,msg,data} 在此解包：bizCode!==1 抛错，否则返回 data。
 */
import { ref, reactive, type Ref } from 'vue';
import { defHttp } from '@/apis/index';
import envconfig from '@/utils/envconfig';
import type { BizResult, Pager, PageReq } from './types';

/** 接口前缀：dev=/api/modelengine（走 vite 代理），prod=完整域名（基座 window 注入或 env 兜底） */
const BASE = envconfig.modelengine || '/api/modelengine';

/**
 * 发起 model 域 POST 请求并解包内层 BizResult。
 * @param url  相对路径，如 '/model/field/pageList'
 * @param data 请求体（body）
 * @param params 查询参数（备用，当前接口均走 body 传参）
 */
export function modelPost<T>(
  url: string,
  data?: object,
  params?: Record<string, unknown>
): Promise<T> {
  return defHttp.post({ url: BASE + url, data, params }).then((res: BizResult<T>) => {
    if (!res || res.bizCode !== 1) {
      throw new Error(res?.msg || '操作失败');
    }
    console.log('res.data', res.data);

    return res.data;
  });
}

// ---- 分页 composable（服务端分页，7 个域共用）----
/**
 * 封装服务端游标分页逻辑，避免每个页面重复编写 ~80 行样板。
 * 后端用 {lastId, prePageIndex, pageIndex, pageSize} 游标分页，
 * 这里顺向翻页时携带 lastId 优化深分页，跳页时回退为纯 offset。
 */
export function useModelPage<T extends { id: number }>(initialPageSize = 20) {
  const data: Ref<T[]> = ref<T[]>([]) as Ref<T[]>;
  const total = ref(0);
  const loading = ref(false);
  const page = reactive({ pageIndex: 1, pageSize: initialPageSize });

  // 游标：上一页最后一条 id + 上一页索引
  let lastId: number | null = null;
  let prePageIndex = 0;

  /**
   * 拉取列表。
   * @param fetchFn  各域的 pageList 调用，接收完整 PageReq+filters，返回 Pager<T>
   * @param filters   业务过滤条件
   */
  async function fetchList(
    fetchFn: (req: PageReq) => Promise<Pager<T>>,
    filters: Record<string, unknown> = {}
  ): Promise<void> {
    loading.value = true;
    try {
      const req: PageReq = {
        ...filters,
        pageIndex: page.pageIndex,
        pageSize: page.pageSize,
        lastId,
        prePageIndex,
      };
      const res = await fetchFn(req);
      data.value = res.data ?? [];
      total.value = res.totalCount ?? 0;
      // 记录游标，供下一页使用
      lastId = data.value.length ? (data.value[data.value.length - 1]!.id as number) : lastId;
      prePageIndex = page.pageIndex;
    } finally {
      loading.value = false;
    }
  }

  /** 切换页码（重置游标，回退为 offset） */
  function onPageChange(p: number): void {
    page.pageIndex = p;
    lastId = null;
    prePageIndex = 0;
  }

  /** 切换每页条数（重置到第一页 + 游标） */
  function onSizeChange(s: number): void {
    page.pageSize = s;
    page.pageIndex = 1;
    lastId = null;
    prePageIndex = 0;
  }

  /** 查询/重置时回到第一页 */
  function resetCursor(): void {
    page.pageIndex = 1;
    lastId = null;
    prePageIndex = 0;
  }

  return { data, total, loading, page, fetchList, onPageChange, onSizeChange, resetCursor };
}

/**
 * 一次性拉取全量数据（pageSize:999），用于抽屉内跨域下拉选项。
 * 各页面打开抽屉时调用，结果缓存到组件 ref，不做全局共享。
 */
export async function loadAll<T>(fetchFn: (req: PageReq) => Promise<Pager<T>>): Promise<T[]> {
  const res = await fetchFn({ pageIndex: 1, pageSize: 99999, prePageIndex: 0, lastId: null });
  return res.data ?? [];
}
