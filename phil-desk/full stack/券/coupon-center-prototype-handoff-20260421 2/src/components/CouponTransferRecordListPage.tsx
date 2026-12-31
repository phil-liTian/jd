import React, { useMemo, useState } from "react";
import { ChevronDown, ChevronUp, Download, ListFilter, RefreshCcw, Search } from "lucide-react";

type TransferStatus = "已领取" | "待领取";

type CouponTransferRecordRow = {
  id: string;
  couponType: string;
  templateId: string;
  couponName: string;
  issueTime: string;
  issuerType: string;
  issuerName: string;
  issueBusiness: string;
  issueChannelLevel1: string;
  issueChannelLevel2: string;
  issueChannelLevel3: string;
  issueChannelLevel4: string;
  couponCode: string;
  giverMobile: string;
  giverUid: string;
  giftedAt: string;
  receiverMobile: string;
  receiverUid: string;
  receivedAt: string;
  transferStatus: TransferStatus;
};

const rowsSeed: CouponTransferRecordRow[] = [
  {
    id: "CTR001",
    couponType: "代金券",
    templateId: "QM202604020004",
    couponName: "已激活无草稿模板",
    issueTime: "2026-04-09 08:55:40",
    issuerType: "项目",
    issuerName: "上海静安项目",
    issueBusiness: "活动",
    issueChannelLevel1: "ISS-1001",
    issueChannelLevel2: "ISS-1001-01",
    issueChannelLevel3: "ISS-1001-01-01",
    issueChannelLevel4: "ISS-1001-01-01-01",
    couponCode: "KQ10080202604090001",
    giverMobile: "13900000001",
    giverUid: "188000001",
    giftedAt: "2026-04-09 09:20:11",
    receiverMobile: "13900010001",
    receiverUid: "288000001",
    receivedAt: "2026-04-09 09:24:38",
    transferStatus: "已领取",
  },
  {
    id: "CTR002",
    couponType: "折扣券",
    templateId: "QM202604020005",
    couponName: "已激活驳回草稿模板",
    issueTime: "2026-04-09 09:42:18",
    issuerType: "项目",
    issuerName: "南京河西项目",
    issueBusiness: "团购",
    issueChannelLevel1: "ISS-2001",
    issueChannelLevel2: "ISS-2001-01",
    issueChannelLevel3: "ISS-2001-01-01",
    issueChannelLevel4: "ISS-2001-01-01-02",
    couponCode: "KQ10080202604090002",
    giverMobile: "13900000002",
    giverUid: "188000002",
    giftedAt: "2026-04-09 10:05:16",
    receiverMobile: "13900010002",
    receiverUid: "288000002",
    receivedAt: "-",
    transferStatus: "待领取",
  },
  {
    id: "CTR003",
    couponType: "停车券",
    templateId: "QM202604020006",
    couponName: "已激活审核中三方券模板",
    issueTime: "2026-04-09 11:02:07",
    issuerType: "项目",
    issuerName: "武汉天地项目",
    issueBusiness: "游戏",
    issueChannelLevel1: "ISS-3001",
    issueChannelLevel2: "ISS-3001-03",
    issueChannelLevel3: "ISS-3001-03-01",
    issueChannelLevel4: "ISS-3001-03-01-05",
    couponCode: "KQ10080202604090003",
    giverMobile: "13900000003",
    giverUid: "188000003",
    giftedAt: "2026-04-09 11:18:43",
    receiverMobile: "13900010003",
    receiverUid: "288000003",
    receivedAt: "2026-04-09 11:25:19",
    transferStatus: "已领取",
  },
  {
    id: "CTR004",
    couponType: "兑换券",
    templateId: "QM202604020007",
    couponName: "手动停用无草稿模板",
    issueTime: "2026-04-09 12:58:31",
    issuerType: "项目",
    issuerName: "长沙梅溪湖项目",
    issueBusiness: "后台导出券码",
    issueChannelLevel1: "ISS-4001",
    issueChannelLevel2: "ISS-4001-02",
    issueChannelLevel3: "ISS-4001-02-08",
    issueChannelLevel4: "ISS-4001-02-08-02",
    couponCode: "KQ10080202604090004",
    giverMobile: "13900000004",
    giverUid: "188000004",
    giftedAt: "2026-04-09 13:42:09",
    receiverMobile: "13900010004",
    receiverUid: "288000004",
    receivedAt: "-",
    transferStatus: "待领取",
  },
  {
    id: "CTR005",
    couponType: "入场券",
    templateId: "QM202604020010",
    couponName: "已删除模板",
    issueTime: "2026-04-09 14:36:08",
    issuerType: "项目",
    issuerName: "集团直营项目F",
    issueBusiness: "活动",
    issueChannelLevel1: "ISS-5001",
    issueChannelLevel2: "ISS-5001-01",
    issueChannelLevel3: "ISS-5001-01-09",
    issueChannelLevel4: "ISS-5001-01-09-03",
    couponCode: "KQ10080202604090005",
    giverMobile: "13900000005",
    giverUid: "188000005",
    giftedAt: "2026-04-09 15:08:22",
    receiverMobile: "13900010005",
    receiverUid: "288000005",
    receivedAt: "2026-04-09 15:12:30",
    transferStatus: "已领取",
  },
];

const issueBusinessOptions = ["后台导出券码", "团购", "活动", "游戏"];
const selectOptions = {
  couponType: ["全部", "代金券", "折扣券", "兑换券", "停车券", "优惠券", "入场券"],
  transferStatus: ["全部", "已领取", "待领取"],
  orgType: ["全部", "集团", "项目组", "项目", "项目子节点"],
} as const;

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

function Select({ options }: { options: readonly string[] | string[] }) {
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
  };
  return <span className={`inline-flex rounded-full px-2 py-1 text-xs font-medium ${tones[tone]}`}>{children}</span>;
}

function transferTone(status: TransferStatus) {
  return status === "已领取" ? "green" : "blue";
}

function GroupHeader({ color, title, cols }: { color: string; title: string; cols: number }) {
  return (
    <th colSpan={cols} className={`border-b border-r border-slate-200 px-3 py-2 text-center text-xs font-semibold text-white ${color}`}>
      {title}
    </th>
  );
}

export default function CouponTransferRecordListPage() {
  const [expand, setExpand] = useState(false);
  const rows = useMemo(() => rowsSeed, []);

  return (
    <div className="min-h-screen bg-slate-50 text-slate-900">
      <div className="mx-auto  p-6">
        <div className="mb-5 rounded-[24px] border border-slate-200 bg-white p-5 shadow-sm">
          <div className="mb-5 flex items-center justify-between gap-4">
            <div className="text-sm font-semibold text-slate-700">券转赠记录</div>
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
              <Field label="赠与人手机号">
                <Input placeholder="请输入赠与人手机号" />
              </Field>
              <Field label="受赠人手机号">
                <Input placeholder="请输入受赠人手机号" />
              </Field>
              <Field label="券类型">
                <Select options={selectOptions.couponType} />
              </Field>
              <Field label="转赠状态">
                <Select options={selectOptions.transferStatus} />
              </Field>
              <Field label="发放方">
                <Input placeholder="请输入发放方" />
              </Field>
              <Field label="券发放方类型">
                <Select options={selectOptions.orgType} />
              </Field>
              <Field label="发放业务">
                <ComboInput placeholder="请输入或选择发放业务" options={issueBusinessOptions} />
              </Field>
              <Field label="发券时间" wide>
                <div className="flex items-center gap-2">
                  <Input placeholder="开始时间" />
                  <span className="text-slate-400">至</span>
                  <Input placeholder="结束时间" />
                </div>
              </Field>
              <Field label="赠与发起时间" wide>
                <div className="flex items-center gap-2">
                  <Input placeholder="开始时间" />
                  <span className="text-slate-400">至</span>
                  <Input placeholder="结束时间" />
                </div>
              </Field>
            </div>
          ) : (
            <div className="mt-5 space-y-4 border-t border-dashed border-slate-200 pt-5">
              <FilterSection title="券基础信息">
                <div className="grid grid-cols-4 gap-4 xl:grid-cols-6">
                  <Field label="券类型">
                    <Select options={selectOptions.couponType} />
                  </Field>
                  <Field label="券模板编号">
                    <Input placeholder="请输入券模板编号" />
                  </Field>
                  <Field label="券名称">
                    <Input placeholder="请输入券名称" />
                  </Field>
                  <Field label="券码">
                    <Input placeholder="请输入券码" />
                  </Field>
                </div>
              </FilterSection>

              <FilterSection title="发券信息">
                <div className="grid grid-cols-4 gap-4 xl:grid-cols-6">
                  <Field label="发券时间" wide>
                    <div className="flex items-center gap-2">
                      <Input placeholder="开始时间" />
                      <span className="text-slate-400">至</span>
                      <Input placeholder="结束时间" />
                    </div>
                  </Field>
                  <Field label="券发放方类型">
                    <Select options={selectOptions.orgType} />
                  </Field>
                  <Field label="发放方">
                    <Input placeholder="请输入发放方" />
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

              <FilterSection title="转赠信息">
                <div className="grid grid-cols-4 gap-4 xl:grid-cols-6">
                  <Field label="赠与人手机号">
                    <Input placeholder="请输入赠与人手机号" />
                  </Field>
                  <Field label="赠与人UID">
                    <Input placeholder="请输入赠与人UID" />
                  </Field>
                  <Field label="赠与发起时间" wide>
                    <div className="flex items-center gap-2">
                      <Input placeholder="开始时间" />
                      <span className="text-slate-400">至</span>
                      <Input placeholder="结束时间" />
                    </div>
                  </Field>
                  <Field label="受赠人手机号">
                    <Input placeholder="请输入受赠人手机号" />
                  </Field>
                  <Field label="受赠人UID">
                    <Input placeholder="请输入受赠人UID" />
                  </Field>
                  <Field label="受赠领取时间" wide>
                    <div className="flex items-center gap-2">
                      <Input placeholder="开始时间" />
                      <span className="text-slate-400">至</span>
                      <Input placeholder="结束时间" />
                    </div>
                  </Field>
                  <Field label="转赠状态">
                    <Select options={selectOptions.transferStatus} />
                  </Field>
                </div>
              </FilterSection>
            </div>
          )}

          <div className="mt-6 flex items-center gap-3 border-t border-slate-100 pt-5">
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
              <span>条转赠记录</span>
            </div>
          </div>

          <div className="overflow-x-auto">
            <table className="min-w-[2600px] border-collapse text-sm">
              <thead>
                <tr>
                  <GroupHeader color="bg-sky-500" title="券基础信息" cols={4} />
                  <GroupHeader color="bg-cyan-500" title="发券信息" cols={8} />
                  <GroupHeader color="bg-violet-500" title="转赠信息" cols={7} />
                </tr>
                <tr className="bg-slate-50 text-slate-600">
                  {[
                    "券类型",
                    "券模板编号",
                    "券名称",
                    "券码",
                    "发券时间",
                    "券发放方类型",
                    "发放方",
                    "发放业务",
                    "发放业务一级渠道ID",
                    "发放业务二级渠道ID",
                    "发放业务三级渠道ID",
                    "发放业务四级渠道ID",
                    "赠与人手机号",
                    "赠与人UID",
                    "赠与发起时间",
                    "受赠人手机号",
                    "受赠人UID",
                    "受赠领取时间",
                    "转赠状态",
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
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.couponType}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3 text-sky-700">{row.templateId}</td>
                    <td className="whitespace-nowrap border-b border-r border-slate-200 px-3 py-3">{row.couponName}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3 font-medium text-sky-700">{row.couponCode}</td>
                    <td className="whitespace-nowrap border-b border-r border-slate-200 px-3 py-3">{row.issueTime}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.issuerType}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.issuerName}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.issueBusiness}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.issueChannelLevel1}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.issueChannelLevel2}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.issueChannelLevel3}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.issueChannelLevel4}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.giverMobile}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3 text-sky-700">{row.giverUid}</td>
                    <td className="whitespace-nowrap border-b border-r border-slate-200 px-3 py-3">{row.giftedAt}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.receiverMobile}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3 text-sky-700">{row.receiverUid}</td>
                    <td className="whitespace-nowrap border-b border-r border-slate-200 px-3 py-3">{row.receivedAt}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">
                      <Tag tone={transferTone(row.transferStatus)}>{row.transferStatus}</Tag>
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
      </div>
    </div>
  );
}

console.assert(rowsSeed.length >= 5, "券转赠记录示例数据至少应包含 5 条");
