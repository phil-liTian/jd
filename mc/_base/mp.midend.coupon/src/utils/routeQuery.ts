import type { LocationQuery, LocationQueryValue } from 'vue-router';

const TENANT_KEYS = ['mgroupID', 'mallID'] as const;

function firstQueryValue(value: LocationQueryValue | LocationQueryValue[]): string | undefined {
  const candidates = Array.isArray(value) ? value : [value];
  for (const raw of candidates) {
    if (raw == null) continue;
    const text = String(raw).trim();
    if (text) return text;
  }
  return undefined;
}

/** 从当前路由 query 中按忽略大小写拾取 mgroupID / mallID（有值才返回） */
export function pickTenantQuery(query: LocationQuery): Record<string, string> {
  const result: Record<string, string> = {};
  const entries = Object.entries(query);

  for (const canonical of TENANT_KEYS) {
    const found = entries.find(([key]) => key.toLowerCase() === canonical.toLowerCase());
    if (!found) continue;
    const value = firstQueryValue(found[1]);
    if (value) result[canonical] = value;
  }

  return result;
}
