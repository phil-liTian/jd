using Mc.Tuan.Entity.TaskModel;
using Mc.Tuan.Entity.ViewModels;
using Mc.Tuan.Enum;
using Mc.Tuan.Job.Desensitization;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System.Data;

namespace Mc.Tuan.Job.ExportProviders
{
    [DependencyIoc(typeof(RefundExportProvider))]
    public class RefundExportProvider:ExportProvider<RefundOrderViewModel>
    {
        readonly IRefundOrderRepository _repository;
        readonly ITuanRepository _tuanRep;
        readonly ICategoryRepository _categoryRep;
        
        public RefundExportProvider() : base(new Log(nameof(RefundExportProvider)))
        {
            _repository = GlobalAppContext.ServiceProvider.GetRequiredService<IRefundOrderRepository>();
            _tuanRep = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanRepository>();
            _categoryRep = GlobalAppContext.ServiceProvider.GetRequiredService<ICategoryRepository>();
        }
        static readonly Dictionary<string, string> Mapper = new Dictionary<string, string>
        {
            {"订单单号","OrderId" } ,
            { "退款单号","ID" } ,
            { "团购类型","TuanType" } ,
            { "团购ID","TuanId" } ,
            { "订单名称","TuanName"} ,
            { "团购分类","TuanCategoryName" } ,
            { "用户名","NickName"} ,
            { "手机号","UserMobile" } ,
            { "申请时间","ApplyTime" } ,
            { "退款金额(元)","Cash"  } ,
            { "退还积分","Score"  } ,
            { "退积分状态","ScoreRefundStatusDesc"  } ,
            { "退金额状态","CashRefundStatusDesc"  } ,
            { "退款时间","RefundTime" } ,
            { "退款渠道","ChannelDesc"} ,
            { "状态" ,"RefundStatus" } ,
            { "审批人账号" ,"AuditUser" } ,
            { "退款原因","RefundReason" } ,
            { "支付中心退款单号","RefundNumber"} 
        };
        protected override async Task<List<RefundOrderViewModel>> GetList(string queryModel, int pageIndex, int limit, long userId = 0)
        {
            var model = JsonConvert.DeserializeObject<RefundOrderQueryModel>(queryModel);
            if(model==null)
                throw new Exception(string.Format(ExportConst.ArgumentNull, queryModel));
            var list = await _repository.GetRefundOrdersByModel(model,pageIndex,limit);
            await SetList(list,userId);
            return list;
        }

        protected override Dictionary<string, string> GetMapper()
        {
            return Mapper;
        }

        protected override string GetFileName()
        {
            return "团购退单";
        }

        async Task SetList(List<RefundOrderViewModel> list, long userId)
        {
            var desensitizationModel = DesensitizationUtil.GetUserDesensitization(userId);
            var tids = list.Select(o => o.TuanId).Distinct().ToList();
            if (tids.Any())
            {
                var tuans = await _tuanRep.GetByIds(tids);
                var categoryIds = tuans.Select(t => t.CategoryId).ToList();
                if (categoryIds.Any())
                {

                    //获取支付渠道信息列表
                    var channelInfoList = await AllClientService.PayService.GetPayChannelSupportListAsync();

                    var tuanCategories = await _categoryRep.GetByIds(categoryIds);
                    list.ForEach(o =>
                    {
                        var tuan = tuans.FirstOrDefault(t => t.ID == o.TuanId);
                        if (tuan != null)
                        {
                            var category = tuanCategories.FirstOrDefault(tc => tc.ID == tuan.CategoryId);
                            o.TuanCategoryName = category?.Name;
                        }
                        o.ScoreRefundStatusDesc = GetScoreStatusDesc(o.ScoreRefundStatus,o.RefundStatus);
                        o.CashRefundStatusDesc = GetCashStatusDesc(o.RefundStatus);
                        o.ChannelDesc = GetPayChannelDesc(channelInfoList, o.PayChannel);
                        try
                        {
                            o.NickName = DesensitizationUtil.ReplaceWithSpecialChars(o.NickName, 1, 0, isReplace: desensitizationModel.IsNickName);
                            o.UserMobile = DesensitizationUtil.ReplaceWithSpecialChars(o.UserMobile, 3, 4, isReplace: desensitizationModel.IsSMobile);
                        }
                        catch { }
                    });
                }
            }
        }


        /// <summary>
        /// 获取支付渠道描述
        /// </summary>
        /// <param name="channelList"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        private string GetPayChannelDesc(List<AllClientService.Entity.Pay.SupportPayChannelModel> channelList, int channel)
        {
            string channelDesc = "--";
            if (channel <= 0)
            {
                return channelDesc;
            }
            if (channelList == null && channelList.Count <= 0)
            {
                return channel.ToString();
            }
            var payChannelInfo = channelList.Where(p => p.Channel == channel).FirstOrDefault();
            if (payChannelInfo != null && !string.IsNullOrEmpty(payChannelInfo.ChannelName))
            {
                return payChannelInfo.ChannelName;
            }
            else
            {
                return channel.ToString();
            }
        }


        /// <summary>
        /// 获取退积分描述
        /// </summary>
        /// <param name="scoreStatus"></param>
        /// <returns></returns>
        private string GetScoreStatusDesc(OrderResourceStatus scoreStatus, OrderRefundStatus refundStatus)
        {
            string scoreStatusDesc = "";
            switch (scoreStatus)
            {
                case OrderResourceStatus.Returned:
                    scoreStatusDesc = "已退还";
                    break;
                case OrderResourceStatus.WaitReturn:
                    scoreStatusDesc = "待退还";
                    break;
                case OrderResourceStatus.Returning:
                    scoreStatusDesc = "退还中";
                    break;
                case OrderResourceStatus.ReturnFailed:
                    scoreStatusDesc = "退还失败";
                    break;
                default:
                    scoreStatusDesc = "--";
                    break;
            }
            return scoreStatusDesc;
        }

        private string GetCashStatusDesc(OrderRefundStatus refundStatus)
        {
            string cashStatusDesc = "";
            switch (refundStatus)
            {
                case OrderRefundStatus.AuditFail:
                    cashStatusDesc = "--";
                    break;
                case OrderRefundStatus.AuditSuccess:
                    cashStatusDesc = "退款中";
                    break;
                case OrderRefundStatus.Refunded:
                    cashStatusDesc = "已退款";
                    break;
                case OrderRefundStatus.Auditing:
                case OrderRefundStatus.RefundApplying:
                    cashStatusDesc = "待退款";
                    break;
                default:
                    cashStatusDesc = "--";
                    break;
            }
            return cashStatusDesc;
        }


    }
}
