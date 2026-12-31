import React, { useEffect, useMemo, useRef, useState } from "react";
import {
  Building2,
  Check,
  ChevronDown,
  ChevronUp,
  Download,
  FolderTree,
  ListFilter,
  Search,
  X,
} from "lucide-react";

type OrgNode = {
  id: string;
  name: string;
  type: "集团" | "项目组" | "项目" | "项目子节点";
  children?: OrgNode[];
};

type FlatOrgNode = OrgNode & { path: string };

type ContentModalState = {
  title: string;
  content: string;
  couponName: string;
} | null;

type WriteOffRecordRow = {
  id: string;
  templateId: string;
  codeSource: string;
  creator: string;
  thirdParty: string;
  couponType: string;
  couponName: string;
  couponCode: string;
  couponStatus: string;
  benefit: string;
  effectiveAt: string;
  expireAt: string;
  availablePeriod: string;
  userNickname: string;
  userMobile: string;
  uid: string;
  availableVerifierBusiness: string;
  verifierOrgIds: string[];
  userTemplateAvailableCount?: number;
  relatedCouponCodes?: string[];
  couponUsageStatus: string;
  verifierType: string;
  verifierName: string;
  verifierBusiness: string;
  verifiedAt: string;
  verifierAccount: string;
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
        ],
      },
    ],
  },
];

function flattenTree(nodes: OrgNode[], parentPath = ""): FlatOrgNode[] {
  return nodes.flatMap((node) => {
    const path = parentPath ? `${parentPath} / ${node.name}` : node.name;
    const current = { ...node, path };
    const children = node.children ? flattenTree(node.children, path) : [];
    return [current, ...children];
  });
}

const flatOrgNodes = flattenTree(orgTree);
const ACCOUNT_LINKED_ORG_IDS = ["g-2", "pg-4", "p-41", "ps-412", "p-42", "ps-422"] as const;
const CURRENT_CONTEXT_ORG_ID = "ps-412";

const verifiableCouponsSeed: WriteOffRecordRow[] = [
  {
    id: "WO-V-001",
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
    availableVerifierBusiness: "优惠核销",
    verifierOrgIds: ["p-41", "ps-412"],
    userTemplateAvailableCount: 12,
    relatedCouponCodes: [
      "123",
      "KQ10080202604093001",
      "KQ10080202604093002",
      "KQ10080202604093003",
      "KQ10080202604093004",
      "KQ10080202604093005",
      "KQ10080202604093006",
      "KQ10080202604093007",
      "KQ10080202604093008",
      "KQ10080202604093009",
      "KQ10080202604093010",
      "KQ10080202604093011",
    ],
    couponUsageStatus: "未使用",
    verifierType: "-",
    verifierName: "-",
    verifierBusiness: "-",
    verifiedAt: "-",
    verifierAccount: "-",
  },
];

const initialRecordsSeed: WriteOffRecordRow[] = [
  {
    id: "WO001",
    templateId: "QM202604020004",
    codeSource: "内部券",
    creator: "星汇商业集团 / 华东一区",
    thirdParty: "-",
    couponType: "代金券",
    couponName: "春季满100减20券",
    couponCode: "KQ10080202604091001",
    couponStatus: "正常",
    benefit: "满100减20",
    effectiveAt: "2026-04-09 00:00:00",
    expireAt: "2026-04-15 23:59:59",
    availablePeriod: "周一至周日 10:00-22:00",
    userNickname: "用户0362",
    userMobile: "18628530362",
    uid: "133917474",
    availableVerifierBusiness: "优惠核销",
    verifierOrgIds: ["p-41", "ps-412"],
    couponUsageStatus: "已使用",
    verifierType: "项目子节点",
    verifierName: "静安项目L1服务台",
    verifierBusiness: "优惠核销",
    verifiedAt: "2026-04-09 10:52:20",
    verifierAccount: "mxyc1",
  },
  {
    id: "WO002",
    templateId: "QM202604020005",
    codeSource: "内部券",
    creator: "星汇商业集团 / 华东一区",
    thirdParty: "-",
    couponType: "折扣券",
    couponName: "周末餐饮88折券",
    couponCode: "KQ10080202604091002",
    couponStatus: "正常",
    benefit: "88折",
    effectiveAt: "2026-04-09 00:00:00",
    expireAt: "2026-04-30 23:59:59",
    availablePeriod: "周五至周日 10:00-22:00",
    userNickname: "河西会员A12",
    userMobile: "13912345678",
    uid: "268022481",
    availableVerifierBusiness: "餐饮折扣核销",
    verifierOrgIds: ["p-42", "ps-422"],
    couponUsageStatus: "已使用",
    verifierType: "项目子节点",
    verifierName: "河西项目会员中心",
    verifierBusiness: "餐饮折扣核销",
    verifiedAt: "2026-04-09 10:47:21",
    verifierAccount: "cashier_nj_01",
  },
  {
    id: "WO003",
    templateId: "QM202604020006",
    codeSource: "三方券",
    creator: "万象零售集团 / 华中",
    thirdParty: "停车云",
    couponType: "停车券",
    couponName: "停车2小时券",
    couponCode: "KQ10080202604091003",
    couponStatus: "正常",
    benefit: "停车2小时",
    effectiveAt: "2026-04-09 00:00:00",
    expireAt: "2026-04-09 23:59:59",
    availablePeriod: "任意时段可用",
    userNickname: "停车用户88",
    userMobile: "13788886666",
    uid: "166223893",
    availableVerifierBusiness: "停车减免核销",
    verifierOrgIds: ["p-61", "ps-612"],
    couponUsageStatus: "已使用",
    verifierType: "项目",
    verifierName: "武汉天地项目",
    verifierBusiness: "停车减免核销",
    verifiedAt: "2026-04-09 11:18:09",
    verifierAccount: "parking_wh_01",
  },
  {
    id: "WO004",
    templateId: "QM202604020007",
    codeSource: "三方券",
    creator: "万象零售集团 / 华中",
    thirdParty: "星选平台",
    couponType: "兑换券",
    couponName: "咖啡兑换券",
    couponCode: "KQ10080202604091004",
    couponStatus: "正常",
    benefit: "中杯美式1杯",
    effectiveAt: "2026-04-09 00:00:00",
    expireAt: "2026-05-09 23:59:59",
    availablePeriod: "任意时段可用",
    userNickname: "咖啡用户19",
    userMobile: "13900012222",
    uid: "188777001",
    availableVerifierBusiness: "兑换券核销",
    verifierOrgIds: ["p-61", "ps-611"],
    couponUsageStatus: "已使用",
    verifierType: "项目子节点",
    verifierName: "武汉天地A区服务台",
    verifierBusiness: "兑换券核销",
    verifiedAt: "2026-04-09 13:08:44",
    verifierAccount: "service_wh_02",
  },
  {
    id: "WO005",
    templateId: "QM202604020010",
    codeSource: "内部券",
    creator: "CRM演示集团-测试 / 集团直营项目F",
    thirdParty: "-",
    couponType: "入场券",
    couponName: "春季展会入场券",
    couponCode: "KQ10080202604091005",
    couponStatus: "正常",
    benefit: "单次入场",
    effectiveAt: "2026-04-09 00:00:00",
    expireAt: "2026-04-20 23:59:59",
    availablePeriod: "周末 09:00-20:00",
    userNickname: "活动用户51",
    userMobile: "13900013333",
    uid: "188777002",
    availableVerifierBusiness: "活动验票核销",
    verifierOrgIds: ["p-33", "ps-331"],
    couponUsageStatus: "已使用",
    verifierType: "项目",
    verifierName: "集团直营项目F",
    verifierBusiness: "活动验票核销",
    verifiedAt: "2026-04-09 15:02:16",
    verifierAccount: "event_f_01",
  },
];

const verifierBusinessOptions = ["优惠核销", "餐饮折扣核销", "停车减免核销", "兑换券核销", "活动验票核销"];
const verifierBusinessFilterOptions = ["全部", ...verifierBusinessOptions];

const selectOptions = {
  couponType: ["全部", "代金券", "折扣券", "兑换券", "停车券", "优惠券", "入场券"],
  couponStatus: ["全部", "正常", "冻结"],
  couponUsageStatus: ["全部", "未使用", "已使用", "已过期", "已作废"],
  codeSource: ["全部", "内部券", "三方券"],
  orgType: ["全部", "集团", "项目组", "项目", "项目子节点"],
} as const;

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

function Input({ placeholder, value, onChange }: { placeholder: string; value?: string; onChange?: (value: string) => void }) {
  return (
    <input
      value={value}
      onChange={onChange ? (event) => onChange(event.target.value) : undefined}
      placeholder={placeholder}
      className="h-10 w-full rounded-xl border border-slate-200 bg-white px-3 text-sm outline-none transition focus:border-sky-400 focus:ring-2 focus:ring-sky-100"
    />
  );
}

function ComboInput({ placeholder, options, value, onChange }: { placeholder: string; options: string[]; value?: string; onChange?: (value: string) => void }) {
  const listId = React.useId();

  return (
    <>
      <input
        list={listId}
        value={value}
        onChange={onChange ? (event) => onChange(event.target.value) : undefined}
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

function Select({ options, value, onChange }: { options: readonly string[] | string[]; value?: string; onChange?: (value: string) => void }) {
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

function Tag({ children, tone = "default" }: { children: React.ReactNode; tone?: string }) {
  const tones: Record<string, string> = {
    default: "bg-slate-100 text-slate-700",
    blue: "bg-sky-50 text-sky-700",
    green: "bg-emerald-50 text-emerald-700",
    orange: "bg-amber-50 text-amber-700",
    purple: "bg-violet-50 text-violet-700",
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
  return "default";
}

function formatCouponValidityRange(row: WriteOffRecordRow) {
  if (!row.effectiveAt || !row.expireAt || row.effectiveAt === "-" || row.expireAt === "-") return "-";
  return `${row.effectiveAt} 至 ${row.expireAt}`;
}

function hasMatch(node: OrgNode, keyword: string): boolean {
  if (!keyword) return true;
  if (node.name.toLowerCase().includes(keyword.toLowerCase())) return true;
  return node.children?.some((child) => hasMatch(child, keyword)) || false;
}

function hasAllowedNode(node: OrgNode, allowedIds: Set<string>): boolean {
  if (allowedIds.has(node.id)) return true;
  return node.children?.some((child) => hasAllowedNode(child, allowedIds)) || false;
}

function pruneOrgTreeByAllowed(nodes: OrgNode[], allowedIds: Set<string>): OrgNode[] {
  return nodes.flatMap((node) => {
    if (!hasAllowedNode(node, allowedIds)) return [];
    const nextChildren = node.children ? pruneOrgTreeByAllowed(node.children, allowedIds) : undefined;
    return [{ ...node, children: nextChildren }];
  });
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
  value,
  onChange,
  placeholder,
  allowedIds,
}: {
  value: string;
  onChange: (value: string) => void;
  placeholder: string;
  allowedIds?: string[];
}) {
  const ref = useRef<HTMLDivElement>(null);
  const [open, setOpen] = useState(false);
  const [keyword, setKeyword] = useState("");
  useOutsideClick(ref as React.RefObject<HTMLDivElement>, () => setOpen(false));

  const selectedIds = value ? [value] : [];
  const selectedItems = flatOrgNodes.filter((item) => selectedIds.includes(item.id));
  const allowedSet = allowedIds ? new Set(allowedIds) : undefined;
  const treeData = allowedSet ? pruneOrgTreeByAllowed(orgTree, allowedSet) : orgTree;

  function handleSelect(node: OrgNode) {
    onChange(node.id);
    setOpen(false);
  }

  function clear(event: React.MouseEvent) {
    event.stopPropagation();
    onChange("");
  }

  return (
    <div className="relative" ref={ref}>
      <button
        type="button"
        onClick={() => setOpen((prev) => !prev)}
        className={`flex h-10 w-full items-center justify-between rounded-xl border border-slate-200 bg-white px-3 text-left text-sm transition hover:border-slate-300 ${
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
        <div className="ml-2 flex items-center gap-1">
          {selectedItems.length > 0 ? (
            <span onClick={clear} className="inline-flex h-5 w-5 items-center justify-center rounded-md text-slate-400 hover:bg-slate-100 hover:text-slate-600">
              <X className="h-3.5 w-3.5" />
            </span>
          ) : null}
          <ChevronDown className="h-4 w-4 shrink-0 text-slate-400" />
        </div>
      </button>

      {open ? (
        <div className="absolute left-0 top-[46px] z-30 w-[360px] rounded-2xl border border-slate-200 bg-white shadow-xl">
          <div className="border-b border-slate-100 p-3">
            <div className="mb-2 text-sm font-medium text-slate-800">组织架构</div>
            <input
              value={keyword}
              onChange={(event) => setKeyword(event.target.value)}
              placeholder="请输入组织名称"
              className="h-9 w-full rounded-lg border border-slate-200 px-3 text-sm outline-none focus:border-sky-400 focus:ring-2 focus:ring-sky-100"
            />
          </div>
          <div className="max-h-[340px] overflow-y-auto p-2">
            {treeData.map((node) => (
              <TreeNode key={node.id} node={node} selectedIds={selectedIds} single onSelect={handleSelect} keyword={keyword} />
            ))}
          </div>
          <div className="flex items-center justify-between border-t border-slate-100 px-3 py-2">
            <div className="text-xs text-slate-500">{selectedItems[0]?.name || "未选择组织节点"}</div>
            <div className="flex items-center gap-2">
              <button type="button" onClick={() => onChange("")} className="rounded-lg px-3 py-1.5 text-xs text-slate-600 hover:bg-slate-50">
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

function ContentModal({ state, onClose }: { state: ContentModalState; onClose: () => void }) {
  if (!state) return null;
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
          <div className="min-h-[120px] whitespace-pre-wrap text-sm leading-7 text-slate-700">{state.content || "-"}</div>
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

function DetailRow({ label, value }: { label: string; value: React.ReactNode }) {
  return (
    <div className="grid gap-3 md:grid-cols-[170px,1fr]">
      <div className="text-sm font-medium text-slate-500">{label}</div>
      <div className="text-sm leading-7 text-slate-800">{value}</div>
    </div>
  );
}

export default function CouponWriteOffPage() {
  const [expand, setExpand] = useState(false);
  const [creatorOrgId, setCreatorOrgId] = useState("");
  const [verifierOrgId, setVerifierOrgId] = useState("");
  const [contentModal, setContentModal] = useState<ContentModalState>(null);
  const [records, setRecords] = useState<WriteOffRecordRow[]>(initialRecordsSeed);
  const [verifierAccountKeyword, setVerifierAccountKeyword] = useState("");
  const [verifierBusinessFilter, setVerifierBusinessFilter] = useState("全部");
  const [couponCodeInput, setCouponCodeInput] = useState("");
  const [searched, setSearched] = useState(false);
  const [matchedCoupon, setMatchedCoupon] = useState<WriteOffRecordRow | null>(null);
  const [writeOffQuantity, setWriteOffQuantity] = useState("1");
  const [verifyNotice, setVerifyNotice] = useState("");

  const verifiableCoupons = useMemo(() => verifiableCouponsSeed, []);
  const linkedOrgNodes = useMemo(
    () => flatOrgNodes.filter((node) => ACCOUNT_LINKED_ORG_IDS.includes(node.id as (typeof ACCOUNT_LINKED_ORG_IDS)[number])),
    [],
  );
  const selectedVerifierOrg = linkedOrgNodes.find((node) => node.id === verifierOrgId);
  const remainingAvailableCount = matchedCoupon?.userTemplateAvailableCount || 0;
  const maxWriteOffCount = Math.min(200, remainingAvailableCount);
  const writeOffQuantityNumber = Number(writeOffQuantity);
  const invalidWriteOffQuantity =
    !matchedCoupon ||
    !writeOffQuantity ||
    !Number.isInteger(writeOffQuantityNumber) ||
    writeOffQuantityNumber <= 0 ||
    writeOffQuantityNumber > maxWriteOffCount;
  const filteredRecords = useMemo(() => {
    const keyword = verifierAccountKeyword.trim().toLowerCase();
    return records.filter((row) => {
      const matchVerifierAccount = !keyword || row.verifierAccount.toLowerCase().includes(keyword);
      const matchVerifierBusiness = verifierBusinessFilter === "全部" || row.verifierBusiness === verifierBusinessFilter;
      return matchVerifierAccount && matchVerifierBusiness;
    });
  }, [records, verifierAccountKeyword, verifierBusinessFilter]);

  const handleVerify = () => {
    const keyword = couponCodeInput.replace(/\s+/g, "").trim();
    const nextRow = verifiableCoupons.find((row) => row.couponCode === keyword) || null;
    const defaultVerifierOrg = flatOrgNodes.find((node) => node.id === CURRENT_CONTEXT_ORG_ID);
    setSearched(true);
    setMatchedCoupon(nextRow);
    setVerifierOrgId(defaultVerifierOrg?.id || "");
    setWriteOffQuantity("1");
    setVerifyNotice("");
  };

  const handleWriteOff = () => {
    if (!matchedCoupon || matchedCoupon.couponUsageStatus !== "未使用" || invalidWriteOffQuantity || !selectedVerifierOrg) return;

    const verifiedAt = "2026-04-09 16:20:00";
    const codesToWriteOff = (matchedCoupon.relatedCouponCodes || [matchedCoupon.couponCode]).slice(0, writeOffQuantityNumber);
    const createdRows: WriteOffRecordRow[] = codesToWriteOff.map((couponCode, index) => ({
      ...matchedCoupon,
      id: `WO${String(records.length + index + 1).padStart(3, "0")}`,
      couponCode,
      couponUsageStatus: "已使用",
      verifierType: selectedVerifierOrg.type,
      verifierName: selectedVerifierOrg.name,
      verifierBusiness: "后台核销",
      verifiedAt,
      verifierAccount: "cashier_demo_01",
    }));
    const remainingCodes = (matchedCoupon.relatedCouponCodes || []).slice(writeOffQuantityNumber);
    const nextMatchedCoupon: WriteOffRecordRow = {
      ...matchedCoupon,
      couponUsageStatus: "已使用",
      verifierType: selectedVerifierOrg.type,
      verifierName: selectedVerifierOrg.name,
      verifierBusiness: "后台核销",
      verifiedAt,
      verifierAccount: "cashier_demo_01",
      userTemplateAvailableCount: Math.max(0, remainingAvailableCount - writeOffQuantityNumber),
      relatedCouponCodes: remainingCodes,
    };

    setMatchedCoupon(nextMatchedCoupon);
    setRecords((prev) => [...createdRows, ...prev]);
    setVerifyNotice(`已完成 ${writeOffQuantityNumber} 张券的核销。`);
  };

  return (
    <div className="min-h-screen bg-slate-50 text-slate-900">
      <div className="mx-auto  p-6">
        <div className="mb-5 rounded-[24px] border border-slate-200 bg-white p-6 shadow-sm">
          <div className="mb-6 text-2xl font-semibold tracking-tight text-slate-900">券核销</div>

          <div className="rounded-2xl border border-slate-200 bg-slate-50/70 p-5">
            <div className="grid gap-x-4 gap-y-3 md:grid-cols-[170px,minmax(0,420px),120px] md:items-start">
              <div className="text-sm font-medium text-slate-700">
                <span className="mr-1 text-rose-500">*</span>券码
              </div>
              <input
                value={couponCodeInput}
                onChange={(event) => setCouponCodeInput(event.target.value)}
                placeholder="请输入券码"
                className="h-11 w-full rounded-xl border border-slate-200 bg-white px-4 text-sm outline-none transition focus:border-sky-400 focus:ring-2 focus:ring-sky-100"
              />
              <button
                type="button"
                onClick={handleVerify}
                className="inline-flex h-11 items-center justify-center gap-2 rounded-xl bg-sky-500 px-5 text-sm font-medium text-white shadow-sm hover:bg-sky-600"
              >
                <Search className="h-4 w-4" />
                校验
              </button>
              <div />
              <div className="text-xs text-slate-500">示例可用券码：123</div>
              <div />
            </div>
          </div>

          {searched && !matchedCoupon ? (
            <div className="mt-6 rounded-2xl border border-amber-200 bg-amber-50 px-5 py-4 text-sm text-amber-700">
              未找到可核销券码，请确认后重试。
            </div>
          ) : null}

          {matchedCoupon ? (
            <div className="mt-6 grid gap-6 xl:grid-cols-[1.1fr,0.9fr]">
              <div className="space-y-6">
                <div className="rounded-[24px] border border-slate-200 bg-white p-6">
                  <div className="mb-4 text-base font-semibold text-slate-800">券信息</div>
                  <div className="space-y-4">
                    <DetailRow label="券模板编号" value={matchedCoupon.templateId} />
                    <DetailRow label="券码来源" value={matchedCoupon.codeSource} />
                    <DetailRow label="券模板创建方" value={matchedCoupon.creator} />
                    <DetailRow label="三方名" value={matchedCoupon.thirdParty} />
                    <DetailRow label="券类型" value={matchedCoupon.couponType} />
                    <DetailRow label="券名称" value={matchedCoupon.couponName} />
                    <DetailRow label="券码" value={matchedCoupon.couponCode} />
                    <DetailRow label="券状态" value={<Tag tone={statusTone(matchedCoupon.couponStatus)}>{matchedCoupon.couponStatus}</Tag>} />
                    <DetailRow
                      label="券说明信息"
                      value={
                        <button
                          type="button"
                          onClick={() =>
                            setContentModal({
                              title: "券说明信息详情",
                              content: matchedCoupon.benefit,
                              couponName: matchedCoupon.couponName,
                            })
                          }
                          className="text-sky-600 hover:text-sky-700"
                        >
                          查看
                        </button>
                      }
                    />
                    <DetailRow label="券码有效期" value={formatCouponValidityRange(matchedCoupon)} />
                    <DetailRow label="可用时段" value={matchedCoupon.availablePeriod} />
                  </div>
                </div>

                <div className="rounded-[24px] border border-slate-200 bg-white p-6">
                  <div className="mb-4 text-base font-semibold text-slate-800">用户信息</div>
                  <div className="space-y-4">
                    <DetailRow label="用户昵称" value={matchedCoupon.userNickname} />
                    <DetailRow label="用户手机号" value={matchedCoupon.userMobile} />
                    <DetailRow label="UID" value={matchedCoupon.uid} />
                  </div>
                </div>
              </div>

              <div className="space-y-6">
                <div className="rounded-[24px] border border-slate-200 bg-white p-6">
                  <div className="mb-4 text-base font-semibold text-slate-800">核销信息</div>
                  <div className="space-y-4">
                    <DetailRow label="券使用状态" value={<Tag tone={usageTone(matchedCoupon.couponUsageStatus)}>{matchedCoupon.couponUsageStatus}</Tag>} />
                    <DetailRow label="同模板用户剩余可用张数" value={`${remainingAvailableCount} 张`} />
                    <div className="grid gap-3 md:grid-cols-[170px,1fr] md:items-center">
                      <div className="text-sm font-medium text-slate-500">核销数量</div>
                      <div>
                        <input
                          value={writeOffQuantity}
                          onChange={(event) => setWriteOffQuantity(event.target.value.replace(/[^0-9]/g, ""))}
                          placeholder="请输入核销数量"
                          className="h-10 w-full rounded-xl border border-slate-200 bg-white px-3 text-sm outline-none transition focus:border-sky-400 focus:ring-2 focus:ring-sky-100"
                        />
                        <div className="mt-2 text-xs text-slate-500">最多一次批量核销 200 张，且不可超过当前剩余可用张数。</div>
                        {invalidWriteOffQuantity ? <div className="mt-1 text-xs text-rose-500">核销数量需为大于 0 的整数，且不超过 {maxWriteOffCount} 张。</div> : null}
                      </div>
                    </div>
                    <div className="grid gap-3 md:grid-cols-[170px,1fr] md:items-center">
                      <div className="text-sm font-medium text-slate-500">券核销主体</div>
                      <OrgSelect
                        value={verifierOrgId}
                        onChange={setVerifierOrgId}
                        placeholder="请选择核销主体"
                        allowedIds={linkedOrgNodes.map((node) => node.id)}
                      />
                    </div>
                    <DetailRow label="券核销方类型" value={selectedVerifierOrg?.type || "-"} />
                    <DetailRow label="核销业务" value="后台核销" />
                    <DetailRow label="核销时间" value={matchedCoupon.verifiedAt === "-" ? "待核销" : matchedCoupon.verifiedAt} />
                    <DetailRow label="核销人账号" value={matchedCoupon.verifierAccount === "-" ? "cashier_demo_01" : matchedCoupon.verifierAccount} />
                  </div>

                  <div className="mt-6 flex flex-wrap items-center gap-4">
                    <button
                      type="button"
                      onClick={handleWriteOff}
                      disabled={matchedCoupon.couponUsageStatus !== "未使用" || invalidWriteOffQuantity || !verifierOrgId}
                      className={`inline-flex h-11 items-center justify-center rounded-xl px-6 text-sm font-medium text-white shadow-sm ${
                        matchedCoupon.couponUsageStatus === "未使用" && !invalidWriteOffQuantity && !!verifierOrgId
                          ? "bg-sky-500 hover:bg-sky-600"
                          : "cursor-not-allowed bg-sky-200"
                      }`}
                    >
                      核销
                    </button>
                    {verifyNotice ? <span className="text-sm text-emerald-600">{verifyNotice}</span> : null}
                  </div>
                </div>
              </div>
            </div>
          ) : null}
        </div>

        <div className="rounded-[24px] border border-slate-200 bg-white p-5 shadow-sm">
          <div className="mb-5 flex items-center justify-between gap-4">
            <div className="text-sm font-semibold text-slate-700">核销记录</div>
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
              onClick={() => setExpand((prev) => !prev)}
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
              <Field label="用户昵称">
                <Input placeholder="请输入用户昵称" />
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
              <Field label="券模板创建方">
                <OrgSelect value={creatorOrgId} onChange={setCreatorOrgId} placeholder="请选择创建方" />
              </Field>
              <Field label="券核销方">
                <OrgSelect value={verifierOrgId} onChange={setVerifierOrgId} placeholder="请选择核销方" />
              </Field>
              <Field label="核销业务">
                <Select value={verifierBusinessFilter} onChange={setVerifierBusinessFilter} options={verifierBusinessFilterOptions} />
              </Field>
              <Field label="核销时间" wide>
                <div className="flex items-center gap-2">
                  <Input placeholder="开始时间" />
                  <span className="text-slate-400">至</span>
                  <Input placeholder="结束时间" />
                </div>
              </Field>
              <Field label="核销人账号">
                <Input value={verifierAccountKeyword} onChange={setVerifierAccountKeyword} placeholder="请输入核销人账号" />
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
                  <Field label="券模板创建方">
                    <OrgSelect value={creatorOrgId} onChange={setCreatorOrgId} placeholder="请选择创建方" />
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
                  <Field label="用户昵称">
                    <Input placeholder="请输入用户昵称" />
                  </Field>
                  <Field label="手机号">
                    <Input placeholder="请输入手机号" />
                  </Field>
                  <Field label="UID">
                    <Input placeholder="请输入UID" />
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
                    <OrgSelect value={verifierOrgId} onChange={setVerifierOrgId} placeholder="请选择核销方" />
                  </Field>
                  <Field label="核销业务">
                    <Select value={verifierBusinessFilter} onChange={setVerifierBusinessFilter} options={verifierBusinessFilterOptions} />
                  </Field>
                  <Field label="核销时间" wide>
                    <div className="flex items-center gap-2">
                      <Input placeholder="开始时间" />
                      <span className="text-slate-400">至</span>
                      <Input placeholder="结束时间" />
                    </div>
                  </Field>
                  <Field label="核销人账号">
                    <Input value={verifierAccountKeyword} onChange={setVerifierAccountKeyword} placeholder="请输入核销人账号" />
                  </Field>
                </div>
              </FilterSection>
            </div>
          )}

          <div className="mt-6 flex items-center gap-3 border-t border-slate-100 pt-5">
            <button className="inline-flex h-10 items-center gap-2 rounded-2xl bg-sky-500 px-5 text-sm font-medium text-white shadow-sm hover:bg-sky-600">
              <Search className="h-4 w-4" /> 查询
            </button>
          </div>
        </div>

        <div className="mt-5 rounded-[24px] border border-slate-200 bg-white shadow-sm">
          <div className="border-b border-slate-100 px-5 py-4">
            <div className="flex items-center gap-2 text-sm text-slate-500">
              <span>共</span>
              <span className="font-semibold text-slate-900">{filteredRecords.length}</span>
              <span>条核销记录</span>
            </div>
          </div>

          <div className="overflow-x-auto">
            <table className="min-w-[2520px] border-collapse text-sm">
              <thead>
                <tr>
                  <GroupHeader color="bg-sky-500" title="券基础信息" cols={9} />
                  <GroupHeader color="bg-emerald-500" title="归属用户信息" cols={3} />
                  <GroupHeader color="bg-slate-500" title="核销信息" cols={6} />
                </tr>
                <tr className="bg-slate-50 text-slate-600">
                  {[
                    "券模板编号",
                    "券码来源",
                    "券模板创建方",
                    "三方名",
                    "券类型",
                    "券名称",
                    "券码",
                    "券状态",
                    "券码有效期",
                    "用户昵称",
                    "手机号",
                    "UID",
                    "券使用状态",
                    "券核销方类型",
                    "券核销主体",
                    "核销业务",
                    "核销时间",
                    "核销人账号",
                  ].map((title) => (
                    <th key={title} className="whitespace-nowrap border-b border-r border-slate-200 px-3 py-3 text-left font-medium">
                      {title}
                    </th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {filteredRecords.map((row) => (
                  <tr key={row.id} className="odd:bg-white even:bg-slate-50/40 hover:bg-sky-50/40">
                    <td className="border-b border-r border-slate-200 px-3 py-3 text-sky-700">{row.templateId}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.codeSource}</td>
                    <td className="whitespace-nowrap border-b border-r border-slate-200 px-3 py-3">{row.creator}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.thirdParty}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.couponType}</td>
                    <td className="whitespace-nowrap border-b border-r border-slate-200 px-3 py-3">{row.couponName}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3 font-medium text-sky-700">{row.couponCode}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">
                      <Tag tone={statusTone(row.couponStatus)}>{row.couponStatus}</Tag>
                    </td>
                    <td className="whitespace-nowrap border-b border-r border-slate-200 px-3 py-3">{formatCouponValidityRange(row)}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.userNickname}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.userMobile}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3 text-sky-700">{row.uid}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">
                      <Tag tone={usageTone(row.couponUsageStatus)}>{row.couponUsageStatus}</Tag>
                    </td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.verifierType}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.verifierName}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.verifierBusiness}</td>
                    <td className="whitespace-nowrap border-b border-r border-slate-200 px-3 py-3">{row.verifiedAt}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.verifierAccount}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          <div className="flex flex-wrap items-center justify-end gap-4 px-5 py-4">
            <div className="flex flex-wrap items-center gap-3 text-sm text-slate-600">
              <button className="rounded-xl border border-slate-200 px-3 py-2 hover:bg-slate-50">上一页</button>
              <div className="flex items-center gap-2">
                {[1, 2, 3].map((page) => (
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

        {contentModal ? <ContentModal state={contentModal} onClose={() => setContentModal(null)} /> : null}
      </div>
    </div>
  );
}

console.assert(verifiableCouponsSeed.some((row) => row.couponCode === "123"), "券核销页面应预置可校验的示例券码 123");
console.assert(initialRecordsSeed.length >= 5, "券核销记录示例数据至少应包含 5 条");
