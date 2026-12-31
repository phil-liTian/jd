import { describe, it, expect, vi, beforeEach } from 'vitest';
import { mount, flushPromises } from '@vue/test-utils';
import { createPinia, setActivePinia } from 'pinia';
import HealthPage from '../index.vue';
import healthReq from '@a/health/index';

vi.mock('@a/health/index', () => ({
  default: {
    name: 'healthReq',
    requestGetTest: vi.fn(),
  },
}));

const requestGetTest = vi.mocked(healthReq.requestGetTest);

const stubs = {
  'el-input': {
    props: ['modelValue'],
    emits: ['update:modelValue'],
    inheritAttrs: false,
    template:
      '<input :value="modelValue" @input="$emit(\'update:modelValue\', $event.target.value)" :data-testid="$attrs[\'data-testid\']" />',
  },
  'el-button': {
    // el-button 在 Element Plus 中通过原生 click 触发 `click` 事件。
    // Vue 3 的 fallthrough 会把父级 `@click` 直接绑到根 button 上，
    // 所以这里不要再用 `$emit('click')`，否则会触发两次。
    props: ['loading'],
    template: '<button :disabled="loading"><slot /></button>',
  },
};

describe('health/index.vue', () => {
  beforeEach(() => {
    setActivePinia(createPinia());
    vi.clearAllMocks();
  });

  function mountPage() {
    return mount(HealthPage, {
      global: {
        stubs,
      },
    });
  }

  it('点击搜索按钮后渲染接口返回的 name', async () => {
    requestGetTest.mockResolvedValueOnce({ m: 1, e: '', d: { name: 'phil' } });
    const wrapper = mountPage();

    await wrapper.find('[data-testid="search-btn"]').trigger('click');
    await flushPromises();

    expect(requestGetTest).toHaveBeenCalledTimes(1);
    expect(wrapper.find('[data-testid="result"]').text()).toBe('搜索结果：phil');
  });

  it('接口失败时展示错误文案', async () => {
    requestGetTest.mockRejectedValueOnce(new Error('network'));
    const wrapper = mountPage();

    await wrapper.find('[data-testid="search-btn"]').trigger('click');
    await flushPromises();

    expect(wrapper.find('[data-testid="error-msg"]').text()).toBe('搜索失败');
    expect(wrapper.find('[data-testid="result"]').exists()).toBe(false);
  });

  it('接口返回空 name 时展示兜底文案', async () => {
    requestGetTest.mockResolvedValueOnce({ m: 1, e: '', d: { name: '' } });
    const wrapper = mountPage();

    await wrapper.find('[data-testid="search-btn"]').trigger('click');
    await flushPromises();

    expect(wrapper.find('[data-testid="result"]').text()).toBe('搜索结果：无结果');
  });
});
