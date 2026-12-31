import { flushPromises, mount } from '@vue/test-utils';
import ElementPlus from 'element-plus';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import List from '../List.vue';

vi.mock('@a/couponDonation', () => ({
  listCouponDonations: vi.fn(),
  exportCouponDonations: vi.fn(),
}));

vi.mock('@/utils/envconfig', () => ({
  default: { local: 'https://download.example.com' },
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

import { listCouponDonations, exportCouponDonations } from '@a/couponDonation';
import type { CouponDonationListItem } from '../types';

const mockListData: CouponDonationListItem[] = [
  {
    id: 1,
    cvrId: 100,
    cvrNo: 'QM202604020004',
    cviId: 200,
    cviName: '已激活无草稿模板',
    vCode: 'KQ10080202604090001',
    type: 1,
    typeDesc: '代金券',
    useState: 3,
    useStateDesc: '未使用',
    donationNo: 'DN1',
    bestowUserID: 188000001,
    bestowMobile: '13900000001',
    acceptUserID: 288000001,
    acceptMobile: '13900010001',
    acceptTime: '2026-04-09 09:24:38',
    donationState: 2,
    donationStateDesc: '已领取',
    platformType: 1,
    platformTypeDesc: '猫酷券',
    createTime: '2026-04-09 09:20:11',
    issueTime: '2026-04-09 08:55:40',
    sendNodeType: 3,
    sendNodeTypeDesc: '项目',
    sendNodeName: '上海静安项目',
    sendChannel: 1,
    sendBusinessDesc: '活动',
    thirdPartyChannelID1: 'ISS-1001',
    thirdPartyChannelID2: 'ISS-1001-01',
    thirdPartyChannelID3: 'ISS-1001-01-01',
    thirdPartyChannelID4: 'ISS-1001-01-01-01',
  },
];

function createWrapper() {
  return mount(List, {
    global: {
      plugins: [ElementPlus],
    },
  });
}

function getSearchFormLabels(wrapper: ReturnType<typeof createWrapper>) {
  return wrapper.findAll('.el-form-item__label').map(el => el.text());
}

describe('CouponDonationList', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    vi.mocked(listCouponDonations).mockResolvedValue({ list: [], total: 0 });
    vi.mocked(exportCouponDonations).mockResolvedValue({ bizCode: 1, msg: null });
    handleExportResultMock.mockResolvedValue(undefined);
  });

  it('挂载后自动调用 listCouponDonations', async () => {
    createWrapper();
    await flushPromises();
    expect(listCouponDonations).toHaveBeenCalledTimes(1);
  });

  it('初始渲染包含页面标题', () => {
    const wrapper = createWrapper();
    expect(wrapper.text()).toContain('券转赠记录');
  });

  it('渲染常驻筛选 label', () => {
    const wrapper = createWrapper();
    const labels = getSearchFormLabels(wrapper);
    expect(labels).toContain('券模板编号');
    expect(labels).toContain('券名称');
    expect(labels).toContain('券码');
    expect(labels).toContain('赠与人手机号');
    expect(labels).toContain('受赠人手机号');
    expect(labels).toContain('转赠状态');
  });

  it('渲染分组表头与转赠状态', async () => {
    vi.mocked(listCouponDonations).mockResolvedValue({ list: mockListData, total: 1 });
    const wrapper = createWrapper();
    await flushPromises();

    const headerText = wrapper.findAll('th').map(el => el.text());
    expect(headerText.some(t => t.includes('券基础信息'))).toBe(true);
    expect(headerText.some(t => t.includes('发券信息'))).toBe(true);
    expect(headerText.some(t => t.includes('转赠信息'))).toBe(true);
    expect(wrapper.text()).toContain('已领取');
    expect(wrapper.text()).toContain('QM202604020004');
  });

  it('点击查询重置 pageIndex 为 1', async () => {
    const wrapper = createWrapper();
    await flushPromises();

    const vm = wrapper.vm as unknown as { query: { pageIndex: number } };
    vm.query.pageIndex = 3;

    const buttons = wrapper.findAll('button').filter(b => b.text() === '查询');
    await buttons[0]!.trigger('click');
    await flushPromises();

    expect(listCouponDonations).toHaveBeenLastCalledWith(expect.objectContaining({ pageIndex: 1 }));
  });

  it('点击导出调用 exportCouponDonations 与 handleExportResult', async () => {
    const wrapper = createWrapper();
    await flushPromises();

    const exportBtn = wrapper.findAll('button').find(b => b.text().includes('导出当前结果'));
    await exportBtn!.trigger('click');
    await flushPromises();

    expect(exportCouponDonations).toHaveBeenCalledTimes(1);
    expect(handleExportResultMock).toHaveBeenCalledTimes(1);
  });
});
