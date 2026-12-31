using Mc.HF.ContractModels;
using ShoppingMall.Entity;
using ShoppingMall.Entity.JDVOP;
using ShoppingMall.Enum.JDVOP;
using ShoppingMall.Task.Repository;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response.Msg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.JDVOP.Msg.MsgHandle
{
    /// <summary>
    /// 商品上下架变更消息处理
    /// </summary>
    internal class JDVOPProductSaleStatusChangeHandle : IJDVOPMsgHandle
    {
        JDVOPMsgType IJDVOPMsgHandle.GetMsgType()
        {
            return JDVOPMsgType.ProductSaleStatusChange;
        }

        JobResponse<string> IJDVOPMsgHandle.HandleMsg(JDVOPMsgTask task)
        {
            ProductSaleStatusChangeModel model = Newtonsoft.Json.JsonConvert.DeserializeObject<ProductSaleStatusChangeModel>(task.Content);
            string traceId = Loger.GetInstance.GetTraceId();
            using (UnitOfWork work = new UnitOfWork())
            {
                ProductSpec spec = work.ProductSpec.GetByCode(model.SkuID, Enum.ProductSource3TP.JDVOP);
                if (spec == null)
                {
                    return JobResponse.Bad(null, $"skuID：{model.SkuID} 未获取到对应 ProductSpec 对象");
                }
                //上架变更且当前已处于上架状态 或者 下架通知且当前已处于下架状态的，无需处理
                if ((model.State == 1 && spec.IsSale) || (model.State == 1 && spec.IsSale))
                {
                    return JobResponse.Ok(null, $"skuID：{model.SkuID} 已经处于该状态，无需再次做上下架状态变更处理");
                }

                Product product = work.ProductRep.GetByIDAnd3rd(spec.ProductID, Enum.ProductSource3TP.JDVOP);

                if (model.State == 1) { JDCPTProductSyncService.GetInstance.SetOnSale(work, spec, product, "JDVOP商品上下架变更消息", traceId); }
                else if (model.State == 0) { JDCPTProductSyncService.GetInstance.SetOffline(work, spec, product, "JCQ基础信息变更任务[JCQ_SkuChange]", traceId); }
            }

            return JobResponse.Ok(null, "处理完成");
        }
    }
}
