import { flushPromises, mount } from '@vue/test-utils';
import ElementPlus from 'element-plus';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import List from '../List.vue';

// mock api
vi.mock('@a/thirdCoupon', () => ({
  fetchThirdPartyCouponList: vi.fn(),
  exportThirdPartyCoupon: vi.fn(),
}));

// mock envconfig（避免读取 window/import.meta.env）
vi.mock('@/utils/envconfig', () => ({
  default: { local: 'https://download.example.com' },
}));

vi.mock('vue-router', () => ({
  useRoute: () => ({ query: { mallID: '1' } }),
  useRouter: () => ({ push: vi.fn(), back: vi.fn() }),
}));

// crm.base coupon 业务枚举 / 统一导出方法已通过 vitest.config.ts 别名指向真实源码
// （JDEnums→crm.base/src/enums，JDUtils→crm.base/src/utils/export.ts，仅依赖 element-plus，
// 避开 common.ts→vue-clipboard3 的 CJS/ESM 冲突），取值与运行时模块联邦一致。
import * as jdUtils from 'remoteApp/JDUtils';
const handleExportResultMock = vi.spyOn(jdUtils, 'handleExportResult').mockResolvedValue(undefined);

import { fetchThirdPartyCouponList, exportThirdPartyCoupon } from '@a/thirdCoupon';
import type { ThirdPartyCouponItem } from '../types';

const mockListData: ThirdPartyCouponItem[] = [
  {
    id: '1',
    templateNo: 'TPL000001',
    couponType: 1,
    couponName: '满100减20券',
    couponCode: 'CODE001',
    useStatus: 1 as const,
    status: 3,
    thirdPartyName: '三方A',
    thirdRuleNo: 'TP001',
    thirdBusinessParam: '{"key":"value"}',
  },
];

function createWrapper() {
  return mount(List, {
    global: {
      plugins: [ElementPlus],
    },
  });
}

/** 查找搜索区域内表单的 label(表格列头是 th,不在此选择器内) */
function getSearchFormLabels(wrapper: ReturnType<typeof createWrapper>) {
  return wrapper.findAll('.el-form-item__label').map(el => el.text());
}

describe('ThirdPartyCouponList', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    vi.mocked(fetchThirdPartyCouponList).mockResolvedValue({ list: [], total: 0 });
    vi.mocked(exportThirdPartyCoupon).mockResolvedValue({ bizCode: 1, msg: null });
    handleExportResultMock.mockResolvedValue(undefined);
  });

  describe('初始化', () => {
    it('挂载后自动调用 fetchThirdPartyCouponList', async () => {
      createWrapper();
      await flushPromises();

      expect(fetchThirdPartyCouponList).toHaveBeenCalledTimes(1);
    });

    it('初始渲染包含页面标题', () => {
      const wrapper = createWrapper();
      expect(wrapper.text()).toContain('第三方券列表');
    });

    it('渲染搜索条件 label 依次为 券模板编号/券名称/券码/三方券模板编号/券类型/使用状态/状态/三方名称', () => {
      const wrapper = createWrapper();
      const labels = getSearchFormLabels(wrapper);
      expect(labels).toContain('券模板编号');
      expect(labels).toContain('券名称');
      expect(labels).toContain('券码');
      expect(labels).toContain('三方券模板编号');
      expect(labels).toContain('券类型');
      expect(labels).toContain('使用状态');
      expect(labels).toContain('状态');
      expect(labels).toContain('三方名称');
    });

    it('渲染表格列头: 券类型 / 券模板编号 / 券名称 / 券码(验证码) / 使用状态 / 状态 / 三方名 / 三方券模板编号 / 三方券业务参数', async () => {
      vi.mocked(fetchThirdPartyCouponList).mockResolvedValue({ list: mockListData, total: 1 });
      const wrapper = createWrapper();
      await flushPromises();

      const headerText = wrapper.findAll('th').map(el => el.text());
      expect(headerText.some(t => t.includes('券类型'))).toBe(true);
      expect(headerText.some(t => t.includes('券模板编号'))).toBe(true);
      expect(headerText.some(t => t.includes('券名称'))).toBe(true);
      expect(headerText.some(t => t.includes('券码（验证码）'))).toBe(true);
      expect(headerText.some(t => t.includes('使用状态'))).toBe(true);
      expect(headerText.some(t => t.includes('状态'))).toBe(true);
      expect(headerText.some(t => t.includes('三方名'))).toBe(true);
      expect(headerText.some(t => t.includes('三方券模板编号'))).toBe(true);
      expect(headerText.some(t => t.includes('三方券业务参数'))).toBe(true);
      expect(headerText.some(t => t.includes('导入日期'))).toBe(false);
    });
  });

  describe('表格数据渲染', () => {
    it('列表有数据时渲染行数正确', async () => {
      vi.mocked(fetchThirdPartyCouponList).mockResolvedValue({ list: mockListData, total: 1 });
      const wrapper = createWrapper();
      await flushPromises();

      const rows = wrapper.findAll('tbody tr');
      expect(rows.length).toBeGreaterThanOrEqual(1);
    });

    it('列表数据中展示券码', async () => {
      vi.mocked(fetchThirdPartyCouponList).mockResolvedValue({ list: mockListData, total: 1 });
      const wrapper = createWrapper();
      await flushPromises();

      expect(wrapper.text()).toContain('CODE001');
    });

    it('列表数据中展示券模板编号', async () => {
      vi.mocked(fetchThirdPartyCouponList).mockResolvedValue({ list: mockListData, total: 1 });
      const wrapper = createWrapper();
      await flushPromises();

      expect(wrapper.text()).toContain('TPL000001');
    });

    it('使用状态渲染为标签文案（已使用）', async () => {
      vi.mocked(fetchThirdPartyCouponList).mockResolvedValue({ list: mockListData, total: 1 });
      const wrapper = createWrapper();
      await flushPromises();

      expect(wrapper.text()).toContain('已使用');
    });

    it('状态渲染为标签文案（正常）', async () => {
      vi.mocked(fetchThirdPartyCouponList).mockResolvedValue({ list: mockListData, total: 1 });
      const wrapper = createWrapper();
      await flushPromises();

      expect(wrapper.text()).toContain('正常');
    });

    it('券种类映射为券类型文案（代金券）', async () => {
      vi.mocked(fetchThirdPartyCouponList).mockResolvedValue({ list: mockListData, total: 1 });
      const wrapper = createWrapper();
      await flushPromises();

      expect(wrapper.text()).toContain('代金券');
    });

    it('列表数据中展示三方名 / 三方券模板编号 / 三方券业务参数', async () => {
      vi.mocked(fetchThirdPartyCouponList).mockResolvedValue({ list: mockListData, total: 1 });
      const wrapper = createWrapper();
      await flushPromises();

      expect(wrapper.text()).toContain('三方A');
      expect(wrapper.text()).toContain('TP001');
      expect(wrapper.text()).toContain('{"key":"value"}');
    });
  });

  describe('查询与重置', () => {
    it('点击查询按钮再次调用接口并重置到第 1 页', async () => {
      const wrapper = createWrapper();
      await flushPromises();

      vi.mocked(fetchThirdPartyCouponList).mockClear();

      const searchBtn = wrapper.findAll('button').find(b => b.text().includes('查询'));
      await searchBtn?.trigger('click');
      await flushPromises();

      expect(fetchThirdPartyCouponList).toHaveBeenCalledTimes(1);
      const callArg = vi.mocked(fetchThirdPartyCouponList).mock.calls[0]![0];
      expect(callArg.page).toBe(1);
    });

    it('点击重置按钮清空查询条件并重新查询', async () => {
      const wrapper = createWrapper();
      await flushPromises();

      const templateNoInput = wrapper.find('input[placeholder="请输入券模板编号"]');
      await templateNoInput.setValue('TPL000001');

      vi.mocked(fetchThirdPartyCouponList).mockClear();

      const resetBtn = wrapper.findAll('button').find(b => b.text().includes('重置'));
      await resetBtn?.trigger('click');
      await flushPromises();

      expect(fetchThirdPartyCouponList).toHaveBeenCalledTimes(1);
      const callArg = vi.mocked(fetchThirdPartyCouponList).mock.calls[0]![0];
      expect(callArg.templateNo).toBe('');
    });
  });

  describe('导出', () => {
    it('渲染「导出数据」按钮', () => {
      const wrapper = createWrapper();
      const btn = wrapper.findAll('button').find(b => b.text().includes('导出数据'));
      expect(btn?.exists()).toBe(true);
    });

    it('点击导出数据调用导出接口与统一导出方法', async () => {
      vi.mocked(exportThirdPartyCoupon).mockResolvedValue({ bizCode: 1, msg: null });
      const wrapper = createWrapper();
      await flushPromises();

      const btn = wrapper.findAll('button').find(b => b.text().includes('导出数据'));
      await btn?.trigger('click');
      await flushPromises();

      expect(exportThirdPartyCoupon).toHaveBeenCalledTimes(1);
      expect(handleExportResultMock).toHaveBeenCalledTimes(1);
      // 传入统一导出方法的下载中心地址携带 mallID
      const opts = handleExportResultMock.mock.calls[0]![1];
      expect(opts?.downloadUrl).toContain('mallID=1');
    });
  });

  describe('分页', () => {
    it('渲染分页器', () => {
      const wrapper = createWrapper();
      const pagination = wrapper.find('.el-pagination');
      expect(pagination.exists()).toBe(true);
    });
  });
});
