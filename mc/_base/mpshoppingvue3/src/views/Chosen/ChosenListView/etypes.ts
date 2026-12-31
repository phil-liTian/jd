// 分类项
export interface CategoryItem {
  id: number
  mallId: number
  parentId: number
  name: string
  picture: string
  sort: number
  chosenRank: number
  linkedId: number
  groupId: number
  isParent: boolean
  isChosen: boolean
}

// 排序动作
export type SortAction = 1 | 2 | 3 | 4 // 1:置顶 2:上移 3:下移 4:置底

// 排序请求参数
export interface ShiftSortParams {
  id: number
  action: SortAction
}

// 删除请求参数
export interface DeleteParams {
  id: number
}

// 列表请求参数
export interface ListParams {
  mallId?: number
  isParent?: boolean
  isChosen?: boolean
  productSource?: number
}