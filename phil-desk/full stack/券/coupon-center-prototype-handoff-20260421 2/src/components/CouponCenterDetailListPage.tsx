import React, { useEffect, useMemo, useRef, useState } from "react";
import {
  Search,
  RefreshCcw,
  ChevronDown,
  ChevronUp,
  Building2,
  FolderTree,
  Check,
  X,
  ListFilter,
  Download,
  Eye,
} from "lucide-react";

type OrgNode = {
  id: string;
  name: string;
  type: "集团" | "项目组" | "项目" | "项目子节点";
  badge?: number;
  children?: OrgNode[];
};

type FlatOrgNode = OrgNode & { path: string };

type CouponLifecycleEvent = {
  node: string;
  occurredAt: string;
  business: string;
  orgName: string;
  operatorType: string;
  operatorAccount: string;
};

type ContentModalState = {
  title: string;
  content: string;
  couponName: string;
} | null;

type CouponDetailRow = {
  id: string;
  couponCode: string;
  channelCode: string;
  templateId: string;
  couponName: string;
  couponType: string;
  couponStatus: string;
  couponUsageStatus: string;
  couponChannel: string;
  codeSource: string;
  thirdParty: string;
  benefit: string;
  availablePeriod: string;
  creator: string;
  issuerOrgIds: string[];
  verifierOrgIds: string[];
  usageNotice: string;
  availableVerifierBusiness: string;
  availableIssuerBusiness: string;
  issuerType: string;
  issuerName: string;
  issueBusiness: string;
  issueChannelLevel1: string;
  issueChannelLevel2: string;
  issueChannelLevel3: string;
  issueChannelLevel4: string;
  transfer: string;
  transferLimit: string;
  unitCost: string;
  unitSubsidy: string;
  templateValidity: string;
  codeValidity: string;
  receivedAt: string;
  effectiveAt: string;
  expireAt: string;
  userMobile: string;
  uid: string;
  memberNo: string;
  issuerBizType: string;
  issuerBizName: string;
  primaryChannelId: string;
  secondaryChannelId: string;
  tertiaryChannelId: string;
  verifierType: string;
  verifierName: string;
  verifierBusiness: string;
  verifierChannelLevel1: string;
  verifierChannelLevel2: string;
  verifierChannelLevel3: string;
  verifierChannelLevel4: string;
  verifiedAt: string;
  verifierAccount: string;
  orderNo: string;
  lastActionAt: string;
  lastActionUser: string;
  lifecycleEvents: CouponLifecycleEvent[];
};

const orgTree: OrgNode[] = [
  {
    id: "g-1",
    name: "CRM演示集团-测试",
    type: "集团",
    children: [
      {
        id: "pg-1",
        name: "华东",
        type: "项目组",
        children: [
          {
            id: "p-11",
            name: "演示项目A",
            type: "项目",
            children: [
              { id: "ps-111", name: "A馆一层服务台", type: "项目子节点" },
              { id: "ps-112", name: "A馆二层餐饮区", type: "项目子节点" },
            ],
          },
        ],
      },
      {
        id: "pg-2",
        name: "华南",
        type: "项目组",
        children: [
          {
            id: "p-21",
            name: "演示项目B",
            type: "项目",
            children: [
              { id: "ps-211", name: "B馆会员中心", type: "项目子节点" },
              { id: "ps-212", name: "B馆停车场", type: "项目子节点" },
            ],
          },
          {
            id: "p-22",
            name: "演示项目C",
            type: "项目",
            children: [
              { id: "ps-221", name: "C馆北区主中庭", type: "项目子节点" },
              { id: "ps-222", name: "C馆南区客服台", type: "项目子节点" },
            ],
          },
        ],
      },
      {
        id: "pg-3",
        name: "华北",
        type: "项目组",
        children: [
          {
            id: "p-31",
            name: "演示项目D",
            type: "项目",
            children: [
              { id: "ps-311", name: "D馆一层停车入口", type: "项目子节点" },
              { id: "ps-312", name: "D馆二层活动区", type: "项目子节点" },
            ],
          },
          {
            id: "p-32",
            name: "演示项目E",
            type: "项目",
            children: [
              { id: "ps-321", name: "E馆礼宾台", type: "项目子节点" },
              { id: "ps-322", name: "E馆影院连廊", type: "项目子节点" },
            ],
          },
        ],
      },
      {
        id: "p-33",
        name: "集团直营项目F",
        type: "项目",
        children: [
          { id: "ps-331", name: "F馆客服中心", type: "项目子节点" },
          { id: "ps-332", name: "F馆停车收费处", type: "项目子节点" },
        ],
      },
    ],
  },
  {
    id: "g-2",
    name: "星汇商业集团",
    type: "集团",
    children: [
      {
        id: "pg-4",
        name: "华东一区",
        type: "项目组",
        children: [
          {
            id: "p-41",
            name: "上海静安项目",
            type: "项目",
            children: [
              { id: "ps-411", name: "静安项目B1停车区", type: "项目子节点" },
              { id: "ps-412", name: "静安项目L1服务台", type: "项目子节点" },
            ],
          },
          {
            id: "p-42",
            name: "南京河西项目",
            type: "项目",
            children: [
              { id: "ps-421", name: "河西项目会员中心", type: "项目子节点" },
              { id: "ps-422", name: "河西项目西广场", type: "项目子节点" },
            ],
          },
        ],
      },
      {
        id: "pg-5",
        name: "华南一区",
        type: "项目组",
        children: [
          {
            id: "p-51",
            name: "深圳前海项目",
            type: "项目",
            children: [
              { id: "ps-511", name: "前海项目一期中庭", type: "项目子节点" },
              { id: "ps-512", name: "前海项目二期客服台", type: "项目子节点" },
            ],
          },
        ],
      },
    ],
  },
  {
    id: "g-3",
    name: "万象零售集团",
    type: "集团",
    children: [
      {
        id: "pg-6",
        name: "华中",
        type: "项目组",
        children: [
          {
            id: "p-61",
            name: "武汉天地项目",
            type: "项目",
            children: [
              { id: "ps-611", name: "武汉天地A区服务台", type: "项目子节点" },
              { id: "ps-612", name: "武汉天地B区停车场", type: "项目子节点" },
            ],
          },
          {
            id: "p-62",
            name: "长沙梅溪湖项目",
            type: "项目",
            children: [
              { id: "ps-621", name: "梅溪湖项目南门广场", type: "项目子节点" },
              { id: "ps-622", name: "梅溪湖项目北区客服台", type: "项目子节点" },
            ],
          },
        ],
      },
    ],
  },
];

function flattenTree(nodes: OrgNode[], parentPath = ""): FlatOrgNode[] {
  return nodes.flatMap((node) => {
    const path = parentPath ? `${parentPath} / ${node.name}` : node.name;
    const current: FlatOrgNode = { ...node, path };
    const children = node.children ? flattenTree(node.children, path) : [];
    return [current, ...children];
  });
}

const flatOrgNodes = flattenTree(orgTree);
const flatOrgNodeMap = Object.fromEntries(flatOrgNodes.map((item) => [item.name, item]));

function getOrgTypeByPath(path: string) {
  const nodeName = path.split(" / ").pop()?.trim() || path.trim();
  return (flatOrgNodeMap[nodeName] as FlatOrgNode | undefined)?.type || "-";
}

const detailRows: CouponDetailRow[] = [
  {
    id: "CD202603300001",
    couponCode: "KQ10080202603230001",
    channelCode: "MQ-9D4F-001",
    templateId: "QM202603270001",
    couponName: "春季满100减20券",
    couponType: "代金券",
    couponStatus: "正常",
    couponUsageStatus: "未使用",
    couponChannel: "内部券",
    codeSource: "内部券",
    thirdParty: "-",
    benefit: "满100减20",
    availablePeriod: "周一至周日 00:00-23:59",
    creator: "CRM演示集团-测试 / 华南",
    issuerOrgIds: ["g-1", "pg-2", "p-21", "ps-211", "p-33"],
    verifierOrgIds: ["p-21", "p-22", "ps-221"],
    usageNotice: "单笔消费满100元可用，不与其他代金券同享",
    availableVerifierBusiness: "服务台、商户 POS",
    availableIssuerBusiness: "会员运营、活动",
    issuerType: "项目",
    issuerName: "演示项目B",
    issueBusiness: "线上会员中心领券",
    issueChannelLevel1: "207416",
    issueChannelLevel2: "223620",
    issueChannelLevel3: "T0017748446A0835B",
    issueChannelLevel4: "L4-001",
    transfer: "不可转赠",
    transferLimit: "-",
    unitCost: "20.00",
    unitSubsidy: "10.00",
    templateValidity: "2026-03-27 至 2026-12-31",
    codeValidity: "发放后当天 00:00:00 生效，发放后第7天 23:59:59 失效",
    receivedAt: "2026-03-30 17:48:07",
    effectiveAt: "2026-03-30 17:48:07",
    expireAt: "2026-04-06 23:59:59",
    userMobile: "13900225458",
    uid: "166223891",
    memberNo: "HY20260330001",
    issuerBizType: "会员运营",
    issuerBizName: "线上会员中心（内券）",
    primaryChannelId: "207416",
    secondaryChannelId: "223620",
    tertiaryChannelId: "T0017748446A0835B",
    verifierType: "项目",
    verifierName: "演示项目B",
    verifierBusiness: "服务台核销",
    verifierChannelLevel1: "V-2001",
    verifierChannelLevel2: "V-2001-01",
    verifierChannelLevel3: "V-2001-01-01",
    verifierChannelLevel4: "V-2001-01-01-01",
    verifiedAt: "-",
    verifierAccount: "-",
    orderNo: "-",
    lastActionAt: "2026-03-30 17:48:07",
    lastActionUser: "mc_12211",
    lifecycleEvents: [
      {
        node: "发券",
        occurredAt: "2026-03-30 17:48:07",
        business: "线上会员中心领券",
        orgName: "演示项目B",
        operatorType: "运营账号",
        operatorAccount: "mc_12211",
      },
    ],
  },
  {
    id: "CD202603300002",
    couponCode: "KQ10080202603230002",
    channelCode: "MQ-9D4F-002",
    templateId: "QM202603260014",
    couponName: "周末餐饮88折券",
    couponType: "折扣券",
    couponStatus: "正常",
    couponUsageStatus: "已使用",
    couponChannel: "内部券",
    codeSource: "内部券",
    thirdParty: "-",
    benefit: "88折",
    availablePeriod: "周五至周日 10:00-22:00",
    creator: "星汇商业集团 / 华东一区",
    issuerOrgIds: ["p-41", "p-42", "pg-4", "ps-411"],
    verifierOrgIds: ["p-41", "ps-422"],
    usageNotice: "仅限指定餐饮商户使用，不可兑换现金",
    availableVerifierBusiness: "服务台、影院",
    availableIssuerBusiness: "商场活动、团购",
    issuerType: "项目",
    issuerName: "上海静安项目",
    issueBusiness: "周末满赠活动",
    issueChannelLevel1: "207416",
    issueChannelLevel2: "223619",
    issueChannelLevel3: "T0017748446A0835C",
    issueChannelLevel4: "L4-002",
    transfer: "允许转赠",
    transferLimit: "1次",
    unitCost: "8.00",
    unitSubsidy: "3.00",
    templateValidity: "2026-03-01 至 2026-04-30",
    codeValidity: "发放后立即生效，生效后当天有效",
    receivedAt: "2026-03-30 17:48:07",
    effectiveAt: "2026-03-30 17:48:07",
    expireAt: "2026-03-30 23:59:59",
    userMobile: "13900225459",
    uid: "166223892",
    memberNo: "HY20260330002",
    issuerBizType: "商场活动",
    issuerBizName: "周末满赠活动",
    primaryChannelId: "207416",
    secondaryChannelId: "223619",
    tertiaryChannelId: "T0017748446A0835C",
    verifierType: "项目子节点",
    verifierName: "静安项目L1服务台",
    verifierBusiness: "服务台收银核销",
    verifierChannelLevel1: "V-1001",
    verifierChannelLevel2: "V-1001-01",
    verifierChannelLevel3: "V-1001-01-02",
    verifierChannelLevel4: "V-1001-01-02-88",
    verifiedAt: "2026-03-30 19:12:24",
    verifierAccount: "mc_cashier_01",
    orderNo: "ORD202603300002",
    lastActionAt: "2026-03-30 19:12:24",
    lastActionUser: "mc_cashier_01",
    lifecycleEvents: [
      {
        node: "发券",
        occurredAt: "2026-03-30 17:48:07",
        business: "周末满赠活动",
        orgName: "上海静安项目",
        operatorType: "运营账号",
        operatorAccount: "mc_activity_01",
      },
      {
        node: "核销",
        occurredAt: "2026-03-30 19:12:24",
        business: "服务台收银核销",
        orgName: "静安项目L1服务台",
        operatorType: "核销账号",
        operatorAccount: "mc_cashier_01",
      },
    ],
  },
  {
    id: "CD202603300003",
    couponCode: "KQ10080202603230003",
    channelCode: "WX-3A5K-008",
    templateId: "QM202603250008",
    couponName: "咖啡兑换券",
    couponType: "兑换券",
    couponStatus: "正常",
    couponUsageStatus: "已过期",
    couponChannel: "三方券",
    codeSource: "三方券",
    thirdParty: "星选平台",
    benefit: "中杯美式1杯",
    availablePeriod: "周一至周日 00:00-23:59",
    creator: "万象零售集团 / 华中",
    issuerOrgIds: ["p-61", "p-62", "ps-611"],
    verifierOrgIds: ["pg-6", "p-61", "p-62", "ps-622"],
    usageNotice: "兑换前请向商家确认库存，逾期自动失效",
    availableVerifierBusiness: "服务台、电子印章",
    availableIssuerBusiness: "内容互动、积分兑换",
    issuerType: "项目组",
    issuerName: "华中",
    issueBusiness: "积分兑换商城",
    issueChannelLevel1: "142299",
    issueChannelLevel2: "51793",
    issueChannelLevel3: "T0017748446A0835D",
    issueChannelLevel4: "L4-003",
    transfer: "不可转赠",
    transferLimit: "-",
    unitCost: "18.00",
    unitSubsidy: "0.00",
    templateValidity: "2026-03-01 至 2026-06-30",
    codeValidity: "发放后当天 00:00:00 生效，发放后第30天 23:59:59 失效",
    receivedAt: "2026-03-01 10:28:45",
    effectiveAt: "2026-03-01 10:28:45",
    expireAt: "2026-03-30 23:59:59",
    userMobile: "13900225460",
    uid: "166223893",
    memberNo: "HY20260330003",
    issuerBizType: "内容互动",
    issuerBizName: "积分兑换商城",
    primaryChannelId: "142299",
    secondaryChannelId: "51793",
    tertiaryChannelId: "T0017748446A0835D",
    verifierType: "项目组",
    verifierName: "华中",
    verifierBusiness: "服务台核销",
    verifierChannelLevel1: "V-3001",
    verifierChannelLevel2: "V-3001-01",
    verifierChannelLevel3: "V-3001-01-01",
    verifierChannelLevel4: "V-3001-01-01-01",
    verifiedAt: "-",
    verifierAccount: "-",
    orderNo: "-",
    lastActionAt: "2026-03-30 23:59:59",
    lastActionUser: "system_auto",
    lifecycleEvents: [
      {
        node: "发券",
        occurredAt: "2026-03-01 10:28:45",
        business: "积分兑换商城",
        orgName: "华中",
        operatorType: "运营账号",
        operatorAccount: "mc_content_01",
      },
      {
        node: "过期",
        occurredAt: "2026-03-30 23:59:59",
        business: "系统自动过期",
        orgName: "华中",
        operatorType: "系统",
        operatorAccount: "system_auto",
      },
    ],
  },
  {
    id: "CD202603300004",
    couponCode: "KQ10080202603230004",
    channelCode: "MQ-7B2M-011",
    templateId: "QM202603230031",
    couponName: "2小时停车券",
    couponType: "停车券",
    couponStatus: "冻结",
    couponUsageStatus: "未使用",
    couponChannel: "内部券",
    codeSource: "内部券",
    thirdParty: "-",
    benefit: "停车2小时",
    availablePeriod: "周一至周日 00:00-23:59",
    creator: "CRM演示集团-测试 / 华北 / 演示项目D / D馆一层停车入口",
    issuerOrgIds: ["p-31", "ps-311"],
    verifierOrgIds: ["pg-3", "p-31", "p-32", "ps-322"],
    usageNotice: "仅限停车费抵扣，离场前请先完成核销",
    availableVerifierBusiness: "停车场、服务台",
    availableIssuerBusiness: "停车场运营、活动",
    issuerType: "项目子节点",
    issuerName: "D馆一层停车入口",
    issueBusiness: "停车费减免活动",
    issueChannelLevel1: "207416",
    issueChannelLevel2: "223618",
    issueChannelLevel3: "T0017748446A0835E",
    issueChannelLevel4: "L4-004",
    transfer: "不可转赠",
    transferLimit: "-",
    unitCost: "12.00",
    unitSubsidy: "12.00",
    templateValidity: "2026-01-01 至 2026-03-20",
    codeValidity: "发放后立即生效，生效后当天有效",
    receivedAt: "2026-03-30 17:01:40",
    effectiveAt: "2026-03-30 17:01:40",
    expireAt: "2026-03-30 23:59:59",
    userMobile: "13900225461",
    uid: "166223894",
    memberNo: "HY20260330004",
    issuerBizType: "停车场运营",
    issuerBizName: "停车费减免活动",
    primaryChannelId: "207416",
    secondaryChannelId: "223618",
    tertiaryChannelId: "T0017748446A0835E",
    verifierType: "项目",
    verifierName: "演示项目D",
    verifierBusiness: "停车场核销",
    verifierChannelLevel1: "V-4001",
    verifierChannelLevel2: "V-4001-01",
    verifierChannelLevel3: "V-4001-01-01",
    verifierChannelLevel4: "V-4001-01-01-01",
    verifiedAt: "-",
    verifierAccount: "-",
    orderNo: "-",
    lastActionAt: "2026-03-30 18:02:17",
    lastActionUser: "mc_90112",
    lifecycleEvents: [
      {
        node: "发券",
        occurredAt: "2026-03-30 17:01:40",
        business: "停车费减免活动",
        orgName: "D馆一层停车入口",
        operatorType: "运营账号",
        operatorAccount: "mc_90112",
      },
      {
        node: "冻结",
        occurredAt: "2026-03-30 18:02:17",
        business: "风险控制冻结",
        orgName: "演示项目D",
        operatorType: "运营账号",
        operatorAccount: "mc_90112",
      },
    ],
  },
  {
    id: "CD202603300005",
    couponCode: "KQ10080202603230005",
    channelCode: "MQ-4P8C-033",
    templateId: "QM202603200006",
    couponName: "展会入场权益券",
    couponType: "入场券",
    couponStatus: "正常",
    couponUsageStatus: "已作废",
    couponChannel: "内部券",
    codeSource: "内部券",
    thirdParty: "-",
    benefit: "单次入场",
    availablePeriod: "周六至周日 09:00-21:00",
    creator: "CRM演示集团-测试 / 集团直营项目F",
    issuerOrgIds: ["g-1", "p-33", "ps-331"],
    verifierOrgIds: ["g-1", "p-33", "ps-332"],
    usageNotice: "活动当天凭券入场，入场后即视为已使用",
    availableVerifierBusiness: "服务台、电子印章",
    availableIssuerBusiness: "活动票务、团购",
    issuerType: "项目",
    issuerName: "集团直营项目F",
    issueBusiness: "春季展会报名",
    issueChannelLevel1: "103219",
    issueChannelLevel2: "70634",
    issueChannelLevel3: "T0017748446A0835F",
    issueChannelLevel4: "L4-005",
    transfer: "不可转赠",
    transferLimit: "-",
    unitCost: "0.00",
    unitSubsidy: "0.00",
    templateValidity: "2026-03-20 至 2026-05-20",
    codeValidity: "固定时间：2026-04-01 00:00:00 至 2026-04-15 23:59:59",
    receivedAt: "2026-03-30 15:21:11",
    effectiveAt: "2026-04-01 00:00:00",
    expireAt: "2026-04-15 23:59:59",
    userMobile: "13900225462",
    uid: "166223895",
    memberNo: "HY20260330005",
    issuerBizType: "活动票务",
    issuerBizName: "春季展会报名",
    primaryChannelId: "103219",
    secondaryChannelId: "70634",
    tertiaryChannelId: "T0017748446A0835F",
    verifierType: "集团",
    verifierName: "CRM演示集团-测试",
    verifierBusiness: "活动验票核销",
    verifierChannelLevel1: "V-5001",
    verifierChannelLevel2: "V-5001-01",
    verifierChannelLevel3: "V-5001-01-01",
    verifierChannelLevel4: "V-5001-01-01-01",
    verifiedAt: "-",
    verifierAccount: "-",
    orderNo: "-",
    lastActionAt: "2026-03-30 15:21:11",
    lastActionUser: "mc_20001",
    lifecycleEvents: [
      {
        node: "发券",
        occurredAt: "2026-03-30 15:21:11",
        business: "春季展会报名",
        orgName: "集团直营项目F",
        operatorType: "运营账号",
        operatorAccount: "mc_20001",
      },
      {
        node: "作废",
        occurredAt: "2026-03-31 10:00:00",
        business: "活动取消作废",
        orgName: "CRM演示集团-测试",
        operatorType: "运营账号",
        operatorAccount: "mc_20001",
      },
    ],
  },
];

const issueBusinessOptions = Array.from(new Set(detailRows.map((row) => row.issueBusiness)));
const verifierBusinessOptions = Array.from(new Set(detailRows.map((row) => row.verifierBusiness).filter((value) => value && value !== "-")));

const selectOptions = {
  couponType: ["全部", "代金券", "折扣券", "兑换券", "停车券", "优惠券", "入场券"],
  couponStatus: ["全部", "正常", "冻结"],
  couponUsageStatus: ["全部", "未使用", "已使用", "已过期", "已作废"],
  codeSource: ["全部", "内部券", "三方券"],
  transfer: ["全部", "允许转赠", "不可转赠"],
  orgType: ["全部", "集团", "项目组", "项目", "项目子节点"],
  verifierType: ["全部", "集团", "项目组", "项目", "项目子节点"],
  issuerBizType: ["全部", "会员运营", "商场活动", "内容互动", "停车场运营", "活动票务"],
};

function useOutsideClick(ref: React.RefObject<HTMLDivElement>, handler: () => void) {
  useEffect(() => {
    function listener(event: MouseEvent) {
      if (!ref.current || ref.current.contains(event.target as Node)) return;
      handler();
    }
    document.addEventListener("mousedown", listener);
    return () => document.removeEventListener("mousedown", listener);
  }, [ref, handler]);
}

function Field({ label, children, wide = false }: { label: string; children: React.ReactNode; wide?: boolean }) {
  return (
    <div className={wide ? "col-span-2" : "col-span-1"}>
      <div className="mb-2 text-xs font-medium text-slate-500">{label}</div>
      {children}
    </div>
  );
}

function FilterSection({ title, children }: { title: string; children: React.ReactNode }) {
  return (
    <div className="rounded-2xl border border-slate-200 bg-slate-50/70 p-4">
      <div className="mb-4 text-sm font-semibold text-slate-800">{title}</div>
      {children}
    </div>
  );
}

function Input({ placeholder }: { placeholder: string }) {
  return (
    <input
      placeholder={placeholder}
      className="h-10 w-full rounded-xl border border-slate-200 bg-white px-3 text-sm outline-none transition focus:border-sky-400 focus:ring-2 focus:ring-sky-100"
    />
  );
}

function ComboInput({ placeholder, options }: { placeholder: string; options: string[] }) {
  const listId = React.useId();

  return (
    <>
      <input
        list={listId}
        placeholder={placeholder}
        className="h-10 w-full rounded-xl border border-slate-200 bg-white px-3 text-sm outline-none transition focus:border-sky-400 focus:ring-2 focus:ring-sky-100"
      />
      <datalist id={listId}>
        {options.map((item) => (
          <option key={item} value={item} />
        ))}
      </datalist>
    </>
  );
}

function Select({ options }: { options: string[] }) {
  return (
    <select className="h-10 w-full rounded-xl border border-slate-200 bg-white px-3 text-sm outline-none transition focus:border-sky-400 focus:ring-2 focus:ring-sky-100">
      {options.map((item) => (
        <option key={item}>{item}</option>
      ))}
    </select>
  );
}

function Tag({ children, tone = "default" }: { children: React.ReactNode; tone?: string }) {
  const tones: Record<string, string> = {
    default: "bg-slate-100 text-slate-700",
    blue: "bg-sky-50 text-sky-700",
    green: "bg-emerald-50 text-emerald-700",
    orange: "bg-amber-50 text-amber-700",
    red: "bg-rose-50 text-rose-700",
    purple: "bg-violet-50 text-violet-700",
    gray: "bg-slate-100 text-slate-500",
  };
  return <span className={`inline-flex rounded-full px-2 py-1 text-xs font-medium ${tones[tone]}`}>{children}</span>;
}

function statusTone(status: string) {
  if (status === "正常") return "green";
  if (status === "冻结") return "purple";
  return "default";
}

function usageTone(status: string) {
  if (status === "未使用") return "blue";
  if (status === "已使用") return "green";
  if (status === "已过期") return "orange";
  if (status === "已作废") return "gray";
  return "default";
}

function formatCouponValidityRange(row: CouponDetailRow) {
  if (!row.effectiveAt || !row.expireAt || row.effectiveAt === "-" || row.expireAt === "-") return "-";
  return `${row.effectiveAt} 至 ${row.expireAt}`;
}

function hasMatch(node: OrgNode, keyword: string): boolean {
  if (!keyword) return true;
  if (node.name.toLowerCase().includes(keyword.toLowerCase())) return true;
  return node.children?.some((child) => hasMatch(child, keyword)) || false;
}

function TreeNode({
  node,
  level = 0,
  selectedIds,
  single,
  onSelect,
  keyword,
}: {
  node: OrgNode;
  level?: number;
  selectedIds: string[];
  single: boolean;
  onSelect: (node: OrgNode) => void;
  keyword: string;
}) {
  const matched = node.name.toLowerCase().includes(keyword.toLowerCase());
  const childMatched = node.children?.some((child) => hasMatch(child, keyword));
  if (keyword && !matched && !childMatched) return null;

  const checked = selectedIds.includes(node.id);

  return (
    <div>
      <button
        type="button"
        onClick={() => onSelect(node)}
        className={`flex w-full items-center justify-between rounded-lg px-3 py-2 text-left text-sm transition ${
          checked ? "bg-sky-50 text-sky-700" : "text-slate-700 hover:bg-slate-50"
        }`}
        style={{ paddingLeft: `${12 + level * 18}px` }}
      >
        <div className="flex min-w-0 items-center gap-2">
          <Building2 className="h-3.5 w-3.5 shrink-0 text-sky-500" />
          <span className="truncate">{node.name}</span>
          {node.badge ? <span className="rounded-full bg-rose-400 px-1.5 py-0.5 text-[10px] text-white">{node.badge}</span> : null}
          <span className="rounded bg-slate-100 px-1.5 py-0.5 text-[10px] text-slate-500">{node.type}</span>
        </div>
        {checked ? <Check className="h-4 w-4 shrink-0" /> : single ? null : <span className="w-4 shrink-0" />}
      </button>
      {node.children?.length ? (
        <div className="mt-0.5">
          {node.children.map((child) => (
            <TreeNode
              key={child.id}
              node={child}
              level={level + 1}
              selectedIds={selectedIds}
              single={single}
              onSelect={onSelect}
              keyword={keyword}
            />
          ))}
        </div>
      ) : null}
    </div>
  );
}

function OrgSelect({
  multiple = false,
  value,
  onChange,
  placeholder,
}: {
  multiple?: boolean;
  value: string | string[];
  onChange: (value: string | string[]) => void;
  placeholder: string;
}) {
  const ref = useRef<HTMLDivElement>(null);
  const [open, setOpen] = useState(false);
  const [keyword, setKeyword] = useState("");
  useOutsideClick(ref as React.RefObject<HTMLDivElement>, () => setOpen(false));

  const selectedIds = multiple ? (value as string[]) : value ? [value as string] : [];
  const selectedItems = flatOrgNodes.filter((item) => selectedIds.includes(item.id));

  function handleSelect(node: OrgNode) {
    if (multiple) {
      const exists = selectedIds.includes(node.id);
      const next = exists ? selectedIds.filter((id) => id !== node.id) : [...selectedIds, node.id];
      onChange(next);
    } else {
      onChange(node.id);
      setOpen(false);
    }
  }

  function removeItem(id: string, event: React.MouseEvent) {
    event.stopPropagation();
    if (multiple) onChange(selectedIds.filter((item) => item !== id));
    else onChange("");
  }

  return (
    <div className="relative" ref={ref}>
      <button
        type="button"
        onClick={() => setOpen((v) => !v)}
        className={`flex h-10 w-full items-center justify-between rounded-xl border border-slate-200 bg-white px-3 text-left text-sm transition hover:border-slate-300 ${
          open ? "border-sky-400 ring-2 ring-sky-100" : ""
        }`}
      >
        <div className="flex min-w-0 flex-1 items-center gap-2 overflow-hidden">
          <FolderTree className="h-4 w-4 shrink-0 text-slate-400" />
          {selectedItems.length === 0 ? (
            <span className="truncate text-slate-400">{placeholder}</span>
          ) : multiple ? (
            <div className="flex min-w-0 flex-wrap gap-1 py-1">
              {selectedItems.slice(0, 2).map((item) => (
                <span key={item.id} className="inline-flex max-w-[130px] items-center gap-1 rounded-lg bg-sky-50 px-2 py-1 text-xs text-sky-700">
                  <span className="truncate">{item.name}</span>
                  <span onClick={(e) => removeItem(item.id, e)} className="cursor-pointer">
                    <X className="h-3 w-3" />
                  </span>
                </span>
              ))}
              {selectedItems.length > 2 ? <span className="text-xs text-slate-500">+{selectedItems.length - 2}</span> : null}
            </div>
          ) : (
            <span className="truncate text-slate-700">{selectedItems[0]?.name}</span>
          )}
        </div>
        <ChevronDown className="h-4 w-4 shrink-0 text-slate-400" />
      </button>

      {open ? (
        <div className="absolute left-0 top-[46px] z-30 w-[360px] rounded-2xl border border-slate-200 bg-white shadow-xl">
          <div className="border-b border-slate-100 p-3">
            <div className="mb-2 text-sm font-medium text-slate-800">组织架构</div>
            <input
              value={keyword}
              onChange={(e) => setKeyword(e.target.value)}
              placeholder="请输入组织名称"
              className="h-9 w-full rounded-lg border border-slate-200 px-3 text-sm outline-none focus:border-sky-400 focus:ring-2 focus:ring-sky-100"
            />
          </div>
          <div className="max-h-[340px] overflow-y-auto p-2">
            {orgTree.map((node) => (
              <TreeNode
                key={node.id}
                node={node}
                selectedIds={selectedIds}
                single={!multiple}
                onSelect={handleSelect}
                keyword={keyword}
              />
            ))}
          </div>
          <div className="flex items-center justify-between border-t border-slate-100 px-3 py-2">
            <div className="text-xs text-slate-500">{multiple ? `已选 ${selectedItems.length} 个组织节点` : selectedItems[0]?.name || "未选择组织节点"}</div>
            <div className="flex items-center gap-2">
              <button type="button" onClick={() => onChange(multiple ? [] : "")} className="rounded-lg px-3 py-1.5 text-xs text-slate-600 hover:bg-slate-50">
                清空
              </button>
              <button type="button" onClick={() => setOpen(false)} className="rounded-lg bg-sky-500 px-3 py-1.5 text-xs text-white hover:bg-sky-600">
                确定
              </button>
            </div>
          </div>
        </div>
      ) : null}
    </div>
  );
}

function OrgViewModal({ title, orgIds, onClose }: { title: string; orgIds: string[]; onClose: () => void }) {
  const items = flatOrgNodes.filter((item) => orgIds.includes(item.id));

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/25 p-4">
      <div className="w-full max-w-[520px] rounded-2xl bg-white shadow-2xl">
        <div className="flex items-center justify-between border-b border-slate-200 px-5 py-4">
          <div className="text-base font-semibold text-slate-800">{title}</div>
          <button type="button" onClick={onClose} className="text-slate-400 hover:text-slate-600">
            <X className="h-4 w-4" />
          </button>
        </div>
        <div className="max-h-[420px] overflow-y-auto p-5">
          <div className="space-y-3">
            {items.map((item) => (
              <div key={item.id} className="rounded-xl border border-slate-200 bg-slate-50 px-4 py-3">
                <div className="mb-1 flex items-center gap-2">
                  <Building2 className="h-4 w-4 text-sky-500" />
                  <span className="font-medium text-slate-800">{item.name}</span>
                  <span className="rounded bg-slate-200 px-1.5 py-0.5 text-[10px] text-slate-600">{item.type}</span>
                </div>
                <div className="text-xs leading-5 text-slate-500">{item.path}</div>
              </div>
            ))}
          </div>
        </div>
        <div className="flex justify-end border-t border-slate-100 px-5 py-4">
          <button type="button" onClick={onClose} className="rounded-lg bg-sky-500 px-4 py-2 text-sm text-white hover:bg-sky-600">
            我知道了
          </button>
        </div>
      </div>
    </div>
  );
}

function LifecycleModal({ row, onClose }: { row: CouponDetailRow; onClose: () => void }) {
  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/25 p-4">
      <div className="w-full max-w-[980px] rounded-2xl bg-white shadow-2xl">
        <div className="flex items-center justify-between border-b border-slate-200 px-6 py-5">
          <div className="text-[28px] font-semibold text-slate-900">券生命周期</div>
          <button type="button" onClick={onClose} className="text-slate-400 hover:text-slate-600">
            <X className="h-5 w-5" />
          </button>
        </div>

        <div className="px-6 py-5">
          <div className="grid gap-x-10 gap-y-3 md:grid-cols-2">
            <div className="flex items-center gap-3 text-sm">
              <span className="min-w-[88px] text-slate-500">券渠道：</span>
              <span className="font-medium text-slate-900">{row.codeSource}</span>
            </div>
            <div className="flex items-center gap-3 text-sm">
              <span className="min-w-[88px] text-slate-500">券名称：</span>
              <span className="font-medium text-slate-900">{row.couponName}</span>
            </div>
            <div className="flex items-center gap-3 text-sm">
              <span className="min-w-[88px] text-slate-500">券模板编号：</span>
              <span className="font-medium text-slate-900">{row.templateId}</span>
            </div>
            <div className="flex items-center gap-3 text-sm">
              <span className="min-w-[88px] text-slate-500">券码：</span>
              <span className="font-medium text-slate-900">{row.couponCode}</span>
            </div>
            <div className="flex items-center gap-3 text-sm">
              <span className="min-w-[88px] text-slate-500">券类型：</span>
              <span className="font-medium text-slate-900">{row.couponType}</span>
            </div>
            <div className="flex items-center gap-3 text-sm">
              <span className="min-w-[88px] text-slate-500">券使用状态：</span>
              <Tag tone={usageTone(row.couponUsageStatus)}>{row.couponUsageStatus}</Tag>
            </div>
          </div>

          <div className="mt-6 overflow-x-auto rounded-xl border border-slate-200">
            <table className="min-w-full border-collapse text-sm">
              <thead className="bg-slate-50 text-slate-600">
                <tr>
                  {["节点", "发生时间", "操作业务", "操作主体", "操作人账号类型", "操作人账号"].map((title) => (
                    <th key={title} className="whitespace-nowrap border-b border-r border-slate-200 px-4 py-3 text-left font-medium last:border-r-0">
                      {title}
                    </th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {row.lifecycleEvents.map((event, index) => (
                  <tr key={`${event.node}-${event.occurredAt}-${index}`} className="odd:bg-white even:bg-slate-50/40">
                    <td className="border-b border-r border-slate-200 px-4 py-3 font-medium text-slate-800">{event.node}</td>
                    <td className="whitespace-nowrap border-b border-r border-slate-200 px-4 py-3 text-slate-700">{event.occurredAt}</td>
                    <td className="border-b border-r border-slate-200 px-4 py-3 text-slate-700">{event.business}</td>
                    <td className="border-b border-r border-slate-200 px-4 py-3 text-slate-700">{event.orgName}</td>
                    <td className="border-b border-r border-slate-200 px-4 py-3 text-slate-700">{event.operatorType}</td>
                    <td className="border-b px-4 py-3 text-slate-700">{event.operatorAccount}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>

        <div className="flex justify-end border-t border-slate-100 px-6 py-5">
          <button type="button" onClick={onClose} className="rounded-lg border border-slate-200 bg-white px-5 py-2 text-sm text-slate-700 hover:bg-slate-50">
            关闭
          </button>
        </div>
      </div>
    </div>
  );
}

function ContentModal({ state, onClose }: { state: ContentModalState; onClose: () => void }) {
  if (!state) return null;

  const hasHtml = /<[^>]+>/.test(state.content);

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/25 p-4">
      <div className="w-full max-w-[880px] rounded-2xl bg-white shadow-2xl">
        <div className="flex items-center justify-between border-b border-slate-200 px-6 py-5">
          <div className="text-[28px] font-semibold text-slate-900">{state.title}</div>
          <button type="button" onClick={onClose} className="text-slate-400 hover:text-slate-600">
            <X className="h-5 w-5" />
          </button>
        </div>

        <div className="border-b border-slate-100 px-6 py-5">
          <div className="mb-3 text-sm text-slate-500">券名称：{state.couponName}</div>
          {hasHtml ? (
            <div
              className="min-h-[120px] text-sm leading-7 text-slate-700 [&_blockquote]:border-l-4 [&_blockquote]:border-slate-200 [&_blockquote]:pl-4 [&_li]:ml-5 [&_ol]:list-decimal [&_p]:mb-3 [&_p:last-child]:mb-0 [&_strong]:font-semibold [&_ul]:list-disc"
              dangerouslySetInnerHTML={{ __html: state.content }}
            />
          ) : (
            <div className="min-h-[120px] whitespace-pre-wrap text-sm leading-7 text-slate-700">{state.content || "-"}</div>
          )}
        </div>

        <div className="flex justify-end px-6 py-5">
          <button type="button" onClick={onClose} className="rounded-lg border border-slate-200 bg-white px-5 py-2 text-sm text-slate-700 hover:bg-slate-50">
            关闭
          </button>
        </div>
      </div>
    </div>
  );
}

function GroupHeader({ color, title, cols }: { color: string; title: string; cols: number }) {
  return (
    <th colSpan={cols} className={`border-b border-r border-slate-200 px-3 py-2 text-center text-xs font-semibold text-white ${color}`}>
      {title}
    </th>
  );
}

export default function CouponCenterDetailListPage() {
  const [expand, setExpand] = useState(false);
  const [creatorOrgId, setCreatorOrgId] = useState("");
  const [templateIssuerOrgId, setTemplateIssuerOrgId] = useState("");
  const [templateVerifierOrgId, setTemplateVerifierOrgId] = useState("");
  const [issuerOrgId, setIssuerOrgId] = useState("");
  const [verifierOrgId, setVerifierOrgId] = useState("");
  const [orgViewModal, setOrgViewModal] = useState<{ title: string; orgIds: string[] } | null>(null);
  const [lifecycleRow, setLifecycleRow] = useState<CouponDetailRow | null>(null);
  const [contentModal, setContentModal] = useState<ContentModalState>(null);

  const rows = useMemo(() => detailRows, []);

  return (
    <div className="min-h-screen bg-slate-50 text-slate-900">
      <div className="mx-auto  p-6">
        <div className="mb-5 rounded-[24px] border border-slate-200 bg-white p-5 shadow-sm">
          <div className="mb-5 flex items-center justify-between gap-4">
            <div className="text-sm font-semibold text-slate-700">券明细列表</div>
            <button className="inline-flex h-10 items-center gap-2 rounded-2xl border border-slate-200 bg-white px-4 text-sm text-slate-700 hover:bg-slate-50">
              <Download className="h-4 w-4" /> 导出当前结果
            </button>
          </div>

          <div className="mb-4 flex items-center justify-between">
            <div className="flex items-center gap-2 text-sm font-medium text-slate-700">
              <ListFilter className="h-4 w-4" /> 筛选条件
            </div>
            <button
              type="button"
              onClick={() => setExpand((v) => !v)}
              className="inline-flex items-center gap-1 text-sm text-sky-600 hover:text-sky-700"
            >
              {expand ? (
                <>
                  收起高级筛选 <ChevronUp className="h-4 w-4" />
                </>
              ) : (
                <>
                  展开高级筛选 <ChevronDown className="h-4 w-4" />
                </>
              )}
            </button>
          </div>

          {!expand ? (
            <div className="grid grid-cols-4 gap-4 xl:grid-cols-6">
              <Field label="券模板编号">
                <Input placeholder="请输入券模板编号" />
              </Field>
              <Field label="券名称">
                <Input placeholder="请输入券名称" />
              </Field>
              <Field label="券码">
                <Input placeholder="请输入券码" />
              </Field>
              <Field label="手机号">
                <Input placeholder="请输入手机号" />
              </Field>
              <Field label="UID">
                <Input placeholder="请输入UID" />
              </Field>
              <Field label="券类型">
                <Select options={selectOptions.couponType} />
              </Field>
              <Field label="券状态">
                <Select options={selectOptions.couponStatus} />
              </Field>
              <Field label="券使用状态">
                <Select options={selectOptions.couponUsageStatus} />
              </Field>
              <Field label="券码来源">
                <Select options={selectOptions.codeSource} />
              </Field>
              <Field label="券创建方">
                <OrgSelect value={creatorOrgId} onChange={(v) => setCreatorOrgId(String(v))} placeholder="请选择创建方" />
              </Field>
              <Field label="券模板可发放方">
                <OrgSelect value={templateIssuerOrgId} onChange={(v) => setTemplateIssuerOrgId(String(v))} placeholder="请选择模板发放方" />
              </Field>
              <Field label="券模板可核销方">
                <OrgSelect value={templateVerifierOrgId} onChange={(v) => setTemplateVerifierOrgId(String(v))} placeholder="请选择模板核销方" />
              </Field>
              <Field label="券发放方">
                <OrgSelect value={issuerOrgId} onChange={(v) => setIssuerOrgId(String(v))} placeholder="请选择发放方" />
              </Field>
              <Field label="券核销方">
                <OrgSelect value={verifierOrgId} onChange={(v) => setVerifierOrgId(String(v))} placeholder="请选择核销方" />
              </Field>
              <Field label="三方名">
                <Input placeholder="请输入三方名" />
              </Field>
            </div>
          ) : (
            <div className="mt-5 space-y-4 border-t border-dashed border-slate-200 pt-5">
              <FilterSection title="券基础信息">
                <div className="grid grid-cols-4 gap-4 xl:grid-cols-6">
                  <Field label="券模板编号">
                    <Input placeholder="请输入券模板编号" />
                  </Field>
                  <Field label="券码来源">
                    <Select options={selectOptions.codeSource} />
                  </Field>
                  <Field label="券创建方类型">
                    <Select options={selectOptions.orgType} />
                  </Field>
                  <Field label="券创建方">
                    <OrgSelect value={creatorOrgId} onChange={(v) => setCreatorOrgId(String(v))} placeholder="请选择创建方" />
                  </Field>
                  <Field label="三方名">
                    <Input placeholder="请输入三方名" />
                  </Field>
                  <Field label="券类型">
                    <Select options={selectOptions.couponType} />
                  </Field>
                  <Field label="券名称">
                    <Input placeholder="请输入券名称" />
                  </Field>
                  <Field label="券码">
                    <Input placeholder="请输入券码" />
                  </Field>
                  <Field label="券状态">
                    <Select options={selectOptions.couponStatus} />
                  </Field>
                  <Field label="转赠功能状态">
                    <Select options={selectOptions.transfer} />
                  </Field>
                  <Field label="券码生效时间" wide>
                    <div className="flex items-center gap-2">
                      <Input placeholder="开始时间" />
                      <span className="text-slate-400">至</span>
                      <Input placeholder="结束时间" />
                    </div>
                  </Field>
                  <Field label="券码失效时间" wide>
                    <div className="flex items-center gap-2">
                      <Input placeholder="开始时间" />
                      <span className="text-slate-400">至</span>
                      <Input placeholder="结束时间" />
                    </div>
                  </Field>
                </div>
              </FilterSection>

              <FilterSection title="归属用户信息">
                <div className="grid grid-cols-4 gap-4 xl:grid-cols-6">
                  <Field label="手机号">
                    <Input placeholder="请输入手机号" />
                  </Field>
                  <Field label="UID">
                    <Input placeholder="请输入UID" />
                  </Field>
                </div>
              </FilterSection>

              <FilterSection title="券使用条件">
                <div className="grid grid-cols-4 gap-4 xl:grid-cols-6">
                  <Field label="券使用须知" wide>
                    <Input placeholder="请输入券使用须知" />
                  </Field>
                  <Field label="券可核销业务">
                    <ComboInput placeholder="请输入或选择券可核销业务" options={verifierBusinessOptions} />
                  </Field>
                  <Field label="券模板可核销方">
                    <OrgSelect value={templateVerifierOrgId} onChange={(v) => setTemplateVerifierOrgId(String(v))} placeholder="请选择模板核销方" />
                  </Field>
                  <Field label="券可发放业务">
                    <ComboInput placeholder="请输入或选择券可发放业务" options={issueBusinessOptions} />
                  </Field>
                  <Field label="券模板可发放方">
                    <OrgSelect value={templateIssuerOrgId} onChange={(v) => setTemplateIssuerOrgId(String(v))} placeholder="请选择模板发放方" />
                  </Field>
                </div>
              </FilterSection>

              <FilterSection title="发券信息">
                <div className="grid grid-cols-4 gap-4 xl:grid-cols-6">
                  <Field label="发放时间" wide>
                    <div className="flex items-center gap-2">
                      <Input placeholder="开始时间" />
                      <span className="text-slate-400">至</span>
                      <Input placeholder="结束时间" />
                    </div>
                  </Field>
                  <Field label="券发放方类型">
                    <Select options={selectOptions.orgType} />
                  </Field>
                  <Field label="券发放方">
                    <OrgSelect value={issuerOrgId} onChange={(v) => setIssuerOrgId(String(v))} placeholder="请选择发放方主体" />
                  </Field>
                  <Field label="发放业务">
                    <ComboInput placeholder="请输入或选择发放业务" options={issueBusinessOptions} />
                  </Field>
                  <Field label="发放业务一级渠道ID">
                    <Input placeholder="请输入一级渠道ID" />
                  </Field>
                  <Field label="发放业务二级渠道ID">
                    <Input placeholder="请输入二级渠道ID" />
                  </Field>
                  <Field label="发放业务三级渠道ID">
                    <Input placeholder="请输入三级渠道ID" />
                  </Field>
                  <Field label="发放业务四级渠道ID">
                    <Input placeholder="请输入四级渠道ID" />
                  </Field>
                </div>
              </FilterSection>

              <FilterSection title="核销信息">
                <div className="grid grid-cols-4 gap-4 xl:grid-cols-6">
                  <Field label="券使用状态">
                    <Select options={selectOptions.couponUsageStatus} />
                  </Field>
                  <Field label="券核销方类型">
                    <Select options={selectOptions.orgType} />
                  </Field>
                  <Field label="券核销方">
                    <OrgSelect value={verifierOrgId} onChange={(v) => setVerifierOrgId(String(v))} placeholder="请选择核销主体" />
                  </Field>
                  <Field label="核销业务">
                    <ComboInput placeholder="请输入或选择核销业务" options={verifierBusinessOptions} />
                  </Field>
                  <Field label="核销时间" wide>
                    <div className="flex items-center gap-2">
                      <Input placeholder="开始时间" />
                      <span className="text-slate-400">至</span>
                      <Input placeholder="结束时间" />
                    </div>
                  </Field>
                  <Field label="核销人账号">
                    <Input placeholder="请输入核销人账号" />
                  </Field>
                  <Field label="核销业务一级渠道ID">
                    <Input placeholder="请输入一级渠道ID" />
                  </Field>
                  <Field label="核销业务二级渠道ID">
                    <Input placeholder="请输入二级渠道ID" />
                  </Field>
                  <Field label="核销业务三级渠道ID">
                    <Input placeholder="请输入三级渠道ID" />
                  </Field>
                  <Field label="核销业务四级渠道ID">
                    <Input placeholder="请输入四级渠道ID" />
                  </Field>
                </div>
              </FilterSection>
            </div>
          )}

          <div className="mt-6 flex flex-wrap items-center gap-3 border-t border-slate-100 pt-5">
            <button className="inline-flex h-10 items-center gap-2 rounded-2xl bg-sky-500 px-5 text-sm font-medium text-white shadow-sm hover:bg-sky-600">
              <Search className="h-4 w-4" /> 查询
            </button>
            <button className="inline-flex h-10 items-center gap-2 rounded-2xl border border-slate-200 bg-white px-5 text-sm font-medium text-slate-700 hover:bg-slate-50">
              <RefreshCcw className="h-4 w-4" /> 重置
            </button>
          </div>
        </div>

        <div className="rounded-[24px] border border-slate-200 bg-white shadow-sm">
          <div className="border-b border-slate-100 px-5 py-4">
            <div className="flex items-center gap-2 text-sm text-slate-500">
              <span>共</span>
              <span className="font-semibold text-slate-900">{rows.length}</span>
              <span>条券明细</span>
            </div>
          </div>

          <div className="overflow-x-auto">
            <table className="min-w-[3880px] border-collapse text-sm">
              <thead>
                <tr>
                  <GroupHeader color="bg-sky-500" title="券基础信息" cols={14} />
                  <GroupHeader color="bg-emerald-500" title="归属用户信息" cols={2} />
                  <GroupHeader color="bg-amber-500" title="券使用条件" cols={5} />
                  <GroupHeader color="bg-cyan-500" title="发券信息" cols={8} />
                  <GroupHeader color="bg-violet-500" title="转赠信息" cols={2} />
                  <GroupHeader color="bg-slate-500" title="核销信息" cols={10} />
                  <GroupHeader color="bg-slate-400" title="操作" cols={1} />
                </tr>
                <tr className="bg-slate-50 text-slate-600">
                  {[
                    "券模板编号",
                    "券码来源",
                    "券创建方类型",
                    "券创建方",
                    "三方名",
                    "券类型",
                    "券名称",
                    "券码",
                    "券状态",
                    "券说明信息",
                    "券码有效期",
                    "可用时段",
                    "单张成本（元）",
                    "单张补贴（元）",
                    "手机号",
                    "UID",
                    "券使用须知",
                    "券可核销业务",
                    "券可核销方",
                    "券可发放业务",
                    "券可发放方",
                    "发放时间",
                    "券发放方类型",
                    "券发放方",
                    "发放业务",
                    "发放业务一级渠道ID",
                    "发放业务二级渠道ID",
                    "发放业务三级渠道ID",
                    "发放业务四级渠道ID",
                    "转赠功能状态",
                    "转赠上限",
                    "券使用状态",
                    "券核销方类型",
                    "券核销主体",
                    "核销业务",
                    "核销时间",
                    "核销人账号",
                    "核销业务一级渠道ID",
                    "核销业务二级渠道ID",
                    "核销业务三级渠道ID",
                    "核销业务四级渠道ID",
                    "操作",
                  ].map((title) => (
                    <th
                      key={title}
                      className={`border-b border-r border-slate-200 px-3 py-3 text-left font-medium ${
                        title === "操作" ? "min-w-[112px] whitespace-nowrap" : "whitespace-nowrap"
                      }`}
                    >
                      {title}
                    </th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {rows.map((row) => (
                  <tr key={row.id} className="odd:bg-white even:bg-slate-50/40 hover:bg-sky-50/40">
                    <td className="border-b border-r border-slate-200 px-3 py-3 text-sky-700">{row.templateId}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.codeSource}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{getOrgTypeByPath(row.creator)}</td>
                    <td className="whitespace-nowrap border-b border-r border-slate-200 px-3 py-3">{row.creator}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.thirdParty}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.couponType}</td>
                    <td className="whitespace-nowrap border-b border-r border-slate-200 px-3 py-3">{row.couponName}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3 font-medium text-sky-700">{row.couponCode}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3"><Tag tone={statusTone(row.couponStatus)}>{row.couponStatus}</Tag></td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">
                      <button
                        type="button"
                        onClick={() =>
                          setContentModal({
                            title: "券说明信息详情",
                            content: row.benefit,
                            couponName: row.couponName,
                          })
                        }
                        className="inline-flex whitespace-nowrap text-sky-600 hover:text-sky-700"
                      >
                        查看
                      </button>
                    </td>
                    <td className="whitespace-nowrap border-b border-r border-slate-200 px-3 py-3">{formatCouponValidityRange(row)}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.availablePeriod}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.unitCost}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.unitSubsidy}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.userMobile}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3 text-sky-700">{row.uid}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">
                      <button
                        type="button"
                        onClick={() =>
                          setContentModal({
                            title: "券使用须知详情",
                            content: row.usageNotice,
                            couponName: row.couponName,
                          })
                        }
                        className="inline-flex whitespace-nowrap text-sky-600 hover:text-sky-700"
                      >
                        查看
                      </button>
                    </td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.availableVerifierBusiness}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">
                      <button type="button" className="inline-flex items-center gap-1 text-sky-600 hover:text-sky-700" onClick={() => setOrgViewModal({ title: `券可核销方 - ${row.couponName}`, orgIds: row.verifierOrgIds })}>
                        <Eye className="h-3.5 w-3.5" /> 查看
                      </button>
                    </td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.availableIssuerBusiness}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">
                      <button type="button" className="inline-flex items-center gap-1 text-sky-600 hover:text-sky-700" onClick={() => setOrgViewModal({ title: `券可发放方 - ${row.couponName}`, orgIds: row.issuerOrgIds })}>
                        <Eye className="h-3.5 w-3.5" /> 查看
                      </button>
                    </td>
                    <td className="whitespace-nowrap border-b border-r border-slate-200 px-3 py-3">{row.receivedAt}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.issuerType}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.issuerName}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.issueBusiness}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.issueChannelLevel1}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.issueChannelLevel2}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.issueChannelLevel3}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.issueChannelLevel4}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.transfer}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.transferLimit}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3"><Tag tone={usageTone(row.couponUsageStatus)}>{row.couponUsageStatus}</Tag></td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.verifierType}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.verifierName}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.verifierBusiness}</td>
                    <td className="whitespace-nowrap border-b border-r border-slate-200 px-3 py-3">{row.verifiedAt}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.verifierAccount}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.verifierChannelLevel1}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.verifierChannelLevel2}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.verifierChannelLevel3}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.verifierChannelLevel4}</td>
                    <td className="min-w-[112px] whitespace-nowrap border-b border-r border-slate-200 px-3 py-3">
                      <button
                        type="button"
                        onClick={() => setLifecycleRow(row)}
                        className="inline-flex whitespace-nowrap text-sky-600 hover:text-sky-700"
                      >
                        券生命周期
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          <div className="flex flex-wrap items-center justify-end gap-4 px-5 py-4">
            <div className="flex flex-wrap items-center gap-3 text-sm text-slate-600">
              <button className="rounded-xl border border-slate-200 px-3 py-2 hover:bg-slate-50">上一页</button>
              <div className="flex items-center gap-2">
                {[1, 2, 3, 4, 5].map((page) => (
                  <button key={page} className={`h-9 w-9 rounded-xl ${page === 1 ? "bg-sky-500 text-white" : "border border-slate-200 hover:bg-slate-50"}`}>
                    {page}
                  </button>
                ))}
              </div>
              <button className="rounded-xl border border-slate-200 px-3 py-2 hover:bg-slate-50">下一页</button>
              <select className="h-9 rounded-xl border border-slate-200 px-3">
                <option>20条/页</option>
                <option>50条/页</option>
                <option>100条/页</option>
              </select>
            </div>
          </div>
        </div>

        {orgViewModal ? <OrgViewModal title={orgViewModal.title} orgIds={orgViewModal.orgIds} onClose={() => setOrgViewModal(null)} /> : null}
        {lifecycleRow ? <LifecycleModal row={lifecycleRow} onClose={() => setLifecycleRow(null)} /> : null}
        {contentModal ? <ContentModal state={contentModal} onClose={() => setContentModal(null)} /> : null}
      </div>
    </div>
  );
}

console.assert(flatOrgNodes.some((n) => n.id === "p-33"), "应包含集团直挂项目 p-33");
console.assert(flatOrgNodes.some((n) => n.id === "ps-331"), "应包含项目子节点 ps-331");
console.assert(detailRows.length >= 5, "券明细列表示例数据至少应包含 5 条");
