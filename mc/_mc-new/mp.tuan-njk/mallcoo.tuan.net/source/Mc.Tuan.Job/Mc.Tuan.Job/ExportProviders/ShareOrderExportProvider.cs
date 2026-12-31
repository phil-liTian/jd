using Mc.Mall.Enum;
using Mc.Tuan.Entity;
using Mc.Tuan.Entity.TaskModel;
using Mc.Tuan.Entity.Tuan;
using Mc.Tuan.Entity.ViewModels;
using Mc.Tuan.Enum;
using Mc.Tuan.Job.Desensitization;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;

namespace Mc.Tuan.Job.ExportProviders
{
    [DependencyIoc(typeof(ShareOrderExportProvider))]
    public class ShareOrderExportProvider : ExportProvider<ShareProfitListViewModel>
    {
        readonly ITuanShareDetailRepository _tuanShareDetailRepository;
        readonly IOrderItemRepository _orderItemRepository;
        readonly Log _log;
        static readonly Dictionary<string, string> Mapper = new Dictionary<string, string>
        {
            {"券模板编号","CouponRuleNo" } ,
            { "券名称","CouponName" } ,
            { "订单编号","TuanOrderId" } ,
            { "团购分账单号","TuanShareOrderId" } ,
            { "订单名称","OrderName"} ,
            { "团购ID","TuanId" } ,
            { "用户名","NickName"} ,
            { "用户Id","UserId"} ,
            { "手机号","UserMobile" } ,
            { "下单时间","OrderTimeDesc" } ,
            { "支付时间","PayTimeDesc"  } ,
            { "分账完成时间","ShareSuccessTimeDesc"  } ,
            { "券单价（元）","CouponAmountFaceValue" } ,
            { "商场抽佣比例","MallCommissionRateDesc" } ,
            { "商场抽佣金额（元）","MallCommissionAmountFaceValue" } ,
            { "商户分账（元）","ShareAmountFaceValue" } ,
            { "分账方名称","SharePayeeName" } ,
            { "分账状态","ShareStatusDesc"} ,
            { "是否可提现","WithdrawStatusDesc" } ,
            { "券状态","CouponStatusDesc"},
            { "是否退款","RefundDesc"}
        };
        public ShareOrderExportProvider() : base(new Log(nameof(GroupOrderExportProvider)))
        {
            _tuanShareDetailRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanShareDetailRepository>();
            _orderItemRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderItemRepository>();
        }

        protected override async Task<List<ShareProfitListViewModel>> GetList(string queryModel, int pageIndex, int limit, long userId = 0)
        {
            var model = JsonConvert.DeserializeObject<ShareProfitListQueryModel>(queryModel);
            if (model == null)
            {
                throw new Exception(string.Format(ExportConst.ArgumentNull, queryModel));
            }
            var list = await _tuanShareDetailRepository.GetOrderDetailsByQueryModel(model, pageIndex, limit);


            //实体转换
            var ShareProfitDetailList = new List<ShareProfitListViewModel>();
            if (list.Count > 0)
            {
                var oids = list.Select(o => o.TuanOrderId).ToList();

                //获取订单明细表
                var orderItemList= await  _orderItemRepository.GetListByOrderIds(oids);

                var desensitizationModel = DesensitizationUtil.GetUserDesensitization(userId);


                ShareProfitDetailList = list.Select(o => o.ToSub<ShareProfitListViewModel, TuanShareDetail>()).ToList();
                foreach (var item in ShareProfitDetailList)
                {
                    item.CouponStatusDesc = item.CouponStatus.Description();

                    item.WithdrawStatusDesc = "--";
                    item.ShareStatusDesc = "--";
                    item.SharePayeeName = "--";

                    if (item.CouponStatus != TuanCouponUseStatus.GroupbuyCancel && item.CouponStatus != TuanCouponUseStatus.Expire)
                    {
                        item.ShareStatusDesc = item.ShareStatus == TuanShareStatus.CreateFailed || item.ShareStatus == TuanShareStatus.Waiting ? TuanShareStatus.Waiting.Description() : item.ShareStatus.Description();
                        item.WithdrawStatusDesc = item.WithdrawStatus == TuanWithdrawStatus.Withdrawable ? "是" : "否";
                        item.SharePayeeName = item.SharePayeeName ?? "--";
                    }
                    item.OrderTimeDesc = item.OrderTime == DateTime.MinValue ? "--" : item.OrderTime.ToString("yyyy-MM-dd HH:mm:ss");
                    item.PayTimeDesc = item.PayTime == DateTime.MinValue ? "--" : item.PayTime.ToString("yyyy-MM-dd HH:mm:ss");

                    item.ShareSuccessTimeDesc = item.ShareStatus == Enum.TuanShareStatus.Success && item.ShareSuccessTime > DateTime.MinValue ? item.ShareSuccessTime.ToString("yyyy-MM-dd HH:mm:ss") : "--";

                    item.ShareAmountFaceValue = (item.ShareAmount / 100.0).ToString();
                    item.CouponAmountFaceValue = (item.CouponAmount / 100.0).ToString();
                    item.MallCommissionAmountFaceValue = (item.MallCommissionAmount / 100.0).ToString();
                    item.MallCommissionRateDesc = item.MallCommissionRate > 0 ? item.MallCommissionRate + "%" : "0";
                    try
                    {
                        item.NickName = DesensitizationUtil.ReplaceWithSpecialChars(item.NickName, 1, 0, isReplace: desensitizationModel.IsSName);
                        item.UserMobile = DesensitizationUtil.ReplaceWithSpecialChars(item.UserMobile, 3, 4, isReplace: desensitizationModel.IsSMobile);
                    }
                    catch
                    {

                    }

                    var currentOrderItem = orderItemList.Where(p => p.ID == item.TuanOrderItemId).FirstOrDefault();

                    var isRefund = false || (currentOrderItem != null && (currentOrderItem.RefundStatus == OrderRefundStatus.Auditing ||
                         currentOrderItem.RefundStatus == OrderRefundStatus.Refunded ||
                         currentOrderItem.RefundStatus == OrderRefundStatus.AuditSuccess ||
                         currentOrderItem.RefundStatus == OrderRefundStatus.WaitRefund ||
                         currentOrderItem.RefundStatus == OrderRefundStatus.ManualRefund ||
                         currentOrderItem.RefundStatus == OrderRefundStatus.RefundApplying)
                         );
                    item.RefundDesc = "否";
                    if (isRefund)
                    {
                        item.RefundDesc = "是";
                    }
                }
            }
            return ShareProfitDetailList;
        }

        protected override Dictionary<string, string> GetMapper()
        {
            return Mapper;
        }

        protected override string GetFileName()
        {
            return "分账明细";
        }
    }
}
