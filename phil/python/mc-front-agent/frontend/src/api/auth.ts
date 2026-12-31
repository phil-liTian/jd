import { apiFetch } from '../lib/api'

export interface LoginResponse {
  access_token: string
  token_type: string
  username: string
  role: string
}

export interface MeResponse {
  id: string
  username: string
  role: string
  is_active: boolean
}

export async function loginRequest(payload: { username: string; password: string }): Promise<LoginResponse> {
  return apiFetch<LoginResponse>('/auth/login', {
    method: 'POST',
    body: JSON.stringify(payload),
  })
}

export async function fetchMe(): Promise<MeResponse> {
  return apiFetch<MeResponse>('/auth/me')
}
