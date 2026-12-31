using Mc.HF.ContractModels;
using ShoppingMall.Entity;
using ShoppingMall.Entity.JDVOP;
using ShoppingMall.Enum.JDVOP;
using ShoppingMall.Task.Repository;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response.Msg;

namespace ShoppingMall.Task.OrderService.JDVOP.Msg.MsgHandle
{
    /// <summary>
    /// 商品库移入移出
    /// </summary>
    internal class JDVOPPoolsProductChangeHandle : IJDVOPMsgHandle
    {
      
        JDVOPMsgType IJDVOPMsgHandle.GetMsgType()
        {
            return JDVOPMsgType.ProductPoolsAddOrDelProduct;
        }

        JobResponse<string> IJDVOPMsgHandle.HandleMsg(JDVOPMsgTask task)
        {
            PoolsProductChangeModel model = Newtonsoft.Json.JsonConvert.DeserializeObject<PoolsProductChangeModel>(task.Content);
            //添加商品库无需处理
            if (model.State == 1) {
                return JobResponse.Ok(null, "添加商品库无需处理");
            }
            string traceId = Loger.GetInstance.GetTraceId();
            using (UnitOfWork work = new UnitOfWork()) {
                ProductSpec spec = work.ProductSpec.GetByCode(model.SkuID, Enum.ProductSource3TP.JDVOP);
                if (spec == null)
                {
                    return JobResponse.Bad(null, $"skuID：{model.SkuID} 未获取到对应 ProductSpec 对象");
                }
                if (!spec.IsSale) {
                    return JobResponse.Ok(null, $"skuID：{model.SkuID} 已经处于该状态，无需再次做上下架状态变更处理");
                }
                Product product = work.ProductRep.GetByIDAnd3rd(spec.ProductID, Enum.ProductSource3TP.JDVOP);
                JDCPTProductSyncService.GetInstance.SetOffline(work, spec, product, "JCQ基础信息变更任务[JCQ_SkuChange]", traceId);
            }
            return JobResponse.Ok(null, "处理完成");
        }

    }
}
