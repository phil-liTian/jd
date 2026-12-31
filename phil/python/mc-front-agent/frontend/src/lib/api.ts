/*
 * @Author: phil
 * @Date: 2026-07-02 10:35:34
 */
import { getToken } from './auth'

export const BASE_URL = import.meta.env.VITE_API_URL ?? 'http://localhost:8000'
export const MALLCOO_BASE_URL = import.meta.env.VITE_MALLCOO_URL ?? 'https://mp-t.mallcoo.cn'

export async function apiFetch<T>(path: string, init?: RequestInit): Promise<T> {
  const { headers: extraHeaders, ...restInit } = init ?? {}
  const token = getToken()
  const authHeader: Record<string, string> = token ? { Authorization: `Bearer ${token}` } : {}
  const cookieHeader = { 'X-Mallcoo-Cookie': document.cookie }
  const res = await fetch(`${BASE_URL}${path}`, {
    headers: { 'Content-Type': 'application/json', ...authHeader, ...cookieHeader, ...(extraHeaders as Record<string, string> | undefined) },
    ...restInit,
  })
  if (!res.ok) {
    const text = await res.text()
    throw new Error(`${res.status}: ${text}`)
  }
  if (res.status === 204 || res.headers.get('content-length') === '0') {
    return undefined as T
  }
  return res.json() as Promise<T>
}
