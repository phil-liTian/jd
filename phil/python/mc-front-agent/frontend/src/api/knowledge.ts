import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { apiFetch } from '../lib/api'
import type {
  KnowledgeListResponse,
  KnowledgeResponse,
  KnowledgeCreate,
  KnowledgeUpdate,
  TagsResponse,
} from './types'

export interface KnowledgeListParams {
  tag?: string
  q?: string
  page?: number
  page_size?: number
}

export function useKnowledgeList(params: KnowledgeListParams) {
  const qs = new URLSearchParams()
  if (params.tag) qs.set('tag', params.tag)
  if (params.q) qs.set('q', params.q)
  qs.set('page', String(params.page ?? 1))
  qs.set('page_size', String(params.page_size ?? 20))

  return useQuery<KnowledgeListResponse>({
    queryKey: ['knowledge', 'list', params.tag ?? null, params.q ?? null, params.page ?? 1, params.page_size ?? 20],
    queryFn: () => apiFetch<KnowledgeListResponse>(`/api/knowledge?${qs}`),
  })
}

export function useTags() {
  return useQuery<TagsResponse>({
    queryKey: ['knowledge', 'tags'],
    queryFn: () => apiFetch<TagsResponse>('/api/knowledge/tags'),
  })
}

export function useCreateKnowledge() {
  const qc = useQueryClient()
  return useMutation<KnowledgeResponse, Error, KnowledgeCreate>({
    mutationFn: (body) =>
      apiFetch<KnowledgeResponse>('/api/knowledge', {
        method: 'POST',
        body: JSON.stringify(body),
      }),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['knowledge'] }),
  })
}

export function useUpdateKnowledge() {
  const qc = useQueryClient()
  return useMutation<KnowledgeResponse, Error, { id: string; data: KnowledgeUpdate }>({
    mutationFn: ({ id, data }) =>
      apiFetch<KnowledgeResponse>(`/api/knowledge?id=${id}`, {
        method: 'PATCH',
        body: JSON.stringify(data),
      }),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['knowledge'] }),
  })
}

export function useDeleteKnowledge() {
  const qc = useQueryClient()
  return useMutation<{ message: string }, Error, string>({
    mutationFn: (id) =>
      apiFetch<{ message: string }>(`/api/knowledge?id=${id}`, { method: 'DELETE' }),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['knowledge'] }),
  })
}
