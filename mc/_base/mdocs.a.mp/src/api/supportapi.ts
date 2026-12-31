import request from '@/utils/request'

//菜单
export function Getmenu(id: number) {
  return request({
    url: '/docs/docinfos/docmenu/' + id,
  })
}

// 搜索关键字文档
export function PostDocsearch(data: object) {
  return request({
    url: '/docs/docinfos/docsearch',
    method: 'post',
    data,
  })
}
