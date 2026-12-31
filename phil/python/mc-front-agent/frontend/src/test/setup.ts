import '@testing-library/jest-dom'
import { vi } from 'vitest'

// jsdom 默认 opaque origin 导致 localStorage 不可用，装一个内存版 polyfill
if (!globalThis.localStorage || typeof globalThis.localStorage.clear !== 'function') {
  const store = new Map<string, string>()
  const memoryLocalStorage: Storage = {
    getItem: (k: string) => store.get(k) ?? null,
    setItem: (k: string, v: string) => { store.set(k, String(v)) },
    removeItem: (k: string) => { store.delete(k) },
    clear: () => store.clear(),
    key: (i: number) => Array.from(store.keys())[i] ?? null,
    get length() { return store.size },
  }
  vi.stubGlobal('localStorage', memoryLocalStorage)
}
