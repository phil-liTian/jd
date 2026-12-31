import axios from 'axios'

const api = axios.create({
  baseURL: '/',
  timeout: 0,
})

export async function simpleUpload(file, onProgress) {
  const fd = new FormData()
  fd.append('file', file)
  const res = await api.post('/oss/upload', fd, {
    onUploadProgress: (e) => onProgress?.(e.loaded, e.total),
  })
  return res.data
}

export async function initMultipart(fileName) {
  const fd = new URLSearchParams()
  fd.append('fileName', fileName)
  const res = await api.post('/oss/multipart/init', fd)
  return res.data
}

export async function uploadPart(uploadId, partNum, chunk, onProgress) {
  const fd = new FormData()
  fd.append('file', chunk)
  const res = await api.post('/oss/multipart/upload', fd, {
    params: { uploadId, partNum },
    onUploadProgress: (e) => onProgress?.(e.loaded, e.total),
  })
  return res.data
}

export async function listParts(uploadId) {
  const res = await api.get('/oss/multipart/parts', { params: { uploadId } })
  return res.data
}

export async function completeMultipart(uploadId, parts) {
  const res = await api.post('/oss/multipart/complete', parts, {
    params: { uploadId },
  })
  return res.data
}

export async function abortMultipart(uploadId) {
  const res = await api.delete('/oss/multipart/abort', { params: { uploadId } })
  return res.data
}
