import React, { useEffect, useMemo, useRef, useState } from "react";
import { EditorContent, useEditor } from "@tiptap/react";
import StarterKit from "@tiptap/starter-kit";
import TextAlign from "@tiptap/extension-text-align";
import { Building2, Check, ChevronDown, FolderTree, X } from "lucide-react";

type CouponType = "代金券" | "折扣券" | "兑换券" | "停车券" | "优惠券" | "入场券";
type CreateStep = 1 | 2;

type OrgNode = {
  id: string;
  name: string;
  type: "集团" | "项目组" | "项目" | "项目子节点";
  children?: OrgNode[];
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

const WEEKDAY_OPTIONS = ["周一", "周二", "周三", "周四", "周五", "周六", "周日"];
const RELATIVE_DAY_OPTIONS = ["当天", "第2天", "第3天", "第7天", "第15天", "第30天"];
const CYCLE_UNIT_OPTIONS = ["当天", "当周", "当月", "当年"];
const SYSTEM_PAGE_OPTIONS = ["适用商户页", "适用业务页", "附近可用门店"];
const ISSUE_BIZ_OPTIONS = ["后台", "猫管家", "口令核销", "电子印章", "电影院", "电商（支持补差）", "买单（支持补差）", "积分换礼"];
const VERIFY_BIZ_OPTIONS = ["服务台", "商户 POS", "停车场", "影院", "电子印章"];

function flattenOrgs(nodes: OrgNode[], parent = ""): Array<OrgNode & { path: string }> {
  return nodes.flatMap((node) => {
    const path = parent ? `${parent} / ${node.name}` : node.name;
    return [{ ...node, path }, ...flattenOrgs(node.children || [], path)];
  });
}

function hasOrgMatch(node: OrgNode, keyword: string): boolean {
  if (!keyword) return true;
  if (node.name.includes(keyword)) return true;
  return (node.children || []).some((child) => hasOrgMatch(child, keyword));
}

function pruneOrgTreeBySelectable(nodes: OrgNode[], selectable: Set<string>): OrgNode[] {
  return nodes.flatMap((node) => {
    const nextChildren = pruneOrgTreeBySelectable(node.children || [], selectable);
    const keepSelf = selectable.has(node.name) || nextChildren.length > 0;
    if (!keepSelf) return [];
    return [{ ...node, children: nextChildren.length > 0 ? nextChildren : undefined }];
  });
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
  disabled = false,
}: {
  value: string;
  onChange: (v: string) => void;
  placeholder: string;
  disabled?: boolean;
}) {
  return (
    <input
      value={value}
      disabled={disabled}
      onChange={(e) => onChange(e.target.value)}
      placeholder={placeholder}
      className={`h-10 w-full rounded-xl border px-3 text-sm outline-none ${
        disabled
          ? "cursor-not-allowed border-slate-200 bg-slate-50 text-slate-400"
          : "border-slate-200 bg-white focus:border-sky-400 focus:ring-2 focus:ring-sky-100"
      }`}
    />
  );
}

function DateInput({ value, onChange }: { value: string; onChange: (v: string) => void }) {
  return (
    <input
      type="date"
      value={value}
      onChange={(e) => onChange(e.target.value)}
      className="h-10 w-full rounded-xl border border-slate-200 bg-white px-3 text-sm outline-none focus:border-sky-400 focus:ring-2 focus:ring-sky-100"
    />
  );
}

function TimeInput({ value, onChange }: { value: string; onChange: (v: string) => void }) {
  return (
    <input
      type="time"
      step={1}
      value={value}
      onChange={(e) => onChange(e.target.value)}
      className="h-10 w-full rounded-xl border border-slate-200 bg-white px-3 text-sm outline-none focus:border-sky-400 focus:ring-2 focus:ring-sky-100"
    />
  );
}

function SelectInput({ value, onChange, options }: { value: string; onChange: (v: string) => void; options: readonly string[] | string[] }) {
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
  tree,
  value,
  onChange,
  placeholder,
  multiple = false,
  panelWidth = "w-[360px]",
  clearable = true,
  allowedNames,
  disabled = false,
}: {
  tree: OrgNode[];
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
  const flatList = useMemo(() => flattenOrgs(tree), [tree]);
  const treeData = useMemo(
    () => (selectableNames ? pruneOrgTreeBySelectable(tree, selectableNames) : tree),
    [tree, selectableNames],
  );
  const selectedItems = flatList.filter((item) => selected.includes(item.name));

  const toggle = (name: string) => {
    if (multiple) onChange(selected.includes(name) ? selected.filter((item) => item !== name) : [...selected, name]);
    else {
      onChange(name);
      setOpen(false);
    }
  };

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
            {treeData.map((node) => (
              <OrgTreeNode key={node.id} node={node} keyword={keyword} selected={selected} onToggle={toggle} selectableNames={selectableNames} />
            ))}
          </div>
          <div className="flex items-center justify-between border-t border-slate-100 px-3 py-2 text-xs text-slate-500">
            <span>{selected.length === 0 ? "未选择组织节点" : `已选 ${selected.length} 项`}</span>
            <div className="flex items-center gap-2">
              <button type="button" onClick={() => onChange(multiple ? [] : "")} className="rounded-lg px-3 py-1.5 hover:bg-slate-50">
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

function RichTextEditor({ value, onChange, placeholder }: { value: string; onChange: (v: string) => void; placeholder: string }) {
  const editor = useEditor({
    immediatelyRender: false,
    extensions: [
      StarterKit.configure({
        heading: { levels: [1, 2, 3] },
        link: {
          openOnClick: false,
          HTMLAttributes: {
            class: "text-sky-600 underline underline-offset-2",
          },
        },
      }),
      TextAlign.configure({
        types: ["heading", "paragraph"],
      }),
    ],
    content: value || "",
    editorProps: {
      attributes: {
        class:
          "min-h-[320px] px-4 py-3 text-sm leading-7 outline-none [&_p]:my-2 [&_h1]:my-3 [&_h1]:text-2xl [&_h1]:font-semibold [&_h2]:my-3 [&_h2]:text-xl [&_h2]:font-semibold [&_blockquote]:my-3 [&_blockquote]:border-l-4 [&_blockquote]:border-sky-200 [&_blockquote]:bg-sky-50/50 [&_blockquote]:pl-4 [&_ul]:my-3 [&_ul]:list-disc [&_ul]:pl-6 [&_ol]:my-3 [&_ol]:list-decimal [&_ol]:pl-6 [&_li]:my-1 [&_a]:text-sky-600 [&_a]:underline [&_.is-editor-empty:first-child::before]:pointer-events-none [&_.is-editor-empty:first-child::before]:float-left [&_.is-editor-empty:first-child::before]:h-0 [&_.is-editor-empty:first-child::before]:text-slate-400 [&_.is-editor-empty:first-child::before]:content-[attr(data-placeholder)]",
        "data-placeholder": placeholder,
      },
    },
    onUpdate: ({ editor: nextEditor }) => {
      onChange(nextEditor.isEmpty ? "" : nextEditor.getHTML());
    },
  });

  useEffect(() => {
    if (!editor) return;
    const normalizedCurrent = editor.isEmpty ? "" : editor.getHTML();
    const normalizedNext = value || "";
    if (normalizedCurrent !== normalizedNext) {
      editor.commands.setContent(normalizedNext || "<p></p>", { emitUpdate: false });
    }
  }, [editor, value]);

  const setLink = () => {
    if (!editor || typeof window === "undefined") return;
    const previousUrl = editor.getAttributes("link").href || "";
    const url = window.prompt("请输入链接地址（仅支持 http/https）", previousUrl);
    if (url === null) return;
    if (!url.trim()) {
      editor.chain().focus().unsetLink().run();
      return;
    }
    editor.chain().focus().extendMarkRange("link").setLink({ href: url.trim(), target: "_blank", rel: "noopener noreferrer" }).run();
  };

  const buttonClass = (active = false) =>
    `inline-flex h-8 items-center justify-center rounded-lg border px-2.5 text-xs transition ${
      active ? "border-sky-300 bg-sky-50 text-sky-700" : "border-slate-200 bg-white text-slate-700 hover:bg-slate-50"
    }`;

  if (!editor) {
    return (
      <div className="overflow-hidden rounded-xl border border-slate-200 bg-white">
        <div className="border-b border-slate-200 bg-slate-50 px-3 py-2 text-xs text-slate-500">正在初始化编辑器...</div>
        <div className="min-h-[320px] px-4 py-3 text-sm text-slate-400">{placeholder}</div>
      </div>
    );
  }

  return (
    <div className="overflow-hidden rounded-xl border border-slate-200 bg-white">
      <div className="space-y-2 border-b border-slate-200 bg-slate-50 px-3 py-2">
        <div className="flex flex-wrap gap-2">
          <button type="button" onClick={() => editor.chain().focus().setParagraph().run()} className={buttonClass(editor.isActive("paragraph"))}>
            正文
          </button>
          <button type="button" onClick={() => editor.chain().focus().toggleHeading({ level: 1 }).run()} className={buttonClass(editor.isActive("heading", { level: 1 }))}>
            标题1
          </button>
          <button type="button" onClick={() => editor.chain().focus().toggleHeading({ level: 2 }).run()} className={buttonClass(editor.isActive("heading", { level: 2 }))}>
            标题2
          </button>
          <button type="button" onClick={() => editor.chain().focus().toggleBlockquote().run()} className={buttonClass(editor.isActive("blockquote"))}>
            引用
          </button>
        </div>
        <div className="flex flex-wrap gap-2">
          <button type="button" onClick={() => editor.chain().focus().toggleBold().run()} className={buttonClass(editor.isActive("bold"))}>
            加粗
          </button>
          <button type="button" onClick={() => editor.chain().focus().toggleItalic().run()} className={buttonClass(editor.isActive("italic"))}>
            斜体
          </button>
          <button type="button" onClick={() => editor.chain().focus().toggleUnderline().run()} className={buttonClass(editor.isActive("underline"))}>
            下划线
          </button>
          <button type="button" onClick={() => editor.chain().focus().toggleStrike().run()} className={buttonClass(editor.isActive("strike"))}>
            删除线
          </button>
          <button type="button" onClick={() => editor.chain().focus().toggleBulletList().run()} className={buttonClass(editor.isActive("bulletList"))}>
            无序列表
          </button>
          <button type="button" onClick={() => editor.chain().focus().toggleOrderedList().run()} className={buttonClass(editor.isActive("orderedList"))}>
            有序列表
          </button>
          <button type="button" onClick={() => editor.chain().focus().setTextAlign("left").run()} className={buttonClass(editor.isActive({ textAlign: "left" }))}>
            左对齐
          </button>
          <button type="button" onClick={() => editor.chain().focus().setTextAlign("center").run()} className={buttonClass(editor.isActive({ textAlign: "center" }))}>
            居中
          </button>
          <button type="button" onClick={() => editor.chain().focus().setTextAlign("right").run()} className={buttonClass(editor.isActive({ textAlign: "right" }))}>
            右对齐
          </button>
          <button type="button" onClick={setLink} className={buttonClass(editor.isActive("link"))}>
            插入链接
          </button>
          <button type="button" onClick={() => editor.chain().focus().unsetLink().run()} className={buttonClass()}>
            取消链接
          </button>
          <button type="button" onClick={() => editor.chain().focus().clearNodes().unsetAllMarks().run()} className={buttonClass()}>
            清除格式
          </button>
          <button type="button" onClick={() => editor.chain().focus().undo().run()} className={buttonClass()}>
            撤销
          </button>
          <button type="button" onClick={() => editor.chain().focus().redo().run()} className={buttonClass()}>
            重做
          </button>
        </div>
      </div>
      <EditorContent editor={editor} />
    </div>
  );
}

function CreateStepIndicator({ step }: { step: CreateStep }) {
  const done = "bg-sky-500 border-sky-500 text-white";
  const idle = "bg-white border-slate-300 text-slate-500";
  return (
    <div className="mb-8 rounded-2xl border border-slate-200 bg-white p-5">
      <div className="mx-auto flex max-w-[760px] items-center">
        <div className="flex flex-col items-center">
          <div className={`flex h-9 w-9 items-center justify-center rounded-full border text-sm font-semibold ${done}`}>1</div>
          <div className="mt-2 text-sm text-slate-700">基础信息</div>
        </div>
        <div className={`mx-4 h-0.5 flex-1 ${step === 2 ? "bg-sky-500" : "bg-slate-200"}`} />
        <div className="flex flex-col items-center">
          <div className={`flex h-9 w-9 items-center justify-center rounded-full border text-sm font-semibold ${step === 2 ? done : idle}`}>2</div>
          <div className="mt-2 text-sm text-slate-700">使用规则</div>
        </div>
      </div>
    </div>
  );
}

type CreateVoucherPageProps = {
  type: CouponType;
  step: CreateStep;
  form: CreateVoucherForm;
  onStepChange: (v: CreateStep) => void;
  onCreatorChange: (v: string) => void;
  onFormChange: <K extends keyof CreateVoucherForm>(key: K, value: CreateVoucherForm[K]) => void;
  onCancel: () => void;
  onSubmit: () => void;
  onSaveDraft: () => void;
  linkedOrgNames: string[];
  orgTree: OrgNode[];
};

export default function CreateVoucherPage({
  type,
  step,
  form,
  onStepChange,
  onCreatorChange,
  onFormChange,
  onCancel,
  onSubmit,
  onSaveDraft,
  linkedOrgNames,
  orgTree,
}: CreateVoucherPageProps) {
  const [errorMsg, setErrorMsg] = useState("");
  const noOrgAuth = linkedOrgNames.length === 0;
  const canNext = !noOrgAuth && form.name.trim() && form.creator && form.issuer.length > 0 && form.verifier.length > 0;
  const hasValidityConfig =
    form.validityMode === "fixed"
      ? form.fixedStartDate && form.fixedEndDate
      : form.validityMode === "afterReceiveRange"
        ? form.afterReceiveStartDay && form.afterReceiveEndDay
        : form.afterReceiveCycleUnit;
  const canSubmit = (form.thirdPartyCodeEnabled || form.stock) && form.templateStart && form.templateEnd && hasValidityConfig;

  const validateStepOne = () => {
    if (noOrgAuth) return "请先完成账号组织授权";
    if (!form.creator) return "请选择创建主体";
    if (form.issuer.length === 0) return "请至少选择一个发券方";
    if (form.verifier.length === 0) return "请至少选择一个核销方";
    return "";
  };

  const addDailyTimeSlot = () => {
    onFormChange("dailyTimeSlots", [...form.dailyTimeSlots, { id: `slot-${Date.now()}`, start: "", end: "" }]);
  };

  const updateDailyTimeSlot = (id: string, key: "start" | "end", value: string) => {
    onFormChange("dailyTimeSlots", form.dailyTimeSlots.map((slot) => (slot.id === id ? { ...slot, [key]: value } : slot)));
  };

  const removeDailyTimeSlot = (id: string) => {
    onFormChange("dailyTimeSlots", form.dailyTimeSlots.filter((slot) => slot.id !== id));
  };

  const toggleWeekday = (day: string) => {
    onFormChange("availableWeekdays", form.availableWeekdays.includes(day) ? form.availableWeekdays.filter((item) => item !== day) : [...form.availableWeekdays, day]);
  };

  const toggleIssueBiz = (item: string) => {
    onFormChange("issueBiz", form.issueBiz.includes(item) ? form.issueBiz.filter((biz) => biz !== item) : [...form.issueBiz, item]);
  };

  const toggleVerifyBiz = (item: string) => {
    onFormChange("verifyBiz", form.verifyBiz.includes(item) ? form.verifyBiz.filter((biz) => biz !== item) : [...form.verifyBiz, item]);
  };

  return (
    <div className="min-h-screen bg-slate-50 text-slate-900">
      <div className="mx-auto max-w-[1400px] p-6">
        <div className="mb-4 flex items-center justify-between">
          <div>
            <h1 className="text-2xl font-semibold tracking-tight">新增{type}</h1>
            <div className="mt-1 text-sm text-slate-500">先完成基础信息，再配置使用规则。</div>
          </div>
          <button type="button" onClick={onCancel} className="inline-flex h-10 items-center rounded-2xl border border-slate-200 bg-white px-4 text-sm font-medium text-slate-700 hover:bg-slate-50">
            返回列表
          </button>
        </div>

        <CreateStepIndicator step={step} />
        {noOrgAuth ? <div className="mb-5 rounded-xl border border-rose-200 bg-rose-50 px-4 py-3 text-sm text-rose-600">请先完成账号组织授权</div> : null}

        {step === 1 ? (
          <div className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
            <div className="mb-5 text-lg font-semibold text-slate-800">基础信息</div>
            <div className="grid grid-cols-2 gap-5">
              <Field label="券模板编号">
                <div className="h-10 rounded-xl border border-slate-200 bg-slate-50 px-3 text-sm leading-10 text-slate-500">创建后自动生成</div>
              </Field>
              <div />
              <Field label="* 券名称（标题）">
                <TextInput value={form.name} onChange={(v) => onFormChange("name", v)} placeholder="请输入券名称" />
              </Field>
              <Field label="副标题">
                <TextInput value={form.subTitle} onChange={(v) => onFormChange("subTitle", v)} placeholder="18个汉字以内" />
              </Field>
              <Field label="单张成本（元）">
                <TextInput value={form.unitCost} onChange={(v) => onFormChange("unitCost", v.replace(/[^0-9.]/g, ""))} placeholder="请输入成本" />
              </Field>
              <Field label="单张补贴（元）">
                <TextInput value={form.unitSubsidy} onChange={(v) => onFormChange("unitSubsidy", v.replace(/[^0-9.]/g, ""))} placeholder="请输入补贴" />
              </Field>
              <Field label="* 减免金额（元）">
                <TextInput value={form.discountAmount} onChange={(v) => onFormChange("discountAmount", v.replace(/[^0-9.]/g, ""))} placeholder="请输入减免金额" />
              </Field>
              <Field label="抵扣条件（元）">
                <TextInput value={form.conditionAmount} onChange={(v) => onFormChange("conditionAmount", v.replace(/[^0-9.]/g, ""))} placeholder="消费满多少可用，不填默认任意金额可用" />
              </Field>
              <Field label="券转赠">
                <label className="inline-flex h-10 items-center gap-2 text-sm text-slate-700">
                  <input type="checkbox" checked={form.transferEnabled} onChange={(e) => onFormChange("transferEnabled", e.target.checked)} />
                  开启
                </label>
              </Field>
              <Field label="可转赠次数">
                <TextInput value={form.transferCount} onChange={(v) => onFormChange("transferCount", v.replace(/[^0-9]/g, ""))} placeholder="请输入次数" />
              </Field>
              <Field label="* 创建方">
                <OrgPicker tree={orgTree} value={form.creator} onChange={(v) => onCreatorChange(String(v))} placeholder={noOrgAuth ? "请先完成账号组织授权" : "请选择创建方（组织节点）"} allowedNames={linkedOrgNames} disabled={noOrgAuth} />
              </Field>
              <Field label="* 券可发放方">
                <OrgPicker tree={orgTree} multiple value={form.issuer} onChange={(v) => onFormChange("issuer", v as string[])} placeholder={noOrgAuth ? "请先完成账号组织授权" : "请选择发放方（组织节点）"} panelWidth="w-[420px]" allowedNames={linkedOrgNames} disabled={noOrgAuth} />
              </Field>
              <Field label="* 券可核销方">
                <OrgPicker tree={orgTree} multiple value={form.verifier} onChange={(v) => onFormChange("verifier", v as string[])} placeholder={noOrgAuth ? "请先完成账号组织授权" : "请选择核销方（组织节点）"} panelWidth="w-[420px]" allowedNames={linkedOrgNames} disabled={noOrgAuth} />
              </Field>
            </div>
          </div>
        ) : (
          <div className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
            <div className="mb-5 text-lg font-semibold text-slate-800">使用规则</div>
            <div className="grid gap-5 xl:grid-cols-2">
              <Field label="是否使用第三方券码" wide>
                <div className="space-y-2 rounded-xl border border-slate-200 bg-slate-50/70 px-4 py-3">
                  <label className="inline-flex items-center gap-2 text-sm text-slate-700">
                    <input
                      type="checkbox"
                      checked={form.thirdPartyCodeEnabled}
                      onChange={(e) => {
                        const checked = e.target.checked;
                        onFormChange("thirdPartyCodeEnabled", checked);
                        if (checked) onFormChange("stock", "");
                        if (!checked) onFormChange("verificationPlatformEnabled", false);
                      }}
                    />
                    开启
                  </label>
                  <div className="text-xs leading-6 text-slate-500">关闭时按库存发券；开启后无需录入库存，后续通过导入第三方券码控制库存。</div>
                </div>
              </Field>
              {form.thirdPartyCodeEnabled ? (
                <>
                  <Field label="三方券模板编号">
                    <TextInput value={form.thirdPartyTemplateId} onChange={(v) => onFormChange("thirdPartyTemplateId", v)} placeholder="请输入三方券模板编号" />
                  </Field>
                  <Field label="三方券自定义参数">
                    <TextInput value={form.thirdPartyCustomParams} onChange={(v) => onFormChange("thirdPartyCustomParams", v)} placeholder="请输入三方券自定义参数" />
                  </Field>
                </>
              ) : null}
              {form.thirdPartyCodeEnabled ? (
                <Field label="核销平台" wide>
                  <div className="space-y-3 rounded-xl border border-slate-200 bg-slate-50/70 p-4">
                    <label className="inline-flex items-center gap-2 text-sm text-slate-700">
                      <input type="checkbox" checked={form.verificationPlatformEnabled} onChange={(e) => onFormChange("verificationPlatformEnabled", e.target.checked)} />
                      使用第三方设备或平台进行核销
                    </label>
                    <div className="text-xs leading-6 text-slate-500">勾选后将保留自定义券码展示，以适配第三方核销设备或平台。</div>
                  </div>
                </Field>
              ) : null}
              <Field label={form.thirdPartyCodeEnabled ? "库存" : "* 库存"}>
                <div className="space-y-2">
                  <TextInput
                    value={form.stock}
                    disabled={form.thirdPartyCodeEnabled}
                    onChange={(v) => onFormChange("stock", v.replace(/[^0-9]/g, ""))}
                    placeholder={form.thirdPartyCodeEnabled ? "已启用自定义券码，库存由后续导入控制" : "请输入库存"}
                  />
                  {form.thirdPartyCodeEnabled ? <div className="text-xs text-slate-500">已启用自定义券码时，此处无需录入库存，库存将以后续导入的第三方券码数量为准。</div> : null}
                </div>
              </Field>
              <div />
              <Field label="* 券模板有效期" wide>
                <div className="rounded-xl border border-slate-200 bg-slate-50/70 p-4">
                  <div className="grid gap-3 lg:grid-cols-[minmax(0,1fr)_180px_24px_minmax(0,1fr)_180px] lg:items-center">
                    <DateInput value={form.templateStart} onChange={(v) => onFormChange("templateStart", v)} />
                    <TimeInput value={form.templateStartTime} onChange={(v) => onFormChange("templateStartTime", v)} />
                    <span className="text-center text-sm text-slate-400">至</span>
                    <DateInput value={form.templateEnd} onChange={(v) => onFormChange("templateEnd", v)} />
                    <TimeInput value={form.templateEndTime} onChange={(v) => onFormChange("templateEndTime", v)} />
                  </div>
                </div>
              </Field>
              <Field label="* 券码有效期" wide>
                <div className="space-y-3 rounded-xl border border-slate-200 bg-slate-50/70 p-4">
                  <div className={`rounded-xl border bg-white p-4 ${form.validityMode === "fixed" ? "border-sky-300 ring-2 ring-sky-100" : "border-slate-200"}`}>
                    <label className="inline-flex items-center gap-2 text-sm font-medium text-slate-700">
                      <input type="radio" checked={form.validityMode === "fixed"} onChange={() => onFormChange("validityMode", "fixed")} />
                      固定时间
                    </label>
                    <div className="mt-3 grid gap-3 lg:grid-cols-[minmax(0,1fr)_180px_24px_minmax(0,1fr)_180px] lg:items-center">
                      <DateInput value={form.fixedStartDate} onChange={(v) => onFormChange("fixedStartDate", v)} />
                      <TimeInput value={form.fixedStartTime} onChange={(v) => onFormChange("fixedStartTime", v)} />
                      <span className="text-center text-sm text-slate-400">至</span>
                      <DateInput value={form.fixedEndDate} onChange={(v) => onFormChange("fixedEndDate", v)} />
                      <TimeInput value={form.fixedEndTime} onChange={(v) => onFormChange("fixedEndTime", v)} />
                    </div>
                  </div>
                  <div className={`rounded-xl border bg-white p-4 ${form.validityMode === "afterReceiveRange" ? "border-sky-300 ring-2 ring-sky-100" : "border-slate-200"}`}>
                    <label className="inline-flex items-center gap-2 text-sm font-medium text-slate-700">
                      <input type="radio" checked={form.validityMode === "afterReceiveRange"} onChange={() => onFormChange("validityMode", "afterReceiveRange")} />
                      发放后按区间生效
                    </label>
                    <div className="mt-3 grid gap-3 lg:grid-cols-[minmax(0,1fr)_180px_24px_minmax(0,1fr)_180px] lg:items-center">
                      <SelectInput value={form.afterReceiveStartDay} onChange={(v) => onFormChange("afterReceiveStartDay", v)} options={RELATIVE_DAY_OPTIONS} />
                      <TimeInput value={form.afterReceiveStartTime} onChange={(v) => onFormChange("afterReceiveStartTime", v)} />
                      <span className="text-center text-sm text-slate-400">至</span>
                      <SelectInput value={form.afterReceiveEndDay} onChange={(v) => onFormChange("afterReceiveEndDay", v)} options={RELATIVE_DAY_OPTIONS} />
                      <TimeInput value={form.afterReceiveEndTime} onChange={(v) => onFormChange("afterReceiveEndTime", v)} />
                    </div>
                  </div>
                  <div className={`rounded-xl border bg-white p-4 ${form.validityMode === "afterReceiveCycle" ? "border-sky-300 ring-2 ring-sky-100" : "border-slate-200"}`}>
                    <label className="inline-flex items-center gap-2 text-sm font-medium text-slate-700">
                      <input type="radio" checked={form.validityMode === "afterReceiveCycle"} onChange={() => onFormChange("validityMode", "afterReceiveCycle")} />
                      发放后立即生效
                    </label>
                    <div className="mt-3 flex flex-wrap items-center gap-2 text-sm text-slate-700">
                      <span>生效后</span>
                      <div className="min-w-[150px] max-w-[200px] flex-1">
                        <SelectInput value={form.afterReceiveCycleUnit} onChange={(v) => onFormChange("afterReceiveCycleUnit", v)} options={CYCLE_UNIT_OPTIONS} />
                      </div>
                      <span className="whitespace-nowrap">有效</span>
                    </div>
                  </div>
                </div>
              </Field>
              <Field label="* 可用时段" wide>
                <div className="space-y-4 rounded-xl border border-slate-200 bg-slate-50/70 p-4">
                  <div className="flex flex-wrap gap-x-5 gap-y-3">
                    {WEEKDAY_OPTIONS.map((day) => (
                      <label key={day} className="inline-flex items-center gap-2 text-sm text-slate-700">
                        <input type="checkbox" checked={form.availableWeekdays.includes(day)} onChange={() => toggleWeekday(day)} />
                        {day}
                      </label>
                    ))}
                  </div>
                  <div className="flex flex-wrap items-center gap-3">
                    <label className="inline-flex items-center gap-2 text-sm text-slate-700">
                      <input type="checkbox" checked={form.enableDailyTimeSlots} onChange={(e) => onFormChange("enableDailyTimeSlots", e.target.checked)} />
                      设置每日可用时段
                    </label>
                    <button type="button" onClick={addDailyTimeSlot} className="rounded-lg bg-sky-500 px-3 py-1.5 text-sm text-white hover:bg-sky-600">
                      新增
                    </button>
                  </div>
                  {form.enableDailyTimeSlots ? (
                    <div className="space-y-3">
                      <div className="text-xs text-slate-500">若不填写适用时间，则默认可用时段为每日 00:00:00-23:59:59</div>
                      {form.dailyTimeSlots.map((slot) => (
                        <div key={slot.id} className="grid gap-3 lg:grid-cols-[minmax(0,1fr)_24px_minmax(0,1fr)_80px] lg:items-center">
                          <TimeInput value={slot.start} onChange={(v) => updateDailyTimeSlot(slot.id, "start", v)} />
                          <span className="text-center text-sm text-slate-400">至</span>
                          <TimeInput value={slot.end} onChange={(v) => updateDailyTimeSlot(slot.id, "end", v)} />
                          <button type="button" onClick={() => removeDailyTimeSlot(slot.id)} className="rounded-lg border border-slate-200 px-3 py-2 text-sm text-slate-600 hover:bg-slate-50">
                            删除
                          </button>
                        </div>
                      ))}
                    </div>
                  ) : null}
                </div>
              </Field>
              <Field label="* 券码展示">
                <div className="space-y-4 rounded-xl border border-slate-200 bg-slate-50/70 p-4">
                  <div className="flex flex-wrap items-center gap-6">
                    <label className="inline-flex items-center gap-2 text-sm text-slate-700">
                      <input type="radio" checked={form.codeDisplayMode === "qrcode"} onChange={() => onFormChange("codeDisplayMode", "qrcode")} />
                      二维码
                    </label>
                    <label className="inline-flex items-center gap-2 text-sm text-slate-700">
                      <input type="radio" checked={form.codeDisplayMode === "barcode"} onChange={() => onFormChange("codeDisplayMode", "barcode")} />
                      条形码
                    </label>
                    <label className="inline-flex items-center gap-2 text-sm text-slate-700">
                      <input type="radio" checked={form.codeDisplayMode === "hidden"} onChange={() => onFormChange("codeDisplayMode", "hidden")} />
                      不展示券码
                    </label>
                  </div>
                  <div className="flex gap-4">
                    <div className={`flex h-20 w-20 items-center justify-center rounded-2xl border text-2xl ${form.codeDisplayMode === "qrcode" ? "border-sky-300 bg-sky-50 text-sky-600" : "border-slate-200 bg-white text-slate-300"}`}>#</div>
                    <div className={`flex h-20 w-20 items-center justify-center rounded-2xl border text-2xl ${form.codeDisplayMode === "barcode" ? "border-sky-300 bg-sky-50 text-sky-600" : "border-slate-200 bg-white text-slate-300"}`}>||</div>
                  </div>
                </div>
              </Field>
              <Field label="* 跳转按钮" wide>
                <div className="space-y-4 rounded-xl border border-slate-200 bg-slate-50/70 p-4">
                  <label className="inline-flex items-center gap-2 text-sm text-slate-700">
                    <input type="checkbox" checked={form.ctaEnabled} onChange={(e) => onFormChange("ctaEnabled", e.target.checked)} />
                    在券详情页展示跳转按钮
                  </label>
                  {form.ctaEnabled ? (
                    <div className="grid gap-4 xl:grid-cols-2">
                      <Field label="* 按钮名称">
                        <TextInput value={form.ctaName} onChange={(v) => onFormChange("ctaName", v)} placeholder="请输入不超过10个中文字符的按钮名称" />
                      </Field>
                      <Field label="* 跳转方式">
                        <div className="flex flex-wrap gap-4 rounded-xl border border-slate-200 bg-white px-3 py-3">
                          <label className="inline-flex items-center gap-2 text-sm text-slate-700">
                            <input type="radio" checked={form.ctaType === "system"} onChange={() => onFormChange("ctaType", "system")} />
                            系统功能
                          </label>
                          <label className="inline-flex items-center gap-2 text-sm text-slate-700">
                            <input type="radio" checked={form.ctaType === "custom"} onChange={() => onFormChange("ctaType", "custom")} />
                            自定义链接
                          </label>
                          <label className="inline-flex items-center gap-2 text-sm text-slate-700">
                            <input type="radio" checked={form.ctaType === "miniProgram"} onChange={() => onFormChange("ctaType", "miniProgram")} />
                            小程序跳转
                          </label>
                        </div>
                      </Field>
                      {form.ctaType === "system" ? <Field label="系统功能页面" wide><SelectInput value={form.ctaSystemPage} onChange={(v) => onFormChange("ctaSystemPage", v)} options={["请选择", ...SYSTEM_PAGE_OPTIONS]} /></Field> : null}
                      {form.ctaType === "custom" ? <Field label="自定义链接" wide><TextInput value={form.ctaCustomUrl} onChange={(v) => onFormChange("ctaCustomUrl", v)} placeholder="输入该链接对应的 H5 页面路径即可（仅支持 https）" /></Field> : null}
                      {form.ctaType === "miniProgram" ? (
                        <>
                          <Field label="小程序 appid">
                            <TextInput value={form.ctaMiniAppId} onChange={(v) => onFormChange("ctaMiniAppId", v)} placeholder="请输入小程序 appid" />
                          </Field>
                          <Field label="小程序 path">
                            <TextInput value={form.ctaMiniPath} onChange={(v) => onFormChange("ctaMiniPath", v)} placeholder="请输入小程序 path" />
                          </Field>
                          <Field label="小程序 extraData" wide>
                            <TextInput value={form.ctaMiniExtraData} onChange={(v) => onFormChange("ctaMiniExtraData", v)} placeholder="请输入小程序附加参数" />
                          </Field>
                        </>
                      ) : null}
                    </div>
                  ) : null}
                </div>
              </Field>
              <Field label="* 券适用业务" wide>
                <div className="space-y-3 rounded-xl border border-slate-200 bg-slate-50/70 p-4">
                  <label className="inline-flex items-center gap-2 text-sm text-slate-700">
                    <input type="checkbox" checked={form.issueBizAll} onChange={(e) => { const checked = e.target.checked; onFormChange("issueBizAll", checked); if (checked) onFormChange("issueBiz", []); }} />
                    全部业务
                  </label>
                  {!form.issueBizAll ? (
                    <div className="flex flex-wrap gap-x-4 gap-y-3 rounded-xl border border-slate-200 bg-white px-3 py-3">
                      {ISSUE_BIZ_OPTIONS.map((item) => (
                        <label key={item} className="inline-flex items-center gap-2 text-sm text-slate-700">
                          <input type="checkbox" checked={form.issueBiz.includes(item)} onChange={() => toggleIssueBiz(item)} />
                          {item}
                        </label>
                      ))}
                    </div>
                  ) : null}
                </div>
              </Field>
              <Field label="* 可核销业务" wide>
                <div className="flex flex-wrap gap-x-4 gap-y-3 rounded-xl border border-slate-200 bg-slate-50/70 px-4 py-4">
                  {VERIFY_BIZ_OPTIONS.map((item) => (
                    <label key={item} className="inline-flex items-center gap-2 text-sm text-slate-700">
                      <input type="checkbox" checked={form.verifyBiz.includes(item)} onChange={() => toggleVerifyBiz(item)} />
                      {item}
                    </label>
                  ))}
                </div>
              </Field>
              <Field label="* 使用须知" wide>
                <RichTextEditor value={form.usageRule} onChange={(v) => onFormChange("usageRule", v)} placeholder="请输入用户兑换/核销时需要知道的信息与注意事项" />
              </Field>
              <Field label="券使用范围设置" wide>
                <div className="space-y-3 rounded-xl border border-slate-200 bg-slate-50/70 p-4">
                  <label className="inline-flex items-center gap-2 text-sm text-slate-700">
                    <input type="checkbox" checked={form.usageScopeEnabled} onChange={(e) => onFormChange("usageScopeEnabled", e.target.checked)} />
                    开启商场地理范围限制
                  </label>
                  <div className="text-xs leading-6 text-slate-500">此配置仅影响前端券码展示范围，不影响实际业务核销使用。</div>
                  {form.usageScopeEnabled ? (
                    <div className="flex flex-wrap items-center gap-2 text-sm text-slate-700">
                      <span>当用户距离商场</span>
                      <div className="w-40">
                        <TextInput value={form.usageScopeDistance} onChange={(v) => onFormChange("usageScopeDistance", v.replace(/[^0-9.]/g, ""))} placeholder="公里数" />
                      </div>
                      <span>公里内时，才可在券详情中展示券码</span>
                    </div>
                  ) : null}
                </div>
              </Field>
              <Field label="券消息提醒设置" wide>
                <div className="space-y-4 rounded-xl border border-slate-200 bg-slate-50/70 p-4">
                  <div className="flex flex-wrap items-center gap-4">
                    <button
                      type="button"
                      onClick={() => onFormChange("messageReminderEnabled", !form.messageReminderEnabled)}
                      className={`flex h-8 w-16 items-center justify-center rounded border text-white transition ${
                        form.messageReminderEnabled ? "border-sky-500 bg-sky-500" : "border-slate-200 bg-slate-300"
                      }`}
                      aria-label="切换券消息提醒"
                    >
                      {form.messageReminderEnabled ? <Check className="h-5 w-5" /> : null}
                    </button>
                    <span className="text-sm text-slate-700">开启后，该券将依据消息中心配置进行消息提醒</span>
                  </div>
                  {form.messageReminderEnabled ? (
                    <div className="flex flex-wrap items-center gap-2 text-sm text-slate-700">
                      <span>券过期提醒：消息将提前</span>
                      <div className="w-24">
                        <TextInput
                          value={form.expirationReminderDaysBefore}
                          onChange={(v) => onFormChange("expirationReminderDaysBefore", v.replace(/[^0-9]/g, ""))}
                          placeholder="天数"
                        />
                      </div>
                      <span>天，于</span>
                      <div className="w-32">
                        <TimeInput
                          value={form.expirationReminderTime}
                          onChange={(v) => onFormChange("expirationReminderTime", v)}
                        />
                      </div>
                      <span>开始通知</span>
                    </div>
                  ) : null}
                </div>
              </Field>
            </div>
          </div>
        )}

        <div className="mt-6 flex items-center justify-end gap-3">
          {errorMsg ? <div className="mr-auto text-sm text-rose-500">{errorMsg}</div> : null}
          <button type="button" onClick={onCancel} className="inline-flex h-10 items-center rounded-2xl border border-slate-200 bg-white px-4 text-sm font-medium text-slate-700 hover:bg-slate-50">
            取消
          </button>
          {step === 2 ? (
            <button type="button" onClick={() => onStepChange(1)} className="inline-flex h-10 items-center rounded-2xl border border-slate-200 bg-white px-4 text-sm font-medium text-slate-700 hover:bg-slate-50">
              上一步
            </button>
          ) : null}
          <button
            type="button"
            onClick={() => {
              const msg = validateStepOne();
              if (msg) {
                setErrorMsg(msg);
                if (step === 2) onStepChange(1);
                return;
              }
              setErrorMsg("");
              onSaveDraft();
            }}
            className="inline-flex h-10 items-center rounded-2xl border border-slate-200 bg-white px-4 text-sm font-medium text-slate-700 hover:bg-slate-50"
          >
            保存草稿
          </button>
          {step === 1 ? (
            <button
              type="button"
              disabled={!canNext}
              onClick={() => {
                const msg = validateStepOne();
                if (msg) {
                  setErrorMsg(msg);
                  return;
                }
                setErrorMsg("");
                onStepChange(2);
              }}
              className={`inline-flex h-10 items-center rounded-2xl px-4 text-sm font-medium text-white ${canNext ? "bg-sky-500 hover:bg-sky-600" : "bg-sky-200"}`}
            >
              下一步
            </button>
          ) : (
            <button
              type="button"
              disabled={!canSubmit}
              onClick={() => {
                const msg = validateStepOne();
                if (msg) {
                  setErrorMsg(msg);
                  onStepChange(1);
                  return;
                }
                setErrorMsg("");
                onSubmit();
              }}
              className={`inline-flex h-10 items-center rounded-2xl px-4 text-sm font-medium text-white ${canSubmit ? "bg-sky-500 hover:bg-sky-600" : "bg-sky-200"}`}
            >
              提交
            </button>
          )}
        </div>
      </div>
    </div>
  );
}
