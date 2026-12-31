using Mallcoo.Lib.Enum;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Impl.XKCUN.Request;
using ShoppingMall.ThirdParty.Service.Impl.XKCUN.Response;
using ShoppingMall.ThirdParty.Service.Impl.XKCUN.Service;
using ShoppingMall.ThirdParty.Service.Model.JD.JDProduct;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{

    /// <summary>
    /// 惠本地相关接口
    /// </summary>
    public class XKCUNBusiness
    {
        #region GetInstance

        private static Lazy<XKCUNBusiness> _instance = new Lazy<XKCUNBusiness>(() => new XKCUNBusiness());
        public static XKCUNBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        /// <summary>
        /// 获取惠本地商品列表
        /// </summary>
        /// <param name="name"></param>
        /// <param name="sku"></param>
        /// <param name="pageNo"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Result<FindSkusByGroupCodeResponse>> FindXKCUNSkus(string name, string sku, int pageNo = 1, int pageSize = 20)
        {
            Result<FindSkusByGroupCodeResponse> result = new Result<FindSkusByGroupCodeResponse>() { Data = new FindSkusByGroupCodeResponse() };
            var request = new GetProductListRequest();
            request.goods_name = name;
            request.supply_goods_id = sku;
            request.page = pageNo;
            request.list_rows = pageSize;
            var res =await GetProductListService.GetInstance.Execute(request,0);
            if (res.code != 1)
            {
                result.SetErrorMsg(res.msg);
                return result;
            }
            result.Data = ConvertData(res.data);
            return result;
        }

        /// <summary>
        /// 数据转换
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        private static FindSkusByGroupCodeResponse ConvertData(GetProductListDto data)
        {
            var res = new FindSkusByGroupCodeResponse();
            res.skuList = new List<skuItem>();
            if (data == null || data.total == 0)
            {
                return res;
            }
            res.totalCount = data.total;
            #region 获取已导入productSpec记录
            var skuIDList_local = data.data.Select(x => x.goods_id).Distinct().ToList();
            List<skuItem> skuList = new List<skuItem>();
            Dictionary<string, string> importedProductSpecList = new Dictionary<string, string>();

            using (UnitOfWork work = new UnitOfWork())
            {
                importedProductSpecList = work.ProductRep.GetList(x => x.ProductSource3TP == ProductSource3TP.XKCUN && skuIDList_local.Contains(x.Code) && x.Status == Status.Normal).GroupBy(x => x.Code).ToDictionary(x => x.Key,t=>t.Key);
            }
            #endregion
            foreach (var item in data.data)
            {
                res.skuList.Add(new skuItem
                {
                    skuId = item.goods_id,
                    distributionPrice = item.goods_sku?.FirstOrDefault().goods_price.ToString(),
                    isImported = importedProductSpecList.ContainsKey(item.goods_id),
                    mainImg = "",
                    skuName = item.goods_name,
                    spuId = item.goods_id,
                    skuPrice = item.goods_sku?.FirstOrDefault().goods_price.ToString(),
                    spuName = item.goods_name,
                });
            }
            return res;
        }
    }
}
