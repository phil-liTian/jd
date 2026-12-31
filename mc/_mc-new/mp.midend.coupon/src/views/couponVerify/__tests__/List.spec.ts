import { flushPromises, mount } from '@vue/test-utils';
import ElementPlus from 'element-plus';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import List from '../List.vue';

vi.mock('@/apis/couponVerify', () => ({
  checkCouponCodeV2: vi.fn(),
  listCouponVerifies: vi.fn(),
  exportCouponVerifies: vi.fn(),
  writeOffCouponV2: vi.fn(),
}));

import {
  checkCouponCodeV2,
  exportCouponVerifies,
  listCouponVerifies,
  writeOffCouponV2,
} from '@/apis/couponVerify';

const mockListData = [
  {
    id: 1,
    ruleNo: 'T001',
    isThirdVCode: false,
    createNodeType: 3,
    createNodeID: 4,
    createNodeName: '上海旗舰店',
    thirdPartyName: '',
    type: 1,
    name: '代金券A',
    vcode: 'CODE001',
    state: 3,
    enableTime: '2026-01-01 00:00:00',
    overdueTime: '2026-12-31 23:59:59',
    availableTime: '',
    singleCosts: 0,
    subsidy: 0,
    mobile: '13800138000',
    userID: 1001,
    nickName: '张三',
    useInfo: '',
    verificationSource: 0,
    createTime: '',
    sendNodeType: 0,
    sendNodeID: 0,
    sendNodeName: '',
    sendSource: 0,
    thirdPartyChannelID1: '',
    thirdPartyChannelID2: '',
    thirdPartyChannelID3: '',
    thirdPartyChannelID4: '',
    isDonation: false,
    donationCount: 0,
    useState: 1,
    useNodeType: 3,
    useNodeID: 4,
    useNodeName: '上海旗舰店',
    operatorTime: '2026-07-01 10:00:00',
    operatorName: 'admin',
    useSource: 2,
    useChannelID1: '',
    useChannelID2: '',
    useChannelID3: '',
    useChannelID4: '',
    useChannels: [],
    sendChannels: [],
    sendOrgs: [],
    verifyOrgs: [],
  },
];

function createWrapper() {
  return mount(List, {
    global: {
      plugins: [ElementPlus],
      stubs: {
        'jd-project-selector': {
          template: '<div class="jd-project-selector-stub" />',
          props: [
            'modelValue',
            'selectorType',
            'selectMode',
            'showTrigger',
            'triggerWidth',
            'placeholder',
          ],
        },
      },
    },
  });
}

function getFormLabels(wrapper: ReturnType<typeof createWrapper>) {
  return wrapper.findAll('.search-bar .el-form-item__label').map(el => el.text());
}

describe('CouponVerifyList', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    vi.mocked(listCouponVerifies).mockResolvedValue({ list: [], total: 0 });
    vi.mocked(exportCouponVerifies).mockResolvedValue(null);
    vi.mocked(checkCouponCodeV2).mockResolvedValue({ valid: true, message: '校验通过' });
    vi.mocked(writeOffCouponV2).mockResolvedValue({
      RuleNo: 'QM001',
      Name: '测试券',
      TypeDesc: '代金券',
      Desc: '说明',
      CouponList: [],
    });
  });

  describe('初始化', () => {
    it('挂载后自动调用 listCouponVerifies', async () => {
      createWrapper();
      await flushPromises();
      expect(listCouponVerifies).toHaveBeenCalledTimes(1);
    });

    it('初始渲染包含"券码校验"区域', () => {
      const wrapper = createWrapper();
      expect(wrapper.text()).toContain('券码校验');
    });

    it('初始渲染包含筛选条件', () => {
      const wrapper = createWrapper();
      expect(wrapper.text()).toContain('筛选条件');
    });

    it('初始没有校验结果标签', () => {
      const wrapper = createWrapper();
      expect(wrapper.find('.check-res').exists()).toBe(false);
    });
  });

  describe('表格数据渲染', () => {
    it('列表有数据时渲染行数正确', async () => {
      vi.mocked(listCouponVerifies).mockResolvedValue({ list: mockListData, total: 1 });
      const wrapper = createWrapper();
      await flushPromises();
      expect(wrapper.findAll('tbody tr').length).toBeGreaterThanOrEqual(1);
    });

    it('列表数据中展示券码', async () => {
      vi.mocked(listCouponVerifies).mockResolvedValue({ list: mockListData, total: 1 });
      const wrapper = createWrapper();
      await flushPromises();
      expect(wrapper.text()).toContain('CODE001');
    });

    it('列表数据中展示用户昵称', async () => {
      vi.mocked(listCouponVerifies).mockResolvedValue({ list: mockListData, total: 1 });
      const wrapper = createWrapper();
      await flushPromises();
      expect(wrapper.text()).toContain('张三');
    });
  });

  describe('券码校验', () => {
    it('输入为空时点击校验按钮不调用 API', async () => {
      const wrapper = createWrapper();
      await flushPromises();
      const checkBtn = wrapper.findAll('button').find(b => b.text().includes('校验'));
      await checkBtn?.trigger('click');
      expect(checkCouponCodeV2).not.toHaveBeenCalled();
    });

    it('输入有效券码后调用 checkCouponCode', async () => {
      vi.mocked(checkCouponCodeV2).mockResolvedValue({ valid: true, message: '券码有效' });
      const wrapper = createWrapper();
      await flushPromises();
      await wrapper.find('.check-input input').setValue('123');
      await wrapper
        .findAll('button')
        .find(b => b.text().includes('校验'))
        ?.trigger('click');
      await flushPromises();
      expect(checkCouponCodeV2).toHaveBeenCalledWith('123');
    });

    it('校验成功后展示成功标签', async () => {
      vi.mocked(checkCouponCodeV2).mockResolvedValue({ valid: true, message: '券码有效' });
      const wrapper = createWrapper();
      await flushPromises();
      await wrapper.find('.check-input input').setValue('123');
      await wrapper
        .findAll('button')
        .find(b => b.text().includes('校验'))
        ?.trigger('click');
      await flushPromises();
      expect(wrapper.find('.check-res').text()).toContain('券码有效');
    });

    it('校验结果无效时展示对应提示', async () => {
      vi.mocked(checkCouponCodeV2).mockResolvedValue({ valid: false, message: '券码不存在' });
      const wrapper = createWrapper();
      await flushPromises();
      await wrapper.find('.check-input input').setValue('invalid');
      await wrapper
        .findAll('button')
        .find(b => b.text().includes('校验'))
        ?.trigger('click');
      await flushPromises();
      expect(wrapper.find('.check-res').text()).toContain('券码不存在');
    });

    it('按 Enter 键触发校验', async () => {
      vi.mocked(checkCouponCodeV2).mockResolvedValue({ valid: true, message: '有效' });
      const wrapper = createWrapper();
      await flushPromises();
      const input = wrapper.find('.check-input input');
      await input.setValue('123');
      await input.trigger('keyup.enter');
      await flushPromises();
      expect(checkCouponCodeV2).toHaveBeenCalledWith('123');
    });

    it('校验通过展示详情并可调用核销接口', async () => {
      vi.mocked(checkCouponCodeV2).mockResolvedValue({
        valid: true,
        message: '校验通过',
        detail: {
          ruleNo: 'QM001',
          isThirdVCode: false,
          codeSource: '内部券',
          createNodeName: '上海旗舰店',
          tprName: '',
          type: 1,
          typeName: '代金券',
          name: '测试券',
          state: 3,
          desc: '满100减20',
          enableTime: '2026-01-01',
          overdueTime: '2026-12-31',
          usePartTime: '全天',
          nickName: '张三',
          mobile: '13800138000',
          userID: 1001,
          useState: 3,
          availableCount: 2,
          nodeList: [{ nodeType: 3, nodeId: 4, parentId: 2, nodeName: '上海旗舰店' }],
          useSourceName: '后台',
          operatorAccount: 'admin',
          relatedVCodes: ['123'],
          VCode: '123',
        },
      });
      const wrapper = createWrapper();
      await flushPromises();
      await wrapper.find('.check-input input').setValue('123');
      await wrapper
        .findAll('button')
        .find(b => b.text().includes('校验'))
        ?.trigger('click');
      await flushPromises();
      expect(wrapper.text()).toContain('券信息');
      await wrapper
        .findAll('button')
        .find(b => b.text().trim() === '核销')
        ?.trigger('click');
      await flushPromises();
      expect(writeOffCouponV2).toHaveBeenCalledTimes(1);
    });
  });

  describe('高级筛选', () => {
    it('初始不显示高级筛选专属字段「三方名」', () => {
      const wrapper = createWrapper();
      expect(getFormLabels(wrapper)).not.toContain('三方名');
    });

    it('点击"展开高级筛选"后显示「三方名」', async () => {
      const wrapper = createWrapper();
      await wrapper
        .findAll('button')
        .find(b => b.text().includes('展开高级筛选'))
        ?.trigger('click');
      expect(getFormLabels(wrapper)).toContain('三方名');
    });

    it('点击"收起高级筛选"后隐藏「三方名」', async () => {
      const wrapper = createWrapper();
      await wrapper
        .findAll('button')
        .find(b => b.text().includes('展开高级筛选'))
        ?.trigger('click');
      expect(getFormLabels(wrapper)).toContain('三方名');
      await wrapper
        .findAll('button')
        .find(b => b.text().includes('收起高级筛选'))
        ?.trigger('click');
      expect(getFormLabels(wrapper)).not.toContain('三方名');
    });
  });

  describe('查询与重置', () => {
    it('点击"查询"重置到第 1 页并调用列表接口', async () => {
      const wrapper = createWrapper();
      await flushPromises();
      vi.mocked(listCouponVerifies).mockClear();
      await wrapper
        .findAll('button')
        .find(b => b.text().trim() === '查询')
        ?.trigger('click');
      await flushPromises();
      expect(listCouponVerifies).toHaveBeenCalledTimes(1);
      expect(vi.mocked(listCouponVerifies).mock.calls[0]![0].pageIndex).toBe(1);
    });

    it('点击"重置"清空条件并重新查询', async () => {
      const wrapper = createWrapper();
      await flushPromises();
      await wrapper.find('input[placeholder="请输入券模板编号"]').setValue('T001');
      vi.mocked(listCouponVerifies).mockClear();
      await wrapper
        .findAll('button')
        .find(b => b.text().trim() === '重置')
        ?.trigger('click');
      await flushPromises();
      expect(listCouponVerifies).toHaveBeenCalledTimes(1);
      expect(vi.mocked(listCouponVerifies).mock.calls[0]![0].ruleNo).toBeUndefined();
    });
  });

  describe('导出', () => {
    it('点击导出调用 exportCouponVerifies', async () => {
      const wrapper = createWrapper();
      await flushPromises();
      await wrapper
        .findAll('button')
        .find(b => b.text().includes('导出当前结果'))
        ?.trigger('click');
      await flushPromises();
      expect(exportCouponVerifies).toHaveBeenCalledTimes(1);
    });
  });
});
