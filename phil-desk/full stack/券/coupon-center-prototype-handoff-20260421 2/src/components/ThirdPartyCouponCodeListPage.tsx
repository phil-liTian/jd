import React, { useMemo, useState } from "react";
import { ChevronDown, ChevronUp, Download, ListFilter, RefreshCcw, Search } from "lucide-react";

type ThirdPartyCouponUsageStatus = "未使用" | "已使用";
type ThirdPartyCouponStatus = "正常" | "删除";

type ThirdPartyCouponCodeRow = {
  id: string;
  couponType: string;
  templateId: string;
  couponName: string;
  couponCode: string;
  usageStatus: ThirdPartyCouponUsageStatus;
  status: ThirdPartyCouponStatus;
  thirdPartyName: string;
  thirdPartyTemplateId: string;
  thirdPartyBusinessParams: string;
};

const rowsSeed: ThirdPartyCouponCodeRow[] = [
  {
    id: "TPC001",
    couponType: "代金券",
    templateId: "QM202604020011",
    couponName: "停车减免三方券",
    couponCode: "PARK-20260409-0001",
    usageStatus: "未使用",
    status: "正常",
    thirdPartyName: "停车云",
    thirdPartyTemplateId: "TP-TPL-PARK-001",
    thirdPartyBusinessParams: '{"scene":"parking","grantRule":"full-amount","hours":"2"}',
  },
  {
    id: "TPC002",
    couponType: "兑换券",
    templateId: "QM202604020012",
    couponName: "咖啡兑换三方券",
    couponCode: "COFFEE-20260409-0002",
    usageStatus: "已使用",
    status: "正常",
    thirdPartyName: "星选平台",
    thirdPartyTemplateId: "TP-TPL-COFFEE-002",
    thirdPartyBusinessParams: '{"sku":"AMERICANO-M","merchant":"coffee-demo","limit":"1"}',
  },
  {
    id: "TPC003",
    couponType: "折扣券",
    templateId: "QM202604020013",
    couponName: "餐饮88折三方券",
    couponCode: "FOOD-20260409-0003",
    usageStatus: "未使用",
    status: "正常",
    thirdPartyName: "喵券开放平台",
    thirdPartyTemplateId: "TP-TPL-FOOD-003",
    thirdPartyBusinessParams: '{"discount":"0.88","bizLine":"dining","city":"shanghai"}',
  },
  {
    id: "TPC004",
    couponType: "停车券",
    templateId: "QM202604020014",
    couponName: "周末停车3小时券",
    couponCode: "PARK-20260409-0004",
    usageStatus: "已使用",
    status: "删除",
    thirdPartyName: "泊车通",
    thirdPartyTemplateId: "TP-TPL-PARK-004",
    thirdPartyBusinessParams: '{"hours":"3","validOn":"weekend","channel":"event"}',
  },
  {
    id: "TPC005",
    couponType: "入场券",
    templateId: "QM202604020015",
    couponName: "春季展入场三方券",
    couponCode: "ENTRY-20260409-0005",
    usageStatus: "未使用",
    status: "正常",
    thirdPartyName: "票务桥",
    thirdPartyTemplateId: "TP-TPL-ENTRY-005",
    thirdPartyBusinessParams: '{"session":"spring-show","seatType":"general","checkin":"onsite"}',
  },
];

const selectOptions = {
  couponType: ["全部", "代金券", "折扣券", "兑换券", "停车券", "优惠券", "入场券"],
  usageStatus: ["全部", "未使用", "已使用"],
  status: ["全部", "正常", "删除"],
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
    red: "bg-rose-50 text-rose-700",
    gray: "bg-slate-100 text-slate-500",
  };
  return <span className={`inline-flex rounded-full px-2 py-1 text-xs font-medium ${tones[tone]}`}>{children}</span>;
}

function usageTone(status: ThirdPartyCouponUsageStatus) {
  return status === "已使用" ? "green" : "blue";
}

function statusTone(status: ThirdPartyCouponStatus) {
  return status === "正常" ? "green" : "gray";
}

function GroupHeader({ color, title, cols }: { color: string; title: string; cols: number }) {
  return (
    <th colSpan={cols} className={`border-b border-r border-slate-200 px-3 py-2 text-center text-xs font-semibold text-white ${color}`}>
      {title}
    </th>
  );
}

export default function ThirdPartyCouponCodeListPage() {
  const [expand, setExpand] = useState(false);
  const rows = useMemo(() => rowsSeed, []);

  return (
    <div className="min-h-screen bg-slate-50 text-slate-900">
      <div className="mx-auto max-w-[1700px] p-6">
        <div className="mb-5 rounded-[24px] border border-slate-200 bg-white p-5 shadow-sm">
          <div className="mb-5 flex items-center justify-between gap-4">
            <div className="text-sm font-semibold text-slate-700">三方券码列表</div>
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
              <Field label="三方券模板编号">
                <Input placeholder="请输入三方券模板编号" />
              </Field>
              <Field label="券类型">
                <Select options={selectOptions.couponType} />
              </Field>
              <Field label="使用状态">
                <Select options={selectOptions.usageStatus} />
              </Field>
              <Field label="状态">
                <Select options={selectOptions.status} />
              </Field>
              <Field label="三方名">
                <Input placeholder="请输入三方名" />
              </Field>
              <Field label="三方券模板编号">
                <Input placeholder="请输入三方券模板编号" />
              </Field>
            </div>
          ) : (
            <div className="mt-5 space-y-4 border-t border-dashed border-slate-200 pt-5">
              <FilterSection title="三方券码信息">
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
                  <Field label="使用状态">
                    <Select options={selectOptions.usageStatus} />
                  </Field>
                  <Field label="状态">
                    <Select options={selectOptions.status} />
                  </Field>
                  <Field label="三方名">
                    <Input placeholder="请输入三方名" />
                  </Field>
                  <Field label="三方券模板编号">
                    <Input placeholder="请输入三方券模板编号" />
                  </Field>
                  <Field label="三方券业务参数" wide>
                    <Input placeholder="请输入三方券业务参数" />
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
              <span>条三方券码</span>
            </div>
          </div>

          <div className="overflow-x-auto">
            <table className="w-full min-w-[1600px] border-collapse text-sm">
              <thead>
                <tr>
                  <GroupHeader color="bg-cyan-500" title="三方券码信息" cols={9} />
                </tr>
                <tr className="bg-slate-50 text-slate-600">
                  {["券类型", "券模板编号", "券名称", "券码", "使用状态", "状态", "三方名", "三方券模板编号", "三方券业务参数"].map((title) => (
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
                    <td className="border-b border-r border-slate-200 px-3 py-3">
                      <Tag tone={usageTone(row.usageStatus)}>{row.usageStatus}</Tag>
                    </td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">
                      <Tag tone={statusTone(row.status)}>{row.status}</Tag>
                    </td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.thirdPartyName}</td>
                    <td className="border-b border-r border-slate-200 px-3 py-3">{row.thirdPartyTemplateId}</td>
                    <td className="max-w-[360px] border-b border-r border-slate-200 px-3 py-3 text-slate-700">
                      <div className="break-all leading-6">{row.thirdPartyBusinessParams}</div>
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

console.assert(rowsSeed.length >= 5, "三方券码列表示例数据至少应包含 5 条");
