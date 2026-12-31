using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Receipt;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel.MPAPI;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.MallCardHelper;
using Mc.MVip.Contract.Param;
using MongoDB.Repository;

namespace Mc.ClientUser.MP.Service
{
    /// <summary>
    /// POS 销售验真（3rd Method=CheckSalesExist）。
    /// 是否调用由调用方按 AdvanceConfig.PosSalesVerifyEnabled ∧ 店铺 IsMallReceipt 门控；本类不再读全局 appsettings。
    /// </summary>
    public enum PosSalesVerifyResult
    {
        /// <summary>未启用/未调用（放行）</summary>
        Disabled = 0,
        /// <summary>验证通过</summary>
        Pass = 1,
        /// <summary>业务失败：查无销售/已退货/信息不一致等</summary>
        Fail = 2,
        /// <summary>验真服务异常或超时（一律拦截，不因强制积分放行）</summary>
        Exception = 3
    }

    public class PosSalesVerifyOutcome
    {
        public PosSalesVerifyResult Result { get; set; }
        /// <summary>Fail 时优先透传 3rd Message；Exception/兜底为固定中文</summary>
        public string Message { get; set; }

        public static PosSalesVerifyOutcome Of(PosSalesVerifyResult result, string message = "")
        {
            return new PosSalesVerifyOutcome { Result = result, Message = message ?? string.Empty };
        }
    }

    public static class PosSalesVerifyService
    {
        private const string FailFallback = "POS验真未通过，请核对流水号、机号、金额与消费时间";
        private const string ExceptionMsg = "POS验真服务异常，暂不能积分，请稍后重试";

        /// <summary>
        /// POS销售验真。Args 顺序：shopCode, serialNo, amount(F2), deviceId, tradeTime
        /// </summary>
        public static PosSalesVerifyOutcome Verify(
            long mallID,
            string shopCode,
            DateTime tradeTime,
            double amount,
            string serialNo,
            string deviceId)
        {
            try
            {
                return VerifyCore(mallID, shopCode, tradeTime, amount, serialNo, deviceId);
            }
            catch
            {
                return PosSalesVerifyOutcome.Of(PosSalesVerifyResult.Exception, ExceptionMsg);
            }
        }

        private static PosSalesVerifyOutcome VerifyCore(
            long mallID,
            string shopCode,
            DateTime tradeTime,
            double amount,
            string serialNo,
            string deviceId)
        {
            var args = new List<string>
            {
                shopCode ?? string.Empty,
                serialNo ?? string.Empty,
                amount.ToString("F2"),
                deviceId ?? string.Empty,
                tradeTime.ToString("yyyy-MM-dd HH:mm:ss")
            };

            var result = MallCardOutSideHelper.AnyMallCard(new AnyParam
            {
                MallID = mallID,
                Method = "CheckSalesExist",
                Args = args
            });

            if (result == null)
            {
                return PosSalesVerifyOutcome.Of(PosSalesVerifyResult.Exception, ExceptionMsg);
            }

            if (result.Code == 1)
            {
                return PosSalesVerifyOutcome.Of(PosSalesVerifyResult.Pass);
            }

            var msg = string.IsNullOrWhiteSpace(result.Message) ? FailFallback : result.Message.Trim();
            return PosSalesVerifyOutcome.Of(PosSalesVerifyResult.Fail, msg);
        }

        /// <summary>
        /// 与拍照登记提交相同的门控：总开关且商场小票才验真。未启用或非商场小票视为通过且不落快照。
        /// </summary>
        public static async Task<PosSalesPreCheckResult> PreCheck(long mallId, long? shopId, DateTime? tradeTime, double amount, string serialNo, string deviceId)
        {
            var result = new PosSalesPreCheckResult
            {
                Ok = true,
                Result = PosSalesVerifyResult.Disabled,
                Message = "无需验真",
                Snapshot = PosVerifyPersistSnapshot.None()
            };
            var advanceConfig = await AdvanceConfigCache.GetAsync(mallId);
            if (!AdvanceConfigCache.IsPosSalesVerifyEnabled(advanceConfig) || !shopId.HasValue || shopId.Value <= 0)
            {
                return result;
            }

            ShopReceiptTemplate tpl = null;
            try
            {
                tpl = await RepositoryContainer.Resolve<ShopReceiptTemplateRepo>().GetAsync(t => t.MallID == mallId && t.ShopID == shopId.Value && t.Status == Status.Normal);
            }
            catch
            {
                result.Ok = false;
                result.Result = PosSalesVerifyResult.Exception;
                result.Message = "模板读取失败，请重新加载后重试";
                return result;
            }
            if (tpl == null || !tpl.IsMallReceipt)
            {
                return result;
            }

            if (!tradeTime.HasValue)
            {
                result.Ok = false;
                result.Result = PosSalesVerifyResult.Fail;
                result.Message = "请选择消费时间";
                return result;
            }
            if (string.IsNullOrWhiteSpace(serialNo))
            {
                result.Ok = false;
                result.Result = PosSalesVerifyResult.Fail;
                result.Message = "商场小票须填写交易流水号";
                return result;
            }
            if (string.IsNullOrWhiteSpace(deviceId))
            {
                result.Ok = false;
                result.Result = PosSalesVerifyResult.Fail;
                result.Message = "商场小票须填写Pos机号";
                return result;
            }
            if (amount <= 0)
            {
                result.Ok = false;
                result.Result = PosSalesVerifyResult.Fail;
                result.Message = "商场小票须填写消费金额";
                return result;
            }

            Shop shop = null;
            try
            {
                shop = await RepositoryContainer.Resolve<ShopRepo>().GetAsync(s => s.ID == shopId.Value && s.MallID == mallId);
            }
            catch
            {
                result.Ok = false;
                result.Result = PosSalesVerifyResult.Exception;
                result.Message = "店铺信息读取失败，请重试";
                return result;
            }
            var shopCode = shop != null ? shop.ShopCode : null;
            if (string.IsNullOrWhiteSpace(shopCode))
            {
                result.Ok = false;
                result.Result = PosSalesVerifyResult.Fail;
                result.Message = "商户编号缺失，无法进行POS验真";
                return result;
            }

            var vr = Verify(mallId, shopCode, tradeTime.Value, amount, serialNo, deviceId);
            result.Result = vr.Result;
            if (vr.Result == PosSalesVerifyResult.Exception)
            {
                result.Ok = false;
                result.Message = vr.Message ?? "POS验真服务异常，暂不能积分，请稍后重试";
                return result;
            }
            if (vr.Result == PosSalesVerifyResult.Fail)
            {
                result.Ok = false;
                result.Message = vr.Message ?? "POS验真未通过，请核对流水号、机号、金额与消费时间";
                return result;
            }

            result.Message = "验真通过";
            result.WriteSnapshot = true;
            result.Snapshot = PosVerifyPersistSnapshot.FromOutcome(shopCode, vr);
            return result;
        }

        public static async Task<PosSalesVerifyCheckResponse> Check(PosSalesVerifyCheckRequest request)
        {
            var res = new PosSalesVerifyCheckResponse();
            if (request == null || request.MallID <= 0)
            {
                res.Code = -1;
                res.Message = "参数错误";
                return res;
            }
            var pre = await PreCheck(request.MallID, request.ShopID, request.TradeTime, request.Amount, request.SerialNo, request.DeviceID);
            res.Data = new PosSalesVerifyCheckData
            {
                Result = (int)pre.Result,
                Message = pre.Message
            };
            if (!pre.Ok)
            {
                res.Code = -1;
                res.Message = pre.Message;
            }
            return res;
        }
    }

    public class PosSalesPreCheckResult
    {
        public bool Ok { get; set; }
        public string Message { get; set; }
        public PosSalesVerifyResult Result { get; set; }
        public bool WriteSnapshot { get; set; }
        public PosVerifyPersistSnapshot Snapshot { get; set; }
    }

    /// <summary>
    /// Cs/Pos 入库用的 POS 验真快照（与运行时 Outcome 解耦）。
    /// </summary>
    public class PosVerifyPersistSnapshot
    {
        private const int MessageMaxLen = 500;

        public PosVerifyPersistResult PosVerifyResult { get; set; } = PosVerifyPersistResult.NotVerified;
        public string PosVerifyMessage { get; set; } = string.Empty;
        public string PosVerifyShopCode { get; set; } = string.Empty;
        public bool IsMallReceiptSnapshot { get; set; }

        public static PosVerifyPersistSnapshot None()
        {
            return new PosVerifyPersistSnapshot();
        }

        /// <summary>商场小票但未调 3rd（总开关开且非 IsMallReceipt 等场景一般不用；保留兼容）</summary>
        public static PosVerifyPersistSnapshot MallWithoutVerify()
        {
            return new PosVerifyPersistSnapshot
            {
                IsMallReceiptSnapshot = true,
                PosVerifyResult = PosVerifyPersistResult.NotVerified
            };
        }

        public static PosVerifyPersistSnapshot FromOutcome(string shopCode, PosSalesVerifyOutcome outcome)
        {
            var persist = PosVerifyPersistResult.NotVerified;
            if (outcome != null)
            {
                switch (outcome.Result)
                {
                    case PosSalesVerifyResult.Pass:
                        persist = PosVerifyPersistResult.Pass;
                        break;
                    case PosSalesVerifyResult.Fail:
                        persist = PosVerifyPersistResult.Fail;
                        break;
                    case PosSalesVerifyResult.Exception:
                        persist = PosVerifyPersistResult.Exception;
                        break;
                    default:
                        persist = PosVerifyPersistResult.NotVerified;
                        break;
                }
            }
            return new PosVerifyPersistSnapshot
            {
                IsMallReceiptSnapshot = true,
                PosVerifyShopCode = shopCode ?? string.Empty,
                PosVerifyResult = persist,
                PosVerifyMessage = TruncateMessage(outcome != null ? outcome.Message : null)
            };
        }

        private static string TruncateMessage(string message)
        {
            if (string.IsNullOrEmpty(message))
            {
                return string.Empty;
            }
            var trimmed = message.Trim();
            return trimmed.Length <= MessageMaxLen ? trimmed : trimmed.Substring(0, MessageMaxLen);
        }
    }
}
