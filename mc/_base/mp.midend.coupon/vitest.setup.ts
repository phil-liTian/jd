import { vi } from 'vitest';

// unplugin-vue-router 的 `definePage` 是由 vite 插件在编译时提取的宏。
// vitest 不运行该插件，因此 `<script setup>` 中调用 `definePage(...)`
// 会触发 ReferenceError。这里提供与运行时等价的 no-op 实现。
vi.stubGlobal('definePage', (route: unknown) => route);

// Node 22+ 自带 `globalThis.localStorage`，但在未提供有效
// `--localstorage-file` 路径时该对象没有任何方法。vitest 的 jsdom 环境
// 不会覆盖它（`localStorage` 不在 populateGlobal 的 KEYS 列表中），
// 因此 `window.localStorage.*` 调用会失败。这里用内存实现替换它。
const memoryStorage = new Map<string, string>();
vi.stubGlobal('localStorage', {
  getItem(key: string) {
    return memoryStorage.get(key) ?? null;
  },
  setItem(key: string, value: string) {
    memoryStorage.set(key, String(value));
  },
  removeItem(key: string) {
    memoryStorage.delete(key);
  },
  clear() {
    memoryStorage.clear();
  },
  key(index: number) {
    return Array.from(memoryStorage.keys())[index] ?? null;
  },
  get length() {
    return memoryStorage.size;
  },
});
