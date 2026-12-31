/*
 * @Author: phil
 * @Date: 2025-07-07 20:04:10
 */
import { describe, expect, it } from 'vitest';
import { getGlobalState } from '../getGlobal';

describe('getGlobalState', () => {
  it('happy path', () => {
    const globalState = getGlobalState();
    expect(globalState.device).toBe('DESKTOP');
    expect(globalState.collapsed).toBe(false);
  });
});
