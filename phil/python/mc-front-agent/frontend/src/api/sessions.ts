import { useQuery, useMutation } from '@tanstack/react-query'
import { useQueryClient } from '@tanstack/react-query'
import { apiFetch } from '../lib/api'
import type { SessionListResponse, SessionDetail, SessionCreateResponse } from './types'

export function useSessionList(params: { page?: number; page_size?: number }) {
  const qs = new URLSearchParams()
  qs.set('page', String(params.page ?? 1))
  qs.set('page_size', String(params.page_size ?? 20))

  return useQuery<SessionListResponse>({
    queryKey: ['sessions', 'list', params.page ?? 1, params.page_size ?? 20],
    queryFn: () => apiFetch<SessionListResponse>(`/api/sessions?${qs}`),
  })
}

export function useSessionDetail(id: string | null) {
  return useQuery<SessionDetail>({
    queryKey: ['sessions', 'detail', id],
    queryFn: () => apiFetch<SessionDetail>(`/api/sessions?id=${id}`),
    enabled: !!id,
  })
}

export function useCreateSession() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: () => apiFetch<SessionCreateResponse>('/api/sessions', { method: 'POST' }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['sessions', 'list'] })
    },
  })
}

export function useDeleteSession() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: (id: string) =>
      apiFetch<void>(`/api/sessions/${id}`, { method: 'DELETE' }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['sessions', 'list'] })
    },
  })
}
