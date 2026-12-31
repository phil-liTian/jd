// 商品品类树节点
export interface ProductTypeTreeNode {
  id: string | number
  text: string
  children?: ProductTypeTreeNode[]
  state?: {
    opened?: boolean
    selected?: boolean
    disabled?: boolean
  }
  li_attr?: {
    [key: string]: any
  }
  a_attr?: {
    [key: string]: any
    href?: string
    pid?: string
  }
}

// 新增商品品类表单
export interface AddForm {
  ids: string
  mallId: number
}

// 删除商品品类表单
export interface DeleteForm {
  id: string | number
  mallId: number
}

// API 响应
export interface ProductTypeResponse {
  Code: number
  Data: any
  Message: string
}