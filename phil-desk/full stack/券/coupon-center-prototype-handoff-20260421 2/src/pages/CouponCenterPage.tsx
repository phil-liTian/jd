import { CheckCircle2, ChevronDown, ChevronRight, Gift, Layers, List, RotateCcw, ScanBarcode, Send, Smartphone, Ticket, UserRound } from "lucide-react";
import { useState } from "react";
import BatchIssueRecordPage from "../components/BatchIssueRecordPage";
import CEndCouponWalletPage from "../components/CEndCouponWalletPage";
import CEndCouponWidgetPage from "../components/CEndCouponWidgetPage";
import CouponCenterDetailListPage from "../components/CouponCenterDetailListPage";
import CouponRevokeWriteOffPage from "../components/CouponRevokeWriteOffPage";
import CouponTransferRecordListPage from "../components/CouponTransferRecordListPage";
import CouponTemplateInteractionsPreview from "../components/CouponTemplateInteractionsPreview";
import CouponWriteOffPage from "../components/CouponWriteOffPage";
import MobileOperationsPage from "../components/MobileOperationsPage";
import ThirdPartyCouponCodeListPage from "../components/ThirdPartyCouponCodeListPage";

type MenuKey =
  | "template"
  | "detail"
  | "thirdPartyCode"
  | "transferRecord"
  | "batchIssueRecord"
  | "mobileOperations"
  | "writeOff"
  | "revokeWriteOff"
  | "couponWallet"
  | "couponWidget";

export default function CouponCenterPage() {
  const [couponCenterExpanded, setCouponCenterExpanded] = useState(true);
  const [clientExpanded, setClientExpanded] = useState(false);
  const [active, setActive] = useState<MenuKey>("template");

  return (
    <div className="flex min-h-screen bg-slate-100">
      <aside className="w-[250px] border-r border-slate-200 bg-white">
        <div className="border-b border-slate-100 px-4 py-4">
          <div className="text-xs text-slate-400">运营后台</div>
          <div className="mt-1 text-base font-semibold text-slate-800">菜单导航</div>
        </div>

        <div className="p-3">
          <button
            type="button"
            onClick={() => setCouponCenterExpanded((v) => !v)}
            className="flex w-full items-center justify-between rounded-xl px-3 py-2 text-left text-sm font-medium text-slate-700 hover:bg-slate-50"
          >
            <span className="inline-flex items-center gap-2">
              <Layers className="h-4 w-4 text-sky-600" />
              券中心
            </span>
            {couponCenterExpanded ? <ChevronDown className="h-4 w-4 text-slate-400" /> : <ChevronRight className="h-4 w-4 text-slate-400" />}
          </button>

          {couponCenterExpanded ? (
            <div className="mt-1 space-y-1 pl-7">
              <button
                type="button"
                onClick={() => setActive("template")}
                className={`flex w-full items-center gap-2 rounded-lg px-3 py-2 text-sm ${
                  active === "template" ? "bg-sky-50 text-sky-700" : "text-slate-600 hover:bg-slate-50"
                }`}
              >
                <Ticket className="h-4 w-4" />
                券模板列表
              </button>
              <button
                type="button"
                onClick={() => setActive("detail")}
                className={`flex w-full items-center gap-2 rounded-lg px-3 py-2 text-sm ${
                  active === "detail" ? "bg-sky-50 text-sky-700" : "text-slate-600 hover:bg-slate-50"
                }`}
              >
                <List className="h-4 w-4" />
                券明细列表
              </button>
              <button
                type="button"
                onClick={() => setActive("thirdPartyCode")}
                className={`flex w-full items-center gap-2 rounded-lg px-3 py-2 text-sm ${
                  active === "thirdPartyCode" ? "bg-sky-50 text-sky-700" : "text-slate-600 hover:bg-slate-50"
                }`}
              >
                <ScanBarcode className="h-4 w-4" />
                三方券码列表
              </button>
              <button
                type="button"
                onClick={() => setActive("transferRecord")}
                className={`flex w-full items-center gap-2 rounded-lg px-3 py-2 text-sm ${
                  active === "transferRecord" ? "bg-sky-50 text-sky-700" : "text-slate-600 hover:bg-slate-50"
                }`}
              >
                <Gift className="h-4 w-4" />
                券转赠记录
              </button>
              <button
                type="button"
                onClick={() => setActive("batchIssueRecord")}
                className={`flex w-full items-center gap-2 rounded-lg px-3 py-2 text-sm ${
                  active === "batchIssueRecord" ? "bg-sky-50 text-sky-700" : "text-slate-600 hover:bg-slate-50"
                }`}
              >
                <Send className="h-4 w-4" />
                后台发券
              </button>
              <button
                type="button"
                onClick={() => setActive("mobileOperations")}
                className={`flex w-full items-center gap-2 rounded-lg px-3 py-2 text-sm ${
                  active === "mobileOperations" ? "bg-sky-50 text-sky-700" : "text-slate-600 hover:bg-slate-50"
                }`}
              >
                <Smartphone className="h-4 w-4" />
                移动端操作
              </button>
              <button
                type="button"
                onClick={() => setActive("writeOff")}
                className={`flex w-full items-center gap-2 rounded-lg px-3 py-2 text-sm ${
                  active === "writeOff" ? "bg-sky-50 text-sky-700" : "text-slate-600 hover:bg-slate-50"
                }`}
              >
                <CheckCircle2 className="h-4 w-4" />
                券核销
              </button>
              <button
                type="button"
                onClick={() => setActive("revokeWriteOff")}
                className={`flex w-full items-center gap-2 rounded-lg px-3 py-2 text-sm ${
                  active === "revokeWriteOff" ? "bg-sky-50 text-sky-700" : "text-slate-600 hover:bg-slate-50"
                }`}
              >
                <RotateCcw className="h-4 w-4" />
                券撤销核销
              </button>
            </div>
          ) : null}

          <button
            type="button"
            onClick={() => setClientExpanded((v) => !v)}
            className="mt-2 flex w-full items-center justify-between rounded-xl px-3 py-2 text-left text-sm font-medium text-slate-700 hover:bg-slate-50"
          >
            <span className="inline-flex items-center gap-2">
              <UserRound className="h-4 w-4 text-sky-600" />
              C端
            </span>
            {clientExpanded ? <ChevronDown className="h-4 w-4 text-slate-400" /> : <ChevronRight className="h-4 w-4 text-slate-400" />}
          </button>

          {clientExpanded ? (
            <div className="mt-1 space-y-1 pl-7">
              <button
                type="button"
                onClick={() => setActive("couponWallet")}
                className={`flex w-full items-center gap-2 rounded-lg px-3 py-2 text-sm ${
                  active === "couponWallet" ? "bg-sky-50 text-sky-700" : "text-slate-600 hover:bg-slate-50"
                }`}
              >
                <Ticket className="h-4 w-4" />
                券包
              </button>
              <button
                type="button"
                onClick={() => setActive("couponWidget")}
                className={`flex w-full items-center gap-2 rounded-lg px-3 py-2 text-sm ${
                  active === "couponWidget" ? "bg-sky-50 text-sky-700" : "text-slate-600 hover:bg-slate-50"
                }`}
              >
                <Gift className="h-4 w-4" />
                券组件
              </button>
            </div>
          ) : null}
        </div>
      </aside>

      <main className="flex-1">
        {active === "template" ? (
          <CouponTemplateInteractionsPreview />
        ) : active === "detail" ? (
          <CouponCenterDetailListPage />
        ) : active === "thirdPartyCode" ? (
          <ThirdPartyCouponCodeListPage />
        ) : active === "transferRecord" ? (
          <CouponTransferRecordListPage />
        ) : active === "batchIssueRecord" ? (
          <BatchIssueRecordPage />
        ) : active === "mobileOperations" ? (
          <MobileOperationsPage />
        ) : active === "writeOff" ? (
          <CouponWriteOffPage />
        ) : active === "couponWallet" ? (
          <CEndCouponWalletPage />
        ) : active === "couponWidget" ? (
          <CEndCouponWidgetPage />
        ) : (
          <CouponRevokeWriteOffPage />
        )}
      </main>
    </div>
  );
}
