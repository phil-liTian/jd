import React, { useEffect, useMemo, useRef, useState } from "react";
import {
  Building2,
  Check,
  ChevronDown,
  Download,
  Eye,
  FolderTree,
  ListFilter,
  Pencil,
  Plus,
  RefreshCcw,
  Search,
  Send,
  Trash2,
  Upload,
  X,
} from "lucide-react";

type BatchIssueChannel = "后台发券";
type BatchIssueStatus = "已投放" | "待投放" | "投放中" | "锁定" | "处理失败";
type OrgNode = {
  id: string;
  name: string;
  type: "集团" | "项目组" | "项目" | "项目子节点";
  children?: OrgNode[];
};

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
  validity: string;
  verifierOrgNames: string[];
  totalStock: number;
  availableStock: number;
  updatedAt: string;
};

type SelectedCoupon = CouponCandidate & {
  issueCount: string;
  perUserLimit: string;
};

type IssueDetailRow = {
  id: string;
  templateId: string;
  creatorDisplay: string;
  couponType: string;
  couponName: string;
  couponCode: string;
  userId: string;
  memberNo: string;
  mobile: string;
  abnormalUser: "是" | "否";
  issueStatus: "成功" | "失败";
  description: string;
};

type BatchIssueTaskRow = {
  id: string;
  title: string;
  remark: string;
  channel: BatchIssueChannel;
  issuerSubject: string;
  issuerSubjectType: OrgNode["type"];
  status: BatchIssueStatus;
  targetCount: number;
  couponCount: number;
  issueAt: string;
  successCount: number;
  failCount: number;
  updatedAt: string;
  updatedBy: string;
  recipients: RecipientRow[];
  coupons: SelectedCoupon[];
};

type EditorFormState = {
  mode: "create" | "edit";
  taskId?: string;
  channel: BatchIssueChannel;
  title: string;
  remark: string;
  issuerSubject: string;
  recipients: RecipientRow[];
  coupons: SelectedCoupon[];
};

type DetailState = { task: BatchIssueTaskRow; title: string } | null;
type OrgDetailState = { title: string; names: string[] } | null;

const selectOptions = {
  status: ["全部", "已投放", "待投放", "投放中", "锁定", "处理失败"],
  couponType: ["全部", "代金券", "折扣券", "兑换券", "停车券", "优惠券", "入场券"],
} as const;
const orgTypeOptions = ["全部", "集团", "项目组", "项目", "项目子节点"] as const;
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

const couponCandidatesSeed: CouponCandidate[] = [
  {
    id: "BC001",
    couponType: "代金券",
    templateId: "QM202604020004",
    couponName: "春季满100减20券",
    creatorDisplay: "星汇商业集团 / 华东一区",
    validity: "领取后7天有效",
    verifierOrgNames: ["上海静安项目", "上海静安项目 / 服务台"],
    totalStock: 5000,
    availableStock: 3288,
    updatedAt: "2026-04-09 10:15:07",
  },
  {
    id: "BC002",
    couponType: "折扣券",
    templateId: "QM202604020005",
    couponName: "周末餐饮88折券",
    creatorDisplay: "星汇商业集团 / 华东一区",
    validity: "领取后当日有效",
    verifierOrgNames: ["南京河西项目", "南京河西项目 / 西广场"],
    totalStock: 6000,
    availableStock: 2140,
    updatedAt: "2026-04-09 09:50:12",
  },
  {
    id: "BC003",
    couponType: "停车券",
    templateId: "QM202604020006",
    couponName: "停车2小时券",
    creatorDisplay: "万象零售集团 / 华中",
    validity: "领取后30天有效",
    verifierOrgNames: ["武汉天地项目", "武汉天地项目 / 停车场"],
    totalStock: 12000,
    availableStock: 6500,
    updatedAt: "2026-04-09 11:02:31",
  },
  {
    id: "BC004",
    couponType: "兑换券",
    templateId: "QM202604020007",
    couponName: "咖啡兑换券",
    creatorDisplay: "万象零售集团 / 华中",
    validity: "固定时间有效",
    verifierOrgNames: ["长沙梅溪湖项目", "长沙梅溪湖项目 / 客服台"],
    totalStock: 4000,
    availableStock: 1500,
    updatedAt: "2026-04-09 12:08:40",
  },
  {
    id: "BC005",
    couponType: "入场券",
    templateId: "QM202604020011",
    couponName: "展会入场权益券",
    creatorDisplay: "CRM演示集团-测试 / 集团直营项目F",
    validity: "领取后15天有效",
    verifierOrgNames: ["集团直营项目F", "集团直营项目F / 客服中心"],
    totalStock: 800,
    availableStock: 560,
    updatedAt: "2026-04-09 13:45:18",
  },
];

const ORG_META: Record<string, { type: "集团" | "项目组" | "项目" | "项目子节点"; path: string }> = {
  星汇商业集团: { type: "集团", path: "星汇商业集团" },
  华东一区: { type: "项目组", path: "星汇商业集团 / 华东一区" },
  上海静安项目: { type: "项目", path: "星汇商业集团 / 华东一区 / 上海静安项目" },
  "上海静安项目 / 服务台": { type: "项目子节点", path: "星汇商业集团 / 华东一区 / 上海静安项目 / 服务台" },
  南京河西项目: { type: "项目", path: "星汇商业集团 / 华东一区 / 南京河西项目" },
  "南京河西项目 / 西广场": { type: "项目子节点", path: "星汇商业集团 / 华东一区 / 南京河西项目 / 西广场" },
  万象零售集团: { type: "集团", path: "万象零售集团" },
  华中: { type: "项目组", path: "万象零售集团 / 华中" },
  武汉天地项目: { type: "项目", path: "万象零售集团 / 华中 / 武汉天地项目" },
  "武汉天地项目 / 停车场": { type: "项目子节点", path: "万象零售集团 / 华中 / 武汉天地项目 / 停车场" },
  长沙梅溪湖项目: { type: "项目", path: "万象零售集团 / 华中 / 长沙梅溪湖项目" },
  "长沙梅溪湖项目 / 客服台": { type: "项目子节点", path: "万象零售集团 / 华中 / 长沙梅溪湖项目 / 客服台" },
  "CRM演示集团-测试": { type: "集团", path: "CRM演示集团-测试" },
  集团直营项目F: { type: "项目", path: "CRM演示集团-测试 / 集团直营项目F" },
  "集团直营项目F / 客服中心": { type: "项目子节点", path: "CRM演示集团-测试 / 集团直营项目F / 客服中心" },
};

const ACCOUNT_LINKED_ORG_NAMES = [
  "星汇商业集团",
  "华东一区",
  "上海静安项目",
  "上海静安项目 / 服务台",
  "南京河西项目",
  "南京河西项目 / 西广场",
] as const;
const CURRENT_CONTEXT_ISSUER_NAME = "上海静安项目";

const flattenOrgs = (nodes: OrgNode[], parent = ""): Array<OrgNode & { path: string }> =>
  nodes.flatMap((node) => {
    const path = parent ? `${parent} / ${node.name}` : node.name;
    return [{ ...node, path }, ...flattenOrgs(node.children || [], path)];
  });

const ORG_LIST = flattenOrgs(ORG_TREE);
const ORG_ANCESTRY_MAP: Record<string, string[]> = {};

function buildOrgAncestryMap(nodes: OrgNode[], parents: string[] = []) {
  nodes.forEach((node) => {
    ORG_ANCESTRY_MAP[node.name] = [...parents, node.name];
    buildOrgAncestryMap(node.children || [], [...parents, node.name]);
  });
}

buildOrgAncestryMap(ORG_TREE);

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

function collectSelectableNames(names: string[]) {
  const selected = new Set<string>();
  names.forEach((name) => {
    (ORG_ANCESTRY_MAP[name] || [name]).forEach((item) => selected.add(item));
  });
  return Array.from(selected);
}

const tasksSeed: BatchIssueTaskRow[] = [
  {
    id: "BI202604090001",
    title: "后台白名单补发券",
    remark: "客服补偿场景使用",
    channel: "后台发券",
    issuerSubject: "上海静安项目",
    issuerSubjectType: "项目",
    status: "已投放",
    targetCount: 120,
    couponCount: 1,
    issueAt: "2026-04-09 09:10:25",
    successCount: 120,
    failCount: 0,
    updatedAt: "2026-04-09 09:10:29",
    updatedBy: "mc_issue_01",
    recipients: [
      { id: "R-1", userId: "U12001", mobile: "13900000001", memberNo: "HY12001" },
      { id: "R-2", userId: "U12002", mobile: "13900000002", memberNo: "HY12002" },
    ],
    coupons: [{ ...couponCandidatesSeed[0], issueCount: "120", perUserLimit: "1" }],
  },
  {
    id: "BI202604090002",
    title: "会员生日补发券",
    remark: "生日权益补发",
    channel: "后台发券",
    issuerSubject: "南京河西项目",
    issuerSubjectType: "项目",
    status: "投放中",
    targetCount: 380,
    couponCount: 2,
    issueAt: "2026-04-09 10:42:18",
    successCount: 350,
    failCount: 0,
    updatedAt: "2026-04-09 10:48:13",
    updatedBy: "ma_task_bot",
    recipients: [
      { id: "R-3", userId: "MA30001", mobile: "13810000001", memberNo: "" },
      { id: "R-4", userId: "MA30002", mobile: "13810000002", memberNo: "" },
    ],
    coupons: [
      { ...couponCandidatesSeed[1], issueCount: "220", perUserLimit: "1" },
      { ...couponCandidatesSeed[3], issueCount: "160", perUserLimit: "1" },
    ],
  },
  {
    id: "BI202604090003",
    title: "首单用户补发券",
    remark: "首单激励投放",
    channel: "后台发券",
    issuerSubject: "星汇商业集团",
    issuerSubjectType: "集团",
    status: "处理失败",
    targetCount: 1030,
    couponCount: 1,
    issueAt: "2026-04-09 11:30:09",
    successCount: 1024,
    failCount: 6,
    updatedAt: "2026-04-09 11:42:31",
    updatedBy: "plan_engine",
    recipients: [
      { id: "R-5", userId: "MK50001", mobile: "13790000001", memberNo: "" },
      { id: "R-6", userId: "MK50002", mobile: "13790000002", memberNo: "" },
    ],
    coupons: [{ ...couponCandidatesSeed[2], issueCount: "1030", perUserLimit: "1" }],
  },
  {
    id: "BI202604090004",
    title: "后台停车券补发",
    remark: "售后协助处理",
    channel: "后台发券",
    issuerSubject: "上海静安项目 / 服务台",
    issuerSubjectType: "项目子节点",
    status: "待投放",
    targetCount: 36,
    couponCount: 1,
    issueAt: "2026-04-09 13:08:41",
    successCount: 0,
    failCount: 0,
    updatedAt: "2026-04-09 13:12:05",
    updatedBy: "mc_issue_08",
    recipients: [{ id: "R-7", userId: "BF70001", mobile: "13620000001", memberNo: "HY70001" }],
    coupons: [{ ...couponCandidatesSeed[2], issueCount: "36", perUserLimit: "1" }],
  },
  {
    id: "BI202604090005",
    title: "到店用户补发券",
    remark: "人群定向后台补发",
    channel: "后台发券",
    issuerSubject: "华东一区",
    issuerSubjectType: "项目组",
    status: "锁定",
    targetCount: 560,
    couponCount: 2,
    issueAt: "2026-04-09 14:20:14",
    successCount: 0,
    failCount: 0,
    updatedAt: "2026-04-09 14:20:20",
    updatedBy: "ma_ops_01",
    recipients: [
      { id: "R-8", userId: "MA80001", mobile: "13680000001", memberNo: "" },
      { id: "R-9", userId: "MA80002", mobile: "13680000002", memberNo: "" },
    ],
    coupons: [
      { ...couponCandidatesSeed[0], issueCount: "280", perUserLimit: "1" },
      { ...couponCandidatesSeed[4], issueCount: "280", perUserLimit: "1" },
    ],
  },
];

function createBlankRecipient(index = 1): RecipientRow {
  return { id: `recipient-${Date.now()}-${index}`, userId: "", mobile: "", memberNo: "" };
}

function createEditorState(mode: "create" | "edit", task?: BatchIssueTaskRow): EditorFormState {
  if (task) {
    return {
      mode,
      taskId: task.id,
      channel: task.channel,
      title: task.title,
      remark: task.remark,
      issuerSubject: task.issuerSubject,
      recipients: task.recipients.map((item, index) => ({ ...item, id: `${item.id}-${index}` })),
      coupons: task.coupons.map((item) => ({ ...item })),
    };
  }

  return {
    mode,
    channel: "后台发券",
    title: "",
    remark: "",
    issuerSubject: CURRENT_CONTEXT_ISSUER_NAME,
    recipients: [createBlankRecipient()],
    coupons: [],
  };
}

function getOrgTypeByPath(path: string) {
  const nodeName = path.split(" / ").pop()?.trim() || path.trim();
  return ORG_META[nodeName]?.type || "-";
}

function buildIssueDetailRows(task: BatchIssueTaskRow): IssueDetailRow[] {
  const recipients = task.recipients.length > 0 ? task.recipients : [createBlankRecipient()];
  const coupons = task.coupons.length > 0 ? task.coupons : [];
  const rows: IssueDetailRow[] = [];
  let seq = 1;

  recipients.forEach((recipient) => {
    coupons.forEach((coupon) => {
      if (rows.length >= 12) return;
      const failed = rows.length < task.failCount;
      const index = String(seq).padStart(4, "0");
      rows.push({
        id: `${task.id}-${index}`,
        templateId: coupon.templateId,
        creatorDisplay: coupon.creatorDisplay,
        couponType: coupon.couponType,
        couponName: coupon.couponName,
        couponCode: `KQ${coupon.templateId.replace(/[^0-9]/g, "").slice(-8)}${index}`,
        userId: recipient.userId || `USER${index}`,
        memberNo: recipient.memberNo || `HY${index}`,
        mobile: recipient.mobile || `1390000${index.slice(-4)}`,
        abnormalUser: failed ? "是" : "否",
        issueStatus: failed ? "失败" : "成功",
        description: failed ? "用户信息校验未通过，发券失败" : "发券成功",
      });
      seq += 1;
    });
  });

  return rows;
}

function Field({ label, children, wide = false }: { label: string; children: React.ReactNode; wide?: boolean }) {
  return (
    <div className={wide ? "col-span-2" : "col-span-1"}>
      <div className="mb-2 text-xs font-medium text-slate-500">{label}</div>
      {children}
    </div>
  );
}

function Input({
  value,
  onChange,
  placeholder,
}: {
  value?: string;
  onChange?: (value: string) => void;
  placeholder: string;
}) {
  return (
    <input
      value={value}
      onChange={onChange ? (event) => onChange(event.target.value) : undefined}
      placeholder={placeholder}
      className="h-10 w-full rounded-xl border border-slate-200 bg-white px-3 text-sm outline-none transition focus:border-sky-400 focus:ring-2 focus:ring-sky-100"
    />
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

function Select({
  value,
  onChange,
  options,
}: {
  value?: string;
  onChange?: (value: string) => void;
  options: readonly string[] | string[];
}) {
  return (
    <select
      value={value}
      onChange={onChange ? (event) => onChange(event.target.value) : undefined}
      className="h-10 w-full rounded-xl border border-slate-200 bg-white px-3 text-sm outline-none transition focus:border-sky-400 focus:ring-2 focus:ring-sky-100"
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
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-slate-900/30 p-4">
      <div className={`w-full ${wide ? "max-w-[1680px]" : "max-w-[820px]"} max-h-[92vh] overflow-hidden rounded-[28px] bg-white shadow-2xl`}>
        <div className="flex items-center justify-between border-b border-slate-200 px-6 py-5">
          <div className="text-lg font-semibold text-slate-900">{title}</div>
          <button type="button" onClick={onClose} className="rounded-lg p-1 text-slate-400 hover:bg-slate-100 hover:text-slate-600">
            <X className="h-5 w-5" />
          </button>
        </div>
        <div className="max-h-[calc(92vh-86px)] overflow-y-auto">{children}</div>
      </div>
    </div>
  );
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

function TextInput({
  value,
  onChange,
  placeholder,
}: {
  value: string;
  onChange: (value: string) => void;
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
        <div className="flex min-w-0 flex-1 items-center gap-2 overflow-hidden">
          <Building2 className="h-3.5 w-3.5 shrink-0 text-sky-500" />
          <span className="min-w-0 truncate">{node.name}</span>
          <span className="shrink-0 whitespace-nowrap rounded bg-slate-100 px-1.5 py-0.5 text-[10px] text-slate-500">
            {node.type}
          </span>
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

function OrgFilterPicker({
  value,
  onChange,
  allowedNames,
  placeholder,
  alignRight = false,
  panelWidth = "w-[420px]",
}: {
  value: string;
  onChange: (value: string) => void;
  allowedNames?: string[];
  placeholder: string;
  alignRight?: boolean;
  panelWidth?: string;
}) {
  const ref = useRef<HTMLDivElement>(null);
  const [open, setOpen] = useState(false);
  const [keyword, setKeyword] = useState("");
  useOutsideClick(ref, () => setOpen(false));
  const selected = value ? [value] : [];
  const selectableNames = allowedNames ? new Set(allowedNames) : undefined;
  const treeData = selectableNames ? pruneOrgTreeBySelectable(ORG_TREE, selectableNames) : ORG_TREE;
  const selectedItems: Array<OrgNode & { path: string }> = ORG_LIST.filter((item) => selected.includes(item.name));

  return (
    <div className="relative" ref={ref}>
      <button
        type="button"
        onClick={() => setOpen((v) => !v)}
        className={`flex h-10 w-full items-center justify-between rounded-xl border border-slate-200 bg-white px-3 text-left text-sm outline-none transition hover:border-slate-300 ${
          open ? "border-sky-400 ring-2 ring-sky-100" : ""
        }`}
      >
        <div className="flex min-w-0 flex-1 items-center gap-2 overflow-hidden">
          <FolderTree className="h-4 w-4 shrink-0 text-slate-400" />
          {selectedItems.length === 0 ? (
            <span className="truncate text-slate-400">{placeholder}</span>
          ) : (
            <span className="truncate text-slate-700">{selectedItems[0]?.name}</span>
          )}
        </div>
        <div className="ml-2 flex shrink-0 items-center gap-1">
          {selectedItems.length > 0 ? (
            <span
              onClick={(e) => {
                e.stopPropagation();
                onChange("");
              }}
              className="inline-flex h-5 w-5 items-center justify-center rounded-md text-slate-400 transition hover:bg-slate-100 hover:text-slate-600"
            >
              <X className="h-3.5 w-3.5" />
            </span>
          ) : null}
          <ChevronDown className="h-4 w-4 text-slate-400" />
        </div>
      </button>

      {open ? (
        <div
          className={`absolute top-[46px] z-30 max-w-[calc(100vw-64px)] rounded-2xl border border-slate-200 bg-white shadow-xl ${panelWidth} ${alignRight ? "right-0" : "left-0"}`}
        >
          <div className="border-b border-slate-100 p-3">
            <div className="mb-2 text-sm font-medium text-slate-800">组织架构</div>
            <TextInput value={keyword} onChange={setKeyword} placeholder="请输入组织名称" />
          </div>
          <div className="max-h-[340px] overflow-y-auto overflow-x-hidden p-2">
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
                  onToggle={(name) => {
                    onChange(name);
                    setOpen(false);
                  }}
                  selectableNames={selectableNames}
                />
              ))
            )}
          </div>
          <div className="flex items-center justify-between border-t border-slate-100 px-3 py-2 text-xs text-slate-500">
            <span>{selectedItems.length > 0 ? `已选择：${selectedItems[0].name}` : "未选择组织节点"}</span>
            <div className="flex items-center gap-2">
              <button
                type="button"
                onClick={() => onChange("")}
                className="rounded-lg px-3 py-1.5 hover:bg-slate-50"
              >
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

  return (
    <Modal title={state.title} onClose={onClose}>
      <div className="space-y-4 p-6">
        {state.names.map((name) => {
          const meta = ORG_META[name];
          return (
            <div key={name} className="rounded-2xl border border-slate-200 bg-slate-50 px-4 py-3">
              <div className="flex items-center gap-2">
                <span className="font-medium text-slate-800">{name}</span>
                {meta ? <span className="rounded bg-slate-200 px-1.5 py-0.5 text-[10px] text-slate-600">{meta.type}</span> : null}
              </div>
              {meta?.path ? <div className="mt-1 text-xs text-slate-500">{meta.path}</div> : null}
            </div>
          );
        })}
      </div>
      <div className="flex justify-end border-t border-slate-100 px-6 py-5">
        <button type="button" onClick={onClose} className="rounded-2xl border border-slate-200 bg-white px-5 py-3 text-sm text-slate-700 hover:bg-slate-50">
          关闭
        </button>
      </div>
    </Modal>
  );
}

function GroupHeader({ color, title, cols }: { color: string; title: string; cols: number }) {
  return (
    <th colSpan={cols} className={`border-b border-r border-slate-200 px-3 py-2 text-center text-xs font-semibold text-white ${color}`}>
      {title}
    </th>
  );
}

function PaginationControls({ pages = [1, 2, 3] }: { pages?: number[] }) {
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

function statusTone(status: BatchIssueStatus) {
  if (status === "已投放") return "green";
  if (status === "待投放") return "blue";
  if (status === "投放中") return "violet";
  if (status === "锁定") return "orange";
  return "orange";
}

function Tag({ children, tone = "default" }: { children: React.ReactNode; tone?: string }) {
  const tones: Record<string, string> = {
    default: "bg-slate-100 text-slate-700",
    blue: "bg-sky-50 text-sky-700",
    green: "bg-emerald-50 text-emerald-700",
    orange: "bg-amber-50 text-amber-700",
    violet: "bg-violet-50 text-violet-700",
  };

  return <span className={`inline-flex rounded-full px-2 py-1 text-xs font-medium ${tones[tone]}`}>{children}</span>;
}

function BatchIssueTaskEditor({
  state,
  candidates,
  onClose,
  onSave,
  onShowOrgDetail,
}: {
  state: EditorFormState;
  candidates: CouponCandidate[];
  onClose: () => void;
  onSave: (nextState: EditorFormState) => void;
  onShowOrgDetail: (title: string, names: string[]) => void;
}) {
  const [form, setForm] = useState<EditorFormState>(state);
  const [pickerOpen, setPickerOpen] = useState(false);
  const [pickerTemplateId, setPickerTemplateId] = useState("");
  const [pickerCouponName, setPickerCouponName] = useState("");
  const [pickerCouponType, setPickerCouponType] = useState("全部");
  const [pickerCreatorType, setPickerCreatorType] = useState("全部");
  const [pickerCreator, setPickerCreator] = useState("");
  const [pickerVerifier, setPickerVerifier] = useState("");
  const [selectedCandidateIds, setSelectedCandidateIds] = useState<string[]>(state.coupons.map((item) => item.id));
  const [editorNotice, setEditorNotice] = useState("");
  const allowedIssuerSubjects = useMemo(() => collectSelectableNames(Array.from(ACCOUNT_LINKED_ORG_NAMES)), []);
  const issuerSubjectType = form.issuerSubject ? ORG_LIST.find((item) => item.name === form.issuerSubject)?.type || "-" : "-";

  const creatorAllowedNames = useMemo(
    () =>
      collectSelectableNames(
        candidates.map((item) => ORG_LIST.find((org) => org.path === item.creatorDisplay)?.name || item.creatorDisplay.split(" / ").pop()?.trim() || item.creatorDisplay),
      ),
    [candidates],
  );
  const verifierAllowedNames = useMemo(() => collectSelectableNames(candidates.flatMap((item) => item.verifierOrgNames)), [candidates]);

  const filteredCandidates = useMemo(() => {
    return candidates.filter((item) => {
      const matchTemplateId = !pickerTemplateId || item.templateId.toLowerCase().includes(pickerTemplateId.toLowerCase());
      const matchCouponName = !pickerCouponName || item.couponName.toLowerCase().includes(pickerCouponName.toLowerCase());
      const matchType = pickerCouponType === "全部" || item.couponType === pickerCouponType;
      const matchCreatorType = pickerCreatorType === "全部" || getOrgTypeByPath(item.creatorDisplay) === pickerCreatorType;
      const matchCreator = !pickerCreator || (item.creatorDisplay.split(" / ").pop()?.trim() || item.creatorDisplay) === pickerCreator;
      const matchVerifier = !pickerVerifier || item.verifierOrgNames.includes(pickerVerifier);
      return matchTemplateId && matchCouponName && matchType && matchCreatorType && matchCreator && matchVerifier;
    });
  }, [candidates, pickerTemplateId, pickerCouponName, pickerCouponType, pickerCreatorType, pickerCreator, pickerVerifier]);

  const updateRecipient = (id: string, key: keyof RecipientRow, value: string) => {
    setForm((prev) => ({
      ...prev,
      recipients: prev.recipients.map((item) => (item.id === id ? { ...item, [key]: value } : item)),
    }));
  };

  const removeRecipient = (id: string) => {
    setForm((prev) => ({
      ...prev,
      recipients: prev.recipients.length === 1 ? [createBlankRecipient()] : prev.recipients.filter((item) => item.id !== id),
    }));
  };

  const updateCoupon = (id: string, key: "issueCount" | "perUserLimit", value: string) => {
    const safeValue = value.replace(/[^0-9]/g, "");
    setForm((prev) => ({
      ...prev,
      coupons: prev.coupons.map((item) => (item.id === id ? { ...item, [key]: safeValue } : item)),
    }));
  };

  const handlePickerConfirm = () => {
    const selectedCandidates = candidates.filter((item) => selectedCandidateIds.includes(item.id));
    setForm((prev) => ({
      ...prev,
      coupons: selectedCandidates.map((item) => {
        const matched = prev.coupons.find((coupon) => coupon.id === item.id);
        return matched || { ...item, issueCount: "1", perUserLimit: "1" };
      }),
    }));
    setPickerOpen(false);
  };

  const filledRecipientCount = form.recipients.filter((item) => item.userId || item.mobile || item.memberNo).length;
  const canSubmit = form.title.trim().length > 0 && Boolean(form.issuerSubject) && filledRecipientCount > 0 && form.coupons.length > 0;

  return (
    <>
      <Modal title={form.mode === "create" ? "新增后台发券" : "编辑后台发券"} onClose={onClose} wide>
        <div className="space-y-6 p-6">
          <div className="rounded-2xl border border-amber-200 bg-amber-50 px-5 py-4 text-sm text-amber-700">
            温馨提示：1. 大批量发券容易造成用户投诉；2. 发券投放有延迟，请等待一段时间后查看结果。
          </div>

          <div className="rounded-[24px] border border-slate-200 bg-white p-6">
            <div className="mb-4 text-base font-semibold text-slate-800">基础信息</div>
            <div className="grid grid-cols-4 gap-4 xl:grid-cols-6">
              <Field label="标题" wide>
                <Input value={form.title} onChange={(value) => setForm((prev) => ({ ...prev, title: value }))} placeholder="请输入30字以内标题" />
              </Field>
              <Field label="备注" wide>
                <TextArea value={form.remark} onChange={(value) => setForm((prev) => ({ ...prev, remark: value }))} placeholder="不对客户展示，仅用于内部统计使用，不超过20个汉字" />
              </Field>
              <Field label="发券方">
                <OrgFilterPicker
                  value={form.issuerSubject}
                  onChange={(value) => setForm((prev) => ({ ...prev, issuerSubject: value }))}
                  allowedNames={allowedIssuerSubjects}
                  placeholder="请选择发券方"
                />
              </Field>
              <Field label="发券方类型">
                <div className="flex h-10 items-center rounded-xl border border-slate-200 bg-slate-50 px-3 text-sm text-slate-700">
                  {issuerSubjectType}
                </div>
              </Field>
            </div>
          </div>

          <div className="rounded-[24px] border border-slate-200 bg-white p-6">
            <div className="mb-4 flex flex-wrap items-center justify-between gap-3">
              <div className="text-base font-semibold text-slate-800">投放对象</div>
              <div className="flex flex-wrap items-center gap-2">
                <button
                  type="button"
                  onClick={() => setForm((prev) => ({ ...prev, recipients: [...prev.recipients, createBlankRecipient(prev.recipients.length + 1)] }))}
                  className="rounded-xl border border-slate-200 bg-white px-3 py-2 text-sm text-slate-700 hover:bg-slate-50"
                >
                  添加一行
                </button>
                <button
                  type="button"
                  onClick={() => setEditorNotice("已模拟下载批量模板。")}
                  className="rounded-xl border border-slate-200 bg-white px-3 py-2 text-sm text-slate-700 hover:bg-slate-50"
                >
                  下载模板
                </button>
                <button
                  type="button"
                  onClick={() =>
                    setForm((prev) => ({
                      ...prev,
                      recipients: [
                        ...prev.recipients,
                        { id: createBlankRecipient(11).id, userId: "BATCH001", mobile: "13910000001", memberNo: "HYB001" },
                        { id: createBlankRecipient(12).id, userId: "BATCH002", mobile: "13910000002", memberNo: "HYB002" },
                        { id: createBlankRecipient(13).id, userId: "BATCH003", mobile: "13910000003", memberNo: "HYB003" },
                      ],
                    }))
                  }
                  className="inline-flex items-center gap-2 rounded-xl bg-sky-500 px-3 py-2 text-sm font-medium text-white hover:bg-sky-600"
                >
                  <Upload className="h-4 w-4" />
                  批量上传
                </button>
                <button
                  type="button"
                  onClick={() => setForm((prev) => ({ ...prev, recipients: [createBlankRecipient()] }))}
                  className="rounded-xl border border-slate-200 bg-white px-3 py-2 text-sm text-slate-700 hover:bg-slate-50"
                >
                  清空列表
                </button>
              </div>
            </div>
            <div className="mb-4 text-xs text-slate-500">
              可手动添加或批量上传投放对象，模板内支持用户ID、手机号、会员卡号三种标识，任选其一填写即可。
            </div>

            <div className="overflow-x-auto">
              <table className="min-w-[900px] w-full border-collapse text-sm">
                <thead className="bg-slate-50 text-slate-600">
                  <tr>
                    {["用户ID", "手机号码", "会员卡号", "操作"].map((title) => (
                      <th key={title} className="border-b border-r border-slate-200 px-3 py-3 text-left font-medium">
                        {title}
                      </th>
                    ))}
                  </tr>
                </thead>
                <tbody>
                  {form.recipients.map((recipient) => (
                    <tr key={recipient.id}>
                      <td className="border-b border-r border-slate-200 px-3 py-3">
                        <Input value={recipient.userId} onChange={(value) => updateRecipient(recipient.id, "userId", value)} placeholder="请输入用户ID" />
                      </td>
                      <td className="border-b border-r border-slate-200 px-3 py-3">
                        <Input value={recipient.mobile} onChange={(value) => updateRecipient(recipient.id, "mobile", value)} placeholder="请输入手机号" />
                      </td>
                      <td className="border-b border-r border-slate-200 px-3 py-3">
                        <Input value={recipient.memberNo} onChange={(value) => updateRecipient(recipient.id, "memberNo", value)} placeholder="请输入会员卡号" />
                      </td>
                      <td className="border-b border-r border-slate-200 px-3 py-3">
                        <button type="button" onClick={() => removeRecipient(recipient.id)} className="inline-flex items-center gap-1 text-rose-500 hover:text-rose-600">
                          <Trash2 className="h-4 w-4" />
                          删除
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>

          <div className="rounded-[24px] border border-slate-200 bg-white p-6">
            <div className="mb-4 flex flex-wrap items-center justify-between gap-3">
              <div>
                <div className="text-base font-semibold text-slate-800">添加券</div>
                <div className="mt-1 text-xs text-slate-500">请先录入用户信息后，再选择要投放的券模板。</div>
              </div>
              <button
                type="button"
                onClick={() => setPickerOpen(true)}
                className="inline-flex items-center gap-2 rounded-xl bg-sky-500 px-4 py-2 text-sm font-medium text-white hover:bg-sky-600"
              >
                <Plus className="h-4 w-4" />
                选择券
              </button>
            </div>

            <div className="overflow-x-auto">
              <table className="min-w-[1200px] w-full border-collapse text-sm">
                <thead className="bg-slate-50 text-slate-600">
                  <tr>
                    {["券类型", "券模板编号", "券名称", "总库存", "可用库存", "本次投放量", "每人领取量", "券可核销方", "操作"].map((title) => (
                      <th key={title} className="border-b border-r border-slate-200 px-3 py-3 text-left font-medium">
                        {title}
                      </th>
                    ))}
                  </tr>
                </thead>
                <tbody>
                  {form.coupons.length === 0 ? (
                    <tr>
                      <td colSpan={9} className="border-b border-r border-slate-200 px-3 py-8 text-center text-sm text-slate-500">
                        请先选择要投放的券模板
                      </td>
                    </tr>
                  ) : (
                    form.coupons.map((coupon) => (
                      <tr key={coupon.id}>
                        <td className="border-b border-r border-slate-200 px-3 py-3">{coupon.couponType}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3 text-sky-700">{coupon.templateId}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3 whitespace-nowrap">{coupon.couponName}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">{coupon.totalStock}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">{coupon.availableStock}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">
                          <Input value={coupon.issueCount} onChange={(value) => updateCoupon(coupon.id, "issueCount", value)} placeholder="投放量" />
                        </td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">
                          <Input value={coupon.perUserLimit} onChange={(value) => updateCoupon(coupon.id, "perUserLimit", value)} placeholder="每人领取量" />
                        </td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">
                          <button type="button" onClick={() => onShowOrgDetail(`券可核销方 - ${coupon.couponName}`, coupon.verifierOrgNames)} className="text-sky-600 hover:text-sky-700">
                            查看
                          </button>
                        </td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">
                          <button
                            type="button"
                            onClick={() =>
                              setForm((prev) => ({
                                ...prev,
                                coupons: prev.coupons.filter((item) => item.id !== coupon.id),
                              }))
                            }
                            className="inline-flex items-center gap-1 text-rose-500 hover:text-rose-600"
                          >
                            <Trash2 className="h-4 w-4" />
                            删除
                          </button>
                        </td>
                      </tr>
                    ))
                  )}
                </tbody>
              </table>
            </div>
          </div>

          {editorNotice ? <div className="rounded-2xl border border-emerald-200 bg-emerald-50 px-5 py-4 text-sm text-emerald-700">{editorNotice}</div> : null}

          <div className="flex justify-end gap-3 border-t border-slate-100 pt-6">
            <button type="button" onClick={onClose} className="rounded-2xl border border-slate-200 bg-white px-5 py-3 text-sm text-slate-700 hover:bg-slate-50">
              取消
            </button>
            <button
              type="button"
              disabled={!canSubmit}
              onClick={() => onSave(form)}
              className={`rounded-2xl px-5 py-3 text-sm font-medium text-white ${canSubmit ? "bg-sky-500 hover:bg-sky-600" : "cursor-not-allowed bg-sky-200"}`}
            >
              提交任务
            </button>
          </div>
        </div>
      </Modal>

      {pickerOpen ? (
        <Modal title="选择券" onClose={() => setPickerOpen(false)} wide>
          <div className="space-y-6 p-6">
            <div className="grid grid-cols-4 gap-4 xl:grid-cols-6">
              <Field label="券模板编号">
                <Input value={pickerTemplateId} onChange={setPickerTemplateId} placeholder="请输入券模板编号" />
              </Field>
              <Field label="券名称">
                <Input value={pickerCouponName} onChange={setPickerCouponName} placeholder="请输入券名称" />
              </Field>
              <Field label="券类型">
                <Select value={pickerCouponType} onChange={setPickerCouponType} options={selectOptions.couponType} />
              </Field>
              <Field label="券创建方类型">
                <Select value={pickerCreatorType} onChange={setPickerCreatorType} options={orgTypeOptions} />
              </Field>
              <Field label="券创建方">
                <OrgFilterPicker value={pickerCreator} onChange={setPickerCreator} allowedNames={creatorAllowedNames} placeholder="请选择券创建方" />
              </Field>
              <Field label="券可核销方">
                <OrgFilterPicker
                  value={pickerVerifier}
                  onChange={setPickerVerifier}
                  allowedNames={verifierAllowedNames}
                  placeholder="请选择券可核销方"
                  alignRight
                />
              </Field>
            </div>

            <div className="overflow-x-auto">
              <table className="min-w-[1280px] w-full border-collapse text-sm">
                <thead className="bg-slate-50 text-slate-600">
                  <tr>
                    {["选择", "券类型", "券模板编号", "券名称", "券创建方类型", "券创建方", "券码有效期", "券可核销方", "总库存", "可用库存", "最后修改"].map((title) => (
                      <th key={title} className="border-b border-r border-slate-200 px-3 py-3 text-left font-medium">
                        {title}
                      </th>
                    ))}
                  </tr>
                </thead>
                <tbody>
                  {filteredCandidates.map((candidate) => {
                    const checked = selectedCandidateIds.includes(candidate.id);
                    return (
                      <tr key={candidate.id} className="odd:bg-white even:bg-slate-50/40 hover:bg-sky-50/40">
                        <td className="border-b border-r border-slate-200 px-3 py-3">
                          <input
                            type="checkbox"
                            checked={checked}
                            onChange={() =>
                              setSelectedCandidateIds((prev) =>
                                checked ? prev.filter((item) => item !== candidate.id) : [...prev, candidate.id],
                              )
                            }
                          />
                        </td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">{candidate.couponType}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3 text-sky-700">{candidate.templateId}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3 whitespace-nowrap">{candidate.couponName}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">{getOrgTypeByPath(candidate.creatorDisplay)}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3 whitespace-nowrap">{candidate.creatorDisplay}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">{candidate.validity}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">
                          <button type="button" onClick={() => onShowOrgDetail(`券可核销方 - ${candidate.couponName}`, candidate.verifierOrgNames)} className="text-sky-600 hover:text-sky-700">
                            查看
                          </button>
                        </td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">{candidate.totalStock}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">{candidate.availableStock}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3 whitespace-nowrap">{candidate.updatedAt}</td>
                      </tr>
                    );
                  })}
                </tbody>
              </table>
            </div>

            <div className="flex justify-end gap-3 border-t border-slate-100 pt-5">
              <button type="button" onClick={() => setPickerOpen(false)} className="rounded-2xl border border-slate-200 bg-white px-5 py-3 text-sm text-slate-700 hover:bg-slate-50">
                取消
              </button>
              <button type="button" onClick={handlePickerConfirm} className="rounded-2xl bg-sky-500 px-5 py-3 text-sm font-medium text-white hover:bg-sky-600">
                保存选择
              </button>
            </div>
          </div>
        </Modal>
      ) : null}
    </>
  );
}

function BatchIssueTaskDetailModal({
  state,
  onClose,
  onShowOrgDetail,
}: {
  state: DetailState;
  onClose: () => void;
  onShowOrgDetail: (title: string, names: string[]) => void;
}) {
  if (!state) return null;

  return (
    <Modal title={state.title} onClose={onClose} wide>
      <div className="space-y-6 p-6">
        <div className="grid gap-6 xl:grid-cols-3">
          <div className="rounded-2xl border border-slate-200 bg-slate-50/70 p-5">
              <div className="mb-4 text-sm font-semibold text-slate-800">任务信息</div>
              <div className="space-y-3 text-sm text-slate-700">
                <div>任务编号：{state.task.id}</div>
                <div>标题：{state.task.title}</div>
                <div>发券方：{state.task.issuerSubject}</div>
                <div>发券方类型：{state.task.issuerSubjectType}</div>
                <div>投放状态：{state.task.status}</div>
                <div>投放对象数：{state.task.targetCount}</div>
                <div>发券券数：{state.task.couponCount}</div>
            </div>
          </div>
          <div className="rounded-2xl border border-slate-200 bg-slate-50/70 p-5">
            <div className="mb-4 text-sm font-semibold text-slate-800">投放结果</div>
            <div className="space-y-3 text-sm text-slate-700">
              <div>投放时间：{state.task.issueAt}</div>
              <div>发券成功量：{state.task.successCount}</div>
              <div>发券失败量：{state.task.failCount}</div>
              <div>备注：{state.task.remark || "-"}</div>
            </div>
          </div>
          <div className="rounded-2xl border border-slate-200 bg-slate-50/70 p-5">
            <div className="mb-4 text-sm font-semibold text-slate-800">最后修改</div>
            <div className="space-y-3 text-sm text-slate-700">
              <div>修改时间：{state.task.updatedAt}</div>
              <div>修改人：{state.task.updatedBy}</div>
            </div>
          </div>
        </div>

        <div className="rounded-[24px] border border-slate-200 bg-white p-5">
          <div className="mb-4 text-sm font-semibold text-slate-800">投放对象</div>
          <div className="overflow-x-auto">
            <table className="min-w-[840px] w-full border-collapse text-sm">
              <thead className="bg-slate-50 text-slate-600">
                <tr>
                  {["用户ID", "手机号", "会员卡号"].map((title) => (
                    <th key={title} className="border-b border-r border-slate-200 px-3 py-3 text-left font-medium">
                      {title}
                    </th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {state.task.recipients.map((item) => (
                  <tr key={item.id}>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{item.userId || "-"}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{item.mobile || "-"}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{item.memberNo || "-"}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>

        <div className="rounded-[24px] border border-slate-200 bg-white p-5">
          <div className="mb-4 text-sm font-semibold text-slate-800">投放券配置</div>
          <div className="overflow-x-auto">
            <table className="min-w-[1100px] w-full border-collapse text-sm">
              <thead className="bg-slate-50 text-slate-600">
                <tr>
                  {["券类型", "券模板编号", "券名称", "本次投放量", "每人领取量", "券可核销方"].map((title) => (
                    <th key={title} className="border-b border-r border-slate-200 px-3 py-3 text-left font-medium">
                      {title}
                    </th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {state.task.coupons.map((item) => (
                  <tr key={item.id}>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{item.couponType}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3 text-sky-700">{item.templateId}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{item.couponName}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{item.issueCount}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{item.perUserLimit}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">
                      <button type="button" onClick={() => onShowOrgDetail(`券可核销方 - ${item.couponName}`, item.verifierOrgNames)} className="text-sky-600 hover:text-sky-700">
                        查看
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>

        <div className="flex justify-end border-t border-slate-100 pt-5">
          <button type="button" onClick={onClose} className="rounded-2xl border border-slate-200 bg-white px-5 py-3 text-sm text-slate-700 hover:bg-slate-50">
            关闭
          </button>
        </div>
      </div>
    </Modal>
  );
}

function BatchIssueSendDetailPage({
  task,
  onBack,
}: {
  task: BatchIssueTaskRow;
  onBack: () => void;
}) {
  const [userId, setUserId] = useState("");
  const [memberNo, setMemberNo] = useState("");
  const [mobile, setMobile] = useState("");
  const [abnormalUser, setAbnormalUser] = useState("全部");
  const [issueStatus, setIssueStatus] = useState("全部");

  const rows = useMemo(() => {
    return buildIssueDetailRows(task).filter((item) => {
      const matchUserId = !userId || item.userId.toLowerCase().includes(userId.toLowerCase());
      const matchMemberNo = !memberNo || item.memberNo.toLowerCase().includes(memberNo.toLowerCase());
      const matchMobile = !mobile || item.mobile.includes(mobile);
      const matchAbnormalUser = abnormalUser === "全部" || item.abnormalUser === abnormalUser;
      const matchIssueStatus = issueStatus === "全部" || item.issueStatus === issueStatus;
      return matchUserId && matchMemberNo && matchMobile && matchAbnormalUser && matchIssueStatus;
    });
  }, [task, userId, memberNo, mobile, abnormalUser, issueStatus]);

  return (
    <div className="min-h-screen bg-slate-50 text-slate-900">
      <div className="mx-auto max-w-[1760px] p-6">
        <div className="mb-5 rounded-[24px] border border-slate-200 bg-white p-6 shadow-sm">
          <div className="mb-4 flex flex-wrap items-center justify-between gap-4">
            <div>
              <div className="text-2xl font-semibold tracking-tight text-slate-900">后台发券详情</div>
              <div className="mt-2 text-sm text-slate-500">
                任务标题：{task.title}，投放状态：{task.status}，本次任务发券成功 {task.successCount} 张，失败 {task.failCount} 张。
              </div>
            </div>
            <div className="flex flex-wrap items-center gap-3">
              <button
                type="button"
                onClick={onBack}
                className="inline-flex h-10 items-center rounded-2xl border border-slate-200 bg-white px-4 text-sm text-slate-700 hover:bg-slate-50"
              >
                返回列表
              </button>
              <button
                type="button"
                className="inline-flex h-10 items-center gap-2 rounded-2xl border border-slate-200 bg-white px-4 text-sm text-slate-700 hover:bg-slate-50"
              >
                <Download className="h-4 w-4" />
                导出
              </button>
            </div>
          </div>

          <div className="grid grid-cols-4 gap-4 xl:grid-cols-6">
            <Field label="用户ID">
              <Input value={userId} onChange={setUserId} placeholder="请输入用户ID" />
            </Field>
            <Field label="会员卡号">
              <Input value={memberNo} onChange={setMemberNo} placeholder="请输入会员卡号" />
            </Field>
            <Field label="手机号">
              <Input value={mobile} onChange={setMobile} placeholder="请输入手机号" />
            </Field>
            <Field label="异常用户">
              <Select value={abnormalUser} onChange={setAbnormalUser} options={["全部", "是", "否"]} />
            </Field>
            <Field label="发券状态">
              <Select value={issueStatus} onChange={setIssueStatus} options={["全部", "成功", "失败"]} />
            </Field>
          </div>

          <div className="mt-6 flex items-center gap-3 border-t border-slate-100 pt-5">
            <button className="inline-flex h-10 items-center gap-2 rounded-2xl bg-sky-500 px-5 text-sm font-medium text-white shadow-sm hover:bg-sky-600">
              <Search className="h-4 w-4" />
              查询
            </button>
            <button
              type="button"
              onClick={() => {
                setUserId("");
                setMemberNo("");
                setMobile("");
                setAbnormalUser("全部");
                setIssueStatus("全部");
              }}
              className="inline-flex h-10 items-center gap-2 rounded-2xl border border-slate-200 bg-white px-5 text-sm font-medium text-slate-700 hover:bg-slate-50"
            >
              <RefreshCcw className="h-4 w-4" />
              重置
            </button>
          </div>
        </div>

        <div className="rounded-[24px] border border-slate-200 bg-white shadow-sm">
          <div className="border-b border-slate-100 px-5 py-4 text-sm text-slate-500">
            共 <span className="font-semibold text-slate-900">{rows.length}</span> 条发券明细
          </div>
          <div className="overflow-x-auto">
            <table className="min-w-[1920px] border-collapse text-sm">
              <thead>
                <tr>
                  <GroupHeader color="bg-sky-500" title="券基础信息" cols={6} />
                  <GroupHeader color="bg-emerald-500" title="用户信息" cols={3} />
                  <GroupHeader color="bg-violet-500" title="发券结果" cols={3} />
                </tr>
                <tr className="bg-slate-50 text-slate-600">
                  {[
                    "券模板编号",
                    "券创建方类型",
                    "券创建方",
                    "券类型",
                    "券名称",
                    "券码",
                    "用户ID",
                    "会员卡号",
                    "手机号",
                    "异常用户",
                    "发券状态",
                    "描述",
                  ].map((title) => (
                    <th key={title} className="whitespace-nowrap border-b border-r border-slate-200 px-3 py-3 text-left font-medium">
                      {title}
                    </th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {rows.map((row) => (
                  <tr key={row.id} className="odd:bg-white even:bg-slate-50/40 hover:bg-sky-50/40">
                    <td className="border-b border-r border-slate-200 px-3 py-3 text-sky-700">{row.templateId}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{getOrgTypeByPath(row.creatorDisplay)}</td>
                    <td className="whitespace-nowrap border-b border-r border-slate-200 px-3 py-3">{row.creatorDisplay}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.couponType}</td>
                    <td className="whitespace-nowrap border-b border-r border-slate-200 px-3 py-3">{row.couponName}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3 font-medium text-sky-700">{row.couponCode}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.userId}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.memberNo || "-"}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.mobile}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.abnormalUser}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">
                      <Tag tone={row.issueStatus === "成功" ? "green" : "orange"}>{row.issueStatus}</Tag>
                    </td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.description}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
          <PaginationControls />
        </div>
      </div>
    </div>
  );
}

export default function BatchIssueRecordPage() {
  const [taskIdKeyword, setTaskIdKeyword] = useState("");
  const [taskTitleKeyword, setTaskTitleKeyword] = useState("");
  const [taskRemarkKeyword, setTaskRemarkKeyword] = useState("");
  const [status, setStatus] = useState("全部");
  const [issuerTypeFilter, setIssuerTypeFilter] = useState("全部");
  const [issuerSubjectFilter, setIssuerSubjectFilter] = useState("");
  const [tasks, setTasks] = useState<BatchIssueTaskRow[]>(tasksSeed);
  const [editorState, setEditorState] = useState<EditorFormState | null>(null);
  const [detailState, setDetailState] = useState<DetailState>(null);
  const [issueDetailTask, setIssueDetailTask] = useState<BatchIssueTaskRow | null>(null);
  const [orgDetailState, setOrgDetailState] = useState<OrgDetailState>(null);
  const [issueConfirmTask, setIssueConfirmTask] = useState<BatchIssueTaskRow | null>(null);
  const [pageNotice, setPageNotice] = useState("");

  const issuerSubjectAllowedNames = useMemo(() => {
    const allowedNames = collectSelectableNames(Array.from(ACCOUNT_LINKED_ORG_NAMES));
    if (issuerTypeFilter === "全部") return allowedNames;
    return allowedNames.filter((name) => ORG_LIST.find((item) => item.name === name)?.type === issuerTypeFilter);
  }, [issuerTypeFilter]);

  const visibleRows = useMemo(() => {
    return tasks.filter((item) => {
      const matchTaskId = !taskIdKeyword || item.id.toLowerCase().includes(taskIdKeyword.toLowerCase());
      const matchTaskTitle = !taskTitleKeyword || item.title.toLowerCase().includes(taskTitleKeyword.toLowerCase());
      const matchTaskRemark = !taskRemarkKeyword || item.remark.toLowerCase().includes(taskRemarkKeyword.toLowerCase());
      const matchStatus = status === "全部" || item.status === status;
      const matchIssuerType = issuerTypeFilter === "全部" || item.issuerSubjectType === issuerTypeFilter;
      const matchIssuerSubject = !issuerSubjectFilter || item.issuerSubject === issuerSubjectFilter;
      return matchTaskId && matchTaskTitle && matchTaskRemark && matchStatus && matchIssuerType && matchIssuerSubject;
    });
  }, [tasks, taskIdKeyword, taskTitleKeyword, taskRemarkKeyword, status, issuerTypeFilter, issuerSubjectFilter]);

  const handleIssuerTypeFilterChange = (value: string) => {
    setIssuerTypeFilter(value);
    const selectedSubjectType = issuerSubjectFilter ? ORG_LIST.find((item) => item.name === issuerSubjectFilter)?.type : "";
    if (value !== "全部" && selectedSubjectType !== value) {
      setIssuerSubjectFilter("");
    }
  };

  const handleSaveTask = (nextState: EditorFormState) => {
    const filledRecipients = nextState.recipients.filter((item) => item.userId || item.mobile || item.memberNo);
    const timestamp = "2026-04-09 16:58:20";
    if (nextState.mode === "edit" && nextState.taskId) {
      setTasks((prev) =>
        prev.map((item) =>
          item.id === nextState.taskId
            ? {
                ...item,
                title: nextState.title,
                remark: nextState.remark,
                channel: "后台发券",
                issuerSubject: nextState.issuerSubject,
                issuerSubjectType: ORG_LIST.find((org) => org.name === nextState.issuerSubject)?.type || "项目",
                targetCount: filledRecipients.length,
                couponCount: nextState.coupons.length,
                recipients: filledRecipients,
                coupons: nextState.coupons,
                updatedAt: timestamp,
                updatedBy: "mc_bulk_editor",
              }
            : item,
        ),
      );
      setPageNotice(`已更新任务“${nextState.title}”。`);
    } else {
      const newTask: BatchIssueTaskRow = {
        id: `BI20260409${String(tasks.length + 1).padStart(4, "0")}`,
        title: nextState.title,
        remark: nextState.remark,
        channel: "后台发券",
        issuerSubject: nextState.issuerSubject,
        issuerSubjectType: ORG_LIST.find((org) => org.name === nextState.issuerSubject)?.type || "项目",
        status: "待投放",
        targetCount: filledRecipients.length,
        couponCount: nextState.coupons.length,
        issueAt: timestamp,
        successCount: 0,
        failCount: 0,
        updatedAt: timestamp,
        updatedBy: "mc_bulk_creator",
        recipients: filledRecipients,
        coupons: nextState.coupons,
      };
      setTasks((prev) => [newTask, ...prev]);
      setPageNotice(`已创建任务“${nextState.title}”，当前状态为待投放。`);
    }
    setEditorState(null);
  };

  const handleIssueTask = () => {
    if (!issueConfirmTask) return;
    const timestamp = "2026-04-09 18:10:00";
    setTasks((prev) =>
      prev.map((item) =>
        item.id === issueConfirmTask.id
          ? {
              ...item,
              status: "投放中",
              updatedAt: timestamp,
              updatedBy: "mc_bulk_sender",
            }
          : item,
      ),
    );
    setPageNotice(`已发起任务“${issueConfirmTask.title}”的发券，预计 2-24 小时内完成。`);
    setIssueConfirmTask(null);
  };

  if (issueDetailTask) {
    return <BatchIssueSendDetailPage task={issueDetailTask} onBack={() => setIssueDetailTask(null)} />;
  }

  return (
    <div className="min-h-screen bg-slate-50 text-slate-900">
      <div className="mx-auto max-w-[1760px] p-6">
        <div className="mb-5 rounded-[24px] border border-slate-200 bg-white p-6 shadow-sm">
          <div className="mb-4 flex flex-wrap items-center justify-between gap-4">
            <div>
              <div className="text-2xl font-semibold tracking-tight text-slate-900">后台发券</div>
              <div className="mt-2 text-sm text-slate-500">
                在后台直接创建发券投放任务，支持指定用户或批量用户发券，并记录每个任务的发券成功量与失败量。
              </div>
            </div>
            <button
              type="button"
              onClick={() => setEditorState(createEditorState("create"))}
              className="inline-flex h-11 items-center gap-2 rounded-2xl bg-sky-500 px-5 text-sm font-medium text-white shadow-sm hover:bg-sky-600"
            >
              <Plus className="h-4 w-4" />
              新增后台发券
            </button>
          </div>

          {pageNotice ? <div className="mb-4 rounded-2xl border border-emerald-200 bg-emerald-50 px-4 py-3 text-sm text-emerald-700">{pageNotice}</div> : null}

          <div className="mb-4 flex items-center gap-2 text-sm font-medium text-slate-700">
            <ListFilter className="h-4 w-4" />
            筛选条件
          </div>

          <div className="grid grid-cols-4 gap-4 xl:grid-cols-6">
            <Field label="任务编号">
              <Input value={taskIdKeyword} onChange={setTaskIdKeyword} placeholder="请输入任务编号" />
            </Field>
            <Field label="标题">
              <Input value={taskTitleKeyword} onChange={setTaskTitleKeyword} placeholder="请输入标题" />
            </Field>
            <Field label="备注">
              <Input value={taskRemarkKeyword} onChange={setTaskRemarkKeyword} placeholder="请输入备注" />
            </Field>
            <Field label="投放状态">
              <Select value={status} onChange={setStatus} options={selectOptions.status} />
            </Field>
            <Field label="发券方类型">
              <Select value={issuerTypeFilter} onChange={handleIssuerTypeFilterChange} options={orgTypeOptions} />
            </Field>
            <Field label="发券方">
              <OrgFilterPicker
                value={issuerSubjectFilter}
                onChange={setIssuerSubjectFilter}
                allowedNames={issuerSubjectAllowedNames}
                placeholder="请选择发券方"
              />
            </Field>
            <Field label="投放时间" wide>
              <div className="flex items-center gap-2">
                <Input placeholder="开始时间" />
                <span className="text-slate-400">至</span>
                <Input placeholder="结束时间" />
              </div>
            </Field>
          </div>

          <div className="mt-6 flex items-center gap-3 border-t border-slate-100 pt-5">
            <button className="inline-flex h-10 items-center gap-2 rounded-2xl bg-sky-500 px-5 text-sm font-medium text-white shadow-sm hover:bg-sky-600">
              <Search className="h-4 w-4" />
              查询
            </button>
            <button
              type="button"
              onClick={() => {
                setTaskIdKeyword("");
                setTaskTitleKeyword("");
                setTaskRemarkKeyword("");
                setStatus("全部");
                setIssuerTypeFilter("全部");
                setIssuerSubjectFilter("");
              }}
              className="inline-flex h-10 items-center gap-2 rounded-2xl border border-slate-200 bg-white px-5 text-sm font-medium text-slate-700 hover:bg-slate-50"
            >
              <RefreshCcw className="h-4 w-4" />
              重置
            </button>
          </div>
        </div>

        <div className="rounded-[24px] border border-slate-200 bg-white shadow-sm">
          <div className="border-b border-slate-100 px-5 py-4">
            <div className="flex flex-wrap items-center justify-between gap-4">
              <div className="flex items-center gap-2 text-sm text-slate-500">
                <span>共</span>
                <span className="font-semibold text-slate-900">{visibleRows.length}</span>
                <span>条发券任务</span>
              </div>
              <button className="inline-flex h-10 items-center gap-2 rounded-2xl border border-slate-200 bg-white px-4 text-sm text-slate-700 hover:bg-slate-50">
                <Download className="h-4 w-4" />
                导出当前结果
              </button>
            </div>
          </div>

          <div className="overflow-x-auto">
            <table className="w-full min-w-[1900px] border-collapse text-sm">
              <thead>
                <tr>
                  <GroupHeader color="bg-sky-500" title="任务信息" cols={7} />
                  <GroupHeader color="bg-emerald-500" title="投放结果" cols={3} />
                  <GroupHeader color="bg-slate-500" title="其他信息" cols={3} />
                </tr>
                <tr className="bg-slate-50 text-slate-600">
                  {["任务编号", "标题", "发券方", "发券方类型", "投放状态", "投放对象数", "发券券数", "投放时间", "发券成功量", "发券失败量", "备注", "最后修改", "操作"].map((title) => (
                    <th key={title} className="whitespace-nowrap border-b border-r border-slate-200 px-3 py-3 text-left font-medium">
                      {title}
                    </th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {visibleRows.map((row) => (
                  <tr key={row.id} className="odd:bg-white even:bg-slate-50/40 hover:bg-sky-50/40">
                    <td className="border-b border-r border-slate-200 px-3 py-3 font-medium text-sky-700">{row.id}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3 whitespace-nowrap">{row.title}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3 whitespace-nowrap">{row.issuerSubject}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3 whitespace-nowrap">{row.issuerSubjectType}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">
                      <Tag tone={statusTone(row.status)}>{row.status}</Tag>
                    </td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.targetCount}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.couponCount}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3 whitespace-nowrap">{row.issueAt}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3 font-medium text-emerald-700">{row.successCount}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3 font-medium text-rose-600">{row.failCount}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.remark || "-"}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">
                      <div className="whitespace-nowrap text-slate-700">{row.updatedAt}</div>
                      <div className="mt-1 text-xs text-slate-500">{row.updatedBy}</div>
                    </td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">
                      <div className="flex flex-wrap gap-x-3 gap-y-2 whitespace-nowrap text-sky-600">
                        {row.status === "已投放" ? (
                          <>
                            <button type="button" onClick={() => setDetailState({ task: row, title: "任务详情" })} className="inline-flex items-center gap-1 hover:text-sky-700">
                              <Eye className="h-3.5 w-3.5" />
                              查看
                            </button>
                            <button type="button" onClick={() => setIssueDetailTask(row)} className="inline-flex items-center gap-1 hover:text-sky-700">
                              <Send className="h-3.5 w-3.5" />
                              发券详情
                            </button>
                          </>
                        ) : null}
                        {row.status === "待投放" ? (
                          <>
                            <button type="button" onClick={() => setIssueConfirmTask(row)} className="inline-flex items-center gap-1 hover:text-sky-700">
                              <Send className="h-3.5 w-3.5" />
                              发券
                            </button>
                            <button type="button" onClick={() => setEditorState(createEditorState("edit", row))} className="inline-flex items-center gap-1 hover:text-sky-700">
                              <Pencil className="h-3.5 w-3.5" />
                              编辑
                            </button>
                          </>
                        ) : null}
                        {row.status === "锁定" ? (
                          <button type="button" onClick={() => setEditorState(createEditorState("edit", row))} className="inline-flex items-center gap-1 hover:text-sky-700">
                            <Pencil className="h-3.5 w-3.5" />
                            编辑
                          </button>
                        ) : null}
                        {row.status === "投放中" || row.status === "处理失败" ? (
                          <button type="button" onClick={() => setDetailState({ task: row, title: "任务详情" })} className="inline-flex items-center gap-1 hover:text-sky-700">
                            <Eye className="h-3.5 w-3.5" />
                            查看
                          </button>
                        ) : null}
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
          <PaginationControls />
        </div>

        {editorState ? (
          <BatchIssueTaskEditor
            state={editorState}
            candidates={couponCandidatesSeed}
            onClose={() => setEditorState(null)}
            onSave={handleSaveTask}
            onShowOrgDetail={(title, names) => setOrgDetailState({ title, names })}
          />
        ) : null}
        {detailState ? <BatchIssueTaskDetailModal state={detailState} onClose={() => setDetailState(null)} onShowOrgDetail={(title, names) => setOrgDetailState({ title, names })} /> : null}
        {orgDetailState ? <OrgDetailModal state={orgDetailState} onClose={() => setOrgDetailState(null)} /> : null}
        {issueConfirmTask ? (
          <Modal title="确认发券" onClose={() => setIssueConfirmTask(null)}>
            <div className="space-y-5 p-6">
              <div className="text-sm leading-7 text-slate-700">
                确认后任务将在 2 小时到 24 小时内完成发放，请耐心等待。
              </div>
              <div className="rounded-2xl border border-slate-200 bg-slate-50 px-4 py-3 text-sm text-slate-600">
                提示：本次发放任务“{issueConfirmTask.title}”共面向 {issueConfirmTask.targetCount} 个对象、{issueConfirmTask.couponCount} 张券模板发券，可稍后回到列表查看结果。
              </div>
            </div>
            <div className="flex justify-end gap-3 border-t border-slate-100 px-6 py-5">
              <button type="button" onClick={() => setIssueConfirmTask(null)} className="rounded-2xl border border-slate-200 bg-white px-5 py-3 text-sm text-slate-700 hover:bg-slate-50">
                取消发券
              </button>
              <button type="button" onClick={handleIssueTask} className="rounded-2xl bg-sky-500 px-5 py-3 text-sm font-medium text-white hover:bg-sky-600">
                确认发券
              </button>
            </div>
          </Modal>
        ) : null}
      </div>
    </div>
  );
}

console.assert(tasksSeed.length >= 5, "后台发券示例任务至少应包含 5 条");
console.assert(couponCandidatesSeed.some((item) => item.id === "BC001"), "选择券弹窗应包含示例券模板数据");
