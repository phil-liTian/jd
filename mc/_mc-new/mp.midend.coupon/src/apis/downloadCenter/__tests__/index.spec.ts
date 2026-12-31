import { beforeEach, describe, expect, it, vi } from 'vitest';
import { fetchDownloadCenterList, downloadExportFile } from '../index';

vi.mock('@/apis/index', () => ({
  defHttp: {
    post: vi.fn(),
  },
}));

import { defHttp } from '@/apis/index';

function wrapData<T>(data: T) {
  return { d: { bizCode: 1, msg: null, data } };
}

describe('apis/downloadCenter', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  describe('fetchDownloadCenterList', () => {
    const baseQuery = {
      exportTaskType: '' as const,
      status: '' as const,
      exportTimeBegin: '',
      exportTimeEnd: '',
      page: 1,
      pageSize: 20,
    };

    it('POST Export/V2/getList and maps fields including userName', async () => {
      vi.mocked(defHttp.post).mockResolvedValue(
        wrapData({
          total: 1,
          list: [
            {
              id: 11,
              userName: '张三',
              exportTaskType: 1,
              exportTaskTypeDesc: '券详细',
              status: 3,
              statusDesc: '导出成功',
              desc: '券详细导出',
              exportInTime: '2026-08-11T10:00:00',
              downloadUrl: 'https://example.com/a.xlsx',
            },
          ],
        })
      );

      const result = await fetchDownloadCenterList(baseQuery);

      expect(defHttp.post).toHaveBeenCalledWith({
        url: '/api/mpv-coupon/Export/V2/getList',
        data: { pageIndex: 1, pageSize: 20 },
      });
      expect(result).toEqual({
        total: 1,
        list: [
          {
            id: 11,
            userName: '张三',
            exportTaskType: 1,
            exportTaskTypeDesc: '券详细',
            status: 3,
            statusDesc: '导出成功',
            desc: '券详细导出',
            exportInTime: '2026-08-11T10:00:00',
            downloadUrl: 'https://example.com/a.xlsx',
          },
        ],
      });
    });

    it('omits empty enums/dates and maps page → pageIndex', async () => {
      vi.mocked(defHttp.post).mockResolvedValue(wrapData({ list: [], total: 0 }));

      await fetchDownloadCenterList({
        ...baseQuery,
        exportTaskType: 1,
        status: 3,
        exportTimeBegin: '2026-08-01',
        exportTimeEnd: '2026-08-11',
        page: 2,
        pageSize: 50,
      });

      expect(vi.mocked(defHttp.post).mock.calls[0][0].data).toEqual({
        exportTaskType: 1,
        status: 3,
        exportTimeBegin: '2026-08-01',
        exportTimeEnd: '2026-08-11',
        pageIndex: 2,
        pageSize: 50,
      });
    });

    it('userName missing becomes empty string', async () => {
      vi.mocked(defHttp.post).mockResolvedValue(
        wrapData({
          total: 1,
          list: [{ id: 1, exportTaskType: 1, status: 1 }],
        })
      );
      const result = await fetchDownloadCenterList(baseQuery);
      expect(result.list[0]!.userName).toBe('');
    });

    it('bizCode !== 1 throws', async () => {
      vi.mocked(defHttp.post).mockResolvedValue({
        d: { bizCode: 0, msg: '失败', data: null },
      });
      await expect(fetchDownloadCenterList(baseQuery)).rejects.toThrow('失败');
    });

    it('list null → empty array', async () => {
      vi.mocked(defHttp.post).mockResolvedValue(wrapData({ list: null, total: 0 }));
      await expect(fetchDownloadCenterList(baseQuery)).resolves.toEqual({
        list: [],
        total: 0,
      });
    });
  });

  describe('downloadExportFile', () => {
    it('GET DownloadFile with id and triggers blob download', async () => {
      const click = vi.fn();
      const revoke = vi.fn();
      vi.stubGlobal(
        'fetch',
        vi.fn().mockResolvedValue({
          ok: true,
          blob: async () => new Blob(['xlsx'], { type: 'application/octet-stream' }),
          headers: { get: () => null },
        })
      );
      vi.stubGlobal('URL', {
        createObjectURL: vi.fn(() => 'blob:mock'),
        revokeObjectURL: revoke,
      });
      const createElement = document.createElement.bind(document);
      vi.spyOn(document, 'createElement').mockImplementation(tag => {
        const el = createElement(tag);
        if (tag === 'a') {
          Object.defineProperty(el, 'click', { value: click });
        }
        return el;
      });

      await downloadExportFile(99);

      expect(fetch).toHaveBeenCalledWith('/api/mpv-coupon/Export/V2/DownloadFile?id=99', {
        method: 'GET',
        credentials: 'include',
      });
      expect(click).toHaveBeenCalled();
      expect(revoke).toHaveBeenCalledWith('blob:mock');

      vi.unstubAllGlobals();
      vi.restoreAllMocks();
    });

    it('non-ok response throws', async () => {
      vi.stubGlobal(
        'fetch',
        vi.fn().mockResolvedValue({ ok: false, status: 500, blob: async () => new Blob() })
      );
      await expect(downloadExportFile(1)).rejects.toThrow('下载失败');
      vi.unstubAllGlobals();
    });
  });
});
