import { describe, expect, it } from 'vitest';
import { pickTenantQuery } from '../routeQuery';

describe('pickTenantQuery', () => {
  it('有值时按规范键名返回', () => {
    expect(pickTenantQuery({ mallID: '10', mgroupID: '20', other: 'x' })).toEqual({
      mallID: '10',
      mgroupID: '20',
    });
  });

  it('忽略大小写读取并写出规范键名', () => {
    expect(pickTenantQuery({ MallId: '1', MGROUPID: '2' })).toEqual({
      mallID: '1',
      mgroupID: '2',
    });
  });

  it('空字符串 / null / 缺失不返回', () => {
    expect(pickTenantQuery({ mallID: '', mgroupID: null, foo: '1' })).toEqual({});
    expect(pickTenantQuery({})).toEqual({});
  });

  it('数组取值取第一个非空', () => {
    expect(pickTenantQuery({ mallID: ['', '9'] })).toEqual({ mallID: '9' });
  });
});
