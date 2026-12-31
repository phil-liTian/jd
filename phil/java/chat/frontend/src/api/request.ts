import type { ApiResult } from './types'
import { mockHandlers } from './mock'

const USE_MOCK = import.meta.env.VITE_USE_MOCK === 'true'
const API_BASE = import.meta.env.VITE_API_BASE || '/api'

/**
 * 统一请求入口。全部 POST + body（对齐 api.md）。
 * USE_MOCK=true 走本地 mock；false 走真实后端。
 * ——切换只需改 .env 的 VITE_USE_MOCK，业务代码零改动。
 */
export async function request<T>(path: string, body: unknown = {}): Promise<T> {
  if (USE_MOCK) {
    const handler = mockHandlers[path]
    if (!handler) throw new Error(`[mock] 未实现的接口: ${path}`)
    // 模拟网络延迟
    await new Promise((r) => setTimeout(r, 150))
    const res = handler(body) as ApiResult<T>
    if (res.code !== 0) throw new Error(res.msg)
    return res.data
  }

  const token = localStorage.getItem('token')
  const resp = await fetch(API_BASE + path, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
    },
    body: JSON.stringify(body),
  })
  const res: ApiResult<T> = await resp.json()
  if (res.code !== 0) throw new Error(res.msg)
  return res.data
}

// 文件上传单独走 multipart（对齐 oss-upload.md）
export async function uploadFile(file: File): Promise<import('./types').Attachment> {
  if (USE_MOCK) {
    await new Promise((r) => setTimeout(r, 300))
    return {
      fileName: file.name,
      fileUrl: URL.createObjectURL(file),
      fileSize: file.size,
      mimeType: file.type,
      width: null,
      height: null,
    }
  }
  const token = localStorage.getItem('token')
  const form = new FormData()
  form.append('file', file)
  const resp = await fetch(API_BASE + '/file/upload', {
    method: 'POST',
    headers: token ? { Authorization: `Bearer ${token}` } : {},
    body: form,
  })
  const res: ApiResult<import('./types').Attachment> = await resp.json()
  if (res.code !== 0) throw new Error(res.msg)
  return res.data
}
