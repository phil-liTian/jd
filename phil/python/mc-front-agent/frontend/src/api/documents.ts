import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { apiFetch, BASE_URL } from '../lib/api'
import { getToken } from '../lib/auth'
import type { DocumentListResponse, DocumentOut, DocumentDetail } from './types'

export interface DocumentListParams {
  page?: number
  page_size?: number
}

export function useDocumentList(params: DocumentListParams = {}) {
  const qs = new URLSearchParams()
  qs.set('page', String(params.page ?? 1))
  qs.set('page_size', String(params.page_size ?? 20))
  return useQuery<DocumentListResponse>({
    queryKey: ['documents', 'list', params.page ?? 1, params.page_size ?? 20],
    queryFn: () => apiFetch<DocumentListResponse>(`/api/documents?${qs}`),
  })
}

export function useDocument(id: string | null) {
  return useQuery<DocumentDetail>({
    queryKey: ['documents', 'detail', id],
    queryFn: () => apiFetch<DocumentDetail>(`/api/documents/${id}`),
    enabled: !!id,
  })
}

export function useUploadDocument() {
  const qc = useQueryClient()
  return useMutation<DocumentOut, Error, File>({
    mutationFn: async (file) => {
      const form = new FormData()
      form.append('file', file)
      const token = getToken()
      const res = await fetch(`${BASE_URL}/api/documents`, {
        method: 'POST',
        headers: token ? { Authorization: `Bearer ${token}` } : undefined,
        body: form,
      })
      if (!res.ok) {
        throw new Error(`${res.status}: ${await res.text()}`)
      }
      return res.json() as Promise<DocumentOut>
    },
    onSuccess: () => qc.invalidateQueries({ queryKey: ['documents'] }),
  })
}

export function useUpdateDocument() {
  const qc = useQueryClient()
  return useMutation<DocumentDetail, Error, { id: string; content: string }>({
    mutationFn: ({ id, content }) =>
      apiFetch<DocumentDetail>(`/api/documents/${id}`, {
        method: 'PUT',
        body: JSON.stringify({ content }),
      }),
    onSuccess: (data) => {
      qc.invalidateQueries({ queryKey: ['documents'] })
      qc.setQueryData(['documents', 'detail', data.id], data)
    },
  })
}

export function useDeleteDocument() {
  const qc = useQueryClient()
  return useMutation<{ ok: boolean }, Error, string>({
    mutationFn: (id) => apiFetch<{ ok: boolean }>(`/api/documents?id=${id}`, { method: 'DELETE' }),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['documents'] }),
  })
}
