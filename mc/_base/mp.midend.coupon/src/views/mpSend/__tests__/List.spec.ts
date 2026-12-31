import { flushPromises, mount } from '@vue/test-utils';
import ElementPlus from 'element-plus';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { defineComponent, h } from 'vue';
import List from '../List.vue';

vi.mock('remoteApp/JDProjectSelector', () => ({
  default: defineComponent({
    name: 'JdProjectSelector',
    props: [
      'modelValue',
      'visible',
      'valueField',
      'selectorType',
      'selectMode',
      'showTrigger',
      'triggerWidth',
      'placeholder',
    ],
    emits: ['update:modelValue', 'update:visible', 'confirm', 'cancel'],
    setup(_, { expose }) {
      expose({ confirmedItems: [] });
      return () => h('div', { class: 'jd-project-selector-stub' });
    },
  }),
}));

vi.mock('@/utils/permission', () => ({
  checkPermission: () => true,
}));

vi.mock('@/apis/index', () => ({
  defHttp: {
    post: vi.fn(),
  },
}));

vi.mock('@/apis/mpSend', () => ({
  getMpSendRule: vi.fn(),
  importMpSendRecipients: vi.fn(),
  joinMpSendQueue: vi.fn(),
  listMpSendDetails: vi.fn(),
  listMpSends: vi.fn(),
  removeAllMpSendRecipients: vi.fn(),
  removeMpSendRecipient: vi.fn(),
  saveMpSend: vi.fn(),
}));

import { getMpSendRule, listMpSendDetails, listMpSends, saveMpSend } from '@/apis/mpSend';
import { MP_SEND_STATE } from '../constants';

const push = vi.fn();

vi.mock('vue-router', () => ({
  useRouter: () => ({ push, back: vi.fn() }),
  useRoute: () => ({ query: {} }),
}));

function createTask(putInState: number) {
  return {
    id: 1,
    title: '编辑任务',
    sendNodeName: '上海项目',
    sendNodeType: 3,
    sendNodeId: 2,
    putInState,
    targetCount: 1,
    couponCount: 1,
    putInTimeBegin: '',
    putInTimeEnd: '',
    successCount: 0,
    failCount: 0,
    exceptionCount: 0,
    remark: '备注',
    createName: '',
    createTime: '',
    updateTime: '',
    updateName: '',
  };
}

function createWrapper() {
  return mount(List, {
    global: {
      plugins: [ElementPlus],
      stubs: {
        // 保留弹窗内容在组件树内，便于断言
        teleport: true,
        CouponSelect: {
          name: 'CouponSelect',
          template: '<div class="coupon-select-stub" />',
          props: ['visible', 'selectedIds'],
          emits: ['update:visible', 'confirm'],
        },
      },
    },
  });
}

describe('MpSendList', () => {
  beforeEach(() => {
    push.mockReset();
    vi.mocked(listMpSends).mockResolvedValue({ list: [], total: 0 });
    vi.mocked(saveMpSend).mockResolvedValue('');
    vi.mocked(getMpSendRule).mockResolvedValue({
      title: '编辑任务',
      desc: '备注',
      isUpdate: true,
      coupons: [
        {
          PICMID: 11,
          CVRID: 101,
          CVRName: '测试券',
          CVRRuleNo: 'CVR001',
          StoreCount: 100,
          EPMaxGet: 3,
          typeName: '代金券',
          storeOverCount: 50,
          putInStoreCount: 10,
          orgVerifyList: [{ nodeType: 3, nodeId: 2, parentId: 1, nodeName: '上海项目' }],
        },
      ],
    });
    vi.mocked(listMpSendDetails).mockResolvedValue({
      list: [
        {
          id: '1',
          mpPutInCouponRuleID: 1,
          userID: 1001,
          phoneNumber: '13800000000',
          cardNumber: 'MC001',
          nickName: '',
          isEnable: true,
          isSend: false,
          isSuccess: false,
          desc: '',
          cardVoucherInfoID: 0,
          cardVoucherRuleID: 0,
          rank: 0,
        },
      ],
      total: 1,
    });
  });

  it('新增弹窗按 UE 展示基础信息与投放对象卡片', async () => {
    const wrapper = createWrapper();
    await flushPromises();
    await wrapper
      .findAll('button')
      .find(button => button.text().includes('新增后台发券'))
      ?.trigger('click');

    expect(wrapper.find('.editor-notice').text()).toContain('温馨提示');
    expect(wrapper.find('.basic-info-section').text()).toContain('基础信息');
    expect(wrapper.find('.basic-info-section').text()).toContain('发券方类型');
    expect(wrapper.find('.recipient-section').text()).toContain('投放对象');
    expect(wrapper.find('.recipient-section').text()).toContain('添加一行');
    expect(wrapper.find('.recipient-section').text()).toContain('下载模板');
    expect(wrapper.find('.recipient-section').text()).toContain('批量上传');
    expect(wrapper.find('.recipient-section').text()).toContain('清空列表');
    expect(wrapper.find('.recipient-section .el-table__empty-block').exists()).toBe(true);
    expect(wrapper.find('.recipient-section .el-upload').classes()).not.toContain('is-disabled');
  });

  it('根据选中的发券方节点展示节点类型', async () => {
    const wrapper = createWrapper();
    await flushPromises();

    const createBtn = wrapper
      .findAll('button')
      .find(button => button.text().includes('新增后台发券'));
    expect(createBtn).toBeTruthy();
    await createBtn!.trigger('click');
    await flushPromises();

    expect(wrapper.find('.sender-type-field').text()).toBe('-');

    await wrapper
      .findComponent({ name: 'JdProjectSelector' })
      .vm.$emit('confirm', [{ id: 2, name: '上海项目', type: 3 }]);
    await flushPromises();

    expect(wrapper.find('.sender-type-field').text()).toBe('项目');

    await wrapper
      .findComponent({ name: 'JdProjectSelector' })
      .vm.$emit('confirm', [{ id: 3, name: '华东项目组', nodeType: 2 }]);
    await flushPromises();

    expect(wrapper.find('.sender-type-field').text()).toBe('项目组');
  });

  it('新增时点击添加一行后禁用批量上传，全部删除后恢复', async () => {
    const wrapper = createWrapper();
    await flushPromises();
    await wrapper
      .findAll('button')
      .find(button => button.text().includes('新增后台发券'))
      ?.trigger('click');

    expect(wrapper.find('.recipient-section .el-upload').classes()).not.toContain('is-disabled');

    await wrapper
      .findAll('button')
      .find(button => button.text().includes('添加一行'))
      ?.trigger('click');
    await flushPromises();

    expect(wrapper.find('.recipient-section').text()).toContain('用户ID');
    expect(wrapper.find('.recipient-section .el-upload').classes()).toContain('is-disabled');

    await wrapper
      .findAll('button')
      .find(button => button.text() === '删除')
      ?.trigger('click');
    await flushPromises();

    expect(wrapper.find('.recipient-section .el-upload').classes()).not.toContain('is-disabled');
  });

  it('下载模板使用 BASE_URL 拼接静态资源路径', async () => {
    const wrapper = createWrapper();
    await flushPromises();
    await wrapper
      .findAll('button')
      .find(button => button.text().includes('新增后台发券'))
      ?.trigger('click');

    const click = vi.fn();
    const realCreateElement = document.createElement.bind(document);
    const spy = vi.spyOn(document, 'createElement').mockImplementation(((tagName: string) => {
      if (tagName === 'a') {
        return { href: '', download: '', click } as unknown as HTMLAnchorElement;
      }
      return realCreateElement(tagName);
    }) as typeof document.createElement);

    await wrapper
      .findAll('button')
      .find(button => button.text().includes('下载模板'))
      ?.trigger('click');

    const link = spy.mock.results.find(
      result => result.type === 'return' && (result.value as HTMLAnchorElement).download
    )?.value as HTMLAnchorElement;
    expect(link.href).toBe(`${envconfig.local}MPPutInCouponTemplate.xlsx`);
    expect(link.download).toBe('MPPutInCouponTemplate.xlsx');
    expect(click).toHaveBeenCalled();

    spy.mockRestore();
  });

  it('编辑时调用规则与投放对象接口并分页展示', async () => {
    vi.mocked(listMpSends).mockResolvedValue({
      list: [createTask(MP_SEND_STATE.Ready)],
      total: 1,
    });
    const wrapper = createWrapper();
    await flushPromises();
    await wrapper
      .findAll('button')
      .find(button => button.text().includes('编辑'))
      ?.trigger('click');
    await flushPromises();

    expect(getMpSendRule).toHaveBeenCalledWith(1);
    expect(listMpSendDetails).toHaveBeenCalledWith({
      pageIndex: 1,
      pageSize: 10,
      MPPICRID: 1,
    });
    expect(wrapper.text()).toContain('测试券');
    expect(wrapper.text()).toContain('13800000000');
    expect(wrapper.find('.recipient-section .table-pagination').exists()).toBe(true);
  });

  it('编辑保存时 InfoList 应包含已有投放对象', async () => {
    vi.mocked(listMpSends).mockResolvedValue({
      list: [createTask(MP_SEND_STATE.Ready)],
      total: 1,
    });
    const wrapper = createWrapper();
    await flushPromises();
    await wrapper
      .findAll('button')
      .find(button => button.text().includes('编辑'))
      ?.trigger('click');
    await flushPromises();

    await wrapper
      .findAll('button')
      .find(button => button.text() === '提交任务')
      ?.trigger('click');
    await flushPromises();

    expect(listMpSendDetails).toHaveBeenCalledWith({
      pageIndex: 1,
      pageSize: 1,
      MPPICRID: 1,
    });
    expect(saveMpSend).toHaveBeenCalledWith(
      expect.objectContaining({
        MPPICRID: 1,
        InfoList: [
          {
            UserID: 1001,
            PhoneNumber: '13800000000',
            MenberCard: 'MC001',
          },
        ],
      })
    );
  });

  it('编辑后再新增时展示创建态投放对象表格', async () => {
    vi.mocked(listMpSends).mockResolvedValue({
      list: [createTask(MP_SEND_STATE.Ready)],
      total: 1,
    });
    const wrapper = createWrapper();
    await flushPromises();
    await wrapper
      .findAll('button')
      .find(button => button.text().includes('编辑'))
      ?.trigger('click');
    await flushPromises();
    await wrapper
      .findAll('button')
      .find(button => button.text().includes('取消'))
      ?.trigger('click');
    await flushPromises();
    await wrapper
      .findAll('button')
      .find(button => button.text().includes('新增后台发券'))
      ?.trigger('click');
    await flushPromises();

    expect(wrapper.find('.recipient-section .table-pagination').exists()).toBe(false);
    expect(wrapper.find('.pending-recipients').exists()).toBe(false);
    expect(wrapper.find('.recipient-section .el-table__empty-block').exists()).toBe(true);
  });

  it('投放成功或失败时展示发券详情按钮', async () => {
    vi.mocked(listMpSends).mockResolvedValue({
      list: [createTask(MP_SEND_STATE.Success)],
      total: 1,
    });
    const wrapper = createWrapper();
    await flushPromises();

    expect(wrapper.text()).toContain('发券详情');
    expect(wrapper.text()).toContain('查看');
    await wrapper
      .findAll('button')
      .find(button => button.text().includes('发券详情'))
      ?.trigger('click');
    expect(push).toHaveBeenCalledWith({ path: '/mpSend/Detail', query: { id: '1' } });
  });

  it('待投放状态不展示发券详情按钮', async () => {
    vi.mocked(listMpSends).mockResolvedValue({
      list: [createTask(MP_SEND_STATE.Ready)],
      total: 1,
    });
    const wrapper = createWrapper();
    await flushPromises();

    expect(wrapper.text()).not.toContain('发券详情');
    expect(wrapper.text()).toContain('查看');
  });

  it('查看弹窗展示只读内容且不展示提交按钮', async () => {
    vi.mocked(listMpSends).mockResolvedValue({
      list: [createTask(MP_SEND_STATE.Success)],
      total: 1,
    });
    const wrapper = createWrapper();
    await flushPromises();
    await wrapper
      .findAll('button')
      .find(button => button.text() === '查看')
      ?.trigger('click');
    await flushPromises();

    expect(getMpSendRule).toHaveBeenCalledWith(1);
    expect(wrapper.text()).toContain('查看后台发券');
    expect(wrapper.text()).toContain('测试券');
    expect(wrapper.text()).toContain('关闭');
    expect(wrapper.text()).not.toContain('提交任务');
    expect(wrapper.find('.recipient-actions').exists()).toBe(false);
    expect(wrapper.find('.recipient-section input').exists()).toBe(false);
  });

  it('查看弹窗券列表回填 epMaxGet 与 orgVerifyList', async () => {
    vi.mocked(listMpSends).mockResolvedValue({
      list: [createTask(MP_SEND_STATE.Success)],
      total: 1,
    });
    const wrapper = createWrapper();
    await flushPromises();
    await wrapper
      .findAll('button')
      .find(button => button.text() === '查看')
      ?.trigger('click');
    await flushPromises();

    const couponSection = wrapper.find('.coupon-section');
    expect(couponSection.text()).toContain('3');
    const verifyBtn = couponSection.findAll('button').find(button => button.text() === '查看');
    expect(verifyBtn).toBeTruthy();
    await verifyBtn!.trigger('click');
    await flushPromises();

    // org-detail-dialog 使用 append-to-body，标题在 document.body 而非 wrapper 内
    expect(document.body.textContent).toContain('券可核销方 - 测试券');
    expect(document.body.textContent).toContain('上海项目');
  });
});
