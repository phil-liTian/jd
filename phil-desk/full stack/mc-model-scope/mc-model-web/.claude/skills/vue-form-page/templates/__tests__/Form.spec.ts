import { flushPromises, mount } from '@vue/test-utils';
import ElementPlus from 'element-plus';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import Form from '../Form.vue';

// mock api
vi.mock('@a/activity', () => ({
  createActivity: vi.fn(),
  updateActivity: vi.fn(),
  getActivityDetail: vi.fn(),
}));

// mock vue-router
vi.mock('vue-router', () => ({
  useRoute: vi.fn(() => ({ query: {} })),
  useRouter: vi.fn(() => ({ back: vi.fn() })),
}));

import { createActivity, getActivityDetail } from '@a/activity';
import { useRoute, useRouter } from 'vue-router';

function createWrapper() {
  return mount(Form, {
    global: {
      plugins: [ElementPlus],
    },
  });
}

describe('Form.vue', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    (useRoute as any).mockReturnValue({ query: {} });
    (useRouter as any).mockReturnValue({ back: vi.fn() });
  });

  it('渲染基本信息区块标题', () => {
    const wrapper = createWrapper();
    const headings = wrapper.findAll('h3');
    expect(headings[0].text()).toBe('基本信息');
    expect(headings[1].text()).toBe('规则设置');
  });

  it('渲染活动名称输入框', () => {
    const wrapper = createWrapper();
    expect(wrapper.find('input[placeholder="请输入活动名称"]').exists()).toBe(true);
  });

  it('渲染多选项目下拉框', () => {
    const wrapper = createWrapper();
    // el-select multiple 渲染
    const selects = wrapper.findAll('.el-select');
    expect(selects.length).toBeGreaterThanOrEqual(1);
  });

  it('新增模式下提交按钮显示"提交"', () => {
    const wrapper = createWrapper();
    const submitBtn = wrapper.find('.el-button--primary');
    expect(submitBtn.text()).toContain('提交');
  });

  it('编辑模式下提交按钮显示"保存"', () => {
    (useRoute as any).mockReturnValue({ query: { id: '123' } });
    const wrapper = createWrapper();
    const submitBtn = wrapper.find('.el-button--primary');
    expect(submitBtn.text()).toContain('保存');
  });

  it('编辑模式下调用 getActivityDetail 回填数据', async () => {
    const mockDetail = {
      name: '测试活动',
      enableBeginTime: '2026-01-01 00:00:00',
      enableEndTime: '2026-12-31 23:59:59',
      projects: ['projectA'],
      sort: 5,
      calcRule: 2,
      weekdays: [1, 3, 5],
      isExtraChance: false,
      extraChanceExplain: '',
      ruleLevel: 'mall',
      isSetTimeList: false,
      timeList: [],
      ruleList: [],
    };
    (getActivityDetail as any).mockResolvedValue(mockDetail);
    (useRoute as any).mockReturnValue({ query: { id: '123' } });

    createWrapper();
    await flushPromises();

    expect(getActivityDetail).toHaveBeenCalledWith('123');
  });

  it('表单校验失败时不调用 createActivity', async () => {
    const wrapper = createWrapper();
    // 直接触发提交（表单为空，校验应失败）
    await wrapper.find('.el-button--primary').trigger('click');
    await flushPromises();
    expect(createActivity).not.toHaveBeenCalled();
  });
});
