using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Models;
using Mc.PayCenter.Entity.OffLineModels;
using Mc.PayCenter.Util;
using Newtonsoft.Json;

namespace Mc.PayCenter.JobService.ExportProviders
{

    [DependencyIoc(typeof(OffLineRefundExportProvider))]
    public class OffLineRefundExportProvider:ExportProvider<OffLineRefundOrder>
    {
        readonly IOffLineRefundRepository _repository;
        static readonly List<ConvertInfo> Mapper = new List<ConvertInfo>
        {
            new ConvertInfo("退款单号",nameof(OffLineRefundOrder.ID)),
            new ConvertInfo("订单号",nameof(OffLineRefundOrder.OrderId)),
            new ConvertInfo("外部退款单号",nameof(OffLineRefundOrder.OutRefundId)),
            new ConvertInfo("退款金额",nameof(OffLineRefundOrder.RefundAmount),FuncConst.IntAmount),
            new ConvertInfo("退款发起时间",nameof(OffLineRefundOrder.CreateTime),FuncConst.DateTimFunc),
            new ConvertInfo("退款方式",nameof(OffLineRefundOrder.ReturnMethod),c=>OffLineExt.GetRefundType((int)c)),
            new ConvertInfo("退款流水号",nameof(OffLineRefundOrder.ReturnId)),
            new ConvertInfo("终端号",nameof(OffLineRefundOrder.PosId) ),
            new ConvertInfo("第三方商户号",nameof(OffLineRefundOrder.DevelopShopId)),
            new ConvertInfo("收银员编号",nameof(OffLineRefundOrder.CashierId) ),
            new ConvertInfo("退款状态",nameof(OffLineRefundOrder.Status),c=>OffLineExt.GetRefundStatus((int)c)),
        };
        public OffLineRefundExportProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) :base(new Log(nameof(OfflineOrderExportProvider)))
        {
            _repository = ObjectFactory.GetInstance<IOffLineRefundRepository>(_services);
        }



        protected override async Task<List<OffLineRefundOrder>> GetList(string queryModel, int pageIndex, int limit)
        {
            var model = JsonConvert.DeserializeObject<OfflineRefundSearchModel>(queryModel);
            if (model == null)
            {
                throw new Exception(string.Format(ExportConst.ArgumentNull, queryModel));
            }
            var list = await _repository.GetList(model, pageIndex, limit);
            return list;
        }

        protected override List<ConvertInfo> GetMapper()
        {
            return Mapper;
        }

        protected override string GetFileName()
        {
            return "Pos退单";
        }


    }
}
