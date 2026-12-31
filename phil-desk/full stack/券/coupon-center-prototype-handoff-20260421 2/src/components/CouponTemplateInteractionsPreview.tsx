import React, { useEffect, useMemo, useRef, useState } from "react";
import {
  Building2,
  Check,
  ChevronDown,
  ChevronUp,
  Copy,
  Eye,
  FileDown,
  FolderTree,
  PauseCircle,
  Pencil,
  PlayCircle,
  Plus,
  RefreshCcw,
  RotateCcw,
  Search,
  SlidersHorizontal,
  Trash2,
  Upload,
  X,
} from "lucide-react";

const LazyCreateVoucherPage = React.lazy(() => import("./CreateVoucherPage"));

type TemplateStatus = "待激活" | "已激活" | "手动停用" | "过期停用" | "已删除";
type DraftFlag = "是" | "否";
type ApprovalStatus = "待提交审核" | "审核中" | "审核驳回" | "审核通过";
type CodeSource = "内部券" | "三方券";
type CouponType = "代金券" | "折扣券" | "兑换券" | "停车券" | "优惠券" | "入场券";
type ActionKey =
  | "查看"
  | "编辑"
  | "删除券模板"
  | "删除草稿"
  | "复制"
  | "停用"
  | "启用"
  | "券码导出"
  | "导入第三方券码"
  | "撤销提审";
type ConfirmAction = "删除券模板" | "删除草稿" | "撤销提审";
type ConfigSource = "线上配置" | "草稿配置";
type CreateStep = 1 | 2;

type CouponRow = {
  id: string;
  type: CouponType;
  name: string;
  status: TemplateStatus;
  hasDraft: DraftFlag;
  approval: ApprovalStatus;
  templateValidity: string;
  codeSource: CodeSource;
  thirdParty: string;
  benefit: string;
  condition: string;
  unitCost: string;
  unitSubsidy: string;
  codeValidity: string;
  totalStock: number;
  availableStock: number;
  creator: string;
  issuerNames: string[];
  verifierNames: string[];
  transfer: string;
  createdAt: string;
  updatedAt: string;
  updatedBy: string;
};

type OrgNode = {
  id: string;
  name: string;
  type: "集团" | "项目组" | "项目" | "项目子节点";
  children?: OrgNode[];
};

type DetailState = { row: CouponRow; mode: "view" | "edit"; source?: ConfigSource } | null;
type ViewChoiceState = { row: CouponRow } | null;
type ExportState = { row: CouponRow } | null;
type ImportState = { row: CouponRow; fileName?: string } | null;
type ConfirmState = { row: CouponRow; action: ConfirmAction } | null;
type StockState = { row: CouponRow } | null;
type OrgDetailState = { title: string; names: string[] } | null;

type FilterState = {
  templateId: string;
  couponName: string;
  type: string;
  status: string;
  hasDraft: string;
  approval: string;
  codeSource: string;
  transfer: string;
  creator: string;
  issuer: string;
  verifier: string;
  thirdParty: string;
};

type CreateVoucherForm = {
  name: string;
  subTitle: string;
  unitCost: string;
  unitSubsidy: string;
  discountAmount: string;
  conditionAmount: string;
  transferEnabled: boolean;
  transferCount: string;
  creator: string;
  issuer: string[];
  verifier: string[];
  stock: string;
  templateStart: string;
  templateStartTime: string;
  templateEnd: string;
  templateEndTime: string;
  validityMode: "fixed" | "afterReceiveRange" | "afterReceiveCycle";
  fixedStartDate: string;
  fixedStartTime: string;
  fixedEndDate: string;
  fixedEndTime: string;
  afterReceiveStartDay: string;
  afterReceiveStartTime: string;
  afterReceiveEndDay: string;
  afterReceiveEndTime: string;
  afterReceiveCycleUnit: string;
  availableWeekdays: string[];
  enableDailyTimeSlots: boolean;
  dailyTimeSlots: Array<{ id: string; start: string; end: string }>;
  codeDisplayMode: "qrcode" | "barcode" | "hidden";
  ctaEnabled: boolean;
  ctaName: string;
  ctaType: "system" | "custom" | "miniProgram";
  ctaSystemPage: string;
  ctaCustomUrl: string;
  ctaMiniAppId: string;
  ctaMiniPath: string;
  ctaMiniExtraData: string;
  issueBizAll: boolean;
  issueBiz: string[];
  verifyBiz: string[];
  thirdPartyCodeEnabled: boolean;
  thirdPartyTemplateId: string;
  thirdPartyCustomParams: string;
  verificationPlatformEnabled: boolean;
  usageScopeEnabled: boolean;
  usageScopeDistance: string;
  messageReminderEnabled: boolean;
  expirationReminderDaysBefore: string;
  expirationReminderTime: string;
  usageRule: string;
};

const SELECTS = {
  type: ["全部", "代金券", "折扣券", "兑换券", "停车券", "优惠券", "入场券"],
  status: ["全部", "待激活", "已激活", "手动停用", "过期停用", "已删除"],
  hasDraft: ["全部", "是", "否"],
  approval: ["全部", "待提交审核", "审核中", "审核驳回", "审核通过"],
  codeSource: ["全部", "内部券", "三方券"],
  transfer: ["全部", "允许转赠", "不可转赠"],
  nodeType: ["全部", "集团", "项目组", "项目", "项目子节点"],
} as const;

const DEFAULT_FILTERS: FilterState = {
  templateId: "",
  couponName: "",
  type: "全部",
  status: "全部",
  hasDraft: "全部",
  approval: "全部",
  codeSource: "全部",
  transfer: "全部",
  creator: "",
  issuer: "",
  verifier: "",
  thirdParty: "",
};

const CREATE_TYPES: Array<{ value: CouponType; desc: string }> = [
  { value: "代金券", desc: "可用于抵扣现金，可设置成为“满×元，减×元”" },
  { value: "折扣券", desc: "可为用户提供消费折扣" },
  { value: "兑换券", desc: "凭券兑换物品，可用于提供消费送赠品服务" },
  { value: "停车券", desc: "可用于抵扣停车费用或停车时长" },
  { value: "优惠券", desc: "即“通用券”，建议当以上四种无法满足需求时采用" },
  { value: "入场券", desc: "用于有场次信息的“活动”等业务中，用户可凭券入场" },
];

const WEEKDAY_OPTIONS = ["周一", "周二", "周三", "周四", "周五", "周六", "周日"];
const RELATIVE_DAY_OPTIONS = ["当天", "第2天", "第3天", "第7天", "第15天", "第30天"];
const CYCLE_UNIT_OPTIONS = ["当天", "当周", "当月", "当年"];
const SYSTEM_PAGE_OPTIONS = ["适用商户页", "适用业务页", "附近可用门店"];
const ISSUE_BIZ_OPTIONS = ["后台", "猫管家", "口令核销", "电子印章", "电影院", "电商（支持补差）", "买单（支持补差）", "积分换礼"];
const VERIFY_BIZ_OPTIONS = ["服务台", "商户 POS", "停车场", "影院", "电子印章"];

const ORG_TREE: OrgNode[] = [
  {
    id: "g1",
    name: "CRM演示集团-测试",
    type: "集团",
    children: [
      {
        id: "g1-1",
        name: "华东",
        type: "项目组",
        children: [
          {
            id: "g1-1-1",
            name: "演示项目A",
            type: "项目",
            children: [
              { id: "g1-1-1-1", name: "A馆一层服务台", type: "项目子节点" },
              { id: "g1-1-1-2", name: "A馆二层餐饮区", type: "项目子节点" },
            ],
          },
        ],
      },
      {
        id: "g1-2",
        name: "华南",
        type: "项目组",
        children: [
          {
            id: "g1-2-1",
            name: "演示项目B",
            type: "项目",
            children: [{ id: "g1-2-1-1", name: "演示项目B / 会员中心", type: "项目子节点" }],
          },
          {
            id: "g1-2-2",
            name: "演示项目C",
            type: "项目",
            children: [{ id: "g1-2-2-1", name: "演示项目C / 主中庭", type: "项目子节点" }],
          },
        ],
      },
      {
        id: "g1-3",
        name: "华北",
        type: "项目组",
        children: [
          {
            id: "g1-3-1",
            name: "演示项目D",
            type: "项目",
            children: [{ id: "g1-3-1-1", name: "演示项目D / 停车入口", type: "项目子节点" }],
          },
        ],
      },
    ],
  },
  {
    id: "g2",
    name: "星汇商业集团",
    type: "集团",
    children: [
      {
        id: "g2-1",
        name: "华东一区",
        type: "项目组",
        children: [
          {
            id: "g2-1-1",
            name: "上海静安项目",
            type: "项目",
            children: [{ id: "g2-1-1-1", name: "上海静安项目 / 服务台", type: "项目子节点" }],
          },
          {
            id: "g2-1-2",
            name: "南京河西项目",
            type: "项目",
            children: [{ id: "g2-1-2-1", name: "南京河西项目 / 西广场", type: "项目子节点" }],
          },
        ],
      },
    ],
  },
  {
    id: "g3",
    name: "万象零售集团",
    type: "集团",
    children: [
      {
        id: "g3-1",
        name: "华中",
        type: "项目组",
        children: [
          {
            id: "g3-1-1",
            name: "武汉天地项目",
            type: "项目",
            children: [{ id: "g3-1-1-1", name: "武汉天地项目 / 停车场", type: "项目子节点" }],
          },
          {
            id: "g3-1-2",
            name: "长沙梅溪湖项目",
            type: "项目",
            children: [{ id: "g3-1-2-1", name: "长沙梅溪湖项目 / 客服台", type: "项目子节点" }],
          },
        ],
      },
    ],
  },
];

const ROWS_SEED: CouponRow[] = [
  {
    id: "QM202604020001",
    type: "代金券",
    name: "新建待提审券模板",
    status: "待激活",
    hasDraft: "是",
    approval: "待提交审核",
    templateValidity: "2026-04-02 至 2026-12-31",
    codeSource: "内部券",
    thirdParty: "-",
    benefit: "满100减20",
    condition: "单笔满100可用",
    unitCost: "20.00",
    unitSubsidy: "10.00",
    codeValidity: "领取后7天",
    totalStock: 0,
    availableStock: 0,
    creator: "CRM演示集团-测试 / 华南",
    issuerNames: ["演示项目B", "演示项目C"],
    verifierNames: ["演示项目B / 会员中心"],
    transfer: "不可转赠",
    createdAt: "2026-04-02 10:00:00",
    updatedAt: "2026-04-02 10:10:00",
    updatedBy: "mc_10001",
  },
  {
    id: "QM202604020002",
    type: "兑换券",
    name: "新建审核中三方券",
    status: "待激活",
    hasDraft: "是",
    approval: "审核中",
    templateValidity: "2026-04-02 至 2026-09-30",
    codeSource: "三方券",
    thirdParty: "星选平台",
    benefit: "咖啡1杯",
    condition: "指定品牌可用",
    unitCost: "18.00",
    unitSubsidy: "0.00",
    codeValidity: "领取后30天",
    totalStock: 300,
    availableStock: 300,
    creator: "CRM演示集团-测试 / 华东",
    issuerNames: ["演示项目A"],
    verifierNames: ["A馆一层服务台"],
    transfer: "不可转赠",
    createdAt: "2026-04-02 10:20:00",
    updatedAt: "2026-04-02 11:00:00",
    updatedBy: "mc_10002",
  },
  {
    id: "QM202604020003",
    type: "折扣券",
    name: "新建驳回草稿模板",
    status: "待激活",
    hasDraft: "是",
    approval: "审核驳回",
    templateValidity: "2026-04-05 至 2026-08-31",
    codeSource: "内部券",
    thirdParty: "-",
    benefit: "88折",
    condition: "餐饮业态可用",
    unitCost: "8.00",
    unitSubsidy: "3.00",
    codeValidity: "当日有效",
    totalStock: 0,
    availableStock: 0,
    creator: "CRM演示集团-测试 / 华北",
    issuerNames: ["演示项目D"],
    verifierNames: ["演示项目D / 停车入口"],
    transfer: "允许转赠",
    createdAt: "2026-04-02 11:20:00",
    updatedAt: "2026-04-02 11:40:00",
    updatedBy: "mc_10003",
  },
  {
    id: "QM202604020004",
    type: "代金券",
    name: "已激活无草稿模板",
    status: "已激活",
    hasDraft: "否",
    approval: "审核通过",
    templateValidity: "2026-03-01 至 2026-12-31",
    codeSource: "内部券",
    thirdParty: "-",
    benefit: "满200减30",
    condition: "单笔满200可用",
    unitCost: "30.00",
    unitSubsidy: "15.00",
    codeValidity: "领取后7天",
    totalStock: 5000,
    availableStock: 3288,
    creator: "星汇商业集团 / 华东一区",
    issuerNames: ["上海静安项目", "南京河西项目"],
    verifierNames: ["上海静安项目 / 服务台"],
    transfer: "不可转赠",
    createdAt: "2026-03-01 09:00:00",
    updatedAt: "2026-03-26 09:00:00",
    updatedBy: "mc_20001",
  },
  {
    id: "QM202604020005",
    type: "折扣券",
    name: "已激活驳回草稿模板",
    status: "已激活",
    hasDraft: "是",
    approval: "审核驳回",
    templateValidity: "2026-04-01 至 2026-12-31",
    codeSource: "内部券",
    thirdParty: "-",
    benefit: "满50减10",
    condition: "指定店铺可用",
    unitCost: "10.00",
    unitSubsidy: "4.00",
    codeValidity: "领取后3天",
    totalStock: 6000,
    availableStock: 2140,
    creator: "星汇商业集团 / 华东一区",
    issuerNames: ["南京河西项目"],
    verifierNames: ["南京河西项目 / 西广场"],
    transfer: "不可转赠",
    createdAt: "2026-04-01 08:00:00",
    updatedAt: "2026-04-02 08:45:00",
    updatedBy: "mc_20004",
  },
  {
    id: "QM202604020006",
    type: "停车券",
    name: "已激活审核中三方券模板",
    status: "已激活",
    hasDraft: "是",
    approval: "审核中",
    templateValidity: "2026-03-01 至 2026-11-30",
    codeSource: "三方券",
    thirdParty: "停车云",
    benefit: "停车2小时",
    condition: "消费满额可用",
    unitCost: "12.00",
    unitSubsidy: "12.00",
    codeValidity: "当日有效",
    totalStock: 12000,
    availableStock: 6500,
    creator: "万象零售集团 / 华中",
    issuerNames: ["武汉天地项目"],
    verifierNames: ["武汉天地项目 / 停车场"],
    transfer: "不可转赠",
    createdAt: "2026-03-01 11:00:00",
    updatedAt: "2026-04-02 09:20:00",
    updatedBy: "mc_20003",
  },
  {
    id: "QM202604020007",
    type: "兑换券",
    name: "手动停用无草稿模板",
    status: "手动停用",
    hasDraft: "否",
    approval: "审核通过",
    templateValidity: "2026-03-01 至 2026-10-30",
    codeSource: "三方券",
    thirdParty: "星选平台",
    benefit: "中杯美式1杯",
    condition: "指定品牌可用",
    unitCost: "18.00",
    unitSubsidy: "0.00",
    codeValidity: "领取后30天",
    totalStock: 4000,
    availableStock: 1500,
    creator: "万象零售集团 / 华中",
    issuerNames: ["长沙梅溪湖项目"],
    verifierNames: ["长沙梅溪湖项目 / 客服台"],
    transfer: "不可转赠",
    createdAt: "2026-03-15 09:00:00",
    updatedAt: "2026-03-30 10:00:00",
    updatedBy: "mc_30001",
  },
  {
    id: "QM202604020008",
    type: "停车券",
    name: "手动停用审核中三方券模板",
    status: "手动停用",
    hasDraft: "是",
    approval: "审核中",
    templateValidity: "2026-03-15 至 2026-09-30",
    codeSource: "三方券",
    thirdParty: "泊车通",
    benefit: "停车3小时",
    condition: "指定活动可用",
    unitCost: "16.00",
    unitSubsidy: "16.00",
    codeValidity: "当日有效",
    totalStock: 9000,
    availableStock: 2024,
    creator: "CRM演示集团-测试 / 华南",
    issuerNames: ["演示项目C"],
    verifierNames: ["演示项目C / 主中庭"],
    transfer: "不可转赠",
    createdAt: "2026-03-20 13:00:00",
    updatedAt: "2026-04-02 09:30:00",
    updatedBy: "mc_30003",
  },
  {
    id: "QM202604020009",
    type: "停车券",
    name: "过期停用驳回草稿模板",
    status: "过期停用",
    hasDraft: "是",
    approval: "审核驳回",
    templateValidity: "2026-01-01 至 2026-03-15",
    codeSource: "内部券",
    thirdParty: "-",
    benefit: "甜品1份",
    condition: "指定门店可用",
    unitCost: "22.00",
    unitSubsidy: "0.00",
    codeValidity: "领取后7天",
    totalStock: 1600,
    availableStock: 0,
    creator: "万象零售集团 / 华中",
    issuerNames: ["武汉天地项目"],
    verifierNames: ["长沙梅溪湖项目 / 客服台"],
    transfer: "不可转赠",
    createdAt: "2026-02-20 10:00:00",
    updatedAt: "2026-04-01 17:00:00",
    updatedBy: "mc_40004",
  },
  {
    id: "QM202604020010",
    type: "入场券",
    name: "已删除模板",
    status: "已删除",
    hasDraft: "否",
    approval: "审核驳回",
    templateValidity: "2026-02-01 至 2026-06-30",
    codeSource: "内部券",
    thirdParty: "-",
    benefit: "单次入场",
    condition: "活动期间有效",
    unitCost: "0.00",
    unitSubsidy: "0.00",
    codeValidity: "领取后15天",
    totalStock: 0,
    availableStock: 0,
    creator: "星汇商业集团 / 华东一区",
    issuerNames: ["南京河西项目"],
    verifierNames: ["南京河西项目 / 西广场"],
    transfer: "不可转赠",
    createdAt: "2026-02-01 11:00:00",
    updatedAt: "2026-03-22 18:40:56",
    updatedBy: "mc_50001",
  },
];

const flattenOrgs = (nodes: OrgNode[], parent = ""): Array<OrgNode & { path: string }> =>
  nodes.flatMap((node) => {
    const path = parent ? `${parent} / ${node.name}` : node.name;
    return [{ ...node, path }, ...flattenOrgs(node.children || [], path)];
  });

const ORG_LIST = flattenOrgs(ORG_TREE);
const ORG_MAP = Object.fromEntries(ORG_LIST.map((item) => [item.name, item]));

function getOrgTypeByPath(path: string) {
  const nodeName = path.split(" / ").pop()?.trim() || path.trim();
  return (ORG_MAP[nodeName] as (OrgNode & { path: string }) | undefined)?.type || "-";
}

const ACCOUNT_LINKED_ORG_NAMES = [
  "华南",
  "演示项目B",
  "演示项目C",
  "演示项目B / 会员中心",
  "演示项目C / 主中庭",
];
const CURRENT_CONTEXT_ORG_NAME = "演示项目B";

const createInitialForm = (
  linkedOrgNames: string[] = ACCOUNT_LINKED_ORG_NAMES,
  currentContextOrgName = CURRENT_CONTEXT_ORG_NAME,
): CreateVoucherForm => {
  const hasOrgAuth = linkedOrgNames.length > 0;
  const creator = hasOrgAuth && linkedOrgNames.includes(currentContextOrgName) ? currentContextOrgName : "";
  const defaults = creator ? [creator] : [];
  return {
  name: "",
  subTitle: "",
  unitCost: "",
  unitSubsidy: "",
  discountAmount: "",
  conditionAmount: "",
  transferEnabled: false,
  transferCount: "1",
  creator,
  issuer: defaults,
  verifier: defaults,
  stock: "",
  templateStart: "",
  templateStartTime: "00:00:00",
  templateEnd: "",
  templateEndTime: "23:59:59",
  validityMode: "fixed",
  fixedStartDate: "",
  fixedStartTime: "00:00:00",
  fixedEndDate: "",
  fixedEndTime: "23:59:59",
  afterReceiveStartDay: "当天",
  afterReceiveStartTime: "00:00:00",
  afterReceiveEndDay: "第30天",
  afterReceiveEndTime: "23:59:59",
  afterReceiveCycleUnit: "当周",
  availableWeekdays: [...WEEKDAY_OPTIONS],
  enableDailyTimeSlots: false,
  dailyTimeSlots: [{ id: "slot-1", start: "", end: "" }],
  codeDisplayMode: "qrcode",
  ctaEnabled: true,
  ctaName: "",
  ctaType: "system",
  ctaSystemPage: "",
  ctaCustomUrl: "",
  ctaMiniAppId: "",
  ctaMiniPath: "",
  ctaMiniExtraData: "",
  issueBizAll: false,
  issueBiz: [],
  verifyBiz: [],
  thirdPartyCodeEnabled: false,
  thirdPartyTemplateId: "",
  thirdPartyCustomParams: "",
  verificationPlatformEnabled: false,
  usageScopeEnabled: false,
  usageScopeDistance: "",
  messageReminderEnabled: false,
  expirationReminderDaysBefore: "1",
  expirationReminderTime: "10:00",
  usageRule: "",
  };
};

function pruneOrgTreeBySelectable(nodes: OrgNode[], selectable: Set<string>): OrgNode[] {
  return nodes.flatMap((node) => {
    const nextChildren = pruneOrgTreeBySelectable(node.children || [], selectable);
    const keepSelf = selectable.has(node.name) || nextChildren.length > 0;
    if (!keepSelf) return [];
    return [{ ...node, children: nextChildren.length > 0 ? nextChildren : undefined }];
  });
}

function hasOrgMatch(node: OrgNode, keyword: string): boolean {
  if (!keyword) return true;
  if (node.name.toLowerCase().includes(keyword.toLowerCase())) return true;
  return node.children?.some((child) => hasOrgMatch(child, keyword)) || false;
}

function useOutsideClick(ref: React.RefObject<HTMLDivElement | null>, onClose: () => void) {
  useEffect(() => {
    const onMouseDown = (e: MouseEvent) => {
      if (!ref.current || ref.current.contains(e.target as Node)) return;
      onClose();
    };
    document.addEventListener("mousedown", onMouseDown);
    return () => document.removeEventListener("mousedown", onMouseDown);
  }, [onClose, ref]);
}

function statusTone(v: TemplateStatus) {
  return v === "已激活" ? "green" : v === "待激活" ? "blue" : v === "已删除" ? "gray" : "orange";
}
function draftTone(v: DraftFlag) {
  return v === "是" ? "blue" : "gray";
}
function approvalTone(v: ApprovalStatus) {
  return v === "审核通过" ? "green" : v === "审核中" ? "blue" : v === "审核驳回" ? "red" : "violet";
}
function canEditStock(row: CouponRow) {
  return row.codeSource === "内部券" && row.status !== "已删除";
}
function getActions(row: CouponRow): ActionKey[] {
  const locked = row.approval === "审核中";
  const actions: ActionKey[] = ["查看"];
  if (row.status !== "已删除" && !locked) actions.push("编辑");
  if (row.status === "待激活" && !locked) actions.push("删除券模板");
  if (row.status !== "待激活" && row.status !== "已删除" && row.hasDraft === "是" && !locked) actions.push("删除草稿");
  if (row.status === "已激活" || row.status === "手动停用" || row.status === "过期停用") actions.push("复制");
  if (row.status === "已激活") actions.push("停用", "券码导出");
  if (row.status === "手动停用" && !locked) actions.push("启用");
  if (row.codeSource === "三方券" && row.status !== "已删除") actions.push("导入第三方券码");
  if (locked) actions.push("撤销提审");
  return actions;
}

function Tag({ children, tone = "default" }: { children: React.ReactNode; tone?: string }) {
  const styles: Record<string, string> = {
    default: "bg-slate-100 text-slate-700",
    blue: "bg-sky-50 text-sky-700",
    green: "bg-emerald-50 text-emerald-700",
    orange: "bg-amber-50 text-amber-700",
    red: "bg-rose-50 text-rose-700",
    gray: "bg-slate-100 text-slate-500",
    violet: "bg-violet-50 text-violet-700",
  };
  return <span className={`inline-flex rounded-full px-2 py-1 text-xs font-medium ${styles[tone]}`}>{children}</span>;
}

function Field({ label, children, wide = false }: { label: string; children: React.ReactNode; wide?: boolean }) {
  return (
    <div className={wide ? "col-span-2" : "col-span-1"}>
      <div className="mb-2 text-xs font-medium text-slate-500">{label}</div>
      {children}
    </div>
  );
}

function TextInput({
  value,
  onChange,
  placeholder,
}: {
  value: string;
  onChange: (v: string) => void;
  placeholder: string;
}) {
  return (
    <input
      value={value}
      onChange={(e) => onChange(e.target.value)}
      placeholder={placeholder}
      className="h-10 w-full rounded-xl border border-slate-200 bg-white px-3 text-sm outline-none focus:border-sky-400 focus:ring-2 focus:ring-sky-100"
    />
  );
}

function SelectInput({
  value,
  onChange,
  options,
}: {
  value: string;
  onChange: (v: string) => void;
  options: readonly string[] | string[];
}) {
  return (
    <select
      value={value}
      onChange={(e) => onChange(e.target.value)}
      className="h-10 w-full rounded-xl border border-slate-200 bg-white px-3 text-sm outline-none focus:border-sky-400 focus:ring-2 focus:ring-sky-100"
    >
      {options.map((item) => (
        <option key={item}>{item}</option>
      ))}
    </select>
  );
}

function Modal({
  title,
  children,
  onClose,
  wide = false,
}: {
  title: string;
  children: React.ReactNode;
  onClose: () => void;
  wide?: boolean;
}) {
  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/25 p-4">
      <div className={`w-full ${wide ? "max-w-[760px]" : "max-w-[520px]"} rounded-2xl bg-white shadow-2xl`}>
        <div className="flex items-center justify-between border-b border-slate-200 px-5 py-4">
          <div className="text-base font-semibold text-slate-800">{title}</div>
          <button type="button" onClick={onClose} className="text-slate-400 hover:text-slate-600">
            <X className="h-4 w-4" />
          </button>
        </div>
        {children}
      </div>
    </div>
  );
}

function OrgTreeNode({
  node,
  keyword,
  selected,
  onToggle,
  selectableNames,
  level = 0,
}: {
  node: OrgNode;
  keyword: string;
  selected: string[];
  onToggle: (name: string) => void;
  selectableNames?: Set<string>;
  level?: number;
}) {
  if (keyword && !hasOrgMatch(node, keyword)) return null;
  const checked = selected.includes(node.name);
  const selectable = selectableNames ? selectableNames.has(node.name) : true;
  return (
    <div>
      <button
        type="button"
        onClick={() => {
          if (!selectable) return;
          onToggle(node.name);
        }}
        className={`flex w-full items-center justify-between rounded-lg px-3 py-2 text-left text-sm transition ${
          checked ? "bg-sky-50 text-sky-700" : selectable ? "text-slate-700 hover:bg-slate-50" : "cursor-not-allowed text-slate-300"
        }`}
        style={{ paddingLeft: 12 + level * 18 }}
      >
        <div className="flex min-w-0 items-center gap-2">
          <Building2 className="h-3.5 w-3.5 shrink-0 text-sky-500" />
          <span className="truncate">{node.name}</span>
          <span className="rounded bg-slate-100 px-1.5 py-0.5 text-[10px] text-slate-500">{node.type}</span>
        </div>
        {checked ? <Check className="h-4 w-4 shrink-0" /> : <span className="w-4 shrink-0" />}
      </button>
      {(node.children || []).map((child) => (
        <OrgTreeNode
          key={child.id}
          node={child}
          keyword={keyword}
          selected={selected}
          onToggle={onToggle}
          selectableNames={selectableNames}
          level={level + 1}
        />
      ))}
    </div>
  );
}

function OrgPicker({
  value,
  onChange,
  placeholder,
  multiple = false,
  panelWidth = "w-[360px]",
  clearable = true,
  allowedNames,
  disabled = false,
}: {
  value: string | string[];
  onChange: (v: string | string[]) => void;
  placeholder: string;
  multiple?: boolean;
  panelWidth?: string;
  clearable?: boolean;
  allowedNames?: string[];
  disabled?: boolean;
}) {
  const ref = useRef<HTMLDivElement>(null);
  const [open, setOpen] = useState(false);
  const [keyword, setKeyword] = useState("");
  useOutsideClick(ref, () => setOpen(false));
  const selected = multiple ? (value as string[]) : value ? [value as string] : [];
  const selectableNames = allowedNames ? new Set(allowedNames) : undefined;
  const treeData = selectableNames ? pruneOrgTreeBySelectable(ORG_TREE, selectableNames) : ORG_TREE;
  const selectedItems: Array<OrgNode & { path: string }> = ORG_LIST.filter((item) => selected.includes(item.name));

  const toggle = (name: string) => {
    if (multiple) onChange(selected.includes(name) ? selected.filter((item) => item !== name) : [...selected, name]);
    else {
      onChange(name);
      setOpen(false);
    }
  };

  const clear = () => onChange(multiple ? [] : "");
  const removeItem = (name: string, event: React.MouseEvent) => {
    event.stopPropagation();
    if (multiple) onChange(selected.filter((item) => item !== name));
    else onChange("");
  };

  return (
    <div className="relative" ref={ref}>
      <button
        type="button"
        disabled={disabled}
        onClick={() => setOpen((v) => !v)}
        className={`flex h-10 w-full items-center justify-between rounded-xl border border-slate-200 bg-white px-3 text-left text-sm outline-none transition hover:border-slate-300 ${
          open ? "border-sky-400 ring-2 ring-sky-100" : ""
        } ${disabled ? "cursor-not-allowed bg-slate-50 text-slate-400" : ""}`}
      >
        <div className="flex min-w-0 flex-1 items-center gap-2 overflow-hidden">
          <FolderTree className="h-4 w-4 shrink-0 text-slate-400" />
          {selectedItems.length === 0 ? (
            <span className="truncate text-slate-400">{placeholder}</span>
          ) : multiple ? (
            <div className="flex min-w-0 items-center gap-1">
              <span className="inline-flex max-w-[120px] items-center gap-1 rounded-lg bg-sky-50 px-2 py-1 text-xs text-sky-700">
                <span className="truncate">{selectedItems[0].name}</span>
                <span onClick={(e) => removeItem(selectedItems[0].name, e)} className="cursor-pointer">
                  <X className="h-3 w-3" />
                </span>
              </span>
              {selectedItems.length > 1 ? <span className="text-sm font-medium text-slate-500">+{selectedItems.length - 1}</span> : null}
            </div>
          ) : (
            <span className="truncate text-slate-700">{selectedItems[0]?.name}</span>
          )}
        </div>
        <div className="ml-2 flex shrink-0 items-center gap-1">
          {clearable && selectedItems.length > 0 && !disabled ? (
            <span
              onClick={(e) => removeItem(selectedItems[0].name, e)}
              className="inline-flex h-5 w-5 items-center justify-center rounded-md text-slate-400 transition hover:bg-slate-100 hover:text-slate-600"
            >
              <X className="h-3.5 w-3.5" />
            </span>
          ) : null}
          <ChevronDown className="h-4 w-4 text-slate-400" />
        </div>
      </button>
      {open ? (
        <div className={`absolute left-0 top-[46px] z-30 rounded-2xl border border-slate-200 bg-white shadow-xl ${panelWidth}`}>
          <div className="border-b border-slate-100 p-3">
            <div className="mb-2 text-sm font-medium text-slate-800">组织架构</div>
            <TextInput value={keyword} onChange={setKeyword} placeholder="请输入组织名称" />
          </div>
          <div className="max-h-[340px] overflow-y-auto p-2">
            {treeData.length === 0 ? (
              <div className="rounded-lg border border-dashed border-slate-200 px-3 py-6 text-center text-xs text-slate-400">
                暂无可选组织节点
              </div>
            ) : (
              treeData.map((node) => (
                <OrgTreeNode
                  key={node.id}
                  node={node}
                  keyword={keyword}
                  selected={selected}
                  onToggle={toggle}
                  selectableNames={selectableNames}
                />
              ))
            )}
          </div>
          <div className="flex items-center justify-between border-t border-slate-100 px-3 py-2 text-xs text-slate-500">
            <span>
              {multiple
                ? `已选 ${selectedItems.length} 个组织节点`
                : selectedItems.length > 0
                  ? `已选择：${selectedItems[0].name}`
                  : "未选择组织节点"}
            </span>
            <div className="flex items-center gap-2">
              <button type="button" onClick={clear} disabled={disabled} className="rounded-lg px-3 py-1.5 enabled:hover:bg-slate-50 disabled:text-slate-300">
                清空
              </button>
              <button
                type="button"
                onClick={() => setOpen(false)}
                className="rounded-lg bg-sky-500 px-3 py-1.5 text-white hover:bg-sky-600"
              >
                确定
              </button>
            </div>
          </div>
        </div>
      ) : null}
    </div>
  );
}

function OrgDetailModal({ state, onClose }: { state: OrgDetailState; onClose: () => void }) {
  if (!state) return null;
  const items: Array<OrgNode & { path: string }> = state.names
    .map((name) => ORG_MAP[name] as (OrgNode & { path: string }) | undefined)
    .filter((item): item is OrgNode & { path: string } => Boolean(item));
  return (
    <Modal title={state.title} onClose={onClose}>
      <div className="max-h-[420px] overflow-y-auto p-5">
        {items.length === 0 ? (
          <div className="rounded-xl border border-dashed border-slate-200 bg-slate-50 px-4 py-8 text-center text-sm text-slate-500">
            暂无组织架构节点
          </div>
        ) : (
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
        )}
      </div>
      <div className="flex justify-end border-t border-slate-100 px-5 py-4">
        <button
          type="button"
          onClick={onClose}
          className="rounded-lg bg-sky-500 px-4 py-2 text-sm text-white hover:bg-sky-600"
        >
          我知道了
        </button>
      </div>
    </Modal>
  );
}

function DetailModal({
  state,
  actions,
  onClose,
}: {
  state: DetailState;
  actions: ActionKey[];
  onClose: () => void;
}) {
  if (!state) return null;
  const { row, mode, source } = state;
  return (
    <Modal title={mode === "edit" ? "编辑券模板" : `查看券模板配置${source ? `（${source}）` : ""}`} onClose={onClose} wide>
      <div className="grid gap-4 p-5 md:grid-cols-2">
        <div className="rounded-xl bg-slate-50 p-4">
          <div className="mb-3 text-sm font-medium text-slate-700">当前状态</div>
          <div className="flex flex-wrap gap-2">
            <Tag tone={statusTone(row.status)}>{row.status}</Tag>
            <Tag tone={draftTone(row.hasDraft)}>{row.hasDraft}</Tag>
            <Tag tone={approvalTone(row.approval)}>{row.approval}</Tag>
          </div>
          <div className="mt-4 space-y-2 text-sm text-slate-600">
            <div>券码来源：{row.codeSource}</div>
            <div>三方名称：{row.thirdParty}</div>
            <div>券模板有效期：{row.templateValidity}</div>
            <div>
              总库存 / 可用库存：{row.totalStock} / {row.availableStock}
            </div>
          </div>
        </div>
        <div className="rounded-xl bg-slate-50 p-4">
          <div className="mb-3 text-sm font-medium text-slate-700">当前可操作项</div>
          <div className="flex flex-wrap gap-2">
            {actions.map((item) => (
              <span key={item} className="rounded-full bg-white px-2.5 py-1 text-xs text-slate-700 ring-1 ring-slate-200">
                {item}
              </span>
            ))}
          </div>
          <div className="mt-4 text-sm text-slate-600">
            {mode === "edit"
              ? row.hasDraft === "是"
                ? "有草稿时直接进入草稿数据进行编辑。"
                : "无草稿时基于线上配置生成草稿后再编辑。"
              : `当前查看的是${source || "线上配置"}。`}
          </div>
        </div>
      </div>
      <div className="flex justify-end border-t border-slate-100 px-5 py-4">
        <button
          type="button"
          onClick={onClose}
          className="rounded-lg bg-sky-500 px-4 py-2 text-sm text-white hover:bg-sky-600"
        >
          关闭
        </button>
      </div>
    </Modal>
  );
}

function ViewChoiceModal({
  state,
  onChoose,
  onClose,
}: {
  state: ViewChoiceState;
  onChoose: (v: ConfigSource) => void;
  onClose: () => void;
}) {
  if (!state) return null;
  return (
    <Modal title="选择查看内容" onClose={onClose}>
      <div className="p-5 text-sm text-slate-600">当前模板同时存在线上配置与草稿配置，请选择要查看的配置。</div>
      <div className="flex justify-end gap-2 border-t border-slate-100 px-5 py-4">
        <button
          type="button"
          onClick={() => onChoose("线上配置")}
          className="rounded bg-slate-100 px-4 py-2 text-sm text-slate-700 hover:bg-slate-200"
        >
          查看线上配置
        </button>
        <button
          type="button"
          onClick={() => onChoose("草稿配置")}
          className="rounded bg-sky-500 px-4 py-2 text-sm text-white hover:bg-sky-600"
        >
          查看草稿配置
        </button>
      </div>
    </Modal>
  );
}

function ExportModal({
  state,
  onClose,
  onSubmit,
}: {
  state: ExportState;
  onClose: () => void;
  onSubmit: (count: number) => void;
}) {
  const [count, setCount] = useState("");
  if (!state) return null;
  const invalid = !count || Number(count) <= 0 || Number(count) > state.row.availableStock;
  return (
    <Modal title="券码导出" onClose={onClose}>
      <div className="p-5">
        <div className="rounded-xl bg-slate-50 p-4 text-sm text-slate-700">
          <div>券模板名称：{state.row.name}</div>
          <div className="mt-1">当前可用库存：{state.row.availableStock}</div>
        </div>
        <div className="mt-4">
          <div className="mb-2 text-xs font-medium text-slate-500">需导出券码数量</div>
          <TextInput value={count} onChange={(v) => setCount(v.replace(/[^0-9]/g, ""))} placeholder="请输入导出数量" />
          {count && Number(count) > state.row.availableStock ? (
            <div className="mt-2 text-xs text-rose-500">导出数量不可大于当前可用库存</div>
          ) : null}
        </div>
      </div>
      <div className="flex justify-end gap-2 border-t border-slate-100 px-5 py-4">
        <button
          type="button"
          onClick={onClose}
          className="rounded bg-slate-100 px-4 py-2 text-sm text-slate-700 hover:bg-slate-200"
        >
          取消
        </button>
        <button
          type="button"
          disabled={invalid}
          onClick={() => onSubmit(Number(count))}
          className={`rounded px-4 py-2 text-sm text-white ${invalid ? "bg-sky-200" : "bg-sky-500 hover:bg-sky-600"}`}
        >
          确认导出
        </button>
      </div>
    </Modal>
  );
}

function ImportModal({
  state,
  onClose,
  onFileChange,
  onSubmit,
}: {
  state: ImportState;
  onClose: () => void;
  onFileChange: (name: string) => void;
  onSubmit: () => void;
}) {
  if (!state) return null;
  return (
    <Modal title="导入第三方券码" onClose={onClose}>
      <div className="p-5">
        <div className="mb-4 text-sm text-slate-700">券模板名称：{state.row.name}</div>
        <div className="text-sm text-slate-500">
          券码最大长度为32位，支持数字与字母。注：使用字母可能导致扫码设备识别率降低
        </div>
        <div className="mt-8 flex items-center justify-between gap-4">
          <label className="inline-flex cursor-pointer items-center rounded-full bg-sky-500 px-6 py-3 text-sm font-medium text-white hover:bg-sky-600">
            上传文件
            <input
              type="file"
              accept=".xlsx,.xls,.csv"
              className="hidden"
              onChange={(e) => {
                const file = e.target.files?.[0];
                if (file) onFileChange(file.name);
              }}
            />
          </label>
          <button type="button" className="text-sm text-sky-600 hover:text-sky-700">
            下载模板
          </button>
        </div>
        {state.fileName ? (
          <div className="mt-6 rounded-xl bg-slate-50 p-4">
            <div className="text-sm text-slate-700">已选择文件：{state.fileName}</div>
            <div className="mt-3 flex justify-end">
              <button type="button" onClick={onSubmit} className="rounded bg-sky-500 px-4 py-2 text-sm text-white hover:bg-sky-600">
                确认导入
              </button>
            </div>
          </div>
        ) : null}
      </div>
    </Modal>
  );
}

function ConfirmModal({
  state,
  onClose,
  onConfirm,
}: {
  state: ConfirmState;
  onClose: () => void;
  onConfirm: () => void;
}) {
  if (!state) return null;
  const text: Record<ConfirmAction, string> = {
    撤销提审: `确认撤销“${state.row.name}”的提审吗？撤销后审核状态将变更为“待提交审核”。`,
    删除券模板: `确认删除“${state.row.name}”吗？删除后券模板状态将变更为“已删除”。`,
    删除草稿: `确认删除“${state.row.name}”的草稿吗？`,
  };
  return (
    <Modal title={state.action} onClose={onClose}>
      <div className="p-5 text-sm text-slate-600">{text[state.action]}</div>
      <div className="flex justify-end gap-2 border-t border-slate-100 px-5 py-4">
        <button
          type="button"
          onClick={onClose}
          className="rounded bg-slate-100 px-4 py-2 text-sm text-slate-700 hover:bg-slate-200"
        >
          取消
        </button>
        <button
          type="button"
          onClick={onConfirm}
          className="rounded bg-sky-500 px-4 py-2 text-sm text-white hover:bg-sky-600"
        >
          确认
        </button>
      </div>
    </Modal>
  );
}

function StockModal({
  state,
  onClose,
  onSubmit,
}: {
  state: StockState;
  onClose: () => void;
  onSubmit: (mode: "increase" | "decrease", amount: number) => void;
}) {
  const [mode, setMode] = useState<"increase" | "decrease">("decrease");
  const [amount, setAmount] = useState("");
  if (!state) return null;
  const invalid =
    !amount || Number(amount) <= 0 || (mode === "decrease" && Number(amount) > state.row.availableStock);
  return (
    <Modal title="更新库存" onClose={onClose}>
      <div className="p-5">
        <div className="mb-4 rounded-xl bg-slate-50 p-4 text-sm text-slate-700">
          <div>券编号：{state.row.id}</div>
          <div className="mt-1">券名称：{state.row.name}</div>
          <div className="mt-1">
            总库存 / 可用库存：{state.row.totalStock} / {state.row.availableStock}
          </div>
        </div>
        <div className="flex items-center gap-6 text-sm text-slate-700">
          <label className="inline-flex items-center gap-2">
            <input type="radio" checked={mode === "increase"} onChange={() => setMode("increase")} />
            增加
          </label>
          <label className="inline-flex items-center gap-2">
            <input type="radio" checked={mode === "decrease"} onChange={() => setMode("decrease")} />
            减少
          </label>
        </div>
        <div className="mt-3">
          <TextInput value={amount} onChange={(v) => setAmount(v.replace(/[^0-9]/g, ""))} placeholder="大于0的整数" />
          {mode === "decrease" && amount && Number(amount) > state.row.availableStock ? (
            <div className="mt-2 text-xs text-rose-500">减少数量不可大于当前可用库存</div>
          ) : null}
        </div>
      </div>
      <div className="flex justify-end gap-2 border-t border-slate-100 px-5 py-4">
        <button
          type="button"
          onClick={onClose}
          className="rounded bg-slate-100 px-4 py-2 text-sm text-slate-700 hover:bg-slate-200"
        >
          取消
        </button>
        <button
          type="button"
          disabled={invalid}
          onClick={() => onSubmit(mode, Number(amount))}
          className={`rounded px-4 py-2 text-sm text-white ${invalid ? "bg-sky-200" : "bg-sky-500 hover:bg-sky-600"}`}
        >
          确认
        </button>
      </div>
    </Modal>
  );
}

function CreateCouponModal({
  open,
  value,
  onChange,
  onClose,
  onConfirm,
}: {
  open: boolean;
  value: CouponType;
  onChange: (v: CouponType) => void;
  onClose: () => void;
  onConfirm: () => void;
}) {
  if (!open) return null;
  return (
    <Modal title="新增券" onClose={onClose}>
      <div className="p-5">
        <div className="mb-5 text-sm font-medium text-slate-800">选择你要创建的卡券类型</div>
        <div className="space-y-4">
          {CREATE_TYPES.map((item) => (
            <label key={item.value} className="flex cursor-pointer items-start gap-3">
              <input type="radio" checked={value === item.value} onChange={() => onChange(item.value)} name="coupon-type" className="mt-1" />
              <div>
                <div className="text-base font-semibold text-slate-800">{item.value}</div>
                <div className="mt-1 text-sm text-slate-500">{item.desc}</div>
              </div>
            </label>
          ))}
        </div>
      </div>
      <div className="flex justify-end gap-2 border-t border-slate-100 px-5 py-4">
        <button
          type="button"
          onClick={onClose}
          className="rounded border border-slate-200 bg-white px-4 py-2 text-sm text-slate-700 hover:bg-slate-50"
        >
          取消
        </button>
        <button
          type="button"
          onClick={onConfirm}
          className="rounded bg-sky-500 px-4 py-2 text-sm text-white hover:bg-sky-600"
        >
          确认
        </button>
      </div>
    </Modal>
  );
}

function ActionButton({ action, onClick }: { action: ActionKey; onClick: () => void }) {
  const icons: Record<ActionKey, React.ComponentType<any>> = {
    查看: Eye,
    编辑: Pencil,
    删除券模板: Trash2,
    删除草稿: Trash2,
    复制: Copy,
    停用: PauseCircle,
    启用: PlayCircle,
    券码导出: FileDown,
    导入第三方券码: Upload,
    撤销提审: RotateCcw,
  };
  const Icon = icons[action];
  return (
    <button type="button" onClick={onClick} className="inline-flex items-center gap-1 hover:text-sky-700">
      <Icon className="h-3.5 w-3.5" />
      {action}
    </button>
  );
}

function PaginationControls({ pages = [1, 2, 3, 4, 5] }: { pages?: number[] }) {
  return (
    <div className="flex flex-wrap items-center justify-end gap-4 px-5 py-4">
      <div className="flex flex-wrap items-center gap-3 text-sm text-slate-600">
        <button type="button" className="rounded-xl border border-slate-200 px-3 py-2 hover:bg-slate-50">
          上一页
        </button>
        <div className="flex items-center gap-2">
          {pages.map((page) => (
            <button
              key={page}
              type="button"
              className={`h-9 w-9 rounded-xl ${page === 1 ? "bg-sky-500 text-white" : "border border-slate-200 hover:bg-slate-50"}`}
            >
              {page}
            </button>
          ))}
        </div>
        <button type="button" className="rounded-xl border border-slate-200 px-3 py-2 hover:bg-slate-50">
          下一页
        </button>
        <select className="h-9 rounded-xl border border-slate-200 px-3">
          <option>20条/页</option>
          <option>50条/页</option>
          <option>100条/页</option>
        </select>
      </div>
    </div>
  );
}

export default function CouponTemplateInteractionsPreview() {
  const [expand, setExpand] = useState(true);
  const [onlyAvailable, setOnlyAvailable] = useState(false);
  const [filters, setFilters] = useState<FilterState>(DEFAULT_FILTERS);
  const [rows, setRows] = useState<CouponRow[]>(ROWS_SEED);
  const [detail, setDetail] = useState<DetailState>(null);
  const [viewChoice, setViewChoice] = useState<ViewChoiceState>(null);
  const [exportState, setExportState] = useState<ExportState>(null);
  const [importState, setImportState] = useState<ImportState>(null);
  const [confirmState, setConfirmState] = useState<ConfirmState>(null);
  const [stockState, setStockState] = useState<StockState>(null);
  const [orgDetail, setOrgDetail] = useState<OrgDetailState>(null);
  const [createOpen, setCreateOpen] = useState(false);
  const [createPageOpen, setCreatePageOpen] = useState(false);
  const [createType, setCreateType] = useState<CouponType>("代金券");
  const [createStep, setCreateStep] = useState<CreateStep>(1);
  const [createForm, setCreateForm] = useState<CreateVoucherForm>(() =>
    createInitialForm(ACCOUNT_LINKED_ORG_NAMES, CURRENT_CONTEXT_ORG_NAME),
  );
  const [, setNotice] = useState("");

  const setFilter = <K extends keyof FilterState>(key: K, value: FilterState[K]) =>
    setFilters((prev) => ({ ...prev, [key]: value }));
  const setCreateField = <K extends keyof CreateVoucherForm>(key: K, value: CreateVoucherForm[K]) =>
    setCreateForm((prev) => ({ ...prev, [key]: value }));
  const setCreateCreator = (nextCreator: string) =>
    setCreateForm((prev) => {
      const currentCreator = prev.creator;
      const shouldUpdateIssuer = prev.issuer.length === 0 || (prev.issuer.length === 1 && prev.issuer[0] === currentCreator);
      const shouldUpdateVerifier = prev.verifier.length === 0 || (prev.verifier.length === 1 && prev.verifier[0] === currentCreator);
      return {
        ...prev,
        creator: nextCreator,
        issuer: shouldUpdateIssuer ? (nextCreator ? [nextCreator] : []) : prev.issuer,
        verifier: shouldUpdateVerifier ? (nextCreator ? [nextCreator] : []) : prev.verifier,
      };
    });
  const updateRow = (id: string, patch: Partial<CouponRow>) =>
    setRows((prev) =>
      prev.map((row) =>
        row.id === id ? { ...row, ...patch, updatedAt: "2026-04-02 14:30:00", updatedBy: "mc_preview" } : row,
      ),
    );
  const visibleRows = useMemo(() => {
    const sourceRows = onlyAvailable ? rows.filter((row) => row.availableStock > 0) : rows;
    return sourceRows.filter((row) => {
      const matchTemplateId = !filters.templateId || row.id.toLowerCase().includes(filters.templateId.toLowerCase());
      const matchCouponName = !filters.couponName || row.name.toLowerCase().includes(filters.couponName.toLowerCase());
      const matchType = filters.type === "全部" || row.type === filters.type;
      const matchStatus = filters.status === "全部" || row.status === filters.status;
      const matchHasDraft = filters.hasDraft === "全部" || row.hasDraft === filters.hasDraft;
      const matchApproval = filters.approval === "全部" || row.approval === filters.approval;
      const matchCodeSource = filters.codeSource === "全部" || row.codeSource === filters.codeSource;
      const matchTransfer = filters.transfer === "全部" || row.transfer === filters.transfer;
      const matchCreator = !filters.creator || row.creator === filters.creator;
      const matchIssuer = !filters.issuer || row.issuerNames.includes(filters.issuer);
      const matchVerifier = !filters.verifier || row.verifierNames.includes(filters.verifier);
      const matchThirdParty = !filters.thirdParty || row.thirdParty.includes(filters.thirdParty);
      return (
        matchTemplateId &&
        matchCouponName &&
        matchType &&
        matchStatus &&
        matchHasDraft &&
        matchApproval &&
        matchCodeSource &&
        matchTransfer &&
        matchCreator &&
        matchIssuer &&
        matchVerifier &&
        matchThirdParty
      );
    });
  }, [filters, onlyAvailable, rows]);

  const handleAction = (row: CouponRow, action: ActionKey) => {
    if (action === "查看") {
      if (row.hasDraft === "是") return void setViewChoice({ row });
      setDetail({ row, mode: "view", source: "线上配置" });
      setNotice(`已打开 ${row.name} 的线上配置`);
      return;
    }
    if (action === "编辑") {
      const nextRow =
        row.hasDraft === "否" ? { ...row, hasDraft: "是" as DraftFlag, approval: "待提交审核" as ApprovalStatus } : row;
      if (row.hasDraft === "否") updateRow(row.id, { hasDraft: "是", approval: "待提交审核" });
      setDetail({ row: nextRow, mode: "edit" });
      setNotice(row.hasDraft === "是" ? `已进入 ${row.name} 的草稿编辑态` : `已基于线上配置为 ${row.name} 生成草稿并进入编辑态`);
      return;
    }
    if (action === "删除券模板" || action === "删除草稿" || action === "撤销提审") {
      setConfirmState({ row, action });
      return;
    }
    if (action === "复制") {
      const copy: CouponRow = {
        ...row,
        id: `COPY${Math.random().toString(36).slice(2, 7).toUpperCase()}`,
        name: `${row.name}-副本`,
        status: "待激活",
        hasDraft: "是",
        approval: "待提交审核",
        createdAt: "2026-04-02 14:40:00",
        updatedAt: "2026-04-02 14:40:00",
        updatedBy: "mc_preview",
      };
      setRows((prev) => [copy, ...prev]);
      setNotice(`已复制 ${row.name} 的线上生效配置生成副本`);
      return;
    }
    if (action === "停用") return void (updateRow(row.id, { status: "手动停用" }), setNotice(`已将 ${row.name} 手动停用`));
    if (action === "启用") return void (updateRow(row.id, { status: "已激活" }), setNotice(`已将 ${row.name} 手动启用`));
    if (action === "券码导出") return void setExportState({ row });
    if (action === "导入第三方券码") return void setImportState({ row });
  };

  const submitStock = (mode: "increase" | "decrease", amount: number) => {
    if (!stockState) return;
    const delta = mode === "increase" ? amount : -amount;
    updateRow(stockState.row.id, {
      totalStock: stockState.row.totalStock + delta,
      availableStock: stockState.row.availableStock + delta,
    });
    setNotice(`${stockState.row.name} 库存已更新`);
    setStockState(null);
  };

  const submitExport = (count: number) => {
    if (!exportState) return;
    setNotice(`已按 ${count} 张触发“${exportState.row.name}”的券码导出`);
    setExportState(null);
  };

  const submitImport = () => {
    if (!importState) return;
    updateRow(importState.row.id, {
      totalStock: importState.row.totalStock + 100,
      availableStock: importState.row.availableStock + 100,
    });
    setNotice(`已为 ${importState.row.name} 导入第三方券码文件：${importState.fileName || "未命名文件"}`);
    setImportState(null);
  };

  const confirmAction = () => {
    if (!confirmState) return;
    if (confirmState.action === "撤销提审") {
      updateRow(confirmState.row.id, { approval: "待提交审核" });
      setNotice(`已撤销 ${confirmState.row.name} 的提审`);
    }
    if (confirmState.action === "删除券模板") {
      updateRow(confirmState.row.id, { status: "已删除", hasDraft: "否" });
      setNotice(`已删除 ${confirmState.row.name}`);
    }
    if (confirmState.action === "删除草稿") {
      updateRow(confirmState.row.id, { hasDraft: "否", approval: "审核通过" });
      setNotice(`已删除 ${confirmState.row.name} 的未生效草稿`);
    }
    setConfirmState(null);
  };

  const handleCreateSubmit = () => {
    const timestamp = Date.now().toString().slice(-8);
    const creator = createForm.creator || "CRM演示集团-测试";
    const issuerNames = createForm.issuer.length > 0 ? createForm.issuer : ["演示项目B"];
    const verifierNames = createForm.verifier.length > 0 ? createForm.verifier : ["演示项目B / 会员中心"];
    const conditionAmount = createForm.conditionAmount || "0";
    const discountAmount = createForm.discountAmount || "0";
    const templateStart = createForm.templateStart || "2026-04-07";
    const templateEnd = createForm.templateEnd || "2026-12-31";
    const codeValidity =
      createForm.validityMode === "fixed"
        ? `${createForm.fixedStartDate || "开始时间"} ${createForm.fixedStartTime} 至 ${createForm.fixedEndDate || "结束时间"} ${createForm.fixedEndTime}`
        : createForm.validityMode === "afterReceiveRange"
          ? `发放后${createForm.afterReceiveStartDay}${createForm.afterReceiveStartTime}至${createForm.afterReceiveEndDay}${createForm.afterReceiveEndTime}`
          : `发放后立即生效，生效后${createForm.afterReceiveCycleUnit}有效`;
    const stock = createForm.thirdPartyCodeEnabled ? 0 : Number(createForm.stock || "0");

    const newRow: CouponRow = {
      id: `QM${timestamp}`,
      type: createType,
      name: createForm.name || `${createType}新模板`,
      status: "待激活",
      hasDraft: "是",
      approval: "待提交审核",
      templateValidity: `${templateStart} 至 ${templateEnd}`,
      codeSource: "内部券",
      thirdParty: "-",
      benefit: `满${conditionAmount}减${discountAmount}`,
      condition: conditionAmount === "0" ? "任意金额可用" : `单笔满${conditionAmount}可用`,
      unitCost: createForm.unitCost || "0.00",
      unitSubsidy: createForm.unitSubsidy || "0.00",
      codeValidity,
      totalStock: stock,
      availableStock: stock,
      creator,
      issuerNames,
      verifierNames,
      transfer: createForm.transferEnabled ? "允许转赠" : "不可转赠",
      createdAt: "2026-04-07 11:00:00",
      updatedAt: "2026-04-07 11:00:00",
      updatedBy: "mc_preview",
    };

    setRows((prev) => [newRow, ...prev]);
    setNotice(`已完成新增：${newRow.name}（${createType}），并生成草稿待提交审核。`);
    setCreatePageOpen(false);
    setCreateStep(1);
    setCreateForm(createInitialForm(ACCOUNT_LINKED_ORG_NAMES, CURRENT_CONTEXT_ORG_NAME));
  };

  if (createPageOpen) {
    return (
      <React.Suspense
        fallback={
          <div className="min-h-screen bg-slate-50 text-slate-900">
            <div className="mx-auto max-w-[1400px] p-6">
              <div className="rounded-2xl border border-slate-200 bg-white p-8 text-sm text-slate-500 shadow-sm">
                正在加载新增券配置页...
              </div>
            </div>
          </div>
        }
      >
        <LazyCreateVoucherPage
          type={createType}
          step={createStep}
          form={createForm}
          onStepChange={setCreateStep}
          onCreatorChange={setCreateCreator}
          onFormChange={setCreateField}
          onCancel={() => {
            setCreatePageOpen(false);
            setCreateStep(1);
          }}
          onSaveDraft={() => {
            setNotice(`已保存${createType}创建草稿（未提交）。`);
          }}
          onSubmit={handleCreateSubmit}
          linkedOrgNames={ACCOUNT_LINKED_ORG_NAMES}
          orgTree={ORG_TREE}
        />
      </React.Suspense>
    );
  }

  return (
    <div className="min-h-screen bg-slate-50 text-slate-900">
      <div className="mx-auto max-w-[1800px] p-6">
        <div className="mb-4 flex items-center justify-between">
          <h1 className="text-2xl font-semibold tracking-tight">券模板列表</h1>
          <button
            type="button"
            onClick={() => setCreateOpen(true)}
            className="inline-flex h-10 items-center gap-2 rounded-2xl bg-sky-500 px-4 text-sm font-medium text-white shadow-sm hover:bg-sky-600"
          >
            <Plus className="h-4 w-4" /> 新增券
          </button>
        </div>
        <div className="mb-5 rounded-[24px] border border-slate-200 bg-white p-5 shadow-sm">
          <div className="mb-4 flex items-center justify-between">
            <div className="flex items-center gap-2 text-sm font-medium text-slate-700">
              <SlidersHorizontal className="h-4 w-4" /> 筛选条件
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

          <div className="grid grid-cols-4 gap-4 xl:grid-cols-6">
            <Field label="券模板编号">
              <TextInput value={filters.templateId} onChange={(v) => setFilter("templateId", v)} placeholder="请输入券模板编号" />
            </Field>
            <Field label="券名称">
              <TextInput value={filters.couponName} onChange={(v) => setFilter("couponName", v)} placeholder="请输入券名称" />
            </Field>
            <Field label="券类型">
              <SelectInput value={filters.type} onChange={(v) => setFilter("type", v)} options={SELECTS.type} />
            </Field>
            <Field label="券模板状态">
              <SelectInput value={filters.status} onChange={(v) => setFilter("status", v)} options={SELECTS.status} />
            </Field>
            <Field label="是否存在草稿">
              <SelectInput value={filters.hasDraft} onChange={(v) => setFilter("hasDraft", v)} options={SELECTS.hasDraft} />
            </Field>
            <Field label="券审批状态">
              <SelectInput value={filters.approval} onChange={(v) => setFilter("approval", v)} options={SELECTS.approval} />
            </Field>
            <Field label="券码来源">
              <SelectInput value={filters.codeSource} onChange={(v) => setFilter("codeSource", v)} options={SELECTS.codeSource} />
            </Field>
            {expand ? (
              <>
                <Field label="转赠功能状态">
                  <SelectInput value={filters.transfer} onChange={(v) => setFilter("transfer", v)} options={SELECTS.transfer} />
                </Field>
                <Field label="创建主体类型">
                  <SelectInput value={SELECTS.nodeType[0]} onChange={() => undefined} options={SELECTS.nodeType} />
                </Field>
                <Field label="创建主体">
                  <OrgPicker value={filters.creator} onChange={(v) => setFilter("creator", String(v))} placeholder="请选择创建主体" />
                </Field>
                <Field label="券可发放方">
                  <OrgPicker
                    panelWidth="w-[400px]"
                    value={filters.issuer}
                    onChange={(v) => setFilter("issuer", String(v))}
                    placeholder="请选择发放方"
                  />
                </Field>
                <Field label="券可核销方">
                  <OrgPicker
                    panelWidth="w-[400px]"
                    value={filters.verifier}
                    onChange={(v) => setFilter("verifier", String(v))}
                    placeholder="请选择核销方"
                  />
                </Field>
                <Field label="三方名称">
                  <TextInput value={filters.thirdParty} onChange={(v) => setFilter("thirdParty", v)} placeholder="请输入三方名称" />
                </Field>
                <Field label="创建时间" wide>
                  <div className="flex items-center gap-2">
                    <TextInput value="" onChange={() => undefined} placeholder="开始时间" />
                    <span className="text-slate-400">至</span>
                    <TextInput value="" onChange={() => undefined} placeholder="结束时间" />
                  </div>
                </Field>
                <Field label="最后修改时间" wide>
                  <div className="flex items-center gap-2">
                    <TextInput value="" onChange={() => undefined} placeholder="开始时间" />
                    <span className="text-slate-400">至</span>
                    <TextInput value="" onChange={() => undefined} placeholder="结束时间" />
                  </div>
                </Field>
              </>
            ) : null}
          </div>

          <div className="mt-5 flex flex-wrap items-center gap-3">
            <button
              type="button"
              className="inline-flex h-10 items-center gap-2 rounded-2xl bg-sky-500 px-4 text-sm font-medium text-white shadow-sm hover:bg-sky-600"
            >
              <Search className="h-4 w-4" /> 查询
            </button>
            <button
              type="button"
              onClick={() => setFilters(DEFAULT_FILTERS)}
              className="inline-flex h-10 items-center gap-2 rounded-2xl border border-slate-200 bg-white px-4 text-sm font-medium text-slate-700 shadow-sm hover:border-slate-300 hover:bg-slate-50"
            >
              <RefreshCcw className="h-4 w-4" /> 重置
            </button>
            <button
              type="button"
              onClick={() => setOnlyAvailable((v) => !v)}
              className={`inline-flex h-10 items-center rounded-2xl px-4 text-sm font-medium shadow-sm ${
                onlyAvailable
                  ? "bg-sky-50 text-sky-700 ring-1 ring-sky-200"
                  : "border border-slate-200 bg-white text-slate-700 hover:border-slate-300 hover:bg-slate-50"
              }`}
            >
              只看有可用库存的券模板
            </button>
          </div>
        </div>

        <div className="rounded-[24px] border border-slate-200 bg-white shadow-sm">
          <div className="border-b border-slate-100 px-5 py-4 text-sm text-slate-500">
            共 <span className="font-semibold text-slate-900">{visibleRows.length}</span> 条数据
          </div>
          <div className="overflow-x-auto">
            <table className="min-w-[2320px] border-collapse text-sm">
              <thead className="bg-slate-50 text-slate-600">
                <tr>
                  {[
                    "券模板编号",
                    "券类型",
                    "券名称",
                    "券模板状态",
                    "是否存在草稿",
                    "券审批状态",
                    "券模板有效期",
                    "券码来源",
                    "三方名",
                    "优惠内容",
                    "抵扣条件",
                    "单张成本（元）",
                    "单张补贴（元）",
                    "券码有效期",
                    "总库存",
                    "可用库存",
                    "创建主体类型",
                    "券创建方",
                    "券可发放方",
                    "券可核销方",
                    "转赠功能状态",
                    "创建时间",
                    "最后修改",
                    "操作",
                  ].map((title) => (
                    <th key={title} className="whitespace-nowrap border-b border-r border-slate-200 px-3 py-3 text-left font-medium">
                      {title}
                    </th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {visibleRows.map((row) => (
                  <tr key={row.id} className="odd:bg-white even:bg-slate-50/40 hover:bg-sky-50/40">
                    <td className="border-b border-r border-slate-200 px-3 py-3 font-medium text-slate-800">{row.id}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.type}</td>
                    <td className="whitespace-nowrap border-b border-r border-slate-200 px-3 py-3">{row.name}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">
                      <Tag tone={statusTone(row.status)}>{row.status}</Tag>
                    </td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">
                      <Tag tone={draftTone(row.hasDraft)}>{row.hasDraft}</Tag>
                    </td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">
                      <Tag tone={approvalTone(row.approval)}>{row.approval}</Tag>
                    </td>
                    <td className="whitespace-nowrap border-b border-r border-slate-200 px-3 py-3">{row.templateValidity}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.codeSource}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.thirdParty}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.benefit}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.condition}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.unitCost}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.unitSubsidy}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.codeValidity}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.totalStock}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3 font-medium text-slate-800">
                      {canEditStock(row) ? (
                        <button
                          type="button"
                          onClick={() => setStockState({ row })}
                          className="inline-flex items-center gap-1 rounded-lg px-1.5 py-1 text-slate-800 hover:bg-sky-50 hover:text-sky-700"
                        >
                          <span>{row.availableStock}</span>
                          <Pencil className="h-3.5 w-3.5" />
                        </button>
                      ) : (
                        <span>{row.availableStock}</span>
                      )}
                    </td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{getOrgTypeByPath(row.creator)}</td>
                    <td className="whitespace-nowrap border-b border-r border-slate-200 px-3 py-3">{row.creator}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">
                      <button
                        type="button"
                        onClick={() => setOrgDetail({ title: `券可发放方 - ${row.name}`, names: row.issuerNames })}
                        className="text-sky-600 hover:text-sky-700"
                      >
                        查看
                      </button>
                    </td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">
                      <button
                        type="button"
                        onClick={() => setOrgDetail({ title: `券可核销方 - ${row.name}`, names: row.verifierNames })}
                        className="text-sky-600 hover:text-sky-700"
                      >
                        查看
                      </button>
                    </td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.transfer}</td>
                    <td className="whitespace-nowrap border-b border-r border-slate-200 px-3 py-3">{row.createdAt}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">
                      <div className="whitespace-nowrap text-slate-700">{row.updatedAt}</div>
                      <div className="mt-1 text-xs text-slate-500">{row.updatedBy}</div>
                    </td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">
                      <div className="flex flex-wrap gap-x-3 gap-y-1 whitespace-nowrap text-sky-600">
                        {getActions(row).map((action) => (
                          <ActionButton key={action} action={action} onClick={() => handleAction(row, action)} />
                        ))}
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
          <PaginationControls />
        </div>

        <DetailModal state={detail} actions={detail ? getActions(detail.row) : []} onClose={() => setDetail(null)} />
        <ViewChoiceModal
          state={viewChoice}
          onClose={() => setViewChoice(null)}
          onChoose={(source) => {
            if (!viewChoice) return;
            setDetail({ row: viewChoice.row, mode: "view", source });
            setNotice(`已打开 ${viewChoice.row.name} 的${source}`);
            setViewChoice(null);
          }}
        />
        <ExportModal state={exportState} onClose={() => setExportState(null)} onSubmit={submitExport} />
        <ImportModal
          state={importState}
          onClose={() => setImportState(null)}
          onFileChange={(fileName) => setImportState((prev) => (prev ? { ...prev, fileName } : prev))}
          onSubmit={submitImport}
        />
        <ConfirmModal state={confirmState} onClose={() => setConfirmState(null)} onConfirm={confirmAction} />
        <StockModal state={stockState} onClose={() => setStockState(null)} onSubmit={submitStock} />
        <OrgDetailModal state={orgDetail} onClose={() => setOrgDetail(null)} />
        <CreateCouponModal
          open={createOpen}
          value={createType}
          onChange={setCreateType}
          onClose={() => setCreateOpen(false)}
          onConfirm={() => {
            setCreateOpen(false);
            setCreateStep(1);
            setCreateForm(createInitialForm(ACCOUNT_LINKED_ORG_NAMES, CURRENT_CONTEXT_ORG_NAME));
            setCreatePageOpen(true);
          }}
        />
      </div>
    </div>
  );
}

console.assert(
  ROWS_SEED.some((r) => r.status === "待激活" && r.hasDraft === "是" && r.approval === "待提交审核"),
  "应覆盖待激活 + 是 + 待提交审核",
);
console.assert(
  ROWS_SEED.some((r) => r.status === "手动停用" && r.hasDraft === "是" && r.approval === "审核中"),
  "应覆盖手动停用 + 是 + 审核中",
);
console.assert(
  getActions(ROWS_SEED.find((r) => r.status === "手动停用" && r.approval === "审核中")!).includes("启用") === false,
  "手动停用 + 审核中 不支持启用",
);
console.assert(
  getActions(ROWS_SEED.find((r) => r.status === "已激活" && r.hasDraft === "否")!).includes("券码导出"),
  "已激活模板应支持券码导出",
);
console.assert(
  ["待提交审核", "审核驳回"].includes(ROWS_SEED.find((r) => r.status === "已删除")!.approval),
  "已删除模板的审核状态只能是待提交审核或审核驳回",
);
console.assert(
  canEditStock(ROWS_SEED.find((r) => r.codeSource === "内部券" && r.status !== "已删除")!) === true,
  "内部券且非已删除状态应支持库存编辑",
);
console.assert(canEditStock(ROWS_SEED.find((r) => r.codeSource === "三方券")!) === false, "三方券不支持库存编辑");
console.assert(canEditStock(ROWS_SEED.find((r) => r.status === "已删除")!) === false, "已删除模板不支持库存编辑");
console.assert(!!ORG_MAP["武汉天地项目 / 停车场"], "组织查看弹窗应可解析组织路径");
console.assert(CREATE_TYPES.length === 6, "新增券弹窗应支持全部券类型选择");
