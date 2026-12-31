import { Search } from "lucide-react";
import { useMemo, useState } from "react";

type RevokeReasonKey = "staffMistake" | "wrongCoupon" | "other";

type CouponRevokeRow = {
  couponCode: string;
  couponName: string;
  verifierType: string;
  verifierName: string;
  verifierBusiness: string;
  verifiedAt: string;
  userNickname: string;
  userMobile: string;
};

const rowsSeed: CouponRevokeRow[] = [
  {
    couponCode: "123",
    couponName: "猫管家心跳发券（勿动）",
    verifierType: "项目",
    verifierName: "10008测试商场1",
    verifierBusiness: "优惠核销",
    verifiedAt: "2026-04-09 10:47:20",
    userNickname: "用户0362",
    userMobile: "18628530362",
  },
  {
    couponCode: "KQ10080202604090002",
    couponName: "周末餐饮88折券",
    verifierType: "项目子节点",
    verifierName: "静安项目L1服务台",
    verifierBusiness: "餐饮折扣核销",
    verifiedAt: "2026-04-09 11:32:08",
    userNickname: "河西会员A12",
    userMobile: "13912345678",
  },
  {
    couponCode: "KQ10080202604090003",
    couponName: "停车2小时券",
    verifierType: "项目",
    verifierName: "武汉天地项目",
    verifierBusiness: "停车减免核销",
    verifiedAt: "2026-04-09 12:16:41",
    userNickname: "停车用户88",
    userMobile: "13788886666",
  },
];

function normalizeCouponCode(value: string) {
  return value.replace(/\s+/g, "").trim();
}

function SectionTitle({ children }: { children: React.ReactNode }) {
  return <div className="mb-4 text-base font-semibold text-slate-800">{children}</div>;
}

function DetailRow({ label, value }: { label: string; value: React.ReactNode }) {
  return (
    <div className="grid gap-3 md:grid-cols-[170px,1fr]">
      <div className="text-sm font-medium text-slate-500">{label}</div>
      <div className="text-sm leading-7 text-slate-800">{value}</div>
    </div>
  );
}

export default function CouponRevokeWriteOffPage() {
  const rows = useMemo(() => rowsSeed, []);
  const [couponCodeInput, setCouponCodeInput] = useState("");
  const [searched, setSearched] = useState(false);
  const [matchedRow, setMatchedRow] = useState<CouponRevokeRow | null>(null);
  const [selectedReasons, setSelectedReasons] = useState<RevokeReasonKey[]>([]);
  const [otherReason, setOtherReason] = useState("");
  const [submitNotice, setSubmitNotice] = useState("");

  const handleReasonToggle = (reason: RevokeReasonKey) => {
    setSelectedReasons((prev) => (prev.includes(reason) ? prev.filter((item) => item !== reason) : [...prev, reason]));
    if (reason === "other" && selectedReasons.includes("other")) {
      setOtherReason("");
    }
  };

  const handleSearch = () => {
    const normalizedCode = normalizeCouponCode(couponCodeInput);
    const nextRow = rows.find((row) => normalizeCouponCode(row.couponCode) === normalizedCode) || null;
    setSearched(true);
    setMatchedRow(nextRow);
    setSubmitNotice("");
    setSelectedReasons([]);
    setOtherReason("");
  };

  const canSubmit =
    matchedRow &&
    selectedReasons.length > 0 &&
    (!selectedReasons.includes("other") || otherReason.trim().length > 0);

  const handleSubmit = () => {
    if (!canSubmit || !matchedRow) return;
    setSubmitNotice(`已提交“${matchedRow.couponName}”的撤销核销申请。`);
  };

  return (
    <div className="min-h-screen bg-slate-50 text-slate-900">
      <div className="mx-auto max-w-[1400px] p-6">
        <div className="rounded-[24px] border border-slate-200 bg-white p-6 shadow-sm">
          <div className="mb-6 text-2xl font-semibold tracking-tight text-slate-900">券撤销核销</div>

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
                onClick={handleSearch}
                className="inline-flex h-11 items-center justify-center gap-2 rounded-xl bg-sky-500 px-5 text-sm font-medium text-white shadow-sm hover:bg-sky-600"
              >
                <Search className="h-4 w-4" />
                搜索
              </button>
              <div />
              <div className="text-xs text-slate-500">示例可用券码：123</div>
              <div />
            </div>
          </div>

          {searched && !matchedRow ? (
            <div className="mt-6 rounded-2xl border border-amber-200 bg-amber-50 px-5 py-4 text-sm text-amber-700">
              未找到对应券码，请确认后重试。
            </div>
          ) : null}

          {matchedRow ? (
            <div className="mt-6 space-y-6">
              <div className="rounded-[24px] border border-slate-200 bg-white p-6">
                <SectionTitle>券信息</SectionTitle>
                <div className="space-y-4">
                  <DetailRow label="券名称" value={matchedRow.couponName} />
                </div>
              </div>

              <div className="rounded-[24px] border border-slate-200 bg-white p-6">
                <SectionTitle>核销信息</SectionTitle>
                <div className="space-y-4">
                  <DetailRow label="券核销方类型" value={matchedRow.verifierType} />
                  <DetailRow label="券核销主体" value={matchedRow.verifierName} />
                  <DetailRow label="核销业务" value={matchedRow.verifierBusiness} />
                  <DetailRow label="核销时间" value={matchedRow.verifiedAt} />
                  <DetailRow label="用户昵称" value={matchedRow.userNickname} />
                  <DetailRow label="用户手机号" value={matchedRow.userMobile} />
                </div>
              </div>

              <div className="rounded-[24px] border border-slate-200 bg-white p-6">
                <SectionTitle>撤销原因</SectionTitle>
                <div className="space-y-4">
                  <label className="flex items-start gap-3 text-sm text-slate-700">
                    <input
                      type="checkbox"
                      checked={selectedReasons.includes("staffMistake")}
                      onChange={() => handleReasonToggle("staffMistake")}
                      className="mt-1"
                    />
                    <span>由于服务人员失误，多核销了一张</span>
                  </label>
                  <label className="flex items-start gap-3 text-sm text-slate-700">
                    <input
                      type="checkbox"
                      checked={selectedReasons.includes("wrongCoupon")}
                      onChange={() => handleReasonToggle("wrongCoupon")}
                      className="mt-1"
                    />
                    <span>核销错了，应该核销其他的券</span>
                  </label>
                  <div className="grid gap-3 md:grid-cols-[170px,1fr] md:items-center">
                    <label className="flex items-start gap-3 text-sm text-slate-700">
                      <input
                        type="checkbox"
                        checked={selectedReasons.includes("other")}
                        onChange={() => handleReasonToggle("other")}
                        className="mt-1"
                      />
                      <span>其他</span>
                    </label>
                    <input
                      value={otherReason}
                      onChange={(event) => setOtherReason(event.target.value)}
                      placeholder="请输入其他撤销原因"
                      disabled={!selectedReasons.includes("other")}
                      className="h-11 w-full rounded-xl border border-slate-200 bg-white px-4 text-sm outline-none transition focus:border-sky-400 focus:ring-2 focus:ring-sky-100 disabled:cursor-not-allowed disabled:bg-slate-50"
                    />
                  </div>
                </div>

                <div className="mt-6 flex flex-wrap items-center gap-4">
                  <button
                    type="button"
                    onClick={handleSubmit}
                    disabled={!canSubmit}
                    className={`inline-flex h-11 items-center justify-center rounded-xl px-6 text-sm font-medium text-white shadow-sm ${
                      canSubmit ? "bg-sky-500 hover:bg-sky-600" : "cursor-not-allowed bg-sky-200"
                    }`}
                  >
                    退券
                  </button>
                  {submitNotice ? <span className="text-sm text-emerald-600">{submitNotice}</span> : null}
                </div>
              </div>
            </div>
          ) : null}
        </div>
      </div>
    </div>
  );
}

console.assert(rowsSeed.length >= 3, "券撤销核销示例数据至少应包含 3 条");
