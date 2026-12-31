import React, { useMemo, useState } from "react";
import { Check, ChevronDown, ChevronLeft, Circle, Gift, Home, MoreHorizontal, Plus, Search, X } from "lucide-react";

type CouponType = "代金券" | "折扣券" | "兑换券";
type CouponStatus = "可用" | "已使用" | "已过期";

type WalletCoupon = {
  id: string;
  type: CouponType;
  name: string;
  thresholdText: string;
  amountText: string;
  amountUnit: string;
  content: string;
  couponCode: string;
  status: CouponStatus;
  validFrom: string;
  validTo: string;
  availablePeriod: string;
  usageNotice: string;
  verifierOrgNames: string[];
};

const couponSeed: WalletCoupon[] = [
  {
    id: "cw-001",
    type: "代金券",
    name: "买单体验代金券",
    thresholdText: "满5元立减3元",
    amountText: "3",
    amountUnit: "元",
    content: "价值3元代金券一张",
    couponCode: "95701146007373560",
    status: "可用",
    validFrom: "2020-08-14 00:00:00",
    validTo: "2029-11-22 23:59:59",
    availablePeriod: "周一 周二 周三 周四 周五 周六 周日",
    usageNotice: "买单功能体验券，可以在首页买单入口发起任意金额的买单，即可使用",
    verifierOrgNames: ["演示项目B / 会员中心", "演示项目C / 主中庭"],
  },
  {
    id: "cw-002",
    type: "代金券",
    name: "会员买单代金券",
    thresholdText: "满20元立减5元",
    amountText: "5",
    amountUnit: "元",
    content: "价值5元代金券一张",
    couponCode: "95701146007373561",
    status: "可用",
    validFrom: "2026-04-01 00:00:00",
    validTo: "2026-12-31 23:59:59",
    availablePeriod: "周一 周二 周三 周四 周五",
    usageNotice: "会员专属买单优惠，可在参与门店买单时抵扣。",
    verifierOrgNames: ["上海静安项目 / 服务台"],
  },
  {
    id: "cw-003",
    type: "折扣券",
    name: "周末餐饮折扣券",
    thresholdText: "餐饮消费享88折",
    amountText: "88",
    amountUnit: "折",
    content: "餐饮消费88折优惠券一张",
    couponCode: "95701146007373562",
    status: "可用",
    validFrom: "2026-04-01 00:00:00",
    validTo: "2026-06-30 23:59:59",
    availablePeriod: "周六 周日",
    usageNotice: "周末餐饮业态可用，部分特价商品不参与折扣。",
    verifierOrgNames: ["南京河西项目 / 西广场"],
  },
  {
    id: "cw-004",
    type: "兑换券",
    name: "咖啡兑换券",
    thresholdText: "凭券兑换中杯美式",
    amountText: "1",
    amountUnit: "杯",
    content: "中杯美式兑换券一张",
    couponCode: "95701146007373563",
    status: "可用",
    validFrom: "2026-04-09 00:00:00",
    validTo: "2026-05-31 23:59:59",
    availablePeriod: "周一 周二 周三 周四 周五 周六 周日",
    usageNotice: "到店出示券码后可兑换中杯美式一杯。",
    verifierOrgNames: ["长沙梅溪湖项目 / 客服台"],
  },
  {
    id: "cw-005",
    type: "代金券",
    name: "停车减免代金券",
    thresholdText: "停车费立减10元",
    amountText: "10",
    amountUnit: "元",
    content: "停车费10元代金券一张",
    couponCode: "95701146007373564",
    status: "已使用",
    validFrom: "2026-03-01 00:00:00",
    validTo: "2026-04-15 23:59:59",
    availablePeriod: "周一 周二 周三 周四 周五 周六 周日",
    usageNotice: "离场前完成停车缴费时可抵扣。",
    verifierOrgNames: ["武汉天地项目 / 停车场"],
  },
  {
    id: "cw-006",
    type: "折扣券",
    name: "春季购物折扣券",
    thresholdText: "指定品牌9折",
    amountText: "9",
    amountUnit: "折",
    content: "指定品牌9折券一张",
    couponCode: "95701146007373565",
    status: "已过期",
    validFrom: "2026-02-01 00:00:00",
    validTo: "2026-03-31 23:59:59",
    availablePeriod: "周一 周二 周三 周四 周五 周六 周日",
    usageNotice: "指定品牌门店消费时可用。",
    verifierOrgNames: ["演示项目B / 会员中心"],
  },
];

const typeOptions = ["全部", "代金券", "折扣券", "兑换券"] as const;

function StatusBar() {
  return (
    <div className="flex h-[54px] items-center justify-between bg-white px-9 text-black">
      <div className="text-[21px] font-semibold tracking-[4px]">09:58</div>
      <div className="flex items-center gap-3 text-[21px] font-semibold">
        <span className="flex h-7 items-end gap-1">
          <span className="h-2 w-1.5 rounded-sm bg-black" />
          <span className="h-3.5 w-1.5 rounded-sm bg-black" />
          <span className="h-5 w-1.5 rounded-sm bg-black" />
          <span className="h-7 w-1.5 rounded-sm bg-black" />
        </span>
        <span>5G</span>
        <span className="rounded-md bg-slate-300 px-1.5 text-base text-white">
          <span className="text-emerald-500">38</span>
        </span>
      </div>
    </div>
  );
}

function AppHeader({ title, onBack }: { title: string; onBack?: () => void }) {
  return (
    <div className="bg-white">
      <StatusBar />
      <div className="flex h-[72px] items-center justify-between px-5">
        <div className="flex h-10 w-[94px] items-center justify-around rounded-full border border-slate-100 bg-white shadow-sm">
          <button type="button" onClick={onBack} className="flex h-9 w-10 items-center justify-center">
            <ChevronLeft className="h-8 w-8 stroke-[3]" />
          </button>
          <span className="h-6 w-px bg-slate-100" />
          <Home className="h-8 w-8 stroke-[2.6]" />
        </div>
        <div className="text-[22px] font-medium text-black">{title}</div>
        <div className="flex h-10 w-[94px] items-center justify-around rounded-full border border-slate-100 bg-white shadow-sm">
          <MoreHorizontal className="h-8 w-8 stroke-[3]" />
          <span className="h-6 w-px bg-slate-100" />
          <Circle className="h-7 w-7 stroke-[3]" />
        </div>
      </div>
    </div>
  );
}

function BrandLogo() {
  return (
    <div className="flex h-[48px] w-[48px] shrink-0 items-center justify-center bg-[#f20022] text-center text-[15px] font-black leading-[16px] tracking-[1px] text-white">
      UNI
      <br />
      QLO
    </div>
  );
}

function CouponListCard({ coupon, onClick }: { coupon: WalletCoupon; onClick: () => void }) {
  const inactive = coupon.status !== "可用";
  return (
    <button
      type="button"
      onClick={onClick}
      className={`flex w-full items-center gap-6 rounded-[12px] bg-white px-6 py-7 text-left shadow-sm ${inactive ? "opacity-60" : ""}`}
    >
      <BrandLogo />
      <div className="min-w-0 flex-1">
        <div className="truncate text-[22px] leading-8 text-[#444]">{coupon.name}</div>
        <div className="mt-1 truncate text-[15px] text-[#999]">{coupon.thresholdText}</div>
      </div>
      <div className="flex shrink-0 items-baseline text-[#f59e00]">
        <span className="text-[38px] font-semibold leading-none">{coupon.amountText}</span>
        <span className="ml-1 text-[14px] text-[#999]">{coupon.amountUnit}</span>
      </div>
    </button>
  );
}

function QrCodeArt({ code }: { code: string }) {
  const size = 21;
  const cells = Array.from({ length: size * size }, (_, index) => {
    const x = index % size;
    const y = Math.floor(index / size);
    const inFinder = (left: number, top: number) => x >= left && x < left + 7 && y >= top && y < top + 7;
    const finderPixel = (left: number, top: number) => {
      const dx = x - left;
      const dy = y - top;
      return dx === 0 || dx === 6 || dy === 0 || dy === 6 || (dx >= 2 && dx <= 4 && dy >= 2 && dy <= 4);
    };
    if (inFinder(0, 0)) return finderPixel(0, 0);
    if (inFinder(14, 0)) return finderPixel(14, 0);
    if (inFinder(0, 14)) return finderPixel(0, 14);
    return (x * 3 + y * 5 + code.charCodeAt((x + y) % code.length)) % 7 < 3;
  });

  return (
    <div className="mx-auto grid h-[220px] w-[220px] grid-cols-[repeat(21,minmax(0,1fr))] bg-white p-1">
      {cells.map((filled, index) => (
        <span key={index} className={filled ? "bg-black" : "bg-white"} />
      ))}
    </div>
  );
}

function CouponDetailPanel({ coupon }: { coupon: WalletCoupon }) {
  return (
    <div className="rounded-[12px] bg-white shadow-sm">
      <div className="flex items-center gap-6 px-7 py-7">
        <BrandLogo />
        <div className="min-w-0 flex-1">
          <div className="truncate text-[22px] leading-8 text-[#444]">{coupon.name}</div>
          <div className="mt-1 truncate text-[15px] text-[#999]">{coupon.thresholdText}</div>
        </div>
        <div className="flex items-baseline text-[#f59e00]">
          <span className="text-[40px] font-semibold leading-none">{coupon.amountText}</span>
          <span className="ml-1 text-[14px] text-[#999]">{coupon.amountUnit}</span>
        </div>
      </div>
      <div className="border-t border-dashed border-slate-200 px-5 pb-7 pt-5">
        <QrCodeArt code={coupon.couponCode} />
        <div className="mt-3 overflow-hidden whitespace-nowrap text-center text-[21px] tracking-[0.5px] text-[#444]">{coupon.couponCode.replace(/(\d{4})(?=\d)/g, "$1 ")}</div>
        <div className="mt-4 overflow-hidden whitespace-nowrap text-center text-[11px] text-[#999]">
          有效期：{coupon.validFrom} ~ {coupon.validTo}
        </div>
        <button type="button" className="mx-auto mt-7 flex items-center gap-2 text-[20px] font-semibold text-[#f59e00]">
          <Gift className="h-6 w-6" />
          转赠好友
        </button>
      </div>
    </div>
  );
}

function CouponDetailCard({ coupon }: { coupon: WalletCoupon }) {
  const [expanded, setExpanded] = useState(true);
  const scopeItems = expanded ? coupon.verifierOrgNames : coupon.verifierOrgNames.slice(0, 1);

  return (
    <div className="mt-4 rounded-[12px] bg-white px-6 py-8 shadow-sm">
      <div className="mb-8 flex items-center justify-between">
        <div className="text-[24px] font-semibold text-[#333]">券详情</div>
        <span className="rounded-md bg-[#fbf0cf] px-4 py-2 text-[16px] text-[#c79218]">{coupon.type}</span>
      </div>
      <div className="space-y-8 text-[#444]">
        <section>
          <div className="mb-3 text-[17px] text-[#999]">券内容</div>
          <div className="text-[22px] leading-8">{coupon.content}</div>
        </section>
        <section>
          <div className="mb-3 text-[17px] text-[#999]">使用时段</div>
          <div className="text-[22px] leading-8">{coupon.availablePeriod}</div>
        </section>
        <section>
          <div className="mb-3 text-[17px] text-[#999]">使用须知</div>
          <div className="text-[22px] leading-9">{coupon.usageNotice}</div>
        </section>
        <section>
          <div className="mb-4 text-[24px] font-semibold text-[#333]">适用范围</div>
          <div className="flex items-start justify-between gap-4">
            <div className="space-y-5">
              {scopeItems.map((item) => (
                <div key={item} className="rounded-lg bg-slate-50 px-3 py-3 text-[19px] leading-7 text-[#555]">
                  {item}
                </div>
              ))}
            </div>
            {coupon.verifierOrgNames.length > 1 ? (
              <button type="button" onClick={() => setExpanded((value) => !value)} className="mt-1 text-[15px] text-[#999]">
                <ChevronDown className={`mx-auto h-5 w-5 transition ${expanded ? "rotate-180" : ""}`} />
                {expanded ? "收起" : "展开"}
              </button>
            ) : null}
          </div>
        </section>
      </div>
    </div>
  );
}

function AddCouponDialog({
  code,
  onCodeChange,
  onClose,
  onSubmit,
}: {
  code: string;
  onCodeChange: (value: string) => void;
  onClose: () => void;
  onSubmit: () => void;
}) {
  const disabled = !code.trim();

  return (
    <div className="absolute inset-0 z-30 flex items-center justify-center bg-black/60 px-10">
      <div className="w-full rounded-[10px] bg-white px-7 pb-8 pt-10">
        <div className="text-center text-[27px] font-semibold text-[#444]">添加券至券包</div>
        <div className="mx-auto mt-8 flex h-[130px] w-[170px] items-center justify-center rounded-full bg-sky-50">
          <div className="relative h-[78px] w-[95px] rounded-md bg-white shadow-sm">
            <div className="absolute left-8 top-[-25px] h-[54px] w-10 rounded-md bg-[#ff9000] text-center text-3xl font-semibold leading-[54px] text-white">
              ¥
            </div>
            <div className="absolute bottom-2 left-6 h-8 w-12 border-b-4 border-[#ff9000]" />
          </div>
        </div>
        <div className="mt-8 text-center text-[18px] leading-7 text-[#999]">添加成功后，您将直接获得一张券</div>
        <div className="mt-8 space-y-4">
          <div className="flex h-14 items-center rounded-full border border-[#f59e00] px-5">
            <input
              value={code}
              onChange={(event) => onCodeChange(event.target.value)}
              placeholder="请输入券码"
              className="min-w-0 flex-1 bg-transparent text-[20px] text-[#444] outline-none placeholder:text-[#aaa]"
            />
            {code ? (
              <button type="button" onClick={() => onCodeChange("")} className="ml-2 rounded-full bg-slate-200 p-1 text-white">
                <X className="h-4 w-4" />
              </button>
            ) : null}
          </div>
        </div>
        <div className="mt-16 flex gap-5">
          <button type="button" onClick={onClose} className="h-14 flex-1 rounded-full bg-slate-100 text-[20px] text-[#555]">
            放弃
          </button>
          <button
            type="button"
            disabled={disabled}
            onClick={onSubmit}
            className={`h-14 flex-1 rounded-full text-[20px] text-white ${disabled ? "bg-slate-300" : "bg-[#ff8a00]"}`}
          >
            确认添加
          </button>
        </div>
      </div>
    </div>
  );
}

function TypeFilterSheet({
  value,
  onChange,
  onClose,
}: {
  value: (typeof typeOptions)[number];
  onChange: (value: (typeof typeOptions)[number]) => void;
  onClose: () => void;
}) {
  return (
    <div className="absolute inset-0 z-20 bg-black/60">
      <div className="absolute inset-x-0 bottom-0 overflow-hidden rounded-t-[14px] bg-white">
        <div className="grid h-16 grid-cols-3 items-center border-b border-slate-100 px-5 text-[20px]">
          <button type="button" onClick={onClose} className="text-left text-[#999]">
            取消
          </button>
          <div className="text-center font-medium text-[#444]">券类型</div>
          <button type="button" onClick={onClose} className="text-right font-medium text-[#f59e00]">
            确定
          </button>
        </div>
        <div className="py-9">
          {typeOptions.map((item) => (
            <button
              key={item}
              type="button"
              onClick={() => onChange(item)}
              className={`flex h-16 w-full items-center justify-center gap-2 border-b border-slate-100 text-[22px] ${
                value === item ? "text-[#444]" : "text-[#cfcfcf]"
              }`}
            >
              {item === "全部" ? "所有券" : item}
              {value === item ? <Check className="h-5 w-5 text-[#f59e00]" /> : null}
            </button>
          ))}
        </div>
      </div>
    </div>
  );
}

function WalletListView({
  coupons,
  onOpenDetail,
  onAddCoupon,
}: {
  coupons: WalletCoupon[];
  onOpenDetail: (coupon: WalletCoupon) => void;
  onAddCoupon: (coupon: WalletCoupon) => void;
}) {
  const [activeTab, setActiveTab] = useState<"available" | "history">("available");
  const [typeFilter, setTypeFilter] = useState<(typeof typeOptions)[number]>("全部");
  const [keyword, setKeyword] = useState("");
  const [filterOpen, setFilterOpen] = useState(false);
  const [addOpen, setAddOpen] = useState(false);
  const [code, setCode] = useState("");
  const [notice, setNotice] = useState("");

  const visibleCoupons = useMemo(() => {
    return coupons.filter((coupon) => {
      const matchTab = activeTab === "available" ? coupon.status === "可用" : coupon.status !== "可用";
      const matchType = typeFilter === "全部" || coupon.type === typeFilter;
      const normalizedKeyword = keyword.trim().toLowerCase();
      const matchKeyword =
        !normalizedKeyword ||
        [coupon.name, coupon.thresholdText, coupon.couponCode, coupon.type].some((item) => item.toLowerCase().includes(normalizedKeyword));
      return matchTab && matchType && matchKeyword;
    });
  }, [activeTab, coupons, keyword, typeFilter]);

  const addCoupon = () => {
    const newCoupon: WalletCoupon = {
      id: `cw-manual-${Date.now()}`,
      type: "代金券",
      name: "手动添加代金券",
      thresholdText: "满5元立减3元",
      amountText: "3",
      amountUnit: "元",
      content: "价值3元代金券一张",
      couponCode: code.trim(),
      status: "可用",
      validFrom: "2026-04-21 00:00:00",
      validTo: "2026-12-31 23:59:59",
      availablePeriod: "周一 周二 周三 周四 周五 周六 周日",
      usageNotice: "该券由券码添加后绑定到用户身份，可在适用门店买单时使用。",
      verifierOrgNames: ["演示项目B / 会员中心", "演示项目C / 主中庭"],
    };
    onAddCoupon(newCoupon);
    setActiveTab("available");
    setNotice(`已添加券码 ${newCoupon.couponCode}，并绑定至当前用户身份`);
    setCode("");
    setAddOpen(false);
  };

  return (
    <div className="relative h-full bg-[#f1f1f1]">
      <AppHeader title="券包" />
      <div className="bg-white px-5 pb-4">
        <div className="flex h-[50px] items-center justify-center rounded-full bg-[#f0f0f0] px-5 text-[#999]">
          <Search className="mr-2 h-6 w-6" />
          <input
            value={keyword}
            onChange={(event) => setKeyword(event.target.value)}
            placeholder="搜索我的券"
            className="min-w-0 flex-1 bg-transparent text-center text-[20px] outline-none placeholder:text-[#aaa]"
          />
        </div>
        <div className="mt-4 flex items-center justify-between text-[20px]">
          <button type="button" onClick={() => setFilterOpen(true)} className="flex items-center gap-1 text-[#555]">
            {typeFilter === "全部" ? "所有券" : typeFilter}
            <ChevronDown className="h-5 w-5" />
          </button>
          <div className="flex items-center gap-7">
            <button type="button" onClick={() => setActiveTab("available")} className={`relative pb-1 ${activeTab === "available" ? "text-[#444]" : "text-[#999]"}`}>
              可用券
              {activeTab === "available" ? <span className="absolute bottom-[-4px] left-1/2 h-1 w-12 -translate-x-1/2 rounded-full bg-[#f4a000]" /> : null}
            </button>
            <button type="button" onClick={() => setActiveTab("history")} className={activeTab === "history" ? "text-[#444]" : "text-[#999]"}>
              历史券
            </button>
          </div>
        </div>
      </div>
      <div className="h-[654px] overflow-y-auto px-5 py-5 pb-24">
        {notice ? <div className="mb-4 rounded-lg bg-[#fff7e7] px-4 py-3 text-sm text-[#d48806]">{notice}</div> : null}
        <div className="space-y-4">
          {visibleCoupons.map((coupon) => (
            <CouponListCard key={coupon.id} coupon={coupon} onClick={() => onOpenDetail(coupon)} />
          ))}
          {visibleCoupons.length === 0 ? (
            <div className="rounded-[12px] bg-white px-5 py-12 text-center text-[18px] text-[#999]">暂无匹配的券</div>
          ) : null}
        </div>
      </div>
      <button
        type="button"
        onClick={() => setAddOpen(true)}
        className="absolute bottom-8 left-5 flex h-16 items-center gap-2 rounded-full bg-white px-7 text-[21px] font-semibold text-[#f59e00] shadow-lg"
      >
        <Plus className="h-6 w-6 stroke-[3]" />
        添加券
      </button>
      {addOpen ? (
        <AddCouponDialog
          code={code}
          onCodeChange={setCode}
          onClose={() => setAddOpen(false)}
          onSubmit={addCoupon}
        />
      ) : null}
      {filterOpen ? <TypeFilterSheet value={typeFilter} onChange={setTypeFilter} onClose={() => setFilterOpen(false)} /> : null}
    </div>
  );
}

function CouponDetailView({ coupon, onBack }: { coupon: WalletCoupon; onBack: () => void }) {
  return (
    <div className="h-full overflow-y-auto bg-[#f1f1f1]">
      <AppHeader title="券详情" onBack={onBack} />
      <div className="px-4 py-5 pb-10">
        <CouponDetailPanel coupon={coupon} />
        <CouponDetailCard coupon={coupon} />
      </div>
    </div>
  );
}

export default function CEndCouponWalletPage() {
  const [coupons, setCoupons] = useState<WalletCoupon[]>(couponSeed);
  const [selectedCoupon, setSelectedCoupon] = useState<WalletCoupon | null>(null);

  return (
    <div className="min-h-screen bg-slate-50 text-slate-900">
      <div className="mx-auto flex min-h-screen max-w-[1180px] items-start justify-center p-8">
        <div className="h-[880px] w-[414px] overflow-hidden bg-white shadow-2xl ring-1 ring-slate-200">
          {selectedCoupon ? (
            <CouponDetailView coupon={selectedCoupon} onBack={() => setSelectedCoupon(null)} />
          ) : (
            <WalletListView coupons={coupons} onOpenDetail={setSelectedCoupon} onAddCoupon={(coupon) => setCoupons((prev) => [coupon, ...prev])} />
          )}
        </div>
      </div>
    </div>
  );
}

console.assert(couponSeed.length >= 5, "C端券包需要预置可用券与历史券数据");
console.assert(couponSeed.every((coupon) => coupon.verifierOrgNames.length > 0), "券适用范围应使用券模板可核销方对应的组织节点名称");
