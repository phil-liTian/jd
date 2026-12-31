/**
 * URL 参数直连（Deep Link）通用工具
 *
 * 背景：用户中心等外部系统需要通过 URL 参数直接打开元数据 CRM 指定体系/计划的页面。
 * 统一参数约定（均为可选，query 形式）：
 * - progId            忠诚度计划ID（亦是体系两级树的父级ID）
 * - tierSettingId     层级体系ID（体系树的子级ID）
 * - accountSettingId  数值账户体系ID（体系树的子级ID）
 * - benefitSettingId  权益体系ID（体系树的子级ID）
 * - tab               页内 Tab 名（各页 el-tab-pane 的 name，不在白名单内则忽略）
 * - mode              view=查看 / edit=编辑
 * - lang              语言（zh-CN / zh-HK / en-US，全局路由守卫已处理）
 *
 * 兼容旧参数：accountId（站内既有跳转使用，继续可用；外部接入请用上面的标准参数）
 * 选择优先级：URL 参数 > 浏览器记忆的上次选择 > 默认首个项
 */

import type { LocationQuery, RouteLocationNormalizedLoaded, Router } from 'vue-router'

/** 体系树节点通用形状（父子两级，子节点挂在 children 下） */
export interface TreeNode {
  id?: string | number
  no?: string | number
  name?: string
  children?: TreeNode[]
  [key: string]: any
}

/** 按别名顺序返回首个非空 query 值（数组取第一个元素） */
export function getQueryValue(query: LocationQuery, ...names: string[]): string {
  for (const name of names) {
    const raw = query[name]
    const value = Array.isArray(raw) ? raw[0] : raw
    if (value !== undefined && value !== null && String(value) !== '') {
      return String(value)
    }
  }
  return ''
}

/** 宽松比较：数字与字符串互容 */
function isSameId(a: unknown, b: unknown): boolean {
  if (a === undefined || a === null || b === undefined || b === null) return false
  return String(a) === String(b)
}

/** 节点是否匹配给定 ID 或编号（id 与 no 都参与匹配，允许外部传业务编号） */
export function matchTreeNode(node: TreeNode, idOrNo: string): boolean {
  return isSameId(node.id, idOrNo) || isSameId(node.no, idOrNo)
}

/**
 * 在两级树中定位体系节点
 * @param tree          树数据
 * @param childIdOrNo   子节点 ID 或编号（体系ID，如 tierSettingId）
 * @param parentIdOrNo  可选，父节点 ID 或编号（计划ID，如 progId），用于限定搜索范围
 * @returns { parent, child }，未命中返回 null
 */
export function resolveTreeSelection(
  tree: TreeNode[],
  childIdOrNo: string,
  parentIdOrNo?: string
): { parent: TreeNode; child: TreeNode } | null {
  if (!tree?.length || !childIdOrNo) return null
  const parents = parentIdOrNo ? tree.filter((p) => matchTreeNode(p, parentIdOrNo)) : tree
  for (const parent of parents) {
    // 父节点没有子级时视为父子同体（部分树允许直接选父级）
    if (!parent.children?.length) {
      if (matchTreeNode(parent, childIdOrNo)) return { parent, child: parent }
      continue
    }
    const child = parent.children.find((c) => matchTreeNode(c, childIdOrNo))
    if (child) return { parent, child }
  }
  return null
}

/**
 * 从 query 中解析页内 Tab，不在白名单内时回退默认值
 */
export function resolveTabFromQuery(query: LocationQuery, validTabs: string[], fallback: string): string {
  const tab = getQueryValue(query, 'tab')
  return tab && validTabs.includes(tab) ? tab : fallback
}

/** 浅比较两个 query 是否等价（仅比较字符串化后的键值集合） */
function isSameQuery(a: LocationQuery, b: LocationQuery): boolean {
  const normalize = (q: LocationQuery) =>
    Object.entries(q)
      .map(([k, v]) => [k, Array.isArray(v) ? String(v[0]) : String(v ?? '')])
      .sort(([k1], [k2]) => (k1 < k2 ? -1 : 1))
      .map(([k, v]) => `${k}=${v}`)
      .join('&')
  return normalize(a) === normalize(b)
}

/**
 * 将当前选择回写到 URL（保留其他无关参数，空值删除），用户复制地址即可直达
 * 用 router.replace 避免污染浏览历史
 */
export function syncSelectionToQuery(
  router: Router,
  route: RouteLocationNormalizedLoaded,
  patch: Record<string, string | number | null | undefined>
) {
  const next: LocationQuery = { ...route.query }
  for (const [key, value] of Object.entries(patch)) {
    if (value === undefined || value === null || value === '') {
      delete next[key]
    } else {
      next[key] = String(value)
    }
  }
  if (!isSameQuery(next, route.query)) {
    router.replace({ query: next })
  }
}
