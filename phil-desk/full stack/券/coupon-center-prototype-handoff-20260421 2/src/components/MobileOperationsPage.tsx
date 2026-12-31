import React, { useEffect, useMemo, useRef, useState } from "react";
import {
  Building2,
  Check,
  ChevronDown,
  ChevronLeft,
  Download,
  FolderTree,
  Plus,
  QrCode,
  RotateCcw,
  Search,
  Send,
  Ticket,
  Trash2,
  Upload,
  UserRound,
  X,
} from "lucide-react";

type MobileView =
  | "home"
  | "issue"
  | "writeOff"
  | "revokeWriteOff"
  | "issueRecords"
  | "issueRecordDetail"
  | "writeOffRecords"
  | "writeOffRecordDetail";

type OrgNode = {
  id: string;
  name: string;
  type: "集团" | "项目组" | "项目" | "项目子节点";
  children?: OrgNode[];
};

type FlatOrgNode = OrgNode & { path: string };

type RecipientRow = {
  id: string;
  userId: string;
  mobile: string;
  memberNo: string;
};

type CouponCandidate = {
  id: string;
  couponType: string;
  templateId: string;
  couponName: string;
  creatorDisplay: string;
  verifierOrgNames: string[];
  validity: string;
  availableStock: number;
};

type WriteOffCoupon = {
  templateId: string;
  codeSource: string;
  creator: string;
  thirdParty: string;
  couponType: string;
  couponName: string;
  couponCode: string;
  couponStatus: "正常" | "冻结";
  benefit: string;
  effectiveAt: string;
  expireAt: string;
  availablePeriod: string;
  userNickname: string;
  userMobile: string;
  uid: string;
  userTemplateAvailableCount: number;
  verifierOrgNames: string[];
  verifierBusiness: string;
};

type RevokeCoupon = {
  couponCode: string;
  couponName: string;
  verifierType: string;
  verifierName: string;
  verifierBusiness: string;
  verifiedAt: string;
  userNickname: string;
  userMobile: string;
};

type IssueTaskRecordRow = {
  id: string;
  channel: "后台发券";
  issuerOrgType: OrgNode["type"];
  issuerOrgName: string;
  title: string;
  status: "已投放" | "待投放" | "投放中" | "锁定" | "处理失败";
  targetCount: number;
  couponCount: number;
  issueAt: string;
  successCount: number;
  failCount: number;
  remark: string;
  updatedAt: string;
  updatedBy: string;
};

type WriteOffRecordRow = {
  id: string;
  templateId: string;
  codeSource: string;
  creator: string;
  thirdParty: string;
  couponType: string;
  couponName: string;
  couponCode: string;
  couponStatus: "正常" | "冻结";
  effectiveAt: string;
  expireAt: string;
  userNickname: string;
  userMobile: string;
  uid: string;
  couponUsageStatus: "未使用" | "已使用" | "已过期" | "已作废";
  verifierType: OrgNode["type"];
  verifierName: string;
  verifierBusiness: string;
  verifiedAt: string;
  verifierAccount: string;
};

const ORG_TREE: OrgNode[] = [
  {
    id: "g1",
    name: "CRM演示集团-测试",
    type: "集团",
    children: [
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
        id: "g1-4",
        name: "集团直营项目F",
        type: "项目",
        children: [{ id: "g1-4-1", name: "集团直营项目F / 客服中心", type: "项目子节点" }],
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

const ACCOUNT_LINKED_ORG_NAMES = [
  "星汇商业集团",
  "华东一区",
  "上海静安项目",
  "上海静安项目 / 服务台",
  "南京河西项目",
  "南京河西项目 / 西广场",
] as const;

const ORG_TYPE_OPTIONS = ["全部", "集团", "项目组", "项目", "项目子节点"] as const;
const ISSUE_TASK_STATUS_OPTIONS = ["全部", "已投放", "待投放", "投放中", "锁定", "处理失败"] as const;
const USAGE_STATUS_OPTIONS = ["全部", "未使用", "已使用", "已过期", "已作废"] as const;
const VERIFIER_BUSINESS_OPTIONS = ["全部", "优惠核销", "餐饮折扣核销", "停车减免核销", "兑换券核销", "活动验票核销"] as const;

const couponCandidatesSeed: CouponCandidate[] = [
  {
    id: "MBC001",
    couponType: "代金券",
    templateId: "QM202604020004",
    couponName: "春季满100减20券",
    creatorDisplay: "星汇商业集团 / 华东一区",
    verifierOrgNames: ["上海静安项目", "上海静安项目 / 服务台"],
    validity: "领取后7天有效",
    availableStock: 3288,
  },
  {
    id: "MBC002",
    couponType: "折扣券",
    templateId: "QM202604020005",
    couponName: "周末餐饮88折券",
    creatorDisplay: "星汇商业集团 / 华东一区",
    verifierOrgNames: ["南京河西项目", "南京河西项目 / 西广场"],
    validity: "领取后当日有效",
    availableStock: 2140,
  },
  {
    id: "MBC003",
    couponType: "停车券",
    templateId: "QM202604020006",
    couponName: "停车2小时券",
    creatorDisplay: "万象零售集团 / 华中",
    verifierOrgNames: ["武汉天地项目", "武汉天地项目 / 停车场"],
    validity: "领取后30天有效",
    availableStock: 6500,
  },
];

const writeOffSeed: WriteOffCoupon[] = [
  {
    templateId: "QM202604020004",
    codeSource: "内部券",
    creator: "星汇商业集团 / 华东一区",
    thirdParty: "-",
    couponType: "代金券",
    couponName: "春季满100减20券",
    couponCode: "123",
    couponStatus: "正常",
    benefit: "满100减20",
    effectiveAt: "2026-04-09 00:00:00",
    expireAt: "2026-04-15 23:59:59",
    availablePeriod: "周一至周日 10:00-22:00",
    userNickname: "用户0362",
    userMobile: "18628530362",
    uid: "133917474",
    userTemplateAvailableCount: 12,
    verifierOrgNames: ["上海静安项目", "上海静安项目 / 服务台"],
    verifierBusiness: "后台核销",
  },
];

const revokeSeed: RevokeCoupon[] = [
  {
    couponCode: "123",
    couponName: "春季满100减20券",
    verifierType: "项目",
    verifierName: "上海静安项目",
    verifierBusiness: "后台核销",
    verifiedAt: "2026-04-13 10:47:20",
    userNickname: "用户0362",
    userMobile: "18628530362",
  },
];

const issueRecordsSeed: IssueTaskRecordRow[] = [
  {
    id: "BI202604090001",
    channel: "后台发券",
    title: "后台白名单补发券",
    issuerOrgType: "项目",
    issuerOrgName: "上海静安项目",
    status: "已投放",
    targetCount: 120,
    couponCount: 1,
    issueAt: "2026-04-09 09:10:25",
    successCount: 120,
    failCount: 0,
    remark: "客服补偿场景使用",
    updatedAt: "2026-04-09 09:10:29",
    updatedBy: "mc_issue_01",
  },
  {
    id: "BI202604090002",
    channel: "后台发券",
    title: "会员生日补发券",
    issuerOrgType: "项目",
    issuerOrgName: "南京河西项目",
    status: "投放中",
    targetCount: 380,
    couponCount: 2,
    issueAt: "2026-04-09 10:42:18",
    successCount: 350,
    failCount: 0,
    remark: "生日权益补发",
    updatedAt: "2026-04-09 10:48:13",
    updatedBy: "ma_task_bot",
  },
  {
    id: "BI202604090003",
    channel: "后台发券",
    title: "首单用户补发券",
    issuerOrgType: "集团",
    issuerOrgName: "星汇商业集团",
    status: "处理失败",
    targetCount: 1030,
    couponCount: 1,
    issueAt: "2026-04-09 11:30:09",
    successCount: 1024,
    failCount: 6,
    remark: "首单激励投放",
    updatedAt: "2026-04-09 11:42:31",
    updatedBy: "plan_engine",
  },
  {
    id: "BI202604090004",
    channel: "后台发券",
    title: "后台停车券补发",
    issuerOrgType: "项目子节点",
    issuerOrgName: "上海静安项目 / 服务台",
    status: "待投放",
    targetCount: 36,
    couponCount: 1,
    issueAt: "2026-04-09 13:08:41",
    successCount: 0,
    failCount: 0,
    remark: "售后协助处理",
    updatedAt: "2026-04-09 13:12:05",
    updatedBy: "mc_issue_08",
  },
];

const writeOffRecordsSeed: WriteOffRecordRow[] = [
  {
    id: "WO202604130001",
    templateId: "QM202604020004",
    codeSource: "内部券",
    creator: "星汇商业集团 / 华东一区",
    thirdParty: "-",
    couponType: "代金券",
    couponName: "春季满100减20券",
    couponCode: "KQ10080202604091001",
    couponStatus: "正常",
    effectiveAt: "2026-04-09 00:00:00",
    expireAt: "2026-04-15 23:59:59",
    userNickname: "用户0362",
    userMobile: "18628530362",
    uid: "133917474",
    couponUsageStatus: "已使用",
    verifierType: "项目子节点",
    verifierName: "上海静安项目 / 服务台",
    verifierBusiness: "优惠核销",
    verifiedAt: "2026-04-09 10:52:20",
    verifierAccount: "mxyc1",
  },
  {
    id: "WO202604130002",
    templateId: "QM202604020005",
    codeSource: "内部券",
    creator: "星汇商业集团 / 华东一区",
    thirdParty: "-",
    couponType: "折扣券",
    couponName: "周末餐饮88折券",
    couponCode: "KQ10080202604091002",
    couponStatus: "正常",
    effectiveAt: "2026-04-09 00:00:00",
    expireAt: "2026-04-30 23:59:59",
    userNickname: "河西会员A12",
    userMobile: "13912345678",
    uid: "268022481",
    couponUsageStatus: "已使用",
    verifierType: "项目子节点",
    verifierName: "南京河西项目 / 西广场",
    verifierBusiness: "餐饮折扣核销",
    verifiedAt: "2026-04-09 10:47:21",
    verifierAccount: "cashier_nj_01",
  },
  {
    id: "WO202604130003",
    templateId: "QM202604020006",
    codeSource: "三方券",
    creator: "万象零售集团 / 华中",
    thirdParty: "停车云",
    couponType: "停车券",
    couponName: "停车2小时券",
    couponCode: "KQ10080202604091003",
    couponStatus: "正常",
    effectiveAt: "2026-04-09 00:00:00",
    expireAt: "2026-04-09 23:59:59",
    userNickname: "停车用户88",
    userMobile: "13788886666",
    uid: "166223893",
    couponUsageStatus: "已使用",
    verifierType: "项目",
    verifierName: "武汉天地项目",
    verifierBusiness: "停车减免核销",
    verifiedAt: "2026-04-09 11:18:09",
    verifierAccount: "parking_wh_01",
  },
];

type FlatMap = Record<string, FlatOrgNode>;

function flattenOrgs(nodes: OrgNode[], parent = ""): FlatOrgNode[] {
  return nodes.flatMap((node) => {
    const path = parent ? `${parent} / ${node.name}` : node.name;
    return [{ ...node, path }, ...flattenOrgs(node.children || [], path)];
  });
}

const ORG_LIST = flattenOrgs(ORG_TREE);
const ORG_MAP = Object.fromEntries(ORG_LIST.map((item) => [item.name, item])) as FlatMap;
const ORG_ANCESTRY_MAP: Record<string, string[]> = {};

function buildOrgAncestryMap(nodes: OrgNode[], parents: string[] = []) {
  nodes.forEach((node) => {
    ORG_ANCESTRY_MAP[node.name] = [...parents, node.name];
    buildOrgAncestryMap(node.children || [], [...parents, node.name]);
  });
}

buildOrgAncestryMap(ORG_TREE);

function collectSelectableNames(names: string[]) {
  const selected = new Set<string>();
  names.forEach((name) => {
    (ORG_ANCESTRY_MAP[name] || [name]).forEach((item) => selected.add(item));
  });
  return Array.from(selected);
}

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

function useOutsideClick(ref: React.RefObject<HTMLDivElement | null>, handler: () => void) {
  useEffect(() => {
    function listener(event: MouseEvent) {
      if (!ref.current || ref.current.contains(event.target as Node)) return;
      handler();
    }
    document.addEventListener("mousedown", listener);
    return () => document.removeEventListener("mousedown", listener);
  }, [ref, handler]);
}

function normalizeCode(value: string) {
  return value.replace(/\s+/g, "").trim();
}

function formatWriteOffValidity(row: WriteOffRecordRow) {
  if (!row.effectiveAt || !row.expireAt || row.effectiveAt === "-" || row.expireAt === "-") return "-";
  return `${row.effectiveAt} 至 ${row.expireAt}`;
}

function normalizeStartTime(value: string) {
  const trimmed = value.trim();
  if (!trimmed) return "";
  return trimmed.length <= 10 ? `${trimmed} 00:00:00` : trimmed;
}

function normalizeEndTime(value: string) {
  const trimmed = value.trim();
  if (!trimmed) return "";
  return trimmed.length <= 10 ? `${trimmed} 23:59:59` : trimmed;
}

function isTimeInRange(value: string, start: string, end: string) {
  const normalizedStart = normalizeStartTime(start);
  const normalizedEnd = normalizeEndTime(end);
  return (!normalizedStart || value >= normalizedStart) && (!normalizedEnd || value <= normalizedEnd);
}

function usageTone(status: WriteOffRecordRow["couponUsageStatus"]) {
  if (status === "未使用") return "blue";
  if (status === "已使用") return "green";
  if (status === "已过期") return "orange";
  return "default";
}

function issueTaskStatusTone(status: IssueTaskRecordRow["status"]) {
  if (status === "已投放") return "green";
  if (status === "处理失败") return "red";
  if (status === "锁定") return "orange";
  return "blue";
}

function createRecipient(index: number): RecipientRow {
  return { id: `recipient-${Date.now()}-${index}`, userId: "", mobile: "", memberNo: "" };
}

function MobileShell({
  title,
  showBack = false,
  onBack,
  children,
  footer,
}: {
  title: string;
  showBack?: boolean;
  onBack?: () => void;
  children: React.ReactNode;
  footer?: React.ReactNode;
}) {
  return (
    <div className="mx-auto w-[390px] overflow-hidden rounded-[36px] border border-slate-200 bg-white shadow-2xl">
      <div className="bg-slate-900 px-6 pb-2 pt-3 text-center text-[10px] text-white">9:41</div>
      <div className="flex items-center gap-3 border-b border-slate-100 px-4 py-4">
        {showBack ? (
          <button type="button" onClick={onBack} className="rounded-full p-1 text-slate-500 hover:bg-slate-100 hover:text-slate-700">
            <ChevronLeft className="h-5 w-5" />
          </button>
        ) : (
          <span className="w-7" />
        )}
        <div className="flex-1 text-center text-base font-semibold text-slate-900">{title}</div>
        <span className="w-7" />
      </div>
      <div className="relative h-[760px] bg-slate-50">
        <div className={`h-full overflow-y-auto px-4 py-4 ${footer ? "pb-28" : ""}`}>{children}</div>
        {footer ? (
          <div className="absolute inset-x-0 bottom-0 border-t border-slate-200 bg-white/95 px-4 py-3 backdrop-blur">
            {footer}
          </div>
        ) : null}
      </div>
    </div>
  );
}

function MobileCard({
  title,
  subtitle,
  icon,
  onClick,
}: {
  title: string;
  subtitle: string;
  icon: React.ReactNode;
  onClick: () => void;
}) {
  return (
    <button
      type="button"
      onClick={onClick}
      className="w-full rounded-[28px] border border-slate-200 bg-white p-5 text-left shadow-sm transition hover:-translate-y-0.5 hover:border-sky-200 hover:shadow-md"
    >
      <div className="mb-4 inline-flex h-12 w-12 items-center justify-center rounded-2xl bg-sky-50 text-sky-600">{icon}</div>
      <div className="text-base font-semibold text-slate-900">{title}</div>
      <div className="mt-2 text-sm leading-6 text-slate-500">{subtitle}</div>
    </button>
  );
}

function Label({ children, required = false }: { children: React.ReactNode; required?: boolean }) {
  return (
    <div className="mb-2 text-sm font-medium text-slate-700">
      {required ? <span className="mr-1 text-rose-500">*</span> : null}
      {children}
    </div>
  );
}

function Input({
  value,
  onChange,
  placeholder,
  type = "text",
  disabled = false,
}: {
  value: string;
  onChange: (value: string) => void;
  placeholder: string;
  type?: string;
  disabled?: boolean;
}) {
  return (
    <input
      type={type}
      value={value}
      disabled={disabled}
      onChange={(event) => onChange(event.target.value)}
      placeholder={placeholder}
      className="h-11 w-full rounded-2xl border border-slate-200 bg-white px-4 text-sm outline-none transition focus:border-sky-400 focus:ring-2 focus:ring-sky-100 disabled:cursor-not-allowed disabled:bg-slate-50"
    />
  );
}

function MobileSelect({
  value,
  onChange,
  options,
}: {
  value: string;
  onChange: (value: string) => void;
  options: readonly string[] | string[];
}) {
  return (
    <select
      value={value}
      onChange={(event) => onChange(event.target.value)}
      className="h-11 w-full rounded-2xl border border-slate-200 bg-white px-4 text-sm outline-none transition focus:border-sky-400 focus:ring-2 focus:ring-sky-100"
    >
      {options.map((item) => (
        <option key={item}>{item}</option>
      ))}
    </select>
  );
}

function TextArea({
  value,
  onChange,
  placeholder,
}: {
  value: string;
  onChange: (value: string) => void;
  placeholder: string;
}) {
  return (
    <textarea
      value={value}
      onChange={(event) => onChange(event.target.value)}
      placeholder={placeholder}
      className="min-h-[96px] w-full rounded-2xl border border-slate-200 bg-white px-4 py-3 text-sm outline-none transition focus:border-sky-400 focus:ring-2 focus:ring-sky-100"
    />
  );
}

function InfoRow({ label, value }: { label: string; value: React.ReactNode }) {
  return (
    <div className="grid grid-cols-[110px,1fr] gap-3 py-1">
      <div className="text-sm text-slate-500">{label}</div>
      <div className="text-sm leading-6 text-slate-800">{value}</div>
    </div>
  );
}

function Tag({ children, tone = "default" }: { children: React.ReactNode; tone?: "default" | "green" | "blue" | "orange" | "red" }) {
  const tones = {
    default: "bg-slate-100 text-slate-700",
    green: "bg-emerald-50 text-emerald-700",
    blue: "bg-sky-50 text-sky-700",
    orange: "bg-amber-50 text-amber-700",
    red: "bg-rose-50 text-rose-700",
  };
  return <span className={`inline-flex rounded-full px-2 py-1 text-xs font-medium ${tones[tone]}`}>{children}</span>;
}

function MobileSheet({
  title,
  onClose,
  children,
}: {
  title: string;
  onClose: () => void;
  children: React.ReactNode;
}) {
  return (
    <div className="fixed inset-0 z-[70] bg-slate-900/40">
      <div className="absolute inset-x-0 bottom-0 mx-auto w-[390px] rounded-t-[28px] bg-white shadow-2xl">
        <div className="flex items-center justify-between border-b border-slate-100 px-4 py-4">
          <div className="text-base font-semibold text-slate-900">{title}</div>
          <button type="button" onClick={onClose} className="rounded-full p-1 text-slate-400 hover:bg-slate-100 hover:text-slate-600">
            <X className="h-5 w-5" />
          </button>
        </div>
        <div className="max-h-[70vh] overflow-y-auto px-4 py-4">{children}</div>
      </div>
    </div>
  );
}

function MobileOrgPicker({
  value,
  onChange,
  placeholder,
  allowedNames,
}: {
  value: string;
  onChange: (value: string) => void;
  placeholder: string;
  allowedNames: string[];
}) {
  const [open, setOpen] = useState(false);
  const [keyword, setKeyword] = useState("");
  const selectableNames = useMemo(() => new Set(allowedNames), [allowedNames]);
  const treeData = useMemo(() => pruneOrgTreeBySelectable(ORG_TREE, selectableNames), [selectableNames]);

  return (
    <>
      <button
        type="button"
        onClick={() => setOpen(true)}
        className="flex h-11 w-full items-center justify-between rounded-2xl border border-slate-200 bg-white px-4 text-left text-sm"
      >
        <div className="flex min-w-0 items-center gap-2">
          <FolderTree className="h-4 w-4 shrink-0 text-slate-400" />
          <span className={value ? "truncate text-slate-800" : "truncate text-slate-400"}>{value || placeholder}</span>
        </div>
        <ChevronDown className="h-4 w-4 shrink-0 text-slate-400" />
      </button>
      {open ? (
        <MobileSheet title="选择组织" onClose={() => setOpen(false)}>
          <div className="space-y-4">
            <Input value={keyword} onChange={setKeyword} placeholder="请输入组织名称" />
            <div className="space-y-1">
              {treeData.map((node) => (
                <MobileOrgTreeNode
                  key={node.id}
                  node={node}
                  keyword={keyword}
                  selected={value ? [value] : []}
                  selectableNames={selectableNames}
                  onToggle={(name) => {
                    onChange(name);
                    setOpen(false);
                  }}
                />
              ))}
            </div>
          </div>
        </MobileSheet>
      ) : null}
    </>
  );
}

function MobileOrgTreeNode({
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
  selectableNames: Set<string>;
  level?: number;
}) {
  if (keyword && !hasOrgMatch(node, keyword)) return null;
  const checked = selected.includes(node.name);
  const selectable = selectableNames.has(node.name);

  return (
    <div>
      <button
        type="button"
        onClick={() => selectable && onToggle(node.name)}
        className={`flex w-full items-center justify-between rounded-xl px-3 py-3 text-left text-sm ${
          checked ? "bg-sky-50 text-sky-700" : selectable ? "text-slate-700 hover:bg-slate-50" : "text-slate-300"
        }`}
        style={{ paddingLeft: 12 + level * 18 }}
      >
        <div className="flex min-w-0 items-center gap-2">
          <Building2 className="h-4 w-4 shrink-0 text-sky-500" />
          <span className="truncate">{node.name}</span>
          <span className="rounded bg-slate-100 px-1.5 py-0.5 text-[10px] text-slate-500">{node.type}</span>
        </div>
        {checked ? <Check className="h-4 w-4 shrink-0" /> : null}
      </button>
      {(node.children || []).map((child) => (
        <MobileOrgTreeNode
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

function MobileCouponPicker({
  selectedCoupon,
  onSelect,
  onShowOrgDetail,
}: {
  selectedCoupon: CouponCandidate | null;
  onSelect: (coupon: CouponCandidate) => void;
  onShowOrgDetail: (title: string, names: string[]) => void;
}) {
  const [open, setOpen] = useState(false);
  const [templateIdKeyword, setTemplateIdKeyword] = useState("");
  const [couponNameKeyword, setCouponNameKeyword] = useState("");
  const filteredCandidates = useMemo(() => {
    return couponCandidatesSeed.filter((item) => {
      const matchTemplateId = !templateIdKeyword || item.templateId.toLowerCase().includes(templateIdKeyword.toLowerCase());
      const matchCouponName = !couponNameKeyword || item.couponName.toLowerCase().includes(couponNameKeyword.toLowerCase());
      return matchTemplateId && matchCouponName;
    });
  }, [templateIdKeyword, couponNameKeyword]);

  return (
    <>
      <button
        type="button"
        onClick={() => setOpen(true)}
        className="flex w-full items-center justify-between rounded-2xl border border-dashed border-sky-300 bg-sky-50 px-4 py-3 text-left"
      >
        <div className="flex min-w-0 items-center gap-3">
          <Ticket className="h-5 w-5 shrink-0 text-sky-600" />
          <div className="min-w-0">
            <div className="text-sm font-medium text-slate-900">{selectedCoupon ? selectedCoupon.couponName : "选择发放券模板"}</div>
            <div className="mt-1 text-xs text-slate-500">{selectedCoupon ? selectedCoupon.templateId : "支持搜索模板编号 / 券名称"}</div>
          </div>
        </div>
        <Plus className="h-5 w-5 shrink-0 text-sky-600" />
      </button>

      {selectedCoupon ? (
        <div className="mt-3 rounded-2xl border border-slate-200 bg-white p-4">
          <InfoRow label="券类型" value={selectedCoupon.couponType} />
          <InfoRow label="券创建方" value={selectedCoupon.creatorDisplay} />
          <InfoRow label="券可核销方" value={<button type="button" onClick={() => onShowOrgDetail(`券可核销方 - ${selectedCoupon.couponName}`, selectedCoupon.verifierOrgNames)} className="text-sky-600 hover:text-sky-700">查看</button>} />
          <InfoRow label="可用库存" value={selectedCoupon.availableStock} />
        </div>
      ) : null}

      {open ? (
        <MobileSheet title="选择券" onClose={() => setOpen(false)}>
          <div className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <Label>券模板编号</Label>
                <Input value={templateIdKeyword} onChange={setTemplateIdKeyword} placeholder="模板编号" />
              </div>
              <div>
                <Label>券名称</Label>
                <Input value={couponNameKeyword} onChange={setCouponNameKeyword} placeholder="券名称" />
              </div>
            </div>
            <div className="space-y-3">
              {filteredCandidates.map((item) => {
                const active = selectedCoupon?.id === item.id;
                return (
                  <button
                    key={item.id}
                    type="button"
                    onClick={() => {
                      onSelect(item);
                      setOpen(false);
                    }}
                    className={`w-full rounded-2xl border px-4 py-4 text-left ${active ? "border-sky-400 bg-sky-50" : "border-slate-200 bg-white"}`}
                  >
                    <div className="flex items-start justify-between gap-3">
                      <div>
                        <div className="text-sm font-semibold text-slate-900">{item.couponName}</div>
                        <div className="mt-1 text-xs text-slate-500">{item.templateId}</div>
                      </div>
                      {active ? <Check className="h-4 w-4 text-sky-600" /> : null}
                    </div>
                    <div className="mt-3 space-y-1 text-xs text-slate-500">
                      <div>券创建方：{item.creatorDisplay}</div>
                      <div>券码有效期：{item.validity}</div>
                      <div>可用库存：{item.availableStock}</div>
                    </div>
                  </button>
                );
              })}
            </div>
          </div>
        </MobileSheet>
      ) : null}
    </>
  );
}

function ContentModal({
  title,
  content,
  onClose,
}: {
  title: string;
  content: string;
  onClose: () => void;
}) {
  return (
    <div className="fixed inset-0 z-[80] flex items-center justify-center bg-slate-900/35 p-4">
      <div className="w-full max-w-[360px] overflow-hidden rounded-[28px] bg-white shadow-2xl">
        <div className="flex items-center justify-between border-b border-slate-100 px-5 py-4">
          <div className="text-base font-semibold text-slate-900">{title}</div>
          <button type="button" onClick={onClose} className="rounded-full p-1 text-slate-400 hover:bg-slate-100 hover:text-slate-600">
            <X className="h-5 w-5" />
          </button>
        </div>
        <div className="px-5 py-5 text-sm leading-7 text-slate-700">{content}</div>
        <div className="flex justify-end border-t border-slate-100 px-5 py-4">
          <button type="button" onClick={onClose} className="rounded-2xl bg-sky-500 px-4 py-2 text-sm text-white hover:bg-sky-600">
            我知道了
          </button>
        </div>
      </div>
    </div>
  );
}

export default function MobileOperationsPage() {
  const [view, setView] = useState<MobileView>("home");
  const [contentModal, setContentModal] = useState<{ title: string; content: string } | null>(null);
  const [orgDetail, setOrgDetail] = useState<{ title: string; names: string[] } | null>(null);
  const issueUploadRef = useRef<HTMLInputElement>(null);
  const writeOffScanInputRef = useRef<HTMLInputElement>(null);

  const [issueTitle, setIssueTitle] = useState("");
  const [issueRemark, setIssueRemark] = useState("");
  const [issueSubject, setIssueSubject] = useState("");
  const [recipients, setRecipients] = useState<RecipientRow[]>([createRecipient(1)]);
  const [selectedCoupon, setSelectedCoupon] = useState<CouponCandidate | null>(null);
  const [issueNotice, setIssueNotice] = useState("");

  const [writeOffCode, setWriteOffCode] = useState("");
  const [writeOffSearched, setWriteOffSearched] = useState(false);
  const [matchedWriteOff, setMatchedWriteOff] = useState<WriteOffCoupon | null>(null);
  const [writeOffQuantity, setWriteOffQuantity] = useState("1");
  const [writeOffSubject, setWriteOffSubject] = useState("");
  const [writeOffNotice, setWriteOffNotice] = useState("");
  const [writeOffScanHint, setWriteOffScanHint] = useState("");

  const [revokeCode, setRevokeCode] = useState("");
  const [revokeSearched, setRevokeSearched] = useState(false);
  const [matchedRevoke, setMatchedRevoke] = useState<RevokeCoupon | null>(null);
  const [revokeReasons, setRevokeReasons] = useState<string[]>([]);
  const [otherReason, setOtherReason] = useState("");
  const [revokeNotice, setRevokeNotice] = useState("");

  const [issueRecordTaskId, setIssueRecordTaskId] = useState("");
  const [issueRecordTitle, setIssueRecordTitle] = useState("");
  const [issueRecordRemark, setIssueRecordRemark] = useState("");
  const [issueRecordIssuerType, setIssueRecordIssuerType] = useState("全部");
  const [issueRecordIssuerName, setIssueRecordIssuerName] = useState("");
  const [issueRecordStatus, setIssueRecordStatus] = useState("全部");
  const [issueRecordStartTime, setIssueRecordStartTime] = useState("");
  const [issueRecordEndTime, setIssueRecordEndTime] = useState("");
  const [selectedIssueRecord, setSelectedIssueRecord] = useState<IssueTaskRecordRow | null>(null);

  const [writeOffRecordTemplateId, setWriteOffRecordTemplateId] = useState("");
  const [writeOffRecordCouponName, setWriteOffRecordCouponName] = useState("");
  const [writeOffRecordCouponCode, setWriteOffRecordCouponCode] = useState("");
  const [writeOffRecordUserNickname, setWriteOffRecordUserNickname] = useState("");
  const [writeOffRecordUserMobile, setWriteOffRecordUserMobile] = useState("");
  const [writeOffRecordUid, setWriteOffRecordUid] = useState("");
  const [writeOffRecordVerifierType, setWriteOffRecordVerifierType] = useState("全部");
  const [writeOffRecordVerifierName, setWriteOffRecordVerifierName] = useState("");
  const [writeOffRecordUsageStatus, setWriteOffRecordUsageStatus] = useState("全部");
  const [writeOffRecordStartTime, setWriteOffRecordStartTime] = useState("");
  const [writeOffRecordEndTime, setWriteOffRecordEndTime] = useState("");
  const [writeOffRecordVerifierAccount, setWriteOffRecordVerifierAccount] = useState("");
  const [writeOffRecordBusiness, setWriteOffRecordBusiness] = useState("全部");
  const [selectedWriteOffRecord, setSelectedWriteOffRecord] = useState<WriteOffRecordRow | null>(null);

  const allowedIssueSubjects = useMemo(() => collectSelectableNames(Array.from(ACCOUNT_LINKED_ORG_NAMES)), []);
  const issueSubjectType = issueSubject ? ORG_MAP[issueSubject]?.type || "-" : "-";
  const allowedWriteOffSubjects = useMemo(() => collectSelectableNames(Array.from(ACCOUNT_LINKED_ORG_NAMES)), []);
  const writeOffSubjectType = writeOffSubject ? ORG_MAP[writeOffSubject]?.type || "-" : "-";
  const issueRecordIssuerAllowedNames = useMemo(() => {
    if (issueRecordIssuerType === "全部") return ORG_LIST.map((item) => item.name);
    return ORG_LIST.filter((item) => item.type === issueRecordIssuerType).map((item) => item.name);
  }, [issueRecordIssuerType]);
  const writeOffRecordVerifierAllowedNames = useMemo(() => {
    if (writeOffRecordVerifierType === "全部") return ORG_LIST.map((item) => item.name);
    return ORG_LIST.filter((item) => item.type === writeOffRecordVerifierType).map((item) => item.name);
  }, [writeOffRecordVerifierType]);
  const filledRecipientCount = recipients.filter((item) => item.userId || item.mobile || item.memberNo).length;
  const issueCanSubmit = issueTitle.trim().length > 0 && Boolean(issueSubject) && filledRecipientCount > 0 && Boolean(selectedCoupon);
  const writeOffMax = matchedWriteOff ? Math.min(200, matchedWriteOff.userTemplateAvailableCount) : 0;
  const writeOffValid =
    matchedWriteOff &&
    writeOffSubject &&
    Number(writeOffQuantity) > 0 &&
    Number(writeOffQuantity) <= writeOffMax &&
    /^\d+$/.test(writeOffQuantity);
  const revokeCanSubmit =
    matchedRevoke &&
    revokeReasons.length > 0 &&
    (!revokeReasons.includes("other") || otherReason.trim().length > 0);
  const filteredIssueRecords = useMemo(() => {
    return issueRecordsSeed.filter((item) => {
      const matchTaskId = !issueRecordTaskId || item.id.toLowerCase().includes(issueRecordTaskId.toLowerCase());
      const matchTitle = !issueRecordTitle || item.title.toLowerCase().includes(issueRecordTitle.toLowerCase());
      const matchRemark = !issueRecordRemark || item.remark.toLowerCase().includes(issueRecordRemark.toLowerCase());
      const matchIssuerType = issueRecordIssuerType === "全部" || item.issuerOrgType === issueRecordIssuerType;
      const matchIssuerName = !issueRecordIssuerName || item.issuerOrgName === issueRecordIssuerName;
      const matchStatus = issueRecordStatus === "全部" || item.status === issueRecordStatus;
      const matchIssueAt = isTimeInRange(item.issueAt, issueRecordStartTime, issueRecordEndTime);
      return matchTaskId && matchTitle && matchRemark && matchIssuerType && matchIssuerName && matchStatus && matchIssueAt;
    });
  }, [issueRecordTaskId, issueRecordTitle, issueRecordRemark, issueRecordIssuerType, issueRecordIssuerName, issueRecordStatus, issueRecordStartTime, issueRecordEndTime]);
  const filteredWriteOffRecords = useMemo(() => {
    return writeOffRecordsSeed.filter((item) => {
      const matchTemplateId = !writeOffRecordTemplateId || item.templateId.toLowerCase().includes(writeOffRecordTemplateId.toLowerCase());
      const matchCouponName = !writeOffRecordCouponName || item.couponName.toLowerCase().includes(writeOffRecordCouponName.toLowerCase());
      const matchCouponCode = !writeOffRecordCouponCode || item.couponCode.toLowerCase().includes(writeOffRecordCouponCode.toLowerCase());
      const matchUserNickname = !writeOffRecordUserNickname || item.userNickname.toLowerCase().includes(writeOffRecordUserNickname.toLowerCase());
      const matchUserMobile = !writeOffRecordUserMobile || item.userMobile.toLowerCase().includes(writeOffRecordUserMobile.toLowerCase());
      const matchUid = !writeOffRecordUid || item.uid.toLowerCase().includes(writeOffRecordUid.toLowerCase());
      const matchVerifierType = writeOffRecordVerifierType === "全部" || item.verifierType === writeOffRecordVerifierType;
      const matchVerifierName = !writeOffRecordVerifierName || item.verifierName === writeOffRecordVerifierName;
      const matchUsageStatus = writeOffRecordUsageStatus === "全部" || item.couponUsageStatus === writeOffRecordUsageStatus;
      const matchVerifiedAt = isTimeInRange(item.verifiedAt, writeOffRecordStartTime, writeOffRecordEndTime);
      const matchVerifierAccount =
        !writeOffRecordVerifierAccount || item.verifierAccount.toLowerCase().includes(writeOffRecordVerifierAccount.toLowerCase());
      const matchBusiness = writeOffRecordBusiness === "全部" || item.verifierBusiness === writeOffRecordBusiness;
      return (
        matchTemplateId &&
        matchCouponName &&
        matchCouponCode &&
        matchUserNickname &&
        matchUserMobile &&
        matchUid &&
        matchVerifierType &&
        matchVerifierName &&
        matchUsageStatus &&
        matchVerifiedAt &&
        matchVerifierAccount &&
        matchBusiness
      );
    });
  }, [
    writeOffRecordTemplateId,
    writeOffRecordCouponName,
    writeOffRecordCouponCode,
    writeOffRecordUserNickname,
    writeOffRecordUserMobile,
    writeOffRecordUid,
    writeOffRecordVerifierType,
    writeOffRecordVerifierName,
    writeOffRecordUsageStatus,
    writeOffRecordStartTime,
    writeOffRecordEndTime,
    writeOffRecordVerifierAccount,
    writeOffRecordBusiness,
  ]);

  const resetMobileIssue = () => {
    setIssueTitle("");
    setIssueRemark("");
    setIssueSubject("");
    setRecipients([createRecipient(1)]);
    setSelectedCoupon(null);
    setIssueNotice("");
  };

  const handleIssueRecordIssuerTypeChange = (value: string) => {
    setIssueRecordIssuerType(value);
    const selectedType = issueRecordIssuerName ? ORG_MAP[issueRecordIssuerName]?.type : "";
    if (value !== "全部" && selectedType !== value) {
      setIssueRecordIssuerName("");
    }
  };

  const resetIssueRecordFilters = () => {
    setIssueRecordTaskId("");
    setIssueRecordTitle("");
    setIssueRecordRemark("");
    setIssueRecordIssuerType("全部");
    setIssueRecordIssuerName("");
    setIssueRecordStatus("全部");
    setIssueRecordStartTime("");
    setIssueRecordEndTime("");
  };

  const handleWriteOffRecordVerifierTypeChange = (value: string) => {
    setWriteOffRecordVerifierType(value);
    const selectedType = writeOffRecordVerifierName ? ORG_MAP[writeOffRecordVerifierName]?.type : "";
    if (value !== "全部" && selectedType !== value) {
      setWriteOffRecordVerifierName("");
    }
  };

  const resetWriteOffRecordFilters = () => {
    setWriteOffRecordTemplateId("");
    setWriteOffRecordCouponName("");
    setWriteOffRecordCouponCode("");
    setWriteOffRecordUserNickname("");
    setWriteOffRecordUserMobile("");
    setWriteOffRecordUid("");
    setWriteOffRecordVerifierType("全部");
    setWriteOffRecordVerifierName("");
    setWriteOffRecordUsageStatus("全部");
    setWriteOffRecordStartTime("");
    setWriteOffRecordEndTime("");
    setWriteOffRecordVerifierAccount("");
    setWriteOffRecordBusiness("全部");
  };

  const handleIssueSubmit = () => {
    if (!issueCanSubmit || !selectedCoupon) return;
    setIssueNotice(`已创建“${issueTitle}”发券任务，发券方主体为 ${issueSubject}，目标用户 ${filledRecipientCount} 人。`);
  };

  const handleWriteOffSearch = () => {
    const next = writeOffSeed.find((item) => normalizeCode(item.couponCode) === normalizeCode(writeOffCode)) || null;
    setWriteOffSearched(true);
    setMatchedWriteOff(next);
    setWriteOffQuantity("1");
    setWriteOffSubject("");
    setWriteOffNotice("");
    setWriteOffScanHint("");
  };

  const handleWriteOffSubmit = () => {
    if (!writeOffValid || !matchedWriteOff) return;
    setWriteOffNotice(`已为“${matchedWriteOff.couponName}”提交核销 ${writeOffQuantity} 张。`);
  };

  const handleWriteOffScan = () => {
    writeOffScanInputRef.current?.click();
  };

  const handleWriteOffScanFile = (file?: File) => {
    if (!file) return;
    const next = writeOffSeed.find((item) => normalizeCode(item.couponCode) === "123") || null;
    setWriteOffCode("123");
    setWriteOffSearched(true);
    setMatchedWriteOff(next);
    setWriteOffQuantity("1");
    setWriteOffSubject("");
    setWriteOffNotice("");
    setWriteOffScanHint(`已通过扫码识别示例券码 123（${file.name}），可继续核销。`);
  };

  const handleRevokeSearch = () => {
    const next = revokeSeed.find((item) => normalizeCode(item.couponCode) === normalizeCode(revokeCode)) || null;
    setRevokeSearched(true);
    setMatchedRevoke(next);
    setRevokeReasons([]);
    setOtherReason("");
    setRevokeNotice("");
  };

  const handleRevokeSubmit = () => {
    if (!revokeCanSubmit || !matchedRevoke) return;
    setRevokeNotice(`已提交“${matchedRevoke.couponName}”的撤销核销申请。`);
  };

  const renderHome = () => (
    <MobileShell title="移动端操作">
      <div className="space-y-4">
        <MobileCard
          title="发券"
          subtitle="录入用户并选择券模板，快速创建后台发券任务。"
          icon={<Send className="h-6 w-6" />}
          onClick={() => setView("issue")}
        />
        <MobileCard
          title="后台发券记录"
          subtitle="查看后台发券任务、投放状态和发券结果。"
          icon={<Ticket className="h-6 w-6" />}
          onClick={() => setView("issueRecords")}
        />
        <MobileCard
          title="券核销"
          subtitle="输入券码校验后，完成批量核销和核销主体选择。"
          icon={<QrCode className="h-6 w-6" />}
          onClick={() => setView("writeOff")}
        />
        <MobileCard
          title="券核销记录查看"
          subtitle="查看券码、用户、核销主体、核销时间和核销账号。"
          icon={<Search className="h-6 w-6" />}
          onClick={() => setView("writeOffRecords")}
        />
        <MobileCard
          title="券撤销核销"
          subtitle="输入已核销券码后，按原因发起撤销核销申请。"
          icon={<RotateCcw className="h-6 w-6" />}
          onClick={() => setView("revokeWriteOff")}
        />
      </div>
    </MobileShell>
  );

  const renderIssue = () => (
    <MobileShell
      title="发券"
      showBack
      onBack={() => setView("home")}
      footer={
        <div className="flex gap-3">
          <button
            type="button"
            onClick={resetMobileIssue}
            className="flex-1 rounded-2xl border border-slate-200 bg-white py-3 text-sm font-medium text-slate-700 hover:bg-slate-50"
          >
            重置
          </button>
          <button
            type="button"
            disabled={!issueCanSubmit}
            onClick={handleIssueSubmit}
            className={`flex-1 rounded-2xl py-3 text-sm font-medium text-white ${
              issueCanSubmit ? "bg-sky-500 hover:bg-sky-600" : "cursor-not-allowed bg-sky-200"
            }`}
          >
            提交任务
          </button>
        </div>
      }
    >
      <div className="space-y-4">
        <div className="rounded-2xl border border-amber-200 bg-amber-50 px-4 py-3 text-xs leading-6 text-amber-700">
          温馨提示：发券成功后会生成后台发券任务，支持指定用户或批量用户发券。
        </div>

        <div className="rounded-[24px] border border-slate-200 bg-white p-4">
          <Label required>标题</Label>
          <Input value={issueTitle} onChange={setIssueTitle} placeholder="请输入30字以内标题" />
          <div className="mt-4">
            <Label>备注</Label>
            <TextArea value={issueRemark} onChange={setIssueRemark} placeholder="内部备注，不对用户展示" />
          </div>
          <div className="mt-4">
            <Label required>发券方主体</Label>
            <MobileOrgPicker
              value={issueSubject}
              onChange={(value) => {
                setIssueSubject(value);
                setIssueNotice("");
              }}
              placeholder="请选择发券方主体"
              allowedNames={allowedIssueSubjects}
            />
          </div>
          <div className="mt-4">
            <Label>发券方类型</Label>
            <div className="flex h-11 items-center rounded-2xl border border-slate-200 bg-slate-50 px-4 text-sm text-slate-700">
              {issueSubjectType}
            </div>
          </div>
        </div>

        <div className="rounded-[24px] border border-slate-200 bg-white p-4">
          <div className="mb-3">
            <div className="flex items-start justify-between gap-3">
              <div className="min-w-0 flex-1">
                <div className="text-base font-semibold text-slate-900">投放对象</div>
                <div className="mt-1 text-xs leading-5 text-slate-500">可手动添加用户ID、手机号或会员卡号，任选其一即可。</div>
              </div>
            </div>
            <div className="mt-3 grid grid-cols-2 gap-2">
              <button
                type="button"
                onClick={() => setRecipients((prev) => [...prev, createRecipient(prev.length + 1)])}
                className="inline-flex h-10 items-center justify-center gap-1 rounded-2xl border border-slate-200 bg-white px-3 text-xs text-slate-700 hover:bg-slate-50"
              >
                <Plus className="h-3.5 w-3.5" />
                添加一行
              </button>
              <button
                type="button"
                onClick={() => setIssueNotice("已模拟下载投放对象模板。")}
                className="inline-flex h-10 items-center justify-center gap-1 rounded-2xl border border-slate-200 bg-white px-3 text-xs text-slate-700 hover:bg-slate-50"
              >
                <Download className="h-3.5 w-3.5" />
                下载模板
              </button>
              <button
                type="button"
                onClick={() => issueUploadRef.current?.click()}
                className="col-span-2 inline-flex h-10 items-center justify-center gap-1 rounded-2xl bg-sky-500 px-3 text-xs font-medium text-white hover:bg-sky-600"
              >
                <Upload className="h-3.5 w-3.5" />
                上传文件批量导入
              </button>
            </div>
            <input
              ref={issueUploadRef}
              type="file"
              accept=".csv,.xlsx,.xls"
              className="hidden"
              onChange={(event) => {
                const file = event.target.files?.[0];
                if (!file) return;
                setRecipients((prev) => [
                  ...prev,
                  { id: createRecipient(prev.length + 1).id, userId: "BATCH001", mobile: "13910000001", memberNo: "HYB001" },
                  { id: createRecipient(prev.length + 2).id, userId: "BATCH002", mobile: "13910000002", memberNo: "HYB002" },
                  { id: createRecipient(prev.length + 3).id, userId: "BATCH003", mobile: "13910000003", memberNo: "HYB003" },
                ]);
                setIssueNotice(`已从 ${file.name} 模拟导入 3 条投放对象。`);
                event.target.value = "";
              }}
            />
          </div>
          <div className="space-y-3">
            {recipients.map((recipient, index) => (
              <div key={recipient.id} className="rounded-2xl border border-slate-200 bg-slate-50 p-3">
                <div className="mb-3 flex items-center justify-between">
                  <div className="text-sm font-medium text-slate-800">用户 {index + 1}</div>
                  {recipients.length > 1 ? (
                    <button
                      type="button"
                      onClick={() => setRecipients((prev) => prev.filter((item) => item.id !== recipient.id))}
                      className="inline-flex items-center gap-1 text-xs text-rose-500"
                    >
                      <Trash2 className="h-3.5 w-3.5" />
                      删除
                    </button>
                  ) : null}
                </div>
                <div className="space-y-3">
                  <Input
                    value={recipient.userId}
                    onChange={(value) =>
                      setRecipients((prev) => prev.map((item) => (item.id === recipient.id ? { ...item, userId: value } : item)))
                    }
                    placeholder="请输入用户ID"
                  />
                  <Input
                    value={recipient.mobile}
                    onChange={(value) =>
                      setRecipients((prev) => prev.map((item) => (item.id === recipient.id ? { ...item, mobile: value } : item)))
                    }
                    placeholder="请输入手机号"
                  />
                  <Input
                    value={recipient.memberNo}
                    onChange={(value) =>
                      setRecipients((prev) => prev.map((item) => (item.id === recipient.id ? { ...item, memberNo: value } : item)))
                    }
                    placeholder="请输入会员卡号"
                  />
                </div>
              </div>
            ))}
          </div>
        </div>

        <div className="rounded-[24px] border border-slate-200 bg-white p-4">
          <div className="mb-3 text-base font-semibold text-slate-900">添加券</div>
          <MobileCouponPicker
            selectedCoupon={selectedCoupon}
            onSelect={(coupon) => {
              setSelectedCoupon(coupon);
              setIssueNotice("");
            }}
            onShowOrgDetail={(title, names) => setOrgDetail({ title, names })}
          />
        </div>

        {issueNotice ? (
          <div className="rounded-2xl border border-emerald-200 bg-emerald-50 px-4 py-3 text-sm text-emerald-700">
            {issueNotice}
          </div>
        ) : null}
      </div>
    </MobileShell>
  );

  const renderIssueRecords = () => (
    <MobileShell title="后台发券记录" showBack onBack={() => setView("home")}>
      <div className="space-y-4">
        <div className="rounded-[24px] border border-slate-200 bg-white p-4">
          <div className="mb-3 text-base font-semibold text-slate-900">筛选条件</div>
          <div className="space-y-4">
            <div>
              <Label>任务编号</Label>
              <Input value={issueRecordTaskId} onChange={setIssueRecordTaskId} placeholder="请输入任务编号" />
            </div>
            <div>
              <Label>标题</Label>
              <Input value={issueRecordTitle} onChange={setIssueRecordTitle} placeholder="请输入标题" />
            </div>
            <div>
              <Label>备注</Label>
              <Input value={issueRecordRemark} onChange={setIssueRecordRemark} placeholder="请输入备注" />
            </div>
            <div className="grid grid-cols-2 gap-3">
              <div>
                <Label>发券方</Label>
                <MobileSelect value={issueRecordIssuerType} onChange={handleIssueRecordIssuerTypeChange} options={ORG_TYPE_OPTIONS} />
              </div>
              <div>
                <Label>投放状态</Label>
                <MobileSelect value={issueRecordStatus} onChange={setIssueRecordStatus} options={ISSUE_TASK_STATUS_OPTIONS} />
              </div>
            </div>
            <div>
              <Label>发券方名称</Label>
              <MobileOrgPicker
                value={issueRecordIssuerName}
                onChange={setIssueRecordIssuerName}
                placeholder="请选择发券方名称"
                allowedNames={issueRecordIssuerAllowedNames}
              />
            </div>
            <div>
              <Label>投放时间</Label>
              <div className="grid grid-cols-[1fr,auto,1fr] items-center gap-2">
                <Input value={issueRecordStartTime} onChange={setIssueRecordStartTime} placeholder="开始时间" />
                <span className="text-xs text-slate-400">至</span>
                <Input value={issueRecordEndTime} onChange={setIssueRecordEndTime} placeholder="结束时间" />
              </div>
            </div>
            <button
              type="button"
              onClick={resetIssueRecordFilters}
              className="w-full rounded-2xl border border-slate-200 bg-white py-3 text-sm font-medium text-slate-700 hover:bg-slate-50"
            >
              重置筛选
            </button>
          </div>
        </div>

        <div className="flex items-center px-1 text-sm text-slate-500">
          <span>
            共 <span className="font-semibold text-slate-900">{filteredIssueRecords.length}</span> 条发券任务
          </span>
        </div>

        <div className="space-y-3">
          {filteredIssueRecords.length === 0 ? (
            <div className="rounded-[24px] border border-dashed border-slate-200 bg-white px-4 py-8 text-center text-sm text-slate-400">
              暂无匹配的发券任务
            </div>
          ) : (
            filteredIssueRecords.map((item) => (
              <div key={item.id} className="rounded-[24px] border border-slate-200 bg-white p-4 shadow-sm">
                <div className="mb-3 flex items-start justify-between gap-3">
                  <div className="min-w-0">
                    <div className="truncate text-base font-semibold text-slate-900">{item.title}</div>
                    <div className="mt-1 text-xs text-slate-500">{item.id}</div>
                  </div>
                  <button
                    type="button"
                    onClick={() => {
                      setSelectedIssueRecord(item);
                      setView("issueRecordDetail");
                    }}
                    className="shrink-0 rounded-2xl bg-sky-500 px-4 py-2 text-sm font-medium text-white hover:bg-sky-600"
                  >
                    查看
                  </button>
                </div>
                <div className="space-y-2">
                  <InfoRow label="投放状态" value={<Tag tone={issueTaskStatusTone(item.status)}>{item.status}</Tag>} />
                  <InfoRow label="投放时间" value={item.issueAt} />
                  <InfoRow label="发券方主体" value={item.issuerOrgName} />
                  <InfoRow label="投放对象数" value={item.targetCount} />
                </div>
              </div>
            ))
          )}
        </div>
      </div>
    </MobileShell>
  );

  const renderIssueRecordDetail = () => {
    const record = selectedIssueRecord;
    if (!record) return renderIssueRecords();

    return (
      <MobileShell title="发券任务详情" showBack onBack={() => setView("issueRecords")}>
        <div className="space-y-4">
          <div className="rounded-[24px] border border-slate-200 bg-white p-4">
            <div className="mb-3 flex items-start justify-between gap-3">
              <div className="min-w-0">
                <div className="truncate text-base font-semibold text-slate-900">{record.title}</div>
                <div className="mt-1 text-xs text-slate-500">{record.id}</div>
              </div>
              <Tag tone={issueTaskStatusTone(record.status)}>{record.status}</Tag>
            </div>
            <InfoRow label="投放时间" value={record.issueAt} />
          </div>

          <div className="rounded-[24px] border border-slate-200 bg-white p-4">
            <div className="mb-3 text-base font-semibold text-slate-900">任务信息</div>
            <div className="space-y-2">
              <InfoRow label="任务编号" value={<span className="font-medium text-sky-700">{record.id}</span>} />
              <InfoRow label="标题" value={record.title} />
              <InfoRow label="发券渠道" value={record.channel} />
              <InfoRow label="发券方主体" value={record.issuerOrgName} />
              <InfoRow label="发券方类型" value={record.issuerOrgType} />
              <InfoRow label="投放状态" value={<Tag tone={issueTaskStatusTone(record.status)}>{record.status}</Tag>} />
              <InfoRow label="投放时间" value={record.issueAt} />
              <InfoRow label="备注" value={record.remark || "-"} />
            </div>
          </div>

          <div className="rounded-[24px] border border-slate-200 bg-white p-4">
            <div className="mb-3 text-base font-semibold text-slate-900">投放结果</div>
            <div className="space-y-2">
              <InfoRow label="投放对象数" value={record.targetCount} />
              <InfoRow label="发券券数" value={record.couponCount} />
              <InfoRow label="发券成功量" value={<span className="font-medium text-emerald-700">{record.successCount}</span>} />
              <InfoRow label="发券失败量" value={<span className="font-medium text-rose-600">{record.failCount}</span>} />
            </div>
          </div>

          <div className="rounded-[24px] border border-slate-200 bg-white p-4">
            <div className="mb-3 text-base font-semibold text-slate-900">其他信息</div>
            <div className="space-y-2">
              <InfoRow label="最后修改时间" value={record.updatedAt} />
              <InfoRow label="最后修改人" value={record.updatedBy} />
            </div>
          </div>
        </div>
      </MobileShell>
    );
  };

  const renderWriteOff = () => (
    <MobileShell
      title="券核销"
      showBack
      onBack={() => setView("home")}
      footer={
        matchedWriteOff ? (
          <button
            type="button"
            disabled={!writeOffValid}
            onClick={handleWriteOffSubmit}
            className={`w-full rounded-2xl py-3 text-sm font-medium text-white ${
              writeOffValid ? "bg-sky-500 hover:bg-sky-600" : "cursor-not-allowed bg-sky-200"
            }`}
          >
            核销
          </button>
        ) : null
      }
    >
      <div className="space-y-4">
        <div className="rounded-[24px] border border-slate-200 bg-white p-4">
          <Label required>券码</Label>
          <div className="space-y-3">
            <Input value={writeOffCode} onChange={setWriteOffCode} placeholder="请输入券码" />
            <div className="text-xs text-slate-500">示例可用券码：123</div>
            <div className="grid grid-cols-2 gap-3">
              <button
                type="button"
                onClick={handleWriteOffSearch}
                className="inline-flex h-11 items-center justify-center gap-2 rounded-2xl bg-sky-500 px-4 text-sm font-medium text-white hover:bg-sky-600"
              >
                <Search className="h-4 w-4" />
                校验
              </button>
              <button
                type="button"
                onClick={handleWriteOffScan}
                className="inline-flex h-11 items-center justify-center gap-2 rounded-2xl border border-slate-200 bg-white px-4 text-sm font-medium text-slate-700 hover:bg-slate-50"
              >
                <QrCode className="h-4 w-4" />
                扫码核销
              </button>
            </div>
            <input
              ref={writeOffScanInputRef}
              type="file"
              accept="image/*"
              capture="environment"
              className="hidden"
              onChange={(event) => {
                handleWriteOffScanFile(event.target.files?.[0]);
                event.target.value = "";
              }}
            />
          </div>
        </div>

        {writeOffScanHint ? (
          <div className="rounded-2xl border border-sky-200 bg-sky-50 px-4 py-3 text-sm text-sky-700">
            {writeOffScanHint}
          </div>
        ) : null}

        {writeOffSearched && !matchedWriteOff ? (
          <div className="rounded-2xl border border-amber-200 bg-amber-50 px-4 py-3 text-sm text-amber-700">
            未找到可核销券码，请确认后重试。
          </div>
        ) : null}

        {matchedWriteOff ? (
          <>
            <div className="rounded-[24px] border border-slate-200 bg-white p-4">
              <div className="mb-3 text-base font-semibold text-slate-900">券信息</div>
              <div className="space-y-2">
                <InfoRow label="券模板编号" value={matchedWriteOff.templateId} />
                <InfoRow label="券码来源" value={matchedWriteOff.codeSource} />
                <InfoRow label="券创建方" value={matchedWriteOff.creator} />
                <InfoRow label="券类型" value={matchedWriteOff.couponType} />
                <InfoRow label="券名称" value={matchedWriteOff.couponName} />
                <InfoRow label="券码" value={matchedWriteOff.couponCode} />
                <InfoRow label="券状态" value={<Tag tone="green">{matchedWriteOff.couponStatus}</Tag>} />
                <InfoRow
                  label="券说明信息"
                  value={
                    <button
                      type="button"
                      onClick={() => setContentModal({ title: "券说明信息详情", content: matchedWriteOff.benefit })}
                      className="text-sky-600 hover:text-sky-700"
                    >
                      查看
                    </button>
                  }
                />
                <InfoRow label="券码有效期" value={`${matchedWriteOff.effectiveAt} 至 ${matchedWriteOff.expireAt}`} />
                <InfoRow label="可用时段" value={matchedWriteOff.availablePeriod} />
              </div>
            </div>

            <div className="rounded-[24px] border border-slate-200 bg-white p-4">
              <div className="mb-3 text-base font-semibold text-slate-900">用户信息</div>
              <div className="space-y-2">
                <InfoRow label="用户昵称" value={matchedWriteOff.userNickname} />
                <InfoRow label="用户手机号" value={matchedWriteOff.userMobile} />
                <InfoRow label="UID" value={matchedWriteOff.uid} />
              </div>
            </div>

            <div className="rounded-[24px] border border-slate-200 bg-white p-4">
              <div className="mb-3 text-base font-semibold text-slate-900">核销信息</div>
              <div className="space-y-4">
                <InfoRow label="券使用状态" value={<Tag tone="blue">未使用</Tag>} />
                <InfoRow label="剩余可用张数" value={`${matchedWriteOff.userTemplateAvailableCount} 张`} />
                <div>
                  <Label required>核销数量</Label>
                  <Input value={writeOffQuantity} onChange={(value) => setWriteOffQuantity(value.replace(/[^0-9]/g, ""))} placeholder="请输入核销数量" />
                  <div className="mt-2 text-xs text-slate-500">最多一次批量核销 200 张，且不可超过当前剩余可用张数。</div>
                </div>
                <div>
                  <Label required>券核销主体</Label>
                  <MobileOrgPicker
                    value={writeOffSubject}
                    onChange={(value) => {
                      setWriteOffSubject(value);
                      setWriteOffNotice("");
                    }}
                    placeholder="请选择券核销主体"
                    allowedNames={allowedWriteOffSubjects}
                  />
                </div>
                <InfoRow label="券核销方类型" value={writeOffSubjectType} />
                <InfoRow label="核销业务" value={matchedWriteOff.verifierBusiness} />
                <InfoRow label="核销时间" value="待核销" />
                <InfoRow label="核销人账号" value="cashier_demo_01" />
              </div>
            </div>

            {writeOffNotice ? (
              <div className="rounded-2xl border border-emerald-200 bg-emerald-50 px-4 py-3 text-sm text-emerald-700">
                {writeOffNotice}
              </div>
            ) : null}
          </>
        ) : null}
      </div>
    </MobileShell>
  );

  const renderWriteOffRecords = () => (
    <MobileShell title="券核销记录查看" showBack onBack={() => setView("home")}>
      <div className="space-y-4">
        <div className="rounded-[24px] border border-slate-200 bg-white p-4">
          <div className="mb-3 text-base font-semibold text-slate-900">筛选条件</div>
          <div className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <Label>券模板编号</Label>
                <Input value={writeOffRecordTemplateId} onChange={setWriteOffRecordTemplateId} placeholder="模板编号" />
              </div>
              <div>
                <Label>券模板名称</Label>
                <Input value={writeOffRecordCouponName} onChange={setWriteOffRecordCouponName} placeholder="模板名称" />
              </div>
              <div>
                <Label>券码</Label>
                <Input value={writeOffRecordCouponCode} onChange={setWriteOffRecordCouponCode} placeholder="券码" />
              </div>
              <div>
                <Label>用户昵称</Label>
                <Input value={writeOffRecordUserNickname} onChange={setWriteOffRecordUserNickname} placeholder="用户昵称" />
              </div>
              <div>
                <Label>手机号</Label>
                <Input value={writeOffRecordUserMobile} onChange={setWriteOffRecordUserMobile} placeholder="手机号" />
              </div>
              <div>
                <Label>UID</Label>
                <Input value={writeOffRecordUid} onChange={setWriteOffRecordUid} placeholder="UID" />
              </div>
            </div>
            <div className="grid grid-cols-2 gap-3">
              <div>
                <Label>核销方类型</Label>
                <MobileSelect value={writeOffRecordVerifierType} onChange={handleWriteOffRecordVerifierTypeChange} options={ORG_TYPE_OPTIONS} />
              </div>
              <div>
                <Label>使用状态</Label>
                <MobileSelect value={writeOffRecordUsageStatus} onChange={setWriteOffRecordUsageStatus} options={USAGE_STATUS_OPTIONS} />
              </div>
            </div>
            <div>
              <Label>券核销方</Label>
              <MobileOrgPicker
                value={writeOffRecordVerifierName}
                onChange={setWriteOffRecordVerifierName}
                placeholder="请选择核销方"
                allowedNames={writeOffRecordVerifierAllowedNames}
              />
            </div>
            <div>
              <Label>核销时间</Label>
              <div className="grid grid-cols-[1fr,auto,1fr] items-center gap-2">
                <Input value={writeOffRecordStartTime} onChange={setWriteOffRecordStartTime} placeholder="开始时间" />
                <span className="text-xs text-slate-400">至</span>
                <Input value={writeOffRecordEndTime} onChange={setWriteOffRecordEndTime} placeholder="结束时间" />
              </div>
            </div>
            <div className="grid grid-cols-2 gap-3">
              <div>
                <Label>核销人账号</Label>
                <Input value={writeOffRecordVerifierAccount} onChange={setWriteOffRecordVerifierAccount} placeholder="请输入账号" />
              </div>
              <div>
                <Label>核销业务</Label>
                <MobileSelect value={writeOffRecordBusiness} onChange={setWriteOffRecordBusiness} options={VERIFIER_BUSINESS_OPTIONS} />
              </div>
            </div>
            <button
              type="button"
              onClick={resetWriteOffRecordFilters}
              className="w-full rounded-2xl border border-slate-200 bg-white py-3 text-sm font-medium text-slate-700 hover:bg-slate-50"
            >
              重置筛选
            </button>
          </div>
        </div>

        <div className="flex items-center px-1 text-sm text-slate-500">
          <span>
            共 <span className="font-semibold text-slate-900">{filteredWriteOffRecords.length}</span> 条核销记录
          </span>
        </div>

        <div className="space-y-3">
          {filteredWriteOffRecords.length === 0 ? (
            <div className="rounded-[24px] border border-dashed border-slate-200 bg-white px-4 py-8 text-center text-sm text-slate-400">
              暂无匹配的核销记录
            </div>
          ) : (
            filteredWriteOffRecords.map((item) => (
              <div key={item.id} className="rounded-[24px] border border-slate-200 bg-white p-4 shadow-sm">
                <div className="mb-3 flex items-start justify-between gap-3">
                  <div className="min-w-0">
                    <div className="truncate text-base font-semibold text-slate-900">{item.couponName}</div>
                    <div className="mt-1 text-xs text-slate-500">{item.id}</div>
                  </div>
                  <button
                    type="button"
                    onClick={() => {
                      setSelectedWriteOffRecord(item);
                      setView("writeOffRecordDetail");
                    }}
                    className="shrink-0 rounded-2xl bg-sky-500 px-4 py-2 text-sm font-medium text-white hover:bg-sky-600"
                  >
                    查看
                  </button>
                </div>
                <div className="space-y-2">
                  <InfoRow label="券模板名称" value={item.couponName} />
                  <InfoRow label="券模板编号" value={<span className="font-medium text-sky-700">{item.templateId}</span>} />
                  <InfoRow label="核销时间" value={item.verifiedAt} />
                  <InfoRow label="券码类型" value={item.codeSource} />
                </div>
              </div>
            ))
          )}
        </div>
      </div>
    </MobileShell>
  );

  const renderWriteOffRecordDetail = () => {
    const record = selectedWriteOffRecord;
    if (!record) return renderWriteOffRecords();

    return (
      <MobileShell title="核销详情" showBack onBack={() => setView("writeOffRecords")}>
        <div className="space-y-4">
          <div className="rounded-[24px] border border-slate-200 bg-white p-4">
            <div className="mb-3 flex items-start justify-between gap-3">
              <div className="min-w-0">
                <div className="truncate text-base font-semibold text-slate-900">{record.couponName}</div>
                <div className="mt-1 text-xs text-slate-500">{record.id}</div>
              </div>
              <Tag tone={usageTone(record.couponUsageStatus)}>{record.couponUsageStatus}</Tag>
            </div>
            <InfoRow label="核销时间" value={record.verifiedAt} />
          </div>

          <div className="rounded-[24px] border border-slate-200 bg-white p-4">
            <div className="mb-3 text-base font-semibold text-slate-900">券基础信息</div>
            <div className="space-y-2">
              <InfoRow label="券模板编号" value={<span className="font-medium text-sky-700">{record.templateId}</span>} />
              <InfoRow label="券码来源" value={record.codeSource} />
              <InfoRow label="券模板创建方" value={record.creator} />
              <InfoRow label="三方名" value={record.thirdParty} />
              <InfoRow label="券类型" value={record.couponType} />
              <InfoRow label="券名称" value={record.couponName} />
              <InfoRow label="券码" value={<span className="font-medium text-sky-700">{record.couponCode}</span>} />
              <InfoRow label="券状态" value={<Tag tone={record.couponStatus === "正常" ? "green" : "orange"}>{record.couponStatus}</Tag>} />
              <InfoRow label="券码有效期" value={formatWriteOffValidity(record)} />
            </div>
          </div>

          <div className="rounded-[24px] border border-slate-200 bg-white p-4">
            <div className="mb-3 text-base font-semibold text-slate-900">归属用户信息</div>
            <div className="space-y-2">
              <InfoRow label="用户昵称" value={record.userNickname} />
              <InfoRow label="手机号" value={record.userMobile} />
              <InfoRow label="UID" value={<span className="text-sky-700">{record.uid}</span>} />
            </div>
          </div>

          <div className="rounded-[24px] border border-slate-200 bg-white p-4">
            <div className="mb-3 text-base font-semibold text-slate-900">核销信息</div>
            <div className="space-y-2">
              <InfoRow label="券使用状态" value={<Tag tone={usageTone(record.couponUsageStatus)}>{record.couponUsageStatus}</Tag>} />
              <InfoRow label="券核销方类型" value={record.verifierType} />
              <InfoRow label="券核销主体" value={record.verifierName} />
              <InfoRow label="核销业务" value={record.verifierBusiness} />
              <InfoRow label="核销时间" value={record.verifiedAt} />
              <InfoRow label="核销人账号" value={record.verifierAccount} />
            </div>
          </div>
        </div>
      </MobileShell>
    );
  };

  const renderRevoke = () => (
    <MobileShell
      title="券撤销核销"
      showBack
      onBack={() => setView("home")}
      footer={
        matchedRevoke ? (
          <button
            type="button"
            disabled={!revokeCanSubmit}
            onClick={handleRevokeSubmit}
            className={`w-full rounded-2xl py-3 text-sm font-medium text-white ${
              revokeCanSubmit ? "bg-sky-500 hover:bg-sky-600" : "cursor-not-allowed bg-sky-200"
            }`}
          >
            退券
          </button>
        ) : null
      }
    >
      <div className="space-y-4">
        <div className="rounded-[24px] border border-slate-200 bg-white p-4">
          <Label required>券码</Label>
          <div className="flex gap-3">
            <div className="flex-1">
              <Input value={revokeCode} onChange={setRevokeCode} placeholder="请输入券码" />
              <div className="mt-2 text-xs text-slate-500">示例可用券码：123</div>
            </div>
            <button
              type="button"
              onClick={handleRevokeSearch}
              className="inline-flex h-11 items-center justify-center gap-2 rounded-2xl bg-sky-500 px-4 text-sm font-medium text-white hover:bg-sky-600"
            >
              <Search className="h-4 w-4" />
              搜索
            </button>
          </div>
        </div>

        {revokeSearched && !matchedRevoke ? (
          <div className="rounded-2xl border border-amber-200 bg-amber-50 px-4 py-3 text-sm text-amber-700">
            未找到对应券码，请确认后重试。
          </div>
        ) : null}

        {matchedRevoke ? (
          <>
            <div className="rounded-[24px] border border-slate-200 bg-white p-4">
              <div className="mb-3 text-base font-semibold text-slate-900">券信息</div>
              <InfoRow label="券名称" value={matchedRevoke.couponName} />
            </div>

            <div className="rounded-[24px] border border-slate-200 bg-white p-4">
              <div className="mb-3 text-base font-semibold text-slate-900">核销信息</div>
              <div className="space-y-2">
                <InfoRow label="券核销方类型" value={matchedRevoke.verifierType} />
                <InfoRow label="券核销主体" value={matchedRevoke.verifierName} />
                <InfoRow label="核销业务" value={matchedRevoke.verifierBusiness} />
                <InfoRow label="核销时间" value={matchedRevoke.verifiedAt} />
                <InfoRow label="用户昵称" value={matchedRevoke.userNickname} />
                <InfoRow label="用户手机号" value={matchedRevoke.userMobile} />
              </div>
            </div>

            <div className="rounded-[24px] border border-slate-200 bg-white p-4">
              <div className="mb-3 text-base font-semibold text-slate-900">撤销原因</div>
              <div className="space-y-3 text-sm text-slate-700">
                {[
                  { key: "staffMistake", label: "由于服务人员失误，多核销了一张" },
                  { key: "wrongCoupon", label: "核销错了，应该核销其他的券" },
                ].map((item) => (
                  <label key={item.key} className="flex items-start gap-3">
                    <input
                      type="checkbox"
                      checked={revokeReasons.includes(item.key)}
                      onChange={() =>
                        setRevokeReasons((prev) =>
                          prev.includes(item.key) ? prev.filter((reason) => reason !== item.key) : [...prev, item.key],
                        )
                      }
                      className="mt-1"
                    />
                    <span>{item.label}</span>
                  </label>
                ))}
                <label className="flex items-start gap-3">
                  <input
                    type="checkbox"
                    checked={revokeReasons.includes("other")}
                    onChange={() =>
                      setRevokeReasons((prev) => (prev.includes("other") ? prev.filter((reason) => reason !== "other") : [...prev, "other"]))
                    }
                    className="mt-1"
                  />
                  <span>其他</span>
                </label>
                <Input value={otherReason} onChange={setOtherReason} placeholder="请输入其他撤销原因" disabled={!revokeReasons.includes("other")} />
              </div>
            </div>

            {revokeNotice ? (
              <div className="rounded-2xl border border-emerald-200 bg-emerald-50 px-4 py-3 text-sm text-emerald-700">
                {revokeNotice}
              </div>
            ) : null}
          </>
        ) : null}
      </div>
    </MobileShell>
  );

  const renderCurrentView = () => {
    if (view === "home") return renderHome();
    if (view === "issue") return renderIssue();
    if (view === "issueRecords") return renderIssueRecords();
    if (view === "issueRecordDetail") return renderIssueRecordDetail();
    if (view === "writeOff") return renderWriteOff();
    if (view === "writeOffRecords") return renderWriteOffRecords();
    if (view === "writeOffRecordDetail") return renderWriteOffRecordDetail();
    return renderRevoke();
  };

  return (
    <div className="min-h-screen bg-slate-100 px-6 py-8 text-slate-900">
      <div className="mx-auto max-w-[1200px]">
        <div className="mb-6">
          <div className="text-3xl font-semibold tracking-tight text-slate-900">移动端操作</div>
          <div className="mt-2 text-sm text-slate-500">将后台的发券、券核销、券撤销核销迁移成移动端工作流，便于移动场景下快速操作。</div>
        </div>

        <div className="flex justify-center">
          {renderCurrentView()}
        </div>
      </div>

      {contentModal ? (
        <ContentModal title={contentModal.title} content={contentModal.content} onClose={() => setContentModal(null)} />
      ) : null}
      {orgDetail ? (
        <ContentModal
          title={orgDetail.title}
          content={orgDetail.names
            .map((name) => {
              const meta = ORG_MAP[name];
              return meta ? `${name}（${meta.type}）\n${meta.path}` : name;
            })
            .join("\n\n")}
          onClose={() => setOrgDetail(null)}
        />
      ) : null}
    </div>
  );
}

console.assert(couponCandidatesSeed.length >= 3, "移动端发券示例券至少应包含 3 条");
console.assert(writeOffSeed.some((item) => item.couponCode === "123"), "移动端券核销示例券码应包含 123");
console.assert(revokeSeed.some((item) => item.couponCode === "123"), "移动端券撤销核销示例券码应包含 123");
console.assert(issueRecordsSeed.length >= 3, "移动端后台发券任务示例数据至少应包含 3 条");
console.assert(writeOffRecordsSeed.length >= 3, "移动端券核销记录示例数据至少应包含 3 条");
