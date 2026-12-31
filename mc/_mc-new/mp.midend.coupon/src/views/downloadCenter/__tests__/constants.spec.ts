import { describe, expect, it } from 'vitest';
import {
  EXPORT_STATUS_OPTIONS,
  EXPORT_STATUS_LABEL,
  EXPORT_STATUS_TAG,
  EXPORT_STATUS_SUCCESS,
  EXPORT_TASK_TYPE_OPTIONS,
  EXPORT_TASK_TYPE_LABEL,
} from '../constants';

describe('downloadCenter constants', () => {
  describe('EXPORT_STATUS', () => {
    it('options cover 1–5', () => {
      expect(EXPORT_STATUS_OPTIONS.map(o => o.value).sort()).toEqual([1, 2, 3, 4, 5]);
    });

    it('labels match spec copy', () => {
      expect(EXPORT_STATUS_LABEL[1]).toBe('排队中');
      expect(EXPORT_STATUS_LABEL[2]).toBe('导出中');
      expect(EXPORT_STATUS_LABEL[3]).toBe('导出成功');
      expect(EXPORT_STATUS_LABEL[4]).toBe('失败');
      expect(EXPORT_STATUS_LABEL[5]).toBe('已失效');
    });

    it('EXPORT_STATUS_SUCCESS is 3', () => {
      expect(EXPORT_STATUS_SUCCESS).toBe(3);
    });

    it('tag types are defined for all statuses', () => {
      [1, 2, 3, 4, 5].forEach(v => {
        expect(EXPORT_STATUS_TAG[v]).toBeTruthy();
      });
    });
  });

  describe('EXPORT_TASK_TYPE', () => {
    it('options exclude 4 and 8 and include 1–18 set', () => {
      const values = EXPORT_TASK_TYPE_OPTIONS.map(o => o.value).sort((a, b) => a - b);
      expect(values).toEqual([1, 2, 3, 5, 6, 7, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18]);
    });

    it('sample labels match spec', () => {
      expect(EXPORT_TASK_TYPE_LABEL[1]).toBe('券详细');
      expect(EXPORT_TASK_TYPE_LABEL[15]).toBe('券码导出-纯券码');
      expect(EXPORT_TASK_TYPE_LABEL[18]).toBe('猫管家券核销明细');
    });
  });
});
