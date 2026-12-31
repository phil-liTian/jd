import request from '@/utils/request'
const api = '/api/enterprisewx'

// =========素材管理==========

// 添加素材
export function addMaterialApi(data: any): Promise<unknown> {
  return request({
    url: api + '/material/add',
    data,
  })
}

// 获取素材列表
export function getMaterialListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/material/list',
    data,
  })
}

// 编辑素材
export function updateMaterialApi(data: any): Promise<unknown> {
  return request({
    url: api + '/material/update',
    data,
  })
}

// 删除素材
export function delMaterialApi(data: any): Promise<unknown> {
  return request({
    url: api + '/material/delete',
    data,
  })
}

// 获取稿定授权码
export function authorizedCodeApi(data: any): Promise<unknown> {
  return request({
    method: 'get',
    url: api + '/material/authorizedCode',
    params: data,
  })
}

// 获取权益使用凭证
export function useCertApi(data: any): Promise<unknown> {
  return request({
    url: api + '/material/useCert',
    data,
  })
}

// =========知识库管理==========

// 知识库集合查询
export function getKnowledgeBaseListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/knowledgeBase/list',
    data,
  })
}

// 知识库详情
export function getKnowledgeBaseDetailApi(data: any): Promise<unknown> {
  return request({
    url: api + '/knowledgeBase/detail',
    data,
  })
}

// 删除知识库
export function deleteKnowledgeBaseApi(data: any): Promise<unknown> {
  return request({
    url: api + '/knowledgeBase/delete',
    data,
  })
}

// 新增、修改知识库
export function saveKnowledgeBaseApi(data: any): Promise<unknown> {
  return request({
    url: api + '/knowledgeBase/save',
    data,
  })
}

// 导出
export function exportKnowledgeBaseListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/knowledgeBase/export',
    data,
  })
}

// 导入
export function uploadKnowledgeBaseListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/knowledgeBase/upload',
    data,
    headers: {
      'Content-Type': 'multipart/form-data',
    },
  })
}

// 替换
export function replaceKnowledgeBaseListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/knowledgeBase/replace',
    data,
    headers: {
      'Content-Type': 'multipart/form-data',
    },
  })
}

// 下载导出模板
export function exportKnowledgeBaseModelApi(data: any): Promise<unknown> {
  return request({
    url: api + '/knowledgeBase/export/model',
    data,
    responseType: 'blob',
  })
}

// 导出成QA格式(导出索引文件)
export function exportQAKnowledgeBaseModelApi(data: any): Promise<unknown> {
  return request({
    url: api + '/knowledgeBase/exportQA',
    data,
    responseType: 'blob',
  })
}


// 同步知识库
export function synctoaigcKnowledgeBaseModelApi(data: any): Promise<unknown> {
  return request({
    url: api + '/knowledgeBase/synctoaigc',
    data,
  })
}

// =========话术库管理==========

// 话术库集合
export function getScriptLibraryListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/scriptLibrary/list',
    data,
  })
}

// 话术库详情
export function getScriptLibraryDetailApi(data: any): Promise<unknown> {
  return request({
    url: api + '/scriptLibrary/detail',
    data,
  })
}

// 删除话术库
export function deleteScriptLibraryApi(data: any): Promise<unknown> {
  return request({
    url: api + '/scriptLibrary/delete',
    data,
  })
}

// 新增、修改话术库
export function saveScriptLibraryApi(data: any): Promise<unknown> {
  return request({
    url: api + '/scriptLibrary/save',
    data,
  })
}

// 启动-停止
export function updateScriptLibraryStatusApi(data: any): Promise<unknown> {
  return request({
    url: api + '/scriptLibrary/updateStatus',
    data,
  })
}

// 导出
export function exportScriptLibraryListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/scriptLibrary/export',
    data,
  })
}

// 导入
export function uploadScriptLibraryListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/scriptLibrary/upload',
    data,
    headers: {
      'Content-Type': 'multipart/form-data',
    },
  })
}

// 替换
export function replaceScriptLibraryListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/scriptLibrary/replace',
    data,
    headers: {
      'Content-Type': 'multipart/form-data',
    },
  })
}

// 下载导出模板
export function exportScriptLibraryModelApi(data: any): Promise<unknown> {
  return request({
    url: api + '/ScriptLibrary/export/model',
    data,
    responseType: 'blob',
  })
}


// ========目录管理==========
// 目录列表
export function getContentDirectoryListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/contentDirectory/list',
    data,
  })
}

// 目录详情
export function getContentDirectoryDetailApi(data: any): Promise<unknown> {
  return request({
    url: api + '/contentDirectory/detail',
    data,
  })
}

// 删除目录
export function deleteContentDirectoryApi(data: any): Promise<unknown> {
  return request({
    url: api + '/contentDirectory/delete',
    data,
  })
}

// 新增、编辑目录
export function saveContentDirectoryApi(data: any): Promise<unknown> {
  return request({
    url: api + '/contentDirectory/save',
    data,
  })
}
