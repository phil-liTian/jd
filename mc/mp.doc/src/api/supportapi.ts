import request from '@/utils/request'

//菜单
export function Getmenu(id: number) {
  return request({
    url: '/docs/docinfos/docmenu/' + id,
  })
}

//文档详情
export function Getdocdetail(id: number) {
  return request({
    url: '/docs/docinfos/docdetail/' + id,
  })
}

//公告
export function GetNoticeList(data: object) {
  return request({
    url: '/docs/docinfos/notice/list',
    method: 'post',
    data,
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
