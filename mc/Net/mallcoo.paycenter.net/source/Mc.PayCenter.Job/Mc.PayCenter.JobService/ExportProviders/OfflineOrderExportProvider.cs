using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Models;
using Mc.PayCenter.Entity.OffLineModels;
using Mc.PayCenter.Util;
using Newtonsoft.Json;

namespace Mc.PayCenter.JobService.ExportProviders
{

    [DependencyIoc(typeof(OfflineOrderExportProvider))]
    public class OfflineOrderExportProvider : ExportProvider<OffLineOrder>
    {
        readonly IOffLineOrderRepository _repository;
        static readonly List<ConvertInfo> Mapper = new List<ConvertInfo>
        {
            new ConvertInfo("订单单号",nameof(OffLineOrder.ID)), 
            new ConvertInfo("订单生成时间",nameof(OffLineOrder.CreateTime),FuncConst.DateTimFunc), 
            new ConvertInfo("订单金额",nameof(OffLineOrder.Amount),FuncConst.IntAmount), 
            new ConvertInfo("优惠金额",nameof(OffLineOrder.TotalDiscount),FuncConst.IntAmount), 
            new ConvertInfo("应付金额",nameof(OffLineOrder.PayableAmount),FuncConst.IntAmount), 
            new ConvertInfo("实付金额",nameof(OffLineOrder.PaymentAmount),FuncConst.IntAmount), 
            new ConvertInfo("支付流水号",nameof(OffLineOrder.TradeSerialNo)), 
            new ConvertInfo("交易类型",nameof(OffLineOrder.PayType) ,c=>OffLineExt.GetPayType((int)c)), 
            new ConvertInfo("支付渠道",nameof(OffLineOrder.PayMethod),c=>OffLineExt.GetPayMethod((int)c)), 
            new ConvertInfo("支付时间",nameof(OffLineOrder.PayTime),FuncConst.DateTimFunc ), 
            new ConvertInfo( "第三方商户号",nameof(OffLineOrder.DevelopShopId) ), 
            new ConvertInfo("终端号",nameof(OffLineOrder.PosId) ), 
            new ConvertInfo("外部订单号" ,nameof(OffLineOrder.PosOrderId)), 
            new ConvertInfo("收银员编号",nameof(OffLineOrder.CashierId)), 
            new ConvertInfo("订单状态",nameof(OffLineOrder.Status),FuncConst.EnumFunc), 
        };
        public OfflineOrderExportProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) :base(new Log(nameof(OfflineOrderExportProvider)))
        {
            _repository = ObjectFactory.GetInstance<IOffLineOrderRepository>(_services);
        }

    

        protected override async Task<List<OffLineOrder>> GetList(string queryModel, int pageIndex, int limit)
        {
            var model = JsonConvert.DeserializeObject<OfflineOrderSearchModel>(queryModel);
            if (model == null)
            {
                throw new Exception(string.Format(ExportConst.ArgumentNull, queryModel));
            }
            var list=await _repository.GetList(model, pageIndex, limit);
            return list;
        }

        protected override List<ConvertInfo> GetMapper()
        {
            return Mapper;
        }

        protected override string GetFileName()
        {
            return "Pos订单";
        }
        

    }
}
