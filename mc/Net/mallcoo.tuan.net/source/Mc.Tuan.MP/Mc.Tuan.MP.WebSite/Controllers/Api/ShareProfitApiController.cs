using Mc.Tuan.MP.Business;
using Mc.Tuan.MP.WebSite.Models.Model;
using Mc.Tuan.MP.WebSite.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mc.Tuan.MP.WebSite.Models.Params;
using Mc.Mall.Enum;
using Mc.Tuan.Config;
using Mc.Tuan.Entity;
using System.Collections.Generic;
using Mc.Tuan.Enum;
using NPOI.SS.Formula.Functions;

namespace Mc.Tuan.MP.WebSite.Controllers.Api
{

    public class ShareProfitApiController : BasicApiController
    {


        /// <summary>
        /// 获取拼单列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ShareProfitListResponse> GetShareList(ShareProfitListRequest request)
        {
            var result = new ShareProfitListResponse()
            {
                Code = 1,
                Data = new List<ShareProfitDetailModel>(),
                Count = 0
            };

            //获取进件工单列表
            var tuple = await ShareProfitBusiness.GetShareList(request.MallID, request.BeginOrderTime, request.EndOrderTime, request.BeginPayTime, request.EndPayTime, request.BeginShareSuccessTime, request.EndShareSuccessTime,

                                request.TuanId, request.TuanOrderId, request.UserMobile,
                request.ShareStatus,
                request.WithdrawStatus, request.CouponStatus, request.TuanShareOrderId, request.UserId, request.PageIndex, request.PageSize);

            ShareProfitDetailModel model;

            if (tuple != null && tuple.Item1 != null && tuple.Item1.Count > 0)
            {

                var oids = tuple.Item1.Select(o => o.TuanOrderId).ToList();

                //获取订单明细表
                var orderItemList = await OrderBusiness.GetOrderItemListByOrderIdList(oids);

                var desensitizationModel = IsHasOperatePermission();

                result.Count = tuple.Item2;
                foreach (var item in tuple.Item1)
                {
                    model = new ShareProfitDetailModel();
                    model.ID = item.ID;
                    model.MallId = item.MallId;
                    model.UserMobile = Util.CommonBLL.ReplaceWithSpecialChars((string.IsNullOrEmpty(item.UserMobile) ? "--" : item.UserMobile), 3, 4, isReplace: desensitizationModel.IsSMobile); 
                    model.NickName = Util.CommonBLL.ReplaceWithSpecialChars(item.NickName, 1, 0, isReplace: desensitizationModel.IsNickName);
                    model.CouponRuleNo = item.CouponRuleNo;

                    model.OrderTime = item.OrderTime == DateTime.MinValue ? "--" : item.OrderTime.ToString("yyyy-MM-dd HH:mm:ss");
                    model.PayTime = item.PayTime == DateTime.MinValue ? "--" : item.PayTime.ToString("yyyy-MM-dd HH:mm:ss");
                    model.ShareSuccessTime = item.ShareStatus == Enum.TuanShareStatus.Success && item.ShareSuccessTime > DateTime.MinValue ? item.ShareSuccessTime.ToString("yyyy-MM-dd HH:mm:ss") : "--";
                    model.OrderName = item.OrderName;
                    model.CouponName = item.CouponName;
                    model.TuanOrderId = item.TuanOrderId ?? "";
                    model.TuanId = item.TuanId;
                    model.ShareAmount = item.ShareAmount;
                    model.CouponAmount = item.CouponAmount;
                    model.MallCommissionRateDesc = item.MallCommissionRate > 0 ? item.MallCommissionRate + "%" : "0";
                    model.MallCommissionAmount = item.MallCommissionAmount;
                    model.UserId = item.UserId;
                    model.TuanId = item.TuanId;

                    model.TuanShareOrderId = item.TuanShareOrderId ?? "--";
                    model.PayShareOrderId = item.PayShareOrderId ?? "--";

                    model.WithdrawStatusDesc = "--";
                    model.ShareStatusDesc = "--";
                    model.SharePayeeName = "--";
                    model.ShareStatusDesc = item.ShareStatus == TuanShareStatus.CreateFailed || item.ShareStatus == TuanShareStatus.Waiting ? TuanShareStatus.Waiting.Description() : item.ShareStatus.Description();
                    model.SharePayeeName = item.SharePayeeName ?? "--";

                    if (item.ShareStatus != TuanShareStatus.NotNeedShare)
                    {
                        model.WithdrawStatusDesc = item.WithdrawStatus == TuanWithdrawStatus.Withdrawable ? "是" : "否";
                    }
                    model.CouponStatusDesc = item.CouponStatus.Description();
                    model.CouponDetailMpUrl = ConfigContainer.SiteDomain_CardVoucherMP_Url + "CardVoucher/VoucherDetailsList?mallID=" + item.MallId + "&groupID=1&ruleNo=" + item.CouponRuleNo + "&businessID=" + item.TuanOrderItemId;

                    model.PayShareOrderListUrl = "";
                    if (!string.IsNullOrEmpty(item.PayShareOrderId) && (item.ShareStatus == TuanShareStatus.Sharing || item.ShareStatus == TuanShareStatus.Success))
                    {
                        model.PayShareOrderListUrl = ConfigContainer.SiteDomain_PayCenterMP_Url + "ShareOrder/List?mallID=" + item.MallId + "&groupID=3&shareOrderId=" + item.PayShareOrderId;
                    }

                    var currentOrderItem = orderItemList.Where(p => p.ID == item.TuanOrderItemId).FirstOrDefault();

                    var isRefund = false || (currentOrderItem != null && (currentOrderItem.RefundStatus == OrderRefundStatus.Auditing ||
                         currentOrderItem.RefundStatus == OrderRefundStatus.Refunded ||
                         currentOrderItem.RefundStatus == OrderRefundStatus.AuditSuccess ||
                         currentOrderItem.RefundStatus == OrderRefundStatus.WaitRefund ||
                         currentOrderItem.RefundStatus == OrderRefundStatus.ManualRefund ||
                         currentOrderItem.RefundStatus == OrderRefundStatus.RefundApplying)
                         );
                    model.RefundDesc = "否";
                    if (isRefund)
                    {
                        model.RefundDesc = "是";
                    }
                    result.Data.Add(model);
                }
            }
            return result;
        }

        private DesensitizationModel IsHasOperatePermission(bool isExport = false)
        {
            bool isSName = false;
            bool isSIdCardNumber = false;
            bool isSMobile = false;
            bool isSHomeAddress = false;
            bool isSEmail = false;
            bool isSCarNumber = false;
            bool isNickName = false;

            var cmsUser = Identity.CMSUser;
            if (cmsUser.ID > 0
                && cmsUser.DataPermission != null
                && cmsUser.DataPermission.IsSensitiveFieldControl
                && cmsUser.DataPermission.SensitiveFieldNameList != null && cmsUser.DataPermission.SensitiveFieldNameList.Count > 0)
            {
                var isDeclare = false;
                if (isExport)
                {
                    if (cmsUser.DataPermission.IsSensitiveFieldExport)
                    {
                        isDeclare = true;
                    }
                }
                else
                {
                    if (cmsUser.DataPermission.IsSensitiveFieldQuery)
                    {
                        isDeclare = true;
                    }
                }
                if (isDeclare)
                {
                    if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("Name"))
                    {
                        isSName = true;
                    }
                    if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("IdCardNumber"))
                    {
                        isSIdCardNumber = true;
                    }
                    if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("Mobile"))
                    {
                        isSMobile = true;
                    }
                    if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("HomeAddress"))
                    {
                        isSHomeAddress = true;
                    }
                    if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("Email"))
                    {
                        isSEmail = true;
                    }
                    if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("CarNumber"))
                    {
                        isSCarNumber = true;
                    }
                    if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("NickName"))
                    {
                        isNickName = true;
                    }
                }
            }
            return new DesensitizationModel
            {
                IsSName = isSName,
                IsSIdCardNumber = isSIdCardNumber,
                IsSMobile = isSMobile,
                IsSHomeAddress = isSHomeAddress,
                IsSEmail = isSEmail,
                IsSCarNumber = isSCarNumber,
                IsNickName = isNickName
            };
        }
    }
}
