import { describe, expect, it, vi } from 'vitest';

vi.mock('@/apis/index', () => ({
  defHttp: { post: vi.fn() },
}));

import { formToApi, collectSelectorOrgs, resolveOrgList, pickSelectedOrgs } from '../index';
import type { CardVoucherRuleOrgDTO, VoucherFormData } from '@/types/couponTemplate';

const orgTree: CardVoucherRuleOrgDTO[] = [
  { nodeType: 1, nodeId: 1, parentId: 0, nodeName: '猫星集团' },
  { nodeType: 2, nodeId: 2, parentId: 1, nodeName: '华东区域' },
  { nodeType: 3, nodeId: 4, parentId: 2, nodeName: '上海旗舰店' },
  { nodeType: 3, nodeId: 5, parentId: 2, nodeName: '南京中心店' },
];

function minimalForm(overrides: Partial<VoucherFormData> = {}): VoucherFormData {
  return {
    voucherCode: '',
    name: '测试券',
    subTitle: '',
    unitCost: '',
    unitSubsidy: '',
    discountAmount: '',
    conditionAmount: '',
    parkingBenefitType: '',
    parkingBenefitValue: '',
    transferEnabled: false,
    transferCount: '',
    creator: 1,
    issuer: [4],
    verifier: [5],
    thirdPartyCodeEnabled: false,
    thirdPartyTemplateId: '',
    thirdPartyName: '',
    thirdPartyCustomParams: '',
    stock: '100',
    templateStart: '',
    templateEnd: '',
    validityMode: 2,
    fixedStartDate: '',
    fixedEndDate: '',
    afterReceiveStartDay: 0,
    afterReceiveStartTime: '',
    afterReceiveEndDay: 1,
    afterReceiveEndTime: '',
    afterReceiveCycleUnit: 1,
    enableDailyTimeSlots: false,
    availableWeekdays: [],
    dailyTimeSlots: [],
    codeDisplayMode: 1,
    ctaEnabled: false,
    ctaName: '',
    ctaType: 1,
    ctaSystemPage: '',
    ctaCustomUrl: '',
    ctaMiniAppId: '',
    ctaMiniPath: '',
    ctaMiniExtraData: '',
    issueBizAll: false,
    issueBiz: [],
    verifyBiz: [],
    usageRule: '',
    usageScopeEnabled: false,
    usageScopeDistance: '',
    messageReminderEnabled: false,
    expirationReminderDaysBefore: '',
    expirationReminderTime: '',
    applyToAll: false,
    ...overrides,
  };
}

describe('formToApi org lists', () => {
  it('只传选中节点，并带 parentId 与 selected: true', () => {
    const dto = formToApi(minimalForm(), 1, orgTree);

    expect(dto.orgSendList).toEqual([
      {
        nodeType: 3,
        nodeId: 4,
        parentId: 2,
        nodeName: '上海旗舰店',
        selected: true,
      },
    ]);
    expect(dto.orgVerifyList).toEqual([
      {
        nodeType: 3,
        nodeId: 5,
        parentId: 2,
        nodeName: '南京中心店',
        selected: true,
      },
    ]);
  });

  it('未选中节点不出现在列表中', () => {
    const dto = formToApi(minimalForm({ issuer: [4], verifier: [4] }), 1, orgTree);
    expect(dto.orgSendList?.map(o => o.nodeId)).toEqual([4]);
    expect(dto.orgVerifyList?.map(o => o.nodeId)).toEqual([4]);
    expect(dto.orgSendList?.some(o => o.nodeId === 1)).toBe(false);
    expect(dto.orgSendList?.some(o => o.nodeId === 2)).toBe(false);
  });

  it('parentId 缺失时回落为 0', () => {
    const treeMissingParent = [
      {
        nodeType: 3,
        nodeId: 4,
        nodeName: '上海旗舰店',
      } as CardVoucherRuleOrgDTO,
    ];
    const dto = formToApi(minimalForm({ issuer: [4], verifier: [4] }), 1, treeMissingParent);
    expect(dto.orgSendList?.[0]?.parentId).toBe(0);
    expect(dto.orgVerifyList?.[0]?.parentId).toBe(0);
    expect(dto.orgSendList?.[0]?.selected).toBe(true);
  });

  it('选择器 code 字段与数字字符串 id 能匹配到 orgSendList', () => {
    const fromSelector = collectSelectorOrgs(
      [{ code: 4, name: '上海旗舰店', type: 3, parentId: 2, relatedId: '2/4' }],
      [{ nodeId: '5', nodeName: '南京中心店', nodeType: 3, parentId: 2 }]
    );
    const dto = formToApi(
      minimalForm({ issuer: [4], verifier: ['5' as unknown as number] }),
      1,
      fromSelector
    );
    expect(dto.orgSendList?.[0]).toMatchObject({
      nodeId: 4,
      nodeName: '上海旗舰店',
      selected: true,
      relatedIdStr: '2/4',
    });
    expect(dto.orgVerifyList?.[0]).toMatchObject({
      nodeId: 5,
      nodeName: '南京中心店',
      selected: true,
    });
  });
});

describe('formToApi applyToAll', () => {
  it('提交 form.applyToAll 原值', () => {
    const dto = formToApi(minimalForm({ applyToAll: true }), 1, orgTree);
    expect(dto.applyToAll).toBe(true);
  });

  it('默认提交 false', () => {
    const dto = formToApi(minimalForm(), 1, orgTree);
    expect(dto.applyToAll).toBe(false);
  });
});

describe('collectSelectorOrgs', () => {
  it('confirmedItems 为空时使用编辑回填列表', () => {
    const loaded = [{ nodeType: 3 as const, nodeId: 4, parentId: 2, nodeName: '上海旗舰店' }];
    const tree = collectSelectorOrgs(undefined, [], loaded);
    expect(tree.map(o => o.nodeId)).toEqual([4]);
    const dto = formToApi(minimalForm({ issuer: [4], verifier: [] }), 1, tree);
    expect(dto.orgSendList?.map(o => o.nodeId)).toEqual([4]);
    expect(dto.orgVerifyList).toEqual([]);
  });

  it('选择器 code/relatedId 映射为 nodeId/relatedIdStr', () => {
    const [org] = collectSelectorOrgs([
      { code: 5, name: '南京中心店', type: 3, parentId: 31, relatedId: '31/5' },
    ]);
    expect(org).toMatchObject({
      nodeId: 5,
      nodeName: '南京中心店',
      nodeType: 3,
      parentId: 31,
      selected: true,
      relatedIdStr: '31/5',
    });
  });
});

describe('pickSelectedOrgs', () => {
  it('geteditdata 整棵树只取 selected===true', () => {
    const tree = [
      { nodeType: 1, nodeId: 1, parentId: 0, nodeName: '集团', selected: false },
      { nodeType: 2, nodeId: 2, parentId: 1, nodeName: '华东', selected: false },
      { nodeType: 3, nodeId: 4, parentId: 2, nodeName: '上海旗舰店', selected: true },
      { nodeType: 3, nodeId: 5, parentId: 2, nodeName: '南京中心店', selected: false },
    ];
    expect(pickSelectedOrgs(tree).map(o => o.nodeId)).toEqual([4]);
  });

  it('无 selected 字段时视为已是选中列表', () => {
    const list = [{ nodeType: 3, nodeId: 4, parentId: 2, nodeName: '上海旗舰店' }];
    expect(pickSelectedOrgs(list).map(o => o.nodeId)).toEqual([4]);
  });

  it('接口项带 id:0 时仍读取 nodeId（不能被 id 抢先）', () => {
    const tree = [
      { id: 0, nodeId: 4, nodeName: '上海旗舰店', nodeType: 3, parentId: 2, selected: true },
      { id: 0, nodeId: 5, nodeName: '南京中心店', nodeType: 3, parentId: 2, selected: false },
    ];
    expect(pickSelectedOrgs(tree).map(o => o.nodeId)).toEqual([4]);
  });
});

describe('resolveOrgList', () => {
  it('新增：选择器 confirm 结果直接作为 orgSendList', () => {
    const confirmed = [{ code: 4, name: '上海旗舰店', type: 3, parentId: 2, relatedId: '2/4' }];
    const list = resolveOrgList([4], confirmed, []);
    expect(list).toHaveLength(1);
    expect(list[0]).toMatchObject({
      nodeId: 4,
      nodeName: '上海旗舰店',
      selected: true,
      relatedIdStr: '2/4',
    });
  });

  it('新增：v-model id 与 nodeId 对不上时回退选择器完整项', () => {
    const confirmed = [{ code: 8, name: '广州天河店', type: 3, parentId: 3 }];
    const list = resolveOrgList([999], confirmed);
    expect(list.map(o => o.nodeId)).toEqual([8]);
  });

  it('confirmedItems 为 Vue ref 时仍能取出节点', () => {
    const confirmed = {
      __v_isRef: true,
      value: [{ id: 5, name: '南京中心店', type: 3, parentId: 2 }],
    };
    const list = resolveOrgList([5], confirmed);
    expect(list[0]?.nodeId).toBe(5);
    expect(list[0]?.nodeName).toBe('南京中心店');
  });
});
