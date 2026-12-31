using Mc.HF.ContractModels;
using ShoppingMall.Entity;
using ShoppingMall.Entity.JDVOP;
using ShoppingMall.Enum.JDVOP;
using ShoppingMall.General;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response.Msg;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.JDVOP.Msg.MsgHandle
{
    /// <summary>
    /// 商品价格变更消息处理
    /// </summary>
    internal class JDVOPProductPriceChangeHandle : IJDVOPMsgHandle
    {
        JDVOPMsgType IJDVOPMsgHandle.GetMsgType()
        {
            return JDVOPMsgType.ProductPriceChange;
        }

        private static ThirdPartyProductRateRepository ThirdPartyProductRateRep
        {
            get
            {
                return RepositoryContainer.Resolve<ThirdPartyProductRateRepository>();
            }
        }

        JobResponse<string> IJDVOPMsgHandle.HandleMsg(JDVOPMsgTask task)
        {
            //获取对应价格售价
            ProductPriceChangeModel model = Newtonsoft.Json.JsonConvert.DeserializeObject<ProductPriceChangeModel>(task.Content);
            JDVOPRpcResult<List<GetSellPriceGoodsModel>> priceResult = JDVOPService.GetInstance.GetSellPrice(0, new List<string>() { model.SkuID });
            if (!priceResult.Success)
            {
                return JobResponse.Bad(null, $"skuID：{model.SkuID} 获取价格失败：{priceResult.ResultMessage}【{priceResult.ResultCode}】");
            }
            if (priceResult.Result == null || priceResult.Result.Count == 0)
            {
                return JobResponse.Bad(null, $"skuID：{model.SkuID} 获取的价格为空：{priceResult.ResultMessage}【{priceResult.ResultCode}】");
            }

            GetSellPriceGoodsModel priceModel = priceResult.Result.First();
            ProductSpecExpenses productSpecExpenses = null;
            Product product = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                ProductSpec spec = work.ProductSpec.GetByCode(priceModel.SkuId.ToString(), Enum.ProductSource3TP.JDVOP);
                if (spec == null)
                {
                    //此处改为返回成功，不然有大量任务都会走到此处失败
                    return JobResponse.Ok(null, $"skuID：{model.SkuID} 未获取到对应 ProductSpec 对象");
                }
                productSpecExpenses = work.ProductSpecExpenses.Get(x => x.ProductSpecID == spec.ID && x.MallID == 0);
                if (productSpecExpenses == null)
                {
                    //此处改为返回成功，不然有大量任务都会走到此处失败
                    return JobResponse.Ok(null, $"skuID：{model.SkuID} 未获取到对应 productSpecExpenses 对象");
                }
                product = work.ProductRep.Get(x => x.ID == spec.ProductID);
                var skuPrice = Convert.ToDecimal(priceResult.Result.First().SalePrice);
                //work.ProductSpecExpenses.UpdateCostPrice(spec.ID, Convert.ToDecimal(priceResult.Result.First().SalePrice));
                double raiseRate = ThirdPartyProductRateRep.GetByChannelID(product.ChannelID);//获取调价比例
                ///供货价需要按调价比例上浮，默认20%
                var raisedSkuPrice = skuPrice * (1 + (decimal)raiseRate / 100);
                productSpecExpenses.UpdateTime = DateTime.Now;
                productSpecExpenses.Updator = "价格变更任务";
                productSpecExpenses.CostPrice = Convert.ToDecimal(skuPrice);
                productSpecExpenses.SumPrice = raisedSkuPrice;
                productSpecExpenses.Price = raisedSkuPrice;
                productSpecExpenses.MarketPrice = Convert.ToDecimal(priceResult.Result.First().MarketPrice);
                productSpecExpenses.Points = 0;
                work.ProductSpecExpenses.Update(productSpecExpenses);
                if (spec.IsDefault)
                {
                    work.ProductRep.UpdateSumPrice(work, product.ID, raisedSkuPrice, productSpecExpenses.MarketPrice);
                }
                work.Save();
            }
            // 同步到各个商场
            Dictionary<long, bool> specExpensesUpdateDic = new Dictionary<long, bool>();
            specExpensesUpdateDic.Add(productSpecExpenses.ID, true);
            SkuSyncBusiness.GetInstance.ConductPublicProduct(product, null, specExpensesUpdateDic);
            return JobResponse.Ok(null, "处理完成");
        }
    }
}