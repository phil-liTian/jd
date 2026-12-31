using Mc.HF.ContractModels;
using ShoppingMall.Entity.JDVOP;
using ShoppingMall.Enum.JDVOP;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response.Msg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Task.Repository;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend;
using ShoppingMall.ThirdParty.Service.Model.RMIS;

namespace ShoppingMall.Task.OrderService.JDVOP.Msg.MsgHandle
{
    /// <summary>
    /// 商品信息变更消息处理（参考JDCPT，本类型消息不做同步）
    /// </summary>
    internal class JDVOPProductInfoChangeHandle : IJDVOPMsgHandle
    {
        JDVOPMsgType IJDVOPMsgHandle.GetMsgType()
        {
            return JDVOPMsgType.ProductInfoChange;
        }

        ProductExpandRepository productExpandRep => RepositoryContainer.Resolve<ProductExpandRepository>();
        JobResponse<string> IJDVOPMsgHandle.HandleMsg(JDVOPMsgTask task)
        {
            try
            {
                ProductInfoChangeModel model = Newtonsoft.Json.JsonConvert.DeserializeObject<ProductInfoChangeModel>(task.Content);
                JDVOPRpcResult<GetSkuPoolInfoGoodsModel> productInfoRes = JDVOPService.GetInstance.GetSkuDetailInfo(0, model.SkuID);
                if (!productInfoRes.Success)
                {
                    return JobResponse.Bad(null, $"skuID：{model.SkuID} 获取商品信息失败：{productInfoRes.ResultMessage}【{productInfoRes.ResultCode}】");
                }
                if (productInfoRes.Result == null)
                {
                    return JobResponse.Bad(null, $"skuID：{model.SkuID} 获取的商品信息为空：{productInfoRes.ResultMessage}【{productInfoRes.ResultCode}】");
                }

                GetSkuPoolInfoGoodsModel productInfo = productInfoRes.Result;
                using (UnitOfWork work = new UnitOfWork())
                {
                    ProductSpec spec = work.ProductSpec.GetByCode(productInfo.SkuId.ToString(), Enum.ProductSource3TP.JDVOP);
                    if (spec == null)
                    {
                        //此处改为返回成功，不然有大量任务都会走到此处失败
                        return JobResponse.Ok(null, $"skuID：{model.SkuID} 未获取到对应 ProductSpec 对象");
                    }
                    var tax = Convert.ToDecimal(string.IsNullOrWhiteSpace(productInfo.TaxRatePercentage) ? "0" : productInfo.TaxRatePercentage);
                    var taxCategoryCode = productInfo.TaxCode;
                    productExpandRep.UpdateOne(x => x.ProductId == spec.ProductID, x => x.Set(t => t.StartNum, productInfo.LowestBuy < 1 ? 1 : productInfo.LowestBuy)
                    .Set(t=>t.TaxCategoryCode, taxCategoryCode)
                    .Set(t=>t.Tax, tax)
                    .Set(t => t.UpdateTime, DateTime.Now)
                    .Set(t => t.Updator, "商品信息变更通知"));
                }
            }
            catch (Exception ex)
            {

                return JobResponse<string>.Bad(ex.Message);
            }

            return JobResponse.Ok(null, "处理完成");
        }
    }
}
