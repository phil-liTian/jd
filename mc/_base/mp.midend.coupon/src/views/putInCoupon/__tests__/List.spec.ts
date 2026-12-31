import { flushPromises, mount } from '@vue/test-utils';
import ElementPlus from 'element-plus';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import List from '../List.vue';

vi.mock('@/apis/putInChannel', () => ({
  fetchPutInChannelList: vi.fn().mockResolvedValue({
    list: [{ id: 1, channelEnumValue: 10, name: '会员中心' }],
    total: 1,
  }),
}));

vi.mock('@/apis/putInCoupon', () => ({
  fetchPutInCouponList: vi.fn(),
  fetchRuleAutoComplete: vi.fn(),
  exportPutInCouponList: vi.fn(),
}));

vi.mock('@/utils/envconfig', () => ({
  default: { local: 'https://download.example.com' },
}));

vi.mock('@/utils/permission', () => ({
  checkPermission: () => true,
}));

vi.mock('vue-router', () => ({
  useRoute: () => ({ query: { mallID: '1' } }),
  useRouter: () => ({ push: vi.fn(), back: vi.fn() }),
}));

const { handleExportResultMock } = vi.hoisted(() => ({
  handleExportResultMock: vi.fn().mockResolvedValue(undefined),
}));

vi.mock('remoteApp/JDUtils', () => ({
  handleExportResult: handleExportResultMock,
}));

import {
  exportPutInCouponList,
  fetchPutInCouponList,
  fetchRuleAutoComplete,
} from '@/apis/putInCoupon';

const mockItem = {
  id: 1,
  nodeID: 10,
  cardVoucherRuleID: 101,
  ruleNo: 'CV001',
  ruleName: '代金券A',
  type: 1,
  cardVoucherTypeName: '代金券',
  useSpanDsc: '30天',
  putInChannelID: 1,
  putInChannelName: '会员中心',
  thirdPartyID: 'T1',
  thirdPartyName: '一级A',
  storeCount: 100,
  storeOverCount: 80,
  userModifiedDesc: '2026-08-01 / admin',
  platformType: 1,
  platformTypeDesc: '猫酷券',
  couponAttribute: '商场',
  groupRuleNo: 'G001',
  shopRuleNo: '',
};

function createWrapper() {
  return mount(List, {
    global: {
      plugins: [ElementPlus],
    },
  });
}

describe('PutInCouponList', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    vi.mocked(fetchPutInCouponList).mockResolvedValue({ list: [], total: 0 });
    vi.mocked(fetchRuleAutoComplete).mockResolvedValue([]);
    vi.mocked(exportPutInCouponList).mockResolvedValue({ bizCode: 1, msg: null });
    handleExportResultMock.mockResolvedValue(undefined);
  });

  it('挂载后自动查询列表', async () => {
    createWrapper();
    await flushPromises();
    expect(fetchPutInCouponList).toHaveBeenCalledTimes(1);
  });

  it('渲染筛选标签与表格列', async () => {
    const wrapper = createWrapper();
    await flushPromises();
    const formLabels = wrapper.findAll('.el-form-item__label').map(el => el.text());
    expect(formLabels).toContain('商场券模板编号');
    expect(formLabels).toContain('券名称');
    expect(formLabels).toContain('券类型');
    expect(formLabels).toContain('投放渠道');
    expect(formLabels).toContain('一级渠道');
    expect(formLabels).not.toContain('一级渠道名称');
    const text = wrapper.text();
    expect(text).toContain('集团券模板编号');
    expect(text).toContain('可用库存');
    expect(text).toContain('最后修改');
    expect(text).toContain('导出当前结果');
  });

  it('列表有数据时展示关键字段', async () => {
    vi.mocked(fetchPutInCouponList).mockResolvedValue({ list: [mockItem], total: 1 });
    const wrapper = createWrapper();
    await flushPromises();
    expect(wrapper.text()).toContain('CV001');
    expect(wrapper.text()).toContain('代金券A');
    expect(wrapper.text()).toContain('猫酷券');
  });

  it('点击查询重置页码并请求', async () => {
    const wrapper = createWrapper();
    await flushPromises();
    vi.mocked(fetchPutInCouponList).mockClear();

    await wrapper
      .findAll('button')
      .find(btn => btn.text().includes('查询'))
      ?.trigger('click');
    await flushPromises();

    expect(fetchPutInCouponList).toHaveBeenCalledTimes(1);
    expect(vi.mocked(fetchPutInCouponList).mock.calls[0]![0].pageIndex).toBe(1);
  });

  it('点击导出调用 exportPutInCouponList 与 handleExportResult', async () => {
    const wrapper = createWrapper();
    await flushPromises();

    const exportBtn = wrapper.findAll('button').find(b => b.text().includes('导出当前结果'));
    await exportBtn!.trigger('click');
    await flushPromises();

    expect(exportPutInCouponList).toHaveBeenCalledTimes(1);
    expect(handleExportResultMock).toHaveBeenCalledTimes(1);
    const opts = handleExportResultMock.mock.calls[0]![1];
    expect(opts?.downloadUrl).toContain('mallID=1');
  });
});
