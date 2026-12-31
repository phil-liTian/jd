import { flushPromises, mount } from '@vue/test-utils';
import ElementPlus from 'element-plus';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import List from '../List.vue';

vi.mock('@/apis/couponRevoke', () => ({
  checkCouponRevokeV2: vi.fn(),
  resetCouponRevokeV2: vi.fn(),
}));

import { checkCouponRevokeV2, resetCouponRevokeV2 } from '@/apis/couponRevoke';

function createWrapper() {
  return mount(List, {
    global: {
      plugins: [ElementPlus],
    },
  });
}

describe('CouponRevokeList', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    vi.mocked(checkCouponRevokeV2).mockResolvedValue({
      valid: true,
      message: '校验通过',
      detail: {
        Name: '测试券',
        VCode: '123',
        UserID: 1001,
        CviiD: 9,
        NodeID: 4,
        UseNodeType: 3,
        UseNodeTypeName: '项目',
        UseNodeName: '上海旗舰店',
        UseSourceName: '优惠核销',
        OperatorTimeDesc: '2026-04-09 10:47:20',
        NickName: '张三',
        Mobile: '13800138000',
      },
    });
    vi.mocked(resetCouponRevokeV2).mockResolvedValue({});
  });

  it('初始渲染标题与搜索区', () => {
    const wrapper = createWrapper();
    expect(wrapper.text()).toContain('券撤销核销');
    expect(wrapper.text()).toContain('券码');
    expect(wrapper.text()).toContain('搜索');
  });

  it('券码为空时不调用校验接口', async () => {
    const wrapper = createWrapper();
    await wrapper
      .findAll('button')
      .find(button => button.text().includes('搜索'))
      ?.trigger('click');
    expect(checkCouponRevokeV2).not.toHaveBeenCalled();
  });

  it('搜索成功展示券信息与核销信息', async () => {
    const wrapper = createWrapper();
    await wrapper.find('input[placeholder="请输入券码"]').setValue('123');
    await wrapper
      .findAll('button')
      .find(button => button.text().includes('搜索'))
      ?.trigger('click');
    await flushPromises();

    expect(checkCouponRevokeV2).toHaveBeenCalledWith('123');
    expect(wrapper.text()).toContain('测试券');
    expect(wrapper.text()).toContain('上海旗舰店');
    expect(wrapper.text()).toContain('优惠核销');
    expect(wrapper.text()).toContain('退券');
  });

  it('未选择原因时不可退券，选择后可提交', async () => {
    const wrapper = createWrapper();
    await wrapper.find('input[placeholder="请输入券码"]').setValue('123');
    await wrapper
      .findAll('button')
      .find(button => button.text().includes('搜索'))
      ?.trigger('click');
    await flushPromises();

    const submitBtn = wrapper.findAll('button').find(button => button.text().trim() === '退券');
    expect(submitBtn?.attributes('disabled')).toBeDefined();

    const checkboxes = wrapper.findAll('.el-checkbox');
    await checkboxes[0]?.find('input').setValue(true);
    await flushPromises();

    await wrapper
      .findAll('button')
      .find(button => button.text().trim() === '退券')
      ?.trigger('click');
    await flushPromises();

    expect(resetCouponRevokeV2).toHaveBeenCalledWith({
      VCode: '123',
      UserID: 1001,
      CancelTypeList: [2],
      CancelDesc: undefined,
    });
  });

  it('搜索失败展示未找到提示', async () => {
    vi.mocked(checkCouponRevokeV2).mockResolvedValue({
      valid: false,
      message: '未找到对应券码，请确认后重试。',
    });
    const wrapper = createWrapper();
    await wrapper.find('input[placeholder="请输入券码"]').setValue('999');
    await wrapper
      .findAll('button')
      .find(button => button.text().includes('搜索'))
      ?.trigger('click');
    await flushPromises();

    expect(wrapper.text()).toContain('未找到对应券码，请确认后重试。');
    expect(wrapper.text()).not.toContain('退券');
  });
});
