import { flushPromises, mount } from '@vue/test-utils';
import ElementPlus from 'element-plus';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import List from '../List.vue';

// mock api
vi.mock('@a/coupon-verify', () => ({
  checkCouponCode: vi.fn(),
  fetchVerifyList: vi.fn(),
}));

import { checkCouponCode, fetchVerifyList } from '@a/coupon-verify';

const mockListData = [
  {
    id: '1',
    templateNo: 'T001',
    codeSource: 'internal' as const,
    templateCreator: '系统',
    thirdPartyName: '',
    couponType: 'cash' as const,
    couponName: '代金券A',
    couponCode: 'CODE001',
    couponStatus: 'normal' as const,
    validStart: '2026-01-01',
    validEnd: '2026-12-31',
    userNickname: '张三',
    mobile: '13800138000',
    uid: 'U001',
    useStatus: 'used' as const,
    verifierType: '商户',
    verifierSubject: '商户A',
    verifyBusiness: '优惠核销',
    verifyTime: '2026-07-01 10:00:00',
    verifyAccount: 'admin',
  },
];

function createWrapper() {
  return mount(List, {
    global: {
      plugins: [ElementPlus],
    },
  });
}

/** 查找高级筛选区域内的表单 label（排除表格列头） */
function getAdvancedFormLabels(wrapper: ReturnType<typeof createWrapper>) {
  return wrapper.findAll('.search-bar .el-form-item__label').map(el => el.text());
}

describe('CouponVerifyList', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    vi.mocked(fetchVerifyList).mockResolvedValue({ list: [], total: 0 });
  });

  describe('初始化', () => {
    it('挂载后自动调用 fetchVerifyList', async () => {
      createWrapper();
      await flushPromises();

      expect(fetchVerifyList).toHaveBeenCalledTimes(1);
    });

    it('初始渲染包含"券码校验"区域', () => {
      const wrapper = createWrapper();
      expect(wrapper.text()).toContain('券码校验');
    });

    it('初始渲染包含"核销记录"区域', () => {
      const wrapper = createWrapper();
      expect(wrapper.text()).toContain('核销记录');
    });

    it('初始没有校验结果标签', () => {
      const wrapper = createWrapper();
      expect(wrapper.find('.check-res').exists()).toBe(false);
    });
  });

  describe('表格数据渲染', () => {
    it('列表有数据时渲染行数正确', async () => {
      vi.mocked(fetchVerifyList).mockResolvedValue({ list: mockListData, total: 1 });
      const wrapper = createWrapper();
      await flushPromises();

      const rows = wrapper.findAll('tbody tr');
      expect(rows.length).toBeGreaterThanOrEqual(1);
    });

    it('列表数据中展示券码', async () => {
      vi.mocked(fetchVerifyList).mockResolvedValue({ list: mockListData, total: 1 });
      const wrapper = createWrapper();
      await flushPromises();

      expect(wrapper.text()).toContain('CODE001');
    });

    it('列表数据中展示用户昵称', async () => {
      vi.mocked(fetchVerifyList).mockResolvedValue({ list: mockListData, total: 1 });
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

      expect(checkCouponCode).not.toHaveBeenCalled();
    });

    it('输入有效券码后调用 checkCouponCode', async () => {
      vi.mocked(checkCouponCode).mockResolvedValue({ valid: true, message: '券码有效' });

      const wrapper = createWrapper();
      await flushPromises();

      const input = wrapper.find('.check-input input');
      await input.setValue('123');

      const checkBtn = wrapper.findAll('button').find(b => b.text().includes('校验'));
      await checkBtn?.trigger('click');
      await flushPromises();

      expect(checkCouponCode).toHaveBeenCalledWith('123');
    });

    it('校验成功后展示成功标签', async () => {
      vi.mocked(checkCouponCode).mockResolvedValue({ valid: true, message: '券码有效' });

      const wrapper = createWrapper();
      await flushPromises();

      const input = wrapper.find('.check-input input');
      await input.setValue('123');

      const checkBtn = wrapper.findAll('button').find(b => b.text().includes('校验'));
      await checkBtn?.trigger('click');
      await flushPromises();

      expect(wrapper.find('.check-res').exists()).toBe(true);
      expect(wrapper.find('.check-res').text()).toContain('券码有效');
    });

    it('校验结果无效时展示对应提示', async () => {
      vi.mocked(checkCouponCode).mockResolvedValue({ valid: false, message: '券码不存在' });

      const wrapper = createWrapper();
      await flushPromises();

      const input = wrapper.find('.check-input input');
      await input.setValue('invalid');

      const checkBtn = wrapper.findAll('button').find(b => b.text().includes('校验'));
      await checkBtn?.trigger('click');
      await flushPromises();

      const tag = wrapper.find('.check-res');
      expect(tag.exists()).toBe(true);
      expect(tag.text()).toContain('券码不存在');
    });

    it('按 Enter 键触发校验', async () => {
      vi.mocked(checkCouponCode).mockResolvedValue({ valid: true, message: '有效' });

      const wrapper = createWrapper();
      await flushPromises();

      const input = wrapper.find('.check-input input');
      await input.setValue('123');
      await input.trigger('keyup.enter');
      await flushPromises();

      expect(checkCouponCode).toHaveBeenCalledWith('123');
    });
  });

  describe('高级筛选', () => {
    it('初始不显示高级筛选专属表单字段', () => {
      const wrapper = createWrapper();
      // 高级筛选字段（手机号）在折叠时不在 search-bar 中
      expect(getAdvancedFormLabels(wrapper)).not.toContain('手机号');
    });

    it('点击"高级筛选"按钮后展开高级字段', async () => {
      const wrapper = createWrapper();

      const toggleBtn = wrapper.findAll('button').find(b => b.text().includes('高级筛选'));
      await toggleBtn?.trigger('click');

      expect(getAdvancedFormLabels(wrapper)).toContain('手机号');
    });

    it('点击"收起"按钮后折叠高级字段', async () => {
      const wrapper = createWrapper();

      // 展开
      const toggleBtn = wrapper.findAll('button').find(b => b.text().includes('高级筛选'));
      await toggleBtn?.trigger('click');
      expect(getAdvancedFormLabels(wrapper)).toContain('手机号');

      // 收起
      const collapseBtn = wrapper.findAll('button').find(b => b.text().includes('收起'));
      await collapseBtn?.trigger('click');
      expect(getAdvancedFormLabels(wrapper)).not.toContain('手机号');
    });
  });

  describe('查询与重置', () => {
    it('点击"查询"按钮再次调用 fetchVerifyList 并重置到第 1 页', async () => {
      const wrapper = createWrapper();
      await flushPromises();

      vi.mocked(fetchVerifyList).mockClear();

      const searchBtn = wrapper.findAll('button').find(b => b.text().trim() === '查询');
      await searchBtn?.trigger('click');
      await flushPromises();

      expect(fetchVerifyList).toHaveBeenCalledTimes(1);
      const callArg = vi.mocked(fetchVerifyList).mock.calls[0][0];
      expect(callArg.page).toBe(1);
    });

    it('点击"重置"按钮清空查询条件并重新查询', async () => {
      const wrapper = createWrapper();
      await flushPromises();

      const templateNoInput = wrapper.find('input[placeholder="请输入券模板编号"]');
      await templateNoInput.setValue('T001');

      vi.mocked(fetchVerifyList).mockClear();

      const resetBtn = wrapper.findAll('button').find(b => b.text().trim() === '重置');
      await resetBtn?.trigger('click');
      await flushPromises();

      expect(fetchVerifyList).toHaveBeenCalledTimes(1);
      const callArg = vi.mocked(fetchVerifyList).mock.calls[0][0];
      expect(callArg.templateNo).toBe('');
    });
  });

  describe('导出', () => {
    it('点击"导出当前结果"按钮可找到对应按钮', async () => {
      const wrapper = createWrapper();
      await flushPromises();

      const exportBtn = wrapper.findAll('button').find(b => b.text().includes('导出当前结果'));
      expect(exportBtn).toBeTruthy();
      await exportBtn?.trigger('click');
    });
  });
});
