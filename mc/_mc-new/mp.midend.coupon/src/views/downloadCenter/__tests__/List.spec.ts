import { flushPromises, mount } from '@vue/test-utils';
import ElementPlus from 'element-plus';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import List from '../List.vue';

vi.mock('@a/downloadCenter', () => ({
  fetchDownloadCenterList: vi.fn(),
  downloadExportFile: vi.fn(),
}));

import { downloadExportFile, fetchDownloadCenterList } from '@a/downloadCenter';

const successRow = {
  id: 1,
  userName: '张三',
  exportTaskType: 1,
  exportTaskTypeDesc: '券详细',
  status: 3,
  statusDesc: '导出成功',
  desc: '描述A',
  exportInTime: '2026-08-11T10:00:00',
};

const queueRow = {
  ...successRow,
  id: 2,
  userName: '李四',
  status: 1,
  statusDesc: '排队中',
  desc: '描述B',
};

function createWrapper() {
  return mount(List, {
    global: { plugins: [ElementPlus] },
  });
}

describe('DownloadCenterList', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    vi.mocked(fetchDownloadCenterList).mockResolvedValue({ list: [], total: 0 });
    vi.mocked(downloadExportFile).mockResolvedValue(undefined);
  });

  it('mount loads list', async () => {
    createWrapper();
    await flushPromises();
    expect(fetchDownloadCenterList).toHaveBeenCalledTimes(1);
  });

  it('renders title 下载中心', () => {
    const wrapper = createWrapper();
    expect(wrapper.text()).toContain('下载中心');
  });

  it('shows download only for export success', async () => {
    vi.mocked(fetchDownloadCenterList).mockResolvedValue({
      list: [successRow, queueRow],
      total: 2,
    });
    const wrapper = createWrapper();
    await flushPromises();

    const downloadButtons = wrapper.findAll('button').filter(b => b.text().includes('下载'));
    expect(downloadButtons).toHaveLength(1);
  });

  it('click download calls downloadExportFile with id', async () => {
    vi.mocked(fetchDownloadCenterList).mockResolvedValue({
      list: [successRow],
      total: 1,
    });
    const wrapper = createWrapper();
    await flushPromises();

    const btn = wrapper.findAll('button').find(b => b.text().includes('下载'));
    await btn?.trigger('click');
    await flushPromises();

    expect(downloadExportFile).toHaveBeenCalledWith(1);
  });

  it('reset resets page and reloads', async () => {
    const wrapper = createWrapper();
    await flushPromises();
    vi.mocked(fetchDownloadCenterList).mockClear();

    const resetBtn = wrapper.findAll('button').find(b => b.text().includes('重置'));
    await resetBtn?.trigger('click');
    await flushPromises();

    expect(fetchDownloadCenterList).toHaveBeenCalledTimes(1);
  });

  it('renders userName and falls back to - when empty', async () => {
    vi.mocked(fetchDownloadCenterList).mockResolvedValue({
      list: [{ ...successRow, userName: '', exportInTime: '2026-08-11 10:00:00' }],
      total: 1,
    });
    const wrapper = createWrapper();
    await flushPromises();

    const userCell = wrapper.find('.el-table__body tbody tr').findAll('td')[1]!;
    expect(userCell.text()).toBe('-');
  });
});
