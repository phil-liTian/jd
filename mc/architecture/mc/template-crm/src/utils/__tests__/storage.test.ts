/*
 * @Author: phil
 * @Date: 2026-07-10 10:56:50
 */
import { describe, it, expect, beforeEach } from 'vitest';
import { storage } from '../storage';

describe('storage', () => {
  beforeEach(() => {
    window.localStorage.clear();
  });

  it('set/get 对象时自动 JSON 序列化与反序列化', () => {
    storage.set('user', { name: 'phil', age: 18 });
    expect(window.localStorage.getItem('user')).toBe('{"name":"phil","age":18}');
    expect(storage.get<{ name: string; age: number }>('user')).toEqual({ name: 'phil', age: 18 });
  });

  it('set 字符串时直接存储，get 返回原始字符串', () => {
    storage.set('token', 'abc-123');
    expect(window.localStorage.getItem('token')).toBe('abc-123');
    expect(storage.get<string>('token')).toBe('abc-123');
  });

  it('get 不存在的 key 返回 null', () => {
    expect(storage.get('missing')).toBeNull();
  });

  it('get 遇到非 JSON 字符串时返回原始字符串', () => {
    window.localStorage.setItem('broken', '{not-json');
    expect(storage.get('broken')).toBe('{not-json');
  });

  it('remove 删除指定 key', () => {
    storage.set('a', 1);
    storage.set('b', 2);
    storage.remove('a');
    expect(storage.get('a')).toBeNull();
    expect(storage.get('b')).toBe(2);
  });

  it('clear 清空全部 key', () => {
    storage.set('a', 1);
    storage.set('b', 2);
    storage.clear();
    expect(window.localStorage.length).toBe(0);
  });

  it('支持 boolean、number、null 等基本类型', () => {
    storage.set('flag', true);
    storage.set('count', 42);
    storage.set('nil', null);
    expect(storage.get<boolean>('flag')).toBe(true);
    expect(storage.get<number>('count')).toBe(42);
    expect(storage.get('nil')).toBeNull();
  });
});
