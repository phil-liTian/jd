import type { MockMethod } from 'vite-plugin-mock';

const RULES = [
  { id: 101, ruleNo: 'CV202601010001', name: '满100减20代金券' },
  { id: 102, ruleNo: 'CV202601010002', name: '停车2小时券' },
  { id: 103, ruleNo: 'CV202601020001', name: '新人礼兑换券' },
  { id: 104, ruleNo: 'CV202601030001', name: '店铺9折券' },
  { id: 105, ruleNo: 'CV202601040001', name: '入场体验券' },
];

const CHANNELS = [
  { id: 1, name: '会员中心' },
  { id: 2, name: '积分商城' },
  { id: 3, name: '后台发券' },
  { id: 4, name: '活动投放' },
];

function mockRecord(index: number) {
  const rule = RULES[index % RULES.length]!;
  const channel = CHANNELS[index % CHANNELS.length]!;
  const types = [
    { type: 1, name: '代金券' },
    { type: 2, name: '折扣券' },
    { type: 3, name: '兑换券' },
    { type: 5, name: '停车券' },
  ];
  const t = types[index % types.length]!;
  return {
    id: 1000 - index,
    nodeID: 200 + (index % 5),
    cardVoucherRuleID: rule.id,
    ruleNo: rule.ruleNo,
    ruleName: rule.name,
    type: t.type,
    cardVoucherTypeName: t.name,
    useSpanDsc: '领取后30天内有效',
    putInChannelID: channel.id,
    putInChannelName: channel.name,
    thirdPartyID: `CH${100 + index}`,
    thirdPartyName: `一级渠道${(index % 4) + 1}`,
    storeCount: 1000 + index * 10,
    storeOverCount: 800 - index * 5,
    userModifiedDesc: `2026-08-${String((index % 28) + 1).padStart(2, '0')} 10:00:00 / admin`,
    platformType: (index % 2) + 1,
    platformTypeDesc: index % 2 === 0 ? '猫酷券' : '微信券',
    couponAttribute: index % 3 === 0 ? '集团' : index % 3 === 1 ? '商场' : '商户',
    groupRuleNo: index % 3 === 0 ? `G${rule.ruleNo}` : '',
    shopRuleNo: index % 3 === 2 ? `S${rule.ruleNo}` : '',
  };
}

function wrapBiz<T>(data: T) {
  return { m: 1, e: '', d: { bizCode: 1, msg: null, data } };
}

export default [
  {
    url: '/api/mpv-coupon/PutInCouponManage/v2/putinpage',
    method: 'post',
    response: ({ body }: { body: Record<string, unknown> }) => {
      const pageIndex = Number(body?.pageIndex ?? 1);
      const pageSize = Number(body?.pageSize ?? 10);
      const ruleNo = (body?.ruleNo as string) || '';
      const type = body?.type as number | undefined;
      const putInChannelID = body?.putInChannelID as number | undefined;
      const thirdPartyName = (body?.thirdPartyName as string) || '';
      const cardVoucherRuleID = body?.cardVoucherRuleID as number | undefined;

      const total = 37;
      const all = Array.from({ length: total }, (_, i) => mockRecord(i));
      const filtered = all.filter(r => {
        if (ruleNo && !r.ruleNo.includes(ruleNo)) return false;
        if (type !== undefined && r.type !== Number(type)) return false;
        if (putInChannelID !== undefined && r.putInChannelID !== Number(putInChannelID))
          return false;
        if (thirdPartyName && !r.thirdPartyName.includes(thirdPartyName)) return false;
        if (cardVoucherRuleID !== undefined && r.cardVoucherRuleID !== Number(cardVoucherRuleID))
          return false;
        return true;
      });
      const start = (pageIndex - 1) * pageSize;
      return wrapBiz({
        list: filtered.slice(start, start + pageSize),
        total: filtered.length,
      });
    },
  },
  {
    url: '/api/mpv-coupon/Service/v2/autocompletesuggestforruleall',
    method: 'post',
    response: ({ body }: { body: Record<string, unknown> }) => {
      const fieldName = (body?.fieldName as string) || 'ruleNo';
      const fieldValue = String(body?.fieldValue ?? '').toLowerCase();
      const maxSelectSize = Number(body?.maxSelectSize ?? 10);
      const list = RULES.filter(r => {
        if (!fieldValue) return true;
        const target = fieldName === 'name' ? r.name : r.ruleNo;
        return target.toLowerCase().includes(fieldValue);
      }).slice(0, maxSelectSize);
      return wrapBiz(list);
    },
  },
  {
    url: '/api/mpv-coupon/PutInCouponManage/v2/putinchannelexport',
    method: 'post',
    response: () => wrapBiz('导出任务已创建'),
  },
] as MockMethod[];
