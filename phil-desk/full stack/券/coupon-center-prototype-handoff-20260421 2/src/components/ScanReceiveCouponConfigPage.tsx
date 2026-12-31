import React, { useEffect, useMemo, useRef, useState } from "react";
import {
  Building2,
  Check,
  ChevronDown,
  ChevronLeft,
  Download,
  Eye,
  FolderTree,
  ImagePlus,
  List,
  Plus,
  QrCode,
  Search,
  Settings2,
  Upload,
  X,
} from "lucide-react";

type OrgNode = {
  id: string;
  name: string;
  type: "集团" | "项目组" | "项目" | "项目子节点";
  children?: OrgNode[];
};

type FlatOrgNode = OrgNode & { path: string };

type CouponTemplateOption = {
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

type SelectedCoupon = CouponTemplateOption & {
  issueVolume: string;
  perUserLimit: string;
  perUserDailyLimit: string;
  dailyMaxIssue: string;
};

type ReceiveRule = "会员即可领取" | "限会员卡级领取";
type ConfigView = "list" | "create" | "records" | "rules";

type ConfigRow = {
  id: string;
  templateId: string;
  couponName: string;
  validity: string;
  issuerOrgType: OrgNode["type"];
  issuerOrgName: string;
  propertySetting: "代发" | "直发";
  issueVolume: number;
  remainingVolume: number;
  perUserLimit: number | "不限制";
  perUserDailyLimit: number | "不限制";
  dailyMaxIssue: number | "不限制";
  receiveRule: ReceiveRule;
  verifierOrgNames: string[];
};

type IssueRecordRow = {
  id: string;
  batchId: string;
  templateId: string;
  couponName: string;
  issuerOrgType: OrgNode["type"];
  issuerOrgName: string;
  issueMethod: "扫码领券";
  mobile: string;
  memberNo: string;
  issueAt: string;
  issuerUser: string;
  remark: string;
  issueResult: "成功" | "失败";
};

type OperationLogRow = {
  id: string;
  templateId: string;
  couponName: string;
  issuerOrgType: OrgNode["type"];
  issuerOrgName: string;
  operationType: "初始投放" | "编辑配置" | "更新规则";
  operationCount: number;
  operationAt: string;
  operator: string;
};

type RulesState = {
  noticeMode: "小程序消息" | "图文消息";
  title: string;
  jumpApp: string;
  qrValidDays: string;
};

type EditorState = {
  issuerOrgName: string;
  propertySetting: "代发" | "直发";
  receiveRule: ReceiveRule;
  levelNames: string[];
  coupons: SelectedCoupon[];
};

type OrgDetailState = { title: string; names: string[] } | null;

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

const TEMPLATE_OPTIONS: CouponTemplateOption[] = [
  {
    id: "SRC-001",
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
    id: "SRC-002",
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
    id: "SRC-003",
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
    id: "SRC-004",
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
    id: "SRC-005",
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

const CONFIG_ROWS_SEED: ConfigRow[] = [
  {
    id: "CFG202604150001",
    templateId: "QM202604020004",
    couponName: "春季满100减20券",
    validity: "领取后7天有效",
    issuerOrgType: "项目",
    issuerOrgName: "上海静安项目",
    propertySetting: "代发",
    issueVolume: 10,
    remainingVolume: 4,
    perUserLimit: 1,
    perUserDailyLimit: 1,
    dailyMaxIssue: 1,
    receiveRule: "会员即可领取",
    verifierOrgNames: ["上海静安项目", "上海静安项目 / 服务台"],
  },
  {
    id: "CFG202604150002",
    templateId: "QM202604020005",
    couponName: "周末餐饮88折券",
    validity: "领取后当日有效",
    issuerOrgType: "项目子节点",
    issuerOrgName: "南京河西项目 / 西广场",
    propertySetting: "代发",
    issueVolume: 30,
    remainingVolume: 12,
    perUserLimit: 2,
    perUserDailyLimit: "不限制",
    dailyMaxIssue: "不限制",
    receiveRule: "会员即可领取",
    verifierOrgNames: ["南京河西项目", "南京河西项目 / 西广场"],
  },
  {
    id: "CFG202604150003",
    templateId: "QM202604020006",
    couponName: "停车2小时券",
    validity: "领取后30天有效",
    issuerOrgType: "集团",
    issuerOrgName: "万象零售集团",
    propertySetting: "直发",
    issueVolume: 100,
    remainingVolume: 93,
    perUserLimit: 10,
    perUserDailyLimit: "不限制",
    dailyMaxIssue: "不限制",
    receiveRule: "限会员卡级领取",
    verifierOrgNames: ["武汉天地项目", "武汉天地项目 / 停车场"],
  },
];

const ISSUE_RECORDS_SEED: IssueRecordRow[] = [
  {
    id: "IR202604150001",
    batchId: "QR170148493",
    templateId: "QM202604020004",
    couponName: "春季满100减20券",
    issuerOrgType: "项目",
    issuerOrgName: "上海静安项目",
    issueMethod: "扫码领券",
    mobile: "186****0362",
    memberNo: "20260010541427",
    issueAt: "2026-04-10 17:07:24",
    issuerUser: "mxyc1",
    remark: "商场活动扫码领券",
    issueResult: "成功",
  },
  {
    id: "IR202604150002",
    batchId: "QR170148285",
    templateId: "QM202604020005",
    couponName: "周末餐饮88折券",
    issuerOrgType: "项目子节点",
    issuerOrgName: "南京河西项目 / 西广场",
    issueMethod: "扫码领券",
    mobile: "186****0362",
    memberNo: "20260010541427",
    issueAt: "2026-04-10 17:02:25",
    issuerUser: "mxyc1",
    remark: "周末客流补贴",
    issueResult: "成功",
  },
  {
    id: "IR202604150003",
    batchId: "QR170148015",
    templateId: "QM202604020006",
    couponName: "停车2小时券",
    issuerOrgType: "集团",
    issuerOrgName: "万象零售集团",
    issueMethod: "扫码领券",
    mobile: "137****8821",
    memberNo: "20260018880001",
    issueAt: "2026-04-10 16:57:24",
    issuerUser: "group_ops_01",
    remark: "停车活动礼包",
    issueResult: "成功",
  },
];

const OPERATION_LOG_SEED: OperationLogRow[] = [
  {
    id: "OP202604150001",
    templateId: "QM202604020004",
    couponName: "春季满100减20券",
    issuerOrgType: "项目",
    issuerOrgName: "上海静安项目",
    operationType: "初始投放",
    operationCount: 1,
    operationAt: "2026-03-11 19:07:20",
    operator: "mc_issue_01",
  },
  {
    id: "OP202604150002",
    templateId: "QM202604020005",
    couponName: "周末餐饮88折券",
    issuerOrgType: "项目子节点",
    issuerOrgName: "南京河西项目 / 西广场",
    operationType: "编辑配置",
    operationCount: 1,
    operationAt: "2026-04-09 08:12:33",
    operator: "mc_ops_02",
  },
];

const LEVEL_OPTIONS = ["银卡会员", "金卡会员", "白金卡会员", "王者卡", "荣耀王者卡", "测试卡级"] as const;
const ISSUE_TYPE_OPTIONS = ["全部", "集团", "项目组", "项目", "项目子节点"] as const;
const RECEIVE_RULE_OPTIONS: ReceiveRule[] = ["会员即可领取", "限会员卡级领取"];

const createEmptySelectedCoupon = (coupon: CouponTemplateOption): SelectedCoupon => ({
  ...coupon,
  issueVolume: "1",
  perUserLimit: "1",
  perUserDailyLimit: "1",
  dailyMaxIssue: "1",
});

function flattenOrgs(nodes: OrgNode[], parent = ""): FlatOrgNode[] {
  return nodes.flatMap((node) => {
    const path = parent ? `${parent} / ${node.name}` : node.name;
    return [{ ...node, path }, ...flattenOrgs(node.children || [], path)];
  });
}

const ORG_LIST = flattenOrgs(ORG_TREE);
const ORG_MAP = Object.fromEntries(ORG_LIST.map((item) => [item.name, item])) as Record<string, FlatOrgNode>;

function getOrgTypeByName(name: string) {
  return ORG_MAP[name]?.type || "-";
}

function getCreatorName(display: string) {
  return display.split(" / ").pop()?.trim() || display;
}

function pruneOrgTreeBySelectable(nodes: OrgNode[], selectable: Set<string>): OrgNode[] {
  return nodes.flatMap((node) => {
    const nextChildren = pruneOrgTreeBySelectable(node.children || [], selectable);
    const keepSelf = selectable.has(node.name) || nextChildren.length > 0;
    if (!keepSelf) return [];
    return [{ ...node, children: nextChildren.length ? nextChildren : undefined }];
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

function Card({
  title,
  children,
  actions,
}: {
  title: string;
  children: React.ReactNode;
  actions?: React.ReactNode;
}) {
  return (
    <div className="rounded-[24px] border border-slate-200 bg-white p-6 shadow-sm">
      <div className="mb-4 flex flex-wrap items-center justify-between gap-3">
        <div className="text-base font-semibold text-slate-900">{title}</div>
        {actions}
      </div>
      {children}
    </div>
  );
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
  disabled = false,
}: {
  value?: string;
  onChange?: (value: string) => void;
  placeholder: string;
  disabled?: boolean;
}) {
  return (
    <input
      value={value}
      onChange={onChange ? (event) => onChange(event.target.value) : undefined}
      disabled={disabled}
      placeholder={placeholder}
      className="h-10 w-full rounded-xl border border-slate-200 bg-white px-3 text-sm outline-none transition focus:border-sky-400 focus:ring-2 focus:ring-sky-100 disabled:cursor-not-allowed disabled:bg-slate-50 disabled:text-slate-400"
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
  disabled = false,
}: {
  value?: string;
  onChange?: (value: string) => void;
  options: readonly string[] | string[];
  disabled?: boolean;
}) {
  return (
    <select
      value={value}
      onChange={onChange ? (event) => onChange(event.target.value) : undefined}
      disabled={disabled}
      className="h-10 w-full rounded-xl border border-slate-200 bg-white px-3 text-sm outline-none transition focus:border-sky-400 focus:ring-2 focus:ring-sky-100 disabled:cursor-not-allowed disabled:bg-slate-50 disabled:text-slate-400"
    >
      {options.map((item) => (
        <option key={item}>{item}</option>
      ))}
    </select>
  );
}

function Modal({
  title,
  onClose,
  children,
  wide = false,
}: {
  title: string;
  onClose: () => void;
  children: React.ReactNode;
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

function OrgPicker({
  value,
  onChange,
  placeholder,
  allowedNames,
}: {
  value: string;
  onChange: (value: string) => void;
  placeholder: string;
  allowedNames?: string[];
}) {
  const ref = useRef<HTMLDivElement>(null);
  const [open, setOpen] = useState(false);
  const [keyword, setKeyword] = useState("");
  useOutsideClick(ref, () => setOpen(false));
  const selected = value ? [value] : [];
  const selectableNames = allowedNames ? new Set(allowedNames) : undefined;
  const treeData = selectableNames ? pruneOrgTreeBySelectable(ORG_TREE, selectableNames) : ORG_TREE;
  const selectedItems = ORG_LIST.filter((item) => item.name === value);

  return (
    <div className="relative" ref={ref}>
      <button
        type="button"
        onClick={() => setOpen((current) => !current)}
        className={`flex h-10 w-full items-center justify-between rounded-xl border border-slate-200 bg-white px-3 text-left text-sm outline-none transition hover:border-slate-300 ${
          open ? "border-sky-400 ring-2 ring-sky-100" : ""
        }`}
      >
        <div className="flex min-w-0 flex-1 items-center gap-2 overflow-hidden">
          <FolderTree className="h-4 w-4 shrink-0 text-slate-400" />
          {selectedItems.length === 0 ? (
            <span className="truncate text-slate-400">{placeholder}</span>
          ) : (
            <span className="truncate text-slate-700">{selectedItems[0].name}</span>
          )}
        </div>
        <div className="ml-2 flex shrink-0 items-center gap-1">
          {selectedItems.length > 0 ? (
            <span
              onClick={(event) => {
                event.stopPropagation();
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
        <div className="absolute left-0 top-[46px] z-30 w-[420px] max-w-[calc(100vw-64px)] rounded-2xl border border-slate-200 bg-white shadow-xl">
          <div className="border-b border-slate-100 p-3">
            <div className="mb-2 text-sm font-medium text-slate-800">组织架构</div>
            <Input value={keyword} onChange={setKeyword} placeholder="请输入组织名称" />
          </div>
          <div className="max-h-[340px] overflow-y-auto overflow-x-hidden p-2">
            {treeData.map((node) => (
              <OrgTreeNode
                key={node.id}
                node={node}
                keyword={keyword}
                selected={selected}
                selectableNames={selectableNames}
                onToggle={(name) => {
                  onChange(name);
                  setOpen(false);
                }}
              />
            ))}
          </div>
          <div className="flex items-center justify-between border-t border-slate-100 px-3 py-2 text-xs text-slate-500">
            <span>{selectedItems.length > 0 ? `已选择：${selectedItems[0].name}` : "未选择组织节点"}</span>
            <div className="flex items-center gap-2">
              <button type="button" onClick={() => onChange("")} className="rounded-lg px-3 py-1.5 hover:bg-slate-50">
                清空
              </button>
              <button type="button" onClick={() => setOpen(false)} className="rounded-lg bg-sky-500 px-3 py-1.5 text-white hover:bg-sky-600">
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
  const items = state.names.map((name) => ORG_MAP[name]).filter(Boolean);
  return (
    <Modal title={state.title} onClose={onClose}>
      <div className="space-y-4 p-6">
        {items.length === 0 ? (
          <div className="rounded-2xl border border-dashed border-slate-200 bg-slate-50 px-4 py-8 text-center text-sm text-slate-500">
            暂无组织节点
          </div>
        ) : (
          items.map((item) => (
            <div key={item.id} className="rounded-2xl border border-slate-200 bg-slate-50 px-4 py-3">
              <div className="flex items-center gap-2">
                <span className="font-medium text-slate-800">{item.name}</span>
                <span className="rounded bg-slate-200 px-1.5 py-0.5 text-[10px] text-slate-600">{item.type}</span>
              </div>
              <div className="mt-1 text-xs text-slate-500">{item.path}</div>
            </div>
          ))
        )}
      </div>
      <div className="flex justify-end border-t border-slate-100 px-6 py-5">
        <button type="button" onClick={onClose} className="rounded-2xl border border-slate-200 bg-white px-5 py-3 text-sm text-slate-700 hover:bg-slate-50">
          关闭
        </button>
      </div>
    </Modal>
  );
}

function SelectCouponModal({
  open,
  candidates,
  selectedCoupons,
  onClose,
  onSave,
  onShowOrgDetail,
}: {
  open: boolean;
  candidates: CouponTemplateOption[];
  selectedCoupons: SelectedCoupon[];
  onClose: () => void;
  onSave: (coupons: SelectedCoupon[]) => void;
  onShowOrgDetail: (title: string, names: string[]) => void;
}) {
  const [templateIdKeyword, setTemplateIdKeyword] = useState("");
  const [couponNameKeyword, setCouponNameKeyword] = useState("");
  const [couponType, setCouponType] = useState("全部");
  if (!open) return null;
  const selectedIds = selectedCoupons.map((item) => item.id);
  const visible = candidates.filter((item) => {
    const matchesTemplateId = !templateIdKeyword || item.templateId.toLowerCase().includes(templateIdKeyword.toLowerCase());
    const matchesCouponName = !couponNameKeyword || item.couponName.toLowerCase().includes(couponNameKeyword.toLowerCase());
    const matchesType = couponType === "全部" || item.couponType === couponType;
    return matchesTemplateId && matchesCouponName && matchesType;
  });

  return (
    <Modal title="选择券" onClose={onClose} wide>
      <div className="space-y-6 p-6">
        <div className="grid grid-cols-4 gap-4">
          <Field label="券模板编号">
            <Input value={templateIdKeyword} onChange={setTemplateIdKeyword} placeholder="请输入券模板编号" />
          </Field>
          <Field label="券名称">
            <Input value={couponNameKeyword} onChange={setCouponNameKeyword} placeholder="请输入券名称" />
          </Field>
          <Field label="券类型">
            <Select value={couponType} onChange={setCouponType} options={["全部", "代金券", "折扣券", "兑换券", "停车券", "优惠券", "入场券"]} />
          </Field>
        </div>

        <div className="overflow-x-auto">
          <table className="min-w-[1260px] w-full border-collapse text-sm">
            <thead className="bg-slate-50 text-slate-600">
              <tr>
                {["选择", "券类型", "券模板编号", "券名称", "券创建方类型", "券创建方", "券码有效期", "券可核销方", "总库存", "可用库存", "最后修改"].map((title) => (
                  <th key={title} className="whitespace-nowrap border-b border-r border-slate-200 px-3 py-3 text-left font-medium">
                    {title}
                  </th>
                ))}
              </tr>
            </thead>
            <tbody>
              {visible.map((item) => {
                const checked = selectedIds.includes(item.id);
                return (
                  <tr key={item.id} className="odd:bg-white even:bg-slate-50/40">
                    <td className="border-b border-r border-slate-200 px-3 py-3">
                      <input
                        type="checkbox"
                        checked={checked}
                        onChange={() => {
                          const exists = selectedCoupons.find((coupon) => coupon.id === item.id);
                          if (exists) onSave(selectedCoupons.filter((coupon) => coupon.id !== item.id));
                          else onSave([...selectedCoupons, createEmptySelectedCoupon(item)]);
                        }}
                      />
                    </td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{item.couponType}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3 font-medium text-sky-700">{item.templateId}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{item.couponName}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{getOrgTypeByName(getCreatorName(item.creatorDisplay))}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{item.creatorDisplay}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{item.validity}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">
                      <button type="button" onClick={() => onShowOrgDetail(`券可核销方 - ${item.couponName}`, item.verifierOrgNames)} className="text-sky-600 hover:text-sky-700">
                        查看
                      </button>
                    </td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{item.totalStock}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{item.availableStock}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{item.updatedAt}</td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        </div>

        <div className="flex justify-end gap-3 border-t border-slate-100 pt-5">
          <button type="button" onClick={onClose} className="rounded-2xl border border-slate-200 bg-white px-5 py-3 text-sm text-slate-700 hover:bg-slate-50">
            取消
          </button>
          <button type="button" onClick={onClose} className="rounded-2xl bg-sky-500 px-5 py-3 text-sm font-medium text-white hover:bg-sky-600">
            保存选择
          </button>
        </div>
      </div>
    </Modal>
  );
}

function RulesPanel({
  state,
  onChange,
  onBack,
}: {
  state: RulesState;
  onChange: (next: RulesState) => void;
  onBack: () => void;
}) {
  return (
    <div className="space-y-6">
      <div className="flex items-center gap-3">
        <button type="button" onClick={onBack} className="inline-flex items-center gap-2 rounded-2xl border border-slate-200 bg-white px-4 py-2 text-sm text-slate-700 hover:bg-slate-50">
          <ChevronLeft className="h-4 w-4" />
          返回配置列表
        </button>
      </div>

      <Card title="扫码领券配置">
        <div className="grid grid-cols-4 gap-4">
          <Field label="消息通知方式" wide>
            <div className="flex flex-wrap items-center gap-6 rounded-2xl border border-slate-200 bg-white px-4 py-3 text-sm text-slate-700">
              {["小程序消息", "图文消息"].map((item) => (
                <label key={item} className="inline-flex items-center gap-2">
                  <input
                    type="radio"
                    checked={state.noticeMode === item}
                    onChange={() => onChange({ ...state, noticeMode: item as RulesState["noticeMode"] })}
                  />
                  {item}
                </label>
              ))}
            </div>
          </Field>

          <Field label="消息图片素材" wide>
            <div className="rounded-2xl border border-slate-200 bg-white p-4">
              <div className="flex items-start gap-4">
                <div className="flex h-[120px] w-[120px] items-center justify-center rounded-2xl border border-dashed border-slate-300 bg-slate-50 text-slate-400">
                  <ImagePlus className="h-8 w-8" />
                </div>
                <div className="space-y-3 text-sm text-slate-600">
                  <button type="button" className="rounded-xl bg-sky-500 px-4 py-2 text-white hover:bg-sky-600">
                    更换素材
                  </button>
                  <div>建议尺寸：520*416；支持 JPG、PNG；大小不超过 2MB。</div>
                  <div>删除券码消息素材后，对应消息推送将失败。</div>
                </div>
              </div>
            </div>
          </Field>

          <Field label="消息标题" wide>
            <Input value={state.title} onChange={(value) => onChange({ ...state, title: value })} placeholder="恭喜您已获得优惠券，赶快点击领取吧！" />
          </Field>

          <Field label="选择跳转小程序" wide>
            <Input value={state.jumpApp} onChange={(value) => onChange({ ...state, jumpApp: value })} placeholder="请输入跳转的小程序标识" />
          </Field>
        </div>
      </Card>

      <Card title="二维码有效时间配置">
        <div className="grid grid-cols-4 gap-4">
          <Field label="长效二维码有效期">
            <div className="flex items-center gap-2">
              <Input value={state.qrValidDays} onChange={(value) => onChange({ ...state, qrValidDays: value.replace(/[^0-9]/g, "") })} placeholder="1" />
              <span className="text-sm text-slate-500">天</span>
            </div>
          </Field>
        </div>
      </Card>
    </div>
  );
}

function ConfigEditor({
  editor,
  onChange,
  onBack,
  onSubmit,
  onShowOrgDetail,
}: {
  editor: EditorState;
  onChange: (next: EditorState) => void;
  onBack: () => void;
  onSubmit: () => void;
  onShowOrgDetail: (title: string, names: string[]) => void;
}) {
  const [pickerOpen, setPickerOpen] = useState(false);

  return (
    <div className="space-y-6">
      <div className="flex items-center gap-3">
        <button type="button" onClick={onBack} className="inline-flex items-center gap-2 rounded-2xl border border-slate-200 bg-white px-4 py-2 text-sm text-slate-700 hover:bg-slate-50">
          <ChevronLeft className="h-4 w-4" />
          返回配置列表
        </button>
      </div>

      <div className="rounded-2xl border border-amber-200 bg-amber-50 px-5 py-4 text-sm text-amber-700">
        温馨提示：1. 扫码领券配置发布后会影响前台领券动线；2. 请先确认发券方主体与券模板允许的发放范围一致。
      </div>

      <Card title="新增扫码领券配置">
        <div className="grid grid-cols-4 gap-4">
          <Field label="发券方名称" wide>
            <OrgPicker value={editor.issuerOrgName} onChange={(value) => onChange({ ...editor, issuerOrgName: value })} placeholder="请选择发券方名称" />
          </Field>
          <Field label="发券方">
            <Input value={editor.issuerOrgName ? getOrgTypeByName(editor.issuerOrgName) : ""} placeholder="由发券方名称自动带出" disabled />
          </Field>
          <Field label="属性设置">
            <Select value={editor.propertySetting} onChange={(value) => onChange({ ...editor, propertySetting: value as EditorState["propertySetting"] })} options={["代发", "直发"]} />
          </Field>
        </div>
      </Card>

      <Card
        title="添加券"
        actions={
          <button type="button" onClick={() => setPickerOpen(true)} className="inline-flex items-center gap-2 rounded-2xl bg-sky-500 px-4 py-2 text-sm font-medium text-white hover:bg-sky-600">
            <Plus className="h-4 w-4" />
            选择券
          </button>
        }
      >
        <div className="mb-4 text-xs text-slate-500">请先完成发券方信息配置，再选择要投放的券模板。</div>

        <div className="overflow-x-auto">
          <table className="min-w-[1180px] w-full border-collapse text-sm">
            <thead className="bg-slate-50 text-slate-600">
              <tr>
                {["券类型", "券模板编号", "券名称", "库存", "可用", "单商家投放量", "每人最多领取", "每人每日最多领取", "每日最多发放", "核销方", "操作"].map((title) => (
                  <th key={title} className="whitespace-nowrap border-b border-r border-slate-200 px-3 py-3 text-left font-medium">
                    {title}
                  </th>
                ))}
              </tr>
            </thead>
            <tbody>
              {editor.coupons.length === 0 ? (
                <tr>
                  <td colSpan={11} className="border-b border-r border-slate-200 px-3 py-8 text-center text-slate-400">
                    请选择券模板
                  </td>
                </tr>
              ) : (
                editor.coupons.map((coupon) => (
                  <tr key={coupon.id} className="odd:bg-white even:bg-slate-50/40">
                    <td className="border-b border-r border-slate-200 px-3 py-3">{coupon.couponType}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3 font-medium text-sky-700">{coupon.templateId}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{coupon.couponName}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{coupon.totalStock}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{coupon.availableStock}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">
                      <Input
                        value={coupon.issueVolume}
                        onChange={(value) =>
                          onChange({
                            ...editor,
                            coupons: editor.coupons.map((item) =>
                              item.id === coupon.id ? { ...item, issueVolume: value.replace(/[^0-9]/g, "") } : item,
                            ),
                          })
                        }
                        placeholder="1"
                      />
                    </td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">
                      <Input
                        value={coupon.perUserLimit}
                        onChange={(value) =>
                          onChange({
                            ...editor,
                            coupons: editor.coupons.map((item) =>
                              item.id === coupon.id ? { ...item, perUserLimit: value.replace(/[^0-9]/g, "") } : item,
                            ),
                          })
                        }
                        placeholder="1"
                      />
                    </td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">
                      <Input
                        value={coupon.perUserDailyLimit}
                        onChange={(value) =>
                          onChange({
                            ...editor,
                            coupons: editor.coupons.map((item) =>
                              item.id === coupon.id ? { ...item, perUserDailyLimit: value.replace(/[^0-9]/g, "") } : item,
                            ),
                          })
                        }
                        placeholder="1"
                      />
                    </td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">
                      <Input
                        value={coupon.dailyMaxIssue}
                        onChange={(value) =>
                          onChange({
                            ...editor,
                            coupons: editor.coupons.map((item) =>
                              item.id === coupon.id ? { ...item, dailyMaxIssue: value.replace(/[^0-9]/g, "") } : item,
                            ),
                          })
                        }
                        placeholder="1"
                      />
                    </td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">
                      <button type="button" onClick={() => onShowOrgDetail(`券可核销方 - ${coupon.couponName}`, coupon.verifierOrgNames)} className="text-sky-600 hover:text-sky-700">
                        查看
                      </button>
                    </td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">
                      <button
                        type="button"
                        onClick={() => onChange({ ...editor, coupons: editor.coupons.filter((item) => item.id !== coupon.id) })}
                        className="inline-flex items-center gap-1 text-rose-600 hover:text-rose-700"
                      >
                        <TrashIcon />
                        删除
                      </button>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      </Card>

      <Card title="券领取限制">
        <div className="space-y-4">
          <div className="flex flex-wrap items-center gap-5 text-sm text-slate-700">
            {RECEIVE_RULE_OPTIONS.map((item) => (
              <label key={item} className="inline-flex items-center gap-2">
                <input type="radio" checked={editor.receiveRule === item} onChange={() => onChange({ ...editor, receiveRule: item })} />
                {item}
              </label>
            ))}
          </div>
          {editor.receiveRule === "限会员卡级领取" ? (
            <div className="flex flex-wrap gap-3 rounded-2xl border border-slate-200 bg-slate-50 px-4 py-4 text-sm text-slate-700">
              {LEVEL_OPTIONS.map((item) => (
                <label key={item} className="inline-flex items-center gap-2">
                  <input
                    type="checkbox"
                    checked={editor.levelNames.includes(item)}
                    onChange={() =>
                      onChange({
                        ...editor,
                        levelNames: editor.levelNames.includes(item)
                          ? editor.levelNames.filter((name) => name !== item)
                          : [...editor.levelNames, item],
                      })
                    }
                  />
                  {item}
                </label>
              ))}
            </div>
          ) : null}
        </div>
      </Card>

      <div className="flex items-center gap-3">
        <button type="button" onClick={onSubmit} className="rounded-2xl bg-sky-500 px-6 py-3 text-sm font-medium text-white hover:bg-sky-600">
          提交
        </button>
        <button type="button" onClick={onBack} className="rounded-2xl border border-slate-200 bg-white px-6 py-3 text-sm text-slate-700 hover:bg-slate-50">
          返回
        </button>
      </div>

      <SelectCouponModal
        open={pickerOpen}
        candidates={TEMPLATE_OPTIONS}
        selectedCoupons={editor.coupons}
        onClose={() => setPickerOpen(false)}
        onSave={(coupons) => onChange({ ...editor, coupons })}
        onShowOrgDetail={onShowOrgDetail}
      />
    </div>
  );
}

function TrashIcon() {
  return <X className="h-3.5 w-3.5" />;
}

export default function ScanReceiveCouponConfigPage() {
  const [view, setView] = useState<ConfigView>("list");
  const [configs, setConfigs] = useState<ConfigRow[]>(CONFIG_ROWS_SEED);
  const [issueRecords] = useState<IssueRecordRow[]>(ISSUE_RECORDS_SEED);
  const [rules, setRules] = useState<RulesState>({
    noticeMode: "小程序消息",
    title: "恭喜您已获得优惠券，赶快点击领取吧！",
    jumpApp: "mxyc",
    qrValidDays: "1",
  });
  const [editor, setEditor] = useState<EditorState>({
    issuerOrgName: "",
    propertySetting: "代发",
    receiveRule: "会员即可领取",
    levelNames: [],
    coupons: [],
  });
  const [configKeyword, setConfigKeyword] = useState("");
  const [configCouponName, setConfigCouponName] = useState("");
  const [configIssuerType, setConfigIssuerType] = useState("全部");
  const [configIssuerName, setConfigIssuerName] = useState("");
  const [recordTemplateId, setRecordTemplateId] = useState("");
  const [recordMemberNo, setRecordMemberNo] = useState("");
  const [recordIssuerType, setRecordIssuerType] = useState("全部");
  const [recordIssuerName, setRecordIssuerName] = useState("");
  const [recordMobile, setRecordMobile] = useState("");
  const [recordResult, setRecordResult] = useState("全部");
  const [recordIssuerUser, setRecordIssuerUser] = useState("");
  const [notice, setNotice] = useState("");
  const [orgDetail, setOrgDetail] = useState<OrgDetailState>(null);
  const [operationLogFor, setOperationLogFor] = useState<ConfigRow | null>(null);

  const filteredConfigs = useMemo(() => {
    return configs.filter((item) => {
      const matchesKeyword = !configKeyword || item.templateId.toLowerCase().includes(configKeyword.toLowerCase());
      const matchesCouponName = !configCouponName || item.couponName.toLowerCase().includes(configCouponName.toLowerCase());
      const matchesIssuerType = configIssuerType === "全部" || item.issuerOrgType === configIssuerType;
      const matchesIssuerName = !configIssuerName || item.issuerOrgName === configIssuerName;
      return matchesKeyword && matchesCouponName && matchesIssuerType && matchesIssuerName;
    });
  }, [configs, configKeyword, configCouponName, configIssuerType, configIssuerName]);

  const filteredIssueRecords = useMemo(() => {
    return issueRecords.filter((item) => {
      const matchesTemplateId = !recordTemplateId || item.templateId.toLowerCase().includes(recordTemplateId.toLowerCase());
      const matchesMemberNo = !recordMemberNo || item.memberNo.toLowerCase().includes(recordMemberNo.toLowerCase());
      const matchesIssuerType = recordIssuerType === "全部" || item.issuerOrgType === recordIssuerType;
      const matchesIssuerName = !recordIssuerName || item.issuerOrgName === recordIssuerName;
      const matchesMobile = !recordMobile || item.mobile.includes(recordMobile);
      const matchesResult = recordResult === "全部" || item.issueResult === recordResult;
      const matchesIssuerUser = !recordIssuerUser || item.issuerUser.toLowerCase().includes(recordIssuerUser.toLowerCase());
      return matchesTemplateId && matchesMemberNo && matchesIssuerType && matchesIssuerName && matchesMobile && matchesResult && matchesIssuerUser;
    });
  }, [issueRecords, recordTemplateId, recordMemberNo, recordIssuerType, recordIssuerName, recordMobile, recordResult, recordIssuerUser]);

  const issuerAllowedNames = useMemo(() => ORG_LIST.map((item) => item.name), []);

  return (
    <div className="min-h-screen bg-slate-50 p-6 text-slate-900">
      <div className="mx-auto max-w-[1800px] space-y-6">
        <div className="rounded-[28px] border border-slate-200 bg-white px-6 py-5 shadow-sm">
          <div className="flex flex-wrap items-center justify-between gap-4">
            <div>
              <h1 className="text-2xl font-semibold tracking-tight">扫码领券配置</h1>
              <p className="mt-1 text-sm text-slate-500">基于券模板配置扫码领券投放规则，并记录实际发券与操作轨迹。</p>
            </div>
            <div className="flex flex-wrap items-center gap-2">
              <button
                type="button"
                onClick={() => {
                  setView("create");
                  setEditor({ issuerOrgName: "", propertySetting: "代发", receiveRule: "会员即可领取", levelNames: [], coupons: [] });
                }}
                className="inline-flex items-center gap-2 rounded-2xl bg-sky-500 px-4 py-2.5 text-sm font-medium text-white hover:bg-sky-600"
              >
                <Plus className="h-4 w-4" />
                新增
              </button>
              <button
                type="button"
                onClick={() => setNotice("已模拟导出当前配置列表。")}
                className="inline-flex items-center gap-2 rounded-2xl border border-slate-200 bg-white px-4 py-2.5 text-sm text-slate-700 hover:bg-slate-50"
              >
                <Download className="h-4 w-4" />
                导出
              </button>
              <button
                type="button"
                onClick={() => setView("records")}
                className={`inline-flex items-center gap-2 rounded-2xl px-4 py-2.5 text-sm ${view === "records" ? "bg-sky-50 text-sky-700 ring-1 ring-sky-200" : "border border-slate-200 bg-white text-slate-700 hover:bg-slate-50"}`}
              >
                <List className="h-4 w-4" />
                发券记录
              </button>
              <button
                type="button"
                onClick={() => setView("rules")}
                className={`inline-flex items-center gap-2 rounded-2xl px-4 py-2.5 text-sm ${view === "rules" ? "bg-sky-50 text-sky-700 ring-1 ring-sky-200" : "border border-slate-200 bg-white text-slate-700 hover:bg-slate-50"}`}
              >
                <Settings2 className="h-4 w-4" />
                规则配置
              </button>
            </div>
          </div>
        </div>

        {notice ? (
          <div className="rounded-2xl border border-emerald-200 bg-emerald-50 px-5 py-4 text-sm text-emerald-700">
            {notice}
          </div>
        ) : null}

        {view === "list" ? (
          <>
            <Card title="查询条件">
              <div className="grid grid-cols-4 gap-4 xl:grid-cols-6">
                <Field label="券模板编号">
                  <Input value={configKeyword} onChange={setConfigKeyword} placeholder="请输入券模板编号" />
                </Field>
                <Field label="券名称">
                  <Input value={configCouponName} onChange={setConfigCouponName} placeholder="请输入券名称" />
                </Field>
                <Field label="发券方">
                  <Select value={configIssuerType} onChange={setConfigIssuerType} options={ISSUE_TYPE_OPTIONS} />
                </Field>
                <Field label="发券方名称">
                  <OrgPicker value={configIssuerName} onChange={setConfigIssuerName} placeholder="请选择发券方名称" allowedNames={issuerAllowedNames} />
                </Field>
              </div>
              <div className="mt-5 flex items-center gap-3">
                <button type="button" className="inline-flex h-10 items-center gap-2 rounded-2xl bg-sky-500 px-4 text-sm font-medium text-white hover:bg-sky-600">
                  <Search className="h-4 w-4" />
                  查询
                </button>
                <button
                  type="button"
                  onClick={() => {
                    setConfigKeyword("");
                    setConfigCouponName("");
                    setConfigIssuerType("全部");
                    setConfigIssuerName("");
                  }}
                  className="rounded-2xl border border-slate-200 bg-white px-4 py-2 text-sm text-slate-700 hover:bg-slate-50"
                >
                  重置
                </button>
              </div>
            </Card>

            <Card title={`扫码领券配置列表`} actions={<div className="text-sm text-slate-500">共 {filteredConfigs.length} 条配置</div>}>
              <div className="overflow-x-auto">
                <table className="min-w-[1560px] w-full border-collapse text-sm">
                  <thead className="bg-slate-50 text-slate-600">
                    <tr>
                      {["编号", "券模板编号", "券名称", "有效期", "发券方", "发券方名称", "属性", "投放量", "剩余量", "每人最多领取", "每人每天最多领取", "每日最多发放", "领取限制", "操作"].map((title) => (
                        <th key={title} className="whitespace-nowrap border-b border-r border-slate-200 px-3 py-3 text-left font-medium">
                          {title}
                        </th>
                      ))}
                    </tr>
                  </thead>
                  <tbody>
                    {filteredConfigs.map((item) => (
                      <tr key={item.id} className="odd:bg-white even:bg-slate-50/40">
                        <td className="border-b border-r border-slate-200 px-3 py-3">{item.id}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3 font-medium text-sky-700">{item.templateId}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">{item.couponName}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">{item.validity}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">{item.issuerOrgType}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">{item.issuerOrgName}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">{item.propertySetting}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">{item.issueVolume}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3 text-sky-700">{item.remainingVolume}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">{item.perUserLimit}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">{item.perUserDailyLimit}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">{item.dailyMaxIssue}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">{item.receiveRule}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">
                          <button type="button" onClick={() => setOperationLogFor(item)} className="text-sky-600 hover:text-sky-700">
                            操作记录
                          </button>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </Card>
          </>
        ) : null}

        {view === "create" ? (
          <ConfigEditor
            editor={editor}
            onChange={setEditor}
            onBack={() => setView("list")}
            onSubmit={() => {
              const nextRows = editor.coupons.map((coupon, index) => ({
                id: `CFG${Date.now()}${index}`,
                templateId: coupon.templateId,
                couponName: coupon.couponName,
                validity: coupon.validity,
                issuerOrgType: getOrgTypeByName(editor.issuerOrgName) as OrgNode["type"],
                issuerOrgName: editor.issuerOrgName,
                propertySetting: editor.propertySetting,
                issueVolume: Number(coupon.issueVolume || 0),
                remainingVolume: Number(coupon.issueVolume || 0),
                perUserLimit: Number(coupon.perUserLimit || 0),
                perUserDailyLimit: Number(coupon.perUserDailyLimit || 0),
                dailyMaxIssue: Number(coupon.dailyMaxIssue || 0),
                receiveRule: editor.receiveRule,
                verifierOrgNames: coupon.verifierOrgNames,
              }));
              if (nextRows.length > 0) {
                setConfigs((prev) => [...nextRows, ...prev]);
                setNotice(`已新增 ${nextRows.length} 条扫码领券配置。`);
              }
              setView("list");
            }}
            onShowOrgDetail={(title, names) => setOrgDetail({ title, names })}
          />
        ) : null}

        {view === "records" ? (
          <div className="space-y-6">
            <div className="flex items-center gap-3">
              <button type="button" onClick={() => setView("list")} className="inline-flex items-center gap-2 rounded-2xl border border-slate-200 bg-white px-4 py-2 text-sm text-slate-700 hover:bg-slate-50">
                <ChevronLeft className="h-4 w-4" />
                返回配置列表
              </button>
              <button type="button" onClick={() => setNotice("已模拟导出发券记录。")} className="inline-flex items-center gap-2 rounded-2xl border border-slate-200 bg-white px-4 py-2 text-sm text-slate-700 hover:bg-slate-50">
                <Download className="h-4 w-4" />
                导出
              </button>
            </div>

            <Card title="发券记录查询">
              <div className="grid grid-cols-4 gap-4 xl:grid-cols-6">
                <Field label="券模板编号">
                  <Input value={recordTemplateId} onChange={setRecordTemplateId} placeholder="请输入券模板编号" />
                </Field>
                <Field label="会员卡号">
                  <Input value={recordMemberNo} onChange={setRecordMemberNo} placeholder="请输入会员卡号" />
                </Field>
                <Field label="发券方">
                  <Select value={recordIssuerType} onChange={setRecordIssuerType} options={ISSUE_TYPE_OPTIONS} />
                </Field>
                <Field label="发券方名称">
                  <OrgPicker value={recordIssuerName} onChange={setRecordIssuerName} placeholder="请选择发券方名称" allowedNames={issuerAllowedNames} />
                </Field>
                <Field label="用户手机号">
                  <Input value={recordMobile} onChange={setRecordMobile} placeholder="请输入手机号" />
                </Field>
                <Field label="发券结果">
                  <Select value={recordResult} onChange={setRecordResult} options={["全部", "成功", "失败"]} />
                </Field>
                <Field label="发放人">
                  <Input value={recordIssuerUser} onChange={setRecordIssuerUser} placeholder="请输入发放人" />
                </Field>
              </div>
              <div className="mt-5 flex items-center gap-3">
                <button type="button" className="inline-flex h-10 items-center gap-2 rounded-2xl bg-sky-500 px-4 text-sm font-medium text-white hover:bg-sky-600">
                  <Search className="h-4 w-4" />
                  查询
                </button>
              </div>
            </Card>

            <Card title="发券记录列表" actions={<div className="text-sm text-slate-500">共 {filteredIssueRecords.length} 条发券记录</div>}>
              <div className="overflow-x-auto">
                <table className="min-w-[1500px] w-full border-collapse text-sm">
                  <thead className="bg-slate-50 text-slate-600">
                    <tr>
                      {["编号", "发券组", "券模板编号", "券名称", "发券方", "发券方名称", "发券方式", "用户手机号", "会员卡号", "发放时间", "发放人", "发放备注", "发放结果"].map((title) => (
                        <th key={title} className="whitespace-nowrap border-b border-r border-slate-200 px-3 py-3 text-left font-medium">
                          {title}
                        </th>
                      ))}
                    </tr>
                  </thead>
                  <tbody>
                    {filteredIssueRecords.map((item) => (
                      <tr key={item.id} className="odd:bg-white even:bg-slate-50/40">
                        <td className="border-b border-r border-slate-200 px-3 py-3">{item.id}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">{item.batchId}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3 font-medium text-sky-700">{item.templateId}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">{item.couponName}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">{item.issuerOrgType}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">{item.issuerOrgName}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">{item.issueMethod}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">{item.mobile}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">{item.memberNo}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">{item.issueAt}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">{item.issuerUser}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">{item.remark}</td>
                        <td className="border-b border-r border-slate-200 px-3 py-3">{item.issueResult}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </Card>
          </div>
        ) : null}

        {view === "rules" ? <RulesPanel state={rules} onChange={setRules} onBack={() => setView("list")} /> : null}
      </div>

      <OrgDetailModal state={orgDetail} onClose={() => setOrgDetail(null)} />

      {operationLogFor ? (
        <Modal title="操作记录" onClose={() => setOperationLogFor(null)} wide>
          <div className="space-y-6 p-6">
            <div className="grid grid-cols-4 gap-4 xl:grid-cols-6">
              <Field label="操作类型">
                <Select value="全部" options={["全部", "初始投放", "编辑配置", "更新规则"]} />
              </Field>
              <Field label="操作日期" wide>
                <div className="flex items-center gap-2">
                  <Input placeholder="开始日期" />
                  <span className="text-slate-400">至</span>
                  <Input placeholder="结束日期" />
                </div>
              </Field>
            </div>

            <div className="overflow-x-auto">
              <table className="min-w-[1200px] w-full border-collapse text-sm">
                <thead className="bg-slate-50 text-slate-600">
                  <tr>
                    {["编号", "券模板编号", "券名称", "发券方", "发券方名称", "操作类型", "操作数量", "操作时间", "操作人"].map((title) => (
                      <th key={title} className="whitespace-nowrap border-b border-r border-slate-200 px-3 py-3 text-left font-medium">
                        {title}
                      </th>
                    ))}
                  </tr>
                </thead>
                <tbody>
                  {OPERATION_LOG_SEED.filter((item) => item.templateId === operationLogFor.templateId).map((item) => (
                    <tr key={item.id} className="odd:bg-white even:bg-slate-50/40">
                      <td className="border-b border-r border-slate-200 px-3 py-3">{item.id}</td>
                      <td className="border-b border-r border-slate-200 px-3 py-3 font-medium text-sky-700">{item.templateId}</td>
                      <td className="border-b border-r border-slate-200 px-3 py-3">{item.couponName}</td>
                      <td className="border-b border-r border-slate-200 px-3 py-3">{item.issuerOrgType}</td>
                      <td className="border-b border-r border-slate-200 px-3 py-3">{item.issuerOrgName}</td>
                      <td className="border-b border-r border-slate-200 px-3 py-3">{item.operationType}</td>
                      <td className="border-b border-r border-slate-200 px-3 py-3">{item.operationCount}</td>
                      <td className="border-b border-r border-slate-200 px-3 py-3">{item.operationAt}</td>
                      <td className="border-b border-r border-slate-200 px-3 py-3">{item.operator}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        </Modal>
      ) : null}
    </div>
  );
}
