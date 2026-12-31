import { ChevronDown, ChevronLeft, Circle, Home, MoreHorizontal } from "lucide-react";
import { useState } from "react";

type WidgetCoupon = {
  name: string;
  type: "代金券";
  amountText: string;
  amountUnit: string;
  content: string;
  validityText: string;
  availablePeriod: string;
  usageNotice: string[];
  verifierOrgNames: string[];
};

const widgetCoupon: WidgetCoupon = {
  name: "香奈儿500元代金券",
  type: "代金券",
  amountText: "500",
  amountUnit: "元",
  content: "价值500元代金券一张，满20元可以使用",
  validityText: "领券后立即生效，当周有效",
  availablePeriod: "周一 周二 周三 周四 周五 周六 周日",
  usageNotice: [
    "兑换地址：商场服务台；",
    "登记：兑换礼品需按工作人员要求进行登记；",
    "兑换的礼品或领取的礼品等，恕不退换。",
    "兑换的优惠券、代金券、礼品、礼券或领取的礼品等不可兑换现金或享受其他任何形式优惠；",
  ],
  verifierOrgNames: ["演示项目B / 会员中心", "演示项目C / 主中庭"],
};

function StatusBar() {
  return (
    <div className="flex h-[52px] items-center justify-between bg-white px-9 text-black">
      <div className="text-[21px] font-semibold tracking-[4px]">09:59</div>
      <div className="flex items-center gap-3 text-[21px] font-semibold">
        <span className="flex h-7 items-end gap-1">
          <span className="h-2 w-1.5 rounded-sm bg-black" />
          <span className="h-3.5 w-1.5 rounded-sm bg-black" />
          <span className="h-5 w-1.5 rounded-sm bg-black" />
          <span className="h-7 w-1.5 rounded-sm bg-black" />
        </span>
        <span>5G</span>
        <span className="rounded-md bg-slate-300 px-1.5 text-base text-white">
          <span className="text-emerald-500">39</span>
        </span>
      </div>
    </div>
  );
}

function AppHeader() {
  return (
    <div className="bg-white">
      <StatusBar />
      <div className="flex h-[72px] items-center justify-between px-5">
        <div className="flex h-10 w-[94px] items-center justify-around rounded-full border border-slate-100 bg-white shadow-sm">
          <ChevronLeft className="h-8 w-8 stroke-[3]" />
          <span className="h-6 w-px bg-slate-100" />
          <Home className="h-8 w-8 stroke-[2.6]" />
        </div>
        <div className="text-[22px] font-medium text-black">礼品详情</div>
        <div className="flex h-10 w-[94px] items-center justify-around rounded-full border border-slate-100 bg-white shadow-sm">
          <MoreHorizontal className="h-8 w-8 stroke-[3]" />
          <span className="h-6 w-px bg-slate-100" />
          <Circle className="h-7 w-7 stroke-[3]" />
        </div>
      </div>
    </div>
  );
}

function CouponIcon() {
  return (
    <div className="flex h-[48px] w-[48px] shrink-0 items-center justify-center rounded-lg bg-[#ff8a00]">
      <div className="relative h-8 w-8 rounded bg-white">
        <span className="absolute -bottom-1 right-0 h-5 w-5 rounded-full bg-black" />
        <span className="absolute bottom-1 right-1 h-2 w-2 rounded-full bg-white" />
      </div>
    </div>
  );
}

function GiftDetailBackdrop({ onOpenCoupon }: { onOpenCoupon: () => void }) {
  return (
    <div className="h-full overflow-y-auto bg-[#f5f5f5]">
      <AppHeader />
      <div className="relative h-[150px] overflow-hidden bg-[#fff1e5]">
        <div className="absolute left-0 top-0 bg-[#ff8a00] px-3 py-2 text-xs font-semibold text-white">
          马上兑换
          <br />
          1248天
        </div>
        <div className="mx-auto mt-6 h-24 w-24 rounded-full bg-gradient-to-br from-amber-100 via-orange-100 to-rose-100 shadow-inner" />
      </div>
      <div className="bg-white px-5 py-4">
        <div className="text-[22px] font-semibold text-[#333]">香奈儿500元代金券</div>
        <div className="mt-3 flex items-center justify-between text-xs text-[#999]">
          <span className="text-[#ff8a00]">已兑0件</span>
          <span>市场参考价 ￥1280</span>
          <span>已售出0件</span>
        </div>
      </div>
      <div className="mt-2 bg-white px-5 py-4">
        <div className="flex items-center justify-between text-[17px] font-semibold text-[#333]">
          <span>会员专享</span>
          <span className="text-xs font-normal text-[#999]">查看会员等级</span>
        </div>
      </div>
      <div className="mt-2 bg-white px-5 py-4">
        <div className="mb-4 text-[18px] font-semibold text-[#333]">兑换物品</div>
        <button type="button" onClick={onOpenCoupon} className="flex w-full items-center gap-4 rounded-md bg-white px-4 py-4 text-left shadow-sm">
          <CouponIcon />
          <div className="min-w-0 flex-1">
            <div className="truncate text-[17px] text-[#444]">{widgetCoupon.name}</div>
            <div className="mt-1 truncate text-xs text-[#999]">领券后立即生效，当周有效</div>
          </div>
          <div className="flex items-baseline text-[#ff8a00]">
            <span className="text-[28px] font-semibold leading-none">{widgetCoupon.amountText}</span>
            <span className="ml-1 text-xs text-[#999]">{widgetCoupon.amountUnit}</span>
          </div>
        </button>
      </div>
      <div className="mt-2 space-y-5 bg-white px-5 py-5 text-[#444]">
        <section>
          <div className="mb-3 text-[18px] font-semibold">物品详情</div>
          <div className="text-sm leading-7">惊爆礼品 500 积分兑换</div>
        </section>
        <section>
          <div className="mb-3 text-[18px] font-semibold">使用规则</div>
          <ol className="list-decimal space-y-2 pl-5 text-sm leading-7">
            {widgetCoupon.usageNotice.slice(0, 2).map((item) => (
              <li key={item}>{item}</li>
            ))}
          </ol>
        </section>
      </div>
      <div className="sticky bottom-0 flex justify-end bg-white/95 px-5 py-4 shadow-[0_-8px_24px_rgba(15,23,42,0.08)]">
        <button type="button" className="rounded-full bg-[#ff8a00] px-8 py-3 text-base font-semibold text-white">
          立即兑换
        </button>
      </div>
    </div>
  );
}

function CouponDetailModal({ open, onClose }: { open: boolean; onClose: () => void }) {
  const [expanded, setExpanded] = useState(true);
  const scopeItems = expanded ? widgetCoupon.verifierOrgNames : widgetCoupon.verifierOrgNames.slice(0, 1);

  if (!open) return null;

  return (
    <div className="absolute inset-0 z-20 flex items-center justify-center bg-black/60 px-7">
      <div className="max-h-[720px] w-full overflow-y-auto rounded-[20px] bg-white px-6 py-8">
        <div className="flex items-center gap-5">
          <CouponIcon />
          <div className="min-w-0 flex-1 truncate text-[24px] text-[#444]">{widgetCoupon.name}</div>
          <div className="flex items-baseline text-[#ff9a00]">
            <span className="text-[40px] font-semibold leading-none">{widgetCoupon.amountText}</span>
            <span className="ml-2 text-[14px] text-[#999]">{widgetCoupon.amountUnit}</span>
          </div>
        </div>

        <div className="mt-12 space-y-6 text-[#444]">
          <section>
            <div className="mb-3 text-[17px] text-[#999]">券内容</div>
            <div className="text-[22px] leading-8">{widgetCoupon.content}</div>
          </section>
          <section>
            <div className="mb-3 text-[17px] text-[#999]">有效期</div>
            <div className="text-[22px] leading-8">{widgetCoupon.validityText}</div>
          </section>
          <section>
            <div className="mb-3 text-[17px] text-[#999]">使用时段</div>
            <div className="text-[22px] leading-8">{widgetCoupon.availablePeriod}</div>
          </section>
          <section>
            <div className="mb-3 text-[17px] text-[#999]">使用须知</div>
            <ol className="list-decimal space-y-3 pl-8 text-[20px] leading-8">
              {widgetCoupon.usageNotice.map((item) => (
                <li key={item}>{item}</li>
              ))}
            </ol>
          </section>
          <section className="pt-16">
            <div className="mb-5 text-[24px] font-semibold text-[#333]">适用范围</div>
            <div className="flex items-start justify-between gap-4">
              <div className="space-y-4">
                {scopeItems.map((item) => (
                  <div key={item} className="rounded-lg bg-slate-50 px-3 py-3 text-[20px] leading-7 text-[#555]">
                    {item}
                  </div>
                ))}
              </div>
              {widgetCoupon.verifierOrgNames.length > 1 ? (
                <button type="button" onClick={() => setExpanded((value) => !value)} className="mt-1 text-[15px] text-[#999]">
                  <ChevronDown className={`mx-auto h-5 w-5 transition ${expanded ? "rotate-180" : ""}`} />
                  {expanded ? "收起" : "展开"}
                </button>
              ) : null}
            </div>
          </section>
        </div>

        <button type="button" onClick={onClose} className="mx-auto mt-8 block rounded-full bg-[#ff8a00] px-20 py-4 text-[22px] font-semibold text-white">
          知道了
        </button>
      </div>
    </div>
  );
}

export default function CEndCouponWidgetPage() {
  const [open, setOpen] = useState(true);

  return (
    <div className="min-h-screen bg-slate-50 text-slate-900">
      <div className="mx-auto flex min-h-screen max-w-[1180px] items-start justify-center p-8">
        <div className="relative h-[880px] w-[414px] overflow-hidden bg-white shadow-2xl ring-1 ring-slate-200">
          <GiftDetailBackdrop onOpenCoupon={() => setOpen(true)} />
          <CouponDetailModal open={open} onClose={() => setOpen(false)} />
        </div>
      </div>
    </div>
  );
}

console.assert(widgetCoupon.verifierOrgNames.length > 0, "券组件适用范围应展示券模板可核销方组织节点");
